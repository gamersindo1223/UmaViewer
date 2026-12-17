using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using UmaViewerExternal.Cgss;
using UnityEngine;
using Object = UnityEngine.Object;

internal static class ExternalCgss
{
    static readonly Dictionary<GameObject, List<Object>> Owned = new Dictionary<GameObject, List<Object>>();

    internal static IEnumerable<(string id, string name)> List(string data, string assets) =>
        new Catalog(data, assets).models.Select(m => (m.id, m.name));

    internal static GameObject Load(string data, string assets, string id)
    {
        var catalog = new Catalog(data, assets);
        var model = catalog.models.Find(m => m.id == id) ?? throw new ArgumentException("Unknown CGSS model: " + id);
        var opaque = Installed("CGSS/Opaque");
        var cheek = Installed("CGSS/Cheek");
        var root = new GameObject(id);
        root.SetActive(false);
        var owned = new List<Object>();
        Owned.Add(root, owned);
        try
        {
            var textures = new List<Texture2D>();
            long pixelsUsed = 0;
            Read(catalog.Best("3d_stage_common"), false, true);
            var environment = textures.FirstOrDefault();
            textures.Clear();
            Read(model.bodyTex);
            var stem = StripQuality(model.bodyTex);
            string shared = stem.LastIndexOf('_') == stem.Length - 2 ? stem.Substring(0, stem.Length - 1) + "0" : stem;
            Read(catalog.First(stem + "_cthq", stem + "_multi", shared + "_cthq", shared + "_multi"));
            Read(catalog.First(stem + "_sphq", stem + "_spec", shared + "_sphq", shared + "_spec"));
            var body = Part(model.body, "M_Body");
            textures.Clear();
            Read(model.headTex);
            var face = Part(model.head, "M_Head");

            // CGSSViewer CharacterBuilder.AttachBody: align the two authored Head frames, not the FBX pivots.
            var target = Joint(body, "Head");
            var source = Joint(face, "Head");
            if (target.parent.name != "Neck" || source.parent.name != "Neck" || source.parent.parent.name != "Position")
                throw new InvalidDataException("Expected CGSS Neck/Head and Position/Neck/Head.");
            face.SetParent(target.parent, true);
            face.rotation = target.rotation * Quaternion.Inverse(source.rotation) * face.rotation;
            face.position += target.position - source.position;
            var top = face.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Head_Height");
            float height = top ? top.position.y - body.position.y : 0;
            if (model.height > 80 && height > .8f && height < 2.2f)
                body.localScale *= Mathf.Clamp((model.height + 8f) / (100f * height), .78f, 1.25f);

            // Validate the active-self subtree while the outer template stays inactive in the scene.
            OfflineLiveVisual.ValidatePrefab(body.gameObject);
            OfflineAvatarPose.ValidateTarget(root.transform, new OfflineSlot { slot = 1, model = id, rig = "cgss", alignLimbs = true });
            return root;

            byte[] Read(string key, bool mesh = false, bool env = false)
            {
                if (key == null) return null;
                var bytes = BundlePlatform.Retarget(catalog.Bundle(key), mesh, (info, src, offset) =>
                {
                    string name = info.Name;
                    if (string.IsNullOrEmpty(name) || (env && !name.Contains("env_common"))) return;
                    pixelsUsed += (long)info.Width * info.Height;
                    if (textures.Count >= 32 || pixelsUsed > 32 << 20) throw new InvalidDataException("CGSS texture budget exceeded: " + key);
                    var pixels = TextureDecoder.Decode(src, offset, info.Width, info.Height, info.Format);
                    if (pixels == null) throw new InvalidDataException("Cannot decode CGSS texture: " + name);
                    bool mips = info.MipCount > 1;
                    var texture = new Texture2D(info.Width, info.Height, TextureFormat.RGBA32, mips, Control(name));
                    owned.Add(texture);
                    texture.name = name;
                    texture.wrapModeU = (TextureWrapMode)info.WrapU;
                    texture.wrapModeV = (TextureWrapMode)info.WrapV;
                    texture.SetPixels32(pixels);
                    texture.Apply(mips, true);
                    textures.Add(texture);
                });
                return bytes ?? throw new InvalidDataException("Invalid CGSS UnityFS: " + key);
            }

            Transform Part(string key, string marker)
            {
                var bundle = AssetBundle.LoadFromMemory(Read(key, true));
                if (!bundle) throw new InvalidDataException("Cannot load CGSS bundle: " + key);
                try
                {
                    string path = bundle.GetAllAssetNames().Single(p => p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase));
                    var original = bundle.LoadAsset<GameObject>(path);
                    if (!original) throw new InvalidDataException("Missing CGSS FBX: " + key);
                    // Never instantiate a bundle prefab or copy its scripts, animators, controllers or colliders.
                    var bones = new Dictionary<Transform, Transform>();
                    foreach (var t in original.GetComponentsInChildren<Transform>(true))
                    {
                        var copy = new GameObject(t.name).transform;
                        copy.SetParent(t == original.transform ? root.transform : bones[t.parent], false);
                        copy.localPosition = t.localPosition;
                        copy.localRotation = t.localRotation;
                        copy.localScale = t.localScale;
                        copy.gameObject.SetActive(t == original.transform || t.gameObject.activeSelf);
                        bones.Add(t, copy);
                    }
                    var part = bones[original.transform];
                    var skins = original.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    if (!skins.Any(s => s.name == marker)) throw new InvalidDataException("Missing " + marker + ": " + key);
                    foreach (var skin in skins)
                    {
                        var src = skin.sharedMesh;
                        if (!src || !src.isReadable || src.vertexCount == 0 || src.subMeshCount == 0 || skin.bones.Length == 0)
                            throw new InvalidDataException("Missing readable CGSS geometry: " + skin.name);
                        var mesh = Object.Instantiate(src);
                        owned.Add(mesh);
                        var copy = bones[skin.transform].gameObject.AddComponent<SkinnedMeshRenderer>();
                        copy.sharedMesh = mesh;
                        copy.bones = skin.bones.Select(b => bones[b]).ToArray();
                        if (skin.rootBone) copy.rootBone = bones[skin.rootBone];
                        copy.localBounds = skin.localBounds;
                        copy.updateWhenOffscreen = true;
                        for (int i = 0; i < mesh.blendShapeCount; i++) copy.SetBlendShapeWeight(i, skin.GetBlendShapeWeight(i));
                        bool blush = skin.name == "M_Cheek";
                        var materials = skin.sharedMaterials;
                        if (materials.Length != mesh.subMeshCount) throw new InvalidDataException("CGSS submesh mismatch: " + skin.name);
                        for (int i = 0; i < materials.Length; i++)
                            materials[i] = Surface(materials[i] ? materials[i].name : skin.name, blush, marker == "M_Body");
                        copy.sharedMaterials = materials;
                        copy.enabled = !blush && (skin.enabled || skin.name == marker);
                        if (skin.name == marker)
                        {
                            for (var t = copy.transform; t != root.transform; t = t.parent) t.gameObject.SetActive(true);
                            if (mesh.GetAllBoneWeights().Length == 0 || !Enumerable.Range(0, mesh.subMeshCount).Any(i =>
                                mesh.GetTopology(i) == MeshTopology.Triangles && mesh.GetIndexCount(i) >= 3))
                                throw new InvalidDataException("Unweighted or empty CGSS part: " + marker);
                        }
                    }
                    return part;
                }
                finally { bundle.Unload(true); }
            }

            Material Surface(string name, bool blush, bool isBody)
            {
                bool accessory = name.Contains("_obj");
                var main = blush ? textures.Find(t => t.name.EndsWith("cheek_C", StringComparison.OrdinalIgnoreCase)) :
                    textures.Where(t => !Control(t.name) && !Spec(t.name) && !t.name.Contains("cheek") &&
                        !t.name.Contains("_mask") && !t.name.Contains("_acif") && t.name.Contains("_obj") == accessory)
                        .OrderByDescending(t => t.width * t.height).FirstOrDefault();
                if (!main) throw new InvalidDataException("Missing CGSS albedo: " + name);
                var mat = new Material(blush ? cheek : opaque);
                owned.Add(mat);
                mat.name = name;
                mat.mainTexture = main;
                if (blush)
                {
                    mat.SetTexture("_MainTexAlpha", textures.Find(t => t.name.EndsWith("cheek_A", StringComparison.OrdinalIgnoreCase)));
                    return mat;
                }
                string prefix = StripQuality(main.name) + "_";
                Texture2D Map(Func<string, bool> match) => textures.Find(t => match(t.name) &&
                    (isBody || (t.name.StartsWith(prefix, StringComparison.Ordinal) && t.name.Contains("_obj") == accessory)));
                Bind("_ControlMap", "_HasControlMap", Map(Control));
                Bind("_SpecTex", "_HasSpecTex", Map(Spec));
                Bind("_GlobalEnvTex", "_HasEnvTex", environment);
                mat.SetFloat("_Cutoff", 0);
                // ponytail: passive Opaque/Cheek only; animated dress effects need a separate live driver.
                if (name.Contains("mayu"))
                {
                    mat.SetFloat("_IsRich", 0);
                    mat.SetFloat("_OutlineWidth", 0);
                    mat.SetFloat("_DefaultRimMask", 0);
                }
                return mat;

                void Bind(string property, string flag, Texture2D texture)
                {
                    if (!texture) return;
                    mat.SetTexture(property, texture);
                    mat.SetFloat(flag, 1);
                }
            }
        }
        catch
        {
            Release(root);
            throw;
        }
    }

    static bool Control(string name) => name.Contains("_multi") || name.EndsWith("_cthq", StringComparison.Ordinal);
    static bool Spec(string name) => name.Contains("_spec") || name.EndsWith("_sphq", StringComparison.Ordinal);
    static string StripQuality(string name) => name.EndsWith("_hq", StringComparison.Ordinal) ? name.Substring(0, name.Length - 3) : name;
    static Transform Joint(Transform part, string name) => part.GetComponentsInChildren<Transform>(true).Single(t => t.name == name);

    static Shader Installed(string name)
    {
        var shader = Shader.Find(name);
        if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing installed shader: " + name);
        return shader;
    }

#if UNITY_ASSERTIONS
    internal static void SelfCheck(string data, string assets, string id)
    {
        var row = List(data, assets).Single(m => m.id == id);
        var template = Load(data, assets, row.id);
        GameObject clone = null;
        try
        {
            clone = Object.Instantiate(template);
            if (template.activeSelf || clone.activeSelf || clone.GetComponentsInChildren<MonoBehaviour>(true).Length != 0)
                throw new InvalidOperationException("Expected an inactive, passive CGSS clone.");
            OfflineLiveVisual.ValidatePrefab(clone.transform.GetChild(0).gameObject);
            OfflineAvatarPose.ValidateTarget(clone.transform, new OfflineSlot { slot = 1, model = id, rig = "cgss", alignLimbs = true });
        }
        finally
        {
            if (clone) Object.Destroy(clone);
            Release(template);
        }
    }
#endif

    // Clones share meshes and materials. Release the original template after its last clone.
    internal static void Release(GameObject root)
    {
        if (ReferenceEquals(root, null) || !Owned.TryGetValue(root, out var owned)) return;
        Owned.Remove(root);
        if (root) Object.Destroy(root);
        for (int i = owned.Count - 1; i >= 0; --i) if (owned[i]) Object.Destroy(owned[i]);
    }
}
