using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UmaViewerPanelStyle;

public sealed partial class CustomModelsPanel : MonoBehaviour
{
    const string Title = "Custom Models";
    const float RowHeight = 58;
    float Width => Mathf.Min(300, Mathf.Max(218, (((RectTransform)ui.canvasScaler.transform).rect.width - 820) / 2));
    const string FavoriteKey = "UmaViewer.FavoriteGame.";
    UmaViewerUI ui;
    Font font;
    ScrollRect games, characters;
    InputField gameSearch, characterSearch;
    RectTransform second, addPath;
    Text heading, message;
    Button all, favorites, backToIdols, cgssFace;
    bool favoritesOnly;
    string currentGame;
    readonly Dictionary<string, Source> sources = new Dictionary<string, Source>();
    readonly Dictionary<string, Texture> portraits = new Dictionary<string, Texture>();
    UmaViewerExternal.Cgss.Catalog cgssIcons;
    string currentVariants;

    [Serializable]
    sealed class Source
    {
        public string gameName, gamePath, tag, characterId, characterName;
        [NonSerialized] public string dressId, dressName;
        public string Game => $"[{tag}] {gameName}";
        public string Character => string.IsNullOrEmpty(characterId) || characterId == characterName ? characterName : $"[{characterId}] {characterName}";
        public string Outfit => dressId == null ? "Registered model" : $"[{dressId}] {dressName}";
        public string Label => $"[{tag}] {characterName}";
        static string Key(string id) => "UmaViewer.ModelSource." + id;
        public void Save(string id) => PlayerPrefs.SetString(Key(id), JsonUtility.ToJson(this));

        public static Source Read(OfflineSlot row)
        {
            row.Validate();
            var source = new Source();
            try
            {
#if UNITY_EDITOR
                // Workstation paths never go in Resources or player builds.
                var file = Path.Combine(Application.dataPath, "ExternalModels/Sources", row.model + ".json");
                if (File.Exists(file)) JsonUtility.FromJsonOverwrite(File.ReadAllText(file), source);
#endif
                var saved = PlayerPrefs.GetString(Key(row.model));
                if (!string.IsNullOrEmpty(saved)) JsonUtility.FromJsonOverwrite(saved, source);
            }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not read source details for " + row.model);
            }
            if (string.IsNullOrWhiteSpace(source.gameName)) source.gameName = row.rig == "cgss" ? "CGSS" : "Loose FBX / VRM";
            if (string.IsNullOrWhiteSpace(source.tag)) source.tag = row.rig == "cgss" ? "CGSS" : "Custom";
            if (string.IsNullOrWhiteSpace(source.characterId)) source.characterId = row.model;
            if (string.IsNullOrWhiteSpace(source.characterName)) source.characterName = row.model.Replace('_', ' ');
            return source;
        }
    }

    Source Details(OfflineSlot row)
    {
        if (!sources.TryGetValue(row.model, out var source)) sources[row.model] = source = Source.Read(row);
        return source;
    }

    public static CustomModelsPanel Attach(UmaViewerUI owner)
    {
        if (owner.CustomModels) return owner.CustomModels;
        var canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        var panels = canvas.Find("UI/Panels");
        var tabs = canvas.Find("UI/TopBar/Scroll View/Viewport/Content");
        if (!tabs || !panels) return null;
        var root = CreateRect(Title, panels);
        root.gameObject.SetActive(false);
        root.SetSiblingIndex(owner.LiveSelectPannel.transform.GetSiblingIndex());
        Stretch(root, 0, TopBarHeight);
        root.anchorMax = new Vector2(0, 1);

        var panel = root.gameObject.AddComponent<CustomModelsPanel>();
        panel.ui = owner;
        root.offsetMax = new Vector2(panel.Width * 2, -TopBarHeight);
        panel.font = ResolveFont(owner);
        panel.AttachGameData(panels);
        owner.TogglablePanels.Add(root.gameObject);
        JukeboxPanel.InjectTab(owner, tabs, root.gameObject, Title, "Characters");
        var tab = tabs.Find(Title);
        var label = tab.GetComponentInChildren<TMP_Text>(true);
        label.enableWordWrapping = false;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        var button = tab.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(panel.Open);
        owner.LiveSelectPannel.transform.Find("CancelButtton").GetComponent<Button>().onClick.AddListener(() => panel.SetLive(null));
        return panel;
    }

    static void Place(Component item, float x, float top, float width, float height)
    {
        var rect = (RectTransform)item.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -top);
        rect.sizeDelta = new Vector2(width, height);
    }

    Text Caption(string id, Transform parent, string value, int size = 15)
    {
        var text = CreateLabel(id, parent, value, font, size, TextAnchor.MiddleLeft, TextPrimary);
        text.supportRichText = false;
        text.resizeTextForBestFit = true;
        text.resizeTextMaxSize = size;
        text.fontStyle = FontStyle.Bold;
        return text;
    }

    void Open()
    {
        if (!gameObject.activeSelf) ui.ToggleUIPanel(gameObject);
        else if (addPath) addPath.gameObject.SetActive(false);
        if (Assigning) ShowSlots(true);
        gameSearch.Select();
    }

    void OnEnable()
    {
        if (!games) Build();
        DiscoverConfiguredGames();
        if (Assigning) { ShowSlots(true); RefreshSlots(); }
        ShowGames();
    }

    void OnDisable()
    {
        ShowSlots(false);
        Unload();
        if (addPath) addPath.gameObject.SetActive(false);
        pendingPortraits.Clear();
        foreach (var texture in portraits.Values) if (texture) Destroy(texture);
        portraits.Clear();
    }

    void Build()
    {
        JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(PathsKey, "{}"), paths);
        var bar = CreateRect("Type", transform);
        Place(bar, 0, 0, 2 * Width, 44);
        ApplyListSurface(bar.gameObject.AddComponent<Image>());
        all = CreateTabButton("All Games", bar, "All Games", font, () => FilterGames(false), true, 19);
        favorites = CreateTabButton("Favorites", bar, "Favorites", font, () => FilterGames(true), false, 19);
        var unload = CreateActionButton("Unload", bar, "Unload", font, Unload, 19);
        var add = CreateActionButton("Add Path", bar, "+ Add Path", font, EditSource, 19);
        float cell = Width / 2;
        Place(all, 2, 1, cell - 3, 42);
        Place(favorites, cell + 1, 1, cell - 2, 42);
        Place(unload, Width + 1, 1, cell - 2, 42);
        Place(add, Width + cell + 1, 1, cell - 3, 42);
        var first = Column("Games", 0);
        second = Column("Characters", Width);
        heading = Caption("Heading", second, "", 20);
        backToIdols = CreateActionButton("BackToIdols", second, "Back", font, () => SelectGame(currentGame), 16);
        Place(backToIdols, 3, 1, 62, 40);
        Place(CreateActionButton("Close", second, "\u00d7", font, CloseCharacters, 21), Width - 42, 1, 40, 40);
        games = List(first, "Game Name...", 0, out gameSearch);
        characters = List(second, "Name / ID...", 44, out characterSearch);
        cgssFace = CreateActionButton("CgssFaceSync", second, "", font, () =>
        {
            OfflineLiveVisual.CgssFaceSync = !OfflineLiveVisual.CgssFaceSync;
            UpdateCgssFace();
        }, 16);
        Place(cgssFace, 3, 90, Width - 6, 40);
        message = Caption("Status", transform, "", 14);
        Place(message, 6, 94, Width - 12, 96);
        message.gameObject.SetActive(false);
        CloseCharacters();
    }

    RectTransform Column(string name, float x)
    {
        var rect = CreateRect(name, transform);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.up;
        rect.offsetMin = new Vector2(x, 0);
        rect.offsetMax = new Vector2(x + Width, -44);
        ApplyListSurface(rect.gameObject.AddComponent<Image>());
        return rect;
    }

    ScrollRect List(RectTransform parent, string hint, int y, out InputField search)
    {
        search = CreateSearchInput(ui, parent, "Search", hint, font);
        Place(search, 3, y + 2, Width - 6, 42);
        search.textComponent.fontSize = 21;
        if (search.placeholder is Text placeholder)
        {
            placeholder.fontSize = 21;
            placeholder.fontStyle = FontStyle.Italic;
        }
        var content = CreateScrollView("List", parent, out var scroll, spacing: 0, padding: 0);
        Stretch((RectTransform)scroll.transform, 0, y + 46);
        var bar = Instantiate(ui.CharactersList.verticalScrollbar, scroll.transform, false);
        bar.gameObject.SetActive(true);
        bar.onValueChanged = new Scrollbar.ScrollEvent();
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        float width = ((RectTransform)bar.transform).rect.width;
        Stretch(scroll.viewport, 0, 0, width);
        search.onValueChanged.AddListener(value =>
        {
            foreach (Transform row in content) row.gameObject.SetActive(Matches(row, value));
            scroll.verticalNormalizedPosition = 1;
            if (scroll == games && currentGame != null && !Matches(games.content.Cast<Transform>().FirstOrDefault(t => t.name == currentGame), value))
                CloseCharacters();
        });
        return scroll;
    }

    static bool Matches(Transform row, string value)
    {
        if (!row) return false;
        var item = row.GetComponent<UmaUIContainer>();
        return (item.Name + " " + item.Id).IndexOf(value.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static void Clear(ScrollRect scroll)
    {
        for (int i = scroll.content.childCount - 1; i >= 0; --i)
        {
            var child = scroll.content.GetChild(i);
            child.gameObject.SetActive(false);
            child.SetParent(null, false);
            if (Application.isPlaying) Destroy(child.gameObject);
            else DestroyImmediate(child.gameObject);
        }
        scroll.StopMovement();
        scroll.content.anchoredPosition = Vector2.zero;
    }

    UmaUIContainer Strip(ScrollRect scroll, string id, string label, OfflineSlot sample, UnityEngine.Events.UnityAction clicked)
    {
        var row = Instantiate(ui.UmaContainerPrefab, scroll.content).GetComponent<UmaUIContainer>();
        row.name = id;
        row.Name = label;
        row.Id = "";
        row.Button.onClick = new Button.ButtonClickedEvent();
        if (clicked != null) row.Button.onClick.AddListener(clicked);
        row.ToggleImage.enabled = false;
        row.ToggleImage.raycastTarget = false;
        ((RectTransform)row.transform).sizeDelta = new Vector2(0, RowHeight);
        row.Text.fontStyle = FontStyle.Bold;
        row.Text.supportRichText = false;
        row.Text.alignment = TextAnchor.MiddleLeft;
        row.Text.horizontalOverflow = HorizontalWrapMode.Wrap;
        row.Text.fontSize = 20;
        row.Text.resizeTextForBestFit = true;
        row.Text.resizeTextMinSize = 13;
        row.Text.resizeTextMaxSize = 20;
        row.Text.rectTransform.pivot = new Vector2(.5f, .5f);
        Stretch(row.Text.rectTransform, scroll == games ? 38 : 9, 1, scroll == games ? 34 : 8, 1);
        Place(row.ToggleImage, 0, 0, 4, RowHeight);
        row.ToggleImage.sprite = null;
        row.ToggleImage.color = new Color(.24f, .61f, .09f);
        row.Image.enabled = false;
        if (sample != null && sample.loadLocal == null) Portrait(row, sample);
        else if (scroll == characters)
        {
            if (sample == null)
            {
                var initials = string.Concat(label.Substring(label.IndexOf(']') + 1).Trim().Split(' ')
                    .Where(s => s.Length > 0).Take(2).Select(s => char.ToUpperInvariant(s[0])));
                var badge = Caption("Initials", row.transform, initials, 20);
                badge.raycastTarget = false;
                badge.alignment = TextAnchor.MiddleCenter;
                Place(badge, 6, 3, 52, 52);
                row.Text.rectTransform.offsetMin = new Vector2(61, 1);
            }
            string path = sample == null ? Path.Combine(CharacterImport.Cache(currentGame.ToLowerInvariant()), "portraits",
                CharacterImport.ModelId(id.Substring("Import_".Length)) + ".rgba") : null;
            pendingPortraits.Add((row, sample, path, path != null && (portraits.ContainsKey(path) || File.Exists(path))));
        }
        return row;
    }

    readonly List<(UmaUIContainer row, OfflineSlot model, string path, bool cached)> pendingPortraits = new();
    const int PortraitSize = 128;

    System.Threading.CancellationTokenSource previewJob;
    float previewAfter;

    void LateUpdate()
    {
        if (!second || !second.gameObject.activeInHierarchy || !ui || ui.LiveTime) return;
        // Cached icons must not wait behind a multi-second model read or scroll inertia.
        bool idle = characters.velocity.sqrMagnitude <= 1;
        int next = -1;
        for (int i = 0; i < pendingPortraits.Count; i++)
        {
            var item = pendingPortraits[i];
            if (!item.row || !item.row.isActiveAndEnabled || item.row.Text.canvasRenderer.cull) continue;
            var rect = (RectTransform)item.row.transform;
            if (!characters.viewport.rect.Contains(characters.viewport.InverseTransformPoint(rect.TransformPoint(rect.rect.center)))) continue;
            if (item.cached && LoadPortrait(item.row, item.path))
            {
                pendingPortraits.RemoveAt(i--);
                continue;
            }
            if (!idle) continue;
            if (item.model == null)
            {
                if (next < 0) next = i;
                continue;
            }
            pendingPortraits.RemoveAt(i);
            Portrait(item.row, item.model);
            return;
        }
        if (next < 0 || importing != null || previewJob != null || Time.unscaledTime < previewAfter) return;
        var pending = pendingPortraits[next];
        if (!pending.cached && LoadPortrait(pending.row, pending.path)) { pendingPortraits.RemoveAt(next); return; }
        pendingPortraits.RemoveAt(next);
        string id = pending.row.name.Substring("Import_".Length);
        var entry = catalogOnly[currentGame].Find(e => e.id == id);
        if (entry.id != null) PreviewPackage(pending.row, currentGame.ToLowerInvariant(), id, entry.catalog, pending.path);
    }

    bool LoadPortrait(UmaUIContainer row, string path)
    {
        if (!portraits.TryGetValue(path, out var image))
        {
            byte[] bytes;
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists || file.Length != PortraitSize * PortraitSize * 4 || (file.Attributes & FileAttributes.ReparsePoint) != 0) return false;
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { return false; }
            if (bytes.Length != PortraitSize * PortraitSize * 4) return false;
            var saved = new Texture2D(PortraitSize, PortraitSize, TextureFormat.RGBA32, false);
            saved.LoadRawTextureData(bytes);
            saved.Apply(false, true);
            portraits[path] = image = saved;
        }
        row.transform.Find("Initials").gameObject.SetActive(false);
        ShowPortrait(row, image, false);
        return true;
    }

    async void PreviewPackage(UmaUIContainer row, string key, string id, string catalog, string path)
    {
        var request = previewJob = new System.Threading.CancellationTokenSource();
        string scratch = null;
        GameObject model = null;
        try
        {
            var tools = CharacterImport.Tools;
            string data = Config.Instance.external_game_datapath[key];
            scratch = Path.Combine(Path.GetDirectoryName(path), ".preview-" + Guid.NewGuid().ToString("N"));
            var folder = await System.Threading.Tasks.Task.Run(() => CharacterImport.Prepare(tools, scratch, key, data, catalog, id, request.Token));
            request.Token.ThrowIfCancellationRequested();
            if (!this || !row || !ui || ui.LiveTime) return;
            model = ExternalGmdl.Load(folder, key);
            var profile = new OfflineSlot();
            ExternalModelLibrary.Map(profile, model.transform, key);
            var target = RenderTexture.GetTemporary(PortraitSize, PortraitSize, 24, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            try
            {
                DrawPreview(model, profile.rotation, target);
                RenderTexture.active = target;
                var saved = new Texture2D(PortraitSize, PortraitSize, TextureFormat.RGBA32, false);
                portraits[path] = saved;
                saved.ReadPixels(new Rect(0, 0, PortraitSize, PortraitSize), 0, 0);
                var pixels = saved.GetRawTextureData();
                saved.Apply(false, true);
                LoadPortrait(row, path);
                string temporary = Path.Combine(scratch, "icon.rgba");
                File.WriteAllBytes(temporary, pixels);
                if (!File.Exists(path)) File.Move(temporary, path);
            }
            finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); }
        }
        catch (OperationCanceledException)
        {
            // A manual selection can preempt an icon without rebuilding this list.
            if (this && isActiveAndEnabled && row && row.transform.parent == characters.content && row.name == "Import_" + id)
                pendingPortraits.Add((row, null, path, false));
        }
        catch (Exception error)
        {
            if (!request.IsCancellationRequested && row) Debug.LogWarning($"Preview [{key}] {row.Name}: {error.Message}");
        }
        finally
        {
            if (model) ExternalGmdl.Release(model);
            if (scratch != null && Directory.Exists(scratch))
            {
                try { Directory.Delete(scratch, true); }
                catch (Exception error) { Debug.LogWarning("Preview cleanup: " + error.Message); }
            }
            previewJob = null;
            request.Dispose();
        }
    }

    void Portrait(UmaUIContainer row, OfflineSlot sample)
    {
        var source = Details(sample);
        bool icon = sample.loadLocal != null && IsCgss(source.tag);
        string key = icon ? "cgss:" + source.characterId : sample.model;
        bool release = sample.loadLocal != null && !templates.ContainsKey(sample.model);
        try
        {
            if (!portraits.TryGetValue(key, out var texture))
            {
                if (icon) texture = cgssIcons?.Portrait(source.characterId);
                if (!texture)
                {
                    var prefab = OfflineLiveVisual.LoadPrefab(sample);
                    OfflineLiveVisual.ValidatePrefab(prefab);
                    var target = new RenderTexture(256, 256, 24);
                    try { DrawPreview(prefab, sample.rotation, target); }
                    catch { Destroy(target); throw; }
                    texture = target;
                }
                portraits[key] = texture;
            }
            ShowPortrait(row, texture, sample.loadLocal == null);
        }
        catch (Exception error) { Debug.LogWarning($"Preview [{source.tag}] {source.characterName}: {error.Message}"); }
        finally { if (release) ReleaseTemplate(sample); }
    }

    static void ShowPortrait(UmaUIContainer row, Texture texture, bool banner)
    {
        var portrait = CreateRect("Portrait", row.Image.transform.parent);
        var image = portrait.gameObject.AddComponent<RawImage>();
        image.raycastTarget = false;
        image.texture = texture;
        if (banner)
        {
            Stretch(portrait);
            image.color = row.Image.color;
            image.uvRect = new Rect(.26f, .80f, .48f, .105f);
        }
        else
        {
            Place(portrait, 6, 3, 52, 52);
            row.Text.rectTransform.offsetMin = new Vector2(61, 1);
        }
    }

    void FilterGames(bool filter)
    {
        favoritesOnly = filter;
        SetTabState(all, !filter);
        SetTabState(favorites, filter);
        gameSearch.SetTextWithoutNotify("");
        CloseCharacters();
        ShowGames();
    }

    List<OfflineSlot> Models => OfflineLiveVisual.LocalCatalog().Models(Assigning ? live.MusicId : 0);

    void ShowGames()
    {
        Clear(games);
        var groups = Models.ToLookup(m => Details(m).tag, StringComparer.OrdinalIgnoreCase);
        var configured = Config.Instance.external_game_datapath.Where(p => !string.IsNullOrWhiteSpace(p.Value)).Select(p => p.Key.ToUpperInvariant());
        var tags = groups.Select(g => g.Key).Concat(paths.games.Select(g => g.tag)).Concat(configured)
            .Concat(catalogOnly.Keys.Select(k => k.ToUpperInvariant())).Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var tag in tags.OrderBy(t => t))
        {
            var group = groups[tag];
            var sample = group.FirstOrDefault();
            var source = paths.games.FirstOrDefault(g => string.Equals(g.tag, tag, StringComparison.OrdinalIgnoreCase))
                ?? (sample == null ? new Source { tag = tag, gameName = tag } : Details(sample));
            string key = FavoriteKey + tag;
            bool favorite = PlayerPrefs.GetInt(key) == 1;
            if (favoritesOnly && !favorite) continue;
            var row = Strip(games, tag, source.Game, sample, () => SelectGame(tag));
            var star = CreateActionButton("Favorite", row.transform, favorite ? "\u2605" : "\u2606", font, null, 21);
            Place(star, 4, 10, 33, 38);
            star.onClick.AddListener(() =>
            {
                favorite = !favorite;
                PlayerPrefs.SetInt(key, favorite ? 1 : 0);
                star.GetComponentInChildren<Text>().text = favorite ? "\u2605" : "\u2606";
                if (favoritesOnly && !favorite)
                {
                    if (tag == currentGame) CloseCharacters();
                    ShowGames();
                }
            });
            int total = IsCgss(tag) ? group.Select(m => Details(m).characterId).Distinct().Count() : group.Count();
            if (IsPackage(tag.ToLowerInvariant())) total = PackageRows(tag, group).Select(r => r.name).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            Place(Caption("Count", row.transform, total.ToString(), 18), Width - 57, 0, 39, RowHeight);
            row.gameObject.SetActive(Matches(row.transform, gameSearch.text));
        }
        message.gameObject.SetActive(games.content.childCount == 0);
        message.text = favoritesOnly ? "No favorite games yet." : "No registered rigs. Use + Add Path for setup.";
        if (currentGame != null) SelectGame(currentGame);
    }

    void CloseCharacters()
    {
        previewJob?.Cancel();
        currentGame = null;
        second.gameObject.SetActive(false);
        foreach (Transform row in games.content) row.GetComponent<UmaUIContainer>().ToggleImage.enabled = false;
    }

    static bool IsCgss(string tag) => string.Equals(tag, "cgss", StringComparison.OrdinalIgnoreCase);

    IEnumerable<(string name, string id, string label, string key, OfflineSlot model, UnityEngine.Events.UnityAction import)> PackageRows(string tag, IEnumerable<OfflineSlot> models)
    {
        string Group(string name, string id) => tag.Equals("zzz", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(id) && !id.StartsWith("#") ? id : name;
        foreach (var model in models)
        {
            var source = Details(model);
            yield return (Group(source.characterName, source.characterId), source.characterId, source.Character, model.model, model, null);
        }
        if (!catalogOnly.TryGetValue(tag, out var pending)) yield break;
        foreach (var item in pending)
            yield return (item.name, item.displayId, $"[{item.displayId}] {item.name}", "Import_" + item.id, null, () => ImportCharacter(tag, item));
    }

    void UpdateCgssFace()
    {
        bool show = Assigning && IsCgss(currentGame);
        cgssFace.gameObject.SetActive(show);
        Stretch((RectTransform)characters.transform, 0, show ? 134 : 90);
        if (show) cgssFace.GetComponentInChildren<Text>(true).text = "CGSS face sync: " + (OfflineLiveVisual.CgssFaceSync ? "On" : "Off");
    }

    void SelectGame(string tag, OfflineSlot idol = null, string variants = null)
    {
        previewJob?.Cancel();
        previewAfter = Time.unscaledTime + 1;
        currentGame = tag;
        UpdateCgssFace();
        currentVariants = variants;
        if (addPath) addPath.gameObject.SetActive(false);
        foreach (Transform row in games.content) row.GetComponent<UmaUIContainer>().ToggleImage.enabled = row.name == tag;
        second.gameObject.SetActive(true);
        bool nested = idol != null || variants != null;
        backToIdols.gameObject.SetActive(nested);
        Place(heading, nested ? 68 : 6, 0, Width - (nested ? 112 : 50), 44);
        characterSearch.SetTextWithoutNotify("");
        if (characterSearch.placeholder is Text hint) hint.text = idol == null ? "Name / ID..." : "Outfit / ID...";
        pendingPortraits.Clear();
        Clear(characters);
        var models = Models.Where(m => string.Equals(Details(m).tag, tag, StringComparison.OrdinalIgnoreCase));
        if (IsPackage(tag.ToLowerInvariant()))
        {
            var groups = PackageRows(tag, models).GroupBy(r => r.name, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var group in groups)
            {
                if (variants != null && group.Key != variants) continue;
                foreach (var item in group.OrderBy(r => r.model == null ? 2 : r.model.loadLocal == null ? 0 : 1).ThenBy(r => r.id))
                {
                    var row = Strip(characters, item.key, item.label, item.model, item.import);
                    if (item.model == null) row.Text.color = TextMuted;
                    else row.Button.onClick.AddListener(() =>
                    {
                        if (Choose(item.model)) ui.HighlightChildImage(characters.content, row);
                    });
                    if (variants != null) continue;
                    if (group.Count() > 1)
                    {
                        row.Id = string.Join(" ", group.Select(r => r.id));
                        More(row, "Variants", () => SelectGame(tag, variants: group.Key));
                    }
                    break;
                }
            }
            heading.text = variants == null ? $"{tag} - {groups.Count} characters" : variants + " - Variants";
            return;
        }
        if (idol != null)
        {
            var source = Details(idol);
            var selected = Assigning ? OfflineLiveVisual.LocalCatalog().Select(target + 1, live.MusicId) : activeModel;
            heading.text = source.characterName + " - Outfits";
            foreach (var model in models.Where(m => Details(m).characterId == source.characterId).OrderBy(m => Details(m).dressId))
            {
                var row = Strip(characters, model.model, Details(model).Outfit, model, null);
                row.ToggleImage.enabled = model.model == selected?.model;
                row.Button.onClick.AddListener(() =>
                {
                    if (!Choose(model)) return;
                    if (Assigning) SelectGame(tag);
                    else ui.HighlightChildImage(characters.content, row);
                });
            }
            return;
        }
        bool cgss = IsCgss(tag);
        foreach (var group in models.OrderBy(m => Details(m).characterId).GroupBy(m => cgss ? Details(m).characterId : m.model))
        {
            var model = group.OrderBy(m => Details(m).dressId).First();
            var row = Strip(characters, model.model, Details(model).Character, model, null);
            row.Button.onClick.AddListener(() =>
            {
                if (Choose(model)) ui.HighlightChildImage(characters.content, row);
            });
            if (cgss && group.Count() > 1) More(row, "Outfits", () => SelectGame(tag, model));
        }
        int ready = characters.content.childCount;
        heading.text = ready == 0 ? "No rigs. Link one via + Add Path" : $"{tag} - {ready} models";
    }

    void More(UmaUIContainer row, string label, UnityEngine.Events.UnityAction action)
    {
        row.Text.rectTransform.offsetMax = new Vector2(-84, -1);
        var rect = (RectTransform)CreateActionButton(label, row.transform, label, font, action, 16).transform;
        Place(rect, -82, 8, 78, 42);
        rect.anchorMin = rect.anchorMax = Vector2.one;
    }

    const string PathsKey = "UmaViewer.CustomModelPaths";
    [Serializable] sealed class Paths { public List<Source> games = new List<Source>(); }
    readonly Paths paths = new Paths();

    void EditSource()
    {
        if (addPath) Destroy(addPath.gameObject);
        addPath = CreateRect("AddSource", transform);
        Place(addPath, 0, 44, 448, 372);
        ApplyDetailSurface(addPath.gameObject.AddComponent<Image>());
        Place(Caption("Title", addPath, "Add game path", 19), 14, 6, 350, 36);
        Place(CreateActionButton("Cancel", addPath, "\u00d7", font, () => addPath.gameObject.SetActive(false), 20), 404, 6, 36, 34);
        var folder = Field("GamePath", "Game path", 48, 240);
        var browse = CreateActionButton("Browse", addPath, "Browse", font, null, 14);
        Place(browse, 360, 48, 78, 36);
#if UNITY_EDITOR || UNITY_STANDALONE
        browse.onClick.AddListener(() =>
        {
            var result = SFB.StandaloneFileBrowser.OpenFolderPanel("Game or export folder", LocalFolder(folder.text) ? folder.text : Application.dataPath, false);
            if (result != null && result.Length > 0 && !string.IsNullOrEmpty(result[0])) folder.text = result[0];
        });
#else
        browse.interactable = false;
#endif
        var game = Field("GameName", "Game name", 90);
        var tag = Field("Tag", "Game tag", 132);
        tag.characterLimit = 16;
        var entries = Models.Where(m => m.loadLocal == null).ToList();
        var picker = Instantiate(ui.LiveSelectPannel.transform.Find("LiveMode").GetComponent<Dropdown>(), addPath);
        picker.name = "Model";
        picker.onValueChanged = new Dropdown.DropdownEvent();
        picker.ClearOptions();
        picker.AddOptions(new[] { "Source only" }.Concat(entries.Select(e => Details(e).Character)).ToList());
        Place(Caption("Rig", addPath, "Link rig"), 14, 174, 96, 36);
        Place(picker, 114, 174, 324, 36);
        var id = Field("CharacterId", "ID", 216);
        var name = Field("CharacterName", "Name", 258);
        var note = Caption("Note", addPath, "Link an installed rig now or after registration.", 14);
        Place(note, 14, 302, 282, 52);
        var initial = paths.games.FirstOrDefault(s => s.tag == currentGame);
        if (initial == null && currentGame != null) initial = entries.Select(Details).FirstOrDefault(s => s.tag == currentGame);
        var config = Config.Instance;
        tag.text = initial?.tag ?? currentGame ?? "";
        game.text = initial?.gameName ?? currentGame ?? "";
        folder.text = config.external_game_datapath.TryGetValue(tag.text, out var configured) && !string.IsNullOrWhiteSpace(configured)
            ? configured : initial?.gamePath ?? "";
        id.interactable = name.interactable = false;
        picker.onValueChanged.AddListener(index =>
        {
            var model = index == 0 ? null : Details(entries[index - 1]);
            id.interactable = name.interactable = model != null;
            id.text = model?.characterId ?? "";
            name.text = model?.characterName ?? "";
        });
        Place(CreateActionButton("SaveSource", addPath, "Save", font, () =>
        {
            var source = new Source { gameName = game.text.Trim(), tag = tag.text.Trim(), gamePath = folder.text.Trim(), characterId = id.text.Trim(), characterName = name.text.Trim() };
            if (!LocalFolder(source.gamePath)) { note.text = "Choose an existing local folder."; return; }
            if (source.gameName.Length == 0 || source.tag.Length == 0 || source.tag.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
            { note.text = "Enter a name and a tag without spaces."; return; }
            if (picker.value > 0 && (source.characterId.Length == 0 || source.characterName.Length == 0))
            { note.text = "Enter the character ID and name."; return; }
            try
            {
                config.external_game_datapath[source.tag.ToLowerInvariant()] = source.gamePath;
                config.UpdateConfig(false);
                paths.games.RemoveAll(s => string.Equals(s.tag, source.tag, StringComparison.OrdinalIgnoreCase));
                paths.games.Add(source);
                PlayerPrefs.SetString(PathsKey, JsonUtility.ToJson(paths));
                if (picker.value > 0)
                {
                    string key = entries[picker.value - 1].model;
                    source.Save(key);
                    sources[key] = source;
                }
                PlayerPrefs.Save();
                addPath.gameObject.SetActive(false);
                FilterGames(false);
                SelectGame(source.tag);
                RefreshSlots();
            }
            catch (Exception e) when (e is PlayerPrefsException || e is IOException || e is UnauthorizedAccessException)
            {
                note.text = "Unable to save local source.";
            }
        }, 16), 308, 308, 130, 42);

        InputField Field(string key, string caption, float y, float width = 324)
        {
            Place(Caption(key + "Label", addPath, caption), 14, y, 96, 36);
            var input = CreateSearchInput(ui, addPath, key, caption, font);
            input.characterLimit = key == "GamePath" ? 1024 : 96;
            input.textComponent.supportRichText = false;
            input.textComponent.fontSize = 16;
            Place(input, 114, y, width, 36);
            return input;
        }
        bool LocalFolder(string path) => Path.IsPathFullyQualified(path) && !path.Replace('\\', '/').StartsWith("//", StringComparison.Ordinal) && Directory.Exists(path);
    }

    LiveEntry live;
    int target;
    Button modelTab;
    CanvasGroup cast;
    RectTransform grid;
    Vector2 modalPosition;
    Text targetLabel;
    readonly List<Button> slots = new List<Button>();
    bool Assigning => live != null && ui.LiveSelectPannel.activeSelf && ui.LiveMode == 1;

    internal void SetLive(LiveEntry entry)
    {
        ShowSlots(false);
        if (grid) { grid.gameObject.SetActive(false); Destroy(grid.gameObject); }
        if (modelTab) { modelTab.gameObject.SetActive(false); Destroy(modelTab.gameObject); }
        slots.Clear();
        live = entry;
        if (cgssFace) UpdateCgssFace();
        target = 0;
        if (entry == null || entry.MemberCount < 1) return;
        Unload();
        var parent = (RectTransform)ui.LiveSelectPannel.transform;
        modalPosition = parent.anchoredPosition;
        var mode = parent.Find("LiveMode").GetComponent<Dropdown>();
        modelTab = ui.CreateRecommendedCastButton(parent, Title);
        modelTab.name = "LiveModelsTab";
        var tab = (RectTransform)modelTab.transform;
        tab.sizeDelta = new Vector2(203, 44);
        tab.anchoredPosition = Vector2.Scale(((RectTransform)mode.transform).anchoredPosition, new Vector2(-1, 1));
        modelTab.onClick.AddListener(() =>
        {
            if (grid.gameObject.activeSelf) gameObject.SetActive(false);
            else Open();
        });

        // Native selectors must remain active for draft saving, costume and vocal ownership.
        var area = (RectTransform)ui.LiveSelectList.transform;
        if (!cast) cast = area.gameObject.AddComponent<CanvasGroup>();
        grid = CreateRect("LiveModels", parent);
        grid.gameObject.SetActive(false);
        grid.anchorMin = area.anchorMin;
        grid.anchorMax = area.anchorMax;
        grid.pivot = area.pivot;
        grid.anchoredPosition = area.anchoredPosition;
        grid.sizeDelta = area.sizeDelta;
        targetLabel = Caption("Target", grid, "", 16);
        Place(targetLabel, 4, 0, 212, 36);
        var catalog = OfflineLiveVisual.LocalCatalog();
        Place(CreateActionButton("NativeModels", grid, "Clear all", font, () =>
        {
            for (int i = 1; i <= live.MemberCount; i++) catalog.Choose(i, live.MusicId, null);
            Target(0);
        }, 14), 218, 0, 100, 36);
        Place(CreateActionButton("ResetModels", grid, "Reset", font, () => { catalog.ResetSong(live.MusicId); Target(0); }, 14), 322, 0, 76, 36);
        var tint = Instantiate(mode, grid);
        tint.name = "CustomStageTint";
        tint.onValueChanged = new Dropdown.DropdownEvent();
        tint.ClearOptions();
        tint.AddOptions(new List<string> { "Tint: 0%", "Tint: 25%", "Tint: 50%", "Tint: 75%", "Tint: 100%" });
        tint.captionText.resizeTextForBestFit = true;
        tint.SetValueWithoutNotify(Mathf.RoundToInt(OfflineLiveVisual.StageTint * 4));
        tint.onValueChanged.AddListener(i => OfflineLiveVisual.StageTint = i / 4f);
        Place(tint, 402, 0, 178, 36);
        var shadow = CreateActionButton("CustomShadows", grid, "", font, null, 14);
        Place(shadow, 584, 0, 186, 36);
        void Shadows() => shadow.GetComponentInChildren<Text>(true).text = OfflineLiveVisual.Shadows ? "Shadows: On" : "Shadows: Off";
        shadow.onClick.AddListener(() => { OfflineLiveVisual.Shadows = !OfflineLiveVisual.Shadows; Shadows(); });
        Shadows();

        var content = CreateScrollView("Roles", grid, out var scroll, spacing: 0, padding: 0);
        Stretch((RectTransform)scroll.transform, 0, 42);
        float height = Mathf.Min(80, (area.rect.height - 42) / Mathf.Min(4, Mathf.CeilToInt(entry.MemberCount / 6f)));
        for (int i = 0; i < entry.MemberCount; i++)
        {
            int index = i;
            if (i % 6 == 0)
            {
                var line = CreateRect("Line", content);
                line.sizeDelta = new Vector2(0, height);
            }
            var button = CreateTabButton("ModelSlot" + (i + 1), content.GetChild(i / 6), "", font, () => Target(index), false, 15);
            Place(button, i % 6 * 128, 0, 124, height - 4);
            var label = button.GetComponentInChildren<Text>(true);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 10;
            label.resizeTextMaxSize = 15;
            label.supportRichText = false;
            var remove = CreateActionButton("Remove", button.transform, "\u00d7", font, () =>
            {
                catalog.Choose(index + 1, live.MusicId, null);
                Target(index);
            }, 18);
            Place(remove, 96, 2, 26, 25);
            var outfit = CreateActionButton("Outfit", button.transform, "", font, () =>
            {
                Target(index);
                var selected = catalog.Select(index + 1, live.MusicId);
                if (selected != null) SelectGame(Details(selected).tag, selected);
            }, 13);
            Place(outfit, 4, height - 30, 116, 25);
            slots.Add(button);
        }
        ShowSlots(isActiveAndEnabled);
        RefreshSlots();
        if (isActiveAndEnabled) ShowGames();
    }

    void ShowSlots(bool show)
    {
        if (!grid || !cast || !modelTab) return;
        var modal = (RectTransform)ui.LiveSelectPannel.transform;
        float left = Width * 2 + PanelGap + modal.rect.width / 2 - ((RectTransform)modal.parent).rect.width / 2;
        modal.anchoredPosition = show ? new Vector2(Mathf.Max(modalPosition.x, left), modalPosition.y) : modalPosition;
        grid.gameObject.SetActive(show);
        // Scene teardown hides the picker too. Do not switch a performance already loading back to native.
        if (ui && !ui.LiveTime && Assigning)
            OfflineLiveVisual.LocalCatalog().nativeCastSong = show ? (int?)null : live.MusicId;
        modelTab.GetComponentInChildren<Text>(true).text = show ? "Use native cast" : "Use custom cast";
        cast.alpha = show ? 0 : 1;
        cast.interactable = cast.blocksRaycasts = !show;
    }

    internal void Target(int index)
    {
        if (index < 0 || index >= slots.Count) return;
        target = index;
        RefreshSlots();
        var scroll = grid.GetComponentInChildren<ScrollRect>(true);
        if (scroll && slots.Count > 24) scroll.verticalNormalizedPosition = 1f - (float)(target / 6) / (scroll.content.childCount - 1);
    }

    void RefreshSlots()
    {
        if (live == null || !modelTab) return;
        var catalog = OfflineLiveVisual.LocalCatalog();
        int count = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            var row = catalog.Select(i + 1, live.MusicId);
            if (row != null) count++;
            var button = slots[i];
            var source = row == null ? null : Details(row);
            var label = button.transform.Find("Label").GetComponent<Text>();
            label.text = $"{i + 1:00}\n{source?.Label ?? "Native"}";
            var outfit = button.transform.Find("Outfit");
            bool editable = IsCgss(source?.tag) && discovered.TryGetValue("cgss", out var variants) &&
                variants.Any(m => m.model != row.model && Details(m).characterId == source.characterId);
            outfit.gameObject.SetActive(editable);
            Stretch(label.rectTransform, 4, 2, 4, editable ? 27 : 2);
            if (editable) outfit.GetComponentInChildren<Text>(true).text = "Outfit: " + (source.dressId ?? "Original");
            button.transform.Find("Remove").gameObject.SetActive(row != null);
            SetTabState(button, target == i);
        }
        targetLabel.text = $"Target: Slot {target + 1:00}    {count}/{slots.Count} Custom";
    }

    GameObject viewport;
    Text hud;
    readonly List<Renderer> hidden = new List<Renderer>();
    readonly List<Material> fallback = new List<Material>();

    void LoadViewport(GameObject prefab, OfflineSlot model)
    {
        Unload();
        viewport = new GameObject("CustomModelViewport");
        viewport.SetActive(false);
        try
        {
            var clone = Instantiate(prefab, viewport.transform, false);
            clone.name = model.model;
            clone.transform.localRotation = Quaternion.Euler(model.rotation) * clone.transform.localRotation;
            clone.transform.localPosition += model.offset;
            clone.transform.localScale *= model.scale;
            foreach (var animator in clone.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
            foreach (var part in clone.GetComponentsInChildren<Renderer>(true))
            {
                part.gameObject.layer = 0;
                if (part is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline) continue;
                part.sharedMaterials = part.sharedMaterials.Select(source =>
                {
                    var mat = new Material(Shader.Find("Unlit/Transparent Cutout")) { mainTexture = source.mainTexture };
                    fallback.Add(mat);
                    mat.SetFloat("_Cutoff", source.HasProperty("_Cutoff") ? source.GetFloat("_Cutoff") : 0);
                    return mat;
                }).ToArray();
            }
            var builder = UmaViewerBuilder.Instance;
            if (builder && builder.CurrentUMAContainer)
                foreach (var part in builder.CurrentUMAContainer.GetComponentsInChildren<Renderer>(true))
                    if (!part.forceRenderingOff) { part.forceRenderingOff = true; hidden.Add(part); }
            viewport.SetActive(true);
            if (!hud)
            {
                hud = Caption("ActiveModel", transform, "", 19);
                Place(hud, Width * 2 + 16, 6, 360, 38);
                hud.raycastTarget = false;
                hud.gameObject.AddComponent<Outline>().effectColor = Color.white;
            }
            activeModel = model;
            hud.text = "Active: " + Details(model).Label;
            hud.gameObject.SetActive(true);
            if (model.loadLocal != null && IsPackage(Details(model).tag.ToLowerInvariant()))
            {
                if (!export)
                {
                    export = CreateActionButton("ExportModel", transform, "Export FBX + GLB", font, ExportActive, 18);
                    Place(export, Width * 2 + 16, 50, 220, 42);
                }
                export.gameObject.SetActive(true);
            }
        }
        catch { Unload(); throw; }
    }

    void Unload()
    {
        previewJob?.Cancel();
        importing?.Cancel();
        if (viewport) { viewport.SetActive(false); Destroy(viewport); }
        foreach (var part in hidden) if (part) part.forceRenderingOff = false;
        hidden.Clear();
        foreach (var material in fallback) Destroy(material);
        fallback.Clear();
        if (hud) hud.gameObject.SetActive(false);
        if (export) export.gameObject.SetActive(false);
        if (activeModel?.loadLocal != null) ReleaseTemplate(activeModel);
        activeModel = null;
    }

    bool Choose(OfflineSlot model)
    {
        previewJob?.Cancel();
        importing?.Cancel();
        if (!Assigning && activeModel == model && viewport) return true;
        try
        {
            var prefab = OfflineLiveVisual.LoadPrefab(model);
            OfflineLiveVisual.ValidatePrefab(prefab);
            if (Assigning)
            {
                OfflineAvatarPose.ValidateTarget(prefab.transform, model);
                OfflineLiveVisual.LocalCatalog().Choose(target + 1, live.MusicId, model);
                heading.text = $"Slot {target + 1:00}: {Details(model).characterName}";
                Target((target + 1) % slots.Count);
            }
            else if (!ui.LiveSelectPannel.activeSelf)
            {
                LoadViewport(prefab, model);
                heading.text = Details(model).Character;
            }
            else { heading.text = "Select Full Live mode first"; return false; }
            return true;
        }
        catch (Exception error)
        {
            heading.text = "Unavailable: " + Details(model).characterName;
            string reason = heading.text + "\n" + error.Message;
            Debug.LogWarning(reason);
            ui.ShowMessage(reason, UIMessageType.Warning);
            return false;
        }
    }

    // Draw the textured bind pose directly. Live camera masks and shader passes are not active in the picker.
    internal static void DrawPreview(GameObject model, Vector3 rotation, RenderTexture target)
    {
        var parts = model.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !r.forceRenderingOff && r.gameObject.activeSelf).ToArray();
        // Runtime templates sit under an inactive root. Their renderer bounds can be empty and the raw mesh may be Z-up.
        bool bake = !model.activeSelf || (model.transform.parent && !model.activeInHierarchy);
        var baked = bake ? new Mesh() : null;
        try
        {
            Draw(parts, rotation, target, baked);
        }
        finally { if (baked) Destroy(baked); }
    }

    static void Draw(Renderer[] parts, Vector3 rotation, RenderTexture target, Mesh baked)
    {
        Mesh Geometry(Renderer part)
        {
            if (part is not SkinnedMeshRenderer skin) return part.GetComponent<MeshFilter>()?.sharedMesh;
            if (!baked) return skin.sharedMesh;
            skin.BakeMesh(baked);
            return baked;
        }
        // Detached props (e.g. Yi Xuan's bird) can put the face outside a whole-rig crop.
        var face = baked ? parts.FirstOrDefault(p => p.name.EndsWith("_Face", StringComparison.OrdinalIgnoreCase)) : null;
        var box = parts[0].bounds;
        if (face) box = GeometryUtility.CalculateBounds(Geometry(face).vertices, face.localToWorldMatrix);
        else foreach (var part in parts)
        {
            if (!baked) { box.Encapsulate(part.bounds); continue; }
            var bounds = GeometryUtility.CalculateBounds(Geometry(part).vertices, part.localToWorldMatrix);
            if (part == parts[0]) box = bounds;
            else box.Encapsulate(bounds);
        }
        float size = Mathf.Max(box.extents.x, box.extents.y) * (face ? 2f : 1.08f);
        if (!(size > 0) || float.IsInfinity(size)) throw new ArgumentException("Invalid preview bounds.");
        float depth = box.extents.magnitude + 1;
        var shader = Shader.Find("Unlit/Transparent Cutout");
        if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing cutout preview shader.");
        var surface = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        var previous = RenderTexture.active;
        GL.PushMatrix();
        try
        {
            RenderTexture.active = target;
            GL.Clear(true, true, Color.clear);
            // GL.LoadProjectionMatrix already converts depth for the graphics API. Converting twice reverses occlusion on D3D11.
            // Preserve the upper-body framing for cached rigs without a separate face mesh.
            GL.LoadProjectionMatrix(baked && !face
                ? Matrix4x4.Ortho(-.32f * size, .32f * size, .30f * size, .94f * size, -depth, depth)
                : Matrix4x4.Ortho(-size, size, -size, size, -depth, depth));
            GL.modelview = Matrix4x4.Scale(new Vector3(-1, 1, 1)) * Matrix4x4.Rotate(Quaternion.Euler(rotation)) * Matrix4x4.Translate(-box.center);
            foreach (var part in parts)
            {
                var mesh = Geometry(part);
                if (!mesh) continue;
                var materials = part.sharedMaterials;
                for (int i = 0; i < mesh.subMeshCount; i++)
                {
                    var source = materials[Mathf.Min(i, materials.Length - 1)];
                    surface.mainTexture = source.mainTexture;
                    surface.SetFloat("_Cutoff", source.HasProperty("_Cutoff") ? source.GetFloat("_Cutoff") : 0);
                    if (surface.SetPass(0)) Graphics.DrawMeshNow(mesh, part.transform.localToWorldMatrix, i);
                }
            }
        }
        finally
        {
            GL.PopMatrix();
            RenderTexture.active = previous;
            if (Application.isPlaying) UnityEngine.Object.Destroy(surface);
            else UnityEngine.Object.DestroyImmediate(surface);
        }
    }
}
