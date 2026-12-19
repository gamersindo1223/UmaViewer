using System;
using UnityEngine;

namespace ModelViewer.Core
{
    internal static partial class GmdlStageMaterial
    {
        static void WuWa(ParsedMaterialMeta pm, Func<MaterialTexRef, bool, Texture2D> texture)
        {
            var mat = pm.UnityMaterial;
            if (pm.Vectors.TryGetValue("BaseColorTint", out var tint) || pm.Vectors.TryGetValue("BaseColor", out tint))
                mat.SetColor("_Color", tint);
            if (pm.Floats.TryGetValue("OpacityIntensity", out var opacity) || pm.Floats.TryGetValue("Opacity", out opacity))
                mat.SetFloat("_Opacity", Mathf.Max(0, opacity)); // Cutouts can amplify packed MainTex.a before testing.
            if (pm.ShaderClass == "character_eye") return;

            bool Enabled(string key) => pm.Switches.TryGetValue(key, out var on) && on;
            if (pm.Floats.TryGetValue("ShadowProcess", out var step)) mat.SetFloat("_Threshold", step);
            if (pm.Floats.TryGetValue("ShadowWidth", out var width)) mat.SetFloat("_HalfWidth", Mathf.Max(0, width));
            if (Enabled("UseExtraShadowColor") && pm.Vectors.TryGetValue("ExtraShadowColor", out var extra))
                mat.SetColor("_ShadowColor", extra);
            else if (pm.Vectors.TryGetValue("ShadowColor", out var shade)) mat.SetColor("_ShadowColor", shade);

            // Do not apply a skin-only LUT across an entire mixed clothing atlas.
            if (!Enabled("UseRampColor") || (Enabled("UseOnlySkinRampColor") && pm.ShaderClass != "character_face") ||
                !pm.Textures.TryGetValue("Ramp", out var ramp) || !pm.Floats.TryGetValue("RampInt", out var strength) || strength <= 0 ||
                !(pm.Floats.TryGetValue("Param", out var band) || pm.Floats.TryGetValue("RampIndex", out band))) return;
            // WuWaCommon.SampleWuWaRamp: five bands from the top, Unity V starts at the bottom.
            mat.SetTexture("_Ramp", texture(ramp, !ramp.Srgb));
            mat.SetFloat("_RampRow", 1 - (Mathf.Clamp(Mathf.Floor(band + .5f), 0, 4) + .5f) / 5);
            mat.SetFloat("_RampStrength", strength);
            if (pm.Floats.TryGetValue("RampPosition", out var position)) mat.SetFloat("_RampOffset", position - .5f);
        }
    }
}
