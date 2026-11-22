using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Reconstruction of the game's RadialBlurPass (Cygames/ImageEffects/RadialBlur) as a custom URP
    // feature. The game's pass is compiled (GpuProgramIDs only), so the gather math is a faithful
    // reconstruction; the authored PARAMS are 1:1 from the decoded radialBlurKeys channel and drive the
    // look. Live-scoped: only runs while Active (set by LiveTimelineControl.AlterUpdate_RadialBlur on a
    // non-None key, cleared on a None key or in Director.ExitLive), on a post-processing Game camera, so
    // the model viewer is unaffected. MoveBlurType: 0 None / 1 Circle (zoom) / 2 Horizontal / 3 Vertical.
    public sealed class RadialBlurRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped params, driven per-frame by the timeline dispatcher ----
        public static bool    Active     = false;
        public static int     Type       = 0;                     // MoveBlurType
        public static Vector2 Offset     = new Vector2(0.5f, 0.5f); // Circle centre (normalised screen)
        public static float   StartArea  = 0f;
        public static float   EndArea    = 1f;
        public static float   Power      = 1f;                    // signed spread
        public static int     Iteration  = 1;
        public static Vector2 EllipseDir = Vector2.one;
        public static float   RollAngle  = 0f;
        public static int     Downsample = 3;

        // Maps the authored `power` (1083: |3.16|..|7.45|) onto a UV-space tap spread. The game's exact
        // scale is compiled. TUNING — RETUNED 2026-06-20: 0.05 over-blurred massively (a 26%-of-screen radial
        // smear washed the whole frame, user-reported #13). 0.006 keeps the character sharp and gives only a
        // subtle edge zoom-streak on the beat — VERIFIED in-engine at the strongest key (power 7.45 / f6188);
        // raise toward ~0.012 for a more pronounced beat punch if wanted.
        public static float   PowerScale = 0.006f;

        public static void SetParams(int type, Vector2 offset, float startArea, float endArea, float power,
                                     int iteration, Vector2 ellipseDir, float rollAngle, int downsample)
        {
            Type = type; Offset = offset; StartArea = startArea; EndArea = endArea; Power = power;
            Iteration = Mathf.Max(1, iteration); EllipseDir = ellipseDir; RollAngle = rollAngle;
            Downsample = Mathf.Clamp(downsample, 0, 4);
            Active = type != (int)0 && Mathf.Abs(power) > 1e-4f;
        }
        public static void Disable() { Active = false; }

        [SerializeField] private Shader shader;
        private Material _material;
        private RadialBlurPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/RadialBlur");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new RadialBlurPass(_material)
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
        private sealed class RadialBlurPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _scratch;

            private static readonly int IdType      = Shader.PropertyToID("_Type");
            private static readonly int IdOffset    = Shader.PropertyToID("_Offset");
            private static readonly int IdStartArea = Shader.PropertyToID("_StartArea");
            private static readonly int IdEndArea   = Shader.PropertyToID("_EndArea");
            private static readonly int IdPower     = Shader.PropertyToID("_Power");
            private static readonly int IdEllipse   = Shader.PropertyToID("_EllipseDir");
            private static readonly int IdRoll      = Shader.PropertyToID("_RollAngle");

            public RadialBlurPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                // Mild downsample (the decoded radialBlurDownsample is a perf factor; the gather is wide so a
                // small divisor keeps the Circle centre crisp). Treat the authored value as a direct divisor,
                // clamped to /3 so the sharp centre never goes blocky.
                int div = Mathf.Clamp(RadialBlurRenderFeature.Downsample, 1, 3);
                desc.width  = Mathf.Max(1, desc.width  / div);
                desc.height = Mathf.Max(1, desc.height / div);
                RenderingUtils.ReAllocateIfNeeded(ref _scratch, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_RadialBlurScratch");
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;

                _mat.SetFloat(IdType,      RadialBlurRenderFeature.Type);
                _mat.SetVector(IdOffset,   RadialBlurRenderFeature.Offset);
                _mat.SetFloat(IdStartArea, RadialBlurRenderFeature.StartArea);
                _mat.SetFloat(IdEndArea,   RadialBlurRenderFeature.EndArea);
                _mat.SetFloat(IdPower,     RadialBlurRenderFeature.Power * RadialBlurRenderFeature.PowerScale);
                _mat.SetVector(IdEllipse,  RadialBlurRenderFeature.EllipseDir);
                _mat.SetFloat(IdRoll,      RadialBlurRenderFeature.RollAngle);

                var cmd = CommandBufferPool.Get("RadialBlur");
                // Gather radial/directional blur of the camera color -> scratch, then copy back.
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
