using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;

namespace Gallop.Live
{
    /// <summary>Native ordinary music starts CueId0 (October0x48FDEF0), not all waves.
    /// This bounded reference walker keeps authored track order, note times and gain.
    /// Unimplemented selection/modulation programs are explicit readiness blockers.</summary>
    public sealed class LiveNativeRosterCueProgram
    {
        public sealed class Note
        {
            public int WaveformIndex { get; }
            public long StartMicroseconds { get; }
            public float Gain { get; }
            public float PanDegrees { get; }
            public string SelectorLabel { get; }
            public IReadOnlyList<LiveNativeRosterAudioGraph> VolumeGraphs { get; }
            public LiveNativeRosterBeatGrid BeatGrid { get; }
            public LiveNativeRosterAudioEnvelope Attack { get; }
            public LiveNativeRosterAudioEnvelope Release { get; }
            public bool ForceNoLoop { get; }
            internal Note(int wave, long start, float gain, string selector, IEnumerable<LiveNativeRosterAudioGraph> graphs,
                LiveNativeRosterBeatGrid beatGrid, LiveNativeRosterAudioEnvelope attack, LiveNativeRosterAudioEnvelope release, bool forceNoLoop, float panDegrees)
            { WaveformIndex = wave; StartMicroseconds = start; Gain = gain; PanDegrees = panDegrees; SelectorLabel = selector; BeatGrid = beatGrid;
                Attack = attack; Release = release; ForceNoLoop = forceNoLoop; VolumeGraphs = Array.AsReadOnly(graphs.ToArray()); }
            public float GainAtMilliseconds(float milliseconds)
            {
                float value = Gain;
                if (Attack != null) value *= Attack.AttackAt(milliseconds - StartMicroseconds / 1000f);
                foreach (var graph in VolumeGraphs) value *= graph.Sample(milliseconds);
                return value;
            }
        }
        public int CueId { get; }
        public IReadOnlyList<Note> Notes { get; }
        public IReadOnlyList<string> Issues { get; }
        public bool IsSupported => Issues.Count == 0;
        public bool UsesSelector { get; }
        public LiveNativeRosterAudioContext Context { get; }
        LiveNativeRosterCueProgram(int cueId, List<Note> notes, List<string> issues, LiveNativeRosterAudioContext context)
        {
            CueId = cueId; Notes = notes.AsReadOnly(); Issues = issues.Distinct(StringComparer.Ordinal).ToList().AsReadOnly();
            UsesSelector = notes.Any(note => note.SelectorLabel != null); Context = context;
        }
        public static LiveNativeRosterCueProgram Read(byte[] metadata, LiveNativeRosterAudioContext context = null, int cueId = 0)
        {
            if (metadata == null) throw new ArgumentNullException(nameof(metadata));
            if (cueId < 0) throw new ArgumentOutOfRangeException(nameof(cueId));
            using (var stream = new MemoryStream(metadata, false)) return new Reader(metadata, stream, context, cueId).Read();
        }
        sealed class Reader
        {
            readonly byte[] bytes;
            readonly MemoryStream stream;
            readonly UtfTable header;
            readonly Dictionary<string, UtfTable> tables = new Dictionary<string, UtfTable>(StringComparer.Ordinal);
            readonly Dictionary<UtfTable, uint> offsets = new Dictionary<UtfTable, uint>();
            readonly List<Note> notes = new List<Note>();
            readonly List<string> issues = new List<string>();
            readonly HashSet<string> stack = new HashSet<string>(StringComparer.Ordinal);
            readonly LiveNativeRosterAudioContext context;
            LiveNativeRosterBeatGrid currentBeatGrid;
            LiveNativeRosterAudioEnvelope currentAttack, currentRelease;
            bool currentForceNoLoop;
            float currentPanDegrees;
            readonly int cueId;
            public Reader(byte[] bytes, MemoryStream stream, LiveNativeRosterAudioContext context, int cueId)
            { this.bytes = bytes; this.stream = stream; this.context = context; this.cueId = cueId;
                header = new UtfTable(stream, 0); offsets.Add(header, 0); }
            T V<T>(UtfTable t, int row, string name) => LiveNativeRosterSoundBank.Value<T>(t, row, name);
            T Optional<T>(UtfTable t, int row, string name, T absent) => t.GetColumn(name) < 0 ? absent : V<T>(t, row, name);
            VLData Blob(UtfTable t, int row, string name)
            {
                var value = V<VLData>(t, row, name);
                if ((long)value.Offset + value.Size > bytes.Length) throw new InvalidDataException("Cue reference outside ACB: " + name);
                return value;
            }
            UtfTable Table(string name, bool optional = false)
            {
                if (tables.TryGetValue(name, out var value)) return value;
                if (header.GetColumn(name) < 0) { if (optional) return null; throw new InvalidDataException("Missing ACB " + name); }
                var data = Blob(header, 0, name);
                if (data.Size == 0) { if (optional) return null; throw new InvalidDataException("Empty ACB " + name); }
                value = new UtfTable(stream, data.Offset); tables.Add(name, value); offsets.Add(value, data.Offset); return value;
            }
            public LiveNativeRosterCueProgram Read()
            {
                var cues = Table("CueTable");
                var matches = Enumerable.Range(0, checked((int)cues.Rows)).Where(row => V<uint>(cues, row, "CueId") == cueId).ToArray();
                if (matches.Length != 1) throw new InvalidDataException("Native CueId " + cueId + " is absent or ambiguous.");
                float gain = Float(header, 0, "AcbVolume", 1);
                if (float.IsNaN(gain) || float.IsInfinity(gain) || gain < 0) throw new InvalidDataException("Invalid Header.AcbVolume.");
                Visit(V<byte>(cues, matches[0], "ReferenceType"), V<ushort>(cues, matches[0], "ReferenceIndex"), 0, gain, null,
                    Array.Empty<LiveNativeRosterAudioGraph>());
                return new LiveNativeRosterCueProgram(cueId, notes, issues, context);
            }
            void Features(UtfTable t, int row)
            {
                foreach (string name in new[] { "NumActionTracks", "NumInstPluginTracks", "NumMIDITracks", "NumWatchAction", "NumStopAction", "GlobalAisacNumRefs" })
                    if (t.GetColumn(name) >= 0 && Number(t, row, name) != 0) issues.Add(t.TableName + "." + name + " requires its native scheduler.");
                if (Optional(t, row, "ParameterPallet", ushort.MaxValue) != ushort.MaxValue)
                    issues.Add(t.TableName + " uses an unresolved parameter pallet.");
            }
            IReadOnlyList<LiveNativeRosterAudioGraph> LocalGraphs(UtfTable owner, int row,
                IReadOnlyList<LiveNativeRosterAudioGraph> inherited, ref float gain)
            {
                if (owner.GetColumn("LocalAisacs") < 0) return inherited;
                var references = Blob(owner, row, "LocalAisacs");
                if (references.Size == 0) return inherited;
                if ((references.Size & 1) != 0) throw new InvalidDataException("Truncated local AISAC index list.");
                var result = new List<LiveNativeRosterAudioGraph>(inherited);
                var aisacs = Table("AisacTable");
                uint version = Number(header, 0, "Version");
                for (uint at = references.Offset; at < references.Offset + references.Size; at += 2)
                {
                    int index = U16(at);
                    var graphIds = Blob(aisacs, index, "GraphIndexes");
                    // Several native banks retain an attached AISAC with zero graph count.
                    // Native loops graphCount; no graph means no modulation, not a blocker.
                    if (graphIds.Size == 0) continue;
                    if ((graphIds.Size & 1) != 0) throw new InvalidDataException("Truncated AISAC graph list.");
                    int controlType = aisacs.GetColumn("ControlType") < 0 ? -1 : V<byte>(aisacs, index, "ControlType");
                    int type = V<byte>(aisacs, index, "Type");
                    // Manual AISACs without a supplied runtime value use the ACB's explicit
                    // DefaultControl, never elapsed time. 1156 vocals attach these on SequenceTable.
                    bool manual = type == 0 && controlType == 1 && Optional(aisacs, index, "DefaultControlFlag", (byte)0) == 1;
                    if ((!manual && (type != 1 || controlType != 2)) || Float(aisacs, index, "RandomRange", 0) != 0
                        || V<ushort>(aisacs, index, "AutoModulationIndex") != ushort.MaxValue)
                    { issues.Add("Local AISAC control/type requires explicit native control context."); continue; }
                    float control = manual ? Float(aisacs, index, "DefaultControl", float.NaN) : 0;
                    if (!(control >= 0 && control <= 1)) throw new InvalidDataException("Invalid AISAC default control.");
                    var table = Table("GraphTable");
                    for (uint graphAt = graphIds.Offset; graphAt < graphIds.Offset + graphIds.Size; graphAt += 2)
                    {
                        int graphId = U16(graphAt), graphType = checked((int)Number(table, graphId, "Type"));
                        // CriAtomExAcf.AisacGraphType: volume=1, pan3dAngel=15.
                        if (graphType != 1 && !(manual && graphType == 15))
                        { issues.Add("Unsupported native AISAC graph target " + graphType + "."); continue; }
                        var graph = LiveNativeRosterAudioGraph.Read(graphType, version,
                            Bytes(Blob(table, graphId, "Controls")), Bytes(Blob(table, graphId, "Destinations")),
                            Bytes(Blob(table, graphId, "Curve")));
                        if (!manual) result.Add(graph);
                        else if (graphType == 15) currentPanDegrees += graph.Sample(control);
                        else gain *= graph.Sample(control);
                        if (gain < 0 || float.IsNaN(gain) || float.IsInfinity(gain) || Math.Abs(currentPanDegrees) > 180)
                            throw new InvalidDataException("Invalid AISAC gain or angle.");
                    }
                }
                return result.AsReadOnly();
            }
            byte[] Bytes(VLData data)
            {
                var result = new byte[data.Size];
                Buffer.BlockCopy(bytes, checked((int)data.Offset), result, 0, result.Length);
                return result;
            }

            void Visit(int type, int row, long time, float gain, string selector, IReadOnlyList<LiveNativeRosterAudioGraph> graphs)
            {
                string key = type + ":" + row;
                if (stack.Count >= 64 || !stack.Add(key)) throw new InvalidDataException("Cyclic/deep native cue graph.");
                var inheritedAttack = currentAttack;
                var inheritedRelease = currentRelease;
                var inheritedBeat = currentBeatGrid;
                bool inheritedForceNoLoop = currentForceNoLoop;
                float inheritedPan = currentPanDegrees;
                try
                {
                    if (type == 1)
                    {
                        var waves = Table("WaveformTable");
                        if (row < 0 || row >= waves.Rows) throw new InvalidDataException("Invalid cue waveform index.");
                        if (!currentForceNoLoop && waves.GetColumn("LoopFlag") >= 0 && V<byte>(waves, row, "LoopFlag") != 1)
                            issues.Add("Waveform loop scheduling requires the native loop consumer.");
                        if (notes.Count >= 4096) throw new InvalidDataException("Cue expansion budget exceeded.");
                        notes.Add(new Note(row, time, gain, selector, graphs, currentBeatGrid, currentAttack, currentRelease, currentForceNoLoop, currentPanDegrees)); return;
                    }
                    if (type == 2)
                    {
                        var synth = Table("SynthTable"); Features(synth, row);
                        graphs = LocalGraphs(synth, row, graphs, ref gain);
                        if (V<byte>(synth, row, "Type") != 0) issues.Add("Synth selection program is unresolved.");
                        gain *= Parameters(synth, row, "SynthCommandTable", ref selector);
                        var refs = Blob(synth, row, "ReferenceItems");
                        if (refs.Size % 4 != 0) throw new InvalidDataException("Truncated native synth references.");
                        for (uint at = refs.Offset; at < refs.Offset + refs.Size; at += 4)
                        {
                            int child = U16(at);
                            if (child == 0) break;
                            Visit(child, U16(at + 2), time, gain, selector, graphs);
                        }
                        return;
                    }
                    if (type != 3) { issues.Add("Cue reference type " + type + " has no decoded consumer."); return; }
                    var sequence = Table("SequenceTable"); Features(sequence, row);
                    graphs = LocalGraphs(sequence, row, graphs, ref gain);
                    int count = V<ushort>(sequence, row, "NumTracks"), mode = V<byte>(sequence, row, "Type");
                    if (mode != 0 && !(mode == 1 && count <= 1) && mode != 8)
                        issues.Add("Sequence type " + mode + " requires native selection/timing.");
                    if (Number(sequence, row, "PlaybackRatio") != 100) issues.Add("Conditional sequence PlaybackRatio is unresolved.");
                    gain *= Parameters(sequence, row, "SeqCommandTable", ref selector);
                    var tracks = Blob(sequence, row, "TrackIndex");
                    if (tracks.Size != count * 2) throw new InvalidDataException("Native TrackIndex size mismatch.");
                    for (int i = 0; i < count; i++) Track(U16(tracks.Offset + (uint)(2 * i)), time, gain, selector, graphs);
                }
                finally
                {
                    stack.Remove(key); currentAttack = inheritedAttack; currentRelease = inheritedRelease; currentBeatGrid = inheritedBeat;
                    currentForceNoLoop = inheritedForceNoLoop; currentPanDegrees = inheritedPan;
                }
            }
            void Track(int row, long time, float gain, string selector, IReadOnlyList<LiveNativeRosterAudioGraph> graphs)
            {
                var inheritedBeatGrid = currentBeatGrid;
                var inheritedAttack = currentAttack;
                var inheritedRelease = currentRelease;
                bool inheritedForceNoLoop = currentForceNoLoop;
                float inheritedPan = currentPanDegrees;
                try
                {
                    var tracks = Table("TrackTable"); Features(tracks, row);
                    graphs = LocalGraphs(tracks, row, graphs, ref gain);
                    gain *= Parameters(tracks, row, "TrackCommandTable", ref selector);
                    int eventId = V<ushort>(tracks, row, "EventIndex");
                    if (eventId == ushort.MaxValue) return;
                    var events = Table("TrackEventTable", true) ?? Table("CommandTable");
                    foreach (var command in Commands(Blob(events, eventId, "Command")))
                    {
                        uint at = command.Offset;
                        switch (command.Code)
                        {
                            case 0: Size(command, 0); return;
                            case 2000: Size(command, 4); Visit(U16(at), U16(at + 2), time, gain, selector, graphs); break;
                            // Same CRI TLV semantics already used by GachaAcbCueSheet; no wave ordinal guessing.
                            case 2001: Size(command, 4); time = checked(time + U32(at) * 1000L); break;
                            case 2005: Size(command, 2); time = checked(time + (short)U16(at)); break;
                            case 997: Size(command, 6); time = checked(time - U32(at) * 1000L - U16(at + 4)); break;
                            case 999: Size(command, 4); time = checked(time - U32(at) * 1000L); break;
                            default: issues.Add("Track event " + command.Code + " has no decoded scheduler."); break;
                        }
                    }
                }
                finally { currentBeatGrid = inheritedBeatGrid; currentAttack = inheritedAttack; currentRelease = inheritedRelease;
                    currentForceNoLoop = inheritedForceNoLoop; currentPanDegrees = inheritedPan; }
            }
            float Parameters(UtfTable table, int row, string commandName, ref string selector)
            {
                int index = Optional(table, row, "CommandIndex", ushort.MaxValue);
                if (index == ushort.MaxValue) return 1;
                float gain = 1;
                var commands = Table(commandName, true) ?? Table("CommandTable");
                foreach (var command in Commands(Blob(commands, index, "Command")))
                {
                    uint at = command.Offset;
                    switch (command.Code)
                    {
                        case 0: Size(command, 0); return gain;
                        case 146: Size(command, 4); gain = BitConverter.ToSingle(BitConverter.GetBytes(U32(at)), 0); break;
                        case 100:
                            Size(command, 4);
                            var strings = Table("StringValueTable");
                            string name = V<string>(strings, U16(at), "StringValue");
                            selector = V<string>(strings, U16(at + 2), "StringValue");
                            if (name != "BGM_Selector") issues.Add("Unknown native selector " + name + ".");
                            else if (context == null || !context.SelectorLabels.Contains(selector))
                                issues.Add("Exact ACF BGM_Selector context is required for label " + selector + ".");
                            break;
                        case 36:
                        case 40:
                            if (command.Size != 4)
                            { issues.Add("Legacy envelope command without explicit curve/strength requires native default context."); break; }
                            var envelope = new LiveNativeRosterAudioEnvelope(U16(at), bytes[at + 2], bytes[at + 3] * 0.01f);
                            if (command.Code == 36) currentAttack = envelope; else currentRelease = envelope;
                            break;
                        case 117:
                            Size(command, 1);
                            //0x7B8D6: payload1 sets parameter0x15D=0. Exact exported
                            //criAtomExPlayer_LimitLoopCount0x1B2F8 uses the SAME parameter.
                            if (bytes[at] == 1) currentForceNoLoop = true;
                            break;
                        case 136:
                            Size(command, 12);
                            float bpm = BitConverter.ToSingle(BitConverter.GetBytes(U32(at)), 0);
                            long offset = unchecked((long)(((ulong)U32(at + 4) << 32) | U32(at + 8)));
                            currentBeatGrid = new LiveNativeRosterBeatGrid(bpm, offset);
                            break;
                        // ACF routing/category/priority do not select waveform content. Existing
                        // viewer mixer remains responsible; this interpreter does not fake DSP.
                        case 65:
                            if (command.Size == 0 || command.Size % 4 != 0) throw new InvalidDataException("Invalid native category parameter.");
                            break;
                        case 79: Size(command, 5); break;
                        case 87: Size(command, 2); break;
                        case 111: Size(command, 4); break;
                        case 113: Size(command, 4); break;
                        default: issues.Add("ACB parameter " + command.Code + " needs a native consumer."); break;
                    }
                }
                if (float.IsNaN(gain) || float.IsInfinity(gain) || gain < 0) throw new InvalidDataException("Invalid authored audio gain.");
                return gain;
            }
            struct Command { public int Code, Size; public uint Offset; }
            IEnumerable<Command> Commands(VLData data)
            {
                uint position = data.Offset, end = data.Offset + data.Size;
                while (position < end)
                {
                    if (end - position < 3) throw new InvalidDataException("Truncated ACB command header.");
                    int size = bytes[position + 2];
                    if (end - position - 3 < size) throw new InvalidDataException("Truncated ACB command payload.");
                    yield return new Command { Code = U16(position), Size = size, Offset = position + 3 };
                    position += (uint)(size + 3);
                }
            }
            static void Size(Command command, int size) { if (command.Size != size) throw new InvalidDataException("Invalid native audio command size."); }
            int U16(uint at) => (bytes[at] << 8) | bytes[at + 1];
            uint U32(uint at) => ((uint)U16(at) << 16) | (uint)U16(at + 2);
            uint Number(UtfTable table, int row, string name)
            {
                var type = table.Schema[table.GetColumn(name)].Type;
                if (type == ColumnType.Byte) return V<byte>(table, row, name);
                if (type == ColumnType.UInt16) return V<ushort>(table, row, name);
                return V<uint>(table, row, name);
            }
            float Float(UtfTable table, int row, string name, float fallback)
            {
                int column = table.GetColumn(name);
                if (column < 0) return fallback;
                if (table.Schema[column].Flag == ColumnFlag.Name) return 0;
                // Shared UtfTable compares Single to enum Float; use its actual BE storage.
                long baseOffset = offsets[table];
                uint at = table.Schema[column].Flag.HasFlag(ColumnFlag.Default)
                    ? (uint)(baseOffset + 32 + table.Schema[column].Offset)
                    : (uint)(baseOffset + 8 + U16((uint)(baseOffset + 10)) + row * U16((uint)(baseOffset + 26)) + table.Schema[column].Offset);
                return BitConverter.ToSingle(BitConverter.GetBytes(U32(at)), 0);
            }
        }
    }
}
