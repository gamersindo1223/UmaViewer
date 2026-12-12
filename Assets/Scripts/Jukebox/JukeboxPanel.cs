using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Jukebox tab. The catalog comes from master.mdb; the audio is streamed from the
/// viewer's existing AWB sound banks. The tab button is cloned from the authored Sounds tab,
/// so the top bar keeps its own font, sprite and layout.
/// </summary>
public sealed class JukeboxPanel : MonoBehaviour
{
    UmaViewerUI ui;
    JukeboxPlayer player;
    ScrollRect list;
    RectTransform listContent;
    InputField search;
    Text status, title, meta, time;
    Slider progress, volume;
    Button play, stop, loopButton, sizeButton;
    readonly List<JukeboxMusic> catalog = new List<JukeboxMusic>();
    readonly List<GameObject> rows = new List<GameObject>();
    JukeboxMusic selected;
    Font font;
    bool initialized, catalogLoaded, gameSize = true, loop;
    bool updatingProgress;

    public IReadOnlyList<JukeboxMusic> Catalog => catalog;
    public JukeboxMusic Selected => selected;
    public JukeboxPlayer Player => player;

    public static JukeboxPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Jukebox)
        {
            owner.Jukebox.Initialize(owner);
            return owner.Jukebox;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Jukebox] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Jukebox");
        if (existing)
        {
            var adopted = existing.GetComponent<JukeboxPanel>() ?? existing.gameObject.AddComponent<JukeboxPanel>();
            adopted.Initialize(owner);
            owner.Jukebox = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Jukebox", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var shade = root.GetComponent<Image>();
        // Build() adds a Backdrop that dims only the panel area; the full-canvas root stays clear
        // and non-blocking so the top bar and the settings sidebar keep their clicks.
        shade.color = Color.clear;
        shade.raycastTarget = false;
        var panel = root.AddComponent<JukeboxPanel>();
        panel.Initialize(owner);
        owner.Jukebox = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        InjectTab(owner, tabs, root);
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        player = gameObject.GetComponent<JukeboxPlayer>() ?? gameObject.AddComponent<JukeboxPlayer>();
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
    }

    void OnDisable()
    {
        StopAllCoroutines();
        UmaViewerPanelStyle.HideLoading();
    }

    IEnumerator LoadCatalogRoutine()
    {
        UmaViewerPanelStyle.ShowLoading(0, 1, "Loading Jukebox");
        yield return null;
        try { LoadCatalog(); }
        finally { UmaViewerPanelStyle.HideLoading(); }
    }

    void OnDestroy()
    {
        if (player) player.Stop();
    }

    void Update()
    {
        if (!initialized || !player) return;
        if (player.IsLoaded)
        {
            float duration = player.Duration;
            updatingProgress = true;
            progress.maxValue = Mathf.Max(0.01f, duration);
            progress.SetValueWithoutNotify(Mathf.Clamp(player.Time, 0, duration));
            updatingProgress = false;
            time.text = Format(player.Time) + " / " + Format(duration);
            play.interactable = selected != null;
            stop.interactable = true;
        }
        else
        {
            updatingProgress = true;
            progress.maxValue = 0.01f;
            progress.SetValueWithoutNotify(0);
            updatingProgress = false;
            time.text = "0:00 / 0:00";
            play.interactable = selected != null;
            stop.interactable = false;
        }
    }

    void Build()
    {
        float sidebar = UmaViewerPanelStyle.MeasureSettingsSidebar(ui);
        float rightInset = sidebar + UmaViewerPanelStyle.PanelGap;

        var left = Rect("Songs", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(0, 0);
        left.offsetMax = new Vector2(400, -UmaViewerPanelStyle.TopBarHeight);
        UmaViewerPanelStyle.ApplyListSurface(left.gameObject.AddComponent<Image>());

        search = UmaViewerPanelStyle.CreateSearchInput(ui, left, "Search", "Find a song", font);
        var searchRect = (RectTransform)search.transform;
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.offsetMin = new Vector2(6, -36);
        searchRect.offsetMax = new Vector2(-6, -6);
        search.onValueChanged.AddListener(_ => RefreshRows());

        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(8, 4);
        status.rectTransform.offsetMax = new Vector2(-8, 24);
        status.color = UmaViewerPanelStyle.TextMuted;

        listContent = UmaViewerPanelStyle.CreateScrollView("Scroll View", left, out list, spacing: 4f, padding: 4);
        var scrollRect = (RectTransform)list.transform;
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = new Vector2(4, 28);
        scrollRect.offsetMax = new Vector2(-4, -40);

        var right = Rect("Player", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(408, 8);
        right.offsetMax = new Vector2(-rightInset, -(UmaViewerPanelStyle.TopBarHeight + 8));
        UmaViewerPanelStyle.ApplyDetailSurface(right.gameObject.AddComponent<Image>());

        title = Label("Song", right, "Select a song", 20, TextAnchor.UpperLeft);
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

        var transport = Rect("Transport", right);
        transport.anchorMin = new Vector2(0, 1);
        transport.anchorMax = new Vector2(1, 1);
        transport.pivot = new Vector2(0.5f, 1);
        transport.offsetMin = new Vector2(18, -124);
        transport.offsetMax = new Vector2(-18, -90);
        var transportLayout = transport.gameObject.AddComponent<HorizontalLayoutGroup>();
        transportLayout.spacing = 8;
        transportLayout.childControlWidth = true;
        transportLayout.childControlHeight = true;
        transportLayout.childForceExpandWidth = true;
        transportLayout.childForceExpandHeight = true;

        play = MakeButton("Play", transport, "Play", PlaySelected);
        stop = MakeButton("Stop", transport, "Stop", () => { player.Stop(); status.text = "Stopped."; });
        loopButton = MakeButton("Loop", transport, "Loop: Off", ToggleLoop);
        sizeButton = MakeButton("Size", transport, "Full song", ToggleSize);

        var progressRect = Rect("Progress", right);
        progressRect.anchorMin = new Vector2(0, 1);
        progressRect.anchorMax = new Vector2(1, 1);
        progressRect.pivot = new Vector2(0.5f, 1);
        progressRect.offsetMin = new Vector2(18, -162);
        progressRect.offsetMax = new Vector2(-18, -138);
        progress = GachaViewerTheme.Slider(progressRect, 0, 0.01f);
        progress.onValueChanged.AddListener(value => { if (!updatingProgress && player.IsLoaded) player.Seek(value); });

        time = Label("Time", right, "0:00 / 0:00", 13, TextAnchor.MiddleLeft);
        time.rectTransform.anchorMin = new Vector2(0, 1);
        time.rectTransform.anchorMax = new Vector2(1, 1);
        time.rectTransform.pivot = new Vector2(0.5f, 1);
        time.rectTransform.offsetMin = new Vector2(18, -188);
        time.rectTransform.offsetMax = new Vector2(-18, -166);
        time.color = UmaViewerPanelStyle.TextMuted;

        var volumeLabel = Label("Volume label", right, "Volume", 13, TextAnchor.MiddleLeft);
        volumeLabel.rectTransform.anchorMin = new Vector2(0, 1);
        volumeLabel.rectTransform.anchorMax = new Vector2(0, 1);
        volumeLabel.rectTransform.pivot = new Vector2(0, 1);
        volumeLabel.rectTransform.sizeDelta = new Vector2(66, 24);
        volumeLabel.rectTransform.anchoredPosition = new Vector2(18, -202);
        var volumeRect = Rect("Volume", right);
        volumeRect.anchorMin = new Vector2(0, 1);
        volumeRect.anchorMax = new Vector2(1, 1);
        volumeRect.pivot = new Vector2(0.5f, 1);
        volumeRect.offsetMin = new Vector2(88, -224);
        volumeRect.offsetMax = new Vector2(-18, -200);
        volume = GachaViewerTheme.Slider(volumeRect, 0, 1);
        volume.SetValueWithoutNotify(0.8f);
        volume.onValueChanged.AddListener(value => { if (player) player.Volume = value; });
    }

    void LoadCatalog()
    {
        if (!ui || !player) return;
        try
        {
            var database = UmaDatabaseController.Instance;
            if (database.TryReadJukeboxMusic(out var music, out string error))
            {
                SetCatalog(music);
                catalogLoaded = true;
                status.text = catalog.Count + " songs";
            }
            else
            {
                status.text = "Jukebox unavailable: " + error;
            }
        }
        catch (Exception exception)
        {
            status.text = "Jukebox unavailable: " + exception.Message;
        }
    }

    public void SetCatalog(IReadOnlyList<JukeboxMusic> music)
    {
        catalog.Clear();
        if (music != null) catalog.AddRange(music);
        RefreshRows();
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
        var visible = catalog.Where(song => string.IsNullOrEmpty(query)
            || song.DisplayTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
            || (song.CueSheetShort ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
            || song.MusicId.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

        foreach (var song in visible) rows.Add(MakeRow(song));
        if (status) status.text = query.Length == 0
            ? catalog.Count + " songs"
            : visible.Count + " of " + catalog.Count + " songs";
    }

    GameObject MakeRow(JukeboxMusic song)
        => UmaViewerPanelStyle.CreateListRow(ui, listContent, "Song " + song.MusicId,
            song.DisplayTitle, "ID " + song.MusicId, null, 50f, font, () => Select(song), out _);

    void Select(JukeboxMusic song)
    {
        selected = song;
        title.text = song.DisplayTitle;
        RefreshMeta();
        status.text = "Selected " + song.DisplayTitle;
        if (player.IsPlaying) PlaySelected();
    }

    void RefreshMeta()
    {
        if (selected == null)
        {
            meta.text = string.Empty;
            return;
        }
        string cue = selected.CueSheet(gameSize);
        meta.text = "ID " + selected.MusicId
            + (string.IsNullOrEmpty(cue) ? string.Empty : "   " + cue)
            + (selected.ShortLengthMilliseconds > 0
                ? "   " + (selected.ShortLengthMilliseconds / 1000f).ToString("0.0") + "s short"
                : string.Empty);
    }

    void PlaySelected()
    {
        if (selected == null)
        {
            status.text = "Select a song first.";
            return;
        }
        var banks = UmaViewerMain.Instance ? UmaViewerMain.Instance.AbSounds : null;
        if (player.Play(selected, banks, gameSize, loop, volume.value))
        {
            player.SetMusic(selected);
            status.text = "Playing " + selected.DisplayTitle
                + (string.IsNullOrEmpty(player.LastNote) ? string.Empty : " - " + player.LastNote);
        }
        else
        {
            status.text = player.LastError ?? "Could not play this song.";
        }
    }

    void ToggleLoop()
    {
        loop = !loop;
        if (player) player.Loop = loop;
        var label = loopButton.GetComponentInChildren<Text>();
        if (label) label.text = loop ? "Loop: On" : "Loop: Off";
    }

    void ToggleSize()
    {
        gameSize = !gameSize;
        var label = sizeButton.GetComponentInChildren<Text>();
        if (label) label.text = gameSize ? "Full song" : "Short";
        RefreshMeta();
        if (player.IsPlaying) PlaySelected();
    }

    static string Format(float seconds)
    {
        if (seconds < 0 || float.IsNaN(seconds)) seconds = 0;
        int total = Mathf.FloorToInt(seconds);
        return (total / 60) + ":" + (total % 60).ToString("00");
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

    internal static void InjectTab(UmaViewerUI owner, Transform tabs, GameObject panel,
        string name = "Jukebox", string after = "Shows")
    {
        Transform sounds = tabs.Find("Sounds");
        if (!sounds) sounds = tabs.Cast<Transform>().FirstOrDefault(t => t.GetComponent<Button>());
        if (!sounds)
        {
            Debug.LogError("[Jukebox] No Sounds tab button to clone.");
            return;
        }
        var tab = Instantiate(sounds.gameObject, tabs);
        tab.name = name;
        Transform previous = tabs.Find(after);
        tab.transform.SetSiblingIndex(previous ? previous.GetSiblingIndex() + 1 : Mathf.Min(4, tabs.childCount - 1));
        var label = tab.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label) label.text = name;
        var button = tab.GetComponent<Button>();
        if (button)
        {
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => owner.ToggleUIPanel(panel));
        }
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
