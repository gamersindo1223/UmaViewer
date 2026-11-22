using System;
using System.Text;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    /// <summary>Samples BgColor2 without scene discovery, shared frame state, or material writes.</summary>
    public static class LiveBgColor2Evaluator
    {
        // Current October GameAssembly_dump.dll: AlterUpdate_BgColor2 0x4DC3280,
        // RandomTableIndex 0x4E03450, OnLoad 0x4E033E0, blink RGB 0x4DF4010.
        // Their contracts match the older Windows RVAs retained at individual operations below.
        // BgColor2's corrected key-list carrier preserves both authored colors.
        // Loop Copy/Paste keys are already expanded in original worksheets; no runtime re-loop.

        /// <summary>
        /// Reads the native container color BEFORE emission gain/ambient/material conversion.
        /// False means the resolved stage/container is absent (native keeps the authored RGB).
        /// A missing provider for an active sync key is an integration error, not a color fallback.
        /// </summary>
        public delegate bool BlinkColorLookup(int nativeNameHash, int containerIndex, out Color color);

        public static bool TryEvaluate(string nativeGroupName, LiveTimelineKeyBgColor2DataList keys,
            int frame, TimelinePlayerMode playMode, out BgColor2UpdateInfo result,
            BlinkColorLookup blinkColor = null,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            result = default;
            // 0x49D1F30 tests LIST Disable/play mode, not individual key.attribute.
            if (nativeGroupName == null || keys == null
                || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                || !keys.EnablePlayModeTimeline(playMode)) return false;

            // Use the existing cache implementation. Native passes true to FindKeyCached;
            // no remembered key/color from another list, seek, worksheet, or reload.
            var found = keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeyBgColor2Data current)) return false;
            var next = keys.At(found.index + 1) as LiveTimelineKeyBgColor2Data;
            result = EvaluateKey(NameHash(nativeGroupName), current, next, frame, blinkColor, interpolate);
            return true;
        }

        public static BgColor2UpdateInfo EvaluateKey(int nativeNameHash,
            LiveTimelineKeyBgColor2Data current, LiveTimelineKeyBgColor2Data next, int frame,
            BlinkColorLookup blinkColor = null,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            Color color1 = current.color1;
            Color color2 = current.color2;
            if (current.IsSyncBlinkLightToColor1 || current.IsSyncBlinkLightToColor2)
            {
                if (blinkColor == null)
                    throw new InvalidOperationException("BgColor2 blink-sync requires a resolved native container color lookup.");
                // Native consumes the serialized/OnLoad-resolved hash, NOT Animator.StringToHash
                // and NOT a renderer's emitted color. Both colors share exactly one lookup.
                if (blinkColor(current.BlinkLightNameHash, current.BlinkLightContainerIndex, out var source))
                {
                    Color rgb = AdjustBlinkColor(source, current.BlinkLightBrightnessPower,
                        current.IsAdjustedBlinkLightColor);
                    if (current.IsSyncBlinkLightToColor1) color1 = ReplaceRgb(color1, rgb);
                    if (current.IsSyncBlinkLightToColor2) color2 = ReplaceRgb(color2, rgb);
                }
            }

            var result = new BgColor2UpdateInfo
            {
                TimelineNameHash = nativeNameHash,
                color1 = color1,
                color2 = color2,
                value = LoadedPower(current),
                // RandomTableIndex 0x4A109F0 uses MOVSX (signed high halfword), not ushort.
                rndValueIdx = unchecked((short)((int)current.attribute >> 16))
            };
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float ratio = interpolate != null ? interpolate(current, next, frame)
                    : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                // The NEXT key owns interpolation AND each sync-to-color suppression gate.
                // Curve/ease overshoot is preserved. There is no Color.Lerp clamp or ×power.
                if (!next.IsSyncBlinkLightToColor1) result.color1 = Lerp(color1, next.color1, ratio);
                if (!next.IsSyncBlinkLightToColor2) result.color2 = Lerp(color2, next.color2, ratio);
                result.value += (LoadedPower(next) - result.value) * ratio;
            }
            return result;
        }

        private static float LoadedPower(LiveTimelineKeyBgColor2Data key)
        {
            // OnLoad 0x4A10980 restores positive f32 into power, then sets f32=-1.
            // Honor that value without mutating the source key during per-frame evaluation.
            return key.f32 > 0f ? key.f32 : key.power;
        }

        public static Color AdjustBlinkColor(Color color, float brightnessPower, bool adjusted)
        {
            // TryGetBlinkLightColorRGB 0x4A02FE0: HSV V scaling with HDR=true; optional +1 RGB.
            // The comparison is 0x1F67290's inclusive +/-1e-6 range around 1, NOT Mathf.Approximately.
            // It never modifies either timeline color's alpha.
            if (!(brightnessPower >= 1f - 0.000001f && brightnessPower <= 1f + 0.000001f))
            {
                Color.RGBToHSV(color, out float h, out float s, out float v);
                Color scaled = Color.HSVToRGB(h, s, v * brightnessPower, true);
                color = ReplaceRgb(color, scaled);
            }
            if (adjusted)
            {
                color.r += 1f;
                color.g += 1f;
                color.b += 1f;
            }
            return color;
        }

        private static Color ReplaceRgb(Color original, Color rgb)
        {
            return new Color(rgb.r, rgb.g, rgb.b, original.a);
        }

        private static Color Lerp(Color from, Color to, float ratio)
        {
            return new Color(from.r + (to.r - from.r) * ratio,
                from.g + (to.g - from.g) * ratio,
                from.b + (to.b - from.b) * ratio,
                from.a + (to.a - from.a) * ratio);
        }

        public static int NameHash(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            // Cutt.FNVHash.Generate/.cctor 0x4A3B4C0/0x4A3B5C0: UTF8 FNV-1, multiply THEN xor.
            uint hash = 2166136261u;
            foreach (byte value in Encoding.UTF8.GetBytes(name))
                hash = unchecked(hash * 16777619u) ^ value;
            return unchecked((int)hash);
        }
    }
}
