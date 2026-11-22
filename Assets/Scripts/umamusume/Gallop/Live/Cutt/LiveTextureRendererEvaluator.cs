using System;
using System.Text;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    /// <summary>Native texture/renderer evaluation, independent of scene discovery and Director.</summary>
    public static class LiveTextureRendererEvaluator
    {
        // All RVAs in these helpers are from WindowsApp/dump_windows.cs and its matching
        // GameAssembly_rebased_fresh.dll. Newer artifacts/dump.cs is schema evidence only.
        // Cutt.FNVHash.Generate/.cctor: 0x4A3B4C0/0x4A3B5C0, UTF8, multiply THEN xor (FNV-1).
        public static int NameHash(string nativeLabel)
        {
            if (nativeLabel == null) throw new ArgumentNullException(nameof(nativeLabel));
            uint hash = 2166136261u;
            foreach (byte value in Encoding.UTF8.GetBytes(nativeLabel))
                hash = unchecked(hash * 16777619u) ^ value;
            return unchecked((int)hash);
        }

        public static bool IsEnabled(ILiveTimelineKeyDataList keys, TimelinePlayerMode playMode)
        {
            // AlterUpdate_TextureAnimationControl 0x49F0970 and RendererControl 0x49EEFD0
            // gate on LIST attributes and play mode. Neither tests the individual key.attribute.
            return keys != null && !keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                && keys.EnablePlayModeTimeline(playMode);
        }

        public static bool TryEvaluateTexture(LiveTimelineTextureAnimationData source, int frame,
            TimelinePlayerMode playMode, out TextureAnimationUpdateInfo result,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            result = default;
            if (source == null || !IsEnabled(source.keys, playMode)) return false;
            var found = source.keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeyTextureAnimationData current)) return false;
            result = EvaluateTextureKey(source, current,
                source.keys.At(found.index + 1) as LiveTimelineKeyTextureAnimationData, frame, interpolate);
            return true;
        }

        internal static TextureAnimationUpdateInfo EvaluateTextureKey(LiveTimelineTextureAnimationData source,
            LiveTimelineKeyTextureAnimationData current, LiveTimelineKeyTextureAnimationData next, int frame,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate)
        {
            var result = new TextureAnimationUpdateInfo
            {
                data = source,
                // 0x49F0970 -> FrameToSecond 0x49FC3A0 (60 Hz), relative to CURRENT key.
                progressTime = (frame - current.frame) / LiveTimelineControl.kTargetFpsF,
                textureName = current.textureName,
                textureNameEmpty = current.textureNameEmpty,
                textureID = current.textureID,
                offset = current.offset,
                tiling = current.tiling,
                scrollSpeed = current.scrollSpeed,
                scrollInterval = current.scrollInterval
            };
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                float ratio = interpolate != null ? interpolate(current, next, frame)
                    : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
                // Native scalar operations are NOT Lerp (which would clamp curve/ease overshoot).
                result.scrollSpeed = current.scrollSpeed + (next.scrollSpeed - current.scrollSpeed) * ratio;
                result.scrollInterval = current.scrollInterval + (next.scrollInterval - current.scrollInterval) * ratio;
            }
            return result;
        }

        public static bool TryEvaluateRenderer(LiveTimelineRendererData source, int frame,
            TimelinePlayerMode playMode, out RendererUpdateInfo result)
        {
            result = default;
            if (source == null || source.name == null || !IsEnabled(source.keys, playMode)) return false;
            var found = source.keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeyRendererData current)) return false;
            // 0x49EEFD0: current renderEnable only; interpolation fields do not tween visibility.
            result.TimelineNameHash = NameHash(source.name);
            result.renderEnable = current.renderEnable;
            return true;
        }

        public static Vector2 CalculateTextureOffset(TextureAnimationUpdateInfo info)
        {
            // StageController.UpdateMaterialTextureAnimaionCommon 0x49C7670 (sic).
            // Interval is in FRAMES, zero means NO scroll, conversion is truncation toward zero.
            var offset = info.offset;
            if (info.scrollInterval != 0f)
            {
                int step = (int)((info.progressTime * LiveTimelineControl.kTargetFpsF) / info.scrollInterval);
                offset += info.scrollSpeed * step;
            }
            // Native 0x4500C0 is fmodf, including signed negative remainders. NOT Mathf.Repeat.
            offset.x %= 1f;
            offset.y %= 1f;
            return offset;
        }
    }
}
