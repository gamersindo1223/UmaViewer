using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Gallop.Live.Cyalume
{
    // Windows dump_windows.cs: ChoreographyType / ColorPattern.
    public enum CyalumeChoreographyMove { Oioi, Uhoi, Bye, PPPH, Fufu, Wah, High, Lala, Stop, Pause, None }
    public enum CyalumeChoreographyColorPattern
    {
        All1, Random2, Random3, Random4, Random5, Line2, Line4, Div2, Div3, Div4, Div5, SetMobColor
    }

    public sealed class CyalumeChoreographyRow
    {
        public float StartTime { get; internal set; }
        public float PlaySpeed { get; internal set; }
        public CyalumeChoreographyMove Move { get; internal set; }
        public CyalumeChoreographyColorPattern ColorPattern { get; internal set; }
        public int PatternId { get; internal set; } = -1;
        public int ColorCount { get; internal set; }
        internal readonly string[] Colors = new string[5];
        internal readonly float[] Widths = new float[5];
        public bool IsMovement => Move < CyalumeChoreographyMove.Stop;
        public bool UsesRandomRenderers => ColorPattern >= CyalumeChoreographyColorPattern.Random2
            && ColorPattern <= CyalumeChoreographyColorPattern.Random5;
    }

    public sealed class CyalumeChoreography
    {
        // ChoreographyCyalume.MAX_TEXTURE_PATTERN; CreateChoreographyPattern RVA 0x4A6A650.
        public const int MaxPatterns = 10;
        // Windows metadata default-data +1485072, field SHA256 750B8A635A1967083F7E73620D451A3108F4674D8B62F8397895F027ED52F6F8.
        private static readonly int[] ColorCounts = { 1, 2, 3, 4, 5, 2, 4, 2, 3, 4, 5, 1 };
        private static readonly string[] Columns = {
            "time", "movetype", "bpm", "colorpattern", "color1", "color2", "color3", "color4", "color5",
            "width1", "width2", "width3", "width4", "width5"
        };
        public IReadOnlyList<CyalumeChoreographyRow> Rows { get; private set; }
        public int PatternCount { get; private set; }
        public bool HasReliablePatternIds { get; private set; }
        public bool UsesTextureColors => Rows.Count > 0 && Rows[0].UsesRandomRenderers;

        public static bool TryParse(string csv, out CyalumeChoreography result, out string error)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(csv)) { error = "Choreography CSV is absent or empty."; return false; }
            if (!TryReadCsv(csv, out var records, out error)) return false;
            if (records.Count < 2) { error = "Choreography CSV has no data rows."; return false; }
            var header = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < records[0].Length; i++)
            {
                string name = records[0][i].Trim().TrimStart('\uFEFF').Replace("_", "");
                if (header.ContainsKey(name)) { error = "Duplicate choreography column: " + name; return false; }
                header.Add(name, i);
            }
            var columns = new int[Columns.Length];
            for (int i = 0; i < columns.Length; i++)
                if (!header.TryGetValue(Columns[i], out columns[i]))
                { error = "Missing choreography column: " + Columns[i]; return false; }

            var rows = new List<CyalumeChoreographyRow>();
            for (int i = 1; i < records.Count; i++)
            {
                var fields = records[i];
                if (fields.Length != records[0].Length)
                { error = "Wrong choreography column count at record " + i; return false; }
                string Cell(int column) => fields[columns[column]].Trim();
                if (!int.TryParse(Cell(0), NumberStyles.Integer, CultureInfo.InvariantCulture, out int milliseconds)
                    || !TryFloat(Cell(2), out float bpm)
                    || !Enum.TryParse(Cell(1), out CyalumeChoreographyMove move) || !Enum.IsDefined(typeof(CyalumeChoreographyMove), move))
                { error = "Invalid choreography time, BPM or movement at record " + i; return false; }
                // LoadFromArrayList RVA 0x4A6AFC0; ConvertMilliSecondsToSeconds RVA 0x46C4410.
                var row = new CyalumeChoreographyRow { StartTime = milliseconds / 1000f, PlaySpeed = bpm / 180f, Move = move };
                if (rows.Count > 0 && row.StartTime < rows[rows.Count - 1].StartTime)
                { error = "Choreography times are not ordered at record " + i; return false; }
                if (row.IsMovement)
                {
                    if (!Enum.TryParse(Cell(3), out CyalumeChoreographyColorPattern pattern)
                        || !Enum.IsDefined(typeof(CyalumeChoreographyColorPattern), pattern) || Cell(4).Length == 0)
                    { error = "Invalid choreography color pattern at record " + i; return false; }
                    row.ColorPattern = pattern;
                    row.ColorCount = ColorCounts[(int)pattern];
                    for (int c = 0; c < row.Colors.Length; c++)
                    {
                        row.Colors[c] = Cell(4 + c);
                        string width = Cell(9 + c);
                        if (width.Length != 0 && !TryFloat(width, out row.Widths[c]))
                        { error = "Invalid choreography width at record " + i; return false; }
                    }
                }
                rows.Add(row);
            }
            result = new CyalumeChoreography { Rows = rows.AsReadOnly() };
            result.BuildPatterns();
            error = null;
            return true;
        }

        private void BuildPatterns()
        {
            var patterns = new List<CyalumeChoreographyRow>();
            HasReliablePatternIds = true;
            foreach (var row in Rows)
            {
                if (!row.IsMovement || row.ColorPattern == CyalumeChoreographyColorPattern.SetMobColor) continue;
                int index = 0;
                for (; index < patterns.Count; index++)
                {
                    int comparison = ComparePattern(patterns[index], row);
                    if (comparison < 0) { HasReliablePatternIds = false; return; }
                    if (comparison == 0) break;
                }
                row.PatternId = Math.Min(index, MaxPatterns - 1);
                if (index == patterns.Count && patterns.Count < MaxPatterns) patterns.Add(row);
                PatternCount = patterns.Count;
            }
        }

        // RVA 0x4A6A650 compares resolved colors, not their names. Unequal names can alias: never guess their IDs.
        private static int ComparePattern(CyalumeChoreographyRow a, CyalumeChoreographyRow b)
        {
            if (a.Move != b.Move || a.ColorPattern != b.ColorPattern || a.ColorCount != b.ColorCount) return 1;
            for (int i = 0; i < a.ColorCount; i++)
                if (!Approximately(a.Widths[i], b.Widths[i])) return 1;
            for (int i = 0; i < a.ColorCount; i++)
                if (!string.Equals(a.Colors[i], b.Colors[i], StringComparison.Ordinal)) return -1;
            return 0;
        }

        // GetNowChoreographyCyalumeData RVA 0x4A6B8C0: last row at or before the clock, including equal timestamps.
        public int FindRow(float time)
        {
            if (!IsFinite(time) || time < 0f) return -1;
            for (int i = Rows.Count - 1; i >= 0; i--)
                if (Rows[i].StartTime <= time) return i;
            return -1;
        }

        public static bool TryResolveResource<T>(IEnumerable<KeyValuePair<string, T>> assets, string path, out T asset)
        {
            asset = default(T);
            if (assets == null || string.IsNullOrEmpty(path)) return false;
            bool found = false;
            foreach (var pair in assets)
            {
                if (!string.Equals(pair.Key, path, StringComparison.OrdinalIgnoreCase)) continue;
                if (found) { asset = default(T); return false; }
                asset = pair.Value;
                found = true;
            }
            return found;
        }

        public static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        private static bool TryFloat(string text, out float value) => float.TryParse(text,
            NumberStyles.Float, CultureInfo.InvariantCulture, out value) && IsFinite(value);
        // Mathf.Approximately, Windows RVA 0x6CFB10.
        private static bool Approximately(float a, float b) => Math.Abs(a - b)
            < Math.Max(0.000001f * Math.Max(Math.Abs(a), Math.Abs(b)), float.Epsilon * 8f);

        public static bool IsAtlasCompatible(int frameCount, int textureHeight, float minV, float maxV, float scaleY)
        {
            return IsAtlasCompatible(frameCount, textureHeight, true, true, minV, maxV, scaleY);
        }

        public static bool IsAtlasCompatible(int frameCount, int textureHeight, bool hasTexCoord0, bool uvReadable,
            float minV, float maxV, float scaleY)
        {
            if (frameCount <= 0 || textureHeight <= 0 || textureHeight % frameCount != 0
                || !hasTexCoord0 || !IsFinite(scaleY) || scaleY == 0f) return false;
            // Imported GPU-only meshes retain their authored UVs; CPU readability is not a format requirement.
            return !uvReadable || (IsFinite(minV) && IsFinite(maxV) && maxV > minV
                && Approximately(Math.Abs((maxV - minV) * scaleY), 1f / frameCount));
        }

        private static bool TryReadCsv(string text, out List<string[]> records, out string error)
        {
            records = new List<string[]>();
            error = null;
            var fields = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false, closed = false;
            int start = text.Length > 0 && text[0] == '\uFEFF' ? 1 : 0;
            for (int i = start; i <= text.Length; i++)
            {
                bool end = i == text.Length;
                char c = end ? '\n' : text[i];
                if (quoted)
                {
                    if (end) { error = "Unterminated CSV quote."; return false; }
                    if (c != '"') cell.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                    else { quoted = false; closed = true; }
                    continue;
                }
                if (c == ',' || c == '\r' || c == '\n')
                {
                    fields.Add(cell.ToString());
                    cell.Clear();
                    closed = false;
                    if (c != ',')
                    {
                        if (fields.Count != 1 || !string.IsNullOrWhiteSpace(fields[0])) records.Add(fields.ToArray());
                        fields.Clear();
                        if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    }
                }
                else if (c == '"' && cell.Length == 0 && !closed) quoted = true;
                else if (c == '"' || (closed && !char.IsWhiteSpace(c)))
                { error = "Unexpected character after or within a CSV field."; return false; }
                else if (!closed) cell.Append(c);
            }
            return true;
        }
    }

    public struct CyalumeChoreographySample
    {
        public int RowIndex;
        public int PatternRowIndex;
        public int Frame;
        public float OffsetY;
    }

    public sealed class CyalumeChoreographyPlayback
    {
        private readonly CyalumeChoreography data;
        private int currentRow = -1, patternRow = -1;
        private float changedTime, lastTime;
        private bool hasTime;

        public CyalumeChoreographyPlayback(CyalumeChoreography choreography) { data = choreography; }

        public void Reset()
        {
            currentRow = patternRow = -1;
            changedTime = lastTime = 0f;
            hasTime = false;
        }

        // UpdateCyalume RVA 0x4A6D980: ordinary row transitions reset phase at the observed clock, not StartTime.
        // Seek policy: backwards time resets state; the next ordinary sample starts at frame zero.
        // Commands retain the last sampled pattern; after Reset they retain authored materials until a movement is sampled.
        public bool TrySample(float time, int frameCount, out CyalumeChoreographySample sample)
        {
            sample = default(CyalumeChoreographySample);
            if (data == null || frameCount <= 0 || !CyalumeChoreography.IsFinite(time)) return false;
            if (time < 0f) { Reset(); return false; }
            if (hasTime && time < lastTime) Reset();
            int index = data.FindRow(time);
            if (index < 0) { Reset(); return false; }
            var row = data.Rows[index];
            if (index != currentRow)
            {
                if (row.IsMovement)
                {
                    changedTime = time;
                    patternRow = index;
                }
                currentRow = index;
            }
            int frame = 0;
            if (row.IsMovement)
            {
                if (!TryCalculateFrame(time - changedTime, row.PlaySpeed, frameCount, out frame)) return false;
            }
            else if (row.Move == CyalumeChoreographyMove.Pause && index > 0)
            {
                // CalcAnimationFrameNoPause RVA 0x4A6BA30 uses the immediate preceding row, including commands.
                var previous = data.Rows[index - 1];
                float speed = previous.PlaySpeed > 0f ? previous.PlaySpeed : row.PlaySpeed;
                if (!TryCalculateFrame(row.StartTime - previous.StartTime, speed, frameCount, out frame)) return false;
            }
            lastTime = time;
            hasTime = true;
            sample = new CyalumeChoreographySample { RowIndex = index, PatternRowIndex = patternRow,
                Frame = frame, OffsetY = 1f - (float)frame / frameCount };
            return true;
        }

        // UpdateAnimation RVA 0x4A6D780; FrameTime RVA 0xB1CE50 returns 60. Preserve float operation order.
        public static bool TryCalculateFrame(float elapsed, float playSpeed, int frameCount, out int frame)
        {
            frame = 0;
            if (frameCount <= 0 || !CyalumeChoreography.IsFinite(elapsed) || !CyalumeChoreography.IsFinite(playSpeed)) return false;
            float steps = ((elapsed * 60f / 40f) * playSpeed) * frameCount;
            if (!CyalumeChoreography.IsFinite(steps) || steps >= (float)int.MaxValue || steps < int.MinValue) return false;
            frame = Math.Max(0, (int)steps % frameCount);
            return true;
        }
    }
}
