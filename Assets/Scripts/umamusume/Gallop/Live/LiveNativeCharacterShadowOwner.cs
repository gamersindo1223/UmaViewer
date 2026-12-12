using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    /// <summary>CharacterObject's actor-owned, EFFECT-indexed left/right planar shadows.
    /// Both outfit contexts survive; switches rebind the same shadows to the active ankles.
    /// This is separate from prop shadows, realtime/soft shadows and crowd shadows.</summary>
    public sealed class LiveNativeCharacterShadowOwner : IDisposable
    {
        public enum Side { Left, Right }
        // CharacterObject.RealtimeShadowType, October TDI28125. These are NOT
        // FakeShadowController.Type (Normal/Projection), which BgColor owns.
        public enum RealtimeShadowKind { HardShadow = 0, SoftShadow = 1 }
        public sealed class Shadow
        {
            public int EffectIndex { get; }
            public Side Foot { get; }
            public LiveNativeCharacterShadowPlan.Entry Source { get; }
            public GameObject Root { get; }
            public FakeShadowController Controller { get; }
            public Transform ControllerRoot => Controller != null ? Controller.transform : null;
            public Renderer Renderer => Controller != null ? Controller.Renderer : null;
            public LightProjection Projection => Controller != null ? Controller.LightProjection : null;
            public int BoundDressIndex { get; internal set; } = -1;
            readonly List<RendererMaterialLease> materialLeases = new List<RendererMaterialLease>();
            IReadOnlyList<Transform> cachedLayerTargets;
            IReadOnlyList<Renderer> cachedRenderers;
            internal bool Registered;
            internal Shadow(int index, Side side, LiveNativeCharacterShadowPlan.Entry source, GameObject root, FakeShadowController controller)
            { EffectIndex = index; Foot = side; Source = source; Root = root; Controller = controller; }
            public IReadOnlyList<Transform> RendererLayerTargets
            {
                get
                {
                    if (Renderer == null) throw new InvalidOperationException("A native character shadow lost its designated renderer.");
                    if (cachedLayerTargets == null)
                        cachedLayerTargets = Array.AsReadOnly(Renderer.transform.GetComponentsInChildren<Transform>(true));
                    return cachedLayerTargets;
                }
            }
            public IReadOnlyList<Renderer> Renderers
            {
                get
                {
                    if (Renderer == null) throw new InvalidOperationException("A native character shadow lost its designated renderer.");
                    if (cachedRenderers == null)
                        cachedRenderers = Array.AsReadOnly(Renderer.GetComponentsInChildren<Renderer>(true));
                    return cachedRenderers;
                }
            }
            internal void AddLease(RendererMaterialLease lease) => materialLeases.Add(lease);
            internal void ReleaseMaterials()
            { for (int i = materialLeases.Count - 1; i >= 0; i--) materialLeases[i].Dispose(); materialLeases.Clear(); }
        }
        sealed class ModelPose
        {
            public LiveLoadedModelParts Model;
            public Transform Position, LeftAnkle, RightAnkle;
            public Transform ActualLeftAnkle, ActualRightAnkle;
        }
        readonly LiveActiveOutfitOwner actor;
        readonly LiveNativeCharacterShadowResources resources;
        readonly LiveNativeModelLayerMap layers;
        readonly Func<LiveLoadedModelParts, int> bindLayer;
        readonly Action<GameObject> registerProjectionRoot, unregisterProjectionRoot;
        readonly List<Shadow> left = new List<Shadow>(), right = new List<Shadow>();
        readonly List<ModelPose> models = new List<ModelPose>();
        readonly List<Renderer> renderers = new List<Renderer>();
        readonly HashSet<Renderer> rendererSet = new HashSet<Renderer>();
        IReadOnlyList<Renderer> renderersReadOnly;
        bool renderersCached;
        bool disposed;
        int boundModelIndex = -1;
        bool? lastVisibility;
        long poseSequence = -1;
        public int ActorSlot { get; }
        public int BoundDressIndex => boundModelIndex;
        // Native zero-initialized CharacterObject+0x100/+0x104. Keep the held event
        // state even for valid-zero planar arrays or absent actor soft-camera objects.
        public RealtimeShadowKind RealtimeShadowType { get; private set; }
        public bool EnableRealtimeShadow { get; private set; }
        public bool HasEnvironmentState { get; private set; }
        public LiveNativeCharacterShadowPlan Plan => resources.Plan;
        public IReadOnlyList<Shadow> Left { get; }
        public IReadOnlyList<Shadow> Right { get; }
        public bool IsAlive => !disposed && actor != null && actor.CurrentModel != null && resources.IsAlive;
        public bool HasShadows => left.Count != 0 || right.Count != 0;
        // Native preCC traverses ALL right entries, then ALL left entries, not an active
        // dress index. Descendant renderers are included; nonrenderer descendants are in
        // Shadow.RendererLayerTargets for the richer post-exclusion layer lease.
        public IReadOnlyList<Renderer> AllRenderers
        {
            get
            {
                RequireAlive();
                if (!renderersCached)
                {
                    renderers.Clear(); rendererSet.Clear();
                    for (int i = 0; i < right.Count; i++)
                    {
                        var list = right[i].Renderers;
                        for (int r = 0; r < list.Count; r++)
                            if (rendererSet.Add(list[r])) renderers.Add(list[r]);
                    }
                    for (int i = 0; i < left.Count; i++)
                    {
                        var list = left[i].Renderers;
                        for (int r = 0; r < list.Count; r++)
                            if (rendererSet.Add(list[r])) renderers.Add(list[r]);
                    }
                    if (renderersReadOnly == null) renderersReadOnly = renderers.AsReadOnly();
                    renderersCached = true;
                }
                else
                {
                    for (int i = 0; i < right.Count; i++) _ = right[i].Renderers;
                    for (int i = 0; i < left.Count; i++) _ = left[i].Renderers;
                }
                return renderersReadOnly;
            }
        }
        public IEnumerable<Shadow> InNativeLayerOrder()
        { foreach (var shadow in right) yield return shadow; foreach (var shadow in left) yield return shadow; }
        public IEnumerable<CustomProjector> Projectors
        {
            get
            {
                RequireAlive();
                foreach (var shadow in InNativeLayerOrder())
                    if (shadow.Projection != null) yield return shadow.Projection.Projector;
            }
        }

        public LiveNativeCharacterShadowOwner(int actorSlot, LiveActiveOutfitOwner actor,
            LiveNativeCharacterShadowResources resources, LiveNativeModelLayerMap layers,
            Func<LiveLoadedModelParts, int> cachedModelBindLayer,
            Action<GameObject> registerProjectionRoot = null, Action<GameObject> unregisterProjectionRoot = null)
        {
            if (actorSlot < 0 || actorSlot >= LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(actorSlot));
            this.actor = actor != null ? actor : throw new ArgumentNullException(nameof(actor));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.layers = layers ?? throw new ArgumentNullException(nameof(layers));
            bindLayer = cachedModelBindLayer ?? throw new ArgumentNullException(nameof(cachedModelBindLayer));
            if ((registerProjectionRoot == null) != (unregisterProjectionRoot == null))
                throw new ArgumentException("Shadow projector registration and removal callbacks must be paired.");
            this.registerProjectionRoot = registerProjectionRoot; this.unregisterProjectionRoot = unregisterProjectionRoot;
            ActorSlot = actorSlot; Left = left.AsReadOnly(); Right = right.AsReadOnly();
            if (actor.CurrentModel == null || !resources.IsAlive || actor.Models.Count == 0)
                throw new InvalidOperationException("Initialize the native actor and shadow resources before shadow creation.");
            foreach (var model in actor.Models)
            {
                Transform position = model.Container.Position;
                if (position == null) throw new InvalidOperationException("Native fake shadows require the surviving model Position node.");
                Transform actualLeft = FindAnkle(position, "Ankle_L"), actualRight = FindAnkle(position, "Ankle_R");
                models.Add(new ModelPose { Model = model, Position = position,
                    ActualLeftAnkle = actualLeft, ActualRightAnkle = actualRight,
                    LeftAnkle = actualLeft != null ? actualLeft : position,
                    RightAnkle = actualRight != null ? actualRight : position });
            }
            try
            {
                //0x4D745B0: one L then one R for EACH effect resource; count is not DRESS_COUNT.
                for (int i = 0; i < resources.Templates.Count; i++)
                {
                    left.Add(Create(i, Side.Left)); right.Add(Create(i, Side.Right));
                }
                RebindCurrentModel();
                actor.ActiveModelChanged += OnActiveModelChanged;
            }
            catch { Dispose(); throw; }
        }
        static Transform FindAnkle(Transform position, string name)
        {
            // Preserve the actual cached Left/RightAnkle0x6A8/6B0 separately. Only the
            //fake-shadow binding applies its native Position fallback; other consumers
            //(notably water reflection) must be able to distinguish an absent ankle.
            Transform found = null;
            foreach (var node in position.GetComponentsInChildren<Transform>(true))
                if (node.name == name)
                {
                    if (found != null) throw new InvalidOperationException("Ambiguous surviving native ankle: " + name);
                    found = node;
                }
            return found;
        }
        Shadow Create(int effectIndex, Side side)
        {
            var template = resources.Templates[effectIndex];
            var root = Object.Instantiate(template.Prefab, actor.transform, false); root.name = template.Prefab.name;
            Shadow shadow = null;
            try
            {
                var controller = root.GetComponent<FakeShadowController>(); template.VerifyController(controller);
                shadow = new Shadow(effectIndex, side, Plan.Entries[effectIndex], root, controller);
                foreach (var node in root.GetComponentsInChildren<Transform>(true)) node.gameObject.layer = layers.ResolveGraphicLayer(1);
                foreach (var source in template.Renderers)
                {
                    var renderer = source.Resolve(root);
                    if (renderer.sharedMaterials.Length != source.Materials.Count) throw new InvalidOperationException("Native shadow material slot count changed.");
                    for (int slot = 0; slot < source.Materials.Count; slot++)
                    {
                        var lease = RendererMaterialLease.Acquire(renderer, slot, source.Materials[slot]); shadow.AddLease(lease);
                        lease.Material.renderQueue = LiveNativeCharacterShadowPlan.NativeRenderQueue;
                    }
                }
                if (template.ProjectionNode != null)
                {
                    var projector = template.ProjectionNode.Resolve(root).GetComponent<CustomProjector>();
                    if (projector == null) throw new InvalidOperationException("Native shadow projector was lost during instantiation.");
                    projector.MaterialProperty = template.ProjectionMaterial;
                }
                controller.Initialize();
                if (controller.Renderer != template.Renderers[0].Resolve(root))
                    throw new InvalidOperationException("Native fake-shadow renderer occurrence differs from original traversal.");
                controller.IsVisible = actor.Visible;
                if (controller.LightProjection != null && registerProjectionRoot != null)
                {
                    shadow.Registered = true; registerProjectionRoot(root);
                }
                return shadow;
            }
            catch
            {
                if (shadow != null) Release(shadow); else Destroy(root);
                throw;
            }
        }
        // Uses the same cached native ankle/Position fallback as BindCharaEffect0x4D73850.
        // Foot consumers must not depend on whether any planar-shadow prefab was authored,
        // re-scan the skeleton, or rebind shadows (which would recapture their bind height).
        public Transform GetFootTransform(bool right)
        {
            RequireAlive();
            int index = actor.ActiveModelIndex;
            if (index < 0 || index >= models.Count || models[index].Model != actor.CurrentModel)
                throw new InvalidOperationException("Native actor replaced a model context without rebuilding shadow bindings.");
            var pose = models[index];
            var foot = right ? pose.RightAnkle : pose.LeftAnkle;
            if (pose.Model.IsDisposed || pose.Position == null || foot == null)
                throw new InvalidOperationException("Native shadow pose binding was destroyed.");
            return foot;
        }
        // Exposes actual LiveModelController.Left/RightAnkle0x6A8/6B0 provenance.
        // Unlike GetFootTransform, this never returns the fake-shadow Position fallback.
        public bool TryGetAnkleTransform(bool right, out Transform ankle)
        {
            ankle = null;
            RequireAlive();
            int index = actor.ActiveModelIndex;
            if (index < 0 || index >= models.Count || models[index].Model != actor.CurrentModel)
                throw new InvalidOperationException("Native actor replaced a model context without rebuilding shadow bindings.");
            var pose = models[index];
            if (pose.Model.IsDisposed || pose.Position == null)
                throw new InvalidOperationException("Native shadow pose binding was destroyed.");
            var actual = right ? pose.ActualRightAnkle : pose.ActualLeftAnkle;
            if (actual == null) return false;
            ankle = actual;
            return true;
        }
        void OnActiveModelChanged(LiveLoadedModelParts previous, LiveLoadedModelParts current)
        {
            RebindCurrentModel();
            // SetActiveModel0x4D75DA3 calls ApplyVisible even if actor visibility did
            // not change. This later write can replace an earlier environment gate.
            ApplyPlanarVisibility(actor.Visible);
            lastVisibility = actor.Visible;
        }
        public void RebindCurrentModel()
        {
            RequireAlive();
            int index = actor.ActiveModelIndex;
            if (index < 0 || index >= models.Count || models[index].Model != actor.CurrentModel)
                throw new InvalidOperationException("Native actor replaced a model context without rebuilding shadow bindings.");
            var pose = models[index];
            if (pose.Model.IsDisposed || pose.Position == null || pose.LeftAnkle == null || pose.RightAnkle == null)
                throw new InvalidOperationException("Native shadow pose binding was destroyed.");
            int layer = bindLayer(pose.Model); if (layer < 0 || layer > 31) throw new InvalidOperationException("Invalid cached native character layer.");
            foreach (var shadow in left) Bind(shadow, pose.LeftAnkle, pose.Position, index);
            foreach (var shadow in right) Bind(shadow, pose.RightAnkle, pose.Position, index);
            //0x4D73D20..D2D: binding applies cached model GetLayer to entire shadow roots.
            foreach (var shadow in left) shadow.Controller.SetLayer(layer);
            foreach (var shadow in right) shadow.Controller.SetLayer(layer);
            boundModelIndex = index; SynchronizeVisibility();
        }
        static void Bind(Shadow shadow, Transform ankle, Transform position, int index)
        {
            shadow.Controller.RootTransform = ankle; // captures native bind worldY once, never per-frame.
            shadow.Controller.LocationTransform = position; shadow.BoundDressIndex = index;
        }
        public void SynchronizeVisibility()
        {
            RequireAlive(); bool visible = actor.Visible;
            if (lastVisibility == visible) return;
            ApplyPlanarVisibility(visible);
            lastVisibility = visible;
        }
        void ApplyPlanarVisibility(bool visible)
        {
            // Both OnLiveCharaVisible0x4D755F0 and set_enableRealtimeShadow0x4D7AA40
            // visit ALL L then ALL R, independent of active dress and projection mode.
            foreach (var shadow in left) shadow.Controller.IsVisible = visible;
            foreach (var shadow in right) shadow.Controller.IsVisible = visible;
        }
        public bool ApplyEnvironment(EnvironmentCharacterShadowUpdateInfo info)
        {
            RequireAlive();
            if (!info.isValid) return false; // Director.OnEnvironemntCharacterShadow0x4D2A267.
            // Actor visibility is a different native setter, not an enduring AND mask.
            // Flush an earlier locator write before this later environment callback.
            SynchronizeVisibility();
            RealtimeShadowType = info.softShadow ? RealtimeShadowKind.SoftShadow : RealtimeShadowKind.HardShadow;
            HasEnvironmentState = true;
            bool enabled = LiveCharaSlots.Contains(info.positionFlag, ActorSlot);
            if (EnableRealtimeShadow == enabled) return true; // Native setter's transition gate.
            EnableRealtimeShadow = enabled;
            ApplyPlanarVisibility(!enabled);
            // No quality test occurs in0x4D2A250/0x4D7AA40. Native toggles actor
            // _softShadowCamera+0xD8 and _softShadowReceiver+0xF0 only when BOTH exist,
            // then updates these planar arrays even when they do not. This owner has
            // neither soft object; creating proxies or hiding that missing renderer is
            // not equivalent. The native CameraData+0x150 parameter's bool+0x24
            // consumption remains the separate actor soft-camera/receiver obligation.
            return true;
        }
        public void TickAfterPose(long sequence)
        {
            RequireAlive();
            if (sequence < 0 || sequence < poseSequence) throw new ArgumentOutOfRangeException(nameof(sequence));
            if (boundModelIndex != actor.ActiveModelIndex) RebindCurrentModel();
            SynchronizeVisibility();
            if (sequence == poseSequence) return;
            // Accepted final pose, not Time.deltaTime or camera count. Native actor late
            // samples L then R. Main schedules after its final animation/spring pose stage.
            foreach (var shadow in left) shadow.Controller.AlterLateUpdate();
            foreach (var shadow in right) shadow.Controller.AlterLateUpdate();
            poseSequence = sequence;
        }
        public void UpdateShadowFactor(float power, Color color, FakeShadowController.Type type)
        {
            RequireAlive();
            foreach (var shadow in left.Concat(right))
            {
                shadow.Controller.ShadowPower = power; shadow.Controller.MaxAlpha = color.a;
                shadow.Controller.Color = color; shadow.Controller.ShadowType = type;
            }
        }
        public bool ApplyColor(BgColor1UpdateInfo info)
        {
            if (!TrySelectFlags(info, out int flags)) return false;
            if (ActorSlot < 32 && (flags & (1 << ActorSlot)) != 0)
                UpdateShadowFactor(info.colorPower, info.color, info.IsProjector ? FakeShadowController.Type.Projection : FakeShadowController.Type.Normal);
            return true;
        }
        public static bool TrySelectFlags(BgColor1UpdateInfo info, out int flags)
        {
            // StageController.UpdateShadowColor1 0x4DBAEC0 and native literal labels18408..18416.
            // ShadowColor zero flags means all20; Shadow zero/nonpositive means no command.
            int hash = info.TimelineNameHash; flags = 0;
            if (hash == LiveBgColor2Evaluator.NameHash("ShadowCenter")) flags = 1;
            else if (hash == LiveBgColor2Evaluator.NameHash("ShadowLeft")) flags = 2;
            else if (hash == LiveBgColor2Evaluator.NameHash("ShadowRight")) flags = 4;
            else if (hash == LiveBgColor2Evaluator.NameHash("ShadowBack")) flags = 0xffff8;
            else if (hash == LiveBgColor2Evaluator.NameHash("ShadowOther")) flags = 0xffffe;
            else if (hash == LiveBgColor2Evaluator.NameHash("ShadowColor")) flags = info.flags == 0 ? 0xfffff : info.flags;
            else if (hash == LiveBgColor2Evaluator.NameHash("Shadow")) flags = info.flags;
            else return false;
            return flags > 0;
        }
        public int ActiveModelRootLayer
        {
            get { RequireAlive(); return actor.CurrentModel.Container.gameObject.layer; }
        }
        public void SetShadowRendererLayer(int nativeGraphicOrdinal) => SetShadowRendererUnityLayer(layers.ResolveGraphicLayer(nativeGraphicOrdinal));
        public void SetShadowRendererUnityLayer(int unityLayer)
        {
            RequireAlive(); if (unityLayer < 0 || unityLayer > 31) throw new ArgumentOutOfRangeException(nameof(unityLayer));
            for (int i = 0; i < right.Count; i++) right[i].Controller.SetRendererLayer(unityLayer);
            for (int i = 0; i < left.Count; i++) left[i].Controller.SetRendererLayer(unityLayer);
        }
        public bool TryGetShadowUnityLayer(out int unityLayer)
        {
            RequireAlive();
            var first = right.Count != 0 ? right[0] : left.Count != 0 ? left[0] : null;
            if (first == null) { unityLayer = 0; return false; }
            if (first.ControllerRoot == null) throw new InvalidOperationException("Native shadow controller root was destroyed.");
            unityLayer = first.ControllerRoot.gameObject.layer; return true;
        }
        public bool TryGetShadowLayer(out int nativeGraphicOrdinal)
        {
            if (!TryGetShadowUnityLayer(out int layer)) { nativeGraphicOrdinal = 0; return false; }
            for (int ordinal = 0; ordinal < 25; ordinal++)
                if (layers.ResolveGraphicLayer(ordinal) == layer) { nativeGraphicOrdinal = ordinal; return true; }
            // GraphicSettings.GetLayerIndex0x49ED5F4 returns LayerDefault0 when no
            //initialized role maps this Unity layer; presence of the first controller still
            //makes TryGetShadowLayer succeed (distinct from the valid-zero-array case).
            nativeGraphicOrdinal = 0; return true;
        }
        public void ResetShadowLayer() => SetShadowRendererUnityLayer(ActiveModelRootLayer);
        void RequireAlive()
        { if (!IsAlive) throw new InvalidOperationException("Native character fake-shadow owner/model/resources are not alive."); }
        void Release(Shadow shadow)
        {
            try { if (shadow.Registered && shadow.Root != null) unregisterProjectionRoot?.Invoke(shadow.Root); }
            finally
            {
                try { shadow.Controller?.Dispose(); }
                finally { shadow.ReleaseMaterials(); if (shadow.Root != null) { shadow.Root.SetActive(false); Destroy(shadow.Root); } }
            }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (actor != null) actor.ActiveModelChanged -= OnActiveModelChanged;
            List<Exception> errors = null;
            foreach (var shadow in right.Concat(left))
                try { Release(shadow); }
                catch (Exception error) { if (errors == null) errors = new List<Exception>(); errors.Add(error); }
            right.Clear(); left.Clear(); models.Clear(); renderers.Clear(); rendererSet.Clear();
            if (errors != null) throw new AggregateException("Native shadow teardown failed after releasing all owned roots.", errors);
        }
        static void Destroy(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }
}
