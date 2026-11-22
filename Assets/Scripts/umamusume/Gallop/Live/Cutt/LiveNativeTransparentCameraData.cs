using System;
using System.IO;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Exact October serialization names, TDI28509/28834; worksheet owner supplies
    // TransparentCameraKeys. These are the authored fields, not camera-name heuristics.
    [Serializable]
    public sealed class LiveTimelineKeyTransparentCameraData : LiveTimelineKeyWithInterpolate
    {
        public bool Enable;
        public bool IsOrthographic;
        public bool IsDefaultTransform;
        public float OrthographicSize = 5f; // Native ctor0x4E1EE52, bits40A00000.
    }
    [Serializable]
    public sealed class LiveTimelineKeyTransparentCameraDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyTransparentCameraData> { }

    public readonly struct LiveNativeTransparentCameraState
    {
        public readonly bool Enabled, IsOrthographic, IsDefaultTransform;
        public readonly float OrthographicSize;
        public LiveNativeTransparentCameraState(bool enabled, bool isOrthographic, float orthographicSize, bool isDefaultTransform)
        {
            if (float.IsNaN(orthographicSize) || float.IsInfinity(orthographicSize)) throw new ArgumentOutOfRangeException(nameof(orthographicSize));
            Enabled = enabled; IsOrthographic = isOrthographic; OrthographicSize = orthographicSize; IsDefaultTransform = isDefaultTransform;
        }
        public static LiveNativeTransparentCameraState NativeDefault(bool effectDemand = false)
            // AlterUpdate0x4DE535x and InitializeCamera0x4D269B5..9CF.
            => new LiveNativeTransparentCameraState(effectDemand, false, 5f, false);
    }
    public static class LiveNativeTransparentCameraDataEvaluator
    {
        /// <summary>Use the real accepted timeline integer frame for key selection and
        /// FLOAT time for size interpolation. A render/capture never advances any clock.</summary>
        public static LiveNativeTransparentCameraState Evaluate(LiveTimelineKeyTransparentCameraDataList keys,
            int currentFrame, float currentTime, TimelinePlayerMode playMode, bool effectDemand)
        {
            var state = LiveNativeTransparentCameraState.NativeDefault(effectDemand);
            Apply(keys, currentFrame, currentTime, playMode, ref state); return state;
        }
        public static void Apply(LiveTimelineKeyTransparentCameraDataList keys, int currentFrame,
            float currentTime, TimelinePlayerMode playMode, ref LiveNativeTransparentCameraState state)
        {
            if (float.IsNaN(currentTime) || float.IsInfinity(currentTime)) throw new ArgumentOutOfRangeException(nameof(currentTime));
            if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(playMode)) return;
            // Native FindCurrentKey uses the integer frame. Later ties win, matching
            // worksheet ordering; do not sort or deduplicate authored duplicate frames.
            int current = -1;
            for (int i = 0; i < keys.thisList.Count; i++)
            {
                var key = keys.thisList[i] ?? throw new InvalidDataException("Null native transparent-camera key.");
                if (key.frame <= currentFrame) current = i;
                else break;
            }
            if (current < 0) return;
            var value = keys.thisList[current];
            var next = current + 1 < keys.thisList.Count ? keys.thisList[current + 1] : null;
            float size = value.OrthographicSize;
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
                size += (next.OrthographicSize - size) * Interpolation(value, next, currentTime);
            //0x4DE3341..336C ORs Enable, then overwrites the two current-key flags.
            // A false explicit track cannot disable transparent EFFECT demand already set.
            state = new LiveNativeTransparentCameraState(state.Enabled || value.Enable, value.IsOrthographic, size, value.IsDefaultTransform);
        }
        public static float Interpolation(LiveTimelineKeyTransparentCameraData current,
            LiveTimelineKeyTransparentCameraData next, float time)
        {
            if (current == null || next == null) throw new ArgumentNullException("Native camera interpolation keys");
            // Linear(float)0x4DEEB60 converts frame/60 and frameDifference/60
            // SEPARATELY as floats, then subtracts/divides. time*60 changes rounding.
            float start = current.frame / 60f;
            float duration = unchecked(next.frame - current.frame) / 60f;
            switch (next.interpolateType)
            {
                case LiveCameraInterpolateType.Linear: return Mathf.Clamp01((time - start) / duration);
                case LiveCameraInterpolateType.Curve:
                    if (next.curve == null) throw new InvalidDataException("Native transparent-camera curve is missing.");
                    return next.curve.Evaluate(Mathf.Clamp01((time - start) / duration));
                case LiveCameraInterpolateType.Ease:
                    return LiveTimelineEasing.GetValue(next.easingType, time - start, 0f, 1f, duration);
                default: return 0f;
            }
        }
    }
}
