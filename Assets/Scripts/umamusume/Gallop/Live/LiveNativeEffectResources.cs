using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;
using Raw = Gallop.Live.NativeFlareBundleReader;

namespace Gallop.Live
{
    public interface ILiveNativeEffectResources : IDisposable
    {
        LiveNativeEffectResources.Prefab Acquire(LiveNativeEffectPlan.Entry entry);
    }

    /// <summary>Local-only exact resource/PPtr closure for timeline EFFECT prefabs.
    /// The engine's imported null reference is never evidence for an invented material.</summary>
    public sealed class LiveNativeEffectResources : ILiveNativeEffectResources
    {
        public sealed class MaterialSlot
        {
            public Material Material { get; }
            public string NativeShaderName { get; }
            public long NativeShaderPathId { get; }
            public LiveResourceLocation Source { get; }
            public bool DormantOnly { get; }
            public string NativeMaterialPointer { get; }
            public MaterialSlot(Material material, string shader, long shaderId, LiveResourceLocation source,
                bool dormantOnly = false, string nativeMaterialPointer = null)
            { Material = material; NativeShaderName = shader; NativeShaderPathId = shaderId; Source = source;
                DormantOnly = dormantOnly; NativeMaterialPointer = nativeMaterialPointer; }
        }
        public sealed class RendererSource
        {
            public int[] ChildOrdinals { get; }
            public string[] ChildNames { get; }
            public Type RendererType { get; }
            public int ComponentOrdinal { get; }
            public IReadOnlyList<MaterialSlot> Materials { get; }
            public long NativePathId { get; }
            public RendererSource(int[] ordinals, string[] names, Type type, int ordinal,
                MaterialSlot[] materials, long pathId)
            {
                if (ordinals == null || names == null || ordinals.Length != names.Length || type == null
                    || !typeof(Renderer).IsAssignableFrom(type) || ordinal < 0 || materials == null || pathId == 0)
                    throw new ArgumentException("Explicit native EFFECT renderer occurrence is incomplete.");
                ChildOrdinals = (int[])ordinals.Clone(); ChildNames = (string[])names.Clone(); RendererType = type; ComponentOrdinal = ordinal;
                Materials = Array.AsReadOnly((MaterialSlot[])materials.Clone()); NativePathId = pathId;
            }
            public Renderer Resolve(GameObject instance)
            {
                var node = instance.transform;
                for (int i = 0; i < ChildOrdinals.Length; i++)
                {
                    if ((uint)ChildOrdinals[i] >= (uint)node.childCount)
                        throw new InvalidDataException("Imported EFFECT hierarchy lost a native child ordinal.");
                    node = node.GetChild(ChildOrdinals[i]);
                    if (!string.Equals(node.name, ChildNames[i], StringComparison.Ordinal))
                        throw new InvalidDataException("Imported EFFECT child identity changed before binding.");
                }
                var components = node.GetComponents(RendererType);
                if ((uint)ComponentOrdinal >= (uint)components.Length)
                    throw new InvalidDataException("Imported EFFECT lost native renderer PPtr " + NativePathId);
                return (Renderer)components[ComponentOrdinal];
            }
        }
        public sealed class Prefab
        {
            public GameObject Asset { get; }
            public LiveResourceLocation Source { get; }
            public long NativePathId { get; }
            public IReadOnlyList<RendererSource> Renderers { get; }
            public IReadOnlyList<string> NativeScriptSources { get; private set; } = Array.Empty<string>();
            internal void SetScriptSources(IEnumerable<string> sources) => NativeScriptSources = new List<string>(sources).AsReadOnly();
            public static Prefab FromExplicitBindings(GameObject asset, LiveResourceLocation source,
                long nativePathId, IReadOnlyList<RendererSource> rendererSources)
            {
                if (asset == null || source == null || rendererSources == null || nativePathId == 0)
                    throw new ArgumentException("Explicit native EFFECT prefab/component identities are required.");
                return new Prefab(asset, source, nativePathId, new List<RendererSource>(rendererSources));
            }
            internal Prefab(GameObject asset, LiveResourceLocation source, long id, List<RendererSource> renderers)
            { Asset = asset; Source = source; NativePathId = id; Renderers = renderers.AsReadOnly(); }
        }
        readonly Raw reader;
        readonly IReadOnlyDictionary<string, UmaDatabaseEntry> catalog;
        readonly Dictionary<string, Raw.Bundle> roots = new Dictionary<string, Raw.Bundle>(StringComparer.Ordinal);
        readonly ILiveMovieExactAssetProvider provider;
        readonly LiveNativeEffectShaderLibrary shaders;
        readonly Dictionary<string, Prefab> prefabs = new Dictionary<string, Prefab>(StringComparer.Ordinal);
        readonly Dictionary<Raw.Pointer, MaterialSlot> materials = new Dictionary<Raw.Pointer, MaterialSlot>();
        readonly Dictionary<Raw.Pointer, Object> assets = new Dictionary<Raw.Pointer, Object>();
        readonly List<IDisposable> leases = new List<IDisposable>();
        readonly List<Material> recovered = new List<Material>();
        readonly List<string> currentScriptSources = new List<string>();
        bool disposed;
        public LiveNativeEffectResources(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog,
            ILiveMovieExactAssetProvider exactProvider, LiveNativeEffectShaderLibrary shaderLibrary)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            reader = new Raw(catalog);
            provider = exactProvider ?? throw new ArgumentNullException(nameof(exactProvider));
            shaders = shaderLibrary ?? throw new ArgumentNullException(nameof(shaderLibrary));
        }
        public Prefab Acquire(LiveNativeEffectPlan.Entry entry)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeEffectResources));
            if (entry == null || !entry.Selected) throw new ArgumentException("Only selected native EFFECT sources can be acquired.");
            if (entry.Resolution.Status != LiveResourceStatus.Found)
                throw new FileNotFoundException("Native EFFECT resource " + entry.Resolution.Status + ": " + entry.ResourcePath);
            string key = entry.Resolution.Location.CatalogKey + "\n" + entry.Resolution.Location.AssetPath;
            if (prefabs.TryGetValue(key, out var cached)) return cached;
            var pointer = ExactPrefab(entry.Resolution.Location, entry.ResourcePath);
            if (pointer.File == null || pointer.File.Class(pointer.Id) != 1)
                throw new InvalidDataException("Native EFFECT source container is not a GameObject: " + entry.ResourcePath);
            var location = reader.Location(pointer); var asset = Asset<GameObject>(pointer); var renderers = new List<RendererSource>();
            currentScriptSources.Clear();
            Visit(pointer, asset.transform, new List<int>(), new List<string>(), renderers, new HashSet<Raw.Pointer>());
            var prefab = new Prefab(asset, location, pointer.Id, renderers); prefab.SetScriptSources(currentScriptSources);
            prefabs.Add(key, prefab); return prefab;
        }
        Raw.Pointer ExactPrefab(LiveResourceLocation location, string resourcePath)
        {
            if (location.AssetPath != null) return reader.Asset(location);
            if (!roots.TryGetValue(location.CatalogKey, out var bundle))
            {
                if (!catalog.TryGetValue(location.CatalogKey, out var entry)) throw new FileNotFoundException("Native EFFECT catalog entry missing.");
                bundle = new Raw.Bundle(reader, location.CatalogKey, entry); roots.Add(location.CatalogKey, bundle);
            }
            Raw.Pointer result = default; bool found = false;
            foreach (var file in bundle.Files.Values)
                foreach (var pair in file.Container)
                {
                    // Normalize known full resource roots only. Never match a basename or
                    // choose the first GameObject in a bundle. Preserve its actual asset path.
                    string path = pair.Key.Replace('\\', '/');
                    const string bundleRoot = "assets/_gallopresources/bundle/resources/";
                    const string resourceRoot = "assets/_gallopresources/resources/";
                    if (path.StartsWith(bundleRoot, StringComparison.OrdinalIgnoreCase)) path = path.Substring(bundleRoot.Length);
                    else if (path.StartsWith(resourceRoot, StringComparison.OrdinalIgnoreCase)) path = path.Substring(resourceRoot.Length);
                    else continue;
                    if (!path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    path = path.Substring(0, path.Length - ".prefab".Length);
                    if (!string.Equals(path, resourcePath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (found) throw new InvalidDataException("Ambiguous exact native EFFECT container: " + resourcePath);
                    result = pair.Value; found = true;
                }
            if (!found) throw new InvalidDataException("Exact native EFFECT container not found: " + resourcePath);
            return result;
        }
        void Visit(Raw.Pointer gameObject, Transform importedNode, List<int> ordinals, List<string> names,
            List<RendererSource> output, HashSet<Raw.Pointer> visited)
        {
            if (!visited.Add(gameObject) || ordinals.Count > 256 || visited.Count > 65536)
                throw new InvalidDataException("Cyclic/oversized native EFFECT hierarchy.");
            if (gameObject.File.Class(gameObject.Id) != 1) throw new InvalidDataException("EFFECT hierarchy child is not GameObject.");
            var fields = gameObject.File.Object(gameObject.Id); Raw.Pointer transform = default;
            var occurrences = new Dictionary<Type, int>();
            foreach (var item in Raw.List(Raw.Required(fields, "m_Component")))
            {
                var component = gameObject.File.Follow(Raw.Required(Raw.Map(item), "component"));
                if (component.File == null) throw new InvalidDataException("Null native EFFECT component.");
                int kind = component.File.Class(component.Id);
                if (kind == 4 || kind == 224)
                {
                    if (transform.File != null) throw new InvalidDataException("Native EFFECT has multiple transforms.");
                    transform = component; continue;
                }
                if (kind == 114)
                {
                    if (!Raw.IsScript(component, "Gallop", "EffectParam"))
                        throw new NotSupportedException("Native EFFECT contains an unimplemented runtime script: " + component);
                    var script = component.File.Object(component.Id);
                    currentScriptSources.Add(component + " Gallop.EffectParam/umamusume");
                    // Start0x3C0A670 only initializes billboard entries, Update0x3C0ABC0
                    // and LateUpdate0x3C0AA00 only operate camera offsets. TransformParam
                    // is consumed by an independent ModelController initializer, not live
                    // Effect.Initialize. Preserve but do not invent that unrelated consumer.
                    if (Raw.List(Raw.Required(script, "_billboardParam")).Count != 0
                        || Raw.List(Raw.Required(script, "_camOffset")).Count != 0)
                        throw new NotSupportedException("Native live EFFECT has active EffectParam billboard/camera-offset work requiring its exact consumer.");
                    continue;
                }
                Type type = kind == 199 ? typeof(ParticleSystemRenderer) : kind == 23 ? typeof(MeshRenderer)
                    : kind == 137 ? typeof(SkinnedMeshRenderer) : kind == 96 ? typeof(TrailRenderer)
                    : kind == 120 ? typeof(LineRenderer) : null;
                if (type == null) continue;
                occurrences.TryGetValue(type, out int ordinal); occurrences[type] = ordinal + 1;
                var references = Raw.List(Raw.Required(component.File.Object(component.Id), "m_Materials"));
                var importedComponents = importedNode.GetComponents(type);
                if ((uint)ordinal >= (uint)importedComponents.Length)
                    throw new InvalidDataException("Imported EFFECT renderer occurrence is missing.");
                var importedMaterials = ((Renderer)importedComponents[ordinal]).sharedMaterials;
                if (importedMaterials.Length != references.Count) throw new InvalidDataException("Native/imported EFFECT slot count differs.");
                var slots = new MaterialSlot[references.Count];
                for (int i = 0; i < slots.Length; i++)
                {
                    var material = component.File.Follow(references[i]);
                    // A literal native null slot stays null. Controller particles commonly
                    // have no renderer material; the old syuchusen shine repair invented one.
                    if (material.Id != 0) slots[i] = Material(material, importedMaterials[i]);
                }
                output.Add(new RendererSource(ordinals.ToArray(), names.ToArray(), type, ordinal, slots, component.Id));
            }
            if (transform.File == null) throw new InvalidDataException("Native EFFECT GameObject has no Transform.");
            var children = Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children"));
            for (int i = 0; i < children.Count; i++)
            {
                var child = transform.File.Follow(children[i]);
                if (child.File == null) throw new InvalidDataException("Native EFFECT child Transform PPtr is null.");
                var owner = child.File.Follow(Raw.Required(child.File.Object(child.Id), "m_GameObject"));
                string name = Raw.Text(Raw.Required(owner.File.Object(owner.Id), "m_Name"));
                if ((uint)i >= (uint)importedNode.childCount || importedNode.GetChild(i).name != name)
                    throw new InvalidDataException("Native/imported EFFECT child ordinal identity differs.");
                ordinals.Add(i); names.Add(name); Visit(owner, importedNode.GetChild(i), ordinals, names, output, visited);
                ordinals.RemoveAt(ordinals.Count - 1); names.RemoveAt(names.Count - 1);
            }
        }
        MaterialSlot Material(Raw.Pointer pointer, Material imported)
        {
            if (materials.TryGetValue(pointer, out var cached)) return cached;
            if (pointer.File.Class(pointer.Id) != 21) throw new InvalidDataException("Native EFFECT material PPtr has wrong class.");
            var fields = pointer.File.Object(pointer.Id);
            var shader = pointer.File.Follow(Raw.Required(fields, "m_Shader"));
            if (shader.File == null || shader.File.Class(shader.Id) != 48)
                throw new InvalidDataException("Native EFFECT material has no authored shader PPtr.");
            string shaderName = Raw.Text(Raw.Required(Raw.Map(shader.File.Field(shader.Id, "m_ParsedForm")), "m_Name"));
            string nativeName = Raw.Text(Raw.Required(fields, "m_Name"));
            if (imported != null && imported.name != nativeName)
                throw new InvalidDataException("Imported material differs from its exact native renderer-slot PPtr.");
            if (!shaders.ContainsExact(shaderName, shader.Id))
            {
                if (imported == null) throw new InvalidDataException("An unported dormant EFFECT material lost its exact imported reference.");
                // No replacement, compiled-program fallback, or draw is permitted. The
                // instance validates a permanently nonemitting controller before admitting
                // this exact material as nondrawing data, and rechecks every accepted tick.
                cached = new MaterialSlot(imported, shaderName, shader.Id, null, true, pointer.ToString());
                materials.Add(pointer, cached); return cached;
            }
            Shader production = shaders.Resolve(shaderName, shader.Id);
            // Embedded materials have no AssetBundle container name. Their identity is the
            // prefab/component/slot PPtr, not a made-up load path. Rebuild only a private
            // template from its FULL authored saved properties and exact texture references.
            var template = new Material(production) { name = nativeName, hideFlags = HideFlags.HideAndDontSave };
            recovered.Add(template);
            var keywords = new List<string>();
            foreach (var keyword in Raw.List(Raw.Required(fields, "m_ValidKeywords"))) keywords.Add(Raw.Text(keyword));
            template.shaderKeywords = keywords.ToArray();
            template.enableInstancing = Convert.ToBoolean(Raw.Required(fields, "m_EnableInstancingVariants"));
            template.doubleSidedGI = Convert.ToBoolean(Raw.Required(fields, "m_DoubleSidedGI"));
            template.globalIlluminationFlags = (MaterialGlobalIlluminationFlags)Convert.ToInt32(Raw.Required(fields, "m_LightmapFlags"));
            template.renderQueue = Convert.ToInt32(Raw.Required(fields, "m_CustomRenderQueue"));
            foreach (var item in Raw.List(Raw.Required(fields, "stringTagMap")))
            { var pair = Raw.Map(item); template.SetOverrideTag(Raw.Text(Raw.Required(pair, "first")), Raw.Text(Raw.Required(pair, "second"))); }
            foreach (var pass in Raw.List(Raw.Required(fields, "disabledShaderPasses"))) template.SetShaderPassEnabled(Raw.Text(pass), false);
            var saved = Raw.Map(Raw.Required(fields, "m_SavedProperties"));
            foreach (var item in Raw.List(Raw.Required(saved, "m_Floats")))
            { var pair = Raw.Map(item); string name = Raw.Text(Raw.Required(pair, "first")); template.SetFloat(name, Convert.ToSingle(Raw.Required(pair, "second"))); }
            foreach (var item in Raw.List(Raw.Required(saved, "m_Ints")))
            { var pair = Raw.Map(item); string name = Raw.Text(Raw.Required(pair, "first")); template.SetInteger(name, Convert.ToInt32(Raw.Required(pair, "second"))); }
            foreach (var item in Raw.List(Raw.Required(saved, "m_Colors")))
            {
                var pair = Raw.Map(item); var value = Raw.Map(Raw.Required(pair, "second"));
                template.SetColor(Raw.Text(Raw.Required(pair, "first")), new Color(Convert.ToSingle(Raw.Required(value, "r")),
                    Convert.ToSingle(Raw.Required(value, "g")), Convert.ToSingle(Raw.Required(value, "b")), Convert.ToSingle(Raw.Required(value, "a"))));
            }
            foreach (var item in Raw.List(Raw.Required(saved, "m_TexEnvs")))
            {
                var pair = Raw.Map(item); string property = Raw.Text(Raw.Required(pair, "first"));
                var value = Raw.Map(Raw.Required(pair, "second")); var texture = pointer.File.Follow(Raw.Required(value, "m_Texture"));
                Texture exact = null;
                if (texture.Id != 0)
                {
                    // A loaded texture in THIS exact imported slot already came through the
                    // same native PPtr, including embedded textures lacking container aliases.
                    if (imported != null && imported.HasProperty(property)) exact = imported.GetTexture(property);
                    if (exact == null) exact = Asset<Texture>(texture); // Valid exact external container only; otherwise explicit failure.
                }
                if (template.HasProperty(property))
                {
                    template.SetTexture(property, exact); template.SetTextureScale(property, Vector2Value(Raw.Required(value, "m_Scale")));
                    template.SetTextureOffset(property, Vector2Value(Raw.Required(value, "m_Offset")));
                }
            }
            cached = new MaterialSlot(template, shaderName, shader.Id, null);
            materials.Add(pointer, cached); return cached;
        }
        T Asset<T>(Raw.Pointer pointer) where T : Object
        {
            if (pointer.Id == 0) return null;
            if (assets.TryGetValue(pointer, out var cached))
                return cached as T ?? throw new InvalidDataException("Conflicting EFFECT PPtr asset types: " + pointer);
            var lease = provider.Acquire(reader.Location(pointer), typeof(T));
            if (lease == null) throw new InvalidDataException("Exact EFFECT provider returned a null lease.");
            leases.Add(lease);
            if (!(lease.Asset is T asset)) throw new InvalidDataException("Exact EFFECT asset class mismatch: " + pointer);
            assets.Add(pointer, asset); return asset;
        }
        static Vector2 Vector2Value(object value)
        { var row = Raw.Map(value); return new Vector2(Convert.ToSingle(Raw.Required(row, "x")), Convert.ToSingle(Raw.Required(row, "y"))); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            for (int i = recovered.Count - 1; i >= 0; i--) UnityEngine.Rendering.CoreUtils.Destroy(recovered[i]);
            for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
            foreach (var root in roots.Values) root.Clear(); roots.Clear();
            recovered.Clear(); leases.Clear(); assets.Clear(); materials.Clear(); prefabs.Clear(); reader.Dispose();
        }
    }
}
