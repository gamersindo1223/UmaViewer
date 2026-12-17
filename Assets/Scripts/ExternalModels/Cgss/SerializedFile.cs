// Adapted from the supplied CGSSViewer/Assets/Scripts/Assets/SerializedFile.cs.
using System;
using System.Collections.Generic;

namespace UmaViewerExternal.Cgss
{
    /// <summary>
    /// Reader for the SerializedFile inside a UnityFS node: header, embedded
    /// TypeTree blob (when present), object table, and dynamic <c>Texture2D</c>
    /// extraction across Unity 2017.4, 2018.x, 2020.3, and 2022.3+.
    /// </summary>
    internal sealed class SerializedFile
    {
        public const int ClassTexture2D = 28;
        const int AlignMetaFlag = 0x4000;

        // Standard Unity SerializedFile CommonString buffer (1,209 bytes).
        static readonly Dictionary<int, string> CommonStrings = BuildCommonStrings();

        public struct Object
        {
            public long PathId;
            public int Offset;      // absolute, inside this serialized file
            public int Size;
            public int TypeId;
            public int SizeOffset;
        }

        public struct TypeNode
        {
            public byte Level;
            public byte TypeFlags;
            public string Type;
            public string Name;
            public int ByteSize;
            public int MetaFlag;
        }

        public struct TextureInfo
        {
            public string Name;
            public int Width;
            public int Height;
            public int Format;
            public int MipCount;
            public uint ImageSize;
            public int InlineOffset;
            public int InlineSize;
            public string StreamPath;
            public long StreamOffset;
            public uint StreamSize;
            public int WrapU;
            public int WrapV;
        }

        public uint Version;
        public string UnityVersion = "";
        public int UnityMajor;
        public int UnityMinor;
        public int DataOffset;
        public bool TypeTreeEnabled;
        public readonly List<int> TypeClassIds = new List<int>();
        public readonly List<TypeNode[]> TypeTrees = new List<TypeNode[]>();
        public readonly List<Object> Objects = new List<Object>();

        static Dictionary<int, string> BuildCommonStrings()
        {
            const string blob =
                "AABB\0AnimationClip\0AnimationCurve\0AnimationState\0Array\0Base\0BitField\0bitset\0bool\0char\0" +
                "ColorRGBA\0Component\0data\0deque\0double\0dynamic_array\0FastPropertyName\0first\0float\0Font\0" +
                "GameObject\0Generic Mono\0GradientNEW\0GUID\0GUIStyle\0int\0list\0long long\0map\0Matrix4x4f\0" +
                "MdFour\0MonoBehaviour\0MonoScript\0m_ByteSize\0m_Curve\0m_EditorClassIdentifier\0m_EditorHideFlags\0" +
                "m_Enabled\0m_ExtensionPtr\0m_GameObject\0m_Index\0m_IsArray\0m_IsStatic\0m_MetaFlag\0m_Name\0" +
                "m_ObjectHideFlags\0m_PrefabInternal\0m_PrefabParentObject\0m_Script\0m_StaticEditorFlags\0m_Type\0" +
                "m_Version\0Object\0pair\0PPtr<Component>\0PPtr<GameObject>\0PPtr<Material>\0PPtr<MonoBehaviour>\0" +
                "PPtr<MonoScript>\0PPtr<Object>\0PPtr<Prefab>\0PPtr<Sprite>\0PPtr<TextAsset>\0PPtr<Texture>\0" +
                "PPtr<Texture2D>\0PPtr<Transform>\0Prefab\0Quaternionf\0Rectf\0RectInt\0RectOffset\0second\0set\0" +
                "short\0size\0SInt16\0SInt32\0SInt64\0SInt8\0staticvector\0string\0TextAsset\0TextMesh\0Texture\0" +
                "Texture2D\0Transform\0TypelessData\0UInt16\0UInt32\0UInt64\0UInt8\0unsigned int\0unsigned long long\0" +
                "unsigned short\0vector\0Vector2f\0Vector3f\0Vector4f\0m_ScriptingClassIdentifier\0Gradient\0Type*\0" +
                "int2_storage\0int3_storage\0BoundsInt\0m_CorrespondingSourceObject\0m_PrefabInstance\0m_PrefabAsset\0" +
                "FileSize\0Hash128\0RenderingLayerMask\0fixed_array\0EntityId\0";

            var map = new Dictionary<int, string>(128);
            int start = 0;
            for (int i = 0; i < blob.Length; i++)
            {
                if (blob[i] != '\0') continue;
                map[start] = blob.Substring(start, i - start);
                start = i + 1;
            }
            return map;
        }

        public static SerializedFile TryRead(byte[] d)
        {
            try
            {
                return Read(d);
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
        }

        static SerializedFile Read(byte[] d)
        {
            if (d == null || d.Length < 20) return null;

            int p = 0;
            ReadU32Be(d, ref p);                          // metadata size
            ReadU32Be(d, ref p);                          // file size
            uint version = ReadU32Be(d, ref p);
            long dataOffset = ReadU32Be(d, ref p);
            if (version < 9 || version > 32) return null;

            p += 1;                                       // endian flag: 0 = little
            p += 3;                                       // reserved
            if (version >= 22)
            {
                ReadU32Be(d, ref p);                      // metadata size
                ReadI64Be(d, ref p);                      // file size
                dataOffset = ReadI64Be(d, ref p);
                ReadI64Be(d, ref p);                      // unknown
            }

            if (dataOffset < 0 || dataOffset > d.Length) return null;
            var file = new SerializedFile { Version = version, DataOffset = (int)dataOffset };

            if (version >= 7)
            {
                file.UnityVersion = ReadCString(d, ref p);
                ParseUnityVersion(file.UnityVersion, out file.UnityMajor, out file.UnityMinor);
            }
            if (version >= 8) p += 4;                     // target platform
            if (version >= 13) file.TypeTreeEnabled = d[p++] != 0;

            int typeCount = ReadI32(d, ref p);
            if (typeCount < 0 || typeCount > 8192) return null;
            for (int i = 0; i < typeCount; i++)
            {
                int classId = ReadI32(d, ref p);
                file.TypeClassIds.Add(classId);

                if (version >= 16) p += 1;                // stripped
                if (version >= 17) p += 2;                // script type index
                if (version >= 13)
                {
                    if (classId == 114) p += 16;          // script id
                    p += 16;                              // old type hash
                }

                TypeNode[] nodes = null;
                if (file.TypeTreeEnabled)
                {
                    int nodeCount = ReadI32(d, ref p);
                    int stringSize = ReadI32(d, ref p);
                    if (nodeCount < 0 || nodeCount > 32768 || stringSize < 0 || stringSize > d.Length) return null;
                    int stride = version >= 19 ? 32 : 24;
                    int nodesStart = p;
                    int stringsStart = nodesStart + nodeCount * stride;
                    int blobEnd = stringsStart + stringSize;
                    if (blobEnd < 0 || blobEnd > d.Length) return null;

                    if (classId == ClassTexture2D || classId == 43)
                        nodes = ParseTypeTreeBlob(d, nodesStart, nodeCount, stride, stringsStart, stringSize);

                    p = blobEnd;
                }
                file.TypeTrees.Add(nodes);

                if (version >= 21)
                {
                    int refTypes = ReadI32(d, ref p);
                    if (refTypes < 0 || refTypes > 8192) return null;
                    p += refTypes * 4;
                }
                if (p < 0 || p > d.Length) return null;
            }

            if (version >= 7 && version < 14) p += 4;

            int objectCount = ReadI32(d, ref p);
            if (objectCount < 0 || objectCount > 1000000) return null;
            for (int i = 0; i < objectCount; i++)
            {
                p = (p + 3) & ~3;
                long pathId = ReadI64(d, ref p);
                long start = version >= 22 ? ReadI64(d, ref p) : ReadU32(d, ref p);
                uint size = ReadU32(d, ref p);
                int typeId = ReadI32(d, ref p);

                long absolute = file.DataOffset + start;
                if (absolute < 0 || absolute > d.Length - (long)size) continue;
                file.Objects.Add(new Object
                {
                    PathId = pathId,
                    Offset = (int)absolute,
                    Size = (int)size,
                    SizeOffset = p - 8,
                    TypeId = typeId,
                });
            }
            return file;
        }

        // Unity 2022 player files: GameObject.m_Component and AssetBundle.m_PreloadTable
        // contain local PPtr entries (file ID + 64-bit path ID). Never load foreign behaviours.
        internal void RemoveScriptReferences(byte[] data)
        {
            if (Version != 22 || data[16] != 0 || !TypeTreeEnabled)
                throw new System.IO.InvalidDataException("Expected a little-endian Unity 2022 model.");
            var scripts = new HashSet<long>();
            foreach (var obj in Objects)
                if (ClassIdOf(obj.TypeId) == 114) scripts.Add(obj.PathId);
            if (scripts.Count == 0) return;
            foreach (var obj in Objects)
            {
                int type = ClassIdOf(obj.TypeId);
                if (type != 1 && type != 142) continue;
                int pos = obj.Offset, end = pos + obj.Size;
                if (obj.Size < 8 || pos < DataOffset || obj.SizeOffset + 4 > DataOffset)
                    throw new System.IO.InvalidDataException("Invalid model object bounds.");
                if (type == 142)
                {
                    int length = ReadI32(data, ref pos);
                    if (length < 0 || length > end - pos - 7) throw new System.IO.InvalidDataException("Invalid bundle name.");
                    pos = (pos + length + 3) & ~3;
                }
                int count = ReadI32(data, ref pos);
                if (count < 0 || count > (end - pos) / 12) throw new System.IO.InvalidDataException("Invalid component list.");
                int write = pos;
                for (int i = 0; i < count; i++)
                {
                    int entry = pos + i * 12;
                    if (BitConverter.ToInt32(data, entry) == 0 && scripts.Contains(BitConverter.ToInt64(data, entry + 4)))
                    {
                        if (type == 142) Array.Clear(data, entry, 12); // Keep container preload indices stable.
                        continue;
                    }
                    if (type == 1 && write != entry) Buffer.BlockCopy(data, entry, data, write, 12);
                    write += 12;
                }
                int tail = pos + count * 12;
                if (type != 1 || write == tail) continue;
                Buffer.BlockCopy(data, tail, data, write, end - tail);
                BitConverter.GetBytes((write - pos) / 12).CopyTo(data, pos - 4);
                BitConverter.GetBytes(obj.Size - (tail - write)).CopyTo(data, obj.SizeOffset);
            }
        }

        static TypeNode[] ParseTypeTreeBlob(byte[] d, int nodesStart, int count, int stride,
                                            int stringsStart, int stringSize)
        {
            var nodes = new TypeNode[count];
            for (int i = 0; i < count; i++)
            {
                int np = nodesStart + i * stride;
                byte level = d[np + 2];
                if (level > 48) throw new ArgumentOutOfRangeException(nameof(level));
                byte typeFlags = d[np + 3];
                uint typeOff = (uint)(d[np + 4] | d[np + 5] << 8 | d[np + 6] << 16 | d[np + 7] << 24);
                uint nameOff = (uint)(d[np + 8] | d[np + 9] << 8 | d[np + 10] << 16 | d[np + 11] << 24);
                int byteSize = d[np + 12] | d[np + 13] << 8 | d[np + 14] << 16 | d[np + 15] << 24;
                int metaFlag = d[np + 20] | d[np + 21] << 8 | d[np + 22] << 16 | d[np + 23] << 24;

                nodes[i] = new TypeNode
                {
                    Level = level,
                    TypeFlags = typeFlags,
                    Type = ResolveTypeString(d, stringsStart, stringSize, typeOff),
                    Name = ResolveTypeString(d, stringsStart, stringSize, nameOff),
                    ByteSize = byteSize,
                    MetaFlag = metaFlag,
                };
            }
            return nodes;
        }

        static string ResolveTypeString(byte[] d, int stringsStart, int stringSize, uint rawOffset)
        {
            if ((rawOffset & 0x80000000u) != 0)
            {
                int key = (int)(rawOffset & 0x7FFFFFFFu);
                return CommonStrings.TryGetValue(key, out string s) ? s : "";
            }
            int pos = stringsStart + (int)rawOffset;
            int limit = stringsStart + stringSize;
            if (pos < stringsStart || pos >= limit) return "";
            int end = pos;
            while (end < limit && d[end] != 0) end++;
            var chars = new char[end - pos];
            for (int i = 0; i < chars.Length; i++) chars[i] = (char)d[pos + i];
            return new string(chars);
        }

        static void ParseUnityVersion(string ver, out int major, out int minor)
        {
            major = 0;
            minor = 0;
            if (string.IsNullOrEmpty(ver)) return;
            var parts = ver.Split('.');
            if (parts.Length >= 1) int.TryParse(parts[0], out major);
            if (parts.Length >= 2) int.TryParse(parts[1], out minor);
        }

        public int ClassIdOf(int typeId)
        {
            if (typeId < 0 || typeId >= TypeClassIds.Count) return -1;
            return TypeClassIds[typeId];
        }

        public TypeNode[] TypeTreeOf(int typeId)
        {
            if (typeId < 0 || typeId >= TypeTrees.Count) return null;
            return TypeTrees[typeId];
        }

        /// <summary>
        /// Sets <c>m_IsReadable</c>, <c>m_KeepVertices</c>, and <c>m_KeepIndices</c>
        /// to <c>1</c> in-place on every <c>Mesh</c> (class 43) object in the serialized
        /// file so runtime model exporters can read vertices, UVs, and skin weights
        /// on every bundle (including <c>_hq</c> meshes shipped with CPU read disabled).
        /// </summary>
        public int PatchMeshesReadable(byte[] d, int baseOffset = 0)
        {
            int patched = 0;
            for (int i = 0; i < Objects.Count; i++)
            {
                var obj = Objects[i];
                if (ClassIdOf(obj.TypeId) != 43) continue;
                var tree = TypeTreeOf(obj.TypeId);
                if (tree == null || tree.Length < 2) continue;

                int p = baseOffset + obj.Offset;
                int end = p + obj.Size;
                if (p < 0 || end > d.Length) continue;

                int idx = 1;
                byte lastCompression = 0;
                bool sawCompression = false;
                bool didPatch = false;
                while (idx < tree.Length && tree[idx].Level == 1)
                {
                    string name = tree[idx].Name;
                    if (name == "m_MeshCompression" && tree[idx].ByteSize == 1)
                    {
                        if (p + 1 > end) break;
                        lastCompression = d[p];
                        sawCompression = true;
                        p++;
                        if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                        idx++;
                    }
                    else if ((name == "m_IsReadable" || name == "m_KeepVertices" || name == "m_KeepIndices") &&
                             tree[idx].ByteSize == 1)
                    {
                        if (p + 1 > end) break;
                        // Sanity guard: compression must be 0..3 and bool byte must be 0 or 1.
                        if ((!sawCompression || lastCompression <= 3) && (d[p] == 0 || d[p] == 1))
                        {
                            if (d[p] == 0)
                            {
                                d[p] = 1;
                                didPatch = true;
                            }
                        }
                        else
                        {
                            break;
                        }
                        p++;
                        if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                        idx++;
                        if (name == "m_KeepIndices") break;
                    }
                    else
                    {
                        if (!SkipGenericNode(d, ref p, end, tree, ref idx))
                            break;
                    }
                }
                if (didPatch) patched++;
            }
            return patched;
        }

        /// <summary>
        /// Reads <c>Texture2D</c> fields using the embedded TypeTree when available,
        /// with a Unity-version-aware positional fallback for stripped bundles.
        /// </summary>
        public bool TryReadTexture(byte[] d, Object obj, out TextureInfo texture)
        {
            var tree = TypeTreeOf(obj.TypeId);
            if (tree != null && tree.Length > 1)
                return TryReadTextureByTree(d, obj, tree, out texture);
            return TryReadTexturePositional(d, obj, Version, UnityMajor, UnityMinor, out texture);
        }

        static bool TryReadTextureByTree(byte[] d, Object obj, TypeNode[] tree, out TextureInfo texture)
        {
            texture = new TextureInfo { InlineOffset = -1, MipCount = 1, StreamPath = "" };
            int p = obj.Offset;
            int end = obj.Offset + obj.Size;
            if (p < 0 || end > d.Length || tree.Length < 2) return false;

            int idx = 1; // children of root Texture2D (level 0)
            while (idx < tree.Length && tree[idx].Level == 1)
            {
                string fieldName = tree[idx].Name;
                string fieldType = tree[idx].Type;
                if (!WalkField(d, ref p, end, tree, ref idx, fieldName, fieldType, ref texture))
                    return false;
            }
            return texture.Width > 0 && texture.Height > 0;
        }

        static bool WalkField(byte[] d, ref int p, int end, TypeNode[] tree, ref int idx,
                              string fieldName, string fieldType, ref TextureInfo tex)
        {
            TypeNode node = tree[idx];
            bool alignAfter = SubtreeNeedsAlign(tree, idx);

            if (fieldType == "string")
            {
                if (p + 4 > end) return false;
                int len = ReadI32(d, ref p);
                if (len < 0 || len > end - p) return false;
                if (fieldName == "m_Name" || fieldName == "path")
                {
                    var chars = new char[len];
                    for (int i = 0; i < len; i++) chars[i] = (char)d[p + i];
                    string val = new string(chars);
                    if (fieldName == "m_Name") tex.Name = val;
                    else tex.StreamPath = val;
                }
                p = (p + len + 3) & ~3;
                SkipSubtree(tree, ref idx);
                return true;
            }

            if (fieldType == "TypelessData")
            {
                if (p + 4 > end) return false;
                int byteLen = ReadI32(d, ref p);
                if (byteLen < 0 || byteLen > end - p) return false;
                if (fieldName == "image data")
                {
                    tex.InlineSize = byteLen;
                    tex.InlineOffset = byteLen > 0 ? p : -1;
                }
                p += byteLen;
                if (alignAfter) p = (p + 3) & ~3;
                SkipSubtree(tree, ref idx);
                return true;
            }

            if (fieldName == "m_StreamData" || fieldType == "StreamingInfo")
            {
                int myLevel = node.Level;
                idx++;
                while (idx < tree.Length && tree[idx].Level > myLevel)
                {
                    string subName = tree[idx].Name;
                    string subType = tree[idx].Type;
                    if (subName == "offset")
                    {
                        if (subType == "UInt64" || subType == "unsigned long long" || node.ByteSize >= 8 || tree[idx].ByteSize == 8)
                        {
                            if (p + 8 > end) return false;
                            tex.StreamOffset = ReadI64(d, ref p);
                        }
                        else
                        {
                            if (p + 4 > end) return false;
                            tex.StreamOffset = ReadU32(d, ref p);
                        }
                        if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                        SkipSubtree(tree, ref idx);
                    }
                    else if (subName == "size")
                    {
                        if (p + 4 > end) return false;
                        tex.StreamSize = ReadU32(d, ref p);
                        if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                        SkipSubtree(tree, ref idx);
                    }
                    else if (subName == "path")
                    {
                        if (!WalkField(d, ref p, end, tree, ref idx, "path", subType, ref tex))
                            return false;
                    }
                    else
                    {
                        if (!SkipGenericNode(d, ref p, end, tree, ref idx))
                            return false;
                    }
                }
                if ((node.MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                return true;
            }

            if (fieldName == "m_TextureSettings" || fieldType == "GLTextureSettings")
            {
                int myLevel = node.Level;
                idx++;
                while (idx < tree.Length && tree[idx].Level > myLevel)
                {
                    string subName = tree[idx].Name;
                    if (tree[idx].ByteSize == 4 && (idx + 1 >= tree.Length || tree[idx + 1].Level <= tree[idx].Level))
                    {
                        if (p + 4 > end) return false;
                        int sv = ReadI32(d, ref p);
                        if (subName == "m_WrapU") tex.WrapU = sv;
                        else if (subName == "m_WrapV") tex.WrapV = sv;
                        else if (subName == "m_WrapMode") { tex.WrapU = sv; tex.WrapV = sv; }
                        if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                        idx++;
                    }
                    else if (!SkipGenericNode(d, ref p, end, tree, ref idx))
                    {
                        return false;
                    }
                }
                if ((node.MetaFlag & AlignMetaFlag) != 0) p = (p + 3) & ~3;
                return true;
            }

            if (node.ByteSize == 4 && idx + 1 >= tree.Length || (node.ByteSize == 4 && tree[idx + 1].Level <= node.Level))
            {
                if (p + 4 > end) return false;
                int v = ReadI32(d, ref p);
                switch (fieldName)
                {
                    case "m_Width": tex.Width = v; break;
                    case "m_Height": tex.Height = v; break;
                    case "m_CompleteImageSize": tex.ImageSize = (uint)v; break;
                    case "m_TextureFormat": tex.Format = v; break;
                    case "m_MipCount": tex.MipCount = v; break;
                }
                if (alignAfter) p = (p + 3) & ~3;
                idx++;
                return true;
            }

            return SkipGenericNode(d, ref p, end, tree, ref idx);
        }

        static bool SkipGenericNode(byte[] d, ref int p, int end, TypeNode[] tree, ref int idx)
        {
            TypeNode node = tree[idx];
            int myLevel = node.Level;
            bool align = (node.MetaFlag & AlignMetaFlag) != 0;

            if (node.Type == "string")
            {
                if (p + 4 > end) return false;
                int len = ReadI32(d, ref p);
                if (len < 0 || len > end - p) return false;
                p = (p + len + 3) & ~3;
                SkipSubtree(tree, ref idx);
                return true;
            }

            if (node.TypeFlags == 1 || node.Type == "Array")
            {
                // Array node: child[0] = int size, child[1] = element node
                if (p + 4 > end) return false;
                int count = ReadI32(d, ref p);
                if (count < 0 || count > end - p) return false;
                int elemIdx = idx + 2;
                if (elemIdx >= tree.Length || tree[elemIdx].Level <= node.Level) return false;
                TypeNode elem = tree[elemIdx];
                if (elem.ByteSize > 0 && (elemIdx + 1 >= tree.Length || tree[elemIdx + 1].Level <= elem.Level))
                {
                    long bytes = (long)count * elem.ByteSize;
                    if (bytes > end - p) return false;
                    p += (int)bytes;
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        int walk = elemIdx;
                        if (!SkipGenericNode(d, ref p, end, tree, ref walk)) return false;
                    }
                }
                if (SubtreeNeedsAlign(tree, idx)) p = (p + 3) & ~3;
                SkipSubtree(tree, ref idx);
                return true;
            }

            bool hasChildren = idx + 1 < tree.Length && tree[idx + 1].Level > myLevel;
            if (!hasChildren)
            {
                if (node.ByteSize < 0 || node.ByteSize > end - p) return false;
                p += node.ByteSize;
                if (align) p = (p + 3) & ~3;
                idx++;
                return true;
            }

            idx++;
            while (idx < tree.Length && tree[idx].Level > myLevel)
            {
                if (!SkipGenericNode(d, ref p, end, tree, ref idx)) return false;
            }
            if (align) p = (p + 3) & ~3;
            return true;
        }

        static bool SubtreeNeedsAlign(TypeNode[] tree, int idx)
        {
            int level = tree[idx].Level;
            if ((tree[idx].MetaFlag & AlignMetaFlag) != 0) return true;
            for (int i = idx + 1; i < tree.Length && tree[i].Level > level; i++)
                if ((tree[i].MetaFlag & AlignMetaFlag) != 0) return true;
            return false;
        }

        static void SkipSubtree(TypeNode[] tree, ref int idx)
        {
            int level = tree[idx].Level;
            idx++;
            while (idx < tree.Length && tree[idx].Level > level) idx++;
        }

        static bool TryReadTexturePositional(byte[] d, Object obj, uint version,
                                             int major, int minor, out TextureInfo texture)
        {
            texture = default;
            int end = obj.Offset + obj.Size;
            int p = obj.Offset;
            if (p < 0 || end > d.Length || end - p < 8) return false;

            int nameLength = ReadI32(d, ref p);
            if (nameLength < 0 || nameLength > end - p) return false;
            var chars = new char[nameLength];
            for (int i = 0; i < nameLength; i++)
            {
                char c = (char)d[p + i];
                if (c < 32 || c > 126) return false;
                chars[i] = c;
            }
            p = (p + nameLength + 3) & ~3;

            bool has2020 = version >= 20 || major >= 2020;
            bool has20182 = has2020 || major > 2018 || (major == 2018 && minor >= 2);
            bool has20222 = major > 2022 || (major == 2022 && minor >= 2);

            p += 4;                                         // m_ForcedFallbackFormat
            p += 1;                                         // m_DownscaleFallback
            if (has2020) p += 1;                            // m_IsAlphaChannelOptional
            p = (p + 3) & ~3;

            if (p + 16 > end) return false;
            int width = ReadI32(d, ref p);
            int height = ReadI32(d, ref p);
            uint imageSize = ReadU32(d, ref p);
            if (has2020) p += 4;                            // m_MipsStripped
            int format = ReadI32(d, ref p);
            int mipCount = ReadI32(d, ref p);

            if (has20222)
            {
                p += 3;                                     // m_IsReadable, m_IsPreProcessed, m_IgnoreMipmapLimit
                p = (p + 3) & ~3;
                int groupLen = ReadI32(d, ref p);           // m_MipmapLimitGroupName
                if (groupLen < 0 || p + groupLen > end) return false;
                p = (p + groupLen + 3) & ~3;
                p += 1;                                     // m_StreamingMipmaps
                p = (p + 3) & ~3;
            }
            else
            {
                p += 4;                                     // aligned bool block
            }

            if (has20182) p += 4;                           // m_StreamingMipmapsPriority
            p += 4;                                         // m_ImageCount
            p += 4;                                         // m_TextureDimension
            p += 24;                                        // m_TextureSettings
            p += 4;                                         // m_LightmapFormat
            p += 4;                                         // m_ColorSpace

            if (has2020)
            {
                int blobSize = ReadI32(d, ref p);
                if (blobSize < 0 || p + blobSize > end) return false;
                p = (p + blobSize + 3) & ~3;
            }

            int inlineSize = ReadI32(d, ref p);
            if (inlineSize < 0 || p + inlineSize > end) return false;
            int inlineOffset = p;
            p = (p + inlineSize + 3) & ~3;

            long streamOffset = 0;
            uint streamSize = 0;
            string streamPath = "";
            if (p + (version >= 20 ? 16 : 12) <= end)
            {
                streamOffset = version >= 20 ? ReadI64(d, ref p) : ReadU32(d, ref p);
                streamSize = ReadU32(d, ref p);
                int pathLength = ReadI32(d, ref p);
                if (pathLength < 0 || pathLength > 1024 || p + pathLength > end) return false;
                var pathChars = new char[pathLength];
                for (int i = 0; i < pathLength; i++) pathChars[i] = (char)d[p + i];
                streamPath = new string(pathChars);
            }

            texture = new TextureInfo
            {
                Name = new string(chars),
                Width = width,
                Height = height,
                Format = format,
                MipCount = mipCount > 0 ? mipCount : 1,
                ImageSize = imageSize,
                InlineOffset = inlineSize > 0 ? inlineOffset : -1,
                InlineSize = inlineSize,
                StreamPath = streamPath,
                StreamOffset = streamOffset,
                StreamSize = streamSize,
            };
            return true;
        }

        static uint ReadU32Be(byte[] d, ref int p)
        {
            if (p < 0 || p + 4 > d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            uint v = (uint)(d[p] << 24 | d[p + 1] << 16 | d[p + 2] << 8 | d[p + 3]);
            p += 4;
            return v;
        }

        static long ReadI64Be(byte[] d, ref int p)
        {
            long hi = ReadU32Be(d, ref p);
            long lo = ReadU32Be(d, ref p);
            return (hi << 32) | lo;
        }

        static int ReadI32(byte[] d, ref int p)
        {
            if (p < 0 || p + 4 > d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            int v = d[p] | d[p + 1] << 8 | d[p + 2] << 16 | d[p + 3] << 24;
            p += 4;
            return v;
        }

        static uint ReadU32(byte[] d, ref int p) => (uint)ReadI32(d, ref p);

        static long ReadI64(byte[] d, ref int p)
        {
            uint lo = ReadU32(d, ref p);
            uint hi = ReadU32(d, ref p);
            return ((long)hi << 32) | lo;
        }

        static void SkipCString(byte[] d, ref int p)
        {
            while (p < d.Length && d[p] != 0) p++;
            if (p >= d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            p++;
        }

        static string ReadCString(byte[] d, ref int p)
        {
            int start = p;
            SkipCString(d, ref p);
            int len = p - 1 - start;
            var chars = new char[len];
            for (int i = 0; i < len; i++) chars[i] = (char)d[start + i];
            return new string(chars);
        }
    }
}
