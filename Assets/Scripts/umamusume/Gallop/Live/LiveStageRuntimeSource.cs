using System;
using System.Collections.Generic;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;
using Raw = Gallop.Live.NativeFlareBundleReader;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    // October dump.cs TDI28208: this is an authored carrier, not a new content preset.
    public static class NeonMaterialController
    {
        [Serializable]
        public sealed class NeonMaterialInfo
        {
            [SerializeField] private Material _mainMaterial;
            [SerializeField] private Material _backMaterial;
            public Material MainMaterial { get => _mainMaterial; set => _mainMaterial = value; }
            public Material BackMaterial { get => _backMaterial; set => _backMaterial = value; }
        }
    }

    /// <summary>Exact native controller PPtrs, independent of imported managed field loss.</summary>
    internal sealed class LiveStageRuntimeSource : IDisposable
    {
        internal sealed class Prefab
        {
            public int Ordinal;
            public string Name;
            public GameObject Asset;
            public LiveResourceLocation Source;
            internal Raw.Pointer Pointer;
            public string AuthoredName;
            // StartStageObject0x4DB1ADB..1C02 uses these TWO native prefab-role tokens.
            // These are not the legacy lantern/wash/beam/LED guesses over descendants.
            public bool Blink => Name.IndexOf("_blinklight", StringComparison.Ordinal) >= 0;
            public bool Beam => Name.IndexOf("_blinkbeamlight", StringComparison.Ordinal) >= 0;
        }

        readonly Raw reader;
        readonly ILiveMovieExactAssetProvider provider;
        readonly LiveResourceIndex index;
        readonly Dictionary<Raw.Pointer, Object> assets = new Dictionary<Raw.Pointer, Object>();
        readonly List<IDisposable> leases = new List<IDisposable>();
        readonly Dictionary<Raw.Pointer, IReadOnlyDictionary<string, Raw.Pointer>> holders = new Dictionary<Raw.Pointer, IReadOnlyDictionary<string, Raw.Pointer>>();
        readonly Dictionary<Raw.Pointer, int> reflectionKinds = new Dictionary<Raw.Pointer, int>();
        readonly LiveStageRuntimeSelection[] selections;
        bool disposed;
        public Prefab[] StageObjects { get; }
        public Prefab[] LaserObjects { get; }
        public Material[] Wash { get; }
        public Material[] Laser { get; }
        public Material[] Foot { get; }
        public Material[] Uv { get; }
        public Material[] AppTime { get; }
        public NeonMaterialController.NeonMaterialInfo[] Neon { get; }
        public MovieMaterialController.MovieMaterialInfo[] Movies { get; }
        public LiveResourceLocation ControllerSource { get; }
        public GameObject[] AnimationObjects { get; }
        public StageObjectUnit[] Units { get; }

        public LiveStageRuntimeSource(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog,
            ILiveMovieExactAssetProvider provider, LiveResourceLocation controllerSource)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            this.provider = provider ?? throw new ArgumentNullException(nameof(provider));
            reader = new Raw(catalog); index = new LiveResourceIndex(catalog.Keys);
            try
            {
                var root = reader.Asset(controllerSource);
                ControllerSource = reader.Location(root);
                var scripts = new List<Raw.Pointer>();
                FindController(root, scripts);
                if (scripts.Count != 1)
                    throw new InvalidDataException("Exact stage prefab must contain one Gallop.Live.StageController/umamusume, found " + scripts.Count);
                var script = scripts[0]; var fields = script.File.Object(script.Id);
                StageObjects = Prefabs(script, fields, "_stageObjects");
                var selected = Raw.List(Raw.Required(fields, "_stageObjectSelects"));
                selections = new LiveStageRuntimeSelection[selected.Count];
                for (int i = 0; i < selected.Count; i++)
                {
                    var row = Raw.Map(selected[i]);
                    selections[i] = new LiveStageRuntimeSelection(Raw.Text(Raw.Required(row, "_prefabName")),
                        Convert.ToInt32(Raw.Required(row, "_condition")), Convert.ToInt32(Raw.Required(row, "_selectIndex")),
                        Prefabs(script, row, "_stageObjectArray"));
                }
                LaserObjects = Prefabs(script, fields, "_laserObjects");
                var animation = Raw.List(Raw.Required(fields, "_animationObjects"));
                AnimationObjects = new GameObject[animation.Count];
                for (int i = 0; i < animation.Count; i++) AnimationObjects[i] = Asset<GameObject>(script.File.Follow(animation[i]));
                var units = Raw.List(Raw.Required(fields, "_stageObjectUnits"));
                Units = new StageObjectUnit[units.Count];
                for (int i = 0; i < units.Count; i++)
                {
                    var row = Raw.Map(units[i]); var names = new List<string>();
                    foreach (var child in Raw.List(Raw.Required(row, "ChildObjects")))
                    {
                        var reference = script.File.Follow(child); if (reference.Id == 0) continue;
                        if (reference.File.Class(reference.Id) != 1) throw new InvalidDataException("Stage unit child is not a native GameObject.");
                        names.Add(Raw.Text(Raw.Required(reference.File.Object(reference.Id), "m_Name")));
                    }
                    foreach (var name in Raw.List(Raw.Required(row, "_childObjectNames"))) names.Add(Raw.Text(name));
                    Units[i] = new StageObjectUnit { UnitName = Raw.Text(Raw.Required(row, "UnitName")),
                        ChildObjects = Array.Empty<GameObject>(), _childObjectNames = names.ToArray() };
                }
                Wash = Materials(script, fields, "_washLightMaterials");
                Laser = Materials(script, fields, "_laserMaterials");
                Foot = Materials(script, fields, "_footLightMaterials");
                Uv = Materials(script, fields, "_uvScrollLightMaterials");
                AppTime = Materials(script, fields, "_appTimeMaterialArray");
                var neon = Raw.List(Raw.Required(fields, "_neonMaterialInfos"));
                Neon = new NeonMaterialController.NeonMaterialInfo[neon.Count];
                for (int i = 0; i < neon.Count; i++)
                {
                    var row = Raw.Map(neon[i]);
                    Neon[i] = new NeonMaterialController.NeonMaterialInfo {
                        MainMaterial = Asset<Material>(script.File.Follow(Raw.Required(row, "_mainMaterial"))),
                        BackMaterial = Asset<Material>(script.File.Follow(Raw.Required(row, "_backMaterial"))) };
                }
                var movies = Raw.List(Raw.Required(fields, "_movieMaterialInfos"));
                Movies = new MovieMaterialController.MovieMaterialInfo[movies.Count];
                for (int i = 0; i < movies.Count; i++)
                {
                    var row = Raw.Map(movies[i]);
                    Movies[i] = new MovieMaterialController.MovieMaterialInfo {
                        MovieMaterial = Asset<Material>(script.File.Follow(Raw.Required(row, "_movieMaterial"))),
                        Type = (MovieMaterialController.MovieType)Convert.ToInt32(Raw.Required(row, "_movieType")),
                        RenderOrder = Convert.ToInt32(Raw.Required(row, "_renderOrder")) };
                }
            }
            catch { Dispose(); throw; }
        }

        static void FindController(Raw.Pointer gameObject, List<Raw.Pointer> found)
        {
            if (gameObject.File == null || gameObject.File.Class(gameObject.Id) != 1)
                throw new InvalidDataException("Stage controller source PPtr is not a GameObject.");
            var fields = gameObject.File.Object(gameObject.Id); Raw.Pointer transform = default;
            foreach (var item in Raw.List(Raw.Required(fields, "m_Component")))
            {
                var component = gameObject.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (component.File == null) continue;
                int kind = component.File.Class(component.Id);
                if (kind == 4 || kind == 224) transform = component;
                else if (Raw.IsScript(component, "Gallop.Live", "StageController")) found.Add(component);
            }
            if (transform.File == null) throw new InvalidDataException("Native stage object has no Transform.");
            foreach (var item in Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children")))
            {
                var child = transform.File.Follow(item);
                FindController(child.File.Follow(Raw.Required(child.File.Object(child.Id), "m_GameObject")), found);
            }
        }

        Prefab[] Prefabs(Raw.Pointer script, Dictionary<string, object> fields, string name)
        {
            var source = Raw.List(Raw.Required(fields, name)); var result = new Prefab[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                var pointer = script.File.Follow(source[i]);
                if (pointer.Id == 0) continue; // A null slot is not a missing ordinal.
                if (pointer.File.Class(pointer.Id) != 1) throw new InvalidDataException(name + " PPtr is not a GameObject.");
                string authored = Raw.Text(Raw.Required(pointer.File.Object(pointer.Id), "m_Name"));
                result[i] = new Prefab { Ordinal = i, Asset = Asset<GameObject>(pointer), Source = reader.Location(pointer, ControllerSource), Pointer = pointer,
                    Name = authored, AuthoredName = authored };
            }
            return result;
        }
        Material[] Materials(Raw.Pointer script, Dictionary<string, object> fields, string name)
        {
            var source = Raw.List(Raw.Required(fields, name)); var result = new Material[source.Count];
            for (int i = 0; i < result.Length; i++) result[i] = Asset<Material>(script.File.Follow(source[i]));
            return result;
        }
        T Asset<T>(Raw.Pointer pointer) where T : Object
        {
            if (pointer.Id == 0) return null;
            if (assets.TryGetValue(pointer, out var existing))
                return existing as T ?? throw new InvalidDataException("One native PPtr was requested with conflicting types: " + pointer);
            var lease = provider.Acquire(reader.Location(pointer, ControllerSource), typeof(T));
            if (lease == null) throw new InvalidDataException("Native stage asset provider returned no lease: " + pointer);
            leases.Add(lease);
            if (!(lease.Asset is T value)) throw new InvalidDataException("Native stage PPtr type mismatch: " + pointer);
            assets.Add(pointer, value); return value;
        }
        internal sealed class LiveStageRuntimeSelection
        {
            internal readonly string Name;
            internal readonly int Condition, Index;
            internal readonly Prefab[] Choices;
            internal LiveStageRuntimeSelection(string name, int condition, int index, Prefab[] choices)
            { Name = name; Condition = condition; Index = index; Choices = choices; }
        }
        public IReadOnlyList<Prefab> SelectStageObjects(IReadOnlyDictionary<int, int> external, Func<int, int, int> random)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveStageRuntimeSource));
            if (random == null) throw new ArgumentNullException(nameof(random));
            var result = new List<Prefab>(StageObjects);
            var chosen = new List<(string Name, Prefab Prefab)>();
            for (int i = 0; i < selections.Length; i++)
            {
                var selection = selections[i];
                if (selection == null || string.IsNullOrEmpty(selection.Name) || selection.Choices.Length == 0) continue;
                int condition = selection.Condition, index = selection.Index;
                if (external != null && external.TryGetValue(i, out int specified))
                { condition = specified >= 0 ? 1 : 0; index = specified; }
                index = ResolveSelectionIndex(condition, index, selection.Choices.Length, random);
                var prefab = selection.Choices[index]; if (prefab == null) continue;
                chosen.Add((selection.Name, prefab));
                result.Add(new Prefab { Ordinal = result.Count, Asset = prefab.Asset, Pointer = prefab.Pointer,
                    Source = prefab.Source, Name = selection.Name, AuthoredName = prefab.AuthoredName });
            }
            //0x4DB3560 returns the FIRST enabled select whose selected asset is identical,
            // including original _stageObjects that also reference that exact prefab.
            for (int i = 0; i < result.Count; i++)
            {
                var prefab = result[i]; if (prefab == null) continue;
                foreach (var selection in chosen)
                    if (selection.Prefab.Pointer.Equals(prefab.Pointer))
                    { result[i] = new Prefab { Ordinal = i, Asset = prefab.Asset, Pointer = prefab.Pointer,
                        Source = prefab.Source, AuthoredName = prefab.AuthoredName, Name = selection.Name }; break; }
            }
            return result.AsReadOnly();
        }
        internal static int ResolveSelectionIndex(int condition, int index, int length, Func<int, int, int> random)
        {
            // StageObjectSelect.Initialize0x4E093B0. Unknown conditions and out-of-range
            // Direct select fall back to ordinal0 in native, not a guessed replacement.
            if (length <= 0) return -1;
            if (condition == 0) index = random(0, length);
            else if (condition != 1) index = 0;
            return index < 0 || index >= length ? 0 : index;
        }

        public IReadOnlyDictionary<string, Raw.Pointer> AssetHolderEntries(Prefab prefab)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (holders.TryGetValue(prefab.Pointer, out var cached)) return cached;
            var result = new Dictionary<string, Raw.Pointer>(StringComparer.Ordinal);
            var root = prefab.Pointer; var fields = root.File.Object(root.Id); Raw.Pointer holder = default;
            foreach (var item in Raw.List(Raw.Required(fields, "m_Component")))
            {
                var component = root.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (Raw.IsScript(component, "Gallop", "AssetHolder"))
                { if (holder.Id != 0) throw new InvalidDataException("Multiple native root AssetHolders: " + prefab.Name); holder = component; }
            }
            if (holder.Id != 0)
            {
                var table = Raw.Map(Raw.Required(holder.File.Object(holder.Id), "_assetTable"));
                foreach (var item in Raw.List(Raw.Required(table, "list")))
                {
                    var pair = Raw.Map(item); string key = Raw.Text(Raw.Required(pair, "Key"));
                    result[key] = holder.File.Follow(Raw.Required(pair, "Value")); // Native DataDic: last duplicate wins.
                }
            }
            holders.Add(prefab.Pointer, result); return result;
        }
        public Prefab ResolveHeldPrefab(Prefab controller, string key, int ordinal)
        {
            var entries = AssetHolderEntries(controller);
            if (!entries.TryGetValue(key, out var pointer) || pointer.Id == 0) return null;
            if (pointer.File.Class(pointer.Id) != 1) throw new InvalidDataException("Native AssetHolder slot is not GameObject: " + controller.Name + "/" + key);
            string name = Raw.Text(Raw.Required(pointer.File.Object(pointer.Id), "m_Name"));
            return new Prefab { Ordinal = ordinal, Pointer = pointer, Source = reader.Location(pointer, ControllerSource),
                Asset = Asset<GameObject>(pointer), Name = name, AuthoredName = name };
        }

        public int ReflectionKinds(LiveResourceLocation source)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveStageRuntimeSource));
            var pointer = reader.Asset(source);
            if (reflectionKinds.TryGetValue(pointer, out int value)) return value;
            value = ReflectionKinds(pointer); reflectionKinds.Add(pointer, value); return value;
        }
        static int ReflectionKinds(Raw.Pointer root)
        {
            int result = 0; var fields = root.File.Object(root.Id); Raw.Pointer transform = default;
            foreach (var item in Raw.List(Raw.Required(fields, "m_Component")))
            {
                var component = root.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (component.Id == 0) continue;
                int kind = component.File.Class(component.Id);
                if (kind == 4 || kind == 224) transform = component;
                else if (Raw.IsScript(component, "Gallop", "MirrorReflection")) result |= 1;
                else if (Raw.IsScript(component, "Gallop", "WaterReflection")) result |= 2;
                else if (Raw.IsScript(component, "Gallop.Live", "StageFovShift")) result |= 4;
            }
            if (transform.Id != 0) foreach (var item in Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children")))
            {
                var child = transform.File.Follow(item);
                result |= ReflectionKinds(child.File.Follow(Raw.Required(child.File.Object(child.Id), "m_GameObject")));
            }
            return result;
        }

        public LiveResourceLocation ExactPrefabSource(string nativePath)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveStageRuntimeSource));
            var resolved = index.Resolve(nativePath);
            if (resolved.Status != LiveResourceStatus.Found)
                throw new InvalidDataException("Native prop source must resolve exactly: " + nativePath + " (" + resolved.Status + ")");
            var pointer = reader.Asset(resolved.Location);
            if (pointer.File.Class(pointer.Id) != 1) throw new InvalidDataException("Native prop source is not a GameObject: " + nativePath);
            return reader.Location(pointer, ControllerSource);
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
            leases.Clear(); assets.Clear(); holders.Clear(); reflectionKinds.Clear(); reader.Dispose();
        }
    }

    /// <summary>All reserved outfits are receivers; visibility stays with their existing owners.</summary>
    public sealed class LiveStageRuntimeActors : ILiveProjectionActors, ILiveProjectionReceiverMetadata
    {
        readonly IReadOnlyList<LiveActiveOutfitOwner> actors;
        readonly List<Renderer> renderers = new List<Renderer>();
        readonly Dictionary<(Renderer, int), Material> sources = new Dictionary<(Renderer, int), Material>();
        readonly Dictionary<Renderer, Material[]> stageSources = new Dictionary<Renderer, Material[]>();
        readonly HashSet<Renderer> seen = new HashSet<Renderer>();
        readonly Dictionary<Transform, bool> propOwnedMemo = new Dictionary<Transform, bool>();
        readonly List<int> cachedModelRendererCounts = new List<int>();
        int lastRefreshFrame = -1;
        bool dirty = true;
        public LiveStageRuntimeActors(IReadOnlyList<LiveActiveOutfitOwner> actors)
        { this.actors = actors ?? throw new ArgumentNullException(nameof(actors)); }
        public void AddRoot(GameObject root)
        {
            if (root == null) return;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                if (!stageSources.ContainsKey(renderer)) { stageSources.Add(renderer, renderer.sharedMaterials); dirty = true; }
        }
        public void RemoveRoot(GameObject root)
        {
            if (root == null) return;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                if (stageSources.Remove(renderer)) dirty = true;
        }
        public void Refresh()
        {
            renderers.Clear(); sources.Clear(); seen.Clear(); propOwnedMemo.Clear(); cachedModelRendererCounts.Clear();
            foreach (var pair in stageSources)
                if (pair.Key != null)
                    for (int slot = 0; slot < pair.Value.Length; slot++) sources[(pair.Key, slot)] = pair.Value[slot];
            for (int a = 0; a < actors.Count; a++)
            {
                var actor = actors[a];
                if (actor == null) continue;
                var models = actor.Models;
                for (int m = 0; m < models.Count; m++)
                {
                    var model = models[m];
                    if (model == null || model.IsDisposed) { cachedModelRendererCounts.Add(-1); continue; }
                    var modelRenderers = model.AllRenderers;
                    cachedModelRendererCounts.Add(modelRenderers.Count);
                    for (int r = 0; r < modelRenderers.Count; r++)
                    {
                        var renderer = modelRenderers[r];
                        if (renderer != null && !LiveLoadedModelParts.IsPropOwned(renderer.transform, propOwnedMemo) && seen.Add(renderer))
                            renderers.Add(renderer);
                    }
                    if (model.Materials == null) continue;
                    var slots = model.Materials.Slots;
                    for (int s = 0; s < slots.Count; s++)
                    {
                        var slot = slots[s];
                        if (slot.Renderer != null && !LiveLoadedModelParts.IsPropOwned(slot.Renderer.transform, propOwnedMemo))
                            sources[(slot.Renderer, slot.Slot)] = slot.Source;
                    }
                }
            }
            seen.Clear();
            propOwnedMemo.Clear();
            dirty = false;
            if (Application.isPlaying) lastRefreshFrame = Time.frameCount;
        }
        bool HasModelRendererCountChanged()
        {
            int idx = 0;
            for (int a = 0; a < actors.Count; a++)
            {
                var actor = actors[a];
                if (actor == null) continue;
                var models = actor.Models;
                for (int m = 0; m < models.Count; m++)
                {
                    var model = models[m];
                    int count = (model == null || model.IsDisposed) ? -1 : model.AllRenderers.Count;
                    if (idx >= cachedModelRendererCounts.Count || cachedModelRendererCounts[idx] != count) return true;
                    idx++;
                }
            }
            return idx != cachedModelRendererCounts.Count;
        }
        public void RefreshForFrame()
        {
            if (!Application.isPlaying) { Refresh(); return; }
            int frame = Time.frameCount;
            if (!dirty && lastRefreshFrame == frame) return;
            if (dirty || HasModelRendererCountChanged()) Refresh();
            else lastRefreshFrame = frame;
        }
        public IReadOnlyList<Renderer> Renderers { get { RefreshForFrame(); return renderers; } }
        public Material GetNativeMaterial(Renderer renderer, int slot)
        {
            // Read the imported native source, not the viewer clone's averaged/renamed shader.
            return renderer != null && sources.TryGetValue((renderer, slot), out var material) ? material : null;
        }
        public bool TryGetPosition(int originalSlot, out Vector3 position)
        {
            position = default;
            if ((uint)originalSlot >= (uint)actors.Count || actors[originalSlot] == null) return false;
            var root = actors[originalSlot].CurrentContainer?.LiveLocator?.liveRootTransform;
            if (root == null) return false;
            position = root.position; return true;
        }
    }
}
