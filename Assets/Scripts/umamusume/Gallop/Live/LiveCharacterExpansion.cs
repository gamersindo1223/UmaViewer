using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Gallop.Live
{
    public sealed class LiveExpansionDress
    {
        readonly LiveModelRow data;
        public DataRow Data => data.ToDataRow();
        public LiveModelRow NativeData => data;
        public int DressId { get; }
        public int DressColorId { get; }

        internal LiveExpansionDress(DataRow data, int dressId, int colorId)
        { this.data = new LiveModelRow(data, "dress_data"); DressId = dressId; DressColorId = colorId; }
    }

    public sealed class LiveExpansionMember
    {
        // Index into the ORIGINAL selected roster, not the list being expanded.
        public int SourceIndex { get; }
        public LiveSettingRow Row { get; }
        public LiveExpansionDress DressOverride { get; }

        internal LiveExpansionMember(int sourceIndex, LiveSettingRow row = null, LiveExpansionDress dress = null)
        { SourceIndex = sourceIndex; Row = row; DressOverride = dress; }
    }

    public static class LiveCharacterExpansion
    {
        // October GameAssembly_dump.dll: Live3dData..ctor 0x4D89660 case13 stores
        // param1 as a ZERO-based source index, param2/3 as primary/fallback dress labels.
        // ApplyCharaExpansion 0x4D62850 reads the original CharacterInfo list, appends in
        // CSV order, and ignores indices outside that original list. Motion-group count
        // is not an input. The capacity guard tests ALL authored rows before expanding.
        public static IReadOnlyList<LiveExpansionMember> Resolve(LiveSettingsData settings,
            IReadOnlyList<int> characterIds, int actorCapacity, Func<int, DataRow> readDress = null)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (characterIds == null) throw new ArgumentNullException(nameof(characterIds));
            if (actorCapacity < 0 || characterIds.Count > actorCapacity)
                throw new ArgumentOutOfRangeException(nameof(actorCapacity), "Selected roster exceeds native actor capacity.");
            var members = Enumerable.Range(0, characterIds.Count).Select(i => new LiveExpansionMember(i)).ToList();
            var rows = settings.OfKind(LiveSettingKind.CharacterExpansion).ToArray();
            foreach (var row in rows)
            {
                int source;
                if (row.Parameters.Skip(3).Any(value => value.Length != 0) ||
                    (row.String(0).Length != 0 && !TryInt(row.String(0), out source)))
                    throw new NotSupportedException("Unsupported CharacterExpansion parameters at line " + row.LineNumber + ".");
            }
            if (rows.Length > actorCapacity - characterIds.Count) return members.AsReadOnly();
            foreach (var row in rows)
            {
                int source = row.Integer(0);
                if (source < 0 || source >= characterIds.Count) continue;
                var dress = ResolveDress(row.String(1), row.String(2), characterIds[source], readDress);
                members.Add(new LiveExpansionMember(source, row, dress));
            }
            return members.AsReadOnly();
        }

        // October TryGetCharacterExpansionDressId 0x4D892F0/0x4D893F0;
        // literal CHARACTER_EXPANSION_TOKEN_CHARA_ID is "[CharaID]" in stringliterals.json.
        // A missing/wrong-owner primary DRESS ROW allows fallback, not a missing model asset.
        // If neither label resolves, native keeps the original dress/head unchanged.
        public static LiveExpansionDress ResolveDress(string primary, string fallback, int characterId,
            Func<int, DataRow> readDress)
        {
            return TryDress(primary, characterId, readDress) ?? TryDress(fallback, characterId, readDress);
        }

        static LiveExpansionDress TryDress(string label, int characterId, Func<int, DataRow> readDress)
        {
            if (string.IsNullOrEmpty(label)) return null;
            if (readDress == null) throw new NotSupportedException("CharacterExpansion dress labels require raw dress_data.");
            string[] fields = label.Replace("[CharaID]", characterId.ToString(CultureInfo.InvariantCulture)).Split(':');
            int id;
            if (!TryInt(fields[0], out id) || id <= 0) return null;
            var dress = readDress(id);
            if (dress == null) return null;
            if (Number(dress, "id") != id) throw new InvalidOperationException("Mismatched raw dress_data id " + id + ".");
            int owner = Number(dress, "chara_id");
            if (owner != 0 && owner != characterId) return null;
            int colors = Number(dress, "color_num"), color = -1, authoredColor;
            if (colors > 0)
            {
                color = 0;
                if (fields.Length > 1 && TryInt(fields[1], out authoredColor) && authoredColor >= 0 && authoredColor < colors)
                    color = authoredColor;
            }
            return new LiveExpansionDress(dress, id, color);
        }

        internal static int Number(DataRow row, string field)
        {
            int value;
            if (row == null || !row.Table.Columns.Contains(field) || row.IsNull(field) ||
                !TryInt(Convert.ToString(row[field], CultureInfo.InvariantCulture), out value))
                throw new InvalidOperationException("Missing or invalid expansion model field: " + field);
            return value;
        }

        static bool TryInt(string value, out int number)
            => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
    }
}
