using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Story tab. The catalog is master.mdb's main/character/event/extra episode tables
/// plus the single-mode scenario gallery; the transcript, stills and voice cues are read from
/// the storytimeline asset with StoryTimelineReader. The tab button is cloned from the authored
/// Sounds tab, like the Jukebox, so the top bar keeps its font, sprite and layout.
/// </summary>
public sealed class StoryPanel : MonoBehaviour
{
    /// <summary>The list renders one page at a time; 13,000 scenario rows are not built at once.</summary>
    public const int PageSize = StoryPaging.PageSize;

    UmaViewerUI ui;
    ScrollRect list;
    RectTransform listContent;
    InputField search;
    Text status, title, meta, transcriptMessage, readerStatus, pageLabel;
    Button prevButton, nextButton, playAllButton, voiceDownload;
    ScrollRect transcriptScroll;
    RectTransform transcriptContent;
    RawImage stillImage;
    Text stillCaption;
    GalleryAssetLoader stillLoader;
    StoryVoicePlayer voicePlayer;
    readonly List<StoryEntry> catalog = new List<StoryEntry>();
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Button> modeButtons = new List<Button>();
    readonly List<Image> lineBackgrounds = new List<Image>();
    StoryEntry selected;
    StoryTimeline timeline;
    Font font;
    bool initialized, catalogLoaded, playingAll;
    StoryCategory category = StoryCategory.Main;
    int page;
    int selectedLine = -1;
    int pendingVoiceLine = -1;
    int playAllGeneration;
    string currentStillAsset;

    public IReadOnlyList<StoryEntry> Catalog => catalog;
    public StoryEntry Selected => selected;
    public StoryTimeline Timeline => timeline;
    public StoryCategory Category => category;
    public int Page => page;
    public int SelectedLine => selectedLine;
    public StoryVoicePlayer Voice => voicePlayer;

    public static StoryPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Story)
        {
            owner.Story.Initialize(owner);
            return owner.Story;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Story] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Story");
        if (existing)
        {
            var adopted = existing.GetComponent<StoryPanel>() ?? existing.gameObject.AddComponent<StoryPanel>();
            adopted.Initialize(owner);
            owner.Story = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Story", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var shade = root.GetComponent<Image>();
        // Build() adds a Backdrop that dims only the panel area; the full-canvas root stays clear
        // and non-blocking so the top bar and the settings sidebar keep their clicks.
        shade.color = Color.clear;
        shade.raycastTarget = false;
        var panel = root.AddComponent<StoryPanel>();
        panel.Initialize(owner);
        owner.Story = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Story", "Jukebox");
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
        Build();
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
        if (timeline != null && selectedLine >= 0 && selectedLine < timeline.Lines.Count)
            UpdateStillAt(timeline.Lines[selectedLine].StartFrame);
    }

    void OnDisable()
    {
        StopPlayback();
        UmaViewerPanelStyle.HideLoading();
    }

    void OnDestroy()
    {
        StopPlayback();
        if (stillLoader != null)
        {
            stillLoader.Dispose();
            stillLoader = null;
        }
    }

    void Build()
    {
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap;

        var left = Rect("Episodes", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(420, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        var modes = Rect("Modes", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.offsetMin = new Vector2(4, -34);
        modes.offsetMax = new Vector2(-4, -4);
        var modesLayout = modes.gameObject.AddComponent<HorizontalLayoutGroup>();
        modesLayout.spacing = 4;
        modesLayout.childControlWidth = true;
        modesLayout.childControlHeight = true;
        modesLayout.childForceExpandWidth = true;
        modesLayout.childForceExpandHeight = true;

        var names = new[] { "Main", "Character", "Event", "Extra", "Scenario" };
        for (int i = 0; i < names.Length; i++)
        {
            var mode = (StoryCategory)i;
            modeButtons.Add(UmaViewerPanelStyle.CreateTabButton("Mode " + names[i], modes, names[i], font,
                () => SetCategory(mode), mode == category, 12));
        }

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find an episode", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -70);
        searchRect.offsetMax = new Vector2(-6, -40);
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshRows();
        });

        listContent = UmaViewerPanelStyle.CreateScrollView("Scroll View", left, out list, spacing: 4f, padding: 4);
        var scrollRect = (RectTransform)list.transform;
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = new Vector2(4, 62);
        scrollRect.offsetMax = new Vector2(-4, -74);

        var pager = Rect("Pager", left);
        pager.anchorMin = new Vector2(0, 0);
        pager.anchorMax = new Vector2(1, 0);
        pager.pivot = new Vector2(0.5f, 0);
        pager.offsetMin = new Vector2(6, 4);
        pager.offsetMax = new Vector2(-6, 32);

        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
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

        nextButton = MakeButton("Next", pager, "Next", () => SetPage(page + 1));
        var nextRect = (RectTransform)nextButton.transform;
        nextRect.anchorMin = new Vector2(1, 0);
        nextRect.anchorMax = new Vector2(1, 1);
        nextRect.pivot = new Vector2(1, 0.5f);
        nextRect.sizeDelta = new Vector2(64, 0);
        nextRect.anchoredPosition = Vector2.zero;

        pageLabel = Label("Page", pager, string.Empty, 12, TextAnchor.MiddleCenter);
        Stretch(pageLabel.rectTransform, 70, 0, 70, 0);
        pageLabel.color = UmaViewerPanelStyle.TextMuted;

        var right = Rect("Reader", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(428, 8);
        right.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        title = Label("Episode", right, "Select an episode", 20, TextAnchor.UpperLeft);
        title.rectTransform.anchorMin = new Vector2(0, 1);
        title.rectTransform.anchorMax = new Vector2(1, 1);
        title.rectTransform.pivot = new Vector2(0.5f, 1);
        title.rectTransform.offsetMin = new Vector2(18, -50);
        title.rectTransform.offsetMax = new Vector2(-18, -14);

        meta = Label("Meta", right, "", 13, TextAnchor.UpperLeft);
        meta.rectTransform.anchorMin = new Vector2(0, 1);
        meta.rectTransform.anchorMax = new Vector2(1, 1);
        meta.rectTransform.pivot = new Vector2(0.5f, 1);
        meta.rectTransform.offsetMin = new Vector2(18, -82);
        meta.rectTransform.offsetMax = new Vector2(-18, -54);
        meta.color = UmaViewerPanelStyle.TextMuted;

        var transcriptRect = Rect("Transcript", right);
        transcriptRect.anchorMin = new Vector2(0, 0);
        transcriptRect.anchorMax = new Vector2(0.58f, 1);
        transcriptRect.offsetMin = new Vector2(18, 46);
        transcriptRect.offsetMax = new Vector2(-6, -88);
        var transcriptViewport = Rect("Viewport", transcriptRect);
        Stretch(transcriptViewport);
        transcriptViewport.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        transcriptViewport.gameObject.AddComponent<RectMask2D>();
        transcriptContent = Rect("Content", transcriptViewport);
        transcriptContent.anchorMin = new Vector2(0, 1);
        transcriptContent.anchorMax = new Vector2(1, 1);
        transcriptContent.pivot = new Vector2(0.5f, 1);
        transcriptContent.sizeDelta = Vector2.zero;
        var transcriptLayout = transcriptContent.gameObject.AddComponent<VerticalLayoutGroup>();
        transcriptLayout.childControlWidth = true;
        transcriptLayout.childControlHeight = true;
        transcriptLayout.childForceExpandWidth = true;
        transcriptLayout.childForceExpandHeight = false;
        transcriptLayout.spacing = 6;
        transcriptLayout.padding = new RectOffset(4, 4, 4, 4);
        var transcriptFitter = transcriptContent.gameObject.AddComponent<ContentSizeFitter>();
        transcriptFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        transcriptScroll = transcriptRect.gameObject.AddComponent<ScrollRect>();
        transcriptScroll.viewport = transcriptViewport;
        transcriptScroll.content = transcriptContent;
        transcriptScroll.horizontal = false;
        transcriptScroll.vertical = true;
        transcriptScroll.scrollSensitivity = 28f;

        transcriptMessage = Label("Message", transcriptViewport,
            "Select an episode to read its transcript.", 15, TextAnchor.UpperLeft);
        Stretch(transcriptMessage.rectTransform, 10, 10, 10, 10);
        transcriptMessage.color = UmaViewerPanelStyle.TextMuted;

        var stillRect = Rect("Still", right);
        stillRect.anchorMin = new Vector2(0.58f, 0);
        stillRect.anchorMax = new Vector2(1, 1);
        stillRect.offsetMin = new Vector2(6, 46);
        stillRect.offsetMax = new Vector2(-18, -88);
        stillRect.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        var stillFrame = Rect("Frame", stillRect);
        Stretch(stillFrame, 6, 6, 6, 34);
        stillImage = Rect("Image", stillFrame).gameObject.AddComponent<RawImage>();
        Stretch(stillImage.rectTransform);
        var stillAspect = stillImage.gameObject.AddComponent<AspectRatioFitter>();
        stillAspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        stillAspect.aspectRatio = 1560f / 960f;
        stillImage.color = Color.white;
        stillImage.enabled = false;
        stillCaption = Label("Caption", stillRect, "", 12, TextAnchor.MiddleCenter);
        stillCaption.rectTransform.anchorMin = new Vector2(0, 0);
        stillCaption.rectTransform.anchorMax = new Vector2(1, 0);
        stillCaption.rectTransform.pivot = new Vector2(0.5f, 0);
        stillCaption.rectTransform.sizeDelta = new Vector2(-12, 28);
        stillCaption.rectTransform.anchoredPosition = new Vector2(0, 4);
        stillCaption.color = UmaViewerPanelStyle.TextMuted;

        readerStatus = Label("Reader status", right, "", 12, TextAnchor.MiddleLeft);
        readerStatus.rectTransform.anchorMin = new Vector2(0, 0);
        readerStatus.rectTransform.anchorMax = new Vector2(1, 0);
        readerStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        readerStatus.rectTransform.offsetMin = new Vector2(18, 10);
        readerStatus.rectTransform.offsetMax = new Vector2(-246, 38);
        readerStatus.color = UmaViewerPanelStyle.TextMuted;

        playAllButton = MakeButton("Play all", right, "Play all", TogglePlayAll);
        var playRect = (RectTransform)playAllButton.transform;
        playRect.anchorMin = new Vector2(1, 0);
        playRect.anchorMax = new Vector2(1, 0);
        playRect.pivot = new Vector2(1, 0);
        playRect.sizeDelta = new Vector2(92, 28);
        playRect.anchoredPosition = new Vector2(-18, 10);

        voiceDownload = MakeButton("Download voice", right, "Download voice", DownloadVoice);
        var downloadRect = (RectTransform)voiceDownload.transform;
        downloadRect.anchorMin = new Vector2(1, 0);
        downloadRect.anchorMax = new Vector2(1, 0);
        downloadRect.pivot = new Vector2(1, 0);
        downloadRect.sizeDelta = new Vector2(118, 28);
        downloadRect.anchoredPosition = new Vector2(-116, 10);
        voiceDownload.gameObject.SetActive(false);

        RefreshModeButtons();
    }

    IEnumerator LoadCatalogRoutine()
    {
        UmaViewerPanelStyle.ShowLoading(0, 1, "Loading Story Catalog");
        yield return null;
        try { LoadCatalog(); }
        finally { UmaViewerPanelStyle.HideLoading(); }
    }

    void LoadCatalog()
    {
        if (!ui) return;
        try
        {
            var database = UmaDatabaseController.Instance;
            if (database.TryReadStoryCatalog(out var entries, out string error))
            {
                SetCatalog(entries);
                catalogLoaded = true;
                if (!string.IsNullOrEmpty(error) && readerStatus) readerStatus.text = error;
            }
            else
            {
                status.text = "Story unavailable: " + error;
            }
        }
        catch (Exception exception)
        {
            status.text = "Story unavailable: " + exception.Message;
        }
    }

    public void SetCatalog(IReadOnlyList<StoryEntry> entries)
    {
        StopPlayback();
        catalog.Clear();
        if (entries != null) catalog.AddRange(entries);
        page = 0;
        RefreshRows();
    }

    public void SetCategory(StoryCategory value)
    {
        StopPlayback();
        category = value;
        page = 0;
        RefreshModeButtons();
        RefreshRows();
    }

    public void SetPage(int value)
    {
        page = Mathf.Max(0, value);
        RefreshRows();
    }

    void RefreshModeButtons()
    {
        for (int i = 0; i < modeButtons.Count; i++)
        {
            if (!modeButtons[i]) continue;
            bool active = i == (int)category;
            modeButtons[i].interactable = !active;
            UmaViewerPanelStyle.SetTabState(modeButtons[i], active);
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
        var matches = catalog.Where(entry => entry.Category == category
            && (string.IsNullOrEmpty(query)
                || entry.DisplayTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || (entry.Subtitle ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.StoryId.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        int total = catalog.Count(entry => entry.Category == category);
        int pageCount = StoryPaging.PageCount(matches.Count);
        page = StoryPaging.ClampPage(page, matches.Count);
        int start = StoryPaging.PageStart(page);
        int count = StoryPaging.CountOnPage(page, matches.Count);
        for (int i = 0; i < count; i++) rows.Add(MakeRow(matches[start + i]));

        if (status)
        {
            string name = CategoryName(category);
            string noun = total == 1 ? " episode" : " episodes";
            status.text = query.Length == 0
                ? total + " " + name + noun
                : matches.Count + " of " + total + " " + name + noun;
            if (pageCount > 1) status.text += " · Page " + (page + 1) + "/" + pageCount;
        }
        if (pageLabel) pageLabel.text = pageCount > 1 ? (page + 1) + "/" + pageCount : string.Empty;
        if (prevButton) prevButton.interactable = page > 0;
        if (nextButton) nextButton.interactable = page < pageCount - 1;
    }

    GameObject MakeRow(StoryEntry entry)
        => UmaViewerPanelStyle.CreateListRow(ui, listContent, "Story " + entry.StoryId,
            entry.DisplayTitle, entry.Subtitle, null, 50f, font, () => Select(entry), out _);

    void Select(StoryEntry entry)
    {
        selected = entry;
        title.text = entry.DisplayTitle;
        meta.text = entry.Subtitle;
        readerStatus.text = "Reading " + entry.StoryId + "...";
        if (Application.isPlaying && isActiveAndEnabled) StartCoroutine(ShowStoryRoutine(entry));
        else ShowStory(entry);
    }

    IEnumerator ShowStoryRoutine(StoryEntry entry)
    {
        UmaViewerPanelStyle.ShowLoading(1, 2, "Loading " + entry.DisplayTitle);
        yield return null;
        try
        {
            if (selected == entry) ShowStory(entry);
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
    }

    void ShowStory(StoryEntry entry)
    {
        StopPlayback();
        timeline = null;
        selectedLine = -1;
        SetMessage("Loading " + entry.DisplayTitle + "...");
        ShowStill(null, true);
        voiceDownload.gameObject.SetActive(false);
        try
        {
            var assets = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbList : null;
            if (assets == null || assets.Count == 0)
            {
                SetMessage("The asset list is not loaded.");
                readerStatus.text = "Asset list unavailable.";
                return;
            }

            // One reader per episode: it caches whole bundles, and a transcript is plain data.
            using (var reader = new StoryTimelineReader(assets))
                timeline = reader.Read(entry.StoryId);

            RenderTimeline(entry);
        }
        catch (Exception exception)
        {
            SetMessage("Could not read this episode.\n\n" + exception.Message);
            readerStatus.text = exception.Message;
        }
    }

    void RenderTimeline(StoryEntry entry)
    {
        if (timeline == null) return;
        if (timeline.Lines.Count == 0)
        {
            SetMessage("This episode has no text.");
            readerStatus.text = entry.TimelineKey + " · no text clips";
            return;
        }

        transcriptMessage.gameObject.SetActive(false);
        for (int i = 0; i < timeline.Lines.Count; i++) MakeLineRow(timeline.Lines[i], i);

        int voiced = timeline.Lines.Count(StoryVoiceCatalog.HasVoice);
        meta.text = entry.Subtitle + " · " + timeline.Lines.Count + " lines"
            + (voiced > 0 ? " · " + voiced + " voiced" : string.Empty)
            + (timeline.Stills.Count > 0 ? " · " + timeline.Stills.Count + " stills" : string.Empty)
            + (string.IsNullOrEmpty(timeline.Title) ? string.Empty : " · " + timeline.Title);
        readerStatus.text = entry.TimelineKey;

        SelectLine(0, false);
        Canvas.ForceUpdateCanvases();
        if (transcriptScroll) transcriptScroll.verticalNormalizedPosition = 1f;
    }

    void MakeLineRow(StoryLine line, int index)
    {
        var row = Rect("Line " + index, transcriptContent);
        var background = row.gameObject.AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, index % 2 == 0 ? 0.05f : 0.02f);
        lineBackgrounds.Add(background);
        var element = row.gameObject.AddComponent<LayoutElement>();
        element.minHeight = 28;

        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.spacing = 6;
        layout.padding = new RectOffset(8, 6, 4, 4);

        var body = Label("Body", row, FormatLine(line), 15, TextAnchor.UpperLeft);
        body.color = UmaViewerPanelStyle.TextPrimary;
        var bodyElement = body.gameObject.AddComponent<LayoutElement>();
        bodyElement.flexibleWidth = 1;

        if (StoryVoiceCatalog.HasVoice(line))
        {
            var voice = MakeButton("Voice", row, "\u25B6", () => PlayLine(index));
            var voiceElement = voice.gameObject.AddComponent<LayoutElement>();
            voiceElement.preferredWidth = 30;
            voiceElement.preferredHeight = 26;
            voiceElement.flexibleWidth = 0;
        }

        // Clicking the text selects the line: the still pane follows the transcript position.
        var button = row.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => SelectLine(index, true));
    }

    static string FormatLine(StoryLine line)
    {
        string text = (line.Text ?? string.Empty).Replace("\r\n", "\n").Trim();
        return string.IsNullOrEmpty(line.Speaker) ? text : "<b>" + line.Speaker + "</b>\n" + text;
    }

    void ClearTranscript()
    {
        lineBackgrounds.Clear();
        if (!transcriptContent) return;
        var message = transcriptMessage ? transcriptMessage.gameObject : null;
        for (int i = transcriptContent.childCount - 1; i >= 0; i--)
        {
            var child = transcriptContent.GetChild(i).gameObject;
            if (child == message) continue;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
    }

    void SetMessage(string value)
    {
        ClearTranscript();
        if (!transcriptMessage) return;
        transcriptMessage.gameObject.SetActive(true);
        transcriptMessage.text = value ?? string.Empty;
    }

    public void SelectLine(int index, bool playVoice)
    {
        if (timeline == null || index < 0 || index >= timeline.Lines.Count) return;
        selectedLine = index;
        for (int i = 0; i < lineBackgrounds.Count; i++)
        {
            var image = lineBackgrounds[i];
            if (!image) continue;
            image.color = i == index
                ? new Color(0.78f, 0.92f, 0.58f, 0.48f)
                : new Color(0f, 0f, 0f, i % 2 == 0 ? 0.05f : 0.02f);
        }
        var line = timeline.Lines[index];
        UpdateStillAt(line.StartFrame);
        if (playVoice) PlayLine(index);
        if (readerStatus)
            readerStatus.text = (selected != null ? selected.TimelineKey + " · " : string.Empty)
                + "line " + (index + 1) + "/" + timeline.Lines.Count
                + " · frame " + line.StartFrame + "-" + line.EndFrame;
    }

    void UpdateStillAt(int frame)
    {
        if (timeline == null) return;
        ShowStill(timeline.StillAt(frame));
    }

    void ShowStill(StoryStill still, bool force = false)
    {
        string asset = still != null ? still.AssetName : null;
        if (!force && asset == currentStillAsset) return;
        currentStillAsset = asset;
        if (stillImage == null) return;

        if (stillCaption)
            stillCaption.text = still == null
                ? (timeline == null ? string.Empty
                    : timeline.Stills.Count > 0 ? "No still at this line" : "No stills in this episode")
                : "Still " + still.StillId + " \u00b7 page " + still.PageId;
        if (still == null)
        {
            stillImage.enabled = false;
            stillImage.texture = null;
            if (stillLoader != null) stillLoader.ClearSelection();
            return;
        }

        var assets = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbList : null;
        if (assets == null || assets.Count == 0)
        {
            stillImage.enabled = false;
            stillImage.texture = null;
            if (stillCaption) stillCaption.text += " \u00b7 asset list unavailable";
            return;
        }
        if (stillLoader == null) stillLoader = new GalleryAssetLoader(assets);
        if (!stillLoader.IsLocal(asset))
        {
            stillImage.enabled = false;
            stillImage.texture = null;
            if (stillCaption) stillCaption.text += " \u00b7 not downloaded";
            return;
        }

        // Texture previews are copied before the loader releases its selection; prefab stills
        // return an explicit unsupported-preview status instead of being treated as missing.
        if (stillLoader.TryLoadSelection(asset, out var sprite, out string error) && sprite && sprite.texture)
        {
            stillImage.texture = sprite.texture;
            var fitter = stillImage.GetComponent<AspectRatioFitter>();
            if (fitter) fitter.aspectRatio = (float)sprite.texture.width / Mathf.Max(1, sprite.texture.height);
            stillImage.enabled = true;
        }
        else
        {
            stillImage.enabled = false;
            stillImage.texture = null;
            if (stillCaption)
                stillCaption.text += " \u00b7 " + (string.IsNullOrEmpty(error) ? "not installed" : error);
        }
    }

    bool PlayLine(int index)
    {
        if (timeline == null || index < 0 || index >= timeline.Lines.Count) return false;
        StopVoice();
        EnsureVoicePlayer();
        var line = timeline.Lines[index];
        pendingVoiceLine = index;
        voiceDownload.gameObject.SetActive(false);
        if (voicePlayer.Play(line, selected != null ? selected.StoryId : timeline.StoryId))
        {
            if (readerStatus)
                readerStatus.text = "Voice \u00b7 cue " + line.CueId + " \u00b7 "
                    + StoryVoiceCatalog.BankName(line.VoiceSheetId, timeline.StoryId);
            return true;
        }
        if (voicePlayer.MissingBank != null)
        {
            voiceDownload.gameObject.SetActive(true);
            if (readerStatus) readerStatus.text = "Voice bank is not installed \u00b7 " + voicePlayer.LastError;
            return false;
        }
        if (readerStatus) readerStatus.text = "Voice \u00b7 " + (voicePlayer.LastError ?? "unavailable");
        return false;
    }

    void TogglePlayAll()
    {
        if (playingAll)
        {
            StopPlayback();
            return;
        }
        if (timeline == null || timeline.Lines.Count == 0) return;
        playingAll = true;
        SetPlayAllLabel("Stop");
        StartCoroutine(PlayAllRoutine(++playAllGeneration));
    }

    /// <summary>
    /// Reads the lines in order, waiting for each voice to finish. The routine stops as soon as
    /// the generation changes, so selecting another episode or pressing Stop ends it at once.
    /// </summary>
    IEnumerator PlayAllRoutine(int generation)
    {
        for (int i = 0; i < timeline.Lines.Count && generation == playAllGeneration; i++)
        {
            SelectLine(i, false);
            bool played = PlayLine(i);
            float wait = played ? voicePlayer.ClipLength + 0.3f : 0.45f;
            float until = Time.unscaledTime + wait;
            while (generation == playAllGeneration && Time.unscaledTime < until)
            {
                if (played && voicePlayer != null && !voicePlayer.IsPlaying) break;
                yield return null;
            }
            if (generation != playAllGeneration) yield break;
            yield return new WaitForSecondsRealtime(0.12f);
        }
        if (generation == playAllGeneration)
        {
            playingAll = false;
            SetPlayAllLabel("Play all");
        }
    }

    void StopVoice()
    {
        pendingVoiceLine = -1;
        if (voicePlayer != null) voicePlayer.Stop();
    }

    void StopPlayback()
    {
        playAllGeneration++;
        playingAll = false;
        SetPlayAllLabel("Play all");
        StopVoice();
    }

    void SetPlayAllLabel(string value)
    {
        if (!playAllButton) return;
        var label = playAllButton.GetComponentInChildren<Text>();
        if (label) label.text = value;
    }

    void EnsureVoicePlayer()
    {
        if (voicePlayer != null) return;
        var host = new GameObject("Story Voice Player");
        host.transform.SetParent(transform, false);
        voicePlayer = host.AddComponent<StoryVoicePlayer>();
        var assets = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbList : null;
        voicePlayer.Initialize(assets);
    }

    void DownloadVoice()
    {
        if (voicePlayer == null || voicePlayer.MissingBank == null) return;
        UmaViewerPanelStyle.ShowLoading(1, 2, "Downloading Voice Bank");
        try
        {
            UmaDatabaseEntry.DownloadAsset(voicePlayer.MissingBank);
            voiceDownload.gameObject.SetActive(false);
            if (pendingVoiceLine >= 0) PlayLine(pendingVoiceLine);
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
    }

    static string CategoryName(StoryCategory value)
    {
        switch (value)
        {
            case StoryCategory.Main: return "main";
            case StoryCategory.Character: return "character";
            case StoryCategory.Event: return "event";
            case StoryCategory.Scenario: return "scenario";
            default: return "extra";
        }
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
        => UmaViewerPanelStyle.CreateActionButton(name, parent, value, font, clicked, 13);

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Stretch(RectTransform rect) => Stretch(rect, 0, 0, 0, 0);

    static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }
}
