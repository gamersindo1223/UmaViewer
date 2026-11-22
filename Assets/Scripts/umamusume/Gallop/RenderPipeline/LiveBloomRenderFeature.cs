using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // WindowsApp/dump_windows.cs: types 28367/28368 (unboxed Parameter offsets subtract 0x10).
    // Exact UTF-8 get_body.py body SHA256, from WindowsApp/GameAssembly_rebased_fresh.dll.c:
    // CreateBloomTexture 0x4B932E0: 3d1efd003649e8f9b5e51d4adf44a5dda8173e554fb727c9ff15ed878e9ff41b
    // DiffusionFastBloom 0x4B96290: 97f4e752309d9462e990b02d0151a376470bf57a05b4000ac1f55a1df11db0d9
    // Only the non-DOF, base-quarter-resolution path is implemented. The quality-dependent extra
    // halving is NOT selected until the game's actual quality settings are available. No HDR inference.
    public sealed class LiveBloomRenderFeature : ScriptableRendererFeature
    {
        // Existing pre-track fallbacks; config/timeline values remain authoritative.
        public static bool Active = false;
        public static float Threshold = 0.85f;
        public static float Intensity = 10.0f;
        public static float BlurSize = 3.0f;
        public static int BlendMode = 0; // Native: 0 => screen, otherwise add.
        public static float DiffThreshold = 0.15f;
        public static float DiffBlurSize = 3.0f;
        public static float DiffBright = 1.0f;
        public static float DiffSat = 1.0f;
        public static float DiffContrast = 1.0f;
        public static float BloomDofWeight = 1.0f; // Also used by NON-DOF bloom.
        public static bool BloomEnabled = true;
        public static bool DiffusionEnabled = true;
        public static Color Dimmer = Color.white;
        public static float BlinkEmissionGain = 1.0f; // External lighting API; not a post-fx multiplier.

        // Compatibility-only fields: retained for callers/config round-tripping, NEVER read by rendering.
        [System.Obsolete("Ignored: native bloom/diffusion each use one blur pair.")]
        public static int Iterations = 1;
        [System.Obsolete("Ignored: native BloomIntensity is applied in the bloom chain.")]
        public static float IntensityScale = 1.0f, BloomScale = 0.09f, DiffScale = 0.04f, BloomHdrFloor = 1.0f;
        [System.Obsolete("Ignored: native bindings are BloomDofWeight, BlendMode and DiffThreshold.")]
        public static float BloomBlend = 1.0f, DiffBlend = 1.0f, GateThreshold = 0f;

        // Legacy UI PostFilm/Dimmer compatibility transform. Its math/order/trim are UNVERIFIED and
        // intentionally unchanged here; they are not evidence for native post-fx fidelity.
        public static Color PostVigAdd = new Color(0, 0, 0, 0);
        public static Color PostVigAdd2 = new Color(0, 0, 0, 0);
        public static Color PostVigMul = new Color(1, 1, 1, 0);
        public static Vector4 PostVigParam = new Vector4(0.8f, 0.8f, 0.8f, 0f);
        public static float PostVigStrength = 0.15f;

        public static void Enable(float threshold, float intensity, float blurSize, int iterations, int blendMode, Color dimmer)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize;
#pragma warning disable CS0618 // Preserve the public legacy value, not its old rendering behavior.
            Iterations = iterations;
#pragma warning restore CS0618
            BlendMode = blendMode; Dimmer = dimmer; Active = true;
        }

        public static void Disable() { Active = false; LiveFilmLayer.Clear(); }

        public static void SetParams(float threshold, float intensity, float blurSize, int blendMode,
            float diffThreshold, float diffBlurSize, float diffBright, float diffSat, float diffContrast, float bloomDofWeight,
            bool bloomEnabled, bool diffusionEnabled)
        {
            Threshold = threshold; Intensity = intensity; BlurSize = blurSize; BlendMode = blendMode;
            DiffThreshold = diffThreshold; DiffBlurSize = diffBlurSize;
            DiffBright = diffBright; DiffSat = diffSat; DiffContrast = diffContrast; BloomDofWeight = bloomDofWeight;
            BloomEnabled = bloomEnabled; DiffusionEnabled = diffusionEnabled;
        }

        [System.Serializable]
        public class Config
        {
            public float threshold = 0.85f, intensity = 10.0f, blurSize = 3.0f;
            public int blendMode = 0;
            public float dofWeight = 1.0f, blinkEmissionGain = 1.0f;
            public float diffThreshold = 0.15f, diffBlurSize = 3.0f;
            public float diffBright = 1.0f, diffSat = 1.0f, diffContrast = 1.0f;
            // Stale JSON fields accepted for compatibility, not used by the native chain.
            public int iterations = 2;
            public float bloomScale = 0.09f, diffScale = 0.04f, bloomHdrFloor = 1.0f;
            public float postVigStrength = 0.15f; // Still used by the unverified legacy PostFilm transform.
        }

        public const string ConfigFileName = "live_bloom_config.json";

        public static void EnableFromConfig()
        {
            LiveFilmLayer.Clear();
            Config c = null;
            try
            {
                string path = System.IO.Path.Combine(Application.streamingAssetsPath, ConfigFileName);
                if (System.IO.File.Exists(path))
                    c = JsonUtility.FromJson<Config>(System.IO.File.ReadAllText(path));
                else
                    Debug.LogWarning($"[LiveBloom] {ConfigFileName} not found; using existing pre-track fallbacks.");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[LiveBloom] config load failed ({e.Message}); using existing pre-track fallbacks.");
            }
            if (c == null) c = new Config();
            Enable(c.threshold, c.intensity, c.blurSize, c.iterations, c.blendMode, Color.white);
            BloomEnabled = true; DiffusionEnabled = true;
            DiffThreshold = c.diffThreshold; DiffBlurSize = c.diffBlurSize;
            DiffBright = c.diffBright; DiffSat = c.diffSat; DiffContrast = c.diffContrast;
            BloomDofWeight = c.dofWeight; BlinkEmissionGain = c.blinkEmissionGain;
#pragma warning disable CS0618 // Deserialize legacy values for API compatibility only.
            BloomScale = c.bloomScale; DiffScale = c.diffScale; BloomHdrFloor = c.bloomHdrFloor;
#pragma warning restore CS0618
            PostVigStrength = c.postVigStrength;
        }

        // Shader pass indices are a port contract, NOT native shader blob indices.
        public enum NativePass
        {
            BloomDownsample, BloomVertical, BloomHorizontal, DiffusionX, DiffusionY,
            CompositeBloom, CompositeDiffusionBloom, PostFilmOnly, ColorVignette
        }

        // Pure helpers: no live/editor state or quality guesses. Exposed for parameter/GPU tests.
        public static class NativeParameters
        {
            public static NativePass CompositePass(bool bloom, bool diffusion)
            {
                // DecideDrawType 0x4B9C8B0: without DOF, !bloom selects None/Overlay even if diffusion is on.
                return !bloom ? NativePass.PostFilmOnly : diffusion ? NativePass.CompositeDiffusionBloom : NativePass.CompositeBloom;
            }

            public static Vector4 Bloom(int width, int height, float spread, float threshold, float intensity)
            {
                // 0x4B932E0: _Parameter.xy normalized against a 512-high reference, not RT texels.
                float aspect = (float)System.Math.Max(1, width) / System.Math.Max(1, height);
                return new Vector4((spread / aspect) * (1f / 512f), spread * (1f / 512f), threshold, intensity);
            }

            public static Vector4 Downsample(float spread, float threshold, float intensity)
            {
                // With blur, extraction happens PER TAP in V; gain happens only in H. xy unused here.
                return spread > 0f ? new Vector4(0, 0, 0, 1) : new Vector4(0, 0, threshold, intensity);
            }

            public static Vector4 Diffusion(int width, int height, float spread)
            {
                // 0x4B96290 uses truncated HALF-source dimensions although its two RTs are QUARTER-size.
                // Max(1) only guards sub-2px targets, which cannot supply the native denominator.
                return new Vector4(spread * 0.5f / System.Math.Max(1, width / 2),
                    spread * 0.5f / System.Math.Max(1, height / 2), 0, 0);
            }

            public static Vector4 Color(float bright, float saturation, float contrast, float threshold)
            {
                return new Vector4(bright, saturation, contrast, threshold); // _ColorParam / cb0[151]
            }

            public static float ScreenBlend(int mode) { return mode == 0 ? 1f : 0f; }

            public static RenderTextureDescriptor ColorTarget(RenderTextureDescriptor source, GraphicsFormat format, bool quarter)
            {
                var result = source;
                result.graphicsFormat = format;
                result.width = System.Math.Max(1, source.width / (quarter ? 4 : 1));
                result.height = System.Math.Max(1, source.height / (quarter ? 4 : 1));
                result.depthBufferBits = 0;
                // Only these sampleable post-fx scratch RTs are single-sample. Camera/MSAA settings are untouched.
                result.msaaSamples = 1;
                result.bindMS = false;
                result.memoryless = RenderTextureMemoryless.None;
                result.enableRandomWrite = false;
                result.useMipMap = false;
                result.autoGenerateMips = false;
                result.mipCount = 1;
                return result;
            }
        }

        // October0x4D2BD90 writes each source camera's parameter, never a global main sample.
        // A released marker must not fall through into the unrelated legacy global path.
        public static bool TryGetRenderParameters(Camera camera, bool postProcessEnabled,
            out PostEffectUpdateInfo_BloomDiffusion value, out bool cameraOwned)
        {
            value = default;
            cameraOwned = false;
            if (LiveCameraBloomOwner.OwnsPostIdentity(camera)) return false;
            if (!Active || camera == null) return false;
            var owner = camera.GetComponent<LiveCameraBloomOwner>();
            if (owner != null)
            {
                cameraOwned = true;
                return owner.TryGetSnapshot(out value);
            }
            if (!postProcessEnabled || MultiCameraCompositeRenderFeature.IsInsetCamera(camera)) return false;
            value = new PostEffectUpdateInfo_BloomDiffusion
            {
                IsEnableBloom = BloomEnabled, isEnabledDiffusion = DiffusionEnabled,
                bloomDofWeight = BloomDofWeight, threshold = Threshold, intensity = Intensity,
                BloomBlurSize = BlurSize, BloomBlendMode = BlendMode,
                diffusionBlurSize = DiffBlurSize, diffusionBright = DiffBright,
                diffusionThreshold = DiffThreshold, diffusionSaturation = DiffSat,
                diffusionContrast = DiffContrast
            };
            return true; // Existing main/gacha compatibility path; not a native ownership assertion.
        }

        // Same helper is exercised by queued GPU tests. DrawFullScreen snapshots the block.
        public static void SetCompositeProperties(MaterialPropertyBlock properties,
            PostEffectUpdateInfo_BloomDiffusion value, bool cameraOwned)
        {
            properties.SetFloat("_bloomDofWeight", value.bloomDofWeight);
            properties.SetFloat("_BloomIsScreenBlend", NativeParameters.ScreenBlend(value.BloomBlendMode));
            properties.SetVector("_ColorParam", NativeParameters.Color(value.diffusionBright,
                value.diffusionSaturation, value.diffusionContrast, value.diffusionThreshold));
            // Main-camera film/dimmer statics are not authored on this inset. Later film work
            // must use the SAME explicit owner and ordered local slots, never re-enable this spill.
            properties.SetColor("_DimmerColor", cameraOwned ? Color.white : Dimmer);
            float strength = cameraOwned ? 0f : PostVigStrength;
            Color a = cameraOwned ? Color.clear : PostVigAdd;
            Color b = cameraOwned ? Color.clear : PostVigAdd2;
            Color m = cameraOwned ? Color.clear : PostVigMul;
            properties.SetColor("_PostVigAdd", new Color(a.r, a.g, a.b, a.a * strength));
            properties.SetColor("_PostVigAdd2", new Color(b.r, b.g, b.b, b.a * strength));
            properties.SetColor("_PostVigMul", new Color(m.r, m.g, m.b, m.a * strength));
            properties.SetVector("_PostVigParam", cameraOwned ? Vector4.zero : PostVigParam);
        }

        [SerializeField] private Shader shader;
        private Material _material;
        private LiveBloomPass _pass;

        public override void Create()
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
            if (shader == null) shader = Shader.Find("Hidden/Gallop/LiveBloom");
            _material = shader != null ? CoreUtils.CreateEngineMaterial(shader) : null;
            _pass = new LiveBloomPass(_material) { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game
                || !TryGetRenderParameters(cam.camera, cam.postProcessEnabled, out _, out _)) return;
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            renderer.EnqueuePass(_pass);
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (!Active || _material == null) return;
            ref readonly var cam = ref renderingData.cameraData;
            if (cam.cameraType != CameraType.Game
                || !TryGetRenderParameters(cam.camera, cam.postProcessEnabled, out _, out _)) return;
            _pass.SetSource(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            _pass?.Dispose();
            CoreUtils.Destroy(_material);
        }

        private sealed class LiveBloomPass : ScriptableRenderPass
        {
            private readonly Material _material;
            private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();
            private RTHandle _source, _bloomA, _bloomB, _diffA, _diffB, _full;
            private static readonly int Source = Shader.PropertyToID("_BlitTexture");
            private static readonly int BlitScaleBias = Shader.PropertyToID("_BlitScaleBias");
            private static readonly int SourceScaleBias = Shader.PropertyToID("_SourceScaleBias");
            private static readonly int SourceTexelSize = Shader.PropertyToID("_SourceTexelSize");
            private static readonly int Parameter = Shader.PropertyToID("_Parameter");
            private static readonly int PixelSize = Shader.PropertyToID("_PixelSize");
            private static readonly int ColorParam = Shader.PropertyToID("_ColorParam");
            private static readonly int BloomTex = Shader.PropertyToID("_Bloom");
            private static readonly int DiffusionTex = Shader.PropertyToID("_RgbTex");
            private static readonly int BloomWeight = Shader.PropertyToID("_bloomDofWeight");
            private static readonly int ScreenBlend = Shader.PropertyToID("_BloomIsScreenBlend");
            private static readonly int DimmerColor = Shader.PropertyToID("_DimmerColor");
            private static readonly int VigAdd = Shader.PropertyToID("_PostVigAdd");
            private static readonly int VigAdd2 = Shader.PropertyToID("_PostVigAdd2");
            private static readonly int VigMul = Shader.PropertyToID("_PostVigMul");
            private static readonly int VigParam = Shader.PropertyToID("_PostVigParam");

            public LiveBloomPass(Material material) { _material = material; }
            public void SetSource(RTHandle source) { _source = source; }

            private static Vector2Int ViewportSize(RTHandle handle)
            {
                return handle.useScaling ? handle.GetScaledSize(handle.rtHandleProperties.currentViewportSize)
                    : new Vector2Int(handle.rt.width, handle.rt.height);
            }

            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
            {
                var source = renderingData.cameraData.cameraTargetDescriptor;
                if (_source != null && _source.rt != null)
                {
                    var size = ViewportSize(_source);
                    source.width = size.x; source.height = size.y;
                    source.graphicsFormat = _source.rt.graphicsFormat;
                }
                var full = NativeParameters.ColorTarget(source, source.graphicsFormat, false);
                // Native GetTemporaryRT wrapper 0x5875E60 -> SystemInfo.GetGraphicsFormat(DefaultFormat.LDR).
                var low = NativeParameters.ColorTarget(source, SystemInfo.GetGraphicsFormat(DefaultFormat.LDR), true);
                RenderingUtils.ReAllocateIfNeeded(ref _full, full, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomFull");
                RenderingUtils.ReAllocateIfNeeded(ref _bloomA, low, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomA");
                RenderingUtils.ReAllocateIfNeeded(ref _bloomB, low, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveBloomB");
                RenderingUtils.ReAllocateIfNeeded(ref _diffA, low, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveDiffA");
                RenderingUtils.ReAllocateIfNeeded(ref _diffB, low, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveDiffB");
            }

            private void SetSourceProperties(RTHandle source)
            {
                _properties.Clear();
                var size = ViewportSize(source);
                _properties.SetTexture(Source, source.rt);
                // Vert keeps logical [0,1] UVs. Only source sampling scales into an oversized RTHandle;
                // the composite's quarter-size textures must not inherit the camera allocation's scale.
                _properties.SetVector(BlitScaleBias, new Vector4(1, 1, 0, 0));
                _properties.SetVector(SourceScaleBias, new Vector4((float)size.x / source.rt.width, (float)size.y / source.rt.height, 0, 0));
                _properties.SetVector(SourceTexelSize, new Vector4(1f / size.x, 1f / size.y, size.x, size.y));
            }

            private void Draw(CommandBuffer cmd, RTHandle destination, NativePass pass)
            {
                CoreUtils.SetRenderTarget(cmd, destination);
                // DrawProcedural copies the block into the command. No Material.Set* or shared texture globals:
                // subsequent passes/cameras cannot overwrite a queued draw's parameters or bindings.
                CoreUtils.DrawFullScreen(cmd, _material, _properties, (int)pass);
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_material == null || _source == null || _source.rt == null || _full == null) return;
                if (!TryGetRenderParameters(renderingData.cameraData.camera,
                    renderingData.cameraData.postProcessEnabled, out var value, out bool cameraOwned)) return;
                var composite = NativeParameters.CompositePass(value.IsEnableBloom, value.isEnabledDiffusion);
                var size = ViewportSize(_source);
                var bloom = NativeParameters.Bloom(size.x, size.y, value.BloomBlurSize, value.threshold, value.intensity);
                var pixel = NativeParameters.Diffusion(size.x, size.y, value.diffusionBlurSize);
                var cmd = CommandBufferPool.Get("LiveBloom.NativeDiffusionFastBloom");
                try
                {
                    if (composite == NativePass.CompositeDiffusionBloom)
                    {
                        // Native VERTICALGAUSS samples X; HORIZONGAUSS samples Y. First pass also downsamples.
                        SetSourceProperties(_source);
                        _properties.SetVector(PixelSize, pixel);
                        Draw(cmd, _diffA, NativePass.DiffusionX);
                        SetSourceProperties(_diffA);
                        _properties.SetVector(PixelSize, pixel);
                        Draw(cmd, _diffB, NativePass.DiffusionY);
                    }
                    if (composite != NativePass.PostFilmOnly)
                    {
                        SetSourceProperties(_source);
                        _properties.SetVector(Parameter, NativeParameters.Downsample(value.BloomBlurSize, value.threshold, value.intensity));
                        Draw(cmd, _bloomA, NativePass.BloomDownsample);
                        if (value.BloomBlurSize > 0f)
                        {
                            SetSourceProperties(_bloomA);
                            _properties.SetVector(Parameter, bloom);
                            Draw(cmd, _bloomB, NativePass.BloomVertical);
                            SetSourceProperties(_bloomB);
                            _properties.SetVector(Parameter, bloom);
                            Draw(cmd, _bloomA, NativePass.BloomHorizontal);
                        }
                    }

                    SetSourceProperties(_source);
                    if (composite != NativePass.PostFilmOnly)
                    {
                        _properties.SetTexture(BloomTex, _bloomA.rt); // Native composite t2 (t1 in bloom-only).
                        _properties.SetFloat(BloomWeight, value.bloomDofWeight);
                        _properties.SetFloat(ScreenBlend, NativeParameters.ScreenBlend(value.BloomBlendMode));
                    }
                    if (composite == NativePass.CompositeDiffusionBloom)
                    {
                        _properties.SetTexture(DiffusionTex, _diffB.rt); // Native composite t1.
                        _properties.SetVector(ColorParam, NativeParameters.Color(value.diffusionBright,
                            value.diffusionSaturation, value.diffusionContrast, value.diffusionThreshold));
                    }
                    SetCompositeProperties(_properties, value, cameraOwned);
                    // Separate variants never sample disabled/stale layers, nor run the diffusion color op
                    // or scene-squared gate in a bloom-only/bypass frame. Legacy UI PostFilm still runs.
                    Draw(cmd, _full, composite);
                    RTHandle filmSource = _full;
                    // Native ScreenOverlayRender.PostFilmBlit keeps three ordered color layers.
                    // Main-camera tracks must not leak into independently authored inset/showcase cameras.
                    var camera = renderingData.cameraData.camera;
                    if (!cameraOwned && !MultiCameraCompositeRenderFeature.IsInsetCamera(camera)
                        && camera != MultiCameraCompositeRenderFeature.ShowcaseCamera)
                    {
                        for (int i = 0; i < LiveFilmLayer.Count; i++)
                        {
                            if (!LiveFilmLayer.Enabled[i]) continue;
                            RTHandle destination = filmSource == _full ? _source : _full;
                            SetSourceProperties(filmSource);
                            LiveFilmLayer.SetProperties(_properties, LiveFilmLayer.Layers[i], size.x, size.y);
                            Draw(cmd, destination, NativePass.ColorVignette);
                            filmSource = destination;
                        }
                    }
                    if (filmSource != _source) Blitter.BlitCameraTexture(cmd, filmSource, _source);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally
                {
                    CommandBufferPool.Release(cmd);
                }
            }

            public void Dispose()
            {
                _bloomA?.Release(); _bloomB?.Release(); _diffA?.Release(); _diffB?.Release(); _full?.Release();
                _source = _bloomA = _bloomB = _diffA = _diffB = _full = null;
            }
        }
    }
}
