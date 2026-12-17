using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

internal static partial class OfflineLiveImporter
{
    static partial void ApplyCgss(GameObject instance, string sourcePath)
    {
        string dir = Path.GetDirectoryName(sourcePath).Replace('\\', '/');
        string path = Path.ChangeExtension(sourcePath, ".cgss.json");
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException(path);
        var doc = JObject.Parse(File.ReadAllText(path));
        var renderers = instance.GetComponentsInChildren<Renderer>(true);
        if ((string)doc["schema"] != "cgss-model-metadata-v1" || !(doc["parts"] is JArray parts) ||
            !(doc["materials"] is JArray rows) || parts.Count != renderers.Length || parts.Count == 0)
            throw new InvalidDataException("Expected matching CGSS v1 parts and materials: " + path);

        // v1 flattens FBX material connections in part order, then submesh order.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var materials = new List<Material>();
        var slots = new Material[parts.Count][];
        try
        {
            for (int i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                var renderer = renderers[i];
                var imported = renderer.sharedMaterials;
                if (renderer.name != (string)part["name"] || imported.Length == 0 ||
                    !(renderer is SkinnedMeshRenderer skin) || !skin.sharedMesh || skin.sharedMesh.subMeshCount != imported.Length)
                    throw new InvalidDataException("CGSS part or submesh mismatch: " + renderer.name);
                bool cheek = (bool)part["isCheek"], visible = (bool)part["initiallyVisible"];
                if (cheek && visible) throw new InvalidDataException("CGSS/Cheek needs a separate alpha mask for visible cheeks.");
                var shader = Shader.Find(cheek ? "CGSS/Cheek" : "CGSS/Opaque");
                if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing or unsupported CGSS shader: " + renderer.name);
                slots[i] = new Material[imported.Length];
                for (int j = 0; j < imported.Length; j++)
                {
                    if (materials.Count >= rows.Count) throw new InvalidDataException("Missing CGSS material: " + renderer.name);
                    var row = rows[materials.Count];
                    string name = (string)row["name"];
                    if (!imported[j] || imported[j].name != name || !Regex.IsMatch(name, @"\ACGSS_[A-Za-z0-9_-]+\z") ||
                        !names.Add(name) || (bool)row["isCheek"] != cheek || (bool)row["isBlend"] != cheek ||
                        (bool)row["cheekInitiallyHidden"] != (cheek && !(bool)part["initiallyVisible"]))
                        throw new InvalidDataException($"Invalid CGSS material at {renderer.name}[{j}]: {name}");
                    var mat = slots[i][j] = new Material(shader) { name = name };
                    materials.Add(mat);
                    Bind(mat, row, dir, cheek);
                }
            }
            if (materials.Count != rows.Count) throw new InvalidDataException("Extra CGSS materials: " + path);

            // CreateFolder chooses an unused suffix; use its actual path, never an existing folder.
            string folder = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder(dir, "CGSSMaterials"));
            if (string.IsNullOrEmpty(folder)) throw new IOException("Cannot create CGSS materials folder in " + dir);
            foreach (var mat in materials)
            {
                string target = folder + "/" + mat.name + ".mat";
                AssetDatabase.CreateAsset(mat, target);
                if (AssetDatabase.GetAssetPath(mat) != target) throw new IOException("Cannot save " + target);
            }
            for (int i = 0; i < parts.Count; i++)
            {
                renderers[i].sharedMaterials = slots[i];
                renderers[i].enabled = (bool)parts[i]["initiallyVisible"];
            }
        }
        finally
        {
            foreach (var mat in materials)
                if (mat && !EditorUtility.IsPersistent(mat)) UnityEngine.Object.DestroyImmediate(mat);
        }
    }

    static void Bind(Material mat, JToken row, string dir, bool cheek)
    {
        void Map(string key, string property, string flag = null)
        {
            string file = (string)row[key];
            if (file == null && flag != null) return;
            if (file == null || !Regex.IsMatch(file, @"\A[A-Za-z0-9_-]+\.png\z"))
                throw new InvalidDataException("Invalid CGSS PNG: " + key);
            string path = dir + "/" + file;
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException(path);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!texture) throw new InvalidDataException("Missing CGSS texture: " + path);
            mat.SetTexture(property, texture);
            if (flag != null) mat.SetFloat(flag, 1);
        }

        void Tint(string key, string property)
        {
            if (!(row[key] is JArray c) || c.Count != 4) throw new InvalidDataException("Invalid CGSS color: " + key);
            mat.SetColor(property, new Color((float)c[0], (float)c[1], (float)c[2], (float)c[3]));
        }

        Map("mainTex", "_MainTex");
        Tint("tint", "_Color");
        Tint("charaColor", "_CharaColor");
        // ponytail: v1 packs cheek alpha in RGBA; visible cheeks need a separate _MainTexAlpha red mask.
        if (cheek) return;
        Map("controlMap", "_ControlMap", "_HasControlMap");
        Map("specTex", "_SpecTex", "_HasSpecTex");
        Map("envTex", "_GlobalEnvTex", "_HasEnvTex");
        Map("outlineTex", "_OutlineTex", "_HasOutlineTex");
        Tint("specColor", "_SpecColor");
        Tint("rimColor", "_RimColor");
        Tint("rimColorMulti", "_RimColorMulti");
        Tint("globalEnvColor", "_GlobalEnvColor");
        mat.SetFloat("_bSpecular", (bool)row["disableSpecular"] ? 1 : 0);
        mat.SetFloat("_outlineZOffset", (float)row["outlineZOffset"]);
        foreach (string key in new[] { "isRich", "useTangentNormal", "isFlake", "isLuminous", "cutoff", "specPower", "specRate",
            "rimNormalAdjust", "rimPower", "rimRate", "rimShadow", "rimSpecRate", "defaultRimMask", "envRate", "envBias",
            "outlineWidth", "outlineDarkness", "flakeDecrease", "flakePower", "lumRange", "lumHighLight", "lumScrPos", "lumScrollAxis" })
            if (row[key] != null) mat.SetFloat("_" + char.ToUpperInvariant(key[0]) + key.Substring(1), (float)row[key]);
        if ((bool)row["isFlake"]) Tint("flakeCalcedColor", "_FlakeCalcedColor");
        if ((bool)row["isLuminous"])
        {
            Tint("lumBaseColor", "_LumBaseColor");
            Tint("lumChGColor", "_LumChGColor");
        }
    }
}
