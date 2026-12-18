// Adapted from WutheringWaves/tools/extractor/MaterialInspector.cs @ dc9a850011e90197f06519ee1acefea8fd28df65.
using CUE4Parse.UE4.Assets.Exports.Material;
using CUE4Parse.UE4.Assets.Exports.Texture;
using CUE4Parse.UE4.Assets.Objects;
using CUE4Parse_Conversion.Options;
using CUE4Parse_Conversion.Textures;

namespace UmaViewer.Import.WuWa;

internal sealed record ExtractedTextureInfo(string RelFile, int Width, int Height, string PixelFormat);

internal static class MaterialInspector
{
    public static Dictionary<string, object?> ExtractMaterialRecord(
        UUnrealMaterial? mat,
        int index,
        string slotName,
        Dictionary<string, ExtractedTextureInfo> extractedTextures,
        string outDir,
        ExportOptions exportOptions)
    {
        if (mat == null)
            return new() { ["index"] = index, ["name"] = slotName, ["slotName"] = slotName, ["textures"] = new Dictionary<string, object>() };

        // Walk parent chain from leaf MIC up to master UMaterial
        var chain = new List<UMaterialInterface>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        UMaterialInterface? cur = mat as UMaterialInterface;
        while (cur != null && visited.Add(cur.GetPathName()))
        {
            chain.Add(cur);
            if (cur is UMaterialInstance mi && mi.Parent != null && mi.Parent.TryLoad<UMaterialInterface>(out var parent))
                cur = parent;
            else
                break;
        }

        var parentChainNames = chain.Select(m => m.GetPathName()).ToList();
        var master = chain.LastOrDefault();
        var masterName = master?.Name ?? mat.Name;

        var floats = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        var vectors = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);
        var switches = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var texObjects = new Dictionary<string, UTexture>(StringComparer.OrdinalIgnoreCase);

        EBlendMode blendMode = EBlendMode.BLEND_Opaque;
        string shadingModelStr = "MSM_DefaultLit";
        bool twoSided = false;
        bool isBackFace = false;
        bool isCharacterHairMat = false;
        int kuroRenderQueue = 180;
        float clipValue = 0.3333f;

        // Apply master UMaterial defaults first, then MIC overrides from root -> leaf
        for (int ci = chain.Count - 1; ci >= 0; ci--)
        {
            var node = chain[ci];
            if (node is UMaterial uMat)
            {
                blendMode = uMat.BlendMode;
                twoSided = uMat.TwoSided;
                clipValue = uMat.GetOrDefault("OpacityMaskClipValue", 0.3333f);
                var rawShading = TryGetRawPropertyString(uMat.Properties, "ShadingModel");
                if (!string.IsNullOrEmpty(rawShading))
                    shadingModelStr = rawShading;
            }

            if (node is UMaterialInstance mi)
            {
                // Read raw BasePropertyOverrides struct to capture Kuro custom ShadingModels
                // (MSM_ToonCommon, MSM_ToonHair, MSM_ToonFace, MSM_ToonOutline, etc.) and bIsBackFace/RenderQueue
                if (mi.TryGetValue(out FStructFallback bpo, "BasePropertyOverrides"))
                {
                    bool ovBlend = bpo.GetOrDefault("bOverride_BlendMode", false);
                    bool ovTwoSided = bpo.GetOrDefault("bOverride_TwoSided", false);
                    bool ovClip = bpo.GetOrDefault("bOverride_OpacityMaskClipValue", false);

                    if (ovBlend) blendMode = bpo.GetOrDefault("BlendMode", blendMode);
                    if (ovTwoSided) twoSided = bpo.GetOrDefault("TwoSided", false);
                    if (ovClip) clipValue = bpo.GetOrDefault("OpacityMaskClipValue", clipValue);

                    var rawSm = TryGetRawPropertyString(bpo.Properties, "ShadingModel");
                    if (!string.IsNullOrEmpty(rawSm))
                        shadingModelStr = rawSm;

                    if (bpo.TryGetValue(out int rq, "RenderQueue"))
                        kuroRenderQueue = rq;
                    if (bpo.TryGetValue(out bool bf, "bIsBackFace"))
                        isBackFace = bf;
                    if (bpo.TryGetValue(out bool chm, "bIsCharacterHairMat"))
                        isCharacterHairMat = chm;
                }
                else if (mi.BasePropertyOverrides is { } ov)
                {
                    if (ov.bOverride_BlendMode) blendMode = ov.BlendMode;
                    if (ov.bOverride_TwoSided) twoSided = ov.TwoSided;
                    if (ov.bOverride_OpacityMaskClipValue) clipValue = ov.OpacityMaskClipValue;
                }

                if (mi.StaticParameters?.StaticSwitchParameters != null)
                {
                    foreach (var sw in mi.StaticParameters.StaticSwitchParameters)
                    {
                        if (!string.IsNullOrEmpty(sw.Name))
                            switches[sw.Name] = sw.Value;
                    }
                }
            }

            if (node is UMaterialInstanceConstant mic)
            {
                foreach (var sp in mic.ScalarParameterValues)
                {
                    if (!string.IsNullOrEmpty(sp.Name))
                        floats[sp.Name] = sp.ParameterValue;
                }
                foreach (var vp in mic.VectorParameterValues)
                {
                    if (!string.IsNullOrEmpty(vp.Name) && vp.ParameterValue is { } col)
                        vectors[vp.Name] = [col.R, col.G, col.B, col.A];
                }
                foreach (var tp in mic.TextureParameterValues)
                {
                    if (string.IsNullOrEmpty(tp.Name)) continue;
                    if (tp.ParameterValue is { IsNull: false } && tp.ParameterValue.TryLoad<UTexture>(out var tex))
                    {
                        texObjects[tp.Name] = tex;
                    }
                }
            }
        }

        // Only fall back to master ReferencedTextures for raw UMaterial assets (never pollute MICs with default white/engine debug textures)
        if (texObjects.Count == 0 && mat is UMaterial rawMaster && rawMaster.ReferencedTextures != null)
        {
            int ti = 0;
            foreach (var rt in rawMaster.ReferencedTextures)
            {
                if (rt != null && rt.TryLoad<UTexture>(out var ut))
                {
                    var p = ut.GetPathName();
                    if (p.StartsWith("Engine/", StringComparison.OrdinalIgnoreCase) ||
                        ut.Name.StartsWith("T_Default", StringComparison.OrdinalIgnoreCase))
                        continue;
                    texObjects.TryAdd($"RefTex_{ti}_{ut.Name}", ut);
                }
                ti++;
            }
        }

        var finalTextures = new Dictionary<string, object>();
        foreach (var (paramName, tex) in texObjects.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase))
        {
            var texPath = tex.GetPathName();
            if (!extractedTextures.TryGetValue(texPath, out var cached))
            {
                // Only generated names reach the filesystem, never asset or parameter strings.
                var relFile = $"textures/{extractedTextures.Count}.png";
                var decoded = tex.Decode(exportOptions) ?? throw new InvalidDataException("Missing texture pixels.");
                var png = decoded.Encode(exportOptions, out _);
                using var file = new FileStream(Path.Combine(outDir, relFile), FileMode.CreateNew, FileAccess.Write);
                file.Write(png);
                cached = new ExtractedTextureInfo(relFile, decoded.Width, decoded.Height, tex.Format.ToString());
                extractedTextures.Add(texPath, cached);
            }

            finalTextures[paramName] = new
            {
                file = cached.RelFile,
                assetName = tex.Name,
                assetPath = texPath,
                srgb = tex.SRGB,
                width = cached.Width,
                height = cached.Height,
                pixelFormat = cached.PixelFormat,
                role = InferTextureRole(paramName, tex.Name)
            };
        }

        var shaderClass = ClassifyShader(mat.Name, slotName, masterName, shadingModelStr, parentChainNames, blendMode, isCharacterHairMat);
        var (unityBlend, renderQueue) = MapBlendMode(blendMode);
        var keywords = switches.Where(kv => kv.Value).Select(kv => kv.Key).OrderBy(k => k).ToList();
        var cullMode = isBackFace ? "Front" : (twoSided ? "Off" : "Back");

        return new Dictionary<string, object?>
        {
            ["index"] = index,
            ["name"] = mat.Name,
            ["slotName"] = slotName,
            ["assetPath"] = mat.GetPathName(),
            ["gameShader"] = masterName,
            ["masterPath"] = master?.GetPathName() ?? "",
            ["shaderClass"] = shaderClass,
            ["parentChain"] = parentChainNames,
            ["blendMode"] = unityBlend,
            ["ueBlendMode"] = blendMode.ToString(),
            ["shadingModel"] = shadingModelStr,
            ["cullMode"] = cullMode,
            ["twoSided"] = twoSided,
            ["isBackFace"] = isBackFace,
            ["renderQueue"] = renderQueue,
            ["kuroRenderQueue"] = kuroRenderQueue,
            ["opacityMaskClipValue"] = clipValue,
            ["keywords"] = keywords,
            ["switches"] = switches,
            ["floats"] = floats.OrderBy(kv => kv.Key).ToDictionary(kv => kv.Key, kv => kv.Value),
            ["vectors"] = vectors.OrderBy(kv => kv.Key).ToDictionary(kv => kv.Key, kv => kv.Value),
            ["textures"] = finalTextures
        };
    }

    private static string? TryGetRawPropertyString(List<FPropertyTag> props, string name)
    {
        foreach (var p in props)
        {
            if (p.Name.Text.Equals(name, StringComparison.OrdinalIgnoreCase) && p.Tag != null)
            {
                var val = p.Tag.GenericValue;
                if (val != null)
                {
                    var s = val.ToString();
                    if (!string.IsNullOrEmpty(s))
                    {
                        var colon = s.LastIndexOf("::", StringComparison.Ordinal);
                        return colon >= 0 ? s[(colon + 2)..] : s;
                    }
                }
            }
        }
        return null;
    }

    // Original viewer material and texture labels are heuristics, not shader exports.
    private static string ClassifyShader(
        string matName,
        string slotName,
        string masterName,
        string shadingModel,
        List<string> parentChain,
        EBlendMode blendMode,
        bool isCharacterHairMat)
    {
        var sm = shadingModel.ToLowerInvariant();
        var master = masterName.ToLowerInvariant();
        var all = (matName + " " + slotName + " " + masterName + " " + string.Join(" ", parentChain)).ToLowerInvariant();

        if (master.Contains("outline") || sm.Contains("outline") || slotName.StartsWith("OL_", StringComparison.OrdinalIgnoreCase))
            return "character_outline";
        if (master.Contains("eye") || all.Contains("_eye") || slotName.Equals("MI_Eye", StringComparison.OrdinalIgnoreCase))
            return "character_eye";
        if (master.Contains("faceshadow") || sm.Contains("toonface") || all.Contains("face") || slotName.Equals("MI_Face", StringComparison.OrdinalIgnoreCase))
            return "character_face";
        if (isCharacterHairMat || sm.Contains("toonhair") || all.Contains("hair") || all.Contains("bang"))
            return "character_hair";
        if (blendMode is EBlendMode.BLEND_Translucent or EBlendMode.BLEND_Additive or EBlendMode.BLEND_Modulate ||
            master.Contains("translucent") || master.Contains("glass") || all.Contains("alpha") || all.Contains("glass"))
            return "character_transparent";
        if (sm.Contains("toon") || master.StartsWith("m_char") || master.StartsWith("m_monster") || master.StartsWith("m_titan"))
            return "character_body";
        return "prop_lit";
    }

    private static (string Blend, int Queue) MapBlendMode(EBlendMode mode) => mode switch
    {
        EBlendMode.BLEND_Opaque => ("Opaque", 2000),
        EBlendMode.BLEND_Masked => ("Cutout", 2450),
        EBlendMode.BLEND_Translucent => ("Transparent", 3000),
        EBlendMode.BLEND_Additive => ("Additive", 3000),
        EBlendMode.BLEND_Modulate => ("Transparent", 3000),
        _ => ("Opaque", 2000)
    };

    private static string InferTextureRole(string paramName, string texName)
    {
        var p = paramName.ToLowerInvariant();
        var t = texName.ToLowerInvariant();
        if (p.Contains("sdf") || t.Contains("_sdf")) return "face_sdf";
        if (p.Contains("ramp") || p.Contains("lut") || t.EndsWith("_skin") || t.Contains("_ramp")) return "ramp_lut";
        if (p.Contains("normal_roughness_metallic") || (p.Contains("normal") && p.Contains("metallic"))) return "normal_rm";
        if (p.Contains("normal") || p.Contains("bump") || t.EndsWith("_n") || t.Contains("_n_")) return "normal";
        if (p.Contains("typemask") || p.Contains("idmap") || t.EndsWith("_id") || t.Contains("_id_")) return "id_mask";
        if (t.EndsWith("_hm") || p.Contains("hairmask")) return "hair_mask";
        if (t.EndsWith("_het")) return "stencil_mask";
        if (t.EndsWith("_ld")) return "outline_diffuse";
        if (p.Contains("heightlight") || t.EndsWith("_eg")) return "eye_highlight";
        if (p == "em" || p.Contains("cubemap") || t.Contains("_cube") || t.EndsWith("_em")) return "env_map";
        if (p.Contains("ilm") || p.Contains("pbr") || p.Contains("arm") || p.Contains("orm") || p.Contains("mask") || t.EndsWith("_m")) return "pbr_mask";
        if (p.Contains("emissive") || p.Contains("glow") || t.EndsWith("_e")) return "emissive";
        if (p.Contains("alpha") || p.Contains("opacity")) return "opacity";
        if (p.Contains("maintex") || p.Contains("base") || p.Contains("albedo") || p.Contains("diffuse") || t.EndsWith("_d")) return "albedo";
        return "other";
    }
}
