using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// A real native mirror camera, owned by one scene session and one receiver. The
    /// central registrar supplies its isolated renderer/light/shadow/framebuffer scopes.
    /// This object never discovers a camera, calls Camera.Render or clones a renderer.
    /// </summary>
    public sealed class LiveNativeReflectionCamera : IDisposable
    {
        readonly LiveNativeReflectionSession session;
        readonly List<RendererMaterialLease> leases = new List<RendererMaterialLease>();
        readonly MirrorReflection mirror;
        readonly WaterReflection water;
        readonly Behaviour carrier;
        readonly Renderer receiver;
        readonly int authoredMask;
        bool originalActive;
        readonly List<LiveNativeReflectionMaterialState> materialStates = new List<LiveNativeReflectionMaterialState>();
        readonly List<LiveNativeReflectionMaterialState> cameraMaterials = new List<LiveNativeReflectionMaterialState>();
        bool receiverScope;
        IDisposable registration;
        readonly List<RenderTexture> retainedRetiredTargets = new List<RenderTexture>();
        int allocatedTextureSize;
        bool appliedActive, sourceIsMain = true, hasExplicitSource, disposed;
        int sourceIndex;
        bool useBaseTarget;
        Vector4 distortionPower, distortionMap;
        static readonly int ReflectionTex = Shader.PropertyToID("_ReflectionTex");
        static readonly int ReflectionRate = Shader.PropertyToID("_ReflectionRate");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int DistMap = Shader.PropertyToID("_DistMap_ST");
        static readonly int DistPower = Shader.PropertyToID("_DistPower");

        public Camera Camera { get; private set; }
        public Camera SourceCamera { get; private set; }
        public Transform Plane => carrier != null ? carrier.transform : null;
        public GameObject Root { get; }
        public LiveResourceLocation PrefabSource { get; }
        public int MirrorIndex { get; }
        public int TimelineNameHash { get; }
        public bool IsWater => water != null;
        public bool IsSimpleMirror { get; private set; } = true;
        public bool EnableBlur { get; private set; } = true;
        public bool EnableMsaa { get; private set; }
        public int BlurDownSample { get; private set; }
        public float BlurSize { get; private set; } = 1f;
        public int BlurIterations { get; private set; } = 1;
        public bool BlurSgx { get; private set; }
        public int CullingMask { get; private set; }
        public float ReflectionAmount { get; private set; }
        public bool Active { get; private set; }
        public bool IsDisposed => disposed;
        public event Action<Camera> Releasing;
        public bool IsPrepared { get; private set; }
        public bool HasRendered { get; private set; }
        public int RenderCount { get; private set; }
        public RenderTexture TargetTexture { get; private set; }
        public LiveCharaPositionFlag TargetChara { get; internal set; }
        public LiveCharaPositionFlag TargetCharaHead { get; internal set; }
        // CameraData.ctor0x50C6850: actual native protocol values, not Unity layers.
        public uint RenderingLayerMask => 1u;
        public uint ShadowCasterRenderingLayerMask => uint.MaxValue;
        public bool IsMirrorRendering => true;
        public bool IsInvertCulling => true;
        public bool SkipDrawObjects => false;
        public bool UseCameraOpaqueTexture => false;
        public bool EnableRealShadow => session.Quality.LiveFlags.IsRealShadow;
        public bool DrawOrdinary => !IsSimpleMirror;
        public bool AdjustFieldOfView => false; // Reflection projection is already adjusted here.
        public Color ClearColor => mirror != null && Read<bool>(mirror, "_useBackgroundColor")
            ? Read<Color>(mirror, "_backgroundColor") : SourceCamera != null ? SourceCamera.backgroundColor : Color.clear;
        internal IReadOnlyList<RendererMaterialLease> Materials => leases;
        internal WaterReflection Water => water;
        internal Renderer Receiver => receiver;

        internal LiveNativeReflectionCamera(LiveNativeReflectionSession owner, GameObject root,
            LiveResourceLocation source, MirrorReflection value, int index)
        {
            session = owner; Root = root; PrefabSource = source; mirror = value; carrier = value;
            MirrorIndex = index; TimelineNameHash = LiveBgColor2Evaluator.NameHash(value.name);
            receiver = value.GetComponent<Renderer>() ?? throw new InvalidOperationException("Native mirror has no receiving Renderer on its GameObject.");
            if (value.IsInitialized) throw new InvalidOperationException("Legacy mirror initialization already owns this renderer; ordinary native session cannot adopt it.");
            authoredMask = Read<LayerMask>(value, "_renderLayers").value;
            CullingMask = authoredMask; ReflectionAmount = value.MirrorReflectionRate;
            originalActive = value.gameObject.activeSelf; appliedActive = originalActive;
            try
            {
                distortionPower = MirrorReflection.DEFAULT_DIST_POWER_VALUE;
                distortionMap = MirrorReflection.DEFAULT_DIST_MAP_TILE_OFFSET_VALUE;
                var materials = receiver.sharedMaterials;
                for (int slot = 0; slot < materials.Length; slot++)
                {
                    if (materials[slot] == null) continue;
                    var lease = RendererMaterialLease.Acquire(receiver, slot); leases.Add(lease);
                    var material = lease.Material;
                    materialStates.Add(new LiveNativeReflectionMaterialState(lease));
                    if (LiveNativeReflectionShaderLibrary.Owns(material.shader != null ? material.shader.name : null)) session.Shaders.Bind(lease);
                    // InitMaterials0x3DDF7E0: LAST matching material wins for each property separately.
                    if (material.HasProperty(DistPower)) distortionPower = material.GetVector(DistPower);
                    if (material.HasProperty(DistMap)) distortionMap = material.GetVector(DistMap);
                }
                if (leases.Count == 0) throw new InvalidOperationException("Native mirror has no authored materials.");
                CreateCamera();
                // Native Initialize0x3DDFAE0 starts inactive; environment/per-mirror tracks activate it.
                SetActive(false); Publish(false);
            }
            catch { Dispose(); throw; }
        }
        internal LiveNativeReflectionCamera(LiveNativeReflectionSession owner, GameObject root,
            LiveResourceLocation source, WaterReflection value, int index)
        {
            session = owner; Root = root; PrefabSource = source; water = value; carrier = value;
            MirrorIndex = index; TimelineNameHash = LiveBgColor2Evaluator.NameHash(value.name);
            // Water.Initialize0x49871A0 explicitly REPLACES its serialized layer mask with
            // LayerMasks={BG,CHAR}; slots resolved by GraphicSettings.InitializeLayerMask0x49EE460.
            authoredMask = owner.Layers.GraphicMask(2, 1); CullingMask = authoredMask;
            ReflectionAmount = value.MirrorReflectionRate; originalActive = value.gameObject.activeSelf;
            appliedActive = originalActive; Active = originalActive;
            try { CreateCamera(); } catch { Dispose(); throw; }
        }
        void CreateCamera()
        {
            var gameObject = new GameObject("Native mirror camera (" + carrier.name + ")") { hideFlags = HideFlags.HideAndDontSave };
            gameObject.transform.SetParent(carrier.transform, true);
            Camera = gameObject.AddComponent<Camera>();
            Camera.enabled = false;
            Camera.depth = -100f; // Mirror.Create0x3DDEF30 / Water.Create0x4986650 exact native scheduling.
            Camera.allowHDR = false; Camera.allowMSAA = false;
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.useOcclusionCulling = false; // ReflectCamera cull cannot borrow source occlusion history.
            SourceCamera = session.ResolveMain();
            // Registration happens after a real color target is available, so central
            // framebuffer ownership never receives a fake/null target on startup.
        }
        internal void Register()
        {
            if (registration != null) return;
            Prepare(true);
            registration = session.RegisterCamera(this) ?? throw new InvalidOperationException("Native mirror registrar did not return its ownership token.");
            Camera.enabled = false;
        }
        public void SetBaseCamera(LiveTimelineDefine.MirrorReflectionBaseCameraType kind, int index)
        {
            RequireAlive();
            bool main = kind != LiveTimelineDefine.MirrorReflectionBaseCameraType.MultiCamera;
            var source = main ? session.ResolveMain() : session.ResolveInset(index);
            // Native SetupBaseCamera0x3DE0D20 retains the old camera if null, but clears
            // the FOV callback. An unavailable inset does NOT choose a nearby/main camera.
            if (source == null) { hasExplicitSource = true; sourceIsMain = main; sourceIndex = index; return; }
            if (source == Camera || session.IsReflectionCamera(source)) throw new InvalidOperationException("A mirror cannot source another mirror.");
            hasExplicitSource = true; sourceIsMain = main; sourceIndex = index;
            if (SourceCamera != source) { SourceCamera = source; HasRendered = false; Publish(false); }
        }
        internal void ApplyEnvironment(in EnvironmentMirrorUpdateInfo info, bool temporaryCharacterLayers)
        {
            SetActive(info.mirror); CullingMask = authoredMask;
            if (!info.bgMirror) CullingMask &= ~session.Layers.GraphicMask(2);
            if (!info.IsMirrorBg3d) CullingMask &= ~session.Layers.GraphicMask(7);
            if (temporaryCharacterLayers)
            {
                CullingMask &= ~session.Layers.CharacterCullingMask;
                CullingMask |= session.Layers.GraphicMask(14);
            }
            IsSimpleMirror = !info.IsToonMirror; ReflectionAmount = info.mirrorReflectionRate;
            if (info.mirror)
            {
                TargetChara = info.charaPositionFlag;
                TargetCharaHead = info.IsEnabledCharacterMirrorHead ? info.VisibleHeadFlag : info.charaPositionFlag;
            }
        }
        internal void Apply(in LiveTimelineControl.MirrorReflectionUpdateInfo info, bool temporaryCharacterLayers)
        {
            SetBaseCamera(info.BaseCameraType, info.BaseCameraIndex);
            SetActive(info.EnableMirror); IsSimpleMirror = !info.IsToonMirror;
            CullingMask = info.EnableBgLayer ? CullingMask | session.Layers.GraphicMask(2) : CullingMask & ~session.Layers.GraphicMask(2);
            CullingMask = info.Enable3dLayer ? CullingMask | session.Layers.GraphicMask(7) : CullingMask & ~session.Layers.GraphicMask(7);
            ReflectionAmount = info.MirrorReflectionRate;
            if (temporaryCharacterLayers && info.EnableMirror)
            { TargetChara = info.TargetChara; TargetCharaHead = info.EnableCharaHead ? info.TargetCharaHead : info.TargetChara; }
        }
        public void SetActive(bool active)
        {
            RequireAlive(); Active = active;
            if (mirror != null)
            {
                if (mirror.gameObject.activeSelf != appliedActive) originalActive = mirror.gameObject.activeSelf;
                mirror.gameObject.SetActive(active);
                appliedActive = active;
            }
            if (!active) { IsPrepared = false; if (Camera != null) Camera.enabled = false; Publish(false); }
        }
        public void SetEnableBlur(bool enabled) { RequireAlive(); EnableBlur = enabled; }
        public void SetBlur(int downSample, float size, int iterations, bool sgx)
        {
            if (downSample < 0 || downSample > 30 || !Finite(size) || iterations < 0) throw new ArgumentOutOfRangeException(nameof(downSample));
            BlurDownSample = downSample; BlurSize = size; BlurIterations = iterations; BlurSgx = sgx;
        }
        public void SetEnableMsaa(bool enabled) { RequireAlive(); EnableMsaa = enabled; if (Camera != null) Camera.allowMSAA = enabled; }
        public void SetUseBaseCameraTextureSize(bool enabled) { RequireAlive(); useBaseTarget = enabled; }

        internal bool Prepare(bool allocateOnly = false)
        {
            RequireAlive();
            if (carrier == null || Plane == null || Camera == null) return false;
            var candidate = sourceIsMain ? session.ResolveMain() : session.ResolveInset(sourceIndex);
            if (candidate != null && candidate != SourceCamera) { SourceCamera = candidate; HasRendered = false; }
            if (SourceCamera == null) throw new InvalidOperationException("Native reflection source camera is unbound.");
            if (SourceCamera == Camera || session.IsReflectionCamera(SourceCamera)) throw new InvalidOperationException("Recursive native reflection source.");
            Vector2Int size;
            if (IsWater)
                size = WaterTextureSize(session.Quality.LogicalScreenSize, water.MirrorTextureSize);
            else
            {
                var target = SourceCamera.targetTexture;
                size = MirrorTextureSize(session.Quality.VirtualResolution3D, Read<int>(mirror, "_mirrorTextureSize"),
                    Read<bool>(mirror, "_useMirrorTextureScale"), useBaseTarget,
                    target != null ? new Vector2Int(target.width, target.height) : default,
                    Read<float>(mirror, "_mirrorTextureScaleForBaseCamera"), EnableMsaa);
            }
            EnsureTexture(size);
            float fov = SourceCamera.fieldOfView;
            if (!IsWater)
            {
                float factor = candidate != null || !hasExplicitSource ? session.GetFovFactor(SourceCamera) : 1f;
                if (!Finite(factor)) throw new InvalidOperationException("Native mirror FOV factor is not finite.");
                fov = Mathf.Clamp(fov * factor, 1f, 179f); //0x3DE0F49..0x3DE0F64.
            }
            Camera.clearFlags = CameraClearFlags.SolidColor; Camera.backgroundColor = ClearColor;
            Camera.nearClipPlane = SourceCamera.nearClipPlane; Camera.farClipPlane = SourceCamera.farClipPlane;
            Camera.orthographic = SourceCamera.orthographic; Camera.orthographicSize = SourceCamera.orthographicSize;
            Camera.fieldOfView = fov;
            // Mirror target aspect is automatic; water explicitly copies its base camera aspect0x498855A.
            Camera.aspect = IsWater ? SourceCamera.aspect : (float)size.x / size.y;
            Camera.rect = new Rect(0, 0, 1, 1); Camera.targetTexture = TargetTexture;
            Camera.cullingMask = CullingMask; Camera.allowHDR = false; Camera.allowMSAA = EnableMsaa;
            Camera.ResetProjectionMatrix();
            var normal = Normal;
            var reflection = MirrorReflection.CalculateReflectionMatrix(normal, Plane.position, ClipOffset);
            var view = SourceCamera.worldToCameraMatrix * reflection;
            var projection = Camera.projectionMatrix;
            var clip = MirrorReflection.CameraSpacePlane(view, Plane.position, normal, ClipOffset);
            projection = IsWater ? Camera.CalculateObliqueMatrix(clip) : MirrorReflection.CalculateObliqueMatrix(projection, clip);
            Camera.transform.position = reflection.MultiplyPoint(SourceCamera.transform.position);
            var angles = SourceCamera.transform.eulerAngles;
            Camera.transform.eulerAngles = new Vector3(0, angles.y, angles.z);
            Camera.worldToCameraMatrix = view; Camera.projectionMatrix = projection; Camera.cullingMatrix = projection * view;
            if (IsWater) { Active = carrier.gameObject.activeSelf; ReflectionAmount = water.MirrorReflectionRate; }
            bool visible = Active && carrier.isActiveAndEnabled && carrier.gameObject.activeInHierarchy;
            if (receiver != null) visible &= receiver.enabled && !receiver.forceRenderingOff;
            // Native mirror tests the BASE camera against the authored plane before culling;
            // Water.OnWillRenderObject does not apply that one-sided mirror test.
            if (!IsWater) visible &= MirrorReflection.IsPointAbovePlane(SourceCamera.transform.position, Plane.position, normal);
            IsPrepared = !allocateOnly && visible;
            Camera.enabled = IsPrepared;
            if (!visible && !IsWater) Publish(false);
            return IsPrepared;
        }
        Vector3 Normal => MirrorReflection.GetPlaneNormal(Plane, mirror != null ? mirror.Dir : (MirrorReflection.Direction)water.Dir);
        float ClipOffset => mirror != null ? mirror.MirrorClipPlaneOffset : water.MirrorClipPlaneOffset;
        void EnsureTexture(Vector2Int size)
        {
            if (size.x <= 0 || size.y <= 0 || size.x > SystemInfo.maxTextureSize || size.y > SystemInfo.maxTextureSize)
                throw new InvalidOperationException("Native reflection target dimensions are unavailable on this device.");
            if (Camera.targetTexture != TargetTexture)
                throw new InvalidOperationException("A foreign target replaced this native reflection camera; no replacement or retirement is permitted.");
            bool same = TargetTexture != null && TargetTexture.IsCreated() && TargetTexture.width == size.x && TargetTexture.height == size.y;
            if (IsWater) same = TargetTexture != null && TargetTexture.IsCreated() && allocatedTextureSize == water.MirrorTextureSize;
            if (same) return;
            using (var transaction = new TargetTransaction(this, size)) LiveRenderResizeTransaction.Apply(transaction);
        }

        // A participant in the existing shared resize coordinator, including the host's
        // FrameBuffer.StageLogicalTarget token. Neither side can Complete during callbacks.
        sealed class TargetTransaction : ILiveRenderResizeTransaction, ILiveRenderResizeTransactionGroup
        {
            readonly LiveNativeReflectionCamera owner;
            readonly RenderTexture old, next;
            readonly int oldSize, nextSize;
            readonly bool oldRendered;
            readonly ILiveRenderResizeTransaction host;
            readonly IReadOnlyList<ILiveRenderResizeTransaction> children;
            bool committed, completed, released;
            public bool HasChanges => true;
            public IReadOnlyList<ILiveRenderResizeTransaction> Children => children;
            internal TargetTransaction(LiveNativeReflectionCamera owner, Vector2Int size)
            {
                this.owner = owner; old = owner.TargetTexture; oldSize = owner.allocatedTextureSize; oldRendered = owner.HasRendered;
                nextSize = owner.IsWater ? owner.water.MirrorTextureSize : size.x;
                next = new RenderTexture(size.x, size.y, 0)
                { name = owner.IsWater ? "WaterReflection Texture" : "MirrorReflection Texture", hideFlags = HideFlags.HideAndDontSave };
                try
                {
                    if (!next.Create()) throw new InvalidOperationException("Native reflection color allocation failed.");
                    if (owner.registration != null)
                    {
                        var prepare = owner.session.PrepareTargetReplacement
                            ?? throw new InvalidOperationException("Registered reflection target replacement requires the host's resize transaction.");
                        host = prepare(owner, old, next) ?? throw new InvalidOperationException("Reflection host returned no target replacement transaction.");
                    }
                    children = host == null ? (IReadOnlyList<ILiveRenderResizeTransaction>)Array.Empty<ILiveRenderResizeTransaction>()
                        : Array.AsReadOnly(new[] { host });
                }
                catch { host?.Dispose(); next.Release(); CoreUtils.Destroy(next); throw; }
            }
            void ValidateCore()
            {
                if (owner.disposed || released || committed || completed || owner.Camera == null
                    || owner.TargetTexture != old || owner.Camera.targetTexture != old)
                    throw new InvalidOperationException("Native reflection target changed during resize preparation.");
            }
            public void Validate()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate);
                ValidateCore();
                if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Validate);
            }
            public void Commit()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit);
                ValidateCore();
                if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Validate);
                committed = true;
                owner.TargetTexture = next; owner.Camera.targetTexture = next;
                owner.allocatedTextureSize = nextSize; owner.HasRendered = false;
                owner.Publish(false);
                if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Commit);
            }
            public void Rollback()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback);
                if (completed || released) return;
                try { if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Rollback); }
                finally { RestoreOwner(); }
            }
            void RestoreOwner()
            {
                if (committed && !owner.disposed)
                {
                    if (owner.Camera != null && owner.Camera.targetTexture == next) owner.Camera.targetTexture = old;
                    if (owner.TargetTexture == next)
                    { owner.TargetTexture = old; owner.allocatedTextureSize = oldSize; owner.HasRendered = oldRendered; }
                }
                committed = false;
            }
            public void Complete()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete);
                if (!committed || released || completed) throw new InvalidOperationException("Reflection resize is not committed.");
                completed = true; // retirement begun: never roll back to an already retired host target.
                try
                {
                    if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Complete);
                }
                catch
                {
                    if (old != null) owner.retainedRetiredTargets.Add(old); // kept until camera registration is removed.
                    throw;
                }
                // Notification AFTER both target owners are committed. Old texture retirement
                // cannot precede FrameBuffer's validation/commit/complete.
                try { owner.session.TargetChanged(owner, old); }
                finally { if (old != null) { old.Release(); CoreUtils.Destroy(old); } }
            }
            public void Dispose()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose);
                if (released) return;
                var errors = new List<Exception>();
                try
                {
                    if (!completed && committed)
                    {
                        try { if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Rollback); }
                        catch (Exception error) { errors.Add(error); }
                        finally { RestoreOwner(); }
                    }
                    try { if (host != null) LiveRenderResizeTransaction.RunChild(this, host, LiveRenderResizeOperation.Dispose); }
                    catch (Exception error) { errors.Add(error); }
                }
                finally
                {
                    released = true;
                    // A foreign callback may still nominate this texture; never destroy the
                    // currently nominated camera target in a failed transaction's cleanup.
                    if (!completed && (owner.Camera == null || owner.Camera.targetTexture != next) && owner.TargetTexture != next)
                    { next.Release(); CoreUtils.Destroy(next); }
                }
                if (errors.Count != 0) throw new AggregateException("Reflection resize rollback/disposal failed.", errors);
            }
        }
        internal void CompleteRender()
        {
            if (disposed || !IsPrepared) return;
            HasRendered = true; RenderCount++;
        }
        internal void Publish(bool allow)
        {
            if (mirror == null || receiverScope) return;
            Upload(materialStates, allow);
        }
        void Upload(IReadOnlyList<LiveNativeReflectionMaterialState> states, bool allow)
        {
            bool valid = allow && Active && HasRendered && TargetTexture != null;
            foreach (var state in states)
            {
                var material = state.Material;
                if (material.HasProperty(ReflectionTex)) state.SetTexture(ReflectionTex, valid ? TargetTexture : null);
                if (material.HasProperty(ReflectionRate)) state.SetFloat(ReflectionRate, valid ? ReflectionAmount : 0f);
                if (material.HasProperty(ColorId)) state.SetColor(ColorId, mirror.MirrorReflectionColor);
                if (material.HasProperty(DistPower)) state.SetVector(DistPower, distortionPower);
                if (material.HasProperty(DistMap)) state.SetVector(DistMap, distortionMap);
            }
        }
        internal void BeginReceiverCamera(Camera camera, bool baseCameraOnly)
        {
            if (mirror == null || disposed) return;
            if (receiverScope) throw new InvalidOperationException("Mirror receiving-material scope is already active.");
            receiverScope = true;
            try
            {
                foreach (var lease in leases) cameraMaterials.Add(new LiveNativeReflectionMaterialState(lease));
                // C5=false permits other scene cameras to see THIS source's last image.
                // They never render/update it. C5=true is additionally enforced by layer10.
                Upload(cameraMaterials, (!baseCameraOnly || camera == SourceCamera) && camera != Camera);
            }
            catch { EndReceiverCamera(); throw; }
        }
        internal void EndReceiverCamera()
        {
            try { foreach (var state in cameraMaterials) state.Dispose(); }
            finally { cameraMaterials.Clear(); receiverScope = false; }
        }
        public static Vector2Int MirrorTextureSize(Vector2Int virtualSize, int size, bool useScale,
            bool useBase, Vector2Int baseSize, float baseScale, bool msaa)
        {
            if (virtualSize.x <= 0 || virtualSize.y <= 0) throw new ArgumentOutOfRangeException(nameof(virtualSize));
            if (msaa) { useScale = true; size = 1000; baseScale = 1f; }
            int width, height;
            if (useBase && baseSize.x > 0 && baseSize.y > 0)
            {
                float scale = baseScale < .01f ? 1f : baseScale;
                if (!Finite(scale)) throw new ArgumentOutOfRangeException(nameof(baseScale));
                width = Mathf.FloorToInt(baseSize.x * scale); height = Mathf.FloorToInt(baseSize.y * scale);
            }
            else if (useScale)
            {
                //0x3DDF704/0x3DDF762 multiply INTEGER values before conversion to float.
                width = Mathf.FloorToInt((float)checked(virtualSize.x * size) / 1000f);
                height = Mathf.FloorToInt((float)checked(virtualSize.y * size) / 1000f);
            }
            else
            {
                height = Mathf.FloorToInt((size * 720f) / 1280f);
                width = Mathf.FloorToInt((float)checked(height * virtualSize.x) / virtualSize.y);
            }
            if (width <= 0 || height < 0 || height == int.MaxValue) throw new InvalidOperationException("Invalid authored mirror resolution.");
            return new Vector2Int(width, height + 1); // ALL native mirror branches add one row.
        }
        public static Vector2Int WaterTextureSize(Vector2Int logicalScreen, int size)
        {
            if (logicalScreen.x <= 0 || logicalScreen.y <= 0 || size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            int height = checked(logicalScreen.y * size) / logicalScreen.x; //0x4989460 signed integer product/divide, no mirror +1.
            if (height <= 0) throw new InvalidOperationException("Invalid authored water reflection height.");
            return new Vector2Int(size, height);
        }
        internal static T Read<T>(MirrorReflection value, string name)
        {
            var field = typeof(MirrorReflection).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null || field.FieldType != typeof(T)) throw new InvalidOperationException("Native MirrorReflection serialized contract differs: " + name);
            return (T)field.GetValue(value);
        }
        static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionCamera)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            if (Camera != null) Camera.enabled = false;
            Release(EndReceiverCamera);
            if (Releasing != null)
                foreach (Action<Camera> subscriber in Releasing.GetInvocationList()) Release(() => subscriber(Camera));
            Releasing = null;
            Release(() => registration?.Dispose()); registration = null;
            for (int i = materialStates.Count - 1; i >= 0; i--) Release(materialStates[i].Dispose);
            materialStates.Clear();
            foreach (var lease in leases) Release(() => session.Shaders.ReleaseBinding(lease.Material));
            for (int i = leases.Count - 1; i >= 0; i--) Release(leases[i].Dispose);
            leases.Clear();
            if (mirror != null && mirror.gameObject.activeSelf == appliedActive) mirror.gameObject.SetActive(originalActive);
            if (Camera != null)
            {
                if (Camera.targetTexture == TargetTexture) Camera.targetTexture = null;
                CoreUtils.Destroy(Camera.gameObject); Camera = null;
            }
            if (TargetTexture != null) { TargetTexture.Release(); CoreUtils.Destroy(TargetTexture); TargetTexture = null; }
            foreach (var texture in retainedRetiredTargets) if (texture != null) { texture.Release(); CoreUtils.Destroy(texture); }
            retainedRetiredTargets.Clear();
            SourceCamera = null; HasRendered = IsPrepared = false;
            if (errors.Count != 0) throw new AggregateException("Native reflection camera cleanup failed.", errors);
        }
    }
}
