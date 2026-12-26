using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using static ModelViewer.Core.GmdlFolder;

namespace ModelViewer.Core
{
    internal sealed class MaterialTexRef
    {
        public string Slot;
        public string File;
        public byte[] Png;
        public bool Srgb;
        public string Role;
    }

    internal sealed class ParsedMaterialMeta
    {
        public int Index;
        public string Name;
        public string SlotName;
        public string GameShader;
        public string MasterPath;
        public string ShaderClass;
        public string ShadingModel;
        public string BlendMode;
        public string CullMode;
        public bool TwoSided;
        public int RenderQueue = 2000;
        public float AlphaCutoff;
        public int OutlineMaterialIndex = -1;
        public readonly List<string> ParentChain = new List<string>();
        public readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, bool> Switches = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, float> Floats = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, Vector4> Vectors = new Dictionary<string, Vector4>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, MaterialTexRef> Textures = new Dictionary<string, MaterialTexRef>(StringComparer.OrdinalIgnoreCase);
        public MaterialTexRef Diffuse;
        public Material UnityMaterial;
    }

    internal sealed class BonePoseState
    {
        public int Index;
        public string Name;
        public int ParentIndex;
        public Transform Transform;
        public Vector3 RestLocalPos;
        public Quaternion RestLocalRot;
        public Vector3 RestLocalScale;
        public Vector3 UserEulerOffset;
    }

    internal sealed class LoadedModel : IDisposable
    {
        public GameObject Root;
        public string PackageDir, ModelName, Category, GameId;
        public readonly List<BonePoseState> Bones = new List<BonePoseState>();
        public readonly List<ParsedMaterialMeta> Materials = new List<ParsedMaterialMeta>();
        public readonly List<Renderer> Renderers = new List<Renderer>();
        public readonly List<Texture2D> LoadedTextures = new List<Texture2D>();
        public readonly List<Mesh> LoadedMeshes = new List<Mesh>();
        public int ShapeCount;
        internal int VerticesLeft = 200000, IndicesLeft = 900000, DeltasLeft = 500000, ShapeVerticesLeft = 12000000;

        static void Free(UnityEngine.Object obj)
        {
            if (!obj) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(obj);
            else UnityEngine.Object.DestroyImmediate(obj);
        }

        public void Dispose()
        {
            Free(Root);
            foreach (var mesh in LoadedMeshes) Free(mesh);
            foreach (var mat in Materials) Free(mat.UnityMaterial);
            foreach (var tex in LoadedTextures) Free(tex);
        }
    }

    internal static class GmdlLoader
    {
        static JsonVal Json(GmdlFolder input, string file) =>
            JsonVal.Parse(JsonVal.Utf8.GetString(input.Read(file, 2 << 20)));

        static string Name(JsonVal item)
        {
            string name = item["name"].AsString();
            Require(name.Length > 0 && name.Length <= 128 && !Array.Exists(name.ToCharArray(), char.IsControl), "Invalid model name.");
            return name;
        }

        static void ArraySize(JsonVal array, int min, int max)
        {
            Require(array.Type == JsonVal.Kind.Array && array.Count >= min && array.Count <= max, "Invalid GMDL array size.");
        }

        internal static void Load(GmdlFolder input, string game, LoadedModel loaded)
        {
            var model = Json(input, "model.json");
            Require(model["game"].AsString() == game && model["formatVersion"].AsInt() == 1, "Wrong model game or version.");
            Require(model["skeletonFile"].AsString() == "skeleton.json" && model["materialsFile"].AsString() == "materials.json",
                "Unexpected GMDL metadata paths.");
            var meshes = model["meshes"];
            ArraySize(meshes, 1, 32);
            var bones = Json(input, "skeleton.json")["bones"];
            ArraySize(bones, 0, 1024);
            var materials = Json(input, "materials.json");
            if (materials.Type == JsonVal.Kind.Object) materials = materials["materials"];
            ArraySize(materials, 1, 128);
            loaded.PackageDir = input.Root;
            loaded.ModelName = Name(model);
            loaded.Category = model["category"].AsString("other");
            loaded.GameId = game;
            loaded.Root = new GameObject(loaded.ModelName);
            loaded.Root.SetActive(false);
            Transform root = loaded.Root.transform;
            var boneTransforms = new Transform[bones.Count];
            var bindPoses = new Matrix4x4[bones.Count];
            var depths = new int[bones.Count];
            // Nonuniform correctives and prop tips (Yi Xuan, Linnai) cannot compound on a leaf.
            var parents = new HashSet<int>();
            for (int i = 0; i < bones.Count; i++) parents.Add(bones[i]["parentIndex"].AsInt(-2));
            var skeleton = new GameObject("Skeleton").transform;
            skeleton.SetParent(root, false);
            for (int i = 0; i < bones.Count; i++)
            {
                var bj = bones[i];
                int parent = bj["parentIndex"].AsInt(-2);
                Require(bj["index"].AsInt(-1) == i && parent >= -1 && parent < i, "Invalid bone order or cycle.");
                depths[i] = parent < 0 ? 1 : depths[parent] + 1;
                Require(depths[i] <= 64, "Deep skeleton.");
                var lp = Components(bj["localPosition"], 3);
                var lr = Components(bj["localRotation"], 4);
                var ls = Components(bj["localScale"], 3);
                var bp = Components(bj["bindPose"], 16);
                var rotation = new Quaternion(lr[0], lr[1], lr[2], lr[3]);
                Require(Math.Abs(Quaternion.Dot(rotation, rotation) - 1f) < 0.01f, "Invalid rest rotation.");
                string boneName = Name(bj);
                bool leaf = parent >= 0 && !parents.Contains(i);
                bool giHelper = loaded.GameId == "genshin" && leaf &&
                    (boneName.StartsWith("AO_", StringComparison.Ordinal) || boneName.StartsWith("HitObject", StringComparison.Ordinal));
                float minScale = giHelper ? 0.001f : leaf ? 0.5f : 0.8f;
                float maxScale = giHelper ? 4f : leaf ? 2f : 1.2f;
                foreach (float scale in ls)
                    if (!(Math.Abs(scale) >= minScale && Math.Abs(scale) <= maxScale))
                        throw new InvalidDataException($"Unexpected GMDL rest scale {scale} on {boneName}.");
                var st = new BonePoseState
                {
                    Index = i, Name = boneName, ParentIndex = parent,
                    RestLocalPos = new Vector3(lp[0], lp[1], lp[2]), RestLocalRot = rotation.normalized,
                    RestLocalScale = new Vector3(ls[0], ls[1], ls[2])
                };
                loaded.Bones.Add(st);
                st.Transform = boneTransforms[i] = new GameObject(st.Name).transform;
                st.Transform.SetParent(parent < 0 ? skeleton : boneTransforms[parent], false);
                st.Transform.localPosition = st.RestLocalPos;
                st.Transform.localRotation = st.RestLocalRot;
                st.Transform.localScale = st.RestLocalScale;
                for (int k = 0; k < 16; k++) bindPoses[i][k / 4, k % 4] = bp[k];
            }

            BindMaterials(input, materials, loaded);
            for (int i = 0; i < meshes.Count; i++)
            {
                var mj = meshes[i];
                string mName = Name(mj);
                string bin = $"meshes/{i}.bin";
                Require(mj["binFile"].AsString() == bin, "Unexpected mesh path.");
                var subs = mj["submeshes"];
                ArraySize(subs, 1, 64);
                var subMats = new Material[subs.Count];
                for (int si = 0; si < subs.Count; si++)
                {
                    int index = subs[si]["materialIndex"].AsInt(-1);
                    Require(index >= 0 && index < loaded.Materials.Count, "Invalid submesh material.");
                    subMats[si] = loaded.Materials[index].UnityMaterial;
                }
                var uMesh = ReadGmdlMesh(input.Read(bin, 32 << 20), mName, mj, loaded, out bool hasSkin);
                var partGo = new GameObject(mName);
                partGo.transform.SetParent(root, false);
                if (loaded.GameId == "genshin" &&
                    (mName.Equals("EffectMesh", StringComparison.OrdinalIgnoreCase) ||
                     mName.Equals("EyeStar", StringComparison.OrdinalIgnoreCase) ||
                     mName.StartsWith("Flycloak", StringComparison.OrdinalIgnoreCase) ||
                     mName.StartsWith("SkillObj_", StringComparison.OrdinalIgnoreCase)))
                    partGo.SetActive(false);
                if (hasSkin)
                {
                    int rootIdx = mj["rootBoneIndex"].AsInt(-1);
                    Require(rootIdx >= 0 && rootIdx < boneTransforms.Length, "Invalid skin root.");
                    uMesh.bindposes = bindPoses;
                    var smr = partGo.AddComponent<SkinnedMeshRenderer>();
                    smr.sharedMesh = uMesh;
                    smr.bones = boneTransforms;
                    smr.rootBone = boneTransforms[rootIdx];
                    smr.sharedMaterials = subMats;
                    smr.updateWhenOffscreen = true;
                    loaded.Renderers.Add(smr);
                }
                else
                {
                    partGo.AddComponent<MeshFilter>().sharedMesh = uMesh;
                    var mr = partGo.AddComponent<MeshRenderer>();
                    mr.sharedMaterials = subMats;
                    loaded.Renderers.Add(mr);
                }
            }
        }

        static float[] Components(JsonVal array, int count)
        {
            ArraySize(array, count, count);
            for (int i = 0; i < count; i++)
                Require(array[i].Type == JsonVal.Kind.Number && Math.Abs(array[i].NumVal) <= 10000, "Invalid bone data.");
            return array.AsFloatArray();
        }

        static readonly string[] AlbedoSlots = { "_MainTex", "MainTex", "BaseMap", "BaseColor", "BaseCol", "BaseColTex", "BaseDiffTexture", "D" };

        static void BindMaterials(GmdlFolder input, JsonVal materials, LoadedModel loaded)
        {
            bool zzz = loaded.GameId == "zzz";
            bool genshin = loaded.GameId == "genshin";
            var shader = Resources.Load<Shader>(zzz ? "OfflineZzz" : genshin ? "OfflineGenshin" : "OfflineGmdl");
            if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing model shader for " + loaded.GameId);
            var images = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            var textures = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
            long pixelsLeft = 48L << 20;
            for (int i = 0; i < materials.Count; i++)
            {
                var pm = ParseMaterial(materials[i], i);
                loaded.Materials.Add(pm);
                Require(pm.Index == i, "Invalid material index.");
                foreach (var t in pm.Textures.Values)
                {
                    if (!images.TryGetValue(t.File, out t.Png))
                    {
                        Require(images.Count < 128, "Too many PNG files.");
                        t.Png = input.Read(t.File, 16 << 20);
                        PngPixels(t.Png);
                        images.Add(t.File, t.Png);
                    }
                    if (pm.Diffuse == null && (t.Role == "albedo" || t.Role == "diffuse")) pm.Diffuse = t;
                }
                foreach (var key in AlbedoSlots)
                    if (pm.Textures.TryGetValue(key, out var t)) { pm.Diffuse = t; break; }

                var mat = pm.UnityMaterial = new Material(shader);
                mat.name = pm.Name;
                Texture2D Texture(MaterialTexRef map, bool linear)
                {
                    var id = linear ? "data:" + map.File : map.File;
                    if (textures.TryGetValue(id, out var found)) return found;
                    pixelsLeft -= PngPixels(map.Png);
                    Require(pixelsLeft >= 0, "Model texture budget exceeded.");
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true, linear);
                    loaded.LoadedTextures.Add(tex);
                    tex.name = Path.GetFileNameWithoutExtension(map.File);
                    Require(tex.LoadImage(map.Png, true), "Invalid texture PNG.");
                    textures.Add(id, tex);
                    return tex;
                }
                if (pm.Diffuse != null) mat.SetTexture("_BaseMap", Texture(pm.Diffuse, !(zzz || genshin) && !pm.Diffuse.Srgb));
                if (zzz)
                {
                    // NapAvatarStandard uses different light data on faces and clothing.
                    bool face = pm.GameShader.EndsWith("StandardFace", StringComparison.Ordinal);
                    bool eye = pm.GameShader.EndsWith("StandardEye", StringComparison.Ordinal);
                    if (!eye && pm.Textures.TryGetValue("_LightTex", out var light))
                    {
                        mat.SetTexture("_LightTex", Texture(light, true));
                        mat.SetFloat("_LightMode", face ? 2 : 1);
                    }
                    if (pm.Vectors.TryGetValue("_ShadowColor", out var shade)) mat.SetColor("_ShadowColor", shade);
                    if (pm.Vectors.TryGetValue("_Color", out var tint)) mat.SetColor("_Color", tint);
                    if (pm.Floats.TryGetValue("_SoftLightWidth", out var width)) mat.SetFloat("_SoftLightWidth", Mathf.Clamp01(width));
                    if (pm.RenderQueue >= 2000 && pm.RenderQueue <= 3000) mat.renderQueue = pm.RenderQueue;
                    if (pm.BlendMode == "Transparent")
                    {
                        mat.SetFloat("_Transparent", 1);
                        mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                        if (pm.Floats.TryGetValue("_ZWrite", out var write)) mat.SetFloat("_ZWrite", write == 1 ? 1 : 0);
                    }
                }
                pm.TwoSided |= pm.CullMode == "Off";
                mat.SetFloat("_Cull", pm.TwoSided ? 0 : pm.CullMode == "Front" ? 1 : 2);
                bool masked = pm.BlendMode == "Cutout" || pm.BlendMode == "BLEND_Masked";
                if (genshin)
                {
                    GenshinMaterial.Bind(pm, masked, Texture);
                    continue;
                }
                if (!zzz) GmdlStageMaterial.Bind(loaded.GameId, pm, masked, Texture);
                float cutoff = pm.AlphaCutoff;
                if (pm.Floats.TryGetValue("_OpacityMaskClipValue", out float clip) || pm.Floats.TryGetValue("_Cutoff", out clip)) cutoff = clip;
                Require(cutoff >= 0 && cutoff <= 1, "Invalid alpha cutoff.");
                pm.AlphaCutoff = masked ? (zzz && cutoff == 0 ? 0.5f : cutoff) : 0;
                mat.SetFloat("_Cutoff", pm.AlphaCutoff);
            }
        }

        // GMDL v1 stores non-interlaced 8-bit gray or RGBA PNGs. No compressed ancillary metadata.
        internal static int PngPixels(byte[] data, bool pmx = false)
        {
            uint Read(int p) => (uint)(data[p] << 24 | data[p + 1] << 16 | data[p + 2] << 8 | data[p + 3]);
            Require(data.Length >= 57 && Read(0) == 0x89504e47 && Read(4) == 0x0d0a1a0a && Read(8) == 13 && Read(12) == 0x49484452, "Not a PNG.");
            uint w = Read(16), h = Read(20);
            Require(w > 0 && h > 0 && w <= 16384 && h <= 16384 && w * h <= 16777216 && data[24] == 8 &&
                (data[25] == 0 || data[25] == 6 || pmx && data[25] == 2) && data[26] == 0 && data[27] == 0 && data[28] == 0, "Unsupported PNG layout.");
            bool idat = false;
            for (int p = 33, count = 0; p <= data.Length - 12 && count < 8192; count++)
            {
                uint size = Read(p), type = Read(p + 4);
                Require(size <= data.Length - p - 12, "Truncated PNG.");
                p += 12 + (int)size;
                if (type == 0x49454e44 && size == 0 && idat && p == data.Length) return (int)(w * h);
                if (type == 0x49444154) idat = true;
                else Require(type == 0x73424954 && size <= 4 && count == 0 || pmx && !idat &&
                    (type == 0x73524742 && size == 1 || type == 0x67414d41 && size == 4 || type == 0x70485973 && size == 9), "Unexpected PNG chunk.");
            }
            throw new InvalidDataException("Missing PNG end.");
        }

        static ParsedMaterialMeta ParseMaterial(JsonVal j, int fallbackIdx)
        {
            var pm = new ParsedMaterialMeta
            {
                Index = j["index"].AsInt(fallbackIdx),
                Name = Name(j),
                SlotName = j["slotName"].AsString(""),
                GameShader = j["gameShader"].AsString(j["masterMaterial"].AsString("")),
                MasterPath = j["masterPath"].AsString(j["sourcePath"].AsString("")),
                ShaderClass = j["shaderClass"].AsString("prop_lit"),
                ShadingModel = j["shadingModel"].AsString(""),
                BlendMode = j["blendMode"].AsString("Opaque"),
                CullMode = j["cullMode"].AsString("Back"),
                TwoSided = j["twoSided"].AsBool(false),
                RenderQueue = j["renderQueue"].AsInt(2000),
                AlphaCutoff = j["opacityMaskClipValue"].AsFloat(0.5f),
                OutlineMaterialIndex = j["outlineMaterialIndex"].AsInt(-1),
            };

            JsonVal pc = j["parentChain"];
            for (int i = 0; i < pc.Count; i++) pm.ParentChain.Add(pc[i].AsString());

            JsonVal kw = j["keywords"];
            for (int i = 0; i < kw.Count; i++) pm.Keywords.Add(kw[i].AsString());

            JsonVal sw = j["switches"];
            if (sw.Type == JsonVal.Kind.Object && sw.ObjVal != null)
                foreach (var kv in sw.ObjVal) pm.Switches[kv.Key] = kv.Value.AsBool();

            JsonVal fl = j["floats"];
            if (fl.Type == JsonVal.Kind.Object && fl.ObjVal != null)
                foreach (var kv in fl.ObjVal) pm.Floats[kv.Key] = kv.Value.AsFloat();

            JsonVal vc = j["vectors"];
            if (vc.Type == JsonVal.Kind.Object && vc.ObjVal != null)
            {
                foreach (var kv in vc.ObjVal)
                {
                    float[] a = kv.Value.AsFloatArray();
                    pm.Vectors[kv.Key] = new Vector4(
                        a.Length > 0 ? a[0] : 0f,
                        a.Length > 1 ? a[1] : 0f,
                        a.Length > 2 ? a[2] : 0f,
                        a.Length > 3 ? a[3] : 1f);
                }
            }

            JsonVal tx = j["textures"];
            Require(tx.Type == JsonVal.Kind.Object && tx.Count <= 64, "Invalid texture table.");
            foreach (var kv in tx.ObjVal)
            {
                string rel = kv.Value["file"].AsString();
                Require(rel.StartsWith("textures/", StringComparison.Ordinal) && rel.EndsWith(".png", StringComparison.Ordinal) &&
                    rel.Length > 13 && rel.Length <= 160 && rel.IndexOf('/', 9) < 0 && rel.IndexOf('\\') < 0,
                    "Invalid texture reference.");
                pm.Textures.Add(kv.Key, new MaterialTexRef
                {
                    Slot = kv.Key, File = rel, Srgb = kv.Value["srgb"].AsBool(true), Role = kv.Value["role"].AsString("other")
                });
            }
            return pm;
        }

        static float Scalar(BinaryReader br)
        {
            float value = br.ReadSingle();
            Require(Math.Abs(value) <= 100000f, "Invalid vertex component.");
            return value;
        }

        static Mesh ReadGmdlMesh(byte[] bytes, string name, JsonVal mj, LoadedModel loaded, out bool hasSkin)
        {
            using (var fs = new MemoryStream(bytes, false))
            using (var br = new BinaryReader(fs, JsonVal.Utf8))
            {
                Require(br.ReadUInt32() == 0x4c444d47 && br.ReadUInt32() == 1, "Unexpected GMDL header.");
                int vCount = br.ReadInt32(), iCount = br.ReadInt32(), uvChannels = br.ReadInt32();
                uint flags = br.ReadUInt32();
                int bsCount = br.ReadInt32();
                Require(br.ReadUInt32() == 0 && flags <= 15 && vCount > 0 && vCount <= loaded.VerticesLeft &&
                    iCount > 0 && iCount <= loaded.IndicesLeft && iCount % 3 == 0 && uvChannels >= 1 && uvChannels <= 4 &&
                    bsCount >= 0 && bsCount <= 256 && vCount * bsCount <= loaded.ShapeVerticesLeft &&
                    bsCount + loaded.ShapeCount <= 512, "Invalid or oversized GMDL mesh.");
                loaded.VerticesLeft -= vCount;
                loaded.IndicesLeft -= iCount;
                loaded.ShapeVerticesLeft -= vCount * bsCount;
                loaded.ShapeCount += bsCount;
                bool hasNormals = (flags & 1u) != 0;
                bool hasTangents = (flags & 2u) != 0;
                bool hasColors = (flags & 4u) != 0;
                hasSkin = (flags & 8u) != 0;
                Require(mj["vertexCount"].AsInt() == vCount && mj["indexCount"].AsInt(iCount) == iCount &&
                    mj["uvChannels"].AsInt() == uvChannels && mj["hasSkin"].Type == JsonVal.Kind.Bool &&
                    mj["hasSkin"].BoolVal == hasSkin && (!hasSkin || loaded.Bones.Count > 0) &&
                    mj["hasNormals"].AsBool() == hasNormals && mj["hasColors"].AsBool() == hasColors &&
                    mj["hasTangents"].AsBool() == hasTangents, "GMDL mesh metadata mismatch.");
                ArraySize(mj["blendShapes"], bsCount, bsCount);
                int stride = 12 + (hasNormals ? 12 : 0) + (hasTangents ? 16 : 0) + 8 * uvChannels + (hasColors ? 4 : 0) + (hasSkin ? 24 : 0);
                Require(bytes.Length >= 32 + stride * vCount + iCount * 4, "Truncated mesh.");
                var mesh = new Mesh();
                loaded.LoadedMeshes.Add(mesh);
                mesh.name = name;
                mesh.indexFormat = (vCount > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16;

                var verts = new Vector3[vCount];
                for (int i = 0; i < vCount; i++)
                    verts[i] = new Vector3(Scalar(br), Scalar(br), Scalar(br));
                mesh.vertices = verts;

                if (hasNormals)
                {
                    var norms = new Vector3[vCount];
                    for (int i = 0; i < vCount; i++)
                        norms[i] = new Vector3(Scalar(br), Scalar(br), Scalar(br));
                    mesh.normals = norms;
                }

                if (hasTangents)
                {
                    var tans = new Vector4[vCount];
                    for (int i = 0; i < vCount; i++)
                        tans[i] = new Vector4(Scalar(br), Scalar(br), Scalar(br), Scalar(br));
                    mesh.tangents = tans;
                }

                for (int ch = 0; ch < uvChannels; ch++)
                {
                    var uvs = new List<Vector2>(vCount);
                    for (int i = 0; i < vCount; i++)
                        uvs.Add(new Vector2(Scalar(br), Scalar(br)));
                    if (ch < 8) mesh.SetUVs(ch, uvs);
                }

                if (hasColors)
                {
                    var cols = new Color32[vCount];
                    byte[] rawC = br.ReadBytes(vCount * 4);
                    for (int i = 0; i < vCount; i++)
                    {
                        int o = i * 4;
                        cols[i] = new Color32(rawC[o], rawC[o + 1], rawC[o + 2], rawC[o + 3]);
                    }
                    mesh.colors32 = cols;
                }

                if (hasSkin)
                {
                    var bIdx = new ushort[vCount * 4];
                    byte[] rawIdx = br.ReadBytes(vCount * 8);
                    Buffer.BlockCopy(rawIdx, 0, bIdx, 0, rawIdx.Length);

                    var bW = new float[vCount * 4];
                    byte[] rawW = br.ReadBytes(vCount * 16);
                    Buffer.BlockCopy(rawW, 0, bW, 0, rawW.Length);

                    for (int i = 0; i < bIdx.Length; i++)
                        Require(bIdx[i] < loaded.Bones.Count && bW[i] >= 0 && bW[i] <= 1, "Invalid bone index or weight.");
                    var weights = new BoneWeight[vCount];
                    for (int i = 0; i < vCount; i++)
                    {
                        int o = i * 4;
                        Require(Math.Abs(bW[o] + bW[o + 1] + bW[o + 2] + bW[o + 3] - 1f) < 0.001f, "Unnormalized skin weights.");
                        weights[i] = new BoneWeight
                        {
                            boneIndex0 = bIdx[o],
                            boneIndex1 = bIdx[o + 1],
                            boneIndex2 = bIdx[o + 2],
                            boneIndex3 = bIdx[o + 3],
                            weight0 = bW[o],
                            weight1 = bW[o + 1],
                            weight2 = bW[o + 2],
                            weight3 = bW[o + 3],
                        };
                    }
                    mesh.boneWeights = weights;
                }

                var allIndices = new int[iCount];
                byte[] rawTris = br.ReadBytes(iCount * 4);
                Buffer.BlockCopy(rawTris, 0, allIndices, 0, rawTris.Length);
                foreach (int index in allIndices) Require((uint)index < (uint)vCount, "Invalid triangle vertex.");
                JsonVal subs = mj["submeshes"];
                mesh.subMeshCount = subs.Count;
                int cursor = 0;
                for (int si = 0; si < subs.Count; si++)
                {
                    int off = subs[si]["indexOffset"].AsInt(-1), cnt = subs[si]["indexCount"].AsInt();
                    Require(off == cursor && cnt > 0 && cnt % 3 == 0 && cnt <= iCount - cursor, "Invalid submesh range.");
                    mesh.SetTriangles(allIndices, off, cnt, si, false);
                    cursor += cnt;
                }
                Require(cursor == iCount, "Unused indices.");
                if (!hasNormals) mesh.RecalculateNormals();
                if (!hasTangents) mesh.RecalculateTangents();

                // Read sparse blendshapes -> Unity AddBlendShapeFrame
                if (bsCount > 0)
                {
                    var dPos = new Vector3[vCount];
                    var dNrm = new Vector3[vCount];
                    var usedNames = new HashSet<string>(StringComparer.Ordinal);
                    for (int s = 0; s < bsCount; s++)
                    {
                        var meta = mj["blendShapes"][s];
                        long begin = fs.Position;
                        int nameLen = br.ReadInt32();
                        Require(nameLen > 0 && nameLen <= 512, "Invalid blendshape name length.");
                        string bsName = JsonVal.Utf8.GetString(br.ReadBytes(nameLen));
                        int sparseCount = br.ReadInt32();
                        // The shared Unity writer records each shape start; the Unreal readers record the first delta.
                        Require(bsName == Name(meta) && usedNames.Add(bsName) && sparseCount >= 0 && sparseCount <= vCount &&
                            sparseCount <= loaded.DeltasLeft && sparseCount == meta["deltaCount"].AsInt(-1) &&
                            meta["deltaOffset"].AsInt(-1) == (loaded.GameId is "starrail" or "zzz" or "genshin" ? begin : fs.Position) &&
                            28 * sparseCount <= fs.Length - fs.Position, "Invalid blendshape data.");
                        loaded.DeltasLeft -= sparseCount;
                        Array.Clear(dPos, 0, vCount);
                        Array.Clear(dNrm, 0, vCount);
                        for (int k = 0; k < sparseCount; k++)
                        {
                            int vi = (int)br.ReadUInt32();
                            float dx = Scalar(br), dy = Scalar(br), dz = Scalar(br);
                            float dnx = Scalar(br), dny = Scalar(br), dnz = Scalar(br);
                            Require((uint)vi < (uint)vCount, "Invalid blendshape vertex.");
                            dPos[vi] = new Vector3(dx, dy, dz);
                            dNrm[vi] = new Vector3(dnx, dny, dnz);
                        }
                        mesh.AddBlendShapeFrame(bsName, 100f, dPos, dNrm, null);
                    }
                }

                Require(fs.Position == fs.Length, "Trailing GMDL data.");
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
