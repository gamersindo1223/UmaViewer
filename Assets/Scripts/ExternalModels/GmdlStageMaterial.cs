using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ModelViewer.Core
{
    internal static partial class GmdlStageMaterial
    {
        internal static void Bind(string game, ParsedMaterialMeta pm, bool masked, Func<MaterialTexRef, bool, Texture2D> texture)
        {
            var mat = pm.UnityMaterial;
            if (pm.ShaderClass == "character_eye") mat.SetFloat("_Flat", 1);
            string mode = pm.BlendMode;
            switch (game)
            {
                case "genshin":
                    if (pm.Vectors.TryGetValue("_Color", out var color)) mat.SetColor("_Color", color);
                    break;
                case "starrail": mode = StarRail(pm, texture); break;
                case "wutheringwaves": WuWa(pm, texture); break;
                case "silverpalace": SilverPalace(pm, texture); break;
            }

            bool additive = mode is "Additive" or "BLEND_Additive";
            bool modulate = mode is "Modulate" or "BLEND_Modulate";
            bool transparent = additive || modulate || mode is "Transparent" or "BLEND_Translucent" or "BLEND_AlphaComposite";
            if (transparent)
            {
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_Transparent", 1);
                mat.SetFloat("_ZWrite", pm.Floats.TryGetValue("_ZWrite", out var write) && write == 1 ? 1 : 0);
                mat.SetFloat("_SrcBlend", (float)(modulate ? BlendMode.DstColor : BlendMode.One));
                mat.SetFloat("_DstBlend", (float)(modulate ? BlendMode.Zero : additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
                if (modulate) mat.SetFloat("_Modulate", 1);
                if (modulate || additive) mat.SetFloat("_ColorMask", (float)(ColorWriteMask.All & ~ColorWriteMask.Alpha));
            }
            else if (masked) mat.SetOverrideTag("RenderType", "TransparentCutout");

            // Unity exports -1 for shader-default queues. Never submit a blended pass as opaque.
            int queue = pm.RenderQueue;
            if (queue < 0 || queue > 5000 || transparent != (queue > (int)RenderQueue.GeometryLast) ||
                (masked && queue == (int)RenderQueue.Geometry))
                queue = (int)(transparent ? RenderQueue.Transparent : masked ? RenderQueue.AlphaTest : RenderQueue.Geometry);
            mat.renderQueue = queue;
#if UNITY_ASSERTIONS
            Debug.Assert(mat.HasProperty("_OriginalDirectionalLightDir") && mat.HasProperty("_CharaColor") &&
                mat.HasProperty("_Shadows") && (mat.renderQueue > (int)RenderQueue.GeometryLast) == transparent, pm.Name);
#endif
        }
    }
}
