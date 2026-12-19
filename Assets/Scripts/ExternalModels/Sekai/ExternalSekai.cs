using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

// data: cache/desktop/data (includes prosek/*.json); assets: cache/decoded_cache/unityfs.
internal static class ExternalSekai
{
    const string Prefix = "live_pv/model/characterv2/";
    const string Common = Prefix + "face/common";
    const string Live = "shader/live";

#pragma warning disable CS0649 // JsonUtility fields
    [Serializable] sealed class Catalog { public Character[] characters, characterUnits; public Entry[] bundles; }
    [Serializable] sealed class Character
    {
        public int id, gameCharacterId;
        public string firstNameEnglish, givenNameEnglish, unit;
        public float height;
    }
    [Serializable] sealed class Entry { public string name; }
#pragma warning restore CS0649

    static Catalog Read(string data, string file)
    {
        var path = Path.Combine(data, "prosek", file);
        if (new FileInfo(path).Length > 16 * 1024 * 1024) throw new InvalidDataException(file);
        return JsonUtility.FromJson<Catalog>(File.ReadAllText(path)) ?? throw new InvalidDataException(file);
    }

    static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();

    // ProSek PjskStore.RelativePath and pipeline 1.0.0 content addresses only.
    // Never open the store as a bundle, transcode it, or update cache timestamps.
    static string Cached(string data, string assets, string name)
    {
        string store;
        using (var md5 = MD5.Create())
        {
            string Hash(string s) => Hex(md5.ComputeHash(Encoding.UTF8.GetBytes(s)));
            store = Path.Combine(data, Hash(name.Substring(0, name.LastIndexOf('/'))).Substring(0, 4), Hash(name));
        }
        if (!File.Exists(store)) return null;
        using var sha = SHA256.Create();
        using var source = File.OpenRead(store);
        string tag = "unityfs:" + Hex(sha.ComputeHash(source)) + ":1.0.0";
        string digest = Hex(sha.ComputeHash(Encoding.ASCII.GetBytes(tag)));
        string path = Path.Combine(assets, digest.Substring(0, 2), digest + ".unityfs");
        if (!File.Exists(path)) return null;
        using var file = File.OpenRead(path);
        using var reader = new BinaryReader(file);
        return file.Length > 48 && reader.ReadUInt64() == 0x0053467974696E55UL ? path : null; // UnityFS\0
    }

    sealed class Model
    {
        internal string id, name, body, face;
        internal float height;
        internal Dictionary<string, string> files;
    }

    static IEnumerable<Model> Models(string data, string assets, string requested)
    {
        if (string.IsNullOrWhiteSpace(data) || string.IsNullOrWhiteSpace(assets)) yield break;
        data = Path.GetFullPath(data);
        assets = Path.GetFullPath(assets);
        if (data.StartsWith(@"\\", StringComparison.Ordinal) || assets.StartsWith(@"\\", StringComparison.Ordinal))
            throw new ArgumentException("Sekai needs local folders.");
        if (!Directory.Exists(assets) || !File.Exists(Path.Combine(data, "prosek", "songs.json"))) yield break;
        var roster = Read(data, "songs.json");
        var manifest = Read(data, "manifest_index.json");
        if (roster.characters == null || roster.characterUnits == null || manifest.bundles == null)
            throw new InvalidDataException("Invalid ProSek catalog.");
        var shader = Cached(data, assets, Live);
        var common = Cached(data, assets, Common);
        if (shader == null || common == null) yield break;
        var parts = manifest.bundles.Select(x => x?.name).Where(n => n != null &&
            (n.StartsWith(Prefix + "body/", StringComparison.Ordinal) || n.StartsWith(Prefix + "face/", StringComparison.Ordinal)))
            .Select(n => (name: n, path: n.Split('/'))).Where(p => p.path.Length >= 6 && p.path[4].Length == 2)
            .GroupBy(p => p.path[4]).OrderBy(g => g.Key, StringComparer.Ordinal);
        foreach (var group in parts)
        {
            if (!int.TryParse(group.Key, NumberStyles.None, CultureInfo.InvariantCulture, out int number)) continue;
            string id = "pjsk_" + group.Key;
            if (requested != null && requested != id) continue;
            var unit = roster.characterUnits.FirstOrDefault(u => u != null && u.id == number);
            var person = roster.characters.FirstOrDefault(c => c != null && c.id == (unit?.gameCharacterId ?? number));
            if (person == null || !(person.height > 50 && person.height < 250)) continue;
            // ponytail: one cached default per actor; expose outfit IDs if a store has multiple costumes.
            var body = group.Where(p => p.path[3] == "body" && p.path.Length == 7)
                .Select(p => (p.name, costume: p.path[5], file: Cached(data, assets, p.name))).FirstOrDefault(p => p.file != null);
            if (body.file == null) continue;
            var face = group.Where(p => p.path[3] == "face" && p.path.Length == 6).OrderByDescending(p => p.path[5] == body.costume)
                .Select(p => (p.name, file: Cached(data, assets, p.name))).FirstOrDefault(p => p.file != null);
            if (face.file == null) continue;
            string name = (person.firstNameEnglish + " " + person.givenNameEnglish).Trim();
            if (person.id != number) name += " (" + unit.unit + ")";
            yield return new Model { id = id, name = name, height = person.height * .01f, body = body.name, face = face.name,
                files = new Dictionary<string, string> { [Live] = shader, [Common] = common, [body.name] = body.file, [face.name] = face.file } };
        }
    }

    internal static IEnumerable<(string id, string name)> List(string data, string assets) =>
        Models(data, assets, null).Select(m => (m.id, m.name));

    static readonly Dictionary<string, (AssetBundle bundle, int users)> Bundles = new Dictionary<string, (AssetBundle, int)>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<GameObject, Owner> Owners = new Dictionary<GameObject, Owner>();

    sealed class Owner
    {
        internal readonly List<string> paths = new List<string>();
        internal readonly List<Material> materials = new List<Material>();

        internal AssetBundle Open(Model model, string name)
        {
            string path = model.files[name];
            if (!Bundles.TryGetValue(path, out var item))
            {
                if (name == model.body || name == model.face)
                {
                    if (new FileInfo(path).Length > 64 << 20) throw new InvalidDataException("Oversized Sekai model.");
                    var bytes = UmaViewerExternal.Cgss.BundlePlatform.Retarget(File.ReadAllBytes(path), true, null, passivePrefab: true);
                    if (bytes == null) throw new InvalidDataException("Unsupported Sekai model bundle.");
                    item.bundle = AssetBundle.LoadFromMemory(bytes);
                }
                else item.bundle = AssetBundle.LoadFromFile(path);
                if (!item.bundle) throw new InvalidDataException("Cannot load Sekai bundle: " + name);
            }
            Bundles[path] = (item.bundle, item.users + 1);
            paths.Add(path);
            if (item.bundle.name != name) throw new InvalidDataException("Wrong Sekai bundle: " + name);
            return item.bundle;
        }

        internal Material Remap(Material source, Shader shader)
        {
            if (!source) throw new InvalidDataException("Missing Sekai material.");
            // Retain saved textures even when the original mobile shader is unsupported.
            var mat = new Material(source);
            materials.Add(mat);
            mat.shader = shader;
            mat.renderQueue = -1;
            if (!mat.GetTexture("_MainTex")) throw new InvalidDataException("No _MainTex on " + source.name);
            bool highlight = source.name.IndexOf("_ehl_", StringComparison.OrdinalIgnoreCase) >= 0;
            bool eye = highlight || source.name.Contains("_eye_");
            bool cutout = source.name.IndexOf("_eyebrow_", StringComparison.OrdinalIgnoreCase) >= 0 ||
                          source.name.IndexOf("_eyelash_", StringComparison.OrdinalIgnoreCase) >= 0;
            mat.SetFloat("_Shadows", eye ? 0 : 1);
            mat.SetFloat("_EyeHighlight", highlight ? 1 : 0);
            mat.SetFloat("_Cutoff", cutout ? .05f : 0);
            if (!eye)
            {
                Color Skin(string key, Color fallback) => source.HasProperty(key) ? source.GetColor(key) : fallback;
                mat.SetColor("_Skin", Skin("_DefaultSkinColor", new Color(.992f, .961f, .922f)));
                mat.SetColor("_Shadow1", Skin("_Shadow1SkinColor", new Color(.953f, .808f, .776f)));
                mat.SetColor("_Shadow2", Skin("_Shadow2SkinColor", new Color(.894f, .678f, .659f)));
            }
            return mat;
        }
    }

    static Transform Part(AssetBundle bundle, string part)
    {
        var path = bundle.GetAllAssetNames().SingleOrDefault(p => p.EndsWith("/" + part + ".prefab", StringComparison.Ordinal));
        var prefab = path == null ? null : bundle.LoadAsset<GameObject>(path);
        if (!prefab) throw new InvalidDataException("Missing Sekai prefab: " + part);
        return prefab.transform;
    }

    internal static GameObject Load(string data, string assets, string id)
    {
        if (string.IsNullOrEmpty(id)) throw new ArgumentException(nameof(id));
        var model = Models(data, assets, id).FirstOrDefault() ?? throw new FileNotFoundException("No cached Sekai body and face: " + id);
        var shader = Resources.Load<Shader>("OfflineSekai");
        if (!shader || !shader.isSupported) throw new InvalidOperationException("OfflineSekai shader unavailable.");
        var owner = new Owner();
        var root = new GameObject(id);
        root.SetActive(false);
        Owners.Add(root, owner);
        try
        {
            owner.Open(model, Live);
            owner.Open(model, Common);
            var body = Part(owner.Open(model, model.body), "body");
            var faceBundle = owner.Open(model, model.face);
            var face = Part(faceBundle, "face");
            var bones = new Dictionary<Transform, Transform> { [body] = root.transform, [face] = root.transform };
            // Rebuild only weighted bones and ancestors. Never instantiate source scripts or constraints.
            Transform Copy(Transform source)
            {
                if (!source) throw new InvalidDataException("Missing or external Sekai bone.");
                if (bones.TryGetValue(source, out var existing)) return existing;
                var parent = Copy(source.parent);
                var t = new GameObject(source.name).transform;
                t.SetParent(parent, false);
                t.localPosition = source.localPosition;
                t.localRotation = source.localRotation;
                t.localScale = source.localScale;
                bones.Add(source, t);
                return t;
            }
            var offset = body.Find("Position/PositionOffset");
            const string chain = "Hip/Waist/Spine/Chest/Neck/Head";
            var head = offset ? offset.Find(chain) : null;
            var faceHead = face.Find("Position/" + chain);
            if (!head || !faceHead) throw new InvalidDataException("Missing Sekai hip-to-head chain.");
            // CharacterPlayer.AttachFace: share the torso, retain face-only hair/accessory branches.
            var match = head;
            for (var node = faceHead; match != offset; node = node.parent, match = match.parent)
                bones.Add(node, Copy(match));
            var heel = body.Find("Position/OffsetValue");
            var position = Copy(offset);
            position.localScale = Vector3.one * model.height;
            position.localPosition = Vector3.up * (heel ? heel.localPosition.y * model.height : 0);
            foreach (var part in new[] { body, face })
            {
                foreach (var src in part.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var mesh = src.sharedMesh;
                    var joints = src.bones;
                    // Some optimized faces keep the full renderer bone list. Match the compact
                    // bind poses to the companion full mesh in the same bundle, never by slot number.
                    if (part == face && mesh && joints.Length > mesh.bindposeCount)
                    {
                        var complete = faceBundle.LoadAllAssets<Mesh>().SingleOrDefault(m => m.name == mesh.name && m.bindposeCount == joints.Length);
                        if (complete)
                        {
                            var poses = complete.bindposes;
                            joints = mesh.bindposes.Select(p => joints[Enumerable.Range(0, poses.Length).Single(i => poses[i].Equals(p))]).ToArray();
                        }
                    }
                    var slots = src.sharedMaterials;
                    if (!mesh || mesh.vertexCount == 0 || mesh.subMeshCount == 0 || mesh.subMeshCount != slots.Length ||
                        joints.Length == 0 || joints.Length != mesh.bindposeCount || mesh.GetIndexCount(0) < 3 ||
                        mesh.GetTopology(0) != MeshTopology.Triangles)
                        throw new InvalidDataException("Invalid Sekai skin: " + src.name);
                    var skin = Copy(src.transform).gameObject.AddComponent<SkinnedMeshRenderer>();
                    skin.sharedMesh = mesh;
                    // Two supplied faces have null bone slots. Match CharacterPlayer.RebindSkinnedMeshes.
                    var fallback = src.rootBone ? src.rootBone : (part == face ? head : offset.Find("Hip"));
                    skin.rootBone = Copy(fallback);
                    skin.bones = Array.ConvertAll(joints, joint => Copy(joint ? joint : fallback));
                    skin.sharedMaterials = Array.ConvertAll(slots, m => owner.Remap(m, shader));
                    skin.localBounds = src.localBounds;
                    skin.updateWhenOffscreen = true;
                }
            }
            foreach (var part in new[] { "Body", "Face", "Hair" })
            {
                var t = root.transform.Find(part);
                if (!t || !t.TryGetComponent<SkinnedMeshRenderer>(out var skin) ||
                    !skin.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.BlendWeight) ||
                    !skin.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.BlendIndices) ||
                    (part == "Face" && skin.sharedMesh.blendShapeCount == 0))
                    throw new InvalidDataException("Incomplete Sekai skin: " + part);
            }
            return root;
        }
        catch
        {
            Release(root);
            throw;
        }
    }

    static void Destroy(Object obj)
    {
        if (!obj) return;
        if (Application.isPlaying) Object.Destroy(obj);
        else Object.DestroyImmediate(obj);
    }

    // Release the original after its last clone. Meshes and textures belong to the bundles.
    internal static void Release(GameObject root)
    {
        if (ReferenceEquals(root, null) || !Owners.TryGetValue(root, out var owner)) return;
        Owners.Remove(root);
        Destroy(root);
        foreach (var mat in owner.materials) Destroy(mat);
        for (int i = owner.paths.Count - 1; i >= 0; --i)
        {
            var path = owner.paths[i];
            var item = Bundles[path];
            if (item.users > 1) Bundles[path] = (item.bundle, item.users - 1);
            else
            {
                Bundles.Remove(path);
                if (item.bundle) item.bundle.Unload(true);
            }
        }
    }
}
