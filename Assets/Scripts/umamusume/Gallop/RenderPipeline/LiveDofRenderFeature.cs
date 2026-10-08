using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Pixel-space circle-of-confusion depth-of-field — replaces URP's Bokeh DepthOfField, which
    // cannot express the game's `maxCoC = blurSpread * screenHeight` (up to ~1890 px at 1080p).
    // Single-pass: compute CoC from depth, disc-blur by that radius. Live-scoped.
    //
    // Provenance:
    //   CalculateMaxCoc: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs:197 (RVA 0x4B931A0)
    //   PrepareDofParam: same file (RVA 0x4B98C40)
    //   Shader kernel:   _dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.{3,5}.txt
    public sealed class LiveDofRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped config, driven by Director.ApplyDOF ----
        public static bool Active = false;
        public static float FocusDistance = 10f;
        public static float MaxCoC = 0f;       // spread * screenHeight (pixels)
        public static float FocalSize = 30f;   // authored forcalSize (world units)
        public static float Smoothness = 0.5f; // authored dofSmoothness
        // 🔧 maps the authored maxCoC (up to ~1890 px = the whole screen height) onto a usable blur
        // radius. The game applies its CoC in a heavily DOWNSAMPLED buffer, so a large pixel CoC
        // there is a small texel radius; here we work at full res, so the scale is much smaller.
        // Calibrated so the background softens without destroying the frame (live-tunable).
        public static float RadiusScale = 0.02f;

        public static void Enable() { Active = true; }
        public static void Disable() { Active = false; }

        public static void SetParams(float focusDistance, float blurSpread, float focalSize,
            float smoothness, float nearClip, float farClip)
        {
            FocusDistance = focusDistance;
            MaxCoC = blurSpread * Screen.height;
            FocalSize = focalSize;
            Smoothness = smoothness;
            Active = true;
        }

        [SerializeField] private Shader shader;
        private Material _material;
        private LiveDofPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/LiveDof");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new LiveDofPass(_material)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            // Mutual exclusion with TiltShift (same guard as Director.ApplyDOF).
            if (TiltShiftRenderFeature.Active) return;
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            if (MultiCameraCompositeRenderFeature.IsInsetCamera(cam.camera)) return;
            if (cam.camera == MultiCameraCompositeRenderFeature.ShowcaseCamera) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        // -------------------------------------------------------------------------
        private sealed class LiveDofPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;
            private RTHandle _scratch;

            private static readonly int IdFocus = Shader.PropertyToID("_FocusDistance");
            private static readonly int IdMaxCoC = Shader.PropertyToID("_MaxCoC");
            private static readonly int IdFocalSize = Shader.PropertyToID("_FocalSize");
            private static readonly int IdSmoothness = Shader.PropertyToID("_Smoothness");
            private static readonly int IdRadiusScale = Shader.PropertyToID("_RadiusScale");

            public LiveDofPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;
                RenderingUtils.ReAllocateIfNeeded(ref _scratch, desc, FilterMode.Bilinear,
                    TextureWrapMode.Clamp, name: "_LiveDofScratch");
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;
                if (LiveDofRenderFeature.MaxCoC < 0.01f) return; // no blur authored this frame

                _mat.SetFloat(IdFocus, LiveDofRenderFeature.FocusDistance);
                _mat.SetFloat(IdMaxCoC, LiveDofRenderFeature.MaxCoC);
                _mat.SetFloat(IdFocalSize, LiveDofRenderFeature.FocalSize);
                _mat.SetFloat(IdSmoothness, LiveDofRenderFeature.Smoothness);
                _mat.SetFloat(IdRadiusScale, LiveDofRenderFeature.RadiusScale);

                var cmd = CommandBufferPool.Get("LiveDof");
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
