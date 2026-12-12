using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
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
    int selectedLineIndex = -1;
    Coroutine playback;
    bool skipCurrentLineRequested;
    bool currentTalkCompleted;
    float fallbackMouthUntil;
    Vector3 pointerDownPosition;
    bool pointerDownInScene;

    readonly List<HomeTalkEntry> catalog = new List<HomeTalkEntry>();
    readonly List<HomeTalkEntry> filtered = new List<HomeTalkEntry>();
    readonly List<HomeTalkEntry> pageEntries = new List<HomeTalkEntry>();
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Text> rowLabels = new List<Text>();
    readonly List<GameObject> lineRows = new List<GameObject>();
    readonly List<Image> lineBackgrounds = new List<Image>();

    ScrollRect listScroll, transcriptScroll;
    RectTransform listContent, transcriptContent;
    RectTransform dialogRoot, dialogSpeakerBadge;
    InputField search;
    Text status, pageLabel, detailTitle, detailMeta, cameraLabel, transcriptMessage;
    Text voiceStatus, stageStatus, dialogSpeakerLabel, dialogBodyLabel, dialogHintLabel;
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
        if (stage) stage.gameObject.SetActive(true);
        if (!catalogLoaded)
        {
            if (Application.isPlaying) StartCoroutine(LoadCatalogRoutine());
            else LoadCatalog();
        }
        else
        {
            RefreshRows();
            var target = selected ?? HomeTalkCatalog.InitialTalk(filtered);
            if (target != null) Select(target, false);
            else if (stage) stage.Show(null);
        }
    }

    IEnumerator LoadCatalogRoutine()
    {
        UmaViewerPanelStyle.ShowLoading(0, 2, "Loading Home Talks");
        yield return null;
        try { LoadCatalog(); }
        finally { if (stage == null || !stage.IsCharacterLoading) UmaViewerPanelStyle.HideLoading(); }
    }

    void OnDisable()
    {
        pointerDownInScene = false;
        StopPlayback(true);
        UmaViewerPanelStyle.HideLoading();
        if (voicePlayer) voicePlayer.Stop();
        if (stage)
        {
            stage.Hide();
            stage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!initialized) return;
        UpdateSceneClick();
        UpdateLipSync();
    }

    void UpdateSceneClick()
    {
        if (stage == null || stage.IsCharacterLoading || Camera.main == null)
        {
            if (Input.GetMouseButtonUp(0)) pointerDownInScene = false;
            return;
        }

        bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (Input.GetMouseButtonDown(0) && !overUi)
        {
            pointerDownPosition = Input.mousePosition;
            pointerDownInScene = true;
        }
        if (Input.GetMouseButtonUp(0) && pointerDownInScene)
        {
            pointerDownInScene = false;
            if (!overUi && (Input.mousePosition - pointerDownPosition).sqrMagnitude <= 64f)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (stage.TryRaycastCharacter(ray, out _, out int clickedCharaId))
                    OnCharacterClicked(clickedCharaId);
            }
        }
    }

    void UpdateLipSync()
    {
        if (stage == null) return;
        bool speaking = selectedLine != null
            && ((voicePlayer != null && voicePlayer.IsPlaying) || Time.unscaledTime < fallbackMouthUntil);
        if (!speaking)
        {
            stage.SetSpeakingMouth(0, 0f);
            return;
        }
        var characters = UmaViewerMain.Instance != null ? UmaViewerMain.Instance.Characters : null;
        int speakerId = HomeTalkCatalog.ResolveSpeakerCharaId(selectedLine, selected, characters);
        float open = voicePlayer != null && voicePlayer.IsPlaying
            ? voicePlayer.GetVoiceOpenAmount()
            : Mathf.Abs(Mathf.Sin(Time.unscaledTime * 14f)) * 0.5f;
        stage.SetSpeakingMouth(speakerId, open);
    }

    void OnCharacterClicked(int clickedCharaId)
    {
        // While a talk is actively playing, clicking the Uma advances to the next spoken line.
        if (playback != null)
        {
            skipCurrentLineRequested = true;
            return;
        }

        bool matchesSelected = selected != null && timeline != null && timeline.Lines.Count > 0
            && (clickedCharaId <= 0 || Array.IndexOf(selected.CharaIds, clickedCharaId) >= 0);
        if (matchesSelected && !currentTalkCompleted)
        {
            PlayAll();
            return;
        }

        var nextTalk = HomeTalkCatalog.NextTalkForCharacter(catalog, clickedCharaId, selected);
        if (nextTalk != null && !ReferenceEquals(nextTalk, selected))
        {
            Select(nextTalk, true);
            return;
        }

        if (timeline != null && timeline.Lines.Count > 0)
            PlayAll();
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
        BuildDialogOverlay();
        BuildStageStatus();
    }

    void BuildList()
    {
        var left = Rect("List", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(380, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find a talk, camera or character id", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -36);
        searchRect.offsetMax = new Vector2(-6, -6);
        search.onValueChanged.AddListener(_ => ApplySearch());

        var listViewport = Rect("Talks", left);
        listViewport.anchorMin = Vector2.zero;
        listViewport.anchorMax = Vector2.one;
        listViewport.offsetMin = new Vector2(4, 60);
        listViewport.offsetMax = new Vector2(-4, -40);
        listContent = SetupScroll(listViewport, out listScroll);

        var pager = Rect("Pager", left);
        pager.anchorMin = new Vector2(0, 0);
        pager.anchorMax = new Vector2(1, 0);
        pager.pivot = new Vector2(0.5f, 0);
        pager.offsetMin = new Vector2(6, 4);
        pager.offsetMax = new Vector2(-6, 32);

        status = Label("Status", left, "Loading home talks...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(8, 36);
        status.rectTransform.offsetMax = new Vector2(-8, 56);
        status.color = UmaViewerPanelStyle.TextMuted;

        prevButton = MakeButton("Previous", pager, "Prev", () => SetPage(page - 1));
        var prevRect = (RectTransform)prevButton.transform;
        prevRect.anchorMin = new Vector2(0, 0);
        prevRect.anchorMax = new Vector2(0, 1);
        prevRect.pivot = new Vector2(0, 0.5f);
        prevRect.sizeDelta = new Vector2(64, 0);
        prevRect.anchoredPosition = Vector2.zero;

        pageLabel = Label("Page", pager, "", 12, TextAnchor.MiddleCenter);
        Stretch(pageLabel.rectTransform, 70, 0, 70, 0);
        pageLabel.color = UmaViewerPanelStyle.TextMuted;

        nextButton = MakeButton("Next", pager, "Next", () => SetPage(page + 1));
        var nextRect = (RectTransform)nextButton.transform;
        nextRect.anchorMin = new Vector2(1, 0);
        nextRect.anchorMax = new Vector2(1, 1);
        nextRect.pivot = new Vector2(1, 0.5f);
        nextRect.sizeDelta = new Vector2(64, 0);
        nextRect.anchoredPosition = Vector2.zero;
    }

    void BuildDetail()
    {
        // Stop left of the permanent Settings inspector so Home Detail never collides with Settings.
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap;

        var right = Rect("Detail", transform);
        right.anchorMin = new Vector2(1, 0);
        right.anchorMax = new Vector2(1, 1);
        right.pivot = new Vector2(1, 0.5f);
        right.offsetMin = new Vector2(-(rightInset + 400f), 8);
        right.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        detailTitle = Label("Title", right, "Home talk", 17, TextAnchor.UpperLeft);
        Top(detailTitle.rectTransform, 10, 26);
        detailTitle.rectTransform.offsetMin = new Vector2(12, detailTitle.rectTransform.offsetMin.y);
        detailTitle.rectTransform.offsetMax = new Vector2(-12, detailTitle.rectTransform.offsetMax.y);

        detailMeta = Label("Meta", right, "Select a talk to read it, play its voice and place its characters.",
            12, TextAnchor.UpperLeft);
        Top(detailMeta.rectTransform, 38, 56);
        detailMeta.rectTransform.offsetMin = new Vector2(12, detailMeta.rectTransform.offsetMin.y);
        detailMeta.rectTransform.offsetMax = new Vector2(-12, detailMeta.rectTransform.offsetMax.y);
        detailMeta.color = UmaViewerPanelStyle.TextMuted;

        var cameraRow = Rect("Camera", right);
        cameraRow.anchorMin = new Vector2(0, 1);
        cameraRow.anchorMax = new Vector2(1, 1);
        cameraRow.pivot = new Vector2(0.5f, 1);
        cameraRow.offsetMin = new Vector2(12, -126);
        cameraRow.offsetMax = new Vector2(-12, -98);
        cameraPrev = MakeButton("CameraPrev", cameraRow, "<", () => CycleCamera(-1));
        var cp = (RectTransform)cameraPrev.transform;
        cp.anchorMin = new Vector2(0, 0); cp.anchorMax = new Vector2(0, 1);
        cp.pivot = new Vector2(0, 0.5f); cp.sizeDelta = new Vector2(30, 0); cp.anchoredPosition = Vector2.zero;
        cameraLabel = Label("CameraName", cameraRow, "Mypage", 13, TextAnchor.MiddleCenter);
        Stretch(cameraLabel.rectTransform, 34, 0, 34, 0);
        cameraNext = MakeButton("CameraNext", cameraRow, ">", () => CycleCamera(1));
        var cn = (RectTransform)cameraNext.transform;
        cn.anchorMin = new Vector2(1, 0); cn.anchorMax = new Vector2(1, 1);
        cn.pivot = new Vector2(1, 0.5f); cn.sizeDelta = new Vector2(30, 0); cn.anchoredPosition = Vector2.zero;

        var transport = Rect("Transport", right);
        transport.anchorMin = new Vector2(0, 1);
        transport.anchorMax = new Vector2(1, 1);
        transport.pivot = new Vector2(0.5f, 1);
        transport.offsetMin = new Vector2(12, -160);
        transport.offsetMax = new Vector2(-12, -132);
        var transportLayout = transport.gameObject.AddComponent<HorizontalLayoutGroup>();
        transportLayout.spacing = 6;
        transportLayout.childControlWidth = true;
        transportLayout.childControlHeight = true;
        transportLayout.childForceExpandWidth = true;
        transportLayout.childForceExpandHeight = true;
        playAllButton = MakeButton("PlayAll", transport, "Play all", PlayAll);
        stopButton = MakeButton("Stop", transport, "Stop", StopPlayback);

        voiceStatus = Label("VoiceStatus", right, "", 12, TextAnchor.MiddleLeft);
        voiceStatus.rectTransform.anchorMin = new Vector2(0, 1);
        voiceStatus.rectTransform.anchorMax = new Vector2(1, 1);
        voiceStatus.rectTransform.pivot = new Vector2(0.5f, 1);
        voiceStatus.rectTransform.offsetMin = new Vector2(12, -186);
        voiceStatus.rectTransform.offsetMax = new Vector2(-12, -164);
        voiceStatus.color = UmaViewerPanelStyle.TextMuted;

        var transcriptViewport = Rect("Transcript", right);
        transcriptViewport.anchorMin = Vector2.zero;
        transcriptViewport.anchorMax = Vector2.one;
        transcriptViewport.offsetMin = new Vector2(10, 44);
        transcriptViewport.offsetMax = new Vector2(-10, -190);
        transcriptContent = SetupScroll(transcriptViewport, out transcriptScroll);

        transcriptMessage = Label("Message", transcriptViewport, "", 13, TextAnchor.UpperLeft);
        Stretch(transcriptMessage.rectTransform, 8, 8, 8, 8);
        transcriptMessage.color = UmaViewerPanelStyle.TextMuted;
        transcriptMessage.gameObject.SetActive(false);

        var downloads = Rect("Downloads", right);
        downloads.anchorMin = new Vector2(0, 0);
        downloads.anchorMax = new Vector2(1, 0);
        downloads.pivot = new Vector2(0.5f, 0);
        downloads.offsetMin = new Vector2(10, 8);
        downloads.offsetMax = new Vector2(-10, 38);
        var dlLayout = downloads.gameObject.AddComponent<HorizontalLayoutGroup>();
        dlLayout.spacing = 6;
        dlLayout.childControlWidth = true;
        dlLayout.childControlHeight = true;
        dlLayout.childForceExpandWidth = true;
        dlLayout.childForceExpandHeight = true;
        timelineDownload = MakeButton("TimelineDownload", downloads, "Download timeline", DownloadTimeline);
        lipSyncDownload = MakeButton("LipSyncDownload", downloads, "Download lipsync", DownloadLipSync);
        voiceDownload = MakeButton("VoiceDownload", downloads, "Download voice", DownloadVoice);
        timelineDownload.gameObject.SetActive(false);
        lipSyncDownload.gameObject.SetActive(false);
        voiceDownload.gameObject.SetActive(false);
    }

    void BuildDialogOverlay()
    {
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap + 400f + 16f;

        dialogRoot = Rect("DialogOverlay", transform);
        dialogRoot.anchorMin = new Vector2(0, 0);
        dialogRoot.anchorMax = new Vector2(1, 0);
        dialogRoot.pivot = new Vector2(0.5f, 0);
        dialogRoot.offsetMin = new Vector2(396f, 12f);
        dialogRoot.offsetMax = new Vector2(-rightInset, 148f);

        var cardImage = dialogRoot.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(cardImage, UmaViewerPanelStyle.CardSurfaceSprite, 1f, new Color(1f, 1f, 1f, 0.94f));
        var advanceButton = dialogRoot.gameObject.AddComponent<Button>();
        advanceButton.targetGraphic = cardImage;
        advanceButton.transition = Selectable.Transition.None;
        advanceButton.onClick.AddListener(OnDialogBoxClicked);

        dialogSpeakerBadge = Rect("SpeakerBadge", dialogRoot);
        dialogSpeakerBadge.anchorMin = new Vector2(0, 1);
        dialogSpeakerBadge.anchorMax = new Vector2(0, 1);
        dialogSpeakerBadge.pivot = new Vector2(0, 1);
        dialogSpeakerBadge.anchoredPosition = new Vector2(14, -8);
        dialogSpeakerBadge.sizeDelta = new Vector2(220, 28);
        var badgeImg = dialogSpeakerBadge.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(badgeImg, UmaViewerPanelStyle.TabButtonSprite, 2f, UmaViewerPanelStyle.ActiveTabColor);
        badgeImg.raycastTarget = false;

        dialogSpeakerLabel = Label("Speaker", dialogSpeakerBadge, "", 14, TextAnchor.MiddleCenter);
        dialogSpeakerLabel.fontStyle = FontStyle.Bold;
        dialogSpeakerLabel.color = UmaViewerPanelStyle.TextPrimary;
        dialogSpeakerLabel.raycastTarget = false;
        Stretch(dialogSpeakerLabel.rectTransform, 10, 2, 10, 2);

        var closeBtn = MakeButton("CloseDialog", dialogRoot, "×", () => StopPlayback(true));
        var closeRect = (RectTransform)closeBtn.transform;
        closeRect.anchorMin = new Vector2(1, 1);
        closeRect.anchorMax = new Vector2(1, 1);
        closeRect.pivot = new Vector2(1, 1);
        closeRect.anchoredPosition = new Vector2(-8, -8);
        closeRect.sizeDelta = new Vector2(28, 26);

        dialogBodyLabel = Label("Body", dialogRoot, "", 15, TextAnchor.UpperLeft);
        dialogBodyLabel.color = UmaViewerPanelStyle.TextPrimary;
        dialogBodyLabel.lineSpacing = 1.15f;
        dialogBodyLabel.raycastTarget = false;
        Stretch(dialogBodyLabel.rectTransform, 18, 42, 18, 26);

        dialogHintLabel = Label("Hint", dialogRoot, "▼ Click Uma or dialog box for next line", 11, TextAnchor.LowerRight);
        dialogHintLabel.color = UmaViewerPanelStyle.TextMuted;
        dialogHintLabel.raycastTarget = false;
        Stretch(dialogHintLabel.rectTransform, 18, 8, 16, 8);

        dialogRoot.gameObject.SetActive(false);
    }

    void OnDialogBoxClicked()
    {
        if (playback != null)
        {
            skipCurrentLineRequested = true;
            return;
        }
        if (timeline != null && selectedLineIndex + 1 < timeline.Lines.Count)
        {
            SelectLine(selectedLineIndex + 1, true);
            return;
        }
        if (dialogRoot) dialogRoot.gameObject.SetActive(false);
    }

    void UpdateDialogOverlay(StoryLine line, int index, int totalLines)
    {
        if (!dialogRoot) return;
        if (line == null)
        {
            dialogRoot.gameObject.SetActive(false);
            return;
        }
        string speaker = !string.IsNullOrEmpty(line.Speaker)
            ? line.Speaker
            : (selected != null ? selected.Title : string.Empty);
        if (dialogSpeakerBadge) dialogSpeakerBadge.gameObject.SetActive(!string.IsNullOrEmpty(speaker));
        if (dialogSpeakerLabel) dialogSpeakerLabel.text = speaker;
        if (dialogBodyLabel) dialogBodyLabel.text = (line.Text ?? string.Empty).Replace("\r\n", "\n").Trim();
        if (dialogHintLabel)
        {
            bool hasMore = index + 1 < totalLines;
            dialogHintLabel.text = hasMore
                ? "▼ Line " + (index + 1) + "/" + totalLines + " · Click Uma or box for next"
                : "■ Line " + (index + 1) + "/" + totalLines + " · Click Uma for another talk";
        }
        dialogRoot.gameObject.SetActive(true);
    }

    void BuildStageStatus()
    {
        stageStatus = Label("StageStatus", transform, "", 12, TextAnchor.MiddleCenter);
        stageStatus.rectTransform.anchorMin = new Vector2(0, 0);
        stageStatus.rectTransform.anchorMax = new Vector2(1, 0);
        stageStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        stageStatus.rectTransform.sizeDelta = new Vector2(-1000, 24);
        stageStatus.rectTransform.anchoredPosition = new Vector2(0, 152);
        // Floating directly over the 3D viewport (no white card background), keep light text + shadow.
        stageStatus.color = new Color(1f, 1f, 1f, 0.9f);
        var shadow = stageStatus.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
        shadow.effectDistance = new Vector2(1f, -1f);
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
            var initial = HomeTalkCatalog.InitialTalk(filtered);
            if (initial != null) Select(initial, false);
            else RefreshDetail();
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
            var rowGo = UmaViewerPanelStyle.CreateListRow(ui, listContent, "Talk " + entry.Id,
                RowText(entry), null, null, 38f, font, () => Select(entry), out var label);
            if (!entry.TimelineAvailable && label) label.color = UmaViewerPanelStyle.TextMuted;
            rows.Add(rowGo);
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
            if (!rowLabels[i]) continue;
            bool active = ReferenceEquals(pageEntries[i], selected);
            rowLabels[i].fontStyle = active ? FontStyle.Bold : FontStyle.Normal;
            rowLabels[i].color = pageEntries[i].TimelineAvailable
                ? UmaViewerPanelStyle.TextPrimary
                : UmaViewerPanelStyle.TextMuted;
            var container = rows[i] ? rows[i].GetComponent<UmaUIContainer>() : null;
            if (container && container.ToggleImage) container.ToggleImage.enabled = active;
        }
    }

    void Select(HomeTalkEntry entry, bool autoPlayWhenReady = false)
    {
        if (entry == null) return;
        StopPlayback(true);
        currentTalkCompleted = false;
        selected = entry;
        UpdateRowSelection();
        ReadTimeline(entry);
        RefreshDetail();
        if (stage)
        {
            stage.Show(entry, () =>
            {
                if (!this || !isActiveAndEnabled || !ReferenceEquals(selected, entry)) return;
                if (autoPlayWhenReady && timeline != null && timeline.Lines.Count > 0)
                    PlayAll();
            });
            if (stageStatus) stageStatus.text = "Home stage: " + entry.CameraName + " · "
                + entry.CharaIds.Length.ToString(CultureInfo.InvariantCulture)
                + " character(s) · Click Uma to talk";
        }
    }

    void ReadTimeline(HomeTalkEntry entry)
    {
        timeline = null;
        selectedLine = null;
        selectedLineIndex = -1;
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
            string fullLine = Speaker(line) + line.Text;
            int lineBreaks = 1;
            for (int c = 0; c < fullLine.Length; c++) if (fullLine[c] == '\n') lineBreaks++;
            int estWrappedLines = Mathf.Max(lineBreaks, Mathf.CeilToInt(fullLine.Length / 28f));
            float rowHeight = Mathf.Max(36f, 14f + estWrappedLines * 17f);

            var row = Rect("Line " + i, transcriptContent);
            row.sizeDelta = new Vector2(0f, rowHeight);
            var rowLe = row.gameObject.AddComponent<LayoutElement>();
            rowLe.preferredHeight = rowHeight;
            rowLe.minHeight = rowHeight;
            var background = row.gameObject.AddComponent<Image>();
            background.color = new Color(0f, 0f, 0f, i % 2 == 0 ? 0.06f : 0.03f);
            var button = row.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.colors = GachaViewerTheme.Tints;
            button.onClick.AddListener(() => SelectLine(index, true));
            var label = Label("Text", row, fullLine, 12, TextAnchor.UpperLeft);
            Stretch(label.rectTransform, 8, 4, 34, 4);
            label.color = UmaViewerPanelStyle.TextPrimary;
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
        selectedLineIndex = index;
        selectedLine = timeline.Lines[index];
        for (int i = 0; i < lineBackgrounds.Count; i++)
            lineBackgrounds[i].color = i == index
                ? new Color(0.78f, 0.92f, 0.58f, 0.48f)
                : new Color(0f, 0f, 0f, i % 2 == 0 ? 0.06f : 0.03f);
        if (!playVoice) return;
        if (selected == null) return;
        UpdateDialogOverlay(selectedLine, index, timeline.Lines.Count);
        bool played = voicePlayer.Play(selectedLine, selected.StoryId);
        if (!played)
        {
            fallbackMouthUntil = Time.unscaledTime + Mathf.Clamp((selectedLine.Text?.Length ?? 10) * 0.06f, 0.8f, 2.2f);
            voiceStatus.text = voicePlayer.LastError;
            if (voicePlayer.MissingBank != null) voiceDownload.gameObject.SetActive(true);
        }
        else
        {
            fallbackMouthUntil = 0f;
            voiceStatus.text = "Playing " + selectedLine.VoiceSheetId + " cue " + selectedLine.CueId.ToString(CultureInfo.InvariantCulture);
            voiceDownload.gameObject.SetActive(false);
        }
    }

    void PlayAll()
    {
        if (timeline == null || timeline.Lines.Count == 0) return;
        StopPlayback(false);
        currentTalkCompleted = false;
        playback = StartCoroutine(PlayAllRoutine());
    }

    IEnumerator PlayAllRoutine()
    {
        SetButtonLabel(playAllButton, "Playing...");
        for (int i = 0; i < timeline.Lines.Count; i++)
        {
            skipCurrentLineRequested = false;
            SelectLine(i, true);
            float duration = Mathf.Max(1.1f, timeline.Lines[i].ClipLength / 30f);
            float until = Time.unscaledTime + duration;
            while (!skipCurrentLineRequested && (Time.unscaledTime < until || voicePlayer.IsPlaying))
                yield return null;
            if (skipCurrentLineRequested && voicePlayer.IsPlaying)
                voicePlayer.Stop();
            yield return null;
        }
        playback = null;
        currentTalkCompleted = true;
        fallbackMouthUntil = 0f;
        if (stage) stage.ResetAllMouths();
        SetButtonLabel(playAllButton, "Play all");
    }

    void StopPlayback() => StopPlayback(true);

    void StopPlayback(bool hideDialog)
    {
        skipCurrentLineRequested = false;
        fallbackMouthUntil = 0f;
        if (playback != null)
        {
            StopCoroutine(playback);
            playback = null;
        }
        if (voicePlayer) voicePlayer.Stop();
        if (stage) stage.ResetAllMouths();
        if (hideDialog && dialogRoot) dialogRoot.gameObject.SetActive(false);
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
        UmaViewerPanelStyle.ShowLoading(1, 2, "Downloading Home Voice");
        try
        {
            UmaDatabaseEntry.DownloadAsset(voicePlayer.MissingBank);
            voiceDownload.gameObject.SetActive(false);
            voiceStatus.text = "Voice bank downloaded.";
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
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
        UmaViewerPanelStyle.ShowLoading(1, 2, "Downloading " + Path.GetFileName(key));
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
        finally
        {
            UmaViewerPanelStyle.HideLoading();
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
        image.color = UmaViewerPanelStyle.ScrollTint;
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
        => UmaViewerPanelStyle.CreateActionButton(name, parent, value, font, clicked, 13);

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
        => UmaViewerPanelStyle.CreateLabel(name, parent, value, font, size, anchor, UmaViewerPanelStyle.TextPrimary);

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
