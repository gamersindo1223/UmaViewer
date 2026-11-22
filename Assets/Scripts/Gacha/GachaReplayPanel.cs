using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Local summon previews; selector tiles and styling come from the existing viewer prefabs.
/// Layout dimensions and playback-control limits are viewer UI choices, not authored game data.</summary>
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
    Button buttonTemplate;
    readonly List<Tile> characterTiles = new List<Tile>(), outfitTiles = new List<Tile>();
    readonly GachaReplayLineup lineup = new GachaReplayLineup();
    readonly List<UmaUIContainer> slotTiles = new List<UmaUIContainer>();
    IReadOnlyList<GachaReplayEntry> catalog = Array.Empty<GachaReplayEntry>();
    IReadOnlyList<IGrouping<int, GachaReplayEntry>> groups = Array.Empty<IGrouping<int, GachaReplayEntry>>();
    ScrollRect pageScroll, characterScroll, outfitScroll, detailsScroll;
    RectTransform page, controls, lineupRoot, transport, settingsSidebar;
    readonly Vector3[] sidebarCorners = new Vector3[4];
    float rightInset;
    GridLayoutGroup characterGrid, outfitGrid, slotGrid;
    InputField search, outfitSearch;
    Text summary, outfitHeading, selection, currentReveal, details, speedText, lineupText;
    Button play, stop, singleButton, tenButton, introButton, fillButton, clearButton, diagnostics;
    Slider speedSlider;
    GachaReplayEntry selected;
    GachaReplaySession ownedSession, loadingSession;
    GachaReplayHud hud;
    Coroutine populateRoutine, loadRoutine;
    bool initialized, catalogPopulated, catalogLoading, replayLoading, tenMode, diagnosticsExpanded, includeIntroduction = true;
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
        if (!cardTemplate || !cardTemplate.Button || !cardTemplate.Image || !textTemplate || !textTemplate.font
            || !surfaceTemplate || !ui.canvasScaler || !ui.canvasScaler.transform.Find("UI"))
        { Debug.LogError("[GachaReplay] Existing live-card prefab, opaque selector surface and viewer canvas are required."); return; }
        buttonTemplate = cardTemplate.Button;
        hud = GachaReplayHud.Create(ui, ReturnFromReplay);
        var oldScroll = GetComponent<ScrollRect>();
        if (oldScroll)
        {
            oldScroll.enabled = false;
            if (oldScroll.viewport) oldScroll.viewport.gameObject.SetActive(false);
            if (oldScroll.verticalScrollbar) oldScroll.verticalScrollbar.gameObject.SetActive(false);
            if (oldScroll.horizontalScrollbar) oldScroll.horizontalScrollbar.gameObject.SetActive(false);
        }
        // Version2 Shows fills Panels, but its visible Settings sibling reserves the right edge.
        // LiveSelectPannel is a separate centered modal, not this selector's width contract.
        var host = (RectTransform)transform;
        host.anchorMax = new Vector2(1, host.anchorMax.y);
        rightInset = Mathf.Max(0, host.offsetMin.x);
        settingsSidebar = ui.canvasScaler.transform.Find("UI/Panels/Settings") as RectTransform;
        host.offsetMax = new Vector2(-rightInset, host.offsetMax.y);
        BuildUI();
        initialized = true;
        UpdateLayout();
        RefreshSession();
        if (isActiveAndEnabled) RefreshCatalog();
    }
    void OnEnable()
    {
        if (!initialized) return;
        // HUD return must not rebuild/destroy cards, reset outfit scroll or lose focus. Retry an
        // interrupted first population; later catalog changes use the explicit Refresh button.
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
        if (hud) { hud.ReturnToViewer(true); Destroy(hud.gameObject); }
        if (ownedSession) { ownedSession.Stop(); Destroy(ownedSession.gameObject); }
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

    void BuildUI()
    {
        // Version2 LiveSelectPannel supplies its opaque sliced surface, unlike the transparent
        // generic character row. Reuse the Image properties without changing the source prefab.
        var backing = Image(Rect("Replay backing", transform), surfaceTemplate.color, surfaceTemplate);
        Stretch(backing.rectTransform);
        pageScroll = MakeScroll("Replay UI", transform, false);
        Stretch((RectTransform)pageScroll.transform, 8, 8, 8, 8);
        page = pageScroll.content;
        Top(Label("Title", page, "Character summon preview", 20).rectTransform, 0, 28);
        var searchRect = Rect("Search", page);
        Top(searchRect, 30, 30, 0, 78);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = Image(searchRect, surfaceTemplate.color, surfaceTemplate);
        search.textComponent = Label("Text", searchRect, "", 15);
        Stretch(search.textComponent.rectTransform, 8, 2, 8, 2);
        search.textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
        var placeholder = Label("Placeholder", searchRect, "Find character: name, ID, card title or card ID", 13);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ => { ApplySearch(true); RefreshSession(); });
        var refresh = (RectTransform)Button("Refresh", page, RefreshCatalog).transform;
        Top(refresh, 30, 30);
        refresh.anchorMin = Vector2.one;
        refresh.offsetMin = new Vector2(-72, -60);
        summary = Label("Catalog status", page, "Waiting for character data...", 13);
        Top(summary.rectTransform, 64, 22);
        var mode = ButtonBar("Preview mode", page);
        Top(mode, 90, 30);
        singleButton = Button("1 draw", mode, () => { tenMode = false; UpdateLayout(); });
        tenButton = Button("10 draws", mode, () => { tenMode = true; UpdateLayout(); });
        introButton = Button("Intro: On", mode, () => includeIntroduction = !includeIntroduction);
        var headings = Rect("Selector headings", page);
        Top(headings, 126, 22);
        var left = Label("Characters", headings, "Characters", 15).rectTransform;
        Stretch(left); left.anchorMax = new Vector2(0.42f, 1);
        outfitHeading = Label("Outfits", headings, "Outfits / cards", 15);
        var right = outfitHeading.rectTransform;
        Stretch(right); right.anchorMin = new Vector2(0.42f, 0); right.offsetMin = new Vector2(4, 0);
        // Separate explicit outfit filtering from character discovery. Reuse this panel's input
        // surface and typography; the clone must not retain the discovery change callback.
        outfitSearch = Instantiate(search, page);
        outfitSearch.name = "Outfit filter";
        outfitSearch.onValueChanged = new InputField.OnChangeEvent();
        outfitSearch.onValueChanged.AddListener(_ => { ApplySearch(); RefreshSession(); });
        ((Text)outfitSearch.placeholder).text = "Filter this character's outfits...";
        Top((RectTransform)outfitSearch.transform, 150, 30, 4);
        ((RectTransform)outfitSearch.transform).anchorMin = new Vector2(0.42f, 1);
        characterScroll = MakeScroll("Characters", page);
        outfitScroll = MakeScroll("Outfits", page);
        characterGrid = Grid(characterScroll.content);
        outfitGrid = Grid(outfitScroll.content);
        controls = Rect("Session controls", page);
        selection = Label("Selected outfit", controls, "Select an outfit.", 13);
        Top(selection.rectTransform, 0, 44);
        lineupRoot = Rect("Explicit ten-slot lineup", controls);
        lineupText = Label("Slot instructions", lineupRoot, "", 13);
        Top(lineupText.rectTransform, 0, 36);
        slotGrid = Grid(Rect("Slots", lineupRoot));
        for (int i = 0; i < GachaReplayLineup.SlotCount; i++)
        {
            int slot = i;
            slotTiles.Add(CloneTile(slotGrid.transform, "", ui.CharaIconDefault, () =>
            {
                activeSlot = slot;
                var entry = lineup.Slots[slot];
                if (entry != null)
                {
                    // Explicit slot navigation reveals its card instead of retaining a hidden selection.
                    search.SetTextWithoutNotify("");
                    outfitSearch.SetTextWithoutNotify("");
                    selected = entry; browsedCharaId = entry.CharaId; BuildOutfits(); ApplySearch();
                }
            }));
        }
        var lineupButtons = ButtonBar("Lineup edits", lineupRoot);
        fillButton = Button("Fill selected", lineupButtons, () => lineup.FillSelected(selected));
        clearButton = Button("Clear slot", lineupButtons, () => lineup.SetSlot(activeSlot, null));
        currentReveal = Label("Current reveal", controls, "Stopped.", 13);
        transport = ButtonBar("Transport", controls);
        play = Button("Play", transport, PlaySelected);
        stop = Button("Cancel loading", transport, CancelLoading);
        speedText = Label("Speed", controls, "", 13);
        speedSlider = Slider("Playback speed", controls, 0.25f, 2f);
        speedSlider.SetValueWithoutNotify(preferredSpeed);
        speedSlider.onValueChanged.AddListener(speed => InvokeSafely(() =>
        { preferredSpeed = speed; var s = Session; if (s && !Busy(s)) s.SetSpeed(speed); }));
        diagnostics = Button("Show diagnostics", controls, () => { diagnosticsExpanded = !diagnosticsExpanded; UpdateLayout(); });
        detailsScroll = MakeScroll("Diagnostics", controls);
        var layout = detailsScroll.content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        details = Label("Details", detailsScroll.content, "", 13);
    }

    void UpdateSelectorBounds()
    {
        var host = (RectTransform)transform;
        var parent = host.parent as RectTransform;
        float inset = rightInset;
        if (parent && settingsSidebar && settingsSidebar.gameObject.activeInHierarchy)
        {
            settingsSidebar.GetWorldCorners(sidebarCorners);
            float left = float.PositiveInfinity;
            foreach (var corner in sidebarCorners) left = Mathf.Min(left, parent.InverseTransformPoint(corner).x);
            inset = Mathf.Max(inset, parent.rect.xMax - left);
        }
        var offset = host.offsetMax;
        if (!Mathf.Approximately(offset.x, -inset)) host.offsetMax = new Vector2(-inset, offset.y);
    }

    void UpdateLayout()
    {
        UpdateSelectorBounds();
        // Two flexible prefab-based columns even at 400px. A page scroll keeps transport reachable
        // when ten explicit slots cannot fit vertically; no PageManager.ShowCount dependency.
        // A readable single-column character list plus responsive outfit cards. All instances
        // use UmaContainerLivePrefab; these dimensions are viewer layout, not game content.
        FitGrid(characterGrid, characterScroll.viewport.rect.width, 220, 68, 1);
        FitGrid(outfitGrid, outfitScroll.viewport.rect.width, 168, 202);
        FitGrid(slotGrid, page.rect.width, 132, 152, 5);
        float slotHeight = Mathf.Ceil((float)GachaReplayLineup.SlotCount / slotGrid.constraintCount)
            * (slotGrid.cellSize.y + slotGrid.spacing.y) - slotGrid.spacing.y;
        float lineupHeight = tenMode ? slotHeight + 80 : 0;
        float controlHeight = 200 + lineupHeight + (diagnosticsExpanded ? 108 : 0);
        float height = Mathf.Max(182 + 248 + controlHeight, pageScroll.viewport.rect.height);
        if (Mathf.Abs(page.rect.height - height) > 0.5f) page.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        Stretch((RectTransform)characterScroll.transform, 0, 150, 4, controlHeight + 8);
        ((RectTransform)characterScroll.transform).anchorMax = new Vector2(0.42f, 1);
        Stretch((RectTransform)outfitScroll.transform, 4, 184, 0, controlHeight + 8);
        ((RectTransform)outfitScroll.transform).anchorMin = new Vector2(0.42f, 0);
        controls.anchorMin = Vector2.zero; controls.anchorMax = new Vector2(1, 0);
        controls.offsetMin = Vector2.zero; controls.offsetMax = new Vector2(0, controlHeight);
        lineupRoot.gameObject.SetActive(tenMode);
        Top(lineupRoot, 46, lineupHeight);
        Top((RectTransform)slotGrid.transform, 38, slotHeight);
        Top((RectTransform)fillButton.transform.parent, 42 + slotHeight, 30);
        float y = 48 + lineupHeight;
        Top(currentReveal.rectTransform, y, 34);
        Top(transport, y + 38, 30);
        Top(speedText.rectTransform, y + 76, 24);
        speedText.rectTransform.anchorMax = new Vector2(0, 1);
        speedText.rectTransform.offsetMax = new Vector2(96, -y - 76);
        Top((RectTransform)speedSlider.transform, y + 76, 24, 100);
        Top((RectTransform)diagnostics.transform, y + 108, 28);
        detailsScroll.gameObject.SetActive(diagnosticsExpanded);
        Top((RectTransform)detailsScroll.transform, y + 144, 100);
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
        summary.text = catalogMessage;
        yield return null;
        var main = UmaViewerMain.Instance;
        while (!main || main.AbList == null || main.AbList.Count == 0 || main.Characters == null || main.Characters.Count == 0)
        { yield return null; main = UmaViewerMain.Instance; }
        // Main.Start loads character data before cached costume icons. Wait for that published
        // list when icons exist; an empty authored list must not block a usable local catalog.
        while (main.Costumes == null || (main.CostumeList != null && main.Costumes.Count < main.CostumeList.Count))
        { catalogMessage = "Waiting for cached outfit icons..."; summary.text = catalogMessage; yield return null; }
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
            if (!groups.Any(g => g.Key == browsedCharaId))
            {
                browsedCharaId = selected?.CharaId ?? 0;
                outfitSearch.SetTextWithoutNotify("");
            }
            lineup.Rebind(catalog);
            ClearTiles(characterTiles);
            foreach (var group in groups)
            {
                var entry = group.First();
                var container = CloneTile(characterGrid.transform, CharacterLabel(entry) + "\n" + group.Count() + " cards", CharacterIcon(entry), () => BrowseCharacter(group), true);
                characterTiles.Add(new Tile { Entry = entry, Group = group, Container = container });
                if (characterTiles.Count % 16 == 0) yield return null;
            }
            BuildOutfits();
            catalogMessage = catalog.Count == 0 ? "No character summon records found in master data." : "";
            catalogPopulated = true;
        }
        catalogLoading = false;
        populateRoutine = null;
        ApplySearch(); RefreshSession();
    }
    void BrowseCharacter(IEnumerable<GachaReplayEntry> group)
    {
        var entry = group.FirstOrDefault();
        if (entry == null) return;
        bool changed = browsedCharaId != entry.CharaId;
        if (changed) outfitSearch.SetTextWithoutNotify("");
        browsedCharaId = entry.CharaId;
        actionError = "";
        if (changed) BuildOutfits();
        ApplySearch(changed);
    }
    void BuildOutfits()
    {
        ClearTiles(outfitTiles);
        var group = groups.FirstOrDefault(g => g.Key == browsedCharaId);
        if (group == null) return;
        foreach (var entry in group)
        {
            var container = CloneTile(outfitGrid.transform,
                CardLabel(entry) + (entry.IsAvailable ? "" : "\nUnavailable locally"), OutfitIcon(entry), () =>
                {
                    selected = entry; actionError = "";
                    if (tenMode) lineup.SetSlot(activeSlot, entry);
                });
            container.Id = entry.CardId.ToString(); // Identity is always card_id, never costume_id.
            outfitTiles.Add(new Tile { Entry = entry, Container = container });
        }
        outfitScroll.verticalNormalizedPosition = 1;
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
        foreach (var tile in characterTiles) SetIcon(tile.Container, CharacterIcon(tile.Entry));
        foreach (var tile in outfitTiles) SetIcon(tile.Container, OutfitIcon(tile.Entry));
    }
    static void SetIcon(UmaUIContainer tile, Sprite icon)
    { tile.Image.sprite = icon; tile.Image.enabled = icon; }
    void ClearTiles(List<Tile> tiles)
    {
        foreach (var tile in tiles) { tile.Container.gameObject.SetActive(false); Destroy(tile.Container.gameObject); }
        tiles.Clear();
    }
    void ApplySearch(bool preferDiscoveryMatch = false)
    {
        string query = search.text.Trim();
        var previous = selected;
        // A title/card hit discovers its CHARACTER, not a restricted outfit set. Only the
        // explicit outfit input hides sibling cards. Neither query edits the lineup or plays.
        var matchingGroups = groups.Where(g => g.Any(e => Matches(e, query))).ToArray();
        var group = matchingGroups.FirstOrDefault(g => g.Key == browsedCharaId) ?? matchingGroups.FirstOrDefault();
        int nextCharaId = group?.Key ?? 0;
        bool changedCharacter = browsedCharaId != nextCharaId;
        if (changedCharacter)
        {
            browsedCharaId = nextCharaId;
            outfitSearch.SetTextWithoutNotify("");
            BuildOutfits();
        }
        string outfitQuery = outfitSearch.text.Trim();
        selected = group == null ? null : SelectForBrowsing(group, query, outfitQuery, selected,
            preferDiscoveryMatch || changedCharacter);
        if (selected != previous) { actionError = ""; outfitScroll.verticalNormalizedPosition = 1; }
        foreach (var tile in characterTiles) tile.Container.gameObject.SetActive(tile.Group.Any(e => Matches(e, query)));
        foreach (var tile in outfitTiles) tile.Container.gameObject.SetActive(Matches(tile.Entry, outfitQuery));
        int visibleOutfits = outfitTiles.Count(t => t.Container.gameObject.activeSelf);
        outfitHeading.text = $"Outfits / cards ({visibleOutfits}/{outfitTiles.Count})";
        outfitSearch.interactable = group != null;
        summary.text = catalogMessage.Length > 0 ? catalogMessage
            : $"{matchingGroups.Length}/{groups.Count} characters | {visibleOutfits}/{outfitTiles.Count} outfits | {catalog.Count(e => e.IsAvailable)}/{catalog.Count} local cards";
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
        if (replayLoading || catalogLoading || (tenMode ? !lineup.IsReady : selected == null || !selected.IsAvailable)) return;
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
                    if (previous && previous != session) Destroy(previous.gameObject);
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
                if (!bound && session) { session.Stop(); Destroy(session.gameObject); }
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
        if (pending) { pending.Stop(); Destroy(pending.gameObject); }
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
            if (session.IsReleased) Destroy(session.gameObject);
        }
        if (initialized) RefreshSession();
    }

    void RefreshSession()
    {
        if (!initialized) return;
        var session = Session;
        bool busy = Busy(session);
        play.interactable = !busy && !catalogLoading && (tenMode ? lineup.IsReady : selected != null && selected.IsAvailable);
        stop.interactable = replayLoading;
        singleButton.interactable = tenMode; tenButton.interactable = !tenMode;
        introButton.GetComponentInChildren<Text>().text = "Intro: " + (includeIntroduction ? "On" : "Off");
        fillButton.interactable = !catalogLoading && selected != null && selected.IsAvailable;
        clearButton.interactable = lineup.Slots[activeSlot] != null;
        selection.text = selected == null ? "Select an outfit."
            : "Selected: " + CharacterName(selected) + " / " + CardLabel(selected) + (selected.IsAvailable ? "" : " | Unavailable locally");
        lineupText.text = $"Slot {activeSlot + 1} selected: choose an outfit to replace it.\n{lineup.FilledCount}/10 filled; all ten must be locally available.";
        for (int i = 0; i < slotTiles.Count; i++)
        {
            var entry = lineup.Slots[i]; var tile = slotTiles[i];
            tile.Name = $"{i + 1}. " + (entry == null ? "Empty - choose outfit" : CharacterName(entry) + "\nCard " + entry.CardId);
            SetIcon(tile, entry == null ? ui.CostumeIconDefault : OutfitIcon(entry));
            if (tile.ToggleImage) tile.ToggleImage.enabled = i == activeSlot;
        }
        foreach (var tile in characterTiles) if (tile.Container.ToggleImage) tile.Container.ToggleImage.enabled = tile.Entry.CharaId == browsedCharaId;
        foreach (var tile in outfitTiles) if (tile.Container.ToggleImage) tile.Container.ToggleImage.enabled = tile.Entry == selected;
        string state = busy ? $"Loading... {Time.unscaledTime - loadStartedAt:0.0}s" : !session ? "Stopped."
            : session.IsWaitingForPresentation ? "Finishing comment animation." : session.IsWaitingForVoice ? "Waiting for voice to finish." : session.IsWaiting ? "Waiting for Continue." : session.IsComplete ? "Complete." : session.IsPlaying ? "Playing." : "Paused.";
        currentReveal.text = actionError.Length > 0 ? "UI error: " + actionError
            : replayError.Length > 0 ? "Replay error: " + replayError
            : session && !string.IsNullOrEmpty(session.Error) ? "Replay error: " + session.Error
            : state + (session && session.Entry != null ? $" Result {session.ResultIndex + 1}/{session.Request?.DrawCount ?? 1}: "
                + CharacterName(session.Entry) + " / " + (session.Entry.TitleName ?? session.Entry.DisplayName) : "");
        speedSlider.interactable = !busy;
        if (session && !busy) preferredSpeed = session.Speed;
        speedSlider.SetValueWithoutNotify(preferredSpeed);
        speedText.text = $"Speed: {preferredSpeed:0.00}x";
        diagnostics.GetComponentInChildren<Text>().text = diagnosticsExpanded ? "Hide diagnostics" : "Show diagnostics";
        if (!diagnosticsExpanded) return;
        var status = new StringBuilder(currentReveal.text).AppendLine();
        if (catalogMessage.Length > 0) status.AppendLine(catalogMessage);
        if (session)
        {
            status.AppendLine("Current cut: " + session.CurrentCutName);
            if (session.Entry != null) status.AppendLine("Current card: " + session.Entry.CardId);
            if (session.Warnings != null) foreach (string warning in session.Warnings) status.AppendLine("Warning: " + warning);
        }
        if (selected != null)
        {
            status.AppendLine($"Selected card {selected.CardId}, {selected.Rarity} star, costume {selected.CostumeId ?? "unresolved"}.");
            foreach (string error in selected.AvailabilityErrors) status.AppendLine("Unavailable: " + error);
        }
        if (tenMode) for (int i = 0; i < lineup.Slots.Count; i++)
            status.AppendLine($"Slot {i + 1}: " + (lineup.Slots[i] == null ? "empty" : CardLabel(lineup.Slots[i]) + (lineup.Slots[i].IsAvailable ? "" : " (unavailable)")));
        details.text = status.ToString();
    }

    UmaUIContainer CloneTile(Transform parent, string name, Sprite icon, Action clicked, bool row = false)
    {
        var tile = Instantiate(ui.UmaContainerLivePrefab, parent).GetComponent<UmaUIContainer>();
        tile.Name = name;
        SetIcon(tile, icon);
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
            Stretch(tile.Image.rectTransform, 8, 8, 8, 72);
            var textRect = tile.Text.rectTransform;
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = new Vector2(1, 0);
            textRect.offsetMin = new Vector2(6, 6); textRect.offsetMax = new Vector2(-6, 66);
        }
        // The live card's decorative image has fixed 300px geometry. Stretch only this clone's
        // existing backing so it cannot spill beyond a responsive list row or outfit card.
        var background = tile.transform.Find("Image_BG") as RectTransform;
        if (background) Stretch(background, 2, 2, 2, 2);
        if (tile.ToggleImage) { tile.ToggleImage.enabled = false; tile.ToggleImage.raycastTarget = false; }
        tile.Button.onClick = new Button.ButtonClickedEvent();
        tile.Button.onClick.AddListener(() => { InvokeSafely(clicked); RefreshSession(); });
        return tile;
    }
    void InvokeSafely(Action action) { try { action(); } catch (Exception e) { actionError = e.Message; Debug.LogException(e); } }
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
    Image Image(RectTransform rect, Color color, Image template = null)
    {
        var image = rect.gameObject.AddComponent<Image>(); image.color = color;
        if (template)
        {
            image.sprite = template.sprite; image.type = template.type; image.material = template.material;
            image.pixelsPerUnitMultiplier = template.pixelsPerUnitMultiplier;
        }
        return image;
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
        var image = Image(rect, surfaceTemplate.color, surfaceTemplate);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image; button.colors = buttonTemplate.colors; button.transition = buttonTemplate.transition;
        button.spriteState = buttonTemplate.spriteState;
        var label = Label("Label", rect, name, 13); label.alignment = TextAnchor.MiddleCenter;
        Stretch(label.rectTransform, 2, 2, 2, 2);
        button.onClick.AddListener(() => { InvokeSafely(() => clicked()); RefreshSession(); });
        return button;
    }
    RectTransform ButtonBar(string name, Transform parent)
    {
        var rect = Rect(name, parent);
        var layout = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 4; layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true; return rect;
    }
    GridLayoutGroup Grid(RectTransform parent)
    {
        var grid = parent.gameObject.AddComponent<GridLayoutGroup>();
        grid.spacing = new Vector2(4, 4); grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 1;
        return grid;
    }
    static void FitGrid(GridLayoutGroup grid, float width, float minWidth, float height, int maxColumns = int.MaxValue)
    {
        int columns = Mathf.Clamp(Mathf.FloorToInt((width + grid.spacing.x) / (minWidth + grid.spacing.x)), 1, maxColumns);
        if (grid.constraintCount != columns) grid.constraintCount = columns;
        var cell = new Vector2(Mathf.Max(1, (width - (columns - 1) * grid.spacing.x) / columns), height);
        if (grid.cellSize != cell) grid.cellSize = cell;
    }
    Slider Slider(string name, Transform parent, float min, float max)
    {
        var rect = Rect(name, parent); Image(rect, Color.clear);
        var track = Rect("Track", rect); Stretch(track, 0, 8, 0, 8);
        Image(track, surfaceTemplate.color, surfaceTemplate).raycastTarget = false;
        var area = Rect("Handle area", rect); Stretch(area, 8, 0, 8, 0);
        var handle = Rect("Handle", area); handle.sizeDelta = new Vector2(14, 0);
        var image = Image(handle, textTemplate.color);
        var slider = rect.gameObject.AddComponent<Slider>(); slider.minValue = min; slider.maxValue = max;
        slider.handleRect = handle; slider.targetGraphic = image; slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
        return slider;
    }
    ScrollRect MakeScroll(string name, Transform parent, bool fitContent = true)
    {
        var rect = Rect(name, parent); Stretch(rect);
        var scroll = rect.gameObject.AddComponent<ScrollRect>();
        var viewport = Rect("Viewport", rect); Stretch(viewport, 0, 0, 12); Image(viewport, Color.clear);
        viewport.gameObject.AddComponent<RectMask2D>();
        var content = Rect("Content", viewport); content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1); content.sizeDelta = Vector2.zero;
        if (fitContent) content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var bar = Rect("Scrollbar", rect); Stretch(bar); bar.anchorMin = new Vector2(1, 0); bar.offsetMin = new Vector2(-8, 0);
        Image(bar, surfaceTemplate.color, surfaceTemplate);
        var handle = Rect("Handle", bar); Stretch(handle);
        var scrollbar = bar.gameObject.AddComponent<Scrollbar>(); scrollbar.handleRect = handle;
        scrollbar.targetGraphic = Image(handle, textTemplate.color); scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scroll.viewport = viewport; scroll.content = content; scroll.horizontal = false; scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 32;
        scroll.verticalScrollbar = scrollbar; scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        return scroll;
    }
}
