using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    // Exact October Gallop.Live.FakeShadowController serialized identity/layout. Runtime
    // is externally clocked by PropsManager (Initialize0x4D7BE90, late0x4D7B870).
    // Parameters come from the common shadow prefab; defaults below are ctor0x4D7C250.
    public sealed class FakeShadowController : MonoBehaviour, IDisposable
    {
        public enum Type { Normal = 0, Projection = 1 }
        [SerializeField] private float _maxAlpha = 1f;
        [SerializeField] private float _shadowPower = .75f;
        [SerializeField] private Color _color = UnityEngine.Color.black;
        [SerializeField] private Transform _rootTransform;
        [SerializeField] private Transform _locationTransform;
        [SerializeField] private float _crossHeight = 2f;
        readonly List<RendererMaterialLease> leases = new List<RendererMaterialLease>();
        Renderer shadowRenderer;
        LightProjection projection;
        Material shadowMaterial;
        Vector3 position, offset, scale = Vector3.one;
        float rootInitialY, alpha = -1f;
        Color previousColor = UnityEngine.Color.black;
        bool initialized, disposed, forceUpdate, requestedVisible, hasVisibilityRequest;
        bool originalEnabled, originalForceOff, originalProjectionEnabled, outfitActive = true;
        bool hasRendererSnapshot, hasProjectionSnapshot;
        bool? writtenEnabled, writtenForceOff, writtenProjectionEnabled;
        int originalSorting;
        int? writtenSorting;
        readonly Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();
        readonly Dictionary<GameObject, int> writtenLayers = new Dictionary<GameObject, int>();
        Type shadowType;
        static readonly int IntensityId = Shader.PropertyToID("_ShadowIntensity");
        static readonly int ColorId = Shader.PropertyToID("_ShadowColor");

        public Func<Shader, Shader> MaterialShaderResolver { get; set; }
        public float MaxAlpha { get => _maxAlpha; set { _maxAlpha = value; forceUpdate = true; } }
        public float ShadowPower { get => _shadowPower; set { _shadowPower = value; forceUpdate = true; } }
        public Color Color { get => _color; set { _color = value; forceUpdate = true; } }
        public float CrossHeight => _crossHeight;
        public float Alpha => alpha;
        public Transform RootTransform
        {
            get => _rootTransform;
            set { _rootTransform = value; rootInitialY = value != null ? value.position.y : 0f; }
        }
        public Transform LocationTransform { get => _locationTransform; set => _locationTransform = value; }
        public Material ShadowMaterial { set { shadowMaterial = value; forceUpdate = true; } }
        public Vector3 OffsetPos { get => offset; set { offset = value; forceUpdate = true; } }
        public Vector3 Scale { get => scale; set { scale = value; forceUpdate = true; } }
        public Type ShadowType
        {
            get => shadowType;
            set
            {
                //0x4D7C690: only an actual projection component admits Projection; other
                //values resolve Normal. Transfer visible state from the current draw path.
                Type next = projection != null && value == Type.Projection ? Type.Projection : Type.Normal;
                if (next == shadowType) return;
                if (initialized && outfitActive)
                    requestedVisible = shadowType == Type.Projection ? projection != null && projection.IsEnable
                        : shadowRenderer != null && shadowRenderer.enabled;
                shadowType = next; forceUpdate = true;
                ApplyVisibility();
            }
        }
        public bool IsLightProjection => projection != null;
        public LightProjection LightProjection => projection;
        public Renderer Renderer => shadowRenderer;
        public bool IsVisible
        {
            get => requestedVisible;
            set
            {
                requestedVisible = value; hasVisibilityRequest = true;
                ApplyVisibility();
                forceUpdate = true;
            }
        }

        public void Initialize()
        {
            if (disposed) throw new ObjectDisposedException(nameof(FakeShadowController));
            if (initialized) return;
            try
            {
                var projections = GetComponentsInChildren<LightProjection>(true);
                if (projections.Length > 1) throw new InvalidOperationException("Native fake shadow has ambiguous LightProjection children.");
                projection = projections.Length == 1 ? projections[0] : null;
                if (projection != null)
                {
                    originalProjectionEnabled = projection.IsEnable; hasProjectionSnapshot = true;
                    projection.Initialize(); // CustomProjector owns its one explicit runtime material.
                    if (MaterialShaderResolver != null && projection.Material != null)
                    {
                        var shader = MaterialShaderResolver(projection.Material.shader);
                        if (shader == null) throw new InvalidOperationException("Native projection shadow shader could not be resolved.");
                        projection.Material.shader = shader;
                    }
                }
                shadowRenderer = GetComponentInChildren<Renderer>(true);
                if (shadowRenderer != null)
                {
                    originalEnabled = shadowRenderer.enabled; originalForceOff = shadowRenderer.forceRenderingOff;
                    originalSorting = shadowRenderer.sortingOrder; hasRendererSnapshot = true;
                    if (!hasVisibilityRequest) requestedVisible = originalEnabled;
                    var materials = shadowRenderer.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        if (materials[i] == null) throw new InvalidOperationException("Native prop shadow contains a null material slot.");
                        var lease = RendererMaterialLease.Acquire(shadowRenderer, i); leases.Add(lease);
                        if (shadowMaterial != null) lease.ApplyNativeTemplate(shadowMaterial);
                        if (MaterialShaderResolver != null)
                        {
                            var shader = MaterialShaderResolver(lease.Material.shader);
                            if (shader == null) throw new InvalidOperationException("Native shadow shader could not be resolved.");
                            lease.Material.shader = shader;
                        }
                        lease.Material.SetFloat(IntensityId, 1f); // Initialize0x4D7C1BB.
                    }
                }
                initialized = true; alpha = -1f; forceUpdate = true;
                if (projection == null) shadowType = Type.Normal;
                if (hasVisibilityRequest) ApplyVisibility();
            }
            catch { Dispose(); throw; }
        }

        void ApplyVisibility()
        {
            if (!initialized || disposed) return;
            //0x4D7C430: mutually exclusive normal renderer/projector routes. The outfit
            //force-off gate remains separate from requested visibility and never hides roots.
            if (shadowRenderer != null)
            {
                bool enabled = shadowType == Type.Normal && requestedVisible;
                shadowRenderer.enabled = enabled; writtenEnabled = enabled;
            }
            if (projection != null)
            {
                bool enabled = shadowType == Type.Projection && requestedVisible && outfitActive;
                projection.IsEnable = enabled; writtenProjectionEnabled = enabled;
            }
        }
        public void SetOutfitActive(bool active)
        {
            if (disposed) throw new ObjectDisposedException(nameof(FakeShadowController));
            outfitActive = active;
            if (shadowRenderer != null)
            {
                bool off = originalForceOff || !active;
                shadowRenderer.forceRenderingOff = off; writtenForceOff = off;
            }
            if (projection != null)
            {
                bool enabled = shadowType == Type.Projection && requestedVisible && active;
                projection.IsEnable = enabled; writtenProjectionEnabled = enabled;
            }
        }
        public void SetLayer(int layer) => SetLayerRecursive(transform, layer);
        public void SetRendererLayer(int layer)
        { if (shadowRenderer != null) SetLayerRecursive(shadowRenderer.transform, layer); }
        void SetLayerRecursive(Transform root, int layer)
        {
            if (disposed) throw new ObjectDisposedException(nameof(FakeShadowController));
            if (layer < 0 || layer > 31) throw new ArgumentOutOfRangeException(nameof(layer));
            // FakeShadowController0x4D7C200/220 both call GameObjectUtil.SetLayer0x4B3BB60.
            foreach (var node in root.GetComponentsInChildren<Transform>(true))
            {
                var target = node.gameObject;
                if (!originalLayers.ContainsKey(target)) originalLayers.Add(target, target.layer);
                else if (writtenLayers.TryGetValue(target, out int last) && target.layer != last) originalLayers[target] = target.layer;
                target.layer = layer; writtenLayers[target] = layer;
            }
        }

        public static float CalculateAlpha(float maximum, float power, float crossHeight, float rootY, float locationY, float capturedRootY)
        {
            //0x4D7BA95..0x4D7BADF: clamp loss, subtract, multiply, truncate to 1/64.
            // No distance-squared/light-intensity approximation or renderer-bounds floor.
            float value = (maximum - Mathf.Clamp((rootY - (capturedRootY + locationY)) * crossHeight, 0f, maximum)) * power;
            return (int)(value * 64f) * (1f / 64f);
        }
        public void AlterLateUpdate()
        {
            if (!initialized || disposed || _rootTransform == null) return;
            position.x = _rootTransform.position.x; position.z = _rootTransform.position.z;
            float locationY = 0f;
            if (_locationTransform != null) { locationY = _locationTransform.position.y; position.y = locationY; }
            position += offset;
            transform.SetPositionAndRotation(position, Quaternion.identity);
            transform.localScale = scale;
            float next = CalculateAlpha(_maxAlpha, _shadowPower, _crossHeight, _rootTransform.position.y, locationY, rootInitialY);
            bool changed = forceUpdate || !Mathf.Approximately(alpha, next) || previousColor != _color;
            if (!changed) return;
            if (shadowType == Type.Normal)
            {
                if (shadowRenderer == null || !shadowRenderer.enabled) return;
                alpha = next; previousColor = _color;
                foreach (var lease in leases)
                {
                    if (!lease.IsAlive) throw new InvalidOperationException("Native shadow material was replaced before release.");
                    lease.Material.SetFloat(IntensityId, alpha); lease.Material.SetColor(ColorId, _color);
                }
                shadowRenderer.sortingOrder = 100 + (int)(alpha * 64f); //0x4D7BCCE; source alpha already quantized.
                writtenSorting = shadowRenderer.sortingOrder;
            }
            else if (shadowType == Type.Projection)
            {
                if (projection == null || projection.Material == null) throw new InvalidOperationException("A projection shadow requires its native LightProjection material.");
                alpha = next; previousColor = _color;
                projection.Material.SetColor("_Color", _color); // ShaderManager.PropertyId.Color=88.
                projection.Material.SetFloat(IntensityId, alpha);
            }
            forceUpdate = false;
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (shadowRenderer != null && hasRendererSnapshot)
            {
                if (writtenEnabled.HasValue && shadowRenderer.enabled == writtenEnabled.Value) shadowRenderer.enabled = originalEnabled;
                if (writtenForceOff.HasValue && shadowRenderer.forceRenderingOff == writtenForceOff.Value) shadowRenderer.forceRenderingOff = originalForceOff;
                if (writtenSorting.HasValue && shadowRenderer.sortingOrder == writtenSorting.Value) shadowRenderer.sortingOrder = originalSorting;
            }
            foreach (var pair in originalLayers)
                if (pair.Key != null && writtenLayers.TryGetValue(pair.Key, out int last) && pair.Key.layer == last) pair.Key.layer = pair.Value;
            originalLayers.Clear(); writtenLayers.Clear();
            for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
            leases.Clear();
            // Session unregisters this projector BEFORE prop/character teardown. Release
            // is idempotent with CustomProjector.OnDestroy; no unrelated clone is destroyed.
            if (projection != null)
            {
                if (hasProjectionSnapshot && writtenProjectionEnabled.HasValue && projection.IsEnable == writtenProjectionEnabled.Value)
                    projection.IsEnable = originalProjectionEnabled;
                projection.Projector.ReleaseRuntimeMaterial();
            }
            projection = null; shadowRenderer = null; shadowMaterial = null; initialized = false;
        }
        void OnDestroy() => Dispose();
    }
}
