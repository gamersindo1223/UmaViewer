using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // 1:1 port of the game's DofDiffusionBloomOverlay bloom (FastBloom + PostBloom "BLOOM" Screen
    // composite). URP 14 / Unity 2022.3, non-RenderGraph (compatibility) path. Live-scoped: only
    // runs when Director enables it (Active) on a post-processing-enabled Game camera, so the model
    // viewer is unaffected. Authentic params live in static fields set by Director.SetupLivePostProcessing.
    // See decoded/LIVE_POST_AMBIENT_BODIES.md (BloomThreshold 0.925 / Intensity 8 / BlurSize 2 / Screen).
    public sealed class LiveBloomRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped config, driven by Director ----
        public static bool  Active    = false;
        public static float Threshold = 0.925f;   // DofDiffusionBloomOverlayParam.BloomThreshold
        public static float Intensity = 8.0f;      // BloomIntensity
        public static float BlurSize  = 2.0f;      // BloomBlurSize
        public static int   Iterations = 4;        // separable blur ping-pong count (glow spread)
        public static int   BlendMode = 0;         // 0 = Screen (BloomScreenBlendMode.Screen), 1 = Add
        public static Color Dimmer    = Color.white; // PostBloom_Rich _DimmerColor

        public static void Enable(float threshold, float intensity, float blurSize, int iterations, int blendMode, Color dimmer)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize;
            Iterations = iterations; BlendMode = blendMode; Dimmer = dimmer; Active = true;
        }
        public static void Disable() { Active = false; }

        [SerializeField] private Shader shader;
        private Material _material;
        private LiveBloomPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/LiveBloom");
            _material = (shader != null) ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new LiveBloomPass(_material)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            renderer.EnqueuePass(_pass);
        }

        // URP 14: capture the camera color RTHandle here (not in AddRenderPasses).
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        // -------------------------------------------------------------------------
        private sealed class LiveBloomPass : ScriptableRenderPass
        {
            private readonly Material _mat;
            private RTHandle _source;          // camera color (full res, HDR)
            private RTHandle _bloomA, _bloomB;  // quarter-res ping-pong
            private RTHandle _full;             // full-res composite scratch

            private static readonly int IdThreshold = Shader.PropertyToID("_Threshold");
            private static readonly int IdIntensity = Shader.PropertyToID("_Intensity");
            private static readonly int IdBlurSize  = Shader.PropertyToID("_BlurSize");
            private static readonly int IdBlendMode = Shader.PropertyToID("_BlendMode");
            private static readonly int IdDimmer    = Shader.PropertyToID("_DimmerColor");
            private static readonly int IdBloomTex  = Shader.PropertyToID("_BloomTex");

            public LiveBloomPass(Material mat) { _mat = mat; }
            public void SetSource(RTHandle src) { _source = src; }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var desc = renderingData.cameraData.cameraTargetDescriptor;
                desc.msaaSamples = 1;
                desc.depthBufferBits = 0;

                var full = desc;
                RenderingUtils.ReAllocateIfNeeded(ref _full, full, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomFull");

                desc.width  = Mathf.Max(1, desc.width  / 4);
                desc.height = Mathf.Max(1, desc.height / 4);
                RenderingUtils.ReAllocateIfNeeded(ref _bloomA, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomA");
                RenderingUtils.ReAllocateIfNeeded(ref _bloomB, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomB");
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_mat == null || _source == null || _source.rt == null) return;

                _mat.SetFloat(IdThreshold, LiveBloomRenderFeature.Threshold);
                _mat.SetFloat(IdIntensity, LiveBloomRenderFeature.Intensity);
                _mat.SetFloat(IdBlurSize,  LiveBloomRenderFeature.BlurSize);
                _mat.SetFloat(IdBlendMode, LiveBloomRenderFeature.BlendMode);
                _mat.SetColor(IdDimmer,    LiveBloomRenderFeature.Dimmer);

                var cmd = CommandBufferPool.Get("LiveBloom");

                // 1) DownSample + bright-pass threshold: camera color -> _bloomA (quarter res).
                Blitter.BlitCameraTexture(cmd, _source, _bloomA, _mat, 0);

                // 2) Separable Gaussian blur, ping-pong (BlurH reads _BloomTex, then BlurV).
                int iterations = Mathf.Clamp(LiveBloomRenderFeature.Iterations, 1, 8);
                for (int k = 0; k < iterations; k++)
                {
                    cmd.SetGlobalTexture(IdBloomTex, _bloomA);
                    Blitter.BlitCameraTexture(cmd, _bloomA, _bloomB, _mat, 1); // horizontal
                    cmd.SetGlobalTexture(IdBloomTex, _bloomB);
                    Blitter.BlitCameraTexture(cmd, _bloomB, _bloomA, _mat, 2); // vertical
                }

                // 3) Composite (Screen blend) over the scene: base=_source, bloom=_BloomTex -> _full.
                cmd.SetGlobalTexture(IdBloomTex, _bloomA);
                Blitter.BlitCameraTexture(cmd, _source, _full, _mat, 3);
                // 4) Copy result back into the camera color.
                Blitter.BlitCameraTexture(cmd, _full, _source);

                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _bloomA?.Release(); _bloomB?.Release(); _full?.Release();
                _bloomA = _bloomB = _full = null;
            }
        }
    }
}
