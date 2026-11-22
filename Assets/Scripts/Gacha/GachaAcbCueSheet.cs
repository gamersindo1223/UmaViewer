using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;

/// <summary>
/// Bounded local ACB interpreter. Follows cue references, not AcbNameLoader's flattened labels.
/// No files, native calls or Unity objects. Unknown playback programs fail closed.
/// </summary>
public sealed class GachaAcbCueSheet : IDisposable
{
    public sealed class Part
    {
        public int WaveformIndex, Id, Port, SamplingRate, Channels;
        public uint NumSamples;
        public bool Memory;
        public byte LoopFlag;
        public long LoopStart = -1, LoopEnd = -1;
        public long StartMicroseconds;
        public float Gain;
        public string Identity => (Memory ? "memory:" : "stream:") + Port + ":" + Id;
    }

    public sealed class Plan
    {
        public string Name;
        public uint CueId, AuthoredLengthMilliseconds;
        public IReadOnlyList<Part> Parts;
        public IReadOnlyList<string> Limitations;
    }

    public sealed class Pcm
    {
        public float[] Samples;
        public int Channels, SamplingRate;
        public bool Loop;
        public long LoopStart, LoopEnd;
        public int Frames => Samples.Length / Channels;
    }

    private readonly byte[] bytes;
    private readonly MemoryStream stream;
    private readonly UtfTable header;
    private readonly Dictionary<UtfTable, int> offsets = new Dictionary<UtfTable, int>();
    private readonly Dictionary<string, UtfTable> tables = new Dictionary<string, UtfTable>(StringComparer.Ordinal);
    private readonly Dictionary<string, int> names = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly Dictionary<uint, int> ids = new Dictionary<uint, int>();
    private readonly HashSet<string> stack = new HashSet<string>(StringComparer.Ordinal);
    private readonly HashSet<string> limitations = new HashSet<string>(StringComparer.Ordinal);
    private readonly List<Part> parts = new List<Part>();
    private bool disposed;

    public GachaAcbCueSheet(byte[] metadata)
    {
        bytes = metadata ?? throw new ArgumentNullException(nameof(metadata));
        stream = new MemoryStream(bytes, false);
        try
        {
            header = new UtfTable(stream, 0);
            offsets.Add(header, 0);
            if (header.TableName != "Header" || header.Rows != 1)
                throw new InvalidDataException("ACB must have one Header row");
            UtfTable cues = Table("CueTable"), labels = Table("CueNameTable");
            for (int i = 0; i < cues.Rows; i++)
            {
                uint id = Value<uint>(cues, i, "CueId");
                if (ids.ContainsKey(id)) throw new InvalidDataException("duplicate ACB CueId " + id);
                ids.Add(id, i);
            }
            for (int i = 0; i < labels.Rows; i++)
            {
                string name = Value<string>(labels, i, "CueName");
                int row = Value<ushort>(labels, i, "CueIndex");
                if (row >= cues.Rows || string.IsNullOrEmpty(name) || names.ContainsKey(name))
                    throw new InvalidDataException("invalid/duplicate ACB cue name at row " + i);
                names.Add(name, row);
            }
        }
        catch { stream.Dispose(); throw; }
    }

    public string ResolveName(string selector)
    {
        CheckDisposed();
        if (selector == null) throw new ArgumentNullException(nameof(selector));
        // CutInSoundPlayer.PlaySe 0x4804140 uses int.TryParse and CRI CueId, NOT a padded name.
        if (uint.TryParse(selector, System.Globalization.NumberStyles.None,
            System.Globalization.CultureInfo.InvariantCulture, out uint id))
        {
            if (!ids.TryGetValue(id, out int row)) throw new InvalidDataException("ACB CueId not found: " + id);
            var label = names.FirstOrDefault(pair => pair.Value == row);
            if (label.Key == null) throw new InvalidDataException("ACB CueId has no cue name: " + id);
            return label.Key;
        }
        if (names.ContainsKey(selector)) return selector;
        string[] matches = names.Keys.Where(n => n.EndsWith("_" + selector, StringComparison.Ordinal)).ToArray();
        if (matches.Length != 1)
            throw new InvalidDataException($"cue '{selector}' is not exact/unambiguous ({matches.Length} suffix matches)");
        return matches[0];
    }

    public Plan Compile(string cueName)
    {
        CheckDisposed();
        if (!names.TryGetValue(cueName, out int row)) throw new InvalidDataException("ACB cue not found: " + cueName);
        parts.Clear(); stack.Clear(); limitations.Clear();
        var cue = Table("CueTable");
        float gain = Optional(header, 0, "AcbVolume", 1f);
        ValidGain(gain);
        Visit(Value<byte>(cue, row, "ReferenceType"), Value<ushort>(cue, row, "ReferenceIndex"), 0, gain);
        if (parts.Count == 0) throw new InvalidDataException("cue contains no playable waveform events");
        return new Plan
        {
            Name = cueName, CueId = Value<uint>(cue, row, "CueId"),
            AuthoredLengthMilliseconds = Value<uint>(cue, row, "Length"),
            Parts = parts.ToArray(), Limitations = limitations.OrderBy(s => s, StringComparer.Ordinal).ToArray()
        };
    }

    private void Visit(int type, int row, long start, float gain)
    {
        string key = type + ":" + row;
        if (stack.Count >= 64 || !stack.Add(key))
            throw new InvalidDataException("cyclic/excessively deep ACB reference " + key);
        try
        {
            switch (type)
            {
                case 1: Wave(row, start, gain); break;
                case 2:
                {
                    UtfTable synth = Table("SynthTable");
                    // cri_ware_unity.dll RVA 0x98810: synth Type 0 visits every reference.
                    if (Value<byte>(synth, row, "Type") != 0)
                        throw new NotSupportedException("non-polyphonic SynthTable row " + row);
                    CheckFeatures(synth, row);
                    gain = ReadParameters(synth, row, "SynthCommandTable", gain);
                    byte[] refs = Blob(synth, row, "ReferenceItems");
                    if (refs.Length % 4 != 0) throw new InvalidDataException("truncated synth references");
                    for (int n = 0; n < refs.Length; n += 4)
                    {
                        int childType = U16(refs, n);
                        if (childType == 0) break;
                        Visit(childType, U16(refs, n + 2), start, gain);
                    }
                    break;
                }
                case 3:
                {
                    UtfTable sequence = Table("SequenceTable");
                    int count = Value<ushort>(sequence, row, "NumTracks");
                    int sequenceType = Value<byte>(sequence, row, "Type");
                    // CriAtomEx.CueType: 0=Polyphonic, 1=Sequential. One-track sequential
                    // voice is unambiguous. Multi-track sequential is NOT concatenation.
                    if (sequenceType != 0 && !(sequenceType == 1 && count == 1))
                        throw new NotSupportedException($"sequence type {sequenceType} with {count} tracks is a selection program");
                    if (Number(sequence, row, "PlaybackRatio") != 100)
                        throw new NotSupportedException("conditional sequence PlaybackRatio");
                    CheckFeatures(sequence, row);
                    gain = ReadParameters(sequence, row, "SeqCommandTable", gain);
                    byte[] indices = Blob(sequence, row, "TrackIndex");
                    if (indices.Length != count * 2) throw new InvalidDataException("invalid sequence TrackIndex size");
                    for (int n = 0; n < count; n++) Track(U16(indices, n * 2), start, gain);
                    break;
                }
                default: throw new NotSupportedException("ACB reference type " + type);
            }
        }
        finally { stack.Remove(key); }
    }

    private void Track(int row, long start, float gain)
    {
        UtfTable track = Table("TrackTable");
        CheckFeatures(track, row);
        gain = ReadParameters(track, row, "TrackCommandTable", gain);
        int index = Value<ushort>(track, row, "EventIndex");
        if (index == ushort.MaxValue) return;
        byte[] commands = Blob(Table(HasTable("TrackEventTable") ? "TrackEventTable" : "CommandTable"), index, "Command");
        long time = start;
        foreach (var command in Commands(commands))
        {
            int offset = command.Offset;
            switch (command.Code)
            {
                case 0: Size(command, 0); return;
                case 2000: // note-on: ushort reference type/index, AcbNameLoader + CRI RVA 0x91284.
                    Size(command, 4);
                    Visit(U16(commands, offset), U16(commands, offset + 2), time, gain);
                    break;
                case 2001: // CRI RVA 0x91284 case 0x7D1: BE uint milliseconds * 1000.
                    Size(command, 4); time = checked(time + U32(commands, offset) * 1000L); break;
                case 2005: // Same native wait accumulator, signed BE microseconds (not a track selector).
                    Size(command, 2); time = checked(time + (short)U16(commands, offset)); break;
                case 997: // Native time advance/preroll, NOT delay: case 997 increases elapsed time.
                    Size(command, 6);
                    time = checked(time - U32(commands, offset) * 1000L - U16(commands, offset + 4));
                    break;
                case 999:
                    Size(command, 4); time = checked(time - U32(commands, offset) * 1000L); break;
                default: throw new NotSupportedException($"TrackEventTable[{index}] event {command.Code} has no decoded scheduler");
            }
        }
    }

    private void Wave(int row, long start, float gain)
    {
        if (parts.Count >= 4096) throw new InvalidDataException("ACB event expansion exceeds safety limit");
        UtfTable wave = Table("WaveformTable");
        byte streaming = Value<byte>(wave, row, "Streaming");
        if (streaming > 1) throw new NotSupportedException("prefetched/hybrid waveform " + row);
        bool memory = streaming == 0;
        bool legacy = wave.GetColumn("Id") >= 0;
        int id = Value<ushort>(wave, row, legacy ? "Id" : memory ? "MemoryAwbId" : "StreamAwbId");
        if (id == ushort.MaxValue) throw new InvalidDataException("missing AWB waveform ID");
        int port = memory || legacy ? 0 : Optional(wave, row, "StreamAwbPortNo", (ushort)0);
        if (port == ushort.MaxValue) port = 0;
        if (port != 0) throw new NotSupportedException("multi-port AWB waveform " + row);
        byte loop = Value<byte>(wave, row, "LoopFlag");
        if (loop > 2) throw new NotSupportedException("unknown waveform LoopFlag " + loop);
        var result = new Part
        {
            WaveformIndex = row, Id = id, Port = port, Memory = memory,
            SamplingRate = checked((int)Number(wave, row, "SamplingRate")),
            Channels = Value<byte>(wave, row, "NumChannels"), NumSamples = Value<uint>(wave, row, "NumSamples"),
            LoopFlag = loop, StartMicroseconds = start, Gain = gain
        };
        int extension = Optional(wave, row, "ExtensionData", ushort.MaxValue);
        // CRI RVA 0x43464 checks LoopFlag==2 and ExtensionData!=FFFF for authored loop info.
        if (loop == 2 && extension != ushort.MaxValue)
        {
            UtfTable bounds = Table("WaveformExtensionDataTable");
            result.LoopStart = Value<uint>(bounds, extension, "LoopStart");
            result.LoopEnd = Value<uint>(bounds, extension, "LoopEnd");
        }
        parts.Add(result);
    }

    private float ReadParameters(UtfTable table, int row, string commandTable, float parentGain)
    {
        int index = Optional(table, row, "CommandIndex", ushort.MaxValue);
        if (index == ushort.MaxValue) return parentGain;
        byte[] data = Blob(Table(HasTable(commandTable) ? commandTable : "CommandTable"), index, "Command");
        float localGain = 1f;
        foreach (var command in Commands(data))
        {
            int at = command.Offset;
            // cri_ware_unity.dll RVA 0x79790 is the native TLV parameter interpreter.
            switch (command.Code)
            {
                case 0: Size(command, 0); goto Done;
                case 146: // 0x92 => float parameter 0 (volume), unlike legacy 16-bit gains.
                    Size(command, 4);
                    localGain = Float(data, at); ValidGain(localGain); break;
                case 40: // 0x28 => release time/curve/strength, params 326/327/328.
                    if (command.Size != 3 && command.Size != 4) throw new InvalidDataException("invalid release envelope");
                    limitations.Add("ACB note-off release envelopes are not emulated by dry PCM playback.");
                    break;
                case 65: // category IDs, not a waveform command.
                    if (command.Size == 0 || command.Size % 4 != 0) throw new InvalidDataException("invalid category IDs");
                    limitations.Add("Native ACF category mixing/ducking is not emulated."); break;
                case 111: // StringValueTable bus reference + send level; no invented DSP replacement.
                    Size(command, 4);
                    limitations.Add("Native ACF bus sends/DSP are not emulated; this is dry cue playback."); break;
                case 79: Size(command, 5); limitations.Add("Native cue-limit arbitration is not emulated."); break;
                case 120: Size(command, 10); limitations.Add("Native cue retrigger interval is not emulated."); break;
                case 87: Size(command, 2); limitations.Add("Native voice-priority arbitration is not emulated."); break;
                default: throw new NotSupportedException($"{commandTable}[{index}] parameter {command.Code} is not decoded");
            }
        }
        Done:
        float gain = parentGain * localGain;
        ValidGain(gain);
        return gain;
    }

    private void CheckFeatures(UtfTable table, int row)
    {
        foreach (string field in new[] { "NumActionTracks", "NumInstPluginTracks", "NumMIDITracks", "NumWatchAction", "NumStopAction", "GlobalAisacNumRefs" })
            if (table.GetColumn(field) >= 0 && Number(table, row, field) != 0)
                throw new NotSupportedException(table.TableName + "." + field);
        if (table.GetColumn("LocalAisacs") >= 0 && Blob(table, row, "LocalAisacs").Length != 0)
            throw new NotSupportedException(table.TableName + " local AISAC modulation");
        if (Optional(table, row, "ParameterPallet", ushort.MaxValue) != ushort.MaxValue)
            throw new NotSupportedException(table.TableName + " parameter pallet");
    }

    private long Number(UtfTable t, int row, string name)
    {
        int c = t.GetColumn(name);
        if (c < 0) throw new InvalidDataException("missing numeric column " + name);
        switch (t.Schema[c].Type)
        {
            case ColumnType.Byte: return Value<byte>(t, row, name);
            case ColumnType.UInt16: return Value<ushort>(t, row, name);
            case ColumnType.UInt32: return Value<uint>(t, row, name);
            default: throw new InvalidDataException("unexpected numeric column " + name);
        }
    }

    private struct Command { public int Code, Size, Offset; }
    private static IEnumerable<Command> Commands(byte[] bytes)
    {
        int pos = 0;
        while (pos < bytes.Length)
        {
            if (bytes.Length - pos < 3) throw new InvalidDataException("truncated ACB TLV header");
            int size = bytes[pos + 2];
            if (size > bytes.Length - pos - 3) throw new InvalidDataException("truncated ACB TLV payload");
            yield return new Command { Code = U16(bytes, pos), Size = size, Offset = pos + 3 };
            pos += 3 + size;
        }
    }
    private static void Size(Command c, int expected)
    {
        if (c.Size != expected) throw new InvalidDataException($"ACB command {c.Code} size {c.Size}, expected {expected}");
    }
    private static int U16(byte[] b, int p) => (b[p] << 8) | b[p + 1];
    private static uint U32(byte[] b, int p) => ((uint)U16(b, p) << 16) | (uint)U16(b, p + 2);
    private static float Float(byte[] b, int p) => BitConverter.ToSingle(BitConverter.GetBytes(U32(b, p)), 0);
    private static void ValidGain(float v)
    {
        if (float.IsNaN(v) || float.IsInfinity(v) || v < 0) throw new InvalidDataException("invalid ACB gain");
    }
    private T Optional<T>(UtfTable t, int r, string c, T fallback) => t.GetColumn(c) < 0 ? fallback : Value<T>(t, r, c);
    private T Value<T>(UtfTable t, int row, string name)
    {
        int c = t.GetColumn(name);
        if (row < 0 || row >= t.Rows || c < 0) throw new InvalidDataException($"missing {t.TableName}[{row}].{name}");
        // UTF name-only storage is typed zero, not absent data. Shared UtfTable.Query omits it.
        if (t.Schema[c].Flag == ColumnFlag.Name)
        {
            if (typeof(T) == typeof(string)) return (T)(object)string.Empty;
            return default;
        }
        if (typeof(T) == typeof(float) && t.Schema[c].Type == ColumnType.Float)
        {
            // Shared UtfTable.Query<T> compares Single to enum Float and rejects it. Read the
            // same BE IEEE754 field using the actual UTF storage and offsets, not reflection.
            int basis = offsets[t];
            long position = t.Schema[c].Flag.HasFlag(ColumnFlag.Default)
                ? basis + 32L + t.Schema[c].Offset
                : basis + 8L + U16(bytes, basis + 10) + (long)row * U16(bytes, basis + 26) + t.Schema[c].Offset;
            if (position < 0 || position + 4 > bytes.Length) throw new InvalidDataException("UTF float outside file");
            return (T)(object)Float(bytes, (int)position);
        }
        if (!t.Query(row, c, out T value)) throw new InvalidDataException($"bad type for {t.TableName}[{row}].{name}");
        return value;
    }
    private bool HasTable(string name) => header.GetColumn(name) >= 0 && Value<VLData>(header, 0, name).Size != 0;
    private UtfTable Table(string name)
    {
        if (tables.TryGetValue(name, out var table)) return table;
        VLData data = Value<VLData>(header, 0, name);
        Bounds(data);
        if (data.Size == 0) throw new InvalidDataException("empty ACB " + name);
        table = new UtfTable(stream, data.Offset);
        tables.Add(name, table);
        offsets.Add(table, checked((int)data.Offset));
        return table;
    }
    private byte[] Blob(UtfTable t, int row, string column)
    {
        VLData data = Value<VLData>(t, row, column);
        Bounds(data);
        var result = new byte[checked((int)data.Size)];
        Buffer.BlockCopy(bytes, checked((int)data.Offset), result, 0, result.Length);
        return result;
    }
    private void Bounds(VLData data)
    {
        if ((long)data.Offset + data.Size > bytes.Length) throw new InvalidDataException("ACB data outside file bounds");
    }

    /// <summary>Mix scheduled occurrences only. No normalization, resampling or unrelated AWB waves.</summary>
    public static Pcm Mix(Plan plan, IReadOnlyList<Pcm> waves)
    {
        if (plan == null || waves == null || plan.Parts.Count == 0 || plan.Parts.Count != waves.Count)
            throw new ArgumentException("one decoded PCM buffer per scheduled occurrence is required");
        if (waves[0] == null) throw new InvalidDataException("missing decoded waveform");
        int channels = waves[0].Channels, rate = waves[0].SamplingRate;
        if (channels <= 0 || rate <= 0) throw new InvalidDataException("invalid PCM format");
        long frames = 0;
        bool loop = false;
        long loopStart = 0, loopEnd = 0;
        for (int i = 0; i < waves.Count; i++)
        {
            Part part = plan.Parts[i]; Pcm wave = waves[i];
            if (wave == null || wave.Channels != channels || wave.SamplingRate != rate || wave.Samples == null || wave.Samples.Length % channels != 0)
                throw new NotSupportedException("compound cue requires matching PCM formats (resampling is not emulated)");
            if (part.NumSamples != wave.Frames || part.Channels != channels || part.SamplingRate != rate)
                throw new InvalidDataException("decoded PCM does not match authored WaveformTable dimensions");
            long start = checked(part.StartMicroseconds * rate) / 1000000;
            frames = Math.Max(frames, checked(start + wave.Frames));
            bool looping = part.LoopFlag == 2 || (part.LoopFlag == 0 && wave.Loop);
            if (!looping) continue;
            if (waves.Count != 1 || start != 0) throw new NotSupportedException("compound/delayed looping cue requires a native loop scheduler");
            loop = true;
            loopStart = part.LoopStart >= 0 ? part.LoopStart : wave.Loop ? wave.LoopStart : 0;
            loopEnd = part.LoopEnd >= 0 ? part.LoopEnd : wave.Loop ? wave.LoopEnd : wave.Frames;
            if (loopStart < 0 || loopEnd <= loopStart || loopEnd > wave.Frames)
                throw new InvalidDataException("invalid authored PCM loop boundaries");
        }
        if (frames <= 0 || frames > int.MaxValue / channels) throw new InvalidDataException("mixed PCM length is out of bounds");
        var samples = new float[checked((int)frames * channels)];
        for (int i = 0; i < waves.Count; i++)
        {
            Part part = plan.Parts[i]; Pcm wave = waves[i];
            ValidGain(part.Gain);
            long start = checked(part.StartMicroseconds * rate) / 1000000;
            int sourceFrame = checked((int)Math.Min(wave.Frames, Math.Max(0L, -start)));
            int destFrame = checked((int)Math.Max(0L, start));
            for (int source = sourceFrame * channels, dest = destFrame * channels; source < wave.Samples.Length; source++, dest++)
                samples[dest] += wave.Samples[source] * part.Gain;
        }
        return new Pcm { Samples = samples, Channels = channels, SamplingRate = rate, Loop = loop, LoopStart = loopStart, LoopEnd = loopEnd };
    }

    public void Dispose() { if (disposed) return; stream.Dispose(); disposed = true; }
    private void CheckDisposed() { if (disposed) throw new ObjectDisposedException(nameof(GachaAcbCueSheet)); }
}
