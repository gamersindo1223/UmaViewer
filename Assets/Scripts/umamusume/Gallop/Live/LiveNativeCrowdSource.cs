using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Raw = Gallop.Live.NativeFlareBundleReader;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    /// <summary>Exact crowd component/AssetHolder/PPtr reads, retaining provider leases.</summary>
    internal sealed class LiveNativeCrowdSource : IDisposable
    {
        internal sealed class Prefab
        {
            public GameObject Asset;
            public LiveResourceLocation Location;
            public string Name;
        }
        internal sealed class Controller
        {
            public Transform Transform;
            public int Frames;
            public bool Spread;
            public bool HasHolder;
            public Prefab Default, Random, Mob;
        }
        readonly Raw reader;
        readonly LiveResourceIndex index;
        readonly ILiveMovieExactAssetProvider provider;
        readonly List<IDisposable> leases = new List<IDisposable>();
        readonly Dictionary<Raw.Pointer, Object> assets = new Dictionary<Raw.Pointer, Object>();
        public LiveNativeCrowdSource(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, ILiveMovieExactAssetProvider assets)
        {
            if (catalog == null || assets == null) throw new ArgumentNullException("Native crowd requires the current catalog and exact asset provider.");
            reader = new Raw(catalog); index = new LiveResourceIndex(catalog.Keys); provider = assets;
        }
        internal Vector3 StageOffset(LiveResourceLocation controllerSource)
        {
            var found = new List<Raw.Pointer>();
            Visit(reader.Asset(controllerSource), null, (go, node) =>
            {
                foreach (var component in Components(go)) if (Raw.IsScript(component, "Gallop.Live", "StageController")) found.Add(component);
            });
            if (found.Count != 1) throw new InvalidDataException("Crowd offset requires one exact native StageController source.");
            var value = Raw.Map(Raw.Required(found[0].File.Object(found[0].Id), "_cyalumeOffsetPosition"));
            return new Vector3(Convert.ToSingle(Raw.Required(value, "x")), Convert.ToSingle(Raw.Required(value, "y")), Convert.ToSingle(Raw.Required(value, "z")));
        }
        internal List<Controller> Controllers(GameObject root, LiveResourceLocation source)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            var result = new List<Controller>();
            Visit(reader.Asset(source), root.transform, (go, node) =>
            {
                Raw.Pointer script = default, holder = default;
                foreach (var component in Components(go))
                {
                    if (Raw.IsScript(component, "Gallop.Live.Cyalume", "CyalumeController3D"))
                    { if (script.Id != 0) throw new InvalidDataException("Multiple native crowd controllers on one GameObject."); script = component; }
                    if (Raw.IsScript(component, "Gallop", "AssetHolder"))
                    { if (holder.Id != 0) throw new InvalidDataException("Multiple native crowd AssetHolders on one GameObject."); holder = component; }
                }
                if (script.Id == 0 || node == null || !node.gameObject.activeInHierarchy) return;
                // Native GetComponentInChildren excludes inactive GameObjects, but does
                // not exclude a disabled CyalumeController3D on an active GameObject.
                var fields = script.File.Object(script.Id);
                var value = new Controller { Transform = node,
                    Frames = Convert.ToInt32(Raw.Required(fields, "_animationFrameCount")),
                    Spread = Convert.ToBoolean(Raw.Required(fields, "_useUVAudienceSpread")), HasHolder = holder.Id != 0 };
                if (holder.Id != 0)
                {
                    var table = Raw.Map(Raw.Required(holder.File.Object(holder.Id), "_assetTable"));
                    var values = new Dictionary<string, Raw.Pointer>(StringComparer.Ordinal);
                    foreach (var item in Raw.List(Raw.Required(table, "list")))
                    {
                        var pair = Raw.Map(item);
                        values[Raw.Text(Raw.Required(pair, "Key"))] = holder.File.Follow(Raw.Required(pair, "Value"));
                    }
                    // CyalumeDefine exact holder keys, not renderer-name guesses.
                    value.Default = Held(values, "default"); value.Random = Held(values, "random"); value.Mob = Held(values, "mob");
                }
                result.Add(value);
            });
            return result;
        }
        Prefab Held(Dictionary<string, Raw.Pointer> values, string key)
        {
            if (!values.TryGetValue(key, out var pointer) || pointer.Id == 0) return null;
            if (pointer.File.Class(pointer.Id) != 1) throw new InvalidDataException("Crowd AssetHolder " + key + " is not a GameObject PPtr.");
            return new Prefab { Asset = Asset<GameObject>(pointer), Location = reader.Location(pointer),
                Name = Raw.Text(Raw.Required(pointer.File.Object(pointer.Id), "m_Name")) };
        }
        static List<Raw.Pointer> Components(Raw.Pointer go)
        {
            if (go.File == null || go.File.Class(go.Id) != 1) throw new InvalidDataException("Native crowd source is not GameObject.");
            var result = new List<Raw.Pointer>();
            foreach (var item in Raw.List(Raw.Required(go.File.Object(go.Id), "m_Component")))
            {
                var component = go.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (component.Id != 0) result.Add(component);
            }
            return result;
        }
        static void Visit(Raw.Pointer go, Transform instance, Action<Raw.Pointer, Transform> visit, int depth = 0)
        {
            if (depth > 256) throw new InvalidDataException("Native crowd hierarchy exceeds safety bound.");
            visit(go, instance); Raw.Pointer transform = default;
            foreach (var component in Components(go))
                if (component.File.Class(component.Id) == 4 || component.File.Class(component.Id) == 224) transform = component;
            if (transform.Id == 0) throw new InvalidDataException("Native crowd source lacks Transform.");
            var children = Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children"));
            if (instance != null && instance.childCount < children.Count) throw new InvalidDataException("Instantiated native crowd hierarchy lost authored children.");
            for (int i = 0; i < children.Count; i++)
            {
                var child = transform.File.Follow(children[i]);
                var childGo = child.File.Follow(Raw.Required(child.File.Object(child.Id), "m_GameObject"));
                var childNode = instance != null ? instance.GetChild(i) : null;
                if (childNode != null && childNode.name != Raw.Text(Raw.Required(childGo.File.Object(childGo.Id), "m_Name")))
                    throw new InvalidDataException("Native crowd sibling identity changed before binding, at ordinal " + i);
                Visit(childGo, childNode, visit, depth + 1);
            }
        }
        T Asset<T>(Raw.Pointer pointer) where T : Object
        {
            if (assets.TryGetValue(pointer, out var old)) return old as T ?? throw new InvalidDataException("Conflicting native crowd asset types.");
            var lease = provider.Acquire(reader.Location(pointer), typeof(T));
            if (lease == null) throw new InvalidDataException("Missing exact native crowd asset lease.");
            leases.Add(lease);
            var value = lease.Asset as T ?? throw new InvalidDataException("Native crowd asset type mismatch.");
            assets.Add(pointer, value); return value;
        }
        internal T Optional<T>(string resource) where T : Object
        {
            var resolved = index.Resolve(resource);
            if (resolved.Status == LiveResourceStatus.Missing) return null;
            if (resolved.Status != LiveResourceStatus.Found) throw new InvalidDataException("Ambiguous native crowd resource: " + resource);
            return Asset<T>(reader.Asset(resolved.Location));
        }
        public void Dispose()
        {
            for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
            leases.Clear(); assets.Clear(); reader.Dispose();
        }
    }
}
