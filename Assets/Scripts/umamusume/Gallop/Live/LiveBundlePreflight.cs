using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Movie metadata and its atlas bundles are distinct catalog entries. Resolve both before
    // transferring scene ownership; the render session's provider must remain local-only.
    internal static class LiveBundlePreflight
    {
        internal static bool Ready(LiveResourcePlan plan, int musicId, bool stage, LiveNativeQualityContext quality,
            IReadOnlyList<LiveCharacterLoad> roster, LiveResourceIndex index, LiveMovieAssetProvider provider,
            IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, LiveSoundCache cache)
        {
#if DEVELOPMENT_BUILD
            Debug.Log($"[LiveAssets] Show {musicId}: stage={stage}, quality={quality.GameQuality}, downloads={cache != null && Config.Instance.Region == Region.Jp && LiveSoundCache.Enabled}");
#endif
            var visited = new HashSet<string>(StringComparer.Ordinal);
            void Require(string key)
            {
                if (!visited.Add(key)) return;
                if (!catalog.TryGetValue(key, out var entry))
                    throw new FileNotFoundException("Not in the game index: " + key + ". Update the game and restart UmaViewer.");
                if (!string.IsNullOrEmpty(entry.Prerequisites))
                    foreach (string dependency in entry.Prerequisites.Split(';'))
                        if (dependency.Length != 0) Require(dependency);
                if (UmaAssetManager.instance && UmaAssetManager.Exist(entry) || File.Exists(entry.Path)) return;
                if (cache == null || Config.Instance.Region != Region.Jp || !LiveSoundCache.Enabled || !entry.IsAssetBundle)
                    throw new FileNotFoundException("Missing Live asset: " + key + ". Check the game folder or download the show in-game.");
                cache.QueueBundle(entry);
            }
            void RequirePath(string path)
            {
                var resolved = index.Resolve(path);
                if (resolved.Status != LiveResourceStatus.Found)
                    throw new InvalidDataException($"Live resource {resolved.Status}: {path}. Update the game and restart UmaViewer.");
                Require(resolved.Location.CatalogKey);
            }

            string cutt = Director.RequireRootResource(plan, "Cutt");
            Require(cutt);
            Require(Director.RequireRootResource(plan, "SongPart"));
            int projectorCount = 0;
            int mirrorScanCount = 0;
            if (stage)
            {
                Require(Director.RequireRootResource(plan, "Background"));
                projectorCount = RequireProjectors(plan.Settings, RequirePath);
                if (quality?.LiveFlags.IsMirrorScan == true)
                    mirrorScanCount = RequireMirrorScans(plan.Settings, index, RequirePath);
            }
            if (cache?.Pending == true) return false;

            var timeline = provider.ReadBundleAssets(catalog[cutt]).OfType<GameObject>()
                .Select(root => root.GetComponentInChildren<LiveTimelineControl>(true)).SingleOrDefault(control => control);
            if (!timeline || !timeline.data) throw new InvalidDataException("Missing Live timeline: " + cutt);
            RequireProps(timeline.data, plan, roster, catalog, Require, provider.ReadBundleAssets, cache);

            var performers = roster.Select(member => new LivePerformer(member.ActorPlan.Context.CharacterId,
                member.ActorPlan.Models.Select(model => model.DressId))).ToArray();
            var movies = LiveMovieLibrary.BuildSlots(plan.Settings, timeline.data.worksheetList, performers, quality.GameQuality, musicId)
                .Where(slot => slot.Admitted).ToArray();
            foreach (var movie in movies) RequirePath(LiveMovieLibrary.DataPath(movie.ResolvedResourceName));
            if (cache?.Pending == true) return false;
            foreach (var movie in movies)
            {
                using var asset = provider.Acquire(LiveMovieLibrary.DataPath(movie.ResolvedResourceName), typeof(TextAsset));
                var data = LiveMovieData.Parse(((TextAsset)asset.Asset).text);
                bool light = LiveMovie.SelectLightMode(quality.LiveFlags.IsMonitor, movie.EffectivePlayCondition);
                for (int i = 0; i < (light ? 1 : data.ImageCount); ++i)
                {
                    string path = LiveMovieLibrary.TexturePath(movie.ResolvedResourceName, light, i, data.ImageCount);
                    RequirePath(path);
                    if (data.ExistMaskTex) RequirePath(path + "_mask");
                }
            }
#if DEVELOPMENT_BUILD
            Debug.Log($"[LiveAssets] Show {musicId}: checked {visited.Count} entries, {projectorCount} projectors, {mirrorScanCount} mirror-scans, {movies.Length} active movie slots, loaded={UmaAssetManager.LoadedBundleCount}, pending={cache?.Pending == true}");
#endif
            return cache?.Pending != true;
        }

        // Mirrors LiveProjectionAssetLibrary.Load: keep last duplicate per (kind, id).
        static int RequireProjectors(LiveSettingsData settings, Action<string> requirePath)
        {
            if (settings == null) return 0;
            var entries = new Dictionary<(int, int), LiveSettingRow>();
            foreach (var row in settings.OfKind(LiveSettingKind.ProjectorTexture))
            {
                int kind = row.Integer(2);
                if (kind != 0 && kind != 1) throw new InvalidOperationException("Unknown native projector content kind.");
                entries[(kind, row.Integer(1))] = row;
            }
            foreach (var pair in entries)
            {
                string path = "3d/Env/Live/Common/" + (pair.Key.Item1 == 1 ? "ProjectorMirrorBall/" : "Projector/") + pair.Value.String(0);
                requirePath(path);
            }
            return entries.Count;
        }

        // Mirrors StageController.CreateNativeMirrorScans: material + settings kind5 textures.
        static int RequireMirrorScans(LiveSettingsData settings, LiveResourceIndex index, Action<string> requirePath)
        {
            if (settings == null) return 0;
            var rows = settings.OfKind(LiveSettingKind.MirrorScanLightMaterial).ToArray();
            if (rows.Length == 0) return 0;
            const string matPath = "3d/Env/Live/Common/MirrorScanLight/Materials/mtl_env_live_cmn_mslight000";
            if (index.Resolve(matPath).Status == LiveResourceStatus.Found) requirePath(matPath);
            var numeric = new List<int>();
            foreach (var row in rows)
                if (int.TryParse(row.String(0), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int id))
                    numeric.Add(id);
            int count = 0;
            if (numeric.Count > 0)
            {
                foreach (int id in numeric)
                {
                    requirePath("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight" + id.ToString("D3", System.Globalization.CultureInfo.InvariantCulture));
                    count++;
                }
            }
            else
            {
                foreach (var row in rows)
                {
                    requirePath("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight_" + row.String(0));
                    count++;
                }
            }
            return count;
        }

        static void RequireProps(LiveTimelineData data, LiveResourcePlan plan, IReadOnlyList<LiveCharacterLoad> roster,
            IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, Action<string> require,
            Func<UmaDatabaseEntry, IEnumerable<UnityEngine.Object>> readAssets, LiveSoundCache cache)
        {
            var groups = data.propsSettings?.propsDataGroup;
            if (groups == null || groups.Length == 0) return;
            var unused = PropsManager.UnusedVariantProps(data, id => plan.LiveVariationsResolved
                ? plan.LiveVariationIds.Contains(id) : throw new InvalidOperationException("Native prop variation context is unresolved."));
            UmaDatabaseEntry RequireProp(string path)
            {
                var entry = PropsManager.RequireEntry(catalog, path);
                require(entry.Name);
                return entry;
            }

            var characters = new Dictionary<UmaDatabaseEntry, LivePropDescriptor>();
            for (int actor = 0; actor < roster.Count; actor++)
            {
                var member = roster[actor]?.ActorPlan ?? throw new InvalidOperationException("Missing native props actor plan at " + actor);
                foreach (var model in member.Models)
                    foreach (var prop in PropsManager.SelectSlots(groups, unused, actor, model.Actor.CharacterId, model.DressId, model.Actor.Gender))
                    {
                        if (prop == null) continue;
                        var entry = RequireProp(prop.AssetKey);
                        if (prop.HasShadow) RequireProp(PropsManager.NativeShadowAssetKey);
                        if (prop.FlareCollisionParamPath != null) RequireProp(prop.FlareCollisionParamPath);
                        if (prop.Group == PropGroup.Chara) characters[entry] = prop;
                    }
            }

            // Only the installed prefab can request CySpring. Wait for its complete dependency closure.
            if (cache?.Pending == true) return;
            foreach (var pair in characters)
            {
                var prefab = PropsManager.RequirePrefab(readAssets(pair.Key), pair.Value.AssetKey);
                if (PropsManager.RequiresCloth(pair.Value, prefab)) RequireProp(pair.Value.ClothAssetKey);
            }
        }
    }
}
