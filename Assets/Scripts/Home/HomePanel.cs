using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Home tab. The left pane is a paged index of the authored home_story_trigger rows;
/// the right pane shows the selected talk's transcript, voice cues and asset availability. The
/// stage behind the panes is the authored home environment and camera/character layouts, so
/// selecting a talk places its characters on the authored stand and switches to its camera.
/// </summary>
public sealed class HomePanel : MonoBehaviour
{
    UmaViewerUI ui;
    HomeStage stage;
    StoryVoicePlayer voicePlayer;
    Font font;
    bool initialized;
    bool catalogLoaded;
    int page;
    HomeTalkEntry selected;
    StoryTimeline timeline;
    StoryLine selectedLine;
    Coroutine playback;

    readonly List<HomeTalkEntry> catalog = new List<HomeTalkEntry>();
    readonly List<HomeTalkEntry> filtered = new List<HomeTalkEntry>();
    readonly List<HomeTalkEntry> pageEntries = new List<HomeTalkEntry>();
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Text> rowLabels = new List<Text>();
    readonly List<GameObject> lineRows = new List<GameObject>();
    readonly List<Image> lineBackgrounds = new List<Image>();

    ScrollRect listScroll, transcriptScroll;
    RectTransform listContent, transcriptContent;
    InputField search;
    Text status, pageLabel, detailTitle, detailMeta, cameraLabel, transcriptMessage;
    Text voiceStatus, stageStatus;
    Button prevButton, nextButton, playAllButton, stopButton, voiceDownload;
    Button timelineDownload, lipSyncDownload, cameraPrev, cameraNext;

    public static HomePanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Home)
        {
            owner.Home.Initialize(owner);
            return owner.Home;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Home] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Home");
        if (existing)
        {
            var adopted = existing.GetComponent<HomePanel>() ?? existing.gameObject.AddComponent<HomePanel>();
            adopted.Initialize(owner);
            owner.Home = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Home", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var backdrop = root.GetComponent<Image>();
        backdrop.color = new Color(0f, 0f, 0f, 0f);
        backdrop.raycastTarget = false;
        var panel = root.AddComponent<HomePanel>();
        panel.Initialize(owner);
        owner.Home = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Home", "Scenes");
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        var prefab = ui.UmaContainerLivePrefab ? ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>() : null;
        if (prefab && prefab.Text) font = prefab.Text.font;
        if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        stage = new GameObject("Home Stage").AddComponent<HomeStage>();
        stage.gameObject.SetActive(false);
        voicePlayer = gameObject.AddComponent<StoryVoicePlayer>();
        Build();
        initialized = true;
    }

    void OnEnable()
    {
        if (!initialized && ui) Initialize(ui);
        if (!initialized) return;
        if (stage)
        {
            stage.gameObject.SetActive(true);
            stage.Show(null);
        }
        if (!catalogLoaded) LoadCatalog();
        else RefreshRows();
    }

    void OnDisable()
    {
        StopPlayback();
        if (voicePlayer) voicePlayer.Stop();
        if (stage)
        {
            stage.Hide();
            stage.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        StopPlayback();
        if (voicePlayer) voicePlayer.Stop();
        if (stage)
        {
            stage.Hide();
            Destroy(stage.gameObject);
        }
    }

    void Build()
    {
        BuildList();
        BuildDetail();
        BuildStageStatus();
    }

    void BuildList()
    {
        var left = Rect("List", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(378, -64);
        var image = left.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(image);

        var searchRect = Rect("Search", left);
        Top(searchRect, 10, 30);
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find a talk, camera or character id", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ => ApplySearch());

        var listViewport = Rect("Talks", left);
        listViewport.anchorMin = Vector2.zero;
        listViewport.anchorMax = Vector2.one;
        listViewport.offsetMin = new Vector2(8, 62);
        listViewport.offsetMax = new Vector2(-8, -48);
        listContent = SetupScroll(listViewport, out listScroll);

        var pager = Rect("Pager", left);
        pager.anchorMin = new Vector2(0, 0);
        pager.anchorMax = new Vector2(1, 0);
        pager.pivot = new Vector2(0.5f, 0);
        pager.sizeDelta = new Vector2(0, 30);
        pager.anchoredPosition = Vector2.zero;

        // The panel covers the whole canvas, so a header here would sit on top of the top bar
        // and eat its clicks; the catalog status belongs inside the column instead.
        status = Label("Status", left, "Loading home talks...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(10, 36);
        status.rectTransform.offsetMax = new Vector2(-10, 56);
        prevButton = MakeButton("Previous", pager, "Prev", () => SetPage(page - 1));
        var prevRect = (RectTransform)prevButton.transform;
        prevRect.anchorMin = new Vector2(0, 0);
        prevRect.anchorMax = new Vector2(0, 1);
        prevRect.pivot = new Vector2(0, 0.5f);
        prevRect.sizeDelta = new Vector2(64, 0);
        prevRect.anchoredPosition = new Vector2(8, 0);
        pageLabel = Label("Page", pager, "", 13, TextAnchor.MiddleCenter);
        Stretch(pageLabel.rectTransform, 78, 0, 78, 0);
        nextButton = MakeButton("Next", pager, "Next", () => SetPage(page + 1));
        var nextRect = (RectTransform)nextButton.transform;
        nextRect.anchorMin = new Vector2(1, 0);
        nextRect.anchorMax = new Vector2(1, 1);
        nextRect.pivot = new Vector2(1, 0.5f);
        nextRect.sizeDelta = new Vector2(64, 0);
        nextRect.anchoredPosition = new Vector2(-8, 0);
    }

    void BuildDetail()
    {
        var right = Rect("Detail", transform);
        right.anchorMin = new Vector2(1, 0);
        right.anchorMax = new Vector2(1, 1);
        right.pivot = new Vector2(1, 0.5f);
        right.offsetMin = new Vector2(-478, 18);
        right.offsetMax = new Vector2(-18, -64);
        var image = right.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(image);

        detailTitle = Label("Title", right, "Home talk", 18, TextAnchor.UpperLeft);
        Top(detailTitle.rectTransform, 10, 28);
        detailMeta = Label("Meta", right, "Select a talk to read it, play its voice and place its characters.",
            12, TextAnchor.UpperLeft);
        Top(detailMeta.rectTransform, 40, 62);
        detailMeta.horizontalOverflow = HorizontalWrapMode.Wrap;
        detailMeta.verticalOverflow = VerticalWrapMode.Truncate;

        var cameraRow = Rect("Camera", right);
        Top(cameraRow, 106, 26);
        cameraPrev = MakeButton("CameraPrev", cameraRow, "<", () => CycleCamera(-1));
        var cp = (RectTransform)cameraPrev.transform;
        cp.anchorMin = new Vector2(0, 0); cp.anchorMax = new Vector2(0, 1);
        cp.pivot = new Vector2(0, 0.5f); cp.sizeDelta = new Vector2(26, 0); cp.anchoredPosition = Vector2.zero;
        cameraLabel = Label("CameraName", cameraRow, "Mypage", 13, TextAnchor.MiddleCenter);
        Stretch(cameraLabel.rectTransform, 30, 0, 30, 0);
        cameraNext = MakeButton("CameraNext", cameraRow, ">", () => CycleCamera(1));
        var cn = (RectTransform)cameraNext.transform;
        cn.anchorMin = new Vector2(1, 0); cn.anchorMax = new Vector2(1, 1);
        cn.pivot = new Vector2(1, 0.5f); cn.sizeDelta = new Vector2(26, 0); cn.anchoredPosition = Vector2.zero;

        playAllButton = MakeButton("PlayAll", right, "Play all", PlayAll);
        var playRect = (RectTransform)playAllButton.transform;
        playRect.anchorMin = new Vector2(0, 1);
        playRect.anchorMax = new Vector2(0, 1);
        playRect.pivot = new Vector2(0, 1);
        playRect.sizeDelta = new Vector2(88, 26);
        playRect.anchoredPosition = new Vector2(10, -140);
        stopButton = MakeButton("Stop", right, "Stop", StopPlayback);
        var stopRect = (RectTransform)stopButton.transform;
        stopRect.anchorMin = new Vector2(0, 1);
        stopRect.anchorMax = new Vector2(0, 1);
        stopRect.pivot = new Vector2(0, 1);
        stopRect.sizeDelta = new Vector2(64, 26);
        stopRect.anchoredPosition = new Vector2(104, -140);
        voiceStatus = Label("VoiceStatus", right, "", 12, TextAnchor.MiddleLeft);
        voiceStatus.rectTransform.anchorMin = new Vector2(0, 1);
        voiceStatus.rectTransform.anchorMax = new Vector2(1, 1);
        voiceStatus.rectTransform.pivot = new Vector2(0.5f, 1);
        voiceStatus.rectTransform.sizeDelta = new Vector2(-20, 22);
        voiceStatus.rectTransform.anchoredPosition = new Vector2(0, -170);

        var transcriptViewport = Rect("Transcript", right);
        transcriptViewport.anchorMin = Vector2.zero;
        transcriptViewport.anchorMax = Vector2.one;
        transcriptViewport.offsetMin = new Vector2(8, 76);
        transcriptViewport.offsetMax = new Vector2(-8, -196);
        transcriptContent = SetupScroll(transcriptViewport, out transcriptScroll);

        transcriptMessage = Label("Message", transcriptViewport, "", 13, TextAnchor.UpperLeft);
        Stretch(transcriptMessage.rectTransform, 8, 8, 8, 8);
        transcriptMessage.color = new Color(1, 1, 1, 0.7f);
        transcriptMessage.gameObject.SetActive(false);

        var downloads = Rect("Downloads", right);
        downloads.anchorMin = new Vector2(0, 0);
        downloads.anchorMax = new Vector2(1, 0);
        downloads.pivot = new Vector2(0.5f, 0);
        downloads.sizeDelta = new Vector2(0, 68);
        downloads.anchoredPosition = Vector2.zero;
        timelineDownload = MakeButton("TimelineDownload", downloads, "Download timeline", DownloadTimeline);
        var td = (RectTransform)timelineDownload.transform;
        td.anchorMin = new Vector2(0, 1); td.anchorMax = new Vector2(0, 1);
        td.pivot = new Vector2(0, 1); td.sizeDelta = new Vector2(142, 26);
        td.anchoredPosition = new Vector2(10, -4);
        lipSyncDownload = MakeButton("LipSyncDownload", downloads, "Download lipsync", DownloadLipSync);
        var ld = (RectTransform)lipSyncDownload.transform;
        ld.anchorMin = new Vector2(0, 1); ld.anchorMax = new Vector2(0, 1);
        ld.pivot = new Vector2(0, 1); ld.sizeDelta = new Vector2(136, 26);
        ld.anchoredPosition = new Vector2(158, -4);
        voiceDownload = MakeButton("VoiceDownload", downloads, "Download voice", DownloadVoice);
        var vd = (RectTransform)voiceDownload.transform;
        vd.anchorMin = new Vector2(0, 1); vd.anchorMax = new Vector2(0, 1);
        vd.pivot = new Vector2(0, 1); vd.sizeDelta = new Vector2(130, 26);
        vd.anchoredPosition = new Vector2(300, -4);
        timelineDownload.gameObject.SetActive(false);
        lipSyncDownload.gameObject.SetActive(false);
        voiceDownload.gameObject.SetActive(false);
    }

    void BuildStageStatus()
    {
        stageStatus = Label("StageStatus", transform, "", 12, TextAnchor.MiddleCenter);
        stageStatus.rectTransform.anchorMin = new Vector2(0, 0);
        stageStatus.rectTransform.anchorMax = new Vector2(1, 0);
        stageStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        stageStatus.rectTransform.sizeDelta = new Vector2(-1000, 24);
        stageStatus.rectTransform.anchoredPosition = new Vector2(0, 18);
        stageStatus.color = new Color(1, 1, 1, 0.72f);
    }

    void LoadCatalog()
    {
        catalogLoaded = true;
        catalog.Clear();
        filtered.Clear();
        try
        {
            var main = UmaViewerMain.Instance;
            var database = UmaDatabaseController.Instance;
            if (main == null || main.AbList == null) throw new InvalidOperationException("The asset list is not loaded.");
            if (database == null) throw new InvalidOperationException("The database is not open.");
            var triggers = database.ReadHomeStoryTriggers();
            var entries = HomeTalkCatalog.Build(triggers, main.Characters, main.AbList,
                key => main.AbList.TryGetValue(key, out var asset) && asset != null && File.Exists(asset.Path));
            catalog.AddRange(entries);
            filtered.AddRange(entries);
            voicePlayer.Initialize(main.AbList);
            int timelines = entries.Count(entry => entry.TimelineAvailable);
            int lipsync = entries.Count(entry => entry.LipSyncAvailable);
            status.text = entries.Count.ToString(CultureInfo.InvariantCulture) + " talks · "
                + timelines.ToString(CultureInfo.InvariantCulture) + " timelines installed · "
                + lipsync.ToString(CultureInfo.InvariantCulture) + " lipsync installed";
            RefreshRows();
            RefreshDetail();
        }
        catch (Exception exception)
        {
            status.text = "Could not load home talks: " + exception.Message;
            Debug.LogError("[Home] " + exception);
        }
    }

    void ApplySearch()
    {
        string query = search ? search.text : null;
        filtered.Clear();
        for (int i = 0; i < catalog.Count; i++)
            if (HomeTalkCatalog.Matches(catalog[i], query)) filtered.Add(catalog[i]);
        page = 0;
        RefreshRows();
    }

    void SetPage(int value)
    {
        page = HomeTalkCatalog.ClampPage(value, filtered.Count);
        RefreshRows();
    }

    void RefreshRows()
    {
        ClearRows(rows);
        rowLabels.Clear();
        pageEntries.Clear();
        page = HomeTalkCatalog.ClampPage(page, filtered.Count);
        int start = page * HomeTalkCatalog.PageSize;
        int count = Math.Min(HomeTalkCatalog.PageSize, Math.Max(0, filtered.Count - start));
        for (int i = 0; i < count; i++)
        {
            var entry = filtered[start + i];
            pageEntries.Add(entry);
            var row = Rect("Talk " + entry.Id, listContent);
            var image = row.gameObject.AddComponent<Image>();
            GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1,
                new Color(1, 1, 1, entry.TimelineAvailable ? 0.8f : 0.55f));
            var button = row.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.colors = GachaViewerTheme.Tints;
            var label = Label("Label", row, RowText(entry), 12, TextAnchor.MiddleLeft);
            Stretch(label.rectTransform, 8, 2, 8, 2);
            label.color = new Color(0.16f, 0.14f, 0.12f, 1);
            button.onClick.AddListener(() => Select(entry));
            rows.Add(row.gameObject);
            rowLabels.Add(label);
        }
        int pages = HomeTalkCatalog.PageCount(filtered.Count);
        if (pageLabel) pageLabel.text = "Page " + (page + 1).ToString(CultureInfo.InvariantCulture)
            + "/" + pages.ToString(CultureInfo.InvariantCulture) + "  (" + filtered.Count.ToString(CultureInfo.InvariantCulture) + ")";
        if (prevButton) prevButton.interactable = page > 0;
        if (nextButton) nextButton.interactable = page < pages - 1;
        UpdateRowSelection();
    }

    string RowText(HomeTalkEntry entry)
    {
        string marker = entry.TimelineAvailable ? "● " : "○ ";
        string camera = entry.CameraName;
        string title = string.IsNullOrEmpty(entry.Title) ? "Talk " + entry.StoryId : entry.Title;
        return marker + title + "  ·  " + camera + "  ·  " + entry.StoryId;
    }

    void UpdateRowSelection()
    {
        for (int i = 0; i < rowLabels.Count && i < pageEntries.Count; i++)
        {
            bool active = ReferenceEquals(pageEntries[i], selected);
            rowLabels[i].color = active
                ? new Color(0.62f, 0.38f, 0.05f, 1)
                : new Color(0.16f, 0.14f, 0.12f, 1);
        }
    }

    void Select(HomeTalkEntry entry)
    {
        if (entry == null) return;
        StopPlayback();
        selected = entry;
        UpdateRowSelection();
        ReadTimeline(entry);
        RefreshDetail();
        if (stage)
        {
            stage.Show(entry);
            if (stageStatus) stageStatus.text = "Home stage: " + entry.CameraName + " · "
                + entry.CharaIds.Length.ToString(CultureInfo.InvariantCulture) + " character(s)";
        }
    }

    void ReadTimeline(HomeTalkEntry entry)
    {
        timeline = null;
        selectedLine = null;
        ClearLineRows();
        if (entry == null) return;
        if (!entry.TimelineAvailable)
        {
            ShowTranscriptMessage("The timeline asset is not installed. Use Download timeline.");
            return;
        }
        try
        {
            var main = UmaViewerMain.Instance;
            using (var reader = new StoryTimelineReader(main.AbList))
                timeline = reader.ReadAsset(entry.TimelineAsset, entry.StoryId);
        }
        catch (Exception exception)
        {
            ShowTranscriptMessage("Could not read the timeline: " + exception.Message);
            Debug.LogWarning("[Home] " + exception.Message);
            return;
        }
        if (timeline == null || timeline.Lines.Count == 0)
        {
            ShowTranscriptMessage("This talk has no text clips.");
            return;
        }
        for (int i = 0; i < timeline.Lines.Count; i++)
        {
            int index = i;
            var line = timeline.Lines[i];
            var row = Rect("Line " + i, transcriptContent);
            var background = row.gameObject.AddComponent<Image>();
            background.color = new Color(0.12f, 0.11f, 0.09f, 0.16f);
            var button = row.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.colors = GachaViewerTheme.Tints;
            button.onClick.AddListener(() => SelectLine(index, false));
            var label = Label("Text", row, Speaker(line) + line.Text, 12, TextAnchor.UpperLeft);
            Stretch(label.rectTransform, 8, 3, 34, 3);
            label.color = new Color(0.12f, 0.11f, 0.09f, 1);
            var play = MakeButton("Play", row, ">", () => SelectLine(index, true));
            var playRect = (RectTransform)play.transform;
            playRect.anchorMin = new Vector2(1, 0.5f);
            playRect.anchorMax = new Vector2(1, 0.5f);
            playRect.pivot = new Vector2(1, 0.5f);
            playRect.sizeDelta = new Vector2(24, 22);
            playRect.anchoredPosition = new Vector2(-4, 0);
            lineRows.Add(row.gameObject);
            lineBackgrounds.Add(background);
        }
        if (transcriptMessage) transcriptMessage.gameObject.SetActive(false);
        SelectLine(0, false);
    }

    static string Speaker(StoryLine line)
    {
        if (line == null) return string.Empty;
        if (!string.IsNullOrEmpty(line.Speaker)) return line.Speaker + ": ";
        return line.CharaId > 0 ? line.CharaId.ToString(CultureInfo.InvariantCulture) + ": " : string.Empty;
    }

    void RefreshDetail()
    {
        if (selected == null)
        {
            detailTitle.text = "Home talk";
            detailMeta.text = "Select a talk to read it, play its voice and place its characters.";
            cameraLabel.text = stage ? stage.CurrentCamera ?? "Mypage" : "Mypage";
            timelineDownload.gameObject.SetActive(false);
            lipSyncDownload.gameObject.SetActive(false);
            voiceDownload.gameObject.SetActive(false);
            voiceStatus.text = string.Empty;
            return;
        }

        detailTitle.text = selected.Title + "  #" + selected.StoryId.ToString(CultureInfo.InvariantCulture);
        detailMeta.text = "Event " + selected.EventId.ToString(CultureInfo.InvariantCulture)
            + " · talk " + selected.Num.ToString(CultureInfo.InvariantCulture)
            + " · camera " + selected.CameraName
            + " · " + selected.CharaIds.Length.ToString(CultureInfo.InvariantCulture) + " character(s)"
            + "\nTimeline: " + (selected.TimelineAvailable ? "installed" : "not installed")
            + "  ·  Lipsync: " + (selected.LipSyncAvailable ? "installed" : "not installed");
        cameraLabel.text = stage ? stage.CurrentCamera ?? selected.CameraName : selected.CameraName;
        timelineDownload.gameObject.SetActive(!selected.TimelineAvailable);
        lipSyncDownload.gameObject.SetActive(!selected.LipSyncAvailable);
        voiceDownload.gameObject.SetActive(false);
        voiceStatus.text = selectedLine != null && StoryVoiceCatalog.HasVoice(selectedLine)
            ? "Voice sheet " + selected.VoiceSheet + " · cue " + selectedLine.CueId.ToString(CultureInfo.InvariantCulture)
            : "Select a line with a voice cue.";
    }

    void SelectLine(int index, bool playVoice)
    {
        if (timeline == null || index < 0 || index >= timeline.Lines.Count) return;
        selectedLine = timeline.Lines[index];
        for (int i = 0; i < lineBackgrounds.Count; i++)
            lineBackgrounds[i].color = i == index
                ? new Color(0.9f, 0.72f, 0.3f, 0.34f)
                : new Color(0.12f, 0.11f, 0.09f, 0.16f);
        if (!playVoice) return;
        if (selected == null) return;
        bool played = voicePlayer.Play(selectedLine, selected.StoryId);
        if (!played)
        {
            voiceStatus.text = voicePlayer.LastError;
            if (voicePlayer.MissingBank != null) voiceDownload.gameObject.SetActive(true);
        }
        else
        {
            voiceStatus.text = "Playing " + selectedLine.VoiceSheetId + " cue " + selectedLine.CueId.ToString(CultureInfo.InvariantCulture);
            voiceDownload.gameObject.SetActive(false);
        }
    }

    void PlayAll()
    {
        if (timeline == null || timeline.Lines.Count == 0) return;
        StopPlayback();
        playback = StartCoroutine(PlayAllRoutine());
    }

    IEnumerator PlayAllRoutine()
    {
        SetButtonLabel(playAllButton, "Playing...");
        for (int i = 0; i < timeline.Lines.Count; i++)
        {
            SelectLine(i, true);
            float duration = Mathf.Max(0.8f, timeline.Lines[i].ClipLength / 30f);
            float until = Time.unscaledTime + duration;
            while (Time.unscaledTime < until || voicePlayer.IsPlaying)
                yield return null;
            yield return null;
        }
        playback = null;
        SetButtonLabel(playAllButton, "Play all");
    }

    void StopPlayback()
    {
        if (playback != null)
        {
            StopCoroutine(playback);
            playback = null;
        }
        if (voicePlayer) voicePlayer.Stop();
        SetButtonLabel(playAllButton, "Play all");
    }

    void CycleCamera(int delta)
    {
        if (stage == null) return;
        string current = stage.CurrentCamera ?? (selected != null ? selected.CameraName : "Mypage");
        int index = Array.FindIndex(HomeTalkCatalog.CameraNames,
            name => string.Equals(name, current, StringComparison.OrdinalIgnoreCase));
        if (index < 0) index = 0;
        int next = (index + delta + HomeTalkCatalog.CameraNames.Length) % HomeTalkCatalog.CameraNames.Length;
        string target = HomeTalkCatalog.CameraNames[next];
        if (stage.ApplyCamera(target)) cameraLabel.text = target;
        else if (stageStatus) stageStatus.text = "Camera locator not found: " + target;
    }

    void DownloadTimeline()
    {
        if (selected == null) return;
        Download(selected.TimelineAsset, () =>
        {
            selected.TimelineAvailable = true;
            ReadTimeline(selected);
            RefreshDetail();
        });
    }

    void DownloadLipSync()
    {
        if (selected == null) return;
        Download(selected.LipSyncAsset, () =>
        {
            selected.LipSyncAvailable = true;
            RefreshDetail();
        });
    }

    void DownloadVoice()
    {
        if (voicePlayer == null || voicePlayer.MissingBank == null) return;
        UmaDatabaseEntry.DownloadAsset(voicePlayer.MissingBank);
        voiceDownload.gameObject.SetActive(false);
        voiceStatus.text = "Voice bank downloaded.";
    }

    void Download(string key, Action completed)
    {
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null) return;
        UmaDatabaseEntry asset;
        if (!main.AbList.TryGetValue(key, out asset) || asset == null)
        {
            status.text = "Asset is not indexed: " + key;
            return;
        }
        try
        {
            UmaDatabaseEntry.DownloadAsset(asset);
            if (File.Exists(asset.Path)) completed?.Invoke();
            else status.text = "Download did not install " + key;
        }
        catch (Exception exception)
        {
            status.text = "Download failed: " + exception.Message;
        }
    }

    void ShowTranscriptMessage(string message)
    {
        ClearLineRows();
        if (!transcriptMessage) return;
        transcriptMessage.gameObject.SetActive(true);
        transcriptMessage.text = message;
    }

    void ClearLineRows()
    {
        for (int i = 0; i < lineRows.Count; i++)
            if (lineRows[i]) Destroy(lineRows[i]);
        lineRows.Clear();
        lineBackgrounds.Clear();
        if (transcriptMessage) transcriptMessage.gameObject.SetActive(false);
    }

    static void SetButtonLabel(Button button, string text)
    {
        if (!button) return;
        var label = button.GetComponentInChildren<Text>();
        if (label) label.text = text;
    }

    static void ClearRows(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
            if (list[i]) Destroy(list[i]);
        list.Clear();
    }

    RectTransform SetupScroll(RectTransform viewport, out ScrollRect scroll)
    {
        var image = viewport.gameObject.AddComponent<Image>();
        image.color = new Color(0, 0, 0, 0.20f);
        viewport.gameObject.AddComponent<RectMask2D>();
        var content = Rect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 3;
        layout.padding = new RectOffset(4, 4, 4, 4);
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.scrollSensitivity = 24f;
        return content;
    }

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, value, 14, TextAnchor.MiddleCenter);
        Stretch(label.rectTransform);
        GachaViewerTheme.Button(button, image, label);
        button.onClick.AddListener(clicked);
        return button;
    }

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
    {
        var rect = Rect(name, parent);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = value;
        text.color = Color.white;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Top(RectTransform rect, float y, float height)
    {
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.sizeDelta = new Vector2(0, height);
        rect.anchoredPosition = new Vector2(0, -y);
    }

    static void Stretch(RectTransform rect) => Stretch(rect, 0, 0, 0, 0);

    static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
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
}
