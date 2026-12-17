using System;
using System.IO;
using System.Linq;
using Gallop.Live;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static partial class OfflineLiveImporter
{
    // The isolated rig fixtures have no game-specific material packages.
    static partial void ApplyCgss(GameObject instance, string sourcePath);

    const string SourceRoot = "Assets/ExternalModels/";
    const string Output = "Assets/Resources/UmaViewerExternal";
    [MenuItem("Tools/Live/Offline models/Register selected rig (local only)")]
    static void Register() => RegisterRig(null);

    [MenuItem("Tools/Live/Offline models/Register selected CGSS rig (local only)")]
    static void RegisterCgss() => RegisterRig("cgss");

    [MenuItem("Tools/Live/Offline models/Assemble and register selected body and head (local only)")]
    internal static void AssembleSelected()
    {
        var selected = Selection.objects;
        if (selected.Length != 2) throw new ArgumentException("Select exactly one body and one head in Project view.");
        RegisterPair(selected[0], selected[1]);
    }

    static GameObject LoadPart(UnityEngine.Object selected)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Register offline models in Edit Mode.");
        string path = AssetDatabase.GetAssetPath(selected);
        if (!path.StartsWith(SourceRoot, StringComparison.Ordinal) || !AssetDatabase.IsMainAsset(selected) ||
            !(path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Select an FBX or prefab in Assets/ExternalModels/.");
        var part = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        OfflineLiveVisual.ValidatePrefab(part);
        return part;
    }

    static GameObject ClonePart(GameObject part, Scene preview)
    {
        var clone = (GameObject)PrefabUtility.InstantiatePrefab(part, preview);
        PrefabUtility.UnpackPrefabInstance(clone, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        foreach (var animator in clone.GetComponentsInChildren<Animator>(true))
        {
            animator.enabled = false;
            animator.runtimeAnimatorController = null;
        }
        return clone;
    }

    static string Id(GameObject part) => Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(part));

    internal static void RegisterRig(string rig)
    {
        var source = LoadPart(Selection.activeObject);
        string mapping = Path.ChangeExtension(AssetDatabase.GetAssetPath(source), ".profile.json");
        var entry = File.Exists(mapping) ? JsonUtility.FromJson<OfflineSlot>(File.ReadAllText(mapping)) :
            new OfflineSlot { slot = 1, model = Id(source), rig = rig, alignLimbs = rig == "cgss" };
        if (entry == null || entry.model != Id(source)) throw new ArgumentException("Profile ID must match the source file.");
        OfflineAvatarPose.ValidateTarget(source.transform, entry);
        Register(source, null, entry);
    }

    internal static void RegisterPair(UnityEngine.Object first, UnityEngine.Object second)
    {
        var a = LoadPart(first);
        var b = LoadPart(second);
        bool aBody = HasHip(a), bBody = HasHip(b);
        if (aBody == bBody) throw new ArgumentException("Expected exactly one body with a Hip bone.");
        var body = aBody ? a : b;
        var face = aBody ? b : a;
        var entry = new OfflineSlot { slot = 1, model = Id(body) + "__" + Id(face), rig = "cgss" };
        OfflineAvatarPose.ValidateTarget(body.transform, entry);
        Register(body, face, entry);

        bool HasHip(GameObject part) => part.GetComponentsInChildren<Transform>(true).Any(node => node.name == "Hip");
    }

    static Transform HeadJoint(Transform root, bool separate)
    {
        var heads = root.GetComponentsInChildren<Transform>(true).Where(node => node.name == "Head").ToArray();
        if (heads.Length != 1 || !heads[0].parent || heads[0].parent.name != "Neck")
            throw new ArgumentException("Each part needs exactly one Neck/Head chain: " + root.name);
        var neck = heads[0].parent;
        if (separate && (!neck.parent || neck.parent.name != "Position"))
            throw new ArgumentException("The separate head requires Position/Neck/Head.");
        for (var node = heads[0]; node; node = node.parent)
        {
            var s = node.localScale;
            if (!(s.x > 0) || !Mathf.Approximately(s.x, s.y) || !Mathf.Approximately(s.x, s.z))
                throw new ArgumentException("Use positive uniform scale along both head chains: " + node.name);
        }
        return heads[0];
    }

    internal static void AttachHead(Transform body, Transform face)
    {
        // Align the two measured head frames as in CharacterBuilder.cs (CGSS viewer, lines 311-325).
        // Keep the face's skin, bone references and imported scale intact.
        var target = HeadJoint(body, false);
        var source = HeadJoint(face, true);
        face.SetParent(target.parent, true);
        face.rotation = target.rotation * Quaternion.Inverse(source.rotation) * face.rotation;
        face.position += target.position - source.position;
    }

    static void Register(GameObject body, GameObject head, OfflineSlot entry)
    {
        string modelPath = Output + "/Models/" + entry.model + ".prefab";
        string catalogPath = Output + "/catalog.json";
        string profilePath = Output + "/Profiles/" + entry.model + ".json";
        if (File.Exists(modelPath) || File.Exists(profilePath) || File.Exists(Output + "/Unified/" + entry.model + ".prefab"))
            throw new InvalidOperationException("Local model already exists: " + entry.model);
        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            var instance = ClonePart(body, preview);
            instance.name = entry.model;
            string path = AssetDatabase.GetAssetPath(body);
            if (!head && entry.rig == "cgss" && File.Exists(Path.ChangeExtension(path, ".cgss.json")))
            {
                ApplyCgss(instance, path);
                OfflineLiveVisual.ValidatePrefab(instance);
            }
            if (head)
            {
                var face = ClonePart(head, preview);
                AttachHead(instance.transform, face.transform);
                OfflineLiveVisual.ValidatePrefab(instance);
                OfflineAvatarPose.ValidateTarget(instance.transform, entry);
            }
            Directory.CreateDirectory(Output + "/Models");
            Directory.CreateDirectory(Output + "/Profiles");
            AssetDatabase.Refresh();
            if (!PrefabUtility.SaveAsPrefabAsset(instance, modelPath)) throw new IOException("Could not save the local rig.");
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        if (!File.Exists(catalogPath))
        {
            // Explicit opt-in only: an empty catalog never replaces an existing performer.
            File.WriteAllText(catalogPath, JsonUtility.ToJson(new OfflineCatalog { slots = Array.Empty<OfflineSlot>() }, true));
            AssetDatabase.ImportAsset(catalogPath);
        }
        using (var writer = new StreamWriter(File.Open(profilePath, FileMode.CreateNew, FileAccess.Write)))
            writer.Write(JsonUtility.ToJson(entry, true));
        AssetDatabase.ImportAsset(profilePath);
        Debug.Log("Registered " + entry.model + " under Custom Models. Song defaults unchanged.");
    }

    [MenuItem("Tools/Live/Offline models/Validate local catalog")]
    internal static void Validate()
    {
        var file = Resources.Load<TextAsset>(OfflineLiveVisual.Folder + "catalog");
        var catalog = file ? JsonUtility.FromJson<OfflineCatalog>(file.text) : new OfflineCatalog { slots = Array.Empty<OfflineSlot>() };
        if (catalog?.slots == null) throw new ArgumentException("Expected a slots array.");
        var profiles = Resources.LoadAll<TextAsset>(OfflineLiveVisual.Folder + "Profiles");
        foreach (var asset in profiles)
        {
            var row = JsonUtility.FromJson<OfflineSlot>(asset.text);
            if (row == null || row.model != asset.name) throw new ArgumentException("Invalid profile: " + asset.name);
            Check(row);
        }
        foreach (var row in catalog.slots)
        {
            if (row == null) throw new ArgumentException("Null slot entry.");
            catalog.Select(row.slot, row.musicId);
            Check(row);
        }
        Debug.Log($"Validated {profiles.Length} standalone profiles and {catalog.slots.Length} assignments. Native binding and playback are separate tests.");

        void Check(OfflineSlot row)
        {
            var prefab = OfflineLiveVisual.LoadPrefab(row);
            OfflineLiveVisual.ValidatePrefab(prefab);
            OfflineAvatarPose.ValidateTarget(prefab.transform, row);
        }
    }
}
