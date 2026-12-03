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
/// Local summon previews laid out like the Live tab: card rows in the shared Shows sidebar
/// list, and a click opens a live-select-style modal with 1/10 pull, an Intro toggle, the
/// chosen character slots and Play. Viewer layout dimensions only; no game-authored values.
/// </summary>
public sealed class GachaReplayPanel : MonoBehaviour
{
    sealed class Tile
    {
        public GachaReplayEntry Entry;
        public IEnumerable<GachaReplayEntry> Group;
        public UmaUIContainer Container;
    }
    UmaViewerUI ui;
    Text textTemplate;
    Image surfaceTemplate;
    readonly List<Tile> cardTiles = new List<Tile>();
    readonly GachaReplayLineup lineup = new GachaReplayLineup();
    readonly List<UmaUIContainer> slotTiles = new List<UmaUIContainer>();
    IReadOnlyList<GachaReplayEntry> catalog = Array.Empty<GachaReplayEntry>();
    IReadOnlyList<IGrouping<int, GachaReplayEntry>> groups = Array.Empty<IGrouping<int, GachaReplayEntry>>();
    InputField cardSearch;
    Text summary, modalSelection, drawCountText, introText, modalStatus;
    RectTransform modal, modalBackdrop;
    Button modalPlay, modalClose, modalDrawMode, modalIntro, modalClear;
    GachaReplayEntry selected;
    GachaReplaySession ownedSession, loadingSession;
    GachaReplayHud hud;
    Coroutine populateRoutine, loadRoutine;
    bool initialized, catalogPopulated, catalogLoading, replayLoading;
    bool tenMode, includeIntroduction = true;
    int browsedCharaId, activeSlot, loadGeneration;
    float preferredSpeed = 1f, nextStatusUpdate, loadStartedAt;
    string catalogMessage = "", actionError = "", replayError = "";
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
        // The Canvas/UI root is required by the visibility lease at bind time, not here: synthetic
        // test fixtures build a bare canvas, and a missing root must not disable the whole selector.
        if (!cardTemplate || !cardTemplate.Button || !cardTemplate.Image || !textTemplate || !textTemplate.font
            || !surfaceTemplate || !ui.canvasScaler)
        { Debug.LogError("[GachaReplay] Existing live-card prefab, opaque selector surface and viewer canvas are required."); return; }
        hud = GachaReplayHud.Create(ui, ReturnFromReplay);
        // The scene's Gacha List is already the same 400px sidebar scroll as Live List; it stays
        // exactly as authored and this component only fills its Content with card rows.
        BuildSidebar();
        BuildModal();
        initialized = true;
        UpdateLayout();
        RefreshSession();
        if (isActiveAndEnabled) RefreshCatalog();
    }
    void OnEnable()
    {
        if (!initialized) return;
        // HUD return must not rebuild cards or lose focus. Retry an interrupted first population;
        // later catalog changes use the explicit Refresh button.
        if (!catalogPopulated) RefreshCatalog();
        else { RebindIcons(); RefreshSession(); }
    }
    void OnDisable()
    {
        if (populateRoutine != null) StopCoroutine(populateRoutine);
        populateRoutine = null;
        catalogLoading = false;
        // The independent session and its load must survive hiding this panel.
    }
    void OnDestroy()
    {
        InvokeSafely(CancelLoading);
        if (hud) { hud.ReturnToViewer(true); DestroyOwned(hud.gameObject); }
        if (ownedSession) { ownedSession.Stop(); DestroyOwned(ownedSession.gameObject); }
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
        // Dock a search input above the list exactly like InitializeCharacterSearch does for the
        // character tab; the scene-authored scroll, viewport, content and scrollbar are untouched.
        var list = (RectTransform)transform;
        // A missing scene Content is expected in synthetic fixtures; BuildSidebarRows reports it
        // only when rows are actually requested, so Initialize never spams an error here.
        var searchRect = Rect("Card search", list.parent);
        cardSearch = searchRect.gameObject.AddComponent<InputField>();
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white, surfaceTemplate);
        cardSearch.targetGraphic = searchImage;
        var text = Label("Text", searchRect, "", 15);
        text.alignment = TextAnchor.MiddleLeft;
        Stretch(text.rectTransform, 8, 2, 8, 2);
        cardSearch.textComponent = text;
        var placeholder = Label("Placeholder", searchRect, "Find character: name, ID, card title or card ID", 13);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        cardSearch.placeholder = placeholder;
        searchRect.localScale = list.localScale;
        searchRect.anchorMin = new Vector2(list.anchorMin.x, list.anchorMax.y);
        searchRect.anchorMax = list.anchorMax;
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(list.offsetMin.x, list.offsetMax.y - 30);
        searchRect.offsetMax = list.offsetMax;
        list.offsetMax -= new Vector2(0, 30);
        cardSearch.onValueChanged.AddListener(_ => { ApplySearch(); RefreshSession(); });

        // Status row sits between the search and the (already shrunk) list top; reserve 22 more px.
        var listTop = list.offsetMax.y;               // after the search shrink
        list.offsetMax -= new Vector2(0, 22);         // reserve the status row
        var statusRect = Rect("Card status", list.parent);
        summary = Label("Label", statusRect, "Waiting for character data...", 13);
        statusRect.anchorMin = new Vector2(list.anchorMin.x, 1);
        statusRect.anchorMax = new Vector2(list.anchorMax.x, 1);
        statusRect.pivot = new Vector2(0.5f, 1);
        statusRect.offsetMin = new Vector2(list.offsetMin.x, listTop - 22);
        statusRect.offsetMax = new Vector2(list.offsetMax.x - 66, listTop);
        var refresh = Button("Refresh", statusRect.parent, RefreshCatalog);
        ((RectTransform)refresh.transform).anchorMin = Vector2.one;
        ((RectTransform)refresh.transform).anchorMax = Vector2.one;
        ((RectTransform)refresh.transform).pivot = Vector2.one;
        ((RectTransform)refresh.transform).sizeDelta = new Vector2(62, 22);
        ((RectTransform)refresh.transform).anchoredPosition = new Vector2(-4, -listTop);

    }

    void BuildModal()
    {
        // A stripped copy of the scene's live-select modal (CharaSelect): dimmed backdrop, title
        // bar, cancel button, info text, slot grid, draw-count row, Intro toggle and Play. No Load
        // Stage, Record, ControlMode, or live-mode dropdown: those are live-only authored behaviours.
        var backdrop = Rect("Gacha select backdrop", ui.canvasScaler.transform);
        Stretch(backdrop);
        var backdropImage = backdrop.gameObject.AddComponent<Image>();
        backdropImage.color = new Color(0, 0, 0, 0.55f);
        var backdropButton = backdrop.gameObject.AddComponent<Button>();
        backdropButton.targetGraphic = backdropImage;
        backdropButton.transition = Selectable.Transition.None;
        backdropButton.onClick.AddListener(() => InvokeSafely(CloseModal));
        modalBackdrop = backdrop;
        backdrop.gameObject.SetActive(false);

        var modalRect = Rect("Gacha select", ui.canvasScaler.transform);
        modal = modalRect;
        modalRect.gameObject.SetActive(false);
        var modalImage = modalRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(modalImage, surfaceTemplate);
        modalRect.sizeDelta = new Vector2(780, 560);
        modalRect.anchoredPosition = Vector2.zero;

        var titleBg = Rect("Title_BG", modalRect);
        GachaViewerTheme.Apply(titleBg.gameObject.AddComponent<Image>(), GachaViewerTheme.PanelSprite, 1, Color.white, surfaceTemplate);
        Top(titleBg, 0, 50, 0, 0);
        var title = Label("Title", titleBg, "Character Summon Select", 25);
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        Stretch(title.rectTransform);

        modalClose = Button("Close", modalRect, () => CloseModal());
        var closeRect = (RectTransform)modalClose.transform;
        closeRect.anchorMin = new Vector2(1, 1); closeRect.anchorMax = new Vector2(1, 1);
        closeRect.pivot = new Vector2(1, 1);
        closeRect.sizeDelta = new Vector2(44, 44);
        closeRect.anchoredPosition = new Vector2(-4, -4);
        var closeLabel = modalClose.GetComponentInChildren<Text>();
        if (closeLabel) closeLabel.text = "X";

        modalSelection = Label("Modal selection", modalRect, "", 24);
        modalSelection.color = GachaViewerTheme.PanelText;
        modalSelection.alignment = TextAnchor.UpperLeft;
        modalSelection.rectTransform.anchorMin = new Vector2(0, 1); modalSelection.rectTransform.anchorMax = new Vector2(1, 1);
        modalSelection.rectTransform.pivot = new Vector2(0.5f, 1);
        modalSelection.rectTransform.offsetMin = new Vector2(16, -168);
        modalSelection.rectTransform.offsetMax = new Vector2(-60, -58);

        var slots = Rect("Slots", modalRect);
        Top(slots, 172, 220, 10, 10);
        var slotGrid = Grid(slots);
        slotGrid.cellSize = new Vector2(105, 100);
        slotGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        slotGrid.constraintCount = 5;
        for (int i = 0; i < GachaReplayLineup.SlotCount; i++)
        {
            int slot = i;
            slotTiles.Add(CloneTile(slotGrid.transform, "", ui.CharaIconDefault, () =>
            {
                activeSlot = slot;
                RefreshSession();
            }));
        }

        var options = Rect("Options", modalRect);
        Top(options, 402, 36, 10, 10);
        var optionRow = options.gameObject.AddComponent<HorizontalLayoutGroup>();
        optionRow.spacing = 8; optionRow.childControlWidth = optionRow.childControlHeight = true;
        optionRow.childForceExpandWidth = optionRow.childForceExpandHeight = true;
        modalDrawMode = Button("Draws: 1", options, () => { tenMode = !tenMode; activeSlot = 0; UpdateLayout(); RefreshSession(); });
        drawCountText = modalDrawMode.GetComponentInChildren<Text>();
        modalIntro = Button("Intro: On", options, () => { includeIntroduction = !includeIntroduction; RefreshSession(); });
        introText = modalIntro.GetComponentInChildren<Text>();
        modalClear = Button("Clear slot", options, () => { lineup.SetSlot(activeSlot, null); RefreshSession(); });

        var modalStatusRect = Rect("Modal status", modalRect);
        Top(modalStatusRect, 444, 26, 10, 10);
        modalStatus = Label("Label", modalStatusRect, "", 14);
        modalStatus.color = GachaViewerTheme.PanelText;

        modalPlay = Button("Play", modalRect, PlaySelected);
        var modalPlayRect = (RectTransform)modalPlay.transform;
        modalPlayRect.anchorMin = new Vector2(0.5f, 0); modalPlayRect.anchorMax = new Vector2(0.5f, 0);
        modalPlayRect.pivot = new Vector2(0.5f, 0.5f);
        modalPlayRect.sizeDelta = new Vector2(250, 50);
        modalPlayRect.anchoredPosition = new Vector2(0, 34);
        var modalPlayLabel = modalPlay.GetComponentInChildren<Text>();
        if (modalPlayLabel) { modalPlayLabel.fontSize = 25; modalPlayLabel.color = Color.white; }
    }

    public void OpenModal(GachaReplayEntry entry)
    {
        if (entry != null)
        {
            selected = entry;
            browsedCharaId = entry.CharaId;
            ChooseCard(entry);
        }
        if (modalBackdrop) modalBackdrop.gameObject.SetActive(true);
        if (modal) { modal.SetAsLastSibling(); modal.gameObject.SetActive(true); }
        RefreshSession();
    }
    void ChooseCard(GachaReplayEntry entry)
    {
        // A sidebar click fills the active slot exactly like the live-select grid. One-pull mode
        // keeps a single explicit choice; ten-pull advances to the next slot after each pick.
        if (entry == null || !entry.IsAvailable) return;
        if (!tenMode) { lineup.SetSlot(0, entry); selected = entry; return; }
        lineup.SetSlot(activeSlot, entry);
        if (activeSlot < GachaReplayLineup.SlotCount - 1) activeSlot++;
    }
    void CloseModal()
    {
        if (modal) modal.gameObject.SetActive(false);
        if (modalBackdrop) modalBackdrop.gameObject.SetActive(false);
        RefreshSession();
    }

    void UpdateSelectorBounds()
    {
        // The sidebar keeps the scene-authored Live List geometry; the settings sidebar already
        // reserves the right edge of the Shows panel, so no runtime inset is applied here.
    }

    void UpdateLayout()
    {
        UpdateSelectorBounds();
        if (drawCountText) drawCountText.text = "Draws: " + (tenMode ? "10" : "1");
        if (introText) introText.text = "Intro: " + (includeIntroduction ? "On" : "Off");
    }

    public void RefreshCatalog()
    {
        if (!initialized || !isActiveAndEnabled) return;
        if (populateRoutine != null) StopCoroutine(populateRoutine);
        populateRoutine = StartCoroutine(Populate());
    }
    IEnumerator Populate()
    {
        catalogPopulated = false;
        catalogLoading = true;
        catalogMessage = "Waiting for character data and the asset index...";
        if (summary) summary.text = catalogMessage;
        yield return null;
        var main = UmaViewerMain.Instance;
        while (!main || main.AbList == null || main.AbList.Count == 0 || main.Characters == null || main.Characters.Count == 0)
        { yield return null; main = UmaViewerMain.Instance; }
        // Main.Start loads character data before cached costume icons. Wait for that published
        // list when icons exist; an empty authored list must not block a usable local catalog.
        while (main.Costumes == null || (main.CostumeList != null && main.Costumes.Count < main.CostumeList.Count))
        { catalogMessage = "Waiting for cached outfit icons..."; if (summary) summary.text = catalogMessage; yield return null; }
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
            selected = catalog.FirstOrDefault(e => e.CardId == cardId) ?? catalog.FirstOrDefault(e => e.CharaId == browsedCharaId)
                ?? catalog.FirstOrDefault(e => e.IsAvailable) ?? catalog.FirstOrDefault();
            if (!groups.Any(g => g.Key == browsedCharaId)) browsedCharaId = selected?.CharaId ?? 0;
            lineup.Rebind(catalog);
            BuildSidebarRows();
            catalogMessage = catalog.Count == 0 ? "No character summon records found in master data." : "";
            catalogPopulated = true;
        }
        catalogLoading = false;
        populateRoutine = null;
        ApplySearch(); RefreshSession();
    }
    // Sidebar rows: one per character group in the scene's Gacha List content, same cloning
    // contract as the Live list rows. A missing scene Content leaves the catalog usable but empty.
    public void BuildSidebarRows()
    {
        ClearTiles(cardTiles);
        var content = ListScroll && ListScroll.content ? ListScroll.content : null;
        if (content == null) { catalogMessage = "Gacha List has no Content; rows cannot be shown."; return; }
        foreach (var group in groups)
        {
            var entry = group.First();
            int count = group.Count();
            var container = CloneTile(content, CharacterLabel(entry) + "\n" + count + (count == 1 ? " card" : " cards"),
                CharacterIcon(entry), () => OpenModal(entry), false);
            cardTiles.Add(new Tile { Entry = entry, Group = group, Container = container });
        }
    }

    Sprite OutfitIcon(GachaReplayEntry entry)
        => ResolveOutfitIcon(entry, UmaViewerMain.Instance ? UmaViewerMain.Instance.Costumes : null, ui.CostumeIconDefault);
    public static Sprite ResolveOutfitIcon(GachaReplayEntry entry, IEnumerable<CostumeEntry> costumes, Sprite fallback)
    {
        if (entry == null || costumes == null) return fallback;
        // Main.Start keeps the asset basename after "dress_": <dress_data.id>_<variant>_<sub>.
        // Compare its parsed numeric prefix to race_dress_id, never Contains or the raw string.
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
        // Also handle cache entries/icons arriving or being replaced after the initial population.
        // This only reads cached Sprite objects: no bundle loads and no normal-model callbacks.
        foreach (var tile in cardTiles) SetIcon(tile.Container, CharacterIcon(tile.Entry));
        foreach (var tile in slotTiles) SetIcon(tile, null);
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
        // Preserve card-ID discovery (e.g. selecting the matching alternate), but never let
        // discovery hide siblings or retain a selection excluded by the explicit outfit filter.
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
        if (tenMode ? !lineup.IsReady : selected == null || !selected.IsAvailable) return;
        // Factories supply the native default opener (Tazuna); the UI does not invent alternate openers.
        var request = tenMode ? lineup.CreateRequest(includeIntroduction) : GachaPreviewRequest.Single(selected, includeIntroduction);
        actionError = replayError = "";
        loadingSession = new GameObject("Character summon replay session").AddComponent<GachaReplaySession>();
        loadStartedAt = Time.unscaledTime;
        replayLoading = true;
        hud.SetReplacementPending(true);
        int generation = ++loadGeneration;
        // Independent HUD owns loading and transport even while Canvas/UI is inactive. Hosting
        // this coroutine on the session itself would strand it if an external caller stops it.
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
                // Failed replacement leaves the previously committed session and visibility lease
                // untouched. The session's own rollback restores its held predecessor.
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
            // Runtime failures release before the HUD's next Update. Preserve the message before
            // dropping ownership; Session deliberately excludes released sessions and cannot show it.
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
        if (modalPlay) modalPlay.interactable = !busy && !catalogLoading
            && (tenMode ? lineup.IsReady : selected != null && selected.IsAvailable);
        if (modalClear) modalClear.interactable = tenMode && lineup.Slots[activeSlot] != null;
        var shown = tenMode ? lineup.Slots[activeSlot] : selected;
        if (modalSelection)
        {
            modalSelection.text = shown == null ? (tenMode ? $"Slot {activeSlot + 1}: empty" : "Select a card.")
                : CharacterName(shown) + "\n" + CardLabel(shown) + (shown.IsAvailable ? "" : "\nUnavailable locally");
        }
        for (int i = 0; i < slotTiles.Count; i++)
        {
            var entry = tenMode ? lineup.Slots[i] : i == 0 ? selected : null;
            var tile = slotTiles[i];
            tile.Name = $"{i + 1}. " + (entry == null ? "Empty" : CharacterName(entry) + "\nCard " + entry.CardId);
            SetIcon(tile, entry == null ? null : OutfitIcon(entry));
            if (tile.ToggleImage) tile.ToggleImage.enabled = tenMode && i == activeSlot;
        }
        if (modalStatus)
        {
            string error = actionError.Length > 0 ? "UI error: " + actionError
                : replayError.Length > 0 ? "Replay error: " + replayError
                : session && !string.IsNullOrEmpty(session.Error) ? "Replay error: " + session.Error : "";
            modalStatus.text = error.Length > 0 ? error
                : tenMode ? $"Slot {activeSlot + 1}: choose a card. {lineup.FilledCount}/10 filled."
                : selected == null ? "Pick a card from the sidebar list."
                : selected.IsAvailable ? "Ready to play." : "This card is unavailable locally.";
        }
        if (session && !busy) preferredSpeed = session.Speed;
        UpdateSummary();
    }

    UmaUIContainer CloneTile(Transform parent, string name, Sprite icon, Action clicked, bool row = false)
    {
        var tile = Instantiate(ui.UmaContainerLivePrefab, parent).GetComponent<UmaUIContainer>();
        tile.Name = name;
        if (icon) { tile.Image.sprite = icon; tile.Image.enabled = icon; } else tile.Image.enabled = false;
        tile.Image.preserveAspect = true;
        tile.Text.supportRichText = false;
        tile.Text.horizontalOverflow = HorizontalWrapMode.Wrap;
        tile.Text.verticalOverflow = VerticalWrapMode.Truncate;
        tile.Text.resizeTextForBestFit = false; tile.Text.fontSize = 14; tile.Text.lineSpacing = 1;
        tile.Text.rectTransform.localScale = Vector3.one;
        tile.Text.alignment = row ? TextAnchor.MiddleLeft : TextAnchor.UpperCenter;
        tile.Image.rectTransform.localScale = Vector3.one;
        if (row)
        {
            var imageRect = tile.Image.rectTransform;
            imageRect.anchorMin = Vector2.zero; imageRect.anchorMax = new Vector2(0, 1);
            imageRect.offsetMin = new Vector2(6, 6); imageRect.offsetMax = new Vector2(62, -6);
            Stretch(tile.Text.rectTransform, 68, 4, 8, 4);
        }
        else
        {
            Stretch(tile.Image.rectTransform, 8, 8, 8, 46);
            var textRect = tile.Text.rectTransform;
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = new Vector2(1, 0);
            textRect.offsetMin = new Vector2(4, 4); textRect.offsetMax = new Vector2(-4, 40);
        }
        // The live card's decorative image has fixed 300px geometry. Stretch only this clone's
        // existing backing so it cannot spill beyond a responsive list row or slot card.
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
        GachaViewerTheme.Button(button, image, label, surfaceTemplate);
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
