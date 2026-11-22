using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>Immutable native song eligibility, separate from local bank availability.
    /// October LiveData.IsExistSongData0x3DE9680, GallopUtil0x4B330B0 and
    /// MasterDataUtil.IsAvailableChara0x517B1A0. The caller supplies a timestamp;
    /// this class never fetches an account/server clock or invents a singer.</summary>
    public sealed class LiveNativeVocalPolicy
    {
        readonly HashSet<int> permission;
        readonly Dictionary<int, long> startDates;
        public int MusicId { get; }
        public int SongCharacterType { get; }
        public long CurrentTimeStamp { get; }
        public IReadOnlyList<int> RawCharacterIds { get; }

        LiveNativeVocalPolicy(int musicId, int songCharacterType, long timestamp,
            HashSet<int> permission, Dictionary<int, long> startDates, IReadOnlyList<int> rawCharacterIds)
        {
            MusicId = musicId; SongCharacterType = songCharacterType; CurrentTimeStamp = timestamp;
            this.permission = permission; this.startDates = startDates; RawCharacterIds = rawCharacterIds;
        }

        public static LiveNativeVocalPolicy FromRows(DataRow liveData, IEnumerable<DataRow> permissionRows,
            IEnumerable<DataRow> characterRows, long currentTimeStamp)
        {
            if (liveData == null) throw new ArgumentNullException(nameof(liveData));
            if (permissionRows == null) throw new ArgumentNullException(nameof(permissionRows));
            if (characterRows == null) throw new ArgumentNullException(nameof(characterRows));
            if (currentTimeStamp <= 0) throw new ArgumentOutOfRangeException(nameof(currentTimeStamp),
                "Supply an explicit native/reference timestamp; zero requests a server clock in the game.");
            int music = Integer(liveData, "music_id"), kind = Integer(liveData, "song_chara_type");
            if (music <= 0) throw new ArgumentException("Native music identity must be positive.", nameof(liveData));
            var allowed = new HashSet<int>();
            foreach (var row in permissionRows)
            {
                if (Integer(row, "music_id") != music) throw new ArgumentException("Vocal permission music_id mismatch.");
                allowed.Add(Integer(row, "chara_id"));
            }
            var dates = new Dictionary<int, long>();
            var order = new List<int>();
            foreach (var row in characterRows)
            {
                int id = Integer(row, "id");
                if (dates.ContainsKey(id)) throw new ArgumentException("Duplicate raw chara_data id " + id + ".");
                dates.Add(id, Number(row, "start_date")); order.Add(id);
            }
            return new LiveNativeVocalPolicy(music, kind, currentTimeStamp, allowed, dates, order.AsReadOnly());
        }

        public bool IsEligible(int characterId)
        {
            // Native mob identity1 is never a singer, even with an indexed bank/permission row.
            if (characterId <= 1) return false;
            if (SongCharacterType == 1)
                return (startDates.TryGetValue(characterId, out long start) && CurrentTimeStamp >= start)
                    || permission.Contains(characterId);
            return SongCharacterType == 2 && permission.Contains(characterId);
        }

        public int ResolveCharacter(LiveActorContext actor)
        {
            if (actor == null) throw new ArgumentNullException(nameof(actor));
            // The field is called VocalCharaId, but native tests the original actor FIRST.
            // A missing local file must NOT change this eligibility decision.
            if (IsEligible(actor.CharacterId)) return actor.CharacterId;
            if (IsEligible(actor.VocalCharacterId)) return actor.VocalCharacterId;
            return 0; // Native shuffled-eligible branch needs explicit context; no asset/random guess.
        }

        static int Integer(DataRow row, string name) => checked((int)Number(row, name));
        static long Number(DataRow row, string name)
        {
            if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(name)
                || row.IsNull(name) || !long.TryParse(Convert.ToString(row[name], CultureInfo.InvariantCulture),
                    NumberStyles.Integer, CultureInfo.InvariantCulture, out long number))
                throw new ArgumentException("Missing or invalid native integer " + name + ".");
            return number;
        }
    }
}
