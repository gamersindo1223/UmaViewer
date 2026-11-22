using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Opt-in runtime feature for one gacha camera; never edits renderer assets or live shaders.</summary>
public sealed class GachaPostProcessingRenderFeature : ScriptableRendererFeature
{
    public const string ShaderResourcePath = "RenderPipeline/GachaPostProcessing";
    public const int FilmShaderPass = 0;
    public const int ColorCorrectionShaderPass = 1;
    private Camera _camera;
    private GachaPostProcessingState _state;
    private Material _material;
    private PostPass _pass;
    private bool _correctionOnly;
    private GachaPostProcessingRenderFeature _companion;
    private List<ScriptableRendererFeature> _installedFeatures;

    // URP 14.0.12 ScriptableRenderer.cs:498-500 exposes this protected property, not a public
    // runtime AddFeature API. Mutate ONLY this renderer's runtime list, never ScriptableRendererData.
    private static readonly PropertyInfo FeaturesProperty = typeof(ScriptableRenderer).GetProperty(
        "rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);

    public Camera TargetCamera => _camera;
    public bool IsInstalled => _camera != null && _state != null && _material != null && _pass != null
        && _installedFeatures != null && _installedFeatures.Contains(this)
        && (_correctionOnly || (_companion != null && _companion._material != null && _companion._pass != null
            && _installedFeatures.Contains(_companion)));
    public bool IsInstalledOn(ScriptableRenderer renderer) => IsInstalled && renderer != null
        && ReferenceEquals(_installedFeatures, FeaturesProperty?.GetValue(renderer));
    public bool AppliesTo(Camera camera) => _camera != null && camera == _camera && _state != null && _material != null;

    public static GachaPostProcessingRenderFeature Install(Camera camera, GachaPostProcessingState state,
        Action<string> warn, Shader shader = null)
    {
        if (camera == null) throw new ArgumentNullException(nameof(camera));
        if (state == null) throw new ArgumentNullException(nameof(state));
        var renderer = camera.GetUniversalAdditionalCameraData().scriptableRenderer;
        var features = renderer != null ? FeaturesProperty?.GetValue(renderer) as List<ScriptableRendererFeature> : null;
        if (features == null)
        {
            warn?.Invoke("Gacha post-processing needs the URP 14 runtime renderer feature list; nothing was installed.");
            return null;
        }
        foreach (var existing in features)
            if (existing is GachaPostProcessingRenderFeature gacha && gacha.TargetCamera == camera)
                throw new InvalidOperationException("This gacha camera already has a post-processing renderer.");

        if (shader == null) shader = Resources.Load<Shader>(ShaderResourcePath);
        if (shader == null || !shader.isSupported)
        {
            warn?.Invoke("Gacha post-processing shader is missing or unsupported; no substitute grade was installed.");
            return null;
        }
        var film = MakeFeature(camera, state, shader, false);
        GachaPostProcessingRenderFeature correction;
        try { correction = MakeFeature(camera, state, shader, true); }
        catch { film.Uninstall(); throw; }
        film._companion = correction;
        // Native RegisterPass 0x4B7FCE0: DOF/diffusion/bloom/ordered films, then remaining
        // spatial effects, then color correction. Same event=550 (Create 0x4B7F300).
        // Two camera-filtered features preserve film-before-correction without changing shared
        // passes. The viewer's existing relative order of spatial effects is not corrected here.
        // URP 14 enqueues features before its built-in post pass, stable-sorting equal events
        // (ScriptableRenderer:2134).
        // The viewer separates bloom and DOF; either can be later in the runtime list.
        // Native films follow their combined pass, so never insert before either of them.
        int afterComposite = features.FindLastIndex(f => f is LiveBloomRenderFeature || f is LiveDofRenderFeature);
        features.Insert(afterComposite < 0 ? features.Count : afterComposite + 1, film);
        features.Add(correction);
        film._installedFeatures = correction._installedFeatures = features;
        return film;
    }

    private static GachaPostProcessingRenderFeature MakeFeature(Camera camera, GachaPostProcessingState state,
        Shader shader, bool correctionOnly)
    {
        var feature = CreateInstance<GachaPostProcessingRenderFeature>();
        feature.name = (correctionOnly ? "Gacha native RGB curves (" : "Gacha native film (") + camera.name + ")";
        feature.hideFlags = HideFlags.HideAndDontSave;
        try
        {
            feature._camera = camera; feature._state = state; feature._correctionOnly = correctionOnly;
            feature._material = CoreUtils.CreateEngineMaterial(shader);
            feature.Create();
            return feature;
        }
        catch { feature.Uninstall(); throw; }
    }

    public override void Create()
    {
        _pass?.Dispose();
        _pass = null;
        // CreateInstance invokes OnEnable before Install has bound the camera/material.
        if (_material != null && _state != null) _pass = new PostPass(_material, _state, _correctionOnly);
    }

    private bool HasWork => _correctionOnly ? _state.HasColorCorrection : _state.HasFilm;

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (!AppliesTo(renderingData.cameraData.camera) || _pass == null || !renderingData.cameraData.postProcessEnabled || !HasWork) return;
        _pass.ConfigureInput(_correctionOnly ? ScriptableRenderPassInput.Color
            : ScriptableRenderPassInput.Color | ScriptableRenderPassInput.Depth);
        renderer.EnqueuePass(_pass);
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if (!AppliesTo(renderingData.cameraData.camera) || _pass == null || !renderingData.cameraData.postProcessEnabled || !HasWork) return;
        _pass.SetSource(renderer.cameraColorTargetHandle);
    }

    public void Uninstall()
    {
        // Explicit detach, separate from Dispose: URP itself disposes features while iterating its list.
        // Removing entries in Dispose(bool) would skip the next live feature during pipeline teardown.
        var companion = _companion;
        _companion = null;
        if (companion != null)
        {
            companion._installedFeatures?.Remove(companion);
            companion._installedFeatures = null;
            companion.Dispose();
            CoreUtils.Destroy(companion);
        }
        _installedFeatures?.Remove(this);
        _installedFeatures = null;
        Dispose();
        CoreUtils.Destroy(this);
    }

    protected override void Dispose(bool disposing)
    {
        _pass?.Dispose(); _pass = null;
        CoreUtils.Destroy(_material); _material = null;
        _camera = null; _state = null;
    }

    public static RenderTextureDescriptor NativeTarget(RenderTextureDescriptor source)
    {
        // Film PostFilmBlit 0x4BC4D20 -> 0x4B81080 -> GetTemporaryRT 0x5875C80,
        // correction Execute 0x4B8D070 -> 0x4B810C0 -> 0x5875E60: DefaultFormat.LDR.
        source.graphicsFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.LDR);
        source.depthBufferBits = 0;
        source.msaaSamples = 1; source.bindMS = false;
        source.memoryless = RenderTextureMemoryless.None;
        source.enableRandomWrite = source.useMipMap = source.autoGenerateMips = false;
        source.mipCount = 1;
        return source;
    }

    private sealed class PostPass : ScriptableRenderPass
    {
        private readonly Material _material;
        private readonly GachaPostProcessingState _state;
        private readonly bool _correction;
        private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();
        private readonly Color32[] _curvePixels = new Color32[GachaPostProcessingState.CurveWidth * GachaPostProcessingState.CurveHeight];
        private RTHandle _source, _a, _b;
        private Texture2D _curves;

        public PostPass(Material material, GachaPostProcessingState state, bool correction)
        {
            _material = material; _state = state; _correction = correction;
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
        }

        public void SetSource(RTHandle source) => _source = source;

        private static Vector2Int Size(RTHandle handle) => handle.useScaling
            ? handle.GetScaledSize(handle.rtHandleProperties.currentViewportSize)
            : new Vector2Int(handle.rt.width, handle.rt.height);

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            var desc = renderingData.cameraData.cameraTargetDescriptor;
            if (_source != null && _source.rt != null)
            {
                var size = Size(_source);
                desc.width = size.x; desc.height = size.y;
            }
            desc = NativeTarget(desc);
            // Native film scratch uses Point (0x5875C80); correction uses Bilinear (0x4B810C0).
            var filter = _correction ? FilterMode.Bilinear : FilterMode.Point;
            RenderingUtils.ReAllocateIfNeeded(ref _a, desc, filter, TextureWrapMode.Clamp,
                name: _correction ? "_GachaCorrection" : "_GachaFilmA");
            if (!_correction) RenderingUtils.ReAllocateIfNeeded(ref _b, desc, filter, TextureWrapMode.Clamp, name: "_GachaFilmB");
        }

        private void BindSource(RTHandle source)
        {
            _properties.Clear();
            var size = Size(source);
            _properties.SetTexture("_BlitTexture", source.rt);
            _properties.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
            _properties.SetVector("_GachaSourceScaleBias", new Vector4((float)size.x / source.rt.width,
                (float)size.y / source.rt.height, 0, 0));
            _properties.SetVector("_GachaSourceTexelSize", new Vector4(1f / size.x, 1f / size.y, size.x, size.y));
        }

        private void Draw(CommandBuffer cmd, RTHandle destination, int shaderPass)
        {
            CoreUtils.SetRenderTarget(cmd, destination);
            // Property blocks are captured per draw: one layer/camera cannot overwrite the next.
            CoreUtils.DrawFullScreen(cmd, _material, _properties, shaderPass);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (_material == null || _source?.rt == null || _a?.rt == null) return;
            var cmd = CommandBufferPool.Get(_correction ? "Gacha.NativeColorCorrection" : "Gacha.NativePostFilm");
            try
            {
                if (_correction)
                {
                    if (!_state.HasColorCorrection) return;
                    if (_curves == null) _curves = GachaPostProcessingState.CreateCurveTexture();
                    // Re-evaluate at each draw like the native pass: in-place edits to AnimationCurves
                    // are observable, without invalid caching by reference or an invented identity shortcut.
                    GachaPostProcessingState.WriteCurvePixels(_state.ColorCorrection, _curvePixels);
                    _curves.SetPixels32(_curvePixels); _curves.Apply(false, false);
                    BindSource(_source);
                    _properties.SetTexture("_GachaRgbCurves", _curves);
                    _properties.SetFloat("_GachaSaturation", _state.ColorCorrection.Saturation);
                    Draw(cmd, _a, ColorCorrectionShaderPass);
                    Blitter.BlitCameraTexture(cmd, _a, _source);
                }
                else
                {
                    RTHandle source = _source;
                    var viewport = Size(_source);
                    // URP 14 UniversalRenderer.cs:902-919 allocates _CameraDepthTexture at the
                    // camera descriptor size (fixed-size RTHandle), not the color buffer allocation.
                    // Do not inspect Shader globals on the CPU: a queued previous camera may own them.
                    var depthScale = new Vector4(1, 1, 0, 0);
                    for (int i = 0; i < GachaPostProcessingState.FilmLayerCount; i++)
                    {
                        var film = _state.GetFilm(i);
                        if (!GachaPostProcessingState.SupportsFilm(film) || !GachaPresentation.IsFilmActive(film)) continue;
                        var destination = source == _a ? _b : _a;
                        BindSource(source);
                        _properties.SetVector("_GachaDepthScaleBias", depthScale);
                        GachaPostProcessingState.SetFilmProperties(_properties, film, viewport.x, viewport.y);
                        Draw(cmd, destination, FilmShaderPass);
                        source = destination;
                    }
                    if (source != _source) Blitter.BlitCameraTexture(cmd, source, _source);
                }
                context.ExecuteCommandBuffer(cmd);
            }
            finally { CommandBufferPool.Release(cmd); }
        }

        public void Dispose()
        {
            _a?.Release(); _b?.Release();
            _source = _a = _b = null;
            CoreUtils.Destroy(_curves); _curves = null;
        }
    }
}
