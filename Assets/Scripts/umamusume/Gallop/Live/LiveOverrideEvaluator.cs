using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>
    /// Typed models for the Live3dData override kinds the resource resolver keeps as raw rows.
    /// Native shapes: CyalumeOverrideData TDI28787 (target, override, position, chara, dress),
    /// UvMovieData TDI28786/TDI28758 (resource, load condition, play condition), MiniCharaData
    /// (chara, dress, motion dress; -1 means inherit), MusicResourceOverrideData (music resource
    /// id, target sheet variation). Evaluation is pure so it can be tested offline; the resource
    /// resolver supplies the performer context the way Director.Live3DSettings does natively.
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
            public LiveSettingRow Row { get; }
            public int CharaId => Row.Integer(0);
            public int DressId => Row.Integer(1);
            public int MotionDressId => Row.Integer(2);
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
                    if (rule.CharaId != 0 && rule.CharaId != charaId) continue;
                    if (rule.DressId != 0 && rule.DressId != dressId) continue;
                    return rule.OverrideCyalumeId;
                }
            return fallbackCyalumeId;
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
            return movie.Play == UvMovie.PlayCondition.PlayLight ? stageLightEnabled : !stageLightEnabled;
        }

        /// <summary>
        /// Mini chara substitution: the row matching chara+dress replaces the displayed costume;
        /// motionDressId -1 inherits the dress id. Unmatched characters keep their own model.
        /// The parser pads MiniChara columns with -1 (not 0), so a non-positive chara/dress
        /// column is "any" here; otherwise a real row with only chara set would never match.
        /// </summary>
        public static string ResolveMiniCharaCostume(IReadOnlyList<MiniChara> minis, int charaId,
            int dressId, Func<int, int, string> costumeLookup)
        {
            if (minis != null)
                foreach (var mini in minis)
                {
                    if (mini.CharaId > 0 && mini.CharaId != charaId) continue;
                    if (mini.DressId > 0 && mini.DressId != dressId) continue;
                    int motionDress = mini.MotionDressId < 0 ? dressId : mini.MotionDressId;
                    return costumeLookup != null ? costumeLookup(charaId, motionDress) : motionDress.ToString();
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
