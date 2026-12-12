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
/// Cut-ins sub-tabs. Each section is populated from local catalogs; missing content stays visible
/// with fallback metadata and an availability indicator.
/// </summary>
public sealed class GalleryPanel : MonoBehaviour
{
    public const int PageSize = GalleryCatalog.SupportCardPageSize;

    sealed class Cell
    {
        public GalleryItem Item;
        public GameObject Root;
        public Image Thumb;
        public Text Badge;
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
        if (!catalogLoaded)
        {
            if (Application.isPlaying) StartCoroutine(LoadCatalogRoutine());
            else LoadCatalog();
        }
        else if (initialized) RefreshGrid();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        UmaViewerPanelStyle.HideLoading();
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
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap;

        var left = Rect("Gallery", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(420, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        var modes = Rect("Sections", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.offsetMin = new Vector2(4, -60);
        modes.offsetMax = new Vector2(-4, -4);
        var modeGrid = modes.gameObject.AddComponent<GridLayoutGroup>();
        modeGrid.cellSize = new Vector2(134, 26);
        modeGrid.spacing = new Vector2(4, 4);
        modeGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        modeGrid.constraintCount = 3;
        sectionValues.AddRange(new[]
        {
            GallerySection.Cards, GallerySection.Support, GallerySection.Stills,
            GallerySection.Comics, GallerySection.Banners, GallerySection.CutIns
        });
        for (int i = 0; i < sectionValues.Count; i++)
        {
            var value = sectionValues[i];
            sectionButtons.Add(UmaViewerPanelStyle.CreateTabButton("Section " + GalleryCatalog.SectionLabel(value),
                modes, GalleryCatalog.SectionLabel(value), font, () => SetSection(value), value == section, 13));
        }

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find a card", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -96);
        searchRect.offsetMax = new Vector2(-6, -66);
        search.onValueChanged.AddListener(_ =>
        {
            page = 0;
            RefreshGrid();
        });

        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(8, 36);
        status.rectTransform.offsetMax = new Vector2(-8, 56);
        status.color = UmaViewerPanelStyle.TextMuted;

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(4, 60);
        scrollRect.offsetMax = new Vector2(-4, -100);
        var viewport = Rect("Viewport", scrollRect);
        Stretch(viewport);
        viewport.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        viewport.gameObject.AddComponent<RectMask2D>();
        gridContent = Rect("Content", viewport);
        gridContent.anchorMin = new Vector2(0, 1);
        gridContent.anchorMax = new Vector2(1, 1);
        gridContent.pivot = new Vector2(0.5f, 1);
        gridContent.sizeDelta = Vector2.zero;
        var grid = gridContent.gameObject.AddComponent<GridLayoutGroup>();
        // 3 columns: 3 * 128 + 2 * 6 + 12 = 408 <= 412 viewport width.
        grid.cellSize = new Vector2(128, 172);
        grid.spacing = new Vector2(6, 6);
        grid.padding = new RectOffset(6, 6, 6, 6);
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        gridContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        gridScroll = scrollRect.gameObject.AddComponent<ScrollRect>();
        gridScroll.viewport = viewport;
        gridScroll.content = gridContent;
        gridScroll.horizontal = false;
        gridScroll.vertical = true;
        gridScroll.movementType = ScrollRect.MovementType.Clamped;
        gridScroll.scrollSensitivity = 28f;

        prevButton = MakeButton("Previous", left, "Prev", () => ChangePage(-1));
        Place((RectTransform)prevButton.transform, 6, 6, 64, 26);
        nextButton = MakeButton("Next", left, "Next", () => ChangePage(1));
        Place((RectTransform)nextButton.transform, 76, 6, 64, 26);
        pageLabel = Label("Page", left, "", 12, TextAnchor.MiddleRight);
        pageLabel.rectTransform.anchorMin = new Vector2(0, 0);
        pageLabel.rectTransform.anchorMax = new Vector2(1, 0);
        pageLabel.rectTransform.pivot = new Vector2(0.5f, 0);
        pageLabel.rectTransform.offsetMin = new Vector2(146, 6);
        pageLabel.rectTransform.offsetMax = new Vector2(-8, 32);
        pageLabel.color = UmaViewerPanelStyle.TextMuted;

        var right = Rect("Details", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(428, 8);
        right.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        title = Label("Card", right, "Select a card or still", 20, TextAnchor.UpperLeft);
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

        var imageRect = Rect("Art", right);
        imageRect.anchorMin = new Vector2(0, 0.42f);
        imageRect.anchorMax = new Vector2(1, 1);
        imageRect.offsetMin = new Vector2(18, 6);
        imageRect.offsetMax = new Vector2(-18, -88);
        fullImage = imageRect.gameObject.AddComponent<Image>();
        fullImage.preserveAspect = true;
        fullImage.color = Color.white;
        fullImage.enabled = false;

        var detailsRect = Rect("Details", right);
        detailsRect.anchorMin = new Vector2(0, 0);
        detailsRect.anchorMax = new Vector2(1, 0.42f);
        detailsRect.offsetMin = new Vector2(18, 86);
        detailsRect.offsetMax = new Vector2(-18, -4);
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
        details.fontSize = 14;
        details.lineSpacing = 1.15f;
        details.color = UmaViewerPanelStyle.TextPrimary;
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

        var actions = Rect("Actions", right);
        actions.anchorMin = new Vector2(0, 0);
        actions.anchorMax = new Vector2(1, 0);
        actions.pivot = new Vector2(0.5f, 0);
        actions.offsetMin = new Vector2(18, 46);
        actions.offsetMax = new Vector2(-18, 78);
        var actionsLayout = actions.gameObject.AddComponent<HorizontalLayoutGroup>();
        actionsLayout.spacing = 6;
        actionsLayout.childControlWidth = true;
        actionsLayout.childControlHeight = true;
        actionsLayout.childForceExpandWidth = true;
        actionsLayout.childForceExpandHeight = true;

        downloadButton = MakeButton("Download", actions, "Download", DownloadSelected);
        prevPageButton = MakeButton("Previous page", actions, "\u25c0 Prev", () => ChangeDetailPage(-1));
        nextPageButton = MakeButton("Next page", actions, "Next \u25b6", () => ChangeDetailPage(1));
        downloadPageButton = MakeButton("Download page", actions, "Download page", DownloadPage);
        playCutInButton = MakeButton("Play cut-in", actions, "Play cut-in", PlaySelectedCutIn);
        loopCutInButton = MakeButton("Loop cut-in", actions, "Loop off", ToggleCutInLoop);

        detailStatus = Label("Detail status", right, "", 12, TextAnchor.MiddleLeft);
        detailStatus.rectTransform.anchorMin = new Vector2(0, 0);
        detailStatus.rectTransform.anchorMax = new Vector2(1, 0);
        detailStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        detailStatus.rectTransform.offsetMin = new Vector2(18, 12);
        detailStatus.rectTransform.offsetMax = new Vector2(-18, 40);
        detailStatus.color = UmaViewerPanelStyle.TextMuted;

        SetDetailButtons(false);
        RefreshSectionButtons();
    }

    IEnumerator LoadCatalogRoutine()
    {
        if (!ui) yield break;
        const int totalSteps = 5;
        UmaViewerPanelStyle.ShowLoading(0, totalSteps, "Loading Gallery");
        yield return null;
        try
        {
            var main = UmaViewerMain.Instance;
            var assets = main ? main.AbList : null;
            if (assets == null || assets.Count == 0)
            {
                if (status) status.text = "The asset list is not loaded.";
                yield break;
            }

            loader?.Dispose();
            loader = new GalleryAssetLoader(assets);
            var items = new List<GalleryItem>();
            var errors = new List<string>();
            bool any = false;

            Mono.Data.Sqlite.SqliteConnection connection = null;
            try
            {
                connection = UmaDatabaseController.Instance.OpenLiveMasterReadConnection();
            }
            catch (Exception exception)
            {
                if (status) status.text = "Gallery unavailable: " + exception.Message;
                yield break;
            }

            try
            {
                UmaViewerPanelStyle.ShowLoading(1, totalSteps, "Loading Support Cards");
                yield return null;
                if (GalleryDatabase.TryReadSupportCards(connection, out var supportRows, out string supportError))
                {
                    items.AddRange(GalleryCatalog.BuildSupport(supportRows, assets.ContainsKey));
                    any = true;
                }
                else errors.Add(supportError);

                UmaViewerPanelStyle.ShowLoading(2, totalSteps, "Loading Character Cards");
                yield return null;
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
                    items.AddRange(GalleryCatalog.BuildScenarioCutIns(assets.Keys, loader.IsLocal));
                }
                catch (Exception exception)
                {
                    errors.Add("Could not read cards: " + exception.Message);
                }

                UmaViewerPanelStyle.ShowLoading(3, totalSteps, "Loading Story Stills");
                yield return null;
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
                    items.AddRange(GalleryCatalog.BuildSingleModeStills(assets.Keys, assets.ContainsKey));
                    any = true;
                }
                else errors.Add(stillError);

                UmaViewerPanelStyle.ShowLoading(4, totalSteps, "Loading Comics");
                yield return null;
                items.AddRange(GalleryCatalog.BuildComics(assets.Keys));
                any = true;

                UmaViewerPanelStyle.ShowLoading(5, totalSteps, "Loading Banners");
                yield return null;
                if (GalleryDatabase.TryReadGachaBanners(connection, out var bannerRows, out string bannerError))
                {
                    items.AddRange(GalleryCatalog.BuildBanners(bannerRows, assets.ContainsKey));
                    any = true;
                }
                else errors.Add(bannerError);
            }
            finally
            {
                connection?.Dispose();
            }

            SetCatalog(items);
            catalogLoaded = any;
            if (errors.Count > 0 && status) status.text = string.Join(" ", errors);
        }
        finally
        {
            UmaViewerPanelStyle.HideLoading();
        }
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
                items.AddRange(GalleryCatalog.BuildScenarioCutIns(assets.Keys, loader.IsLocal));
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
                items.AddRange(GalleryCatalog.BuildSingleModeStills(assets.Keys, assets.ContainsKey));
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
        {
            if (!sectionButtons[i]) continue;
            bool active = sectionValues[i] == section;
            sectionButtons[i].interactable = !active;
            UmaViewerPanelStyle.SetTabState(sectionButtons[i], active);
        }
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
        if (downloadPageButton) downloadPageButton.interactable = cells.Any(cell =>
            ItemThumbAssets(cell.Item).Any(CanDownload));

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

        var badge = Label("Availability", thumbRect, "not downloaded", 11, TextAnchor.MiddleCenter);
        Stretch(badge.rectTransform, 2, 2, 2, 2);
        badge.color = UmaViewerPanelStyle.TextError;
        badge.raycastTarget = false;
        badge.gameObject.SetActive(false);

        var label = Label("Name", rect, item.Title, 11, TextAnchor.MiddleCenter);
        label.rectTransform.anchorMin = new Vector2(0, 0);
        label.rectTransform.anchorMax = new Vector2(1, 0);
        label.rectTransform.pivot = new Vector2(0.5f, 0);
        label.rectTransform.offsetMin = new Vector2(4, 2);
        label.rectTransform.offsetMax = new Vector2(-4, 28);
        label.color = UmaViewerPanelStyle.TextPrimary;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.raycastTarget = false;

        return new Cell { Item = item, Root = rect.gameObject, Thumb = thumb, Badge = badge };
    }

    IEnumerator LoadThumbs(List<GalleryItem> items, int token)
    {
        string sectionName = GalleryCatalog.SectionLabel(section);
        UmaViewerPanelStyle.ShowLoading(0, items.Count, "Loading " + sectionName);
        try
        {
            for (int i = 0; i < items.Count && i < cells.Count; i++)
            {
                if (token != pageToken || !isActiveAndEnabled) yield break;
                var cell = cells[i];
                if (cell == null || cell.Item != items[i]) continue;
                if (cell.Item.Section == GallerySection.Stills)
                {
                    var firstPage = cell.Item.Pages.Count > 0 ? cell.Item.Pages[0] : null;
                    if (loader != null && !string.IsNullOrEmpty(cell.Item.ThumbAsset)
                        && loader.IsLocal(cell.Item.ThumbAsset)
                        && loader.TryLoadPage(cell.Item.ThumbAsset, out var stillSprite, out _))
                    {
                        cell.Thumb.sprite = stillSprite;
                        cell.Thumb.enabled = true;
                        cell.Badge.gameObject.SetActive(false);
                    }
                    else
                    {
                        int missingLayers = firstPage == null ? 0 : firstPage.Layers.Count(layer => !layer.Available);
                        int notLocalLayers = firstPage == null || loader == null ? 0
                            : firstPage.Layers.Count(layer => layer.Available && !loader.IsLocal(layer.AssetName));
                        cell.Badge.text = missingLayers > 0 || firstPage == null || firstPage.Layers.Count == 0
                            ? "missing layer" : notLocalLayers > 0 ? "not downloaded" : "preview unavailable";
                        cell.Badge.color = cell.Badge.text == "preview unavailable"
                            ? new Color(0.22f, 0.18f, 0.04f, 1f)
                            : UmaViewerPanelStyle.TextError;
                        cell.Badge.gameObject.SetActive(true);
                    }
                }
                else if (cell.Item.Section == GallerySection.CutIns && !string.IsNullOrEmpty(cell.Item.StandaloneCutInAsset)
                    && string.IsNullOrEmpty(cell.Item.ThumbAsset))
                {
                    bool ready = loader != null && loader.IsLocal(cell.Item.StandaloneCutInAsset);
                    cell.Badge.text = ready ? "3D cut-in" : "not downloaded";
                    cell.Badge.color = ready ? new Color(0.16f, 0.22f, 0.08f, 1f) : UmaViewerPanelStyle.TextError;
                    cell.Badge.gameObject.SetActive(true);
                }
                else if (loader != null && loader.TryLoadPage(cell.Item.ThumbAsset, out var sprite, out _))
                {
                    cell.Thumb.sprite = sprite;
                    cell.Thumb.enabled = true;
                    cell.Badge.gameObject.SetActive(false);
                }
                else
                {
                    bool local = loader != null && loader.IsLocal(cell.Item.ThumbAsset);
                    cell.Badge.text = local ? "preview unavailable" : "not downloaded";
                    cell.Badge.color = local ? new Color(0.22f, 0.18f, 0.04f, 1f) : UmaViewerPanelStyle.TextError;
                    cell.Badge.gameObject.SetActive(true);
                }
                if ((i & 3) == 3 || i == items.Count - 1)
                {
                    UmaViewerPanelStyle.ShowLoading(i + 1, items.Count, "Loading " + sectionName);
                    yield return null;
                }
            }
        }
        finally
        {
            if (token == pageToken) UmaViewerPanelStyle.HideLoading();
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
            if (!string.IsNullOrEmpty(selected.StandaloneCutInAsset))
            {
                bool ready = CutInPlayback.CanPlayStandalone(selected.StandaloneCutInAsset,
                    loader != null ? loader.IsLocal(selected.StandaloneCutInAsset) : selected.StandaloneCutInAvailable);
                detailStatus.text = ready
                    ? "3D scenario cut-in \u00b7 Play opens the multi-actor timeline."
                    : "Required local assets are missing for " + selected.StandaloneCutInAsset;
                return;
            }
            string availability = CutInPlayback.Availability(selected.CutInEntry);
            detailStatus.text = CutInPlayback.CanPlay(selected.CutInEntry)
                ? "3D card cut-in \u00b7 Play opens the authored reveal timeline."
                : availability;
            return;
        }
        if (selected != null && selected.Section == GallerySection.Stills)
        {
            var slides = BuildStillSlides(selected);
            if (slides.Count == 0)
            {
                detailStatus.text = "No still pages are indexed.";
                SetDetailButtons(false);
                return;
            }

            detailPage = Mathf.Clamp(detailPage, 0, slides.Count - 1);
            var slide = slides[detailPage];
            SetDetailButtons(true);
            if (!slide.Available)
            {
                detailStatus.text = slide.Label + " \u00b7 missing from index";
                if (downloadButton) downloadButton.interactable = NeedsDownload(selected);
                return;
            }
            string stillErr = null;
            if (loader != null && loader.TryLoadSelection(slide.AssetName, out var stillSprite, out stillErr))
            {
                fullImage.sprite = stillSprite;
                fullImage.enabled = true;
                detailStatus.text = slide.Label + " \u00b7 " + slide.AssetName;
            }
            else
            {
                bool local = loader != null && loader.IsLocal(slide.AssetName);
                detailStatus.text = slide.Label + " \u00b7 " + (local
                    ? (string.IsNullOrEmpty(stillErr) ? "preview unavailable" : stillErr)
                    : "not downloaded");
            }
            if (downloadButton) downloadButton.interactable = NeedsDownload(selected);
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
            detailStatus.text = art.Label + " \u00b7 not indexed";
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
            bool local = loader != null && loader.IsLocal(art.AssetName);
            detailStatus.text = art.Label + " \u00b7 " + (local
                ? (string.IsNullOrEmpty(error) ? "preview unavailable" : error)
                : "not downloaded");
        }
    }

    void ChangeDetailPage(int delta)
    {
        if (selected == null) return;
        int totalSlides = DetailSlideCount(selected);
        if (totalSlides <= 0) return;
        detailPage = (detailPage + delta + totalSlides) % totalSlides;
        RefreshDetailPage();
    }

    static int DetailSlideCount(GalleryItem item)
    {
        if (item == null) return 0;
        if (item.Section == GallerySection.Stills) return BuildStillSlides(item).Count;
        return item.Pages.Count;
    }

    static List<(string Label, string AssetName, bool Available)> BuildStillSlides(GalleryItem item)
    {
        var slides = new List<(string, string, bool)>();
        if (item == null) return slides;
        for (int p = 0; p < item.Pages.Count; p++)
        {
            var pg = item.Pages[p];
            if (pg.Layers.Count <= 1)
            {
                slides.Add((pg.Label, pg.AssetName, pg.Available));
                continue;
            }
            for (int l = 0; l < pg.Layers.Count; l++)
            {
                var layer = pg.Layers[l];
                slides.Add((pg.Label + " \u00b7 Variation " + (l + 1) + "/" + pg.Layers.Count,
                    layer.AssetName, layer.Available));
            }
        }
        return slides;
    }

    IEnumerable<string> ItemThumbAssets(GalleryItem item)
    {
        return item != null && item.Section == GallerySection.Stills && item.Pages.Count > 0
            ? PageAssetNames(item.Pages[0])
            : item != null ? new[] { item.ThumbAsset } : Array.Empty<string>();
    }

    bool CanDownload(string assetName)
    {
        var assets = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbList : null;
        return !string.IsNullOrEmpty(assetName) && assets != null
            && assets.TryGetValue(assetName, out var entry) && entry != null
            && (loader == null || !loader.IsLocal(assetName));
    }

    bool NeedsDownload(GalleryItem item)
    {
        return item != null && item.Pages.SelectMany(PageAssetNames).Any(CanDownload);
    }

    void SetDetailButtons(bool hasSelection)
    {
        bool cutInSection = section == GallerySection.CutIns;
        if (downloadButton)
        {
            downloadButton.gameObject.SetActive(!cutInSection);
            downloadButton.interactable = hasSelection && !cutInSection && NeedsDownload(selected);
        }
        bool multiple = !cutInSection && hasSelection && DetailSlideCount(selected) > 1;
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
            downloadPageButton.interactable = !cutInSection && cells.Any(cell =>
                ItemThumbAssets(cell.Item).Any(CanDownload));
        }
        bool cutIn = cutInSection && hasSelection && selected != null && selected.Section == GallerySection.CutIns;
        bool canPlayCutIn = cutIn && (!string.IsNullOrEmpty(selected.StandaloneCutInAsset)
            ? CutInPlayback.CanPlayStandalone(selected.StandaloneCutInAsset,
                loader != null ? loader.IsLocal(selected.StandaloneCutInAsset) : selected.StandaloneCutInAvailable)
            : CutInPlayback.CanPlay(selected.CutInEntry));
        if (playCutInButton)
        {
            playCutInButton.gameObject.SetActive(cutInSection);
            playCutInButton.interactable = canPlayCutIn;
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
        if (!string.IsNullOrEmpty(selected.StandaloneCutInAsset))
        {
            bool ready = CutInPlayback.CanPlayStandalone(selected.StandaloneCutInAsset,
                loader != null ? loader.IsLocal(selected.StandaloneCutInAsset) : selected.StandaloneCutInAvailable);
            if (!ready)
            {
                detailStatus.text = "Required local assets are missing for " + selected.StandaloneCutInAsset;
                return;
            }
            try
            {
                cutInStage = CutInStage.PlayStandalone(ui, selected.StandaloneCutInAsset, selected.Title, cutInLoop);
                if (cutInStage == null) detailStatus.text = "The cut-in could not start.";
            }
            catch (Exception exception)
            {
                detailStatus.text = "Cut-in failed: " + exception.Message;
            }
            return;
        }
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
        Download(selected.Pages.SelectMany(PageAssetNames).Where(CanDownload));
    }

    void DownloadPage()
    {
        Download(cells.SelectMany(cell => ItemThumbAssets(cell.Item)).Where(CanDownload));
    }

    static IEnumerable<string> PageAssetNames(GalleryPage page)
    {
        if (page == null) return Array.Empty<string>();
        return page.Layers.Count == 0
            ? new[] { page.AssetName }
            : page.Layers.Select(layer => layer.AssetName);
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
            if (assets.TryGetValue(name, out var entry) && entry != null
                && (loader == null || !loader.IsLocal(name))) entries.Add(entry);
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
                loader?.ClearLocalCache();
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
        => UmaViewerPanelStyle.CreateLabel(name, parent, value, font, size, anchor, UmaViewerPanelStyle.TextPrimary);

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
        => UmaViewerPanelStyle.CreateActionButton(name, parent, value, font, clicked, 13);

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
