using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Gallop.Live;
using Newtonsoft.Json.Linq;
using UnityEngine;

internal static class ExternalModelLibrary
{
    // The native viewers write selected characters to cache/models, not cache/re_samples.
    internal static IEnumerable<(string id, string name, string folder, string displayId)> Packages(string data, string assets, string key,
        List<(string id, string name, string catalog, string displayId)> uncached)
    {
        var expected = ExternalGmdl.GameId(key);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var folders = new List<string>();
        string catalog = null;
        foreach (string input in new[] { assets, data })
        {
            if (string.IsNullOrEmpty(input)) continue;
            var root = new DirectoryInfo(input);
            if ((root.Attributes & FileAttributes.ReparsePoint) != 0) continue;
            if (root.Parent?.Name == "cache" && (root.Name == "re_samples" || root.Name == "models")) root = root.Parent;
            string cache = Path.Combine(root.FullName, "cache");
            if (!Directory.Exists(cache)) cache = root.FullName;
            if ((File.GetAttributes(cache) & FileAttributes.ReparsePoint) != 0) continue;
            var index = new FileInfo(Path.Combine(cache, "catalog.json"));
            if (catalog == null && index.Exists && index.Length <= (32 << 20) && (index.Attributes & FileAttributes.ReparsePoint) == 0)
                catalog = index.FullName;
            var children = new[] { Path.Combine(cache, "re_samples"), Path.Combine(cache, "models") }.Where(Directory.Exists).ToList();
            if (children.Count != 0) folders.AddRange(children);
            else if (input == assets || string.IsNullOrEmpty(assets)) folders.Add(root.FullName);
        }
        if (key == "zzz")
        {
            var index = new FileInfo(Path.Combine(CharacterImport.Tools, CharacterImport.Project(key), key + ".json"));
            catalog = index.Exists && index.Length <= (2 << 20) && (index.Attributes & FileAttributes.ReparsePoint) == 0 ? index.FullName : null;
        }
        else if (key == "genshin" && !string.IsNullOrEmpty(data))
        {
            catalog = CharacterImport.GenshinCatalogFor(data);
        }
        // These catalogs identify assets, not people. # is the original one-based catalog row, never the cache hash.
        var labels = new Dictionary<string, (string number, string name)>(StringComparer.OrdinalIgnoreCase);
        if (catalog != null)
        {
            var items = ReadCatalog(catalog, expected);
            for (int i = 0; i < items.Length; i++)
            {
                var item = items[i];
                if (item?.Category != "character" || string.IsNullOrWhiteSpace(item.Id) || item.Id.Length > 160 ||
                    string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 160 || item.HasSkinnedMesh == false ||
                    (item.AssetClass != null && item.AssetClass != "SkeletalMesh") ||
                    (key == "silver-palace" && item.Name.IndexOf("_Body", StringComparison.OrdinalIgnoreCase) < 0)) continue;
                labels.TryAdd(item.Id, ("#" + (i + 1).ToString("D4"), DisplayName(key, item.Id, item.Name)));
            }
        }
        var prepared = CharacterImport.Cache(key);
        if (Directory.Exists(prepared)) folders.Add(prepared);
        foreach (string folder in folders.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0) continue;
            foreach (var dir in Directory.EnumerateDirectories(folder).Prepend(folder))
            {
                var file = new FileInfo(Path.Combine(dir, "model.json"));
                if (!file.Exists || file.Length > 2 << 20 || ((file.Attributes | file.Directory.Attributes) & FileAttributes.ReparsePoint) != 0) continue;
                JObject meta;
                try { meta = JObject.Parse(File.ReadAllText(file.FullName)); }
                catch (Newtonsoft.Json.JsonException) { continue; }
                if ((string)meta["game"] != expected || (string)meta["category"] != "character" ||
                    !(meta["meshes"] is JArray meshes) || meshes.Count == 0 ||
                    meshes.All(m => ((string)m["name"] ?? "").Contains("_Face")) ||
                    !File.Exists(Path.Combine(dir, "skeleton.json")) || !File.Exists(Path.Combine(dir, "materials.json"))) continue;
                var id = file.Directory.Name;
                string identity = (string)meta["id"] ?? id;
                if (!seen.Add(identity)) continue;
                if (id.Length > 72 || id.Any(c => c > 127 || !char.IsLetterOrDigit(c) && c != '_' && c != '-') || !ids.Add(id))
                {
                    id = CharacterImport.ModelId(identity);
                }
                if (labels.TryGetValue(identity, out var label)) yield return (id, label.name, dir, label.number);
                else yield return (id, DisplayName(key, identity, (string)meta["name"] ?? identity), dir, null);
            }
        }
        foreach (var pair in labels)
            if (!seen.Contains(pair.Key)) uncached.Add((pair.Key, pair.Value.name, catalog, pair.Value.number));
    }

    static Catalog.Entry[] ReadCatalog(string path, string expected)
    {
        try
        {
            using var file = File.OpenText(path);
            using var reader = new Newtonsoft.Json.JsonTextReader(file) { MaxDepth = 32 };
            var index = new Newtonsoft.Json.JsonSerializer().Deserialize<Catalog>(reader);
            if (index?.Game == expected && index.Models != null) return index.Models;
        }
        catch (Exception e) when (e is Newtonsoft.Json.JsonException || e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("Custom Models: cannot read optional catalog for " + expected + ". Local packages remain available.");
        }
        return Array.Empty<Catalog.Entry>();
    }

    static string DisplayName(string key, string id, string name)
    {
        // Use the catalog's hero/role segment rather than a mesh part, costume or material code.
        if (key == "zzz" || key == "genshin") return name;
        if (key == "honkai")
        {
            name = Regex.Replace(name, @"^(art_|avatar_|player_[^_]+_)", "");
            name = Regex.Replace(name, @"_[0-9]{2}(_.*)?$", "");
        }
        else
        {
            var match = Regex.Match(id, key == "wuwa" ? @"^Aki_Character_Role_[^_]+_([^_]+)_" : @"^artres_charres_hero_([^_]+)_", RegexOptions.IgnoreCase);
            if (match.Success) name = match.Groups[1].Value;
            else if (key == "wuwa") name = Regex.Replace(name, @"^(Mod_)?R\d+T\d+|Md\d+.*$", "");
        }
        name = name.Replace('_', ' ').Trim();
        return string.IsNullOrEmpty(name) ? "Model" : System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name);
    }

    sealed class Catalog
    {
        public string Game { get; set; }
        public Entry[] Models { get; set; }
        public sealed class Entry
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public bool? HasSkinnedMesh { get; set; }
            public string AssetClass { get; set; }
        }
    }

    internal static void Map(OfflineSlot row, Transform root, string key)
    {
        if (key == "cgss") return;
        if (key == "genshin")
        {
            if (GenshinModel.MapMmd(row, root)) return;
            key = "zzz"; // The spaced Bip001 hierarchy uses the same canonical limb mapping.
        }
        // Exported skeleton.json and the Sekai body hierarchy. Map only unambiguous joints.
        string[] torso = { "Hip", "Waist", "Spine", "Chest", "Neck", "Head" };
        string[] limbs = { "Shoulder", "Arm", "Elbow", "Wrist", "Thigh", "Knee", "Ankle", "Toe" };
        var names = key switch
        {
            "honkai" => new[] { "Root_M", "Spine1_M", "Spine2_M", "Chest_M", "Neck_M", "Head_M", "Scapula_", "Shoulder_", "Elbow_", "Wrist_", "Hip_", "Knee_", "Ankle_", "Toes_" },
            "silver-palace" => new[] { "pelvis", "spine_01", "spine_02", "spine_03", "neck_01", "head", "clavicle_", "upperarm_", "lowerarm_", "hand_", "thigh_", "calf_", "foot_", "ball_" },
            "zzz" => new[] { "Bip001 Pelvis", "Bip001 Spine", "Bip001 Spine1", "Bip001 Spine2", "Bip001 Neck", "Bip001 Head", "Clavicle", "UpperArm", "Forearm", "Hand", "Thigh", "Calf", "Foot", "Toe0" },
            "wuwa" => new[] { "Bip001Pelvis", "Bip001Spine", "Bip001Spine1", "Bip001Spine2", "Bip001Neck", "Bip001Head", "Clavicle", "UpperArm", "Forearm", "Hand", "Thigh", "Calf", "Foot", "Toe0" },
            _ => torso.Concat(limbs).ToArray()
        };
        var all = root.GetComponentsInChildren<Transform>(true).ToLookup(t => t.name);
        var map = new List<OfflineBoneMap>();
        void Add(string source, string target)
        {
            if (all[target].Count() == 1) map.Add(new OfflineBoneMap { source = source, target = target });
        }
        for (int i = 0; i < torso.Length; i++) Add(torso[i], names[i]);
        Vector3 forward = Vector3.zero;
        foreach (var side in new[] { "L", "R" })
        {
            for (int i = 0; i < limbs.Length; i++)
            {
                var bone = names[i + torso.Length];
                string target = key switch
                {
                    "honkai" => bone + side,
                    "silver-palace" => bone + side.ToLowerInvariant(),
                    "zzz" => "Bip001 " + side + " " + bone,
                    "wuwa" => "Bip001" + side + bone,
                    _ => (side == "L" ? "Left_" : "Right_") + bone
                };
                Add(limbs[i] + "_" + side, target);
            }
            var toe = map.Find(m => m.source == "Toe_" + side);
            var ankle = map.Find(m => m.source == "Ankle_" + side);
            if (toe != null && ankle != null) forward += all[toe.target].Single().position - all[ankle.target].Single().position;
        }
        row.bones = map.ToArray();
        forward.y = 0;
        if (forward.sqrMagnitude > 1e-10f) row.rotation = Vector3.up * Vector3.SignedAngle(forward, Vector3.forward, Vector3.up);
    }
}
