using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;

namespace Gallop.Live
{
    /// <summary>Exact local ACB bank closure. StreamAwbHash names and WaveformTable
    /// IDs come from the ACB, never directory enumeration, Contains or the first AWB.
    /// A bank may be memory-only, streamed/prefetched, or authored silent.</summary>
    public sealed class LiveNativeRosterSoundBank
    {
        public sealed class WaveBinding
        {
            public int WaveformIndex { get; }
            public int WaveId { get; }
            public int Port { get; }
            public int Channels { get; }
            public int SamplingRate { get; }
            public uint NumSamples { get; }
            public bool Memory { get; }
            public UmaDatabaseEntry Entry { get; }
            internal WaveBinding(int row, int id, int port, int channels, int rate, uint samples, bool memory, UmaDatabaseEntry entry)
            { WaveformIndex = row; WaveId = id; Port = port; Channels = channels; SamplingRate = rate; NumSamples = samples; Memory = memory; Entry = entry; }
        }
        readonly byte[] metadata;
        public string SoundKey { get; }
        public string CueName { get; }
        public int? CueId => Program?.CueId;
        public IReadOnlyList<int> AvailableCueIds { get; }
        public bool IsMetadataOnly => Program == null;
        public UmaDatabaseEntry Acb { get; }
        public UmaDatabaseEntry Awb => StreamBanks.Count == 1 ? StreamBanks[0] : null;
        public IReadOnlyList<UmaDatabaseEntry> StreamBanks { get; }
        public IReadOnlyList<WaveBinding> Waves { get; }
        public IReadOnlyList<UmaDatabaseEntry> PreloadEntries { get; }
        public uint EmbeddedOffset { get; }
        public uint EmbeddedLength { get; }
        public LiveNativeRosterCueProgram Program { get; }
        public bool IsSilent => Program != null && Program.Notes.Count == 0;
        public bool CanPlay => Program != null && Program.IsSupported;
        readonly bool validatedLocalBytes;
        readonly LiveNativeRosterAudioContext context;

        LiveNativeRosterSoundBank(string key, string cue, UmaDatabaseEntry acb, byte[] bytes,
            List<UmaDatabaseEntry> streams, List<WaveBinding> waves, VLData embedded, LiveNativeRosterCueProgram program,
            IReadOnlyList<int> cueIds, bool validatedLocalBytes, LiveNativeRosterAudioContext context)
        {
            SoundKey = key.Substring(0, key.Length - 4); CueName = cue; Acb = acb; metadata = bytes; Program = program;
            this.validatedLocalBytes = validatedLocalBytes; this.context = context; AvailableCueIds = cueIds;
            StreamBanks = streams.AsReadOnly(); Waves = waves.AsReadOnly();
            EmbeddedOffset = embedded.Offset; EmbeddedLength = embedded.Size;
            PreloadEntries = Array.AsReadOnly(new[] { acb }.Concat(streams).ToArray());
        }

        // Budget is a reader safety bound, NOT a game-authored constant or content cap.
        public const int MaximumMetadataBytes = 16 * 1024 * 1024;
        public static byte[] ReadLocalAcb(UmaDatabaseEntry entry)
        {
            string path = LocalPath(entry);
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length <= 0 || stream.Length > MaximumMetadataBytes)
                    throw new InvalidDataException("ACB metadata exceeds bounded reader budget: " + entry.Name);
                var bytes = new byte[(int)stream.Length];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int read = stream.Read(bytes, offset, bytes.Length - offset);
                    if (read == 0) throw new EndOfStreamException("ACB changed during read.");
                    offset += read;
                }
                return bytes;
            }
        }
        public static string LocalPath(UmaDatabaseEntry entry)
        {
            if (entry == null || entry.Type != UmaFileType.sound || string.IsNullOrEmpty(entry.Url)
                || entry.Url.Length < 2 || entry.Url.Any(ch => !char.IsLetterOrDigit(ch)))
                throw new InvalidDataException("Invalid exact local sound index entry.");
            // Path does not invoke DownloadAsset; FilePath does. No live consumer uses FilePath.
            string path = entry.Path;
            if (!File.Exists(path)) throw new FileNotFoundException("Required local sound is absent: " + entry.Name, path);
            if (entry.Size > 0 && new FileInfo(path).Length != entry.Size)
                throw new InvalidDataException("Local sound size differs from the exact index: " + entry.Name);
            return path;
        }
        public static bool IsLocal(UmaDatabaseEntry entry)
        {
            try { LocalPath(entry); return true; }
            catch (Exception error) when (IsDataError(error)) { return false; }
        }
        internal static bool IsDataError(Exception error) => error is IOException || error is InvalidDataException || error is ArgumentException
            || error is InvalidOperationException || error is NotSupportedException || error is OverflowException
            || error is IndexOutOfRangeException || error is UnauthorizedAccessException;

        public static LiveNativeRosterSoundBank Resolve(string acbKey, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Func<UmaDatabaseEntry, bool> isLocal, Func<UmaDatabaseEntry, byte[]> readAcb = null,
            LiveNativeRosterAudioContext context = null, int cueId = 0)
            => ResolveCore(acbKey, assets, isLocal, readAcb, context, cueId);

        public static LiveNativeRosterSoundBank Preload(string acbKey, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Func<UmaDatabaseEntry, bool> isLocal, Func<UmaDatabaseEntry, byte[]> readAcb = null,
            LiveNativeRosterAudioContext context = null)
            => ResolveCore(acbKey, assets, isLocal, readAcb, context, null);

        static LiveNativeRosterSoundBank ResolveCore(string acbKey, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Func<UmaDatabaseEntry, bool> isLocal, Func<UmaDatabaseEntry, byte[]> readAcb,
            LiveNativeRosterAudioContext context, int? cueId)
        {
            if (cueId < 0) throw new ArgumentOutOfRangeException(nameof(cueId));
            if (assets == null) throw new ArgumentNullException(nameof(assets));
            if (isLocal == null) throw new ArgumentNullException(nameof(isLocal));
            if (string.IsNullOrEmpty(acbKey) || !acbKey.StartsWith("sound/l/", StringComparison.Ordinal)
                || !acbKey.EndsWith(".acb", StringComparison.Ordinal) || acbKey.Split('/').Any(p => p == ".." || p == "." || p.Length == 0))
                throw new InvalidDataException("Expected an exact native sound/l ACB key.");
            UmaDatabaseEntry Exact(string key)
            {
                if (!assets.TryGetValue(key, out var entry) || entry == null || entry.Name != key || entry.Type != UmaFileType.sound)
                    throw new InvalidDataException("Missing/invalid exact sound index entry: " + key);
                if (!isLocal(entry)) throw new FileNotFoundException("Required exact local sound is absent: " + key);
                // Detach metadata from the caller's mutable index; no FilePath/network side effects.
                return new UmaDatabaseEntry { Name = entry.Name, Type = entry.Type, Url = entry.Url, Size = entry.Size,
                    Checksum = entry.Checksum, Prerequisites = entry.Prerequisites, Key = entry.Key };
            }
            var acb = Exact(acbKey);
            byte[] bytes = (readAcb ?? ReadLocalAcb)(acb);
            if (bytes == null || bytes.Length == 0 || bytes.Length > MaximumMetadataBytes)
                throw new InvalidDataException("Invalid bounded ACB metadata: " + acbKey);
            bytes = (byte[])bytes.Clone();
            using (var stream = new MemoryStream(bytes, false))
            {
                var header = new UtfTable(stream, 0);
                if (header.TableName != "Header" || header.Rows != 1) throw new InvalidDataException("ACB requires one Header row.");
                string cue = Value<string>(header, 0, "Name");
                string directory = acbKey.Substring(0, acbKey.LastIndexOf('/') + 1);
                if (string.IsNullOrEmpty(cue) || acbKey != directory + cue + ".acb")
                    throw new InvalidDataException("Exact ACB identity does not match Header.Name: " + acbKey);
                VLData Blob(string name)
                {
                    if (header.GetColumn(name) < 0) return default;
                    var data = Value<VLData>(header, 0, name);
                    if ((long)data.Offset + data.Size > bytes.Length) throw new InvalidDataException("ACB blob outside file: " + name);
                    return data;
                }
                UtfTable Table(string name)
                {
                    var data = Blob(name);
                    return data.Size == 0 ? null : new UtfTable(stream, data.Offset);
                }
                var cueTable = Table("CueTable") ?? throw new InvalidDataException("Missing exact ACB CueTable.");
                if (cueTable.Rows > 4096) throw new InvalidDataException("Cue table exceeds bounded reader budget.");
                var cueIds = new List<int>();
                for (int i = 0; i < cueTable.Rows; i++)
                {
                    int id = checked((int)Value<uint>(cueTable, i, "CueId"));
                    if (cueIds.Contains(id)) throw new InvalidDataException("Duplicate exact ACB CueId.");
                    cueIds.Add(id);
                }
                var program = cueId.HasValue ? LiveNativeRosterCueProgram.Read(bytes, context, cueId.Value) : null;
                var used = program == null ? null : new HashSet<int>(program.Notes.Select(note => note.WaveformIndex));
                var embedded = Blob("AwbFile");
                var waveTable = Table("WaveformTable");
                var streams = new List<UmaDatabaseEntry>();
                var streamPorts = new Dictionary<int, UmaDatabaseEntry>();
                var waves = new List<WaveBinding>();
                bool needsStream = false;
                if (waveTable != null)
                    for (int i = 0; i < waveTable.Rows; i++)
                        if ((used == null || used.Contains(i)) && Value<byte>(waveTable, i, "Streaming") != 0) needsStream = true;
                if (needsStream)
                {
                    var hash = Blob("StreamAwbHash");
                    // CRI multi-port metadata is a nested UTF table with one Name per port.
                    // Older files store only a 16-byte MD5; native GetDownloadFilePath0x4900390
                    // then supplies the SAME cue-sheet stem + .awb, not a fuzzy bank lookup.
                    if (hash.Size >= 4 && bytes[hash.Offset] == '@' && bytes[hash.Offset + 1] == 'U'
                        && bytes[hash.Offset + 2] == 'T' && bytes[hash.Offset + 3] == 'F')
                    {
                        var bankNames = new UtfTable(stream, hash.Offset);
                        for (int port = 0; port < bankNames.Rows; port++)
                        {
                            string name = Value<string>(bankNames, port, "Name");
                            if (string.IsNullOrEmpty(name) || name.Any(c => c == '/' || c == '\\' || c == ':' || char.IsControl(c))
                                || name == "." || name == "..") throw new InvalidDataException("Invalid authored stream bank name.");
                            var bank = Exact(directory + name + ".awb");
                            streams.Add(bank); streamPorts.Add(port, bank);
                        }
                    }
                    else
                    {
                        if (hash.Size != 16) throw new InvalidDataException("Missing authored stream-bank identity.");
                        var bank = Exact(directory + cue + ".awb");
                        streams.Add(bank); streamPorts.Add(0, bank);
                    }
                }
                if (waveTable != null)
                {
                    if (waveTable.Rows > 4096) throw new InvalidDataException("Waveform table exceeds bounded reader budget.");
                    for (int i = 0; i < waveTable.Rows; i++)
                    {
                        if (used != null && !used.Contains(i)) continue;
                        int streaming = Value<byte>(waveTable, i, "Streaming");
                        if (streaming > 2) throw new NotSupportedException("Unknown native Streaming value " + streaming);
                        // Streaming2 is an HCA prefetch in AwbFile plus the full indexed stream.
                        // Never play that short memory prefix as a complete song.
                        bool memory = streaming == 0;
                        string idColumn = waveTable.GetColumn("Id") >= 0 ? "Id" : memory ? "MemoryAwbId" : "StreamAwbId";
                        int id = Value<ushort>(waveTable, i, idColumn);
                        int port = memory || waveTable.GetColumn("StreamAwbPortNo") < 0 ? 0 : Value<ushort>(waveTable, i, "StreamAwbPortNo");
                        if (port == ushort.MaxValue) port = 0;
                        if (id == ushort.MaxValue) throw new InvalidDataException("Missing authored waveform ID.");
                        UmaDatabaseEntry bank = acb;
                        if (memory && embedded.Size == 0) throw new InvalidDataException("Memory waveform has no embedded AwbFile.");
                        if (!memory && !streamPorts.TryGetValue(port, out bank)) throw new InvalidDataException("Missing authored stream port " + port);
                        waves.Add(new WaveBinding(i, id, port, Value<byte>(waveTable, i, "NumChannels"),
                            checked((int)Number(waveTable, i, "SamplingRate")), Value<uint>(waveTable, i, "NumSamples"), memory, bank));
                    }
                }
                // An unsupported graph with no notes is not silent. Program.Issues keeps it
                // non-playable; otherwise CueId0 itself proved the empty authored sequence.
                var resolved = new LiveNativeRosterSoundBank(acbKey, cue, acb, bytes, streams, waves, embedded, program,
                    cueIds.AsReadOnly(), readAcb == null, context);
                if (readAcb == null && (resolved.CanPlay || resolved.IsMetadataOnly)) LiveNativeRosterHcaValidation.Validate(resolved);
                return resolved;
            }
        }
        public LiveNativeRosterSoundBank SelectCue(int cueId)
        {
            if (!AvailableCueIds.Contains(cueId)) throw new InvalidDataException("Voice bank has no exact CueId " + cueId + ".");
            var program = LiveNativeRosterCueProgram.Read(metadata, context, cueId);
            var used = new HashSet<int>(program.Notes.Select(note => note.WaveformIndex));
            var waves = Waves.Where(wave => used.Contains(wave.WaveformIndex)).ToList();
            if (used.Any(id => !waves.Any(wave => wave.WaveformIndex == id)))
                throw new InvalidOperationException("Cue requires resources not covered by the preloaded voice bank. Preload metadata before selecting commentary cues.");
            var streamNames = new HashSet<string>(waves.Where(wave => !wave.Memory).Select(wave => wave.Entry.Name), StringComparer.Ordinal);
            var streams = StreamBanks.Where(entry => streamNames.Contains(entry.Name)).ToList();
            var selected = new LiveNativeRosterSoundBank(Acb.Name, CueName, Acb, metadata, streams, waves,
                new VLData { Offset = EmbeddedOffset, Size = EmbeddedLength }, program, AvailableCueIds, validatedLocalBytes, context);
            if (validatedLocalBytes && selected.CanPlay) LiveNativeRosterHcaValidation.Validate(selected);
            return selected;
        }

        public Stream OpenEmbeddedBank()
        {
            if (EmbeddedLength == 0) throw new InvalidOperationException("No embedded AWB in " + Acb.Name);
            return new MemoryStream(metadata, checked((int)EmbeddedOffset), checked((int)EmbeddedLength), false);
        }
        internal static T Value<T>(UtfTable table, int row, string name)
        {
            int column = table.GetColumn(name);
            if (column < 0 || row < 0 || row >= table.Rows) throw new InvalidDataException("Missing ACB " + table.TableName + "." + name);
            if (table.Schema[column].Flag == ColumnFlag.Name) return typeof(T) == typeof(string) ? (T)(object)string.Empty : default;
            if (!table.Query(row, column, out T value)) throw new InvalidDataException("Invalid ACB field " + name);
            return value;
        }
        static uint Number(UtfTable table, int row, string name)
        {
            int column = table.GetColumn(name);
            if (column < 0) throw new InvalidDataException("Missing ACB numeric field " + name);
            switch (table.Schema[column].Type)
            {
                case ColumnType.Byte: return Value<byte>(table, row, name);
                case ColumnType.UInt16: return Value<ushort>(table, row, name);
                case ColumnType.UInt32: return Value<uint>(table, row, name);
                default: throw new InvalidDataException("Unsupported ACB numeric field " + name);
            }
        }
    }
}
