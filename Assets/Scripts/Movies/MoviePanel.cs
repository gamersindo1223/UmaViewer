using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Runtime Movies tab. Lists every .usm in the asset index, inspects its CRID header tables via
/// UsmReader, transcodes locally via UsmVideoTranscoder (CRI decrypt + HCA/ADX audio + ffmpeg
/// MP4 cache), and plays directly in-game via Unity's VideoPlayer with Play/Pause/Stop, seek
/// slider, ±5s jump, ±1 frame step, speed, loop, and volume controls.
/// </summary>
public sealed class MoviePanel : MonoBehaviour
{
    public const int RowLimit = 400;
    static readonly float[] SpeedPresets = { 0.5f, 1f, 1.5f, 2f };

    UmaViewerUI ui;
    ScrollRect list;
    RectTransform listContent;
    InputField search;
    Text status, title, meta, details, detailStatus, timeLabel;
    ScrollRect detailsScroll;
    RawImage videoView;
    AspectRatioFitter videoAspect;
    Slider seekSlider, volumeSlider;
    Button playPauseButton, stopButton, back5Button, prevFrameButton, nextFrameButton, fwd5Button;
    Button loopButton, speedButton;
    Button extractButton, extractAlphaButton, folderButton;

    VideoPlayer videoPlayer;
    AudioSource videoAudio;
    RenderTexture videoTarget;
    CancellationTokenSource transcodeCts;
    Coroutine loadRoutine;

    Font font;
    bool initialized, catalogLoaded;
    bool scrubbing, updatingSlider, loopEnabled;
    int speedIndex = 1;
    double cachedFrameRate = 30.0;
    MovieCategory? filter;
    MovieEntry selected;
    string currentMp4Path;

    readonly List<MovieEntry> catalog = new List<MovieEntry>();
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Button> filterButtons = new List<Button>();
    readonly List<MovieCategory?> filters = new List<MovieCategory?>();
    readonly Dictionary<string, UsmMovie> probes = new Dictionary<string, UsmMovie>(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, string> probeErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<MovieEntry> Catalog => catalog;
    public MovieEntry Selected => selected;
    public MovieCategory? Filter => filter;

    /// <summary>Extractions and MP4 playback cache live under persistentDataPath/movies.</summary>
    public static string OutputFolder => Path.Combine(Application.persistentDataPath, "movies");
    public static string CacheFolder => Path.Combine(OutputFolder, "cache");

    public static MoviePanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Movie)
        {
            owner.Movie.Initialize(owner);
            return owner.Movie;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Movies] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Movies");
        if (existing)
        {
            var adopted = existing.GetComponent<MoviePanel>() ?? existing.gameObject.AddComponent<MoviePanel>();
            adopted.Initialize(owner);
            owner.Movie = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Movies", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var shade = root.GetComponent<Image>();
        shade.color = Color.clear;
        shade.raycastTarget = false;
        var panel = root.AddComponent<MoviePanel>();
        panel.Initialize(owner);
        owner.Movie = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Movies", "Story");
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        font = UmaViewerPanelStyle.ResolveFont(ui);
        Build();
        EnsureVideoPlayer();
        initialized = true;
    }

    void OnEnable()
    {
        if (!initialized && ui) Initialize(ui);
        if (!catalogLoaded)
        {
            if (Application.isPlaying) StartCoroutine(LoadCatalogRoutine());
            else LoadCatalog();
        }
    }

    IEnumerator LoadCatalogRoutine()
    {
        UmaViewerPanelStyle.ShowLoading(0, 1, "Loading Movies Catalog");
        yield return null;
        try { LoadCatalog(); }
        finally { UmaViewerPanelStyle.HideLoading(); }
    }

    void OnDisable()
    {
        CancelLoading();
        StopVideo();
    }

    void OnDestroy()
    {
        CancelLoading();
        ReleaseVideoResources();
    }

    void Update()
    {
        if (!initialized || !videoPlayer) return;
        bool ready = videoPlayer.isPrepared;
        if (ready && !scrubbing)
        {
            double duration = videoPlayer.length > 0.001 ? videoPlayer.length : (selected != null && probes.TryGetValue(selected.AssetName, out var m) && m.MainVideo != null ? m.MainVideo.Duration : 0.0);
            double current = videoPlayer.time;
            updatingSlider = true;
            if (seekSlider)
            {
                seekSlider.maxValue = (float)Math.Max(0.01, duration);
                seekSlider.SetValueWithoutNotify((float)Math.Max(0.0, Math.Min(duration, current)));
            }
            updatingSlider = false;
            UpdateTimeReadout(current, duration);
        }
        RefreshPlayPauseLabel();
    }

    void EnsureVideoPlayer()
    {
        if (videoPlayer) return;
        var host = new GameObject("MovieVideoPlayer");
        host.transform.SetParent(transform, false);
        videoAudio = host.AddComponent<AudioSource>();
        videoAudio.playOnAwake = false;
        videoAudio.volume = 0.8f;

        videoPlayer = host.AddComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, videoAudio);
        videoPlayer.skipOnDrop = true;
        videoPlayer.isLooping = loopEnabled;
        videoPlayer.playbackSpeed = SpeedPresets[speedIndex];
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.loopPointReached += OnVideoCompleted;
    }

    void OnVideoPrepared(VideoPlayer source)
    {
        UmaViewerPanelStyle.HideLoading();
        if (!source) return;
        int w = (int)source.width;
        int h = (int)source.height;
        if (w <= 0 || h <= 0) { w = 1280; h = 720; }
        AllocateRenderTexture(w, h);
        source.targetTexture = videoTarget;
        if (videoView)
        {
            videoView.texture = videoTarget;
            videoView.color = Color.white;
            videoView.enabled = true;
        }
        if (videoAspect && h > 0) videoAspect.aspectRatio = w / (float)h;
        cachedFrameRate = source.frameRate > 1f ? source.frameRate : cachedFrameRate;
        source.playbackSpeed = SpeedPresets[speedIndex];
        source.isLooping = loopEnabled;
        source.Play();
        SetTransportInteractable(true);
        if (detailStatus && selected != null)
            detailStatus.text = "Playing " + selected.FileName + " · " + w + "x" + h + " @ " + cachedFrameRate.ToString("0.##", CultureInfo.InvariantCulture) + " fps";
    }

    void OnVideoError(VideoPlayer source, string message)
    {
        UmaViewerPanelStyle.HideLoading();
        SetTransportInteractable(false);
        if (detailStatus) detailStatus.text = "Playback error: " + message;
    }

    void OnVideoCompleted(VideoPlayer source)
    {
        if (!loopEnabled && detailStatus && selected != null)
            detailStatus.text = "Finished " + selected.FileName;
        RefreshPlayPauseLabel();
    }

    void AllocateRenderTexture(int width, int height)
    {
        if (videoTarget && videoTarget.width == width && videoTarget.height == height) return;
        ReleaseRenderTexture();
        videoTarget = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
        {
            name = "UmaViewerMovieTarget"
        };
        videoTarget.Create();
    }

    void ReleaseRenderTexture()
    {
        if (videoPlayer) videoPlayer.targetTexture = null;
        if (videoView) videoView.texture = null;
        if (videoTarget)
        {
            videoTarget.Release();
            if (Application.isPlaying) Destroy(videoTarget); else DestroyImmediate(videoTarget);
            videoTarget = null;
        }
    }

    void ReleaseVideoResources()
    {
        if (videoPlayer)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.errorReceived -= OnVideoError;
            videoPlayer.loopPointReached -= OnVideoCompleted;
            videoPlayer.Stop();
        }
        ReleaseRenderTexture();
    }

    void Build()
    {
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap;

        var left = Rect("Movies", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(400, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        filters.Clear();
        filters.Add(null);
        filters.AddRange(MovieCatalog.Categories.Cast<MovieCategory?>());
        var modes = Rect("Filters", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.offsetMin = new Vector2(4, -88);
        modes.offsetMax = new Vector2(-4, -4);
        var modeGrid = modes.gameObject.AddComponent<GridLayoutGroup>();
        // 4 columns * 95 + 3 * 4 = 392 <= 392 width.
        modeGrid.cellSize = new Vector2(95, 25);
        modeGrid.spacing = new Vector2(4, 4);
        modeGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        modeGrid.constraintCount = 4;
        for (int i = 0; i < filters.Count; i++)
        {
            var value = filters[i];
            string label = value == null ? "All" : MovieCatalog.CategoryLabel(value.Value);
            filterButtons.Add(UmaViewerPanelStyle.CreateTabButton("Filter " + label, modes, label, font,
                () => SetFilter(value), value == filter, 12));
        }

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find a movie", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -124);
        searchRect.offsetMax = new Vector2(-6, -94);
        search.onValueChanged.AddListener(_ => RefreshRows());

        listContent = UmaViewerPanelStyle.CreateScrollView("Scroll View", left, out list, spacing: 4f, padding: 4);
        var scrollRect = (RectTransform)list.transform;
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = new Vector2(4, 28);
        scrollRect.offsetMax = new Vector2(-4, -128);

        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(8, 4);
        status.rectTransform.offsetMax = new Vector2(-8, 24);
        status.color = UmaViewerPanelStyle.TextMuted;

        var right = Rect("Details", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(408, 8);
        right.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        title = Label("Movie", right, "Select a movie", 18, TextAnchor.UpperLeft);
        title.rectTransform.anchorMin = new Vector2(0, 1);
        title.rectTransform.anchorMax = new Vector2(1, 1);
        title.rectTransform.pivot = new Vector2(0.5f, 1);
        title.rectTransform.offsetMin = new Vector2(16, -42);
        title.rectTransform.offsetMax = new Vector2(-16, -10);

        meta = Label("Meta", right, "", 12, TextAnchor.UpperLeft);
        meta.rectTransform.anchorMin = new Vector2(0, 1);
        meta.rectTransform.anchorMax = new Vector2(1, 1);
        meta.rectTransform.pivot = new Vector2(0.5f, 1);
        meta.rectTransform.offsetMin = new Vector2(16, -64);
        meta.rectTransform.offsetMax = new Vector2(-16, -44);
        meta.color = UmaViewerPanelStyle.TextMuted;

        // Video stage fills the top area of the detail card, preserving exact movie aspect ratio.
        var stage = Rect("VideoStage", right);
        stage.anchorMin = new Vector2(0, 0.30f);
        stage.anchorMax = new Vector2(1, 1);
        stage.offsetMin = new Vector2(16, 4);
        stage.offsetMax = new Vector2(-16, -68);
        stage.gameObject.AddComponent<Image>().color = new Color(0.06f, 0.06f, 0.08f, 1f);
        stage.gameObject.AddComponent<RectMask2D>();

        var viewRect = Rect("VideoSurface", stage);
        Stretch(viewRect);
        videoView = viewRect.gameObject.AddComponent<RawImage>();
        videoView.color = Color.clear;
        videoView.enabled = false;
        videoAspect = viewRect.gameObject.AddComponent<AspectRatioFitter>();
        videoAspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        videoAspect.aspectRatio = 16f / 9f;

        // Controls band directly below the video stage (bottom 30% of the card, layout-driven).
        var lower = Rect("ControlsAndInfo", right);
        lower.anchorMin = new Vector2(0, 0);
        lower.anchorMax = new Vector2(1, 0.30f);
        lower.offsetMin = new Vector2(16, 10);
        lower.offsetMax = new Vector2(-16, -4);
        var lowerLayout = lower.gameObject.AddComponent<VerticalLayoutGroup>();
        lowerLayout.spacing = 6;
        lowerLayout.childControlWidth = true;
        lowerLayout.childControlHeight = true;
        lowerLayout.childForceExpandWidth = true;
        lowerLayout.childForceExpandHeight = false;

        // Seek bar + time readout
        var seekRow = HorizontalRow("SeekRow", lower, 24);
        var seekRect = Rect("SeekSlider", seekRow);
        var seekLe = seekRect.gameObject.AddComponent<LayoutElement>();
        seekLe.flexibleWidth = 1;
        seekSlider = GachaViewerTheme.Slider(seekRect, 0f, 1f);
        seekSlider.onValueChanged.AddListener(OnSeekSliderChanged);
        AttachScrubEvents(seekRect.gameObject);

        timeLabel = Label("Time", seekRow, "0:00.0 / 0:00.0", 12, TextAnchor.MiddleRight);
        timeLabel.color = UmaViewerPanelStyle.TextPrimary;
        var timeLe = timeLabel.gameObject.AddComponent<LayoutElement>();
        timeLe.preferredWidth = 150;
        timeLe.minWidth = 130;

        // Transport controls: Play/Pause, Stop, -5s, -1f, +1f, +5s, Loop, Speed
        var transportRow = HorizontalRow("TransportRow", lower, 28);
        playPauseButton = MakeButton("PlayPause", transportRow, "Play", TogglePlayPause);
        stopButton = MakeButton("Stop", transportRow, "Stop", StopVideo);
        back5Button = MakeButton("Back5", transportRow, "<< -5s", () => SeekRelative(-5.0));
        prevFrameButton = MakeButton("PrevFrame", transportRow, "< -1f", () => StepFrame(-1));
        nextFrameButton = MakeButton("NextFrame", transportRow, "+1f >", () => StepFrame(1));
        fwd5Button = MakeButton("Fwd5", transportRow, "+5s >>", () => SeekRelative(5.0));
        loopButton = MakeButton("Loop", transportRow, "Loop: Off", ToggleLoop);
        speedButton = MakeButton("Speed", transportRow, "1.0x", CycleSpeed);

        // Volume + extract actions row
        var actionRow = HorizontalRow("ActionRow", lower, 26);
        var volLabel = Label("VolLabel", actionRow, "Vol", 12, TextAnchor.MiddleLeft);
        volLabel.color = UmaViewerPanelStyle.TextMuted;
        var volLabelLe = volLabel.gameObject.AddComponent<LayoutElement>();
        volLabelLe.preferredWidth = 28;
        volLabelLe.minWidth = 28;

        var volRect = Rect("Volume", actionRow);
        var volLe = volRect.gameObject.AddComponent<LayoutElement>();
        volLe.preferredWidth = 110;
        volLe.minWidth = 80;
        volumeSlider = GachaViewerTheme.Slider(volRect, 0f, 1f);
        volumeSlider.SetValueWithoutNotify(0.8f);
        volumeSlider.onValueChanged.AddListener(v => { if (videoAudio) videoAudio.volume = v; });

        extractButton = MakeButton("Extract", actionRow, "Extract video", () => Extract(0));
        extractAlphaButton = MakeButton("Extract alpha", actionRow, "Extract alpha", () => Extract(1));
        extractAlphaButton.gameObject.SetActive(false);
        folderButton = MakeButton("Folder", actionRow, "Open folder", OpenFolder);

        // Stream info scroll + status line
        var detailsRect = Rect("Streams", lower);
        var detailsLe = detailsRect.gameObject.AddComponent<LayoutElement>();
        detailsLe.flexibleHeight = 1;
        detailsLe.minHeight = 44;
        var detailsViewport = Rect("Viewport", detailsRect);
        Stretch(detailsViewport);
        detailsViewport.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        detailsViewport.gameObject.AddComponent<RectMask2D>();
        var detailsContent = Rect("Content", detailsViewport);
        detailsContent.anchorMin = new Vector2(0, 1);
        detailsContent.anchorMax = new Vector2(1, 1);
        detailsContent.pivot = new Vector2(0.5f, 1);
        detailsContent.sizeDelta = Vector2.zero;
        details = detailsContent.gameObject.AddComponent<Text>();
        details.font = font;
        details.fontSize = 12;
        details.lineSpacing = 1.1f;
        details.color = UmaViewerPanelStyle.TextPrimary;
        details.alignment = TextAnchor.UpperLeft;
        details.horizontalOverflow = HorizontalWrapMode.Wrap;
        details.verticalOverflow = VerticalWrapMode.Overflow;
        details.supportRichText = true;
        details.text = "Select a movie to play and inspect its streams.";
        detailsContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        detailsScroll = detailsRect.gameObject.AddComponent<ScrollRect>();
        detailsScroll.viewport = detailsViewport;
        detailsScroll.content = detailsContent;
        detailsScroll.horizontal = false;
        detailsScroll.vertical = true;

        detailStatus = Label("Detail status", lower, "", 11, TextAnchor.MiddleLeft);
        detailStatus.color = UmaViewerPanelStyle.TextMuted;
        var dsLe = detailStatus.gameObject.AddComponent<LayoutElement>();
        dsLe.preferredHeight = 18;
        dsLe.minHeight = 18;

        SetButtons(false);
        SetTransportInteractable(false);
        RefreshFilterButtons();
    }

    RectTransform HorizontalRow(string name, Transform parent, float height)
    {
        var row = Rect(name, parent);
        var le = row.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 5;
        hl.childControlWidth = true;
        hl.childControlHeight = true;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = true;
        return row;
    }

    void AttachScrubEvents(GameObject sliderObj)
    {
        var trigger = sliderObj.AddComponent<EventTrigger>();
        var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        down.callback.AddListener(_ => scrubbing = true);
        var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        up.callback.AddListener(_ =>
        {
            scrubbing = false;
            if (videoPlayer && videoPlayer.isPrepared && seekSlider)
                SeekTo(seekSlider.value);
        });
        trigger.triggers.Add(down);
        trigger.triggers.Add(up);
    }

    void OnSeekSliderChanged(float value)
    {
        if (updatingSlider || !videoPlayer || !videoPlayer.isPrepared) return;
        SeekTo(value);
    }

    void TogglePlayPause()
    {
        if (!videoPlayer) return;
        if (!videoPlayer.isPrepared)
        {
            if (selected != null) StartPlaybackFor(selected);
            return;
        }
        if (videoPlayer.isPlaying) videoPlayer.Pause();
        else videoPlayer.Play();
        RefreshPlayPauseLabel();
    }

    void StopVideo()
    {
        if (videoPlayer)
        {
            videoPlayer.Stop();
            videoPlayer.time = 0;
        }
        if (seekSlider)
        {
            updatingSlider = true;
            seekSlider.SetValueWithoutNotify(0);
            updatingSlider = false;
        }
        UpdateTimeReadout(0, videoPlayer && videoPlayer.isPrepared ? videoPlayer.length : 0);
        RefreshPlayPauseLabel();
    }

    void SeekRelative(double deltaSeconds)
    {
        if (!videoPlayer || !videoPlayer.isPrepared) return;
        SeekTo(videoPlayer.time + deltaSeconds);
    }

    void StepFrame(int deltaFrames)
    {
        if (!videoPlayer || !videoPlayer.isPrepared) return;
        if (videoPlayer.isPlaying) videoPlayer.Pause();
        double fps = cachedFrameRate > 1.0 ? cachedFrameRate : 30.0;
        if (deltaFrames == 1 && videoPlayer.canStep)
        {
            videoPlayer.StepForward();
        }
        else
        {
            SeekTo(videoPlayer.time + deltaFrames / fps);
        }
        RefreshPlayPauseLabel();
    }

    void SeekTo(double targetSeconds)
    {
        if (!videoPlayer || !videoPlayer.isPrepared) return;
        double duration = videoPlayer.length > 0.001 ? videoPlayer.length : 0.0;
        double clamped = Math.Max(0.0, Math.Min(duration, targetSeconds));
        videoPlayer.time = clamped;
        UpdateTimeReadout(clamped, duration);
    }

    void ToggleLoop()
    {
        loopEnabled = !loopEnabled;
        if (videoPlayer) videoPlayer.isLooping = loopEnabled;
        var label = loopButton ? loopButton.GetComponentInChildren<Text>(true) : null;
        if (label) label.text = loopEnabled ? "Loop: On" : "Loop: Off";
    }

    void CycleSpeed()
    {
        speedIndex = (speedIndex + 1) % SpeedPresets.Length;
        float speed = SpeedPresets[speedIndex];
        if (videoPlayer && videoPlayer.canSetPlaybackSpeed) videoPlayer.playbackSpeed = speed;
        var label = speedButton ? speedButton.GetComponentInChildren<Text>(true) : null;
        if (label) label.text = speed.ToString("0.0", CultureInfo.InvariantCulture) + "x";
    }

    void RefreshPlayPauseLabel()
    {
        var label = playPauseButton ? playPauseButton.GetComponentInChildren<Text>(true) : null;
        if (!label) return;
        label.text = videoPlayer && videoPlayer.isPlaying ? "Pause" : "Play";
    }

    void UpdateTimeReadout(double current, double duration)
    {
        if (!timeLabel) return;
        timeLabel.text = FormatTime(current) + " / " + FormatTime(duration);
    }

    static string FormatTime(double seconds)
    {
        if (double.IsNaN(seconds) || seconds < 0) seconds = 0;
        int mins = (int)(seconds / 60.0);
        double rem = seconds - mins * 60.0;
        return mins.ToString(CultureInfo.InvariantCulture) + ":" + rem.ToString("00.0", CultureInfo.InvariantCulture);
    }

    void CancelLoading()
    {
        if (loadRoutine != null)
        {
            StopCoroutine(loadRoutine);
            loadRoutine = null;
        }
        if (transcodeCts != null)
        {
            try { transcodeCts.Cancel(); } catch (ObjectDisposedException) { }
            transcodeCts.Dispose();
            transcodeCts = null;
        }
        UmaViewerPanelStyle.HideLoading();
    }

    void LoadCatalog()
    {
        if (!ui) return;
        try
        {
            var main = UmaViewerMain.Instance;
            var assets = main ? main.AbList : null;
            if (assets == null || assets.Count == 0)
            {
                if (status) status.text = "The asset list is not loaded.";
                return;
            }

            SetCatalog(MovieCatalog.Read(assets.Values));
            catalogLoaded = true;
        }
        catch (Exception exception)
        {
            if (status) status.text = "Movies unavailable: " + exception.Message;
        }
    }

    public void SetCatalog(IReadOnlyList<MovieEntry> entries)
    {
        catalog.Clear();
        if (entries != null) catalog.AddRange(entries);
        RefreshRows();
    }

    public void SetFilter(MovieCategory? value)
    {
        filter = value;
        RefreshFilterButtons();
        RefreshRows();
    }

    void RefreshFilterButtons()
    {
        for (int i = 0; i < filterButtons.Count; i++)
        {
            if (!filterButtons[i]) continue;
            bool active = filters[i] == filter;
            filterButtons[i].interactable = !active;
            UmaViewerPanelStyle.SetTabState(filterButtons[i], active);
        }
    }

    void RefreshRows()
    {
        if (!listContent) return;
        for (int i = listContent.childCount - 1; i >= 0; i--)
        {
            var child = listContent.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        rows.Clear();

        string query = search ? (search.text ?? string.Empty).Trim() : string.Empty;
        var visible = catalog.Where(entry => (filter == null || entry.Category == filter)
            && (string.IsNullOrEmpty(query)
                || entry.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.FileName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.AssetName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        int total = filter == null ? catalog.Count : catalog.Count(entry => entry.Category == filter);

        for (int i = 0; i < visible.Count && i < RowLimit; i++) rows.Add(MakeRow(visible[i]));

        if (status)
        {
            long bytes = 0;
            for (int i = 0; i < visible.Count; i++) bytes += visible[i].Size;
            string noun = total == 1 ? " movie" : " movies";
            status.text = query.Length == 0
                ? total + noun + " · " + FormatSize(bytes)
                : visible.Count + " of " + total + noun + " · " + FormatSize(bytes);
            if (visible.Count > RowLimit) status.text += " · showing first " + RowLimit;
        }
    }

    GameObject MakeRow(MovieEntry entry)
        => UmaViewerPanelStyle.CreateListRow(ui, listContent, "Movie " + entry.FileName,
            entry.DisplayName, entry.CategoryName + " · " + FormatSize(entry.Size),
            null, 48f, font, () => Select(entry), out _);

    void Select(MovieEntry entry)
    {
        selected = entry;
        title.text = entry.DisplayName;
        meta.text = entry.CategoryName + " · " + entry.FileName;
        details.text = "Reading " + entry.FileName + "...";
        detailStatus.text = entry.AssetName;
        if (detailsScroll) detailsScroll.verticalNormalizedPosition = 1f;

        if (entry.Asset == null || !File.Exists(entry.Asset.Path))
        {
            CancelLoading();
            StopVideo();
            SetButtons(false);
            SetTransportInteractable(false);
            details.text = "This movie is indexed in the asset list but not downloaded locally.\n\n" + entry.AssetName;
            return;
        }

        UsmMovie movie = Probe(entry);
        if (movie == null)
        {
            CancelLoading();
            StopVideo();
            SetButtons(false);
            SetTransportInteractable(false);
            probeErrors.TryGetValue(entry.AssetName, out string error);
            details.text = "Could not parse " + entry.FileName + ".\n\n" + error;
            return;
        }

        if (movie.MainVideo != null && movie.MainVideo.FrameRate > 1.0)
            cachedFrameRate = movie.MainVideo.FrameRate;
        details.text = Describe(entry, movie);
        SetButtons(movie.Video.Count > 0, movie.Video.Count > 1);
        StartPlaybackFor(entry);
    }

    void StartPlaybackFor(MovieEntry entry)
    {
        CancelLoading();
        StopVideo();
        EnsureVideoPlayer();
        if (entry == null || !probes.TryGetValue(entry.AssetName, out var movie) || movie == null || movie.MainVideo == null)
            return;

        if (isActiveAndEnabled)
            loadRoutine = StartCoroutine(PrepareAndPlayRoutine(entry, movie));
    }

    IEnumerator PrepareAndPlayRoutine(MovieEntry entry, UsmMovie movie)
    {
        SetTransportInteractable(false);
        if (videoView) videoView.enabled = false;
        if (detailStatus) detailStatus.text = "Preparing " + entry.FileName + " for playback...";
        UmaViewerPanelStyle.ShowLoading(1, 3, "Preparing " + entry.FileName);

        transcodeCts = new CancellationTokenSource();
        var task = UsmVideoTranscoder.PreparePlayableMp4Async(movie, CacheFolder, transcodeCts.Token);
        while (!task.IsCompleted) yield return null;

        loadRoutine = null;
        if (selected != entry)
        {
            UmaViewerPanelStyle.HideLoading();
            yield break;
        }

        if (task.IsCanceled)
        {
            UmaViewerPanelStyle.HideLoading();
            yield break;
        }
        if (task.IsFaulted)
        {
            UmaViewerPanelStyle.HideLoading();
            var err = task.Exception?.GetBaseException()?.Message ?? "Unknown transcoding error.";
            if (detailStatus) detailStatus.text = err;
            yield break;
        }

        currentMp4Path = task.Result;
        if (string.IsNullOrEmpty(currentMp4Path) || !File.Exists(currentMp4Path))
        {
            UmaViewerPanelStyle.HideLoading();
            if (detailStatus) detailStatus.text = "Cached MP4 missing after transcode.";
            yield break;
        }

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = new Uri(currentMp4Path).AbsoluteUri;
        if (detailStatus) detailStatus.text = "Loading video into player...";
        UmaViewerPanelStyle.ShowLoading(2, 3, "Loading " + entry.FileName);
        videoPlayer.Prepare();
    }

    UsmMovie Probe(MovieEntry entry)
    {
        if (probes.TryGetValue(entry.AssetName, out var cached)) return cached;
        if (probeErrors.ContainsKey(entry.AssetName)) return null;

        string path = entry.Asset != null ? entry.Asset.Path : null;
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            probeErrors[entry.AssetName] = "File not found.";
            return null;
        }

        if (UsmReader.TryRead(path, out var movie, out string error))
        {
            movie.Name = entry.AssetName;
            probes[entry.AssetName] = movie;
            return movie;
        }

        probeErrors[entry.AssetName] = error;
        return null;
    }

    static string Describe(MovieEntry entry, UsmMovie movie)
    {
        var text = new StringBuilder();
        text.Append("<b>Asset:</b> ").Append(entry.AssetName)
            .Append("  |  <b>Size:</b> ").Append(FormatSize(entry.Size)).Append("\n");

        for (int i = 0; i < movie.Video.Count; i++)
        {
            var video = movie.Video[i];
            text.Append("<b>").Append(i == 0 ? "Video" : "Alpha " + i).Append(":</b> ")
                .Append(video.CodecName).Append(" · ").Append(video.Width).Append('x').Append(video.Height)
                .Append(" · ").Append(video.FrameRate.ToString("0.##", CultureInfo.InvariantCulture)).Append(" fps · ")
                .Append(video.Frames).Append(" frames (").Append(video.Duration.ToString("0.00", CultureInfo.InvariantCulture)).Append(" s)\n");
        }

        for (int i = 0; i < movie.Audio.Count; i++)
        {
            var audio = movie.Audio[i];
            text.Append("<b>Audio ").Append(i + 1).Append(":</b> ")
                .Append(audio.CodecName).Append(" · ").Append(audio.SampleRate).Append(" Hz · ")
                .Append(audio.Channels).Append(" ch (").Append(audio.Duration.ToString("0.00", CultureInfo.InvariantCulture)).Append(" s)\n");
        }

        if (movie.MainVideo != null)
            text.Append(movie.MainVideo.PlaybackNote);
        return text.ToString();
    }

    void Extract(int track)
    {
        if (selected == null || !probes.TryGetValue(selected.AssetName, out var movie) || movie == null) return;
        UmaViewerPanelStyle.ShowLoading(1, 2, "Extracting " + selected.FileName);
        try
        {
            string file = UsmReader.ExtractVideo(movie, track, OutputFolder, UsmReader.DefaultCriKey, true);
            long size = new FileInfo(file).Length;
            detailStatus.text = "Extracted " + Path.GetFileName(file) + " (" + FormatSize(size) + ")";
        }
        catch (Exception exception)
        {
            detailStatus.text = "Extraction failed: " + exception.Message;
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
    }

    void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(OutputFolder);
            Application.OpenURL("file://" + OutputFolder.Replace('\\', '/'));
        }
        catch (Exception exception)
        {
            detailStatus.text = "Could not open the folder: " + exception.Message;
        }
    }

    void SetButtons(bool canExtract, bool hasAlpha = false)
    {
        if (extractButton) extractButton.interactable = canExtract;
        if (extractAlphaButton)
        {
            extractAlphaButton.gameObject.SetActive(hasAlpha);
            extractAlphaButton.interactable = hasAlpha;
        }
        if (folderButton) folderButton.interactable = true;
    }

    void SetTransportInteractable(bool ready)
    {
        if (playPauseButton) playPauseButton.interactable = selected != null;
        if (stopButton) stopButton.interactable = ready;
        if (back5Button) back5Button.interactable = ready;
        if (prevFrameButton) prevFrameButton.interactable = ready;
        if (nextFrameButton) nextFrameButton.interactable = ready;
        if (fwd5Button) fwd5Button.interactable = ready;
        if (seekSlider) seekSlider.interactable = ready;
        RefreshPlayPauseLabel();
    }

    static string FormatSize(long bytes)
    {
        if (bytes <= 0) return "0 MB";
        if (bytes < 1024 * 1024) return (bytes / 1024f).ToString("0.0") + " KB";
        if (bytes < 1024L * 1024 * 1024) return (bytes / (1024f * 1024f)).ToString("0.0") + " MB";
        return (bytes / (1024f * 1024f * 1024f)).ToString("0.00") + " GB";
    }

    static Transform Find(Transform root, string path)
    {
        var found = root.Find(path);
        if (found) return found;
        var parts = path.Split('/');
        string leaf = parts[parts.Length - 1];
        return root.GetComponentsInChildren<Transform>(true)
            .FirstOrDefault(t => t.name == leaf && t.parent && t.parent.name == parts[parts.Length - 2]);
    }

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
        => UmaViewerPanelStyle.CreateLabel(name, parent, value, font, size, anchor, UmaViewerPanelStyle.TextPrimary);

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
    {
        var btn = UmaViewerPanelStyle.CreateActionButton(name, parent, value, font, clicked, 12);
        var le = btn.gameObject.AddComponent<LayoutElement>();
        le.flexibleWidth = 1;
        le.minWidth = 52;
        return btn;
    }

    static RectTransform Rect(string name, Transform parent)
        => UmaViewerPanelStyle.CreateRect(name, parent);

    static void Stretch(RectTransform rect) => UmaViewerPanelStyle.Stretch(rect);

    static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
        => UmaViewerPanelStyle.Stretch(rect, left, top, right, bottom);
}
