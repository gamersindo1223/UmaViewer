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
        var background = rect.gameObject.AddComponent<Image>();
        if (name == "Model") ApplyDetailSurface(background);
        else ApplyListSurface(background);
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
                string text = row.TryGetComponent<UmaUIContainer>(out var item) ? item.Name : row.GetComponentInChildren<Text>(true).text;
                bool match = text.IndexOf(value.Trim().Replace('_', ' '), StringComparison.OrdinalIgnoreCase) >= 0;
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
        var library = Column("Library", 0, 0);
        var center = Column("Model", 0, 1);
        var live = Column("Full Live", 1, 1);
        float width = ui.CharactersList ? ((RectTransform)ui.CharactersList.transform).rect.width : DefaultSidebarWidth;
        library.offsetMax = new Vector2(width, -8);
        live.offsetMin = new Vector2(-DefaultSidebarWidth, 8);
        Stretch(center, width + PanelGap, 8, DefaultSidebarWidth + PanelGap, 8);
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
                Row(models, entry.model, entry.model.Replace('_', ' '), null, () => SelectModel(entry));
            foreach (var entry in lives.Where(e => e.MusicId > 0 && e.MemberCount > 0).OrderBy(e => e.MusicId))
                Row(songs, entry.MusicId.ToString(), entry.MusicId + "  " + entry.SongName, entry.Icon, () => SelectSong(entry));
        }
        catch (Exception error) { status.text = error.Message; }
    }

    void Row(Transform parent, string id, string text, Sprite icon, UnityEngine.Events.UnityAction action)
    {
        var row = CreateListRow(ui, parent, id, text, null, icon, 54, font, action, out var label);
        if (label) label.resizeTextForBestFit = true;
        if (row.TryGetComponent<UmaUIContainer>(out var item) && item.Button)
            item.Button.onClick.AddListener(() => ui.HighlightChildImage(parent, item));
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

    [Serializable]
    internal sealed class Source
    {
        public string gameName, gamePath;
        static string Key(OfflineSlot row) => "UmaViewer.ModelSource." + row.model;
        public void Save(OfflineSlot row) => PlayerPrefs.SetString(Key(row), JsonUtility.ToJson(this));

        public static Source Read(OfflineSlot row)
        {
            row.Validate();
            try
            {
                string json = PlayerPrefs.GetString(Key(row));
#if UNITY_EDITOR
                // Keep workstation paths out of Resources and player builds.
                var file = System.IO.Path.Combine(Application.dataPath, "ExternalModels/Sources", row.model + ".json");
                if (string.IsNullOrEmpty(json) && System.IO.File.Exists(file)) json = System.IO.File.ReadAllText(file);
#endif
                if (!string.IsNullOrEmpty(json)) return JsonUtility.FromJson<Source>(json) ?? new Source();
            }
            catch (Exception e) when (e is ArgumentException || e is System.IO.IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not read local source details for " + row.model);
            }
            return new Source();
        }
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
            var source = Source.Read(entry);
            status.supportRichText = false;
            status.text = $"{source.gameName ?? "Local model"}\n{joints} mapped joints";
            if (!preview.texture) preview.texture = new RenderTexture(768, 768, 24);
            DrawPreview(prefab, entry.rotation, (RenderTexture)preview.texture);
            preview.enabled = true;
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

    // Draw the textured bind pose directly. Live camera masks and shader passes are not active in the picker.
    internal static void DrawPreview(GameObject model, Vector3 rotation, RenderTexture target)
    {
        var parts = model.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !r.forceRenderingOff).ToArray();
        var box = parts[0].bounds;
        foreach (var part in parts) box.Encapsulate(part.bounds);
        float size = Mathf.Max(box.extents.x, box.extents.y) * 1.08f;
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
            GL.LoadProjectionMatrix(Matrix4x4.Ortho(-size, size, -size, size, -depth, depth));
            GL.modelview = Matrix4x4.Scale(new Vector3(-1, 1, 1)) * Matrix4x4.Rotate(Quaternion.Euler(rotation)) * Matrix4x4.Translate(-box.center);
            foreach (var part in parts)
            {
                var mesh = part is SkinnedMeshRenderer skin ? skin.sharedMesh : part.GetComponent<MeshFilter>()?.sharedMesh;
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
