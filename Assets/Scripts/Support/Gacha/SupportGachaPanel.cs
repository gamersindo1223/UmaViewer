using System;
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
    IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
    Font font;
    bool initialized, catalogLoaded;

    readonly List<SupportGachaCard> catalog = new List<SupportGachaCard>();
    readonly List<SupportGachaCard> visible = new List<SupportGachaCard>();
    readonly List<SupportGachaCard> lineup = new List<SupportGachaCard>();
    readonly List<Cell> cells = new List<Cell>();

    InputField search;
    RectTransform gridContent;
    Text status, pageLabel, detailName, detailMeta, detailText, detailStatus, lineupLabel, playback;
    Image fullImage;
    Button addButton, removeButton, clearButton, downloadButton;
    Button play1, play10, play11, nightButton, pauseButton, replayButton, loopButton, stopButton;
    int page;
    SupportGachaCard selected;
    SupportGachaPreviewRequest lastRequest;
    bool night, loop;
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
        JukeboxPanel.InjectTab(owner, tabs, root, "Support Gacha", "Gacha");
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

        stage = new GameObject("Support gacha stage").AddComponent<SupportGachaStage>();
        stage.gameObject.SetActive(false);
        Build();
        initialized = true;
    }

    void OnEnable()
    {
        if (!initialized && ui) Initialize(ui);
        if (!initialized) return;
        if (!catalogLoaded) LoadCatalog();
        else RefreshGrid();
        if (stage) stage.gameObject.SetActive(true);
        RefreshDetail();
        RefreshLineup();
    }

    void OnDisable()
    {
        if (stage)
        {
            stage.Stop();
            stage.gameObject.SetActive(false);
        }
        loader?.ClearPage();
        loader?.ClearSelection();
    }

    void OnDestroy()
    {
        if (stage) stage.Stop();
        loader?.Dispose();
        loader = null;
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
            replayButton.interactable = true;
            stopButton.interactable = true;
            var pauseLabel = pauseButton.GetComponentInChildren<Text>();
            if (pauseLabel) pauseLabel.text = stage.IsPaused ? "Resume" : "Pause";
            if (stage.IsComplete && loop && Time.unscaledTime >= nextLoopAt)
            {
                nextLoopAt = Time.unscaledTime + 0.6f;
                stage.Restart();
            }
        }
        else
        {
            playback.text = "No presentation loaded.";
            pauseButton.interactable = false;
            replayButton.interactable = false;
            stopButton.interactable = false;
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
        var left = Rect("Catalog", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.offsetMin = new Vector2(24, 24);
        left.offsetMax = new Vector2(464, -24);
        GachaViewerTheme.Panel(left.gameObject.AddComponent<Image>());

        var title = Label("Title", left, "Support Gacha", 18, TextAnchor.UpperLeft);
        Place(title.rectTransform, 14, 10, 380, 26);
        status = Label("Status", left, "Loading support cards...", 12, TextAnchor.UpperLeft);
        Place(status.rectTransform, 14, 38, 412, 34);
        status.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.75f);

        var searchRect = Rect("Search", left);
        Place(searchRect, 14, 76, 412, 30);
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        searchImage.color = new Color(1, 1, 1, 0.72f);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find a support card", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(0.2f, 0.2f, 0.2f, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshGrid();
        });

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(14, 46);
        scrollRect.offsetMax = new Vector2(-14, -114);
        var scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28;
        var viewport = Rect("Viewport", scrollRect);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.12f);
        viewport.gameObject.AddComponent<RectMask2D>();
        var content = Rect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.sizeDelta = Vector2.zero;
        gridContent = content;
        var grid = content.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(204, 64);
        grid.spacing = new Vector2(6, 6);
        grid.padding = new RectOffset(4, 4, 4, 4);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport;
        scroll.content = content;

        var prev = MakeButton("Prev", left, "Prev", () => { if (page > 0) { page--; RefreshGrid(); } });
        PlaceBottom((RectTransform)prev.transform, 14, 12, 74, 28);
        var next = MakeButton("Next", left, "Next", () =>
        {
            if (page + 1 < SupportGachaCatalog.PageCount(visible.Count)) { page++; RefreshGrid(); }
        });
        PlaceBottom((RectTransform)next.transform, 94, 12, 74, 28);
        pageLabel = Label("Page", left, "", 12, TextAnchor.MiddleRight);
        PlaceBottom(pageLabel.rectTransform, 170, 14, 256, 24);
        pageLabel.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.75f);

        BuildDetail();
    }

    void BuildDetail()
    {
        var right = Rect("Detail", transform);
        right.anchorMin = new Vector2(1, 0);
        right.anchorMax = new Vector2(1, 1);
        // The settings inspector is docked on the right and stays visible on every tab, so this
        // column ends just left of it instead of running underneath it.
        float sidebar = 300f;
        var settings = ui != null && ui.canvasScaler != null
            ? ui.canvasScaler.transform.Find("UI/Panels/Settings") as RectTransform
            : null;
        if (settings != null && settings.rect.width > 0) sidebar = settings.rect.width;
        float edge = sidebar + 12;
        right.offsetMin = new Vector2(-(edge + 340), 24);
        right.offsetMax = new Vector2(-edge, -24);
        GachaViewerTheme.Panel(right.gameObject.AddComponent<Image>());

        var imageRect = Rect("Art", right);
        Place(imageRect, 18, 16, 304, 380);
        fullImage = imageRect.gameObject.AddComponent<Image>();
        fullImage.preserveAspect = true;
        fullImage.color = new Color(1, 1, 1, 0.92f);

        detailName = Label("Name", right, "Choose a support card", 16, TextAnchor.UpperLeft);
        Place(detailName.rectTransform, 18, 404, 304, 46);
        detailMeta = Label("Meta", right, "", 12, TextAnchor.UpperLeft);
        Place(detailMeta.rectTransform, 18, 448, 304, 24);
        detailMeta.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.75f);
        detailText = Label("Text", right, "", 12, TextAnchor.UpperLeft);
        Place(detailText.rectTransform, 18, 472, 304, 48);
        detailText.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.85f);
        detailStatus = Label("DetailStatus", right, "", 11, TextAnchor.UpperLeft);
        Place(detailStatus.rectTransform, 18, 518, 304, 30);
        detailStatus.color = new Color(0.7f, 0.25f, 0.15f, 1f);

        addButton = MakeButton("Add", right, "Add to lineup", AddSelected);
        Place((RectTransform)addButton.transform, 18, 552, 146, 30);
        removeButton = MakeButton("Remove", right, "Remove last", RemoveLast);
        Place((RectTransform)removeButton.transform, 170, 552, 152, 30);
        clearButton = MakeButton("Clear", right, "Clear lineup", ClearLineup);
        Place((RectTransform)clearButton.transform, 18, 586, 146, 30);
        downloadButton = MakeButton("Download", right, "Download card", DownloadSelected);
        Place((RectTransform)downloadButton.transform, 170, 586, 152, 30);

        lineupLabel = Label("Lineup", right, "Lineup 0/11", 12, TextAnchor.UpperLeft);
        Place(lineupLabel.rectTransform, 18, 622, 304, 54);
        lineupLabel.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.9f);

        play1 = MakeButton("Play1", right, "Play 1", () => Play(1));
        Place((RectTransform)play1.transform, 18, 680, 92, 30);
        play10 = MakeButton("Play10", right, "Play 10", () => Play(10));
        Place((RectTransform)play10.transform, 116, 680, 96, 30);
        play11 = MakeButton("Play11", right, "Play 11", () => Play(11));
        Place((RectTransform)play11.transform, 218, 680, 104, 30);

        nightButton = MakeButton("Night", right, "SFX: Normal", ToggleNight);
        Place((RectTransform)nightButton.transform, 18, 714, 146, 28);
        loopButton = MakeButton("Loop", right, "Loop off", ToggleLoop);
        Place((RectTransform)loopButton.transform, 170, 714, 152, 28);

        pauseButton = MakeButton("Pause", right, "Pause", TogglePause);
        Place((RectTransform)pauseButton.transform, 18, 748, 70, 28);
        replayButton = MakeButton("Replay", right, "Replay", Replay);
        Place((RectTransform)replayButton.transform, 92, 748, 70, 28);
        stopButton = MakeButton("Stop", right, "Stop", StopPlayback);
        Place((RectTransform)stopButton.transform, 166, 748, 70, 28);
        playback = Label("Playback", right, "No presentation loaded.", 11, TextAnchor.UpperLeft);
        Place(playback.rectTransform, 18, 782, 304, 54);
        playback.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 0.8f);

        SetDetailButtons(false);
        SetTransport(false);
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
        var root = Rect("Card", gridContent ? gridContent : FindContent());
        var image = root.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(image);
        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var cell = new Cell { Card = card, Root = root.gameObject };
        button.onClick.AddListener(() => Select(card));

        var thumbRect = Rect("Thumb", root);
        thumbRect.anchorMin = new Vector2(0, 0);
        thumbRect.anchorMax = new Vector2(0, 1);
        thumbRect.offsetMin = new Vector2(4, 4);
        thumbRect.offsetMax = new Vector2(52, -4);
        cell.Thumb = thumbRect.gameObject.AddComponent<Image>();
        cell.Thumb.preserveAspect = true;
        cell.Thumb.color = new Color(1, 1, 1, 0.9f);

        var name = Label("Name", root, card.Name, 12, TextAnchor.UpperLeft);
        name.color = GachaViewerTheme.PanelText;
        name.rectTransform.anchorMin = new Vector2(0, 0);
        name.rectTransform.anchorMax = new Vector2(1, 1);
        name.rectTransform.offsetMin = new Vector2(58, 18);
        name.rectTransform.offsetMax = new Vector2(-4, -4);
        var meta = Label("Meta", root, card.RarityLabel + " · " + card.Id, 10, TextAnchor.LowerLeft);
        meta.rectTransform.anchorMin = new Vector2(0, 0);
        meta.rectTransform.anchorMax = new Vector2(1, 0);
        meta.rectTransform.offsetMin = new Vector2(58, 4);
        meta.rectTransform.offsetMax = new Vector2(-4, 18);
        meta.color = new Color(GachaViewerTheme.PanelText.r, GachaViewerTheme.PanelText.g,
            GachaViewerTheme.PanelText.b, 0.7f);

        cell.Missing = Label("Missing", root, card.IsAvailable ? "" : "MISSING", 10, TextAnchor.UpperRight);
        cell.Missing.rectTransform.anchorMin = new Vector2(0, 1);
        cell.Missing.rectTransform.anchorMax = new Vector2(1, 1);
        cell.Missing.rectTransform.offsetMin = new Vector2(58, -18);
        cell.Missing.rectTransform.offsetMax = new Vector2(-4, -4);
        cell.Missing.color = new Color(0.75f, 0.22f, 0.12f, 1f);

        if (loader != null && loader.TryLoadPage(card.ThumbAsset, out var sprite, out _) && sprite)
            cell.Thumb.sprite = sprite;
        return cell;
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
        foreach (string key in keys)
        {
            if (string.IsNullOrEmpty(key) || assets == null || !assets.TryGetValue(key, out var entry)) continue;
            if (File.Exists(entry.Path)) continue;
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

    void Play(int count)
    {
        if (lineup.Count < count) return;
        var cards = lineup.Take(count).ToArray();
        SupportGachaPreviewRequest request;
        try
        {
            request = count == 1 ? SupportGachaPreviewRequest.Single(cards[0], Sky)
                : count == 10 ? SupportGachaPreviewRequest.Ten(cards, Sky)
                : SupportGachaPreviewRequest.Eleven(cards, Sky);
            SupportGachaSequence.ResolveAssets(request, assets, File.Exists);
        }
        catch (Exception exception)
        {
            playback.text = "Cannot play: " + exception.Message;
            return;
        }
        lastRequest = request;
        if (!stage) return;
        stage.gameObject.SetActive(true);
        if (!stage.Play(request))
        {
            playback.text = "Cannot play: " + (stage.LastError ?? "unknown error");
            return;
        }
        nextLoopAt = Time.unscaledTime + 0.6f;
    }

    SupportGachaSky Sky => night ? SupportGachaSky.Night : SupportGachaSky.Normal;

    void ToggleNight()
    {
        night = !night;
        var label = nightButton.GetComponentInChildren<Text>();
        if (label) label.text = night ? "SFX: Night" : "SFX: Normal";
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
        if (stage && stage.Request != null) stage.Restart();
        else if (lastRequest != null) Play(lastRequest.DrawCount);
    }

    void StopPlayback()
    {
        if (!stage) return;
        stage.Stop();
        stage.gameObject.SetActive(false);
        playback.text = "Stopped.";
    }

    void SetTransport(bool enabled)
    {
        if (pauseButton) pauseButton.interactable = enabled;
        if (replayButton) replayButton.interactable = enabled;
        if (stopButton) stopButton.interactable = enabled;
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
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, value, 13, TextAnchor.MiddleCenter);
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
