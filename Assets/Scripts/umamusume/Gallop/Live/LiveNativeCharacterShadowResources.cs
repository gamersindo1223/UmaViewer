using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Raw = Gallop.Live.NativeFlareBundleReader;

namespace Gallop.Live
{
    /// <summary>Exact installed fake-shadow templates. Owns asset leases/private source materials,
    /// not actor instances. Dispose after all LiveNativeCharacterShadowOwner instances.</summary>
    public sealed class LiveNativeCharacterShadowResources : IDisposable
    {
        public sealed class NodePath
        {
            readonly int[] ordinals;
            readonly string[] names;
            public NodePath(IEnumerable<int> childOrdinals, IEnumerable<string> childNames)
            {
                ordinals = childOrdinals?.ToArray() ?? throw new ArgumentNullException(nameof(childOrdinals));
                names = childNames?.ToArray() ?? throw new ArgumentNullException(nameof(childNames));
                if (ordinals.Length != names.Length || ordinals.Any(value => value < 0)) throw new ArgumentException("Invalid native shadow node occurrence.");
            }
            public Transform Resolve(GameObject instance)
            {
                if (instance == null) throw new ArgumentNullException(nameof(instance));
                Transform node = instance.transform;
                for (int i = 0; i < ordinals.Length; i++)
                {
                    if (ordinals[i] >= node.childCount) throw new InvalidDataException("Native shadow child ordinal is missing.");
                    node = node.GetChild(ordinals[i]);
                    if (node.name != names[i]) throw new InvalidDataException("Native shadow child identity changed.");
                }
                return node;
            }
        }
        public sealed class RendererSource
        {
            public NodePath Node { get; }
            public Type RendererType { get; }
            public int ComponentOrdinal { get; }
            public IReadOnlyList<Material> Materials { get; }
            public long NativePathId { get; }
            public RendererSource(NodePath node, Type type, int ordinal, IEnumerable<Material> materials, long pathId)
            {
                Node = node ?? throw new ArgumentNullException(nameof(node)); RendererType = type;
                if (type == null || !typeof(Renderer).IsAssignableFrom(type) || ordinal < 0 || pathId == 0)
                    throw new ArgumentException("Native shadow renderer identity is incomplete.");
                ComponentOrdinal = ordinal; Materials = Array.AsReadOnly(materials?.ToArray() ?? throw new ArgumentNullException(nameof(materials)));
                NativePathId = pathId;
            }
            public Renderer Resolve(GameObject instance)
            {
                var values = Node.Resolve(instance).GetComponents(RendererType);
                if (ComponentOrdinal >= values.Length) throw new InvalidDataException("Imported shadow renderer occurrence is missing.");
                return (Renderer)values[ComponentOrdinal];
            }
        }
        public sealed class Template
        {
            public GameObject Prefab { get; }
            public IReadOnlyList<RendererSource> Renderers { get; }
            public NodePath ProjectionNode { get; }
            public Material ProjectionMaterial { get; }
            public float MaxAlpha { get; }
            public float Power { get; }
            public float CrossHeight { get; }
            public Color Color { get; }
            public string NativeSource { get; }
            public long NativePathId { get; }
            public Template(GameObject prefab, IEnumerable<RendererSource> renderers, NodePath projectionNode, Material projectionMaterial,
                float maximum, float power, float crossHeight, Color color, string nativeSource, long nativePathId)
            {
                Prefab = prefab != null ? prefab : throw new ArgumentNullException(nameof(prefab));
                Renderers = Array.AsReadOnly(renderers?.ToArray() ?? throw new ArgumentNullException(nameof(renderers)));
                if (Renderers.Count == 0 || nativePathId == 0 || string.IsNullOrEmpty(nativeSource))
                    throw new ArgumentException("Native shadow template must carry its renderer and source identities.");
                if ((projectionNode == null) != (projectionMaterial == null)) throw new ArgumentException("Projection node/material must be supplied together.");
                ProjectionNode = projectionNode; ProjectionMaterial = projectionMaterial;
                MaxAlpha = maximum; Power = power; CrossHeight = crossHeight; Color = color;
                NativeSource = nativeSource; NativePathId = nativePathId;
            }
            public void VerifyController(FakeShadowController controller)
            {
                if (controller == null || controller.MaxAlpha != MaxAlpha || controller.ShadowPower != Power
                    || controller.CrossHeight != CrossHeight || controller.Color != Color)
                    throw new InvalidDataException("Imported FakeShadowController lost native authored values: " + NativeSource);
            }
        }
        readonly List<Template> templates = new List<Template>();
        readonly List<IDisposable> leases = new List<IDisposable>();
        readonly List<Material> privateMaterials = new List<Material>();
        readonly Dictionary<Raw.Pointer, Object> loaded = new Dictionary<Raw.Pointer, Object>();
        readonly Dictionary<Raw.Pointer, Material> materials = new Dictionary<Raw.Pointer, Material>();
        readonly Dictionary<string, Raw.Bundle> bundles = new Dictionary<string, Raw.Bundle>(StringComparer.Ordinal);
        Raw reader;
        ILiveMovieExactAssetProvider provider;
        LiveNativeShaderLibrary shaders;
        bool disposed;
        public LiveNativeCharacterShadowPlan Plan { get; }
        public IReadOnlyList<Template> Templates { get; }
        public bool IsAlive => !disposed;
        LiveNativeCharacterShadowResources(LiveNativeCharacterShadowPlan plan)
        { Plan = plan ?? throw new ArgumentNullException(nameof(plan)); Templates = templates.AsReadOnly(); }

        public static LiveNativeCharacterShadowResources Load(LiveNativeCharacterShadowPlan plan,
            IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, ILiveMovieExactAssetProvider provider, LiveNativeShaderLibrary shaders)
        {
            if (catalog == null || provider == null || shaders == null) throw new ArgumentNullException("Native shadow catalog/provider/source shaders required.");
            var result = new LiveNativeCharacterShadowResources(plan) { reader = new Raw(catalog), provider = provider, shaders = shaders };
            try
            {
                foreach (string key in plan.RequiredAssetKeys)
                    if (!catalog.TryGetValue(key, out var entry) || entry == null || entry.Name != key || !File.Exists(entry.Path))
                        throw new FileNotFoundException("Native character shadow prerequisite is not installed: " + key);
                foreach (var entry in plan.Entries) result.templates.Add(result.ReadTemplate(entry, catalog));
                return result;
            }
            catch { result.Dispose(); throw; }
        }
        // Explicit native/reference bindings are useful to isolated source tests and adapters.
        // The caller owns these templates; this overload never certifies production shader parity.
        public static LiveNativeCharacterShadowResources FromExplicitTemplates(LiveNativeCharacterShadowPlan plan, IEnumerable<Template> templates)
        {
            var result = new LiveNativeCharacterShadowResources(plan);
            result.templates.AddRange(templates ?? throw new ArgumentNullException(nameof(templates)));
            if (result.templates.Count != plan.Entries.Count || result.templates.Any(value => value == null))
                throw new ArgumentException("Exact shadow templates must retain every planned occurrence.");
            return result;
        }
        Raw.Pointer PrefabPointer(LiveNativeCharacterShadowPlan.Entry entry, IReadOnlyDictionary<string, UmaDatabaseEntry> catalog)
        {
            if (entry.Location.AssetPath != null) return reader.Asset(entry.Location);
            if (!bundles.TryGetValue(entry.Location.CatalogKey, out var bundle))
            {
                bundle = new Raw.Bundle(reader, entry.Location.CatalogKey, catalog[entry.Location.CatalogKey]);
                bundles.Add(entry.Location.CatalogKey, bundle);
            }
            Raw.Pointer found = default; bool has = false;
            foreach (var file in bundle.Files.Values)
                foreach (var item in file.Container)
                {
                    string path = item.Key.Replace('\\', '/');
                    const string bundleRoot = "assets/_gallopresources/bundle/resources/", resourcesRoot = "assets/_gallopresources/resources/";
                    if (path.StartsWith(bundleRoot, StringComparison.OrdinalIgnoreCase)) path = path.Substring(bundleRoot.Length);
                    else if (path.StartsWith(resourcesRoot, StringComparison.OrdinalIgnoreCase)) path = path.Substring(resourcesRoot.Length);
                    else continue;
                    if (!path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    path = path.Substring(0, path.Length - 7);
                    if (!string.Equals(path, entry.ResourcePath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (has) throw new InvalidDataException("Ambiguous native shadow prefab container.");
                    found = item.Value; has = true;
                }
            if (!has || found.File == null || found.File.Class(found.Id) != 1) throw new InvalidDataException("Exact native shadow GameObject container missing.");
            return found;
        }
        Template ReadTemplate(LiveNativeCharacterShadowPlan.Entry entry, IReadOnlyDictionary<string, UmaDatabaseEntry> catalog)
        {
            var source = PrefabPointer(entry, catalog); var prefab = Asset<GameObject>(source);
            var renderers = new List<RendererSource>(); var visited = new HashSet<Raw.Pointer>();
            Dictionary<string, object> controllerFields = null; NodePath projectionNode = null; Material projectionMaterial = null;
            int controllers = 0, projections = 0, projectors = 0;
            Action<Raw.Pointer, List<int>, List<string>> visit = null;
            visit = (pointer, ordinals, names) =>
            {
                if (ordinals.Count > 128 || visited.Count > 4096 || !visited.Add(pointer)) throw new InvalidDataException("Cyclic/oversized native shadow hierarchy.");
                var fields = pointer.File.Object(pointer.Id); Raw.Pointer transform = default;
                var occurrences = new Dictionary<Type, int>();
                foreach (var item in Raw.List(Raw.Required(fields, "m_Component")))
                {
                    var component = pointer.File.Follow(Raw.Required(Raw.Map(item), "component"));
                    if (component.File == null) throw new InvalidDataException("Null native shadow component.");
                    int kind = component.File.Class(component.Id);
                    if (kind == 4) { if (transform.File != null) throw new InvalidDataException("Duplicate shadow Transform."); transform = component; continue; }
                    if (kind == 114)
                    {
                        if (Raw.IsScript(component, "Gallop.Live", "FakeShadowController"))
                        {
                            if (ordinals.Count != 0 || ++controllers != 1) throw new InvalidDataException("Native shadow controller must be unique on prefab root.");
                            controllerFields = component.File.Object(component.Id);
                        }
                        else if (Raw.IsScript(component, "Gallop.Live", "LightProjection")) projections++;
                        else if (Raw.IsScript(component, "Gallop.RenderPipeline", "CustomProjector"))
                        {
                            if (++projectors != 1) throw new InvalidDataException("Ambiguous native shadow projector.");
                            projectionNode = new NodePath(ordinals, names);
                            var projectorFields = component.File.Object(component.Id);
                            var material = component.File.Follow(Raw.Required(projectorFields, "Material"));
                            projectionMaterial = Material(material);
                            VerifyProjector(projectionNode.Resolve(prefab).GetComponent<CustomProjector>(), projectorFields);
                        }
                        else throw new NotSupportedException("Native character shadow script has no owned consumer: " + component);
                        continue;
                    }
                    Type type = kind == 23 ? typeof(MeshRenderer) : kind == 137 ? typeof(SkinnedMeshRenderer) : null;
                    if (type == null) continue;
                    occurrences.TryGetValue(type, out int ordinal); occurrences[type] = ordinal + 1;
                    var slots = Raw.List(Raw.Required(component.File.Object(component.Id), "m_Materials"));
                    var mapped = new List<Material>();
                    foreach (var slot in slots) mapped.Add(Material(component.File.Follow(slot)));
                    var binding = new RendererSource(new NodePath(ordinals, names), type, ordinal, mapped, component.Id);
                    if (binding.Resolve(prefab).sharedMaterials.Length != mapped.Count) throw new InvalidDataException("Imported/native shadow material slot count differs.");
                    renderers.Add(binding);
                }
                if (transform.File == null) throw new InvalidDataException("Native shadow node has no Transform.");
                var children = Raw.List(Raw.Required(transform.File.Object(transform.Id), "m_Children"));
                for (int i = 0; i < children.Count; i++)
                {
                    var child = transform.File.Follow(children[i]);
                    var childObject = child.File.Follow(Raw.Required(child.File.Object(child.Id), "m_GameObject"));
                    string childName = Raw.Text(Raw.Required(childObject.File.Object(childObject.Id), "m_Name"));
                    ordinals.Add(i); names.Add(childName); visit(childObject, ordinals, names); ordinals.RemoveAt(ordinals.Count - 1); names.RemoveAt(names.Count - 1);
                }
            };
            visit(source, new List<int>(), new List<string>());
            if (controllers != 1 || projections != projectors || projections > 1) throw new InvalidDataException("Incomplete native shadow controller/projector pair.");
            var template = new Template(prefab, renderers, projectionNode, projectionMaterial,
                Number(controllerFields, "_maxAlpha"), Number(controllerFields, "_shadowPower"), Number(controllerFields, "_crossHeight"),
                ReadColor(Raw.Required(controllerFields, "_color")), entry.ResourcePath, source.Id);
            template.VerifyController(prefab.GetComponent<FakeShadowController>());
            if (projectionNode != null && projectionNode.Resolve(prefab).GetComponent<LightProjection>() == null)
                throw new InvalidDataException("Native/imported shadow LightProjection identity differs.");
            return template;
        }
        static void VerifyProjector(CustomProjector projector, Dictionary<string, object> fields)
        {
            if (projector == null || projector.NearClipPlane != Number(fields, "NearClipPlane") || projector.FarClipPlane != Number(fields, "FarClipPlane")
                || projector.FieldOfView != Number(fields, "FieldOfView") || projector.AspectRatio != Number(fields, "AspectRatio")
                || projector.OrthoGraphic != Convert.ToBoolean(Raw.Required(fields, "OrthoGraphic"))
                || projector.OrthoGraphicSize != Number(fields, "OrthoGraphicSize")
                || unchecked((uint)projector.IgnoreLayerProperty.value) != Convert.ToUInt32(Raw.Required(Raw.Map(Raw.Required(fields, "IgnoreLayer")), "m_Bits")))
                throw new InvalidDataException("Imported shadow projector lost its native authored frustum/mask.");
        }
        Material Material(Raw.Pointer pointer)
        {
            if (pointer.File == null || pointer.File.Class(pointer.Id) != 21) throw new InvalidDataException("Native shadow material PPtr missing/wrong class.");
            if (materials.TryGetValue(pointer, out var cached)) return cached;
            var fields = pointer.File.Object(pointer.Id);
            var shader = pointer.File.Follow(Raw.Required(fields, "m_Shader"));
            if (shader.File == null || shader.File.Class(shader.Id) != 48) throw new InvalidDataException("Native shadow shader PPtr missing.");
            string nativeName = Raw.Text(Raw.Required(Raw.Map(shader.File.Field(shader.Id, "m_ParsedForm")), "m_Name"));
            var material = new Material(shaders.Require(nativeName)) { name = Raw.Text(Raw.Required(fields, "m_Name")), hideFlags = HideFlags.HideAndDontSave };
            privateMaterials.Add(material);
            material.shaderKeywords = Raw.List(Raw.Required(fields, "m_ValidKeywords")).Select(Raw.Text).ToArray();
            material.renderQueue = Convert.ToInt32(Raw.Required(fields, "m_CustomRenderQueue"));
            material.enableInstancing = Convert.ToBoolean(Raw.Required(fields, "m_EnableInstancingVariants"));
            material.doubleSidedGI = Convert.ToBoolean(Raw.Required(fields, "m_DoubleSidedGI"));
            material.globalIlluminationFlags = (MaterialGlobalIlluminationFlags)Convert.ToInt32(Raw.Required(fields, "m_LightmapFlags"));
            foreach (var item in Raw.List(Raw.Required(fields, "stringTagMap")))
            { var pair = Raw.Map(item); material.SetOverrideTag(Raw.Text(Raw.Required(pair, "first")), Raw.Text(Raw.Required(pair, "second"))); }
            foreach (var pass in Raw.List(Raw.Required(fields, "disabledShaderPasses"))) material.SetShaderPassEnabled(Raw.Text(pass), false);
            var saved = Raw.Map(Raw.Required(fields, "m_SavedProperties"));
            foreach (var item in Raw.List(Raw.Required(saved, "m_Floats")))
            { var pair = Raw.Map(item); material.SetFloat(Raw.Text(Raw.Required(pair, "first")), Convert.ToSingle(Raw.Required(pair, "second"))); }
            foreach (var item in Raw.List(Raw.Required(saved, "m_Ints")))
            { var pair = Raw.Map(item); material.SetInteger(Raw.Text(Raw.Required(pair, "first")), Convert.ToInt32(Raw.Required(pair, "second"))); }
            foreach (var item in Raw.List(Raw.Required(saved, "m_Colors")))
            { var pair = Raw.Map(item); material.SetColor(Raw.Text(Raw.Required(pair, "first")), ReadColor(Raw.Required(pair, "second"))); }
            foreach (var item in Raw.List(Raw.Required(saved, "m_TexEnvs")))
            {
                var pair = Raw.Map(item); string property = Raw.Text(Raw.Required(pair, "first")); var value = Raw.Map(Raw.Required(pair, "second"));
                var texture = pointer.File.Follow(Raw.Required(value, "m_Texture"));
                material.SetTexture(property, texture.Id == 0 ? null : Asset<Texture>(texture));
                material.SetTextureScale(property, ReadVector2(Raw.Required(value, "m_Scale")));
                material.SetTextureOffset(property, ReadVector2(Raw.Required(value, "m_Offset")));
            }
            materials.Add(pointer, material); return material;
        }
        T Asset<T>(Raw.Pointer pointer) where T : Object
        {
            if (loaded.TryGetValue(pointer, out var cached)) return cached as T ?? throw new InvalidDataException("Native shadow PPtr type mismatch.");
            var lease = provider.Acquire(reader.Location(pointer), typeof(T));
            if (lease == null) throw new InvalidDataException("Null exact shadow resource lease.");
            leases.Add(lease);
            if (!(lease.Asset is T asset)) throw new InvalidDataException("Exact shadow resource provider returned wrong class.");
            loaded.Add(pointer, asset); return asset;
        }
        static float Number(Dictionary<string, object> fields, string name) => Convert.ToSingle(Raw.Required(fields, name));
        static Color ReadColor(object value)
        { var row = Raw.Map(value); return new Color(Number(row, "r"), Number(row, "g"), Number(row, "b"), Number(row, "a")); }
        static Vector2 ReadVector2(object value)
        { var row = Raw.Map(value); return new Vector2(Number(row, "x"), Number(row, "y")); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var material in privateMaterials) CoreUtils.Destroy(material);
            for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
            foreach (var bundle in bundles.Values) bundle.Clear(); reader?.Dispose();
            templates.Clear(); materials.Clear(); privateMaterials.Clear(); leases.Clear(); loaded.Clear(); bundles.Clear();
        }
    }
}
