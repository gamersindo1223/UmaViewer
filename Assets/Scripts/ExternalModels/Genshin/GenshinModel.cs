using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using LibMMD.Model;
using LibMMD.Reader;
using LibMMD.Unity3D;
using ModelViewer.Core;
using UnityEngine;
using UnityEngine.Rendering;
using static ModelViewer.Core.GmdlFolder;

internal static class GenshinModel
{
    internal static IEnumerable<string> List(string assets)
    {
        using var root = new GmdlFolder(assets);
        int remaining = 4096;
        foreach (var folder in Directory.EnumerateDirectories(root.Root).Prepend(root.Root))
        {
            Require(--remaining >= 0, "Choose a smaller PMX library.");
            if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0) continue;
            foreach (var file in Directory.EnumerateFiles(folder, "*.pmx"))
            {
                Require(--remaining >= 0, "Choose a smaller PMX library.");
                if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) == 0 &&
                    Path.GetExtension(file).Equals(".pmx", StringComparison.OrdinalIgnoreCase)) yield return file;
            }
        }
    }

    internal static bool MapMmd(OfflineSlot row, Transform root)
    {
        var names = MMDModel.Unity_MMDBoneNameDictionary;
        var bones = root.GetComponentsInChildren<Transform>(true).ToLookup(t => t.name);
        if (!bones.Contains(names["Spine"])) return false;
        var map = new List<OfflineBoneMap>();
        void Add(string source, string human)
        {
            string target = names[human];
            if (human == "UpperChest" && !bones.Contains(target)) target = "\u4e0a\u534a\u8eab\uff12";
            if (bones[target].Count() == 1) map.Add(new OfflineBoneMap { source = source, target = target });
        }
        Add("Hip", "Hips"); Add("Waist", "Spine"); Add("Chest", "UpperChest"); Add("Neck", "Neck"); Add("Head", "Head");
        foreach (var side in new[] { "Left", "Right" })
        {
            var suffix = "_" + side[0];
            Add("Shoulder" + suffix, side + "Shoulder"); Add("Arm" + suffix, side + "UpperArm");
            Add("Elbow" + suffix, side + "LowerArm"); Add("Wrist" + suffix, side + "Hand");
            Add("Thigh" + suffix, side + "UpperLeg"); Add("Knee" + suffix, side + "LowerLeg");
            Add("Ankle" + suffix, side + "Foot"); Add("Toe" + suffix, side + "Toes");
        }
        row.bones = map.ToArray();
        OfflineAvatarPose.ValidateTarget(root, row);
        return true;
    }

    static string Label(string name, string fallback)
    {
        if (string.IsNullOrWhiteSpace(name)) return fallback;
        Require(name.Length <= 128 && !name.Any(char.IsControl), "Invalid PMX name.");
        return name;
    }

    // Only copy passive geometry. The regular MMD importer also creates scripts, joints and rigid bodies.
    internal static void Load(GmdlFolder input, string file, LoadedModel model)
    {
        using var reader = new BinaryReader(new MemoryStream(input.Read(file, 64 << 20), false));
        var raw = new PMXReader().Read(reader, new ModelConfig());
        Require(reader.BaseStream.Position == reader.BaseStream.Length, "Trailing PMX data.");
        var vertices = raw.Vertices;
        Require(vertices.Length > 0 && raw.TriangleIndexes.Length > 0 && raw.Bones.Length > 0, "Empty PMX rig.");
        model.GameId = "genshin";
        model.Category = "character";
        model.PackageDir = input.Root;
        model.ModelName = Label(raw.Name, Path.GetFileNameWithoutExtension(file));
        model.Root = new GameObject(model.ModelName);
        model.Root.SetActive(false);
        var bones = new Transform[raw.Bones.Length];
        for (int i = 0; i < bones.Length; i++)
        {
            int depth = 0;
            for (int p = i; p >= 0; p = raw.Bones[p].ParentIndex)
                Require(++depth <= 64, "Deep or cyclic PMX skeleton.");
            var b = raw.Bones[i];
            Require(b.Position.sqrMagnitude < float.MaxValue, "Invalid PMX bone position.");
            var t = bones[i] = new GameObject(Label(b.Name, "Bone_" + i)).transform;
            t.SetParent(model.Root.transform, false);
            t.localPosition = b.Position;
        }
        for (int i = 0; i < bones.Length; i++)
        {
            int parent = raw.Bones[i].ParentIndex;
            var t = bones[i];
            if (parent >= 0) t.SetParent(bones[parent], true);
            model.Bones.Add(new BonePoseState { Index = i, Name = t.name, ParentIndex = parent, Transform = t,
                RestLocalPos = t.localPosition, RestLocalRot = Quaternion.identity, RestLocalScale = Vector3.one });
        }

        var weights = new BoneWeight[vertices.Length];
        int Index(int index, float weight)
        {
            Require(weight >= 0 && weight <= 1 && (weight == 0 || (uint)index < bones.Length), "Invalid PMX influence.");
            return weight == 0 ? 0 : index;
        }
        for (int i = 0; i < vertices.Length; i++)
        {
            var v = vertices[i];
            Require(v.Coordinate.sqrMagnitude < float.MaxValue && v.Normal.sqrMagnitude < float.MaxValue &&
                v.UvCoordinate.sqrMagnitude < float.MaxValue, "Invalid PMX vertex.");
            var w = MMDModel.ConvertBoneWeight(v.SkinningOperator);
            w.boneIndex0 = Index(w.boneIndex0, w.weight0);
            w.boneIndex1 = Index(w.boneIndex1, w.weight1);
            w.boneIndex2 = Index(w.boneIndex2, w.weight2);
            w.boneIndex3 = Index(w.boneIndex3, w.weight3);
            Require(Mathf.Abs(w.weight0 + w.weight1 + w.weight2 + w.weight3 - 1) < .001f, "Invalid PMX weight sum.");
            weights[i] = w;
        }
        var mesh = new Mesh();
        model.LoadedMeshes.Add(mesh);
        mesh.name = model.ModelName;
        if (vertices.Length > ushort.MaxValue) mesh.indexFormat = IndexFormat.UInt32;
        mesh.vertices = vertices.Select(v => v.Coordinate).ToArray();
        mesh.normals = vertices.Select(v => v.Normal.normalized).ToArray();
        mesh.uv = vertices.Select(v => new Vector2(v.UvCoordinate.x, 1 - v.UvCoordinate.y)).ToArray();
        mesh.bindposes = bones.Select(b => b.worldToLocalMatrix).ToArray();
        mesh.boneWeights = weights;
        mesh.subMeshCount = raw.Parts.Length;
        for (int i = 0; i < raw.Parts.Length; i++)
        {
            var part = raw.Parts[i];
            mesh.SetTriangles(raw.TriangleIndexes, part.BaseShift, part.TriangleIndexNum, i, false);
        }
        mesh.RecalculateBounds();
        var delta = new Vector3[vertices.Length];
        foreach (var shape in raw.Morphs)
        {
            if (shape.Type != Morph.MorphType.MorphTypeVertex || shape.MorphDatas.Length == 0) continue;
            model.ShapeVerticesLeft -= vertices.Length;
            Require(model.ShapeVerticesLeft >= 0, "PMX blendshape budget exceeded.");
            string name = Label(shape.Name, "Morph_" + model.ShapeCount);
            Require(mesh.GetBlendShapeIndex(name) < 0, "Duplicate PMX vertex morph: " + name);
            Array.Clear(delta, 0, delta.Length);
            foreach (Morph.VertexMorphData value in shape.MorphDatas)
            {
                Require((uint)value.VertexIndex < delta.Length && value.Offset.sqrMagnitude < float.MaxValue, "Invalid PMX morph.");
                delta[value.VertexIndex] = value.Offset;
            }
            mesh.AddBlendShapeFrame(name, 100, delta, null, null);
            model.ShapeCount++;
        }
        OfflineLiveSprings.RegisterPmx(mesh, raw);
        Materials(input, raw, model);
        var skin = new GameObject("Body").transform;
        skin.SetParent(model.Root.transform, false);
        var renderer = skin.gameObject.AddComponent<SkinnedMeshRenderer>();
        renderer.bones = bones;
        renderer.rootBone = model.Root.transform;
        renderer.sharedMesh = mesh;
        renderer.sharedMaterials = model.Materials.Select(m => m.UnityMaterial).ToArray();
        model.Renderers.Add(renderer);
    }

    static void Materials(GmdlFolder input, RawMMDModel raw, LoadedModel model)
    {
        var shader = Resources.Load<Shader>("OfflineGmdl");
        Require(shader && shader.isSupported, "Missing Genshin stage shader.");
        var textures = new Dictionary<string, (MaterialTexRef map, Texture2D image)>(StringComparer.OrdinalIgnoreCase);
        int pixels = 48 << 20;
        foreach (var part in raw.Parts)
        {
            var src = part.Material;
            var tint = src.DiffuseColor;
            Require(((Vector4)tint).sqrMagnitude < float.MaxValue && tint.a >= 0 && tint.a <= 1, "Invalid PMX diffuse color.");
            var pm = new ParsedMaterialMeta { Index = model.Materials.Count, GameShader = "PMX",
                Name = Label(src.Name, "Material_" + model.Materials.Count), TwoSided = src.DrawDoubleFace,
                BlendMode = tint.a < 1 ? "Transparent" : src.Texture != null ? "Cutout" : "Opaque" };
            model.Materials.Add(pm);
            pm.Vectors["_Color"] = tint;
            var mat = pm.UnityMaterial = new Material(shader);
            mat.name = pm.Name;
            mat.SetFloat("_Cull", pm.TwoSided ? 0 : (float)CullMode.Back);
            if (src.Texture != null)
            {
                string path = src.Texture.TexturePath.Replace('\\', '/');
                if (path.StartsWith("./", StringComparison.Ordinal)) path = path.Substring(2);
                Require(path.EndsWith(".png", StringComparison.OrdinalIgnoreCase), "PMX needs PNG diffuse textures.");
                if (!textures.TryGetValue(path, out var tex))
                {
                    var png = input.Read(path, 32 << 20, true);
                    pixels -= GmdlLoader.PngPixels(png, true);
                    Require(pixels >= 0, "PMX texture budget exceeded.");
                    var image = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                    model.LoadedTextures.Add(image);
                    Require(image.LoadImage(png, true), "Invalid PMX texture.");
                    tex = (new MaterialTexRef { Slot = "_MainTex", Role = "diffuse", Srgb = true,
                        File = "textures/" + textures.Count + ".png", Png = png }, image);
                    textures.Add(path, tex);
                }
                pm.Textures[tex.map.Slot] = pm.Diffuse = tex.map;
                mat.SetTexture("_BaseMap", tex.image);
            }
            bool masked = pm.BlendMode == "Cutout";
            // PMX has no alpha-test threshold. Discard only fully transparent texels.
            if (masked) mat.SetFloat("_Cutoff", pm.AlphaCutoff = 1f / 255);
            GmdlStageMaterial.Bind(model.GameId, pm, masked, null);
            pm.RenderQueue = mat.renderQueue;
        }
    }
}
