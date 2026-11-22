using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using UnityEngine;

namespace Gallop.Live
{
    public sealed class LiveTailMotionRow
    {
        public int Id { get; }
        public string MotionName { get; }
        public LiveTailMotionRow(int id, string motionName) { Id = id; MotionName = motionName; }
    }

    /// <summary>
    /// Index-backed clip library. Main supplies the already-open master DB and bundle loader;
    /// this code does not open configuration, download assets, or sample an actor's Animator.
    /// </summary>
    public sealed class LiveTailMotionLibrary
    {
        // ResourcePath.GetEventTailMotionPath 0x338E360; stringliterals.json exact format.
        // LiveCharacterAnimation.LoadTailRandomMotionClip 0x5650AD0 indexes the ENTIRE
        // parts_type=2 result by list position, not primary key, character ID or use_story.
        public const string EventTailMotionFormat = "3d/Motion/Event/Body/Type00/Tail/anm_eve_type00_{0}";
        private readonly LiveTailMotionRow[] rows;
        private readonly LiveResourceIndex index;
        private readonly Dictionary<int, AnimationClip> clips = new Dictionary<int, AnimationClip>();

        public LiveTailMotionLibrary(IEnumerable<LiveTailMotionRow> nativeOrderedRows, LiveResourceIndex index)
        {
            if (nativeOrderedRows == null) throw new ArgumentNullException(nameof(nativeOrderedRows));
            this.index = index ?? throw new ArgumentNullException(nameof(index));
            var list = new List<LiveTailMotionRow>();
            foreach (var row in nativeOrderedRows)
            {
                if (row == null || string.IsNullOrEmpty(row.MotionName))
                    throw new ArgumentException("A native tail master row has no motion name.", nameof(nativeOrderedRows));
                list.Add(row); // Do not sort or deduplicate: MotionIndex is the native list index.
            }
            rows = list.ToArray();
        }

        public int Count => rows.Length;

        public LiveResourceResolution Resolve(int motionIndex)
        {
            if (motionIndex < 0 || motionIndex >= rows.Length)
                throw new ArgumentOutOfRangeException(nameof(motionIndex), "Tail motion index is outside the actual master list.");
            return index.Resolve(string.Format(CultureInfo.InvariantCulture, EventTailMotionFormat, rows[motionIndex].MotionName));
        }

        public AnimationClip GetOrLoad(int motionIndex, Func<LiveResourceLocation, AnimationClip> loadClip)
        {
            if (loadClip == null) throw new ArgumentNullException(nameof(loadClip));
            if (clips.TryGetValue(motionIndex, out var clip)) return clip;
            var resolution = Resolve(motionIndex);
            if (resolution.Status != LiveResourceStatus.Found)
                throw new InvalidOperationException($"Tail clip {resolution.Status}: {resolution.RequestedPath}");
            clip = loadClip(resolution.Location);
            if (clip == null) throw new InvalidOperationException("Tail clip did not load: " + resolution.RequestedPath);
            clips.Add(motionIndex, clip); // Keep actual asset identity. Never rename/clone clips.
            return clip;
        }

        /// <summary>Use only a loader for local, validated bundles; no first-asset fallback.</summary>
        public static AnimationClip LoadFromBundle(LiveResourceLocation location, Func<string, AssetBundle> loadBundle)
        {
            if (location == null) throw new ArgumentNullException(nameof(location));
            if (loadBundle == null) throw new ArgumentNullException(nameof(loadBundle));
            var bundle = loadBundle(location.CatalogKey);
            if (bundle == null) throw new InvalidOperationException("Tail bundle unavailable: " + location.CatalogKey);
            if (!string.IsNullOrEmpty(location.AssetPath))
            {
                var exact = bundle.LoadAsset<AnimationClip>(location.AssetPath);
                if (exact == null) throw new InvalidOperationException("Tail container asset unavailable: " + location.AssetPath);
                return exact;
            }
            string name = location.CatalogKey.Substring(location.CatalogKey.LastIndexOf('/') + 1);
            AnimationClip found = null;
            foreach (var clip in bundle.LoadAllAssets<AnimationClip>())
            {
                if (!string.Equals(clip.name, name, StringComparison.OrdinalIgnoreCase)) continue;
                if (found != null) throw new InvalidOperationException("Ambiguous tail clip in bundle: " + location.CatalogKey);
                found = clip;
            }
            if (found == null) throw new InvalidOperationException("No exact tail clip in bundle: " + location.CatalogKey);
            return found;
        }

        public static List<LiveTailMotionRow> ReadMasterRows(IDbConnection master)
        {
            if (master == null || master.State != ConnectionState.Open)
                throw new ArgumentException("An already-open master database is required.", nameof(master));
            var result = new List<LiveTailMotionRow>();
            using (var command = master.CreateCommand())
            {
                // Authentic query from stringliterals.json / MasterRandomEarTailMotion
                // _ListSelectWithPartsType 0x385CC00. No invented ORDER BY or story filter.
                command.CommandText = "SELECT `id`,`motion_name`,`ear_type`,`use_story`,`use_theater` FROM `random_ear_tail_motion` WHERE `parts_type`=@partsType;";
                var parameter = command.CreateParameter();
                parameter.ParameterName = "@partsType";
                parameter.Value = 2; // MasterRandomEarTailMotion.PartsType.Tail, TypeDefIndex 1273.
                command.Parameters.Add(parameter);
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) result.Add(new LiveTailMotionRow(reader.GetInt32(0), reader.GetString(1)));
            }
            return result;
        }
    }
}
