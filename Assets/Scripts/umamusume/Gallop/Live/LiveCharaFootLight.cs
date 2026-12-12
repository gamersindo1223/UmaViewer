using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // October 0x4DBEBC0 -> 0x4D2A660 -> 0x4D76340: per-actor shader foot light,
    // not overlapping Unity point lights. Authored key arrays remain unchanged.
    public static class LiveCharaFootLight
    {
        public static readonly int ParameterId = Shader.PropertyToID("_HightLightParam");
        public static readonly int ColorId = Shader.PropertyToID("_HightLightColor");
        private static readonly List<Material> SharedMaterialsScratch = new List<Material>(8);
        private const float MinimumHeight = 0.000001f; // 0x4D763B1, RVA0x6150D34 bits0x358637BD.

        public static void Dispatch(LiveTimelineKeyCharaFootLightDataList keys, int frame,
            CharaFootLightUpdateInfoDelegate onUpdate)
        {
            if (keys == null || onUpdate == null) return;
            // 0x4DBF0BE: Disable resets every actor; this channel has no play-mode gate.
            bool disabled = keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable);
            LiveTimelineKeyCharaFootLightData current = null;
            LiveTimelineKeyCharaFootLightData next = null;
            if (!disabled)
            {
                LiveTimelineControl.FindTimelineKey(out var currentKey, out var nextKey, keys, frame);
                current = currentKey as LiveTimelineKeyCharaFootLightData;
                next = nextKey as LiveTimelineKeyCharaFootLightData;
                if (current == null) return;
            }
            bool interpolate = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            float t = interpolate ? LiveTimelineControl.CalculateInterpolationValue(current, next, frame) : 0f;
            for (int slot = 0; slot < LiveTimelineKeyCharaFootLightData.LENGTH; slot++)
            {
                CharaFootLightUpdateInfo.Initialize(out var info);
                info.CharacterIndex = slot;
                if (!disabled && LiveCharaSlots.Contains(current.positionFlag, slot))
                {
                    info.hightMax = current.hightMax[slot];
                    info.lightColor = current.lightColor[slot];
                    info.LightBlendMode = current.LightBlendModeArray[slot];
                    info.Easing = current.EasingArray[slot];
                    if (interpolate)
                    {
                        // 0x4DBEE9A..0x4DBEF45: unclamped components, including alpha; current modes.
                        info.hightMax = Mathf.LerpUnclamped(info.hightMax, next.hightMax[slot], t);
                        info.lightColor = Color.LerpUnclamped(info.lightColor, next.lightColor[slot], t);
                    }
                }
                onUpdate(ref info);
            }
        }

        public static Vector4 BuildParameter(float bodyWorldY, CharaFootLightUpdateInfo info)
        {
            // 0x4D76415..0x4D76497 / ShaderManager IDs266,267.
            float height = info.hightMax > MinimumHeight ? info.hightMax : MinimumHeight;
            return new Vector4(bodyWorldY, height, (float)info.Easing, (float)info.LightBlendMode);
        }

        public static void Apply(Renderer renderer, float bodyWorldY, CharaFootLightUpdateInfo info,
            MaterialPropertyBlock block)
        {
            if (renderer == null) return;
            if (block == null) throw new ArgumentNullException(nameof(block));
            Vector4 parameter = BuildParameter(bodyWorldY, info);
            renderer.GetPropertyBlock(block);
            block.SetVector(ParameterId, parameter);
            block.SetColor(ColorId, info.lightColor);
            renderer.SetPropertyBlock(block);
            // Existing indexed blocks override renderer-wide state. Merge only present overrides;
            // creating absent ones would mask unrelated GlobalLight/BgColor1 properties.
            SharedMaterialsScratch.Clear();
            renderer.GetSharedMaterials(SharedMaterialsScratch);
            int materialCount = SharedMaterialsScratch.Count;
            SharedMaterialsScratch.Clear();
            for (int materialIndex = 0; materialIndex < materialCount; materialIndex++)
            {
                renderer.GetPropertyBlock(block, materialIndex);
                if (block.isEmpty) continue;
                block.SetVector(ParameterId, parameter);
                block.SetColor(ColorId, info.lightColor);
                renderer.SetPropertyBlock(block, materialIndex);
            }
        }
    }
}
