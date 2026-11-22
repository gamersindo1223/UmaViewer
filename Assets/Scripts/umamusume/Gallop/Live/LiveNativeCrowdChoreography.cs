using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Gallop.Live.Cyalume;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Resolved native score rows, including commands and duplicate timestamps.</summary>
    public sealed class LiveNativeCrowdChoreography
    {
        public sealed class Row
        {
            public int Ordinal { get; internal set; }
            public int PatternId { get; internal set; }
            public CyalumeChoreographyMove Move { get; internal set; }
            public CyalumeChoreographyColorPattern Pattern { get; internal set; }
            public float StartTime { get; internal set; }
            public float PlaySpeed { get; internal set; }
            public int ColorCount { get; internal set; }
            public IReadOnlyList<LiveNativeCrowdColor> Colors { get; internal set; }
            public IReadOnlyList<float> Widths { get; internal set; }
            public bool IsMovement => Move < CyalumeChoreographyMove.Stop;
        }
        public IReadOnlyList<Row> Rows { get; private set; }
        public IReadOnlyList<Row> Patterns { get; private set; }
        public bool UsesTextureColors { get; private set; }
        public readonly LiveNativeCrowdProfile Profile;
        LiveNativeCrowdChoreography(LiveNativeCrowdProfile profile) { Profile = profile; }

        public static LiveNativeCrowdChoreography Parse(string csv, LiveNativeCrowdProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            if (string.IsNullOrWhiteSpace(csv)) throw new InvalidDataException("Native crowd score is empty.");
            var records = LiveCsv.Read(csv); var rows = new List<Row>();
            int first = records.Count > 0 && records[0].Fields.Count > 0
                && !int.TryParse(records[0].Fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ? 1 : 0;
            for (int r = first; r < records.Count; r++)
            {
                var fields = records[r].Fields;
                if (fields.Count < 4) throw new InvalidDataException("Native crowd record has fewer than four columns at line " + records[r].LineNumber);
                // LoadFromArrayList0x4E41875..18E9 skips a row with an empty required field.
                if (fields[0].Length == 0 || fields[1].Length == 0 || fields[2].Length == 0 || fields[3].Length == 0) continue;
                if (!int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int ms)
                    || !Enum.TryParse(fields[1], out CyalumeChoreographyMove move) || !Enum.IsDefined(typeof(CyalumeChoreographyMove), move))
                    throw new InvalidDataException("Invalid native crowd time/movement at line " + records[r].LineNumber);
                var row = new Row { Ordinal = rows.Count, Move = move, StartTime = ms / 1000f,
                    PlaySpeed = Number(fields[2]) / profile.BaseBpm };
                var colors = new LiveNativeCrowdColor[profile.MaximumColors]; var widths = new float[profile.MaximumColors];
                if (row.IsMovement)
                {
                    if (fields.Count < 4 + profile.MaximumColors * 2) throw new InvalidDataException("Native crowd movement row lacks color/width columns.");
                    if (fields[4].Length == 0) continue; // Native requires first colour, even for SetMobColor.
                    if (!Enum.TryParse(fields[3], out CyalumeChoreographyColorPattern pattern)
                        || (uint)pattern >= (uint)profile.ColorCounts.Count) throw new InvalidDataException("Unknown native crowd colour pattern.");
                    row.Pattern = pattern; row.ColorCount = profile.ColorCounts[(int)pattern];
                    for (int i = 0; i < colors.Length; i++)
                    {
                        //0x4E41B13..BE1: unknown AND empty names use _defaultColor.
                        colors[i] = profile.ResolveColor(fields[4 + i]);
                        widths[i] = fields[4 + colors.Length + i].Length == 0 ? 0f : Number(fields[4 + colors.Length + i]);
                    }
                }
                row.Colors = Array.AsReadOnly(colors); row.Widths = Array.AsReadOnly(widths); rows.Add(row);
            }
            if (rows.Count == 0) throw new InvalidDataException("Native crowd score has no admitted rows.");
            var result = new LiveNativeCrowdChoreography(profile) { Rows = rows.AsReadOnly() };
            // CreateChoreographyPattern0x4E40D6E..D88 uses FIRST authored row, not any later key.
            int p = (int)rows[0].Pattern;
            result.UsesTextureColors = p >= (int)CyalumeChoreographyColorPattern.Random2 && p <= (int)CyalumeChoreographyColorPattern.Random5;
            var patterns = new List<Row>();
            foreach (var row in rows)
            {
                if (!row.IsMovement || row.Pattern == CyalumeChoreographyColorPattern.SetMobColor) continue;
                int index = patterns.FindIndex(candidate => SamePattern(candidate, row));
                if (index < 0) { index = patterns.Count; patterns.Add(row); }
                // Native clamps IDs, not the authored rows or comparison search.
                row.PatternId = Math.Min(index, profile.MaximumPatterns - 1);
            }
            result.Patterns = patterns.AsReadOnly(); return result;
        }
        static float Number(string text)
        {
            if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                || float.IsNaN(value) || float.IsInfinity(value)) throw new InvalidDataException("Invalid native crowd scalar: " + text);
            return value;
        }
        public static bool SamePattern(Row a, Row b)
        {
            if (a.Move != b.Move || a.Pattern != b.Pattern || a.ColorCount != b.ColorCount) return false;
            for (int i = 0; i < a.ColorCount; i++)
                //0x4E40ECB..41028 compares BOTH resolved colors (Unity Color operator)
                // and Math.IsFloatEqual widths. Aliased names therefore share a PatternId.
                if (a.Colors[i].InColor != b.Colors[i].InColor || a.Colors[i].OutColor != b.Colors[i].OutColor
                    || !Mathf.Approximately(a.Widths[i], b.Widths[i])) return false;
            return true;
        }
        public int FindRow(float time)
        {
            if (float.IsNaN(time) || float.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(time));
            // GetNowChoreographyCyalumeData0x4E41F4A walks backwards; no sorting or compaction.
            for (int i = Rows.Count - 1; i >= 0; i--) if (Rows[i].StartTime <= time) return i;
            return -1;
        }
        public Color InitialMobColor
        {
            get
            {
                // GetMobColor0x4E24AD0: LAST row, if SetMobColor, contributes InColor0.
                var last = Rows[Rows.Count - 1];
                return last.Pattern == CyalumeChoreographyColorPattern.SetMobColor ? last.Colors[0].InColor : Profile.DefaultColor.InColor;
            }
        }
        public Color[] BuildVertexColors(Color[] authored, Row pattern, int initialPattern)
        {
            if (authored == null || pattern == null) throw new ArgumentNullException("Native crowd vertex colors/pattern required.");
            int family = Profile.ShaderTable[initialPattern];
            if (family != 0 && family != 2 && family != 3) throw new InvalidOperationException("Native random crowd uses authored atlas colors, not a fabricated mesh palette.");
            var result = new Color[authored.Length];
            for (int v = 0; v < authored.Length; v++)
            {
                int index = 0;
                if (family != 0)
                {
                    //0x4E42699 sets channel0 for Div and channel1 for Line, then
                    // int(channel*10 + .1), table[(colorCount-1)*10 + index-1].
                    float channel = family == 3 ? authored[v].r : authored[v].g;
                    int encoded = (int)(channel * Profile.VertexIndexScale + Profile.FloatToIntBias);
                    int table = checked((pattern.ColorCount - 1) * (int)Profile.VertexIndexScale + encoded - 1);
                    if ((uint)table >= (uint)Profile.DivisionTable.Count) throw new InvalidDataException("Authored crowd vertex color index is outside native division table.");
                    index = Profile.DivisionTable[table];
                }
                if ((uint)index >= (uint)pattern.ColorCount) throw new InvalidDataException("Authored crowd division references an absent palette column.");
                var color = pattern.Colors[index];
                //0x4E4281D..B6: (InColor.rgb+OutColor.rgb)*BRIGHTNESS, original alpha.
                result[v] = new Color((color.InColor.r + color.OutColor.r) * Profile.VertexBrightness,
                    (color.InColor.g + color.OutColor.g) * Profile.VertexBrightness,
                    (color.InColor.b + color.OutColor.b) * Profile.VertexBrightness, authored[v].a);
            }
            return result;
        }
        public Vector2[] SpreadAudienceUv(Vector3[] vertices, Vector2[] uv, Func<int, int, int> random)
        {
            if (vertices == null || uv == null || random == null || vertices.Length < uv.Length) throw new ArgumentException("Readable authored crowd UVs and vertices are required.");
            var result = (Vector2[])uv.Clone(); float z = 0, offset = 0;
            for (int i = 0; i < result.Length; i++)
            {
                // InitializeAudienceUvSpread0x4E43177..B4: random only at ±margin
                // inclusive; no seed, no per-vertex draw, and no sorting by position.
                if (vertices[i].z >= z + Profile.AudienceZMargin || vertices[i].z <= z - Profile.AudienceZMargin)
                { z = vertices[i].z; offset = random(0, Profile.SpreadRandomExclusive) * Profile.SpreadScale; }
                result[i].x += offset;
            }
            return result;
        }
    }

    /// <summary>Native observed-tick clock. Seeking does not replay unobserved frames.</summary>
    public sealed class LiveNativeCrowdPlayback
    {
        LiveNativeCrowdChoreography.Row current;
        float changedTime, speed = 1f;
        public LiveNativeCrowdChoreography.Row Current => current;
        public LiveNativeCrowdChoreography.Row PublishedPattern { get; private set; }
        public int Frame { get; private set; }
        public float OffsetY { get; private set; } = 1f;
        public bool Sample(LiveNativeCrowdChoreography score, float time, int frameCount, out bool patternChanged)
        {
            patternChanged = false;
            if (score == null) return false;
            int index = score.FindRow(time); if (index < 0) return false; // Native holds prior state.
            var row = score.Rows[index];
            if (!ReferenceEquals(current, row))
            {
                if (row.IsMovement) { PublishedPattern = row; changedTime = time; patternChanged = true; }
                speed = row.PlaySpeed; current = row;
            }
            if (frameCount <= 0) return true; // Native UpdateAnimation only; colour still updates.
            float elapsed = time - changedTime, effectiveSpeed = speed;
            if (row.Move == CyalumeChoreographyMove.Pause && index > 0)
            {
                var previous = score.Rows[index - 1]; elapsed = row.StartTime - previous.StartTime;
                effectiveSpeed = previous.PlaySpeed > 0 ? previous.PlaySpeed : speed;
                Frame = CalculateFrame(elapsed, effectiveSpeed, frameCount, score.Profile);
            }
            else Frame = row.IsMovement ? CalculateFrame(elapsed, effectiveSpeed, frameCount, score.Profile) : 0;
            OffsetY = 1f - (float)Frame / frameCount; return true;
        }
        public static int CalculateFrame(float elapsed, float speed, int frameCount, LiveNativeCrowdProfile profile)
        {
            if (frameCount <= 0 || profile == null) throw new ArgumentOutOfRangeException(nameof(frameCount));
            float value = ((elapsed * profile.FrameTime / profile.BaseAnimationFrames) * speed) * frameCount;
            if (float.IsNaN(value) || float.IsInfinity(value) || value >= int.MaxValue || value < int.MinValue)
                throw new InvalidDataException("Native crowd clock exceeds Int32 conversion range.");
            return Math.Max(0, (int)value % frameCount);
        }
    }
}
