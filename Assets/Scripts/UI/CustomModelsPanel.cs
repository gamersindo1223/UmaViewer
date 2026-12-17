using System;
using System.Linq;
using Gallop.Live;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UmaViewerPanelStyle;

public sealed class CustomModelsPanel : MonoBehaviour
{
    const string Title = "Custom Models";
    UmaViewerUI ui;
    Font font;
    Text title, status, destination;
    RawImage preview;
    Button assign;
    Dropdown role;
    OfflineSlot selected;
    LiveEntry song;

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
        Stretch(root, 0, TopBarHeight, MeasureSettingsSidebar(owner) + PanelGap, 0);
        var panel = root.gameObject.AddComponent<CustomModelsPanel>();
        panel.ui = owner;
        owner.TogglablePanels.Add(root.gameObject);
        JukeboxPanel.InjectTab(owner, tabs, root.gameObject, Title, "Characters");
        var label = tabs.Find(Title)?.GetComponentInChildren<TMP_Text>(true);
        if (label)
        {
            label.enableWordWrapping = false;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12;
        }
        return panel;
    }

    void OnEnable()
    {
        if (!title) Build(UmaViewerMain.Instance.Lives);
        else if (selected != null) SelectModel(selected);
    }

    void OnDisable()
    {
        if (!preview || !preview.texture) return;
        Destroy(preview.texture);
        preview.texture = null;
        preview.enabled = false;
    }

    RectTransform Column(string name, float left, float right)
    {
        var rect = CreateRect(name, transform);
        Stretch(rect, 4, 8, 4, 8);
        rect.anchorMin = new Vector2(left, 0);
        rect.anchorMax = new Vector2(right, 1);
        ApplyDetailSurface(rect.gameObject.AddComponent<Image>());
        return rect;
    }

    static void Bar(Transform item, float top, float height, bool bottom = false)
    {
        var rect = (RectTransform)item;
        rect.anchorMin = new Vector2(0, bottom ? 0 : 1);
        rect.anchorMax = new Vector2(1, bottom ? 0 : 1);
        rect.offsetMin = new Vector2(12, bottom ? top : -top - height);
        rect.offsetMax = new Vector2(-12, bottom ? top + height : -top);
    }

    Text Label(Transform parent, string text, int size, float top, float height)
    {
        var label = CreateLabel("Label", parent, text, font, size, TextAnchor.MiddleCenter, TextPrimary);
        label.resizeTextForBestFit = true;
        label.resizeTextMaxSize = size;
        Bar(label.transform, top, height);
        return label;
    }

    RectTransform List(RectTransform parent, string hint, float bottom)
    {
        var search = CreateSearchInput(ui, parent, "Search", hint, font);
        Bar(search.transform, 54, 40);
        var content = CreateScrollView("List", parent, out var scroll);
        Stretch((RectTransform)scroll.transform, 10, 104, 10, bottom);
        var empty = Label(parent, "No matches", 16, 112, 48);
        empty.gameObject.SetActive(false);
        search.onValueChanged.AddListener(value =>
        {
            int count = 0;
            foreach (Transform row in content)
            {
                bool match = row.GetComponentInChildren<Text>(true).text.IndexOf(value.Trim().Replace('_', ' '), StringComparison.OrdinalIgnoreCase) >= 0;
                row.gameObject.SetActive(match);
                if (match) count++;
            }
            empty.gameObject.SetActive(count == 0);
            scroll.verticalNormalizedPosition = 1;
        });
        return content;
    }

    void Build(System.Collections.Generic.IEnumerable<LiveEntry> lives)
    {
        font = ResolveFont(ui);
        var library = Column("Library", 0, .27f);
        var center = Column("Model", .27f, .69f);
        var live = Column("Full Live", .69f, 1);
        title = Label(center, "Choose a model", 24, 12, 48);
        status = Label(center, "Select a local rig to preview it here.", 16, 68, 76);
        var frame = CreateRect("Frame", center);
        Stretch(frame, 8, 148, 8, 12);
        var image = CreateRect("Preview", frame);
        preview = image.gameObject.AddComponent<RawImage>();
        preview.enabled = false;
        preview.raycastTarget = false;
        var fit = image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = 1;

        var models = List(library, "Search models", 12);
        var songs = List(live, "Song name or ID", 180);
        Label(live, "Full Live", 20, 8, 42);
        destination = Label(live, "Choose a song", 16, 0, 52);
        Bar(destination.transform, 120, 52, true);
        role = Instantiate(ui.LiveSelectPannel.transform.Find("LiveMode").GetComponent<Dropdown>(), live);
        role.name = "Role";
        role.onValueChanged = new Dropdown.DropdownEvent();
        role.ClearOptions();
        role.interactable = false;
        Bar(role.transform, 68, 44, true);
        assign = CreateActionButton("Assign", live, "Assign & open Full Live", font, Assign, 16);
        Bar(assign.transform, 12, 48, true);
        assign.interactable = false;

        try
        {
            var entries = OfflineLiveVisual.LocalCatalog().Models(0);
            Label(library, $"Local models ({entries.Count})", 20, 8, 42);
            if (entries.Count == 0)
            {
                title.text = "No registered models";
                status.text = "In Edit mode, select a rig in Assets/ExternalModels, then use Tools > Live > Offline models > Register selected rig.";
                return;
            }
            foreach (var entry in entries)
                Row(models, entry.model, entry.model.Replace('_', ' '), () => SelectModel(entry));
            foreach (var entry in lives.Where(e => e.MusicId > 0 && e.MemberCount > 0).OrderBy(e => e.MusicId))
                Row(songs, entry.MusicId.ToString(), entry.MusicId + "  " + entry.SongName, () => SelectSong(entry));
        }
        catch (Exception error) { status.text = error.Message; }
    }

    void Row(Transform parent, string id, string text, UnityEngine.Events.UnityAction action)
    {
        var button = CreateActionButton(id, parent, text, font, action, 16);
        var label = button.GetComponentInChildren<Text>();
        label.supportRichText = false;
        label.resizeTextForBestFit = true;
        ((RectTransform)button.transform).sizeDelta = new Vector2(0, 48);
    }

    void SelectSong(LiveEntry entry)
    {
        song = entry;
        destination.text = entry.MusicId + "  " + entry.SongName;
        role.ClearOptions();
        role.AddOptions(Enumerable.Range(1, entry.MemberCount).Select(i => $"Role {i:00}").ToList());
        role.interactable = true;
        assign.interactable = selected != null;
    }

    void SelectModel(OfflineSlot entry)
    {
        title.text = entry.model.Replace('_', ' ');
        selected = null;
        assign.interactable = preview.enabled = false;
        try
        {
            var prefab = OfflineLiveVisual.LoadPrefab(entry);
            OfflineLiveVisual.ValidatePrefab(prefab);
            int joints = OfflineAvatarPose.ValidateTarget(prefab.transform, entry);
            selected = entry;
            assign.interactable = song != null;
            status.text = $"{joints} mapped joints\nVisual only. The native cast keeps its voices and outfits.";
            RenderPreview(prefab, entry);
        }
        catch (Exception error)
        {
            status.text = (selected == null ? "Unavailable: " : "Preview unavailable: ") + error.Message;
        }
    }

    void Assign()
    {
        if (selected == null || song == null) return;
        try { ui.OpenCustomLive(song, role.value + 1, selected.model); }
        catch (Exception error) { status.text = error.Message; }
    }

    // One isolated draw per selection. Never replace the viewer's current character or camera.
    void RenderPreview(GameObject prefab, OfflineSlot entry)
    {
        var root = new GameObject("Custom model preview");
        root.SetActive(false);
        try
        {
            var model = Instantiate(prefab, root.transform, false);
            model.transform.localRotation = Quaternion.Euler(entry.rotation) * model.transform.localRotation;
            foreach (var animator in model.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
            var view = new GameObject("Preview camera");
            view.transform.SetParent(root.transform, false);
            var camera = view.AddComponent<Camera>();
            camera.enabled = false;
            root.SetActive(true);
            if (!preview.texture) preview.texture = new RenderTexture(768, 768, 24);
            DrawPreview(model, camera, (RenderTexture)preview.texture);
            preview.enabled = true;
        }
        finally { root.SetActive(false); Destroy(root); }
    }

    internal static void DrawPreview(GameObject model, Camera camera, RenderTexture target)
    {
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.clear;
        camera.cullingMask = 1 << 31;
        Bounds? bounds = null;
        var block = new MaterialPropertyBlock();
        block.SetVector("_OriginalDirectionalLightDir", Vector3.forward);
        foreach (var part in model.GetComponentsInChildren<Renderer>())
        {
            if (!part.enabled) continue;
            part.gameObject.layer = 31;
            part.SetPropertyBlock(block);
            if (part is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
            var total = bounds ?? part.bounds;
            total.Encapsulate(part.bounds);
            bounds = total;
        }
        var box = bounds.Value;
        float size = Mathf.Max(box.extents.x, box.extents.y) * 1.08f;
        if (!(size > 0) || float.IsInfinity(size)) throw new ArgumentException("Invalid preview bounds.");
        camera.orthographicSize = size;
        camera.farClipPlane = 2 * (size + box.extents.z) + 1;
        camera.transform.SetPositionAndRotation(box.center + Vector3.forward * (size + box.extents.z + .5f), Quaternion.Euler(0, 180, 0));
        camera.targetTexture = target;
        try
        {
            // Live materials use UniversalForward. The built-in viewer cannot select that pass.
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline) camera.Render();
            else camera.RenderWithShader(Shader.Find("Unlit/Texture"), "");
        }
        finally { camera.targetTexture = null; }
    }
}
