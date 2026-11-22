using Gallop;
using System;
using UnityEngine;

public class TearController : IDisposable
{
    public GameObject TearObject_0;
    public GameObject TearObject_1;

    public Material CurrentMaterial;
    public Material TearMaterial_0;
    public Material TearMaterial_1;

    public int CurrenObject;
    public int CurrentDir;
    public float Weight;
    public float Speed = 1;

    private Animator CurrentAnimator;
    private Animator Animator_0;
    private Animator Animator_1;

    private Transform AttachBone_2_L;
    private Transform AttachBone_2_R;
    private Transform AttachBone_3_L;
    private Transform AttachBone_3_R;

    private AssetHolder CurrentAssetHolder;
    private AssetHolder AssetHolder0;
    private AssetHolder AssetHolder1;

    bool intialized;
    private bool nativeBorrowed, disposed;
    private Func<bool> nativeOwnerAlive;
    private NativeTearState native0, native1;
    private Gallop.Live.LiveNativeTearRuntime fullNative;
    public Gallop.Live.LiveNativeTearRuntime NativeRuntime => fullNative;
    public bool UsesNativeClock => nativeBorrowed || fullNative != null;
    public bool IsDisposed => disposed || (fullNative?.IsDisposed ?? false);
    public double NativeElapsedTime => fullNative != null ? fullNative.AnimationTime
        : nativeBorrowed && !disposed ? (CurrenObject < 1 ? native0 : native1).Time : 0;

    public static TearController CreateNativeRuntime(Gallop.Live.LiveNativeTearRuntime runtime, int dir, int currentObject)
    {
        if (runtime == null) throw new ArgumentNullException(nameof(runtime));
        return new TearController { fullNative = runtime, CurrentDir = dir, CurrenObject = currentObject };
    }

    private sealed class NativeTearState
    {
        public GameObject Object;
        public SkinnedMeshRenderer Renderer;
        public Material Material;
        public Animator Animator;
        public AnimationClip Clip;
        public RuntimeAnimatorController OriginalController;
        public AnimatorOverrideController Controller;
        public bool OriginalAnimatorEnabled, AnimatorBound;
        public Vector3 Scale;
        public int WidthCount;
        public float U, V;
        public bool Loop;
        public double Time;
        public MaterialPropertyBlock Block = new MaterialPropertyBlock();
        public Vector4 SourceScroll;
    }

    private TearController() { }

    // Explicit viewer ownership adapter for the native model path. The caller must prepare
    // both roots with LiveLoadedModelParts.PrepareRendererRoot before lending any material.
    // This owns only animator overrides; materials and objects belong to the model lifetime.
    public static TearController CreateNativeBorrowed(Transform headBone, GameObject first, GameObject second,
        int dir, int currentObject, Func<Renderer, Material> borrowMaterial, Func<bool> ownerAlive)
    {
        if (headBone == null || first == null || second == null || borrowMaterial == null || ownerAlive == null)
            throw new ArgumentNullException("Native tear bindings are required.");
        var result = new TearController { nativeBorrowed = true, nativeOwnerAlive = ownerAlive,
            TearObject_0 = first, TearObject_1 = second };
        try
        {
            if (!ownerAlive()) throw new InvalidOperationException("Native tear material owner is already disposed.");
            result.AttachBone_2_L = RequireAttach(headBone, "Eye_tear_attach_02_L");
            result.AttachBone_2_R = RequireAttach(headBone, "Eye_tear_attach_02_R");
            result.AttachBone_3_L = RequireAttach(headBone, "Eye_tear_attach_03_L");
            result.AttachBone_3_R = RequireAttach(headBone, "Eye_tear_attach_03_R");
            result.native0 = BindNative(first, borrowMaterial);
            result.native1 = BindNative(second, borrowMaterial);
            result.TearMaterial_0 = result.native0.Material; result.TearMaterial_1 = result.native1.Material;
            result.Animator_0 = result.native0.Animator; result.Animator_1 = result.native1.Animator;
            result.SetDir(dir); result.SetObject(currentObject); result.SetWegiht(0);
            result.intialized = true;
            return result;
        }
        catch { result.Dispose(); throw; }
    }

    private static Transform RequireAttach(Transform head, string key)
    {
        var result = head.Find(key);
        if (result == null) throw new InvalidOperationException("Native tear attachment is missing: " + key);
        return result;
    }

    private static float ReadValue(AssetHolder holder, string key)
    {
        var list = holder?._assetTableValue?.list;
        StringValuePair result = null;
        if (list != null) foreach (var value in list)
            if (value != null && value.Key == key)
            {
                if (result != null) throw new InvalidOperationException("Ambiguous native tear value: " + key);
                result = value;
            }
        if (result == null || float.IsNaN(result.Value) || float.IsInfinity(result.Value))
            throw new InvalidOperationException("Missing/invalid native tear value: " + key);
        return result.Value;
    }

    private static NativeTearState BindNative(GameObject instance, Func<Renderer, Material> borrowMaterial)
    {
        var holder = instance.GetComponent<AssetHolder>();
        if (holder?._assetTable?.list == null) throw new InvalidOperationException("Native tear AssetHolder is missing.");
        var renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (renderers.Length != 1 || renderers[0].sharedMaterials.Length != 1)
            throw new InvalidOperationException("Native tear requires one identified renderer/material slot.");
        var renderer = renderers[0];
        var material = borrowMaterial(renderer);
        if (material == null || renderer.sharedMaterial != material || !material.HasProperty("_TexScrollParam"))
            throw new InvalidOperationException("Native tear did not receive its prepared material lease.");
        var clip = holder._assetTable["default_animation"] as AnimationClip;
        var animator = instance.GetComponent<Animator>();
        if (clip == null || !(clip.length > 0f) || animator == null || animator.runtimeAnimatorController == null)
            throw new InvalidOperationException("Native tear authored animation/controller is missing.");
        int Integer(string key)
        {
            float value = ReadValue(holder, key);
            if (!(value > 0f) || value > int.MaxValue || value != Mathf.Floor(value))
                throw new InvalidOperationException("Invalid native tear atlas dimension: " + key);
            return (int)value;
        }
        int width = Integer("texture_width"), height = Integer("texture_height");
        int partWidth = Integer("texture_part_width"), partHeight = Integer("texture_part_height");
        if (width < partWidth || height < partHeight || width % partWidth != 0 || height % partHeight != 0)
            throw new InvalidOperationException("Native tear atlas cells do not divide its texture.");
        var state = new NativeTearState { Object = instance, Renderer = renderer, Material = material, Animator = animator,
            Clip = clip, OriginalController = animator.runtimeAnimatorController, OriginalAnimatorEnabled = animator.enabled,
            Scale = instance.transform.localScale, WidthCount = width / partWidth, U = (float)partWidth / width,
            V = (float)partHeight / height, Loop = ReadValue(holder, "loop") > 0f, SourceScroll = material.GetVector("_TexScrollParam") };
        // TEARDROP_ANIM_DEFAULT_NAME and TEARDROP_ANIM_STATE_NAME are October metadata.
        state.Controller = new AnimatorOverrideController(state.OriginalController);
        try
        {
            state.Controller["anm_tear000_00"] = clip;
            animator.runtimeAnimatorController = state.Controller;
            animator.enabled = false;
            return state;
        }
        catch
        {
            if (animator.runtimeAnimatorController == state.Controller) animator.runtimeAnimatorController = state.OriginalController;
            DestroyOwned(state.Controller);
            throw;
        }
    }

    private bool NativeAlive()
    {
        if (disposed || !nativeBorrowed) return false;
        if (nativeOwnerAlive == null || !nativeOwnerAlive()) { Dispose(); return false; }
        foreach (var state in new[] { native0, native1 })
            if (state == null || state.Object == null || state.Renderer == null || state.Material == null
                || state.Renderer.sharedMaterial != state.Material || state.Animator == null
                || state.Animator.runtimeAnimatorController != state.Controller)
                throw new InvalidOperationException("Borrowed native tear material/animator was replaced outside its owner.");
        return true;
    }

    // Main calls once per accepted model tick, after facial inputs. No Time.deltaTime,
    // automatic Animator speed or camera callback may advance this native path.
    public void AdvanceNative(float modelDeltaTime, float componentTimeScale = 1f)
    {
        if (fullNative != null) { fullNative.Advance(modelDeltaTime, componentTimeScale); SyncNativeView(); return; }
        if (!nativeBorrowed) throw new InvalidOperationException("Legacy tear has no native clock.");
        if (modelDeltaTime < 0f || componentTimeScale < 0f || float.IsNaN(modelDeltaTime) || float.IsInfinity(modelDeltaTime)
            || float.IsNaN(componentTimeScale) || float.IsInfinity(componentTimeScale)) throw new ArgumentOutOfRangeException(nameof(modelDeltaTime));
        if (!NativeAlive()) return;
        if (Weight > 0f)
        {
            var state = CurrenObject < 1 ? native0 : native1;
            double time = state.Time + (double)modelDeltaTime * componentTimeScale * Speed;
            if (double.IsNaN(time) || double.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(modelDeltaTime));
            state.Time = time;
        }
        SampleNative();
    }

    // A seek supplies accumulated tear-animation time, not live seconds with discarded
    // historical speed/visibility. Frozen SampleNative never changes this clock.
    public void SeekNative(double animationTime)
    {
        if (fullNative != null) { fullNative.Seek((float)animationTime); SyncNativeView(); return; }
        if (!nativeBorrowed) throw new InvalidOperationException("Legacy tear has no native clock.");
        if (double.IsNaN(animationTime) || double.IsInfinity(animationTime)) throw new ArgumentOutOfRangeException(nameof(animationTime));
        if (!NativeAlive()) return;
        (CurrenObject < 1 ? native0 : native1).Time = animationTime;
        SampleNative();
    }

    public void SampleNative()
    {
        if (fullNative != null) { fullNative.Sample(); SyncNativeView(); return; }
        if (!NativeAlive()) return;
        var state = CurrenObject < 1 ? native0 : native1;
        double normalized = state.Time / state.Clip.length;
        bool ended = !state.Loop && normalized > 1d;
        if (normalized > 1d) normalized %= 1d; // UpdateTeardrop0x50BE170 tests >1, not >=1.
        TearObject_0.SetActive(Weight > 0f && !ended && CurrenObject < 1);
        TearObject_1.SetActive(Weight > 0f && !ended && CurrenObject >= 1);
        if (Weight <= 0f || ended) return;
        // Sampling disabled Animator explicitly preserves the authored controller's state;
        // it cannot double-tick alongside the main live clock. First activation needs its
        // binding initialized before Play; later samples must not Rebind/reset its history.
        if (!state.AnimatorBound)
        {
            state.Animator.Rebind();
            state.Animator.Update(0f);
            state.AnimatorBound = true;
        }
        state.Animator.Play("tear", 0, (float)normalized);
        state.Animator.Update(0f);
        ApplyNativeAttachment(state);
        // SetParameterForMaterial0x50BD900: trunc(normalized * clipLength *30),
        // NOT normalized * atlasCellCount. Preserve unrelated per-renderer block values.
        int frame = (int)((float)normalized * state.Clip.length * 30f);
        state.Renderer.GetPropertyBlock(state.Block);
        state.Block.SetVector("_TexScrollParam", new Vector4(frame % state.WidthCount * state.U,
            -(frame / state.WidthCount) * state.V, state.SourceScroll.z, Weight));
        state.Renderer.SetPropertyBlock(state.Block);
    }

    private void ApplyNativeAttachment(NativeTearState state)
    {
        var attach = state == native0
            ? (CurrentDir > 0 ? AttachBone_3_R : AttachBone_3_L)
            : (CurrentDir > 0 ? AttachBone_2_R : AttachBone_2_L);
        state.Object.transform.position = attach.position;
        var scale = state.Scale;
        if (CurrentDir > 0) scale.x = -scale.x;
        state.Object.transform.localScale = scale;
    }

    private void SyncNativeView()
    {
        CurrentMaterial = fullNative.CurrentMaterial;
        if (fullNative.CurrentId == 0) { TearObject_0 = fullNative.CurrentObject; TearMaterial_0 = CurrentMaterial; }
        else if (fullNative.CurrentId == 1) { TearObject_1 = fullNative.CurrentObject; TearMaterial_1 = CurrentMaterial; }
    }

    public void ApplyNativeLocator(float weight, float modelId, float side, float playbackSpeed)
    {
        if (fullNative == null) return;
        fullNative.BindLocator(weight, modelId, side, playbackSpeed);
    }

    public void Dispose()
    {
        if (fullNative != null) { fullNative.Dispose(); disposed = true; CurrentMaterial = TearMaterial_0 = TearMaterial_1 = null; return; }
        if (!nativeBorrowed || disposed) return; // Legacy lifecycle remains unchanged.
        disposed = true;
        foreach (var state in new[] { native0, native1 })
        {
            if (state == null) continue;
            if (state.Animator != null && state.Animator.runtimeAnimatorController == state.Controller)
            {
                state.Animator.runtimeAnimatorController = state.OriginalController;
                if (!state.Animator.enabled) state.Animator.enabled = state.OriginalAnimatorEnabled;
            }
            DestroyOwned(state.Controller);
        }
        // Do not destroy a borrowed material or prefab/instance, even when its owner
        // already disposed. Clear references so no future facial callback writes stale data.
        CurrentMaterial = TearMaterial_0 = TearMaterial_1 = null;
        CurrentAnimator = Animator_0 = Animator_1 = null;
        native0 = native1 = null;
        nativeOwnerAlive = null;
    }

    private static void DestroyOwned(UnityEngine.Object value)
    {
        if (value == null) return;
        if (Application.isPlaying) UnityEngine.Object.Destroy(value); else UnityEngine.Object.DestroyImmediate(value);
    }

    public TearController(int id ,Transform headBone, GameObject tearPrefab_0, GameObject tearPrefab_1, int dir, int currentObject)
    {
        AttachBone_2_L = headBone.transform.Find("Eye_tear_attach_02_L");
        AttachBone_2_R = headBone.transform.Find("Eye_tear_attach_02_R");
        AttachBone_3_L = headBone.transform.Find("Eye_tear_attach_03_L");
        AttachBone_3_R = headBone.transform.Find("Eye_tear_attach_03_R");

        TearObject_0 = tearPrefab_0;
        AssetHolder0 = TearObject_0.GetComponent<AssetHolder>();
        TearMaterial_0 = TearObject_0.GetComponentInChildren<SkinnedMeshRenderer>().material;
        TearMaterial_0.SetFloat("_OffsetFactor", -1000);
        TearMaterial_0.SetFloat("_StencilMask", id);
        TearMaterial_0.SetFloat("_StencilComp", (float)UnityEngine.Rendering.CompareFunction.Equal);
        TearMaterial_0.SetFloat("_StencilOp", (float)UnityEngine.Rendering.StencilOp.Keep);
        TearMaterial_0.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        Animator_0 = TearObject_0.GetComponent<Animator>();
        var clip = AssetHolder0._assetTable["default_animation"] as AnimationClip;
        var controller = new AnimatorOverrideController(Animator_0.runtimeAnimatorController);
        controller["anm_tear000_00"] = clip;
        Animator_0.runtimeAnimatorController = controller;

        TearObject_1 = tearPrefab_1;
        AssetHolder1 = TearObject_1.GetComponent<AssetHolder>();
        TearMaterial_1 = TearObject_1.GetComponentInChildren<SkinnedMeshRenderer>().material;
        TearMaterial_1.SetFloat("_OffsetFactor", -1000);
        TearMaterial_1.SetFloat("_StencilMask", id);
        TearMaterial_1.SetFloat("_StencilComp", (float)UnityEngine.Rendering.CompareFunction.Equal);
        TearMaterial_1.SetFloat("_StencilOp", (float)UnityEngine.Rendering.StencilOp.Keep);
        TearMaterial_1.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        Animator_1 = TearObject_1.GetComponent<Animator>();
        clip = AssetHolder1._assetTable["default_animation"] as AnimationClip;
        controller = new AnimatorOverrideController(Animator_1.runtimeAnimatorController);
        controller["anm_tear000_00"] = clip;
        Animator_1.runtimeAnimatorController = controller;

        SetWegiht(0);
        SetDir(dir);
        SetObject(currentObject);

        intialized = true;
    }

    public void SetDir(int dir)
    {
        if (fullNative != null) { CurrentDir = dir; fullNative.BindLocator(Weight, CurrenObject, CurrentDir, Speed); return; }
        if (nativeBorrowed)
        {
            if (!NativeAlive()) return;
            CurrentDir = dir;
            ApplyNativeAttachment(native0); ApplyNativeAttachment(native1);
            return;
        }
        if (intialized && ((dir > 0 && CurrentDir > 0) || (dir <= 0 && CurrentDir <= 0))) return;

        CurrentDir = dir;
        if (dir > 0)//RightEye
        {
            TearObject_0.transform.position = AttachBone_3_R.position;
            TearObject_1.transform.position = AttachBone_2_R.position;
            TearObject_0.transform.localScale = new Vector3(-1, 1, 1);
            TearObject_1.transform.localScale = new Vector3(-1, 1, 1);
        }
        else//LeftEye
        {
            TearObject_0.transform.position = AttachBone_3_L.position;
            TearObject_1.transform.position = AttachBone_2_L.position;
            TearObject_0.transform.localScale = new Vector3(1, 1, 1);
            TearObject_1.transform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void SetObject(int curObject)
    {
        if (fullNative != null) { CurrenObject = curObject; fullNative.BindLocator(Weight, CurrenObject, CurrentDir, Speed); return; }
        if (nativeBorrowed)
        {
            if (!NativeAlive()) return;
            CurrenObject = curObject;
            var state = curObject < 1 ? native0 : native1;
            CurrentMaterial = state.Material; CurrentAnimator = state.Animator;
            return;
        }
        if (intialized && ((curObject < 1 && CurrenObject < 1) || (curObject >= 1 && CurrenObject >= 1))) return;

        CurrenObject = curObject;
        CurrentAnimator = (curObject < 1) ? Animator_0 : Animator_1;
        CurrentMaterial = (curObject < 1) ? TearMaterial_0 : TearMaterial_1;
        CurrentAssetHolder = (curObject < 1) ? AssetHolder0 : AssetHolder1;
        if (Weight > 0)
        {
            TearObject_0.SetActive(curObject < 1);
            TearObject_1.SetActive(curObject >= 1);
        }
    }

    public void SetWegiht(float weight)
    {
        if (fullNative != null) { Weight = weight; fullNative.BindLocator(Weight, CurrenObject, CurrentDir, Speed); return; }
        if (nativeBorrowed)
        {
            if (float.IsNaN(weight) || float.IsInfinity(weight)) throw new ArgumentOutOfRangeException(nameof(weight));
            if (!NativeAlive()) return;
            Weight = weight;
            if (weight <= 0f) { TearObject_0.SetActive(false); TearObject_1.SetActive(false); }
            return;
        }
        if (intialized && (weight <= 0 && Weight <= 0)) return;

        Weight = weight;
        if (weight <= 0)
        {
            TearObject_0.SetActive(false);
            TearObject_1.SetActive(false);
        }
        else
        {
            TearObject_0.SetActive(CurrenObject < 1);
            TearObject_1.SetActive(CurrenObject >= 1);
        }
    }

    public void SetSpeed(float speed)
    {
        if (fullNative != null) { Speed = speed; fullNative.BindLocator(Weight, CurrenObject, CurrentDir, Speed); return; }
        if (nativeBorrowed)
        {
            if (float.IsNaN(speed) || float.IsInfinity(speed)) throw new ArgumentOutOfRangeException(nameof(speed));
            if (NativeAlive()) Speed = speed;
            return;
        }
        if (speed == Speed) return;
        Speed = speed;
        Animator_0.speed = speed;
        Animator_1.speed = speed;
    }

    public void UpdateOffset()
    {
        if (UsesNativeClock) { SampleNative(); return; }
        if (Weight <= 0) return;

        var time = Mathf.Repeat(CurrentAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime,1);
        var width = (int)CurrentAssetHolder._assetTableValue["texture_width"];
        var height = (int)CurrentAssetHolder._assetTableValue["texture_height"];
        var partWidth = (int)CurrentAssetHolder._assetTableValue["texture_part_width"];
        var partHeight = (int)CurrentAssetHolder._assetTableValue["texture_part_height"];
        var offset = GetTextureOffset(time, width, height, partWidth, partHeight);
        CurrentMaterial.SetColor("_TexScrollParam", new Color(offset.x, -offset.y, 0, Weight));
    }

    private Vector2 GetTextureOffset(float time,int w,int h,int pw ,int ph)
    {
        int wCount = w / pw;
        int hCount = h / ph;
        int index = (int)(time * (wCount * hCount));
        return new Vector2((index % wCount) / (float)wCount,(index/wCount)/(float)hCount); 
    }

    
} 

