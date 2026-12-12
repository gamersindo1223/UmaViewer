using System;
using System.Collections.Generic;
using Gallop;
using Gallop.CutIn.Cutt;
using UnityEngine;

// October TimelineBackGroundData.AlterUpdateMirrorReflection 0x5008260.
// Channels 6/7/9/10: artifacts/dump.cs:1170124-1170128. Invalid scalar commands
// do not upload; invalid vectors use the first mirror's captured material defaults.
public sealed class GachaMirrorTrack
{
    // October GameAssembly_dump.dll: RVA 0x6165010 (bits 0x3D088880) and
    // RVA 0x6150D34 (bits 0x358637BD). Preserve native arithmetic, not 1f / 30f.
    const float NativeFrameSeconds = 0.0333333f;
    const float NativeTimeDivisionThreshold = 0.000001f;

    readonly MirrorReflection[] mirrors;
    readonly Baseline[] initial;
    readonly Vector4 defaultTile, defaultPower;

    readonly struct Baseline
    {
        readonly float rate, offset;
        readonly Vector4 tile, power;
        readonly bool blur, toon, msaa;
        readonly int downSample;

        public Baseline(MirrorReflection mirror)
        {
            rate = mirror.MirrorReflectionRate;
            offset = mirror.MirrorClipPlaneOffset;
            tile = mirror.MirrorDistortionTileOffset;
            power = mirror.MirrorDistortionPower;
            blur = mirror.IsEnableBlur;
            toon = mirror.IsSimpleMirror;
            msaa = mirror.IsEnableMsaa;
            downSample = mirror.BlurDownSample;
        }

        public void Restore(MirrorReflection mirror)
        {
            mirror.MirrorReflectionRate = rate;
            mirror.MirrorClipPlaneOffset = offset;
            mirror.MirrorDistortionTileOffset = tile;
            mirror.MirrorDistortionPower = power;
            mirror.SetEnableBlur(blur);
            mirror.SetLightMirrorShader(toon);
            mirror.SetEnableMsaa(msaa);
            mirror.SetBlurDownSample(downSample);
        }
    }

    public GachaMirrorTrack(GameObject root, Camera camera)
    {
        mirrors = root.GetComponentsInChildren<MirrorReflection>(true);
        initial = new Baseline[mirrors.Length];
        for (int i = 0; i < mirrors.Length; i++)
        {
            var mirror = mirrors[i];
            if (!mirror.IsInitialized) mirror.Initialize(camera, -1, false);
            mirror.SetActive(true);
            initial[i] = new Baseline(mirror);
        }
        if (mirrors.Length > 0)
        {
            defaultTile = mirrors[0].GetDefaultMirrorDistortionMapTileOffset();
            defaultPower = mirrors[0].GetDefaultMirrorDistortionPower();
        }
    }

    public void Evaluate(IReadOnlyList<TimelineKeyBackGroundData> keys, float time)
    {
        if (mirrors.Length == 0) return;
        int frame = GachaTimelineMath.Frame(time);
        int index = GachaTimelineMath.Find(keys, frame);
        // AlterUpdate 0x500A586-0x500A58B bypasses mirror updates before any key.
        if (index < 0) return;
        var current = keys[index];
        float? offset = Float(keys, index, 6, frame);
        float? rate = Float(keys, index, 7, frame);
        Vector4 tile = Vector(keys, index, 9, frame, defaultTile);
        Vector4 power = Vector(keys, index, 10, frame, defaultPower);
        foreach (var mirror in mirrors)
        {
            if (mirror == null) continue;
            if (offset.HasValue) mirror.MirrorClipPlaneOffset = offset.Value;
            if (rate.HasValue) mirror.MirrorReflectionRate = rate.Value;
            mirror.MirrorDistortionTileOffset = tile;
            mirror.MirrorDistortionPower = power;
            mirror.SetEnableBlur(current.IsEnableMirrorBlur);
            mirror.SetBlurDownSample(current.MirrorBlurDownSample);
            mirror.SetLightMirrorShader(current.IsToonMirror);
            mirror.SetEnableMsaa(current.IsEnableMirrorMsaa);
        }
    }

    // Viewer lifecycle reset, not an authored timeline command. No material/camera
    // recreation or default recapture. Destination-only seeks cannot reconstruct
    // earlier actual uploads in an invalid, non-interpolated scalar gap.
    public void Reset()
    {
        for (int i = 0; i < mirrors.Length; i++)
            if (mirrors[i] != null) initial[i].Restore(mirrors[i]);
    }

    static InterpolateParameter Parameter(TimelineKeyBackGroundData key, int channel)
    {
        var parameters = key?._params;
        return parameters != null && channel >= 0 && channel < parameters.Count
            ? parameters[channel] : null;
    }

    static KeyFloat FloatField(TimelineKeyBackGroundData key, int channel)
        => channel == 6 ? key?.MirrorClipPlaneOffset : key?.MirrorReflectionRate;
    static KeyVector4 VectorField(TimelineKeyBackGroundData key, int channel)
        => channel == 9 ? key?.MirrorDistortionTileOffset : key?.MirrorDistortionPower;

    static bool Valid(TimelineKeyBackGroundData key, int channel)
    {
        switch (channel)
        {
            case 6: case 7: return FloatField(key, channel)?._isValid == true;
            case 9: case 10: return VectorField(key, channel)?._isValid == true;
            default: return false;
        }
    }

    static bool TryPair(IReadOnlyList<TimelineKeyBackGroundData> keys, int index,
        int channel, out TimelineKeyBackGroundData begin, out TimelineKeyBackGroundData end)
    {
        return TryPair(keys, index, channel, key => Valid(key, channel), out begin, out end);
    }

    static bool TryPair(IReadOnlyList<TimelineKeyBackGroundData> keys, int index,
        int channel, Func<TimelineKeyBackGroundData, bool> valid,
        out TimelineKeyBackGroundData begin, out TimelineKeyBackGroundData end)
    {
        begin = end = null;
        if (keys == null || index < 0 || index >= keys.Count) return false;
        // 0x4F9D930 / 0x4FB1C50 / 0x4FB1DE0, with background validity
        // overrides 0x500DD50 / 0x500DEC0: the first valid field is decisive.
        for (int n = index + 1; n < keys.Count; n++)
        {
            var candidate = keys[n];
            if (!valid(candidate)) continue;
            var setting = Parameter(candidate, channel);
            // Null/short parameters are defensive viewer no-pair barriers;
            // native authored data supplies initialized parameter entries.
            if (setting == null || setting._interpolateType == 0) return false;
            for (int b = index; b >= 0; b--)
            {
                if (!valid(keys[b])) continue;
                begin = keys[b];
                end = candidate;
                return true;
            }
            return false;
        }
        return false;
    }

    static float? Float(IReadOnlyList<TimelineKeyBackGroundData> keys, int index,
        int channel, int frame)
    {
        return TrySampleFloat(keys, index, channel, frame, key => FloatField(key, channel), out float value)
            ? (float?)value : null;
    }

    public static bool TrySampleFloat(IReadOnlyList<TimelineKeyBackGroundData> keys, int index,
        int channel, int frame, Func<TimelineKeyBackGroundData, KeyFloat> field, out float value)
    {
        if (field == null) throw new ArgumentNullException(nameof(field));
        value = 0;
        if (keys == null || index < 0 || index >= keys.Count) return false;
        // Shared native scalar search used by mirror0x5008260 and PoolWater0x5008E70.
        // The first future valid field decides whether interpolation is allowed; an
        // invalid current field never becomes an invented upload in a noninterpolated gap.
        if (TryPair(keys, index, channel, key => field(key)?._isValid == true, out var begin, out var end))
        {
            value = Mathf.LerpUnclamped(field(begin)._value, field(end)._value, Ratio(begin, end, channel, frame));
            return true;
        }
        var current = field(keys[index]);
        if (current?._isValid != true) return false;
        value = current._value;
        return true;
    }

    static Vector4 Vector(IReadOnlyList<TimelineKeyBackGroundData> keys, int index,
        int channel, int frame, Vector4 fallback)
    {
        if (TryPair(keys, index, channel, out var begin, out var end))
            return Vector4.LerpUnclamped(VectorField(begin, channel)._value,
                VectorField(end, channel)._value, Ratio(begin, end, channel, frame));
        var current = VectorField(keys[index], channel);
        return current?._isValid == true ? current._value : fallback;
    }

    static float Ratio(TimelineKeyBackGroundData begin, TimelineKeyBackGroundData end,
        int channel, int frame)
    {
        // AlterUpdateMirrorReflection calls CalculateInterpolationValue 0x4F98EA0
        // with currentFrame, curTime=0, curTimeScale=1 for all four channels.
        var setting = Parameter(end, channel);
        if (setting == null)
            throw new InvalidOperationException("Mirror interpolation destination parameter is missing.");
        float fromFrame = begin._frame;
        float frameSpan = unchecked(end._frame - begin._frame);
        float currentFrame = frame;
        switch (setting._interpolateType)
        {
            case 1:
            {
                // LinearInterpolateKeyframes 0x4FA6810 reads end parameter ZERO,
                // not channel: xor edx,edx at 0x4FA68CE before GetUseTimeUpdate.
                var clock = Parameter(end, 0);
                if (clock == null)
                    throw new InvalidOperationException("Native mirror linear interpolation requires destination parameter 0.");
                if (!clock._isUseTimeUpdate)
                    return Mathf.Clamp01((currentFrame - fromFrame) / frameSpan);
                float duration = frameSpan * NativeFrameSeconds;
                float ratio = Mathf.Abs(duration) < NativeTimeDivisionThreshold ? 0f
                    : (0f - fromFrame * NativeFrameSeconds) / duration;
                return Mathf.Clamp01(ratio);
            }
            case 2:
            {
                // CurveInterpolateKeyframes 0x4F9C260 reads end parameter CHANNEL;
                // its time branch has no linear helper's epsilon division guard.
                float numerator = currentFrame - fromFrame;
                if (setting._isUseTimeUpdate)
                {
                    numerator = 0f - fromFrame * NativeFrameSeconds;
                    frameSpan *= NativeFrameSeconds;
                }
                float ratio = Mathf.Clamp01(numerator / frameSpan);
                return setting._curve != null ? setting._curve.Evaluate(ratio) : ratio;
            }
            case 3:
            {
                if (setting._easingType < 0 || setting._easingType >= Gallop.Live.Cutt.LiveTimelineEasing.easeTypeMax)
                    throw new NotSupportedException("Native mirror easing type is out of range: " + setting._easingType);
                float numerator = currentFrame - fromFrame;
                if (setting._isUseTimeUpdate)
                {
                    numerator = 0f - fromFrame * NativeFrameSeconds;
                    frameSpan *= NativeFrameSeconds;
                }
                float ratio = Mathf.Clamp01(numerator / frameSpan);
                return Gallop.Live.Cutt.LiveTimelineEasing.GetValue(
                    (Gallop.Live.Cutt.LiveTimelineEasing.Type)setting._easingType, ratio, 0f, 1f, 1f);
            }
            default:
                return 0f; // October CalculateInterpolationValue default branch.
        }
    }
}
