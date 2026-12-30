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
/// Local summon previews matching the Live tab flow: the Shows -> Gacha sidebar offers
/// 1-Pull and 10-Pull entries; clicking either opens a Live-Character-Select-style modal
/// with numbered character/outfit slots and a docked 1-by-1 character & card picker.
/// </summary>
public sealed class GachaReplayPanel : MonoBehaviour
{
    sealed class Tile
    {
        public GachaReplayEntry Entry;
        public IEnumerable<GachaReplayEntry> Group;
        public UmaUIContainer Container;
    }

    sealed class SlotView
    {
        public GameObject Root;
        public Button Button;
        public Image Background;
        public Image CharaImage;
        public Image CostumeImage;
        public Text IndexText;
        public Text FallbackLabel;
    }

    UmaViewerUI ui;
    Text textTemplate;
    Image surfaceTemplate;
    readonly List<UmaUIContainer> modeTiles = new List<UmaUIContainer>();
    readonly List<Tile> cardTiles = new List<Tile>();
    readonly List<UmaUIContainer> outfitTiles = new List<UmaUIContainer>();
    readonly GachaReplayLineup lineup = new GachaReplayLineup();
    readonly List<SlotView> slotViews = new List<SlotView>();
    IReadOnlyList<GachaReplayEntry> catalog = Array.Empty<GachaReplayEntry>();
    IReadOnlyList<IGrouping<int, GachaReplayEntry>> groups = Array.Empty<IGrouping<int, GachaReplayEntry>>();

    GameObject sidebarStatusRoot;
    Text summary;

    RectTransform modal;
    Text modalTitle, modalSelection, modalStatus, introText, pickerHeader, outfitHeader;
    Image modalPreviewImage;
    Button modalPlay, modalClose, modalIntro, modalClear, modalClearAll, modalRandom;

    RectTransform pickerRoot;
    InputField cardSearch;
    RectTransform pickerCharContent;
    RectTransform pickerOutfitContent;

    GachaReplayEntry selected;
    GachaReplaySession ownedSession, loadingSession;
    GachaReplayHud hud;
    Coroutine populateRoutine, loadRoutine;
    IEnumerator cardDownload;
    bool initialized, catalogPopulated, catalogLoading, replayLoading;
    bool tenMode, includeIntroduction = true;
    int browsedCharaId, activeSlot, loadGeneration;
    float preferredSpeed = 1f, nextStatusUpdate, loadStartedAt;
    string catalogMessage = "", actionError = "", replayError = "";

    static readonly Color ActiveSlotIndexColor = new Color(0.10f, 0.62f, 0.10f, 1f);
    static readonly Color ActiveSlotTint = new Color(0.86f, 0.98f, 0.80f, 1f);
    static readonly Color InactiveSlotTint = Color.white;

    // Never adopt a recorder/external Active session, or offer transport for a released session.
    GachaReplaySession Session => loadingSession && !loadingSession.IsReleased ? loadingSession
        : ownedSession && !ownedSession.IsReleased && GachaReplaySession.Active == ownedSession ? ownedSession : null;

    public static GachaReplayPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.GachaPanel) { owner.GachaPanel.Initialize(owner); return owner.GachaPanel; }
        // Find includes inactive children; never use GameObject.Find for this hidden panel.
        Transform host = owner.canvasScaler ? owner.canvasScaler.transform.Find("UI/Panels/Shows/Gacha List") : null;
        if (!host) host = owner.transform.Find("Panels/Shows/Gacha List");
        if (!host) host = owner.transform.Find("UI/Panels/Shows/Gacha List");
        if (!host)
            foreach (var root in owner.gameObject.scene.GetRootGameObjects())
                if (root.name == "Canvas") { host = root.transform.Find("UI/Panels/Shows/Gacha List"); break; }
        if (!host) { Debug.LogError("[GachaReplay] Missing Shows/Gacha List; no other panel was modified."); return null; }
        var panel = host.GetComponent<GachaReplayPanel>() ?? host.gameObject.AddComponent<GachaReplayPanel>();
        panel.Initialize(owner);
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        var cardTemplate = ui.UmaContainerLivePrefab ? ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>() : null;
        textTemplate = cardTemplate ? cardTemplate.Text : null;
        surfaceTemplate = ui.LiveSelectPannel ? ui.LiveSelectPannel.GetComponent<Image>() : null;
        if (!cardTemplate || !cardTemplate.Button || !cardTemplate.Image || !textTemplate || !textTemplate.font
            || !surfaceTemplate || !ui.canvasScaler)
        { Debug.LogError("[GachaReplay] Existing live-card prefab, opaque selector surface and viewer canvas are required."); return; }

        hud = GachaReplayHud.Create(ui, ReturnFromReplay);
        BuildSidebar();
        BuildModal();
        BuildPicker();
        initialized = true;
        BuildModeRows();
        UpdateLayout();
        RefreshSession();
        if (isActiveAndEnabled) RefreshCatalog();
    }

    void OnEnable()
    {
        if (!initialized) return;
        SyncSidebarChrome(true);
        if (!catalogPopulated) RefreshCatalog();
        else { RebindIcons(); RefreshSession(); }
    }

    void OnDisable()
    {
        SyncSidebarChrome(false);
        CloseModal();
        if (populateRoutine != null) StopCoroutine(populateRoutine);
        populateRoutine = null;
        (cardDownload as IDisposable)?.Dispose();
        cardDownload = null;
        catalogLoading = false;
        // The independent session and its load must survive hiding this panel.
    }

    void OnDestroy()
    {
        InvokeSafely(CancelLoading);
        if (sidebarStatusRoot) DestroyOwned(sidebarStatusRoot);
        if (modal) DestroyOwned(modal.gameObject);
        if (pickerRoot) DestroyOwned(pickerRoot.gameObject);
        if (hud) { hud.ReturnToViewer(true); DestroyOwned(hud.gameObject); }
        if (ownedSession) { ownedSession.Stop(); DestroyOwned(ownedSession.gameObject); }
    }

    void SyncSidebarChrome(bool active)
    {
        if (sidebarStatusRoot) sidebarStatusRoot.SetActive(active);
    }

    void Update()
    {
        if (!initialized) return;
        UpdateLayout();
        if (Time.unscaledTime < nextStatusUpdate) return;
        nextStatusUpdate = Time.unscaledTime + 0.1f;
        RebindIcons();
        RefreshSession();
    }

    ScrollRect ListScroll => GetComponent<ScrollRect>();

    void BuildSidebar()
    {
        // Compact status + Refresh bar docked above Gacha List; toggles with Gacha List
        // so it never appears over Shows/Live List.
        var list = (RectTransform)transform;
        var listTop = list.offsetMax.y;
        list.offsetMax -= new Vector2(0, 26);

        var statusRect = Rect("Card status", list.parent);
        sidebarStatusRoot = statusRect.gameObject;
        UmaViewerPanelStyle.ApplyListSurface(statusRect.gameObject.AddComponent<Image>());
        statusRect.anchorMin = new Vector2(list.anchorMin.x, list.anchorMax.y);
        statusRect.anchorMax = list.anchorMax;
        statusRect.pivot = new Vector2(0.5f, 1);
        statusRect.offsetMin = new Vector2(list.offsetMin.x, listTop - 26);
        statusRect.offsetMax = new Vector2(list.offsetMax.x, listTop);

        summary = Label("Label", statusRect, "Waiting for character data...", 12);
        summary.alignment = TextAnchor.MiddleLeft;
        summary.color = UmaViewerPanelStyle.TextPrimary;
        Stretch(summary.rectTransform, 8, 2, 70, 2);

        var refresh = Button("Refresh", statusRect, RefreshCatalog);
        var refreshRect = (RectTransform)refresh.transform;
        refreshRect.anchorMin = new Vector2(1, 0);
        refreshRect.anchorMax = new Vector2(1, 1);
        refreshRect.pivot = new Vector2(1, 0.5f);
        refreshRect.sizeDelta = new Vector2(64, -4);
        refreshRect.anchoredPosition = new Vector2(-3, 0);

        SyncSidebarChrome(isActiveAndEnabled);
    }

    void BuildModeRows()
    {
        foreach (var tile in modeTiles)
        {
            if (tile) { tile.gameObject.SetActive(false); DestroyOwned(tile.gameObject); }
        }
        modeTiles.Clear();

        var content = ListScroll && ListScroll.content ? ListScroll.content : null;
        if (content == null) return;

        Sprite icon1 = ui.CharaIconDefault;
        Sprite icon10 = ui.CostumeIconDefault ? ui.CostumeIconDefault : ui.CharaIconDefault;

        var singleTile = CloneTile(content, "1-Pull Summon\nSingle character draw · 1 slot", icon1, () => OpenModeModal(false), false);
        singleTile.gameObject.name = "GachaMode_1Pull";
        modeTiles.Add(singleTile);

        var tenTile = CloneTile(content, "10-Pull Summon\nTen-character draw · 10 slots", icon10, () => OpenModeModal(true), false);
        tenTile.gameObject.name = "GachaMode_10Pull";
        modeTiles.Add(tenTile);
    }

    void BuildModal()
    {
        // Styled directly after the scene's Live Character Select modal (LiveSelectPannel):
        // 800x660 framed panel at pos=(60, -18), green title bar, round X close button,
        // framed top-left preview card, right info & option controls, 1..10 LiveSelectPrefab
        // slot buttons (Chara + Dress icons), and centered glossy green Play button.
        Transform liveRef = ui.LiveSelectPannel ? ui.LiveSelectPannel.transform : null;

        var modalRect = Rect("Gacha select", ui.canvasScaler.transform);
        modal = modalRect;
        modalRect.gameObject.SetActive(false);
        var modalImage = modalRect.gameObject.AddComponent<Image>();
        CopyImageLook(modalImage, liveRef ? liveRef.GetComponent<Image>() : surfaceTemplate,
            GachaViewerTheme.PanelSprite, 1f, new Color(0.764f, 0.764f, 0.764f, 1f));
        modalRect.anchorMin = modalRect.anchorMax = new Vector2(0.5f, 0.5f);
        modalRect.pivot = new Vector2(0.5f, 0.5f);
        modalRect.sizeDelta = new Vector2(800, 660);
        modalRect.anchoredPosition = new Vector2(60, -18);

        var titleBg = Rect("Title_BG", modalRect);
        var titleImg = titleBg.gameObject.AddComponent<Image>();
        var liveTitleImg = FindImage(liveRef, "Title_BG");
        CopyImageLook(titleImg, liveTitleImg, GachaViewerTheme.PanelSprite, 1f, new Color(0.45f, 0.75f, 0.18f, 1f));
        Top(titleBg, -5, 50, 0, 0);

        modalTitle = Label("Title", titleBg, "Gacha Character Select", 25);
        modalTitle.alignment = TextAnchor.MiddleCenter;
        modalTitle.color = liveTitleImg ? Color.white : UmaViewerPanelStyle.TextPrimary;
        Stretch(modalTitle.rectTransform);

        var closeRect = Rect("Close", modalRect);
        var closeImage = closeRect.gameObject.AddComponent<Image>();
        var liveCloseImg = FindImage(liveRef, "CancelButtton");
        modalClose = closeRect.gameObject.AddComponent<Button>();
        modalClose.targetGraphic = closeImage;
        modalClose.onClick.AddListener(() => InvokeSafely(CloseModal));
        closeRect.anchorMin = closeRect.anchorMax = new Vector2(1, 1);
        closeRect.pivot = new Vector2(1, 1);
        closeRect.sizeDelta = new Vector2(50, 50);
        closeRect.anchoredPosition = new Vector2(-5, 5);
        if (liveCloseImg && liveCloseImg.sprite)
        {
            closeImage.sprite = liveCloseImg.sprite;
            closeImage.type = liveCloseImg.type;
            closeImage.color = Color.white;
        }
        else
        {
            var closeLabel = Label("Label", closeRect, "X", 18);
            closeLabel.alignment = TextAnchor.MiddleCenter;
            UmaViewerPanelStyle.StyleActionButton(modalClose, closeImage, closeLabel);
            Stretch(closeLabel.rectTransform);
        }

        // Top-left framed preview matching LiveSelectPannel's Image_Bg + LiveImage.
        var previewBg = Rect("Preview_BG", modalRect);
        previewBg.anchorMin = previewBg.anchorMax = new Vector2(0, 1);
        previewBg.pivot = new Vector2(0, 1);
        previewBg.sizeDelta = new Vector2(220, 200);
        previewBg.anchoredPosition = new Vector2(24, -64);
        var livePreviewBg = FindImage(liveRef, "Image_Bg");
        CopyImageLook(previewBg.gameObject.AddComponent<Image>(), livePreviewBg,
            GachaViewerTheme.PanelSprite, 1f, new Color(0.95f, 0.95f, 0.95f, 1f));

        var previewImgRect = Rect("PreviewImage", previewBg);
        Stretch(previewImgRect, 14, 14, 14, 14);
        modalPreviewImage = previewImgRect.gameObject.AddComponent<Image>();
        modalPreviewImage.preserveAspect = true;
        modalPreviewImage.sprite = ui.CharaIconDefault;
        modalPreviewImage.enabled = ui.CharaIconDefault != null;

        // Top-right selection info matching LiveInfo.
        modalSelection = Label("Modal selection", modalRect, "", 21);
        modalSelection.color = liveRef ? Color.white : GachaViewerTheme.PanelText;
        modalSelection.alignment = TextAnchor.UpperLeft;
        modalSelection.rectTransform.anchorMin = new Vector2(0, 1);
        modalSelection.rectTransform.anchorMax = new Vector2(1, 1);
        modalSelection.rectTransform.pivot = new Vector2(0.5f, 1);
        modalSelection.rectTransform.offsetMin = new Vector2(264, -214);
        modalSelection.rectTransform.offsetMax = new Vector2(-24, -64);

        // Option buttons row sitting right under LiveInfo / above CharaList.
        var options = Rect("Options", modalRect);
        options.anchorMin = new Vector2(0, 1);
        options.anchorMax = new Vector2(1, 1);
        options.pivot = new Vector2(0.5f, 1);
        options.offsetMin = new Vector2(264, -260);
        options.offsetMax = new Vector2(-24, -222);
        var optionRow = options.gameObject.AddComponent<HorizontalLayoutGroup>();
        optionRow.spacing = 6;
        optionRow.childControlWidth = optionRow.childControlHeight = true;
        optionRow.childForceExpandWidth = optionRow.childForceExpandHeight = true;

        modalIntro = Button("Intro: On", options, () => { includeIntroduction = !includeIntroduction; UpdateLayout(); RefreshSession(); });
        introText = modalIntro.GetComponentInChildren<Text>();
        modalRandom = Button("Random fill", options, FillRandomRemainingSlots);
        modalClear = Button("Clear slot", options, ClearActiveSlot);
        modalClearAll = Button("Clear all", options, ClearAllSlots);

        // Slot list container matching LiveSelectPannel's CharaList.
        var slotsHost = Rect("Slots", modalRect);
        Top(slotsHost, 276, 256, 15, 15);
        var liveListBg = FindImage(liveRef, "CharaList");
        CopyImageLook(slotsHost.gameObject.AddComponent<Image>(), liveListBg,
            null, 1f, new Color(1f, 1f, 1f, 0.392f));

        var slotGrid = Grid(slotsHost);
        slotGrid.padding = new RectOffset(14, 14, 18, 14);
        slotGrid.cellSize = new Vector2(125, 70);
        slotGrid.spacing = new Vector2(14, 14);
        slotGrid.childAlignment = TextAnchor.UpperCenter;
        slotGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        slotGrid.constraintCount = 5;

        for (int i = 0; i < GachaReplayLineup.SlotCount; i++)
        {
            slotViews.Add(CreateSlotView(slotGrid.transform, i));
        }

        // Status strip between slot grid and Play button.
        var modalStatusRect = Rect("Modal status", modalRect);
        Top(modalStatusRect, 540, 32, 20, 20);
        modalStatus = Label("Label", modalStatusRect, "", 15);
        modalStatus.alignment = TextAnchor.MiddleCenter;
        modalStatus.resizeTextForBestFit = true;
        modalStatus.resizeTextMaxSize = 15;
        modalStatus.resizeTextMinSize = 11;
        modalStatus.color = liveRef ? Color.white : GachaViewerTheme.PanelText;
        Stretch(modalStatus.rectTransform);

        // Centered glossy green Play button matching LiveSelectPannel's PlayButtton.
        var playRect = Rect("Play", modalRect);
        playRect.anchorMin = playRect.anchorMax = new Vector2(0.5f, 0);
        playRect.pivot = new Vector2(0.5f, 0.5f);
        playRect.sizeDelta = new Vector2(250, 50);
        playRect.anchoredPosition = new Vector2(0, 42);
        var playImg = playRect.gameObject.AddComponent<Image>();
        modalPlay = playRect.gameObject.AddComponent<Button>();
        modalPlay.targetGraphic = playImg;
        modalPlay.onClick.AddListener(() => InvokeSafely(PlaySelected));
        var playLabel = Label("Text", playRect, "Play", 25);
        playLabel.alignment = TextAnchor.MiddleCenter;
        Stretch(playLabel.rectTransform, 0, 0, 0, 5);
        var livePlayImg = FindImage(liveRef, "PlayButtton");
        if (livePlayImg && livePlayImg.sprite)
        {
            playImg.sprite = livePlayImg.sprite;
            playImg.type = livePlayImg.type;
            playImg.pixelsPerUnitMultiplier = livePlayImg.pixelsPerUnitMultiplier;
            playImg.color = Color.white;
            playLabel.color = Color.white;
        }
        else
        {
            UmaViewerPanelStyle.StyleActionButton(modalPlay, playImg, playLabel);
        }
    }

    SlotView CreateSlotView(Transform parent, int slotIndex)
    {
        if (ui.LiveSelectPrefab)
        {
            var go = Instantiate(ui.LiveSelectPrefab, parent);
            go.name = "GachaSlot_" + (slotIndex + 1);
            var lcs = go.GetComponent<LiveCharacterSelect>();
            var btn = go.GetComponent<Button>();
            var bg = go.GetComponent<Image>();
            var view = new SlotView
            {
                Root = go,
                Button = btn,
                Background = bg,
                CharaImage = lcs ? lcs.CharaImage : null,
                CostumeImage = lcs ? lcs.CostumeImage : null,
                IndexText = lcs ? lcs.IndexText : go.GetComponentInChildren<Text>(true)
            };
            if (lcs) DestroyOwned(lcs); // Prevent LiveCharacterSelect from interfering with Live rosters.
            if (view.IndexText)
            {
                view.IndexText.text = (slotIndex + 1).ToString(CultureInfo.InvariantCulture);
                view.IndexText.color = Color.black;
            }
            if (btn)
            {
                btn.onClick = new Button.ButtonClickedEvent();
                btn.onClick.AddListener(() => InvokeSafely(() => SelectSlot(slotIndex)));
            }
            return view;
        }

        // Synthetic test fallback when LiveSelectPrefab is not supplied.
        var fallback = CloneTile(parent, (slotIndex + 1) + ". Empty", ui.CharaIconDefault, () => SelectSlot(slotIndex), false);
        fallback.gameObject.name = "GachaSlot_" + (slotIndex + 1);
        return new SlotView
        {
            Root = fallback.gameObject,
            Button = fallback.Button,
            Background = fallback.GetComponent<Image>(),
            CharaImage = fallback.Image,
            IndexText = fallback.Text,
            FallbackLabel = fallback.Text
        };
    }

    void BuildPicker()
    {
        // Left-docked 1-by-1 character & card picker (0..400px, below 60px TopBar).
        // Sits cleanly to the left of the 800x660 modal without overlapping it.
        var root = Rect("Gacha character picker", ui.canvasScaler.transform);
        pickerRoot = root;
        root.anchorMin = new Vector2(0, 0);
        root.anchorMax = new Vector2(0, 1);
        root.pivot = new Vector2(0, 0.5f);
        root.offsetMin = new Vector2(0, 0);
        root.offsetMax = new Vector2(400, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyDetailSurface(root.gameObject.AddComponent<Image>());
        root.gameObject.SetActive(false);

        // Header strip showing which slot is currently being filled.
        var headerRect = Rect("Header", root);
        Top(headerRect, 4, 28, 8, 8);
        pickerHeader = Label("Label", headerRect, "Choose Character for Slot 1", 15);
        pickerHeader.alignment = TextAnchor.MiddleLeft;
        pickerHeader.fontStyle = FontStyle.Bold;
        pickerHeader.color = UmaViewerPanelStyle.TextPrimary;
        Stretch(pickerHeader.rectTransform);

        // Search bar (same styling as Characters / Live search).
        var searchRect = Rect("Card search", root);
        Top(searchRect, 36, 30, 8, 8);
        cardSearch = UmaViewerPanelStyle.CreateSearchInput(ui, searchRect, "Input",
            "Find character: name, ID, card title or card ID", textTemplate.font);
        Stretch((RectTransform)cardSearch.transform);
        cardSearch.onValueChanged.AddListener(_ => { ApplySearch(); RefreshSession(); });

        // Upper scroll: Character list (select a character to inspect/pick their cards).
        var charScrollRect = Rect("CharacterList", root);
        charScrollRect.anchorMin = Vector2.zero;
        charScrollRect.anchorMax = Vector2.one;
        charScrollRect.offsetMin = new Vector2(8, 224);
        charScrollRect.offsetMax = new Vector2(-8, -72);
        charScrollRect.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        var charViewport = Rect("Viewport", charScrollRect);
        Stretch(charViewport);
        charViewport.gameObject.AddComponent<RectMask2D>();
        pickerCharContent = Rect("Content", charViewport);
        pickerCharContent.anchorMin = new Vector2(0, 1);
        pickerCharContent.anchorMax = new Vector2(1, 1);
        pickerCharContent.pivot = new Vector2(0.5f, 1);
        pickerCharContent.sizeDelta = Vector2.zero;
        var charLayout = pickerCharContent.gameObject.AddComponent<VerticalLayoutGroup>();
        charLayout.spacing = 4;
        charLayout.padding = new RectOffset(4, 4, 4, 4);
        charLayout.childControlWidth = true;
        charLayout.childControlHeight = true;
        charLayout.childForceExpandWidth = true;
        charLayout.childForceExpandHeight = false;
        pickerCharContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var charScroll = charScrollRect.gameObject.AddComponent<ScrollRect>();
        charScroll.viewport = charViewport;
        charScroll.content = pickerCharContent;
        charScroll.horizontal = false;
        charScroll.vertical = true;
        charScroll.scrollSensitivity = 28f;

        // Lower section: Cards/outfits for the selected character (click any card to assign to activeSlot).
        var outfitTitleRect = Rect("OutfitHeader", root);
        outfitTitleRect.anchorMin = new Vector2(0, 0);
        outfitTitleRect.anchorMax = new Vector2(1, 0);
        outfitTitleRect.pivot = new Vector2(0.5f, 0);
        outfitTitleRect.offsetMin = new Vector2(8, 194);
        outfitTitleRect.offsetMax = new Vector2(-8, 220);
        outfitHeader = Label("Label", outfitTitleRect, "Select a character above to pick a card", 13);
        outfitHeader.alignment = TextAnchor.MiddleLeft;
        outfitHeader.fontStyle = FontStyle.Bold;
        outfitHeader.color = UmaViewerPanelStyle.TextPrimary;
        Stretch(outfitHeader.rectTransform);

        var outfitScrollRect = Rect("OutfitList", root);
        outfitScrollRect.anchorMin = new Vector2(0, 0);
        outfitScrollRect.anchorMax = new Vector2(1, 0);
        outfitScrollRect.pivot = new Vector2(0.5f, 0);
        outfitScrollRect.offsetMin = new Vector2(8, 8);
        outfitScrollRect.offsetMax = new Vector2(-8, 192);
        outfitScrollRect.gameObject.AddComponent<Image>().color = UmaViewerPanelStyle.ScrollTint;
        var outfitViewport = Rect("Viewport", outfitScrollRect);
        Stretch(outfitViewport);
        outfitViewport.gameObject.AddComponent<RectMask2D>();
        pickerOutfitContent = Rect("Content", outfitViewport);
        pickerOutfitContent.anchorMin = new Vector2(0, 1);
        pickerOutfitContent.anchorMax = new Vector2(1, 1);
        pickerOutfitContent.pivot = new Vector2(0.5f, 1);
        pickerOutfitContent.sizeDelta = Vector2.zero;
        var outfitLayout = pickerOutfitContent.gameObject.AddComponent<VerticalLayoutGroup>();
        outfitLayout.spacing = 4;
        outfitLayout.padding = new RectOffset(4, 4, 4, 4);
        outfitLayout.childControlWidth = true;
        outfitLayout.childControlHeight = true;
        outfitLayout.childForceExpandWidth = true;
        outfitLayout.childForceExpandHeight = false;
        pickerOutfitContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var outfitScroll = outfitScrollRect.gameObject.AddComponent<ScrollRect>();
        outfitScroll.viewport = outfitViewport;
        outfitScroll.content = pickerOutfitContent;
        outfitScroll.horizontal = false;
        outfitScroll.vertical = true;
        outfitScroll.scrollSensitivity = 28f;
    }

    public void OpenModeModal(bool tenPull)
    {
        tenMode = tenPull;
        activeSlot = tenMode ? FirstEmptySlotOrZero() : 0;
        if (modal) { modal.SetAsLastSibling(); modal.gameObject.SetActive(true); }
        OpenPickerForActiveSlot();
        UpdateLayout();
        RefreshSession();
    }

    public void OpenModal(GachaReplayEntry entry)
    {
        if (entry != null)
        {
            selected = entry;
            browsedCharaId = entry.CharaId;
            ChooseCard(entry);
        }
        if (modal) { modal.SetAsLastSibling(); modal.gameObject.SetActive(true); }
        OpenPickerForActiveSlot();
        UpdateLayout();
        RefreshSession();
    }

    void OpenPickerForActiveSlot()
    {
        if (!pickerRoot) return;
        pickerRoot.SetAsLastSibling();
        pickerRoot.gameObject.SetActive(true);
        if (browsedCharaId <= 0 && groups.Count > 0) browsedCharaId = groups[0].Key;
        RebuildOutfitRows();
    }

    void SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= (tenMode ? GachaReplayLineup.SlotCount : 1)) return;
        activeSlot = slotIndex;
        var current = CurrentSlotEntry(slotIndex);
        if (current != null) browsedCharaId = current.CharaId;
        OpenPickerForActiveSlot();
        RefreshSession();
    }

    void BrowseCharacter(int charaId)
    {
        browsedCharaId = charaId;
        RebuildOutfitRows();
        RefreshSession();
    }

    void ChooseCard(GachaReplayEntry entry)
    {
        if (entry == null || !entry.IsAvailable) return;
        if (!tenMode)
        {
            lineup.SetSlot(0, entry);
            selected = entry;
            browsedCharaId = entry.CharaId;
            return;
        }
        lineup.SetSlot(activeSlot, entry);
        selected = entry;
        browsedCharaId = entry.CharaId;
        // Advance to the next empty slot (1 -> 2 -> ... -> 10) for effortless 1-by-1 picking.
        int next = NextEmptySlotAfter(activeSlot);
        if (next >= 0) activeSlot = next;
        else if (activeSlot < GachaReplayLineup.SlotCount - 1) activeSlot++;
    }

    int FirstEmptySlotOrZero()
    {
        for (int i = 0; i < GachaReplayLineup.SlotCount; i++)
            if (lineup.Slots[i] == null) return i;
        return 0;
    }

    int NextEmptySlotAfter(int index)
    {
        for (int i = index + 1; i < GachaReplayLineup.SlotCount; i++)
            if (lineup.Slots[i] == null) return i;
        for (int i = 0; i < index; i++)
            if (lineup.Slots[i] == null) return i;
        return -1;
    }

    void ClearActiveSlot()
    {
        if (!tenMode)
        {
            selected = null;
            lineup.SetSlot(0, null);
        }
        else
        {
            lineup.SetSlot(activeSlot, null);
        }
        RefreshSession();
    }

    void ClearAllSlots()
    {
        selected = null;
        for (int i = 0; i < GachaReplayLineup.SlotCount; i++) lineup.SetSlot(i, null);
        activeSlot = 0;
        RefreshSession();
    }

    void FillRandomRemainingSlots()
    {
        var available = catalog.Where(e => e != null && e.IsAvailable).ToArray();
        if (available.Length == 0) return;
        int count = tenMode ? GachaReplayLineup.SlotCount : 1;
        for (int i = 0; i < count; i++)
        {
            var existing = CurrentSlotEntry(i);
            if (existing != null && existing.IsAvailable) continue;
            var pick = available[UnityEngine.Random.Range(0, available.Length)];
            lineup.SetSlot(i, pick);
            if (i == 0 && !tenMode) selected = pick;
        }
        if (tenMode) activeSlot = FirstEmptySlotOrZero();
        RefreshSession();
    }

    void CloseModal()
    {
        if (modal) modal.gameObject.SetActive(false);
        if (pickerRoot) pickerRoot.gameObject.SetActive(false);
        RefreshSession();
    }

    void UpdateLayout()
    {
        if (modalTitle) modalTitle.text = tenMode ? "Gacha Character Select (10-Pull)" : "Gacha Character Select (1-Pull)";
        if (introText) introText.text = "Intro: " + (includeIntroduction ? "On" : "Off");
    }

    public void RefreshCatalog()
    {
        if (!initialized || !isActiveAndEnabled || catalogLoading) return;
        populateRoutine = StartCoroutine(Populate());
    }

    IEnumerator Populate(GachaReplayEntry download = null)
    {
        int slot = activeSlot;
        bool ten = tenMode;
        var previous = CurrentSlotEntry(slot);
        catalogPopulated = false;
        catalogLoading = true;
        catalogMessage = download == null ? "Waiting for character data and the asset index..." : $"Checking card {download.CardId}...";
        if (summary) summary.text = catalogMessage;
        yield return null;
        var main = UmaViewerMain.Instance;
        while (!main || main.AbList == null || main.AbList.Count == 0 || main.Characters == null || main.Characters.Count == 0)
        { yield return null; main = UmaViewerMain.Instance; }
        while (main.Costumes == null || (main.CostumeList != null && main.Costumes.Count < main.CostumeList.Count))
        { catalogMessage = "Waiting for cached outfit icons..."; if (summary) summary.text = catalogMessage; yield return null; }
        if (download != null && download.CanDownload)
        {
            // The batch rechecks Path, deduplicates by hash and writes only to the viewer cache.
            cardDownload = UmaViewerDownload.DownloadAssets(download.MissingAssets.ToList(),
                (done, total, stage) =>
                {
                    catalogMessage = $"Card {download.CardId}: {stage}{done}/{total}";
                    if (summary) summary.text = catalogMessage;
                    if (modalStatus) modalStatus.text = catalogMessage;
                });
            using (cardDownload as IDisposable)
            {
                while (download.CanDownload)
                {
                    try { if (!cardDownload.MoveNext()) break; }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[Gacha] Card {download.CardId} download failed: {e.GetType().Name}");
                        break;
                    }
                    yield return cardDownload.Current;
                }
            }
            cardDownload = null;
        }
        IReadOnlyList<GachaReplayEntry> next = null;
        try
        {
            var db = UmaDatabaseController.Instance;
            next = GachaReplayCatalog.Build(db.ReadGachaReplayRows(), main.Characters, db.ReadLiveReferenceCharaData(), main.AbList, File.Exists);
        }
        catch (Exception e) { catalogMessage = "Catalog error: " + e.Message; Debug.LogException(e); }
        if (next != null)
        {
            int cardId = selected?.CardId ?? -1;
            catalog = next;
            groups = GachaReplayCatalog.GroupByCharacter(catalog);
            if (cardId > 0) selected = catalog.FirstOrDefault(e => e.CardId == cardId);
            if (!groups.Any(g => g.Key == browsedCharaId)) browsedCharaId = groups.FirstOrDefault()?.Key ?? 0;
            catalogMessage = catalog.Count == 0 ? "No character summon records found in master data." : "";
            if (download != null)
            {
                var card = catalog.FirstOrDefault(e => e.CardId == download.CardId);
                if (card == null || !card.IsAvailable)
                    ReportMissing(download.CardId, card?.AvailabilityErrors.FirstOrDefault() ?? "Card no longer indexed.");
                else if (modal && modal.gameObject.activeSelf && tenMode == ten && activeSlot == slot
                    && browsedCharaId == card.CharaId && CurrentSlotEntry(slot) == previous)
                    ChooseCard(card);
            }
            lineup.Rebind(catalog);
            BuildSidebarRows();
            catalogPopulated = true;
        }
        catalogLoading = false;
        populateRoutine = null;
        ApplySearch();
        RefreshSession();
    }

    // Populates the 1-by-1 character picker rows (and ensures the 1-Pull/10-Pull sidebar cards are present).
    public void BuildSidebarRows()
    {
        if (modeTiles.Count == 0) BuildModeRows();
        ClearTiles(cardTiles);
        if (pickerCharContent == null) return;
        foreach (var group in groups)
        {
            var entry = group.First();
            int charaId = group.Key;
            int count = group.Count();
            int avail = group.Count(e => e.IsAvailable);
            string suffix = avail == count
                ? count + (count == 1 ? " card" : " cards")
                : $"{avail}/{count} local";
            var container = CloneTile(pickerCharContent, CharacterLabel(entry) + "\n" + suffix,
                CharacterIcon(entry), () => BrowseCharacter(charaId), true);
            SetRowHeight(container.gameObject, 58f);
            cardTiles.Add(new Tile { Entry = entry, Group = group, Container = container });
        }
        if (browsedCharaId <= 0 && groups.Count > 0) browsedCharaId = groups[0].Key;
        RebuildOutfitRows();
    }

    void ReportMissing(int cardId, string reason)
    {
        catalogMessage = $"Card {cardId}: {reason}";
        Debug.Log("[Gacha] " + catalogMessage);
    }

    void RebuildOutfitRows()
    {
        foreach (var tile in outfitTiles)
            if (tile)
            {
                tile.gameObject.SetActive(false);
                tile.transform.SetParent(null, false);
                DestroyOwned(tile.gameObject);
            }
        outfitTiles.Clear();

        if (pickerOutfitContent == null) return;
        var group = groups.FirstOrDefault(g => g.Key == browsedCharaId);
        if (group == null)
        {
            if (outfitHeader) outfitHeader.text = "Select a character above to pick a card";
            return;
        }

        var first = group.First();
        if (outfitHeader) outfitHeader.text = $"Cards for {CharacterName(first)} (click to fill Slot {activeSlot + 1}):";

        foreach (var card in group.OrderByDescending(e => e.Rarity).ThenBy(e => e.CardId))
        {
            var captured = card;
            string stars = new string('\u2605', Mathf.Clamp(card.Rarity, 1, 3));
            string title = string.IsNullOrWhiteSpace(card.TitleName) ? card.DisplayName : card.TitleName;
            bool offerDownload = card.CanDownload;
            string label = $"{stars} {title}\nCard {card.CardId}" + (card.IsAvailable ? "" : offerDownload ? " (download)" : " (missing)");
            var tile = CloneTile(pickerOutfitContent, label, OutfitIcon(card), () =>
            {
                if (cardDownload != null) return;
                actionError = replayError = catalogMessage = "";
                if (!captured.IsAvailable)
                {
                    if (offerDownload && captured.CanDownload && !catalogLoading && !replayLoading)
                    {
                        catalogMessage = $"Downloading card {captured.CardId} ({captured.MissingAssets.Count} assets)...";
                        if (summary) summary.text = catalogMessage;
                        if (modalStatus) modalStatus.text = catalogMessage;
                        populateRoutine = StartCoroutine(Populate(captured));
                    }
                    else
                    {
                        ReportMissing(captured.CardId, captured.AvailabilityErrors[0]);
                    }
                    return;
                }
                ChooseCard(captured);
                RebuildOutfitRows();
            }, true);
            SetRowHeight(tile.gameObject, 54f);
            tile.Button.interactable = true;
            outfitTiles.Add(tile);
        }
    }

    static void SetRowHeight(GameObject row, float height)
    {
        var le = row.GetComponent<LayoutElement>() ?? row.AddComponent<LayoutElement>();
        le.minHeight = height;
        le.preferredHeight = height;
    }

    Sprite OutfitIcon(GachaReplayEntry entry)
        => ResolveOutfitIcon(entry, UmaViewerMain.Instance ? UmaViewerMain.Instance.Costumes : null, ui.CostumeIconDefault);

    public static Sprite ResolveOutfitIcon(GachaReplayEntry entry, IEnumerable<CostumeEntry> costumes, Sprite fallback)
    {
        if (entry == null || costumes == null) return fallback;
        var costume = costumes.FirstOrDefault(c => c != null && c.Icon && CostumeMatchesDress(c.Id, entry.DressId));
        return costume != null ? costume.Icon : fallback;
    }

    public static bool CostumeMatchesDress(string costumeId, int dressId)
    {
        if (string.IsNullOrEmpty(costumeId) || dressId <= 0) return false;
        int separator = costumeId.IndexOf('_');
        string prefix = separator < 0 ? costumeId : costumeId.Substring(0, separator);
        return int.TryParse(prefix, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed) && parsed == dressId;
    }

    void RebindIcons()
    {
        foreach (var tile in cardTiles) SetIcon(tile.Container, CharacterIcon(tile.Entry));
        RefreshSlotIconsOnly();
    }

    void RefreshSlotIconsOnly()
    {
        int visibleCount = tenMode ? GachaReplayLineup.SlotCount : 1;
        for (int i = 0; i < slotViews.Count; i++)
        {
            var view = slotViews[i];
            if (view.Root) view.Root.SetActive(i < visibleCount);
            if (i >= visibleCount) continue;
            var entry = CurrentSlotEntry(i);
            if (view.CharaImage)
            {
                Sprite charaSprite = entry != null ? CharacterIcon(entry) : ui.CharaIconDefault;
                view.CharaImage.sprite = charaSprite;
                view.CharaImage.enabled = charaSprite != null;
                view.CharaImage.color = entry != null ? Color.white : new Color(1f, 1f, 1f, 0.45f);
            }
            if (view.CostumeImage)
            {
                Sprite outfitSprite = entry != null ? OutfitIcon(entry) : ui.CostumeIconDefault;
                view.CostumeImage.sprite = outfitSprite;
                view.CostumeImage.enabled = outfitSprite != null;
                view.CostumeImage.color = entry != null ? Color.white : new Color(1f, 1f, 1f, 0.7f);
            }
            if (view.FallbackLabel)
            {
                view.FallbackLabel.text = $"{i + 1}. " + (entry == null ? "Empty" : CharacterName(entry) + "\nCard " + entry.CardId);
            }
            if (view.IndexText && view.IndexText != view.FallbackLabel)
            {
                view.IndexText.text = (i + 1).ToString(CultureInfo.InvariantCulture);
                view.IndexText.color = i == activeSlot ? ActiveSlotIndexColor : Color.black;
            }
            if (view.Background)
            {
                view.Background.color = i == activeSlot ? ActiveSlotTint : InactiveSlotTint;
            }
        }
    }

    GachaReplayEntry CurrentSlotEntry(int index)
    {
        if (tenMode) return index >= 0 && index < lineup.Slots.Count ? lineup.Slots[index] : null;
        return index == 0 ? (lineup.Slots[0] ?? selected) : null;
    }

    static void SetIcon(UmaUIContainer tile, Sprite icon)
    {
        if (!tile || !tile.Image) return;
        tile.Image.sprite = icon;
        tile.Image.enabled = icon != null;
    }

    void ClearTiles(List<Tile> tiles)
    {
        foreach (var tile in tiles) { tile.Container.gameObject.SetActive(false); DestroyOwned(tile.Container.gameObject); }
        tiles.Clear();
    }

    void ApplySearch()
    {
        string query = cardSearch ? cardSearch.text.Trim() : "";
        foreach (var tile in cardTiles) tile.Container.gameObject.SetActive(tile.Group.Any(e => Matches(e, query)));
        UpdateSummary();
    }

    void UpdateSummary()
    {
        if (!summary) return;
        string error = actionError.Length > 0 ? "UI error: " + actionError
            : replayError.Length > 0 ? "Replay error: " + replayError : "";
        if (error.Length > 0) { summary.text = error; return; }
        if (catalogMessage.Length > 0) { summary.text = catalogMessage; return; }
        int visible = cardTiles.Count(t => t.Container && t.Container.gameObject.activeSelf);
        summary.text = $"{visible}/{groups.Count} characters | {catalog.Count(e => e.IsAvailable)}/{catalog.Count} local cards";
    }

    public static GachaReplayEntry SelectForBrowsing(IEnumerable<GachaReplayEntry> entries, string characterQuery,
        string outfitQuery, GachaReplayEntry previous, bool preferDiscoveryMatch = true)
    {
        var preferred = preferDiscoveryMatch
            ? SelectVisible(entries.Where(e => Matches(e, outfitQuery)), characterQuery, previous) ?? previous
            : previous;
        return SelectVisible(entries, outfitQuery, preferred);
    }

    public static GachaReplayEntry SelectVisible(IEnumerable<GachaReplayEntry> entries, string query, GachaReplayEntry previous)
    {
        var visible = entries.Where(e => Matches(e, query)).ToArray();
        return visible.FirstOrDefault(e => e.CardId == previous?.CardId) ?? visible.FirstOrDefault(e => e.IsAvailable) ?? visible.FirstOrDefault();
    }

    public static bool Matches(GachaReplayEntry entry, string query)
        => entry != null && (CharacterSelectionLabel.Matches(entry.CharaId, entry.Character, entry.DisplayName, query)
            || (entry.DisplayName + " " + CardLabel(entry) + " " + entry.CostumeId + " " + string.Join(" ", entry.AvailabilityErrors))
                .IndexOf((query ?? "").Trim(), StringComparison.OrdinalIgnoreCase) >= 0);

    static string CharacterLabel(GachaReplayEntry entry) => CharacterSelectionLabel.Format(entry.CharaId, entry.Character, entry.DisplayName);
    static string CharacterName(GachaReplayEntry entry) => entry.Character?.GetName() ?? entry.DisplayName ?? ("Character " + entry.CharaId);
    static string CardLabel(GachaReplayEntry entry) => (string.IsNullOrWhiteSpace(entry.TitleName) ? entry.DisplayName : entry.TitleName)
        + $"\n{entry.Rarity} star | Card {entry.CardId}";
    Sprite CharacterIcon(GachaReplayEntry entry) => entry?.Character != null && entry.Character.Icon ? entry.Character.Icon : ui.CharaIconDefault;
    bool Busy(GachaReplaySession session) => replayLoading || (session && session.IsLoading);

    void PlaySelected()
    {
        if (replayLoading || catalogLoading) return;
        var single = CurrentSlotEntry(0);
        if (tenMode ? !lineup.IsReady : single == null || !single.IsAvailable) return;
        var request = tenMode ? lineup.CreateRequest(includeIntroduction) : GachaPreviewRequest.Single(single, includeIntroduction);
        actionError = replayError = "";
        loadingSession = new GameObject("Character summon replay session").AddComponent<GachaReplaySession>();
        loadStartedAt = Time.unscaledTime;
        replayLoading = true;
        hud.SetReplacementPending(true);
        int generation = ++loadGeneration;
        loadRoutine = hud.StartCoroutine(LoadReplay(loadingSession, request, generation));
    }

    IEnumerator LoadReplay(GachaReplaySession session, GachaPreviewRequest request, int generation)
    {
        yield return null;
        bool bound = false;
        try
        {
            if (session && !session.IsReleased) yield return session.LoadPreview(request);
            if (generation != loadGeneration) yield break;
            if (GachaReplayHud.CanBind(session))
            {
                try
                {
                    session.SetSpeed(preferredSpeed);
                    var previous = ownedSession;
                    if (!hud.TryBind(session)) throw new InvalidOperationException("Replay is no longer active.");
                    ownedSession = session;
                    bound = true;
                    CloseModal();
                    if (previous && previous != session) DestroyOwned(previous.gameObject);
                }
                catch (Exception e) { actionError = e.Message; Debug.LogException(e); }
            }
            else actionError = session && !string.IsNullOrEmpty(session.Error) ? session.Error : "Replay loading was cancelled or replaced.";
        }
        finally
        {
            if (generation == loadGeneration)
            {
                if (!bound && session) { session.Stop(); DestroyOwned(session.gameObject); }
                replayLoading = false; loadRoutine = null; loadingSession = null;
                if (hud) hud.SetReplacementPending(false);
            }
        }
    }

    void CancelLoading()
    {
        ++loadGeneration;
        var pending = loadingSession;
        loadingSession = null;
        replayLoading = false;
        if (hud && loadRoutine != null) hud.StopCoroutine(loadRoutine);
        loadRoutine = null;
        if (pending) { pending.Stop(); DestroyOwned(pending.gameObject); }
        if (hud) hud.SetReplacementPending(false);
    }

    void ReturnFromReplay(GachaReplaySession session, bool stopSession)
    {
        CancelLoading();
        if (session && session == ownedSession)
        {
            if (!string.IsNullOrEmpty(session.Error)) replayError = session.Error;
            preferredSpeed = session.Speed;
            ownedSession = null;
            if (stopSession && !session.IsReleased) session.Stop();
            if (session.IsReleased) DestroyOwned(session.gameObject);
        }
        if (initialized) RefreshSession();
    }

    void RefreshSession()
    {
        if (!initialized) return;
        var session = Session;
        bool busy = Busy(session);
        var single = CurrentSlotEntry(0);
        if (modalPlay) modalPlay.interactable = !busy && !catalogLoading
            && (tenMode ? lineup.IsReady : single != null && single.IsAvailable);

        var shown = CurrentSlotEntry(tenMode ? activeSlot : 0);
        if (modalClear) modalClear.interactable = shown != null;
        if (modalClearAll) modalClearAll.interactable = tenMode ? lineup.FilledCount > 0 : shown != null;
        if (modalRandom) modalRandom.interactable = !catalogLoading && catalog.Any(e => e != null && e.IsAvailable);

        if (modalPreviewImage)
        {
            Sprite previewSprite = shown != null ? CharacterIcon(shown) : ui.CharaIconDefault;
            modalPreviewImage.sprite = previewSprite;
            modalPreviewImage.enabled = previewSprite != null;
        }

        if (modalSelection)
        {
            int filled = tenMode ? lineup.FilledCount : (shown != null ? 1 : 0);
            int total = tenMode ? GachaReplayLineup.SlotCount : 1;
            string heading = tenMode ? $"10-Pull Summon\nSlots Filled: {filled} / {total}" : $"1-Pull Summon\nSlots Filled: {filled} / 1";
            string slotInfo = shown == null
                ? $"\nSlot {activeSlot + 1}: Empty — pick a character & card on the left."
                : $"\nSlot {activeSlot + 1}: {CharacterName(shown)}\n{CardLabel(shown)}" + (shown.IsAvailable ? "" : "\nUnavailable locally");
            modalSelection.text = heading + slotInfo;
        }

        if (pickerHeader)
        {
            pickerHeader.text = tenMode
                ? $"Pick Character & Card — Slot {activeSlot + 1} / 10"
                : "Pick Character & Card — Slot 1 / 1";
        }

        foreach (var tile in cardTiles)
        {
            if (tile.Container && tile.Container.ToggleImage)
                tile.Container.ToggleImage.enabled = tile.Entry != null && tile.Entry.CharaId == browsedCharaId;
        }

        RefreshSlotIconsOnly();

        if (modalStatus)
        {
            string error = actionError.Length > 0 ? "UI error: " + actionError
                : replayError.Length > 0 ? "Replay error: " + replayError
                : session && !string.IsNullOrEmpty(session.Error) ? "Replay error: " + session.Error : "";
            modalStatus.text = error.Length > 0 ? error
                : catalogMessage.Length > 0 ? catalogMessage
                : tenMode
                    ? (lineup.IsReady ? "All 10 slots ready! Press Play to start the 10-Pull."
                        : $"Click any slot (1-10) and choose a character & card on the left ({lineup.FilledCount}/10 filled).")
                    : (single == null ? "Choose a character & card on the left to fill Slot 1."
                        : single.IsAvailable ? "Ready to play!" : "This card is unavailable locally.");
        }

        if (session && !busy) preferredSpeed = session.Speed;
        UpdateSummary();
    }

    static Image FindImage(Transform root, string childPath)
    {
        if (!root) return null;
        var child = root.Find(childPath);
        return child ? child.GetComponent<Image>() : null;
    }

    static void CopyImageLook(Image target, Image source, string fallbackResource, float fallbackPpu, Color fallbackColor)
    {
        if (!target) return;
        if (source && source.sprite)
        {
            target.sprite = source.sprite;
            target.type = source.type;
            target.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            target.color = source.color;
            return;
        }
        if (!string.IsNullOrEmpty(fallbackResource))
            GachaViewerTheme.Apply(target, fallbackResource, fallbackPpu, fallbackColor, source);
        else
        {
            target.sprite = null;
            target.color = fallbackColor;
        }
    }

    UmaUIContainer CloneTile(Transform parent, string name, Sprite icon, Action clicked, bool row = false)
    {
        var prefab = row && ui.UmaContainerPrefab ? ui.UmaContainerPrefab : ui.UmaContainerLivePrefab;
        var tile = Instantiate(prefab, parent).GetComponent<UmaUIContainer>();
        tile.Name = name;
        if (icon) { tile.Image.sprite = icon; tile.Image.enabled = icon; } else tile.Image.enabled = false;
        tile.Image.preserveAspect = true;
        tile.Text.supportRichText = false;
        tile.Text.horizontalOverflow = HorizontalWrapMode.Wrap;
        tile.Text.verticalOverflow = VerticalWrapMode.Truncate;
        tile.Text.resizeTextForBestFit = false; tile.Text.fontSize = row ? 13 : 14; tile.Text.lineSpacing = 1;
        tile.Text.color = UmaViewerPanelStyle.TextPrimary;
        tile.Text.rectTransform.localScale = Vector3.one;
        tile.Text.alignment = row ? TextAnchor.MiddleLeft : TextAnchor.UpperCenter;
        tile.Image.rectTransform.localScale = Vector3.one;
        if (row)
        {
            var rt = (RectTransform)tile.transform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 56f);
            var imageRect = tile.Image.rectTransform;
            imageRect.anchorMin = Vector2.zero; imageRect.anchorMax = new Vector2(0, 1);
            imageRect.offsetMin = new Vector2(6, 4); imageRect.offsetMax = new Vector2(54, -4);
            Stretch(tile.Text.rectTransform, 60, 4, 8, 4);
        }
        else
        {
            Stretch(tile.Image.rectTransform, 8, 8, 8, 46);
            var textRect = tile.Text.rectTransform;
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = new Vector2(1, 0);
            textRect.offsetMin = new Vector2(4, 4); textRect.offsetMax = new Vector2(-4, 40);
        }
        var background = tile.transform.Find("Image_BG") as RectTransform;
        if (background) Stretch(background, 2, 2, 2, 2);
        if (tile.ToggleImage) { tile.ToggleImage.enabled = false; tile.ToggleImage.raycastTarget = false; }
        tile.Button.onClick = new Button.ButtonClickedEvent();
        tile.Button.onClick.AddListener(() => { InvokeSafely(clicked); RefreshSession(); });
        return tile;
    }

    void InvokeSafely(Action action) { try { action(); } catch (Exception e) { actionError = e.Message; Debug.LogException(e); } }

    internal static void DestroyOwned(UnityEngine.Object value)
    {
        if (!value) return;
        if (Application.isPlaying) Destroy(value); else DestroyImmediate(value);
    }

    RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = gameObject.layer;
        var rect = (RectTransform)go.transform; rect.SetParent(parent, false); return rect;
    }

    static void Stretch(RectTransform rect, float left = 0, float top = 0, float right = 0, float bottom = 0)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(-right, -top);
    }

    static void Top(RectTransform rect, float top, float height, float left = 0, float right = 0)
    {
        rect.anchorMin = new Vector2(0, 1); rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, -top - height); rect.offsetMax = new Vector2(-right, -top);
    }

    Text Label(string name, Transform parent, string value, int size)
    {
        var label = Rect(name, parent).gameObject.AddComponent<Text>();
        label.font = textTemplate.font; label.fontStyle = textTemplate.fontStyle; label.color = textTemplate.color;
        label.fontSize = size; label.text = value; label.supportRichText = false; label.raycastTarget = false;
        label.alignment = TextAnchor.UpperLeft; label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate; return label;
    }

    Button Button(string name, Transform parent, UnityAction clicked)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, name, 13); label.alignment = TextAnchor.MiddleCenter;
        UmaViewerPanelStyle.StyleActionButton(button, image, label);
        Stretch(label.rectTransform, 2, 2, 2, 2);
        button.onClick.AddListener(() => { InvokeSafely(() => clicked()); });
        return button;
    }

    GridLayoutGroup Grid(RectTransform parent)
    {
        var grid = parent.gameObject.AddComponent<GridLayoutGroup>();
        grid.spacing = new Vector2(4, 4); grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 1;
        return grid;
    }
}
