using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October AlterUpdate_BgColor1 0x4DC29E0: keep raw character endpoints for
    // per-slot palette resolution; the other continuous fields interpolate without clamping.
    public static class LiveBgColor1Evaluator
    {
        public static BgColor1UpdateInfo Evaluate(LiveTimelineBgColor1Data group,
            LiveTimelineKeyBgColor1Data current, LiveTimelineKeyBgColor1Data next, int frame,
            LiveBgColor2Evaluator.BlinkColorLookup blinkColor = null,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            if (current == null) throw new ArgumentNullException(nameof(current));
            int hash = LiveBgColor2Evaluator.NameHash(group.name);
            bool character = LiveCharacterColor.TryGetFlags(hash, 0, out _);
            Color color = current.color;
            if (!character && current.IsSyncBlinkLight)
            {
                if (blinkColor == null) throw new InvalidOperationException("BgColor1 blink sync requires the native light-container lookup.");
                if (blinkColor(current.BlinkLightNameHash, current.BlinkLightContainerIndex, out var source))
                {
                    var rgb = LiveBgColor2Evaluator.AdjustBlinkColor(source, current.BlinkLightBrightnessPower, current.IsAdjustedBlinkLightColor);
                    color.r = rgb.r; color.g = rgb.g; color.b = rgb.b;
                }
            }
            var info = new BgColor1UpdateInfo
            {
                TimelineNameHash = hash,
                TargetCharaIdArray = group.TargetCharaIdArray,
                TargetDressIdArray = group.TargetDressIdArray,
                color = color,
                colorPower = LoadedPower(current),
                scale = current.scale,
                Saturation = current.Saturation,
                flags = current.flags,
                toonDarkColor = current.toonDarkColor,
                toonBrightColor = current.toonBrightColor,
                vertexColorToonPower = current.vertexColorToonPower,
                outlineWidthPower = current.outlineWidthPower,
                outlineColor = current.outlineColor,
                outlineColorBlend = current.outlineColorBlend,
                LightBlendMode = current.LightBlendMode,
                IsSilhouette = current.IsSilhouette,
                IsProjector = current.IsProjector,
                CurrentColorType = current.ColorType,
                CurrentColor = current.color,
                CurrentFlags = current.flags,
                NextColorType = current.ColorType,
                NextColor = current.color,
                NextFlags = current.flags,
                IsSyncBlinkLight = current.IsSyncBlinkLight,
                IsSyncBlinkLightNext = next != null && next.IsSyncBlinkLight,
                IsAdjustedBlinkLightColor = current.IsAdjustedBlinkLightColor,
                BlinkLightNameHash = current.BlinkLightNameHash,
                BlinkLightContainerIndex = current.BlinkLightContainerIndex,
                BlinkLightBrightnessPower = current.BlinkLightBrightnessPower
            };
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float t = interpolate != null ? interpolate(current, next, frame)
                    : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                if (!character && !next.IsSyncBlinkLight) info.color = Color.LerpUnclamped(color, next.color, t);
                info.colorPower = Mathf.LerpUnclamped(info.colorPower, LoadedPower(next), t);
                info.scale = Mathf.LerpUnclamped(current.scale, next.scale, t);
                info.Saturation = Mathf.LerpUnclamped(current.Saturation, next.Saturation, t);
                info.toonDarkColor = Color.LerpUnclamped(current.toonDarkColor, next.toonDarkColor, t);
                info.toonBrightColor = Color.LerpUnclamped(current.toonBrightColor, next.toonBrightColor, t);
                info.vertexColorToonPower = Mathf.LerpUnclamped(current.vertexColorToonPower, next.vertexColorToonPower, t);
                info.outlineWidthPower = Mathf.LerpUnclamped(current.outlineWidthPower, next.outlineWidthPower, t);
                info.outlineColor = Color.LerpUnclamped(current.outlineColor, next.outlineColor, t);
                info.BlinkLightBrightnessPower = Mathf.LerpUnclamped(current.BlinkLightBrightnessPower, next.BlinkLightBrightnessPower, t);
                info.InterpolateRatio = t;
                info.NextColorType = next.ColorType;
                info.NextColor = next.color;
                info.NextFlags = next.flags;
            }
            return info;
        }

        // OnLoad0x4E031F0 restores a positive f32 power. Sample without altering the authored key.
        static float LoadedPower(LiveTimelineKeyBgColor1Data key) => key.f32 > 0 ? key.f32 : key.power;
    }
}
