using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Gallop.Live
{
    // _dump_oct/artifacts/dump.cs, Master3dLive.LiveSettings.DataType (TDI 28182).
    public enum LiveSettingKind
    {
        Cutt = 0, Bg = 1, Delay = 2, Camera = 3, UVMovie = 4,
        MirrorScanLightMaterial = 5, OP = 6, ED = 7, OptionOP = 8, OptionED = 9,
        AudienceAnimation = 10, ProjectorTexture = 11, DressChangePosition = 12,
        CharacterExpansion = 13, ExtraResource = 14, MusicResource = 15,
        CyalumeOverride = 16, OkeSwap = 17, ExtraData = 18, CharaHeadSwap = 19,
        LiveVariation = 20, MiniChara = 21, ScreenMode = 22,
        SheetVariationByPositionChara = 23, PrePlayLive = 24
    }

    /// <summary>Lossless tokenized row and native parameter projection. Unknown kinds and invalid
    /// row keys remain present but have no invented native projection. Collections are copied.</summary>
    public sealed class LiveSettingRow
    {
        public int LineNumber { get; }
        public int? Id { get; }
        public int? TypeValue { get; }
        public LiveSettingKind? Kind { get; }
        public bool HasValidKey => Id.HasValue && TypeValue.HasValue;
        public IReadOnlyList<string> Columns { get; }
        public IReadOnlyList<string> Parameters { get; }
        public IReadOnlyList<string> NativeStrings { get; }
        public IReadOnlyList<int> NativeIntegers { get; }
        public int NativeReadParameterCount { get; }
        // Misleading native name: LoadLiveSettings assigns colum.Count INCLUDING id and type.
        public int NativeParamCount => Columns.Count;

        internal LiveSettingRow(LiveCsvRecord record)
        {
            LineNumber = record.LineNumber;
            Columns = LiveSettingsParser.Freeze(record.Fields);
            Parameters = LiveSettingsParser.Freeze(record.Fields.Skip(2));
            int value;
            if (record.Fields.Count > 0 && LiveSettingsParser.TryInt(record.Fields[0], out value)) Id = value;
            if (record.Fields.Count > 1 && LiveSettingsParser.TryInt(record.Fields[1], out value)) TypeValue = value;
            if (HasValidKey && TypeValue.Value >= 0 && TypeValue.Value <= (int)LiveSettingKind.PrePlayLive)
                Kind = (LiveSettingKind)TypeValue.Value;
            if (!Kind.HasValue)
            {
                NativeStrings = LiveSettingsParser.Freeze(new string[0]);
                NativeIntegers = LiveSettingsParser.Freeze(new int[0]);
                return;
            }
            NativeReadParameterCount = LiveSettingsParser.NativeParameterCount(Kind.Value);
            var strings = new string[LiveSettingsParser.NativeParameterCapacity];
            var integers = new int[LiveSettingsParser.NativeParameterCapacity];
            for (int i = 0; i < NativeReadParameterCount; i++)
            {
                strings[i] = i < Parameters.Count ? Parameters[i] : string.Empty;
                integers[i] = Kind == LiveSettingKind.MiniChara ? -1 : 0;
                // TryParse(out) sets ZERO on an existing blank/invalid cell. Only a MISSING
                // MiniChara column retains -1; do not coalesce these cases.
                if (i < Parameters.Count) LiveSettingsParser.TryInt(Parameters[i], out integers[i]);
            }
            NativeStrings = LiveSettingsParser.Freeze(strings);
            NativeIntegers = LiveSettingsParser.Freeze(integers);
        }
        public string String(int parameterIndex) => NativeStrings[parameterIndex];
        public int Integer(int parameterIndex) => NativeIntegers[parameterIndex];
    }

    public sealed class LiveBackgroundSetting
    {
        public LiveSettingRow Row { get; }
        public int Id => Row.Integer(0);
        public int Variation => Row.Integer(1);
        internal LiveBackgroundSetting(LiveSettingRow row) { Row = row; }
    }

    public sealed class LiveTimingSetting
    {
        public LiveSettingRow Row { get; }
        public int DelayTime => Row.Integer(0);
        public int PlayStartFrame => Row.Integer(1);
        public int PlayEndFrame => Row.Integer(2);
        public int PlayEndFadeColor => Row.Integer(3);
        public int PlayEndFadeStartFrame => Row.Integer(4);
        public int PlayEndFadeFrameCount => Row.Integer(5);
        internal LiveTimingSetting(LiveSettingRow row) { Row = row; }
    }

    public sealed class LiveMusicResourceSetting
    {
        public LiveSettingRow Row { get; }
        public int MusicResourceId => Row.Integer(0);
        // MODE, not song id: 0 = none, 1 = common voice, 2 = commentary.
        public int VoiceResourceMode => Row.Integer(1);
        public int TargetSheetVariationId => Row.Integer(2);
        public bool HasSheetCondition => TargetSheetVariationId != 0;
        internal LiveMusicResourceSetting(LiveSettingRow row) { Row = row; }
    }

    public sealed class LiveOkeSwapSetting
    {
        public LiveSettingRow Row { get; }
        public int Variation => Row.Integer(0);
        public int TargetVariation => Row.Integer(1);
        public int Condition => Row.Integer(2);
        public IReadOnlyList<int> CharacterConditions { get; }
        public bool FitsNativeArray => Row.NativeParamCount <= LiveSettingsParser.NativeParameterCapacity - 3;
        internal LiveOkeSwapSetting(LiveSettingRow row)
        {
            Row = row;
            // WindowsApp ctor 0x49A0FE0 copies ParamCount values starting at index 3, including
            // zero padding; current ctor has the same loop at 0x4D8A620. Flag overflow shapes.
            CharacterConditions = LiveSettingsParser.Freeze(row.NativeIntegers.Skip(3).Take(row.NativeParamCount));
        }
    }

    public sealed class LiveVariationSetting
    {
        public LiveSettingRow Row { get; }
        public int DefaultPattern => Row.Integer(0);
        public int RangeMin => Row.Integer(1);
        public int RangeMax => Row.Integer(2);
        public bool UseCharacterTable => Row.Integer(3) > 0;
        public int OkePattern => Row.Integer(4);
        internal LiveVariationSetting(LiveSettingRow row) { Row = row; }
    }

    public sealed class LiveSheetVariationSetting
    {
        public LiveSettingRow Row { get; }
        public int PositionId => Row.Integer(0); // ONE-based.
        public int CharacterId => Row.Integer(1);
        public int SheetVariationId => Row.Integer(2);
        internal LiveSheetVariationSetting(LiveSettingRow row) { Row = row; }
    }

    /// <summary>Data only, not a runtime import. Scalars use native last-write wins; lists preserve
    /// authored order. Id never sorts rows. Unsupported and future kinds remain in Rows.</summary>
    public sealed class LiveSettingsData
    {
        public string SourceName { get; }
        public IReadOnlyList<string> Header { get; }
        public IReadOnlyList<LiveSettingRow> Rows { get; }
        public LiveSettingRow CuttRow { get; }
        public string CuttName => CuttRow == null ? string.Empty : CuttRow.String(0);
        public LiveBackgroundSetting Background { get; }
        public LiveTimingSetting Timing { get; }
        public LiveSettingRow CameraRow { get; }
        public string CameraName => CameraRow == null ? string.Empty : CameraRow.String(0);
        public LiveSettingRow ExtraResourceRow { get; }
        public int ExtraResourceId => ExtraResourceRow == null ? 0 : ExtraResourceRow.Integer(0);
        public LiveVariationSetting Variation { get; }
        public LiveSettingRow PrePlayRow { get; }
        public int PrePlayMusicId => PrePlayRow == null ? 0 : PrePlayRow.Integer(0);
        public int ScreenMode { get; }
        public bool UseLipSyncPattern { get; }
        public IReadOnlyList<LiveMusicResourceSetting> MusicResources { get; }
        public IReadOnlyList<LiveOkeSwapSetting> OkeSwaps { get; }
        public IReadOnlyList<LiveSheetVariationSetting> SheetVariations { get; }
        public IReadOnlyList<LiveOverrideEvaluator.CyalumeOverride> CyalumeOverrides { get; }
        public IReadOnlyList<LiveOverrideEvaluator.UvMovie> UvMovies { get; }
        public IReadOnlyList<LiveOverrideEvaluator.MiniChara> MiniCharas { get; }

        internal LiveSettingsData(string sourceName, IReadOnlyList<string> header, IEnumerable<LiveSettingRow> rows)
        {
            SourceName = sourceName;
            Header = LiveSettingsParser.Freeze(header);
            Rows = LiveSettingsParser.Freeze(rows);
            CuttRow = Last(LiveSettingKind.Cutt);
            var bg = Last(LiveSettingKind.Bg);
            if (bg != null) Background = new LiveBackgroundSetting(bg);
            var timing = Last(LiveSettingKind.Delay);
            if (timing != null) Timing = new LiveTimingSetting(timing);
            CameraRow = Last(LiveSettingKind.Camera);
            ExtraResourceRow = Last(LiveSettingKind.ExtraResource);
            var variation = Last(LiveSettingKind.LiveVariation);
            if (variation != null) Variation = new LiveVariationSetting(variation);
            PrePlayRow = Last(LiveSettingKind.PrePlayLive);
            var screen = Last(LiveSettingKind.ScreenMode);
            ScreenMode = screen == null ? 0 : screen.Integer(0);
            var extra = Last(LiveSettingKind.ExtraData);
            UseLipSyncPattern = extra != null && extra.Integer(0) > 0;
            MusicResources = LiveSettingsParser.Freeze(OfKind(LiveSettingKind.MusicResource).Select(r => new LiveMusicResourceSetting(r)));
            OkeSwaps = LiveSettingsParser.Freeze(OfKind(LiveSettingKind.OkeSwap).Select(r => new LiveOkeSwapSetting(r)));
            SheetVariations = LiveSettingsParser.Freeze(OfKind(LiveSettingKind.SheetVariationByPositionChara).Select(r => new LiveSheetVariationSetting(r)));
            CyalumeOverrides = LiveOverrideEvaluator.ReadCyalumeOverrides(Rows);
            UvMovies = LiveOverrideEvaluator.ReadUvMovies(Rows);
            MiniCharas = LiveOverrideEvaluator.ReadMiniCharas(Rows);
        }
        public IEnumerable<LiveSettingRow> OfKind(LiveSettingKind kind) => Rows.Where(r => r.Kind == kind);
        private LiveSettingRow Last(LiveSettingKind kind) => OfKind(kind).LastOrDefault();
    }

    public sealed class LiveCharacterVariation
    {
        public int LineNumber { get; }
        public int PositionId { get; }
        public int CharacterId { get; }
        public int DressId { get; }
        public int VariationId { get; }
        internal LiveCharacterVariation(int line, int position, int character, int dress, int variation)
        { LineNumber = line; PositionId = position; CharacterId = character; DressId = dress; VariationId = variation; }
    }

    public sealed class LiveCharacterVariationTable
    {
        public IReadOnlyList<LiveCharacterVariation> Rows { get; }
        internal LiveCharacterVariationTable(IEnumerable<LiveCharacterVariation> rows) { Rows = LiveSettingsParser.Freeze(rows); }
    }

    public static class LiveSettingsParser
    {
        // Build-specific provenance, NOT interchangeable RVAs:
        // D:/il2cppdumper/WindowsApp/dump_windows.cs + GameAssembly_rebased_fresh.dll.c (v29):
        // GallopUtil.ConvertCSV 0x46A9500; LiveSettings.LoadLiveSettings 0x49A2A10;
        // GetParam 0x49A3370 / SetupParam 0x49A34A0; Live3dData..ctor 0x49A0FE0.
        // Read via WindowsApp/decoded_windows/_tools/get_body.py, not signature-only skeletons.
        // _dump_oct/artifacts/dump.cs (v31): Load 0x4D90BC0, Setup 0x4D91650, ctor 0x4D89660.
        // Its GameAssembly_dump.dll confirms the same parameter table. New kind 24 reads ONE
        // parameter (switch 0x4D914BC) and writes +0x110 at 0x4D8A96C..0x4D8A98C.
        public const int NativeParameterCapacity = 20;

        public static LiveSettingsData Parse(string csv, string sourceName = null)
        {
            var records = LiveCsv.Read(csv);
            RequireHeader(records, "id", "type");
            return new LiveSettingsData(sourceName, records[0].Fields,
                records.Skip(1).Select(r => new LiveSettingRow(r)));
        }

        // LiveVariationCharaData.CreateData 0x49A3860: a DIFFERENT table, not settings kinds.
        // Invalid auxiliary rows are rejected explicitly, rather than silently skipped natively.
        public static LiveCharacterVariationTable ParseCharacterVariations(string csv)
        {
            var records = LiveCsv.Read(csv);
            RequireHeader(records, "position_id", "chara_id", "dress_data", "variation_id");
            var rows = new List<LiveCharacterVariation>();
            foreach (var row in records.Skip(1))
            {
                var values = ReadNonnegative(row, 4);
                rows.Add(new LiveCharacterVariation(row.LineNumber, values[0], values[1], values[2], values[3]));
            }
            return new LiveCharacterVariationTable(rows);
        }

        // Live3DSettings.CreatePermissionCharaVoiceList 0x49622B0, WindowsApp build.
        public static IReadOnlyList<int> ParseVoicePermissions(string csv, int musicId)
        {
            var records = LiveCsv.Read(csv);
            RequireHeader(records, "music_id", "chara_id");
            var characters = new List<int>();
            foreach (var row in records.Skip(1))
            {
                var values = ReadNonnegative(row, 2);
                if (values[0] == musicId) characters.Add(values[1]);
            }
            return Freeze(characters);
        }

        internal static ReadOnlyCollection<T> Freeze<T>(IEnumerable<T> values) => new List<T>(values).AsReadOnly();
        internal static bool TryInt(string text, out int value) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        internal static int NativeParameterCount(LiveSettingKind kind)
        {
            switch (kind)
            {
                case LiveSettingKind.Cutt: case LiveSettingKind.Camera:
                case LiveSettingKind.MirrorScanLightMaterial: case LiveSettingKind.AudienceAnimation:
                case LiveSettingKind.ExtraResource: case LiveSettingKind.PrePlayLive: return 1;
                case LiveSettingKind.Bg: return 2;
                case LiveSettingKind.Delay: return 6;
                case LiveSettingKind.UVMovie: case LiveSettingKind.OptionOP: case LiveSettingKind.OptionED:
                case LiveSettingKind.ProjectorTexture: case LiveSettingKind.CharacterExpansion:
                case LiveSettingKind.MusicResource: case LiveSettingKind.SheetVariationByPositionChara: return 3;
                case LiveSettingKind.CharaHeadSwap: return 4;
                case LiveSettingKind.CyalumeOverride: case LiveSettingKind.MiniChara: return 5;
                default: return NativeParameterCapacity;
            }
        }
        private static int[] ReadNonnegative(LiveCsvRecord row, int count)
        {
            var values = new int[count];
            for (int i = 0; i < count; i++)
                if (i >= row.Fields.Count || !TryInt(row.Fields[i], out values[i]) || values[i] < 0)
                    throw new FormatException("Invalid auxiliary CSV value at line " + row.LineNumber + ", column " + (i + 1) + ".");
            if (row.Fields.Skip(count).Any(s => s.Length != 0))
                throw new FormatException("Unsupported auxiliary CSV columns at line " + row.LineNumber + ".");
            return values;
        }
        private static void RequireHeader(IReadOnlyList<LiveCsvRecord> records, params string[] names)
        {
            // Native removeTitle:true removes the first nonempty record. Verify the known schema
            // instead of silently discarding a data row or treating an auxiliary table as settings.
            if (records.Count == 0 || records[0].Fields.Count < names.Length ||
                names.Where((name, i) => !string.Equals(name, records[0].Fields[i], StringComparison.OrdinalIgnoreCase)).Any())
                throw new FormatException("Expected Live CSV header starting with " + string.Join(",", names) + ".");
        }
    }

    internal sealed class LiveCsvRecord
    {
        public int LineNumber { get; }
        public IReadOnlyList<string> Fields { get; }
        public LiveCsvRecord(int line, IEnumerable<string> fields)
        { LineNumber = line; Fields = LiveSettingsParser.Freeze(fields); }
    }

    internal static class LiveCsv
    {
        private enum State { Start, Plain, Quoted, Closed }

        // Native ConvertCSV 0x46A9500: skip leading BOMs, ignore blank records, trim only unquoted
        // SPACE/TAB edges, retain quoted whitespace/newlines and unescape doubled quotes. A proper
        // EOF flush also unescapes quotes (the old native EOF branch omits that replacement).
        internal static IReadOnlyList<LiveCsvRecord> Read(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            var records = new List<LiveCsvRecord>();
            var fields = new List<string>();
            var value = new StringBuilder();
            State state = State.Start;
            int line = 1, rowLine = 1, start = 0;
            while (start < text.Length && text[start] == '\uFEFF') start++;
            Action finishField = () =>
            {
                string field = value.ToString();
                fields.Add(state == State.Plain ? field.TrimEnd(' ', '\t') : field);
                value.Clear();
                state = State.Start;
            };
            for (int i = start; i < text.Length; i++)
            {
                char ch = text[i];
                if (state == State.Quoted)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"') { value.Append('"'); i++; }
                        else state = State.Closed;
                    }
                    else
                    {
                        value.Append(ch);
                        if (ch == '\r')
                        {
                            if (i + 1 < text.Length && text[i + 1] == '\n') { value.Append('\n'); i++; }
                            line++;
                        }
                        else if (ch == '\n') line++;
                    }
                    continue;
                }
                if (ch == '\r' || ch == '\n')
                {
                    if (fields.Count > 0 || state != State.Start)
                    {
                        finishField();
                        records.Add(new LiveCsvRecord(rowLine, fields));
                        fields.Clear();
                    }
                    if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    line++;
                    rowLine = line;
                }
                else if (ch == ',') finishField();
                else if ((ch == ' ' || ch == '\t') && state != State.Plain) { }
                else if (ch == '"' && state == State.Start) state = State.Quoted;
                else if (ch == '"' || state == State.Closed)
                    throw new FormatException("Unexpected CSV quote/character at line " + line + ".");
                else { value.Append(ch); state = State.Plain; }
            }
            if (state == State.Quoted) throw new FormatException("Unterminated CSV quote starting at line " + rowLine + ".");
            if (fields.Count > 0 || state != State.Start)
            {
                finishField();
                records.Add(new LiveCsvRecord(rowLine, fields));
            }
            return records.AsReadOnly();
        }
    }
}
