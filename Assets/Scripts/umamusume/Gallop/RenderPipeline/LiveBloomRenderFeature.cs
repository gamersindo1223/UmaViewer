using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // 1:1 reconstruction of the game's live glow (Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich, the
    // Diffusion+Bloom path of DofDiffusionBloomOverlay). URP 14 / Unity 2022.3, non-RenderGraph path.
    // Live-scoped: only runs when Director enables it (Active) on a post-processing-enabled Game camera.
    // TWO blurred layers screen-composited over the scene (verified from the decoded DXBC + 1083 .cutt
    // track — see LiveBloom.shader header + scratchpad/step0_bloom_groundtruth.md):
    //   BLOOM     — tight bright-pass (threshold ~0.8), blur 3-4, ×intensity(10).
    //   DIFFUSION — wide soft glow (low threshold ~0.15), blur 1-5.1 — the atmospheric look UmaViewer lacked.
    // Params are pushed by Director.SetupLivePostProcessing (static config) and animated by the timeline
    // (LiveTimelineControl.AlterUpdate_PostEffectBloomDiffusion -> SetParams).
    public sealed class LiveBloomRenderFeature : ScriptableRendererFeature
    {
        // ---- live-scoped config, driven by Director / timeline ----
        public static bool  Active    = false;
        // BLOOM layer (authentic 1083 track: threshold 0.79-0.85 / intensity 10 / BloomBlurSize 3-4)
        public static float Threshold = 0.85f;     // BloomThreshold
        public static float Intensity = 10.0f;     // BloomIntensity
        public static float BlurSize  = 3.0f;      // BloomBlurSize
        public static int   BlendMode = 0;         // 0 = Screen (BloomScreenBlendMode, 1083), 1 = Add
        // DIFFUSION layer (authentic 1083 track: diffusionThreshold 0.10-0.20 / diffusionBlurSize 1-5.1)
        public static float DiffThreshold = 0.15f; // DiffusionThreshold
        public static float DiffBlurSize  = 3.0f;  // DiffusionBlurSize
        public static float DiffBright    = 1.0f;  // DiffusionBright   (colour op; 1 = identity)
        public static float DiffSat       = 1.0f;  // DiffusionSaturation
        public static float DiffContrast  = 1.0f;  // DiffusionContrast
        public static float BloomDofWeight = 1.0f; // BloomDofWeight (1083 = 1.0; reserved for the DOF-weighted path)

        // DECODED 2026-10-11: the game runs ONE horizontal+vertical gaussian pair per layer
        // (POST_SHADER_HANDOFF.md:33-35 — "single VERTICALGAUSS->HORIZONGAUSS pair ... No ping-pong
        // iterations"); the 2 here was reconstruction tuning and doubled the blur extent again on top of
        // the step-unit fix in LiveBloom.shader. 1 = the game.
        public static int   Iterations = 1;
        public static Color Dimmer    = Color.white; // PostDiffusionBloom_Rich final ×_DimmerColor

        // HDR lift the blink-light system applies to its driven colour so the LDR bulb palette crosses the
        // bloom threshold and the bulbs GLOW (decoded/BULB_GLOW_FIX.md FIX B). Config-driven (blinkEmissionGain).
        public static float BlinkEmissionGain = 1.0f;

        // Per-key enable flags (decoded ATTR_ENABLE_BLOOM=0x20000 / ATTR_ENABLE_DIFFUSION=0x10000).
        // Set by AlterUpdate_PostEffectBloomDiffusion from the key's attribute mask; the render pass
        // skips the disabled layer. Default true = both on (pre-track fallback).
        // Provenance: decoded_windows/LiveTimeline/LiveTimelineKeyPostEffectBloomDiffusionData.cs:25-57.
        public static bool BloomEnabled = true;
        public static bool DiffusionEnabled = true;

        // IntensityScale 1.0: the authentic BloomIntensity (10) is now used 1:1; the over-bloom band-aid is gone.
        public static float IntensityScale = 1.0f;

        // Reconstruction scale mapping the authentic glow magnitude (intensity 10 : diffusion 1) onto our
        // ~LDR screen composite. The game's bright-pass NORMALIZATION is compiled and its scene is more HDR
        // (stronger emissive) so a literal ×intensity over-blooms here. ONE documented knob, CALIBRATED to the
        // official D:/ppap/frames (wide stage + emoji close-up): 0.06 keeps characters crisp/opaque with a
        // contained festival glow + soft diffusion veil. The authentic RELATIVE animation (threshold/blur/
        // intensity ratios from the track) is fully preserved — only the absolute glow magnitude is mapped.
        // SPLIT 2026-06-23 (was one GlowScale 0.06): the official frames pop bright sources to white cores
        // everywhere (luma>0.85 = 6-23% of pixels) — UmaViewer had ~0% (no pop). The tight bloom is gated by
        // its 0.85 extraction threshold, so BloomScale can be HIGH to pop LEDs/lanterns WITHOUT lifting
        // midtones; DiffScale stays LOW so the wide diffusion is only a subtle shadow-fill. Both calibrated to
        // D:/ppap/frames (runtime-tunable statics).
        // Calibrated to D:/ppap/frames: 0.08 (bloom) emphasises the tight source halos slightly over the prior
        // single 0.06, while 0.04 (diffusion) REDUCES the wide veil so the dancers read crisper. Higher bloom
        // (0.35) WASHES (UmaViewer's scene is ~LDR, so raising bloom floods rather than popping sources to white
        // cores like the official's HDR frames — the genuine highlight-pop gap needs HDR source emission, not
        // bloom). These contained values match the festival look without washing; runtime-tunable.
        public static float BloomScale = 0.09f;
        public static float DiffScale  = 0.04f;
        // The bloom bright-pass threshold is floored at this so the tight bloom catches ONLY the HDR light
        // sources (LED sprites + globes driven >1) and not the LDR characters — pops sources without washing
        // dancers. ~1.0 = the LDR/HDR boundary. Calibrated to D:/ppap/frames; runtime-tunable.
        public static float BloomHdrFloor = 1.0f;

        // Scene<->bloom blend weights for the authentic composite (PostBloom_Rich ps_4_0: screen the bloom onto
        // the scene, then lerp by a mask). Replaces the scene²-gated screen, which could only lift already-bright
        // pixels and therefore left midtones dark/washed. 1 = full screen blend of that layer.
        public static float BloomBlend = 1.0f;
        public static float DiffBlend  = 1.0f;

        // The COMPOSITE's subtractive gate `max(screenForm - T, 0)` (PostDiffusionBloom_Rich program 3,
        // cb0[151].w). DECODED CORRECTION 2026-10-11: this is NOT the bloom threshold. cb0[151].xyz is
        // filled from the DOF parameter block (v77 = *(param+16..32) in OnRenderImageDiffusionDofBloom),
        // and the observed game behaviour — lantern/sky halos at ~0.4 luma over the dark sky — is
        // mathematically impossible with a max-gate at 0.8: `max(c, screenForm - T)` can never ADD light
        // below T. Measured in-engine 2026-10-11: with the gate at 0.8/0.3, sweeping BloomScale 0.09→0.6
        // changed NOTHING (identical halo profiles, scene mean pinned); the halo only appears with the
        // gate open. 0 = the gate is a no-op (the screen term always applies). Keep tunable.
        public static float GateThreshold = 0f;

        // PostFilm vignettes — DECODED (PostBlit_Rich program 49). Each layer LERPS the frame toward its
        // authored colour by (filmPower * gradient alpha); "VignetteAdd" is NOT an additive term. Up to
        // two VignetteAdd/Lerp layers (A, B) plus one VignetteMul layer, each with its own authored
        // postFilmOffsetParam.y (the gradient's anchor). rgb = colour0, a = filmPower. See the shader.
        public static Color   PostVigAdd    = new Color(0, 0, 0, 0);
        public static Color   PostVigAdd2   = new Color(0, 0, 0, 0);
        public static Color   PostVigMul    = new Color(1, 1, 1, 0);
        // (offsetY_A, offsetY_B, offsetY_Mul, unused)
        public static Vector4 PostVigParam  = new Vector4(0.8f, 0.8f, 0.8f, 0f);
        // MEASURED (2026-10-04): at 1.0 this additive band was the dominant cause of the "not vibrant /
        // not colourful" complaint. On the character-free stage band it pushed saturation -15.6 and
        // brightness +21.9 versus the reference; reducing it recovers saturation to -1.3 and brightness to
        // +4.8. The band colour is cool-blue (0.406,0.426,0.549) and the mask covers most of the frame, so a
        // full-strength add washes the whole image. The game's own vignette is a much tighter top/bottom band;
        // our reconstruction over-applies it. Kept low rather than removed so the authentic warm band survives
        // at the frame edges. Calibrate with tools/band.py against a same-performance reference.
        public static float   PostVigStrength = 0.15f;

        public static void Enable(float threshold, float intensity, float blurSize, int iterations, int blendMode, Color dimmer)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize;
            Iterations = iterations; BlendMode = blendMode; Dimmer = dimmer; Active = true;
        }
        public static void Disable() { Active = false; }

        // Per-frame override from the decoded postEffectBloomDiffusionKeys timeline track (animated bloom +
        // diffusion). Drives BOTH layers. Iterations + Active are left as set by EnableFromConfig.
        public static void SetParams(float threshold, float intensity, float blurSize, int blendMode,
            float diffThreshold, float diffBlurSize, float diffBright, float diffSat, float diffContrast, float bloomDofWeight,
            bool bloomEnabled, bool diffusionEnabled)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize; BlendMode = blendMode;
            DiffThreshold = diffThreshold; DiffBlurSize = diffBlurSize;
            DiffBright = diffBright; DiffSat = diffSat; DiffContrast = diffContrast; BloomDofWeight = bloomDofWeight;
            BloomEnabled = bloomEnabled; DiffusionEnabled = diffusionEnabled;
        }

        // Data-driven enable: load the pre-track fallback params from the DECODED game data
        // (StreamingAssets/live_bloom_config.json). The animated track takes over once it starts.
        [System.Serializable]
        public class Config
        {
            public float threshold = 0.85f;       // BloomThreshold
            public float intensity = 10.0f;       // BloomIntensity
            public float blurSize  = 3.0f;        // BloomBlurSize
            public int   blendMode = 0;           // BloomScreenBlendMode: 0=Screen,1=Add
            public float dofWeight = 1.0f;        // BloomDofWeight
            public int   iterations = 2;          // separable blur ping-pong count
            public float blinkEmissionGain = 1.0f;
            // diffusion fallback (dominant 1083 values; the track animates these)
            public float diffThreshold = 0.15f;   // DiffusionThreshold
            public float diffBlurSize  = 3.0f;    // DiffusionBlurSize
            public float diffBright    = 1.0f;    // DiffusionBright
            public float diffSat       = 1.0f;    // DiffusionSaturation
            public float diffContrast  = 1.0f;    // DiffusionContrast
            // ---- reconstruction scales (NOT authored data) ----
            // These live in the config so they are re-applied on EVERY live load. They used to be bare
            // statics that nothing reset: a value written during a runtime sweep persisted indefinitely
            // and silently contaminated later captures (a `mean 78.8` reading at t=56.338 could not be
            // reproduced on a clean reload — it was a swept DiffScale still in effect). Keeping them here
            // makes the effective configuration observable and reloadable.
            public float bloomScale = 0.09f;      // BloomScale
            public float diffScale  = 0.04f;      // DiffScale
            public float bloomHdrFloor = 1.0f;    // BloomHdrFloor
            public float postVigStrength = 0.15f; // PostVigStrength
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
            BloomEnabled = true; DiffusionEnabled = true;
            DiffThreshold = c.diffThreshold; DiffBlurSize = c.diffBlurSize;
            DiffBright = c.diffBright; DiffSat = c.diffSat; DiffContrast = c.diffContrast;
            BloomDofWeight = c.dofWeight;
            BlinkEmissionGain = c.blinkEmissionGain;
            // Re-apply the reconstruction scales so a swept value can never survive into a new live.
            BloomScale     = c.bloomScale;
            DiffScale      = c.diffScale;
            BloomHdrFloor  = c.bloomHdrFloor;
            PostVigStrength = c.postVigStrength;
        }

        [SerializeField] private Shader shader;
        // THREE material instances (same shader): one per independent uniform set. Material.SetFloat is
        // CPU-immediate and NOT recorded into the CommandBuffer — every blit inside one Execute therefore
        // reads the material's FINAL uniform state. With a single shared material the bloom prefilter
        // executed with the diffusion threshold (and vice-versa), and zeroing a disabled layer clobbered
        // the composite gate threshold. Separate materials give each stage its own last-write-wins state
        // (found + fixed 2026-10-08 while chasing the uniform-black frame at t=55.0).
        private Material _bloomMat, _diffMat, _compMat;
        private LiveBloomPass _pass;

        public override void Create()
        {
            if (shader == null) shader = Shader.Find("Hidden/Gallop/LiveBloom");
            if (shader != null)
            {
                _bloomMat = CoreUtils.CreateEngineMaterial(shader);
                _diffMat  = CoreUtils.CreateEngineMaterial(shader);
                _compMat  = CoreUtils.CreateEngineMaterial(shader);
            }
            _pass = new LiveBloomPass(_bloomMat, _diffMat, _compMat)
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _compMat == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            renderer.EnqueuePass(_pass);
        }

        // URP 14: capture the camera color RTHandle here (not in AddRenderPasses).
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _compMat == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game || !cam.postProcessEnabled) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_bloomMat);
            CoreUtils.Destroy(_diffMat);
            CoreUtils.Destroy(_compMat);
        }

        // -------------------------------------------------------------------------
        private sealed class LiveBloomPass : ScriptableRenderPass
        {
            private readonly Material _bloomMat, _diffMat, _compMat;
            private RTHandle _source;            // camera color (full res, HDR)
            private RTHandle _bloomA, _bloomB;   // quarter-res ping-pong (BLOOM layer)
            private RTHandle _diffA, _diffB;     // quarter-res ping-pong (DIFFUSION layer)
            private RTHandle _full;              // full-res composite scratch

            private static readonly int IdThreshold = Shader.PropertyToID("_Threshold");
            private static readonly int IdIntensity = Shader.PropertyToID("_Intensity");
            private static readonly int IdBlurSize  = Shader.PropertyToID("_BlurSize");
            private static readonly int IdBlendMode = Shader.PropertyToID("_BlendMode");
            private static readonly int IdDimmer    = Shader.PropertyToID("_DimmerColor");
            private static readonly int IdBloomTex  = Shader.PropertyToID("_BloomTex");
            private static readonly int IdDiffTex   = Shader.PropertyToID("_DiffTex");
            private static readonly int IdBlurSrc   = Shader.PropertyToID("_BlurSrc");
            private static readonly int IdDiffBright   = Shader.PropertyToID("_DiffBright");
            private static readonly int IdDiffSat      = Shader.PropertyToID("_DiffSat");
            private static readonly int IdDiffContrast = Shader.PropertyToID("_DiffContrast");
            private static readonly int IdBloomScale   = Shader.PropertyToID("_BloomScale");
            private static readonly int IdDiffScale    = Shader.PropertyToID("_DiffScale");
            private static readonly int IdBloomBlend   = Shader.PropertyToID("_BloomBlend");
            private static readonly int IdDiffBlend    = Shader.PropertyToID("_DiffBlend");
            private static readonly int IdPostVigAdd   = Shader.PropertyToID("_PostVigAdd");
            private static readonly int IdPostVigAdd2  = Shader.PropertyToID("_PostVigAdd2");
            private static readonly int IdPostVigMul   = Shader.PropertyToID("_PostVigMul");
            private static readonly int IdPostVigParam = Shader.PropertyToID("_PostVigParam");

            public LiveBloomPass(Material bloomMat, Material diffMat, Material compMat)
            {
                _bloomMat = bloomMat; _diffMat = diffMat; _compMat = compMat;
            }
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
                RenderingUtils.ReAllocateIfNeeded(ref _diffA,  desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveDiffA");
                RenderingUtils.ReAllocateIfNeeded(ref _diffB,  desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveDiffB");
            }

            // Extract (prefilter at the given threshold) -> blur ping-pong. Result ends in `a`.
            // `mat` is that layer's own material (see the Create() comment: a shared material would let the
            // LAST SetFloat win for every blit in the frame).
            //
            // `srcTexId` is the texture name the BLUR passes sample. The bloom and diffusion chains must
            // use DIFFERENT names (_BloomTex vs _DiffTex): the blur shader reads _BloomTex, so running the
            // diffusion chain through _BloomTex made both chains fight over one global and the composite
            // ended up reading a stale/mixed layer (measured: bloom "darkening" the frame by 36 luma).
            private void BuildLayer(CommandBuffer cmd, Material mat, RTHandle a, RTHandle b,
                int srcTexId, float threshold, float blurSize, int iterations)
            {
                mat.SetFloat(IdThreshold, threshold);
                mat.SetFloat(IdBlurSize,  blurSize);
                Blitter.BlitCameraTexture(cmd, _source, a, mat, 0); // prefilter (downsample + bright-pass)
                for (int k = 0; k < iterations; k++)
                {
                    // The blur shader samples _BlurSrc; point it at the current source each hop. The
                    // per-layer name (srcTexId) is what the COMPOSITE reads later, so keep it bound to
                    // the layer's final texture as well.
                    cmd.SetGlobalTexture(IdBlurSrc, a);
                    cmd.SetGlobalTexture(srcTexId,  a);
                    Blitter.BlitCameraTexture(cmd, a, b, mat, 1); // horizontal
                    cmd.SetGlobalTexture(IdBlurSrc, b);
                    cmd.SetGlobalTexture(srcTexId,  b);
                    Blitter.BlitCameraTexture(cmd, b, a, mat, 2); // vertical
                }
            }

            // Write an all-zero layer (see the Execute comment: a disabled layer's texture must still
            // hold 0, because the composite always samples it).
            private void ZeroLayer(CommandBuffer cmd, Material mat, RTHandle a)
            {
                mat.SetFloat(IdThreshold, 1e9f);   // max(c - 1e9, 0) == 0
                mat.SetFloat(IdBlurSize,  1f);
                Blitter.BlitCameraTexture(cmd, _source, a, mat, 0);
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_compMat == null || _source == null || _source.rt == null) return;

                int iterations = Mathf.Clamp(LiveBloomRenderFeature.Iterations, 1, 8);
                var cmd = CommandBufferPool.Get("LiveBloom");

                // 1) BLOOM layer (tight) and 2) DIFFUSION layer (wide) — each: prefilter at its threshold + blur.
                // Skipped entirely when the per-key attribute mask disables them (decoded
                // ATTR_ENABLE_BLOOM=0x20000 / ATTR_ENABLE_DIFFUSION=0x10000).
                if (LiveBloomRenderFeature.BloomEnabled)
                {
                    // LITERAL bright-pass: the authored threshold on the HDR buffer, verbatim. The old
                    // `max(Threshold, BloomHdrFloor=1.0)` clamp was a reconstruction fudge (ppap-era) that
                    // locked the prefilter above the LDR character highlights; the game bright-passes its
                    // HDR scene at 0.85 directly and so do we now (the blink/LED emissives are 2-4 HDR).
                    float bloomThr = LiveBloomRenderFeature.Threshold;
                    BuildLayer(cmd, _bloomMat, _bloomA, _bloomB, IdBloomTex, bloomThr, LiveBloomRenderFeature.BlurSize, iterations);
                }
                if (LiveBloomRenderFeature.DiffusionEnabled)
                {
                    BuildLayer(cmd, _diffMat, _diffA, _diffB, IdDiffTex, LiveBloomRenderFeature.DiffThreshold, LiveBloomRenderFeature.DiffBlurSize, iterations);
                }

                // A DISABLED layer must still be written, because the composite samples both layer
                // textures unconditionally. An allocated-but-never-blitted RTHandle holds garbage,
                // and garbage in the diffusion term blacked the whole frame (observed t=55.0, where
                // the authored key clears ATTR_ENABLE_DIFFUSION: rendered mean 3.0 vs 133.6 with the
                // layer zeroed). Zero it by running the prefilter at an unreachable threshold:
                // max(c - 1e9, 0) == 0 for every pixel.
                if (!LiveBloomRenderFeature.BloomEnabled) ZeroLayer(cmd, _bloomMat, _bloomA);
                if (!LiveBloomRenderFeature.DiffusionEnabled) ZeroLayer(cmd, _diffMat, _diffA);

                // 3) Composite both layers over the scene + diffusion colour operator. All of these go on
                // the COMPOSITE material only — the layer materials keep their own threshold/blur values.
                // The layers enter the composite RAW (see LiveBloom.shader): program 3 has no scale on
                // t1/t2, so _Intensity/_BloomScale/_DiffScale are RETIRED (multiplier 1) — the game's
                // magnitudes come from its HDR bright-pass, and the port's emissives are HDR too.
                _compMat.SetFloat(IdIntensity,   1f);
                _compMat.SetFloat(IdBlendMode,   LiveBloomRenderFeature.BlendMode);
                // The composite's gate T = cb0[151].w is NOT the bloom threshold (see the GateThreshold
                // decode note): the earlier mapping "T = authored BloomThreshold" was refuted 2026-10-11 —
                // with T=0.8/0.3 the max-gate could not add light below T and BloomScale sweeps were a
                // no-op, while the game halos mid-bright lanterns over dark sky. The "+53 luma" t=56.338
                // measurement that motivated the old mapping came from the same invalidated session as
                // the retracted t=138 claim (see not_working.md).
                _compMat.SetFloat(IdThreshold,   LiveBloomRenderFeature.GateThreshold);
                _compMat.SetColor(IdDimmer,      LiveBloomRenderFeature.Dimmer);
                _compMat.SetFloat(IdDiffBright,   LiveBloomRenderFeature.DiffBright);
                _compMat.SetFloat(IdDiffSat,      LiveBloomRenderFeature.DiffSat);
                _compMat.SetFloat(IdDiffContrast, LiveBloomRenderFeature.DiffContrast);
                _compMat.SetFloat(IdBloomScale,   1f);  // RETIRED (raw layer, see above)
                _compMat.SetFloat(IdDiffScale,    1f);  // RETIRED (raw layer, see above)
                _compMat.SetFloat(IdBloomBlend,   LiveBloomRenderFeature.BloomBlend);
                _compMat.SetFloat(IdDiffBlend,    LiveBloomRenderFeature.DiffBlend);
                // PostFilm vignettes: the authored power goes in the alpha of each layer (the shader lerps
                // by power*alpha). PostVigStrength is retired as a magnitude fudge — the decoded math needs
                // no re-scaling — but is kept as a global trim so an over-tint can still be dialled back.
                float vs = LiveBloomRenderFeature.PostVigStrength;
                Color va  = LiveBloomRenderFeature.PostVigAdd;
                Color va2 = LiveBloomRenderFeature.PostVigAdd2;
                Color vm  = LiveBloomRenderFeature.PostVigMul;
                _compMat.SetColor(IdPostVigAdd,  new Color(va.r,  va.g,  va.b,  va.a  * vs));
                _compMat.SetColor(IdPostVigAdd2, new Color(va2.r, va2.g, va2.b, va2.a * vs));
                _compMat.SetColor(IdPostVigMul,  new Color(vm.r,  vm.g,  vm.b,  vm.a  * vs));
                _compMat.SetVector(IdPostVigParam, LiveBloomRenderFeature.PostVigParam);
                cmd.SetGlobalTexture(IdBloomTex, _bloomA);
                cmd.SetGlobalTexture(IdDiffTex,  _diffA);
                Blitter.BlitCameraTexture(cmd, _source, _full, _compMat, 3);
                // 4) Copy result back into the camera color.
                Blitter.BlitCameraTexture(cmd, _full, _source);

                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                CommandBufferPool.Release(cmd);
            }

            public void Dispose()
            {
                _bloomA?.Release(); _bloomB?.Release(); _diffA?.Release(); _diffB?.Release(); _full?.Release();
                _bloomA = _bloomB = _diffA = _diffB = _full = null;
            }
        }
    }
}
