using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Movies tab. The catalog is every .usm in the asset list; selecting one reads its CRID
/// header tables through UsmReader and shows the stream layout. The tab does not play: every video
/// codec the game ships needs a decoder Unity's VideoPlayer does not have (see MovieVideoTrack
/// .PlaybackNote), so the panel extracts the elementary stream instead.
/// </summary>
public sealed class MoviePanel : MonoBehaviour
{
    /// <summary>The catalog is 485 entries; the row list still caps like the other tabs.</summary>
    public const int RowLimit = 400;

    UmaViewerUI ui;
    ScrollRect list;
    RectTransform listContent;
    InputField search;
    Text status, title, meta, details, detailStatus;
    ScrollRect detailsScroll;
    Button extractButton, extractAlphaButton, folderButton;
    Font font;
    bool initialized, catalogLoaded;
    MovieCategory? filter;
    MovieEntry selected;

    readonly List<MovieEntry> catalog = new List<MovieEntry>();
    readonly List<GameObject> rows = new List<GameObject>();
    readonly List<Button> filterButtons = new List<Button>();
    readonly List<MovieCategory?> filters = new List<MovieCategory?>();
    readonly Dictionary<string, UsmMovie> probes = new Dictionary<string, UsmMovie>(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, string> probeErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<MovieEntry> Catalog => catalog;
    public MovieEntry Selected => selected;
    public MovieCategory? Filter => filter;

    /// <summary>Extractions land here; the panel never writes anywhere else.</summary>
    public static string OutputFolder => Path.Combine(Application.persistentDataPath, "movies");

    public static MoviePanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Movie)
        {
            owner.Movie.Initialize(owner);
            return owner.Movie;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Movies] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Movies");
        if (existing)
        {
            var adopted = existing.GetComponent<MoviePanel>() ?? existing.gameObject.AddComponent<MoviePanel>();
            adopted.Initialize(owner);
            owner.Movie = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Movies", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var shade = root.GetComponent<Image>();
        // Build() adds a Backdrop that dims only the panel area; the full-canvas root stays clear
        // and non-blocking so the top bar and the settings sidebar keep their clicks.
        shade.color = Color.clear;
        shade.raycastTarget = false;
        var panel = root.AddComponent<MoviePanel>();
        panel.Initialize(owner);
        owner.Movie = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Movies", "Story");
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

        var left = Rect("Movies", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(438, -64);

        filters.Clear();
        filters.Add(null);
        filters.AddRange(MovieCatalog.Categories.Cast<MovieCategory?>());
        var modes = Rect("Filters", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.sizeDelta = new Vector2(0, 82);
        modes.anchoredPosition = Vector2.zero;
        for (int i = 0; i < filters.Count; i++)
        {
            var value = filters[i];
            string label = value == null ? "All" : MovieCatalog.CategoryLabel(value.Value);
            var button = MakeButton("Filter " + label, modes, label, () => SetFilter(value));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(80, 24);
            rect.anchoredPosition = new Vector2((i % 5) * 84, -(i / 5) * 28);
            filterButtons.Add(button);
        }

        var searchRect = Rect("Search", left);
        searchRect.anchorMin = new Vector2(0, 1);
        searchRect.anchorMax = new Vector2(1, 1);
        searchRect.pivot = new Vector2(0.5f, 1);
        searchRect.sizeDelta = new Vector2(0, 32);
        searchRect.anchoredPosition = new Vector2(0, -88);
        var searchImage = searchRect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(searchImage, GachaViewerTheme.TrackSprite, 1, Color.white);
        search = searchRect.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchImage;
        var searchText = Label("Text", searchRect, "", 14, TextAnchor.MiddleLeft);
        Stretch(searchText.rectTransform, 8, 2, 8, 2);
        search.textComponent = searchText;
        var placeholder = Label("Placeholder", searchRect, "Find a movie", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.45f);
        search.placeholder = placeholder;
        search.onValueChanged.AddListener(_ => RefreshRows());

        var scrollRect = Rect("Scroll View", left);
        scrollRect.anchorMin = new Vector2(0, 0);
        scrollRect.anchorMax = new Vector2(1, 1);
        scrollRect.offsetMin = new Vector2(0, 24);
        scrollRect.offsetMax = new Vector2(0, -126);

        // The panel covers the whole canvas, so a header here would sit on top of the top bar
        // and eat its clicks; the catalog status belongs inside the column instead.
        status = Label("Status", left, "Loading catalog...", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(2, 2);
        status.rectTransform.offsetMax = new Vector2(-2, 22);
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

        var right = Rect("Details", transform);
        right.anchorMin = new Vector2(0, 0);
        right.anchorMax = new Vector2(1, 1);
        right.offsetMin = new Vector2(456, 18);
        // The settings sidebar starts at x=1620; stop short of it instead of running underneath.
        right.offsetMax = new Vector2(-318, -64);
        var panel = right.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(panel);

        title = Label("Movie", right, "Select a movie", 22, TextAnchor.UpperLeft);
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

        var detailsRect = Rect("Streams", right);
        detailsRect.anchorMin = new Vector2(0, 0);
        detailsRect.anchorMax = new Vector2(1, 1);
        detailsRect.offsetMin = new Vector2(20, 92);
        detailsRect.offsetMax = new Vector2(-20, -100);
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
        details.text = "Select a movie to read its streams.";
        var detailsFitter = detailsContent.gameObject.AddComponent<ContentSizeFitter>();
        detailsFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        detailsScroll = detailsRect.gameObject.AddComponent<ScrollRect>();
        detailsScroll.viewport = detailsViewport;
        detailsScroll.content = detailsContent;
        detailsScroll.horizontal = false;
        detailsScroll.vertical = true;

        extractButton = MakeButton("Extract", right, "Extract video", () => Extract(0));
        Place((RectTransform)extractButton.transform, 20, 52, 160, 30);
        extractAlphaButton = MakeButton("Extract alpha", right, "Extract alpha", () => Extract(1));
        Place((RectTransform)extractAlphaButton.transform, 190, 52, 150, 30);
        extractAlphaButton.gameObject.SetActive(false);
        folderButton = MakeButton("Folder", right, "Open folder", OpenFolder);
        Place((RectTransform)folderButton.transform, 350, 52, 130, 30);

        detailStatus = Label("Detail status", right, "", 12, TextAnchor.MiddleLeft);
        detailStatus.rectTransform.anchorMin = new Vector2(0, 0);
        detailStatus.rectTransform.anchorMax = new Vector2(1, 0);
        detailStatus.rectTransform.pivot = new Vector2(0.5f, 0);
        detailStatus.rectTransform.offsetMin = new Vector2(20, 14);
        detailStatus.rectTransform.offsetMax = new Vector2(-20, 44);
        detailStatus.color = new Color(1, 1, 1, 0.55f);

        SetButtons(false);
        RefreshFilterButtons();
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

            SetCatalog(MovieCatalog.Read(assets.Values));
            catalogLoaded = true;
        }
        catch (Exception exception)
        {
            if (status) status.text = "Movies unavailable: " + exception.Message;
        }
    }

    public void SetCatalog(IReadOnlyList<MovieEntry> entries)
    {
        catalog.Clear();
        if (entries != null) catalog.AddRange(entries);
        RefreshRows();
    }

    public void SetFilter(MovieCategory? value)
    {
        filter = value;
        RefreshFilterButtons();
        RefreshRows();
    }

    void RefreshFilterButtons()
    {
        for (int i = 0; i < filterButtons.Count; i++)
            if (filterButtons[i]) filterButtons[i].interactable = filters[i] != filter;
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
        var visible = catalog.Where(entry => (filter == null || entry.Category == filter)
            && (string.IsNullOrEmpty(query)
                || entry.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.FileName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.AssetName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        int total = filter == null ? catalog.Count : catalog.Count(entry => entry.Category == filter);

        for (int i = 0; i < visible.Count && i < RowLimit; i++) rows.Add(MakeRow(visible[i]));

        if (status)
        {
            long bytes = 0;
            for (int i = 0; i < visible.Count; i++) bytes += visible[i].Size;
            string noun = total == 1 ? " movie" : " movies";
            status.text = query.Length == 0
                ? total + noun + " · " + FormatSize(bytes)
                : visible.Count + " of " + total + noun + " · " + FormatSize(bytes);
            if (visible.Count > RowLimit) status.text += " · showing first " + RowLimit;
        }
    }

    GameObject MakeRow(MovieEntry entry)
    {
        var rect = Rect("Movie " + entry.FileName, listContent);
        rect.sizeDelta = new Vector2(0, 46);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1, new Color(1, 1, 1, 0.9f));
        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = 46;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = GachaViewerTheme.Tints;
        button.onClick.AddListener(() => Select(entry));

        var rowTitle = Label("Title", rect, entry.DisplayName, 15, TextAnchor.MiddleLeft);
        rowTitle.rectTransform.anchorMin = new Vector2(0, 0.45f);
        rowTitle.rectTransform.anchorMax = new Vector2(1, 1);
        rowTitle.rectTransform.offsetMin = new Vector2(10, 0);
        rowTitle.rectTransform.offsetMax = new Vector2(-10, -2);
        rowTitle.color = GachaViewerTheme.ButtonText;
        var subtitle = Label("Subtitle", rect, entry.CategoryName + " · " + FormatSize(entry.Size), 11, TextAnchor.MiddleLeft);
        subtitle.rectTransform.anchorMin = new Vector2(0, 0);
        subtitle.rectTransform.anchorMax = new Vector2(1, 0.45f);
        subtitle.rectTransform.offsetMin = new Vector2(10, 2);
        subtitle.rectTransform.offsetMax = new Vector2(-10, 0);
        subtitle.color = new Color(0.35f, 0.3f, 0.25f, 1);
        return rect.gameObject;
    }

    void Select(MovieEntry entry)
    {
        selected = entry;
        title.text = entry.DisplayName;
        meta.text = entry.CategoryName + " · " + entry.FileName;
        details.text = "Reading " + entry.FileName + "...";
        detailStatus.text = entry.AssetName;
        SetButtons(false);

        if (!entry.IsDownloaded)
        {
            details.text = "This movie is not on disk.\n\n" + entry.Path;
            detailStatus.text = "Missing payload.";
            return;
        }

        UsmMovie movie = Probe(entry);
        if (movie == null)
        {
            details.text = "Could not read this movie.\n\n" + ProbeError(entry);
            detailStatus.text = "Unreadable container.";
            return;
        }

        details.text = Describe(entry, movie);
        detailStatus.text = movie.Video.Count > 0
            ? "Ready to extract to " + OutputFolder
            : "No video stream found.";
        SetButtons(movie.Video.Count > 0);
        if (extractAlphaButton) extractAlphaButton.gameObject.SetActive(movie.HasAlpha);

        if (detailsScroll)
        {
            Canvas.ForceUpdateCanvases();
            detailsScroll.verticalNormalizedPosition = 1f;
        }
    }

    void SetButtons(bool enabled)
    {
        if (extractButton) extractButton.interactable = enabled;
        if (extractAlphaButton) extractAlphaButton.interactable = enabled;
        if (folderButton) folderButton.interactable = true;
    }

    UsmMovie Probe(MovieEntry entry)
    {
        if (probes.TryGetValue(entry.AssetName, out var cached)) return cached;
        string path = entry.Path;
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            probeErrors[entry.AssetName] = "The payload file is missing.";
            return null;
        }

        if (UsmReader.TryRead(path, out var movie, out string error))
        {
            movie.Name = entry.AssetName;
            probes[entry.AssetName] = movie;
            return movie;
        }

        probeErrors[entry.AssetName] = error ?? "Unknown error.";
        return null;
    }

    string ProbeError(MovieEntry entry) =>
        probeErrors.TryGetValue(entry.AssetName, out string error) ? error : "Unknown error.";

    static string Describe(MovieEntry entry, UsmMovie movie)
    {
        var text = new StringBuilder(512);
        text.Append(entry.AssetName).Append('\n');
        text.Append(FormatSize(entry.Size)).Append(" on disk\n");

        for (int i = 0; i < movie.Video.Count; i++)
        {
            var track = movie.Video[i];
            text.Append('\n').Append(i == 0 ? "Video" : "Video " + i).Append(" · ").Append(track.CodecName)
                .Append(" · ").Append(track.Width).Append('x').Append(track.Height);
            if (track.FrameRate > 0) text.Append(" · ").Append(track.FrameRate.ToString("0.###")).Append(" fps");
            if (track.Frames > 0) text.Append(" · ").Append(track.Frames).Append(" frames");
            if (track.Duration > 0) text.Append(" · ").Append(track.Duration.ToString("0.0")).Append(" s");
            if (track.HasAlpha) text.Append(" · alpha plane");
            text.Append('\n');
        }

        for (int i = 0; i < movie.Audio.Count; i++)
        {
            var track = movie.Audio[i];
            text.Append('\n').Append(movie.Audio.Count == 1 ? "Audio" : "Audio " + i)
                .Append(" · ").Append(track.CodecName);
            if (track.SampleRate > 0) text.Append(" · ").Append(track.SampleRate).Append(" Hz");
            if (track.Channels > 0) text.Append(" · ").Append(track.Channels).Append(" ch");
            if (track.Duration > 0) text.Append(" · ").Append(track.Duration.ToString("0.0")).Append(" s");
            text.Append('\n');
        }

        if (movie.Video.Count > 0)
        {
            text.Append('\n').Append(movie.Video[0].PlaybackNote).Append('\n');
            text.Append("Extract writes the raw ").Append(movie.Video[0].CodecName)
                .Append(" stream (").Append(movie.Video[0].Extension).Append(") for an external player.\n");
        }
        if (movie.Audio.Count > 0)
            text.Append("Audio is not extracted: HCA inside USM uses a key the game's AWB does not.\n");
        return text.ToString();
    }

    void Extract(int track)
    {
        if (selected == null) return;
        var movie = Probe(selected);
        if (movie == null)
        {
            detailStatus.text = "Nothing to extract.";
            return;
        }

        try
        {
            string file = UsmReader.ExtractVideo(movie, track, OutputFolder);
            detailStatus.text = "Wrote " + file;
        }
        catch (Exception exception)
        {
            detailStatus.text = "Extract failed: " + exception.Message;
        }
    }

    void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(OutputFolder);
            Application.OpenURL("file://" + OutputFolder.Replace('\\', '/'));
            detailStatus.text = OutputFolder;
        }
        catch (Exception exception)
        {
            detailStatus.text = "Could not open the folder: " + exception.Message;
        }
    }

    static string FormatSize(long bytes)
    {
        if (bytes <= 0) return "0 MB";
        if (bytes < 1024 * 1024) return (bytes / 1024f).ToString("0.0") + " KB";
        if (bytes < 1024L * 1024 * 1024) return (bytes / (1024f * 1024f)).ToString("0.0") + " MB";
        return (bytes / (1024f * 1024f * 1024f)).ToString("0.00") + " GB";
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
