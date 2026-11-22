using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop.Live.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    public interface ILiveMovieAssetProvider
    {
        LiveMovieAssetLease Acquire(string resourcePath, Type assetType);
    }
    public interface ILiveMovieExactAssetProvider : ILiveMovieAssetProvider
    {
        LiveMovieAssetLease Acquire(LiveResourceLocation location, Type assetType);
    }
    public sealed class LiveMovieAssetLease : IDisposable
    {
        private Action release;
        public Object Asset { get; }
        public LiveMovieAssetLease(Object asset, Action release = null)
        { Asset = asset != null ? asset : throw new ArgumentNullException(nameof(asset)); this.release = release; }
        public void Dispose() { var action = release; release = null; action?.Invoke(); }
    }

    public readonly struct LiveMovieSlot
    {
        // Original authored identity is immutable even when native Light quality substitutes an atlas.
        public readonly int Ordinal, LoadCondition, PlayCondition;
        public readonly string ResourceName, ResolvedResourceName;
        public readonly int EffectiveLoadCondition, EffectivePlayCondition;
        public readonly bool Admitted, IsLoadAlways;
        public LiveMovieSlot(int ordinal, string name, int load, int play, bool admitted)
            : this(ordinal,name,load,play,name,load,play,admitted) { }
        public LiveMovieSlot(int ordinal, string name, int load, int play, string resolvedName,
            int effectiveLoad, int effectivePlay, bool admitted)
        {
            Ordinal=ordinal;ResourceName=name;LoadCondition=load;PlayCondition=play;
            ResolvedResourceName=resolvedName;EffectiveLoadCondition=effectiveLoad;EffectivePlayCondition=effectivePlay;
            Admitted=admitted;IsLoadAlways=effectiveLoad==0;
        }
    }

    public sealed class LiveMovieLibrary : IDisposable
    {
        private readonly List<IDisposable> assets = new List<IDisposable>();
        private readonly List<ContextLease> bindings = new List<ContextLease>();
        private bool disposed;
        public ILiveMonitorMovie[] Slots { get; private set; }
        public IReadOnlyList<LiveMovieSlot> SlotInfo { get; private set; }
        public bool IsReady => !disposed && Slots.All(movie => movie == null || (movie is ILiveMovieFrameSource source && source.IsReady));
        private LiveMovieLibrary() { }

        // Already-resolved settings overload retained for compatibility. Ordinary live startup must
        // use the explicit GameQuality/musicId overload; IsMonitor alone cannot infer resource quality.
        public static LiveMovieLibrary Load(LiveSettingsData settings, IEnumerable<LiveTimelineWorkSheet> sheets,
            IReadOnlyList<LivePerformer> performers, bool isMonitor, ILiveMovieAssetProvider provider)
            => Load(BuildSlots(settings,sheets,performers,null,0),isMonitor,provider);

        public static LiveMovieLibrary Load(LiveSettingsData settings, int musicId, LiveNativeGameQuality gameQuality,
            IEnumerable<LiveTimelineWorkSheet> sheets, IReadOnlyList<LivePerformer> performers,
            bool isMonitor, ILiveMovieAssetProvider provider)
            => Load(BuildSlots(settings,sheets,performers,gameQuality,musicId),isMonitor,provider);

        public static LiveMovieSlot[] BuildSlots(LiveSettingsData settings, IEnumerable<LiveTimelineWorkSheet> sheets,
            IReadOnlyList<LivePerformer> performers, LiveNativeGameQuality? gameQuality, int musicId)
        {
            if(settings==null)throw new ArgumentNullException(nameof(settings));
            if(gameQuality.HasValue && ((uint)gameQuality.Value>3 || musicId<=0))throw new ArgumentOutOfRangeException(nameof(gameQuality));
            bool reduced=gameQuality.HasValue && gameQuality!=LiveNativeGameQuality.Normal && gameQuality!=LiveNativeGameQuality.Rich;
            var needed=ReferencedConditionalSlots(sheets,performers);
            var rows=settings.OfKind(LiveSettingKind.UVMovie).ToArray();var info=new LiveMovieSlot[rows.Length];
            for(int i=0;i<rows.Length;i++)
            {
                int load=rows[i].Integer(1),play=rows[i].Integer(2);string authored=rows[i].String(0);
                // Director.Live3DSettings.SetData0x4D64154..0x4D642BB, literal31916:
                // saved Normal/Rich retain the movie. Other GameQuality values replace every
                // non-PlayLight row with the per-music Light atlas AND reset effective conditions0/0.
                bool replace=reduced && play!=1 && !string.IsNullOrEmpty(authored);
                string resource=replace?string.Format(CultureInfo.InvariantCulture,"gal_UVmovie_{0}_Light",musicId):authored;
                int effectiveLoad=replace?0:load,effectivePlay=replace?0:play;
                bool admitted=!string.IsNullOrEmpty(resource) && (effectiveLoad==0 || effectiveLoad==1 && needed.Contains(i+1));
                info[i]=new LiveMovieSlot(i,authored,load,play,resource,effectiveLoad,effectivePlay,admitted);
            }
            return info;
        }

        public static LiveMovieLibrary Load(IReadOnlyList<LiveMovieSlot> slots, bool isMonitor, ILiveMovieAssetProvider provider)
        {
            if (slots == null || provider == null) throw new ArgumentNullException();
            var library = new LiveMovieLibrary { Slots = new ILiveMonitorMovie[slots.Count], SlotInfo = Array.AsReadOnly(slots.ToArray()) };
            try
            {
                for (int i = 0; i < slots.Count; i++)
                {
                    var slot = slots[i];
                    if (slot.Ordinal != i) throw new ArgumentException("Movie slots must retain their original ordinal.");
                    if (!slot.Admitted || string.IsNullOrEmpty(slot.ResolvedResourceName)) continue;
                    bool light = LiveMovie.SelectLightMode(isMonitor, slot.EffectivePlayCondition);
                    var data = LiveMovieData.Parse(library.Asset<TextAsset>(provider, DataPath(slot.ResolvedResourceName)).text);
                    var textures = new Texture2D[data.ImageCount];
                    var masks = data.ExistMaskTex ? new Texture2D[data.ImageCount] : null;
                    for (int n = 0; n < textures.Length; n++)
                    {
                        string path = TexturePath(slot.ResolvedResourceName, light, n, data.ImageCount);
                        textures[n] = library.Asset<Texture2D>(provider, path);
                        if (masks != null) masks[n] = library.Asset<Texture2D>(provider, path + "_mask");
                    }
                    library.Slots[i] = new LiveMovie(data, textures, masks, light, slot.IsLoadAlways);
                }
                return library;
            }
            catch { library.Dispose(); throw; }
        }
        private T Asset<T>(ILiveMovieAssetProvider provider, string path) where T : Object
        {
            var lease = provider.Acquire(path, typeof(T)) ?? throw new InvalidOperationException("Movie asset lease unavailable: " + path);
            assets.Add(lease);
            return lease.Asset as T ?? throw new InvalidDataException("Wrong movie asset type at " + path);
        }
        public bool TryGetExact(int zeroBasedSlot, out ILiveMovieFrameSource movie, bool checkLoadAlways = false)
        {
            // StageController.GetMovieController0x4DA9AA0: never use the monitor's slot0 fallback here.
            movie = !disposed && (uint)zeroBasedSlot < Slots.Length ? Slots[zeroBasedSlot] as ILiveMovieFrameSource : null;
            if (movie == null || !movie.IsReady || (checkLoadAlways && !movie.IsLoadAlways)) { movie = null; return false; }
            return true;
        }
        public IDisposable Bind(LiveMonitorSourceContext context)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMovieLibrary));
            if (context == null) throw new ArgumentNullException(nameof(context));
            var lease = new ContextLease(context, Slots); bindings.Add(lease); return lease;
        }
        private sealed class ContextLease : IDisposable
        {
            private LiveMonitorSourceContext context;
            private readonly ILiveMonitorMovie[] previous, owned;
            public ContextLease(LiveMonitorSourceContext context, ILiveMonitorMovie[] owned)
            { this.context = context; previous = context.Movies; this.owned = owned; context.Movies = owned; }
            public void Dispose()
            { if (context == null) return; if (ReferenceEquals(context.Movies, owned)) context.Movies = previous; context = null; }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            for (int i = bindings.Count - 1; i >= 0; i--) bindings[i].Dispose(); bindings.Clear();
            for (int i = assets.Count - 1; i >= 0; i--) assets[i].Dispose(); assets.Clear();
            if (Slots != null) Array.Clear(Slots, 0, Slots.Length);
        }
        // ResourcePath0x33BEEA0/0x33BEF70, authentic literals11754..11757. Resolution against
        // AbList/container index is mandatory; these formats are identifiers, not filesystem guesses.
        public static string DataPath(string name) => string.Format(CultureInfo.InvariantCulture, "Live/UVMovie/{0}/{0}", name);
        public static string TexturePath(string name, bool light, int index, int count)
        {
            if (count <= 0 || index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
            if (light) return DataPath(name) + "_tex";
            if (count > 10000) throw new InvalidDataException("Native UVMovie texture formatter cannot address more than 10000 atlases.");
            return DataPath(name) + "_tex_" + index.ToString(count <= 100 ? "00" : count <= 1000 ? "000" : "0000", CultureInfo.InvariantCulture);
        }

        public static HashSet<int> ReferencedConditionalSlots(IEnumerable<LiveTimelineWorkSheet> sheets, IReadOnlyList<LivePerformer> performers)
        {
            var ids = new HashSet<int>();
            if (sheets == null) return ids;
            // October0x4D3A5E0 scans every monitor key, before play-mode filtering. Its cumulative
            // match flag stays false after a rejected ChangeUVSetting. Keep this seemingly odd
            // behavior: selecting a later alternative as a new independent predicate is not native.
            foreach (var sheet in sheets)
            {
                if (sheet == null || sheet.monitorControlList == null) continue;
                foreach (var group in sheet.monitorControlList)
                {
                    if (group?.keys == null) continue;
                    foreach (var key in group.keys.thisList)
                    {
                        if (key == null) continue;
                        bool checkedId = false, matches = true;
                        foreach (var setting in key.ChangeUVSettingArray ?? Array.Empty<LiveTimelineKeyMonitorControlData.ChangeUVSetting>())
                        {
                            if (setting == null || !setting.IsChangeUVSetting || setting.DispID <= 0) { matches = false; continue; }
                            if (setting.ConditionArray == null) throw new InvalidDataException("Movie cast condition array missing.");
                            if (performers == null && setting.ConditionArray.Any(c => c != null && (c.CharaId > 0 || c.DressId > 0)))
                                throw new InvalidOperationException("Movie condition selection requires the original cast/dress context.");
                            int count = Math.Min(setting.ConditionArray.Length, performers?.Count ?? 0);
                            for (int n = 0; n < count; n++)
                            {
                                var c = setting.ConditionArray[n];
                                if (c == null) throw new InvalidDataException("Movie cast condition missing.");
                                // Loader0x4D3A933 ignores IsCheck; runtime material routing has its own predicate.
                                if (c.CharaId <= 0 && c.DressId <= 0) continue;
                                checkedId = true; var actor = performers[n];
                                if (actor == null || (c.CharaId > 0 && c.CharaId != actor.CharacterId)
                                    || (c.DressId > 0 && (actor.DressIds == null || actor.DressIds.Count == 0 || c.DressId != actor.DressIds[0])))
                                { matches = false; break; }
                            }
                            if (matches) { ids.Add(setting.DispID); break; }
                        }
                        if (!(checkedId && matches) && key.dispID > 0) ids.Add(key.dispID);
                        if (key.DispID2 > 0) ids.Add(key.DispID2);
                    }
                }
            }
            return ids;
        }
    }

    // Pairs native PPtrs with the references Unity imported from an exact container. Names
    // only validate an already selected hierarchy ordinal; they are never lookup identities.
    // This follows the same m_Component/m_Children contract as flare and EFFECT root binding.
    internal sealed class LiveEmbeddedAssetMap : IDisposable
    {
        readonly NativeFlareBundleReader reader;
        readonly Dictionary<NativeFlareBundleReader.Pointer, Object> objects = new Dictionary<NativeFlareBundleReader.Pointer, Object>();
        readonly Dictionary<Object, NativeFlareBundleReader.Pointer> pointers = new Dictionary<Object, NativeFlareBundleReader.Pointer>();
        readonly HashSet<NativeFlareBundleReader.Pointer> roots = new HashSet<NativeFlareBundleReader.Pointer>();
        bool disposed;
        public LiveEmbeddedAssetMap(NativeFlareBundleReader reader) { this.reader = reader ?? throw new ArgumentNullException(nameof(reader)); }
        public Object Resolve(LiveResourceLocation location, Type type, Func<LiveResourceLocation, Type, Object> load)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveEmbeddedAssetMap));
            var target = reader.Asset(location);
            try
            {
                if (!objects.ContainsKey(target))
                {
                    var sources = location.TraversalSource != null
                        ? (IReadOnlyList<LiveResourceLocation>)new[] { location.TraversalSource }
                        : reader.Containers(location.CatalogKey);
                    foreach (var source in sources)
                    {
                        var pointer = reader.Asset(source);
                        if (roots.Contains(pointer)) continue;
                        int kind = pointer.File.Class(pointer.Id);
                        Type rootType = kind == 1 ? typeof(GameObject) : kind == 114 ? typeof(ScriptableObject) : null;
                        if (rootType == null) continue;
                        Bind(pointer, load(source, rootType), 0);
                        roots.Add(pointer);
                    }
                }
                if (!objects.TryGetValue(target, out var result) || result == null || !type.IsInstanceOfType(result))
                    throw new InvalidDataException("No exact imported structural reference for native asset: " + location);
                return result;
            }
            catch { objects.Clear(); pointers.Clear(); roots.Clear(); throw; } // A partial graph never survives failed admission.
        }
        void Bind(NativeFlareBundleReader.Pointer pointer, Object imported, int depth)
        {
            if (pointer.Id == 0 || imported == null) return; // A lost managed field supplies no identity evidence.
            if (depth > 256 || objects.Count > 65536) throw new InvalidDataException("Native embedded reference graph exceeds its safety bound.");
            if (objects.TryGetValue(pointer, out var prior))
            {
                if (prior != imported) throw new InvalidDataException("Conflicting imported references for native PPtr: " + pointer);
                return;
            }
            int kind = pointer.File.Class(pointer.Id);
            if (kind == 1 && !(imported is GameObject) || kind == 21 && !(imported is Material)
                || (kind == 4 || kind == 224) && !(imported is Transform))
                throw new InvalidDataException("Imported structural reference has wrong native class: " + pointer);
            if (pointers.TryGetValue(imported, out var previous) && !previous.Equals(pointer))
                throw new InvalidDataException("One imported object maps to different native PPtrs: " + previous + " / " + pointer);
            objects.Add(pointer, imported); pointers[imported] = pointer;
            if (imported is GameObject go)
            {
                if (kind != 1) throw new InvalidDataException("Imported GameObject has wrong native class: " + pointer);
                BindHierarchy(pointer, go, depth + 1);
            }
            else if (kind == 114 && (imported is MonoBehaviour || imported is ScriptableObject))
            {
                if (!MatchesScript(pointer, imported.GetType())) throw new InvalidDataException("Imported script identity differs from native PPtr: " + pointer);
                BindFields(pointer.File, pointer.File.Object(pointer.Id), imported, depth + 1);
            }
            else if (imported is Renderer renderer)
            {
                // sharedMaterials is a reference array; do not inspect borrowed Material properties.
                BindValue(pointer.File, NativeFlareBundleReader.Required(pointer.File.Object(pointer.Id), "m_Materials"), renderer.sharedMaterials, depth + 1);
            }
        }
        void BindHierarchy(NativeFlareBundleReader.Pointer pointer, GameObject imported, int depth)
        {
            var fields = pointer.File.Object(pointer.Id);
            if (NativeFlareBundleReader.Text(NativeFlareBundleReader.Required(fields, "m_Name")) != imported.name)
                throw new InvalidDataException("Imported native hierarchy identity changed at its exact occurrence: " + pointer);
            var occurrences = new Dictionary<Type, int>();
            var components = imported.GetComponents<Component>();
            NativeFlareBundleReader.Pointer transform = default;
            foreach (var item in NativeFlareBundleReader.List(NativeFlareBundleReader.Required(fields, "m_Component")))
            {
                var component = pointer.File.Follow(NativeFlareBundleReader.Required(NativeFlareBundleReader.Map(item), "component"));
                if (component.Id == 0) continue;
                int kind = component.File.Class(component.Id);
                if (kind == 4 || kind == 224)
                {
                    if (transform.Id != 0) throw new InvalidDataException("Native embedded GameObject has multiple transforms.");
                    transform = component; Bind(component, imported.transform, depth); continue;
                }
                Type type = kind == 23 ? typeof(MeshRenderer) : kind == 137 ? typeof(SkinnedMeshRenderer)
                    : kind == 199 ? typeof(ParticleSystemRenderer) : kind == 96 ? typeof(TrailRenderer) : kind == 120 ? typeof(LineRenderer) : null;
                if (kind == 114)
                    foreach (var candidate in components)
                        if (candidate != null && MatchesScript(component, candidate.GetType())) { type = candidate.GetType(); break; }
                if (type == null) continue; // Missing managed scripts cannot prove a reference.
                occurrences.TryGetValue(type, out int ordinal); occurrences[type] = ordinal + 1;
                var matching = components.Where(value => value != null && value.GetType() == type).ToArray();
                if ((uint)ordinal >= (uint)matching.Length) throw new InvalidDataException("Imported native component occurrence is missing: " + component);
                Bind(component, matching[ordinal], depth);
            }
            if (transform.Id == 0) throw new InvalidDataException("Native embedded GameObject has no Transform.");
            var children = NativeFlareBundleReader.List(NativeFlareBundleReader.Required(transform.File.Object(transform.Id), "m_Children"));
            if (imported.transform.childCount != children.Count) throw new InvalidDataException("Imported native hierarchy child count differs: " + pointer);
            for (int i = 0; i < children.Count; i++)
            {
                var child = transform.File.Follow(children[i]);
                var owner = child.File.Follow(NativeFlareBundleReader.Required(child.File.Object(child.Id), "m_GameObject"));
                Bind(owner, imported.transform.GetChild(i).gameObject, depth);
            }
        }
        static bool MatchesScript(NativeFlareBundleReader.Pointer pointer, Type type)
        {
            if (pointer.File.Class(pointer.Id) != 114) return false;
            var script = pointer.File.Follow(NativeFlareBundleReader.Required(pointer.File.Object(pointer.Id), "m_Script"));
            if (script.Id == 0 || script.File.Class(script.Id) != 115) throw new InvalidDataException("Native embedded script has no MonoScript.");
            var fields = script.File.Object(script.Id);
            return NativeFlareBundleReader.Text(NativeFlareBundleReader.Required(fields, "m_ClassName")) == type.Name
                && NativeFlareBundleReader.Text(NativeFlareBundleReader.Required(fields, "m_Namespace")) == (type.Namespace ?? string.Empty)
                && NativeFlareBundleReader.Text(NativeFlareBundleReader.Required(fields, "m_AssemblyName")).Replace(".dll", string.Empty) == type.Assembly.GetName().Name;
        }
        void BindFields(NativeFlareBundleReader.File file, Dictionary<string, object> raw, object imported, int depth)
        {
            if (depth > 256) throw new InvalidDataException("Native embedded field traversal exceeds its safety bound.");
            foreach (var pair in raw)
            {
                if (!HasPointer(pair.Value)) continue;
                FieldInfo field = null;
                for (var type = imported.GetType(); type != null && type != typeof(Object); type = type.BaseType)
                {
                    field = type.GetField(pair.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                    if (field != null) break;
                }
                if (field == null || field.IsNotSerialized || !(field.IsPublic || field.IsDefined(typeof(SerializeField), false))) continue;
                BindValue(file, pair.Value, field.GetValue(imported), depth + 1);
            }
        }
        static bool HasPointer(object value)
        {
            if (value is Dictionary<string, object> map)
            {
                if (map.ContainsKey("m_FileID") && map.ContainsKey("m_PathID")) return true;
                foreach (var child in map.Values) if (HasPointer(child)) return true;
            }
            else if (value is List<object> list) foreach (var child in list) if (HasPointer(child)) return true;
            return false;
        }
        void BindValue(NativeFlareBundleReader.File file, object raw, object imported, int depth)
        {
            if (imported == null) return;
            if (depth > 256) throw new InvalidDataException("Native embedded field traversal exceeds its safety bound.");
            if (raw is Dictionary<string, object> map)
            {
                if (map.ContainsKey("m_FileID") && map.ContainsKey("m_PathID"))
                {
                    if (!(imported is Object value)) throw new InvalidDataException("Imported native PPtr field is not a Unity object.");
                    var pointer = file.Follow(map);
                    if (pointer.Id == 0 && value != null) throw new InvalidDataException("Imported reference differs from a native null PPtr.");
                    Bind(pointer, value, depth);
                }
                else BindFields(file, map, imported, depth);
            }
            else if (raw is List<object> list)
            {
                if (!(imported is IList values) || values.Count != list.Count) throw new InvalidDataException("Imported native reference array lost its ordinals.");
                for (int i = 0; i < list.Count; i++) BindValue(file, list[i], values[i], depth + 1);
            }
        }
        public void Dispose() { if (disposed) return; disposed = true; objects.Clear(); pointers.Clear(); roots.Clear(); }
    }

    // Local-only production provider. Uses the catalog and actual bundle container paths. It never
    // touches UmaDatabaseEntry.FilePath (which can download), unloads a borrowed bundle, or loads
    // an arbitrary first object. Main may instead inject its session-wide resource lease provider.
    public sealed class LiveMovieAssetProvider : ILiveMovieExactAssetProvider, IDisposable
    {
        private sealed class Bundle : IDisposable
        {
            public AssetBundle Value;
            public Stream Stream;
            public bool Owned;
            public void Dispose() { try { if (Owned && Value != null) Value.Unload(true); } finally { Stream?.Dispose(); Value = null; Stream = null; } }
        }
        private readonly IReadOnlyDictionary<string, UmaDatabaseEntry> catalog;
        private readonly LiveResourceIndex index;
        private readonly Dictionary<string, Bundle> bundles = new Dictionary<string, Bundle>(StringComparer.Ordinal);
        private readonly NativeFlareBundleReader native;
        private readonly LiveEmbeddedAssetMap embedded;
        private bool disposed;
        public LiveMovieAssetProvider(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, LiveResourceIndex index = null)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog)); this.index = index ?? new LiveResourceIndex(catalog.Keys);
            native = new NativeFlareBundleReader(catalog); embedded = new LiveEmbeddedAssetMap(native);
        }
        public IEnumerable<Object> ReadBundleAssets(UmaDatabaseEntry entry)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMovieAssetProvider));
            if (entry == null || !catalog.TryGetValue(entry.Name, out var admitted) || !ReferenceEquals(entry, admitted))
                throw new ArgumentException("The asset entry must belong to this live's exact catalog.", nameof(entry));
            // Prop/model readers share this provider's dependency handles. Loading through
            // UmaAssetManager again would duplicate bundles opened privately by the stage.
            return Open(entry.Name, new HashSet<string>(StringComparer.Ordinal)).Value.LoadAllAssets();
        }
        public LiveMovieAssetLease Acquire(string resourcePath, Type assetType)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMovieAssetProvider));
            var resolution = index.Resolve(resourcePath);
            if (resolution.Status != LiveResourceStatus.Found) throw new FileNotFoundException("UVMovie resource " + resolution.Status + ": " + resourcePath);
            var location = resolution.Location;
            var bundle = Open(location.CatalogKey, new HashSet<string>(StringComparer.Ordinal)).Value;
            string path = location.AssetPath;
            if (path == null)
            {
                var matches = bundle.GetAllAssetNames().Where(name => string.Equals(ResourceName(name), resourcePath, StringComparison.OrdinalIgnoreCase)).ToArray();
                if (matches.Length != 1) throw new InvalidDataException("UVMovie resource must have one exact container binding: " + resourcePath);
                path = matches[0];
            }
            return Acquire(new LiveResourceLocation(location.CatalogKey, path), assetType);
        }
        public LiveMovieAssetLease AcquireFromBundle(string catalogKey, string resourcePath, Type assetType)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMovieAssetProvider));
            if (string.IsNullOrEmpty(catalogKey) || string.IsNullOrEmpty(resourcePath))
                throw new ArgumentException("Explicit catalog and native resource paths are required.");
            var bundle = Open(catalogKey, new HashSet<string>(StringComparer.Ordinal)).Value;
            var matches = bundle.GetAllAssetNames().Where(path => string.Equals(ResourceName(path), resourcePath, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length != 1) throw new InvalidDataException("Native resource must have one exact container binding: " + resourcePath);
            return Acquire(new LiveResourceLocation(catalogKey, matches[0]), assetType);
        }
        public LiveMovieAssetLease Acquire(LiveResourceLocation location, Type assetType)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveMovieAssetProvider));
            if (location == null) throw new ArgumentNullException(nameof(location));
            if (assetType == null || !typeof(Object).IsAssignableFrom(assetType))
                throw new ArgumentException("A Unity asset type is required.", nameof(assetType));
            if (!location.IsExact)
                throw new ArgumentException("Exact loading requires a container or serialized object identity.", nameof(location));
            if (location.HasSerializedIdentity)
                return new LiveMovieAssetLease(embedded.Resolve(location, assetType, LoadExact));
            return new LiveMovieAssetLease(LoadExact(location, assetType));
        }
        private Object LoadExact(LiveResourceLocation location, Type assetType)
        {
            // Embedded traversal anchors may themselves be embedded references in another
            // exact source. The identity remains the target CAB/pathID across that chain.
            if (location.HasSerializedIdentity) return embedded.Resolve(location, assetType, LoadExact);
            var bundle = Open(location.CatalogKey, new HashSet<string>(StringComparer.Ordinal)).Value;
            string path = location.AssetPath;
            if (string.IsNullOrEmpty(path) || !bundle.GetAllAssetNames().Contains(path, StringComparer.Ordinal))
                throw new InvalidDataException("Exact asset is not in the indexed bundle container: " + path);
            var asset = bundle.LoadAsset(path, assetType);
            if (asset == null) throw new InvalidDataException("Native asset missing/type mismatch: " + path);
            // The provider owns only privately opened bundles. The caller releases consumers
            // before disposing this provider; borrowed AssetManager bundles stay untouched.
            return asset;
        }
        private Bundle Open(string key, HashSet<string> visiting)
        {
            if (bundles.TryGetValue(key, out var cached)) return cached;
            if (!visiting.Add(key)) throw new InvalidDataException("UVMovie bundle dependency cycle: " + key);
            if (!catalog.TryGetValue(key, out var entry)) throw new FileNotFoundException("Movie bundle is not in AbList: " + key);
            try
            {
                foreach (string dependency in (entry.Prerequisites ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) Open(dependency, visiting);
                var loaded = new Bundle();
                try
                {
                    if (UmaAssetManager.instance != null && UmaAssetManager.Exist(key)) loaded.Value = UmaAssetManager.Get(key);
                    else
                    {
                        if (!File.Exists(entry.Path)) throw new FileNotFoundException("Installed movie bundle is missing: " + key, entry.Path);
                        if (!entry.IsAssetBundle) throw new InvalidDataException("Movie catalog entry is not a bundle: " + key);
                        loaded.Owned = true;
                        if (entry.IsEncrypted)
                        { loaded.Stream = new UmaAssetBundleStream(entry.Path, entry.FKey); loaded.Value = AssetBundle.LoadFromStream(loaded.Stream); }
                        else loaded.Value = AssetBundle.LoadFromFile(entry.Path);
                    }
                    if (loaded.Value == null) throw new InvalidDataException("Unable to load installed movie bundle: " + key);
                    bundles.Add(key, loaded); return loaded;
                }
                catch { loaded.Dispose(); throw; }
            }
            finally { visiting.Remove(key); }
        }
        private static string ResourceName(string containerPath)
        {
            string path = containerPath.Replace('\\', '/');
            const string marker = "/resources/";
            int start = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (start >= 0) path = path.Substring(start + marker.Length);
            else
            {
                // Native flare/texture bundles retain SourceResources in their catalog key;
                // do not strip it or collapse to a basename shared by another bundle.
                const string sourceMarker = "/sourceresources/";
                start = path.IndexOf(sourceMarker, StringComparison.OrdinalIgnoreCase);
                if (start < 0) return null;
                path = path.Substring(start + 1);
            }
            int dot = path.LastIndexOf('.');
            return dot > path.LastIndexOf('/') ? path.Substring(0, dot) : path;
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            embedded.Dispose(); native.Dispose();
            var errors = new List<Exception>();
            foreach (var bundle in bundles.Values.Reverse())
                try { bundle.Dispose(); } catch (Exception error) { errors.Add(error); }
            bundles.Clear();
            if (errors.Count != 0) throw new AggregateException("Native asset provider cleanup failed.", errors);
        }
    }
}
