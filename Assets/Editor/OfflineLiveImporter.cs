using System;
using System.IO;
using System.Linq;
using Gallop.Live;
using UnityEditor;
using UnityEngine;

internal static class OfflineLiveImporter
{
    const string SourceRoot = "Assets/ExternalModels/";
    const string Output = "Assets/Resources/UmaViewerExternal";
    [MenuItem("Tools/Live/Offline models/Register selected rig (local only)")]
    static void Register() => RegisterRig(null);

    [MenuItem("Tools/Live/Offline models/Register selected CGSS rig (local only)")]
    static void RegisterCgss() => RegisterRig("cgss");

    internal static void RegisterRig(string rig)
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (!path.StartsWith(SourceRoot, StringComparison.Ordinal) ||
            !(path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Select an FBX or prefab in Assets/ExternalModels/.");
        GameObject selected = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        OfflineLiveVisual.ValidatePrefab(selected);
        string id = Path.GetFileNameWithoutExtension(path);
        var entry = new OfflineSlot { slot = 1, model = id, rig = rig };
        entry.Validate();
        // Generic imports may still need user-supplied bone paths in the catalog.
        if (rig == "cgss") OfflineAvatarPose.ValidateTarget(selected.transform, entry);
        string modelPath = Output + "/Models/" + id + ".prefab";
        string catalogPath = Output + "/catalog.json";
        if (File.Exists(modelPath)) throw new InvalidOperationException("Local model already exists: " + modelPath);
        Directory.CreateDirectory(Output + "/Models");
        AssetDatabase.Refresh();
        var instance = UnityEngine.Object.Instantiate(selected);
        try
        {
            instance.name = id;
            foreach (var animator in instance.GetComponentsInChildren<Animator>(true))
            {
                animator.enabled = false;
                animator.runtimeAnimatorController = null;
            }
            if (!PrefabUtility.SaveAsPrefabAsset(instance, modelPath)) throw new IOException("Could not save the local rig.");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
        if (!File.Exists(catalogPath))
        {
            // Explicit opt-in only: an empty catalog never replaces an existing performer.
            File.WriteAllText(catalogPath, JsonUtility.ToJson(new OfflineCatalog { slots = Array.Empty<OfflineSlot>() }, true));
            AssetDatabase.ImportAsset(catalogPath);
        }
        Debug.Log("Local rig saved. Add this object to the slots array of " + catalogPath + " when ready: " + JsonUtility.ToJson(entry));
    }

    [MenuItem("Tools/Live/Offline models/Validate local catalog")]
    internal static void Validate()
    {
        var file = Resources.Load<TextAsset>(OfflineLiveVisual.Folder + "catalog");
        if (!file) throw new ArgumentException("No local catalog. Register a passive rig first.");
        var catalog = JsonUtility.FromJson<OfflineCatalog>(file.text);
        if (catalog?.slots == null) throw new ArgumentException("Expected a slots array.");
        foreach (var row in catalog.slots)
        {
            if (row == null) throw new ArgumentException("Null slot entry.");
            row.Validate();
            catalog.Select(row.slot, row.musicId);
            var prefab = Resources.Load<GameObject>(OfflineLiveVisual.Folder + "Models/" + row.model);
            OfflineLiveVisual.ValidatePrefab(prefab);
            OfflineAvatarPose.ValidateTarget(prefab.transform, row);
            foreach (var r in prefab.GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterials.Any(m => !m.shader.isSupported))
                    throw new InvalidOperationException("Unsupported shader in " + row.model);
        }
        Debug.Log("Validated " + catalog.slots.Length + " local entries. Native skeleton binding and playback are separate tests.");
    }
}
