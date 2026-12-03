using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnimateToUnity;
using Gallop.CutIn.Cutt;
using UnityEngine;

/// <summary>
/// Plays the authored support-card gacha presentation in the viewer viewport. It instantiates
/// the cut-in environment prefabs, places the album pages on the authored page locators, binds
/// the selected card art and samples the authored camera clips. No draw, currency or account
/// state is involved; every result card is chosen by the caller.
/// </summary>
public sealed class SupportGachaStage : MonoBehaviour
{
    const float MinimumCutSeconds = 0.1f;

    sealed class CutRuntime
    {
        public SupportGachaCut Cut;
        public GameObject Root;
        public CutInTimelineWorkSheet Sheet;
        public float Duration;
        public readonly List<GachaPrefabTrack> Tracks = new List<GachaPrefabTrack>();
        public Transform CameraRig;
        public GachaClipSampler CameraSampler;
        public readonly List<AnimationClip> CameraClips = new List<AnimationClip>();
    }

    public static SupportGachaStage Active { get; private set; }

    readonly List<CutRuntime> runtimes = new List<CutRuntime>();
    readonly List<UmaDatabaseEntry> loadedEntries = new List<UmaDatabaseEntry>();
    readonly Dictionary<int, Texture2D> cardTextures = new Dictionary<int, Texture2D>();
    readonly List<string> warnings = new List<string>();
    readonly List<(CameraOrbit controller, bool enabled)> savedOrbits =
        new List<(CameraOrbit, bool)>();

    SupportGachaPreviewRequest request;
    GameObject stageRoot;
    PhotoSession cameraState;
    GachaAudioTrack gachaAudio;
    AnLocalAssets cardAssets;
    Camera mainCamera;
    GameObject hiddenContainer;
    bool containerWasActive;
    float defaultFov = 60f;
    float time;
    float duration;
    int cutIndex;
    float cutStart;
    float fov = 60f;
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

    public void Stop()
    {
        loadToken++;
        playing = false;
        paused = false;
        complete = false;
        time = 0f;
        cutStart = 0f;
        cutIndex = 0;
        Status = null;

        foreach (var runtime in runtimes)
        {
            foreach (var track in runtime.Tracks)
            {
                try { track.Dispose(); } catch (Exception exception) { Debug.LogWarning("[SupportGacha] " + exception.Message); }
            }
            runtime.Tracks.Clear();
            runtime.CameraSampler?.Dispose();
            runtime.CameraSampler = null;
            if (runtime.Root) DestroyObject(runtime.Root);
        }
        runtimes.Clear();

        gachaAudio?.Dispose();
        gachaAudio = null;
        cardAssets?.Dispose();
        cardAssets = null;

        if (hiddenContainer)
        {
            hiddenContainer.SetActive(containerWasActive);
            hiddenContainer = null;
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
        if (ReferenceEquals(Active, this)) Active = null;
    }

    void OnDestroy() => Stop();

    void Update()
    {
        if (!playing || runtimes.Count == 0) return;
        if (paused || complete) return;

        time += UnityEngine.Time.deltaTime;
        if (time >= duration)
        {
            time = duration;
            EvaluateCut(cutIndex, runtimes[cutIndex].Duration);
            ApplyCamera(runtimes[cutIndex]);
            gachaAudio?.Evaluate(time, false, 1f, false);
            gachaAudio?.Complete();
            complete = true;
            Status = "Presentation complete.";
            Completed?.Invoke();
            return;
        }

        int next = FindCut(time);
        if (next != cutIndex)
        {
            runtimes[cutIndex].Root.SetActive(false);
            cutIndex = next;
            cutStart = StartOf(next);
            runtimes[cutIndex].Root.SetActive(true);
        }
        EvaluateCut(cutIndex, time - cutStart);
        ApplyCamera(runtimes[cutIndex]);
        gachaAudio?.Evaluate(time, true, 1f, false);
    }

    void Build(SupportGachaPreviewRequest preview)
    {
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null || main.AbList.Count == 0)
            throw new InvalidOperationException("The asset list is not loaded.");
        if (Camera.main == null)
            throw new InvalidOperationException("No main camera is available.");

        var cuts = SupportGachaSequence.Build(preview);
        foreach (var cut in cuts)
            if (!main.AbList.TryGetValue(cut.AssetKey, out _))
                throw new InvalidOperationException("Missing support cut-in: " + cut.AssetKey);

        mainCamera = Camera.main;
        defaultFov = mainCamera.fieldOfView;
        fov = defaultFov;
        stageRoot = new GameObject("Support gacha stage");
        stageRoot.transform.SetParent(transform, false);

        cameraState = new PhotoSession(mainCamera, UmaViewerUI.Instance ? UmaViewerUI.Instance.CameraSettings : null);
        cameraState.Begin();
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

        float cursor = 0f;
        foreach (var cut in cuts)
        {
            var runtime = LoadCut(cut, preview, main, cursor);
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
                var cue = CueFor(runtime.Cut, preview);
                if (!string.IsNullOrEmpty(cue))
                    gachaAudio.PrepareCut(i, cursor, 0, runtime.Duration, new[] { Sfx(cue) }, 0, 0);
                cursor += runtime.Duration;
            }
            gachaAudio.Evaluate(0f, true, 1f, true);
        }
        else warnings.Add("The gacha SFX bank is not installed: " + SupportGachaSfx.Bank);

        time = 0f;
        cutStart = 0f;
        cutIndex = 0;
        playing = true;
        paused = false;
        complete = false;
        for (int i = 0; i < runtimes.Count; i++)
            runtimes[i].Root.SetActive(i == 0);
        EvaluateCut(0, 0f);
        ApplyCamera(runtimes[0]);
    }

    CutRuntime LoadCut(SupportGachaCut cut, SupportGachaPreviewRequest preview, UmaViewerMain main, float start)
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
        runtime.Duration = Mathf.Max(MinimumCutSeconds, Mathf.Max(authored, keyed));

        BuildBackgrounds(runtime, preview);
        BuildCamera(runtime);
        return runtime;
    }

    void BuildBackgrounds(CutRuntime runtime, SupportGachaPreviewRequest preview)
    {
        GachaPrefabTrack album = null;
        GachaPrefabTrack photo = null;
        var pages = new Dictionary<int, GachaPrefabTrack>();
        foreach (var background in runtime.Sheet._bgList ?? new List<TimelineBackGroundData>())
        {
            if (background == null || background._keys == null || background._keys._prefab == null) continue;
            string name = background._name ?? string.Empty;
            int position = background._keys._positionIndex;
            Transform parent = runtime.Root.transform;
            if (name.IndexOf("_album_", StringComparison.Ordinal) >= 0)
            {
                parent = runtime.Root.transform;
            }
            else if (name.IndexOf("_page_", StringComparison.Ordinal) >= 0)
            {
                int page = position - 100;
                parent = album != null ? FindChild(album.Root.transform, "Root/page" + page.ToString("D2")) : null;
                if (parent == null) parent = album != null ? album.Root.transform : runtime.Root.transform;
            }
            else if (name.IndexOf("_photo", StringComparison.Ordinal) >= 0)
            {
                parent = album != null ? FindChild(album.Root.transform, "Root") ?? album.Root.transform
                    : runtime.Root.transform;
            }

            var track = new GachaPrefabTrack(background, parent, null, null,
                message => warnings.Add(message));
            runtime.Tracks.Add(track);
            track.Root.transform.localPosition = Vector3.zero;
            track.Root.transform.localRotation = Quaternion.identity;
            track.Root.transform.localScale = Vector3.one;

            if (name.IndexOf("_album_", StringComparison.Ordinal) >= 0) album = track;
            if (name.IndexOf("_photo", StringComparison.Ordinal) >= 0) photo = track;
            if (name.IndexOf("_page_", StringComparison.Ordinal) >= 0)
                pages[position] = track;
        }

        BindCards(runtime, preview, pages, photo);
    }

    void BindCards(CutRuntime runtime, SupportGachaPreviewRequest preview,
        Dictionary<int, GachaPrefabTrack> pages, GachaPrefabTrack photo)
    {
        var cards = runtime.Cut.Phase == SupportGachaPhase.Result
            ? preview.Results
            : runtime.Cut.Cards;
        if (cards == null || cards.Count == 0) return;

        for (int i = 0; i < cards.Count && i < 10; i++)
        {
            if (!pages.TryGetValue(101 + i, out var page)) continue;
            BindCard(page.Root, cards[i]);
        }
        if (cards.Count > 10 && photo != null) BindCard(photo.Root, cards[10]);
        else if (runtime.Cut.Phase == SupportGachaPhase.Result && cards.Count == 11 && photo != null)
            BindCard(photo.Root, cards[10]);
    }

    void BindCard(GameObject root, SupportGachaCard card)
    {
        if (!root || card == null) return;
        if (!cardTextures.TryGetValue(card.Id, out var texture) || !texture) return;
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var material = renderer.material;
            if (!material) continue;
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.white);
        }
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
            runtime.CameraClips.Add(clip);
        }
    }

    void EvaluateCut(int index, float local)
    {
        if (index < 0 || index >= runtimes.Count) return;
        var runtime = runtimes[index];
        float clamped = Mathf.Clamp(local, 0f, runtime.Duration);
        foreach (var track in runtime.Tracks) track.Evaluate(clamped);
        if (runtime.CameraSampler == null) return;
        var key = GachaTimelineMath.Current(runtime.Sheet._cameraMotionKeys.thisList,
            GachaTimelineMath.Frame(clamped));
        if (key?._clip == null) return;
        float motion = GachaTimelineMath.MotionTime(clamped, key._frame, key._motionHeadTime,
            key._playSpeed, null, null, null, key._clip.length, key._loop);
        runtime.CameraSampler.Sample(key._clip, motion);
    }

    void ApplyCamera(CutRuntime runtime)
    {
        if (!mainCamera || runtime == null || runtime.CameraRig == null) return;
        if (runtime.CameraSampler == null)
        {
            mainCamera.transform.position = runtime.Root.transform.TransformPoint(new Vector3(0f, 0.95f, -1.7f));
            mainCamera.transform.rotation = Quaternion.LookRotation(
                runtime.Root.transform.TransformPoint(new Vector3(0f, 0.82f, 0f)) - mainCamera.transform.position);
            mainCamera.fieldOfView = 40f;
            return;
        }
        mainCamera.transform.position = runtime.CameraRig.position;
        mainCamera.transform.rotation = runtime.CameraRig.rotation;
        var scale = runtime.CameraRig.localScale;
        if (scale.y <= 0.0001f)
            fov = scale.x > 0f ? scale.x : defaultFov;
        else fov = defaultFov;
        mainCamera.fieldOfView = fov;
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

    // Card art is also opened by the Gallery panel, so both go through AnLocalAssets: its
    // bundle leases are shared, and a second AssetBundle.LoadFromFile on the same file fails.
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

    // The timeline data is a sub-asset referenced by the cut-in controller prefab, so it is read
    // through the prefab; LoadAllAssets<CutInTimelineData> on the bundle returns nothing.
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

    static string CueFor(SupportGachaCut cut, SupportGachaPreviewRequest preview)
    {
        switch (cut.Phase)
        {
            case SupportGachaPhase.Start:
                return SupportGachaSfx.Start(preview.Sky);
            case SupportGachaPhase.Page1:
            case SupportGachaPhase.Page2:
                return SupportGachaSfx.Page(preview.Sky, cut.PageRarity, false);
            case SupportGachaPhase.More:
                return SupportGachaSfx.Rarity(preview.Sky,
                    cut.Cards.Count > 0 ? cut.Cards[0].Rarity : 1, false);
            case SupportGachaPhase.Result:
                return SupportGachaSfx.Flash(SupportGachaSequence.MaxRarity(preview.Results), false);
            default:
                return null;
        }
    }

    static TimelineSoundData Sfx(string cue)
    {
        return new TimelineSoundData
        {
            _name = "Support gacha SFX",
            _keys = new TimelineKeySoundDataList
            {
                thisList =
                {
                    new TimelineKeySoundData
                    {
                        _frame = 0,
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
}
