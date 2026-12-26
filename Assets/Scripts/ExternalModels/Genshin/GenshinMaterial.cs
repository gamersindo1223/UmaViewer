using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ModelViewer.Core
{
    internal static class GenshinMaterial
    {
        internal static void Bind(ParsedMaterialMeta pm, bool masked, Func<MaterialTexRef, bool, Texture2D> texture)
        {
            var mat = pm.UnityMaterial;
            if (pm.Diffuse == null && pm.Textures.TryGetValue("_BaseTex", out var baseTex))
            {
                pm.Diffuse = baseTex;
                mat.SetTexture("_BaseMap", texture(baseTex, !baseTex.Srgb));
            }

            if (pm.Vectors.TryGetValue("_MainTexTintColor", out var tint) || pm.Vectors.TryGetValue("_Color", out tint))
                mat.SetColor("_Color", new Color(tint.x, tint.y, tint.z, pm.BlendMode == "Transparent" ? tint.w : 1f));

            if (pm.Floats.TryGetValue("_DrawBackFace", out var backFace) && backFace > 0.5f)
            {
                pm.TwoSided = true;
                mat.SetFloat("_Cull", 0);
            }

            // Genshin _MainTexAlphaUse: 1 = AlphaTest (_MainTexAlphaCutoff), 0/2/3 = opaque (unused / emission / blush).
            if (pm.Floats.TryGetValue("_MainTexAlphaUse", out var alphaUse))
                masked = Mathf.RoundToInt(alphaUse) == 1;
            if (masked)
            {
                if (pm.Floats.TryGetValue("_MainTexAlphaCutoff", out var cut) || pm.Floats.TryGetValue("_Cutoff", out cut))
                    pm.AlphaCutoff = Mathf.Clamp01(cut);
                else if (pm.AlphaCutoff <= 0)
                    pm.AlphaCutoff = 0.5f;
                mat.SetOverrideTag("RenderType", "TransparentCutout");
            }
            else
            {
                pm.AlphaCutoff = 0;
            }
            mat.SetFloat("_Cutoff", pm.AlphaCutoff);

            bool hasFaceSdf = pm.Textures.TryGetValue("_FaceSdfMap", out var faceSdf)
                           || pm.Textures.TryGetValue("_FaceMapTex", out faceSdf);
            bool isEye = pm.ShaderClass == "character_eye";
            if (isEye)
            {
                mat.SetFloat("_LightMode", 0);
            }
            else if (hasFaceSdf)
            {
                mat.SetFloat("_LightMode", 2);
                mat.SetTexture("_FaceSdf", texture(faceSdf, true));
                if (pm.Textures.TryGetValue("_LightMapTex", out var lm))
                    mat.SetTexture("_LightMap", texture(lm, true));
                if (pm.Vectors.TryGetValue("_FirstShadowMultColor", out var shade) && Mathf.Max(shade.x, Mathf.Max(shade.y, shade.z)) > 0.05f)
                    mat.SetColor("_ShadowColor", new Color(shade.x, shade.y, shade.z, 1f));
            }
            else
            {
                mat.SetFloat("_LightMode", 1);
                if (pm.Floats.TryGetValue("_LightArea", out var area))
                    mat.SetFloat("_LightArea", Mathf.Clamp(area, 0.05f, 0.95f));
                if (pm.Floats.TryGetValue("_ShadowRampWidth", out var width))
                    mat.SetFloat("_RampWidth", Mathf.Clamp(width, 0.05f, 1f));
                if (pm.Textures.TryGetValue("_LightMapTex", out var lm))
                {
                    mat.SetTexture("_LightMap", texture(lm, true));
                    if (!pm.Floats.TryGetValue("_UseLightMapColorAO", out var useLmAo) || useLmAo > 0.5f)
                        mat.SetFloat("_UseLightMapAO", 1);
                    if (pm.Floats.TryGetValue("_UseVertexColorAO", out var useVertAo) && useVertAo > 0.5f)
                        mat.SetFloat("_UseVertexAO", 1);
                }
                bool useRamp = pm.Floats.TryGetValue("_UseShadowRamp", out var rampFlag) && rampFlag > 0.5f;
                if (useRamp && pm.Textures.TryGetValue("_PackedShadowRampTex", out var ramp))
                {
                    var lut = texture(ramp, !ramp.Srgb);
                    lut.wrapMode = TextureWrapMode.Clamp;
                    mat.SetTexture("_Ramp", lut);
                    mat.SetFloat("_UseRamp", 1);
                }
                else if (pm.Vectors.TryGetValue("_FirstShadowMultColor", out var shade) && Mathf.Max(shade.x, Mathf.Max(shade.y, shade.z)) > 0.05f)
                {
                    mat.SetColor("_ShadowColor", new Color(shade.x, shade.y, shade.z, 1f));
                }
            }

            bool transparent = pm.BlendMode == "Transparent";
            if (transparent)
            {
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_Transparent", 1);
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", pm.Floats.TryGetValue("_ZWrite", out var write) && write == 1 ? 1 : 0);
            }
            int queue = pm.RenderQueue;
            if (queue < 0 || queue > 5000 || transparent != (queue > (int)RenderQueue.GeometryLast) ||
                (masked && queue == (int)RenderQueue.Geometry))
                queue = (int)(transparent ? RenderQueue.Transparent : masked ? RenderQueue.AlphaTest : RenderQueue.Geometry);
            mat.renderQueue = queue;
        }
    }
}
