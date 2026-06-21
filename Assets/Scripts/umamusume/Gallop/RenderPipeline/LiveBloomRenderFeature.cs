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
        // HDR lift the blink-light system applies to its driven colour so the LDR palette (1083 bulbs peak
        // ~0.44) crosses this bloom's bright-pass threshold and the bulbs GLOW (decoded/BULB_GLOW_FIX.md
        // FIX B). TUNING, not authentic — config-driven via live_bloom_config.json (blinkEmissionGain), read
        // by Gallop.Live.BlinkLightController. 1.0 = no lift (pre-live default).
        public static float BlinkEmissionGain = 1.0f;

        // Global multiplier on the bloom intensity before it reaches the shader. RETIRED 2026-06-21: the bloom
        // is now a VERBATIM FastBloom port from the decoded dxasm (single V+H pass, authentic kernel/offsets +
        // simple bright-pass), which stays CONTAINED at the authentic intensity — so this no longer needs to
        // down-scale (the old 0.35 was an adaptation for the over-blooming hand-reconstruction, which dimmed the
        // wides). 1.0 = authentic. Kept as a live tuning knob only; do NOT lower it to chase containment (fix the
        // shader instead). See LiveBloom.shader header.
        public static float IntensityScale = 1.0f;

        public static void Enable(float threshold, float intensity, float blurSize, int iterations, int blendMode, Color dimmer)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize;
            Iterations = iterations; BlendMode = blendMode; Dimmer = dimmer; Active = true;
        }
        public static void Disable() { Active = false; }

        // Per-frame override from the decoded postEffectBloomDiffusionKeys timeline track (animated
        // bloom). Only touches the authored params; Iterations (a reconstruction tuning value) and
        // Active are left as set by EnableFromConfig. When a song's track is empty/disabled this is
        // never called, so the static config values persist.
        public static void SetParams(float threshold, float intensity, float blurSize, int blendMode)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize; BlendMode = blendMode;
        }

        // Data-driven enable: load the bloom params from the DECODED game data
        // (StreamingAssets/live_bloom_config.json, emitted by decoded/MaybeUseful/emit_bloom_config.py
        // from the game's DofDiffusionBloomOverlayParam) instead of hardcoded literals. The bundled
        // Config defaults are only a fallback if the file is missing/corrupt.
        [System.Serializable]
        public class Config
        {
            public float threshold = 0.925f; // authentic (DofDiffusionBloomOverlayParam.BloomThreshold)
            public float intensity = 8.0f;    // authentic (BloomIntensity)
            public float blurSize  = 2.0f;    // authentic (BloomBlurSize)
            public int   blendMode = 0;       // authentic (BloomScreenBlendMode: 0=Screen,1=Add)
            public float dofWeight = 1.0f;    // authentic (BloomDofWeight; bloom-only path ignores it)
            public int   iterations = 2;      // tuning (reconstruction; game blur shader is compiled)
            public float blinkEmissionGain = 1.0f; // 1.0 = authentic (no lift). >1 over-blooms; non-authentic.
        }

        public const string ConfigFileName = "live_bloom_config.json";

        public static void EnableFromConfig()
        {
            Config c = null;
            try
            {
                string path = System.IO.Path.Combine(Application.streamingAssetsPath, ConfigFileName);
                if (System.IO.File.Exists(path))
                {
                    c = JsonUtility.FromJson<Config>(System.IO.File.ReadAllText(path));
                }
                else
                {
                    Debug.LogWarning($"[LiveBloom] {ConfigFileName} not found in StreamingAssets; using decoded fallback defaults.");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[LiveBloom] config load failed ({e.Message}); using decoded fallback defaults.");
            }
            if (c == null) c = new Config();
            Enable(c.threshold, c.intensity, c.blurSize, c.iterations, c.blendMode, Color.white);
            BlinkEmissionGain = c.blinkEmissionGain;
        }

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
                // Authentic intensity, no down-scale: the verbatim FastBloom (single V+H, dxasm kernel) stays
                // contained at the true intensity, so the old IntensityScale hack is retired (kept at 1.0).
                _mat.SetFloat(IdIntensity, LiveBloomRenderFeature.Intensity * LiveBloomRenderFeature.IntensityScale);
                _mat.SetFloat(IdBlurSize,  LiveBloomRenderFeature.BlurSize);
                _mat.SetFloat(IdBlendMode, LiveBloomRenderFeature.BlendMode);
                _mat.SetColor(IdDimmer,    LiveBloomRenderFeature.Dimmer);

                var cmd = CommandBufferPool.Get("LiveBloom");

                // Verbatim FastBloom pass chain (decoded dxasm): DownSample+bright-pass -> BlurVertical ->
                // BlurHorizontal -> Screen composite. ONE V+H iteration (the game's pass chain) -> the bloom
                // stays CONTAINED at the authentic intensity (no ping-pong over-spread, no IntensityScale hack).
                // 1) Prefilter / DownSample (pass 0): camera color -> _bloomA (quarter res).
                Blitter.BlitCameraTexture(cmd, _source, _bloomA, _mat, 0);
                // 2) BlurVertical (pass 1): _bloomA -> _bloomB.
                cmd.SetGlobalTexture(IdBloomTex, _bloomA);
                Blitter.BlitCameraTexture(cmd, _bloomA, _bloomB, _mat, 1);
                // 3) BlurHorizontal (pass 2): _bloomB -> _bloomA.
                cmd.SetGlobalTexture(IdBloomTex, _bloomB);
                Blitter.BlitCameraTexture(cmd, _bloomB, _bloomA, _mat, 2);
                // 4) Composite (Screen, pass 3): bloom=_BloomTex over the scene -> _full -> camera color.
                cmd.SetGlobalTexture(IdBloomTex, _bloomA);
                Blitter.BlitCameraTexture(cmd, _source, _full, _mat, 3);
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
