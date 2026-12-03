using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Normal single/multi-draw result presentation. Content comes from the explicit local
/// preview request; no account, RNG or purchase state is consulted. Layout is viewer UI,
/// not a claim to reproduce PartsGachaResultPanel's authored geometry.
/// </summary>
public sealed class GachaResultOverlay : MonoBehaviour
{
    const string CompletionCut = "gac_chr_result_001";
    readonly List<UmaUIContainer> tiles = new List<UmaUIContainer>();
    readonly List<Sprite> ownedSprites = new List<Sprite>();
    readonly Dictionary<int, Sprite> thumbnails = new Dictionary<int, Sprite>();
    readonly HashSet<int> thumbnailWarnings = new HashSet<int>();
    UmaViewerUI owner;
    Func<GachaReplayEntry, Sprite> fallbackIcon;
    RectTransform root, viewport, content;
    GridLayoutGroup grid;
    Text heading;
    int resultCount, lastColumns = -1;
    float lastWidth = -1, lastHeight = -1;

    public bool IsVisible => root && root.gameObject.activeSelf;
    public int ResultCount => resultCount;
    public Button ContinueButton { get; private set; }
    public IReadOnlyList<string> TileLabels => tiles.Select(tile => tile.Name).ToArray();

    public static bool IsCompletionCut(string currentCutName)
        => !string.IsNullOrEmpty(currentCutName)
            && currentCutName.EndsWith(CompletionCut, StringComparison.Ordinal);

    public static int ColumnsForWidth(float width, int count)
    {
        if (count <= 1) return count == 1 ? 1 : 0;
        return width < 900 ? 2 : 5;
    }

    public static string ResultText(GachaReplayEntry entry, int index)
    {
        if (entry == null) throw new ArgumentNullException(nameof(entry));
        string character = entry.Character?.GetName() ?? entry.DisplayName ?? ("Character " + entry.CharaId);
        string title = string.IsNullOrWhiteSpace(entry.TitleName) ? entry.DisplayName : entry.TitleName;
        return $"{index + 1}. {character}\n{title}\n{new string('★', Math.Max(0, entry.Rarity))}\nCard {entry.CardId}";
    }

    public static GachaResultOverlay Create(UmaViewerUI owner, Transform parent, Action onContinue,
        Func<GachaReplayEntry, Sprite> fallbackIcon = null)
    {
        if (!owner) throw new ArgumentNullException(nameof(owner));
        if (!parent) throw new ArgumentNullException(nameof(parent));
        if (onContinue == null) throw new ArgumentNullException(nameof(onContinue));
        if (!owner.UmaContainerLivePrefab || !owner.LiveSelectPannel)
            throw new InvalidOperationException("Result UI requires the existing live-card and selector-surface prefabs.");

        var go = new GameObject("Gacha results", typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        var overlay = go.AddComponent<GachaResultOverlay>();
        overlay.owner = owner;
        overlay.fallbackIcon = fallbackIcon;
        go.transform.SetParent(parent, false);
        overlay.root = (RectTransform)go.transform;
        Stretch(overlay.root);
        var backing = go.AddComponent<Image>();
        GachaViewerTheme.Panel(backing, owner.LiveSelectPannel.GetComponent<Image>());
        backing.raycastTarget = true;
        overlay.Build(onContinue);
        go.SetActive(false);
        return overlay;
    }

    void Build(Action onContinue)
    {
        var template = owner.UmaContainerLivePrefab.GetComponent<UmaUIContainer>();
        heading = Label("Heading", root, template.Text);
        heading.fontSize = 22;
        heading.alignment = TextAnchor.MiddleCenter;
        SetRect(heading.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(12, -58), new Vector2(-12, -10));

        var scrollRect = Rect("Result scroll", root);
        SetRect(scrollRect, Vector2.zero, Vector2.one, new Vector2(12, 64), new Vector2(-12, -64));
        var scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        viewport = Rect("Viewport", scrollRect);
        Stretch(viewport);
        var viewportImage = viewport.gameObject.AddComponent<Image>();
        viewportImage.color = new Color(1, 1, 1, 0.002f); // Required raycast target, visually transparent.
        viewport.gameObject.AddComponent<RectMask2D>();
        content = Rect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1);
        content.offsetMin = content.offsetMax = Vector2.zero;
        grid = content.gameObject.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.spacing = new Vector2(12, 12);
        grid.padding = new RectOffset(8, 8, 8, 8);
        grid.childAlignment = TextAnchor.UpperCenter;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport;
        scroll.content = content;

        ContinueButton = Button("Continue", root, template, owner.LiveSelectPannel.GetComponent<Image>(), () => onContinue());
        var buttonRect = ContinueButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1, 0);
        buttonRect.anchorMax = new Vector2(1, 0);
        buttonRect.pivot = new Vector2(1, 0);
        buttonRect.sizeDelta = new Vector2(180, 44);
        buttonRect.anchoredPosition = new Vector2(-16, 12);
    }

    public void Show(IReadOnlyList<GachaReplayEntry> entries)
    {
        if (entries == null || entries.Count == 0) { Hide(); return; }
        if (IsVisible && resultCount == entries.Count) return;
        ClearTiles();
        resultCount = entries.Count;
        heading.text = entries.Count == 1 ? "Summon result" : $"Summon results · {entries.Count}";
        for (int i = 0; i < entries.Count; i++) CreateTile(entries[i], i);
        lastColumns = -1;
        root.gameObject.SetActive(true);
        root.SetAsLastSibling();
        UpdateLayout();
    }

    public void Hide()
    {
        if (root) root.gameObject.SetActive(false);
    }

    void CreateTile(GachaReplayEntry entry, int index)
    {
        var tile = Instantiate(owner.UmaContainerLivePrefab, content).GetComponent<UmaUIContainer>();
        tile.gameObject.name = $"Result {index + 1} / card {entry.CardId}";
        tile.Name = ResultText(entry, index);
        tile.Text.alignment = TextAnchor.UpperCenter;
        tile.Text.horizontalOverflow = HorizontalWrapMode.Wrap;
        tile.Text.verticalOverflow = VerticalWrapMode.Truncate;
        tile.Text.resizeTextForBestFit = false;
        tile.Text.fontSize = resultCount == 1 ? 18 : 14;
        tile.Text.rectTransform.localScale = Vector3.one;
        tile.Image.preserveAspect = true;
        tile.Image.sprite = Thumbnail(entry);
        tile.Image.rectTransform.localScale = Vector3.one;
        Stretch(tile.Image.rectTransform, 8, 8, 8, resultCount == 1 ? 116 : 98);
        var textRect = tile.Text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = new Vector2(1, 0);
        textRect.offsetMin = new Vector2(8, 8);
        textRect.offsetMax = new Vector2(-8, resultCount == 1 ? 110 : 92);
        if (tile.ToggleImage) tile.ToggleImage.enabled = false;
        if (tile.Button) tile.Button.interactable = false; // Result cards are informational, not another draw.
        var background = tile.transform.Find("Image_BG") as RectTransform;
        if (background) Stretch(background, 2, 2, 2, 2);
        tiles.Add(tile);
    }

    Sprite Thumbnail(GachaReplayEntry entry)
    {
        if (thumbnails.TryGetValue(entry.CardId, out var cached)) return cached;
        if (entry.ThumbnailEntry != null)
        {
            try
            {
                // This is the exact catalog-resolved local thumbnail, never a card-ID path guess.
                var bundle = UmaAssetManager.LoadAssetBundle(entry.ThumbnailEntry, true);
                var texture = bundle ? bundle.LoadAllAssets<Texture2D>().FirstOrDefault() : null;
                if (texture)
                {
                    var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f), 100);
                    ownedSprites.Add(sprite);
                    thumbnails.Add(entry.CardId, sprite);
                    return sprite;
                }
            }
            catch (Exception error)
            {
                if (thumbnailWarnings.Add(entry.CardId))
                    Debug.LogWarning($"[GachaResults] Thumbnail unavailable for card {entry.CardId}; using the existing costume icon. {error.Message}");
            }
        }
        Sprite fallback = fallbackIcon?.Invoke(entry);
        if (!fallback && UmaViewerMain.Instance)
            fallback = GachaReplayPanel.ResolveOutfitIcon(entry, UmaViewerMain.Instance.Costumes, owner.CostumeIconDefault);
        if (!fallback) fallback = owner.CostumeIconDefault;
        thumbnails.Add(entry.CardId, fallback);
        return fallback;
    }

    void Update()
    {
        if (IsVisible) UpdateLayout();
    }

    void UpdateLayout()
    {
        if (!root || resultCount == 0) return;
        float width = viewport.rect.width, height = viewport.rect.height;
        int columns = ColumnsForWidth(width, resultCount);
        if (columns == lastColumns && Mathf.Approximately(width, lastWidth) && Mathf.Approximately(height, lastHeight)) return;
        lastColumns = columns;
        lastWidth = width;
        lastHeight = height;
        grid.constraintCount = columns;
        float available = Mathf.Max(120, width - grid.padding.horizontal - grid.spacing.x * (columns - 1));
        float cellWidth = Mathf.Clamp(available / columns, resultCount == 1 ? 220 : 140, resultCount == 1 ? 360 : 250);
        grid.cellSize = new Vector2(cellWidth, cellWidth * (resultCount == 1 ? 1.45f : 1.55f));
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    void ClearTiles()
    {
        foreach (var tile in tiles)
            if (tile) DestroyOwned(tile.gameObject);
        tiles.Clear();
        thumbnails.Clear();
        foreach (var sprite in ownedSprites)
            if (sprite) DestroyOwned(sprite);
        ownedSprites.Clear();
    }

    void OnDestroy()
    {
        ClearTiles();
    }

    static void DestroyOwned(UnityEngine.Object value)
    {
        if (Application.isPlaying) Destroy(value);
        else DestroyImmediate(value);
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Stretch(RectTransform rect, float left = 0, float top = 0, float right = 0, float bottom = 0)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    static void SetRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    static Text Label(string name, Transform parent, Text source)
    {
        var label = Rect(name, parent).gameObject.AddComponent<Text>();
        label.font = source.font;
        label.fontStyle = source.fontStyle;
        label.color = source.color;
        label.supportRichText = false;
        label.raycastTarget = false;
        return label;
    }

    static Button Button(string name, Transform parent, UmaUIContainer source, Image surface, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, source.Text);
        label.text = name;
        GachaViewerTheme.Button(button, image, label, surface);
        label.alignment = TextAnchor.MiddleCenter;
        Stretch(label.rectTransform);
        button.onClick.AddListener(action);
        return button;
    }
}
