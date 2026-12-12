using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.CutIn.Cutt;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public sealed class GachaPresentation : IDisposable
{
    private readonly Camera _camera;
    private readonly Action<string> _warn;
    private readonly HashSet<string> _warnings = new HashSet<string>();
    private readonly Dictionary<FieldInfo, object> _saved = new Dictionary<FieldInfo, object>();
    private readonly PostFilmUpdateInfo[] _film;
    private readonly bool[] _filmEnabled;
    private readonly GachaPostProcessingState _postProcessing = new GachaPostProcessingState();
    private GachaPostProcessingRenderFeature _postRenderer;
    private Shader _postShader;
    private bool _postRequested;
    public GachaPostProcessingState PostProcessing => _postProcessing;
    public bool IsPostProcessingInstalled => _postRenderer != null && _postRenderer.IsInstalled;
    private static readonly int GlobalCameraFovId = Shader.PropertyToID("_GlobalCameraFov");
    private static readonly int GlobalOutlineWidthId = Shader.PropertyToID("_GlobalOutlineWidth");
    private static readonly int GlobalOutlineOffsetId = Shader.PropertyToID("_GlobalOutlineOffset");
    private readonly float _savedGlobalCameraFov;
    private readonly float _savedGlobalOutlineWidth;
    private readonly float _savedGlobalOutlineOffset;
    private readonly Image _fade;
    private readonly Light _light;
    private readonly LightState _initialLight;
    private readonly Dictionary<Renderer, MaterialPropertyBlock[]> _materialBlocks = new Dictionary<Renderer, MaterialPropertyBlock[]>();
    private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();
    private readonly HashSet<TimelineKeyCharacterColorData> _checkedColorKeys = new HashSet<TimelineKeyCharacterColorData>();
    private readonly HashSet<TimelineCharacterGroupData> _checkedScaleGroups = new HashSet<TimelineCharacterGroupData>();
    private CutInTimelineWorkSheet _sheet;
    private float _lastTime;
    private bool _disposed;

    // Explicit binding avoids guessing when a scene has several directional lights.
    // ResetLight 0x48382B0 restores the existing light, not a newly invented disabled light.
    public GachaPresentation(Camera camera, Action<string> warn) : this(camera, warn, null) { }

    public GachaPresentation(Camera camera, Action<string> warn, Light light)
    {
        _camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
        _warn = warn;
        foreach (var type in new[] { typeof(LiveBloomRenderFeature), typeof(LiveDofRenderFeature), typeof(GlobalFogRenderFeature) })
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                if (!field.IsLiteral && !field.IsInitOnly) _saved[field] = field.GetValue(null);
        _film = (PostFilmUpdateInfo[])LiveFilmLayer.Layers.Clone();
        _filmEnabled = (bool[])LiveFilmLayer.Enabled.Clone();
        _light = light != null ? light : FindDirectionalLight(camera);
        if (_light != null)
            _initialLight = new LightState(_light.gameObject.activeSelf, _light.transform.rotation, _light.color);
        _savedGlobalCameraFov = Shader.GetGlobalFloat(GlobalCameraFovId);
        _savedGlobalOutlineWidth = Shader.GetGlobalFloat(GlobalOutlineWidthId);
        _savedGlobalOutlineOffset = Shader.GetGlobalFloat(GlobalOutlineOffsetId);
        RenderPipelineManager.beginCameraRendering += BeginCameraRendering;
        PublishCharacterOutlineGlobals();
        ResetPostEffects();
        var canvas = new GameObject("Gacha fade", typeof(RectTransform), typeof(Canvas));
        canvas.transform.SetParent(camera.transform, false);
        var c = canvas.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camera;
        c.planeDistance = camera.nearClipPlane + 0.01f; c.sortingOrder = short.MaxValue;
        _fade = new GameObject("Fade", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        _fade.transform.SetParent(canvas.transform, false); _fade.raycastTarget = false;
        _fade.rectTransform.anchorMin = Vector2.zero; _fade.rectTransform.anchorMax = Vector2.one;
        _fade.rectTransform.offsetMin = _fade.rectTransform.offsetMax = Vector2.zero; _fade.color = Color.clear;
    }

    // Session integration: call once after camera/URP setup and constructing this presentation.
    // Deliberately opt-in so the session owner controls activation; no renderer asset is edited.
    public bool InstallPostProcessing(Shader shader = null)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(GachaPresentation));
        var renderer = _camera.GetUniversalAdditionalCameraData().scriptableRenderer;
        if (_postRenderer != null && _postRenderer.IsInstalledOn(renderer)) return true;
        if (_postRenderer != null) _postRenderer.Uninstall();
        _postRenderer = null;
        _postRenderer = GachaPostProcessingRenderFeature.Install(_camera, _postProcessing, Warn, shader);
        if (_postRenderer == null) return false;
        _postShader = shader;
        _postRequested = true;
        // All three slots move together so live vignettes cannot run ahead of a gacha Lerp/Add slot.
        // Native PostFilmBlit 0x4BC4D20 preserves slot order; rendering both paths would double-apply.
        LiveFilmLayer.Clear();
        return true;
    }

    private void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        // URP 14 CreatePipeline/renderer-data invalidation disposes runtime features. The
        // presentation outlives those renderers; rebind before this camera queues its passes,
        // including held/paused frames, without resetting the sampled native post state.
        if (_disposed || camera != _camera) return;
        PublishCharacterOutlineGlobals();
        if (_postRequested) InstallPostProcessing(_postShader);
    }

    private void PublishCharacterOutlineGlobals()
    {
        // Gallop.RenderPipeline.CameraData.OnBeforeCameraRendering 0x4B74E10 ->
        // GraphicSettings.SetGlobalCameraFov 0x4579CC0 & SetDefaultCharacterEnv 0x45782B0.
        Shader.SetGlobalFloat(GlobalOutlineWidthId, UmaViewerGlobalShader.NativeDefaultOutlineWidth);
        Shader.SetGlobalFloat(GlobalOutlineOffsetId, UmaViewerGlobalShader.NativeDefaultOutlineOffset);
        Shader.SetGlobalFloat(GlobalCameraFovId,
            UmaViewerGlobalShader.ComputeNativeGlobalCameraFov(_camera != null ? _camera.fieldOfView : UmaViewerGlobalShader.NativeOutlineFovBase));
    }

    private static Light FindDirectionalLight(Camera camera)
    {
        if (RenderSettings.sun != null && RenderSettings.sun.type == LightType.Directional) return RenderSettings.sun;
        Light candidate = null;
        foreach (var light in UnityEngine.Object.FindObjectsOfType<Light>(true))
        {
            if (light.type != LightType.Directional || light.gameObject.scene != camera.gameObject.scene) continue;
            if (candidate != null) return null;
            candidate = light;
        }
        return candidate;
    }

    public struct LightState
    {
        public bool Active;
        public Quaternion Rotation;
        public Color Color;
        public LightState(bool active, Quaternion rotation, Color color)
        { Active = active; Rotation = rotation; Color = color; }
    }

    public static LightState ReduceLight(LightState state, TimelineKeyLightData key)
    {
        if (key == null) return state;
        state.Active = ReduceLightActive(state.Active, key._isEnable, key._isDisable);
        if (key._angle?._isValid == true) state.Rotation = Quaternion.Euler(key._angle._value);
        if (key._color?._isValid == true) state.Color = key._color._value;
        return state;
    }

    // ApplyLight 0x4825D40: SetActive(true), then SetActive(false). Neither flag means NO COMMAND.
    public static bool ReduceLightActive(bool active, bool enable, bool disable)
        => !disable && (enable || active);

    public static LightState SampleLight(LightState initial, IReadOnlyList<TimelineKeyLightData> keys, float time)
    {
        int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(time));
        var state = initial;
        // Reconstruct the last native 30-Hz upload in each completed span for skips/rewinds.
        // Duplicate keys have no span: only the last key at a given frame is evaluated.
        for (int i = 0; i <= index; i++)
        {
            var current = keys[i]; var next = i + 1 < keys.Count ? keys[i + 1] : null;
            if (next != null && next._frame == current._frame) continue;
            if (next == null || !Interpolates(next._params)) { state = ReduceLight(state, current); continue; }
            float sampleTime = i == index ? time : GachaTimelineMath.Seconds(next._frame - 1);
            float t = PresentationRatio(current, next, next._params, sampleTime);
            // 0x48B0B10/0x48B0D60: raw endpoints, destination validity, clamped lerps.
            // A new interpolated key has BOTH command flags false, even at the span's first frame.
            if (next._angle?._isValid == true && current._angle != null)
                state.Rotation = Quaternion.Euler(Vector3.Lerp(current._angle._value, next._angle._value, t));
            if (next._color?._isValid == true && current._color != null)
                state.Color = Color.Lerp(current._color._value, next._color._value, t);
        }
        return state;
    }

    public readonly struct SampledParameter<T>
    {
        public readonly bool IsValid;
        public readonly T Value;
        public SampledParameter(bool valid, T value) { IsValid = valid; Value = value; }
    }

    // Character.Interpolate 0x489DDA0 calls Key*.InterpolateFrom WITH a native default.
    // 0x4866880/0x4866520/0x4865F90/0x4866FB0 copy destination validity, replace invalid
    // endpoints independently, and clamp the lerp (unlike post-effect scalar interpolation).
    public static SampledParameter<float> SampleCharacterParameter(KeyFloat current, KeyFloat next, bool interpolate, float t, float fallback)
        => SampleFloat(current?._isValid == true, current?._value ?? fallback, next?._isValid == true, next?._value ?? fallback, interpolate, t, fallback);
    public static SampledParameter<float> SampleCharacterParameter(KeyFloatSlider current, KeyFloatSlider next, bool interpolate, float t, float fallback)
        => SampleFloat(current?._isValid == true, current?._value ?? fallback, next?._isValid == true, next?._value ?? fallback, interpolate, t, fallback);
    private static SampledParameter<float> SampleFloat(bool valid, float value, bool nextValid, float nextValue, bool interpolate, float t, float fallback)
        => new SampledParameter<float>(interpolate ? nextValid : valid, interpolate
            ? Mathf.Lerp(valid ? value : fallback, nextValid ? nextValue : fallback, t) : valid ? value : fallback);
    public static SampledParameter<Color> SampleCharacterParameter(KeyColor current, KeyColor next, bool interpolate, float t, Color fallback)
    {
        Color from = current?._isValid == true ? current._value : fallback;
        return new SampledParameter<Color>(interpolate ? next?._isValid == true : current?._isValid == true,
            interpolate ? Color.Lerp(from, next?._isValid == true ? next._value : fallback, t) : from);
    }
    public static SampledParameter<Vector3> SampleCharacterParameter(KeyVector3 current, KeyVector3 next, bool interpolate, float t, Vector3 fallback)
    {
        Vector3 from = current?._isValid == true ? current._value : fallback;
        return new SampledParameter<Vector3>(interpolate ? next?._isValid == true : current?._isValid == true,
            interpolate ? Vector3.Lerp(from, next?._isValid == true ? next._value : fallback, t) : from);
    }

    private static bool Interpolates(IReadOnlyList<InterpolateParameter> parameters)
        => parameters != null && parameters.Count > 0 && parameters[0] != null && parameters[0]._interpolateType != 0;

    private static float PresentationRatio(CutInTimelineKey from, CutInTimelineKey to,
        IReadOnlyList<InterpolateParameter> parameters, float time)
    {
        // Color/light/post callers 0x487FF60/0x48B0B10/0x481C950 pass curTime=0, scale=1.
        // They do not pass playback seconds into a destination's time-update curve.
        bool timeUpdate = parameters != null && parameters.Count > 0 && parameters[0]?._isUseTimeUpdate == true;
        return GachaTimelineMath.Ratio(from, to, parameters, 0, timeUpdate ? 0f : time);
    }

    public void ApplyCharacter(UmaContainerCharacter character, TimelineCharacterGroupData group, float time)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(GachaPresentation));
        if (character == null || group == null) return;
        CheckCharacterScaleSupport(group);
        if (group._characterColorKeys == null) return;
        int frame = GachaTimelineMath.Frame(time);
        foreach (var renderer in character.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;
            if (!_materialBlocks.TryGetValue(renderer, out var saved) || saved.Length != materials.Length)
            {
                if (saved != null) RestoreBlocks(renderer, saved);
                saved = new MaterialPropertyBlock[materials.Length];
                for (int i = 0; i < saved.Length; i++)
                { saved[i] = new MaterialPropertyBlock(); renderer.GetPropertyBlock(saved[i], i); }
                _materialBlocks[renderer] = saved;
            }
            for (int slot = 0; slot < materials.Length; slot++)
            {
                // A per-material block shadows the renderer-wide block: merge that fallback when empty.
                // Start from the saved slot, not the previous seek's overrides, including before-first-key.
                renderer.SetPropertyBlock(saved[slot].isEmpty ? null : saved[slot], slot);
                renderer.GetPropertyBlock(_properties, slot);
                if (_properties.isEmpty) renderer.GetPropertyBlock(_properties);
                if (materials[slot] == null) continue;
                bool applied = false;
                foreach (var list in group._characterColorKeys)
                {
                    var keys = list?.thisList;
                    int index = GachaTimelineMath.Find(keys, frame);
                    if (index < 0) continue;
                    var key = keys[index];
                    var next = index + 1 < keys.Count ? keys[index + 1] : null;
                    CheckCharacterSupport(key);
                    if (next != null && Interpolates(next._params)) CheckCharacterSupport(next);
                    ApplyCharacterProperties(materials[slot], _properties, character.HeadBone != null ? character.HeadBone.transform : null, key, next, time);
                    applied = true;
                }
                if (applied) renderer.SetPropertyBlock(_properties, slot);
            }
        }
    }

    private void CheckCharacterScaleSupport(TimelineCharacterGroupData group)
    {
        if (!_checkedScaleGroups.Add(group) || group.CharacterScaleFactorKeyArray == null) return;
        foreach (var track in group.CharacterScaleFactorKeyArray)
        {
            if (track?.thisList == null) continue;
            foreach (var key in track.thisList)
            {
                if (key == null || (key.ScaleFactor?._isValid != true && key.IsCollisionScaleUpdate?._isValid != true
                    && key.IsHeadCenterPosAdjust?._isValid != true)) continue;
                // AlterUpdateCharacterScale0x5015B2F updates IsEnabledScaleAdjust only
                // for a valid command. The default-false basis helper cannot replay it.
                Warn("Cut-in CharacterScaleFactorKeyArray has authored scale/collision/IsHeadCenterPosAdjust commands; its native scale-state adapter is not implemented, so default head offsets cannot verify this track.");
                return;
            }
        }
    }

    private void ApplyCharacterProperties(Material material, MaterialPropertyBlock block, Transform head,
        TimelineKeyCharacterColorData key, TimelineKeyCharacterColorData next, float time)
    {
        // AlterUpdate_Color 0x487FF60 uses destination _params[0] for the track, NOT field ordinals.
        bool interpolate = next != null && Interpolates(next._params);
        float t = interpolate ? PresentationRatio(key, next, next._params, time) : 0f;
        // Code defaults: CreateDataDefault 0x489D1C0 and cctor 0x489EE80, not per-song overrides.
        // Rim bytes: GameAssembly_rebased_fresh.dll RVA 0x5EA4700. Toon defaults: RVA 0x5EA3850.
        Color defaultRim = new Color(1f, 1f, 1f, 0.392f), defaultToon = new Color(1f, 1f, 1f, 0f);
        Put(block, "_RimColor", SampleCharacterParameter(key.RimColor, next?.RimColor, interpolate, t, defaultRim).Value);
        Put(block, "_RimStep", SampleCharacterParameter(key.RimStep, next?.RimStep, interpolate, t, 0.4f).Value);
        Put(block, "_RimFeather", SampleCharacterParameter(key.RimFeather, next?.RimFeather, interpolate, t, 0.1f).Value);
        Put(block, "_RimSpecRate", SampleCharacterParameter(key.RimSpecRate, next?.RimSpecRate, interpolate, t, 0f).Value);
        Put(block, "_RimShadowRate", SampleCharacterParameter(key.GlobalRimShadowRate, next?.GlobalRimShadowRate, interpolate, t, 0f).Value);
        Put(block, "_RimHorizonOffset", SampleCharacterParameter(key.RimHorizonOffset, next?.RimHorizonOffset, interpolate, t, 0f).Value);
        Put(block, "_RimVerticalOffset", SampleCharacterParameter(key.RimVerticalOffset, next?.RimVerticalOffset, interpolate, t, 0f).Value);
        Put(block, "_RimColor2", SampleCharacterParameter(key.RimColor2, next?.RimColor2, interpolate, t, Color.white).Value);
        Put(block, "_RimStep2", SampleCharacterParameter(key.RimStep2, next?.RimStep2, interpolate, t, 0.1f).Value);
        Put(block, "_RimFeather2", SampleCharacterParameter(key.RimFeather2, next?.RimFeather2, interpolate, t, 0.01f).Value);
        Put(block, "_RimSpecRate2", SampleCharacterParameter(key.RimSpecRate2, next?.RimSpecRate2, interpolate, t, 0.5f).Value);
        Put(block, "_RimShadowRate2", SampleCharacterParameter(key.GlobalRimShadowRate2, next?.GlobalRimShadowRate2, interpolate, t, 0f).Value);
        Put(block, "_RimHorizonOffset2", SampleCharacterParameter(key.RimHorizonOffset2, next?.RimHorizonOffset2, interpolate, t, 0f).Value);
        Put(block, "_RimVerticalOffset2", SampleCharacterParameter(key.RimVerticalOffset2, next?.RimVerticalOffset2, interpolate, t, 0f).Value);
        // SetCharacterColor 0x4CA1440 multiplies all four channels on the CPU and writes _CharaColor.
        // _Color / _ColorPower and _GlobalRimShadowRate are NOT these native property names.
        Color color = SampleCharacterParameter(key.CharaColor, next?.CharaColor, interpolate, t, Color.white).Value;
        float power = SampleCharacterParameter(key.ColorPower, next?.ColorPower, interpolate, t, 1f).Value;
        Put(block, "_CharaColor", color * power);
        Put(block, "_ToonDarkColor", SampleCharacterParameter(key.ToonDarkColor, next?.ToonDarkColor, interpolate, t, defaultToon).Value);
        Put(block, "_ToonBrightColor", SampleCharacterParameter(key.ToonBrightColor, next?.ToonBrightColor, interpolate, t, defaultToon).Value);
        Put(block, "_VertexColorToonPower", SampleCharacterParameter(key.VertexColorToonPower, next?.VertexColorToonPower, interpolate, t, 1f).Value);
        // 0x4CA1440 packs outline blend into alpha and scales width by 0.325.
        // StaticVariableDefine.CG3D.ModelController cctor 0x515BFE0: DEFAULT_OUTLINE_COLOR_EDIT.
        Color outline = SampleCharacterParameter(key.OutlineColor, next?.OutlineColor, interpolate, t,
            new Color(32f / 255f, 12f / 255f, 0f, 155f / 255f)).Value;
        var outlineMode = interpolate ? next.OutlineColorBlendType : key.OutlineColorBlendType;
        int blend = outlineMode?._isValid == true ? outlineMode._intValue : 0;
        outline.a = blend == 0 ? (1f - outline.a) * 0.5f : blend == 1 ? outline.a * 0.5f + 0.5f : 0.5f;
        Put(block, "_OutlineColor", outline);
        Put(block, "_OutlineWidth", SampleCharacterParameter(key.OutlineWidthPower, next?.OutlineWidthPower, interpolate, t, 1f).Value * 0.325f);

        // October SetEyeToonStep/Feather 0x506A100/0x506A050 writes only _eyeMaterial.
        // UpdateFaceLight 0x51A9F00 publishes both after defaults/interpolation, even when invalid.
        bool eye = GachaFaceBasis.IsEyeMaterial(material);
        if (eye)
        {
            Put(block, "_ToonStep", Mathf.Clamp01(SampleCharacterParameter(key.EyeToonStep, next?.EyeToonStep, interpolate, t, 0.4f).Value));
            Put(block, "_ToonFeather", Mathf.Clamp(SampleCharacterParameter(key.EyeToonFeather, next?.EyeToonFeather, interpolate, t, 0.1f).Value, 0.0001f, 1f));
        }
        var global = SampleCharacterParameter(key.LightDir, next?.LightDir, interpolate, t, new Vector3(-75f, 0f, 0f));
        bool face = !eye && GachaFaceBasis.IsFaceMaterial(material);
        if (!face && !eye)
        {
            Put(block, "_UseOriginalDirectionalLight", global.IsValid ? 1f : 0f);
            if (global.IsValid)
            {
                Put(block, "_OriginalDirectionalLightDir", -(Quaternion.Euler(global.Value) * Vector3.forward));
            }
            return;
        }
        if (face)
        {
            Put(block, "_CheekPretenseThreshold", SampleCharacterParameter(key.CheekPretenseThreshold, next?.CheekPretenseThreshold, interpolate, t, 0.775f).Value);
            Put(block, "_NosePretenseThreshold", SampleCharacterParameter(key.NosePretenseThreshold, next?.NosePretenseThreshold, interpolate, t, 0.775f).Value);
            Put(block, "_HairNormalBlend", SampleCharacterParameter(key.HairNormalBlend, next?.HairNormalBlend, interpolate, t, 1f).Value);
        }
        // October UpdateFaceLight0x51AA329 uploads the same cylinder to the eye;
        // 0x51AA959/0x51AA9FB publish the same resolved face-light direction to both.
        // Do not let the loader's legacy eye .25 or the body's light override win.
        Put(block, "_CylinderBlend", SampleCharacterParameter(key.CylinderBlend, next?.CylinderBlend, interpolate, t, 0f).Value);
        // KeyEnum default overload 0x4866190 holds the PREVIOUS face-light mode during interpolation.
        int mode = key.UseOriginalDirectionalLight?._isValid == true ? key.UseOriginalDirectionalLight._intValue : 0;
        if (mode < 0 || mode > 2) { Warn("Unsupported cut-in face-light mode: " + mode); return; }
        bool enabled = mode != 0 || global.IsValid;
        Put(block, "_UseOriginalDirectionalLight", enabled ? 1f : 0f);
        if (!enabled) return;
        if (mode == 2 && head == null) { Warn("Cut-in FaceTrace light needs its authored head transform."); return; }
        var angles = SampleCharacterParameter(key.OriginalDirectionalLightDir, next?.OriginalDirectionalLightDir, interpolate, t, Vector3.zero).Value;
        Put(block, "_OriginalDirectionalLightDir", ResolveCharacterLightDirection(mode, angles,
            head != null ? head.rotation : Quaternion.identity, -(Quaternion.Euler(global.Value) * Vector3.forward)));
    }

    public static Vector3 ResolveCharacterLightDirection(int mode, Vector3 angles, Quaternion headRotation, Vector3 globalDirection)
    {
        if (mode == 0) return globalDirection;
        // Generic/cut-in 0x4CA3A50 / 0x4CA3D10 adds 180 X. Never change the live struct convention.
        angles.x += 180f;
        Vector3 direction = Quaternion.Euler(angles) * Vector3.forward;
        return mode == 2 ? headRotation * direction : direction;
    }

    // Native PropertyId entries are shader uniforms, not necessarily exposed Material Properties.
    // MPBs may upload them without a HasProperty gate; undeclared uniforms are inert on other shaders.
    private static void Put(MaterialPropertyBlock block, string property, float value)
    { block.SetFloat(property, value); }
    private static void Put(MaterialPropertyBlock block, string property, Color value)
    { block.SetColor(property, value); }
    private static void Put(MaterialPropertyBlock block, string property, Vector3 value)
    { block.SetVector(property, value); }

    // Channels needing model/LUT controllers stay explicit, outside this uniform-only adapter.
    private static readonly HashSet<string> SupportedCharacterFields = new HashSet<string>
    {
        "LightDir", "RimColor", "RimStep", "RimFeather", "RimSpecRate", "GlobalRimShadowRate",
        "RimHorizonOffset", "RimVerticalOffset", "RimHorizonOffset2", "RimVerticalOffset2",
        "RimColor2", "RimStep2", "RimFeather2", "RimSpecRate2", "GlobalRimShadowRate2",
        "CharaColor", "ColorPower", "ToonDarkColor", "ToonBrightColor", "VertexColorToonPower",
        "OutlineWidthPower", "OutlineColor", "OutlineColorBlendType", "CheekPretenseThreshold",
        "NosePretenseThreshold", "CylinderBlend", "HairNormalBlend", "UseOriginalDirectionalLight", "OriginalDirectionalLightDir",
        "EyeToonStep", "EyeToonFeather"
    };
    private void CheckCharacterSupport(TimelineKeyCharacterColorData key)
    {
        if (!_checkedColorKeys.Add(key)) return;
        foreach (var field in typeof(TimelineKeyCharacterColorData).GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            if (SupportedCharacterFields.Contains(field.Name)) continue;
            object value = field.GetValue(key);
            var validField = value?.GetType().GetField("_isValid");
            if (validField != null && (bool)validField.GetValue(value))
                Warn("Cut-in character parameter needs a model/LUT adapter, not a guessed uniform: " + field.Name);
        }
    }

    public void Evaluate(CutInTimelineData data, CutInTimelineWorkSheet sheet, float time, IEnumerable<UmaContainerCharacter> actors)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(GachaPresentation));
        PublishCharacterOutlineGlobals();
        if (_postRequested) InstallPostProcessing(_postShader);
        if (sheet == null) return;
        if (_sheet != sheet || time < _lastTime)
        {
            ResetPostEffects();
            _fade.color = Color.clear;
            _sheet = sheet;
        }
        _lastTime = time;
        int frame = GachaTimelineMath.Frame(time);
        var lights = sheet._environment?._lightKeys?.thisList;
        if (_light != null) ApplyLightState(SampleLight(_initialLight, lights, time));
        var lightKey = GachaTimelineMath.Current(lights, frame);
        if (lightKey != null)
        {
            if (_light == null && (lightKey._isEnable || lightKey._isDisable || lightKey._angle?._isValid == true || lightKey._color?._isValid == true))
                Warn("Cut-in light has no unique directional-light binding; pass the authored light to GachaPresentation.");
            if (lightKey._probeColor?._isValid == true || lightKey._globalToonColor?._isValid == true)
                Warn("Cut-in probe/global-toon environment lighting needs its native material/global adapter.");
        }
        var environmentFog = GachaTimelineMath.Current(sheet._environment?._fogKeys?.thisList, frame);
        if (environmentFog != null && (environmentFog._color?._isValid == true || environmentFog._minDistance?._isValid == true
            || environmentFog._maxDistance?._isValid == true || environmentFog._maxDensity?._isValid == true || environmentFog._maxHeight?._isValid == true))
            Warn("Cut-in environment fog uniforms (0x4825680) are separate from post-effect GlobalFog and are not yet implemented.");
        int fadeFrame = int.MinValue;
        var filmFrames = new int[GachaPostProcessingState.FilmLayerCount];
        for (int i = 0; i < filmFrames.Length; i++) filmFrames[i] = int.MinValue;
        if (sheet._postEffectList != null) foreach (var track in sheet._postEffectList)
        {
            var keys = track?._keys?.thisList;
            int index = GachaTimelineMath.Find(keys, frame);
            if (index < 0) continue;
            var key = keys[index];
            var next = index + 1 < keys.Count ? keys[index + 1] : null;
            // Post dispatch 0x4821010 uses destination _params[0]; disabled/unsupported channels
            // must not evaluate an unused curve (which can itself be an unsupported interpolation).
            switch (track._keys._type)
            {
                case 1:
                    // 0x481A100 only uploads enabled keys. Rebuild the last upload on direct seeks.
                    for (int i = 0; i <= index; i++)
                    {
                        var fadeKey = keys[i];
                        if (!fadeKey._fadeEnable) continue;
                        var fadeNext = i + 1 < keys.Count ? keys[i + 1] : null;
                        if (fadeNext != null && fadeNext._frame == fadeKey._frame) continue;
                        int atFrame = i == index ? frame : fadeNext._frame - 1;
                        if (atFrame < fadeFrame) continue; // A stale track must not overwrite a newer upload.
                        fadeFrame = atFrame;
                        float at = i == index ? time : GachaTimelineMath.Seconds(atFrame);
                        float fadeT = PresentationRatio(fadeKey, fadeNext, fadeNext?._params, at);
                        _fade.color = Color.LerpUnclamped(fadeKey._fadeColor, fadeNext?._fadeColor ?? fadeKey._fadeColor, fadeT);
                    }
                    break;
                case 3:
                    ApplyBloom(key, next, key._bloomEnable ? PresentationRatio(key, next, next?._params, time) : 0f);
                    break;
                case 2:
                    ApplyDof(key, next, key._dofEnable ? PresentationRatio(key, next, next?._params, time) : 0f);
                    break;
                case 5:
                    var correctionNext = next != null && Interpolates(next._params) ? next : null;
                    var correction = GachaPostProcessingState.SampleColorCorrection(key, correctionNext,
                        key._colorCorrectionEnable && correctionNext != null
                            ? PresentationRatio(key, correctionNext, correctionNext._params, time) : 0f);
                    _postProcessing.SetColorCorrection(correction);
                    if (correction.Enabled)
                    {
                        if (!correction.HasAuthoredCurves)
                            Warn("Cut-in color correction is missing current-key RGB curves; no identity curves are synthesized.");
                        else if (correction.HasExclusions)
                            Warn("Cut-in color correction character/exclusion-layer redraw is not implemented; the full-screen grade is withheld.");
                        else if (!IsPostProcessingInstalled)
                            Warn("Cut-in color correction (0x481D270: interpolated saturation, current-key RGB curves) requires GachaPresentation.InstallPostProcessing(); no substitute grade is applied.");
                    }
                    break;
                case 6:
                    float filmT = PresentationRatio(key, next, next?._params, time);
                    // A two-slot track must not clear a third slot supplied by a preceding track/key.
                    // Replay only the last upload of completed spans to make direct seeks deterministic.
                    for (int k = 0; k <= index; k++)
                    {
                        var filmKey = keys[k]; var filmNext = k + 1 < keys.Count ? keys[k + 1] : null;
                        if (filmNext != null && filmNext._frame == filmKey._frame) continue;
                        int atFrame = k == index ? frame : filmNext._frame - 1;
                        float at = k == index ? time : GachaTimelineMath.Seconds(atFrame);
                        float ratio = k == index ? filmT : PresentationRatio(filmKey, filmNext, filmNext?._params, at);
                        for (int i = 0; i < filmKey._postFilmParam.Count && i < GachaPostProcessingState.FilmLayerCount; i++)
                        {
                            // 0x481F6C0 leaves an absent optional third interpolated slot untouched.
                            if (filmNext != null && Interpolates(filmNext._params) && i >= filmNext._postFilmParam.Count) continue;
                            if (atFrame < filmFrames[i]) continue;
                            filmFrames[i] = atFrame;
                            var nextFilm = filmNext != null && Interpolates(filmNext._params) && i < filmNext._postFilmParam.Count
                                ? filmNext._postFilmParam[i] : null;
                            var info = SampleFilm(filmKey._postFilmParam[i], nextFilm, ratio);
                            _postProcessing.SetFilm(i, info);
                            if (!IsPostProcessingInstalled) LiveFilmLayer.Set(i, info);
                        }
                    }
                    for (int i = 0; i < GachaPostProcessingState.FilmLayerCount; i++)
                    {
                        var film = _postProcessing.GetFilm(i);
                        if (!IsFilmActive(film)) continue;
                        if (IsPostProcessingInstalled)
                        {
                            if (!GachaPostProcessingState.SupportsFilm(film))
                                Warn("Cut-in post-film mode is not decoded by the gacha renderer: " + (int)film.filmMode + ".");
                        }
                        else if (!LiveFilmLayer.Supports(film))
                            Warn("Cut-in post-film mode is not rendered by LiveFilmLayer: " + (int)film.filmMode
                                + " (all four authored colors are retained; call InstallPostProcessing for the gacha adapter).");
                    }
                    break;
                case 7:
                    ApplyFog(key, next, key.HeightFog && !key.DistanceFog ? PresentationRatio(key, next, next?._params, time) : 0f);
                    break;
                default:
                    Warn("Cut-in post-effect channel not yet implemented: " + track._keys._type);
                    break;
            }
        }
        if (LiveDofRenderFeature.Active && LiveBloomRenderFeature.BloomEnabled)
            Warn("Cut-in DOF/bloom parameters are decoded; combined native compositing and quality-dependent resolution remain unverified in the separate live passes.");
        if (_fade.canvas != null) _fade.canvas.planeDistance = _camera.nearClipPlane + 0.01f;
    }

    private void ResetPostEffects()
    {
        _postProcessing.Reset();
        // Isolate a new cut (or rewind), not every evaluation: missing tracks must not erase state.
        LiveBloomRenderFeature.Active = true;
        LiveBloomRenderFeature.BloomEnabled = LiveBloomRenderFeature.DiffusionEnabled = false;
        LiveBloomRenderFeature.Dimmer = Color.white;
        LiveBloomRenderFeature.PostVigStrength = 0;
        LiveDofRenderFeature.Disable(); GlobalFogRenderFeature.Disable(); LiveFilmLayer.Clear();
    }

    private static void ApplyBloom(TimelineKeyPostEffectData key, TimelineKeyPostEffectData next, float t)
    {
        // 0x481C950: all numeric bloom/diffusion parameters interpolate, including weight/color controls.
        // Disabled bloom only changes its enable flag; inactive parameters/diffusion state are retained.
        LiveBloomRenderFeature.BloomEnabled = key._bloomEnable;
        if (!key._bloomEnable) return;
        LiveBloomRenderFeature.SetParams(Lerp(key._bloomThreshHold, next?._bloomThreshHold, t),
            Lerp(key._bloomIntensity, next?._bloomIntensity, t), Lerp(key._bloomBlurSize, next?._bloomBlurSize, t), key.BloomBlendMode,
            key._diffusion ? Lerp(key._diffusionThreshold, next?._diffusionThreshold, t) : LiveBloomRenderFeature.DiffThreshold,
            key._diffusion ? Lerp(key._diffusionBlurSize, next?._diffusionBlurSize, t) : LiveBloomRenderFeature.DiffBlurSize,
            key._diffusion ? Lerp(key._diffusionBright, next?._diffusionBright, t) : LiveBloomRenderFeature.DiffBright,
            key._diffusion ? Lerp(key._diffusionSaturation, next?._diffusionSaturation, t) : LiveBloomRenderFeature.DiffSat,
            key._diffusion ? Lerp(key._diffusionContrast, next?._diffusionContrast, t) : LiveBloomRenderFeature.DiffContrast,
            Lerp(key._bloomDofWeight, next?._bloomDofWeight, t), true, key._diffusion);
    }

    private void ApplyDof(TimelineKeyPostEffectData key, TimelineKeyPostEffectData next, float t)
    {
        if (!key._dofEnable) { LiveDofRenderFeature.Disable(); return; }
        // 0x481D4F0 forwards authored quality/blur/focal modes. This renderer only has Mixed blur.
        if (key._oldDof || key.DofBlurType != 1 || key._dofQuality != 1)
        { LiveDofRenderFeature.Disable(); Warn("Cut-in DOF old/blur/quality variant is unsupported by the live Mixed foreground/background renderer."); return; }
        float focus;
        if (key._dofFocalType == 2)
        {
            // FocalDistance01 0x4B952F0 (assembly 0x4B9532A/0x4B95359): subtract camera NEAR.
            focus = Lerp(key._dofFocalTarget, next?._dofFocalTarget, t) - _camera.nearClipPlane;
        }
        else if (key._dofFocalType == 1)
        {
            var position = Vector3.LerpUnclamped(key._dofFocalPosition, next?._dofFocalPosition ?? key._dofFocalPosition, t);
            focus = _camera.WorldToViewportPoint(position).z;
        }
        else
        { LiveDofRenderFeature.Disable(); Warn("Cut-in transform-target DOF requires authored character-index binding; visible-actor order is not a substitute."); return; }
        float size = Lerp(key._dofFocalSize, next?._dofFocalSize, t);
        float smoothness = Mathf.Max(0.1f, Lerp(key._dofSmoothness, next?._dofSmoothness, t)); // PrepareDofParam 0x4B98C40.
        float foreground = Lerp(key._dofForegroundSize, next?._dofForegroundSize, t);
        if (focus < _camera.nearClipPlane || focus > _camera.farClipPlane || size < 1e-3f || smoothness > 1f || foreground < 0f || foreground > 1f)
        { LiveDofRenderFeature.Disable(); Warn("Cut-in DOF parameters exceed the live renderer's focus/focal-size/smoothness domain; no clamped approximation is substituted."); return; }
        LiveDofRenderFeature.SetParams(focus, Lerp(key._dofMaxBlurSpread, next?._dofMaxBlurSpread, t), size,
            smoothness, foreground, _camera.nearClipPlane, _camera.farClipPlane);
        Warn("Cut-in DOF uses the existing live CoC/quality path; source-quality routing and focal-size auto-disable require render verification.");
    }

    private void ApplyFog(TimelineKeyPostEffectData key, TimelineKeyPostEffectData next, float t)
    {
        if (!key.HeightFog && !key.DistanceFog) { GlobalFogRenderFeature.Disable(); return; }
        // 0x481E7B0 separates height/distance/radial. IsDistance is not consumed by the live shader:
        // do not silently drop the authored distance term or replace it with the height-only variant.
        if (key.DistanceFog || key.SceneFogMode < 1 || key.SceneFogMode > 3)
        { GlobalFogRenderFeature.Disable(); Warn("Cut-in distance/radial or combined height+distance fog needs a separate renderer variant; the live height-only pass is not equivalent."); return; }
        GlobalFogRenderFeature.SetParams(key.SceneFogMode, Color.LerpUnclamped(key.FogColor, next?.FogColor ?? key.FogColor, t),
            Lerp(key.SceneFogDensity, next?.SceneFogDensity, t), Lerp(key.SceneFogStart, next?.SceneFogStart, t), Lerp(key.SceneFogEnd, next?.SceneFogEnd, t),
            key.HeightFog, Lerp(key.FogHeight, next?.FogHeight, t), Lerp(key.FogHeightDensity, next?.FogHeightDensity, t),
            false, Lerp(key.StartDistance, next?.StartDistance, t));
    }

    public static PostFilmUpdateInfo SampleFilm(PostFilmParam current, PostFilmParam next, float t)
    {
        if (current == null) return default;
        if (current._color == null || current._color.Count < 4 || (next != null && (next._color == null || next._color.Count < 4)))
            throw new ArgumentException("Cut-in post-film requires four authored colors; missing colors cannot be synthesized.");
        // FlushOverlay 0x482CBB0: hold mode/inversion, interpolate FOUR colors and all numeric fields.
        // Scalars/colors/offset/scale are unclamped; only option Vector4 uses a clamped Lerp.
        return new PostFilmUpdateInfo
        {
            layerMode = LiveTimelineKeyPostFilmData.LayerMode.Color,
            colorType = PostColorType.Color4,
            filmMode = (PostFilmMode)current._blendMode,
            color0 = FilmColor(current, next, 0, t), color1 = FilmColor(current, next, 1, t),
            color2 = FilmColor(current, next, 2, t), color3 = FilmColor(current, next, 3, t),
            filmPower = Lerp(current._postFilmPower, next?._postFilmPower, t),
            depthPower = Lerp(current._depthPower, next?._depthPower, t), DepthClip = Lerp(current.DepthClip, next?.DepthClip, t),
            filmOffsetParam = Vector2.LerpUnclamped(current._postFilmOffsetParam, next?._postFilmOffsetParam ?? current._postFilmOffsetParam, t),
            filmOptionParam = Vector4.Lerp(current._postFilmOptionParam, next?._postFilmOptionParam ?? current._postFilmOptionParam, t),
            RollAngle = Lerp(current.RollAngle, next?.RollAngle, t),
            FilmScale = Vector2.LerpUnclamped(current.FilmScale, next?.FilmScale ?? current.FilmScale, t),
            inverseVignette = current._inverseVignette
        };
    }
    private static Color FilmColor(PostFilmParam current, PostFilmParam next, int index, float t)
    {
        Color from = current._color[index];
        return Color.LerpUnclamped(from, next != null ? next._color[index] : from, t);
    }
    public static bool IsFilmActive(PostFilmUpdateInfo info)
    {
        // Parameter.IsValidity 0x4BBE9C0, including zero-power Mul/vignette Lerp/Mul.
        int mode = (int)info.filmMode;
        if (mode == 0) return false;
        if (mode == 3 || mode == 4 || mode == 6) return true;
        if (mode == 7) return info.color0.a > 0f;
        return info.filmPower > 0f;
    }

    private static float Lerp(float value, float? next, float ratio) => Mathf.LerpUnclamped(value, next ?? value, ratio);
    private void Warn(string message) { if (_warnings.Add(message)) _warn?.Invoke(message); }
    private void ApplyLightState(LightState state)
    { _light.gameObject.SetActive(state.Active); _light.transform.rotation = state.Rotation; _light.color = state.Color; }
    private static void RestoreBlocks(Renderer renderer, MaterialPropertyBlock[] blocks)
    {
        if (renderer == null) return;
        int count = Math.Min(blocks.Length, renderer.sharedMaterials.Length);
        for (int i = 0; i < count; i++) renderer.SetPropertyBlock(blocks[i].isEmpty ? null : blocks[i], i);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        RenderPipelineManager.beginCameraRendering -= BeginCameraRendering;
        _postRequested = false;
        if (_postRenderer != null) _postRenderer.Uninstall();
        _postRenderer = null;
        _postShader = null;
        _postProcessing.Reset();
        foreach (var entry in _materialBlocks) RestoreBlocks(entry.Key, entry.Value);
        _materialBlocks.Clear();
        if (_light != null) ApplyLightState(_initialLight);
        foreach (var field in _saved) field.Key.SetValue(null, field.Value);
        Shader.SetGlobalFloat(GlobalCameraFovId, _savedGlobalCameraFov);
        Shader.SetGlobalFloat(GlobalOutlineWidthId, _savedGlobalOutlineWidth);
        Shader.SetGlobalFloat(GlobalOutlineOffsetId, _savedGlobalOutlineOffset);
        Array.Copy(_film, LiveFilmLayer.Layers, _film.Length);
        Array.Copy(_filmEnabled, LiveFilmLayer.Enabled, _filmEnabled.Length);
        if (_fade != null && _fade.canvas != null)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(_fade.canvas.gameObject);
            else UnityEngine.Object.DestroyImmediate(_fade.canvas.gameObject);
        }
    }
}
