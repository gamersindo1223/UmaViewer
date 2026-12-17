using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using Newtonsoft.Json.Linq;
using UnityEngine;

internal static class ExternalModelLibrary
{
    internal static string PackageFolder(string folder)
    {
        foreach (var dir in new[] { Path.Combine(folder, "cache", "re_samples"), Path.Combine(folder, "re_samples"), folder })
            if (Directory.Exists(dir) && (File.GetAttributes(dir) & FileAttributes.ReparsePoint) == 0) return dir;
        throw new DirectoryNotFoundException("Choose a local model cache folder.");
    }

    internal static IEnumerable<(string id, string name)> Packages(string folder, string key)
    {
        string expected = key == "honkai" ? "starrail" : key == "wuwa" ? "wutheringwaves" : "silverpalace";
        foreach (var dir in Directory.EnumerateDirectories(folder).Take(4096))
        {
            var file = new FileInfo(Path.Combine(dir, "model.json"));
            if (!file.Exists || file.Length > 2 << 20 || ((file.Attributes | file.Directory.Attributes) & FileAttributes.ReparsePoint) != 0) continue;
            var id = file.Directory.Name;
            if (id.Length > 72 || id.Any(c => c > 127 || !char.IsLetterOrDigit(c) && c != '_' && c != '-')) continue;
            JObject meta;
            try { meta = JObject.Parse(File.ReadAllText(file.FullName)); }
            catch (Newtonsoft.Json.JsonException) { continue; }
            if ((string)meta["game"] != expected || (string)meta["category"] != "character" ||
                !(meta["meshes"] is JArray meshes) || meshes.Count == 0 ||
                meshes.All(m => ((string)m["name"] ?? "").Contains("_Face"))) continue;
            yield return (id, (string)meta["name"] ?? id);
        }
    }

    internal static void Map(OfflineSlot row, Transform root, string key)
    {
        if (key == "cgss") return;
        // Exported skeleton.json and the Sekai body hierarchy. Map only unambiguous joints.
        string[] torso = { "Hip", "Waist", "Spine", "Chest", "Neck", "Head" };
        string[] limbs = { "Shoulder", "Arm", "Elbow", "Wrist", "Thigh", "Knee", "Ankle", "Toe" };
        var names = key switch
        {
            "honkai" => new[] { "Root_M", "Spine1_M", "Spine2_M", "Chest_M", "Neck_M", "Head_M", "Scapula_", "Shoulder_", "Elbow_", "Wrist_", "Hip_", "Knee_", "Ankle_", "Toes_" },
            "silver-palace" => new[] { "pelvis", "spine_01", "spine_02", "spine_03", "neck_01", "head", "clavicle_", "upperarm_", "lowerarm_", "hand_", "thigh_", "calf_", "foot_", "ball_" },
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
