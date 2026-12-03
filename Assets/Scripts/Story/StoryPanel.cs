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
        if (!catalogLoaded) LoadCatalog();
        if (timeline != null && selectedLine >= 0 && selectedLine < timeline.Lines.Count)
            UpdateStillAt(timeline.Lines[selectedLine].StartFrame);
    }

    void OnDisable() => StopPlayback();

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
        // Dim only the panel area: the top bar and the settings sidebar stay visible and usable.
        var backdrop = Rect("Backdrop", transform);
        backdrop.anchorMin = Vector2.zero;
        backdrop.anchorMax = Vector2.one;
        backdrop.offsetMin = Vector2.zero;
        backdrop.offsetMax = new Vector2(-300, -60);
        var shade = backdrop.gameObject.AddComponent<Image>();
        shade.color = new Color(0.07f, 0.06f, 0.05f, 0.96f);
        backdrop.SetAsFirstSibling();

        var left = Rect("Episodes", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(438, -64);

        var modes = Rect("Modes", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.sizeDelta = new Vector2(0, 28);
        modes.anchoredPosition = Vector2.zero;
        var names = new[] { "Main", "Character", "Event", "Extra", "Scenario" };
        for (int i = 0; i < names.Length; i++)
        {
            var mode = (StoryCategory)i;
            var button = MakeButton("Mode " + names[i], modes, names[i], () => SetCategory(mode));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 0.5f);
            rect.sizeDelta = new Vector2(80, 0);
            rect.anchoredPosition = new Vector2(i * 84, 0);
            modeButtons.Add(button);
        }

        var searchRect = Rect("Search", left);
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.sizeDelta = new Vector2(0, 32);
        searchRect.anchoredPosition = new Vector2(0, -34);
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find an episode", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshRows();
        });

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(0, 62);
        scrollRect.offsetMax = new Vector2(0, -72);
        var viewport = Rect("Viewport", scrollRect);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.18f);
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        listContent = Rect("Content", viewport);
        listContent.anchorMin = new Vector2(0, 1);
        listContent.anchorMax = new Vector2(1, 1);
        listContent.pivot = new Vector2(0.5f, 1);
        listContent.sizeDelta = Vector2.zero;
        var layout = listContent.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 4;
        layout.padding = new RectOffset(4, 4, 4, 4);
        var fitter = listContent.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        list = scrollRect.gameObject.AddComponent<ScrollRect>();
        list.viewport = viewport;
        list.content = listContent;
        list.horizontal = false;
        list.vertical = true;

        var pager = Rect("Pager", left);
        pager.anchorMin = new Vector2(0, 0);
        pager.anchorMax = new Vector2(1, 0);
        pager.pivot = new Vector2(0.5f, 0);
        pager.sizeDelta = new Vector2(0, 30);
        pager.anchoredPosition = Vector2.zero;

        // The panel covers the whole canvas, so a header here would sit on top of the top bar
        // and eat its clicks; the catalog status belongs inside the column instead.
        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(2, 36);
        status.rectTransform.offsetMax = new Vector2(-2, 56);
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

        var right = Rect("Reader", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(456, 18);
        // The settings sidebar starts at x=1620; stop short of it instead of running underneath.
        right.offsetMax = new Vector2(-318, -64);
        var panel = right.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(panel);

        title = Label("Episode", right, "Select an episode", 22, TextAnchor.UpperLeft);
        title.rectTransform.anchorMin = new Vector2(0, 1);
        title.rectTransform.anchorMax = new Vector2(1, 1);
        title.rectTransform.pivot = new Vector2(0.5f, 1);
        title.rectTransform.offsetMin = new Vector2(20, -56);
        title.rectTransform.offsetMax = new Vector2(-20, -14);

        meta = Label("Meta", right, "", 13, TextAnchor.UpperLeft);
        meta.rectTransform.anchorMin = new Vector2(0, 1);
        meta.rectTransform.anchorMax = new Vector2(1, 1);
        meta.rectTransform.pivot = new Vector2(0.5f, 1);
        meta.rectTransform.offsetMin = new Vector2(20, -92);
        meta.rectTransform.offsetMax = new Vector2(-20, -60);
        meta.color = new Color(1, 1, 1, 0.7f);

        var transcriptRect = Rect("Transcript", right);
        transcriptRect.anchorMin = new Vector2(0, 0);
        transcriptRect.anchorMax = new Vector2(0.56f, 1);
        transcriptRect.offsetMin = new Vector2(20, 44);
        transcriptRect.offsetMax = new Vector2(-6, -100);
        var transcriptViewport = Rect("Viewport", transcriptRect);
        Stretch(transcriptViewport);
        transcriptViewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.18f);
        transcriptViewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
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
        transcriptLayout.padding = new RectOffset(2, 2, 2, 2);
        var transcriptFitter = transcriptContent.gameObject.AddComponent<ContentSizeFitter>();
        transcriptFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        transcriptScroll = transcriptRect.gameObject.AddComponent<ScrollRect>();
        transcriptScroll.viewport = transcriptViewport;
        transcriptScroll.content = transcriptContent;
        transcriptScroll.horizontal = false;
        transcriptScroll.vertical = true;

        transcriptMessage = Label("Message", transcriptViewport,
            "Select an episode to read its transcript.", 16, TextAnchor.UpperLeft);
        Stretch(transcriptMessage.rectTransform, 10, 10, 10, 10);
        transcriptMessage.color = new Color(1, 1, 1, 0.65f);

        var stillRect = Rect("Still", right);
        stillRect.anchorMin = new Vector2(0.58f, 0);
        stillRect.anchorMax = new Vector2(1, 1);
        stillRect.offsetMin = new Vector2(0, 44);
        stillRect.offsetMax = new Vector2(-20, -100);
        stillRect.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.25f);
        stillImage = Rect("Image", stillRect).gameObject.AddComponent<RawImage>();
        Stretch(stillImage.rectTransform, 6, 6, 6, 34);
        stillImage.color = Color.white;
        stillImage.enabled = false;
        stillCaption = Label("Caption", stillRect, "", 12, TextAnchor.MiddleCenter);
        stillCaption.rectTransform.anchorMin = new Vector2(0, 0);
        stillCaption.rectTransform.anchorMax = new Vector2(1, 0);
        stillCaption.rectTransform.pivot = new Vector2(0.5f, 0);
        stillCaption.rectTransform.sizeDelta = new Vector2(-12, 28);
        stillCaption.rectTransform.anchoredPosition = new Vector2(0, 4);
        stillCaption.color = new Color(1, 1, 1, 0.65f);

        readerStatus = Label("Reader status", right, "", 12, TextAnchor.MiddleLeft);
        readerStatus.rectTransform.anchorMin = new Vector2(0, 0);
        readerStatus.rectTransform.anchorMax = new Vector2(1, 0);
        readerStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        readerStatus.rectTransform.offsetMin = new Vector2(20, 14);
        readerStatus.rectTransform.offsetMax = new Vector2(-246, 40);
        readerStatus.color = new Color(1, 1, 1, 0.55f);

        playAllButton = MakeButton("Play all", right, "Play all", TogglePlayAll);
        var playRect = (RectTransform)playAllButton.transform;
        playRect.anchorMin = new Vector2(1, 0);
        playRect.anchorMax = new Vector2(1, 0);
        playRect.pivot = new Vector2(1, 0);
        playRect.sizeDelta = new Vector2(92, 26);
        playRect.anchoredPosition = new Vector2(-20, 14);

        voiceDownload = MakeButton("Download voice", right, "Download voice", DownloadVoice);
        var downloadRect = (RectTransform)voiceDownload.transform;
        downloadRect.anchorMin = new Vector2(1, 0);
        downloadRect.anchorMax = new Vector2(1, 0);
        downloadRect.pivot = new Vector2(1, 0);
        downloadRect.sizeDelta = new Vector2(118, 26);
        downloadRect.anchoredPosition = new Vector2(-118, 14);
        voiceDownload.gameObject.SetActive(false);

        RefreshModeButtons();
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
            if (modeButtons[i]) modeButtons[i].interactable = i != (int)category;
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
    {
        var rect = Rect("Story " + entry.StoryId, listContent);
        rect.sizeDelta = new Vector2(0, 52);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1, new Color(1, 1, 1, 0.9f));
        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = 52;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = GachaViewerTheme.Tints;
        button.onClick.AddListener(() => Select(entry));

        var rowTitle = Label("Title", rect, entry.DisplayTitle, 15, TextAnchor.MiddleLeft);
        rowTitle.rectTransform.anchorMin = new Vector2(0, 0.45f);
        rowTitle.rectTransform.anchorMax = new Vector2(1, 1);
        rowTitle.rectTransform.offsetMin = new Vector2(10, 0);
        rowTitle.rectTransform.offsetMax = new Vector2(-10, -2);
        rowTitle.color = GachaViewerTheme.ButtonText;
        var subtitle = Label("Subtitle", rect, entry.Subtitle ?? string.Empty, 11, TextAnchor.MiddleLeft);
        subtitle.rectTransform.anchorMin = new Vector2(0, 0);
        subtitle.rectTransform.anchorMax = new Vector2(1, 0.45f);
        subtitle.rectTransform.offsetMin = new Vector2(10, 2);
        subtitle.rectTransform.offsetMax = new Vector2(-10, 0);
        subtitle.color = new Color(0.35f, 0.3f, 0.25f, 1);
        return rect.gameObject;
    }

    void Select(StoryEntry entry)
    {
        selected = entry;
        title.text = entry.DisplayTitle;
        meta.text = entry.Subtitle;
        readerStatus.text = "Reading " + entry.StoryId + "...";
        ShowStory(entry);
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
        background.color = new Color(1, 1, 1, index % 2 == 0 ? 0.04f : 0.015f);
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
        body.color = Color.white;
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
            image.color = i == index ? new Color(1, 0.86f, 0.45f, 0.22f) : new Color(1, 1, 1, i % 2 == 0 ? 0.04f : 0.015f);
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

        // The loader owns the sprite and drops it on the next selection; copy the texture now.
        if (stillLoader.TryLoadSelection(asset, out var sprite, out string error) && sprite)
        {
            stillImage.texture = sprite.texture;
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
        UmaDatabaseEntry.DownloadAsset(voicePlayer.MissingBank);
        voiceDownload.gameObject.SetActive(false);
        if (pendingVoiceLine >= 0) PlayLine(pendingVoiceLine);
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
