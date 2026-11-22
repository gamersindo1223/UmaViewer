using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

public static class GachaTimelineMath
{
    // CutInTimelineController ctor 0x483FE30 / UpdateTime 0x483FA30: 30 Hz, ties to even.
    public const int TargetFps = 30;
    public static int Frame(float time) => Mathf.RoundToInt(time * TargetFps);
    public static float Seconds(int frame) => (float)frame / TargetFps;
    public static float EndTime(float duration) => Mathf.Ceil(duration * TargetFps) / TargetFps;

    public static int Find<T>(IReadOnlyList<T> keys, int frame) where T : CutInTimelineKey
    {
        if (keys == null) return -1;
        int low = 0, high = keys.Count;
        while (low < high)
        {
            int middle = low + (high - low) / 2;
            if (keys[middle]._frame <= frame) low = middle + 1;
            else high = middle;
        }
        return low - 1;
    }

    public static T Current<T>(IReadOnlyList<T> keys, int frame) where T : CutInTimelineKey
    {
        int index = Find(keys, frame);
        return index < 0 ? null : keys[index];
    }

    public static float Ratio(CutInTimelineKey from, CutInTimelineKey to,
        IReadOnlyList<InterpolateParameter> parameters, int parameter, float time)
    {
        if (from == null || to == null || to._frame <= from._frame || parameters == null || parameter >= parameters.Count) return 0f;
        // CalculateInterpolationValue 0x4827C80 reads the DESTINATION parameter's interpolation.
        var setting = parameters[parameter];
        if (setting == null || setting._interpolateType == 0) return 0f;
        float frame = setting._isUseTimeUpdate ? time * TargetFps : Frame(time);
        float ratio = Mathf.Clamp01((frame - from._frame) / (to._frame - from._frame));
        switch (setting._interpolateType)
        {
            case 1: return ratio;
            case 2: return setting._curve != null ? setting._curve.Evaluate(ratio) : ratio;
            default: throw new NotSupportedException("Cut-in easing requires its native implementation: " + setting._easingType);
        }
    }

    public static float MotionTime(float time, int keyFrame, float headTime, float speed,
        KeyBool fromEnd, KeyFloat channelHead, KeyFloat channelSpeed, float clipLength, bool loop)
    {
        // ApplyCameraMotion 0x48246B0 / body head helper 0x480DEC0: head offsets subtract.
        float offset = channelHead != null && channelHead._isValid ? channelHead._value : headTime;
        float rate = channelSpeed != null && channelSpeed._isValid ? channelSpeed._value : speed;
        float local = time - Seconds(keyFrame) - offset;
        if (fromEnd != null && fromEnd._isValid && fromEnd._value) local += clipLength;
        local *= rate;
        return loop && clipLength > 0f ? Mathf.Repeat(local, clipLength) : Mathf.Clamp(local, 0f, clipLength);
    }

    public static float CameraFov(Vector3 sampledScale, float defaultFov, float offset)
        => (sampledScale.x > 0f ? sampledScale.x : defaultFov) + offset;
}
