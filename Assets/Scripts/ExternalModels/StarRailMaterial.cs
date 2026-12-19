using System;
using UnityEngine;

namespace ModelViewer.Core
{
    internal static partial class GmdlStageMaterial
    {
        static string StarRail(ParsedMaterialMeta pm, Func<MaterialTexRef, bool, Texture2D> texture)
        {
            var mat = pm.UnityMaterial;
            // Character Stencil Clear has no visible surface. No GMDL pass owns Live's stencil.
            if (pm.ShaderClass == "character_stencil_mask")
            {
                mat.SetFloat("_ColorMask", 0);
                mat.SetFloat("_ZWrite", 0);
                return pm.BlendMode;
            }
            // CharacterEyeShadow is exported as opaque with no albedo, unlike an iris material.
            if (pm.GameShader.EndsWith("/CharacterEyeShadow", StringComparison.Ordinal) &&
                pm.Vectors.TryGetValue("_EyeShadowColor", out var eye))
            {
                mat.SetColor("_Color", eye);
                mat.SetFloat("_ShadowOverlay", 1);
                return "Transparent";
            }
            if (pm.Floats.TryGetValue("_AlphaTestThreshold", out var cutoff) || pm.Floats.TryGetValue("_AlphaCutoff", out cutoff))
                pm.AlphaCutoff = cutoff;
            if (pm.Floats.TryGetValue("_Opaqueness", out var opacity) || pm.Floats.TryGetValue("_Alpha", out opacity))
                mat.SetFloat("_Opacity", Mathf.Clamp01(opacity));
            if (pm.Vectors.TryGetValue("_Color", out var tint) || pm.Vectors.TryGetValue("_MainColor", out tint))
                mat.SetColor("_Color", tint);
            if (pm.Vectors.TryGetValue("_BackColor", out var back)) mat.SetColor("_BackColor", back);
            if (pm.Vectors.TryGetValue("_ShadowColor", out var shade) || pm.Vectors.TryGetValue("_DarkColor", out shade))
                mat.SetColor("_ShadowColor", shade);
            if (pm.Floats.TryGetValue("_ShadowThreshold", out var width)) mat.SetFloat("_HalfWidth", Mathf.Max(0, width));
            if (pm.Floats.TryGetValue("_ShadowRamp", out var step)) mat.SetFloat("_Threshold", Mathf.Clamp01(step));
            if (pm.ShaderClass == "character_face" && pm.Textures.TryGetValue("_FaceMap", out var face))
                mat.SetTexture("_EyeMask", texture(face, true)); // StarRailCharacterFace: R excludes eyes from face shading.

            // StarRailCommon.SampleSRRamp: each material ID owns two rows, hair has one pair.
            if (pm.Textures.TryGetValue("_DiffuseRampMultiTex", out var ramp) || pm.Textures.TryGetValue("_DiffuseRampTex", out ramp))
            {
                var lut = texture(ramp, !ramp.Srgb);
                mat.SetTexture("_Ramp", lut);
                mat.SetFloat("_RampStrength", 1);
                mat.SetFloat("_RampBands", Mathf.Max(1, lut.height / 2));
                if (pm.Textures.TryGetValue("_LightMap", out var light)) mat.SetTexture("_LightMap", texture(light, true));
            }
            return pm.BlendMode;
        }
    }
}
