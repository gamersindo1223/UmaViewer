using System;
using UnityEngine;

namespace ModelViewer.Core
{
    internal static partial class GmdlStageMaterial
    {
        static void SilverPalace(ParsedMaterialMeta pm, Func<MaterialTexRef, bool, Texture2D> texture)
        {
            var mat = pm.UnityMaterial;
            if (pm.Vectors.TryGetValue("BaseMap Color", out var tint)) mat.SetColor("_Color", tint);
            if (pm.Vectors.TryGetValue("BaseMap Color_Backface", out var back)) mat.SetColor("_BackColor", back);
            string opacityKey = pm.BlendMode == "BLEND_Masked" ? "Opacity Masked Value" : "Opacity Translucent Value";
            if (pm.Floats.TryGetValue("Opacity", out var opacity) || pm.Floats.TryGetValue(opacityKey, out opacity))
                mat.SetFloat("_Opacity", Mathf.Clamp01(opacity));

            // SilverPalaceCharacterEye: the translucent cornea shares the pupil's BaseMap.
            // Its actual coverage is MatcapMap.a at the view-space normal, not another pupil.
            if (pm.ShaderClass == "character_eye" && pm.BlendMode == "BLEND_Translucent" &&
                pm.Textures.TryGetValue("MatcapMap", out var gloss))
            {
                mat.SetTexture("_BaseMap", texture(gloss, !gloss.Srgb));
                mat.SetFloat("_ViewUV", 1);
                if (pm.Vectors.TryGetValue("Matcap Color", out var color)) mat.SetColor("_Color", color);
                if (pm.Floats.TryGetValue("Matcap Intensity Light", out var intensity)) mat.SetFloat("_Intensity", intensity);
            }
            // SilverPalaceCharacterBody: DividingLine Smooth spans both sides of the offset.
            if (pm.Floats.TryGetValue("DividingLine Offset", out var step)) mat.SetFloat("_Threshold", step);
            if (pm.Floats.TryGetValue("DividingLine Width", out var width) || pm.Floats.TryGetValue("DividingLine Width Hard", out width) ||
                pm.Floats.TryGetValue("DividingLine Smooth", out width)) mat.SetFloat("_HalfWidth", Mathf.Max(0, width) * .5f);
            if (pm.Floats.TryGetValue("Shadow Intensity", out var strength)) mat.SetFloat("_Shadows", Mathf.Clamp01(strength));
            // Empty ShadowMap Color slots are not black albedo multipliers.
            if (pm.Vectors.TryGetValue("ShadowMap Color", out var shade) && shade.w > 0) mat.SetColor("_ShadowColor", shade);
        }
    }
}
