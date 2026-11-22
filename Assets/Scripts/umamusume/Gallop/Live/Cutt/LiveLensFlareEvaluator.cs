using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October TDI28422/28790/28882. Field and flag spelling must match bundled .cutt data.
    [Serializable]
    public sealed class LiveTimelineKeyLensFlareData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 offset;
        public Color color;
        public float brightness, fadeSpeed;
        public bool enableParameter, enableFlare, IsAutoBrightness, IsOverridePosition;
        public bool IsScreenFit => ((int)attribute & 65536) != 0;
    }
    [Serializable]
    public sealed class LiveTimelineKeyLensFlareDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLensFlareData> { }
    [Serializable]
    public sealed class LiveTimelineLensFlareData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyLensFlareDataList keys;
    }

    public static class LiveLensFlareEvaluator
    {
        // AlterUpdate_LensFlare0x4DD20D0 interpolates all continuous fields unclamped;
        // enable/parameter/auto/override/screen-fit always come from CURRENT key.
        public static LensFlareUpdateInfo Evaluate(string name, LiveTimelineKeyLensFlareData current,
            LiveTimelineKeyLensFlareData next, int frame,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            var result = new LensFlareUpdateInfo
            {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(name), offset = current.offset,
                color = current.color, brightness = current.brightness, fadeSpeed = current.fadeSpeed,
                enable = current.enableFlare, enableParameter = current.enableParameter,
                IsAutoBrightness = current.IsAutoBrightness, IsOverridePosition = current.IsOverridePosition,
                IsScreenFit = current.IsScreenFit
            };
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float t = interpolate != null ? interpolate(current, next, frame)
                    : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                result.offset = Vector3.LerpUnclamped(current.offset, next.offset, t);
                result.color = Color.LerpUnclamped(current.color, next.color, t);
                result.brightness = Mathf.LerpUnclamped(current.brightness, next.brightness, t);
                result.fadeSpeed = Mathf.LerpUnclamped(current.fadeSpeed, next.fadeSpeed, t);
            }
            return result;
        }
    }
}
