using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnimateToUnity;
using Gallop.CutIn.Cutt;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Plays the authored support-card gacha presentation in the viewer viewport, faithful to
/// GachaBGController, AlbumPage, and CutInOwnerGacha:
/// - Daytime (card00 + _001/_002) and Nighttime (card02 + _011/_012) room, blowing curtain,
///   album cover (R/SSR), 10 stacked rarity-matched pages + bookmarks, dual support photo rigs,
///   and card sparkle/aura particle effects (3d/effect/gachacard/pfb_eff_gacha_cd_001..022).
/// - Translates native stage/effect shaders via StageController.ResolveNativeShader for URP.
/// - Applies the native 180-degree render-camera child yaw and encoded FOV scaling.
/// </summary>
public sealed class SupportGachaStage : MonoBehaviour
{
    const float MinimumCutSeconds = 0.1f;
    const float ReverseStackYOffset = 0.0023f;
    const float ReturnPageTailSeconds = 0.22f;
    const float Support2ZoomOutDuration = 0.333333f;
    static readonly Vector3 Support2ZoomOutPos = new Vector3(-0.1281875f, 0.63590437f, -0.038000003f);
    static readonly Quaternion CameraChildRotation = Quaternion.Euler(0f, 180f, 0f);
    static readonly Quaternion FlippedPageLocalRotation = Quaternion.Euler(0f, 0f, 180f);

    [Serializable]
    struct SimpleCommandPayload
    {
        public string StringParam;
        public float FloatParam;
        public int IntParam;
    }

    enum PageAnimState
    {
        Default,
        Slide,
        Stay,
        Open,
        Reverse,
        Close
    }

    enum PhotoAnimState
    {
        Hidden,
        StayPage,
        ViewCamera,
        ViewCameraStay,
        ReturnPage
    }

    sealed class ParsedCommand
    {
        public int Frame;
        public string Name;
        public float FloatParam;
    }

    sealed class CutRuntime
    {
        public SupportGachaCut Cut;
        public GameObject Root;
        public CutInTimelineWorkSheet Sheet;
        public float TimelineLength;
        public int WaitTapFrame = -1;
        public float HoldDuration;
        public float ReturnTailDuration;
        public float Duration;
        public int FlashInFrame = -1;
        public readonly List<ParsedCommand> Commands = new List<ParsedCommand>();
        public readonly List<GachaPrefabTrack> EffectTracks = new List<GachaPrefabTrack>();
        public Transform CameraRig;
        public GachaClipSampler CameraSampler;
    }

    sealed class SharedActor : IDisposable
    {
        public GameObject Root;
        public GachaClipSampler Sampler;
        public GachaBackgroundMaterialClock MaterialClock;
        public bool ApplyTransform = true;

        public SharedActor(GameObject root, bool applyTransform = true)
        {
            Root = root;
            ApplyTransform = applyTransform;
            MaterialClock = new GachaBackgroundMaterialClock(root);
            var animator = root.GetComponent<Animator>();
            if (animator != null) Sampler = new GachaClipSampler(animator, root.name);
        }

        public void Evaluate(TimelineBackGroundData bg, float timelineSeconds)
        {
            if (bg == null || bg._keys == null || Root == null) return;
            var keys = bg._keys.thisList;
            int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(timelineSeconds));
            var key = index >= 0 ? keys[index] : null;
            if (key?.IsTimeAnimationLoop != true) MaterialClock?.SetTime(timelineSeconds);
            if (index < 0)
            {
                Root.SetActive(false);
                return;
            }
            var next = index + 1 < keys.Count ? keys[index + 1] : null;
            Root.SetActive(key._visible);
            if (ApplyTransform)
            {
                GachaPrefabTrack.TransformValues(
                    Root.transform,
                    key._pos, key._rot, key._scale,
                    next?._pos ?? key._pos, next?._rot ?? key._rot, next?._scale ?? key._scale,
                    key._usePosition, key._useRotation, key._useScale,
                    key, next, next?._params, timelineSeconds);
            }

            if (key._childVisibilityArray != null)
            {
                foreach (var child in key._childVisibilityArray)
                {
                    foreach (var tr in Root.GetComponentsInChildren<Transform>(true))
                        if (tr.name == child.GameObjectName) tr.gameObject.SetActive(child.IsVisible);
                }
            }

            var motion = GachaBackgroundMotion.Evaluate(keys, timelineSeconds);
            if (motion.Clip == null)
            {
                Sampler?.Clear();
            }
            else if (motion.IsTimeBound)
            {
                if (Sampler == null)
                {
                    var animator = Root.GetComponent<Animator>() ?? Root.AddComponent<Animator>();
                    Sampler = new GachaClipSampler(animator, Root.name);
                }
                Sampler.Sample(motion.Clip, motion.Seconds);
            }
        }

        public void Dispose()
        {
            MaterialClock?.Dispose();
            Sampler?.Dispose();
            if (Root) DestroyObject(Root);
            Root = null;
        }
    }

    sealed class AlbumPageSlot
    {
        public int Index;
        public int CurrentRarity;
        public int TargetRarity;
        public Transform MyTrs;
        public Transform PageAnchor;
        public Transform ReverseAnchor;
        public GameObject PageIns;
        public GameObject BookmarkIns;
        public PageAnimState State;
        public int StartFrame;
        public int DurationFrames;
        public Vector3 StartLocalPos;
        public Vector3 TargetLocalPos;
    }

    sealed class SupportPhotoActor : IDisposable
    {
        public SharedActor Actor;
        public Transform Trs;
        public Transform Joint00;
        public Renderer PhotoRenderer;
        public GameObject FrameObj;
        public readonly List<Material> PhotoMaterials = new List<Material>();

        public void BindTexture(Texture2D texture)
        {
            if (!PhotoRenderer || !texture) return;
            foreach (var mat in PhotoMaterials)
            {
                if (!mat) continue;
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", texture);
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
            }
        }

        public void SetFrameVisible(bool visible)
        {
            if (FrameObj) FrameObj.SetActive(visible);
        }

        public void Dispose()
        {
            Actor?.Dispose();
            Actor = null;
            PhotoMaterials.Clear();
        }
    }

    sealed class CardEffectInstance : IDisposable
    {
        public int Id;
        public GameObject Root;
        public ParticleSystem[] Particles;
        public bool Active;
        public bool Loop;
        public float Elapsed;

        public void Start(Transform parent)
        {
            if (!Root) return;
            if (parent && Root.transform.parent != parent)
                Root.transform.SetParent(parent, false);
            Root.transform.localPosition = Vector3.zero;
            Root.transform.localRotation = Quaternion.identity;
            Root.transform.localScale = Vector3.one;
            Root.SetActive(true);
            Active = true;
            Elapsed = 0f;
            foreach (var ps in Particles)
            {
                var main = ps.main;
                if (Loop) main.loop = true;
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Simulate(0.0001f, true, true, false);
            }
        }

        public void Step(float dt)
        {
            if (!Active || !Root || dt <= 0f) return;
            Elapsed += dt;
            foreach (var ps in Particles)
                if (ps.transform.parent == null || ps.transform.parent.GetComponentInParent<ParticleSystem>() == null)
                    ps.Simulate(dt, true, false, false);
        }

        public void Clear()
        {
            Active = false;
            if (!Root) return;
            foreach (var ps in Particles)
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Root.SetActive(false);
        }

        public void Dispose()
        {
            if (Root) DestroyObject(Root);
            Root = null;
        }
    }

    public static SupportGachaStage Active { get; private set; }

    readonly List<CutRuntime> runtimes = new List<CutRuntime>();
    readonly List<UmaDatabaseEntry> loadedEntries = new List<UmaDatabaseEntry>();
    readonly Dictionary<int, Texture2D> cardTextures = new Dictionary<int, Texture2D>();
    readonly List<Material> instancedMaterials = new List<Material>();
    readonly List<string> warnings = new List<string>();
    readonly List<(CameraOrbit controller, bool enabled)> savedOrbits = new List<(CameraOrbit, bool)>();
    readonly Dictionary<int, CardEffectInstance> cardEffects = new Dictionary<int, CardEffectInstance>();

    SupportGachaPreviewRequest request;
    UmaViewerMain cachedMain;
    GameObject stageRoot;
    SharedActor roomActor;
    SharedActor curtainActor;
    SharedActor albumActor;
    Transform albumRoot;
    Transform animationLocator;
    readonly List<AlbumPageSlot> pageSlots = new List<AlbumPageSlot>();
    SupportPhotoActor support1;
    SupportPhotoActor support2;
    Vector3 supportCameraTargetPos;

    PhotoAnimState support2State;
    int support2StartFrame;
    int support2DurationFrames;
    float returnStartLocalSeconds;
    int support2ZoomOutState; // 0 = None, 1 = Start, 2 = End
    float support2ZoomOutElapsed;
    Vector3 support2ZoomStartPos;

    PhotoSession cameraState;
    CameraClearFlags savedClearFlags;
    Color savedBackgroundColor;
    float savedNearClip;
    float savedFarClip;
    bool hasSavedCameraExtras;

    GachaAudioTrack gachaAudio;
    AnLocalAssets cardAssets;
    Camera mainCamera;
    GameObject hiddenContainer;
    bool containerWasActive;
    float defaultFov = 60f;
    Vector3 keptScale = Vector3.one;
    float time;
    float duration;
    int cutIndex = -1;
    float cutStart;
    int lastDispatchedFrame = -1;
    float lastCutTimelineSeconds;
    bool playing, paused, complete;
    int loadToken;

    public SupportGachaPreviewRequest Request => request;
    public IReadOnlyList<SupportGachaCut> Cuts =>
        runtimes.Select(runtime => runtime.Cut).ToArray();
    public IReadOnlyList<string> Warnings => warnings;
    public string LastError { get; private set; }
    public string Status { get; private set; }
    public bool IsPlaying => playing && !paused && !complete;
    public bool IsPaused => paused;
    public bool IsComplete => complete;
    public float Time => time;
    public float Duration => duration;
    public SupportGachaPhase? CurrentPhase =>
        cutIndex >= 0 && cutIndex < runtimes.Count ? runtimes[cutIndex].Cut.Phase : (SupportGachaPhase?)null;
    public SupportGachaCard ActiveFlashCard { get; private set; }
    public bool IsResultReady { get; private set; }
    public bool CanSkip =>
        playing && !complete && cutIndex >= 0 && cutIndex < runtimes.Count
        && runtimes[cutIndex].Cut.Phase != SupportGachaPhase.Close
        && runtimes[cutIndex].Cut.Phase != SupportGachaPhase.Result;

    public event Action Completed;

    /// <summary>Builds and starts a presentation. Returns false and keeps LastError on failure.</summary>
    public bool Play(SupportGachaPreviewRequest preview)
    {
        if (preview == null) throw new ArgumentNullException(nameof(preview));
        Stop();
        Active = this;
        request = preview;
        LastError = null;
        Status = "Loading support gacha...";
        try
        {
            Build(preview);
            Status = null;
            return true;
        }
        catch (Exception exception)
        {
            LastError = exception.Message;
            Status = "Support gacha failed: " + exception.Message;
            Debug.LogWarning("[SupportGacha] " + exception);
            Stop();
            LastError = exception.Message;
            Status = "Support gacha failed: " + exception.Message;
            return false;
        }
    }

    public void Pause()
    {
        if (!playing || complete) return;
        paused = true;
        gachaAudio?.SetPlaybackState(false, 1f);
    }

    public void Resume()
    {
        if (!playing || complete) return;
        paused = false;
        gachaAudio?.SetPlaybackState(true, 1f);
    }

    public void Restart()
    {
        if (request == null) return;
        Play(request);
    }

    public void SkipToResult()
    {
        if (!playing || complete || runtimes.Count == 0) return;
        int targetIndex = -1;
        for (int i = 0; i < runtimes.Count; i++)
        {
            if (runtimes[i].Cut.Phase == SupportGachaPhase.Close)
            {
                targetIndex = i;
                break;
            }
        }
        if (targetIndex < 0)
            targetIndex = runtimes.Count - 1;
        if (cutIndex >= targetIndex) return;

        // Upgrade any disguised step-up pages before jumping to album close.
        for (int i = 0; i < pageSlots.Count; i++)
            if (pageSlots[i].TargetRarity > pageSlots[i].CurrentRarity)
                SetSlotRarity(pageSlots[i], pageSlots[i].TargetRarity);

        paused = false;
        ActiveFlashCard = null;
        support2ZoomOutState = 0;
        time = StartOf(targetIndex);
        EnterCut(targetIndex);
        EvaluateCut(targetIndex, 0f, 0f);
        ApplyCamera(runtimes[targetIndex], lastCutTimelineSeconds);
        gachaAudio?.Evaluate(time, true, 1f, true);
    }

    public void Stop()
    {
        loadToken++;
        playing = false;
        paused = false;
        complete = false;
        ActiveFlashCard = null;
        IsResultReady = false;
        support2ZoomOutState = 0;
        support2ZoomOutElapsed = 0f;
        time = 0f;
        cutStart = 0f;
        cutIndex = -1;
        lastDispatchedFrame = -1;
        Status = null;

        foreach (var fx in cardEffects.Values) fx.Dispose();
        cardEffects.Clear();

        foreach (var runtime in runtimes)
        {
            foreach (var track in runtime.EffectTracks)
            {
                try { track.Dispose(); } catch (Exception exception) { Debug.LogWarning("[SupportGacha] " + exception.Message); }
            }
            runtime.EffectTracks.Clear();
            runtime.CameraSampler?.Dispose();
            runtime.CameraSampler = null;
            if (runtime.Root) DestroyObject(runtime.Root);
        }
        runtimes.Clear();

        support1?.Dispose();
        support1 = null;
        support2?.Dispose();
        support2 = null;
        pageSlots.Clear();
        albumActor?.Dispose();
        albumActor = null;
        curtainActor?.Dispose();
        curtainActor = null;
        roomActor?.Dispose();
        roomActor = null;
        albumRoot = null;
        animationLocator = null;

        foreach (var mat in instancedMaterials)
            if (mat) DestroyMaterial(mat);
        instancedMaterials.Clear();

        gachaAudio?.Dispose();
        gachaAudio = null;
        cardAssets?.Dispose();
        cardAssets = null;

        if (hiddenContainer)
        {
            hiddenContainer.SetActive(containerWasActive);
            hiddenContainer = null;
        }
        if (hasSavedCameraExtras && mainCamera)
        {
            mainCamera.clearFlags = savedClearFlags;
            mainCamera.backgroundColor = savedBackgroundColor;
            mainCamera.nearClipPlane = savedNearClip;
            mainCamera.farClipPlane = savedFarClip;
            hasSavedCameraExtras = false;
        }
        if (cameraState != null)
        {
            cameraState.Restore();
            cameraState = null;
        }
        foreach (var saved in savedOrbits)
            if (saved.controller) saved.controller.enabled = saved.enabled;
        savedOrbits.Clear();

        if (stageRoot)
        {
            DestroyObject(stageRoot);
            stageRoot = null;
        }
        for (int i = 0; i < loadedEntries.Count; i++)
            if (loadedEntries[i] != null) UmaAssetManager.UnloadAssetBundle(loadedEntries[i], false);
        loadedEntries.Clear();
        cardTextures.Clear();
        warnings.Clear();
        request = null;
        cachedMain = null;
        if (ReferenceEquals(Active, this)) Active = null;
    }

    void OnDestroy() => Stop();

    void Update()
    {
        if (!playing || runtimes.Count == 0) return;
        if (paused || complete) return;

        float dt = UnityEngine.Time.deltaTime;
        // Allow tapping/clicking the 3D viewport during a card showcase hold to advance immediately like in-game.
        if (cutIndex >= 0 && cutIndex < runtimes.Count && Input.GetMouseButtonDown(0) && !IsPointerOverUi())
        {
            var activeRuntime = runtimes[cutIndex];
            if (activeRuntime.HoldDuration > 0f && activeRuntime.WaitTapFrame >= 0)
            {
                float holdStart = cutStart + GachaTimelineMath.Seconds(activeRuntime.WaitTapFrame);
                float holdEnd = holdStart + activeRuntime.HoldDuration;
                if (time >= holdStart && time < holdEnd)
                    time = holdEnd;
            }
        }

        time += dt;
        if (time >= duration)
        {
            time = duration;
            int last = runtimes.Count - 1;
            if (cutIndex != last) EnterCut(last);
            EvaluateCut(last, runtimes[last].Duration, dt);
            ApplyCamera(runtimes[last], lastCutTimelineSeconds);
            gachaAudio?.Evaluate(time, false, 1f, false);
            gachaAudio?.Complete();
            complete = true;
            Status = "Presentation complete.";
            Completed?.Invoke();
            return;
        }

        int next = FindCut(time);
        while (cutIndex < next)
            EnterCut(cutIndex + 1);

        EvaluateCut(cutIndex, time - cutStart, dt);
        ApplyCamera(runtimes[cutIndex], lastCutTimelineSeconds);
        gachaAudio?.Evaluate(time, true, 1f, false);
    }

    static bool IsPointerOverUi()
        => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    void Build(SupportGachaPreviewRequest preview)
    {
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null || main.AbList.Count == 0)
            throw new InvalidOperationException("The asset list is not loaded.");
        if (Camera.main == null)
            throw new InvalidOperationException("No main camera is available.");

        cachedMain = main;
        var cuts = SupportGachaSequence.Build(preview);
        foreach (var cut in cuts)
            if (!main.AbList.TryGetValue(cut.AssetKey, out _))
                throw new InvalidOperationException("Missing support cut-in: " + cut.AssetKey);

        mainCamera = Camera.main;
        defaultFov = mainCamera.fieldOfView;
        keptScale = Vector3.one;
        stageRoot = new GameObject("Support gacha stage root");
        stageRoot.transform.SetParent(transform, false);

        cameraState = new PhotoSession(mainCamera, UmaViewerUI.Instance ? UmaViewerUI.Instance.CameraSettings : null);
        cameraState.Begin();
        savedClearFlags = mainCamera.clearFlags;
        savedBackgroundColor = mainCamera.backgroundColor;
        savedNearClip = mainCamera.nearClipPlane;
        savedFarClip = mainCamera.farClipPlane;
        hasSavedCameraExtras = true;

        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = preview.IsNight
            ? new Color(0.05f, 0.07f, 0.13f, 1f)
            : new Color(0.55f, 0.72f, 0.92f, 1f);
        mainCamera.nearClipPlane = 0.05f;
        mainCamera.farClipPlane = 200f;

        foreach (var orbit in FindObjectsOfType<CameraOrbit>(true))
        {
            savedOrbits.Add((orbit, orbit.enabled));
            orbit.enabled = false;
        }

        var builder = UmaViewerBuilder.Instance;
        if (builder != null && builder.CurrentUMAContainer != null)
        {
            hiddenContainer = builder.CurrentUMAContainer.gameObject;
            containerWasActive = hiddenContainer.activeSelf;
            hiddenContainer.SetActive(false);
        }

        LoadCardTextures(preview, main);
        BuildSharedStage(preview, main);

        float cursor = 0f;
        foreach (var cut in cuts)
        {
            var runtime = LoadCut(cut, main);
            runtimes.Add(runtime);
            cursor += runtime.Duration;
        }
        duration = Mathf.Max(MinimumCutSeconds, cursor);

        var bank = ResolveEntry(main, SupportGachaSfx.Bank);
        if (bank != null)
        {
            var bankAssets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal)
            {
                { bank.Name, bank }
            };
            gachaAudio = new GachaAudioTrack(transform, bankAssets, message => warnings.Add(message));
            cursor = 0f;
            for (int i = 0; i < runtimes.Count; i++)
            {
                var runtime = runtimes[i];
                var sounds = BuildCutSounds(runtime, preview);
                if (sounds.Count > 0)
                    gachaAudio.PrepareCut(i, cursor, 0, runtime.Duration, sounds, 0, 0);
                cursor += runtime.Duration;
            }
            gachaAudio.Evaluate(0f, true, 1f, true);
        }
        else warnings.Add("The gacha SFX bank is not installed: " + SupportGachaSfx.Bank);

        time = 0f;
        cutStart = 0f;
        cutIndex = -1;
        playing = true;
        paused = false;
        complete = false;
        for (int i = 0; i < runtimes.Count; i++)
            runtimes[i].Root.SetActive(false);

        EnterCut(0);
        EvaluateCut(0, 0f, 0f);
        ApplyCamera(runtimes[0], lastCutTimelineSeconds);
    }

    void BuildSharedStage(SupportGachaPreviewRequest preview, UmaViewerMain main)
    {
        var roomGo = InstantiateBundlePrefab(main, SupportGachaSequence.EnvironmentPrefabKey(preview.Sky), stageRoot.transform);
        roomActor = new SharedActor(roomGo);

        var curtainGo = InstantiateBundlePrefab(main, SupportGachaSequence.CurtainPrefabKey(preview.Sky), stageRoot.transform);
        curtainActor = new SharedActor(curtainGo);

        bool ssrAlbum = !preview.StepUp && SupportGachaSequence.MaxRarity(preview.Results) >= 3;
        var albumGo = InstantiateBundlePrefab(main, SupportGachaSequence.AlbumPrefabKey(preview.Sky, ssrAlbum), stageRoot.transform);
        albumActor = new SharedActor(albumGo);
        albumRoot = FindChild(albumGo.transform, "Root") ?? albumGo.transform;
        animationLocator = FindChild(albumRoot, "animation_locator") ?? FindChild(albumGo.transform, "animation_locator") ?? albumRoot;

        pageSlots.Clear();
        for (int i = 0; i < SupportGachaSequence.AlbumPageCount; i++)
        {
            var pageAnchor = FindChild(albumRoot, "page" + (i + 1).ToString("D2")) ?? albumRoot;
            var reverseAnchor = FindChild(albumRoot, "page" + (SupportGachaSequence.AlbumPageCount - i).ToString("D2")) ?? pageAnchor;

            var slotGo = new GameObject("AlbumPage" + (i + 1).ToString("D2"));
            slotGo.transform.SetParent(albumRoot, false);
            slotGo.transform.localPosition = new Vector3(0f, pageAnchor.localPosition.y, 0f);
            slotGo.transform.localRotation = Quaternion.identity;
            slotGo.transform.localScale = Vector3.one;

            int initialRarity = 1;
            int targetRarity = 1;
            GameObject pageIns;
            GameObject bookmarkIns = null;
            if (i < preview.DrawCount)
            {
                targetRarity = preview.Results[i].Rarity;
                initialRarity = preview.StepUp && targetRarity >= 2 ? 1 : targetRarity;
                pageIns = InstantiateBundlePrefab(main, SupportGachaSequence.PagePrefabKey(preview.Sky, initialRarity, blank: false), slotGo.transform);
                var bookmarkNode = FindChild(pageIns.transform, "bookmark" + (i + 1).ToString("D2"));
                if (bookmarkNode != null)
                    bookmarkIns = InstantiateBundlePrefab(main, SupportGachaSequence.BookmarkPrefabKey(preview.Sky, initialRarity), bookmarkNode);
            }
            else
            {
                pageIns = InstantiateBundlePrefab(main, SupportGachaSequence.PagePrefabKey(preview.Sky, 1, blank: true), slotGo.transform);
            }

            pageSlots.Add(new AlbumPageSlot
            {
                Index = i,
                CurrentRarity = initialRarity,
                TargetRarity = targetRarity,
                MyTrs = slotGo.transform,
                PageAnchor = pageAnchor,
                ReverseAnchor = reverseAnchor,
                PageIns = pageIns,
                BookmarkIns = bookmarkIns,
                State = PageAnimState.Default
            });
        }

        // GachaBGController.InitAlbum 0x31F8690: _supportCameraTargetPos is page01.localPosition inside _albumRoot.
        supportCameraTargetPos = pageSlots.Count > 0 ? pageSlots[0].PageAnchor.localPosition : Vector3.zero;
        support1 = CreatePhotoActor(main, preview.Sky, "SupportPhoto1");
        support2 = CreatePhotoActor(main, preview.Sky, "SupportPhoto2");
        support1.Actor.Root.SetActive(false);
        support2.Actor.Root.SetActive(false);
    }

    SupportPhotoActor CreatePhotoActor(UmaViewerMain main, SupportGachaSky sky, string objectName)
    {
        var go = InstantiateBundlePrefab(main, SupportGachaSequence.PhotoPrefabKey(sky), albumRoot);
        go.name = objectName;
        var photoTr = FindChild(go.transform, "photo_mesh/photo");
        var frameTr = FindChild(go.transform, "photo_mesh/frame");
        var joint00 = FindChild(go.transform, "Root/joint00") ?? FindChild(go.transform, "joint00") ?? go.transform;
        var photoRenderer = photoTr ? photoTr.GetComponent<Renderer>() : null;

        // GachaBGController.InitSupport 0x31FA2B0 sets CutInBgModel.IsSetTransform = false (0xF9)
        // on support1/support2 so timeline _bgList keys only drive visibility and clip sampling.
        var actor = new SupportPhotoActor
        {
            Actor = new SharedActor(go, applyTransform: false),
            Trs = go.transform,
            Joint00 = joint00,
            PhotoRenderer = photoRenderer,
            FrameObj = frameTr ? frameTr.gameObject : null
        };
        if (photoRenderer)
        {
            var mats = photoRenderer.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (!mats[i]) continue;
                var clone = new Material(mats[i]);
                instancedMaterials.Add(clone);
                mats[i] = clone;
                actor.PhotoMaterials.Add(clone);
            }
            photoRenderer.sharedMaterials = mats;
        }
        return actor;
    }

    GameObject InstantiateBundlePrefab(UmaViewerMain main, string key, Transform parent)
    {
        var entry = ResolveEntry(main, key)
            ?? throw new InvalidOperationException("Missing support gacha prefab: " + key);
        TrackEntry(main, entry);
        var bundle = UmaAssetManager.LoadAssetBundle(entry);
        string leaf = key.Substring(key.LastIndexOf('/') + 1);
        var prefab = bundle.LoadAsset<GameObject>(leaf)
            ?? bundle.LoadAllAssets<GameObject>().FirstOrDefault(g => g != null && g.name == leaf)
            ?? bundle.LoadAllAssets<GameObject>().FirstOrDefault();
        if (!prefab) throw new InvalidOperationException("No GameObject in support bundle: " + key);

        var instance = Instantiate(prefab, parent, false);
        instance.name = prefab.name;
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;
        TranslateMaterials(instance);
        return instance;
    }

    void TranslateMaterials(GameObject root)
    {
        if (!root) return;
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var shared = renderer.sharedMaterials;
            if (shared == null || shared.Length == 0) continue;
            bool changed = false;
            var updated = new Material[shared.Length];
            for (int i = 0; i < shared.Length; i++)
            {
                var src = shared[i];
                if (!src || !src.shader)
                {
                    updated[i] = src;
                    continue;
                }
                string shaderName = src.shader.name ?? string.Empty;
                if (shaderName.StartsWith("Gallop/", StringComparison.Ordinal) ||
                    shaderName.StartsWith("Cygames/", StringComparison.Ordinal))
                {
                    try
                    {
                        var resolved = Gallop.Live.StageController.ResolveNativeShader(src.shader);
                        if (resolved != null)
                        {
                            var clone = new Material(src);
                            int queue = clone.renderQueue;
                            clone.shader = resolved;
                            clone.renderQueue = queue;
                            instancedMaterials.Add(clone);
                            updated[i] = clone;
                            changed = true;
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        warnings.Add("Shader fallback on " + src.name + " (" + shaderName + "): " + ex.Message);
                    }
                }
                updated[i] = src;
            }
            if (changed) renderer.sharedMaterials = updated;
        }
    }

    CutRuntime LoadCut(SupportGachaCut cut, UmaViewerMain main)
    {
        var entry = ResolveEntry(main, cut.AssetKey)
            ?? throw new InvalidOperationException("Missing support cut-in: " + cut.AssetKey);
        TrackEntry(main, entry);
        var data = LoadCutData(entry);
        if (data == null) throw new InvalidOperationException("No native cut-in data in " + cut.AssetKey);

        var runtime = new CutRuntime
        {
            Cut = cut,
            Root = new GameObject(cut.Phase + " " + cut.AssetKey.Substring(cut.AssetKey.LastIndexOf('/') + 1))
        };
        runtime.Root.transform.SetParent(stageRoot.transform, false);
        runtime.Sheet = data._worksheetList?.FirstOrDefault(sheet => sheet != null && sheet._enableAtRuntime)
            ?? data._worksheetList?.FirstOrDefault(sheet => sheet != null);
        if (runtime.Sheet == null)
            throw new InvalidOperationException("Support cut-in has no worksheet: " + cut.AssetKey);

        float authored = Mathf.Max(data._timeLength, 0f);
        float keyed = AuthoredLength(runtime.Sheet);
        runtime.TimelineLength = Mathf.Max(MinimumCutSeconds, Mathf.Max(authored, keyed));

        ParseCutEvents(runtime);
        if (cut.Phase == SupportGachaPhase.Page1 || cut.Phase == SupportGachaPhase.Page2)
        {
            if (runtime.WaitTapFrame >= 0)
            {
                runtime.HoldDuration = cut.PageRarity >= 3 ? 0.85f : 0.55f;
                runtime.ReturnTailDuration = ReturnPageTailSeconds;
            }
        }
        else if (cut.Phase == SupportGachaPhase.Result)
        {
            runtime.TimelineLength = Mathf.Max(runtime.TimelineLength, 1.25f);
        }
        runtime.Duration = runtime.TimelineLength + runtime.HoldDuration + runtime.ReturnTailDuration;

        if (runtime.Sheet._effectList != null)
        {
            foreach (var effect in runtime.Sheet._effectList)
            {
                if (effect?._keys?._prefab == null) continue;
                var track = new GachaPrefabTrack(effect, runtime.Root.transform, null);
                TranslateMaterials(track.Root);
                runtime.EffectTracks.Add(track);
            }
        }

        BuildCamera(runtime);
        return runtime;
    }

    static void ParseCutEvents(CutRuntime runtime)
    {
        if (runtime.Sheet._eventKeys?.thisList == null) return;
        foreach (var key in runtime.Sheet._eventKeys.thisList)
        {
            if (key?.eventList == null) continue;
            foreach (var ev in key.eventList)
            {
                if (ev == null) continue;
                if (ev.eventId == 7 && runtime.WaitTapFrame < 0)
                {
                    runtime.WaitTapFrame = key._frame;
                }
                else if (ev.eventId == 99 && !string.IsNullOrEmpty(ev.serializedParamter))
                {
                    var payload = JsonUtility.FromJson<SimpleCommandPayload>(ev.serializedParamter);
                    if (string.IsNullOrEmpty(payload.StringParam)) continue;
                    runtime.Commands.Add(new ParsedCommand
                    {
                        Frame = key._frame,
                        Name = payload.StringParam,
                        FloatParam = payload.FloatParam
                    });
                    if (payload.StringParam == "SupportCardFlashIn" && runtime.FlashInFrame < 0)
                        runtime.FlashInFrame = key._frame;
                }
            }
        }
        runtime.Commands.Sort((a, b) => a.Frame.CompareTo(b.Frame));
    }

    void EnterCut(int nextIndex)
    {
        if (nextIndex < 0 || nextIndex >= runtimes.Count) return;
        if (cutIndex >= 0 && cutIndex < runtimes.Count)
            runtimes[cutIndex].Root.SetActive(false);

        ClearAllCardEffects();
        ActiveFlashCard = null;
        support2ZoomOutState = 0;
        support2ZoomOutElapsed = 0f;
        cutIndex = nextIndex;
        cutStart = StartOf(nextIndex);
        lastDispatchedFrame = -1;
        returnStartLocalSeconds = -1f;

        var runtime = runtimes[cutIndex];
        runtime.Root.SetActive(true);
        var cut = runtime.Cut;

        if (cut.Phase == SupportGachaPhase.Start)
        {
            IsResultReady = false;
            foreach (var slot in pageSlots)
            {
                slot.State = PageAnimState.Default;
                if (slot.BookmarkIns) slot.BookmarkIns.SetActive(true);
                slot.MyTrs.gameObject.SetActive(true);
            }
            support1.Actor.Root.SetActive(false);
            support2.Actor.Root.SetActive(false);
            support2State = PhotoAnimState.Hidden;
        }
        else if (cut.Phase == SupportGachaPhase.More)
        {
            int order = cut.ResultIndex;
            int targetSlot = Mathf.Clamp(order, 0, pageSlots.Count - 1);
            pageSlots[targetSlot].TargetRarity = cut.PageRarity;
            if (order >= SupportGachaSequence.AlbumPageCount)
                SetSlotRarity(pageSlots[targetSlot], 1);

            for (int i = 0; i < pageSlots.Count; i++)
            {
                var slot = pageSlots[i];
                slot.MyTrs.gameObject.SetActive(true);
                if (order == 0)
                {
                    slot.State = PageAnimState.Stay;
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(true);
                }
                else if (i < order)
                {
                    slot.State = i < order - 1 ? PageAnimState.Reverse : PageAnimState.Stay;
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(i >= order - 1);
                }
                else
                {
                    slot.State = PageAnimState.Stay;
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(true);
                }
            }

            if (order > 0)
            {
                BindCardToPhoto(support1, order - 1);
                support1.SetFrameVisible(true);
                support1.Actor.Root.SetActive(true);
            }
            else support1.Actor.Root.SetActive(false);

            support2.Actor.Root.SetActive(false);
            support2State = PhotoAnimState.Hidden;
        }
        else if (cut.Phase == SupportGachaPhase.Page1)
        {
            foreach (var slot in pageSlots)
            {
                slot.State = request != null && request.StepUp && cut.PageRarity >= 2
                    ? PageAnimState.Stay
                    : PageAnimState.Default;
                if (slot.BookmarkIns) slot.BookmarkIns.SetActive(true);
                slot.MyTrs.gameObject.SetActive(true);
            }
            BindCardToPhoto(support2, cut.ResultIndex);
            support2.SetFrameVisible(true);
            support2.Actor.Root.SetActive(true);
            support1.Actor.Root.SetActive(false);
            support2State = PhotoAnimState.StayPage;
        }
        else if (cut.Phase == SupportGachaPhase.Page2)
        {
            int order = cut.ResultIndex;
            int flippingSlot = Mathf.Clamp(order - 1, 0, pageSlots.Count - 1);

            // For an 11-pull's 11th card (order == 10), update the 10th slot's rarity page if needed.
            if (order >= SupportGachaSequence.AlbumPageCount && request != null && order < request.DrawCount)
                EnsureLastSlotRarity(request.Results[order].Rarity);

            for (int i = 0; i < pageSlots.Count; i++)
            {
                var slot = pageSlots[i];
                slot.MyTrs.gameObject.SetActive(true);
                if (i < flippingSlot)
                {
                    slot.State = PageAnimState.Reverse;
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(false);
                }
                else
                {
                    slot.State = PageAnimState.Stay;
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(true);
                }
            }

            BindCardToPhoto(support1, order - 1);
            support1.SetFrameVisible(true);
            support1.Actor.Root.SetActive(true);

            BindCardToPhoto(support2, order);
            support2.SetFrameVisible(true);
            support2.Actor.Root.SetActive(true);
            support2State = PhotoAnimState.StayPage;
        }
        else if (cut.Phase == SupportGachaPhase.Close)
        {
            int openedCount = request != null ? Mathf.Clamp(request.DrawCount - 1, 0, pageSlots.Count - 1) : 0;
            for (int i = 0; i < pageSlots.Count; i++)
            {
                var slot = pageSlots[i];
                slot.MyTrs.gameObject.SetActive(true);
                slot.State = i < openedCount ? PageAnimState.Reverse : PageAnimState.Stay;
                if (slot.BookmarkIns) slot.BookmarkIns.SetActive(i >= openedCount);
            }
            if (request != null && request.DrawCount > 0)
            {
                BindCardToPhoto(support1, request.DrawCount - 1);
                support1.SetFrameVisible(true);
                support1.Actor.Root.SetActive(true);
            }
            support2.Actor.Root.SetActive(false);
            support2State = PhotoAnimState.Hidden;
        }
        else if (cut.Phase == SupportGachaPhase.Result)
        {
            // Closed album resting on desk: keep pages tucked inside closed cover.
            foreach (var slot in pageSlots)
                slot.MyTrs.gameObject.SetActive(false);
            support1.Actor.Root.SetActive(false);
            support2.Actor.Root.SetActive(false);
            support2State = PhotoAnimState.Hidden;
            IsResultReady = true;
        }
    }

    void EnsureLastSlotRarity(int rarity)
    {
        if (pageSlots.Count == 0) return;
        SetSlotRarity(pageSlots[pageSlots.Count - 1], rarity);
    }

    void SetSlotRarity(AlbumPageSlot slot, int rarity)
    {
        if (cachedMain == null || request == null || slot == null) return;
        bool bookmarkWasActive = slot.BookmarkIns == null || slot.BookmarkIns.activeSelf;
        if (slot.PageIns) DestroyObject(slot.PageIns);
        slot.BookmarkIns = null;
        slot.CurrentRarity = rarity;
        slot.PageIns = InstantiateBundlePrefab(cachedMain, SupportGachaSequence.PagePrefabKey(request.Sky, rarity, blank: false), slot.MyTrs);
        var bookmarkNode = FindChild(slot.PageIns.transform, "bookmark" + (slot.Index + 1).ToString("D2"));
        if (bookmarkNode != null)
        {
            slot.BookmarkIns = InstantiateBundlePrefab(cachedMain, SupportGachaSequence.BookmarkPrefabKey(request.Sky, rarity), bookmarkNode);
            slot.BookmarkIns.SetActive(bookmarkWasActive);
        }
    }

    void BindCardToPhoto(SupportPhotoActor actor, int cardIndex)
    {
        if (actor == null || request == null || cardIndex < 0 || cardIndex >= request.Results.Count) return;
        var card = request.Results[cardIndex];
        if (cardTextures.TryGetValue(card.Id, out var tex) && tex)
            actor.BindTexture(tex);
    }

    void EvaluateCut(int index, float localSeconds, float dt)
    {
        if (index < 0 || index >= runtimes.Count) return;
        var runtime = runtimes[index];
        float clampedLocal = Mathf.Clamp(localSeconds, 0f, runtime.Duration);

        float timelineSeconds = MapLocalToTimelineSeconds(runtime, clampedLocal);
        lastCutTimelineSeconds = timelineSeconds;
        int curFrame = GachaTimelineMath.Frame(timelineSeconds);

        // Dispatch timeline SimpleCommands up to curFrame.
        if (curFrame > lastDispatchedFrame)
        {
            for (int i = 0; i < runtime.Commands.Count; i++)
            {
                var cmd = runtime.Commands[i];
                if (cmd.Frame > lastDispatchedFrame && cmd.Frame <= curFrame)
                    ExecuteCommand(runtime, cmd, clampedLocal);
            }
            lastDispatchedFrame = curFrame;
        }

        // Evaluate shared stage actors from this cut's _bgList.
        EvaluateSharedBackgrounds(runtime.Sheet, timelineSeconds);

        // Update album pages + support1/support2 late transforms (matching GachaBGController.AlterLateUpdate).
        UpdateAlbumPages(curFrame);
        UpdateSupportPhotos(runtime.Cut, curFrame, clampedLocal, dt);

        // Step active card effects and cut-owned effect tracks.
        foreach (var fx in cardEffects.Values)
            if (fx.Active) fx.Step(dt);
        foreach (var track in runtime.EffectTracks)
            track.Evaluate(timelineSeconds);

        // Sample camera clip.
        if (runtime.CameraSampler != null && runtime.Sheet._cameraMotionKeys?.thisList != null)
        {
            var key = GachaTimelineMath.Current(runtime.Sheet._cameraMotionKeys.thisList, curFrame);
            if (key?._clip != null)
            {
                float motion = GachaTimelineMath.MotionTime(timelineSeconds, key._frame, key._motionHeadTime,
                    key._playSpeed, null, null, null, key._clip.length, key._loop);
                runtime.CameraSampler.Sample(key._clip, motion);
                var scale = runtime.CameraRig.localScale;
                if (scale.y <= 0.0001f)
                    keptScale = scale;
            }
        }
    }

    static float MapLocalToTimelineSeconds(CutRuntime runtime, float localSeconds)
    {
        if (runtime.HoldDuration <= 0f || runtime.WaitTapFrame < 0)
            return Mathf.Clamp(localSeconds, 0f, runtime.TimelineLength);

        float tapSeconds = GachaTimelineMath.Seconds(runtime.WaitTapFrame);
        if (localSeconds <= tapSeconds)
            return localSeconds;
        if (localSeconds <= tapSeconds + runtime.HoldDuration)
            return tapSeconds;

        float afterHold = localSeconds - runtime.HoldDuration;
        return Mathf.Clamp(afterHold, tapSeconds, runtime.TimelineLength);
    }

    void ExecuteCommand(CutRuntime runtime, ParsedCommand cmd, float localSeconds)
    {
        int durationFrames = Mathf.Max(1, Mathf.RoundToInt(cmd.FloatParam));
        switch (cmd.Name)
        {
            case "AlbumStartSlide":
                foreach (var slot in pageSlots)
                {
                    slot.State = PageAnimState.Slide;
                    slot.StartFrame = cmd.Frame;
                    slot.DurationFrames = durationFrames;
                    slot.StartLocalPos = slot.MyTrs.localPosition;
                    slot.TargetLocalPos = slot.PageAnchor.localPosition;
                }
                break;

            case "AlbumStartPageOpen":
                {
                    int flippingSlot = Mathf.Clamp(runtime.Cut.ResultIndex - 1, 0, pageSlots.Count - 1);
                    var slot = pageSlots[flippingSlot];
                    slot.State = PageAnimState.Open;
                    slot.StartFrame = cmd.Frame;
                    slot.DurationFrames = durationFrames;
                    slot.StartLocalPos = slot.PageAnchor.localPosition;
                    slot.TargetLocalPos = new Vector3(
                        -slot.PageAnchor.localPosition.x,
                        slot.ReverseAnchor.localPosition.y + ReverseStackYOffset,
                        slot.PageAnchor.localPosition.z);
                    if (slot.BookmarkIns) slot.BookmarkIns.SetActive(false);
                }
                break;

            case "AlbumStartClose":
                {
                    int openedCount = request != null ? Mathf.Clamp(request.DrawCount - 1, 0, pageSlots.Count - 1) : 0;
                    for (int i = 0; i < pageSlots.Count; i++)
                    {
                        var slot = pageSlots[i];
                        if (i < openedCount)
                        {
                            slot.State = PageAnimState.Close;
                            slot.StartFrame = cmd.Frame;
                            slot.DurationFrames = durationFrames;
                            slot.StartLocalPos = new Vector3(
                                -slot.PageAnchor.localPosition.x,
                                slot.ReverseAnchor.localPosition.y + ReverseStackYOffset,
                                slot.PageAnchor.localPosition.z);
                            slot.TargetLocalPos = slot.PageAnchor.localPosition;
                        }
                        else
                        {
                            slot.State = PageAnimState.Default;
                        }
                    }
                }
                break;

            case "PhotoStartViewCamera":
                support2State = PhotoAnimState.ViewCamera;
                support2StartFrame = cmd.Frame;
                support2DurationFrames = durationFrames;
                if (pageSlots.Count > 0)
                    supportCameraTargetPos = pageSlots[0].PageAnchor.localPosition;
                break;

            case "PhotoStartReturenPage":
                support2State = PhotoAnimState.ReturnPage;
                returnStartLocalSeconds = localSeconds;
                support2ZoomOutState = 0;
                break;

            case "PhotoFrameOff":
                support2?.SetFrameVisible(false);
                break;

            case "PhotoFrameOn":
                support2?.SetFrameVisible(true);
                break;

            case "SupportCardFlashIn":
                if (runtime.Cut.Cards != null && runtime.Cut.Cards.Count > 0)
                    ActiveFlashCard = runtime.Cut.Cards[0];
                if (support2?.Joint00 != null)
                {
                    support2ZoomStartPos = support2.Joint00.localPosition;
                    support2ZoomOutElapsed = 0f;
                    support2ZoomOutState = 1;
                }
                break;

            case "SupportCardFlashOut":
                ActiveFlashCard = null;
                break;

            case "AlbumPageUpdateEffect":
                {
                    int slotIdx = Mathf.Clamp(runtime.Cut.ResultIndex, 0, pageSlots.Count - 1);
                    int targetRarity = pageSlots.Count > slotIdx ? pageSlots[slotIdx].TargetRarity : runtime.Cut.PageRarity;
                    if (targetRarity >= 3)
                    {
                        PlayCardEffect(15, loop: false, runtime.Cut);
                        PlayCardEffect(17, loop: false, runtime.Cut);
                    }
                    else if (targetRarity == 2)
                    {
                        PlayCardEffect(14, loop: false, runtime.Cut);
                        PlayCardEffect(16, loop: false, runtime.Cut);
                    }
                }
                break;

            case "AlbumPageUpdateRarity":
                if (pageSlots.Count > 0)
                {
                    int slotIdx = Mathf.Clamp(runtime.Cut.ResultIndex, 0, pageSlots.Count - 1);
                    var slot = pageSlots[slotIdx];
                    int nextRarity = Mathf.Max(slot.TargetRarity, runtime.Cut.PageRarity);
                    if (nextRarity > slot.CurrentRarity)
                        SetSlotRarity(slot, nextRarity);
                }
                break;

            case "ResultStart":
                IsResultReady = true;
                break;

            case "GachaEffectPlay":
                PlayCardEffect(Mathf.RoundToInt(cmd.FloatParam), loop: false, runtime.Cut);
                break;

            case "GachaEffectPlayLoop":
                PlayCardEffect(Mathf.RoundToInt(cmd.FloatParam), loop: true, runtime.Cut);
                break;

            case "GachaEffectClear":
                ClearCardEffect(Mathf.RoundToInt(cmd.FloatParam));
                break;
        }
    }

    void EvaluateSharedBackgrounds(CutInTimelineWorkSheet sheet, float timelineSeconds)
    {
        if (sheet?._bgList == null) return;
        TimelineBackGroundData roomBg = null;
        TimelineBackGroundData curtainBg = null;
        TimelineBackGroundData albumBg = null;
        TimelineBackGroundData sup1Bg = null;
        TimelineBackGroundData sup2Bg = null;

        foreach (var bg in sheet._bgList)
        {
            if (bg?._keys == null) continue;
            int pos = bg._keys._positionIndex;
            string name = bg._name ?? string.Empty;
            if (pos == 100) albumBg = bg;
            else if (pos == 111) sup1Bg = bg;
            else if (pos == 112) sup2Bg = bg;
            else if (pos == 0)
            {
                if (name.IndexOf("_curtain", StringComparison.Ordinal) >= 0) curtainBg = bg;
                else if (name.IndexOf("gacha_support_card", StringComparison.Ordinal) >= 0 &&
                         name.IndexOf("_photo", StringComparison.Ordinal) < 0)
                    roomBg = bg;
            }
        }

        roomActor?.Evaluate(roomBg, timelineSeconds);
        curtainActor?.Evaluate(curtainBg, timelineSeconds);
        albumActor?.Evaluate(albumBg, timelineSeconds);
        if (sup1Bg != null && support1?.Actor.Root.activeSelf == true)
            support1.Actor.Evaluate(sup1Bg, timelineSeconds);
        if (sup2Bg != null && support2?.Actor.Root.activeSelf == true)
            support2.Actor.Evaluate(sup2Bg, timelineSeconds);
    }

    void UpdateAlbumPages(int curFrame)
    {
        if (!albumRoot) return;
        for (int i = 0; i < pageSlots.Count; i++)
        {
            var slot = pageSlots[i];
            if (!slot.MyTrs || !slot.MyTrs.gameObject.activeSelf) continue;
            switch (slot.State)
            {
                case PageAnimState.Default:
                    slot.MyTrs.localPosition = new Vector3(0f, slot.PageAnchor.localPosition.y, 0f);
                    slot.MyTrs.localRotation = Quaternion.identity;
                    break;

                case PageAnimState.Slide:
                    {
                        float t = SmoothProgress(curFrame, slot.StartFrame, slot.DurationFrames);
                        slot.MyTrs.localPosition = Vector3.Lerp(slot.StartLocalPos, slot.TargetLocalPos, t);
                        slot.MyTrs.localRotation = Quaternion.identity;
                        if (t >= 1f) slot.State = PageAnimState.Stay;
                    }
                    break;

                case PageAnimState.Stay:
                    slot.MyTrs.localPosition = slot.PageAnchor.localPosition;
                    slot.MyTrs.localRotation = Quaternion.identity;
                    break;

                case PageAnimState.Open:
                    {
                        float t = SmoothProgress(curFrame, slot.StartFrame, slot.DurationFrames);
                        Vector3 localOffset = Vector3.Lerp(slot.StartLocalPos, slot.TargetLocalPos, t);
                        if (animationLocator && animationLocator != albumRoot)
                        {
                            // AlbumPage.Update 0x31F3780: localRotation = animation_locator.localRotation,
                            // localPosition = animation_locator.localPosition + localOffset.
                            slot.MyTrs.localRotation = animationLocator.localRotation;
                            slot.MyTrs.localPosition = animationLocator.localPosition + localOffset;
                        }
                        else
                        {
                            slot.MyTrs.localRotation = Quaternion.Slerp(Quaternion.identity, FlippedPageLocalRotation, t);
                            slot.MyTrs.localPosition = localOffset;
                        }
                    }
                    break;

                case PageAnimState.Reverse:
                    slot.MyTrs.localPosition = new Vector3(
                        -slot.PageAnchor.localPosition.x,
                        slot.ReverseAnchor.localPosition.y + ReverseStackYOffset,
                        slot.PageAnchor.localPosition.z);
                    slot.MyTrs.localRotation = FlippedPageLocalRotation;
                    break;

                case PageAnimState.Close:
                    {
                        float t = SmoothProgress(curFrame, slot.StartFrame, slot.DurationFrames);
                        Vector3 localOffset = Vector3.Lerp(slot.StartLocalPos, slot.TargetLocalPos, t);
                        if (animationLocator && animationLocator != albumRoot)
                        {
                            slot.MyTrs.localRotation = animationLocator.localRotation;
                            slot.MyTrs.localPosition = animationLocator.localPosition + localOffset;
                        }
                        else
                        {
                            slot.MyTrs.localRotation = Quaternion.Slerp(FlippedPageLocalRotation, Quaternion.identity, t);
                            slot.MyTrs.localPosition = localOffset;
                        }
                    }
                    break;
            }
        }
    }

    void UpdateSupportPhotos(SupportGachaCut cut, int curFrame, float localSeconds, float dt)
    {
        // AlterLateUpdateSupport1 0x31F6B80: copies page[slotIdx].localPosition and localRotation.
        if (support1?.Actor.Root != null && support1.Actor.Root.activeSelf && pageSlots.Count > 0)
        {
            int slotIdx = cut.Phase == SupportGachaPhase.Close
                ? Mathf.Clamp((request?.DrawCount ?? 1) - 1, 0, pageSlots.Count - 1)
                : Mathf.Clamp(cut.ResultIndex - 1, 0, pageSlots.Count - 1);
            var pageTrs = pageSlots[slotIdx].MyTrs;
            support1.Trs.localPosition = pageTrs.localPosition;
            support1.Trs.localRotation = pageTrs.localRotation;
        }

        if (support2?.Actor.Root == null || !support2.Actor.Root.activeSelf || pageSlots.Count == 0)
            return;

        int curSlotIdx = Mathf.Clamp(cut.ResultIndex, 0, pageSlots.Count - 1);
        var curPageTrs = pageSlots[curSlotIdx].MyTrs;

        // AlterLateUpdateSupport2 0x31F6C80: operates strictly in _albumRoot localPosition.
        switch (support2State)
        {
            case PhotoAnimState.StayPage:
                support2.Trs.localPosition = curPageTrs.localPosition;
                support2.Trs.localRotation = Quaternion.identity;
                break;

            case PhotoAnimState.ViewCamera:
                {
                    float t = SmoothProgress(curFrame, support2StartFrame, support2DurationFrames);
                    support2.Trs.localPosition = Vector3.Lerp(curPageTrs.localPosition, supportCameraTargetPos, t);
                    support2.Trs.localRotation = Quaternion.identity;
                    if (t >= 1f) support2State = PhotoAnimState.ViewCameraStay;
                }
                break;

            case PhotoAnimState.ViewCameraStay:
                support2.Trs.localPosition = supportCameraTargetPos;
                support2.Trs.localRotation = Quaternion.identity;
                break;

            case PhotoAnimState.ReturnPage:
                {
                    float elapsed = returnStartLocalSeconds >= 0f ? Mathf.Max(0f, localSeconds - returnStartLocalSeconds) : 0f;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.05f, ReturnPageTailSeconds)));
                    support2.Trs.localPosition = Vector3.Lerp(supportCameraTargetPos, curPageTrs.localPosition, t);
                    support2.Trs.localRotation = Quaternion.Slerp(Quaternion.identity, curPageTrs.localRotation, t);
                }
                break;
        }

        // StartSupport2ZoomOut 0x31FD010 / AlterLateUpdateSupport2 0x31F6C80: shifts joint00 to Support2ZoomOutPos.
        if (support2.Joint00 != null)
        {
            if (support2ZoomOutState == 1)
            {
                support2ZoomOutElapsed = Mathf.Min(Support2ZoomOutDuration, support2ZoomOutElapsed + Mathf.Max(0f, dt));
                float zt = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(support2ZoomOutElapsed / Support2ZoomOutDuration));
                support2.Joint00.localPosition = Vector3.Lerp(support2ZoomStartPos, Support2ZoomOutPos, zt);
                if (support2ZoomOutElapsed >= Support2ZoomOutDuration)
                    support2ZoomOutState = 2;
            }
            else if (support2ZoomOutState == 2)
            {
                support2.Joint00.localPosition = Support2ZoomOutPos;
            }
        }
    }

    void PlayCardEffect(int effectId, bool loop, SupportGachaCut cut)
    {
        if (effectId <= 0 || cachedMain == null) return;
        if (!cardEffects.TryGetValue(effectId, out var instance))
        {
            string key = SupportGachaSequence.CardEffectPrefabKey(effectId);
            var entry = ResolveEntry(cachedMain, key);
            if (entry == null) return;
            var go = InstantiateBundlePrefab(cachedMain, key, stageRoot.transform);
            instance = new CardEffectInstance
            {
                Id = effectId,
                Root = go,
                Particles = go.GetComponentsInChildren<ParticleSystem>(true)
            };
            cardEffects[effectId] = instance;
        }
        instance.Loop = loop;
        instance.Start(ResolveCardEffectParent(effectId, cut));
    }

    Transform ResolveCardEffectParent(int effectId, SupportGachaCut cut)
    {
        switch (effectId)
        {
            case 1:
            case 5:
            case 10:
            case 11:
            case 12:
                return support2?.Joint00 ?? stageRoot.transform;
            case 2:
            case 3:
            case 4:
            case 7:
            case 8:
            case 9:
            case 14:
            case 15:
                if (pageSlots.Count > 0)
                {
                    int idx = Mathf.Clamp(cut.ResultIndex, 0, pageSlots.Count - 1);
                    return pageSlots[idx].MyTrs;
                }
                return stageRoot.transform;
            case 16:
            case 17:
                if (pageSlots.Count > 0)
                {
                    int idx = Mathf.Clamp(cut.ResultIndex, 0, pageSlots.Count - 1);
                    return pageSlots[idx].BookmarkIns ? pageSlots[idx].BookmarkIns.transform : pageSlots[idx].MyTrs;
                }
                return stageRoot.transform;
            default:
                return stageRoot.transform;
        }
    }

    void ClearCardEffect(int effectId)
    {
        if (cardEffects.TryGetValue(effectId, out var instance))
            instance.Clear();
    }

    void ClearAllCardEffects()
    {
        foreach (var fx in cardEffects.Values) fx.Clear();
    }

    static float SmoothProgress(int curFrame, int startFrame, int durationFrames)
    {
        if (durationFrames <= 0) return 1f;
        float raw = Mathf.Clamp01((float)(curFrame - startFrame) / durationFrames);
        return Mathf.SmoothStep(0f, 1f, raw);
    }

    void BuildCamera(CutRuntime runtime)
    {
        var keys = runtime.Sheet._cameraMotionKeys?.thisList;
        var clip = keys?.Where(key => key != null && key._enable && key._clip != null)
            .Select(key => key._clip).FirstOrDefault();
        runtime.CameraRig = new GameObject("Support gacha camera").transform;
        runtime.CameraRig.SetParent(runtime.Root.transform, false);
        if (clip != null)
        {
            var animator = runtime.CameraRig.gameObject.AddComponent<Animator>();
            runtime.CameraSampler = new GachaClipSampler(animator, "Support gacha camera");
        }
    }

    void ApplyCamera(CutRuntime runtime, float timelineSeconds)
    {
        if (!mainCamera || runtime == null || runtime.CameraRig == null) return;
        int frame = GachaTimelineMath.Frame(timelineSeconds);
        if (runtime.Sheet?._cameraParamKeys?.thisList != null)
        {
            var cameraParam = GachaTimelineMath.Current(runtime.Sheet._cameraParamKeys.thisList, frame);
            if (cameraParam?._nearClipPlane?._isValid == true) mainCamera.nearClipPlane = cameraParam._nearClipPlane._value;
            if (cameraParam?._farClipPlane?._isValid == true) mainCamera.farClipPlane = cameraParam._farClipPlane._value;
        }
        if (runtime.Sheet != null && GachaCameraBackground.TryEvaluate(runtime.Sheet.CameraBackGroundKeys, timelineSeconds, out var underlay))
            mainCamera.backgroundColor = underlay;

        if (runtime.CameraSampler == null)
        {
            mainCamera.transform.position = runtime.Root.transform.TransformPoint(new Vector3(0f, 1.35f, -1.6f));
            mainCamera.transform.rotation = Quaternion.LookRotation(
                runtime.Root.transform.TransformPoint(new Vector3(0f, 0.72f, -2.64f)) - mainCamera.transform.position);
            mainCamera.fieldOfView = 40f;
            return;
        }

        // CreateCameraObject 0x4F9BB00 rotates the render camera child 180 degrees around Y
        // because authored Maya camera clips look down -Z.
        mainCamera.transform.SetPositionAndRotation(
            runtime.CameraRig.position,
            runtime.CameraRig.rotation * CameraChildRotation);
        mainCamera.fieldOfView = GachaTimelineMath.CameraFov(keptScale, defaultFov, 0);
    }

    void LoadCardTextures(SupportGachaPreviewRequest preview, UmaViewerMain main)
    {
        if (cardAssets == null) cardAssets = new AnLocalAssets(main.AbList);
        foreach (var card in preview.Results)
        {
            if (cardTextures.ContainsKey(card.Id)) continue;
            var entry = ResolveEntry(main, card.FullArtAsset);
            if (entry == null)
            {
                warnings.Add("Missing support art: " + card.FullArtAsset);
                continue;
            }
            var texture = LoadTexture(cardAssets, entry, card.FullArtAsset);
            if (!texture)
            {
                warnings.Add("No Texture2D in " + card.FullArtAsset);
                continue;
            }
            cardTextures[card.Id] = texture;
        }
    }

    static Texture2D LoadTexture(AnLocalAssets assets, UmaDatabaseEntry entry, string assetName)
    {
        var bundle = assets.Load(entry);
        string leaf = assetName.Substring(assetName.LastIndexOf('/') + 1);
        var texture = bundle.LoadAsset<Texture2D>(leaf);
        if (!texture)
            texture = bundle.LoadAllAssets<Texture2D>().FirstOrDefault(candidate => candidate && candidate.name == leaf);
        if (!texture)
            texture = bundle.LoadAllAssets<Texture2D>().FirstOrDefault();
        return texture;
    }

    float StartOf(int index)
    {
        float cursor = 0f;
        for (int i = 0; i < index && i < runtimes.Count; i++) cursor += runtimes[i].Duration;
        return cursor;
    }

    int FindCut(float seconds)
    {
        float cursor = 0f;
        for (int i = 0; i < runtimes.Count; i++)
        {
            cursor += runtimes[i].Duration;
            if (seconds < cursor) return i;
        }
        return runtimes.Count - 1;
    }

    static CutInTimelineData LoadCutData(UmaDatabaseEntry entry)
    {
        var prefab = UmaAssetManager.LoadAssetBundle(entry).LoadAllAssets<GameObject>()
            .FirstOrDefault(candidate => candidate != null
                && candidate.GetComponent<CutInTimelineController>() != null);
        return prefab != null ? prefab.GetComponent<CutInTimelineController>()._data : null;
    }

    static float AuthoredLength(CutInTimelineWorkSheet sheet)
    {
        float length = 0f;
        if (sheet._cameraMotionKeys?.thisList != null)
            foreach (var key in sheet._cameraMotionKeys.thisList)
                if (key != null) length = Mathf.Max(length, GachaTimelineMath.Seconds(key._frame)
                    + Mathf.Max(key._playLength, key._clip != null ? key._clip.length : 0f));
        if (sheet._bgList != null)
            foreach (var background in sheet._bgList)
            {
                if (background?._keys?.thisList == null) continue;
                foreach (var key in background._keys.thisList)
                    if (key != null) length = Mathf.Max(length, GachaTimelineMath.Seconds(key._frame));
            }
        return length;
    }

    static List<TimelineSoundData> BuildCutSounds(CutRuntime runtime, SupportGachaPreviewRequest preview)
    {
        var sounds = new List<TimelineSoundData>();
        var cut = runtime.Cut;
        switch (cut.Phase)
        {
            case SupportGachaPhase.Start:
                sounds.Add(Sfx(SupportGachaSfx.Start(preview.Sky), 0));
                break;
            case SupportGachaPhase.Page1:
            case SupportGachaPhase.Page2:
                sounds.Add(Sfx(SupportGachaSfx.Page(preview.Sky, cut.PageRarity, false), 0));
                if (runtime.FlashInFrame >= 0)
                    sounds.Add(Sfx(SupportGachaSfx.Flash(cut.PageRarity, false), runtime.FlashInFrame));
                break;
            case SupportGachaPhase.More:
                sounds.Add(Sfx(SupportGachaSfx.Rarity(preview.Sky,
                    cut.Cards.Count > 0 ? cut.Cards[0].Rarity : 1, false), 0));
                break;
            case SupportGachaPhase.Close:
                sounds.Add(Sfx(SupportGachaSfx.ResultClose, 0));
                break;
        }
        return sounds;
    }

    static TimelineSoundData Sfx(string cue, int frame)
    {
        return new TimelineSoundData
        {
            _name = "Support gacha SFX " + cue,
            _keys = new TimelineKeySoundDataList
            {
                thisList =
                {
                    new TimelineKeySoundData
                    {
                        _frame = frame,
                        _seData = new SoundData
                        {
                            _enable = true,
                            _play = true,
                            _sheetName = "snd_sfx_gacha_000",
                            _id = cue
                        }
                    }
                }
            }
        };
    }

    void TrackEntry(UmaViewerMain main, UmaDatabaseEntry entry)
    {
        if (main == null || entry == null || loadedEntries.Contains(entry)) return;
        loadedEntries.Add(entry);
        if (string.IsNullOrEmpty(entry.Prerequisites)) return;
        foreach (string dependency in entry.Prerequisites.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.IsNullOrWhiteSpace(dependency)) continue;
            if (main.AbList.TryGetValue(dependency, out var asset) && asset != null)
                TrackEntry(main, asset);
        }
    }

    UmaDatabaseEntry ResolveEntry(UmaViewerMain main, string key)
    {
        if (main == null || main.AbList == null || string.IsNullOrEmpty(key)) return null;
        if (!main.AbList.TryGetValue(key, out var entry) || entry == null || entry.Name != key) return null;
        return File.Exists(entry.Path) ? entry : null;
    }

    static Transform FindChild(Transform root, string path)
    {
        if (!root || string.IsNullOrEmpty(path)) return null;
        var current = root;
        foreach (string part in path.Split('/'))
        {
            current = current.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(child => string.Equals(child.name, part, StringComparison.Ordinal));
            if (!current) return null;
        }
        return current;
    }

    static void DestroyObject(GameObject target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
    }

    static void DestroyMaterial(Material target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
    }
}
