using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    // CharacterObject0x4D75D70/0x4D73780: two reserved model contexts, one active
    // locator/effect/prop context. Inactive outfits keep their clocks/rest bindings alive.
    [DisallowMultipleComponent]
    public sealed class LiveActiveOutfitOwner : MonoBehaviour, IDisposable
    {
        readonly List<LiveLoadedModelParts> models = new List<LiveLoadedModelParts>();
        IReadOnlyList<LiveLoadedModelParts> modelsReadOnly;
        readonly Dictionary<Renderer, bool> originalForceOff = new Dictionary<Renderer, bool>();
        readonly Dictionary<Renderer, bool> lastForceOff = new Dictionary<Renderer, bool>();
        readonly Dictionary<Transform, Vector3> scaleBases = new Dictionary<Transform, Vector3>();
        readonly HashSet<Renderer> scratchCurrent = new HashSet<Renderer>();
        readonly List<Renderer> scratchRemoved = new List<Renderer>();
        Action<LiveLoadedModelParts> bind, unbind;
        bool initialized, disposed, applyingVisibility;
        bool externalVisual;
        bool suppressNativeVisuals;
        public bool NativeVisualsSuppressed => suppressNativeVisuals;
        public void SetNativeVisualsSuppressed(bool suppressed)
        {
            RequireAlive();
            if (suppressNativeVisuals == suppressed) { ApplyCurrentRendererGates(); return; }
            suppressNativeVisuals = suppressed;
            ApplyCurrentRendererGates();
        }
        internal void UseExternalVisual(bool enabled)
        {
            if (!initialized || disposed || externalVisual == enabled) return;
            externalVisual = enabled;
            ApplyCurrentRendererGates();
        }
        int lastCameraGateFrame = -1;
        bool cameraGatePending = true;
        bool? realShadowEnabled;
        LiveNativeModelLayerMap layerMap;
        public LiveActorPlan Plan { get; private set; }
        public IReadOnlyList<LiveLoadedModelParts> Models => modelsReadOnly ?? (modelsReadOnly = models.AsReadOnly());
        public IEnumerable<UmaContainerCharacter> AllContainers => models.Select(model => model.Container);
        public int ActiveModelIndex { get; private set; }
        public LiveLoadedModelParts CurrentModel => initialized && !disposed ? models[ActiveModelIndex] : null;
        public UmaContainerCharacter CurrentContainer => CurrentModel?.Container;
        public LiveModelPlan CurrentContext => CurrentModel?.Plan;
        public bool Visible { get; private set; } = true;
        public float ScaleFactor { get; private set; } = 1;
        public event Action<LiveLoadedModelParts, LiveLoadedModelParts> ActiveModelChanged;
        public event Action<LiveLoadedModelParts, Cutt.LiveFormationState> FormationApplied;
        public event Action<LiveLoadedModelParts, float, float> WarmUpRequested;
        int previousWarmUpFrame;

        public void Initialize(LiveActorPlan plan, IReadOnlyList<LiveLoadedModelParts> loaded,
            Action<LiveLoadedModelParts> bindActive, Action<LiveLoadedModelParts> unbindActive)
        {
            if (initialized || disposed) throw new InvalidOperationException("Outfit owner is already initialized/disposed.");
            if (plan == null || loaded == null) throw new ArgumentNullException(plan == null ? nameof(plan) : nameof(loaded));
            if (loaded.Count != plan.Models.Count || loaded.Count < 1 || loaded.Count > 2)
                throw new InvalidOperationException("Loaded native model count does not match the complete actor plan.");
            for (int i = 0; i < loaded.Count; i++)
                if (loaded[i] == null || loaded[i].IsDisposed || loaded[i].Plan != plan.Models[i] || loaded[i].Container == null)
                    throw new InvalidOperationException("Loaded native outfit/order mismatch at " + i);
            Plan = plan; bind = bindActive ?? throw new ArgumentNullException(nameof(bindActive));
            unbind = unbindActive ?? throw new ArgumentNullException(nameof(unbindActive));
            // Validate before subscribing or owning any loaded model. A bad second slot
            // must not leave the first renderer/history half-owned after Initialize throws.
            var seenRenderers = new HashSet<Renderer>();
            var bases = new Dictionary<Transform, Vector3>();
            foreach (var model in loaded)
            {
                model.RefreshRenderers();
                foreach (var renderer in model.AllRenderers)
                    if (renderer != null && !seenRenderers.Add(renderer))
                        throw new InvalidOperationException("Two native outfits cannot own the same renderer.");
                var scaleRoot = model.Container.Position != null ? model.Container.Position : model.Container.transform;
                if (bases.ContainsKey(scaleRoot)) throw new InvalidOperationException("Native outfits cannot share a scale root.");
                bases.Add(scaleRoot, scaleRoot.localScale);
            }
            foreach (var pair in bases) scaleBases.Add(pair.Key, pair.Value);
            models.AddRange(loaded);
            foreach (var model in models)
            {
                if (model.RenderState == null) model.RenderState = new LiveNativeModelRenderState(model);
                model.RenderersChanged += OnRenderersChanged;
            }
            initialized = true; ActiveModelIndex = 0;
            try { bind(CurrentModel); RefreshRendererGates(); OfflineLiveVisual.TryAttach(this); }
            catch { Dispose(); throw; }
        }

        public void SetActiveModel(int index)
        {
            RequireAlive();
            // The native signed comparison retains negative indices and subsequently fails
            // array access. Reject that invalid request before any visible/runtime mutation.
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            int next = index < models.Count ? index : 0;
            if (next == ActiveModelIndex) { ApplyCurrentRendererGates(); return; }
            var old = CurrentModel; int previous = ActiveModelIndex;
            unbind(old);
            ActiveModelIndex = next;
            try
            {
                bind(CurrentModel);
                ApplyVisible();
                ActiveModelChanged?.Invoke(old, CurrentModel);
            }
            catch
            {
                try { unbind(CurrentModel); }
                finally { ActiveModelIndex = previous; bind(old); ApplyVisible(); }
                throw;
            }
        }
        public void SetVisible(bool visible)
        {
            RequireAlive();
            bool changed = Visible != visible;
            Visible = visible;
            if (changed) ApplyVisible();
            else ApplyCurrentRendererGates();
        }
        void ApplyVisible() => RefreshRendererGates();
        void OnRenderersChanged()
        {
            if (!initialized || disposed) return;
            // During a refresh the new inventory is already published. Gate it BEFORE
            // optional shader/material binding can fail; never recurse into the scan.
            if (applyingVisibility) ApplyCurrentRendererGates(); else RefreshRendererGates();
        }
        public void RefreshRendererGates()
        {
            RequireAlive();
            if (applyingVisibility) return;
            applyingVisibility = true;
            try
            {
                scratchCurrent.Clear();
                for (int m = 0; m < models.Count; m++)
                {
                    var model = models[m];
                    model.RefreshRenderers();
                    var renderers = model.AllRenderers;
                    for (int i = 0; i < renderers.Count; i++)
                    {
                        var renderer = renderers[i];
                        if (renderer != null && !scratchCurrent.Add(renderer))
                            throw new InvalidOperationException("Two native outfits cannot own the same renderer.");
                    }
                }
                scratchRemoved.Clear();
                foreach (var renderer in originalForceOff.Keys)
                    if (renderer == null || !scratchCurrent.Contains(renderer)) scratchRemoved.Add(renderer);
                for (int i = 0; i < scratchRemoved.Count; i++)
                {
                    var renderer = scratchRemoved[i];
                    RestoreGate(renderer);
                    originalForceOff.Remove(renderer); lastForceOff.Remove(renderer);
                }
                ApplyCurrentRendererGates();
            }
            finally { scratchCurrent.Clear(); scratchRemoved.Clear(); applyingVisibility = false; }
        }
        void ApplyCurrentRendererGates()
        {
            // forceRenderingOff is an extra ownership gate, never a replacement for
            // renderer.enabled, activeSelf or any Animator/physics/rest-pose history.
            for (int i = 0; i < models.Count; i++)
            {
                var renderers = models[i].AllRenderers;
                for (int r = 0; r < renderers.Count; r++)
                {
                    var renderer = renderers[r];
                    if (renderer == null) continue;
                    bool current = renderer.forceRenderingOff;
                    bool known = lastForceOff.TryGetValue(renderer, out bool last);
                    if (!originalForceOff.TryGetValue(renderer, out bool orig) || (known && current != last))
                        originalForceOff[renderer] = orig = current;
                    bool off = orig || suppressNativeVisuals || !Visible || externalVisual || i != ActiveModelIndex;
                    if (current != off) renderer.forceRenderingOff = off;
                    if (!known || last != off) lastForceOff[renderer] = off;
                }
            }
        }
        void RestoreGate(Renderer renderer)
        {
            if (renderer != null && lastForceOff.TryGetValue(renderer, out bool applied) && renderer.forceRenderingOff == applied)
                renderer.forceRenderingOff = originalForceOff[renderer];
        }
        // Safety net for late-added renderers. Main can call RefreshRendererGates after its
        // own facial/effect creation; both render pipelines also gate before camera culling.
        void LateUpdate()
        {
            if (!initialized || disposed) return;
            if (!Application.isPlaying) { RefreshRendererGates(); return; }
            cameraGatePending = true;
        }
        void BeforeCamera(Camera camera)
        {
            if (!initialized || disposed) return;
            if (!Application.isPlaying) { RefreshRendererGates(); return; }
            int frame = Time.frameCount;
            if (!cameraGatePending && lastCameraGateFrame == frame) return;
            cameraGatePending = false;
            lastCameraGateFrame = frame;
            ApplyCurrentRendererGates();
        }
        void BeforeSrpCamera(UnityEngine.Rendering.ScriptableRenderContext context, Camera camera) => BeforeCamera(camera);
        void OnEnable()
        {
            Camera.onPreCull += BeforeCamera;
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += BeforeSrpCamera;
        }
        void OnDisable()
        {
            Camera.onPreCull -= BeforeCamera;
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= BeforeSrpCamera;
        }
        public void ConfigureRendering(LiveNativeModelLayerMap layers, bool enableRealShadow)
        {
            RequireAlive(); layerMap = layers ?? throw new ArgumentNullException(nameof(layers));
            realShadowEnabled = enableRealShadow;
            foreach (var model in models) model.RenderState.ConfigureLayers(layerMap);
        }
        public void SetScaleFactor(float scale)
        {
            RequireAlive();
            if (float.IsNaN(scale) || float.IsInfinity(scale)) throw new ArgumentOutOfRangeException(nameof(scale));
            // CharacterObject.SetScaleFactor0x4D76E70 iterates ALL reserved models. The
            // initial native body scale is captured after main's merge/SetHeight finalization.
            foreach (var pair in scaleBases) if (pair.Key != null) pair.Key.localScale = pair.Value * scale;
            ScaleFactor = scale;
        }
        public void ApplyFormation(Cutt.LiveFormationState state, bool changeVisibility = true)
        {
            RequireAlive();
            if (state.Key == null) throw new ArgumentException("Formation state has no current key.", nameof(state));
            // SetVisible already checks every renderer gate when the dress is unchanged.
            if (!changeVisibility || state.Key.DressIndex != ActiveModelIndex) SetActiveModel(state.Key.DressIndex);
            if (changeVisibility) SetVisible(state.Key.visible);
            if (changeVisibility && !state.Key.visible) return;
            if (state.Key.IsLayerIndex && layerMap == null)
                throw new InvalidOperationException("Native GraphicsSettings layer mapping was not supplied.");
            bool castShadow = state.Key.IsCastShadow && (state.Key.IsForcedCastShadow
                || (realShadowEnabled ?? throw new InvalidOperationException("Native live real-shadow quality was not supplied.")));
            // Native UpdateCharactorLocater0x4DF5269..52B5 resets a disabled scale
            // channel to1; retaining the previous enabled key would leak its scale forward.
            SetScaleFactor(state.Key.IsEnabledScaleFactor ? state.ScaleFactor : 1f);
            foreach (var model in models)
            {
                model.RenderState.ApplyFormation(state, castShadow);
                model.Materials?.ApplyFormation(state);
                if (model.Effects != null) { model.Effects.Speed = state.EmissiveSpeed; model.Effects.EnergyScale = state.EmissiveEnergy; }
                FormationApplied?.Invoke(model, state); // main: locator/spring/IK/expression owners.
            }
            if (!state.Key.warmUpCySpring) previousWarmUpFrame = 0;
            else if (previousWarmUpFrame != state.Key.frame)
            {
                foreach (var model in models) WarmUpRequested?.Invoke(model, state.Key.CySpringWarmUpTime, state.Key.PropCySpringWarmUpTime);
                previousWarmUpFrame = state.Key.frame; // native0x4DF42F0 deduplicates authored key frame, not wall clock.
            }
        }

        public void SetWet(bool wet)
        {
            RequireAlive();
            if (models.Any(model => model.Materials == null || !model.Materials.IsAlive))
                throw new InvalidOperationException("An outfit material binding was replaced; wet state was not partially changed.");
            foreach (var model in models) model.Materials.SetWet(wet);
        }
        void RequireAlive()
        { if (!initialized || disposed) throw new InvalidOperationException("Native outfit owner is not live."); }
        public void Dispose()
        {
            if (disposed) return;
            var current = CurrentModel; disposed = true;
            var visual = GetComponent<OfflineLiveVisual>();
            if (visual) visual.Release();
            OnDisable();
            foreach (var model in models) model.RenderersChanged -= OnRenderersChanged;
            try { if (current != null) unbind?.Invoke(current); }
            finally
            {
                foreach (var renderer in originalForceOff.Keys) RestoreGate(renderer);
                foreach (var pair in scaleBases)
                    if (pair.Key != null && pair.Key.localScale == pair.Value * ScaleFactor) pair.Key.localScale = pair.Value;
                for (int i = models.Count - 1; i >= 0; i--) models[i].Dispose();
                models.Clear(); originalForceOff.Clear(); lastForceOff.Clear(); scaleBases.Clear();
                bind = unbind = null; ActiveModelChanged = null; FormationApplied = null; WarmUpRequested = null;
            }
        }
        void OnDestroy() => Dispose();
    }
}
