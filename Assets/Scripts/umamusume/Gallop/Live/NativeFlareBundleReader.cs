using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Gallop.Live
{
    // Read-only UnityFS/v22 metadata adapter, not an AssetBundle importer. It follows serialized
    // PPtrs even when Unity discarded a field with a formerly incompatible managed type. Only
    // metadata and requested small objects are decoded; texture/mesh payloads stay in the provider.
    internal sealed class NativeFlareBundleReader : IDisposable
    {
        internal readonly struct Pointer : IEquatable<Pointer>
        {
            public readonly File File;
            public readonly long Id;
            public Pointer(File file, long id) { File = file; Id = id; }
            public bool Equals(Pointer other) => ReferenceEquals(File, other.File) && Id == other.Id;
            public override bool Equals(object value) => value is Pointer p && Equals(p);
            public override int GetHashCode() => ((File?.GetHashCode() ?? 0) * 397) ^ Id.GetHashCode();
            public override string ToString() => File?.Bundle.Key + "/" + File?.Name + ":" + Id;
        }
        internal sealed class Node
        {
            public string Type, Name;
            public int Size, Flags;
            public readonly List<Node> Children = new List<Node>();
        }
        internal readonly struct ObjectInfo
        {
            public readonly long Offset;
            public readonly int Size, Type;
            public ObjectInfo(long offset, int size, int type) { Offset = offset; Size = size; Type = type; }
        }
        internal sealed class File
        {
            public readonly Bundle Bundle;
            public readonly string Name;
            private readonly long _offset, _length;
            private long _data;
            private bool _loaded;
            private readonly List<(int Class, Node Tree)> _types = new List<(int, Node)>();
            private readonly Dictionary<long, ObjectInfo> _objects = new Dictionary<long, ObjectInfo>();
            private readonly Dictionary<long, Dictionary<string, object>> _read = new Dictionary<long, Dictionary<string, object>>();
            private readonly List<string> _externals = new List<string>();
            private Dictionary<string, Pointer> _container;
            public File(Bundle bundle, string name, long offset, long length)
            { Bundle = bundle; Name = name; _offset = offset; _length = length; }
            private void Load()
            {
                if (_loaded) return;
                var header = Bundle.Read(_offset, 48);
                using (var h = new Cursor(header, true))
                {
                    h.UInt(); h.UInt(); uint version = h.UInt(); h.UInt();
                    byte endian = h.Byte(); h.Skip(3);
                    if (version != 22 || endian != 0) throw new NotSupportedException("Native flare bundle requires little-endian serialized v22: " + Name);
                    h.UInt(); long size = h.Long(); _data = h.Long(); h.Long();
                    if (size > _length || _data < 48 || _data > size || _data > MetadataLimit)
                        throw new InvalidDataException("Invalid native flare metadata length: " + Name);
                }
                using (var r = new Cursor(Bundle.Read(_offset, checked((int)_data))))
                {
                    r.Skip(48); r.CString(); r.Int(); bool trees = r.Byte() != 0;
                    int count = r.Count(65536);
                    for (int i = 0; i < count; i++)
                    {
                        int cls = r.Int(); r.Byte(); r.Short(); if (cls == 114) r.Skip(16); r.Skip(16);
                        Node tree = null;
                        if (trees)
                        {
                            tree = ReadTree(r);
                            r.Skip(checked(r.Count(65536) * 4)); // SerializedType.typeDependencies (v21+).
                        }
                        _types.Add((cls, tree));
                    }
                    count = r.Count(4000000);
                    for (int i = 0; i < count; i++)
                    {
                        r.Align(); long id = r.Long(), offset = r.Long(); uint size = r.UInt(); int type = r.Int();
                        if (type < 0 || type >= _types.Count || offset < 0 || size > int.MaxValue || offset > _length - _data - size)
                            throw new InvalidDataException("Invalid native flare object range.");
                        _objects.Add(id, new ObjectInfo(offset, (int)size, type));
                    }
                    count = r.Count(65536);
                    for (int i = 0; i < count; i++) { r.Int(); r.Align(); r.Long(); }
                    count = r.Count(65536);
                    for (int i = 0; i < count; i++) { r.CString(); r.Skip(20); _externals.Add(r.CString()); }
                }
                _loaded = true;
            }
            public int Class(long id) { Load(); return _types[Info(id).Type].Class; }
            private ObjectInfo Info(long id)
            {
                if (!_objects.TryGetValue(id, out var value)) throw new InvalidDataException("Native flare PPtr target absent: " + Name + ":" + id);
                return value;
            }
            public Dictionary<string, object> Object(long id)
            {
                Load(); if (_read.TryGetValue(id, out var cached)) return cached;
                var info = Info(id); var tree = _types[info.Type].Tree;
                if (tree == null) throw new NotSupportedException("Native flare target has no serialized type tree: " + Name + ":" + id);
                if (info.Size > ObjectLimit) throw new InvalidDataException("Native flare metadata object exceeds bounded reader capacity.");
                using (var r = new Cursor(Bundle.Read(_offset + _data + info.Offset, info.Size)))
                {
                    var value = ReadValue(r, tree) as Dictionary<string, object>;
                    if (value == null || r.Position != r.Length) throw new InvalidDataException("Native flare type tree did not consume its object: " + Name + ":" + id);
                    _read.Add(id, value); return value;
                }
            }
            public object Field(long id, string name)
            {
                Load();
                if (_read.TryGetValue(id, out var cached)) return Required(cached, name);
                var info = Info(id); var tree = _types[info.Type].Tree;
                if (tree == null || info.Size > ObjectLimit) throw new InvalidDataException("Native flare field is unavailable in bounded metadata.");
                using (var r = new Cursor(Bundle.Read(_offset + _data + info.Offset, info.Size)))
                    foreach (var child in tree.Children)
                    {
                        var value = ReadValue(r, child);
                        if (child.Name == name) return value;
                    }
                throw new InvalidDataException("Native flare field absent: " + name);
            }
            public Pointer Follow(object value)
            {
                var map = Map(value); int file = Convert.ToInt32(Required(map, "m_FileID")); long id = Convert.ToInt64(Required(map, "m_PathID"));
                if (id == 0) return default;
                if (file == 0) return new Pointer(this, id);
                Load(); if (file < 1 || file > _externals.Count) throw new InvalidDataException("Invalid native flare external PPtr.");
                return new Pointer(Bundle.Owner.External(Bundle, _externals[file - 1]), id);
            }
            public IReadOnlyDictionary<string, Pointer> Container
            {
                get
                {
                    Load(); if (_container != null) return _container;
                    _container = new Dictionary<string, Pointer>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in _objects)
                    {
                        if (_types[item.Value.Type].Class != 142) continue;
                        foreach (var row in List(Required(Object(item.Key), "m_Container")))
                        {
                            var pair = Map(row); string path = Text(Required(pair, "first"));
                            var pointer = Follow(Required(Map(Required(pair, "second")), "asset"));
                            if (_container.ContainsKey(path)) throw new InvalidDataException("Ambiguous native bundle container path: " + path);
                            _container.Add(path, pointer);
                        }
                    }
                    return _container;
                }
            }
        }
        internal sealed class Bundle
        {
            internal readonly struct Block
            {
                public readonly long Packed, Plain;
                public readonly int PackedSize, PlainSize, Flags;
                public Block(long packed, long plain, int packedSize, int plainSize, int flags)
                { Packed = packed; Plain = plain; PackedSize = packedSize; PlainSize = plainSize; Flags = flags; }
            }
            public readonly NativeFlareBundleReader Owner;
            public readonly UmaDatabaseEntry Entry;
            public readonly string Key;
            public readonly Dictionary<string, File> Files = new Dictionary<string, File>(StringComparer.Ordinal);
            private readonly List<Block> _blocks = new List<Block>();
            private byte[] _lastBlock;
            private int _lastBlockIndex = -1;
            public Bundle(NativeFlareBundleReader owner, string key, UmaDatabaseEntry entry)
            {
                Owner = owner; Key = key; Entry = entry;
                using (var stream = Owner._open(entry))
                using (var r = new BinaryReader(stream, Encoding.UTF8, true))
                {
                    if (CString(r) != "UnityFS") throw new NotSupportedException("Native flare source is not UnityFS: " + key);
                    uint version = BE32(r); CString(r); CString(r);
                    long size = BE64(r); int compressed = CheckedSize(BE32(r), MetadataLimit), plain = CheckedSize(BE32(r), MetadataLimit); uint flags = BE32(r);
                    if (size != stream.Length || version < 6 || version > 8) throw new InvalidDataException("Unsupported native UnityFS header: " + key);
                    if (version >= 7) stream.Position = (stream.Position + 15) & ~15L;
                    long start = stream.Position, info = (flags & 128) != 0 ? size - compressed : start;
                    if (info < start || info > size - compressed) throw new InvalidDataException("Invalid UnityFS block info.");
                    stream.Position = info;
                    byte[] decoded = Decode(ReadExact(r, compressed), plain, (int)(flags & 63));
                    using (var b = new Cursor(decoded, true))
                    {
                        b.Skip(16); int count = b.Count(1048576); long packedAt = (flags & 128) != 0 ? start : start + compressed, plainAt = 0;
                        if ((flags & 512) != 0) packedAt = (packedAt + 15) & ~15L;
                        for (int i = 0; i < count; i++)
                        {
                            int output = CheckedSize(b.UInt(), BlockLimit), input = CheckedSize(b.UInt(), BlockLimit), mode = b.UShort();
                            if (packedAt > size - input) throw new InvalidDataException("Truncated UnityFS block.");
                            _blocks.Add(new Block(packedAt, plainAt, input, output, mode)); packedAt += input; plainAt += output;
                        }
                        count = b.Count(65536);
                        for (int i = 0; i < count; i++)
                        {
                            long offset = b.Long(), length = b.Long(); int nodeFlags = b.Int(); string name = b.CString();
                            if (offset < 0 || length < 0 || offset > plainAt - length) throw new InvalidDataException("Invalid UnityFS directory entry.");
                            if ((nodeFlags & 4) != 0) Files.Add(name, new File(this, name, offset, length));
                        }
                    }
                }
            }
            public byte[] Read(long offset, int count)
            {
                if (offset < 0 || count < 0) throw new ArgumentOutOfRangeException();
                var result = new byte[count]; int written = 0;
                using (var stream = Owner._open(Entry))
                using (var reader = new BinaryReader(stream, Encoding.UTF8, true))
                {
                    for (int i = 0; i < _blocks.Count && written < count; i++)
                    {
                        var block = _blocks[i]; if (offset >= block.Plain + block.PlainSize || offset + count <= block.Plain) continue;
                        if (_lastBlockIndex != i)
                        {
                            stream.Position = block.Packed; _lastBlock = Decode(ReadExact(reader, block.PackedSize), block.PlainSize, block.Flags & 63); _lastBlockIndex = i;
                        }
                        int from = (int)Math.Max(0, offset - block.Plain), take = Math.Min(count - written, block.PlainSize - from);
                        Buffer.BlockCopy(_lastBlock, from, result, written, take); written += take;
                    }
                }
                if (written != count) throw new EndOfStreamException("Native flare bundle range is truncated.");
                return result;
            }
            public void Clear() { _lastBlock = null; Files.Clear(); }
        }

        // Bounds protect metadata parsing; they are format/safety limits, not authored content.
        private const int MetadataLimit = 64 * 1024 * 1024, ObjectLimit = 16 * 1024 * 1024, BlockLimit = 64 * 1024 * 1024;
        private readonly IReadOnlyDictionary<string, UmaDatabaseEntry> _catalog;
        private readonly Func<UmaDatabaseEntry, Stream> _open;
        private readonly Dictionary<string, Bundle> _bundles = new Dictionary<string, Bundle>(StringComparer.Ordinal);
        private bool _disposed;
        public NativeFlareBundleReader(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, Func<UmaDatabaseEntry, Stream> open = null)
        { _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog)); _open = open ?? OpenInstalled; }
        private static Stream OpenInstalled(UmaDatabaseEntry entry)
        {
            // Path is local only; NEVER FilePath, which may download or change the user's files.
            if (!System.IO.File.Exists(entry.Path)) throw new FileNotFoundException("Installed flare bundle missing: " + entry.Name, entry.Path);
            return entry.IsEncrypted ? (Stream)new UmaAssetBundleStream(entry.Path, entry.FKey)
                : new FileStream(entry.Path, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        private Bundle Open(string key)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(NativeFlareBundleReader));
            if (_bundles.TryGetValue(key, out var result)) return result;
            if (!_catalog.TryGetValue(key, out var entry)) throw new FileNotFoundException("Flare resource is not in AbList: " + key);
            result = new Bundle(this, key, entry); _bundles.Add(key, result); return result;
        }
        public Pointer Asset(LiveResourceLocation location)
        {
            if (location == null) throw new ArgumentNullException(nameof(location));
            var bundle = Open(location.CatalogKey); Pointer found = default; bool has = false;
            if (location.HasSerializedIdentity)
            {
                if (!bundle.Files.TryGetValue(location.SerializedFileName, out var file))
                    throw new InvalidDataException("Exact native serialized file not found: " + location);
                file.Class(location.SerializedPathId); // Validate object existence, including in a different reader.
                return new Pointer(file, location.SerializedPathId);
            }
            foreach (var file in bundle.Files.Values)
                foreach (var pair in file.Container)
                {
                    bool matches = location.AssetPath != null ? string.Equals(pair.Key, location.AssetPath, StringComparison.OrdinalIgnoreCase)
                        : string.Equals(CatalogPath(pair.Key), location.CatalogKey, StringComparison.OrdinalIgnoreCase);
                    if (!matches) continue;
                    if (has) throw new InvalidDataException("Ambiguous exact native flare container: " + location.CatalogKey);
                    found = pair.Value; has = true;
                }
            if (!has || found.Id == 0) throw new InvalidDataException("Exact native flare container not found: " + location.CatalogKey + "/" + location.AssetPath);
            return found;
        }
        public LiveResourceLocation Location(Pointer pointer, LiveResourceLocation traversalSource = null)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(NativeFlareBundleReader));
            if (pointer.File == null || pointer.Id == 0) throw new InvalidDataException("Null native flare asset PPtr.");
            pointer.File.Class(pointer.Id);
            string selected = null;
            foreach (var pair in pointer.File.Container)
            {
                if (!pair.Value.Equals(pointer)) continue;
                if (selected != null) throw new InvalidDataException("Ambiguous native flare asset container alias: " + pointer);
                selected = pair.Key;
            }
            // Installed stage-controller witness (2026-11-16): its single root container owns
            // _stageObjects PPtrs without aliases. Keep CAB/pathID; never manufacture a path.
            return selected != null ? new LiveResourceLocation(pointer.File.Bundle.Key, selected)
                : new LiveResourceLocation(pointer.File.Bundle.Key, pointer.File.Name, pointer.Id, traversalSource);
        }
        internal IReadOnlyList<LiveResourceLocation> Containers(string catalogKey)
        {
            var result = new List<LiveResourceLocation>();
            foreach (var file in Open(catalogKey).Files.Values)
                foreach (var pair in file.Container) result.Add(new LiveResourceLocation(catalogKey, pair.Key));
            return result;
        }
        private File External(Bundle source, string external)
        {
            string exactName = external;
            // CAB directory identity comes from the serialized external entry, not an asset basename.
            if (external.StartsWith("archive:/", StringComparison.Ordinal)) exactName = external.Substring(external.LastIndexOf('/') + 1);
            var queue = new Queue<Bundle>(); var visited = new HashSet<string>(StringComparer.Ordinal); queue.Enqueue(source); File found = null;
            while (queue.Count != 0)
            {
                var bundle = queue.Dequeue(); if (!visited.Add(bundle.Key)) continue;
                if (bundle.Files.TryGetValue(exactName, out var file))
                {
                    if (found != null && !ReferenceEquals(found, file)) throw new InvalidDataException("Ambiguous native flare CAB dependency: " + external);
                    found = file;
                }
                foreach (string dependency in (bundle.Entry.Prerequisites ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                    if (!visited.Contains(dependency)) queue.Enqueue(Open(dependency));
            }
            return found ?? throw new InvalidDataException("Native flare CAB dependency missing from catalog closure: " + external);
        }
        private static string CatalogPath(string path)
        {
            const string root = "assets/_gallopresources/";
            path = path.Replace('\\', '/');
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return null;
            path = path.Substring(root.Length);
            // Installed controller containers retain the build's bundle/resources root
            // (live10112 controller000 container witness); AbList omits this prefix.
            const string bundledResources = "bundle/resources/";
            const string resources = "resources/";
            if (path.StartsWith(bundledResources, StringComparison.OrdinalIgnoreCase)) path = path.Substring(bundledResources.Length);
            else if (path.StartsWith(resources, StringComparison.OrdinalIgnoreCase)) path = path.Substring(resources.Length);
            int dot = path.LastIndexOf('.'); return dot > path.LastIndexOf('/') ? path.Substring(0, dot) : path;
        }
        public static Dictionary<string, object> Map(object value) => value as Dictionary<string, object> ?? throw new InvalidDataException("Native flare field is not a structure.");
        public static List<object> List(object value) => value as List<object> ?? throw new InvalidDataException("Native flare field is not an array.");
        public static object Required(Dictionary<string, object> value, string field) => value.TryGetValue(field, out var result) ? result : throw new InvalidDataException("Native flare field absent: " + field);
        public static string Text(object value) => value as string ?? throw new InvalidDataException("Native flare field is not a string.");
        public static bool IsScript(Pointer pointer, string nameSpace, string className)
        {
            if (pointer.File == null || pointer.Id == 0 || pointer.File.Class(pointer.Id) != 114) return false;
            var script = pointer.File.Follow(pointer.File.Field(pointer.Id, "m_Script"));
            if (script.File == null || script.File.Class(script.Id) != 115) throw new InvalidDataException("Native flare MonoScript PPtr has wrong class.");
            var type = script.File.Object(script.Id);
            return Text(Required(type, "m_ClassName")) == className && Text(Required(type, "m_Namespace")) == nameSpace
                && Text(Required(type, "m_AssemblyName")).Replace(".dll", string.Empty) == "umamusume";
        }
        public void Dispose()
        {
            if (_disposed) return; _disposed = true;
            foreach (var bundle in _bundles.Values) bundle.Clear(); _bundles.Clear();
        }

        private static Node ReadTree(Cursor r)
        {
            int count = r.Count(1048576), strings = r.Count(MetadataLimit);
            var nodes = new (byte Depth, uint Type, uint Name, int Size, int Flags)[count];
            for (int i = 0; i < count; i++)
            { r.UShort(); byte depth = r.Byte(); r.Byte(); uint type = r.UInt(), name = r.UInt(); int size = r.Int(); r.Int(); int flags = r.Int(); r.Long(); nodes[i] = (depth, type, name, size, flags); }
            byte[] buffer = r.Bytes(strings); var stack = new List<Node>(); Node root = null;
            foreach (var raw in nodes)
            {
                var node = new Node { Type = TreeString(buffer, raw.Type), Name = TreeString(buffer, raw.Name), Size = raw.Size, Flags = raw.Flags };
                if (raw.Depth > stack.Count) throw new InvalidDataException("Invalid native flare type tree depth.");
                while (stack.Count > raw.Depth) stack.RemoveAt(stack.Count - 1);
                if (raw.Depth == 0) { if (root != null) throw new InvalidDataException("Multiple native type tree roots."); root = node; }
                else stack[stack.Count - 1].Children.Add(node);
                stack.Add(node);
            }
            return root ?? throw new InvalidDataException("Empty native type tree.");
        }
        private static object ReadValue(Cursor r, Node node)
        {
            object value;
            if (node.Type == "string") value = r.String();
            else if (node.Type == "Array")
            {
                if (node.Children.Count != 2) throw new InvalidDataException("Invalid native array type tree.");
                int count = r.Count(1048576); var list = new List<object>(count);
                for (int i = 0; i < count; i++) list.Add(ReadValue(r, node.Children[1]));
                value = list;
            }
            else if (node.Children.Count == 1 && node.Children[0].Type == "Array") value = ReadValue(r, node.Children[0]);
            else if (node.Children.Count != 0)
            {
                var fields = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (var child in node.Children) fields.Add(child.Name, ReadValue(r, child));
                value = fields;
            }
            else switch (node.Type)
            {
                case "bool": value = r.Byte() != 0; break;
                case "char": case "UInt8": value = r.Byte(); break;
                case "SInt8": value = unchecked((sbyte)r.Byte()); break;
                case "short": case "SInt16": value = r.Short(); break;
                case "UInt16": case "unsigned short": value = r.UShort(); break;
                case "int": case "SInt32": value = r.Int(); break;
                case "UInt32": case "unsigned int": value = r.UInt(); break;
                case "SInt64": case "long long": value = r.Long(); break;
                case "UInt64": case "unsigned long long": case "FileSize": value = unchecked((ulong)r.Long()); break;
                case "float": value = r.Float(); break;
                case "double": value = r.Double(); break;
                default:
                    if (node.Size < 0) throw new NotSupportedException("Unsupported variable native flare field type: " + node.Type);
                    value = r.Bytes(node.Size); break;
            }
            if ((node.Flags & 0x4000) != 0) r.Align();
            return value;
        }
        private static string TreeString(byte[] buffer, uint offset)
        {
            if ((offset & 0x80000000) != 0)
            {
                if (CommonStrings.TryGetValue(offset & 0x7fffffff, out var common)) return common;
                throw new InvalidDataException("Unknown Unity type-tree common string offset: " + offset);
            }
            if (offset >= buffer.Length) throw new InvalidDataException("Invalid type-tree string offset.");
            int end = Array.IndexOf(buffer, (byte)0, (int)offset);
            if (end < 0) throw new InvalidDataException("Unterminated type-tree string.");
            return Encoding.UTF8.GetString(buffer, (int)offset, end - (int)offset);
        }
        // Native UnityPlayer.dll table receipt 2026-11-16: file offset26741600, 109 entries;
        // its final entry is offset1161 Hash128. Do not extend this format table from newer Unity versions.
        private static readonly Dictionary<uint, string> CommonStrings = new Dictionary<uint, string>
        {
            {0,"AABB"},{5,"AnimationClip"},{19,"AnimationCurve"},{34,"AnimationState"},{49,"Array"},{55,"Base"},{60,"BitField"},{69,"bitset"},{76,"bool"},{81,"char"},{86,"ColorRGBA"},{96,"Component"},{106,"data"},{111,"deque"},{117,"double"},{124,"dynamic_array"},{138,"FastPropertyName"},{155,"first"},{161,"float"},{167,"Font"},{172,"GameObject"},{183,"Generic Mono"},{196,"GradientNEW"},{208,"GUID"},{213,"GUIStyle"},{222,"int"},{226,"list"},{231,"long long"},{241,"map"},{245,"Matrix4x4f"},{256,"MdFour"},{263,"MonoBehaviour"},{277,"MonoScript"},{288,"m_ByteSize"},{299,"m_Curve"},{307,"m_EditorClassIdentifier"},{331,"m_EditorHideFlags"},{349,"m_Enabled"},{359,"m_ExtensionPtr"},{374,"m_GameObject"},{387,"m_Index"},{395,"m_IsArray"},{405,"m_IsStatic"},{416,"m_MetaFlag"},{427,"m_Name"},{434,"m_ObjectHideFlags"},{452,"m_PrefabInternal"},{469,"m_PrefabParentObject"},{490,"m_Script"},{499,"m_StaticEditorFlags"},{519,"m_Type"},{526,"m_Version"},{536,"Object"},{543,"pair"},{548,"PPtr<Component>"},{564,"PPtr<GameObject>"},{581,"PPtr<Material>"},{596,"PPtr<MonoBehaviour>"},{616,"PPtr<MonoScript>"},{633,"PPtr<Object>"},{646,"PPtr<Prefab>"},{659,"PPtr<Sprite>"},{672,"PPtr<TextAsset>"},{688,"PPtr<Texture>"},{702,"PPtr<Texture2D>"},{718,"PPtr<Transform>"},{734,"Prefab"},{741,"Quaternionf"},{753,"Rectf"},{759,"RectInt"},{767,"RectOffset"},{778,"second"},{785,"set"},{789,"short"},{795,"size"},{800,"SInt16"},{807,"SInt32"},{814,"SInt64"},{821,"SInt8"},{827,"staticvector"},{840,"string"},{847,"TextAsset"},{857,"TextMesh"},{866,"Texture"},{874,"Texture2D"},{884,"Transform"},{894,"TypelessData"},{907,"UInt16"},{914,"UInt32"},{921,"UInt64"},{928,"UInt8"},{934,"unsigned int"},{947,"unsigned long long"},{966,"unsigned short"},{981,"vector"},{988,"Vector2f"},{997,"Vector3f"},{1006,"Vector4f"},{1015,"m_ScriptingClassIdentifier"},{1042,"Gradient"},{1051,"Type*"},{1057,"int2_storage"},{1070,"int3_storage"},{1083,"BoundsInt"},{1093,"m_CorrespondingSourceObject"},{1121,"m_PrefabInstance"},{1138,"m_PrefabAsset"},{1152,"FileSize"},{1161,"Hash128"}
        };
        private sealed class Cursor : IDisposable
        {
            private readonly BinaryReader _reader;
            private readonly bool _big;
            public long Position => _reader.BaseStream.Position;
            public long Length => _reader.BaseStream.Length;
            public Cursor(byte[] data, bool big = false) { _reader = new BinaryReader(new MemoryStream(data, false), Encoding.UTF8); _big = big; }
            public byte Byte() => _reader.ReadByte();
            public ushort UShort() { ushort v = _reader.ReadUInt16(); return _big ? (ushort)((v >> 8) | (v << 8)) : v; }
            public short Short() => unchecked((short)UShort());
            public uint UInt() => _big ? BE32(_reader) : _reader.ReadUInt32();
            public int Int() => unchecked((int)UInt());
            public long Long() => _big ? BE64(_reader) : _reader.ReadInt64();
            public float Float() => _reader.ReadSingle();
            public double Double() => _reader.ReadDouble();
            public string CString() => NativeFlareBundleReader.CString(_reader);
            public int Count(int limit) { int n = Int(); return n >= 0 && n <= limit ? n : throw new InvalidDataException("Native flare array length is invalid."); }
            public string String() { string value = Encoding.UTF8.GetString(Bytes(Count(ObjectLimit))); Align(); return value; }
            public byte[] Bytes(int count) => ReadExact(_reader, count);
            public void Skip(long count) { if (count < 0 || Position > Length - count) throw new EndOfStreamException(); _reader.BaseStream.Position += count; }
            public void Align() { long target = (Position + 3) & ~3L; Skip(target - Position); }
            public void Dispose() => _reader.Dispose();
        }
        private static uint BE32(BinaryReader r) { uint v = r.ReadUInt32(); return (v >> 24) | ((v >> 8) & 0xff00) | ((v << 8) & 0xff0000) | (v << 24); }
        private static long BE64(BinaryReader r) => unchecked((long)(((ulong)BE32(r) << 32) | BE32(r)));
        private static int CheckedSize(uint n, int maximum) => n <= maximum ? (int)n : throw new InvalidDataException("Native flare block exceeds bounded reader capacity.");
        private static byte[] ReadExact(BinaryReader r, int size)
        { if (size < 0) throw new InvalidDataException("Negative native data size."); byte[] data = r.ReadBytes(size); if (data.Length != size) throw new EndOfStreamException(); return data; }
        private static string CString(BinaryReader r)
        {
            var bytes = new List<byte>(); byte b;
            while ((b = r.ReadByte()) != 0) { if (bytes.Count >= 65536) throw new InvalidDataException("Unterminated native string."); bytes.Add(b); }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }
        private static byte[] Decode(byte[] input, int size, int mode)
        {
            if (mode == 0) { if (input.Length != size) throw new InvalidDataException("Uncompressed UnityFS size mismatch."); return input; }
            if (mode != 2 && mode != 3) throw new NotSupportedException("Native flare metadata compression is not LZ4/LZ4HC: " + mode);
            var output = new byte[size];
            int decoded = K4os.Compression.LZ4.LZ4Codec.Decode(input, 0, input.Length, output, 0, output.Length);
            if (decoded != size) throw new InvalidDataException("Native flare LZ4 decoded length mismatch.");
            return output;
        }
    }
}
