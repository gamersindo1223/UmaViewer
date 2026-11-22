using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    // Exact per-model native teardrop controller. A model slot is keyed by authored ID;
    // reverse selects the opposite anchors, NOT a second shared actor/material instance.
    public sealed class LiveNativeTearRuntime : IDisposable
    {
        public const float FadeSeconds = .2f; // VISIBLE_FADE_TIME /0x50BE4B8.
        sealed class Model
        {
            public int Id, Attach, Columns;
            public GameObject Object;
            public SkinnedMeshRenderer Renderer;
            public Material Material;
            public Animator Animator;
            public RuntimeAnimatorController OriginalController;
            public AnimatorOverrideController Override;
            public bool OriginalEnabled, Bound, Loop;
            public AnimatorCullingMode OriginalCulling;
            public AnimationClip Clip;
            public float U, V, Min, Max;
            public Transform Joint0, Joint1, Joint2;
            public readonly MaterialPropertyBlock Block = new MaterialPropertyBlock();
        }
        readonly Dictionary<int, Model> models = new Dictionary<int, Model>();
        readonly Transform head;
        readonly LiveNativeTearAttachments attachments;
        readonly Func<int, GameObject> createPrepared;
        readonly Func<Renderer, Material> borrow;
        readonly Func<int, AssetHolder, AnimationClip> selectClip;
        readonly Func<bool> ownerAlive, eyeBlinking;
        Model current;
        bool reverse, started, updating, visible, componentVisible = true, disposed;
        int pendingId = -1;
        bool pendingReverse, hasOrder;
        float speed = 1f, mulAlpha = 1f, alpha, fadeTime;
        float orderAlpha, orderTime;
        Color color = Color.white, orderColor;
        float locatorWeight, locatorModel, locatorSide, locatorSpeed = 1f;
        bool locatorBound;
        float normalized, publishedTextureTime;
        float nextAnimationSpeed;
        int? renderQueue;
        public bool IsDisposed => disposed;
        public bool IsUpdating => updating;
        public int CurrentId => current != null ? current.Id : -1;
        public bool IsReverse => reverse;
        public float NormalizedTime => normalized;
        public double AnimationTime => current != null ? (double)normalized * current.Clip.length : 0d;
        public float Alpha => alpha * mulAlpha;
        public GameObject CurrentObject => current?.Object;
        public Material CurrentMaterial => current?.Material;

        public LiveNativeTearRuntime(Transform head, LiveNativeTearAttachments attachments,
            Func<int, GameObject> createPrepared, Func<Renderer, Material> borrow,
            Func<int, AssetHolder, AnimationClip> selectClip, Func<bool> ownerAlive, Func<bool> eyeBlinking)
        {
            this.head = head != null ? head : throw new ArgumentNullException(nameof(head));
            this.attachments = attachments ?? throw new ArgumentNullException(nameof(attachments));
            this.createPrepared = createPrepared ?? throw new ArgumentNullException(nameof(createPrepared));
            this.borrow = borrow ?? throw new ArgumentNullException(nameof(borrow));
            this.selectClip = selectClip;
            this.ownerAlive = ownerAlive ?? throw new ArgumentNullException(nameof(ownerAlive));
            this.eyeBlinking = eyeBlinking ?? throw new ArgumentNullException(nameof(eyeBlinking));
        }

        public static int RoundNative(float value) => (int)System.Math.Round((double)value, 0, MidpointRounding.AwayFromZero); //0x1FFD140.
        public static float Value(AssetHolder holder, string key, float missing = 0f)
        {
            var matches = holder?._assetTableValue?.list?.Where(pair => pair != null && pair.Key == key).ToArray();
            if (matches == null || matches.Length == 0) return missing;
            if (matches.Length != 1 || !Finite(matches[0].Value)) throw new InvalidOperationException("Invalid native tear value: " + key);
            return matches[0].Value;
        }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        bool Alive()
        {
            if (disposed) return false;
            if (!ownerAlive()) { Dispose(); return false; }
            foreach (var value in models.Values)
                if (value.Object == null || value.Material == null || value.Renderer == null || value.Renderer.sharedMaterial != value.Material
                    || value.Animator == null || value.Animator.runtimeAnimatorController != value.Override)
                    throw new InvalidOperationException("Native tear borrowed renderer/material/animator ownership changed.");
            return true;
        }

        public void Prepare(int id, bool isReverse)
        {
            if (!Alive() || !attachments.IsValid || id < 0) return;
            if (current != null && current.Id == id && reverse == isReverse) return;
            if (!models.TryGetValue(id, out var model))
            {
                var instance = createPrepared(id);
                if (instance == null) return; // Native missing model returns without a replacement.
                instance.SetActive(false);
                var holder = instance.GetComponent<AssetHolder>();
                int attach = RoundNative(Value(holder, "attach_type"));
                int width = RoundNative(Value(holder, "texture_width")), height = RoundNative(Value(holder, "texture_height"));
                int partWidth = RoundNative(Value(holder, "texture_part_width")), partHeight = RoundNative(Value(holder, "texture_part_height"));
                if (attach < 0 || attach > 1 || width <= 0 || height <= 0 || partWidth <= 0 || partHeight <= 0 || width / partWidth <= 0)
                    throw new InvalidOperationException("Invalid native tear attach/atlas authoring for model " + id);
                var renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                if (renderers.Length != 1 || renderers[0].sharedMaterials.Length != 1)
                    throw new InvalidOperationException("Native teardrop has ambiguous renderer/material identity.");
                var material = borrow(renderers[0]);
                var animator = instance.GetComponent<Animator>();
                AnimationClip clip = selectClip != null ? selectClip(id, holder) : holder?._assetTable?["default_animation"] as AnimationClip;
                if (material == null || material != renderers[0].sharedMaterial || animator == null || animator.runtimeAnimatorController == null || clip == null || !(clip.length > 0f))
                    throw new InvalidOperationException("Native tear material or selected animation binding is missing.");
                float min = Value(holder, "normalize_min_time"), max = Value(holder, "normalize_max_time");
                if (!(max > 0f)) max = 1f;
                if (!(min < max)) { min = 0f; max = 1f; } //0x50BCFAE..FC1.
                model = new Model { Id = id, Object = instance, Renderer = renderers[0], Material = material, Animator = animator,
                    Clip = clip, Attach = attach, Columns = width / partWidth, U = (float)partWidth / width, V = (float)partHeight / height,
                    Min = min, Max = max, Loop = RoundNative(Value(holder, "loop")) >= 1,
                    OriginalController = animator.runtimeAnimatorController, OriginalEnabled = animator.enabled, OriginalCulling = animator.cullingMode };
                if (attach == 1)
                {
                    model.Joint0 = instance.transform.Find("joint000"); model.Joint1 = instance.transform.Find("joint000/joint001");
                    model.Joint2 = instance.transform.Find("joint000/joint002");
                    if (model.Joint0 == null || model.Joint1 == null || model.Joint2 == null)
                        throw new InvalidOperationException("Native stream tear joint000/joint001/joint002 binding is missing.");
                }
                model.Override = new AnimatorOverrideController(model.OriginalController);
                try
                {
                    model.Override["anm_tear000_00"] = clip;
                    animator.runtimeAnimatorController = model.Override; animator.enabled = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    if (renderQueue.HasValue) material.renderQueue = renderQueue.Value;
                    models.Add(id, model);
                }
                catch { DestroyOwned(model.Override); throw; }
            }
            if (current != null) current.Object.SetActive(false);
            current = model; reverse = isReverse; started = false;
            current.Object.transform.SetParent(head, false);
            current.Object.transform.localScale = new Vector3(reverse ? -1f : 1f, 1f, 1f); // native REVERSE_SCALE / Vector3.one.
            current.Object.SetActive(false);
        }
        public void BindLocator(float weight, float id, float side, float playbackSpeed)
        {
            if (!Finite(weight) || !Finite(id) || !Finite(side) || !Finite(playbackSpeed)) throw new ArgumentOutOfRangeException(nameof(weight));
            locatorBound = true; locatorWeight = weight; locatorModel = id; locatorSide = side; locatorSpeed = playbackSpeed;
        }
        public void ClearLocator() { locatorBound = false; }
        public void SetSpeed(float value) { if (!Finite(value)) throw new ArgumentOutOfRangeException(nameof(value)); speed = value; }
        public void SetMulAlpha(float value) { if (!Finite(value)) throw new ArgumentOutOfRangeException(nameof(value)); mulAlpha = value; }
        public void SetRenderQueue(int value) { renderQueue = value; foreach (var model in models.Values) if (model.Material != null) model.Material.renderQueue = value; }
        public void SetComponentVisible(bool value)
        {
            componentVisible = value;
            if (current != null && current.Renderer != null) current.Renderer.enabled = value; //0x50BE880, does not stop clocks.
        }
        public void Order(float valueAlpha, float valueTime, Color valueColor)
        {
            if (!Finite(valueAlpha) || !Finite(valueTime)) throw new ArgumentOutOfRangeException(nameof(valueAlpha));
            hasOrder = true; orderAlpha = valueAlpha; orderTime = valueTime; orderColor = valueColor;
        }
        public void Play(int id, bool isReverse, bool waitEyeBlink = true)
        {
            if (!Alive() || !attachments.IsValid) return;
            if (waitEyeBlink && eyeBlinking()) { pendingId = id; pendingReverse = isReverse; return; }
            if (current != null && current.Id == id && reverse == isReverse) return; // native repeated same ID is not a restart.
            Disable(); Prepare(id, isReverse); Start();
        }
        public void Stop(bool immediate = false)
        {
            if (current == null) return;
            visible = false; fadeTime = 0f;
            if (immediate) Disable();
        }
        void Start()
        {
            if (current == null || !attachments.IsValid) return;
            normalized = 0f; current.Object.SetActive(componentVisible);
            if (!current.Bound)
            {
                current.Animator.Rebind(); current.Animator.Update(0f); current.Bound = true;
            }
            current.Animator.Play("tear", 0, 0f); current.Animator.Update(0f);
            nextAnimationSpeed = speed;
            updating = true; visible = true; fadeTime = 0f; started = true;
            Attach(true);
        }
        void Disable()
        {
            if (current != null) current.Object.SetActive(false);
            current = null; started = false; updating = false;
        }
        void SampleAnimator()
        {
            if (current == null || !current.Object.activeInHierarchy) return;
            current.Animator.Play("tear", 0, normalized); current.Animator.Update(0f);
        }
        void Attach(bool start)
        {
            if (current == null) return;
            var side = attachments.For(reverse);
            if (current.Attach == 0)
            {
                if (start || !eyeBlinking()) LiveNativeTearAttachments.ApplyDrop(current.Object.transform, side, reverse, normalized, current.Min, current.Max);
            }
            else LiveNativeTearAttachments.ApplyStream(current.Joint0, current.Joint1, current.Joint2, side);
        }
        float TextureTime(bool automatic)
        {
            if (automatic) return normalized > 1f ? normalized % 1f : normalized;
            return current.Loop ? normalized % 1f : Mathf.Min(normalized, 1f);
        }
        void Publish(bool automatic)
        {
            if (current == null) return;
            publishedTextureTime = TextureTime(automatic);
            PublishTime(publishedTextureTime);
        }
        void PublishTime(float time)
        {
            if (current == null) return;
            int frame = (int)(time * current.Clip.length * 30f); //0x50BD900.
            current.Renderer.GetPropertyBlock(current.Block);
            current.Block.SetVector("_MainTex_ST", new Vector4(1, 1, 0, 0)); // PrepareModel0x50BD4A1 property43.
            current.Block.SetVector("_TexScrollParam", new Vector4(frame % current.Columns * current.U, -(frame / current.Columns) * current.V, 0f, alpha * mulAlpha));
            current.Block.SetColor("_CharaColor", color); // property17.
            current.Renderer.SetPropertyBlock(current.Block);
        }
        public void Advance(float modelDeltaTime, float componentTimeScale = 1f)
        {
            if (!Finite(modelDeltaTime) || modelDeltaTime < 0f || !Finite(componentTimeScale)) throw new ArgumentOutOfRangeException(nameof(modelDeltaTime));
            if (!Alive() || !attachments.IsValid) return;
            // Unity's animator sample precedes AfterApplyDrivenKey. This explicit clock
            // carries the preceding frame's requested speed, as the native Animator does.
            if (current != null && updating) normalized += modelDeltaTime * nextAnimationSpeed / current.Clip.length;
            if (locatorBound && locatorWeight > .000001f)
            {
                pendingId = -1;
                int id = RoundNative(locatorModel); bool side = !Mathf.Approximately(locatorSide, 0f);
                if (current == null || current.Id != id || reverse != side) { Disable(); Prepare(id, side); }
                if (!started) Start();
                if (current == null) return;
                alpha = locatorWeight; nextAnimationSpeed = locatorSpeed;
                SampleAnimator(); Attach(false); Publish(false);
                visible = false; updating = true; fadeTime = FadeSeconds;
                return;
            }
            if (hasOrder)
            {
                pendingId = -1;
                if (!started) Start();
                if (current == null) { hasOrder = false; return; }
                alpha = orderAlpha; color = orderColor; normalized = orderTime; nextAnimationSpeed = 0f;
                SampleAnimator(); Attach(false); Publish(false);
                visible = false; updating = true; fadeTime = FadeSeconds; hasOrder = false;
                return;
            }
            if (pendingId >= 0 && !eyeBlinking()) { int id = pendingId; bool side = pendingReverse; Play(id, side); pendingId = -1; }
            if (current == null || !updating) return;
            nextAnimationSpeed = speed * componentTimeScale;
            if (normalized > 1f && !current.Loop) { Disable(); return; }
            SampleAnimator(); Attach(false);
            fadeTime = Mathf.Min(FadeSeconds, fadeTime + modelDeltaTime);
            alpha = visible ? fadeTime / FadeSeconds : 1f - fadeTime / FadeSeconds;
            Publish(true);
            if (!visible && alpha <= 0f) Disable();
        }
        public void Sample()
        {
            if (!Alive() || current == null || !started) return;
            SampleAnimator(); Attach(false); PublishTime(publishedTextureTime);
        }
        public void Seek(float animationTime)
        {
            if (!Finite(animationTime)) throw new ArgumentOutOfRangeException(nameof(animationTime));
            if (!Alive() || current == null) return;
            normalized = animationTime / current.Clip.length;
            publishedTextureTime = TextureTime(!(locatorBound && locatorWeight > .000001f));
            Sample();
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var model in models.Values)
            {
                if (model.Animator != null && model.Animator.runtimeAnimatorController == model.Override)
                {
                    model.Animator.runtimeAnimatorController = model.OriginalController;
                    if (!model.Animator.enabled) model.Animator.enabled = model.OriginalEnabled;
                    if (model.Animator.cullingMode == AnimatorCullingMode.AlwaysAnimate) model.Animator.cullingMode = model.OriginalCulling;
                }
                DestroyOwned(model.Override);
            }
            models.Clear(); current = null;
        }
        static void DestroyOwned(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }
}
