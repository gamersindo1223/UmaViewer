using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Support Gacha tab: browse the 568 support cards, build an explicit one/ten/eleven-card
/// lineup and play the authored support-card presentation. Cards are never drawn at random
/// and no currency or account state is read.
/// </summary>
public sealed class SupportGachaPanel : MonoBehaviour
{
    sealed class Cell
    {
        public SupportGachaCard Card;
        public GameObject Root;
        public Image Thumb;
        public Text Missing;
    }

    UmaViewerUI ui;
    SupportGachaStage stage;
    GalleryAssetLoader loader;
    GalleryAssetLoader overlayLoader;
    IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
    Font font;
    bool initialized, catalogLoaded;

    readonly List<SupportGachaCard> catalog = new List<SupportGachaCard>();
    readonly List<SupportGachaCard> visible = new List<SupportGachaCard>();
    readonly List<SupportGachaCard> lineup = new List<SupportGachaCard>();
    readonly List<Cell> cells = new List<Cell>();
    readonly List<GameObject> resultCells = new List<GameObject>();

    InputField search;
    RectTransform gridContent;
    Text status, pageLabel, detailName, detailMeta, detailText, detailStatus, lineupLabel, playback;
    Image fullImage;
    Button addButton, removeButton, clearButton, downloadButton;
    Button play1, play10, play11, nightButton, stepUpButton, skipButton, pauseButton, replayButton, loopButton, stopButton;

    RectTransform flashBanner, resultsPanel, resultsGridContent;
    Image flashNameImage, flashRarityBadge;
    Text flashRarityText, flashTitleText, flashFallbackNameText, resultsHeadingText;
    SupportGachaCard shownFlashCard;
    bool resultsShownForCurrentRun, resultsDismissedByUser;

    int page;
    SupportGachaCard selected;
    SupportGachaPreviewRequest lastRequest;
    bool night, stepUp, loop;
    float nextLoopAt;

    public IReadOnlyList<SupportGachaCard> Catalog => catalog;
    public IReadOnlyList<SupportGachaCard> Lineup => lineup;
    public SupportGachaCard Selected => selected;
    public SupportGachaStage Stage => stage;

    public static SupportGachaPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.SupportGacha)
        {
            owner.SupportGacha.Initialize(owner);
            return owner.SupportGacha;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[SupportGacha] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Support Gacha");
        if (existing)
        {
            var adopted = existing.GetComponent<SupportGachaPanel>()
                ?? existing.gameObject.AddComponent<SupportGachaPanel>();
            adopted.Initialize(owner);
            owner.SupportGacha = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Support Gacha", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var backdrop = root.GetComponent<Image>();
        backdrop.color = new Color(0f, 0f, 0f, 0f);
        backdrop.raycastTarget = false;
        var panel = root.AddComponent<SupportGachaPanel>();
        panel.Initialize(owner);
        owner.SupportGacha = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Support Gacha", "Shows");
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        font = UmaViewerPanelStyle.ResolveFont(ui);

        stage = new GameObject("Support gacha stage").AddComponent<SupportGachaStage>();
        stage.gameObject.SetActive(false);
        Build();
        initialized = true;
    }

    void OnEnable()
    {
        if (!initialized && ui) Initialize(ui);
        if (!initialized) return;
        if (!catalogLoaded)
        {
            if (Application.isPlaying) StartCoroutine(LoadCatalogRoutine());
            else LoadCatalog();
        }
        else RefreshGrid();
        if (stage) stage.gameObject.SetActive(true);
        RefreshDetail();
        RefreshLineup();
    }

    IEnumerator LoadCatalogRoutine()
    {
        UmaViewerPanelStyle.ShowLoading(0, 2, "Loading Support Gacha");
        yield return null;
        try
        {
            LoadCatalog();
            RefreshDetail();
            RefreshLineup();
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        UmaViewerPanelStyle.HideLoading();
        HidePresentationOverlays();
        if (stage)
        {
            stage.Stop();
            stage.gameObject.SetActive(false);
        }
        loader?.ClearPage();
        loader?.ClearSelection();
        overlayLoader?.ClearPage();
        overlayLoader?.ClearSelection();
    }

    void OnDestroy()
    {
        if (stage) stage.Stop();
        loader?.Dispose();
        loader = null;
        overlayLoader?.Dispose();
        overlayLoader = null;
    }

    void Update()
    {
        if (!stage || !stage.isActiveAndEnabled) return;
        if (stage.Request != null)
        {
            string phase = stage.CurrentPhase?.ToString() ?? "-";
            playback.text = (stage.IsComplete ? "Complete"
                : stage.IsPaused ? "Paused"
                : stage.IsPlaying ? "Playing" : "Ready")
                + " · " + phase + " · " + stage.Time.ToString("0.00") + "/" + stage.Duration.ToString("0.00") + "s";
            if (stage.Warnings.Count > 0) playback.text += "\n" + stage.Warnings[0];
            pauseButton.interactable = !stage.IsComplete;
            if (skipButton) skipButton.interactable = stage.CanSkip;
            replayButton.interactable = true;
            stopButton.interactable = true;
            var pauseLabel = pauseButton.GetComponentInChildren<Text>();
            if (pauseLabel) pauseLabel.text = stage.IsPaused ? "Resume" : "Pause";

            SyncFlashBanner(stage.ActiveFlashCard);
            SyncResultsOverlay(stage.IsResultReady, stage.Request.Results);

            if (stage.IsComplete && loop && Time.unscaledTime >= nextLoopAt)
            {
                nextLoopAt = Time.unscaledTime + 0.6f;
                ResetRunOverlayState();
                stage.Restart();
            }
        }
        else
        {
            playback.text = "No presentation loaded.";
            pauseButton.interactable = false;
            if (skipButton) skipButton.interactable = false;
            replayButton.interactable = false;
            stopButton.interactable = false;
            HidePresentationOverlays();
        }
    }

    void LoadCatalog()
    {
        try
        {
            var main = UmaViewerMain.Instance;
            assets = main ? main.AbList : null;
            if (assets == null || assets.Count == 0)
            {
                if (status) status.text = "The asset list is not loaded.";
                return;
            }
            loader?.Dispose();
            loader = new GalleryAssetLoader(assets);
            overlayLoader?.Dispose();
            overlayLoader = new GalleryAssetLoader(assets);
            using var connection = UmaDatabaseController.Instance.OpenLiveMasterReadConnection();
            var rows = GalleryDatabase.ReadSupportCards(connection);
            catalog.Clear();
            catalog.AddRange(SupportGachaCatalog.Build(rows, assets.ContainsKey));
            catalogLoaded = true;
            page = 0;
            RefreshGrid();
            if (status) status.text = catalog.Count + " support cards · " + catalog.Count(card => card.IsAvailable) + " installed";
        }
        catch (Exception exception)
        {
            if (status) status.text = "Could not read support cards: " + exception.Message;
        }
    }

    void Build()
    {
        // Flush-left 400px sidebar directly under the 60px TopBar, matching Shows / Characters / Props.
        var left = Rect("Catalog", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(400, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        status = Label("Status", left, "Loading support cards...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 1);
        status.rectTransform.anchorMax = new Vector2(1, 1);
        status.rectTransform.pivot = new Vector2(0.5f, 1);
        status.rectTransform.offsetMin = new Vector2(10, -28);
        status.rectTransform.offsetMax = new Vector2(-10, -4);
        status.color = UmaViewerPanelStyle.TextMuted;

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find a support card", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -62);
        searchRect.offsetMax = new Vector2(-6, -32);
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshGrid();
        });

        gridContent = UmaViewerPanelStyle.CreateScrollView("Scroll View", left, out var scroll, spacing: 4f, padding: 4);
        var scrollRect = (RectTransform)scroll.transform;
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = new Vector2(4, 38);
        scrollRect.offsetMax = new Vector2(-4, -66);

        var pager = Rect("Pager", left);
        pager.anchorMin = new Vector2(0, 0);
        pager.anchorMax = new Vector2(1, 0);
        pager.pivot = new Vector2(0.5f, 0);
        pager.offsetMin = new Vector2(6, 4);
        pager.offsetMax = new Vector2(-6, 34);

        var prev = MakeButton("Prev", pager, "Prev", () => { if (page > 0) { page--; RefreshGrid(); } });
        var prevRect = (RectTransform)prev.transform;
        prevRect.anchorMin = new Vector2(0, 0);
        prevRect.anchorMax = new Vector2(0, 1);
        prevRect.pivot = new Vector2(0, 0.5f);
        prevRect.sizeDelta = new Vector2(66, 0);
        prevRect.anchoredPosition = Vector2.zero;

        var next = MakeButton("Next", pager, "Next", () =>
        {
            if (page + 1 < SupportGachaCatalog.PageCount(visible.Count)) { page++; RefreshGrid(); }
        });
        var nextRect = (RectTransform)next.transform;
        nextRect.anchorMin = new Vector2(0, 0);
        nextRect.anchorMax = new Vector2(0, 1);
        nextRect.pivot = new Vector2(0, 0.5f);
        nextRect.sizeDelta = new Vector2(66, 0);
        nextRect.anchoredPosition = new Vector2(72, 0);

        pageLabel = Label("Page", pager, "", 12, TextAnchor.MiddleRight);
        Stretch(pageLabel.rectTransform, 144, 0, 4, 0);
        pageLabel.color = UmaViewerPanelStyle.TextMuted;

        BuildDetail();
    }

    void BuildDetail()
    {
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float edge = sidebar + UmaViewerPanelStyle.PanelGap;

        var right = Rect("Detail", transform);
        right.anchorMin = new Vector2(1, 0);
        right.anchorMax = new Vector2(1, 1);
        right.pivot = new Vector2(1, 0.5f);
        right.offsetMin = new Vector2(-(edge + 360f), 8);
        right.offsetMax = new Vector2(-edge, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        // Layout-driven scrollable column prevents any overlap regardless of screen resolution.
        var body = UmaViewerPanelStyle.CreateScrollView("DetailScroll", right, out var detailScroll,
            spacing: 8f, padding: 12, controlChildHeight: true);
        var detailScrollRect = (RectTransform)detailScroll.transform;
        Stretch(detailScrollRect, 4, 4, 4, 4);
        var viewportImage = detailScrollRect.Find("Viewport")?.GetComponent<Image>();
        if (viewportImage) viewportImage.color = Color.clear;

        var imageRect = Rect("Art", body);
        var imageLe = imageRect.gameObject.AddComponent<LayoutElement>();
        imageLe.preferredHeight = 280;
        imageLe.minHeight = 160;
        fullImage = imageRect.gameObject.AddComponent<Image>();
        fullImage.preserveAspect = true;
        fullImage.color = Color.white;

        detailName = LayoutLabel("Name", body, "Choose a support card", 16, UmaViewerPanelStyle.TextPrimary);
        detailMeta = LayoutLabel("Meta", body, "", 12, UmaViewerPanelStyle.TextMuted);
        detailText = LayoutLabel("Text", body, "", 12, UmaViewerPanelStyle.TextPrimary);
        detailStatus = LayoutLabel("DetailStatus", body, "", 11, UmaViewerPanelStyle.TextError);

        var row1 = ButtonRow("LineupActions1", body, 30);
        addButton = MakeButton("Add", row1, "Add to lineup", AddSelected);
        removeButton = MakeButton("Remove", row1, "Remove last", RemoveLast);

        var row2 = ButtonRow("LineupActions2", body, 30);
        clearButton = MakeButton("Clear", row2, "Clear lineup", ClearLineup);
        downloadButton = MakeButton("Download", row2, "Download card", DownloadSelected);

        lineupLabel = LayoutLabel("Lineup", body, "Lineup 0/11", 12, UmaViewerPanelStyle.TextPrimary);

        var row3 = ButtonRow("PlayRow", body, 30);
        play1 = MakeButton("Play1", row3, "Play 1", () => Play(1));
        play10 = MakeButton("Play10", row3, "Play 10", () => Play(10));
        play11 = MakeButton("Play11", row3, "Play 11", () => Play(11));

        var row4 = ButtonRow("OptionsRow1", body, 28);
        nightButton = MakeButton("Night", row4, SkyLabel(), ToggleNight);
        stepUpButton = MakeButton("StepUp", row4, StepUpLabel(), ToggleStepUp);

        var row4b = ButtonRow("OptionsRow2", body, 28);
        loopButton = MakeButton("Loop", row4b, "Loop off", ToggleLoop);
        skipButton = MakeButton("Skip", row4b, "Skip", SkipPlayback);

        var row5 = ButtonRow("TransportRow", body, 28);
        pauseButton = MakeButton("Pause", row5, "Pause", TogglePause);
        replayButton = MakeButton("Replay", row5, "Replay", Replay);
        stopButton = MakeButton("Stop", row5, "Stop", StopPlayback);

        playback = LayoutLabel("Playback", body, "No presentation loaded.", 11, UmaViewerPanelStyle.TextMuted);

        BuildViewportOverlays(edge);

        SetDetailButtons(false);
        SetTransport(false);
    }

    RectTransform ButtonRow(string name, Transform parent, float height)
    {
        var row = Rect(name, parent);
        var le = row.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 6;
        hl.childControlWidth = true;
        hl.childControlHeight = true;
        hl.childForceExpandWidth = true;
        hl.childForceExpandHeight = true;
        return row;
    }

    Text LayoutLabel(string name, Transform parent, string value, int size, Color color)
    {
        var label = Label(name, parent, value, size, TextAnchor.UpperLeft);
        label.color = color;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    void RefreshGrid()
    {
        foreach (var cell in cells) DestroyObject(cell.Root);
        cells.Clear();
        loader?.ClearPage();
        visible.Clear();
        string query = search ? search.text : null;
        foreach (var card in catalog)
            if (SupportGachaCatalog.Matches(card, query)) visible.Add(card);
        page = SupportGachaCatalog.ClampPage(page, visible.Count);
        int start = page * SupportGachaCatalog.PageSize;
        int end = Mathf.Min(start + SupportGachaCatalog.PageSize, visible.Count);
        for (int i = start; i < end; i++) cells.Add(CreateCell(visible[i]));
        if (pageLabel)
            pageLabel.text = visible.Count == 0 ? "No matches"
                : "Page " + (page + 1) + "/" + SupportGachaCatalog.PageCount(visible.Count)
                  + " · " + visible.Count + " cards";
    }

    Cell CreateCell(SupportGachaCard card)
    {
        Sprite thumb = null;
        if (loader != null && loader.TryLoadPage(card.ThumbAsset, out var sprite, out _) && sprite)
            thumb = sprite;

        string meta = card.RarityLabel + " · " + card.Id + (card.IsAvailable ? string.Empty : " · MISSING");
        var parent = gridContent ? gridContent : FindContent();
        var go = UmaViewerPanelStyle.CreateListRow(ui, parent, "Card " + card.Id, card.Name, meta,
            thumb, 54f, font, () => Select(card), out var rowLabel);
        if (!card.IsAvailable && rowLabel) rowLabel.color = UmaViewerPanelStyle.TextError;

        var container = go.GetComponent<UmaUIContainer>();
        return new Cell
        {
            Card = card,
            Root = go,
            Thumb = container ? container.Image : go.transform.Find("Icon")?.GetComponent<Image>(),
            Missing = null
        };
    }

    Transform FindContent()
    {
        var scroll = GetComponentInChildren<ScrollRect>(true);
        return scroll && scroll.content ? scroll.content : transform;
    }

    void Select(SupportGachaCard card)
    {
        selected = card;
        RefreshDetail();
        RefreshLineup();
    }

    void RefreshDetail()
    {
        if (detailName == null) return;
        if (selected == null)
        {
            detailName.text = "Choose a support card";
            detailMeta.text = "";
            detailText.text = "";
            detailStatus.text = "";
            if (fullImage) fullImage.sprite = null;
            SetDetailButtons(false);
            return;
        }
        detailName.text = selected.Name;
        detailMeta.text = selected.RarityLabel + " · " + selected.Id
            + (string.IsNullOrEmpty(selected.Group) ? "" : " · " + selected.Group);
        detailText.text = string.IsNullOrEmpty(selected.Title) ? "" : selected.Title;
        detailStatus.text = selected.IsAvailable ? "" : (selected.AvailabilityError ?? "Card art is not installed.");
        if (fullImage)
        {
            fullImage.sprite = null;
            string error = null;
            if (loader != null && loader.TryLoadSelection(selected.FullArtAsset, out var sprite, out error))
                fullImage.sprite = sprite;
            else if (!string.IsNullOrEmpty(error)) detailStatus.text = error;
        }
        SetDetailButtons(true);
        addButton.interactable = selected.IsAvailable && !lineup.Contains(selected) && lineup.Count < 11;
        removeButton.interactable = lineup.Count > 0;
        clearButton.interactable = lineup.Count > 0;
        downloadButton.interactable = !selected.IsAvailable;
    }

    void SetDetailButtons(bool hasSelection)
    {
        if (addButton) addButton.interactable = hasSelection;
        if (removeButton) removeButton.interactable = hasSelection;
        if (clearButton) clearButton.interactable = hasSelection;
        if (downloadButton) downloadButton.interactable = hasSelection;
    }

    void RefreshLineup()
    {
        if (!lineupLabel) return;
        string names = lineup.Count == 0 ? "Add cards from the catalog." : string.Join(" · ",
            lineup.Select(card => card.RarityLabel + " " + card.Name));
        lineupLabel.text = "Lineup " + lineup.Count + "/11\n" + names;
        if (addButton)
            addButton.interactable = selected != null && selected.IsAvailable
                && !lineup.Contains(selected) && lineup.Count < 11;
        if (removeButton) removeButton.interactable = lineup.Count > 0;
        if (clearButton) clearButton.interactable = lineup.Count > 0;
        if (play1) play1.interactable = lineup.Count >= 1;
        if (play10) play10.interactable = lineup.Count >= 10;
        if (play11) play11.interactable = lineup.Count >= 11;
    }

    void AddSelected()
    {
        if (selected == null || lineup.Contains(selected) || lineup.Count >= 11) return;
        if (!selected.IsAvailable)
        {
            detailStatus.text = selected.AvailabilityError ?? "Card art is not installed.";
            return;
        }
        lineup.Add(selected);
        RefreshLineup();
    }

    void RemoveLast()
    {
        if (lineup.Count == 0) return;
        lineup.RemoveAt(lineup.Count - 1);
        RefreshLineup();
    }

    void ClearLineup()
    {
        lineup.Clear();
        RefreshLineup();
    }

    void DownloadSelected()
    {
        if (selected == null) return;
        var keys = new[] { selected.FullArtAsset, selected.SmallArtAsset, selected.ThumbAsset };
        int started = 0;
        UmaViewerPanelStyle.ShowLoading(0, keys.Length, "Downloading Support Card");
        try
        {
            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                if (string.IsNullOrEmpty(key) || assets == null || !assets.TryGetValue(key, out var entry)) continue;
                if (File.Exists(entry.Path)) continue;
                UmaViewerPanelStyle.ShowLoading(i + 1, keys.Length, "Downloading Support Card");
                UmaDatabaseEntry.DownloadAsset(entry);
                started++;
            }
            detailStatus.text = started == 0 ? "Nothing to download." : "Downloaded " + started + " asset(s).";
            int id = selected.Id;
            lineup.Clear();
            LoadCatalog();
            selected = catalog.FirstOrDefault(card => card.Id == id);
            RefreshDetail();
            RefreshLineup();
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
    }

    void Play(int count)
    {
        if (lineup.Count < count) return;
        var cards = lineup.Take(count).ToArray();
        SupportGachaPreviewRequest request;
        try
        {
            request = count == 1 ? SupportGachaPreviewRequest.Single(cards[0], Sky, stepUp)
                : count == 10 ? SupportGachaPreviewRequest.Ten(cards, Sky, stepUp)
                : SupportGachaPreviewRequest.Eleven(cards, Sky, stepUp);
            SupportGachaSequence.ResolveAssets(request, assets, File.Exists);
        }
        catch (Exception exception)
        {
            playback.text = "Cannot play: " + exception.Message;
            return;
        }
        lastRequest = request;
        if (!stage) return;
        ResetRunOverlayState();
        stage.gameObject.SetActive(true);
        if (!stage.Play(request))
        {
            playback.text = "Cannot play: " + (stage.LastError ?? "unknown error");
            return;
        }
        nextLoopAt = Time.unscaledTime + 0.6f;
    }

    SupportGachaSky Sky => night ? SupportGachaSky.Night : SupportGachaSky.Normal;

    string SkyLabel() => night ? "BG: Nighttime" : "BG: Daytime";

    string StepUpLabel() => stepUp ? "Step-up: On" : "Step-up: Off";

    void ToggleNight()
    {
        night = !night;
        var label = nightButton ? nightButton.GetComponentInChildren<Text>() : null;
        if (label) label.text = SkyLabel();

        if (stage && stage.Request != null)
        {
            var updated = stage.Request.WithSky(Sky);
            try
            {
                if (assets != null) SupportGachaSequence.ResolveAssets(updated, assets, File.Exists);
                lastRequest = updated;
                ResetRunOverlayState();
                stage.gameObject.SetActive(true);
                if (!stage.Play(updated))
                    playback.text = "Cannot switch BG: " + (stage.LastError ?? "unknown error");
                else
                    nextLoopAt = Time.unscaledTime + 0.6f;
            }
            catch (Exception exception)
            {
                playback.text = "Cannot switch BG: " + exception.Message;
            }
        }
        else if (lastRequest != null)
        {
            lastRequest = lastRequest.WithSky(Sky);
        }
    }

    void ToggleStepUp()
    {
        stepUp = !stepUp;
        var label = stepUpButton ? stepUpButton.GetComponentInChildren<Text>() : null;
        if (label) label.text = StepUpLabel();

        if (stage && stage.Request != null)
        {
            var updated = stage.Request.WithStepUp(stepUp);
            try
            {
                if (assets != null) SupportGachaSequence.ResolveAssets(updated, assets, File.Exists);
                lastRequest = updated;
                ResetRunOverlayState();
                stage.gameObject.SetActive(true);
                if (!stage.Play(updated))
                    playback.text = "Cannot switch Step-up: " + (stage.LastError ?? "unknown error");
                else
                    nextLoopAt = Time.unscaledTime + 0.6f;
            }
            catch (Exception exception)
            {
                playback.text = "Cannot switch Step-up: " + exception.Message;
            }
        }
        else if (lastRequest != null)
        {
            lastRequest = lastRequest.WithStepUp(stepUp);
        }
    }

    void SkipPlayback()
    {
        if (stage && stage.CanSkip)
            stage.SkipToResult();
    }

    void ToggleLoop()
    {
        loop = !loop;
        var label = loopButton.GetComponentInChildren<Text>();
        if (label) label.text = loop ? "Loop on" : "Loop off";
    }

    void TogglePause()
    {
        if (!stage || stage.Request == null) return;
        if (stage.IsPaused) stage.Resume(); else stage.Pause();
    }

    void Replay()
    {
        ResetRunOverlayState();
        if (stage && stage.Request != null) stage.Restart();
        else if (lastRequest != null) Play(lastRequest.DrawCount);
    }

    void StopPlayback()
    {
        HidePresentationOverlays();
        if (!stage) return;
        stage.Stop();
        stage.gameObject.SetActive(false);
        playback.text = "Stopped.";
    }

    void SetTransport(bool enabled)
    {
        if (pauseButton) pauseButton.interactable = enabled;
        if (skipButton) skipButton.interactable = enabled;
        if (replayButton) replayButton.interactable = enabled;
        if (stopButton) stopButton.interactable = enabled;
    }

    void BuildViewportOverlays(float rightEdgeInset)
    {
        float leftInset = 412f;
        float rightInset = rightEdgeInset + 372f;

        // 1. Card Nameplate Flash Banner (GachaFlashSupportCard equivalent on SupportCardFlashIn/Out).
        flashBanner = Rect("SupportCardFlashBanner", transform);
        flashBanner.anchorMin = new Vector2(0f, 0f);
        flashBanner.anchorMax = new Vector2(1f, 0f);
        flashBanner.pivot = new Vector2(0.5f, 0f);
        flashBanner.offsetMin = new Vector2(leftInset + 24f, 18f);
        flashBanner.offsetMax = new Vector2(-(rightInset + 24f), 104f);
        var bannerBg = flashBanner.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(bannerBg);
        bannerBg.raycastTarget = false;

        var badgeRect = Rect("RarityBadge", flashBanner);
        badgeRect.anchorMin = new Vector2(0f, 0.5f);
        badgeRect.anchorMax = new Vector2(0f, 0.5f);
        badgeRect.pivot = new Vector2(0f, 0.5f);
        badgeRect.anchoredPosition = new Vector2(16f, 0f);
        badgeRect.sizeDelta = new Vector2(64f, 52f);
        flashRarityBadge = badgeRect.gameObject.AddComponent<Image>();
        flashRarityBadge.color = new Color(0.86f, 0.89f, 0.94f, 1f);
        flashRarityBadge.raycastTarget = false;

        flashRarityText = Label("RarityLabel", badgeRect, "SSR", 18, TextAnchor.MiddleCenter);
        flashRarityText.fontStyle = FontStyle.Bold;
        flashRarityText.raycastTarget = false;
        Stretch(flashRarityText.rectTransform);

        flashTitleText = Label("CardTitle", flashBanner, "", 13, TextAnchor.LowerLeft);
        flashTitleText.color = UmaViewerPanelStyle.TextMuted;
        flashTitleText.raycastTarget = false;
        flashTitleText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        flashTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
        flashTitleText.rectTransform.offsetMin = new Vector2(94f, 2f);
        flashTitleText.rectTransform.offsetMax = new Vector2(-16f, -10f);

        var nameImgRect = Rect("NameTexture", flashBanner);
        nameImgRect.anchorMin = new Vector2(0f, 0f);
        nameImgRect.anchorMax = new Vector2(1f, 0.55f);
        nameImgRect.offsetMin = new Vector2(94f, 8f);
        nameImgRect.offsetMax = new Vector2(-16f, 2f);
        flashNameImage = nameImgRect.gameObject.AddComponent<Image>();
        flashNameImage.preserveAspect = true;
        flashNameImage.color = Color.white;
        flashNameImage.raycastTarget = false;
        flashNameImage.enabled = false;

        flashFallbackNameText = Label("CardNameFallback", flashBanner, "", 20, TextAnchor.UpperLeft);
        flashFallbackNameText.fontStyle = FontStyle.Bold;
        flashFallbackNameText.raycastTarget = false;
        flashFallbackNameText.rectTransform.anchorMin = new Vector2(0f, 0f);
        flashFallbackNameText.rectTransform.anchorMax = new Vector2(1f, 0.55f);
        flashFallbackNameText.rectTransform.offsetMin = new Vector2(94f, 8f);
        flashFallbackNameText.rectTransform.offsetMax = new Vector2(-16f, 2f);

        flashBanner.gameObject.SetActive(false);

        // 2. Final Support Summon Results Summary Overlay (shown at ResultStart).
        resultsPanel = Rect("SupportResultsOverlay", transform);
        resultsPanel.anchorMin = Vector2.zero;
        resultsPanel.anchorMax = Vector2.one;
        resultsPanel.offsetMin = new Vector2(leftInset, 12f);
        resultsPanel.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 12f));
        var resultsBg = resultsPanel.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(resultsBg);
        resultsBg.raycastTarget = true;

        resultsHeadingText = Label("ResultsHeading", resultsPanel, "Support Summon Results", 18, TextAnchor.MiddleLeft);
        resultsHeadingText.fontStyle = FontStyle.Bold;
        resultsHeadingText.rectTransform.anchorMin = new Vector2(0f, 1f);
        resultsHeadingText.rectTransform.anchorMax = new Vector2(1f, 1f);
        resultsHeadingText.rectTransform.pivot = new Vector2(0.5f, 1f);
        resultsHeadingText.rectTransform.offsetMin = new Vector2(16f, -44f);
        resultsHeadingText.rectTransform.offsetMax = new Vector2(-116f, -8f);

        var closeResultsBtn = MakeButton("CloseResults", resultsPanel, "Close", DismissResultsOverlay);
        var closeBtnRect = (RectTransform)closeResultsBtn.transform;
        closeBtnRect.anchorMin = new Vector2(1f, 1f);
        closeBtnRect.anchorMax = new Vector2(1f, 1f);
        closeBtnRect.pivot = new Vector2(1f, 1f);
        closeBtnRect.anchoredPosition = new Vector2(-12f, -10f);
        closeBtnRect.sizeDelta = new Vector2(92f, 30f);

        var scrollHost = Rect("ResultsScroll", resultsPanel);
        scrollHost.anchorMin = Vector2.zero;
        scrollHost.anchorMax = Vector2.one;
        scrollHost.offsetMin = new Vector2(12f, 12f);
        scrollHost.offsetMax = new Vector2(-12f, -50f);
        var viewport = Rect("Viewport", scrollHost);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        viewport.gameObject.AddComponent<RectMask2D>();

        resultsGridContent = Rect("Content", viewport);
        resultsGridContent.anchorMin = new Vector2(0f, 1f);
        resultsGridContent.anchorMax = new Vector2(1f, 1f);
        resultsGridContent.pivot = new Vector2(0.5f, 1f);
        resultsGridContent.sizeDelta = Vector2.zero;
        var grid = resultsGridContent.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(132f, 196f);
        grid.spacing = new Vector2(10f, 10f);
        grid.padding = new RectOffset(8, 8, 8, 8);
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.constraint = GridLayoutGroup.Constraint.Flexible;
        resultsGridContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var scroll = scrollHost.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = resultsGridContent;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28f;

        resultsPanel.gameObject.SetActive(false);
    }

    void ResetRunOverlayState()
    {
        shownFlashCard = null;
        resultsShownForCurrentRun = false;
        resultsDismissedByUser = false;
        if (flashBanner) flashBanner.gameObject.SetActive(false);
        if (resultsPanel) resultsPanel.gameObject.SetActive(false);
        ClearResultCells();
        overlayLoader?.ClearPage();
        overlayLoader?.ClearSelection();
    }

    void HidePresentationOverlays()
    {
        ResetRunOverlayState();
    }

    void DismissResultsOverlay()
    {
        resultsDismissedByUser = true;
        if (resultsPanel) resultsPanel.gameObject.SetActive(false);
    }

    void SyncFlashBanner(SupportGachaCard card)
    {
        if (!flashBanner) return;
        if (card == null)
        {
            shownFlashCard = null;
            if (flashBanner.gameObject.activeSelf)
                flashBanner.gameObject.SetActive(false);
            return;
        }
        if (ReferenceEquals(shownFlashCard, card) && flashBanner.gameObject.activeSelf)
            return;

        shownFlashCard = card;
        flashRarityText.text = card.RarityLabel;
        flashRarityBadge.color = card.Rarity >= 3
            ? new Color(0.91f, 0.80f, 0.98f, 1f)
            : card.Rarity == 2
                ? new Color(0.98f, 0.90f, 0.65f, 1f)
                : new Color(0.85f, 0.90f, 0.96f, 1f);
        flashTitleText.text = string.IsNullOrEmpty(card.Title) ? ("Card " + card.Id) : card.Title;

        Sprite nameSprite = null;
        if (!string.IsNullOrEmpty(card.NameTextureAsset) && overlayLoader != null)
            overlayLoader.TryLoadSelection(card.NameTextureAsset, out nameSprite, out _);

        if (nameSprite != null)
        {
            flashNameImage.sprite = nameSprite;
            flashNameImage.enabled = true;
            flashFallbackNameText.text = "";
        }
        else
        {
            flashNameImage.sprite = null;
            flashNameImage.enabled = false;
            flashFallbackNameText.text = card.Name;
        }
        flashBanner.gameObject.SetActive(true);
    }

    void SyncResultsOverlay(bool ready, IReadOnlyList<SupportGachaCard> results)
    {
        if (!resultsPanel) return;
        if (!ready || results == null || results.Count == 0 || resultsDismissedByUser)
        {
            if (!ready)
            {
                resultsShownForCurrentRun = false;
                resultsDismissedByUser = false;
            }
            if (resultsPanel.gameObject.activeSelf && (!ready || resultsDismissedByUser))
                resultsPanel.gameObject.SetActive(false);
            return;
        }
        if (resultsShownForCurrentRun && resultsPanel.gameObject.activeSelf)
            return;

        ClearResultCells();
        overlayLoader?.ClearPage();
        resultsHeadingText.text = results.Count == 1
            ? "Support Summon Result"
            : "Support Summon Results · " + results.Count;

        for (int i = 0; i < results.Count; i++)
            resultCells.Add(CreateResultTile(results[i], i));

        resultsShownForCurrentRun = true;
        resultsPanel.gameObject.SetActive(true);
    }

    GameObject CreateResultTile(SupportGachaCard card, int index)
    {
        var tile = Rect("ResultCard_" + (index + 1), resultsGridContent);
        var bg = tile.gameObject.AddComponent<Image>();
        bg.color = Color.white;

        var artRect = Rect("Art", tile);
        artRect.anchorMin = new Vector2(0f, 0.30f);
        artRect.anchorMax = new Vector2(1f, 1f);
        artRect.offsetMin = new Vector2(6f, 4f);
        artRect.offsetMax = new Vector2(-6f, -6f);
        var artImg = artRect.gameObject.AddComponent<Image>();
        artImg.preserveAspect = true;
        artImg.color = Color.white;

        Sprite art = null;
        if (overlayLoader != null)
        {
            if (!overlayLoader.TryLoadPage(card.SmallArtAsset, out art, out _) || !art)
                overlayLoader.TryLoadPage(card.ThumbAsset, out art, out _);
        }
        artImg.sprite = art;
        artImg.enabled = art != null;

        string sub = string.IsNullOrEmpty(card.Title) ? "" : ("\n" + card.Title);
        var caption = Label("Caption", tile,
            (index + 1) + ". [" + card.RarityLabel + "] " + card.Name + sub,
            11, TextAnchor.UpperCenter);
        caption.color = GachaViewerTheme.PanelText;
        caption.rectTransform.anchorMin = new Vector2(0f, 0f);
        caption.rectTransform.anchorMax = new Vector2(1f, 0.30f);
        caption.rectTransform.offsetMin = new Vector2(4f, 4f);
        caption.rectTransform.offsetMax = new Vector2(-4f, -2f);
        return tile.gameObject;
    }

    void ClearResultCells()
    {
        for (int i = 0; i < resultCells.Count; i++)
            if (resultCells[i]) DestroyObject(resultCells[i]);
        resultCells.Clear();
    }

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
    {
        var rect = Rect(name, parent);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = value;
        // Panels use the theme's translucent white surface, so labels must be dark.
        text.color = GachaViewerTheme.PanelText;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
        => UmaViewerPanelStyle.CreateActionButton(name, parent, value, font, clicked, 13);

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static void PlaceBottom(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(0, 0);
        rect.pivot = new Vector2(0, 0);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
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

    static void DestroyObject(GameObject target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
    }
}
