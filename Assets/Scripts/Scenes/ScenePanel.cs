using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Scenes tab is authored as a 380 px list with a page control and an "Unload Scene"
/// button, but its button only destroyed the prop object and its rows loaded through
/// LoadProp, which unloads every bundle and leaves the current character without materials.
/// This attaches to the authored panel, routes the button to UnloadSceneProp and reports
/// which scene is loaded. The list itself is populated by UmaViewerUI.LoadMapPanel.
/// </summary>
public sealed class ScenePanel : MonoBehaviour
{
    Text title, status;
    Button unload;
    Font font;
    UmaDatabaseEntry shown;
    int catalogCount = -1;
    bool initialized;

    public static ScenePanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Scenes)
        {
            owner.Scenes.Initialize(owner);
            return owner.Scenes;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        if (!panels)
        {
            Debug.LogError("[Scenes] Missing Canvas/UI/Panels.");
            return null;
        }

        Transform existing = panels.Find("Scenes");
        if (!existing)
        {
            Debug.LogError("[Scenes] The authored Scenes panel is missing; the tab has no list to fill.");
            return null;
        }

        var panel = existing.GetComponent<ScenePanel>() ?? existing.gameObject.AddComponent<ScenePanel>();
        panel.Initialize(owner);
        owner.Scenes = panel;
        if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        Build();
        initialized = true;
        Refresh();
    }

    void OnEnable() => Refresh();

    void Update()
    {
        var builder = UmaViewerBuilder.Instance;
        if (builder && builder.LoadedScene != shown) Refresh();
    }

    public void SetCatalogCount(int count)
    {
        catalogCount = count;
        Refresh();
    }

    void UnloadScene()
    {
        var builder = UmaViewerBuilder.Instance;
        if (builder) builder.UnloadSceneProp();
        Refresh();
    }

    void Build()
    {
        // The authored button still carries a persistent UnloadProp call, which only
        // destroys the GameObject. Replace the event so the bundle is released too.
        var button = transform.Find("Panel/Button");
        unload = button ? button.GetComponent<Button>() : null;
        if (unload)
        {
            unload.onClick = new Button.ButtonClickedEvent();
            unload.onClick.AddListener(UnloadScene);
            var label = unload.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label)
            {
                label.text = "Unload Scene";
                label.color = UmaViewerPanelStyle.TextPrimary;
            }
        }
        else
        {
            Debug.LogWarning("[Scenes] The authored Unload Scene button was not found.");
        }

        // The code header used to float over the top bar. The authored list stops at y=90, so
        // the title and status share a matching translucent white strip just under it instead.
        var list = transform.Find("Scene List") as RectTransform;
        if (list) list.offsetMin = new Vector2(list.offsetMin.x, 114);

        var infoStrip = Rect("InfoStrip", transform);
        infoStrip.anchorMin = Vector2.zero;
        infoStrip.anchorMax = Vector2.zero;
        infoStrip.pivot = Vector2.zero;
        infoStrip.sizeDelta = new Vector2(380, 24);
        infoStrip.anchoredPosition = new Vector2(0, 90);
        UmaViewerPanelStyle.ApplyListSurface(infoStrip.gameObject.AddComponent<Image>());

        title = Label("Title", infoStrip, "Scenes", 13, TextAnchor.MiddleLeft);
        var titleRect = title.rectTransform;
        titleRect.anchorMin = Vector2.zero;
        titleRect.anchorMax = Vector2.zero;
        titleRect.pivot = Vector2.zero;
        titleRect.sizeDelta = new Vector2(200, 20);
        titleRect.anchoredPosition = new Vector2(12, 2);

        status = Label("Status", infoStrip, "", 11, TextAnchor.MiddleRight);
        var statusRect = status.rectTransform;
        statusRect.anchorMin = Vector2.zero;
        statusRect.anchorMax = Vector2.zero;
        statusRect.pivot = Vector2.zero;
        statusRect.sizeDelta = new Vector2(168, 20);
        statusRect.anchoredPosition = new Vector2(200, 2);
        status.color = UmaViewerPanelStyle.TextMuted;
    }

    void Refresh()
    {
        var builder = UmaViewerBuilder.Instance;
        shown = builder ? builder.LoadedScene : null;

        if (title)
            title.text = shown == null ? "Scenes" : "Scenes · " + ShortName(shown.Name);
        if (status)
        {
            if (catalogCount < 0) status.text = shown == null ? string.Empty : "loaded";
            else if (shown == null) status.text = catalogCount.ToString("N0") + " scenes";
            else status.text = catalogCount.ToString("N0") + " · " + SceneCatalog.CategoryName(SceneCatalog.CategoryOf(shown.Name));
        }
        if (unload) unload.interactable = shown != null;
    }

    static string ShortName(string name)
    {
        if (string.IsNullOrEmpty(name)) return string.Empty;
        int slash = name.LastIndexOf('/');
        if (slash >= 0) name = name.Substring(slash + 1);
        return name.Length <= 28 ? name : name.Substring(0, 25) + "...";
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
        text.color = UmaViewerPanelStyle.TextPrimary;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
