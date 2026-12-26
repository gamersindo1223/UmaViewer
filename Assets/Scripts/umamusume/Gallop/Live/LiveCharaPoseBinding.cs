using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Executable model-side part of LiveModelController.UpdateCachedTransforms0x565A4D0.
    // Bind after MergeModel, before the first animation sample. Never index the actor's two
    // outfits or the deferred-destroy duplicate head/tail skeletons as one name dictionary.
    [DisallowMultipleComponent]
    public sealed class LiveCharaPoseBinding : MonoBehaviour, IDisposable
    {
        readonly List<GameObject> created = new List<GameObject>();
        readonly List<RendererMaterialLease> emissiveLeases = new List<RendererMaterialLease>();
        Renderer[] renderers = Array.Empty<Renderer>();
        bool initialized, disposed, hasPrepared, hipApplied;
        int preparedTick = -1, appliedTick = -1;
        Vector3 hipBefore, hipAfter;
        public UmaContainerCharacter Container { get; private set; }
        public Transform ModelRoot { get; private set; }
        public Transform Position { get; private set; }
        public Transform Hip { get; private set; }
        public Transform Head { get; private set; }
        public Transform Chest { get; private set; }
        public Transform Waist { get; private set; }
        public Transform LeftWrist { get; private set; }
        public Transform RightWrist { get; private set; }
        public Transform LeftHandAttach { get; private set; }
        public Transform RightHandAttach { get; private set; }
        public Transform MicStandAttach { get; private set; }
        public Transform MicStandLocator { get; private set; }
        public Transform MicNodeLeft { get; private set; }
        public Transform MicNodeRight { get; private set; }
        public Dictionary<string, Transform> Bones { get; } = new Dictionary<string, Transform>(StringComparer.Ordinal);
        public float InitialHeadHeight { get; private set; }
        public float InitialHeadHeightRelative { get; private set; }
        public float InitialChestHeight { get; private set; }
        public float InitialWaistHeight { get; private set; }
        public float HipOffsetY { get; private set; }
        public float BodyScale => Container != null ? Container.BodyScale : 1f;
        public bool IsPositionNodePositionAddParent { get; set; }
        public float SpringRate { get; private set; } = 1f;
        public bool IsCastShadow { get; private set; }
        public bool IsAlive => initialized && !disposed && Container != null;

        public static LiveCharaPoseBinding Bind(UmaContainerCharacter container)
        {
            if (container == null) throw new ArgumentNullException(nameof(container));
            var binding = container.GetComponent<LiveCharaPoseBinding>();
            if (binding != null)
            {
                if (!binding.IsAlive) throw new InvalidOperationException("The model pose binding is no longer live.");
                return binding;
            }
            binding = container.gameObject.AddComponent<LiveCharaPoseBinding>();
            try { binding.Initialize(container); return binding; }
            catch { binding.Dispose(); DestroyOwned(binding); throw; }
        }

        void Initialize(UmaContainerCharacter container)
        {
            Container = container;
            ModelRoot = container.transform; // MergeModel moves the actual body children here.
            Position = container.Position != null ? container.Position : UniqueDirectChild(ModelRoot, "Position");
            if (Position == null) throw new InvalidOperationException("Live model has no surviving Position node.");
            // ModelControllerBehaviour.InitCacheTransform0x52EFA30 runs on the model parts
            // before manga/tear/prop instances exist. Their repeated helper names (e.g. top)
            // must never enter the surviving model's native pose inventory.
            if (container.NativeLiveParts != null) container.CopyNativeModelBones(Bones);
            else Index(Position);
            var bodyHolder = container.NativeLiveParts != null
                && container.NativeLiveParts.AssetHolders.TryGetValue(LiveModelResourceRole.Body, out var nativeHolder)
                ? nativeHolder : container.Body != null ? container.Body.GetComponent<AssetHolder>() : null;
            bool native = container.NativeLiveParts != null;
            Head = AssetTransform(bodyHolder, "head");
            Waist = AssetTransform(bodyHolder, "waist");
            if (!native)
            {
                if (Head == null) Head = container.HeadBone != null ? container.HeadBone.transform : Find("Head");
                if (Waist == null) Waist = Find("Waist");
            }
            ValidateSkeletonPointer(Head, "head");
            ValidateSkeletonPointer(Waist, "waist");
            Chest = Require("Chest");
            Hip = Require("Hip");
            LeftWrist = Find("Wrist_L"); RightWrist = Find("Wrist_R");
            LeftHandAttach = Find("Hand_Attach_L"); RightHandAttach = Find("Hand_Attach_R");
            TryAssetValue(bodyHolder, "root_offset_ty_value", out float hipOffset);
            HipOffsetY = hipOffset; // HipTransformOffset.OnInitialize0x509B1A0: absent means disabled/zero.
            float correction = HipOffsetY * container.BodyScale;
            InitialHeadHeight = Head.position.y + correction;
            InitialHeadHeightRelative = Head.position.y - Position.position.y;
            InitialChestHeight = Chest.position.y + correction;
            InitialWaistHeight = Waist.position.y + correction;
            // The native creates these exact helpers only if missing. These are NOT arbitrary
            // props fallback nodes. Parent roles/identity are from0x565A879..0x565ACC1.
            EnsureNativeNode("Position_light", ModelRoot);
            MicStandAttach = EnsureNativeNode("Mic_Attach_00", ModelRoot);
            MicStandLocator = EnsureNativeNode("Mic_Attach_00_loc", Position);
            MicNodeLeft = EnsureNativeNode("Mic_Node_L", MicStandLocator);
            MicNodeRight = EnsureNativeNode("Mic_Node_R", MicStandLocator);
            if (container.NativeLiveParts != null)
            {
                var source = container.NativeLiveParts.AllRenderers;
                renderers = new Renderer[source.Count];
                for (int i = 0; i < source.Count; i++) renderers[i] = source[i];
            }
            else renderers = container.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
                if (renderer != null && renderer.shadowCastingMode == ShadowCastingMode.On) { IsCastShadow = true; break; }
            initialized = true;
        }

        void Index(Transform node)
        {
            if (Bones.TryGetValue(node.name, out var previous) && previous != node)
                throw new InvalidOperationException("Ambiguous surviving live skeleton node: " + node.name);
            Bones[node.name] = node;
            for (int i = 0; i < node.childCount; i++) Index(node.GetChild(i));
        }
        void ValidateSkeletonPointer(Transform node, string key)
        {
            if (node == null || (node != Position && !node.IsChildOf(Position)))
                throw new InvalidOperationException("Native body AssetHolder['" + key + "'] is not in the surviving body skeleton.");
        }
        Transform EnsureNativeNode(string name, Transform parent)
        {
            var existing = Find(name);
            if (existing == null) existing = UniqueDirectChild(ModelRoot, name);
            if (existing != null) { Bones[name] = existing; return existing; }
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            created.Add(go); Bones.Add(name, go.transform);
            return go.transform;
        }
        public Transform Find(string name) => name != null && Bones.TryGetValue(name, out var node) && node != null ? node : null;
        Transform Require(string name) => Find(name) ?? throw new InvalidOperationException("Live skeleton lacks " + name + ".");
        static Transform UniqueDirectChild(Transform root, string name)
        {
            Transform result = null;
            for (int i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                if (child.name != name) continue;
                if (result != null) throw new InvalidOperationException("Ambiguous direct model child: " + name + ". Supply the surviving Position binding after merge.");
                result = child;
            }
            return result;
        }
        public static Transform AssetTransform(AssetHolder holder, string key)
        {
            if (holder == null || holder._assetTable?.list == null) return null;
            foreach (var pair in holder._assetTable.list)
                if (pair != null && string.Equals(pair.Key, key, StringComparison.Ordinal))
                {
                    if (pair.Value == null) return null;
                    if (pair.Value is GameObject go) return go.transform;
                    throw new InvalidOperationException("Native AssetHolder object is not a GameObject: " + key);
                }
            return null;
        }
        public static bool TryAssetValue(AssetHolder holder, string key, out float value)
        {
            value = 0;
            if (holder == null || holder._assetTableValue?.list == null) return false;
            foreach (var pair in holder._assetTableValue.list)
                if (pair != null && string.Equals(pair.Key, key, StringComparison.Ordinal)) { value = pair.Value; return true; }
            return false;
        }
        public bool TryGetRestPoseNode(Transform transform, out ISpringRestPoseNode node)
        {
            node = null;
            if (Container == null || Container.cySpringDataContainers == null) return false;
            foreach (var source in Container.cySpringDataContainers)
                if (source != null && source.TryGetRestPoseNode(transform, out node)) return true;
            return false;
        }

        public void PrepareFrame(int tick)
        {
            if (!IsAlive) return;
            if (tick < 0 || (hasPrepared && tick < preparedTick)) throw new ArgumentOutOfRangeException(nameof(tick));
            if (hasPrepared && tick == preparedTick) return;
            if (hipApplied && Hip != null && Hip.localPosition == hipAfter) Hip.localPosition = hipBefore;
            hipApplied = false; hasPrepared = true; preparedTick = tick;
        }
        public void ApplyAfterAnimation(int tick)
        {
            if (!IsAlive || !hasPrepared || tick != preparedTick || appliedTick == tick) return;
            appliedTick = tick;
            // HipTransformOffset.AfterUpdate0x509B170 + TransformAdd: authored local Y
            // correction. External clocks bracket the addition; a frozen repeat never accumulates.
            if (HipOffsetY == 0f || Hip == null) return;
            hipBefore = Hip.localPosition; hipAfter = hipBefore + Vector3.up * HipOffsetY;
            Hip.localPosition = hipAfter; hipApplied = true;
        }
        public void SetVisible(bool value) { foreach (var r in renderers) if (r != null) r.enabled = value; }
        public void SetCastShadow(bool value)
        {
            IsCastShadow = value;
            if (Container.NativeLiveParts != null)
            {
                var state = Container.NativeLiveParts.RenderState;
                if (state == null) throw new InvalidOperationException("Native actor render-state binding is not initialized.");
                state.SetCastShadow(value); // classified native casters, not every head/alpha renderer.
                return;
            }
            foreach (var r in renderers) if (r != null) r.shadowCastingMode = value ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
        public void SetSpringRate(float rate)
        {
            SpringRate = rate;
            // ModelController.SetCySpringRate0x51A2210 writes SpringRate, NOT solver BlendRate.
            if (Container.cySpringDataContainers == null) return;
            foreach (var source in Container.cySpringDataContainers)
                if (source != null && source.NativeSpring != null) source.NativeSpring.SpringRate = rate;
        }
        public void SetLayer(int layer)
        {
            if (Container.NativeLiveParts != null)
            {
                var state = Container.NativeLiveParts.RenderState;
                if (state == null) throw new InvalidOperationException("Native actor render-state binding is not initialized.");
                state.SetLiveLayerIndex(layer); // native0x5659970 protocol index; session maps to Unity layers.
                return;
            }
            foreach (var r in renderers) if (r != null) r.gameObject.layer = layer;
        }
        public void SetEmissiveColor(Color value)
        {
            if (emissiveLeases.Count == 0)
                foreach (var r in renderers)
                    if (r != null)
                    {
                        var materials = r.sharedMaterials;
                        for (int i = 0; i < materials.Length; i++)
                            if (materials[i] != null && materials[i].HasProperty("_EmissiveColor")) emissiveLeases.Add(RendererMaterialLease.Acquire(r, i));
                    }
            foreach (var lease in emissiveLeases)
            {
                if (!lease.IsAlive) throw new InvalidOperationException("A character material changed before its locator lease was released.");
                lease.Material.SetColor("_EmissiveColor", value);
            }
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (hipApplied && Hip != null && Hip.localPosition == hipAfter) Hip.localPosition = hipBefore;
            foreach (var lease in emissiveLeases) lease.Dispose();
            emissiveLeases.Clear();
            for (int i = created.Count - 1; i >= 0; i--) DestroyOwned(created[i]);
            created.Clear(); Bones.Clear();
        }
        void OnDestroy() => Dispose();
        static void DestroyOwned(UnityEngine.Object value)
        { if (value != null) { if (Application.isPlaying) UnityEngine.Object.Destroy(value); else UnityEngine.Object.DestroyImmediate(value); } }
    }
}
