using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

namespace AnimateToUnity
{
    // Only the shipped global font table is read, never a guessed per-banner font offset.
    // Native AnGlobalData in resources.assets, MonoScript AnimateToUnity.AnGlobalData in globalgamemanagers.assets.
    public sealed class AnNativeFontSettings
    {
        public sealed class Size
        {
            public int FontSize, SizeOffset;
            public float Left, Center, Right, Upper, Middle, Lower, LineSpace, IconSize;
            public Vector2 Icon;
        }
        public sealed class Face
        {
            public string Name, Path, Locale;
            internal byte[] FontHash;
            public bool Common;
            public int SmallQuality, SmallSize, ThinQuality;
            public float ThinOffset;
            public readonly List<Size> Sizes = new List<Size>();
            public Size ForSize(int size)
            {
                // AnFontLocalizeParameter._GetFontSizeParameter 0x1FAB7B0: floor selection, not interpolation.
                if (Sizes.Count == 0) return null;
                for (int i = 0; i + 1 < Sizes.Count; i++)
                    if (size >= Sizes[i].FontSize && size < Sizes[i + 1].FontSize) return Sizes[i];
                return Sizes[Sizes.Count - 1];
            }
        }
        readonly List<Face> faces = new List<Face>();
        string locale;
        int smallQuality, smallSize, thinQuality;
        float thinOffset;

        public Face Find(string name)
        {
            Face fallback = null;
            foreach (var face in faces)
                if (face.Name == name)
                {
                    if (face.Locale == locale) return face;
                    if (string.IsNullOrEmpty(face.Locale)) fallback = face;
                }
            return fallback;
        }
        public bool MatchesNativeFont(Face face, string filePath)
        {
            if (face?.FontHash == null || !File.Exists(filePath)) return false;
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] actual = sha.ComputeHash(stream);
                if (actual.Length != face.FontHash.Length) return false;
                for (int i = 0; i < actual.Length; i++) if (actual[i] != face.FontHash[i]) return false;
                return true;
            }
        }
        public int OutlineQuality(Face face, AnTextParameter text)
        {
            // AnTextParameter._CreateHierarchy 0x1ECE700 converts authored quality to 6/8/12,
            // then overrides for large fonts / thick outlines using AnGlobalData thresholds.
            int quality = text._outlineQuality >= 10 ? 12 : text._outlineQuality >= 5 ? 8 : 6;
            int minSize = face.SmallSize > 0 ? face.SmallSize : smallSize;
            int minQuality = face.SmallQuality > 0 ? face.SmallQuality : smallQuality;
            float minOffset = face.ThinOffset > 0 ? face.ThinOffset : thinOffset;
            int offsetQuality = face.ThinQuality > 0 ? face.ThinQuality : thinQuality;
            if (text._fontSize >= minSize && minQuality > 0) quality = minQuality;
            else if (text._outlineOffset >= minOffset && offsetQuality > 0) quality = offsetQuality;
            return quality;
        }

        public static AnNativeFontSettings ReadInstalled(string persistentPath)
        {
            string data = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if (data == null) throw new FileNotFoundException("Installed game data directory is unavailable.");
            string scriptsPath = Path.Combine(data, "globalgamemanagers.assets");
            string resourcesPath = Path.Combine(data, "resources.assets");
            long scriptId;
            using (var scripts = new SerializedFile(scriptsPath))
                scriptId = scripts.FindScript("AnGlobalData", "AnimateToUnity");
            using (var resources = new SerializedFile(resourcesPath, scriptId, Path.GetFileName(scriptsPath)))
            using (var stream = new MemoryStream(resources.ReadScriptableObject(scriptId, Path.GetFileName(scriptsPath))))
            using (var reader = new BinaryReader(stream, Encoding.UTF8))
            {
                stream.Position = 28; // GameObject PPtr + aligned enabled + MonoScript PPtr.
                if (ReadString(reader) != "as_flGlobalData") throw new InvalidDataException("Wrong native global-data object.");
                ReadString(reader); // _unityVersion
                var result = new AnNativeFontSettings { locale = ReadString(reader) };
                int fontCount = Count(reader, 256);
                for (int i = 0; i < fontCount; i++)
                {
                    string name = ReadString(reader); int locales = Count(reader, 256);
                    for (int j = 0; j < locales; j++)
                    {
                        var face = new Face { Name = name, Locale = ReadString(reader), Path = ReadString(reader),
                            Common = reader.ReadInt32() != 0, SmallQuality = reader.ReadInt32(), SmallSize = reader.ReadInt32(),
                            ThinQuality = reader.ReadInt32(), ThinOffset = reader.ReadSingle() };
                        int sizes = Count(reader, 4096);
                        for (int k = 0; k < sizes; k++)
                            face.Sizes.Add(new Size { FontSize = reader.ReadInt32(), Left = reader.ReadSingle(),
                                Center = reader.ReadSingle(), Right = reader.ReadSingle(), Upper = reader.ReadSingle(),
                                Middle = reader.ReadSingle(), Lower = reader.ReadSingle(), LineSpace = reader.ReadSingle(),
                                SizeOffset = reader.ReadInt32(), Icon = new Vector2(reader.ReadSingle(), reader.ReadSingle()),
                                IconSize = reader.ReadSingle() });
                        face.Sizes.Sort((a, b) => a.FontSize.CompareTo(b.FontSize));
                        result.faces.Add(face);
                    }
                }
                // Current nameplate subset has no font icons. Reject a changed layout instead of misreading thresholds.
                if (Count(reader, 4096) != 0) throw new NotSupportedException("Native global font-icon table requires decoding.");
                int screens = Count(reader, 4096);
                for (int i = 0; i < screens; i++)
                {
                    reader.ReadInt32(); int devices = Count(reader, 4096);
                    for (int j = 0; j < devices; j++) ReadString(reader);
                    stream.Position += 40; // screen size, four margins, wide/narrow sizes (AnScreenSizeParameter).
                }
                reader.ReadSingle(); reader.ReadInt32(); // base screen width, text sort-order round value.
                result.smallQuality = reader.ReadInt32(); result.smallSize = reader.ReadInt32();
                result.thinQuality = reader.ReadInt32(); result.thinOffset = reader.ReadInt32();
                foreach (var face in result.faces)
                    face.FontHash = resources.HashFontFile(System.IO.Path.GetFileName(face.Path));
                return result;
            }
        }

        static int Count(BinaryReader reader, int maximum)
        {
            int value = reader.ReadInt32();
            if (value < 0 || value > maximum) throw new InvalidDataException("Unsupported native table length.");
            return value;
        }
        static string ReadString(BinaryReader reader)
        {
            int length = Count(reader, 65536);
            byte[] bytes = reader.ReadBytes(length);
            if (bytes.Length != length) throw new EndOfStreamException();
            Align(reader);
            return Encoding.UTF8.GetString(bytes);
        }
        static string CString(BinaryReader reader)
        {
            var bytes = new List<byte>(); byte b;
            while ((b = reader.ReadByte()) != 0)
            { if (bytes.Count == 4096) throw new InvalidDataException("Unterminated native string."); bytes.Add(b); }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }
        static void Align(BinaryReader reader) => reader.BaseStream.Position = (reader.BaseStream.Position + 3) & ~3L;

        // Intentionally bounded to the installed Unity little-endian v22, stripped-type-tree format.
        // Reads headers/tables and requested objects; does not import any game scripts or assets into Unity.
        internal sealed class SerializedFile : IDisposable
        {
            struct TypeInfo { public int Class; public short Script; }
            struct ObjectInfo { public long Id, Start; public uint Length; public int Type; }
            readonly BinaryReader reader;
            readonly long objectTable, dataOffset;
            readonly int objectCount;
            readonly bool orderedObjects = true;
            readonly TypeInfo[] types;
            readonly List<ObjectInfo> candidates = new List<ObjectInfo>();
            readonly List<(int file, long id)> scripts = new List<(int, long)>();
            readonly List<string> externals = new List<string>();

            public SerializedFile(string path, long wantedScript = 0, string wantedScriptFile = null, int wantedClass = 0)
            {
                reader = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), Encoding.UTF8);
                try
                {
                    ReadBE32(); ReadBE32(); uint version = ReadBE32(); ReadBE32();
                    byte endian = reader.ReadByte(); reader.BaseStream.Position += 3;
                    if (version != 22 || endian != 0) throw new NotSupportedException("Native font metadata requires little-endian serialized-file v22.");
                    ReadBE32(); long fileSize = ReadBE64(); dataOffset = ReadBE64(); ReadBE64();
                    if (fileSize > reader.BaseStream.Length || dataOffset > fileSize) throw new InvalidDataException("Truncated native resources.");
                    CString(reader); reader.ReadInt32();
                    if (reader.ReadBoolean()) throw new NotSupportedException("Native global font reader does not support embedded type trees.");
                    int count = Count(reader, 65536); types = new TypeInfo[count];
                    for (int i = 0; i < count; i++)
                    {
                        int classId = reader.ReadInt32(); reader.ReadBoolean(); short script = reader.ReadInt16();
                        if (classId == 114) reader.BaseStream.Position += 16;
                        reader.BaseStream.Position += 16;
                        types[i] = new TypeInfo { Class = classId, Script = script };
                    }
                    int objects = Count(reader, 4000000); objectCount = objects;
                    Align(reader);
                    objectTable = reader.BaseStream.Position;
                    // v22 has fixed 24-byte object records. Resolve the script table FIRST so the
                    // 1.9M-object resources.assets does not allocate 565K irrelevant component records.
                    long tableEnd = checked(objectTable + objects * 24L);
                    if (tableEnd > dataOffset) throw new InvalidDataException("Invalid native object table length.");
                    reader.BaseStream.Position = tableEnd;
                    int scriptCount = Count(reader, 65536);
                    for (int i = 0; i < scriptCount; i++)
                    { int file = reader.ReadInt32(); Align(reader); scripts.Add((file, reader.ReadInt64())); }
                    int externalCount = Count(reader, 65536);
                    for (int i = 0; i < externalCount; i++)
                    { CString(reader); reader.BaseStream.Position += 20; externals.Add(CString(reader)); }
                    var wantedTypes = new HashSet<int>();
                    for (int i = 0; i < types.Length; i++)
                    {
                        if (wantedClass != 0)
                        { if (types[i].Class == wantedClass) wantedTypes.Add(i); continue; }
                        if (types[i].Class == 128) wantedTypes.Add(i);
                        if (wantedScriptFile == null)
                        { if (types[i].Class == 115) wantedTypes.Add(i); continue; }
                        var type = types[i];
                        if (type.Class != 114 || type.Script < 0 || type.Script >= scripts.Count) continue;
                        var script = scripts[type.Script];
                        if (script.id == wantedScript && script.file > 0 && script.file <= externals.Count
                            && string.Equals(Path.GetFileName(externals[script.file - 1]), wantedScriptFile, StringComparison.OrdinalIgnoreCase))
                            wantedTypes.Add(i);
                    }
                    reader.BaseStream.Position = objectTable;
                    long previousId = 0;
                    for (int i = 0; i < objects; i++)
                    {
                        long id = reader.ReadInt64(), offset = reader.ReadInt64();
                        if (i > 0 && id <= previousId) orderedObjects = false;
                        previousId = id;
                        uint length = reader.ReadUInt32(); int type = reader.ReadInt32();
                        if (type < 0 || type >= types.Length || offset < 0 || dataOffset + offset > fileSize - length)
                            throw new InvalidDataException("Invalid native object table.");
                        if (wantedTypes.Contains(type))
                            candidates.Add(new ObjectInfo { Id = id, Start = dataOffset + offset, Length = length, Type = type });
                    }
                }
                catch { reader.Dispose(); throw; }
            }
            uint ReadBE32()
            {
                uint value = reader.ReadUInt32();
                return (value >> 24) | ((value >> 8) & 0xff00) | ((value << 8) & 0xff0000) | (value << 24);
            }
            long ReadBE64() => unchecked((long)(((ulong)ReadBE32() << 32) | ReadBE32()));

            public byte[] HashFontFile(string fontName)
            {
                foreach (var candidate in candidates)
                {
                    if (types[candidate.Type].Class != 128) continue;
                    reader.BaseStream.Position = candidate.Start;
                    if (!string.Equals(ReadString(reader), fontName, StringComparison.OrdinalIgnoreCase)) continue;
                    // Unity Font v5 layout (verified with UnityPy Font type tree in installed resources.assets):
                    // line spacing, material PPtr, font size, texture PPtr, ASCII offset/tracking/spacing/padding/case.
                    reader.BaseStream.Position += 52;
                    int rects = Count(reader, 1000000); reader.BaseStream.Position += rects * 44L;
                    int kernings = Count(reader, 1000000); reader.BaseStream.Position += kernings * 8L;
                    reader.BaseStream.Position += 4; // pixel scale
                    int bytes = Count(reader, 64 * 1024 * 1024);
                    if (reader.BaseStream.Position + bytes > candidate.Start + candidate.Length) throw new InvalidDataException("Truncated native font bytes.");
                    using (var sha = SHA256.Create()) return sha.ComputeHash(reader.ReadBytes(bytes));
                }
                return null;
            }

            // Generic object reads for installed UI-camera settings. IDs are discovered from
            // the file's object/type tables; no fixed path IDs or per-version absolute offsets.
            internal Dictionary<long, byte[]> ReadClassObjects(int classId)
            {
                var result = new Dictionary<long, byte[]>();
                reader.BaseStream.Position = objectTable;
                for (int i = 0; i < objectCount; i++)
                {
                    long id = reader.ReadInt64(), start = dataOffset + reader.ReadInt64();
                    uint length = reader.ReadUInt32(); int type = reader.ReadInt32();
                    if (types[type].Class != classId) continue;
                    long next = reader.BaseStream.Position;
                    result.Add(id, ReadBytes(start, length));
                    reader.BaseStream.Position = next;
                }
                return result;
            }
            internal Dictionary<long, byte[]> ReadObjects(ISet<long> ids)
            {
                var result = new Dictionary<long, byte[]>();
                reader.BaseStream.Position = objectTable;
                for (int i = 0; i < objectCount; i++)
                {
                    long id = reader.ReadInt64(), start = dataOffset + reader.ReadInt64();
                    uint length = reader.ReadUInt32(); reader.ReadInt32();
                    if (!ids.Contains(id)) continue;
                    long next = reader.BaseStream.Position;
                    result.Add(id, ReadBytes(start, length));
                    reader.BaseStream.Position = next;
                }
                return result;
            }
            byte[] ReadBytes(long start, uint length)
            {
                if (length > 1024 * 1024 || start < 0 || start > reader.BaseStream.Length - length)
                    throw new InvalidDataException("Native metadata object is invalid/too large.");
                reader.BaseStream.Position = start;
                byte[] bytes = reader.ReadBytes((int)length);
                if (bytes.Length != length) throw new EndOfStreamException();
                return bytes;
            }

            // Uses the constructor's script-filtered candidates, never ReadClassObjects(114).
            // The component's own MonoScript PPtr must agree with the serialized type's script.
            internal Dictionary<long, byte[]> ReadMatchingComponents(long scriptId, string scriptFile, int maximum = 256)
            {
                if (maximum < 1 || maximum > 4096) throw new ArgumentOutOfRangeException(nameof(maximum));
                var result = new Dictionary<long, byte[]>();
                foreach (var candidate in candidates)
                {
                    var type = types[candidate.Type];
                    if (type.Class != 114 || type.Script < 0 || type.Script >= scripts.Count) continue;
                    var script = scripts[type.Script];
                    if (script.id != scriptId || script.file <= 0 || script.file > externals.Count
                        || !string.Equals(Path.GetFileName(externals[script.file - 1]), scriptFile, StringComparison.OrdinalIgnoreCase)) continue;
                    byte[] bytes = ReadBytes(candidate.Start, candidate.Length);
                    using (var component = new BinaryReader(new MemoryStream(bytes), Encoding.UTF8))
                    {
                        int ownerFile = component.ReadInt32(); long owner = component.ReadInt64();
                        component.ReadByte(); Align(component);
                        if (component.ReadInt32() != script.file || component.ReadInt64() != scriptId)
                            throw new InvalidDataException("Native component MonoScript does not match its type.");
                        if (ownerFile == 0 && owner == 0) continue; // ScriptableObject, not a component.
                        if (ownerFile != 0 || owner == 0) throw new NotSupportedException("External native component owner.");
                    }
                    if (result.Count == maximum) throw new InvalidDataException("Too many matching native components.");
                    result.Add(candidate.Id, bytes);
                }
                return result;
            }

            // Installed v22 object tables are strictly path-ID ordered (checked during the initial scan).
            // Binary seek follows a short UI hierarchy without allocating or rescanning 1.9M objects.
            internal byte[] ReadObjectClass(long id, int classId)
            {
                if (!orderedObjects) throw new NotSupportedException("Native object table is not strictly ordered.");
                int low = 0, high = objectCount - 1;
                while (low <= high)
                {
                    int middle = low + (high - low) / 2;
                    reader.BaseStream.Position = objectTable + middle * 24L;
                    long current = reader.ReadInt64();
                    if (current < id) { low = middle + 1; continue; }
                    if (current > id) { high = middle - 1; continue; }
                    long start = dataOffset + reader.ReadInt64();
                    uint length = reader.ReadUInt32(); int type = reader.ReadInt32();
                    if (id == 0 || types[type].Class != classId)
                        throw new InvalidDataException("Unexpected native object class for " + id + ": expected " + classId);
                    return ReadBytes(start, length);
                }
                throw new InvalidDataException("Native object not found: " + id);
            }

            public long FindScript(string className, string nameSpace, string assembly = null)
            {
                long found = 0;
                foreach (var candidate in candidates)
                {
                    if (types[candidate.Type].Class != 115) continue;
                    using (var script = new BinaryReader(new MemoryStream(ReadBytes(candidate.Start, candidate.Length)), Encoding.UTF8))
                    {
                        ReadString(script); script.BaseStream.Position += 20; // execution order, properties hash.
                        string name = ReadString(script), ns = ReadString(script);
                        if (name != className || ns != nameSpace) continue;
                        if (assembly == null) return candidate.Id; // Existing font reader contract.
                        if (ReadString(script) != assembly) continue;
                        if (found != 0) throw new InvalidDataException("Ambiguous installed MonoScript: " + nameSpace + "." + className);
                        found = candidate.Id;
                    }
                }
                if (found != 0) return found;
                throw new InvalidDataException("Installed MonoScript not found: " + nameSpace + "." + className);
            }
            public byte[] ReadScriptableObject(long scriptId, string scriptFile)
            {
                foreach (var candidate in candidates)
                {
                    var type = types[candidate.Type];
                    if (type.Class != 114 || type.Script < 0 || type.Script >= scripts.Count) continue;
                    var script = scripts[type.Script];
                    if (script.id != scriptId || script.file <= 0 || script.file > externals.Count
                        || !string.Equals(Path.GetFileName(externals[script.file - 1]), scriptFile, StringComparison.OrdinalIgnoreCase)) continue;
                    if (candidate.Length > 1024 * 1024) throw new InvalidDataException("Native global font data exceeds bounded reader capacity.");
                    reader.BaseStream.Position = candidate.Start;
                    // ScriptableObject has no owning GameObject. This avoids selecting an unrelated component.
                    if (reader.ReadInt32() != 0 || reader.ReadInt64() != 0) continue;
                    reader.BaseStream.Position = candidate.Start;
                    byte[] bytes = reader.ReadBytes((int)candidate.Length);
                    if (bytes.Length != candidate.Length) throw new EndOfStreamException();
                    return bytes;
                }
                throw new InvalidDataException("Installed AnGlobalData object not found.");
            }
            public void Dispose() => reader.Dispose();
        }

    }
}
