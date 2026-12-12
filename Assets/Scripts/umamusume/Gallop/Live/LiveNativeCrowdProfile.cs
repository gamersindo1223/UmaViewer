using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Gallop.Live
{
    public readonly struct LiveNativeCrowdColor
    {
        public readonly Color InColor, OutColor;
        public LiveNativeCrowdColor(Color inner, Color outer) { InColor = inner; OutColor = outer; }
    }

    /// <summary>Immutable, decoded native crowd data. Never substitutes a viewer colour palette.</summary>
    public sealed class LiveNativeCrowdProfile
    {
        public sealed class SourceReceipt
        {
            public string BinaryPath { get; internal set; }
            public string MetadataPath { get; internal set; }
            public string BinarySha256 { get; internal set; }
            public string MetadataSha256 { get; internal set; }
            public long BinaryLength { get; internal set; }
            public long MetadataLength { get; internal set; }
            public DateTime BinaryWriteUtc { get; internal set; }
            public DateTime MetadataWriteUtc { get; internal set; }
            public bool IsReferenceFixture { get; internal set; }
        }

        public SourceReceipt Receipt { get; private set; }
        public IReadOnlyDictionary<string, LiveNativeCrowdColor> Palette { get; private set; }
        public LiveNativeCrowdColor DefaultColor { get; private set; }
        public IReadOnlyList<int> ColorCounts { get; private set; }
        public IReadOnlyList<int> ShaderTable { get; private set; }
        public IReadOnlyList<int> DivisionTable { get; private set; }
        public int MaximumColors { get; private set; }
        public int MaximumPatterns { get; private set; }
        public int GroupCount { get; private set; }
        public int FrameTime { get; private set; }
        public int DefaultMusicId { get; private set; }
        public float BaseBpm { get; private set; }
        public float BaseAnimationFrames { get; private set; }
        public float VertexBrightness { get; private set; }
        public float VertexIndexScale { get; private set; }
        public float FloatToIntBias { get; private set; }
        public float AudienceZMargin { get; private set; }
        public int SpreadRandomExclusive { get; private set; }
        public float SpreadScale { get; private set; }
        public string ScorePath { get; private set; }
        public string OpeningScorePath { get; private set; }
        public string EndingScorePath { get; private set; }
        public string TexturePath { get; private set; }

        // Only this decoded PE instruction layout is admitted. The payload itself is read
        // from the caller's files; hashes/RVAs describe a decoder version, not authored colours.
        const string OctoberBinary = "e35781fb4d630b95a50002e9b38d29c60de1b981343d49ef3e49d04e348742c2";
        const string OctoberMetadata = "576ffce078fc9fa1ea4886c9970d38feb3191a1926529842de9d4cfa29df4a88";
        const uint PaletteConstructor = 0x57775B0, ColorConstructor = 0x4E42070;
        const int PaletteConstructorBytes = 0x1E20;
        const string PaletteConstructorHash = "163b62c5b2959a4c27ca406189930ff5fb34b3a777333fc488928922e397170d";

        public static LiveNativeCrowdProfile ReadNativeFiles(string binaryPath, string metadataPath)
        {
            var b = new FileInfo(Path.GetFullPath(binaryPath ?? throw new ArgumentNullException(nameof(binaryPath))));
            var m = new FileInfo(Path.GetFullPath(metadataPath ?? throw new ArgumentNullException(nameof(metadataPath))));
            if (!b.Exists || !m.Exists) throw new FileNotFoundException("Native crowd requires both an explicit readable PE snapshot and its matching global-metadata.dat. No palette fallback is available.");
            var receipt = new SourceReceipt { BinaryPath = b.FullName, MetadataPath = m.FullName,
                BinaryLength = b.Length, MetadataLength = m.Length, BinaryWriteUtc = b.LastWriteTimeUtc, MetadataWriteUtc = m.LastWriteTimeUtc };
            using (var binary = new FileStream(b.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var metadata = new FileStream(m.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                receipt.BinarySha256 = Hash(binary); receipt.MetadataSha256 = Hash(metadata);
                if (receipt.BinarySha256 != OctoberBinary || receipt.MetadataSha256 != OctoberMetadata)
                    throw new NotSupportedException("Native crowd source revision is not decoded. Supply the matching supported snapshot; do not mix installed and extracted versions. PE=" + receipt.BinarySha256 + ", metadata=" + receipt.MetadataSha256);
                var pe = new Pe(binary); var md = new Metadata(metadata);
                byte[] body = pe.Read(PaletteConstructor, PaletteConstructorBytes);
                if (Hash(body) != PaletteConstructorHash) throw new InvalidDataException("Native crowd constructor fingerprint mismatch.");
                var profile = new LiveNativeCrowdProfile { Receipt = receipt };
                profile.ReadPalette(pe, md, body);
                // InitializeArray sources in ChoreographyCyalumeStatic0x57775B0 and
                // CyalumeDefineStatic0x577B320. Read field defaults, never copy their data.
                profile.ColorCounts = Array.AsReadOnly(md.IntArray("750B8A635A1967083F7E73620D451A3108F4674D8B62F8397895F027ED52F6F8", 12));
                profile.ShaderTable = Array.AsReadOnly(md.IntArray("1E48D759290C8D9237BB8FBA805E593F34E8E66AEAA254595344BC9DCD38E059", 12));
                profile.DivisionTable = Array.AsReadOnly(md.IntArray("B3AD776C3806ABDE0DD86D60075749CB36FA90158C7970D64C03148B06A68E12", 50));
                profile.MaximumColors = md.Int("ChoreographyCyalume", "MAX_COLOR_COUNT");
                profile.MaximumPatterns = md.Int("ChoreographyCyalume", "MAX_MESH_PATTERN");
                if (profile.MaximumPatterns != md.Int("ChoreographyCyalume", "MAX_TEXTURE_PATTERN")) throw new InvalidDataException("Native crowd pattern capacities disagree.");
                profile.GroupCount = md.Int("CyalumeDefine", "CYALUME_GROUP_MATRIX_NUM");
                if (profile.GroupCount != md.Int("CyalumeDefine", "MOB_GROUP_MATRIX_NUM")) throw new InvalidDataException("Native crowd group capacities disagree.");
                profile.DefaultMusicId = md.Int("CyalumeControllerCommon", "_defaultMusicId");
                profile.BaseBpm = md.Float("ChoreographyCyalume", "BASE_BPM");
                profile.BaseAnimationFrames = md.Float("ChoreographyCyalume", "BASE_BPM_ANIMETION_FRAME");
                profile.VertexBrightness = md.Float("CyalumeDefine", "BRIGHTNESS");
                profile.FloatToIntBias = md.Float("CyalumeDefine", "FLOAT_TO_INT_CAST_BIAS");
                profile.AudienceZMargin = md.Float("CyalumeDefine", "AUDIENCE_ZPOS_MARGIN");
                profile.ScorePath = md.String("ResourcePath", "LiveCyalumePath");
                profile.OpeningScorePath = md.String("ResourcePath", "LiveCyalumePathOP");
                profile.EndingScorePath = md.String("ResourcePath", "LiveCyalumePathED");
                profile.TexturePath = md.String("ResourcePath", "LiveCyalumeTexturePath");
                //0x4E42721,0x4E4319D..B4 and virtual FrameTime getter0xB6BEC0.
                profile.VertexIndexScale = pe.Float(0x6150D84);
                profile.SpreadScale = pe.Float(0x6150D54);
                profile.SpreadRandomExclusive = pe.Int(0x4E4319E);
                profile.FrameTime = pe.Int(0xB6BEC1);
                profile.Validate();
                b.Refresh(); m.Refresh();
                if (b.Length != receipt.BinaryLength || m.Length != receipt.MetadataLength
                    || b.LastWriteTimeUtc != receipt.BinaryWriteUtc || m.LastWriteTimeUtc != receipt.MetadataWriteUtc)
                    throw new IOException("Native crowd source changed during the read.");
                return profile;
            }
        }

        // Explicit viewer inputs for installations which do not expose decrypted IL2CPP data.
        // Both paths form one revision-checked pair; never mix one override with installed data.
        public const string BinaryEnvironment = "UMAVIEWER_NATIVE_GAMEASSEMBLY_PATH";
        public const string MetadataEnvironment = "UMAVIEWER_NATIVE_METADATA_PATH";

        public static LiveNativeCrowdProfile ReadForPlayback(string persistentPath)
            => ReadForPlaybackFromDirectory(null, persistentPath);

        internal static LiveNativeCrowdProfile ReadForPlaybackFromDirectory(string registrationDirectory, string persistentPath)
        {
            string binary = Environment.GetEnvironmentVariable(BinaryEnvironment, EnvironmentVariableTarget.Process);
            string metadata = Environment.GetEnvironmentVariable(MetadataEnvironment, EnvironmentVariableTarget.Process);
            if (!string.IsNullOrWhiteSpace(binary) || !string.IsNullOrWhiteSpace(metadata))
                return ReadForPlayback(persistentPath, binary, metadata);
            ValidateInstalledPersistentPath(persistentPath);
            // Steam JP packs GameAssembly.dll in-process and ships no global-metadata.dat on disk.
            // Use any intact registered snapshot across launcher updates; otherwise try plaintext
            // installed files, then fall back to the ported ChoreographyCyalumeStatic C# tables.
            var registered = registrationDirectory == null
                ? LiveNativeCrowdSourceRegistration.ReadRegisteredOverride(persistentPath)
                : LiveNativeCrowdSourceRegistration.ReadRegisteredOverride(registrationDirectory, persistentPath);
            if (registered != null) return registered;
            try { return ReadInstalled(persistentPath); }
            catch (FileNotFoundException) { return PortedNative; }
            catch (DirectoryNotFoundException) { return PortedNative; }
            catch (NotSupportedException) { return PortedNative; }
        }

        public static LiveNativeCrowdProfile ReadForPlayback(string persistentPath, string binaryPath, string metadataPath)
        {
            bool hasBinary = !string.IsNullOrWhiteSpace(binaryPath), hasMetadata = !string.IsNullOrWhiteSpace(metadataPath);
            if (hasBinary != hasMetadata)
                throw new ArgumentException("Native crowd data requires both " + BinaryEnvironment + " and " + MetadataEnvironment + "; partial source overrides are not allowed.");
            return hasBinary ? ReadNativeFiles(binaryPath, metadataPath) : ReadInstalled(persistentPath);
        }

        static DirectoryInfo ValidateInstalledPersistentPath(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentNullException(nameof(persistentPath));
            var persistent = new DirectoryInfo(Path.GetFullPath(persistentPath));
            if (persistent.Name != "Persistent" || persistent.Parent == null || persistent.Parent.Parent == null)
                throw new ArgumentException("Supply the installed Unity data directory's Persistent path, or explicitly use ReadNativeFiles.", nameof(persistentPath));
            return persistent;
        }

        public static LiveNativeCrowdProfile ReadInstalled(string persistentPath)
        {
            var persistent = ValidateInstalledPersistentPath(persistentPath);
            return ReadNativeFiles(Path.Combine(persistent.Parent.Parent.FullName, "GameAssembly.dll"),
                Path.Combine(persistent.Parent.FullName, "il2cpp_data", "Metadata", "global-metadata.dat"));
        }

        public LiveNativeCrowdColor ResolveColor(string name)
            => !string.IsNullOrEmpty(name) && Palette.TryGetValue(name, out var value) ? value : DefaultColor;
        public string ScoreResource(int musicId, int phase)
        {
            string format = phase == 0 ? OpeningScorePath : phase == 1 ? ScorePath : phase == 2 ? EndingScorePath
                : throw new ArgumentOutOfRangeException(nameof(phase));
            return string.Format(CultureInfo.InvariantCulture, format, musicId);
        }
        public string TextureResource(int musicId, int pattern, IReadOnlyDictionary<int, int> overrides)
        {
            // MakeCyalumeTexturePath0x4E24920: an exact dictionary replacement, no modulo.
            if (overrides != null && overrides.TryGetValue(pattern, out int replacement)) pattern = replacement;
            return string.Format(CultureInfo.InvariantCulture, TexturePath, musicId, pattern);
        }
        void Validate()
        {
            // Current shader ABI, not a guessed scene limit. A new ABI requires new shader sources.
            if (MaximumColors != 5 || MaximumPatterns != 10 || GroupCount != 11 || DivisionTable.Count != 50
                || ColorCounts.Count != 12 || ShaderTable.Count != 12 || FrameTime <= 0 || BaseBpm <= 0
                || BaseAnimationFrames <= 0 || SpreadRandomExclusive <= 0 || VertexIndexScale <= 0)
                throw new NotSupportedException("Native crowd data does not match the decoded shader/CSV ABI.");
        }

        void ReadPalette(Pe pe, Metadata metadata, byte[] body)
        {
            var palette = new Dictionary<string, LiveNativeCrowdColor>(StringComparer.Ordinal);
            var colors = new List<uint>(); uint nameSlot = 0; int previousCall = 0; bool gotDefault = false;
            for (int i = 0; i + 10 <= body.Length; i++)
            {
                // Pinned0x57775B0 constructor emits two packed Color32 stores per entry.
                if (Bytes(body, i, 0xC7, 0x85, 0x48, 0x02, 0, 0)) colors.Add(U32(body, i + 6));
                if (Bytes(body, i, 0x48, 0x8B, 0x15)) nameSlot = Relative(PaletteConstructor, i, 7, body, i + 3);
                // This pinned-body scan also encounters E8 bytes inside other instructions.
                // Compare their signed rel32 target in wide arithmetic; only matching calls
                // are addresses to decode. A false candidate can legitimately leave uint range.
                if (body[i] != 0xE8 || (long)PaletteConstructor + i + 5 + BitConverter.ToInt32(body, i + 1) != ColorConstructor) continue;
                string name = metadata.LiteralAtSlot(pe, nameSlot);
                if (colors.Count != 0)
                {
                    if (gotDefault || colors.Count != 2 || palette.ContainsKey(name)) throw new InvalidDataException("Native crowd palette instruction shape changed.");
                    palette.Add(name, new LiveNativeCrowdColor(Unpack(colors[0]), Unpack(colors[1])));
                }
                else
                {
                    int load = -1;
                    for (int j = previousCall; j + 8 <= i; j++) if (Bytes(body, j, 0x66, 0x0F, 0x6F, 0x0D)) load = j;
                    if (load < 0 || gotDefault) throw new InvalidDataException("Native crowd default-colour load absent.");
                    byte[] value = pe.Read(Relative(PaletteConstructor, load, 8, body, load + 4), 16);
                    Color color = new Color(F32(value, 0), F32(value, 4), F32(value, 8), F32(value, 12));
                    DefaultColor = new LiveNativeCrowdColor(color, color); gotDefault = true;
                }
                colors.Clear(); previousCall = i + 5;
            }
            if (!gotDefault || colors.Count != 0 || palette.Count == 0) throw new InvalidDataException("Incomplete native crowd palette.");
            Palette = new ReadOnlyDictionary<string, LiveNativeCrowdColor>(palette);
        }
        static Color Unpack(uint word) => new Color((byte)word / 255f, (byte)(word >> 8) / 255f, (byte)(word >> 16) / 255f, (byte)(word >> 24) / 255f);
        static bool Bytes(byte[] b, int p, params byte[] expected)
        { if (p < 0 || p + expected.Length > b.Length) return false; for (int i = 0; i < expected.Length; i++) if (b[p + i] != expected[i]) return false; return true; }
        static uint Relative(uint start, int offset, int length, byte[] bytes, int displacement)
            => checked((uint)((long)start + offset + length + BitConverter.ToInt32(bytes, displacement)));
        static uint U32(byte[] b, int p) => BitConverter.ToUInt32(b, p);
        static float F32(byte[] b, int p) => BitConverter.ToSingle(b, p);
        static string Hash(byte[] bytes) { using (var sha = SHA256.Create()) return Hex(sha.ComputeHash(bytes)); }
        static string Hash(Stream stream) { stream.Position = 0; using (var sha = SHA256.Create()) return Hex(sha.ComputeHash(stream)); }
        static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        static byte[] Read(Stream stream, long offset, int count)
        {
            if (count < 0 || count > 32 * 1024 * 1024 || offset < 0 || offset > stream.Length - count)
                throw new InvalidDataException("Native crowd source range exceeds the reader bound.");
            stream.Position = offset; var result = new byte[count]; int done = 0;
            while (done < count) { int got = stream.Read(result, done, count - done); if (got == 0) throw new EndOfStreamException(); done += got; }
            return result;
        }
        sealed class Pe
        {
            readonly Stream stream;
            readonly List<(uint Rva, uint Size, uint File)> sections = new List<(uint, uint, uint)>();
            public Pe(Stream value)
            {
                stream = value; byte[] dos = LiveNativeCrowdProfile.Read(stream, 0, 64);
                if (dos[0] != 'M' || dos[1] != 'Z') throw new InvalidDataException("Native crowd source is not a PE image.");
                uint start = U32(dos, 60); byte[] head = LiveNativeCrowdProfile.Read(stream, start, 24);
                if (U32(head, 0) != 0x4550 || BitConverter.ToUInt16(head, 4) != 0x8664) throw new InvalidDataException("Native crowd requires an x64 PE snapshot.");
                int count = BitConverter.ToUInt16(head, 6), optional = BitConverter.ToUInt16(head, 20);
                if (count < 1 || count > 96) throw new InvalidDataException("Invalid PE section count.");
                byte[] table = LiveNativeCrowdProfile.Read(stream, start + 24L + optional, count * 40);
                for (int i = 0; i < count; i++) sections.Add((U32(table, i * 40 + 12), U32(table, i * 40 + 16), U32(table, i * 40 + 20)));
            }
            public byte[] Read(uint rva, int count)
            {
                foreach (var s in sections) if (rva >= s.Rva && (ulong)rva + (uint)count <= (ulong)s.Rva + s.Size)
                    return LiveNativeCrowdProfile.Read(stream, s.File + (long)rva - s.Rva, count);
                throw new InvalidDataException("Native crowd RVA is not file-backed: " + rva.ToString("x", CultureInfo.InvariantCulture));
            }
            public int Int(uint rva) => BitConverter.ToInt32(Read(rva, 4), 0);
            public float Float(uint rva) => BitConverter.ToSingle(Read(rva, 4), 0);
            public ulong Word(uint rva) => BitConverter.ToUInt64(Read(rva, 8), 0);
        }
        sealed class Metadata
        {
            readonly Stream stream;
            readonly byte[] header, strings, fields, types;
            readonly Dictionary<int, int> defaults = new Dictionary<int, int>();
            public Metadata(Stream value)
            {
                stream = value; header = Read(stream, 0, 256);
                if (U32(header, 0) != 0xFAB11BAF || U32(header, 4) != 29) throw new NotSupportedException("Crowd metadata layout is not v29.");
                strings = Table(2); fields = Table(11); types = Table(19);
                if (fields.Length % 12 != 0 || types.Length % 88 != 0) throw new InvalidDataException("Malformed crowd metadata tables.");
                byte[] data = Table(7);
                if (data.Length % 12 != 0) throw new InvalidDataException("Malformed native default table.");
                for (int i = 0; i < data.Length; i += 12) defaults.Add(BitConverter.ToInt32(data, i), BitConverter.ToInt32(data, i + 8));
            }
            byte[] Table(int pair) => Read(stream, U32(header, 8 + pair * 8), checked((int)U32(header, 12 + pair * 8)));
            string Name(uint index)
            {
                if (index >= strings.Length) throw new InvalidDataException("Native name offset outside string table.");
                int end = (int)index;
                while (end < strings.Length && strings[end] != 0 && end - index <= 4096) end++;
                if (end >= strings.Length || end - index > 4096) throw new InvalidDataException("Native name exceeds bound.");
                return Encoding.UTF8.GetString(strings, (int)index, end - (int)index);
            }
            int Field(string type, string field)
            {
                int found = -1;
                for (int t = 0; t < types.Length; t += 88)
                {
                    if (Name(U32(types, t)) != type) continue;
                    int first = BitConverter.ToInt32(types, t + 32), count = BitConverter.ToUInt16(types, t + 68);
                    for (int i = 0; i < count; i++)
                    {
                        int f = checked(first + i);
                        if (f < 0 || f >= fields.Length / 12) throw new InvalidDataException("Native field range exceeds table.");
                        if (Name(U32(fields, f * 12)) != field) continue;
                        if (found != -1) throw new InvalidDataException("Ambiguous native crowd field " + type + "." + field);
                        found = f;
                    }
                }
                if (found < 0) throw new InvalidDataException("Native crowd field absent: " + type + "." + field);
                return found;
            }
            byte[] Default(int field, int count)
            {
                if (!defaults.TryGetValue(field, out int offset) || offset < 0 || (long)offset + count > U32(header, 76))
                    throw new InvalidDataException("Native crowd field has no readable default.");
                return Read(stream, U32(header, 72) + (long)offset, count);
            }
            // v29 scalar integer/string defaults use IL2CPP's compressed zigzag integer;
            // fixed-size InitializeArray data and float constants do not.
            int Compressed(int field, out int bytes)
            {
                byte a = Default(field, 1)[0]; uint value;
                if ((a & 0x80) == 0) { value = a; bytes = 1; }
                else if ((a & 0xC0) == 0x80)
                { byte[] data = Default(field, 2); value = (uint)((a & 0x3F) << 8 | data[1]); bytes = 2; }
                else if ((a & 0xE0) == 0xC0)
                { byte[] data = Default(field, 4); value = (uint)((a & 0x1F) << 24 | data[1] << 16 | data[2] << 8 | data[3]); bytes = 4; }
                else if (a == 0xF0) { value = U32(Default(field, 5), 1); bytes = 5; }
                else if (a == 0xFE) { bytes = 1; return int.MinValue; }
                else if (a == 0xFF) { bytes = 1; return int.MaxValue; }
                else throw new InvalidDataException("Unsupported compressed native crowd scalar.");
                return (int)(value >> 1) ^ -((int)value & 1);
            }
            public int Int(string type, string name) => Compressed(Field(type, name), out _);
            public float Float(string type, string name) => BitConverter.ToSingle(Default(Field(type, name), 4), 0);
            public string String(string type, string name)
            {
                int field = Field(type, name), count = Compressed(field, out int prefix);
                if (count < 0 || count > 4096) throw new InvalidDataException("Native crowd resource string length invalid.");
                return Encoding.UTF8.GetString(Default(field, count + prefix), prefix, count);
            }
            public int[] IntArray(string fieldName, int count)
            {
                byte[] data = Default(Field("<PrivateImplementationDetails>", fieldName), checked(count * 4));
                var result = new int[count]; for (int i = 0; i < count; i++) result[i] = BitConverter.ToInt32(data, i * 4); return result;
            }
            string Literal(int index)
            {
                if (index < 0 || index >= U32(header, 12) / 8) throw new InvalidDataException("Native crowd literal index outside table.");
                byte[] item = Read(stream, U32(header, 8) + index * 8L, 8); uint length = U32(item, 0), offset = U32(item, 4);
                if (length > 4096 || (ulong)length + offset > U32(header, 20)) throw new InvalidDataException("Native crowd literal exceeds bounds.");
                return Encoding.UTF8.GetString(Read(stream, U32(header, 16) + (long)offset, (int)length));
            }
            public string LiteralAtSlot(Pe pe, uint slot)
            {
                ulong value = pe.Word(slot);
                if ((value >> 29) == 5) return Literal((int)((value & 0x1FFFFFFF) >> 1));
                // The pinned October snapshot contains initialized heap pointers in some
                // literal slots. Its transposed metadata-usage rows have 8192-index lanes.
                // Recover only with TWO agreeing untouched neighbours; never dereference heap.
                var candidates = new Dictionary<int, int>();
                for (int delta = -7; delta <= 7; delta++)
                {
                    if (delta == 0) continue;
                    ulong word = pe.Word(checked((uint)((long)slot + delta * 8)));
                    if ((word >> 29) != 5) continue;
                    int index = (int)((word & 0x1FFFFFFF) >> 1) - 8192 * delta;
                    if (index < 0 || index >= U32(header, 12) / 8) continue;
                    candidates[index] = candidates.TryGetValue(index, out int old) ? old + 1 : 1;
                }
                int winner = -1;
                foreach (var pair in candidates) if (pair.Value >= 2)
                { if (winner != -1) throw new InvalidDataException("Ambiguous native crowd literal lane."); winner = pair.Key; }
                if (winner < 0) throw new InvalidDataException("Native crowd literal slot cannot be recovered from this snapshot.");
                return Literal(winner);
            }
        }

        // Ported compiled C# constants (same StaticVariableDefine.Live family as WashLightController):
        // ChoreographyCyalumeStatic.cctor Oct 0x57775B0 / Nov3 0x58F4600 (TDI 7351),
        // CyalumeDefineStatic.cctor Oct 0x577B320 / Nov3 0x58F6850 (TDI 7350),
        // ChoreographyCyalume (TDI 29630), CyalumeDefine (TDI 29636), CyalumeControllerCommon (TDI 29548).
        // Verified byte-identical across October and Nov 3 builds. Per-song CSVs/textures still load from AbList.
        // ponytail: re-verify only if a future binary adds a 21st CyalumeColorData key or alters shader ABI.
        public static readonly LiveNativeCrowdProfile PortedNative = BuildPortedNative();

        static LiveNativeCrowdProfile BuildPortedNative()
        {
            var palette = new Dictionary<string, LiveNativeCrowdColor>(StringComparer.Ordinal)
            {
                { "Pink01", new LiveNativeCrowdColor(Unpack(0xfffde4feU), Unpack(0xfff851fcU)) },
                { "Blue01", new LiveNativeCrowdColor(Unpack(0xfff9f705U), Unpack(0xffff6b26U)) },
                { "Yellow01", new LiveNativeCrowdColor(Unpack(0xff86f3f5U), Unpack(0xff00c6feU)) },
                { "Orange01", new LiveNativeCrowdColor(Unpack(0xff43baffU), Unpack(0xff006cffU)) },
                { "Red01", new LiveNativeCrowdColor(Unpack(0xff4b99feU), Unpack(0xff0326ecU)) },
                { "White01", new LiveNativeCrowdColor(Unpack(0xffffeec7U), Unpack(0xfffcfcfcU)) },
                { "Green01", new LiveNativeCrowdColor(Unpack(0xffd8fe00U), Unpack(0xff84c600U)) },
                { "Purple01", new LiveNativeCrowdColor(Unpack(0xffd742b4U), Unpack(0xff9b3284U)) },
                { "Black01", new LiveNativeCrowdColor(Unpack(0xffa9a9a9U), Unpack(0xff6f6f6fU)) },
                { "Green02", new LiveNativeCrowdColor(Unpack(0xff48ffafU), Unpack(0xff27db78U)) },
                { "Blue02", new LiveNativeCrowdColor(Unpack(0xfff9cfcdU), Unpack(0xfffa5032U)) },
                { "Black02", new LiveNativeCrowdColor(Unpack(0xff505050U), Unpack(0xff1e1e1eU)) },
                { "Red02", new LiveNativeCrowdColor(Unpack(0xff3c3cfeU), Unpack(0xff1e1eecU)) },
                { "Pink02", new LiveNativeCrowdColor(Unpack(0xff966e96U), Unpack(0xff783c78U)) },
                { "Green03", new LiveNativeCrowdColor(Unpack(0xff79ff72U), Unpack(0xff32931bU)) },
                { "Purple02", new LiveNativeCrowdColor(Unpack(0xffea8e9dU), Unpack(0xff522e32U)) },
                { "Purple03", new LiveNativeCrowdColor(Unpack(0xffe8c1d6U), Unpack(0xffe71d88U)) },
                { "Red03", new LiveNativeCrowdColor(Unpack(0xffb291e9U), Unpack(0xff45109fU)) },
                { "Green04", new LiveNativeCrowdColor(Unpack(0xffd5dfbaU), Unpack(0xffbae135U)) },
                { "Yellow02", new LiveNativeCrowdColor(Unpack(0xffd8ebebU), Unpack(0xff38dcdaU)) }
            };
            var result = new LiveNativeCrowdProfile
            {
                Receipt = new SourceReceipt { BinaryPath = "StaticVariableDefine.Live.ChoreographyCyalumeStatic", MetadataPath = "CyalumeDefineStatic" },
                Palette = new ReadOnlyDictionary<string, LiveNativeCrowdColor>(palette),
                DefaultColor = new LiveNativeCrowdColor(Color.white, Color.white),
                ColorCounts = Array.AsReadOnly(new[] { 1, 2, 3, 4, 5, 2, 4, 2, 3, 4, 5, 1 }),
                ShaderTable = Array.AsReadOnly(new[] { 0, 1, 1, 1, 1, 2, 2, 3, 3, 3, 3, 3 }),
                DivisionTable = Array.AsReadOnly(new[]
                {
                    0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                    0, 0, 0, 0, 0, 1, 1, 1, 1, 1,
                    0, 0, 0, 1, 1, 1, 1, 2, 2, 2,
                    0, 0, 0, 1, 1, 2, 2, 3, 3, 3,
                    0, 0, 1, 1, 2, 2, 3, 3, 4, 4
                }),
                MaximumColors = 5, MaximumPatterns = 10, GroupCount = 11,
                FrameTime = 60, DefaultMusicId = 1001, BaseBpm = 180f, BaseAnimationFrames = 40f,
                VertexBrightness = 0.8f, VertexIndexScale = 10f, FloatToIntBias = 0.1f, AudienceZMargin = 5f,
                SpreadRandomExclusive = 9, SpreadScale = 0.1f,
                ScorePath = "Live/MusicScores/m{0:0000}/m{0:0000}_cyalume",
                OpeningScorePath = "Live/MusicScores/m{0:0000}/m{0:0000}_cyalume_op",
                EndingScorePath = "Live/MusicScores/m{0:0000}/m{0:0000}_cyalume_ed",
                TexturePath = "Live/Cyalume/m{0:d04}/tex_live_cyalume_m{0}_{1:d03}"
            };
            result.Validate();
            return result;
        }

#if UNITY_EDITOR
        /// <summary>Explicit synthetic data for isolated fixtures, never used by native admission.</summary>
        public static LiveNativeCrowdProfile ForReferenceTests(IDictionary<string, LiveNativeCrowdColor> palette,
            LiveNativeCrowdColor defaultColor, int[] counts, int[] shaderTable, int[] divisionTable)
        {
            var result = new LiveNativeCrowdProfile { Receipt = new SourceReceipt { IsReferenceFixture = true },
                Palette = new ReadOnlyDictionary<string, LiveNativeCrowdColor>(new Dictionary<string, LiveNativeCrowdColor>(palette, StringComparer.Ordinal)),
                DefaultColor = defaultColor, ColorCounts = Array.AsReadOnly((int[])counts.Clone()), ShaderTable = Array.AsReadOnly((int[])shaderTable.Clone()),
                DivisionTable = Array.AsReadOnly((int[])divisionTable.Clone()), MaximumColors = 5, MaximumPatterns = 10, GroupCount = 11,
                FrameTime = 60, DefaultMusicId = 1001, BaseBpm = 180, BaseAnimationFrames = 40, VertexBrightness = .8f,
                VertexIndexScale = 10, FloatToIntBias = .1f, AudienceZMargin = 5, SpreadRandomExclusive = 9, SpreadScale = .1f,
                ScorePath = "score/{0}", OpeningScorePath = "score/{0}/op", EndingScorePath = "score/{0}/ed", TexturePath = "texture/{0}/{1}" };
            result.Validate(); return result;
        }
#endif
    }
}
