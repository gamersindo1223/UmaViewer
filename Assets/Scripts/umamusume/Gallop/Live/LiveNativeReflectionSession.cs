using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// Ordinary-live ownership for native planar mirrors, water and stage FOV shifts.
    /// Stage supplies source-scoped instantiated roots through its existing sink; the
    /// render host registers explicit cameras in pre-created session renderer graphs.
    /// </summary>
    public sealed class LiveNativeReflectionSession : ILiveStageRuntimeReflectionSink, IDisposable
    {
        sealed class ShiftWork
        {
            internal StageFovShift Component;
            internal Vector3 Position, AppliedPosition;
            internal float Fov, Power, AppliedFov, AppliedPower;
            internal bool Y, AppliedY, WrotePosition, WroteParameters;
            internal ShiftWork(StageFovShift component)
            { Component = component; Position = component.transform.position; Fov = component.BaseFov; Power = component.ShiftPower; Y = component.IsShiftY; }
            internal void Apply(in EnvironmentStageFovShiftUpdateInfo info)
            {
                if (Component == null) return;
                if (WroteParameters)
                {
                    if (!Component.BaseFov.Equals(AppliedFov)) Fov = Component.BaseFov;
                    if (!Component.ShiftPower.Equals(AppliedPower)) Power = Component.ShiftPower;
                    if (Component.IsShiftY != AppliedY) Y = Component.IsShiftY;
                }
                Component.BaseFov = AppliedFov = info.BaseFov; Component.ShiftPower = AppliedPower = info.ShiftPower;
                Component.IsShiftY = AppliedY = info.IsShiftY; WroteParameters = true;
            }
            internal void Update(Camera camera)
            {
                if (Component == null) return;
                if (!StageFovShift.TryCalculatePosition(Component.BaseFov, Component.ShiftPower, Component.IsShiftY,
                    camera.fieldOfView, camera.transform.position, camera.transform.forward, out var position)) return;
                if (WrotePosition && !Component.transform.position.Equals(AppliedPosition)) Position = Component.transform.position;
                Component.transform.position = AppliedPosition = position; WrotePosition = true;
            }
            internal void Restore()
            {
                if (Component == null) return;
                if (WrotePosition && Component.transform.position.Equals(AppliedPosition)) Component.transform.position = Position;
                if (!WroteParameters) return;
                if (Component.BaseFov.Equals(AppliedFov)) Component.BaseFov = Fov;
                if (Component.ShiftPower.Equals(AppliedPower)) Component.ShiftPower = Power;
                if (Component.IsShiftY == AppliedY) Component.IsShiftY = Y;
            }
        }
        sealed class RootWork
        {
            internal GameObject Root;
            internal LiveResourceLocation Source;
            internal readonly List<LiveNativeReflectionCamera> Mirrors = new List<LiveNativeReflectionCamera>();
            internal readonly List<LiveNativeReflectionWater> Waters = new List<LiveNativeReflectionWater>();
            internal readonly List<ShiftWork> Shifts = new List<ShiftWork>();
            internal readonly Dictionary<MirrorReflection, bool> QualityDisabled = new Dictionary<MirrorReflection, bool>();
        }
        sealed class ModelPolicyWork
        {
            internal LiveNativeModelRenderState Owner;
            internal LiveNativeModelRenderState.MirrorPolicy Previous, Applied;
        }
        readonly Dictionary<GameObject, RootWork> roots = new Dictionary<GameObject, RootWork>();
        readonly List<RootWork> orderedRoots = new List<RootWork>();
        readonly List<LiveNativeReflectionCamera> cameras = new List<LiveNativeReflectionCamera>();
        readonly Dictionary<int, LiveNativeReflectionCamera> byName = new Dictionary<int, LiveNativeReflectionCamera>();
        readonly Dictionary<Camera, LiveNativeReflectionCamera> byCamera = new Dictionary<Camera, LiveNativeReflectionCamera>();
        readonly Func<Camera> mainCamera;
        readonly Func<int, Camera> insetCamera;
        readonly Func<Camera, float> fovFactor;
        readonly Func<LiveNativeReflectionCamera, IDisposable> registrar;
        LiveNativeReflectionLayerScope cameraLayers;
        readonly Dictionary<LiveLoadedModelParts, ModelPolicyWork> appliedVisibility = new Dictionary<LiveLoadedModelParts, ModelPolicyWork>();
        readonly Dictionary<LiveLoadedModelParts, LiveNativeReflectionHeadBounds> headBounds = new Dictionary<LiveLoadedModelParts, LiveNativeReflectionHeadBounds>();
        Camera drawing;
        bool disposed, hasMirror, hasWater, hasFov;
        int nextIndex;
        long preparedFrame = long.MinValue;
        EnvironmentMirrorUpdateInfo environmentMirror;
        EnvironmentWaterReflectionUpdateInfo environmentWater;
        EnvironmentStageFovShiftUpdateInfo environmentFov;

        public UnityEngine.Object Owner { get; }
        public LiveNativeQualityContext Quality { get; private set; }
        public LiveNativeModelLayerMap Layers { get; }
        public LiveNativeReflectionShaderLibrary Shaders { get; }
        public IReadOnlyList<LiveNativeReflectionCamera> Cameras => cameras.AsReadOnly();
        public bool IsDisposed => disposed;
        public ILiveMovieExactAssetProvider Assets { get; set; }
        public Func<IReadOnlyList<LiveActiveOutfitOwner>> Actors { get; set; }
        public Func<int, bool, Transform> FootTransform { get; set; }
        public Func<IReadOnlyList<LiveProp>> Props { get; set; }
        // Exact LiveTimelineData TDI28668+0xC4/+0xC5; not settings.csv or camera-role guesses.
        public bool ChangeCharacterLayersOnlyDuringMirrorRendering { get; set; }
        public bool RenderMirrorObjectOnlyOnBaseCamera { get; set; }
        // Optional observation hook. Native bounds behavior is always executed by the
        // session-owned LiveNativeReflectionHeadBounds adapter, not delegated to a dead sink.
        public Action<int, bool> ExpandHeadBounds { get; set; }
        public Func<bool> IsPaused { get; set; }
        public Func<float> DeltaTime { get; set; }
        public Func<LiveNativeReflectionCamera, RenderTexture, RenderTexture, ILiveRenderResizeTransaction> PrepareTargetReplacement { get; set; }
        public event Action<LiveNativeReflectionCamera, RenderTexture> CameraTargetChanged;
        public event Action<LiveNativeReflectionCamera> CameraRendered;

        public LiveNativeReflectionSession(UnityEngine.Object owner, LiveNativeQualityContext quality,
            LiveNativeModelLayerMap layers, Func<Camera> mainCamera, Func<int, Camera> insetCamera,
            Func<Camera, float> fovFactor, Func<LiveNativeReflectionCamera, IDisposable> registerCamera)
        {
            Owner = owner != null ? owner : throw new ArgumentNullException(nameof(owner));
            Quality = quality ?? throw new ArgumentNullException(nameof(quality));
            Layers = layers ?? throw new ArgumentNullException(nameof(layers));
            this.mainCamera = mainCamera ?? throw new ArgumentNullException(nameof(mainCamera));
            this.insetCamera = insetCamera ?? throw new ArgumentNullException(nameof(insetCamera));
            this.fovFactor = fovFactor ?? throw new ArgumentNullException(nameof(fovFactor));
            registrar = registerCamera ?? throw new ArgumentNullException(nameof(registerCamera));
            Shaders = new LiveNativeReflectionShaderLibrary();
        }
        public void AddRoot(GameObject instance, LiveResourceLocation exactPrefabSource)
        {
            RequireAlive(); RequireIdle();
            if (instance == null || !instance.scene.IsValid()) throw new ArgumentException("Supply an instantiated scene-owned native root.", nameof(instance));
            if (exactPrefabSource == null || !exactPrefabSource.IsExact)
                throw new ArgumentException("Native root needs its exact container or serialized prefab identity.", nameof(exactPrefabSource));
            if (roots.TryGetValue(instance, out var prior))
            {
                if (!prior.Source.Equals(exactPrefabSource))
                    throw new InvalidOperationException("Native reflection root source changed without RemoveRoot.");
                return;
            }
            var work = new RootWork { Root = instance, Source = exactPrefabSource };
            roots.Add(instance, work); orderedRoots.Add(work);
            try
            {
                foreach (var component in instance.GetComponentsInChildren<MirrorReflection>(true))
                {
                    if (AlreadyOwned(component.transform)) continue;
                    if (!Quality.LiveFlags.IsReflection)
                    {
                        // Stage0x4DB2C9B..0x4DB2D03: disable, but do NOT Initialize,
                        // inspect materials, allocate texture/camera or register render scopes.
                        work.QualityDisabled.Add(component, component.gameObject.activeSelf);
                        component.gameObject.SetActive(false); continue;
                    }
                    var mirror = new LiveNativeReflectionCamera(this, instance, exactPrefabSource, component, nextIndex++);
                    work.Mirrors.Add(mirror); cameras.Add(mirror); byCamera.Add(mirror.Camera, mirror);
                    if (!byName.ContainsKey(mirror.TimelineNameHash)) byName.Add(mirror.TimelineNameHash, mirror);
                    if (hasMirror && Quality.LiveFlags.IsReflection) mirror.ApplyEnvironment(environmentMirror, ChangeCharacterLayersOnlyDuringMirrorRendering);
                    mirror.Register();
                }
                // Stage.StartStageObject0x4DB2D34 captures water independently of the
                // IsReflection mirror quality gate. Valid isValidWater keys remain independent.
                foreach (var component in instance.GetComponentsInChildren<WaterReflection>(true))
                {
                    if (component.Runtime != null)
                    {
                        if (component.Runtime.Session != this) throw new InvalidOperationException("Water already belongs to another live.");
                        continue;
                    }
                    var water = new LiveNativeReflectionWater(this, instance, exactPrefabSource, component, nextIndex++);
                    work.Waters.Add(water); cameras.Add(water.Camera); byCamera.Add(water.Camera.Camera, water.Camera);
                    if (hasWater) component.SetParameter(ref environmentWater);
                    water.Camera.Register();
                }
                foreach (var shift in instance.GetComponentsInChildren<StageFovShift>(true))
                {
                    if (ShiftOwned(shift)) continue;
                    var shiftWork = new ShiftWork(shift); work.Shifts.Add(shiftWork);
                    if (hasFov) shiftWork.Apply(environmentFov);
                }
            }
            catch { RemoveRoot(instance); throw; }
        }
        bool AlreadyOwned(Transform plane)
        {
            foreach (var camera in cameras) if (camera.Plane == plane && !camera.IsWater) return true;
            foreach (var root in orderedRoots) foreach (var component in root.QualityDisabled.Keys)
                if (component != null && component.transform == plane) return true;
            return false;
        }
        bool ShiftOwned(StageFovShift shift)
        { foreach (var root in orderedRoots) foreach (var item in root.Shifts) if (item.Component == shift) return true; return false; }
        public void RemoveRoot(GameObject instance)
        {
            RequireIdle();
            if (ReferenceEquals(instance, null) || !roots.TryGetValue(instance, out var work)) return;
            roots.Remove(instance); orderedRoots.Remove(work);
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception e) { errors.Add(e); } }
            foreach (var water in work.Waters)
            { Forget(water.Camera); Release(water.Dispose); }
            foreach (var mirror in work.Mirrors)
            { Forget(mirror); Release(mirror.Dispose); }
            foreach (var item in work.Shifts) Release(item.Restore);
            foreach (var disabled in work.QualityDisabled)
                if (disabled.Key != null && !disabled.Key.gameObject.activeSelf) disabled.Key.gameObject.SetActive(disabled.Value);
            work.QualityDisabled.Clear();
            ReindexNames();
            if (errors.Count != 0) throw new AggregateException("Native reflection root cleanup failed.", errors);
        }
        void Forget(LiveNativeReflectionCamera value)
        {
            if (value == null) return;
            cameras.Remove(value);
            var remove = new List<Camera>();
            foreach (var pair in byCamera) if (ReferenceEquals(pair.Value, value)) remove.Add(pair.Key);
            foreach (var key in remove) byCamera.Remove(key);
        }
        void ReindexNames()
        {
            byName.Clear();
            foreach (var root in orderedRoots) foreach (var mirror in root.Mirrors)
                if (!mirror.IsDisposed && !byName.ContainsKey(mirror.TimelineNameHash)) byName.Add(mirror.TimelineNameHash, mirror);
        }
        public void ApplyEnvironmentMirror(ref EnvironmentMirrorUpdateInfo info)
        {
            RequireAlive();
            // Native0x4DB57F8 checks settled-live IsReflection THEN updateInfo.isValid.
            if (!Quality.LiveFlags.IsReflection || !info.isValid) return;
            environmentMirror = info; hasMirror = true;
            var actors = RequireActors();
            var heads = info.IsEnabledCharacterMirrorHead ? info.VisibleHeadFlag : info.charaPositionFlag;
            for (int i = 0; i < actors.Count; i++)
            {
                var actor = actors[i]; if (actor == null) continue;
                if (info.mirror) SetActorPolicy(actor, Has(info.charaPositionFlag, i), Has(heads, i), ChangeCharacterLayersOnlyDuringMirrorRendering);
                else if (!ChangeCharacterLayersOnlyDuringMirrorRendering) SetActorPolicy(actor, true, true, false);
                bool expand = info.EnableCharacterMirrorExpandFaceBounds && Has(info.CharacterMirrorExpandFaceBounds, i);
                foreach (var model in actor.Models)
                {
                    if (model.IsDisposed) continue;
                    if (!headBounds.TryGetValue(model, out var bounds))
                    { bounds = new LiveNativeReflectionHeadBounds(model); headBounds.Add(model, bounds); }
                    bounds.Apply(expand);
                }
                ExpandHeadBounds?.Invoke(i, expand);
            }
            foreach (var root in orderedRoots) foreach (var mirror in root.Mirrors)
                mirror.ApplyEnvironment(info, ChangeCharacterLayersOnlyDuringMirrorRendering);
        }
        public void ApplyMirror(in LiveTimelineControl.MirrorReflectionUpdateInfo info)
        {
            RequireAlive();
            if (!Quality.LiveFlags.IsReflection || !byName.TryGetValue(info.TimelineNameHash, out var mirror)) return;
            mirror.Apply(info, ChangeCharacterLayersOnlyDuringMirrorRendering);
            if (ChangeCharacterLayersOnlyDuringMirrorRendering && info.EnableMirror)
            {
                var actors = RequireActors(); var heads = info.EnableCharaHead ? info.TargetCharaHead : info.TargetChara;
                for (int i = 0; i < actors.Count; i++)
                    if (actors[i] != null) SetActorPolicy(actors[i], Has(info.TargetChara, i), Has(heads, i), true);
            }
        }
        void SetActorPolicy(LiveActiveOutfitOwner actor, bool body, bool head, bool temporary)
        {
            foreach (var model in actor.Models)
            {
                if (model.IsDisposed) continue;
                if (model.RenderState == null) throw new InvalidOperationException("Native actor layer owner is unavailable.");
                var owner = model.RenderState; var previous = owner.CaptureMirrorPolicy();
                if (!appliedVisibility.TryGetValue(model, out var work) || !ReferenceEquals(work.Owner, owner))
                {
                    if (work != null) work.Owner.TryRestoreMirrorPolicy(work.Applied, work.Previous);
                    work = new ModelPolicyWork { Owner = owner, Previous = previous };
                    appliedVisibility[model] = work;
                }
                else if (!previous.Equals(work.Applied)) work.Previous = previous;
                owner.SetMirrorVisibility(body, head, temporary);
                work.Applied = owner.CaptureMirrorPolicy();
            }
        }
        public void ApplyEnvironmentWater(ref EnvironmentWaterReflectionUpdateInfo info)
        {
            RequireAlive(); if (!info.isValid) return;
            environmentWater = info; hasWater = true;
            foreach (var root in orderedRoots) foreach (var water in root.Waters) water.Component.SetParameter(ref info);
        }
        public void ApplyEnvironmentFovShift(ref EnvironmentStageFovShiftUpdateInfo info)
        {
            RequireAlive(); if (!info.IsValid) return;
            environmentFov = info; hasFov = true;
            foreach (var root in orderedRoots) foreach (var item in root.Shifts) item.Apply(info);
        }
        public void SetQuality(LiveNativeQualityContext quality)
        {
            RequireAlive(); RequireIdle(); Quality = quality ?? throw new ArgumentNullException(nameof(quality)); preparedFrame = long.MinValue;
            if (!quality.LiveFlags.IsReflection) foreach (var root in orderedRoots) foreach (var mirror in root.Mirrors) mirror.SetActive(false);
            else foreach (var root in orderedRoots)
            {
                foreach (var pair in new List<KeyValuePair<MirrorReflection, bool>>(root.QualityDisabled))
                {
                    if (pair.Key == null) { root.QualityDisabled.Remove(pair.Key); continue; }
                    if (!pair.Key.gameObject.activeSelf) pair.Key.gameObject.SetActive(pair.Value);
                    var mirror = new LiveNativeReflectionCamera(this, root.Root, root.Source, pair.Key, nextIndex++);
                    root.Mirrors.Add(mirror); cameras.Add(mirror); byCamera.Add(mirror.Camera, mirror);
                    root.QualityDisabled.Remove(pair.Key);
                    if (hasMirror) mirror.ApplyEnvironment(environmentMirror, ChangeCharacterLayersOnlyDuringMirrorRendering);
                    mirror.Register();
                }
            }
            ReindexNames();
        }
        /// <summary>Call after timeline/model updates and BEFORE camera-list collection/culling.</summary>
        public void BeforeFrame(long frameId)
        {
            RequireAlive(); RequireIdle();
            if (preparedFrame == frameId) return;
            var source = ResolveMain();
            foreach (var root in orderedRoots)
            {
                foreach (var item in root.Shifts) item.Update(source);
                foreach (var water in root.Waters) water.BeforeFrame(frameId);
                foreach (var mirror in root.Mirrors)
                    if (!mirror.IsDisposed) mirror.Prepare();
            }
            preparedFrame = frameId;
        }
        public void BeforeFrame() => BeforeFrame(Time.frameCount);
        /// <summary>Host beginCameraRendering hook, before culling. Unrelated cameras get no resources.</summary>
        public void BeforeCamera(Camera camera)
        {
            RequireAlive();
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (drawing != null) throw new InvalidOperationException("Unbalanced native reflection camera lifecycle; finish the previous camera first.");
            drawing = camera;
            cameraLayers = new LiveNativeReflectionLayerScope();
            try
            {
                bool reflectedCamera = TryGetCamera(camera, out var reflected);
                if (reflectedCamera) reflected.Prepare();
                foreach (var root in orderedRoots)
                {
                    foreach (var mirror in root.Mirrors)
                    {
                        mirror.BeginReceiverCamera(camera, RenderMirrorObjectOnlyOnBaseCamera);
                        // Stage0x4DAC541: C5 is a recursive receiver LAYER scope, not a
                        // source camera test or a quality shortcut. Water is not in this array.
                        if (RenderMirrorObjectOnlyOnBaseCamera && mirror.SourceCamera != camera)
                            cameraLayers.SetHierarchy(mirror.Plane, Layers.ResolveGraphicLayer(10));
                    }
                    foreach (var water in root.Waters) water.BeginReceiverCamera(camera);
                }
                if (reflectedCamera && ChangeCharacterLayersOnlyDuringMirrorRendering && !reflected.IsWater)
                    EnterActorLayers(reflected);
            }
            catch (Exception error)
            {
                try { AfterCamera(camera); }
                catch (Exception cleanup) { throw new AggregateException("Native reflection begin and rollback failed.", error, cleanup); }
                throw;
            }
        }
        public void BeforeCamera(ScriptableRenderContext context, Camera camera) => BeforeCamera(camera);
        public void AfterCamera(Camera camera)
        {
            if (drawing == null) return;
            if (drawing != camera) throw new InvalidOperationException("Native reflection end-camera identity mismatch.");
            var errors = new List<Exception>();
            void Restore(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            try
            {
                Restore(() => cameraLayers?.Dispose());
                foreach (var root in orderedRoots)
                {
                    foreach (var mirror in root.Mirrors) Restore(mirror.EndReceiverCamera);
                    foreach (var water in root.Waters) Restore(water.EndReceiverCamera);
                }
            }
            finally { cameraLayers = null; drawing = null; }
            // GL/shader culling inversion belongs to the feature's explicit render scope,
            // not to arbitrary host camera callbacks. Never clear a foreign GL state here.
            if (errors.Count != 0) throw new AggregateException("Native reflection camera cleanup failed.", errors);
        }
        public void AfterCamera(ScriptableRenderContext context, Camera camera) => AfterCamera(camera);
        void EnterActorLayers(LiveNativeReflectionCamera reflected)
        {
            var actors = RequireActors(); int layer = Layers.ResolveGraphicLayer(14);
            for (int i = 0; i < actors.Count; i++)
            {
                var actor = actors[i]; if (actor == null || !Has(reflected.TargetChara, i)) continue;
                bool head = Has(reflected.TargetCharaHead, i);
                // The offline copy is outside the native model inventory. Give it the same
                // per-camera layer lifetime and part selection as the original performer.
                if (actor.TryGetComponent<OfflineLiveVisual>(out var visual))
                    visual.ApplyMirrorLayer(cameraLayers, layer, head);
                foreach (var model in actor.Models)
                {
                    model.RefreshRenderers();
                    foreach (var renderer in model.AllRenderers)
                    {
                        if (renderer == null || LiveLoadedModelParts.IsExternallyOwned(renderer)) continue;
                        var part = model.RendererPart(renderer);
                        if (!head && (part == LiveModelResourceRole.Head || part == LiveModelResourceRole.Hair)) continue;
                        cameraLayers.Set(renderer.gameObject, layer);
                    }
                }
            }
            var props = Props?.Invoke();
            if (props == null) return;
            foreach (var prop in props)
            {
                if (prop == null || !Has(reflected.TargetChara, prop.ActorIndex)) continue;
                cameraLayers.CaptureChange(prop.Renderers, () => prop.SetLayerForMirrorCameraRendering(layer, Has(reflected.TargetCharaHead, prop.ActorIndex)));
            }
        }
        internal bool IsLivePaused => IsPaused != null ? IsPaused() : throw new InvalidOperationException("Native water pause state was not supplied.");
        internal float NativeDeltaTime
        {
            get
            {
                float value = DeltaTime != null ? DeltaTime() : throw new InvalidOperationException("Native water delta-time clock was not supplied.");
                if (float.IsNaN(value) || float.IsInfinity(value) || value < 0) throw new InvalidOperationException("Invalid native water delta time.");
                return value;
            }
        }
        internal IReadOnlyList<LiveActiveOutfitOwner> RequireActors()
            => Actors?.Invoke() ?? throw new InvalidOperationException("Native reflection requires the complete explicit actor list (empty is valid).");
        internal Camera ResolveMain() => mainCamera() ?? throw new InvalidOperationException("The explicit live main camera is missing.");
        internal Camera ResolveInset(int index) => insetCamera(index);
        internal float GetFovFactor(Camera camera) => fovFactor(camera);
        internal IDisposable RegisterCamera(LiveNativeReflectionCamera value) => registrar(value);
        internal void TargetChanged(LiveNativeReflectionCamera value, RenderTexture old) => CameraTargetChanged?.Invoke(value, old);
        internal void Rendered(LiveNativeReflectionCamera value)
        { value.CompleteRender(); CameraRendered?.Invoke(value); }
        internal void RecordWaterWaves(Camera camera, CommandBuffer command, Matrix4x4 view, Matrix4x4 projection)
        {
            if (disposed) return;
            foreach (var root in orderedRoots) foreach (var water in root.Waters)
                if (water.Camera.SourceCamera == camera) water.RecordWaves(command, preparedFrame, view, projection);
        }
        public bool HasWaterSource(Camera camera)
        {
            foreach (var root in orderedRoots) foreach (var water in root.Waters)
                if (!water.IsDisposed && water.Camera.SourceCamera == camera) return true;
            return false;
        }
        public bool TryGetCamera(Camera camera, out LiveNativeReflectionCamera value)
        {
            value = null;
            return camera != null && byCamera.TryGetValue(camera, out value) && !value.IsDisposed;
        }
        public bool IsReflectionCamera(Camera camera) => TryGetCamera(camera, out _);
        public LiveNativeCharacterRenderFeature.CameraContext CharacterContext(Camera camera)
            => TryGetCamera(camera, out var value) ? new LiveNativeCharacterRenderFeature.CameraContext(value.RenderingLayerMask,
                value.SkipDrawObjects, false, value.IsSimpleMirror) : null;
        public bool TryGetMirror(int nameHash, out LiveNativeReflectionCamera value) => byName.TryGetValue(nameHash, out value);
        static bool Has(LiveCharaPositionFlag flag, int index) => index >= 0 && index < 32 && (((uint)flag >> index) & 1u) != 0;
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionSession)); }
        void RequireIdle() { if (drawing != null) throw new InvalidOperationException("Do not mutate reflection roots while a camera owns its layer/material scope."); }
        public void Dispose()
        {
            if (disposed) return;
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            if (drawing != null) Release(() => AfterCamera(drawing));
            disposed = true;
            var release = orderedRoots.ToArray();
            for (int i = release.Length - 1; i >= 0; i--) Release(() => RemoveRoot(release[i].Root));
            foreach (var pair in appliedVisibility)
                if (!pair.Key.IsDisposed) Release(() => pair.Value.Owner.TryRestoreMirrorPolicy(pair.Value.Applied, pair.Value.Previous));
            appliedVisibility.Clear();
            foreach (var bounds in headBounds.Values) Release(bounds.Dispose);
            headBounds.Clear();
            Release(Shaders.Dispose); CameraRendered = null; CameraTargetChanged = null;
            if (errors.Count != 0) throw new AggregateException("Native reflection teardown failed.", errors);
        }
    }
}
