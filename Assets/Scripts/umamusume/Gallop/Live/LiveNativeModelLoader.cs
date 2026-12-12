using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    public sealed class LiveLoadedModelResource
    {
        public UmaDatabaseEntry Entry { get; }
        public LiveModelResourceRole Role { get; }
        public Object Instance { get; }
        public LiveLoadedModelResource(UmaDatabaseEntry entry, LiveModelResourceRole role, Object instance)
        { Entry = entry; Role = role; Instance = instance; }
    }

    public sealed class LiveLoadedModelParts : IDisposable
    {
        public LiveModelPlan Plan { get; }
        public UmaContainerCharacter Container { get; }
        public GameObject Body { get; }
        public GameObject Head { get; }
        public GameObject Hair { get; }
        public GameObject Tail { get; }
        public GameObject Attachment { get; }
        public IReadOnlyList<LiveLoadedModelResource> Resources { get; }
        public IReadOnlyDictionary<string, Texture> Textures { get; }
        public IReadOnlyDictionary<LiveModelResourceRole, AssetHolder> AssetHolders { get; }
        public IReadOnlyDictionary<LiveModelResourceRole, IReadOnlyList<Renderer>> RenderersByPart { get; }
        public IReadOnlyList<Renderer> AllRenderers { get; }
        public LiveNativeMaterialBinding Materials { get; internal set; }
        public LiveNativeModelEffects Effects { get; internal set; }
        public LiveNativeModelRenderState RenderState { get; internal set; }
        public event Action RenderersChanged;
        readonly List<Renderer> allRenderers = new List<Renderer>();
        readonly Dictionary<LiveModelResourceRole, List<Renderer>> renderersByPart = new Dictionary<LiveModelResourceRole, List<Renderer>>();
        readonly Dictionary<Renderer, LiveModelResourceRole> rendererParts = new Dictionary<Renderer, LiveModelResourceRole>();
        readonly Dictionary<Transform, LiveModelResourceRole> rendererRoots = new Dictionary<Transform, LiveModelResourceRole>();
        readonly List<Renderer> scratchRenderers = new List<Renderer>();
        readonly List<Transform> scratchDeadRoots = new List<Transform>();
        readonly Dictionary<Transform, int> scratchOwnershipMemo = new Dictionary<Transform, int>();
        bool refreshingRenderers, bindNewRendererMaterials;
        public float AuthoredModelHeight { get; internal set; }
        public float NativeBodyScale => LiveNativeModelScale.BodyScale(Plan.Actor.HeightWithoutHeel, AuthoredModelHeight);
        public bool IsDisposed { get; private set; }
        readonly Action release;
        public LiveLoadedModelParts(LiveModelPlan plan, UmaContainerCharacter container,
            List<LiveLoadedModelResource> resources, Dictionary<string, Texture> textures, Action release)
        {
            if (plan == null || container == null || resources == null || textures == null) throw new ArgumentNullException("Native loaded model inputs are required.");
            Plan = plan; Container = container; Resources = Array.AsReadOnly(resources.ToArray());
            Textures = new ReadOnlyDictionary<string, Texture>(new Dictionary<string, Texture>(textures, StringComparer.Ordinal)); this.release = release;
            GameObject Part(LiveModelResourceRole role) => resources.FirstOrDefault(item => item.Role == role)?.Instance as GameObject;
            Body = Part(LiveModelResourceRole.Body); Head = Part(LiveModelResourceRole.Head); Hair = Part(LiveModelResourceRole.Hair);
            Tail = Part(LiveModelResourceRole.Tail); Attachment = Part(LiveModelResourceRole.Attachment);
            var holders = new Dictionary<LiveModelResourceRole, AssetHolder>();
            var views = new Dictionary<LiveModelResourceRole, IReadOnlyList<Renderer>>();
            foreach (LiveModelResourceRole role in Enum.GetValues(typeof(LiveModelResourceRole)))
            {
                var list = new List<Renderer>(); renderersByPart.Add(role, list); views.Add(role, list.AsReadOnly());
            }
            AssetHolders = new ReadOnlyDictionary<LiveModelResourceRole, AssetHolder>(holders);
            RenderersByPart = new ReadOnlyDictionary<LiveModelResourceRole, IReadOnlyList<Renderer>>(views);
            AllRenderers = allRenderers.AsReadOnly();
            foreach (var item in resources)
                if (item.Instance is GameObject part)
                    holders[item.Role] = part.GetComponent<AssetHolder>();
            // Register all origins BEFORE the first container scan, so an early part scan
            // cannot classify the later head/hair/tail renderers as generic dependencies.
            foreach (var item in resources)
                if (item.Instance is GameObject part)
                {
                    rendererRoots.Add(part.transform, item.Role);
                    foreach (var renderer in part.GetComponentsInChildren<Renderer>(true)) AddRenderer(renderer, item.Role);
                }
            RefreshRenderers();
        }

        // Parts are reparented out of the prefab wrappers by MergeModel/MergeHairModel.
        // Keep their original renderer->part identities, then discover post-merge facial,
        // manga/tear and model effect renderers from the surviving container. Do NOT scan
        // the actor parent: the sibling outfit has a separate history/material/visibility owner.
        public void RegisterRendererRoot(Transform root, LiveModelResourceRole role)
        {
            if (IsDisposed) throw new ObjectDisposedException(nameof(LiveLoadedModelParts));
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (root == Container.transform || Container.transform.IsChildOf(root))
                throw new InvalidOperationException("Register a model-owned effect root, never the actor/container ancestor.");
            if (!renderersByPart.ContainsKey(role)) throw new ArgumentOutOfRangeException(nameof(role));
            if (rendererRoots.TryGetValue(root, out var existing) && existing != role)
                throw new InvalidOperationException("Native renderer root was registered as two different parts.");
            rendererRoots[root] = role;
            bool reclassified = false;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                if (renderer != null && rendererParts.TryGetValue(renderer, out var previous) && previous == LiveModelResourceRole.Dependency && previous != role)
                {
                    renderersByPart[previous].Remove(renderer); renderersByPart[role].Add(renderer); rendererParts[renderer] = role; reclassified = true;
                }
            RefreshRenderers();
            if (reclassified) RenderersChanged?.Invoke();
        }
        public void PrepareRendererRoot(Transform root, LiveModelResourceRole role)
        {
            // Call immediately after instantiation and BEFORE a facial/tear/effect consumer
            // captures material references. This acquires source-port leases once; consumers
            // then use sharedMaterials/MaterialFor, not Renderer.material (another clone).
            RegisterRendererRoot(root, role);
            BindAdditionalRendererMaterials();
        }
        public LiveModelResourceRole RendererPart(Renderer renderer)
            => renderer != null && rendererParts.TryGetValue(renderer, out var role) ? role : LiveModelResourceRole.Dependency;
        public static bool IsPropOwned(Renderer renderer)
        {
            // Props have their own outfit/timeline gate. Include inactive ancestors too;
            // an inactive prop is still prop-owned and must not be adopted on the next frame.
            for (Transform node = renderer != null ? renderer.transform : null; node != null; node = node.parent)
                if (node.TryGetComponent<LiveProp>(out _)) return true;
            return false;
        }
        internal static bool IsPropOwned(Transform start, Dictionary<Transform, bool> memo)
        {
            if (start == null) return false;
            if (memo.TryGetValue(start, out bool cached)) return cached;
            bool owned = start.TryGetComponent<LiveProp>(out _) || IsPropOwned(start.parent, memo);
            memo.Add(start, owned);
            return owned;
        }
        public static bool IsExternallyOwned(Renderer renderer)
            => IsPropOwned(renderer) || LiveNativeEffectSession.IsOwnedRenderer(renderer);
        // Cached states: 0 = external (LiveProp/LiveNativeEffectRoot ancestor),
        // 1 = nearest UmaContainerCharacter is Container, 2 = another UmaContainerCharacter,
        // 3 = no external or container ancestor (explicit external model effect root).
        int EvaluateTransformOwnership(Transform node)
        {
            if (node == null) return 3;
            if (scratchOwnershipMemo.TryGetValue(node, out int cached)) return cached;
            if (node.TryGetComponent<LiveProp>(out _) || node.TryGetComponent<LiveNativeEffectRoot>(out _))
            {
                scratchOwnershipMemo.Add(node, 0);
                return 0;
            }
            int parentState = EvaluateTransformOwnership(node.parent);
            if (parentState == 0)
            {
                scratchOwnershipMemo.Add(node, 0);
                return 0;
            }
            int state = node.TryGetComponent<UmaContainerCharacter>(out var owner)
                ? (owner == Container ? 1 : 2)
                : parentState;
            scratchOwnershipMemo.Add(node, state);
            return state;
        }
        bool BelongsToThisModel(Renderer renderer)
        {
            if (renderer == null) return false;
            if (refreshingRenderers)
            {
                int state = EvaluateTransformOwnership(renderer.transform);
                return state == 1 || state == 3;
            }
            UmaContainerCharacter firstOwner = null;
            for (Transform node = renderer.transform; node != null; node = node.parent)
            {
                if (node.TryGetComponent<LiveProp>(out _) || node.TryGetComponent<LiveNativeEffectRoot>(out _))
                    return false;
                if (firstOwner == null && node.TryGetComponent<UmaContainerCharacter>(out var owner))
                    firstOwner = owner;
            }
            // Explicit model effect roots can live outside the container. They remain
            // registered until destruction; unrelated scene/sibling renderers are never scanned.
            return firstOwner == null || firstOwner == Container;
        }
        LiveModelResourceRole PartForNewRenderer(Renderer renderer, LiveModelResourceRole fallback)
        {
            if (rendererParts.TryGetValue(renderer, out var existing)) return existing;
            var headHolder = AssetHolders.TryGetValue(LiveModelResourceRole.Head, out var holder) ? holder : null;
            var headNode = headHolder?._assetTable?["head"] as GameObject;
            if (headNode != null && renderer.transform.IsChildOf(headNode.transform)) return LiveModelResourceRole.Head;
            return fallback;
        }
        LiveModelResourceRole ResolveRootRole(Transform node, LiveModelResourceRole fallback)
        {
            var containerTransform = Container != null ? Container.transform : null;
            for (var current = node; current != null; current = current.parent)
            {
                if (rendererRoots.TryGetValue(current, out var role)) return role;
                if (current == containerTransform) break;
            }
            return fallback;
        }
        bool AddRenderer(Renderer renderer, LiveModelResourceRole role)
        {
            if (renderer == null || rendererParts.ContainsKey(renderer) || !BelongsToThisModel(renderer)) return false;
            rendererParts.Add(renderer, role); allRenderers.Add(renderer); renderersByPart[role].Add(renderer);
            return true;
        }
        public void RefreshRenderers()
        {
            if (IsDisposed || refreshingRenderers) return;
            refreshingRenderers = true;
            bool changed = false;
            try
            {
                scratchOwnershipMemo.Clear();
                scratchDeadRoots.Clear();
                foreach (var root in rendererRoots.Keys)
                    if (root == null) scratchDeadRoots.Add(root);
                for (int i = 0; i < scratchDeadRoots.Count; i++) rendererRoots.Remove(scratchDeadRoots[i]);
                scratchDeadRoots.Clear();
                for (int i = allRenderers.Count - 1; i >= 0; i--)
                {
                    var renderer = allRenderers[i];
                    if (BelongsToThisModel(renderer)) continue;
                    var role = rendererParts[renderer]; rendererParts.Remove(renderer);
                    renderersByPart[role].Remove(renderer); allRenderers.RemoveAt(i); changed = true;
                }
                var containerTransform = Container != null ? Container.transform : null;
                foreach (var pair in rendererRoots)
                {
                    if (pair.Key == null) continue;
                    // Roots under Container are covered in the single Container scan below.
                    if (containerTransform != null && pair.Key.IsChildOf(containerTransform)) continue;
                    scratchRenderers.Clear(); pair.Key.GetComponentsInChildren(true, scratchRenderers);
                    for (int i = 0; i < scratchRenderers.Count; i++)
                    {
                        var renderer = scratchRenderers[i];
                        if (renderer == null || rendererParts.ContainsKey(renderer)) continue;
                        changed |= AddRenderer(renderer, PartForNewRenderer(renderer, pair.Value));
                    }
                }
                if (Container != null)
                {
                    scratchRenderers.Clear(); Container.GetComponentsInChildren(true, scratchRenderers);
                    for (int i = 0; i < scratchRenderers.Count; i++)
                    {
                        var renderer = scratchRenderers[i];
                        if (renderer == null || rendererParts.ContainsKey(renderer)) continue;
                        changed |= AddRenderer(renderer, PartForNewRenderer(renderer, ResolveRootRole(renderer.transform, LiveModelResourceRole.Dependency)));
                    }
                    // Shared lighting/facial consumers read the container's list after merge.
                    // Publish the same complete model-owned inventory without prop renderers.
                    bool sameList = Container.Renderers != null && Container.Renderers.Count == allRenderers.Count;
                    if (sameList)
                        for (int i = 0; i < allRenderers.Count; i++)
                            if (!ReferenceEquals(Container.Renderers[i], allRenderers[i])) { sameList = false; break; }
                    if (!sameList)
                        Container.Renderers = allRenderers.ToList();
                }
            }
            finally { scratchRenderers.Clear(); scratchOwnershipMemo.Clear(); refreshingRenderers = false; }
            if (changed)
            {
                // Visibility listeners gate first even if a newly authored shader family
                // is unavailable; a failed material translation cannot reveal a hidden outfit.
                RenderersChanged?.Invoke();
                if (bindNewRendererMaterials) BindAdditionalRendererMaterials();
            }
        }
        internal void CompleteRendererBinding()
        {
            RefreshRenderers(); BindAdditionalRendererMaterials(); bindNewRendererMaterials = true;
        }
        void BindAdditionalRendererMaterials()
        {
            Materials?.RefreshRenderers(AllRenderers); Effects?.RefreshSlots(); RenderState?.Refresh();
        }
        public void Dispose() => Dispose(true);
        internal void DisposeFromRootDestruction() => Dispose(false);
        void Dispose(bool destroyRoot)
        {
            if (IsDisposed) return;
            IsDisposed = true; RenderersChanged = null;
            // Initialization owns non-component Avatar/facial/tear resources too. Release
            // consumers while their material leases still exist, including never-active
            // models and failed finalization; OnDestroy is not the explicit disposal path.
            try { Container.ReleaseNativeLiveInitialization(); }
            finally
            {
                try { RenderState?.Dispose(); }
                finally
                {
                    try { Effects?.Dispose(); }
                    finally
                    {
                        try { Materials?.Dispose(); }
                        finally { if (destroyRoot) release?.Invoke(); }
                    }
                }
            }
        }
    }

    // The provider is executable runtime plumbing, not an inert path carrier. It instantiates
    // original prefabs with their native material/texture references, binds exact roles through
    // explicit leases, and rolls back every created root if registration/finalization fails.
    public static class LiveNativeModelLoader
    {
        public static LiveLoadedModelParts Load(LiveModelPlan plan, CharaEntry character, Transform parent,
            IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Action<UmaContainerCharacter, UmaDatabaseEntry, LiveModelResourceRole, Object> registerAsset,
            Action<LiveLoadedModelParts> finalizeContainer, int shaderType = 1,
            Func<UmaDatabaseEntry, IEnumerable<Object>> readAssets = null, LiveNativeShaderLibrary sharedShaders = null)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            if (character == null) throw new ArgumentNullException(nameof(character));
            if (assets == null) throw new ArgumentNullException(nameof(assets));
            if (registerAsset == null) throw new ArgumentNullException(nameof(registerAsset));
            if (finalizeContainer == null) throw new ArgumentNullException(nameof(finalizeContainer));
            if (character.Id != plan.Actor.Selection.IdentityId || character.IsMob != plan.Actor.IsMob)
                throw new InvalidOperationException("Model/character identity mismatch.");
            foreach (string key in plan.RequiredAssetKeys)
                if (!assets.TryGetValue(key, out var entry) || entry == null || entry.Name != key
                    || (entry.Type != UmaFileType._3d_cutt && !(entry.Type == UmaFileType.shader
                        && plan.Resources.Any(resource => resource.Role == LiveModelResourceRole.Shader && resource.AssetKey == key))))
                    throw new InvalidOperationException("Invalid exact native model asset: " + key);
            readAssets = readAssets ?? ReadBundle;
            var loaded = new Dictionary<string, Object[]>(StringComparer.Ordinal);
            Object[] Read(string key)
            {
                if (!loaded.TryGetValue(key, out var objects))
                {
                    objects = readAssets(assets[key]).Where(value => value != null).ToArray();
                    loaded.Add(key, objects);
                }
                return objects;
            }
            // Read required assets first: no model objects are left behind on bundle errors.
            var prefabs = new Dictionary<string, GameObject>(StringComparer.Ordinal);
            var textures = new Dictionary<string, Texture>(StringComparer.Ordinal);
            var shaders = new List<Shader>();
            foreach (var resource in plan.Resources)
            {
                if (resource.Role == LiveModelResourceRole.Texture)
                {
                    var matches = Read(resource.AssetKey).OfType<Texture>().ToArray();
                    if (matches.Length != 1) throw new InvalidOperationException("Native texture bundle is missing/ambiguous: " + resource.AssetKey);
                    textures.Add(resource.AssetKey, matches[0]);
                }
                else if (resource.Role == LiveModelResourceRole.Shader)
                { if (sharedShaders == null) shaders.AddRange(Read(resource.AssetKey).OfType<Shader>()); }
                else
                {
                    var matches = Read(resource.AssetKey).OfType<GameObject>().ToArray();
                    if (matches.Length != 1) throw new InvalidOperationException("Native model prefab is missing/ambiguous: " + resource.AssetKey);
                    prefabs[resource.AssetKey] = matches[0];
                }
            }
            var root = new GameObject("NativeLive_" + character.Id + "_" + plan.DressId + "_" + plan.DressIndex);
            root.transform.SetParent(parent, false);
            var container = root.AddComponent<UmaContainerCharacter>();
            container.IsLive = true; container.IsMob = plan.Actor.IsMob; container.IsGeneric = !plan.IsSpecial;
            container.CharaEntry = new CharaEntry { Id = character.Id, IsMob = character.IsMob, Name = character.Name,
                EnName = character.EnName, ThemeColor = character.ThemeColor, Icon = character.Icon };
            container.CharaData = (plan.Actor.MobData ?? plan.Actor.CharacterData).ToDataRow();
            var records = new List<LiveLoadedModelResource>(); LiveLoadedModelParts parts = null;
            try
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var resource in plan.Resources)
                {
                    Object instance = null;
                    if (resource.Role == LiveModelResourceRole.Texture) instance = textures[resource.AssetKey];
                    else if (resource.Role != LiveModelResourceRole.Shader)
                        instance = Object.Instantiate(prefabs[resource.AssetKey], root.transform, false);
                    records.Add(new LiveLoadedModelResource(assets[resource.AssetKey], resource.Role, instance));
                    seen.Add(resource.AssetKey);
                    registerAsset(container, assets[resource.AssetKey], resource.Role, instance);
                }
                foreach (string key in plan.RequiredAssetKeys)
                    if (seen.Add(key))
                    {
                        records.Add(new LiveLoadedModelResource(assets[key], LiveModelResourceRole.Dependency, null));
                        registerAsset(container, assets[key], LiveModelResourceRole.Dependency, null);
                    }
                parts = new LiveLoadedModelParts(plan, container, records, textures, () => Destroy(root));
                parts.AuthoredModelHeight = LiveNativeModelScale.ReadAuthoredModelHeight(prefabs[plan.AssetKey(LiveModelResourceRole.Body)]);
                container.Body = parts.Body; container.Head = parts.Head; container.Hair = parts.Hair; container.Tail = parts.Tail;
                container.UmaAnimator = parts.Body.GetComponent<Animator>();
                container.VarCostumeIdLong = plan.CostumeId; container.VarHeadCostumeId = plan.HeadCostumeId;
                var library = sharedShaders ?? new LiveNativeShaderLibrary(shaders.Concat(parts.AllRenderers.SelectMany(renderer => renderer.sharedMaterials)
                    .Where(material => material != null).Select(material => material.shader)).Distinct());
                parts.Materials = new LiveNativeMaterialBinding(plan, parts.AllRenderers, textures, library, shaderType);
                var effectData = parts.AssetHolders.Values.Where(holder => holder != null)
                    .Select(holder => holder._assetTable?["chara_shader_effect"] as CharaShaderEffectData).Where(value => value != null);
                parts.Effects = new LiveNativeModelEffects(effectData, parts.Materials, library, shaderType);
                parts.RenderState = new LiveNativeModelRenderState(parts);
                var lifetime = root.AddComponent<LiveNativeModelLifetime>(); lifetime.Bind(parts);
                // Main finalizes surviving skeleton, then physics then face/expression/clock.
                // No LoadBody/Head/Hair legacy texture/magic costume/implicit-clone path is called.
                finalizeContainer(parts);
                parts.CompleteRendererBinding();
                return parts;
            }
            catch
            {
                if (parts != null) parts.Dispose(); else Destroy(root);
                throw;
            }
        }
        static IEnumerable<Object> ReadBundle(UmaDatabaseEntry entry)
        {
            // Uses the existing native bundle provider; local-only/download policy is main's
            // preflight responsibility. Never call FilePath here to initiate a download.
            if (!System.IO.File.Exists(entry.Path)) throw new System.IO.FileNotFoundException("Native model asset is not installed.", entry.Path);
            var bundle = UmaAssetManager.LoadAssetBundle(entry);
            if (bundle == null) throw new InvalidOperationException("Native model bundle failed to load: " + entry.Name);
            return bundle.LoadAllAssets();
        }
        static void Destroy(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }
}
