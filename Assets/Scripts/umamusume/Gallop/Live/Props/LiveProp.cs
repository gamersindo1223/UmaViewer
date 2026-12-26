using System;
using System.Collections.Generic;
using System.Globalization;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    // Runtime counterpart of the serialized Gallop.Live.Props carrier. October native
    // Initialize0x4DA00E0 / attach0x4DA15F0 / late0x4D9E1A0. No PlayerLoop callbacks:
    // PropsManager owns animation, hand links, springs and material clocks explicitly.
    [DisallowMultipleComponent]
    public class LiveProp : MonoBehaviour, IDisposable
    {
        sealed class Joint
        {
            public Transform Transform;
            public bool IsHead;
            public Joint(Transform node) { Transform = node; IsHead = node.name.Contains("Head_attach"); }
        }
        sealed class MaterialSlot
        {
            public RendererMaterialLease Lease;
            public Material Source;
        }
        sealed class EmissiveJob
        {
            public int[] Values;
            public AnimationCurve[] Curves;
            public Material[] Materials;
        }
        struct LocalPose
        {
            public Transform Node;
            public Vector3 Position, Scale;
            public Quaternion Rotation;
            public LocalPose(Transform node)
            { Node = node; Position = node.localPosition; Rotation = node.localRotation; Scale = node.localScale; }
            public void Restore()
            { if (Node != null) { Node.localPosition = Position; Node.localRotation = Rotation; Node.localScale = Scale; } }
        }
        readonly Dictionary<int, Transform> transforms = new Dictionary<int, Transform>();
        readonly Dictionary<string, Transform> nodes = new Dictionary<string, Transform>(StringComparer.Ordinal);
        readonly Dictionary<int, Joint> joints = new Dictionary<int, Joint>();
        readonly List<Transform> attachNodes = new List<Transform>();
        readonly List<MaterialSlot> materials = new List<MaterialSlot>();
        readonly List<EmissiveJob> emissiveJobs = new List<EmissiveJob>();
        readonly Dictionary<string, AnimationClip> addedClips = new Dictionary<string, AnimationClip>(StringComparer.Ordinal);
        readonly List<AnimationClip> ownedClips = new List<AnimationClip>();
        readonly List<GameObject> springObjects = new List<GameObject>();
        LocalPose[] initialPose = Array.Empty<LocalPose>();
        Renderer[] renderers = Array.Empty<Renderer>();
        bool[] originalEnabled, originalForceOff;
        ShadowCastingMode[] originalShadows;
        int[] originalLayers;
        int capturedRendererCount;
        Props authored;
        AssetHolder assetHolder;
        LiveTimelineCharaLocator actor;
        LiveCharaPoseBinding model;
        UmaContainerCharacter legacyChara;
        PropsManager manager;
        LivePropDescriptor descriptor;
        string[] attachJointNames = Array.Empty<string>();
        Transform attachmentRoot;
        Joint firstJoint;
        int firstJointHash, attachHash, copyHash, copyAttachHash;
        Transform copyNode;
        Vector3 cachedCopyPosition, offsetPosition, offsetScale = Vector3.one, localScale = Vector3.one;
        Quaternion offsetRotation = Quaternion.identity;
        bool updateCopyPosition, headAttached, linkHand, influenceOfHeight, autoMirror;
        bool initialized, disposed, visible, renderRequested, linkedVisible, outfitActive = true, hasRenderState;
        int currentLayer;
        LivePropHandBinding hand;
        LiveCharaPoseBinding handModel;
        bool handLeft;
        Animation animationComponent;
        AnimationState currentAnimation;
        string currentAnimationName;
        float currentAnimationTime = -1f;
        bool createdAnimation, originalAnimationEnabled, originalPlayAutomatically, animationSampleValid;
        int previousStopFrame = -1;
        NativeSpringRuntime spring;
        CySpringDataContainer cloth;
        bool springPaused, clockPaused, resetHistory, springPending;
        bool prepared, applied, postApplied;
        int tick = -1;
        float frameDelta, emissiveDelta, emissiveTime, emissiveSpeed = 1f, emissiveEnergy = 1f;
        bool materialUpdated;
        bool constraintEnabled, constraintScale, constraintApplied;
        float constraintWeight;
        LivePropConstraintSource[] constraintSources = Array.Empty<LivePropConstraintSource>();
        LocalPose beforeConstraint;
        LocalPose afterConstraint;
        PropGroup group;
        bool isToon;

        public PropGroup Group => group;
        public bool IsToonProp => isToon;
        public bool IsVisible => visible;
        public bool IsVisibleBackup { get; set; }
        public bool IsInitialized => initialized && !disposed;
        public int ActorIndex { get; private set; } = -1;
        public int DressIndex { get; private set; }
        public string NameSuffixToken { get; private set; } = string.Empty;
        public int CurrentLayer => currentLayer;
        public Transform CachedTransform => transform;
        public IReadOnlyList<Renderer> Renderers => renderers;
        public NativeSpringRuntime SpringRuntime => spring;
        public float EmissiveTime => emissiveTime;
        public bool WasMaterialUpdatedThisFrame => materialUpdated;
        public string CurrentAnimationName => currentAnimationName;
        public float CurrentAnimationTime => currentAnimationTime;
        public GameObject[] BlinkLightRootObjectArray => authored?.BlinkLightRootObjectArray ?? Array.Empty<GameObject>();
        public Transform[] StageObjectTransformArray => authored?.StageObjectTransformArray ?? Array.Empty<Transform>();
        public UnityLensFlareController[] LensFlareControllerArray { get; private set; } = Array.Empty<UnityLensFlareController>();
        public bool IsEnabledBlinkLightRootObjectArray => BlinkLightRootObjectArray.Length != 0;
        public bool IsEnabledStageObjectTransformArray => StageObjectTransformArray.Length != 0;
        public bool IsEnabledLensFlareControllerArray => LensFlareControllerArray.Length != 0;

        // Existing callers retain the original signature. No synthesized attachment or
        // hardcoded adjustment table is used even on this compatibility boundary.
        public bool Initialize(UmaContainerCharacter chara, PropGroup group, bool isToonProp, bool isCommonProp = false)
        {
            legacyChara = chara; actor = chara != null ? chara.LiveLocator : null;
            model = actor?.CurrentPose; this.group = group; isToon = isToonProp;
            attachmentRoot = model != null ? model.ModelRoot : chara != null ? chara.transform : null;
            return InitializeObjects(null);
        }

        public bool Initialize(int actorIndex, int dressIndex, LiveTimelineCharaLocator locator,
            LivePropDescriptor context, PropsManager owner, GameObject clothPrefab = null)
        {
            if (locator == null || context == null) throw new ArgumentNullException(locator == null ? nameof(locator) : nameof(context));
            if (dressIndex < 0 || dressIndex >= locator.ReservedModels.Count) throw new ArgumentOutOfRangeException(nameof(dressIndex));
            actor = locator; model = locator.ReservedModels[dressIndex]; manager = owner; descriptor = context;
            if (model == null || !model.IsAlive) throw new InvalidOperationException("The prop's reserved outfit pose is not live.");
            ActorIndex = actorIndex; DressIndex = dressIndex; legacyChara = model.Container;
            NameSuffixToken = "_" + actorIndex.ToString(CultureInfo.InvariantCulture); //0x4DA09A5, literal28119.
            group = context.Group; isToon = context.IsToonProp; attachmentRoot = model.ModelRoot;
            attachJointNames = (string[])context.AttachJointNames.Clone();
            // Native0x4DA0277 rejects an absent/empty attach array before creating any work.
            if (attachJointNames.Length == 0) return false;
            return InitializeObjects(clothPrefab);
        }

        bool InitializeObjects(GameObject clothPrefab)
        {
            if (initialized || disposed) throw new InvalidOperationException("Prop is already initialized/disposed.");
            try
            {
                authored = GetComponent<Props>();
                assetHolder = GetComponent<AssetHolder>();
                influenceOfHeight = descriptor != null ? descriptor.IsInfluenceOfCharaHeight : authored != null && authored.IsInfluenceOfCharaHeight;
                var all = GetComponentsInChildren<Transform>(true);
                bool multi = group == PropGroup.Chara && descriptor != null && descriptor.PropId >= 700000; // IsMultiPropId0x540F940.
                foreach (var node in all) if (!nodes.ContainsKey(node.name)) nodes.Add(node.name, node); // InitCacheTransform includes inactive, first-name precedence.
                foreach (var node in GetComponentsInChildren<Transform>())
                {
                    int hash = LiveBgColor2Evaluator.NameHash(node.name);
                    if (transforms.ContainsKey(hash))
                    {
                        if (!multi) throw new InvalidOperationException("Duplicate native prop transform hash: " + node.name);
                    }
                    else transforms.Add(hash, node);
                }
                renderers = GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) return false;
                currentLayer = gameObject.layer;
                originalEnabled = new bool[renderers.Length]; originalForceOff = new bool[renderers.Length];
                originalLayers = new int[renderers.Length]; originalShadows = new ShadowCastingMode[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    var renderer = renderers[i];
                    originalEnabled[i] = renderer.enabled; originalForceOff[i] = renderer.forceRenderingOff;
                    originalLayers[i] = renderer.gameObject.layer; originalShadows[i] = renderer.shadowCastingMode;
                    capturedRendererCount = i + 1;
                    var slots = renderer.sharedMaterials;
                    bool alpha = isToon && descriptor != null && descriptor.IsDepthWriteAlphaMesh && TryAlphaOffset(renderer.name, out _);
                    int queueOffset = 0; if (alpha) TryAlphaOffset(renderer.name, out queueOffset);
                    for (int s = 0; s < slots.Length; s++)
                    {
                        if (slots[s] == null) throw new InvalidOperationException("Native prop renderer contains an empty material slot: " + renderer.name);
                        var lease = RendererMaterialLease.Acquire(renderer, s);
                        materials.Add(new MaterialSlot { Source = slots[s], Lease = lease });
                        if (manager?.MaterialShaderResolver != null)
                        {
                            var shader = manager.MaterialShaderResolver(slots[s].shader);
                            if (shader == null) throw new InvalidOperationException("Native prop shader could not be resolved: " + slots[s].shader.name);
                            lease.Material.shader = shader;
                        }
                        if (alpha) lease.Material.renderQueue = 2000 + queueOffset; //0x4DA069A, not sortingOrder.
                    }
                }
                // Physics surfaces, prefab renderer topology and source materials are preserved.
                // A collider is authored data, not an unwanted Scene-view gizmo.
                LensFlareControllerArray = GetComponentsInChildren<UnityLensFlareController>(true);
                if (LiveCharaPoseBinding.TryAssetValue(assetHolder, "prop_attach_counts", out float countValue))
                {
                    ValidateFinite(countValue, nameof(countValue));
                    int count = checked((int)countValue); // native truncates, not Round.
                    for (int i = 0; i < count; i++)
                        attachNodes.Add(LiveCharaPoseBinding.AssetTransform(assetHolder, "prop_attach_" + i.ToString("D2", CultureInfo.InvariantCulture)));
                }
                InitializeSpring(clothPrefab);
                initialized = true;
                SetVisible(false);
                if (attachJointNames.Length != 0) StartAttach(attachmentRoot);
                InitializeEmissive();
                SetScale();
                initialPose = new LocalPose[all.Length];
                for (int i = 0; i < all.Length; i++) initialPose[i] = new LocalPose(all[i]);
                animationComponent = GetComponent<Animation>();
                if (animationComponent != null) TakeAnimationClock();
                RefreshOutfitVisibility();
                return true;
            }
            catch { Dispose(); throw; }
        }

        //0x54156E0/0x5417680 tests Contains, then Substring(PREFIX.Length), even if
        // the token is not at index0. Do not broaden this to arbitrary '*Alpha' names.
        public static bool TryAlphaOffset(string name, out int offset)
        {
            offset = 0;
            foreach (string prefix in new[] { "M_Prop_Alpha", "M_ToonProp_Alpha" })
                if (name != null && name.Contains(prefix))
                { int.TryParse(name.Substring(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out offset); return true; }
            return false;
        }

        public void SetVisible(bool value)
        {
            visible = value;
            foreach (var renderer in renderers) if (renderer != null) renderer.enabled = value;
            RefreshHandBinding();
        }
        public bool GetVisibleState(bool renderEnable, bool isVisibleAttachedCharaLinked)
            => isVisibleAttachedCharaLinked && actor != null ? actor.liveCharaVisible
                : isVisibleAttachedCharaLinked && legacyChara != null ? legacyChara.LiveVisible : renderEnable;
        public void RefreshOutfitVisibility()
        {
            if (!IsInitialized) return;
            outfitActive = actor?.ModelOwner == null || actor.ModelOwner.ActiveModelIndex == DressIndex;
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].forceRenderingOff = originalForceOff[i] || !outfitActive;
            bool wanted = hasRenderState ? GetVisibleState(renderRequested, linkedVisible) : visible;
            if (visible != wanted) SetVisible(wanted); else RefreshHandBinding();
        }
        public void SetLayer(int layer) => ApplyLayer(layer, true);
        void ApplyLayer(int layer, bool remember)
        {
            if (layer < 0 || layer > 31) throw new ArgumentOutOfRangeException(nameof(layer));
            if (remember) currentLayer = layer;
            foreach (var renderer in renderers) if (renderer != null) renderer.gameObject.layer = layer;
        }
        public void SetLayerForMirrorCameraRendering(int layer, bool visibleHead)
        {
            //0x4DA2130: hidden-head props remain on their normal layer; the mirror's
            // culling mask excludes that layer. Do not destroy persistent visibility.
            if (IsInitialized && autoMirror && (!headAttached || visibleHead)) ApplyLayer(layer, false);
        }
        public void RestoreLayerAfterMirrorRendering() { if (IsInitialized) ApplyLayer(currentLayer, false); }

        public void StartAttach(string[] attachJointNames)
        {
            if (!IsInitialized || attachJointNames == null) return;
            this.attachJointNames = (string[])attachJointNames.Clone(); StartAttach(attachmentRoot);
        }
        void StartAttach(Transform root)
        {
            if (!IsInitialized) return;
            attachmentRoot = root; joints.Clear(); firstJoint = null; firstJointHash = 0;
            foreach (string name in attachJointNames)
            {
                if (string.IsNullOrEmpty(name)) continue;
                Transform node = null;
                if (model != null) node = model.Find(name);
                else if (legacyChara != null) node = legacyChara.FindBoneByName(name);
                if (node == null || root == null || (node != root && !node.IsChildOf(root))) continue;
                int hash = LiveBgColor2Evaluator.NameHash(name);
                var joint = new Joint(node); joints.Add(hash, joint);
                if (firstJoint != null) continue;
                firstJoint = joint; firstJointHash = hash; SetAttachData(joint, hash);
            }
        }
        void SetAttachData(Joint joint, int hash)
        {
            if (joint?.Transform == null) return;
            if (joint.Transform == transform || joint.Transform.IsChildOf(transform))
                throw new InvalidOperationException("Native prop attachment would form a hierarchy cycle.");
            //0x4DA168B/16E3/170B: reset local scale BEFORE reparenting, then cache its
            // reciprocal once. Both offset position and offset scale use this base in late.
            transform.SetParent(null, false); transform.localScale = Vector3.one;
            transform.SetParent(joint.Transform, false);
            localScale = Vector3.one;
            if (!influenceOfHeight)
            {
                var scale = transform.lossyScale;
                if (scale.x == 0f || scale.y == 0f || scale.z == 0f) throw new InvalidOperationException("Prop attachment has zero scale.");
                localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
                transform.localScale = localScale;
            }
            attachHash = hash; headAttached = joint.IsHead;
        }
        public void ChangeAttach(string attachJointName, string copyPositionJointName, Vector3 offsetPosition,
            Quaternion offsetRotation, Vector3 offsetScale, bool isLinkAttachBone)
            => ChangeAttach_ToCharaBone(LiveBgColor2Evaluator.NameHash(attachJointName), LiveBgColor2Evaluator.NameHash(copyPositionJointName), offsetPosition, offsetRotation, offsetScale, isLinkAttachBone);
        public void ChangeAttach_ToCharaBone(int attachNameHash, int copyPositionNameHash, Vector3 position,
            Quaternion rotation, Vector3 scale, bool isLinkAttachHandBone)
        {
            if (!IsInitialized) return;
            if (attachNameHash != 0 && attachHash != attachNameHash && joints.TryGetValue(attachNameHash, out var joint)) SetAttachData(joint, attachNameHash);
            if (copyHash != copyPositionNameHash && copyPositionNameHash != 0 && joints.TryGetValue(copyPositionNameHash, out var copy))
            {
                copyNode = copy.Transform; copyHash = copyPositionNameHash;
                copyAttachHash = attachNameHash; updateCopyPosition = true;
            }
            // Empty hashes do NOT clear the native cached copy-position state0x4D9E760.
            ApplyAttachCommon(position, rotation, scale, isLinkAttachHandBone);
        }
        public void ChangeAttach_ToProp(int propIndex, string nodeName, Vector3 position,
            Quaternion rotation, Vector3 scale, bool isLinkAttachHandBone)
        {
            if (!IsInitialized || propIndex < 0 || string.IsNullOrWhiteSpace(nodeName)) return;
            //0x4D9E9E7 hashes the prop id plus node name, not the node alone.
            int hash = LiveBgColor2Evaluator.NameHash(propIndex.ToString(CultureInfo.InvariantCulture) + "_" + nodeName);
            if (hash != 0 && attachHash != hash)
            {
                if (!joints.TryGetValue(hash, out var joint) && manager != null && manager.TryGetProps(ActorIndex, DressIndex, propIndex, out var target)
                    && target.TryGetTransform(LiveBgColor2Evaluator.NameHash(nodeName), out var node))
                { joint = new Joint(node); joints.Add(hash, joint); }
                if (joint != null) SetAttachData(joint, hash);
            }
            ApplyAttachCommon(position, rotation, scale, isLinkAttachHandBone);
        }
        void ApplyAttachCommon(Vector3 position, Quaternion rotation, Vector3 scale, bool handLink)
        { offsetPosition = position; offsetRotation = rotation; offsetScale = scale; linkHand = handLink; RefreshHandBinding(); }
        public bool TryGetTransform(int nameHash, out Transform node)
        { node = null; return IsInitialized && transforms.TryGetValue(nameHash, out node) && node != null; }
        public bool TryGetAttachNodeTransform(int index, out Transform node)
        { node = IsInitialized && index >= 0 && index < attachNodes.Count ? attachNodes[index] : null; return node != null; }
        public bool TryGetRestPoseNode(Transform node, out ISpringRestPoseNode rest)
        { rest = null; return spring != null && spring.TryGetRestPoseNode(node, out rest); }

        void RefreshHandBinding()
        {
            if (!initialized || disposed) return;
            var pose = actor?.CurrentPose ?? model;
            // Props::.ctor0x4DA3BD9/3C04 bind Elbow_L/Elbow_R, not Hand_Attach.
            bool left = attachHash == LiveBgColor2Evaluator.NameHash("Elbow_L");
            bool right = attachHash == LiveBgColor2Evaluator.NameHash("Elbow_R");
            bool enabled = linkHand && visible && outfitActive && pose != null && (left || right);
            if (hand != null && (!enabled || handModel != pose || handLeft != left))
            { hand.Dispose(); hand = null; handModel = null; }
            if (enabled && hand == null)
            { hand = new LivePropHandBinding(pose, this, left); handModel = pose; handLeft = left; }
        }

        public void SetScale()
        {
            if (!IsInitialized || authored?.AdjustmentDataArray == null) return;
            var pose = actor?.CurrentPose ?? model;
            if (pose == null) return;
            //0x4DA286A..0x4DA2939: target=(0,head.worldY+2*hipOffset*bodyScale-
            // Position.worldY,0); ((target + TargetOffset) - OffsetRange)*TransformRate.
            // No target-node-name fallback, range addition or epsilon-clamped body height.
            float bodyScale = pose.BodyScale;
            if (influenceOfHeight && bodyScale == 0f) throw new InvalidOperationException("Prop adjustment body scale is zero.");
            float scaleFactor = actor?.ModelOwner != null ? actor.ModelOwner.ScaleFactor : 1f;
            var target = new Vector3(0, pose.InitialHeadHeightRelative * scaleFactor + 2f * pose.HipOffsetY * bodyScale, 0);
            if (influenceOfHeight) target /= bodyScale;
            foreach (var adjustment in authored.AdjustmentDataArray)
            {
                if (adjustment == null) throw new InvalidOperationException("Null native prop adjustment record.");
                if (adjustment.Transform == null) continue;
                adjustment.Transform.localPosition = Vector3.Scale(target + adjustment.TargetOffset - adjustment.OffsetRange, adjustment.TransformRate);
                for (int i = 0; i < initialPose.Length; i++)
                    if (initialPose[i].Node == adjustment.Transform) initialPose[i] = new LocalPose(adjustment.Transform);
            }
        }

        public void ChangeRenderState(bool renderEnable, bool isVisibleAttachedCharaLinked,
            bool autoSwitchLayerOnMirrorRendering, bool isCastShadow, in PropMaterialValueSet v, float deltaTime)
        {
            var values = v;
            if (!IsInitialized) return;
            ValidateFinite(deltaTime, nameof(deltaTime));
            renderRequested = renderEnable; linkedVisible = isVisibleAttachedCharaLinked; autoMirror = autoSwitchLayerOnMirrorRendering; hasRenderState = true;
            RefreshOutfitVisibility();
            foreach (var renderer in renderers) if (renderer != null) renderer.shadowCastingMode = isCastShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (!visible) return;
            var color = values.Color; var dark = values.ToonDarkColor; var bright = values.ToonBrightColor;
            if (values.LinkColorAttachedCharacter)
            {
                var linked = manager?.GetCharacterMaterialState(ActorIndex);
                if (!linked.HasValue) throw new InvalidOperationException("Linked native prop color has no actor material-state provider.");
                color = linked.Value.Color; dark = linked.Value.ToonDarkColor; bright = linked.Value.ToonBrightColor;
            }
            SetMaterialColor(group == PropGroup.Live ? PropShaderProps.AmbientColor : PropShaderProps.CharaColor, color);
            SetMaterialColor(PropShaderProps.ToonDarkColor, dark); SetMaterialColor(PropShaderProps.ToonBrightColor, bright);
            if (values.IsUpdateToonOutline)
            { SetMaterialFloat(PropShaderProps.OutlineWidth, values.OutlineWidth); SetMaterialColor(PropShaderProps.OutlineColor, values.OutlineColor); }
            SetMaterialColor(PropShaderProps.EmissiveColor, values.EmissiveColor);
            emissiveSpeed = values.EmissiveScrollTimeScale; emissiveEnergy = values.EmissiveScrollEnergyScale;
            emissiveDelta = deltaTime; materialUpdated = true;
        }
        public void SetDirectionalLightParameter(in PropMaterialValueSet values)
        {
            if (!IsInitialized) return;
            bool enabled = values.UseDirectionalLight;
            Quaternion rotation = values.DirectionalLightRotation;
            if (values.LinkDirectionalLightAttachedCharacter)
            {
                var linked = manager?.GetCharacterMaterialState(ActorIndex);
                if (!linked.HasValue) throw new InvalidOperationException("Linked native prop light has no actor material-state provider.");
                enabled = linked.Value.UseDirectionalLight; rotation = linked.Value.DirectionalLightRotation;
            }
            //0x4DA1C35 uses prop.rotation * authored rotation, then VECTOR3_BACK
            // (Math static+0xAC). No normalization: late interpolates quaternion components.
            if (values.UseLightDirectionFix) rotation = transform.rotation * rotation;
            Vector3 direction = rotation * Vector3.back;
            SetMaterialFloat(PropShaderProps.UseOriginalDirectionalLight, enabled ? 1f : 0f);
            foreach (var slot in materials)
            {
                var material = Material(slot);
                if (material.HasProperty(PropShaderProps.OriginalDirectionalLightDir))
                    material.SetVector(PropShaderProps.OriginalDirectionalLightDir, new Vector4(direction.x, direction.y, direction.z, 0f));
            }
        }
        static Material Material(MaterialSlot slot)
        { if (!slot.Lease.IsAlive) throw new InvalidOperationException("A native prop material slot was replaced before release."); return slot.Lease.Material; }
        void SetMaterialColor(int id, Color color)
        { foreach (var slot in materials) { var m = Material(slot); if (m.HasProperty(id)) m.SetColor(id, color); } }
        void SetMaterialFloat(int id, float value)
        { foreach (var slot in materials) { var m = Material(slot); if (m.HasProperty(id)) m.SetFloat(id, value); } }
        public void FindMaterialAll(string materialName, List<Material> buffer)
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            foreach (var slot in materials) { var m = Material(slot); if (m.name == materialName) buffer.Add(m); }
        }
        public void SetShader(Shader shader)
        { if (shader == null) throw new ArgumentNullException(nameof(shader)); foreach (var slot in materials) Material(slot).shader = shader; }

        void TakeAnimationClock()
        {
            originalAnimationEnabled = animationComponent.enabled; originalPlayAutomatically = animationComponent.playAutomatically;
            animationComponent.playAutomatically = false; animationComponent.Stop();
            foreach (AnimationState state in animationComponent) { state.speed = 0f; state.enabled = false; }
        }
        public void AddAnimationClip(AnimationClip clip, string clipName)
        {
            if (clip == null || string.IsNullOrEmpty(clipName)) throw new ArgumentException("A native prop animation needs a clip and exact name.");
            if (animationComponent == null)
            { animationComponent = gameObject.AddComponent<Animation>(); createdAnimation = true; TakeAnimationClock(); }
            if (addedClips.TryGetValue(clipName, out var previous))
            { if (previous != clip) throw new InvalidOperationException("Two native prop clips have the same name: " + clipName); return; }
            var present = animationComponent.GetClip(clipName);
            if (present != null)
            { if (present != clip) throw new InvalidOperationException("A prefab prop clip conflicts with the timeline: " + clipName); return; }
            AnimationClip sample = clip;
            if (!clip.legacy)
            {
                sample = Object.Instantiate(clip); sample.name = clipName; sample.legacy = true;
                sample.hideFlags = HideFlags.HideAndDontSave; ownedClips.Add(sample);
            }
            animationComponent.AddClip(sample, clipName); addedClips.Add(clipName, clip);
            animationComponent[clipName].speed = 0f;
        }
        public void UpdateAnimation(AnimationClip clip, string clipName, float time)
        {
            if (!IsInitialized || clip == null) return;
            ValidateFinite(time, nameof(time));
            if (string.IsNullOrEmpty(clipName)) clipName = clip.name;
            AddAnimationClip(clip, clipName);
            var state = animationComponent[clipName];
            bool changed = currentAnimation != state;
            currentAnimation = state; currentAnimationName = clipName;
            if (state == null) throw new InvalidOperationException("Native prop Animation did not bind its clip: " + clipName);
            //0x4DA3920. A new prepared frame invalidates a rest-restored spring pose even
            // when the audio clock is frozen; sampling never advances Time.timeScale.
            if (changed || !animationSampleValid || !Mathf.Approximately(currentAnimationTime, time))
            {
                currentAnimationTime = time; animationComponent.enabled = true;
                animationComponent.Play(clipName); state.speed = 0f; state.time = time; state.enabled = true;
                animationComponent.Sample(); state.enabled = false; animationSampleValid = true;
            }
            PauseCySpring();
        }
        public void StopAnimation(int clipFrame, bool isApplyReserveWarming)
        {
            if (!IsInitialized) return;
            if (animationComponent != null && currentAnimation != null)
            { animationComponent.Stop(); animationComponent.Sample(); currentAnimation = null; currentAnimationName = null; }
            if (clipFrame != previousStopFrame)
            {
                if (isApplyReserveWarming) ReserveWarmingUpCySpring();
                previousStopFrame = clipFrame; // key frame, NOT AnimationHeadFrame0x4DA352D.
            }
            ResumeCySpring();
        }

        void InitializeEmissive()
        {
            var effect = AssetObject(assetHolder, "chara_shader_effect");
            if (effect == null) return; //0x4D9FF40 permits absent authored effect data.
            var data = effect as CharaShaderEffectData;
            if (data == null) throw new InvalidOperationException("Native prop chara_shader_effect has the wrong serialized type.");
            foreach (var setting in data.NativeSettings)
            {
                if (setting == null) throw new InvalidOperationException("Null prop emissive setting.");
                if (setting.Type != CharaShaderEffectData.EffectType.UVScrollEmissive) continue;
                if (setting.TargetMaterial == null || setting.ParamArray == null || setting.ParamArray.Length < 12)
                    throw new InvalidOperationException("Incomplete native prop emissive setting.");
                var targets = new List<Material>(); FindMaterialAll(setting.TargetMaterial.name, targets);
                if (targets.Count == 0) continue; // Native0x508753B creates an empty job for a material not on this prop.
                var curves = new AnimationCurve[setting.ParamCurveArray?.Length ?? 0];
                for (int i = 0; i < curves.Length; i++)
                    if (setting.ParamCurveArray[i] != null) curves[i] = new AnimationCurve(setting.ParamCurveArray[i].keys)
                    { preWrapMode = setting.ParamCurveArray[i].preWrapMode, postWrapMode = setting.ParamCurveArray[i].postWrapMode };
                var values = (int[])setting.ParamArray.Clone();
                for (int axis = 0; axis < 3; axis++)
                    if (values[axis * 2] == 5 && (values[axis + 6] < 0 || values[axis + 6] >= curves.Length || curves[values[axis + 6]] == null))
                        throw new InvalidOperationException("Missing authored native prop emissive curve.");
                emissiveJobs.Add(new EmissiveJob { Values = values, Curves = curves, Materials = targets.ToArray() });
                // Prop OnInitialize0x5087390 does not perform character-body texture or
                // shader rebinding; preserve the prefab's own shader/texture references.
            }
        }
        static Object AssetObject(AssetHolder holder, string key)
        {
            if (holder?._assetTable?.list != null)
                foreach (var pair in holder._assetTable.list) if (pair != null && pair.Key == key) return pair.Value;
            return null;
        }
        void SampleEmissive()
        {
            foreach (var job in emissiveJobs)
            {
                var p = job.Values;
                AnimationCurve Curve(int i) => i >= 0 && i < job.Curves.Length ? job.Curves[i] : null;
                float x = LiveNativeModelEffects.Value(p[0], p[1], emissiveTime, Curve(p[6]));
                float y = LiveNativeModelEffects.Value(p[2], p[3], emissiveTime, Curve(p[7]));
                float power = LiveNativeModelEffects.Value(p[4], p[5], emissiveTime, Curve(p[8]), true) * emissiveEnergy;
                foreach (var material in job.Materials)
                {
                    material.SetVector("_UVEmissiveScroll", new Vector4(x, y, 0, 0));
                    material.SetFloat("_UVEmissivePower", power);
                }
            }
        }
        public void SeekEffectTime(float time) { ValidateFinite(time, nameof(time)); emissiveTime = time; SampleEmissive(); }

        void InitializeSpring(GameObject prefab)
        {
            if (group != PropGroup.Chara || !LiveCharaPoseBinding.TryAssetValue(assetHolder, "use_cyspring", out float use)
                || (int)System.Math.Round(use, MidpointRounding.AwayFromZero) != 1) return; //0x4D9FB9E.
            if (prefab == null) throw new InvalidOperationException("Native prop requests CySpring but its exact cloth resource was not supplied.");
            var instance = Object.Instantiate(prefab, transform, false); springObjects.Add(instance);
            cloth = instance.GetComponent<CySpringDataContainer>();
            if (cloth == null) throw new InvalidOperationException("Native prop cloth prefab did not bind Gallop.CySpringDataContainer.");
            var collisions = new List<NativeSpringCollisionSource>();
            float scale = transform.lossyScale.x; // Props.GetBodyScale0x4D98420 is the captured prop scale, not actor height.
            if (!(scale > 0f)) throw new InvalidOperationException("Native prop cloth scale is not positive.");
            if (cloth.collisionParam != null)
                foreach (var collision in cloth.collisionParam)
                {
                    if (collision == null || string.IsNullOrEmpty(collision._collisionName) || collision._collisionName == "None"
                        || collision._radius == 0f || !nodes.TryGetValue(collision._targetObjectName ?? string.Empty, out var bone)) continue;
                    Transform holder = null;
                    if (collision._type == global::CySpringCollisionData.CollisionType.Plane)
                    {
                        var go = new GameObject(collision._collisionName); springObjects.Add(go); holder = go.transform;
                        holder.SetParent(bone, false);
                        holder.SetPositionAndRotation(collision._normal * collision._distance, Quaternion.FromToRotation(Vector3.forward, collision._normal));
                    }
                    collisions.Add(new NativeSpringCollisionSource(collision, bone, holder, 1f));
                }
            spring = new NativeSpringRuntime(cloth, transform, null, CharacterSpringWindPart.Body, 1f, scale, scale,
                false, null, nodes, collisions) { AffectOwnerPosition = true };
            cloth.NativeExternalClock = true;
        }
        public void PauseCySpring() { springPaused = true; }
        public void ResumeCySpring() { springPaused = false; }
        public void ResetCySpring() { if (spring != null && !spring.NonReset) spring.RebaseHistory(false); }
        public void ReserveWarmingUpCySpring(float warmUpTime = 1f, int delayFrame = 0) => spring?.ReserveWarmUp(warmUpTime, delayFrame);

        public void ApplyConstraint(bool enabled, float weight, bool influenceOfSourceScale, IReadOnlyList<LivePropConstraintSource> sources)
        {
            if (!IsInitialized) return;
            LiveProp.ValidateFinite(weight, nameof(weight));
            if (sources == null) throw new ArgumentNullException(nameof(sources));
            var snapshot = new LivePropConstraintSource[sources.Count];
            for (int i = 0; i < snapshot.Length; i++) snapshot[i] = sources[i];
            constraintEnabled = enabled; constraintWeight = Mathf.Clamp01(weight);
            constraintScale = influenceOfSourceScale; constraintSources = snapshot;
        }
        // Native Props.Constraint.Initialize0x4D982DC chooses LateUpdateBeforeModel.
        // Main invokes this after early timeline dispatch and BEFORE actor animation.
        public void ApplyBeforeAnimation(int logicalTick)
        {
            if (!IsInitialized || !prepared || logicalTick != tick || constraintApplied || !constraintEnabled) return;
            beforeConstraint = new LocalPose(transform);
            LivePropConstraint.Apply(transform, constraintWeight, constraintScale, constraintSources);
            afterConstraint = new LocalPose(transform); constraintApplied = true;
        }
        void RestoreConstraintPose()
        {
            if (!constraintApplied) return;
            if (transform.localPosition == afterConstraint.Position && transform.localRotation == afterConstraint.Rotation
                && transform.localScale == afterConstraint.Scale) beforeConstraint.Restore();
            constraintApplied = false;
        }

        public void PrepareFrame(int logicalTick, float deltaTime, bool isSeek = false, bool isPaused = false)
        {
            if (!IsInitialized) return;
            if (logicalTick < 0 || (prepared && logicalTick < tick)) throw new ArgumentOutOfRangeException(nameof(logicalTick));
            ValidateFinite(deltaTime, nameof(deltaTime));
            if (deltaTime < 0f) throw new ArgumentOutOfRangeException(nameof(deltaTime));
            if (prepared && logicalTick == tick) return;
            hand?.PrepareFrame(); RestoreConstraintPose();
            tick = logicalTick; prepared = true; applied = postApplied = false;
            frameDelta = deltaTime; clockPaused = isPaused && !isSeek; resetHistory = isSeek;
            // OtherDeltaTime is retained while hidden in0x4D9EBA0; only a visible
            // Props update replaces it. Frozen/paused presentation never advances it.
            materialUpdated = false; springPending = false;
            if (isSeek)
            {
                // Viewer seek boundary: restore owned internal authored pose only. Never
                // restore actor bones or mutate the borrowed AnimationClip/bundle data.
                foreach (var pose in initialPose) if (pose.Node != transform) pose.Restore();
                copyHash = copyAttachHash = 0; copyNode = null; updateCopyPosition = false;
                offsetPosition = Vector3.zero; offsetRotation = Quaternion.identity; offsetScale = Vector3.one;
                if (firstJoint != null) SetAttachData(firstJoint, firstJointHash);
                animationSampleValid = false; constraintEnabled = false;
            }
            if (spring != null && !springPaused && !clockPaused)
            { spring.PrepareFrame(); animationSampleValid = false; }
        }
        public void ApplyAfterAnimation(int logicalTick)
        {
            if (!IsInitialized || !prepared || logicalTick != tick || applied) return;
            applied = true;
            RefreshOutfitVisibility();
            ApplyAttachmentPose();
            hand?.Apply();
            BeginCySpringSimulate();
        }
        void ApplyAttachmentPose()
        {
            if (transform.parent == null) return;
            if (updateCopyPosition && copyNode != null)
            { cachedCopyPosition = copyNode.position; updateCopyPosition = false; }
            Vector3 position = Vector3.Scale(offsetPosition, localScale);
            if (copyAttachHash == attachHash)
            {
                transform.position = cachedCopyPosition;
                position += transform.localPosition;
            }
            transform.localPosition = position; transform.localRotation = offsetRotation;
            transform.localScale = influenceOfHeight ? offsetScale : Vector3.Scale(localScale, offsetScale);
        }
        public void BeginCySpringSimulate()
        {
            if (spring == null || clockPaused || springPaused || spring.IsDisposed) return;
            int warm = spring.BeginWarmUp();
            for (int i = 0; i < warm; i++)
            {
                spring.PrepareFrame(); hand?.Apply();
                spring.Gather(1f / spring.TargetFrameRate, i == 0); spring.Integrate(1f / spring.TargetFrameRate); spring.PublishPose();
            }
            if (warm > 0) { spring.CompleteWarmUp(); spring.PrepareFrame(); hand?.Apply(); }
            if (!spring.IsPrepared) spring.PrepareFrame();
            spring.Gather(frameDelta, resetHistory); spring.Integrate(frameDelta); springPending = true;
        }
        public void EndCySpringSimulation() { if (springPending) { spring?.PublishPose(); springPending = false; } }
        // Compatibility transform-only entry. Explicit manager clock is required to advance
        // physics/effects; this method never creates a hidden wall-clock or audio timebase.
        public void AlterLateUpdate()
        { if (IsInitialized) { if (prepared) ApplyAfterAnimation(tick); else { ApplyAttachmentPose(); hand?.Apply(); } } }
        public void AlterLateUpdatePost()
        {
            if (!IsInitialized || !prepared || !applied || postApplied) return;
            postApplied = true; EndCySpringSimulation();
            if (!clockPaused && frameDelta > 0f) emissiveTime += emissiveDelta * emissiveSpeed;
            SampleEmissive();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true; initialized = false;
            RestoreConstraintPose(); constraintSources = Array.Empty<LivePropConstraintSource>();
            hand?.Dispose(); hand = null; handModel = null;
            spring?.Dispose(); spring = null;
            if (cloth != null) cloth.NativeExternalClock = false;
            for (int i = springObjects.Count - 1; i >= 0; i--) DestroyOwned(springObjects[i]);
            springObjects.Clear(); cloth = null;
            if (animationComponent != null)
            {
                animationComponent.Stop();
                foreach (var pair in addedClips) animationComponent.RemoveClip(pair.Key);
                if (createdAnimation) DestroyOwned(animationComponent);
                else { animationComponent.enabled = originalAnimationEnabled; animationComponent.playAutomatically = originalPlayAutomatically; }
            }
            foreach (var clip in ownedClips) DestroyOwned(clip);
            ownedClips.Clear(); addedClips.Clear(); currentAnimation = null; animationComponent = null;
            for (int i = 0; i < capturedRendererCount; i++)
                if (renderers[i] != null && originalEnabled != null)
                {
                    renderers[i].enabled = originalEnabled[i]; renderers[i].forceRenderingOff = originalForceOff[i];
                    renderers[i].shadowCastingMode = originalShadows[i]; renderers[i].gameObject.layer = originalLayers[i];
                }
            for (int i = materials.Count - 1; i >= 0; i--) materials[i].Lease.Dispose();
            materials.Clear(); emissiveJobs.Clear(); transforms.Clear(); nodes.Clear(); joints.Clear(); attachNodes.Clear();
            initialPose = Array.Empty<LocalPose>(); renderers = Array.Empty<Renderer>();
            actor = null; model = null; legacyChara = null; manager = null; descriptor = null;
        }
        void OnDestroy() => Dispose();
        internal static void ValidateFinite(float value, string name)
        { if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(name); }
        internal static void DestroyOwned(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }
}
