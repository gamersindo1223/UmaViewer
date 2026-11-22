using System;
using System.Collections.Generic;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    /// <summary>
    /// Explicit scene-owned native crowd bootstrap. Call AddRoot before automatic Stage material
    /// discovery, Publish after timeline sampling, and Dispose before Stage/assets teardown.
    /// </summary>
    public sealed class LiveNativeCrowdSession : IDisposable
    {
        sealed class RootLease
        {
            public GameObject Root;
            public LiveResourceLocation Source;
            public LiveNativeCrowdRoot Marker;
            public readonly List<GameObject> Generated = new List<GameObject>();
            public readonly List<IDisposable> Sources = new List<IDisposable>();
            public LiveNativeCrowdBinding Binding;
        }
        readonly LiveRenderSession render;
        readonly LiveNativeCrowdSource source;
        readonly Func<LiveNativeCrowdProfile> profileFactory;
        LiveNativeCrowdProfile profile;
        LiveNativeCrowdGlobals globals;
        Color? pendingAmbient;
        readonly Vector3 offset;
        readonly Dictionary<int, LiveNativeCrowdChoreography> scores = new Dictionary<int, LiveNativeCrowdChoreography>();
        readonly Dictionary<GameObject, RootLease> roots = new Dictionary<GameObject, RootLease>();
        readonly List<RootLease> ordered = new List<RootLease>();
        readonly Dictionary<int, Texture2D> textures = new Dictionary<int, Texture2D>();
        readonly List<Texture2D> textureInstances = new List<Texture2D>();
        readonly IReadOnlyDictionary<int, int> overrides;
        readonly List<string> diagnostics = new List<string>();
        readonly HashSet<int> phases;
        int effectiveMusicId;
        RootLease primary;
        bool disposed;
        public LiveNativeCrowdProfile.SourceReceipt SourceReceipt => profile?.Receipt;
        public IReadOnlyList<string> Diagnostics => diagnostics.AsReadOnly();
        public bool HasController => primary?.Binding != null;
        public int AnimationFrame => primary?.Binding?.AnimationFrame ?? 0;
        public int EffectiveMusicId => effectiveMusicId;

        public LiveNativeCrowdSession(LiveRenderSession render, LiveResourceLocation stageControllerSource,
            LiveNativeCrowdProfile profile, int musicId, IReadOnlyList<int> enabledPhases,
            IReadOnlyDictionary<int, int> textureOverrides = null)
            : this(render, stageControllerSource, () => profile, musicId, enabledPhases, textureOverrides) { }

        /// <summary>Production startup should use this lazy overload so no-crowd stages need no metadata.</summary>
        public LiveNativeCrowdSession(LiveRenderSession render, LiveResourceLocation stageControllerSource,
            Func<LiveNativeCrowdProfile> profileFactory, int musicId, IReadOnlyList<int> enabledPhases,
            IReadOnlyDictionary<int, int> textureOverrides = null)
        {
            this.render = render ?? throw new ArgumentNullException(nameof(render));
            this.profileFactory = profileFactory ?? throw new ArgumentNullException(nameof(profileFactory));
            if (render.IsDisposed) throw new ObjectDisposedException(nameof(render));
            if (stageControllerSource == null || enabledPhases == null) throw new ArgumentNullException("Native crowd needs explicit stage source and admitted phase list.");
            if (textureOverrides != null)
            {
                var copy = new Dictionary<int, int>(); foreach (var pair in textureOverrides) copy.Add(pair.Key, pair.Value);
                overrides = copy;
            }
            effectiveMusicId = musicId;
            source = new LiveNativeCrowdSource(UmaViewerMain.Instance.AbList, render.Assets);
            try
            {
                offset = source.StageOffset(stageControllerSource);
                phases = new HashSet<int>(enabledPhases);
                foreach (int phase in phases) if (phase < 0 || phase > 2) throw new ArgumentOutOfRangeException(nameof(enabledPhases));
                // Stage with no CyalumeController3D needs no score/texture resources.
                // Delay admission until exact source discovery finds the native controller.
            }
            catch { Dispose(); throw; }
        }
        void LoadScore(int phase)
        {
            string path = profile.ScoreResource(effectiveMusicId, phase);
            TextAsset asset = source.Optional<TextAsset>(path);
            LiveNativeCrowdChoreography score = null;
            if (asset != null) score = LiveNativeCrowdChoreography.Parse(asset.text, profile);
            if (score == null && effectiveMusicId != profile.DefaultMusicId)
            {
                // Native LoadChoreography0x4E24CC7..D20 falls back to default MAIN score,
                // even for OP/ED; only a main fallback replaces the common music ID.
                string fallback = profile.ScoreResource(profile.DefaultMusicId, 1);
                asset = source.Optional<TextAsset>(fallback);
                if (asset != null) score = LiveNativeCrowdChoreography.Parse(asset.text, profile);
                diagnostics.Add("Native score fallback: " + path + " -> " + fallback);
                if (phase == 1) effectiveMusicId = profile.DefaultMusicId;
            }
            if (score == null) throw new FileNotFoundException("Native crowd score and its native default are unavailable: " + path);
            scores.Add(phase, score);
        }
        public static bool IsOwnedRenderer(Renderer renderer)
        {
            if (renderer == null) return false;
            for (Transform node = renderer.transform; node != null; node = node.parent)
            {
                var marker = node.GetComponent<LiveNativeCrowdRoot>();
                if (marker != null && marker.Owner != null) return true;
            }
            return false;
        }
        public void AddRoot(GameObject instance, LiveResourceLocation exactPrefabSource)
        {
            Check(); if (instance == null || exactPrefabSource == null) throw new ArgumentNullException("Native crowd AddRoot requires instance and exact prefab source.");
            if (roots.TryGetValue(instance, out var existing))
            {
                if (existing.Source.CatalogKey != exactPrefabSource.CatalogKey || existing.Source.AssetPath != exactPrefabSource.AssetPath)
                    throw new InvalidOperationException("Native crowd root registered with another source.");
                return;
            }
            var lease = new RootLease { Root = instance, Source = exactPrefabSource };
            roots.Add(instance, lease); ordered.Add(lease);
            try
            {
                var controllers = source.Controllers(instance, exactPrefabSource);
                // Stage.StartStageObject0x4DB2B31 gets the FIRST native child controller.
                // AddRoot callers must retain the authored Stage/sibling registration order.
                if (primary != null || controllers.Count == 0) return;
                if (globals == null)
                {
                    var decoded = profileFactory() ?? throw new InvalidOperationException("Native crowd controller requires an explicit native-file profile.");
                    if (decoded.Receipt == null || decoded.Receipt.IsReferenceFixture)
                        throw new InvalidOperationException("Native crowd admission cannot use synthetic fixture palette data.");
                    profile = decoded; globals = new LiveNativeCrowdGlobals(profile);
                    if (pendingAmbient.HasValue) globals.SetAmbientColor(pendingAmbient.Value);
                }
                if (scores.Count == 0)
                {
                    if (!phases.Contains(1)) throw new InvalidDataException("Native crowd requires main choreography before optional OP/ED phases.");
                    // CyalumeController3D.Initialize0x4E2468B loads main first, then OP/ED.
                    LoadScore(1); if (phases.Contains(0)) LoadScore(0); if (phases.Contains(2)) LoadScore(2);
                }
                primary = lease; var controller = controllers[0];
                var marker = controller.Transform.GetComponent<LiveNativeCrowdRoot>();
                if (marker != null) throw new InvalidOperationException("Native crowd subtree already has an owner marker.");
                lease.Marker = controller.Transform.gameObject.AddComponent<LiveNativeCrowdRoot>(); lease.Marker.Owner = this;
                var defaults = new List<Renderer>(); var randoms = new List<Renderer>(); var all = new List<Renderer>();
                var initial = scores[1]; int initialRow = initial.FindRow(0f);
                if (initialRow < 0) throw new InvalidDataException("Native crowd setup requires a main-live row at time zero.");
                bool useRandom = profile.ShaderTable[(int)initial.Rows[initialRow].Pattern] == 1;
                GameObject mob = null;
                if (controller.HasHolder)
                {
                    var defaultRoot = Instantiate(controller.Default, controller.Transform, lease, true);
                    var randomRoot = Instantiate(controller.Random, controller.Transform, lease, true);
                    if (defaultRoot != null) defaults.AddRange(defaultRoot.GetComponentsInChildren<Renderer>());
                    if (randomRoot != null) randoms.AddRange(randomRoot.GetComponentsInChildren<Renderer>());
                    all.AddRange(defaults); all.AddRange(randoms);
                    if (defaults.Count == 0) useRandom = true;
                    mob = Instantiate(controller.Mob, controller.Transform, lease, false);
                }
                else
                {
                    // Native no-holder fallback only: MeshRenderer, active descendants,
                    // exact `_d`/`_r` token, with NO empty-default fallback in this branch.
                    foreach (var renderer in controller.Transform.GetComponentsInChildren<MeshRenderer>())
                    {
                        all.Add(renderer);
                        if (renderer.name.Contains("_d")) defaults.Add(renderer);
                        if (renderer.name.Contains("_r")) randoms.Add(renderer);
                    }
                }
                LoadTextures(initial);
                lease.Binding = new LiveNativeCrowdBinding(controller.Transform, all.ToArray(),
                    (useRandom ? randoms : defaults).ToArray(), mob, controller.Frames, controller.Spread, offset,
                    initial, Texture, globals, UnityEngine.Random.Range, StageController.ResolveNativeShader);
            }
            catch
            {
                RemoveRoot(instance); throw;
            }
        }
        GameObject Instantiate(LiveNativeCrowdSource.Prefab prefab, Transform parent, RootLease lease, bool setLayer)
        {
            if (prefab == null) return null;
            var instance = Object.Instantiate(prefab.Asset, parent, false); lease.Generated.Add(instance); instance.name = prefab.Name;
            // CyalumeController3D.LayerIndex0x1E926E0 returns GraphicSettings role13.
            // InstantiateMob preserves its authored layers; only default/random are remapped.
            if (setLayer) foreach (var t in instance.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = render.Layers.ResolveGraphicLayer(13);
            else instance.SetActive(true);
            lease.Sources.Add(render.FlareData.BindRoot(instance, prefab.Location));
            return instance;
        }
        void LoadTextures(LiveNativeCrowdChoreography initial)
        {
            if (textures.Count != 0) return;
            if (initial.Patterns.Count > profile.MaximumPatterns)
                throw new InvalidDataException("Native crowd texture initialization exceeds its authored ten-slot ABI; do not silently truncate the pattern array.");
            // LoadCyalumeTexture0x4E3BD30 initializes ten black slots, then loads the
            // main startup pattern array. Missing individual textures retain native black.
            for (int i = 0; i < profile.MaximumPatterns; i++) textures.Add(i, Texture2D.blackTexture);
            for (int i = 0; i < Math.Min(initial.Patterns.Count, profile.MaximumPatterns); i++)
            {
                string path = profile.TextureResource(effectiveMusicId, i, overrides);
                var original = source.Optional<Texture2D>(path);
                if (original == null) { diagnostics.Add("Native black crowd texture slot retained: " + path); continue; }
                // Native changes wrapMode to Repeat. Clone deliberately to avoid mutating
                // source AssetBundle textures shared with other owners or later lives.
                var clone = CopyTexture(original);
                textureInstances.Add(clone); textures[i] = clone;
            }
        }
        static Texture2D CopyTexture(Texture2D original)
        {
            if (original == null) throw new ArgumentNullException(nameof(original));
            if ((SystemInfo.copyTextureSupport & UnityEngine.Rendering.CopyTextureSupport.Basic) == 0)
                throw new NotSupportedException("Native crowd texture ownership requires exact GPU texture copying.");
            // Installed cyalume textures are non-readable. Preserve their format/color space,
            // dimensions and every authored mip on the GPU; Instantiate needs CPU image data.
            var copy = new Texture2D(original.width, original.height, original.format, original.mipmapCount,
                !UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsSRGBFormat(original.graphicsFormat));
            try
            {
                copy.name = original.name + " (NativeCrowd)";
                copy.hideFlags = HideFlags.HideAndDontSave;
                copy.filterMode = original.filterMode; copy.anisoLevel = original.anisoLevel; copy.mipMapBias = original.mipMapBias;
                if (copy.graphicsFormat != original.graphicsFormat || copy.mipmapCount != original.mipmapCount)
                    throw new NotSupportedException("Native crowd texture allocation changed its authored format or mip count.");
                copy.Apply(false, true); // Discard uninitialized CPU storage BEFORE the GPU copy.
                Graphics.CopyTexture(original, copy);
                copy.wrapMode = TextureWrapMode.Repeat; // LoadCyalumeTexture0x4E3BD30.
                return copy;
            }
            catch { LiveNativeCrowdBinding.DestroyOwned(copy); throw; }
        }
        Texture2D Texture(int index)
        {
            if (!textures.TryGetValue(index, out var value)) throw new InvalidDataException("Native crowd pattern index is outside initialized texture slots.");
            return value;
        }
        public void Publish(int phase, float liveTime, bool cyalumeVisible, bool audienceVisible)
        {
            Check(); if (primary?.Binding == null) return;
            if (phase < 0 || phase > 2) throw new ArgumentOutOfRangeException(nameof(phase));
            // Native selects a null choreography for a phase with IsCyalumeOP/ED false;
            // UpdateCyalume/UpdateAnimation hold state but visibility still publishes.
            scores.TryGetValue(phase, out var score);
            primary.Binding.Publish(score, liveTime, cyalumeVisible, audienceVisible && render.Quality.LiveFlags.IsMob2D);
        }
        public void ApplyMobControl(ref MobCyalumeUpdateInfo info) { Check(); if (globals != null) globals.ApplyMobControl(ref info); }
        public void ApplyCyalumeControl(ref MobCyalumeUpdateInfo info) { Check(); if (primary?.Binding != null) globals.ApplyCyalumeControl(ref info); }
        public void SetAmbientColor(Color color) { Check(); pendingAmbient = color; globals?.SetAmbientColor(color); }
        public void SetAudienceWorldPositionArray(Vector4[] positions)
        { Check(); globals?.SetAudienceWorldPositionArray(positions, primary?.Binding?.IsInitialized == true); }
        public void FlushGroupMatrices() { Check(); globals?.Flush(); }
        public void RemoveRoot(GameObject instance)
        {
            if (ReferenceEquals(instance, null) || !roots.TryGetValue(instance, out var lease)) return;
            lease.Binding?.Dispose(); lease.Binding = null;
            if (primary == lease) { primary = null; globals.ClearMob(); globals.SetCyalumeEnabled(false); }
            for (int i = lease.Sources.Count - 1; i >= 0; i--) lease.Sources[i].Dispose(); lease.Sources.Clear();
            for (int i = lease.Generated.Count - 1; i >= 0; i--) LiveNativeCrowdBinding.DestroyOwned(lease.Generated[i]); lease.Generated.Clear();
            if (lease.Marker != null) { lease.Marker.Owner = null; LiveNativeCrowdBinding.DestroyOwned(lease.Marker); }
            roots.Remove(instance); ordered.Remove(lease);
        }
        void Check() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeCrowdSession)); }
        public void Dispose()
        {
            if (disposed) return;
            // Binding restore must precede source/material/global release.
            for (int i = ordered.Count - 1; i >= 0; i--) RemoveRoot(ordered[i].Root);
            disposed = true; globals?.Dispose();
            for (int i = textureInstances.Count - 1; i >= 0; i--) LiveNativeCrowdBinding.DestroyOwned(textureInstances[i]);
            textureInstances.Clear(); textures.Clear(); scores.Clear(); source?.Dispose();
        }
    }
}
