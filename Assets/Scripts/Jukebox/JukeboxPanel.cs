using System;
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
        if (!catalogLoaded) LoadCatalog();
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
        // Dim only the panel area: the top bar and the settings sidebar stay visible and usable.
        var backdrop = Rect("Backdrop", transform);
        backdrop.anchorMin = Vector2.zero;
        backdrop.anchorMax = Vector2.one;
        backdrop.offsetMin = Vector2.zero;
        backdrop.offsetMax = new Vector2(-300, -60);
        var shade = backdrop.gameObject.AddComponent<Image>();
        shade.color = new Color(0.07f, 0.06f, 0.05f, 0.96f);
        backdrop.SetAsFirstSibling();

        var left = Rect("Songs", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(438, -64);

        var searchRect = Rect("Search", left);
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.sizeDelta = new Vector2(0, 32);
        searchRect.anchoredPosition = Vector2.zero;
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find a song", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ => RefreshRows());

        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(2, 2);
        status.rectTransform.offsetMax = new Vector2(-2, 22);

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(0, 26);
        scrollRect.offsetMax = new Vector2(0, -38);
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

        var right = Rect("Player", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(456, 18);
        // The settings sidebar starts at x=1620; stop short of it instead of running underneath.
        right.offsetMax = new Vector2(-318, -64);
        var panel = right.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(panel);

        title = Label("Song", right, "Select a song", 22, TextAnchor.UpperLeft);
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

        play = MakeButton("Play", right, "Play", PlaySelected);
        ((RectTransform)play.transform).anchorMin = new Vector2(0, 1);
        ((RectTransform)play.transform).anchorMax = new Vector2(0, 1);
        ((RectTransform)play.transform).pivot = new Vector2(0, 1);
        ((RectTransform)play.transform).sizeDelta = new Vector2(110, 34);
        ((RectTransform)play.transform).anchoredPosition = new Vector2(20, -106);

        stop = MakeButton("Stop", right, "Stop", () => { player.Stop(); status.text = "Stopped."; });
        ((RectTransform)stop.transform).anchorMin = new Vector2(0, 1);
        ((RectTransform)stop.transform).anchorMax = new Vector2(0, 1);
        ((RectTransform)stop.transform).pivot = new Vector2(0, 1);
        ((RectTransform)stop.transform).sizeDelta = new Vector2(110, 34);
        ((RectTransform)stop.transform).anchoredPosition = new Vector2(138, -106);

        loopButton = MakeButton("Loop", right, "Loop: Off", ToggleLoop);
        ((RectTransform)loopButton.transform).anchorMin = new Vector2(0, 1);
        ((RectTransform)loopButton.transform).anchorMax = new Vector2(0, 1);
        ((RectTransform)loopButton.transform).pivot = new Vector2(0, 1);
        ((RectTransform)loopButton.transform).sizeDelta = new Vector2(130, 34);
        ((RectTransform)loopButton.transform).anchoredPosition = new Vector2(256, -106);

        sizeButton = MakeButton("Size", right, "Full song", ToggleSize);
        ((RectTransform)sizeButton.transform).anchorMin = new Vector2(0, 1);
        ((RectTransform)sizeButton.transform).anchorMax = new Vector2(0, 1);
        ((RectTransform)sizeButton.transform).pivot = new Vector2(0, 1);
        ((RectTransform)sizeButton.transform).sizeDelta = new Vector2(130, 34);
        ((RectTransform)sizeButton.transform).anchoredPosition = new Vector2(394, -106);

        var progressRect = Rect("Progress", right);
        progressRect.anchorMin = new Vector2(0, 1);
        progressRect.anchorMax = new Vector2(1, 1);
        progressRect.pivot = new Vector2(0.5f, 1);
        progressRect.offsetMin = new Vector2(20, -172);
        progressRect.offsetMax = new Vector2(-20, -148);
        progress = GachaViewerTheme.Slider(progressRect, 0, 0.01f);
        progress.onValueChanged.AddListener(value => { if (!updatingProgress && player.IsLoaded) player.Seek(value); });

        time = Label("Time", right, "0:00 / 0:00", 13, TextAnchor.MiddleLeft);
        time.rectTransform.anchorMin = new Vector2(0, 1);
        time.rectTransform.anchorMax = new Vector2(1, 1);
        time.rectTransform.pivot = new Vector2(0.5f, 1);
        time.rectTransform.offsetMin = new Vector2(20, -196);
        time.rectTransform.offsetMax = new Vector2(-20, -174);
        time.color = new Color(1, 1, 1, 0.7f);

        var volumeLabel = Label("Volume label", right, "Volume", 13, TextAnchor.MiddleLeft);
        volumeLabel.rectTransform.anchorMin = new Vector2(0, 1);
        volumeLabel.rectTransform.anchorMax = new Vector2(0, 1);
        volumeLabel.rectTransform.pivot = new Vector2(0, 1);
        volumeLabel.rectTransform.sizeDelta = new Vector2(70, 24);
        volumeLabel.rectTransform.anchoredPosition = new Vector2(20, -210);
        var volumeRect = Rect("Volume", right);
        volumeRect.anchorMin = new Vector2(0, 1);
        volumeRect.anchorMax = new Vector2(1, 1);
        volumeRect.pivot = new Vector2(0.5f, 1);
        volumeRect.offsetMin = new Vector2(92, -230);
        volumeRect.offsetMax = new Vector2(-20, -206);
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
    {
        var rect = Rect("Song " + song.MusicId, listContent);
        rect.sizeDelta = new Vector2(0, 52);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1, new Color(1, 1, 1, 0.9f));
        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = 52;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = GachaViewerTheme.Tints;
        button.onClick.AddListener(() => Select(song));

        var rowTitle = Label("Title", rect, song.DisplayTitle, 15, TextAnchor.MiddleLeft);
        rowTitle.rectTransform.anchorMin = new Vector2(0, 0.45f);
        rowTitle.rectTransform.anchorMax = new Vector2(1, 1);
        rowTitle.rectTransform.offsetMin = new Vector2(10, 0);
        rowTitle.rectTransform.offsetMax = new Vector2(-10, -2);
        rowTitle.color = GachaViewerTheme.ButtonText;
        var subtitle = Label("Id", rect, "ID " + song.MusicId, 11, TextAnchor.MiddleLeft);
        subtitle.rectTransform.anchorMin = new Vector2(0, 0);
        subtitle.rectTransform.anchorMax = new Vector2(1, 0.45f);
        subtitle.rectTransform.offsetMin = new Vector2(10, 2);
        subtitle.rectTransform.offsetMax = new Vector2(-10, 0);
        subtitle.color = new Color(0.35f, 0.3f, 0.25f, 1);
        return rect.gameObject;
    }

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
