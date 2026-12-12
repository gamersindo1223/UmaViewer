using System;
using UnityEngine;

namespace Gallop.Live
{
    // Native FakeLightParam TDI28728 / FakeLightUpdateInfo TDI28729 / FakeLightSource TDI28730
    // (RVAs 0x4EB2F40..0x4EB4830). A fake light is an authored segment between two locators
    // ("start"/"end") that character shaders shade against. The game publishes each light's
    // parameters as GLOBAL shader properties — ShaderManager.PropertyId 548..567, two slots —
    // plus the outline toggle 568 (dump lines 502428..502443, ShaderManager.SetFakeLight
    // 0x52FC790). UmaViewer loads the game's own character shaders from shader.a, so writing
    // the same global names reaches the same shader code; no custom shader is introduced.
    public struct FakeLightParam
    {
        public Vector3 StartPosition;
        public Vector3 EndPosition;
        public float StartRadius;
        public float EndRadius;
        public Color LightColor;
        public float StartIntensity;
        public float EndIntensity;
        public bool IsActive;
    }

    public struct FakeLightUpdateInfo
    {
        public bool IsEnabled;
        public float RadiusScale;
        public float IntensityScale;
    }

    public sealed class FakeLightSource : MonoBehaviour
    {
        public const int FakeLightMax = 2;
        const float MinimumRadius = 0.001f;
        const float RadiusSampleRange = 0.5f;
        const string StartLocatorName = "start";
        const string EndLocatorName = "end";

        // FakeLightSource.cctor 0x4EB48D0-equivalent: the raycast mask excludes the character
        // layer only when penetration is off. UmaViewer has no per-build layer table, so the
        // mask is provided by the owner (the lighting session passes the actor raycast mask).
        static readonly int[] StartPosIds =
            { Shader.PropertyToID("_FakeLightStartPos0"), Shader.PropertyToID("_FakeLightStartPos1") };
        static readonly int[] EndPosIds =
            { Shader.PropertyToID("_FakeLightEndPos0"), Shader.PropertyToID("_FakeLightEndPos1") };
        static readonly int[] StartRadiusIds =
            { Shader.PropertyToID("_FakeLightStartRadius0"), Shader.PropertyToID("_FakeLightStartRadius1") };
        static readonly int[] EndRadiusIds =
            { Shader.PropertyToID("_FakeLightEndRadius0"), Shader.PropertyToID("_FakeLightEndRadius1") };
        static readonly int[] StartIntensityIds =
            { Shader.PropertyToID("_FakeLightStartIntensity0"), Shader.PropertyToID("_FakeLightStartIntensity1") };
        static readonly int[] EndIntensityIds =
            { Shader.PropertyToID("_FakeLightEndIntensity0"), Shader.PropertyToID("_FakeLightEndIntensity1") };
        static readonly int[] ColorIds =
            { Shader.PropertyToID("_FakeLightColor0"), Shader.PropertyToID("_FakeLightColor1") };
        static readonly int[] RateIds =
            { Shader.PropertyToID("_FakeLightRate0"), Shader.PropertyToID("_FakeLightRate1") };
        static readonly int[] ReceiveColorIds =
            { Shader.PropertyToID("_FakeLightReceiveColor0"), Shader.PropertyToID("_FakeLightReceiveColor1") };
        static readonly int[] BlendModeIds =
            { Shader.PropertyToID("_FakeLightBlendMode0"), Shader.PropertyToID("_FakeLightBlendMode1") };

        Transform _startLocator, _endLocator;
        int _actorRaycastLayerMask;
        Vector3 _raycastEnd;
        bool _hasRaycastEnd;
        Color _lightColor = Color.white;
        float _startIntensity = 1f, _endIntensity = 1f;
        Renderer _radiusSourceRenderer;
        Mesh _radiusSourceMesh;
        bool _isEnabledTimelineOverride, _isInitialized;
        float _overrideStartRadius, _overrideEndRadius, _overrideStartIntensity, _overrideEndIntensity;
        FakeLightParam _rawFakeLightParam;
        int _slot = -1;

        public Color LightColor
        {
            get => _lightColor;
            set => _lightColor = value;
        }
        // ShaderManager.SetFakeLight also receives these two values outside FakeLightParam.
        // Keep them explicit so the live shader's receive tint/blend are not silently defaulted.
        public Color ReceiveColor { get; set; } = Color.white;
        public int BlendMode { get; set; }
        public int Slot => _slot;
        public bool IsInitialized => _isInitialized;
        /// <summary>
        /// Set by the lighting session for lights beyond the two native slots: they keep their
        /// authored parameter but must not write a global slot.
        /// </summary>
        public bool SuppressPublishing { get; set; }

        public FakeLightParam GetRawFakeLightParam() => _rawFakeLightParam; // 0x4EB3670

        // SetupRadiusSource 0x4EB3A20 / SetAutoRadius 0x4EB3850: sample the bound renderer's
        // bounds to derive default radii. CalcBillboardRadius 0x4EB3090 uses the mesh bounds
        // directly; CalcWashLightRadius 0x4EB3580 (no renderer) falls back to the wash-light
        // cone, i.e. the transform's own extent.
        void SetupRadiusSource()
        {
            _radiusSourceRenderer = GetComponent<Renderer>();
            if (_radiusSourceRenderer != null)
            {
                _radiusSourceMesh = _radiusSourceRenderer.GetComponent<MeshFilter>() != null
                    ? _radiusSourceRenderer.GetComponent<MeshFilter>().sharedMesh : null;
            }
        }

        public void Initialize(Transform startLocator, Transform endLocator, int actorRaycastLayerMask = 0) // 0x4EB36B0
        {
            if (_isInitialized) return;
            _startLocator = startLocator != null ? startLocator : transform.Find(StartLocatorName);
            _endLocator = endLocator != null ? endLocator : transform.Find(EndLocatorName);
            _actorRaycastLayerMask = actorRaycastLayerMask;
            SetupRadiusSource();
            _isInitialized = true;
            UpdateLightParamRaycast();
        }

        // TryGetLocators 0x4EB3C00: direct children named "start"/"end"; case-insensitive
        // fallback because authored environments vary in casing.
        public static bool TryGetLocators(Transform root, out Transform startLocator, out Transform endLocator)
        {
            startLocator = null; endLocator = null;
            if (root == null) return false;
            for (int i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                var name = child.name;
                if (name.Equals(StartLocatorName, StringComparison.OrdinalIgnoreCase)) startLocator = child;
                else if (name.Equals(EndLocatorName, StringComparison.OrdinalIgnoreCase)) endLocator = child;
            }
            return startLocator != null && endLocator != null;
        }

        // SetUpdateInfo 0x4EB39C0: timeline override scales applied on top of authored values.
        public void SetUpdateInfo(ref FakeLightUpdateInfo updateInfo)
        {
            _isEnabledTimelineOverride = updateInfo.IsEnabled;
            if (!updateInfo.IsEnabled) { _overrideStartRadius = _overrideEndRadius = 0f; _overrideStartIntensity = _overrideEndIntensity = 0f; return; }
            _overrideStartRadius = _overrideEndRadius = updateInfo.RadiusScale;
            _overrideStartIntensity = _overrideEndIntensity = updateInfo.IntensityScale;
        }

        // UpdateRawFakeLightParam 0x4EB4430: compose positions/radii/intensity into the struct.
        // UpdateLightParamRaycast 0x4EB4000 supplies the clipped endpoint when the stage session
        // provides its actor layer mask; without that mask, the authored end locator is retained.
        public void UpdateRawFakeLightParam()
        {
            var start = _startLocator != null ? (Vector3)_startLocator.position : transform.position;
            var end = _hasRaycastEnd ? _raycastEnd
                : _endLocator != null ? (Vector3)_endLocator.position : transform.position + transform.forward;
            float startRadius, endRadius;
            SetAutoRadius(out startRadius, out endRadius);
            if (_isEnabledTimelineOverride)
            {
                startRadius = Mathf.Max(MinimumRadius, startRadius * _overrideStartRadius);
                endRadius = Mathf.Max(MinimumRadius, endRadius * _overrideEndRadius);
            }
            float startIntensity = _startIntensity, endIntensity = _endIntensity;
            if (_isEnabledTimelineOverride)
            {
                startIntensity *= _overrideStartIntensity;
                endIntensity *= _overrideEndIntensity;
            }
            _rawFakeLightParam = new FakeLightParam
            {
                StartPosition = start,
                EndPosition = end,
                StartRadius = startRadius,
                EndRadius = endRadius,
                LightColor = _lightColor,
                StartIntensity = startIntensity,
                EndIntensity = endIntensity,
                IsActive = isActiveAndEnabled && _startLocator != null && _endLocator != null
            };
        }

        void SetAutoRadius(out float startRadius, out float endRadius) // 0x4EB3850
        {
            if (_radiusSourceRenderer != null)
            {
                var bounds = _radiusSourceRenderer.bounds;
                startRadius = Mathf.Max(MinimumRadius, bounds.extents.magnitude * RadiusSampleRange);
                endRadius = startRadius;
                return;
            }
            // CalcWashLightRadius fallback: transform scale carries the cone size.
            startRadius = Mathf.Max(MinimumRadius, Mathf.Max(transform.lossyScale.x, transform.lossyScale.y) * RadiusSampleRange);
            endRadius = startRadius;
        }

        // UpdateLightParamRaycast 0x4EB4000: shorten the authored segment at the first actor hit.
        // The native layer mask is installation-specific, so the owner passes its actor mask at
        // Initialize. Mask 0 means no physics query (e.g. isolated offline previews).
        public void UpdateLightParamRaycast()
        {
            _hasRaycastEnd = false;
            if (_startLocator != null && _endLocator != null && _actorRaycastLayerMask != 0)
            {
                Vector3 start = _startLocator.position;
                Vector3 delta = _endLocator.position - start;
                float distance = delta.magnitude;
                if (distance > MinimumRadius && Physics.Raycast(start, delta / distance, out var hit,
                    distance, _actorRaycastLayerMask, QueryTriggerInteraction.Ignore))
                {
                    _raycastEnd = hit.point;
                    _hasRaycastEnd = true;
                }
            }
            UpdateRawFakeLightParam();
        }

        /// <summary>Publishes this light into one of the two global slots. Slot 0/1, or -1 to auto-pick.</summary>
        public void Publish(int slot = -1)
        {
            UpdateLightParamRaycast();
            int use = slot >= 0 ? slot : _slot >= 0 ? _slot : 0;
            _slot = use;
            if (use >= FakeLightMax) return;
            var p = _rawFakeLightParam;
            Shader.SetGlobalVector(StartPosIds[use], p.StartPosition);
            Shader.SetGlobalVector(EndPosIds[use], p.EndPosition);
            Shader.SetGlobalFloat(StartRadiusIds[use], p.StartRadius);
            Shader.SetGlobalFloat(EndRadiusIds[use], p.EndRadius);
            Shader.SetGlobalFloat(StartIntensityIds[use], p.StartIntensity);
            Shader.SetGlobalFloat(EndIntensityIds[use], p.EndIntensity);
            Shader.SetGlobalColor(ColorIds[use], p.LightColor);
            Shader.SetGlobalFloat(RateIds[use], p.IsActive ? 1f : 0f);
            Shader.SetGlobalColor(ReceiveColorIds[use], ReceiveColor);
            Shader.SetGlobalInt(BlendModeIds[use], BlendMode);
        }

        public static void ResetSlot(int index) // ShaderManager.ResetFakeLight 0x52F8C80
        {
            if (index < 0 || index >= FakeLightMax) return;
            Shader.SetGlobalFloat(RateIds[index], 0f);
        }

        public static void SetIsFakeLightOutline(bool isEnable) // 0x52FCE30
            => Shader.SetGlobalInt(Shader.PropertyToID("_IsFakeLightOutline"), isEnable ? 1 : 0);

        void Update()
        {
            // Unregistered components must not all race to overwrite native slot 0; only the
            // lighting session assigns a stable slot and enables automatic publication.
            if (_isInitialized && isActiveAndEnabled && !SuppressPublishing && _slot >= 0)
                Publish(_slot);
        }
    }
}
