using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Reconstruction of the game's TiltShiftPass (Cygames/ImageEffects/TiltShiftHdrLensBlur) as a custom URP
    // feature. The game's pass is compiled, so the disc-gather math is a reconstruction; the authored PARAMS
    // are 1:1 from the decoded tiltShiftKeys channel. A masked variable blur: TiltShift (1) = a horizontal
    // sharp band (blurred above/below), Iris (2) = a sharp centre disc (blurred outside). Live-scoped (only
    // runs while Active, on a post Game camera) and disabled in Director.ExitLive. While Active, Director
    // suppresses the URP DOF so the two background blurs don't stack.
    public sealed class TiltShiftRenderFeature : ScriptableRendererFeature
    {
        public static bool    Active      = false;
        public static int     Mode        = 0;          // TiltShiftMode: 0 None / 1 TiltShift / 2 Iris
        public static float   BlurArea    = 1f;          // authored
        public static float   MaxBlurSize = 5f;          // authored
        public static Vector2 Offset      = Vector2.zero; // authored
        public static float   Roll        = 0f;          // authored (deg)
        public static int     Downsample  = 0;

        // Reconstruction scales mapping the authored units onto normalised screen space. The game's exact
        // mapping is compiled; these give plausible strip/iris extents at the 1083 values. TUNING — tweak
        // here against the reference (offset y 3.42/-3.89, blurArea 0..15, maxBlur 1..25).
        public static float OffsetScale = 0.05f;   // authored offset -> normalised screen
        public static float AreaScale   = 0.03f;   // authored blurArea -> normalised sharp half-extent
        // RETUNED 2026-06-20: 0.002 produced a huge, streaky bokeh (the 12 disc taps were too sparse at that
        // radius). 0.0005 gives a clean iris — sharp centre, softly blurred edges (verified at f3337 Iris,
        // maxBlur 25); the strip mode (maxBlur ~5.7) is then a gentle focus band.
        public static float BlurScale   = 0.0005f; // authored maxBlurSize -> UV blur radius
        public static float Transition  = 0.30f;   // blur ramp width past the sharp region (normalised)

        public static void SetParams(int mode, float blurArea, float maxBlurSize, Vector2 offset, float roll, int downsample)
        {
            Mode = mode; BlurArea = blurArea; MaxBlurSize = maxBlurSize; Offset = offset; Roll = roll;
            Downsample = Mathf.Clamp(downsample, 0, 4);
            Active = mode != 0 && maxBlurSize > 1e-3f;
        }
        public static void Disable() { Active = false; }

        [SerializeField] private Shader shader;
        private Material _material;
        private TiltShiftPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/TiltShift");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new TiltShiftPass(_material)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (LiveCameraBloomOwner.OwnsPostIdentity(cam.camera)) return;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (LiveCameraBloomOwner.OwnsPostIdentity(cam.camera)) return;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        // -------------------------------------------------------------------------
        private sealed class TiltShiftPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _scratch;

            private static readonly int IdMode    = Shader.PropertyToID("_Mode");
            private static readonly int IdFocus   = Shader.PropertyToID("_FocusCenter");
            private static readonly int IdSharp   = Shader.PropertyToID("_SharpHalf");
            private static readonly int IdRadius  = Shader.PropertyToID("_BlurRadius");
            private static readonly int IdRoll    = Shader.PropertyToID("_Roll");
            private static readonly int IdTrans   = Shader.PropertyToID("_Transition");

            public TiltShiftPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                int div = Mathf.Clamp(RadialClampDownsample(), 1, 2); // gentle — keep the sharp focus crisp
                desc.width  = Mathf.Max(1, desc.width  / div);
                desc.height = Mathf.Max(1, desc.height / div);
                RenderingUtils.ReAllocateIfNeeded(ref _scratch, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_TiltShiftScratch");
            }

            private int RadialClampDownsample() => Mathf.Max(1, TiltShiftRenderFeature.Downsample);

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;

                Vector2 focus = new Vector2(0.5f, 0.5f) + TiltShiftRenderFeature.Offset * TiltShiftRenderFeature.OffsetScale;
                float sharpHalf = TiltShiftRenderFeature.BlurArea * TiltShiftRenderFeature.AreaScale;
                float blurRadius = TiltShiftRenderFeature.MaxBlurSize * TiltShiftRenderFeature.BlurScale;

                _mat.SetFloat(IdMode,   TiltShiftRenderFeature.Mode);
                _mat.SetVector(IdFocus, focus);
                _mat.SetFloat(IdSharp,  sharpHalf);
                _mat.SetFloat(IdRadius, blurRadius);
                _mat.SetFloat(IdRoll,   TiltShiftRenderFeature.Roll);
                _mat.SetFloat(IdTrans,  TiltShiftRenderFeature.Transition);

                var cmd = CommandBufferPool.Get("TiltShift");
                Blitter.BlitCameraTexture(cmd, _source, _scratch, _mat, 0);
                Blitter.BlitCameraTexture(cmd, _scratch, _source);
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _scratch?.Release();
                _scratch = null;
            }
        }
    }
}
