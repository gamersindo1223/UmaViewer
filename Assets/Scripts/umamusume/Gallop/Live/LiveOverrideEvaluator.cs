using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>
    /// Typed models for Live3dData override kinds. Native shapes: CyalumeOverrideData TDI28787
    /// (target, override, position, chara, dress), UvMovieData TDI28786/TDI28758 (resource, load
    /// condition, play condition), MiniCharaData TDI28794 (mode, position, chara, dress, dress
    /// color). MusicResourceOverrideData is already represented by LiveMusicResourceSetting.
    /// Evaluation is pure; runtime consumers supply the performer/light context.
    /// </summary>
    public static class LiveOverrideEvaluator
    {
        public sealed class CyalumeOverride
        {
            public LiveSettingRow Row { get; }
            public int TargetCyalumeId => Row.Integer(0);
            public int OverrideCyalumeId => Row.Integer(1);
            public int PositionId => Row.Integer(2);
            public int CharaId => Row.Integer(3);
            public int DressId => Row.Integer(4);
            internal CyalumeOverride(LiveSettingRow row) { Row = row; }
        }

        public sealed class UvMovie
        {
            // Master3dLive.Live3dData.UvMovieData.LoadCondition / PlayCondition (TDI28784/85).
            public enum LoadCondition { Never = -1, Always = 0, CharaDress = 1 }
            public enum PlayCondition { PlayNoLight = 0, PlayLight = 1 }

            public LiveSettingRow Row { get; }
            public string ResourceName => Row.String(0);
            public LoadCondition Load => (LoadCondition)Row.Integer(1);
            public PlayCondition Play => (PlayCondition)Row.Integer(2);
            internal UvMovie(LiveSettingRow row) { Row = row; }
        }

        public sealed class MiniChara
        {
            public enum Mode { None = 0, Position = 1, Direct = 2 }

            public LiveSettingRow Row { get; }
            public Mode ModeValue => (Mode)Row.Integer(0);
            public int PositionId => Row.Integer(1);
            public int CharaId => Row.Integer(2);
            public int DressId => Row.Integer(3);
            public int DressColorId => Row.Integer(4);
            internal MiniChara(LiveSettingRow row) { Row = row; }
        }

        /// <summary>
        /// Cyalume override lookup: native SetCyalumeOverride matches target id, then the first
        /// row whose position/chara/dress constraints are satisfied by the performer (0 = any).
        /// </summary>
        public static int ResolveCyalume(IReadOnlyList<CyalumeOverride> overrides, int targetCyalumeId,
            int positionId, int charaId, int dressId, int fallbackCyalumeId)
        {
            if (overrides != null)
                foreach (var rule in overrides)
                {
                    if (rule.TargetCyalumeId != targetCyalumeId) continue;
                    if (rule.PositionId != 0 && rule.PositionId != positionId) continue;
                    if (rule.CharaId > 0 && rule.CharaId != charaId) continue;
                    if (rule.DressId > 0 && rule.DressId != dressId) continue;
                    return rule.OverrideCyalumeId;
                }
            return fallbackCyalumeId;
        }

        /// <summary>Native crowd overload: checks the two reserved outfit ids, not only the visible dress.</summary>
        public static bool TryResolveCyalume(IReadOnlyList<CyalumeOverride> overrides, int targetCyalumeId,
            int oneBasedPosition, LivePerformer performer, out int replacement)
        {
            replacement = 0;
            if (overrides == null || performer == null) return false;
            foreach (var rule in overrides)
            {
                if (rule.TargetCyalumeId != targetCyalumeId) continue;
                if (rule.PositionId > 0 && rule.PositionId != oneBasedPosition) continue;
                if (rule.CharaId > 0 && rule.CharaId != performer.CharacterId) continue;
                if (rule.DressId > 0)
                {
                    if (performer.DressIds == null)
                        throw new InvalidOperationException("Dress-conditioned CyalumeOverride needs reserved outfit identities.");
                    bool found = false;
                    for (int i = 0; i < Math.Min(2, performer.DressIds.Count); i++)
                        if (performer.DressIds[i] == rule.DressId) { found = true; break; }
                    if (!found) continue;
                }
                replacement = rule.OverrideCyalumeId;
                return true;
            }
            return false;
        }

        /// <summary>UVMovie load decision: Never never loads; CharaDress needs a dress context.</summary>
        public static bool ShouldLoadUvMovie(UvMovie movie, bool hasCharaDressContext)
        {
            if (movie == null) return false;
            switch (movie.Load)
            {
                case UvMovie.LoadCondition.Never: return false;
                case UvMovie.LoadCondition.Always: return true;
                case UvMovie.LoadCondition.CharaDress: return hasCharaDressContext;
                default: return false;
            }
        }

        /// <summary>UVMovie play decision depends on the stage light state (PlayLight/PlayNoLight).</summary>
        public static bool ShouldPlayUvMovie(UvMovie movie, bool stageLightEnabled)
        {
            if (movie == null) return false;
            switch (movie.Play)
            {
                case UvMovie.PlayCondition.PlayNoLight: return !stageLightEnabled;
                case UvMovie.PlayCondition.PlayLight: return stageLightEnabled;
                default: return false;
            }
        }

        /// <summary>
        /// Native MiniCharaData mode selects either the ordered performer position or the direct
        /// character id. Position ids are one-based (the same convention as sheet-variation data).
        /// The returned row carries the authored character, dress and dress-color ids for the
        /// mini-character model adapter; no string costume name is guessed here.
        /// </summary>
        public static MiniChara ResolveMiniChara(IReadOnlyList<MiniChara> minis, int positionId, int charaId)
        {
            if (minis == null) return null;
            foreach (var mini in minis)
            {
                if (mini == null) continue;
                switch (mini.ModeValue)
                {
                    case MiniChara.Mode.None:
                        continue;
                    case MiniChara.Mode.Position:
                        if (mini.PositionId == positionId) return mini;
                        break;
                    case MiniChara.Mode.Direct:
                        if (mini.CharaId == charaId) return mini;
                        break;
                }
            }
            return null;
        }

        internal static IReadOnlyList<CyalumeOverride> ReadCyalumeOverrides(IEnumerable<LiveSettingRow> rows)
            => Freeze(rows?.Where(r => r.Kind == LiveSettingKind.CyalumeOverride).Select(r => new CyalumeOverride(r)));

        internal static IReadOnlyList<UvMovie> ReadUvMovies(IEnumerable<LiveSettingRow> rows)
            => Freeze(rows?.Where(r => r.Kind == LiveSettingKind.UVMovie).Select(r => new UvMovie(r)));

        internal static IReadOnlyList<MiniChara> ReadMiniCharas(IEnumerable<LiveSettingRow> rows)
            => Freeze(rows?.Where(r => r.Kind == LiveSettingKind.MiniChara).Select(r => new MiniChara(r)));

        static IReadOnlyList<T> Freeze<T>(IEnumerable<T> items)
        {
            var list = items != null ? items.Where(i => i != null).ToList() : new List<T>();
            return list.AsReadOnly();
        }
    }
}
