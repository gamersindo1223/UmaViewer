using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Gallery tab: one top-level tab with Cards / Support / Stills / Comics / Banners /
/// Cut-ins sub-tabs. Phase 1 populates Support from support_card_data; the other sub-tabs
/// report that they are not populated yet instead of disappearing.
/// </summary>
public sealed class GalleryPanel : MonoBehaviour
{
    public const int PageSize = GalleryCatalog.SupportCardPageSize;

    sealed class Cell
    {
        public GalleryItem Item;
        public GameObject Root;
        public Image Thumb;
        public Text Missing;
    }

    UmaViewerUI ui;
    GalleryAssetLoader loader;
    ScrollRect gridScroll;
    RectTransform gridContent;
    InputField search;
    Text status, title, meta, details, detailStatus, pageLabel;
    Image fullImage;
    Button prevButton, nextButton, prevPageButton, nextPageButton, downloadButton, downloadPageButton;
    Button playCutInButton, loopCutInButton;
    CutInStage cutInStage;
    bool cutInLoop;
    Font font;
    bool initialized, catalogLoaded;
    GallerySection section = GallerySection.Support;
    GalleryItem selected;
    int page, detailPage, pageToken;
    readonly List<GalleryItem> catalog = new List<GalleryItem>();
    readonly List<GalleryItem> visible = new List<GalleryItem>();
    readonly List<Cell> cells = new List<Cell>();
    readonly List<Button> sectionButtons = new List<Button>();
    readonly List<GallerySection> sectionValues = new List<GallerySection>();

    public IReadOnlyList<GalleryItem> Catalog => catalog;
    public GalleryItem Selected => selected;
    public GallerySection Section => section;

    public static GalleryPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Gallery)
        {
            owner.Gallery.Initialize(owner);
            return owner.Gallery;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Gallery] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Gallery");
        if (existing)
        {
            var adopted = existing.GetComponent<GalleryPanel>() ?? existing.gameObject.AddComponent<GalleryPanel>();
            adopted.Initialize(owner);
            owner.Gallery = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Gallery", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var shade = root.GetComponent<Image>();
        // Build() adds a Backdrop that dims only the panel area; the full-canvas root stays clear
        // and non-blocking so the top bar and the settings sidebar keep their clicks.
        shade.color = Color.clear;
        shade.raycastTarget = false;
        var panel = root.AddComponent<GalleryPanel>();
        panel.Initialize(owner);
        owner.Gallery = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Gallery", "Shows");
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
        else if (initialized) RefreshGrid();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        ClearCells();
        if (loader != null)
        {
            loader.ClearPage();
            loader.ClearSelection();
        }
    }

    void OnDestroy()
    {
        if (cutInStage) cutInStage.Close();
        cutInStage = null;
        ClearCells();
        loader?.Dispose();
        loader = null;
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

        var left = Rect("Gallery", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(438, -64);

        var modes = Rect("Sections", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.sizeDelta = new Vector2(0, 56);
        modes.anchoredPosition = Vector2.zero;
        sectionValues.AddRange(new[]
        {
            GallerySection.Cards, GallerySection.Support, GallerySection.Stills,
            GallerySection.Comics, GallerySection.Banners, GallerySection.CutIns
        });
        for (int i = 0; i < sectionValues.Count; i++)
        {
            var value = sectionValues[i];
            var button = MakeButton("Section " + GalleryCatalog.SectionLabel(value), modes,
                GalleryCatalog.SectionLabel(value), () => SetSection(value));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(80, 24);
            rect.anchoredPosition = new Vector2((i % 3) * 84, -(i / 3) * 28);
            sectionButtons.Add(button);
        }

        var searchRect = Rect("Search", left);
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.sizeDelta = new Vector2(0, 32);
        searchRect.anchoredPosition = new Vector2(0, -60);
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find a card", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshGrid();
        });

        // The panel covers the whole canvas, so a header here would sit on top of the top bar
        // and eat its clicks; the catalog status belongs inside the column instead.
        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(2, 36);
        status.rectTransform.offsetMax = new Vector2(-2, 56);

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(0, 62);
        scrollRect.offsetMax = new Vector2(0, -98);
        var viewport = Rect("Viewport", scrollRect);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.18f);
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        gridContent = Rect("Content", viewport);
        gridContent.anchorMin = new Vector2(0, 1);
        gridContent.anchorMax = new Vector2(1, 1);
        gridContent.pivot = new Vector2(0.5f, 1);
        gridContent.sizeDelta = Vector2.zero;
        var grid = gridContent.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(128, 180);
        grid.spacing = new Vector2(8, 8);
        grid.padding = new RectOffset(8, 8, 8, 8);
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.Flexible;
        gridContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        gridScroll = scrollRect.gameObject.AddComponent<ScrollRect>();
        gridScroll.viewport = viewport;
        gridScroll.content = gridContent;
        gridScroll.horizontal = false;
        gridScroll.vertical = true;
        gridScroll.movementType = ScrollRect.MovementType.Clamped;

        prevButton = MakeButton("Previous", left, "Prev", () => ChangePage(-1));
        Place((RectTransform)prevButton.transform, 0, 6, 64, 26);
        nextButton = MakeButton("Next", left, "Next", () => ChangePage(1));
        Place((RectTransform)nextButton.transform, 72, 6, 64, 26);
        pageLabel = Label("Page", left, "", 12, TextAnchor.MiddleLeft);
        Place(pageLabel.rectTransform, 144, 6, 250, 26);
        pageLabel.color = new Color(1, 1, 1, 0.7f);

        var right = Rect("Details", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(456, 18);
        // The settings sidebar starts at x=1620; stop short of it instead of running underneath.
        right.offsetMax = new Vector2(-318, -64);
        var panel = right.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(panel);

        title = Label("Card", right, "Select a card or still", 22, TextAnchor.UpperLeft);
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

        var imageRect = Rect("Art", right);
        imageRect.anchorMin = new Vector2(0, 1);
        imageRect.anchorMax = new Vector2(1, 1);
        imageRect.pivot = new Vector2(0.5f, 1);
        imageRect.offsetMin = new Vector2(20, -344);
        imageRect.offsetMax = new Vector2(-20, -100);
        fullImage = imageRect.gameObject.AddComponent<Image>();
        fullImage.preserveAspect = true;
        fullImage.color = Color.white;
        fullImage.enabled = false;

        var detailsRect = Rect("Details", right);
        detailsRect.anchorMin = new Vector2(0, 0);
        detailsRect.anchorMax = new Vector2(1, 1);
        detailsRect.offsetMin = new Vector2(20, 96);
        detailsRect.offsetMax = new Vector2(-20, -352);
        var detailsViewport = Rect("Viewport", detailsRect);
        Stretch(detailsViewport);
        detailsViewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.18f);
        detailsViewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        var detailsContent = Rect("Content", detailsViewport);
        detailsContent.anchorMin = new Vector2(0, 1);
        detailsContent.anchorMax = new Vector2(1, 1);
        detailsContent.pivot = new Vector2(0.5f, 1);
        detailsContent.sizeDelta = Vector2.zero;
        details = detailsContent.gameObject.AddComponent<Text>();
        details.font = font;
        details.fontSize = 15;
        details.lineSpacing = 1.15f;
        details.color = Color.white;
        details.alignment = TextAnchor.UpperLeft;
        details.horizontalOverflow = HorizontalWrapMode.Wrap;
        details.verticalOverflow = VerticalWrapMode.Overflow;
        details.supportRichText = true;
        details.text = "Select an item to read its details.";
        detailsContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var detailsScroll = detailsRect.gameObject.AddComponent<ScrollRect>();
        detailsScroll.viewport = detailsViewport;
        detailsScroll.content = detailsContent;
        detailsScroll.horizontal = false;
        detailsScroll.vertical = true;

        downloadButton = MakeButton("Download", right, "Download", DownloadSelected);
        Place((RectTransform)downloadButton.transform, 20, 52, 100, 30);
        prevPageButton = MakeButton("Previous page", right, "\u25c0", () => ChangeDetailPage(-1));
        Place((RectTransform)prevPageButton.transform, 130, 52, 44, 30);
        nextPageButton = MakeButton("Next page", right, "\u25b6", () => ChangeDetailPage(1));
        Place((RectTransform)nextPageButton.transform, 180, 52, 44, 30);
        downloadPageButton = MakeButton("Download page", right, "Download page", DownloadPage);
        Place((RectTransform)downloadPageButton.transform, 234, 52, 130, 30);
        playCutInButton = MakeButton("Play cut-in", right, "Play cut-in", PlaySelectedCutIn);
        Place((RectTransform)playCutInButton.transform, 20, 52, 120, 30);
        loopCutInButton = MakeButton("Loop cut-in", right, "Loop off", ToggleCutInLoop);
        Place((RectTransform)loopCutInButton.transform, 148, 52, 100, 30);

        detailStatus = Label("Detail status", right, "", 12, TextAnchor.MiddleLeft);
        detailStatus.rectTransform.anchorMin = new Vector2(0, 0);
        detailStatus.rectTransform.anchorMax = new Vector2(1, 0);
        detailStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        detailStatus.rectTransform.offsetMin = new Vector2(20, 14);
        detailStatus.rectTransform.offsetMax = new Vector2(-20, 44);
        detailStatus.color = new Color(1, 1, 1, 0.55f);

        SetDetailButtons(false);
        RefreshSectionButtons();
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

            loader?.Dispose();
            loader = new GalleryAssetLoader(assets);
            var items = new List<GalleryItem>();
            var errors = new List<string>();
            bool any = false;

            using var connection = UmaDatabaseController.Instance.OpenLiveMasterReadConnection();
            if (GalleryDatabase.TryReadSupportCards(connection, out var supportRows, out string supportError))
            {
                items.AddRange(GalleryCatalog.BuildSupport(supportRows, assets.ContainsKey));
                any = true;
            }
            else errors.Add(supportError);

            try
            {
                var cardRows = UmaDatabaseController.ReadGachaReplayRows(connection);
                items.AddRange(GalleryCatalog.BuildCards(cardRows, assets.ContainsKey));
                any = true;
                try
                {
                    var cutIns = GachaReplayCatalog.Build(cardRows, main.Characters,
                        UmaDatabaseController.ReadLiveReferenceCharaData(connection), assets, File.Exists);
                    items.AddRange(GalleryCatalog.BuildCutIns(cutIns));
                }
                catch (Exception exception)
                {
                    errors.Add("Could not read card cut-ins: " + exception.Message);
                }
            }
            catch (Exception exception)
            {
                errors.Add("Could not read cards: " + exception.Message);
            }

            if (GalleryDatabase.TryReadStoryStills(connection, out var stillRows, out string stillError))
            {
                Dictionary<int, string> titles = null;
                try
                {
                    titles = new Dictionary<int, string>();
                    foreach (var story in StoryCatalog.Read(connection))
                    {
                        if (story.StoryId <= 0 || string.IsNullOrWhiteSpace(story.Title)) continue;
                        if (!titles.ContainsKey(story.StoryId)) titles[story.StoryId] = story.Title;
                    }
                }
                catch (Exception exception)
                {
                    errors.Add("Could not read story titles: " + exception.Message);
                }
                items.AddRange(GalleryCatalog.BuildStills(stillRows, assets.ContainsKey, titles));
                any = true;
            }
            else errors.Add(stillError);

            items.AddRange(GalleryCatalog.BuildComics(assets.Keys));
            any = true;

            if (GalleryDatabase.TryReadGachaBanners(connection, out var bannerRows, out string bannerError))
            {
                items.AddRange(GalleryCatalog.BuildBanners(bannerRows, assets.ContainsKey));
                any = true;
            }
            else errors.Add(bannerError);

            SetCatalog(items);
            catalogLoaded = any;
            if (errors.Count > 0 && status) status.text = string.Join(" ", errors);
        }
        catch (Exception exception)
        {
            if (status) status.text = "Gallery unavailable: " + exception.Message;
        }
    }

    public void SetCatalog(IReadOnlyList<GalleryItem> entries)
    {
        catalog.Clear();
        if (entries != null) catalog.AddRange(entries);
        RefreshGrid();
    }

    public void SetSection(GallerySection value)
    {
        if (section == value && catalogLoaded) return;
        section = value;
        page = 0;
        selected = null;
        detailPage = 0;
        loader?.ClearSelection();
        RefreshSectionButtons();
        RefreshGrid();
        ClearDetail();
    }

    void RefreshSectionButtons()
    {
        for (int i = 0; i < sectionButtons.Count; i++)
            if (sectionButtons[i]) sectionButtons[i].interactable = sectionValues[i] != section;
    }

    static bool IsPopulated(GallerySection value)
    {
        return value == GallerySection.Cards || value == GallerySection.Support
            || value == GallerySection.Stills || value == GallerySection.Comics
            || value == GallerySection.Banners || value == GallerySection.CutIns;
    }

    void RefreshGrid()
    {
        if (!gridContent) return;
        ClearCells();
        loader?.ClearPage();
        pageToken++;

        string query = search ? (search.text ?? string.Empty).Trim() : string.Empty;
        visible.Clear();
        int sectionTotal = 0;
        for (int i = 0; i < catalog.Count; i++)
        {
            if (catalog[i].Section != section) continue;
            sectionTotal++;
            if (GalleryCatalog.Matches(catalog[i], query)) visible.Add(catalog[i]);
        }

        int total = visible.Count;
        int pages = GalleryCatalog.PageCount(total, PageSize);
        page = GalleryCatalog.ClampPage(page, total, PageSize);
        var slice = GalleryCatalog.Page(visible, page, PageSize);
        for (int i = 0; i < slice.Count; i++) cells.Add(MakeCell(slice[i]));

        if (status)
        {
            string label = GalleryCatalog.SectionLabel(section);
            string noun = label.ToLowerInvariant() + (sectionTotal == 1 ? " item" : " items");
            if (sectionTotal == 0)
                status.text = IsPopulated(section)
                    ? "No " + label.ToLowerInvariant() + " match."
                    : label + " arrive in a later phase.";
            else if (total == 0)
                status.text = "No " + label.ToLowerInvariant() + " match.";
            else
            {
                status.text = query.Length == 0
                    ? sectionTotal + " " + noun
                    : total + " of " + sectionTotal + " " + noun;
                status.text += " \u00b7 page " + (page + 1) + "/" + pages;
            }
        }

        if (pageLabel)
        {
            int first = total == 0 ? 0 : page * PageSize + 1;
            int last = total == 0 ? 0 : Math.Min(total, (page + 1) * PageSize);
            pageLabel.text = total == 0 ? "No entries" : first + "-" + last + " of " + total;
        }
        if (prevButton) prevButton.interactable = page > 0;
        if (nextButton) nextButton.interactable = page < pages - 1;
        if (downloadPageButton) downloadPageButton.interactable = cells.Count > 0;

        if (isActiveAndEnabled && slice.Count > 0) StartCoroutine(LoadThumbs(slice, pageToken));
    }

    Cell MakeCell(GalleryItem item)
    {
        var rect = Rect("Item " + item.Id, gridContent);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1, new Color(1, 1, 1, 0.9f));
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = GachaViewerTheme.Tints;
        button.onClick.AddListener(() => Select(item));

        var thumbRect = Rect("Thumb", rect);
        Stretch(thumbRect, 4, 4, 4, 30);
        var thumb = thumbRect.gameObject.AddComponent<Image>();
        thumb.preserveAspect = true;
        thumb.raycastTarget = false;
        thumb.enabled = false;

        var missing = Label("Missing", thumbRect, "not downloaded", 11, TextAnchor.MiddleCenter);
        Stretch(missing.rectTransform, 2, 2, 2, 2);
        missing.color = new Color(1f, 0.55f, 0.45f, 1);
        missing.raycastTarget = false;
        missing.gameObject.SetActive(false);

        var label = Label("Name", rect, item.Title, 11, TextAnchor.MiddleCenter);
        label.rectTransform.anchorMin = new Vector2(0, 0);
        label.rectTransform.anchorMax = new Vector2(1, 0);
        label.rectTransform.pivot = new Vector2(0.5f, 0);
        label.rectTransform.offsetMin = new Vector2(4, 2);
        label.rectTransform.offsetMax = new Vector2(-4, 28);
        label.color = GachaViewerTheme.ButtonText;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.raycastTarget = false;

        return new Cell { Item = item, Root = rect.gameObject, Thumb = thumb, Missing = missing };
    }

    IEnumerator LoadThumbs(List<GalleryItem> items, int token)
    {
        for (int i = 0; i < items.Count && i < cells.Count; i++)
        {
            if (token != pageToken || !isActiveAndEnabled) yield break;
            var cell = cells[i];
            if (cell == null || cell.Item != items[i]) continue;
            if (loader != null && loader.TryLoadPage(cell.Item.ThumbAsset, out var sprite, out _))
            {
                cell.Thumb.sprite = sprite;
                cell.Thumb.enabled = true;
                cell.Missing.gameObject.SetActive(false);
            }
            else
            {
                cell.Missing.gameObject.SetActive(true);
            }
            yield return null;
        }
    }

    void ChangePage(int delta)
    {
        page += delta;
        RefreshGrid();
    }

    void Select(GalleryItem item)
    {
        selected = item;
        detailPage = 0;
        title.text = item.Title;
        meta.text = item.Subtitle;
        details.text = FormatDetails(item);
        RefreshDetailPage();
    }

    void ClearDetail()
    {
        selected = null;
        title.text = "Select a card or still";
        meta.text = string.Empty;
        details.text = IsPopulated(section)
            ? "Select an item to read its details."
            : GalleryCatalog.SectionLabel(section) + " arrive in a later phase.";
        fullImage.sprite = null;
        fullImage.enabled = false;
        detailStatus.text = string.Empty;
        SetDetailButtons(false);
    }

    void RefreshDetailPage()
    {
        loader?.ClearSelection();
        fullImage.sprite = null;
        fullImage.enabled = false;
        if (selected != null && selected.Section == GallerySection.CutIns)
        {
            SetDetailButtons(true);
            string availability = CutInPlayback.Availability(selected.CutInEntry);
            detailStatus.text = CutInPlayback.CanPlay(selected.CutInEntry)
                ? "3D card cut-in \u00b7 Play opens the authored reveal timeline."
                : availability;
            return;
        }
        if (selected == null || selected.Pages.Count == 0)
        {
            detailStatus.text = "No art available.";
            SetDetailButtons(false);
            return;
        }

        detailPage = Mathf.Clamp(detailPage, 0, selected.Pages.Count - 1);
        var art = selected.Pages[detailPage];
        SetDetailButtons(true);
        if (!art.Available)
        {
            detailStatus.text = art.Label + " \u00b7 not downloaded";
            return;
        }
        string error = null;
        if (loader != null && loader.TryLoadSelection(art.AssetName, out var sprite, out error))
        {
            fullImage.sprite = sprite;
            fullImage.enabled = true;
            detailStatus.text = art.Label + " \u00b7 " + art.AssetName;
        }
        else
        {
            detailStatus.text = art.Label + " \u00b7 " + (string.IsNullOrEmpty(error) ? "unavailable" : error);
        }
    }

    void ChangeDetailPage(int delta)
    {
        if (selected == null || selected.Pages.Count == 0) return;
        detailPage = (detailPage + delta + selected.Pages.Count) % selected.Pages.Count;
        RefreshDetailPage();
    }

    void SetDetailButtons(bool hasSelection)
    {
        bool cutInSection = section == GallerySection.CutIns;
        if (downloadButton)
        {
            downloadButton.gameObject.SetActive(!cutInSection);
            downloadButton.interactable = hasSelection && !cutInSection;
        }
        bool multiple = !cutInSection && hasSelection && selected != null && selected.Pages.Count > 1;
        if (prevPageButton)
        {
            prevPageButton.gameObject.SetActive(!cutInSection);
            prevPageButton.interactable = multiple;
        }
        if (nextPageButton)
        {
            nextPageButton.gameObject.SetActive(!cutInSection);
            nextPageButton.interactable = multiple;
        }
        if (downloadPageButton)
        {
            downloadPageButton.gameObject.SetActive(!cutInSection);
            downloadPageButton.interactable = !cutInSection && cells.Count > 0;
        }
        bool cutIn = cutInSection && hasSelection && selected != null && selected.Section == GallerySection.CutIns;
        if (playCutInButton)
        {
            playCutInButton.gameObject.SetActive(cutInSection);
            playCutInButton.interactable = cutIn && CutInPlayback.CanPlay(selected.CutInEntry);
        }
        if (loopCutInButton)
        {
            loopCutInButton.gameObject.SetActive(cutInSection);
            loopCutInButton.interactable = cutIn;
        }
    }

    void PlaySelectedCutIn()
    {
        if (selected == null || selected.Section != GallerySection.CutIns) return;
        if (!CutInPlayback.CanPlay(selected.CutInEntry))
        {
            detailStatus.text = CutInPlayback.Availability(selected.CutInEntry);
            return;
        }
        try
        {
            cutInStage = CutInStage.Play(ui, selected.CutInEntry, cutInLoop);
            if (cutInStage == null) detailStatus.text = "The cut-in could not start.";
        }
        catch (Exception exception)
        {
            detailStatus.text = "Cut-in failed: " + exception.Message;
        }
    }

    void ToggleCutInLoop()
    {
        cutInLoop = !cutInLoop;
        var label = loopCutInButton ? loopCutInButton.GetComponentInChildren<Text>() : null;
        if (label) label.text = cutInLoop ? "Loop on" : "Loop off";
        if (cutInStage) detailStatus.text = cutInLoop
            ? "Loop on \u00b7 the cut restarts after its audio tail."
            : "Loop off \u00b7 the cut stops on its last frame.";
    }

    void DownloadSelected()
    {
        if (selected == null) return;
        Download(selected.Pages.Select(art => art.AssetName));
    }

    void DownloadPage()
    {
        Download(cells.Select(cell => cell.Item.ThumbAsset));
    }

    void Download(IEnumerable<string> names)
    {
        var assets = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbList : null;
        if (assets == null || assets.Count == 0)
        {
            status.text = "The asset list is not loaded.";
            return;
        }

        var entries = new List<UmaDatabaseEntry>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string name in names)
        {
            if (string.IsNullOrEmpty(name) || !seen.Add(name)) continue;
            if (assets.TryGetValue(name, out var entry) && entry != null) entries.Add(entry);
        }
        if (entries.Count == 0)
        {
            status.text = "Nothing to download.";
            return;
        }

        status.text = "Downloading " + entries.Count + " assets...";
        try
        {
            UmaAssetManager.PreLoadAndRun(entries, () =>
            {
                if (!this) return;
                loader?.ClearPage();
                loader?.ClearSelection();
                if (isActiveAndEnabled)
                {
                    RefreshGrid();
                    if (selected != null) Select(selected);
                }
                if (status) status.text = "Downloaded " + entries.Count + " assets.";
            });
        }
        catch (Exception exception)
        {
            status.text = "Download failed: " + exception.Message;
        }
    }

    static string FormatDetails(GalleryItem item)
    {
        var builder = new StringBuilder();
        for (int i = 0; i < item.Details.Count; i++)
        {
            if (i > 0) builder.AppendLine();
            builder.Append("<b>").Append(item.Details[i].Label).Append("</b>\n")
                .Append(item.Details[i].Value);
        }
        return builder.ToString();
    }

    void ClearCells()
    {
        for (int i = 0; i < cells.Count; i++)
        {
            if (cells[i] == null || !cells[i].Root) continue;
            if (Application.isPlaying) Destroy(cells[i].Root);
            else DestroyImmediate(cells[i].Root);
        }
        cells.Clear();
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

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(0, 0);
        rect.pivot = new Vector2(0, 0);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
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
