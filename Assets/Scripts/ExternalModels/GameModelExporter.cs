using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace ModelViewer.Core
{
    internal static class GameModelExporter
    {
        sealed class RawBlendShape
        {
            public string Name;
            public int[] Indices;
            public Vector3[] DeltaPos;
            public Vector3[] DeltaNormals;
        }

        sealed class ExportMeshData
        {
            public string Name;
            public Vector3[] Vertices;
            public Vector3[] Normals;
            public List<Vector2[]> UvSets = new List<Vector2[]>();
            public Color32[] Colors;
            public BoneWeight[] Weights;
            public Matrix4x4[] Bindposes;
            public int[] BoneIndices;
            public List<int[]> SubmeshTris = new List<int[]>();
            public List<int> SubmeshMatIndices = new List<int>();
            public List<RawBlendShape> BlendShapes = new List<RawBlendShape>();
            public bool HasSkin;
        }

        sealed class ExportTexData
        {
            public string Name;
            public string RelFile;
            public byte[] PngBytes;
        }

        internal static void ExportAll(LoadedModel model, GmdlFolder output)
        {
            // Use the validated PNG snapshot, never reopen package files during export.
            string safeName = Sanitize(model.ModelName);
            var texList = new List<ExportTexData>();
            var texFileToIdx = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var matObjToIdx = new Dictionary<Material, int>();
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var pm = model.Materials[i];
                matObjToIdx.Add(pm.UnityMaterial, i);
                foreach (var tex in pm.Textures.Values)
                {
                    if (texFileToIdx.ContainsKey(tex.File)) continue;
                    using (var stream = output.Create(tex.File)) stream.Write(tex.Png, 0, tex.Png.Length);
                    texFileToIdx.Add(tex.File, texList.Count);
                    texList.Add(new ExportTexData
                    {
                        Name = Path.GetFileNameWithoutExtension(tex.File), RelFile = tex.File, PngBytes = tex.Png
                    });
                }
            }

            // 2. Capture meshes in rest pose (preserving full bone hierarchy, blendshapes, UV0..UV3, vertex colors)
            var boneMap = new Dictionary<Transform, int>();
            for (int i = 0; i < model.Bones.Count; i++)
                if (model.Bones[i].Transform != null) boneMap[model.Bones[i].Transform] = i;

            var meshes = new List<ExportMeshData>();
            for (int ri = 0; ri < model.Renderers.Count; ri++)
            {
                Renderer r = model.Renderers[ri];
                var smr = r as SkinnedMeshRenderer;
                Mesh m = model.LoadedMeshes[ri];
                if (!r || !m || (smr ? smr.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh) != m)
                    throw new InvalidDataException("Source model was modified.");

                var em = new ExportMeshData
                {
                    Name = string.IsNullOrEmpty(m.name) ? r.name : m.name,
                    Vertices = m.vertices,
                    Normals = m.normals,
                    Colors = m.colors32,
                };

                for (int ch = 0; ch < 4; ch++)
                {
                    var uvList = new List<Vector2>();
                    m.GetUVs(ch, uvList);
                    if (uvList.Count == m.vertexCount) em.UvSets.Add(uvList.ToArray());
                    else if (ch == 0) em.UvSets.Add(new Vector2[m.vertexCount]);
                }

                if (smr)
                {
                    var bones = smr.bones;
                    em.HasSkin = true;
                    em.Weights = m.boneWeights;
                    em.Bindposes = m.bindposes;
                    em.BoneIndices = new int[bones.Length];
                    for (int bi = 0; bi < bones.Length; bi++) em.BoneIndices[bi] = boneMap[bones[bi]];
                }

                var mats = r.sharedMaterials;
                for (int si = 0; si < m.subMeshCount; si++)
                {
                    int[] tris = m.GetTriangles(si);
                    if (tris == null || tris.Length == 0) continue;
                    em.SubmeshTris.Add(tris);
                    int mIdx = 0;
                    if (mats != null && si < mats.Length && mats[si] != null && matObjToIdx.TryGetValue(mats[si], out int foundIdx))
                        mIdx = foundIdx;
                    em.SubmeshMatIndices.Add(mIdx);
                }

                // Extract sparse blendshape deltas
                int vCount = m.vertexCount;
                var dpBuf = new Vector3[vCount];
                var dnBuf = new Vector3[vCount];
                for (int bs = 0; bs < m.blendShapeCount; bs++)
                {
                    int fc = m.GetBlendShapeFrameCount(bs);
                    if (fc <= 0) continue;
                    m.GetBlendShapeFrameVertices(bs, fc - 1, dpBuf, dnBuf, null);
                    var idxs = new List<int>(256);
                    var dpos = new List<Vector3>(256);
                    var dnrm = new List<Vector3>(256);
                    for (int vi = 0; vi < vCount; vi++)
                    {
                        if (dpBuf[vi].sqrMagnitude > 1e-10f || dnBuf[vi].sqrMagnitude > 1e-8f)
                        {
                            idxs.Add(vi);
                            dpos.Add(dpBuf[vi]);
                            dnrm.Add(dnBuf[vi]);
                        }
                    }
                    em.BlendShapes.Add(new RawBlendShape
                    {
                        Name = m.GetBlendShapeName(bs),
                        Indices = idxs.ToArray(),
                        DeltaPos = dpos.ToArray(),
                        DeltaNormals = dnrm.ToArray(),
                    });
                }

                meshes.Add(em);
            }

            using (var metadata = output.Create("material_meta.json")) WriteMaterialMetaJson(metadata, model, false);
            using (var fbx = output.Create(safeName + ".fbx")) WriteBinaryFbx74(fbx, model, meshes, texList, texFileToIdx);
            using (var glb = output.Create(safeName + ".glb")) WriteBinaryGlb20(glb, model, meshes, texList, texFileToIdx);
        }

        static void WriteMaterialMetaJson(Stream destination, LoadedModel model, bool shadowOff)
        {
            var sb = new StringBuilder(32768);
            sb.Append("{\n");
            sb.Append($"  \"game\": \"{JsonVal.Escape(model.GameId)}\",\n");
            sb.Append($"  \"modelName\": \"{JsonVal.Escape(model.ModelName)}\",\n");
            sb.Append($"  \"category\": \"{JsonVal.Escape(model.Category)}\",\n");
            sb.Append($"  \"shadowOff\": {(shadowOff ? "true" : "false")},\n");
            sb.Append($"  \"boneCount\": {model.Bones.Count},\n");
            sb.Append($"  \"blendShapeCount\": {model.ShapeCount},\n");
            sb.Append("  \"materials\": [\n");
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var pm = model.Materials[i];
                sb.Append("    {\n");
                sb.Append($"      \"index\": {pm.Index},\n");
                sb.Append($"      \"name\": \"{JsonVal.Escape(pm.Name)}\",\n");
                sb.Append($"      \"slotName\": \"{JsonVal.Escape(pm.SlotName)}\",\n");
                sb.Append($"      \"gameShader\": \"{JsonVal.Escape(pm.GameShader)}\",\n");
                sb.Append($"      \"shaderClass\": \"{JsonVal.Escape(pm.ShaderClass)}\",\n");
                sb.Append($"      \"shadingModel\": \"{JsonVal.Escape(pm.ShadingModel)}\",\n");
                sb.Append($"      \"blendMode\": \"{JsonVal.Escape(pm.BlendMode)}\",\n");
                sb.Append($"      \"cullMode\": \"{JsonVal.Escape(pm.CullMode)}\",\n");
                sb.Append($"      \"twoSided\": {(pm.TwoSided ? "true" : "false")},\n");
                sb.Append($"      \"alphaCutoff\": {pm.AlphaCutoff.ToString("G", CultureInfo.InvariantCulture)},\n");
                sb.Append($"      \"outlineMaterialIndex\": {pm.OutlineMaterialIndex},\n");

                sb.Append("      \"floats\": {");
                int fi = 0;
                foreach (var kv in pm.Floats)
                {
                    if (fi++ > 0) sb.Append(", ");
                    sb.Append($"\"{JsonVal.Escape(kv.Key)}\": {kv.Value.ToString("G", CultureInfo.InvariantCulture)}");
                }
                sb.Append("},\n");

                sb.Append("      \"vectors\": {");
                int vi = 0;
                foreach (var kv in pm.Vectors)
                {
                    if (vi++ > 0) sb.Append(", ");
                    var v = kv.Value;
                    sb.Append($"\"{JsonVal.Escape(kv.Key)}\": [{v.x.ToString("G", CultureInfo.InvariantCulture)}, {v.y.ToString("G", CultureInfo.InvariantCulture)}, {v.z.ToString("G", CultureInfo.InvariantCulture)}, {v.w.ToString("G", CultureInfo.InvariantCulture)}]");
                }
                sb.Append("},\n");

                sb.Append("      \"switches\": {");
                int si = 0;
                foreach (var kv in pm.Switches)
                {
                    if (si++ > 0) sb.Append(", ");
                    sb.Append($"\"{JsonVal.Escape(kv.Key)}\": {(kv.Value ? "true" : "false")}");
                }
                sb.Append("},\n");

                sb.Append("      \"textures\": {");
                int ti = 0;
                foreach (var kv in pm.Textures)
                {
                    if (ti++ > 0) sb.Append(", ");
                    string relFn = kv.Value.File;
                    sb.Append($"\"{JsonVal.Escape(kv.Key)}\": {{\"file\": \"{JsonVal.Escape(relFn)}\", \"srgb\": {(kv.Value.Srgb ? "true" : "false")}, \"role\": \"{JsonVal.Escape(kv.Value.Role)}\"}}");
                }
                sb.Append("}\n");
                sb.Append(i + 1 < model.Materials.Count ? "    },\n" : "    }\n");
            }
            sb.Append("  ]\n}\n");
            using var writer = new StreamWriter(destination, JsonVal.Utf8);
            writer.Write(sb.ToString());
        }

        // =====================================================================
        // Binary FBX 7.4 Writer
        // =====================================================================
        static readonly byte[] FbxFileId = { 0x28, 0xB3, 0x2A, 0xEB, 0xB6, 0x24, 0xCC, 0xC2, 0xBF, 0xC8, 0xB0, 0x2A, 0xA9, 0x2B, 0xFC, 0xF1 };
        static readonly byte[] FbxFootId = { 0xFA, 0xBC, 0xAB, 0x09, 0xD0, 0xC8, 0xD4, 0x66, 0xB1, 0x76, 0xFB, 0x83, 0x1C, 0xF7, 0x26, 0x7E };
        static readonly byte[] FbxFooterMagic = { 0xF8, 0x5A, 0x8C, 0x6A, 0xDE, 0xF5, 0xD9, 0x7E, 0xEC, 0xE9, 0x0C, 0xE3, 0x75, 0x8F, 0x29, 0x0B };

        sealed class FbxNode
        {
            public string Name;
            public List<byte[]> Props = new List<byte[]>();
            public List<FbxNode> Children = new List<FbxNode>();
            public FbxNode(string name, params byte[][] props) { Name = name; if (props != null) Props.AddRange(props); }

            public void WriteTo(BinaryWriter bw, Stream ms)
            {
                long startPos = ms.Position;
                bw.Write(0u); // endOffset placeholder
                bw.Write((uint)Props.Count);
                long propLenPos = ms.Position;
                bw.Write(0u); // propListLen placeholder
                byte[] nameBytes = Encoding.ASCII.GetBytes(Name);
                bw.Write((byte)nameBytes.Length);
                bw.Write(nameBytes);

                long propsStart = ms.Position;
                for (int i = 0; i < Props.Count; i++) bw.Write(Props[i]);
                long propsEnd = ms.Position;

                if (Children.Count > 0)
                {
                    for (int i = 0; i < Children.Count; i++) Children[i].WriteTo(bw, ms);
                    bw.Write(new byte[13]); // null sentinel
                }

                long endPos = ms.Position;
                ms.Position = startPos;
                bw.Write((uint)endPos);
                ms.Position = propLenPos;
                bw.Write((uint)(propsEnd - propsStart));
                ms.Position = endPos;
            }
        }

        static class FP
        {
            public static byte[] Bool(bool v) => new byte[] { (byte)'C', (byte)(v ? 1 : 0) };
            public static byte[] I32(int v) { var b = new byte[5]; b[0] = (byte)'I'; Buffer.BlockCopy(BitConverter.GetBytes(v), 0, b, 1, 4); return b; }
            public static byte[] I64(long v) { var b = new byte[9]; b[0] = (byte)'L'; Buffer.BlockCopy(BitConverter.GetBytes(v), 0, b, 1, 8); return b; }
            public static byte[] F64(double v) { var b = new byte[9]; b[0] = (byte)'D'; Buffer.BlockCopy(BitConverter.GetBytes(v), 0, b, 1, 8); return b; }
            public static byte[] Str(string s)
            {
                byte[] utf = Encoding.UTF8.GetBytes(s ?? "");
                var b = new byte[5 + utf.Length];
                b[0] = (byte)'S';
                Buffer.BlockCopy(BitConverter.GetBytes(utf.Length), 0, b, 1, 4);
                Buffer.BlockCopy(utf, 0, b, 5, utf.Length);
                return b;
            }
            public static byte[] Raw(byte[] raw)
            {
                var b = new byte[5 + raw.Length];
                b[0] = (byte)'R';
                Buffer.BlockCopy(BitConverter.GetBytes(raw.Length), 0, b, 1, 4);
                Buffer.BlockCopy(raw, 0, b, 5, raw.Length);
                return b;
            }
            public static byte[] ArrF64(double[] arr)
            {
                byte[] raw = new byte[arr.Length * 8];
                Buffer.BlockCopy(arr, 0, raw, 0, raw.Length);
                return Arr((byte)'d', arr.Length, raw);
            }
            public static byte[] ArrI32(int[] arr)
            {
                byte[] raw = new byte[arr.Length * 4];
                Buffer.BlockCopy(arr, 0, raw, 0, raw.Length);
                return Arr((byte)'i', arr.Length, raw);
            }
            static byte[] Arr(byte code, int count, byte[] raw)
            {
                var b = new byte[13 + raw.Length];
                b[0] = code;
                Buffer.BlockCopy(BitConverter.GetBytes(count), 0, b, 1, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(0), 0, b, 5, 4); // uncompressed
                Buffer.BlockCopy(BitConverter.GetBytes(raw.Length), 0, b, 9, 4);
                Buffer.BlockCopy(raw, 0, b, 13, raw.Length);
                return b;
            }
        }

        static FbxNode P70(string name, string t1, string t2, string flags, params byte[][] vals)
        {
            var n = new FbxNode("P", FP.Str(name), FP.Str(t1), FP.Str(t2), FP.Str(flags));
            if (vals != null) n.Props.AddRange(vals);
            return n;
        }

        static Quaternion ReflectQuatX(Quaternion q) => new Quaternion(-q.x, q.y, q.z, -q.w);

        static Matrix4x4 ReflectMatrixX(Matrix4x4 m)
        {
            Matrix4x4 r = m;
            r.m01 = -r.m01; r.m02 = -r.m02; r.m03 = -r.m03;
            r.m10 = -r.m10; r.m20 = -r.m20; r.m30 = -r.m30;
            return r;
        }

        static Vector3 QuatToFbxEulerDegXyz(Quaternion q)
        {
            Matrix4x4 m = Matrix4x4.Rotate(Quaternion.Normalize(q));
            float sy = Mathf.Clamp(m.m02, -1f, 1f);
            float y = Mathf.Asin(sy);
            float x, z;
            if (Mathf.Abs(sy) < 0.99999f)
            {
                x = Mathf.Atan2(-m.m12, m.m22);
                z = Mathf.Atan2(-m.m01, m.m00);
            }
            else
            {
                x = Mathf.Atan2(m.m21, m.m11);
                z = 0f;
            }
            return new Vector3(x * Mathf.Rad2Deg, y * Mathf.Rad2Deg, z * Mathf.Rad2Deg);
        }

        static double[] MatToColMajor(Matrix4x4 m) => new double[]
        {
            m.m00, m.m10, m.m20, m.m30,
            m.m01, m.m11, m.m21, m.m31,
            m.m02, m.m12, m.m22, m.m32,
            m.m03, m.m13, m.m23, m.m33,
        };

        static void WriteBinaryFbx74(
            Stream destination,
            LoadedModel model,
            List<ExportMeshData> meshes,
            List<ExportTexData> textures,
            Dictionary<string, int> texFileToIdx)
        {
            long nextId = 1000000L;
            long AllocId() => nextId++;

            var objects = new List<FbxNode>();
            var conns = new List<FbxNode>();
            void ConnOO(long child, long parent) => conns.Add(new FbxNode("C", FP.Str("OO"), FP.I64(child), FP.I64(parent)));
            void ConnOP(long child, long parent, string prop) => conns.Add(new FbxNode("C", FP.Str("OP"), FP.I64(child), FP.I64(parent), FP.Str(prop)));

            // Right-handed rest world matrices in meters.
            int bCount = model.Bones.Count;
            var boneIds = new long[bCount];
            var boneWorldRh = new Matrix4x4[bCount];
            var boneWorldReady = new bool[bCount];
            var bindPoseNodes = new Dictionary<long, Matrix4x4>();

            Matrix4x4 ComputeBoneWorldRh(int idx, int depth)
            {
                if (boneWorldReady[idx]) return boneWorldRh[idx];
                var bb = model.Bones[idx];
                Vector3 lp = new Vector3(-bb.RestLocalPos.x, bb.RestLocalPos.y, bb.RestLocalPos.z);
                Quaternion lr = ReflectQuatX(bb.RestLocalRot);
                Matrix4x4 local = Matrix4x4.TRS(lp, lr, bb.RestLocalScale);
                Matrix4x4 w = (bb.ParentIndex >= 0 && bb.ParentIndex < bCount && bb.ParentIndex != idx && depth < bCount)
                    ? ComputeBoneWorldRh(bb.ParentIndex, depth + 1) * local
                    : local;
                boneWorldRh[idx] = w;
                boneWorldReady[idx] = true;
                return w;
            }

            for (int i = 0; i < bCount; i++)
            {
                ComputeBoneWorldRh(i, 0);
                boneIds[i] = AllocId();
            }

            for (int i = 0; i < bCount; i++)
            {
                var b = model.Bones[i];
                Vector3 lpRh = new Vector3(-b.RestLocalPos.x, b.RestLocalPos.y, b.RestLocalPos.z);
                Quaternion lrRh = ReflectQuatX(b.RestLocalRot);
                Vector3 lsRh = b.RestLocalScale;

                long id = boneIds[i];
                long attrId = AllocId();

                Vector3 eulerDeg = QuatToFbxEulerDegXyz(lrRh);
                var attr = new FbxNode("NodeAttribute", FP.I64(attrId), FP.Str(b.Name + "\u0000\u0001NodeAttribute"), FP.Str("LimbNode"));
                attr.Children.Add(new FbxNode("TypeFlags", FP.Str("Skeleton")));
                var attrP70 = new FbxNode("Properties70");
                attrP70.Children.Add(P70("Size", "double", "Number", "", FP.F64(0.05)));
                attr.Children.Add(attrP70);

                var limb = new FbxNode("Model", FP.I64(id), FP.Str(b.Name + "\u0000\u0001Model"), FP.Str("LimbNode"));
                limb.Children.Add(new FbxNode("Version", FP.I32(232)));
                var p70 = new FbxNode("Properties70");
                p70.Children.Add(P70("Lcl Translation", "Lcl Translation", "", "A", FP.F64(lpRh.x), FP.F64(lpRh.y), FP.F64(lpRh.z)));
                p70.Children.Add(P70("Lcl Rotation", "Lcl Rotation", "", "A", FP.F64(eulerDeg.x), FP.F64(eulerDeg.y), FP.F64(eulerDeg.z)));
                p70.Children.Add(P70("Lcl Scaling", "Lcl Scaling", "", "A", FP.F64(lsRh.x), FP.F64(lsRh.y), FP.F64(lsRh.z)));
                p70.Children.Add(P70("RotationOrder", "enum", "", "", FP.I32(0)));
                p70.Children.Add(P70("InheritType", "enum", "", "", FP.I32(1)));
                p70.Children.Add(P70("DefaultAttributeIndex", "int", "Integer", "", FP.I32(0)));
                limb.Children.Add(p70);
                limb.Children.Add(new FbxNode("MultiLayer", FP.I32(0)));
                limb.Children.Add(new FbxNode("MultiTake", FP.I32(0)));
                limb.Children.Add(new FbxNode("Shading", FP.Bool(true)));
                limb.Children.Add(new FbxNode("Culling", FP.Str("CullingOff")));

                objects.Add(attr);
                objects.Add(limb);
                ConnOO(attrId, id);
                ConnOO(id, (b.ParentIndex >= 0 && b.ParentIndex < bCount && b.ParentIndex != i) ? boneIds[b.ParentIndex] : 0L);
                bindPoseNodes[id] = boneWorldRh[i];
            }

            // Embedded PNG Videos + Textures
            var texIds = new long[textures.Count];
            for (int i = 0; i < textures.Count; i++)
            {
                long vidId = AllocId();
                long texId = AllocId();
                texIds[i] = texId;
                var td = textures[i];

                var vid = new FbxNode("Video", FP.I64(vidId), FP.Str(td.Name + "\u0000\u0001Video"), FP.Str("Clip"));
                vid.Children.Add(new FbxNode("Type", FP.Str("Clip")));
                var vp70 = new FbxNode("Properties70");
                vp70.Children.Add(P70("Path", "KString", "XRefUrl", "", FP.Str(td.RelFile)));
                vid.Children.Add(vp70);
                vid.Children.Add(new FbxNode("UseMipMap", FP.I32(0)));
                vid.Children.Add(new FbxNode("Filename", FP.Str(td.RelFile)));
                vid.Children.Add(new FbxNode("RelativeFilename", FP.Str(td.RelFile)));
                vid.Children.Add(new FbxNode("Content", FP.Raw(td.PngBytes)));

                var tex = new FbxNode("Texture", FP.I64(texId), FP.Str(td.Name + "\u0000\u0001Texture"), FP.Str(""));
                tex.Children.Add(new FbxNode("Type", FP.Str("TextureVideoClip")));
                tex.Children.Add(new FbxNode("Version", FP.I32(202)));
                tex.Children.Add(new FbxNode("TextureName", FP.Str(td.Name + "\u0000\u0001Texture")));
                var tp70 = new FbxNode("Properties70");
                tp70.Children.Add(P70("UVSet", "KString", "", "", FP.Str("UVMap")));
                tp70.Children.Add(P70("UseMaterial", "bool", "", "", FP.I32(1)));
                tex.Children.Add(tp70);
                tex.Children.Add(new FbxNode("Media", FP.Str(td.Name + "\u0000\u0001Video")));
                tex.Children.Add(new FbxNode("FileName", FP.Str(td.RelFile)));
                tex.Children.Add(new FbxNode("RelativeFilename", FP.Str(td.RelFile)));

                objects.Add(vid);
                objects.Add(tex);
                ConnOO(vidId, texId);
            }

            // Materials
            var matIds = new long[Math.Max(model.Materials.Count, 1)];
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var pm = model.Materials[i];
                long mId = AllocId();
                matIds[i] = mId;

                var mn = new FbxNode("Material", FP.I64(mId), FP.Str(pm.Name + "\u0000\u0001Material"), FP.Str(""));
                mn.Children.Add(new FbxNode("Version", FP.I32(102)));
                mn.Children.Add(new FbxNode("ShadingModel", FP.Str("phong")));
                mn.Children.Add(new FbxNode("MultiLayer", FP.I32(0)));
                var mp70 = new FbxNode("Properties70");
                mp70.Children.Add(P70("DiffuseColor", "Color", "", "A", FP.F64(1.0), FP.F64(1.0), FP.F64(1.0)));
                mp70.Children.Add(P70("DiffuseFactor", "Number", "", "A", FP.F64(1.0)));
                mp70.Children.Add(P70("SpecularColor", "Color", "", "A", FP.F64(0.2), FP.F64(0.2), FP.F64(0.2)));
                mp70.Children.Add(P70("Shininess", "Number", "", "A", FP.F64(20.0)));
                mp70.Children.Add(P70("GameShader", "KString", "", "", FP.Str(pm.GameShader ?? "")));
                mp70.Children.Add(P70("ShaderClass", "KString", "", "", FP.Str(pm.ShaderClass ?? "")));
                mn.Children.Add(mp70);
                objects.Add(mn);

                // Link Diffuse & Normal textures to standard FBX material slots
                int diffTex = pm.Diffuse == null ? -1 : texFileToIdx[pm.Diffuse.File];
                if (diffTex >= 0) ConnOP(texIds[diffTex], mId, "DiffuseColor");
                int normTex = FindTexIndexByRoles(pm, texFileToIdx, "normal", "normal_rm", "nrm");
                if (normTex >= 0) ConnOP(texIds[normTex], mId, "NormalMap");
                int emisTex = FindTexIndexByRoles(pm, texFileToIdx, "emission", "emissive");
                if (emisTex >= 0) ConnOP(texIds[emisTex], mId, "EmissiveColor");
            }

            // Geometries + Mesh Models + BlendShapes + Skin Clusters
            for (int mi = 0; mi < meshes.Count; mi++)
            {
                var em = meshes[mi];
                int vCount = em.Vertices.Length;
                long geomId = AllocId();
                long meshModelId = AllocId();

                var verts = new double[vCount * 3];
                for (int i = 0; i < vCount; i++)
                {
                    verts[i * 3] = -em.Vertices[i].x;
                    verts[i * 3 + 1] = em.Vertices[i].y;
                    verts[i * 3 + 2] = em.Vertices[i].z;
                }

                // Gather all submesh triangles with flipped winding (X-reflection swaps i1, i2)
                int totalTris = 0;
                for (int si = 0; si < em.SubmeshTris.Count; si++) totalTris += em.SubmeshTris[si].Length / 3;
                var polyIdx = new int[totalTris * 3];
                var cornerVertIdx = new int[totalTris * 3];
                var matPolyIdx = new int[totalTris];
                var localMatToGlobal = new List<int>();
                var globalToLocalMat = new Dictionary<int, int>();

                int tCursor = 0;
                for (int si = 0; si < em.SubmeshTris.Count; si++)
                {
                    int gMat = em.SubmeshMatIndices[si];
                    if (!globalToLocalMat.TryGetValue(gMat, out int lMat))
                    {
                        lMat = localMatToGlobal.Count;
                        localMatToGlobal.Add(gMat);
                        globalToLocalMat[gMat] = lMat;
                    }
                    int[] tris = em.SubmeshTris[si];
                    for (int k = 0; k + 2 < tris.Length; k += 3)
                    {
                        int i0 = tris[k], i1 = tris[k + 2], i2 = tris[k + 1]; // X-reflected winding
                        int o = tCursor * 3;
                        polyIdx[o] = i0; polyIdx[o + 1] = i1; polyIdx[o + 2] = -(i2 + 1);
                        cornerVertIdx[o] = i0; cornerVertIdx[o + 1] = i1; cornerVertIdx[o + 2] = i2;
                        matPolyIdx[tCursor] = lMat;
                        tCursor++;
                    }
                }

                var geom = new FbxNode("Geometry", FP.I64(geomId), FP.Str(em.Name + "\u0000\u0001Geometry"), FP.Str("Mesh"));
                geom.Children.Add(new FbxNode("Properties70"));
                geom.Children.Add(new FbxNode("GeometryVersion", FP.I32(124)));
                geom.Children.Add(new FbxNode("Vertices", FP.ArrF64(verts)));
                geom.Children.Add(new FbxNode("PolygonVertexIndex", FP.ArrI32(polyIdx)));

                // Normals (ByPolygonVertex Direct)
                var norms = new double[totalTris * 9];
                for (int c = 0; c < cornerVertIdx.Length; c++)
                {
                    int vi = cornerVertIdx[c];
                    Vector3 n = (em.Normals != null && vi < em.Normals.Length) ? em.Normals[vi] : Vector3.up;
                    norms[c * 3] = -n.x;
                    norms[c * 3 + 1] = n.y;
                    norms[c * 3 + 2] = n.z;
                }
                var leNorm = new FbxNode("LayerElementNormal", FP.I32(0));
                leNorm.Children.Add(new FbxNode("Version", FP.I32(101)));
                leNorm.Children.Add(new FbxNode("Name", FP.Str("")));
                leNorm.Children.Add(new FbxNode("MappingInformationType", FP.Str("ByPolygonVertex")));
                leNorm.Children.Add(new FbxNode("ReferenceInformationType", FP.Str("Direct")));
                leNorm.Children.Add(new FbxNode("Normals", FP.ArrF64(norms)));
                geom.Children.Add(leNorm);

                // UV0..UV3
                for (int ch = 0; ch < em.UvSets.Count; ch++)
                {
                    var uvArr = new double[vCount * 2];
                    for (int i = 0; i < vCount; i++)
                    {
                        uvArr[i * 2] = em.UvSets[ch][i].x;
                        uvArr[i * 2 + 1] = em.UvSets[ch][i].y;
                    }
                    var leUv = new FbxNode("LayerElementUV", FP.I32(ch));
                    leUv.Children.Add(new FbxNode("Version", FP.I32(101)));
                    leUv.Children.Add(new FbxNode("Name", FP.Str(ch == 0 ? "UVMap" : $"UVMap_{ch}")));
                    leUv.Children.Add(new FbxNode("MappingInformationType", FP.Str("ByPolygonVertex")));
                    leUv.Children.Add(new FbxNode("ReferenceInformationType", FP.Str("IndexToDirect")));
                    leUv.Children.Add(new FbxNode("UV", FP.ArrF64(uvArr)));
                    leUv.Children.Add(new FbxNode("UVIndex", FP.ArrI32(cornerVertIdx)));
                    geom.Children.Add(leUv);
                }

                // Vertex Colors RGBA (preserves smooth outline normals & masks!)
                bool hasColors = em.Colors != null && em.Colors.Length == vCount;
                if (hasColors)
                {
                    var colArr = new double[vCount * 4];
                    for (int i = 0; i < vCount; i++)
                    {
                        colArr[i * 4] = em.Colors[i].r / 255.0;
                        colArr[i * 4 + 1] = em.Colors[i].g / 255.0;
                        colArr[i * 4 + 2] = em.Colors[i].b / 255.0;
                        colArr[i * 4 + 3] = em.Colors[i].a / 255.0;
                    }
                    var leCol = new FbxNode("LayerElementColor", FP.I32(0));
                    leCol.Children.Add(new FbxNode("Version", FP.I32(101)));
                    leCol.Children.Add(new FbxNode("Name", FP.Str("Color")));
                    leCol.Children.Add(new FbxNode("MappingInformationType", FP.Str("ByPolygonVertex")));
                    leCol.Children.Add(new FbxNode("ReferenceInformationType", FP.Str("IndexToDirect")));
                    leCol.Children.Add(new FbxNode("Colors", FP.ArrF64(colArr)));
                    leCol.Children.Add(new FbxNode("ColorIndex", FP.ArrI32(cornerVertIdx)));
                    geom.Children.Add(leCol);
                }

                // Materials mapping ByPolygon
                var leMat = new FbxNode("LayerElementMaterial", FP.I32(0));
                leMat.Children.Add(new FbxNode("Version", FP.I32(101)));
                leMat.Children.Add(new FbxNode("Name", FP.Str("")));
                leMat.Children.Add(new FbxNode("MappingInformationType", FP.Str("ByPolygon")));
                leMat.Children.Add(new FbxNode("ReferenceInformationType", FP.Str("IndexToDirect")));
                leMat.Children.Add(new FbxNode("Materials", FP.ArrI32(matPolyIdx)));
                geom.Children.Add(leMat);

                // Layer 0 + extra UV layers
                var layer0 = new FbxNode("Layer", FP.I32(0));
                layer0.Children.Add(new FbxNode("Version", FP.I32(100)));
                AddLayerRef(layer0, "LayerElementNormal", 0);
                AddLayerRef(layer0, "LayerElementUV", 0);
                if (hasColors) AddLayerRef(layer0, "LayerElementColor", 0);
                AddLayerRef(layer0, "LayerElementMaterial", 0);
                geom.Children.Add(layer0);
                for (int ch = 1; ch < em.UvSets.Count; ch++)
                {
                    var lExtra = new FbxNode("Layer", FP.I32(ch));
                    lExtra.Children.Add(new FbxNode("Version", FP.I32(100)));
                    AddLayerRef(lExtra, "LayerElementUV", ch);
                    geom.Children.Add(lExtra);
                }
                objects.Add(geom);

                var mNode = new FbxNode("Model", FP.I64(meshModelId), FP.Str(em.Name + "\u0000\u0001Model"), FP.Str("Mesh"));
                mNode.Children.Add(new FbxNode("Version", FP.I32(232)));
                var mp70 = new FbxNode("Properties70");
                mp70.Children.Add(P70("Lcl Translation", "Lcl Translation", "", "A", FP.F64(0), FP.F64(0), FP.F64(0)));
                mp70.Children.Add(P70("Lcl Rotation", "Lcl Rotation", "", "A", FP.F64(0), FP.F64(0), FP.F64(0)));
                mp70.Children.Add(P70("Lcl Scaling", "Lcl Scaling", "", "A", FP.F64(1), FP.F64(1), FP.F64(1)));
                mp70.Children.Add(P70("DefaultAttributeIndex", "int", "Integer", "", FP.I32(0)));
                mNode.Children.Add(mp70);
                mNode.Children.Add(new FbxNode("MultiLayer", FP.I32(0)));
                mNode.Children.Add(new FbxNode("MultiTake", FP.I32(0)));
                mNode.Children.Add(new FbxNode("Shading", FP.Bool(true)));
                mNode.Children.Add(new FbxNode("Culling", FP.Str("CullingOff")));
                objects.Add(mNode);

                ConnOO(meshModelId, 0L);
                ConnOO(geomId, meshModelId);
                for (int lm = 0; lm < localMatToGlobal.Count; lm++)
                {
                    int gMat = localMatToGlobal[lm];
                    if (gMat >= 0 && gMat < matIds.Length) ConnOO(matIds[gMat], meshModelId);
                }
                bindPoseNodes[meshModelId] = Matrix4x4.identity;

                // BlendShape Deformer
                if (em.BlendShapes.Count > 0)
                {
                    long bsId = AllocId();
                    var bsNode = new FbxNode("Deformer", FP.I64(bsId), FP.Str(em.Name + "_BlendShape\u0000\u0001Deformer"), FP.Str("BlendShape"));
                    bsNode.Children.Add(new FbxNode("Version", FP.I32(100)));
                    objects.Add(bsNode);
                    ConnOO(bsId, geomId);

                    for (int s = 0; s < em.BlendShapes.Count; s++)
                    {
                        var bs = em.BlendShapes[s];
                        long chanId = AllocId();
                        long shapeId = AllocId();
                        var chan = new FbxNode("Deformer", FP.I64(chanId), FP.Str(bs.Name + "\u0000\u0001SubDeformer"), FP.Str("BlendShapeChannel"));
                        chan.Children.Add(new FbxNode("Version", FP.I32(100)));
                        chan.Children.Add(new FbxNode("DeformPercent", FP.F64(0.0)));
                        chan.Children.Add(new FbxNode("FullWeights", FP.ArrF64(new[] { 100.0 })));
                        var cp70 = new FbxNode("Properties70");
                        cp70.Children.Add(P70("DeformPercent", "Number", "", "A", FP.F64(0.0)));
                        chan.Children.Add(cp70);

                        int sc = bs.Indices.Length;
                        var sv = new double[sc * 3];
                        var sn = new double[sc * 3];
                        for (int k = 0; k < sc; k++)
                        {
                            sv[k * 3] = -bs.DeltaPos[k].x;
                            sv[k * 3 + 1] = bs.DeltaPos[k].y;
                            sv[k * 3 + 2] = bs.DeltaPos[k].z;
                            sn[k * 3] = -bs.DeltaNormals[k].x;
                            sn[k * 3 + 1] = bs.DeltaNormals[k].y;
                            sn[k * 3 + 2] = bs.DeltaNormals[k].z;
                        }
                        var shape = new FbxNode("Geometry", FP.I64(shapeId), FP.Str(bs.Name + "\u0000\u0001Geometry"), FP.Str("Shape"));
                        shape.Children.Add(new FbxNode("Version", FP.I32(100)));
                        shape.Children.Add(new FbxNode("Indexes", FP.ArrI32(bs.Indices)));
                        shape.Children.Add(new FbxNode("Vertices", FP.ArrF64(sv)));
                        shape.Children.Add(new FbxNode("Normals", FP.ArrF64(sn)));

                        objects.Add(chan);
                        objects.Add(shape);
                        ConnOO(chanId, bsId);
                        ConnOO(shapeId, chanId);
                    }
                }

                // Skin Deformer + Clusters
                if (em.HasSkin && bCount > 0)
                {
                    long skinId = AllocId();
                    var skin = new FbxNode("Deformer", FP.I64(skinId), FP.Str(em.Name + "_Skin\u0000\u0001Deformer"), FP.Str("Skin"));
                    skin.Children.Add(new FbxNode("Version", FP.I32(101)));
                    skin.Children.Add(new FbxNode("Link_DeformAcuracy", FP.F64(50.0)));
                    objects.Add(skin);
                    ConnOO(skinId, geomId);

                    var perBone = new Dictionary<int, double>[bCount];
                    void AddW(int bSlot, float w, int vi)
                    {
                        if (w <= 1e-6f || (uint)bSlot >= (uint)em.BoneIndices.Length) return;
                        int boneIdx = em.BoneIndices[bSlot];
                        if ((uint)boneIdx >= (uint)bCount) return;
                        if (perBone[boneIdx] == null) perBone[boneIdx] = new Dictionary<int, double>();
                        perBone[boneIdx][vi] = perBone[boneIdx].TryGetValue(vi, out double prev) ? prev + w : w;
                    }
                    for (int vi = 0; vi < vCount; vi++)
                    {
                        var bw = em.Weights[vi];
                        float sum = bw.weight0 + bw.weight1 + bw.weight2 + bw.weight3;
                        float inv = sum > 1e-6f ? 1f / sum : 0f;
                        AddW(bw.boneIndex0, sum > 1e-6f ? bw.weight0 * inv : 1f, vi);
                        AddW(bw.boneIndex1, bw.weight1 * inv, vi);
                        AddW(bw.boneIndex2, bw.weight2 * inv, vi);
                        AddW(bw.boneIndex3, bw.weight3 * inv, vi);
                    }

                    for (int bi = 0; bi < bCount; bi++)
                    {
                        var map = perBone[bi];
                        if (map == null || map.Count == 0) continue;
                        long clId = AllocId();
                        var idxArr = new int[map.Count];
                        var wArr = new double[map.Count];
                        int k = 0;
                        foreach (var kv in map) { idxArr[k] = kv.Key; wArr[k] = kv.Value; k++; }

                        Matrix4x4 linkMat = boneWorldRh[bi];
                        Matrix4x4 xformMat = (em.Bindposes != null && bi < em.Bindposes.Length)
                            ? ReflectMatrixX(em.Bindposes[bi])
                            : linkMat.inverse;

                        var cl = new FbxNode("Deformer", FP.I64(clId), FP.Str($"Cluster_{bi}\u0000\u0001SubDeformer"), FP.Str("Cluster"));
                        cl.Children.Add(new FbxNode("Version", FP.I32(100)));
                        cl.Children.Add(new FbxNode("UserData", FP.Str(""), FP.Str("")));
                        cl.Children.Add(new FbxNode("Indexes", FP.ArrI32(idxArr)));
                        cl.Children.Add(new FbxNode("Weights", FP.ArrF64(wArr)));
                        cl.Children.Add(new FbxNode("Transform", FP.ArrF64(MatToColMajor(xformMat))));
                        cl.Children.Add(new FbxNode("TransformLink", FP.ArrF64(MatToColMajor(linkMat))));
                        cl.Children.Add(new FbxNode("Mode", FP.Str("TotalOne")));
                        objects.Add(cl);
                        ConnOO(clId, skinId);
                        ConnOO(boneIds[bi], clId);
                    }
                }
            }

            // BindPose
            if (bindPoseNodes.Count > 0)
            {
                long poseId = AllocId();
                var pose = new FbxNode("Pose", FP.I64(poseId), FP.Str("BindPose\u0000\u0001Pose"), FP.Str("BindPose"));
                pose.Children.Add(new FbxNode("Type", FP.Str("BindPose")));
                pose.Children.Add(new FbxNode("Version", FP.I32(100)));
                pose.Children.Add(new FbxNode("NbPoseNodes", FP.I32(bindPoseNodes.Count)));
                foreach (var kv in bindPoseNodes)
                {
                    var pn = new FbxNode("PoseNode");
                    pn.Children.Add(new FbxNode("Node", FP.I64(kv.Key)));
                    pn.Children.Add(new FbxNode("Matrix", FP.ArrF64(MatToColMajor(kv.Value))));
                    pose.Children.Add(pn);
                }
                objects.Add(pose);
            }

            // Top-level FBX sections
            var headerExt = new FbxNode("FBXHeaderExtension");
            headerExt.Children.Add(new FbxNode("FBXHeaderVersion", FP.I32(1003)));
            headerExt.Children.Add(new FbxNode("FBXVersion", FP.I32(7400)));
            headerExt.Children.Add(new FbxNode("Creator", FP.Str("ModelViewer FBX 7.4 Exporter")));

            var globalSettings = new FbxNode("GlobalSettings");
            globalSettings.Children.Add(new FbxNode("Version", FP.I32(1000)));
            var gsP70 = new FbxNode("Properties70");
            gsP70.Children.Add(P70("UpAxis", "int", "Integer", "", FP.I32(1)));
            gsP70.Children.Add(P70("UpAxisSign", "int", "Integer", "", FP.I32(1)));
            gsP70.Children.Add(P70("FrontAxis", "int", "Integer", "", FP.I32(2)));
            gsP70.Children.Add(P70("FrontAxisSign", "int", "Integer", "", FP.I32(1)));
            gsP70.Children.Add(P70("CoordAxis", "int", "Integer", "", FP.I32(0)));
            gsP70.Children.Add(P70("CoordAxisSign", "int", "Integer", "", FP.I32(1)));
            gsP70.Children.Add(P70("UnitScaleFactor", "double", "Number", "", FP.F64(100.0)));
            gsP70.Children.Add(P70("OriginalUnitScaleFactor", "double", "Number", "", FP.F64(100.0)));
            globalSettings.Children.Add(gsP70);

            var defs = BuildDefinitions(objects);
            var objsNode = new FbxNode("Objects");
            objsNode.Children.AddRange(objects);
            var connsNode = new FbxNode("Connections");
            connsNode.Children.AddRange(conns);

            var ms = destination;
            using (var bw = new BinaryWriter(ms, Encoding.ASCII, true))
            {
                bw.Write(Encoding.ASCII.GetBytes("Kaydara FBX Binary  \0"));
                bw.Write((byte)0x1A);
                bw.Write((byte)0x00);
                bw.Write(7400u);

                headerExt.WriteTo(bw, ms);
                new FbxNode("FileId", FP.Raw(FbxFileId)).WriteTo(bw, ms);
                new FbxNode("CreationTime", FP.Str("2026-12-17 00:00:00:000")).WriteTo(bw, ms);
                new FbxNode("Creator", FP.Str("ModelViewer FBX 7.4 Exporter")).WriteTo(bw, ms);
                globalSettings.WriteTo(bw, ms);
                defs.WriteTo(bw, ms);
                objsNode.WriteTo(bw, ms);
                connsNode.WriteTo(bw, ms);
                bw.Write(new byte[13]); // root null sentinel

                // FBX 7400 Footer
                bw.Write(FbxFootId);
                bw.Write(new byte[4]);
                long pad = (16 - (ms.Position % 16)) % 16;
                if (pad == 0) pad = 16;
                bw.Write(new byte[pad]);
                bw.Write(7400u);
                bw.Write(new byte[120]);
                bw.Write(FbxFooterMagic);
            }
        }

        static void AddLayerRef(FbxNode layer, string typeName, int typedIdx)
        {
            var le = new FbxNode("LayerElement");
            le.Children.Add(new FbxNode("Type", FP.Str(typeName)));
            le.Children.Add(new FbxNode("TypedIndex", FP.I32(typedIdx)));
            layer.Children.Add(le);
        }

        static FbxNode BuildDefinitions(List<FbxNode> objects)
        {
            var counts = new Dictionary<string, int>();
            foreach (var o in objects)
                counts[o.Name] = counts.TryGetValue(o.Name, out int c) ? c + 1 : 1;

            var defs = new FbxNode("Definitions");
            defs.Children.Add(new FbxNode("Version", FP.I32(100)));
            defs.Children.Add(new FbxNode("Count", FP.I32(objects.Count + 1)));
            var gs = new FbxNode("ObjectType", FP.Str("GlobalSettings"));
            gs.Children.Add(new FbxNode("Count", FP.I32(1)));
            defs.Children.Add(gs);
            foreach (var kv in counts)
            {
                var ot = new FbxNode("ObjectType", FP.Str(kv.Key));
                ot.Children.Add(new FbxNode("Count", FP.I32(kv.Value)));
                defs.Children.Add(ot);
            }
            return defs;
        }

        // =====================================================================
        // Binary GLB 2.0 Writer (Full Bones, Skin, BlendShapes, UV0..3, Colors)
        // =====================================================================
        static void WriteBinaryGlb20(
            Stream destination,
            LoadedModel model,
            List<ExportMeshData> meshes,
            List<ExportTexData> textures,
            Dictionary<string, int> texFileToIdx)
        {
            // Retain the existing buffers until the JSON size is known, then stream them once.
            var chunks = new List<byte[]>();
            int binarySize = 0;
            var bvs = new List<string>();
            var accs = new List<string>();

            int AddBufView(byte[] data, int target = 0)
            {
                int off = binarySize;
                binarySize = checked(binarySize + ((data.Length + 3) & ~3));
                chunks.Add(data);
                int idx = bvs.Count;
                string tgt = target > 0 ? $",\"target\":{target}" : "";
                bvs.Add($"{{\"buffer\":0,\"byteOffset\":{off},\"byteLength\":{data.Length}{tgt}}}");
                return idx;
            }

            int AddAccessor(int bv, int compType, int count, string type, float[] min = null, float[] max = null, bool normalized = false)
            {
                int idx = accs.Count;
                var sb = new StringBuilder();
                sb.Append($"{{\"bufferView\":{bv},\"componentType\":{compType},\"count\":{count},\"type\":\"{type}\"");
                if (normalized) sb.Append(",\"normalized\":true");
                if (min != null) sb.Append(",\"min\":[").Append(FmtFloats(min)).Append("]");
                if (max != null) sb.Append(",\"max\":[").Append(FmtFloats(max)).Append("]");
                sb.Append("}");
                accs.Add(sb.ToString());
                return idx;
            }

            // Images & Textures
            var imgJson = new List<string>();
            var texJson = new List<string>();
            for (int i = 0; i < textures.Count; i++)
            {
                int bv = AddBufView(textures[i].PngBytes);
                imgJson.Add($"{{\"bufferView\":{bv},\"mimeType\":\"image/png\",\"name\":\"{JsonVal.Escape(textures[i].Name)}\"}}");
                texJson.Add($"{{\"source\":{i}}}");
            }

            // Materials
            var matJson = new List<string>();
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var pm = model.Materials[i];
                int diff = pm.Diffuse == null ? -1 : texFileToIdx[pm.Diffuse.File];
                int norm = FindTexIndexByRoles(pm, texFileToIdx, "normal", "normal_rm", "nrm");
                var pbr = new StringBuilder();
                pbr.Append("\"pbrMetallicRoughness\":{");
                if (diff >= 0) pbr.Append($"\"baseColorTexture\":{{\"index\":{diff}}},");
                pbr.Append("\"metallicFactor\":0.0,\"roughnessFactor\":0.8}");
                string normStr = norm >= 0 ? $",\"normalTexture\":{{\"index\":{norm}}}" : "";
                string dsStr = pm.TwoSided ? ",\"doubleSided\":true" : "";
                string alphaStr = pm.BlendMode == "Transparent" ? ",\"alphaMode\":\"BLEND\"" :
                                  (pm.AlphaCutoff > 0.01f ? $",\"alphaMode\":\"MASK\",\"alphaCutoff\":{pm.AlphaCutoff.ToString("G", CultureInfo.InvariantCulture)}" : "");
                matJson.Add($"{{\"name\":\"{JsonVal.Escape(pm.Name)}\",{pbr}{normStr}{dsStr}{alphaStr}}}");
            }
            if (matJson.Count == 0) matJson.Add("{\"name\":\"Default\"}");

            // Nodes: [0..bCount-1] = bones, followed by mesh nodes
            int bCount = model.Bones.Count;
            var childrenByBone = new List<int>[bCount];
            var rootNodes = new List<int>();
            for (int i = 0; i < bCount; i++) childrenByBone[i] = new List<int>();
            for (int i = 0; i < bCount; i++)
            {
                int p = model.Bones[i].ParentIndex;
                if (p >= 0 && p < bCount && p != i) childrenByBone[p].Add(i);
                else rootNodes.Add(i);
            }

            var nodesJson = new List<string>();
            var boneWorldRh = new Matrix4x4[bCount];
            for (int i = 0; i < bCount; i++)
            {
                var b = model.Bones[i];
                Vector3 t = new Vector3(-b.RestLocalPos.x, b.RestLocalPos.y, b.RestLocalPos.z);
                Quaternion r = ReflectQuatX(b.RestLocalRot);
                Vector3 s = b.RestLocalScale;
                Matrix4x4 lm = Matrix4x4.TRS(t, r, s);
                boneWorldRh[i] = (b.ParentIndex >= 0 && b.ParentIndex < i) ? boneWorldRh[b.ParentIndex] * lm : lm;

                var sb = new StringBuilder();
                sb.Append($"{{\"name\":\"{JsonVal.Escape(b.Name)}\"");
                sb.Append($",\"translation\":[{FmtFloats(new[] { t.x, t.y, t.z })}]");
                sb.Append($",\"rotation\":[{FmtFloats(new[] { r.x, r.y, r.z, r.w })}]");
                sb.Append($",\"scale\":[{FmtFloats(new[] { s.x, s.y, s.z })}]");
                if (childrenByBone[i].Count > 0) sb.Append(",\"children\":[").Append(string.Join(",", childrenByBone[i])).Append("]");
                sb.Append("}");
                nodesJson.Add(sb.ToString());
            }

            var skinsJson = new List<string>();
            int sharedSkinIdx = -1;
            if (bCount > 0)
            {
                var ibmBytes = new byte[bCount * 64];
                for (int i = 0; i < bCount; i++)
                {
                    Matrix4x4 inv = boneWorldRh[i].inverse;
                    float[] f16 = { inv.m00, inv.m10, inv.m20, inv.m30, inv.m01, inv.m11, inv.m21, inv.m31, inv.m02, inv.m12, inv.m22, inv.m32, inv.m03, inv.m13, inv.m23, inv.m33 };
                    Buffer.BlockCopy(f16, 0, ibmBytes, i * 64, 64);
                }
                int ibmAcc = AddAccessor(AddBufView(ibmBytes), 5126, bCount, "MAT4");
                var jointIds = new int[bCount];
                for (int i = 0; i < bCount; i++) jointIds[i] = i;
                skinsJson.Add($"{{\"inverseBindMatrices\":{ibmAcc},\"joints\":[{string.Join(",", jointIds)}]}}");
                sharedSkinIdx = 0;
            }

            var meshesJson = new List<string>();
            for (int mi = 0; mi < meshes.Count; mi++)
            {
                var em = meshes[mi];
                int vCount = em.Vertices.Length;

                // POSITION + bounds
                var posArr = new float[vCount * 3];
                float[] pMin = { float.MaxValue, float.MaxValue, float.MaxValue };
                float[] pMax = { float.MinValue, float.MinValue, float.MinValue };
                for (int i = 0; i < vCount; i++)
                {
                    float x = -em.Vertices[i].x, y = em.Vertices[i].y, z = em.Vertices[i].z;
                    posArr[i * 3] = x; posArr[i * 3 + 1] = y; posArr[i * 3 + 2] = z;
                    if (x < pMin[0]) pMin[0] = x; if (x > pMax[0]) pMax[0] = x;
                    if (y < pMin[1]) pMin[1] = y; if (y > pMax[1]) pMax[1] = y;
                    if (z < pMin[2]) pMin[2] = z; if (z > pMax[2]) pMax[2] = z;
                }
                int posAcc = AddAccessor(AddBufView(FloatsToBytes(posArr), 34962), 5126, vCount, "VEC3", pMin, pMax);

                // NORMAL
                var nrmArr = new float[vCount * 3];
                for (int i = 0; i < vCount; i++)
                {
                    Vector3 n = (em.Normals != null && i < em.Normals.Length) ? em.Normals[i] : Vector3.up;
                    nrmArr[i * 3] = -n.x; nrmArr[i * 3 + 1] = n.y; nrmArr[i * 3 + 2] = n.z;
                }
                int nrmAcc = AddAccessor(AddBufView(FloatsToBytes(nrmArr), 34962), 5126, vCount, "VEC3");

                // TEXCOORD_0..3 (glTF V=0 top -> flip 1-v relative to Unity V=0 bottom)
                var uvAccs = new List<int>();
                for (int ch = 0; ch < em.UvSets.Count; ch++)
                {
                    var uvArr = new float[vCount * 2];
                    for (int i = 0; i < vCount; i++)
                    {
                        uvArr[i * 2] = em.UvSets[ch][i].x;
                        uvArr[i * 2 + 1] = 1f - em.UvSets[ch][i].y;
                    }
                    uvAccs.Add(AddAccessor(AddBufView(FloatsToBytes(uvArr), 34962), 5126, vCount, "VEC2"));
                }

                // COLOR_0 (RGBA8 normalized)
                int colAcc = -1;
                if (em.Colors != null && em.Colors.Length == vCount)
                {
                    var cb = new byte[vCount * 4];
                    for (int i = 0; i < vCount; i++)
                    {
                        cb[i * 4] = em.Colors[i].r; cb[i * 4 + 1] = em.Colors[i].g;
                        cb[i * 4 + 2] = em.Colors[i].b; cb[i * 4 + 3] = em.Colors[i].a;
                    }
                    colAcc = AddAccessor(AddBufView(cb, 34962), 5121, vCount, "VEC4", null, null, true);
                }

                // JOINTS_0 & WEIGHTS_0
                int jAcc = -1, wAcc = -1;
                if (em.HasSkin && sharedSkinIdx >= 0)
                {
                    var jb = new ushort[vCount * 4];
                    var wb = new float[vCount * 4];
                    for (int i = 0; i < vCount; i++)
                    {
                        var bw = em.Weights[i];
                        int b0 = (uint)bw.boneIndex0 < (uint)em.BoneIndices.Length ? em.BoneIndices[bw.boneIndex0] : 0;
                        int b1 = (uint)bw.boneIndex1 < (uint)em.BoneIndices.Length ? em.BoneIndices[bw.boneIndex1] : 0;
                        int b2 = (uint)bw.boneIndex2 < (uint)em.BoneIndices.Length ? em.BoneIndices[bw.boneIndex2] : 0;
                        int b3 = (uint)bw.boneIndex3 < (uint)em.BoneIndices.Length ? em.BoneIndices[bw.boneIndex3] : 0;
                        float s = bw.weight0 + bw.weight1 + bw.weight2 + bw.weight3;
                        float inv = s > 1e-6f ? 1f / s : 0f;
                        jb[i * 4] = (ushort)b0; jb[i * 4 + 1] = (ushort)b1; jb[i * 4 + 2] = (ushort)b2; jb[i * 4 + 3] = (ushort)b3;
                        wb[i * 4] = s > 1e-6f ? bw.weight0 * inv : 1f;
                        wb[i * 4 + 1] = bw.weight1 * inv;
                        wb[i * 4 + 2] = bw.weight2 * inv;
                        wb[i * 4 + 3] = bw.weight3 * inv;
                    }
                    byte[] jRaw = new byte[jb.Length * 2];
                    Buffer.BlockCopy(jb, 0, jRaw, 0, jRaw.Length);
                    jAcc = AddAccessor(AddBufView(jRaw, 34962), 5123, vCount, "VEC4");
                    wAcc = AddAccessor(AddBufView(FloatsToBytes(wb), 34962), 5126, vCount, "VEC4");
                }

                // The decoder limits the total dense morph allocation across all meshes.
                var targetJson = new List<string>();
                var targetNames = new List<string>();
                for (int s = 0; s < em.BlendShapes.Count; s++)
                {
                    var bs = em.BlendShapes[s];
                    var dp = new float[vCount * 3];
                    float[] tMin = { 0f, 0f, 0f }, tMax = { 0f, 0f, 0f };
                    for (int k = 0; k < bs.Indices.Length; k++)
                    {
                        int vi = bs.Indices[k];
                        float dx = -bs.DeltaPos[k].x, dy = bs.DeltaPos[k].y, dz = bs.DeltaPos[k].z;
                        dp[vi * 3] = dx; dp[vi * 3 + 1] = dy; dp[vi * 3 + 2] = dz;
                        if (dx < tMin[0]) tMin[0] = dx; if (dx > tMax[0]) tMax[0] = dx;
                        if (dy < tMin[1]) tMin[1] = dy; if (dy > tMax[1]) tMax[1] = dy;
                        if (dz < tMin[2]) tMin[2] = dz; if (dz > tMax[2]) tMax[2] = dz;
                    }
                    int tAcc = AddAccessor(AddBufView(FloatsToBytes(dp), 34962), 5126, vCount, "VEC3", tMin, tMax);
                    targetJson.Add($"{{\"POSITION\":{tAcc}}}");
                    targetNames.Add($"\"{JsonVal.Escape(bs.Name)}\"");
                }

                // Submesh primitives
                var attrSb = new StringBuilder();
                attrSb.Append($"\"POSITION\":{posAcc},\"NORMAL\":{nrmAcc}");
                for (int ch = 0; ch < uvAccs.Count; ch++) attrSb.Append($",\"TEXCOORD_{ch}\":{uvAccs[ch]}");
                if (colAcc >= 0) attrSb.Append($",\"COLOR_0\":{colAcc}");
                if (jAcc >= 0) attrSb.Append($",\"JOINTS_0\":{jAcc},\"WEIGHTS_0\":{wAcc}");
                string attrs = attrSb.ToString();
                string targetsStr = targetJson.Count > 0 ? $",\"targets\":[{string.Join(",", targetJson)}]" : "";

                var prims = new List<string>();
                for (int si = 0; si < em.SubmeshTris.Count; si++)
                {
                    int[] tris = em.SubmeshTris[si];
                    var flipped = new uint[tris.Length];
                    for (int k = 0; k + 2 < tris.Length; k += 3)
                    {
                        flipped[k] = (uint)tris[k];
                        flipped[k + 1] = (uint)tris[k + 2];
                        flipped[k + 2] = (uint)tris[k + 1];
                    }
                    byte[] iRaw = new byte[flipped.Length * 4];
                    Buffer.BlockCopy(flipped, 0, iRaw, 0, iRaw.Length);
                    int iAcc = AddAccessor(AddBufView(iRaw, 34963), 5125, flipped.Length, "SCALAR");
                    int matIdx = Math.Min(em.SubmeshMatIndices[si], matJson.Count - 1);
                    prims.Add($"{{\"attributes\":{{{attrs}}},\"indices\":{iAcc},\"material\":{matIdx}{targetsStr}}}");
                }

                string extrasStr = targetNames.Count > 0 ? $",\"extras\":{{\"targetNames\":[{string.Join(",", targetNames)}]}}" : "";
                meshesJson.Add($"{{\"name\":\"{JsonVal.Escape(em.Name)}\",\"primitives\":[{string.Join(",", prims)}]{extrasStr}}}");

                int meshNodeIdx = nodesJson.Count;
                string skinRef = (em.HasSkin && sharedSkinIdx >= 0) ? $",\"skin\":{sharedSkinIdx}" : "";
                nodesJson.Add($"{{\"name\":\"{JsonVal.Escape(em.Name)}\",\"mesh\":{mi}{skinRef}}}");
                rootNodes.Add(meshNodeIdx);
            }

            var gltf = new StringBuilder();
            gltf.Append("{\"asset\":{\"version\":\"2.0\",\"generator\":\"ModelViewer GLB 2.0 Exporter\"}");
            gltf.Append(",\"scene\":0");
            gltf.Append($",\"scenes\":[{{\"nodes\":[{string.Join(",", rootNodes)}]}}] ");
            gltf.Append($",\"nodes\":[{string.Join(",", nodesJson)}]");
            gltf.Append($",\"meshes\":[{string.Join(",", meshesJson)}]");
            if (skinsJson.Count > 0) gltf.Append($",\"skins\":[{string.Join(",", skinsJson)}]");
            gltf.Append($",\"materials\":[{string.Join(",", matJson)}]");
            if (texJson.Count > 0) gltf.Append($",\"textures\":[{string.Join(",", texJson)}]");
            if (imgJson.Count > 0) gltf.Append($",\"images\":[{string.Join(",", imgJson)}]");
            gltf.Append($",\"accessors\":[{string.Join(",", accs)}]");
            gltf.Append($",\"bufferViews\":[{string.Join(",", bvs)}]");
            gltf.Append($",\"buffers\":[{{\"byteLength\":{binarySize}}}]}}");

            byte[] jsonRaw = Encoding.UTF8.GetBytes(gltf.ToString());
            int jsonPad = (4 - (jsonRaw.Length & 3)) & 3;
            int totalLen = 12 + 8 + jsonRaw.Length + jsonPad + 8 + binarySize;

            using (var bw = new BinaryWriter(destination))
            {
                bw.Write(0x46546C67u); // "glTF"
                bw.Write(2u);
                bw.Write((uint)totalLen);
                bw.Write((uint)(jsonRaw.Length + jsonPad));
                bw.Write(0x4E4F534Au); // "JSON"
                bw.Write(jsonRaw);
                for (int p = 0; p < jsonPad; p++) bw.Write((byte)0x20);
                bw.Write((uint)binarySize);
                bw.Write(0x004E4942u); // "BIN\0"
                foreach (var chunk in chunks)
                {
                    bw.Write(chunk);
                    for (int i = 0; i < ((-chunk.Length) & 3); i++) bw.Write((byte)0);
                }
            }
        }

        static byte[] FloatsToBytes(float[] arr)
        {
            var b = new byte[arr.Length * 4];
            Buffer.BlockCopy(arr, 0, b, 0, b.Length);
            return b;
        }

        static string FmtFloats(float[] arr)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(',');
                float v = float.IsNaN(arr[i]) || float.IsInfinity(arr[i]) ? 0f : arr[i];
                sb.Append(v.ToString("G", CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        static int FindTexIndexByRoles(ParsedMaterialMeta pm, Dictionary<string, int> texFileToIdx, params string[] roles)
        {
            foreach (string role in roles)
            {
                foreach (var kv in pm.Textures)
                {
                    if (string.Equals(kv.Value.Role, role, StringComparison.OrdinalIgnoreCase) ||
                        kv.Key.IndexOf(role, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string fn = kv.Value.File;
                        if (texFileToIdx.TryGetValue(fn, out int idx)) return idx;
                    }
                }
            }
            return -1;
        }

        static string Sanitize(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (char c in s) sb.Append((char.IsLetterOrDigit(c) || c == '_' || c == '-') ? c : '_');
            return sb.Length > 0 ? sb.ToString() : "model";
        }
    }
}
