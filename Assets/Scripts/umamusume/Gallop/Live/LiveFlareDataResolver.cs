using System;
using System.Collections.Generic;
using System.IO;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Raw = Gallop.Live.NativeFlareBundleReader;

namespace Gallop.Live
{
    // Keyed by the imported component's exact prefab/PPtr, never a stage name, flare basename,
    // atlas preset or arbitrary first asset. Consumers retain the lease until unregistering it.
    public interface ILiveFlareDataResolver
    {
        LiveFlareDataLease Acquire(CustomLensFlare flare);
    }
    public sealed class LiveFlareDataLease : IDisposable
    {
        private Action _release;
        public LensFlareData Data { get; }
        public LiveFlareDataLease(LensFlareData data, Action release = null)
        { Data = data != null ? data : throw new ArgumentNullException(nameof(data)); _release = release; }
        public void Dispose() { var release = _release; _release = null; release?.Invoke(); }
    }
    public sealed class LiveImportedFlareDataResolver : ILiveFlareDataResolver
    {
        public LiveFlareDataLease Acquire(CustomLensFlare flare)
        {
            if (flare == null) throw new ArgumentNullException(nameof(flare));
            Validate(flare.Flare, flare.name);
            return new LiveFlareDataLease(flare.Flare);
        }
        public static void Validate(LensFlareData data, string context)
        {
            if (data == null || data.Texture == null || data.ElementArray == null)
                throw new InvalidOperationException("Native flare atlas/element reference was not resolved for " + context + ".");
            if ((int)data.TextureLayout < 0 || (int)data.TextureLayout > 5)
                throw new InvalidOperationException("Unsupported native flare atlas layout for " + context + ".");
        }
    }

    /// <summary>
    /// Installed native bundle fallback for a lost CustomLensFlare.Flare reference. Reads the
    /// actual serialized prefab, follows its Flare PPtr through dependency CAB identities and
    /// decodes the original LensFlareData fields. Textures are acquired by exact container identity
    /// from the ordinary local provider; this resolver never imports, downloads or unloads a bundle.
    /// </summary>
    public sealed class LiveNativeFlareDataResolver : ILiveFlareDataResolver, IDisposable
    {
        private sealed class RootBinding : IDisposable
        {
            public LiveNativeFlareDataResolver Owner;
            public GameObject Root;
            public LiveResourceLocation Source;
            public readonly Dictionary<CustomLensFlare, Raw.Pointer> Pointers = new Dictionary<CustomLensFlare, Raw.Pointer>();
            public bool Resolved;
            public void Dispose() { var owner = Owner; Owner = null; owner?._roots.Remove(this); Pointers.Clear(); }
        }
        private sealed class Entry
        {
            public LensFlareData Data;
            public LiveMovieAssetLease Texture;
            public int Users;
        }
        private readonly Raw _native;
        private readonly ILiveMovieExactAssetProvider _provider;
        private readonly List<RootBinding> _roots = new List<RootBinding>();
        private readonly Dictionary<Raw.Pointer, Entry> _data = new Dictionary<Raw.Pointer, Entry>();
        private bool _disposed;
        public int ResolvedDataCount => _data.Count;
        public int BoundRootCount => _roots.Count;

        public LiveNativeFlareDataResolver(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog,
            ILiveMovieExactAssetProvider provider)
            : this(catalog, provider, null) { }

        // Stream injection is also used by isolated read-only native tests. Production never
        // supplies a writer; the default reader uses entry.Path/FKey and FileAccess.Read.
        public LiveNativeFlareDataResolver(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog,
            ILiveMovieExactAssetProvider provider, Func<UmaDatabaseEntry, Stream> readOnlyBundleStream)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _native = new Raw(catalog, readOnlyBundleStream);
        }

        public IDisposable BindRoot(GameObject instance, LiveResourceLocation exactPrefabSource)
        {
            ThrowIfDisposed();
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            if (exactPrefabSource == null) throw new ArgumentNullException(nameof(exactPrefabSource));
            foreach (var root in _roots)
                if (root.Root == instance) throw new InvalidOperationException("A flare root already has an exact native source binding.");
            var binding = new RootBinding { Owner = this, Root = instance, Source = exactPrefabSource };
            _roots.Add(binding); return binding;
        }

        public LiveFlareDataLease Acquire(CustomLensFlare flare)
        {
            ThrowIfDisposed();
            if (flare == null) throw new ArgumentNullException(nameof(flare));
            if (flare.Flare != null && flare.Flare.Texture != null && flare.Flare.ElementArray != null)
            {
                LiveImportedFlareDataResolver.Validate(flare.Flare, flare.name);
                return new LiveFlareDataLease(flare.Flare); // borrowed native import, never destroyed here.
            }
            RootBinding selected = null;
            foreach (var root in _roots)
            {
                if (root.Root == null || !flare.transform.IsChildOf(root.Root.transform)) continue;
                // The most specific explicitly bound prefab owns nested/dynamic prop instances.
                if (selected == null || root.Root.transform.IsChildOf(selected.Root.transform)) selected = root;
            }
            if (selected == null) throw new InvalidOperationException("Lost flare data requires its exact source prefab binding before registration: " + flare.name);
            if (!selected.Resolved)
            {
                var nativeRoot = _native.Asset(selected.Source);
                try { BindHierarchy(selected, nativeRoot, selected.Root.transform, true); selected.Resolved = true; }
                catch { selected.Pointers.Clear(); throw; }
            }
            if (!selected.Pointers.TryGetValue(flare, out var pointer) || pointer.Id == 0)
                throw new InvalidDataException("The exact native prefab has no LensFlareData reference for imported component: " + flare.name);
            return Retain(pointer);
        }

        public LiveFlareDataLease Acquire(LiveResourceLocation exactFlareDataSource)
        {
            ThrowIfDisposed();
            return Retain(_native.Asset(exactFlareDataSource));
        }

        private LiveFlareDataLease Retain(Raw.Pointer pointer)
        {
            if (!_data.TryGetValue(pointer, out var entry))
            {
                if (!Raw.IsScript(pointer, "Gallop.RenderPipeline", "LensFlareData"))
                    throw new InvalidDataException("Native flare PPtr does not name Gallop.RenderPipeline.LensFlareData/umamusume: " + pointer);
                var fields = pointer.File.Object(pointer.Id);
                var texturePointer = pointer.File.Follow(Raw.Required(fields, "Texture"));
                if (texturePointer.File == null || texturePointer.File.Class(texturePointer.Id) != 28)
                    throw new InvalidDataException("Native LensFlareData Texture PPtr is missing/not Texture2D: " + pointer);
                var textureLease = _provider.Acquire(_native.Location(texturePointer), typeof(Texture2D));
                LensFlareData data = null;
                try
                {
                    if (textureLease == null || !(textureLease.Asset is Texture2D texture))
                        throw new InvalidDataException("Exact native flare atlas did not load as Texture2D: " + texturePointer);
                    data = ScriptableObject.CreateInstance<LensFlareData>();
                    data.hideFlags = HideFlags.HideAndDontSave;
                    data.name = Raw.Text(Raw.Required(fields, "m_Name"));
                    data.TextureLayout = (LensFlareData.Layout)Convert.ToInt32(Raw.Required(fields, "TextureLayout"));
                    data.Texture = texture; data.UseFog = Convert.ToBoolean(Raw.Required(fields, "UseFog"));
                    var elements = Raw.List(Raw.Required(fields, "ElementArray")); data.ElementArray = new LensFlareData.Element[elements.Count];
                    for (int i = 0; i < elements.Count; i++)
                    {
                        var element = Raw.Map(elements[i]); var color = Raw.Map(Raw.Required(element, "Color"));
                        data.ElementArray[i] = new LensFlareData.Element
                        {
                            ImageIndex = Convert.ToInt32(Raw.Required(element, "ImageIndex")),
                            Position = Number(element, "Position"), Size = Number(element, "Size"),
                            Color = new Color(Number(color, "r"), Number(color, "g"), Number(color, "b"), Number(color, "a")),
                            UseLightColor = Convert.ToBoolean(Raw.Required(element, "UseLightColor")),
                            Rotate = Convert.ToBoolean(Raw.Required(element, "Rotate")), Zoom = Convert.ToBoolean(Raw.Required(element, "Zoom")),
                            Fade = Convert.ToBoolean(Raw.Required(element, "Fade"))
                        };
                    }
                    LiveImportedFlareDataResolver.Validate(data, pointer.ToString());
                    entry = new Entry { Data = data, Texture = textureLease }; _data.Add(pointer, entry);
                }
                catch { CoreUtils.Destroy(data); textureLease?.Dispose(); throw; }
            }
            entry.Users++;
            return new LiveFlareDataLease(entry.Data, () => Release(pointer, entry));
        }
        private static float Number(Dictionary<string, object> fields, string name) => Convert.ToSingle(Raw.Required(fields, name));
        private void Release(Raw.Pointer pointer, Entry entry)
        {
            if (--entry.Users != 0) return;
            _data.Remove(pointer);
            try { CoreUtils.Destroy(entry.Data); }
            finally { entry.Texture?.Dispose(); entry.Texture = null; }
        }

        private static void BindHierarchy(RootBinding binding, Raw.Pointer nativeGameObject, Transform instance, bool root)
        {
            if (nativeGameObject.File == null || nativeGameObject.File.Class(nativeGameObject.Id) != 1)
                throw new InvalidDataException("Native flare root/child PPtr does not name a GameObject.");
            var gameObject = nativeGameObject.File.Object(nativeGameObject.Id);
            if (!root && Raw.Text(Raw.Required(gameObject, "m_Name")) != instance.name)
                throw new InvalidDataException("Imported flare hierarchy differs from its exact native prefab at " + instance.name);
            Raw.Pointer transform = default; var flarePointers = new List<Raw.Pointer>();
            foreach (var item in Raw.List(Raw.Required(gameObject, "m_Component")))
            {
                var component = nativeGameObject.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (component.File == null) continue;
                int cls = component.File.Class(component.Id);
                if (cls == 4 || cls == 224) transform = component;
                else if (cls == 114 && Raw.IsScript(component, "Gallop.RenderPipeline", "CustomLensFlare"))
                    flarePointers.Add(component.File.Follow(Raw.Required(component.File.Object(component.Id), "Flare")));
            }
            var imported = instance.GetComponents<CustomLensFlare>();
            if (imported.Length != flarePointers.Count)
                throw new InvalidDataException("Imported CustomLensFlare component count differs from native prefab at " + instance.name);
            for (int i = 0; i < imported.Length; i++) binding.Pointers.Add(imported[i], flarePointers[i]);
            if (transform.File == null) throw new InvalidDataException("Native flare GameObject has no transform.");
            var children = Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children"));
            if (instance.childCount < children.Count) throw new InvalidDataException("Imported flare hierarchy is missing authored children at " + instance.name);
            for (int i = 0; i < children.Count; i++)
            {
                var childTransform = transform.File.Follow(children[i]);
                var childGameObject = childTransform.File.Follow(Raw.Required(childTransform.File.Object(childTransform.Id), "m_GameObject"));
                BindHierarchy(binding, childGameObject, instance.GetChild(i), false);
            }
        }
        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(LiveNativeFlareDataResolver)); }
        public void Dispose()
        {
            if (_disposed) return;
            // A caller must unregister cameras/flares first. Do not silently invalidate materials
            // or atlases still referenced by a live draw when teardown ordering is wrong.
            if (_data.Count != 0) throw new InvalidOperationException("Dispose flare-data leases before their native resolver.");
            foreach (var root in _roots.ToArray()) root.Dispose();
            _native.Dispose(); _disposed = true;
        }
    }
}
