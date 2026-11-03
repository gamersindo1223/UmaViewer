using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Unity-Project-browser-style explorer over the game's bundle database (meta).
/// Browse by UmaFileType category, search, inspect entries, load bundles,
/// preview contained assets and instantiate them into the scene.
/// </summary>
public class UmaAssetExplorer : EditorWindow
{
    const float RowHeight = 20f;
    const float HeaderHeight = 22f;
    const float CategoryWidth = 220f;
    const float DetailHeight = 260f;

    Dictionary<string, UmaDatabaseEntry> _all;
    readonly Dictionary<UmaFileType, int> _counts = new Dictionary<UmaFileType, int>();
    List<UmaDatabaseEntry> _filtered = new List<UmaDatabaseEntry>();

    UmaFileType? _typeFilter;
    string _search = "";
    bool _localOnly;
    bool _missingOnly;
    bool _sortBySize;

    Vector2 _categoryScroll;
    Vector2 _listScroll;
    Vector2 _detailScroll;
    Vector2 _contentScroll;

    UmaDatabaseEntry _selected;
    UmaDatabaseEntry _loadedEntry;
    AssetBundle _loadedBundle;
    List<string> _bundleAssetNames;
    string _selectedAssetName;
    Object _previewObject;
    string _previewText;
    bool _loadedRecursive;

    string _status = "Not initialized";
    string _dataError = "";
    string _dataSource = "";

    GUIStyle _rowStyle;
    GUIStyle _rowSelectedStyle;
    GUIStyle _rowEvenStyle;

    [MenuItem("Uma/Asset Explorer")]
    public static void Open()
    {
        var win = GetWindow<UmaAssetExplorer>("Uma Asset Explorer");
        win.minSize = new Vector2(760f, 480f);
    }

    void OnEnable()
    {
        RefreshData();
        RebuildFilter();
    }

    // ---------------------------------------------------------------- data

    void RefreshData()
    {
        _dataError = "";
        _dataSource = "";

        // Prefer the live viewer instance (play mode) so we share its cache.
        var main = UmaViewerMain.Instance;
        if (main != null && main.AbList != null && main.AbList.Count > 0)
        {
            _all = main.AbList;
            _dataSource = "UmaViewerMain (running)";
            BuildCounts();
            return;
        }

        try
        {
            if (Config.Instance == null)
                Config.Instance = new Config();

            var controller = UmaDatabaseController.Instance;
            if (controller.MetaEntries == null || controller.MetaEntries.Count == 0)
            {
                _all = null;
                _dataError = "Meta database not available.\n" +
                             "Check Config.json MainPath (currently: '" + Config.Instance.MainPath + "')\n" +
                             "It must contain the 'meta' file and 'dat/' folder.";
                return;
            }

            _all = controller.MetaEntries;
            _dataSource = "UmaDatabaseController (editor)";
            BuildCounts();
        }
        catch (Exception e)
        {
            _all = null;
            _dataError = "Failed to initialize database: " + e.Message;
        }
    }

    void BuildCounts()
    {
        _counts.Clear();
        foreach (var e in _all.Values)
        {
            _counts.TryGetValue(e.Type, out int n);
            _counts[e.Type] = n + 1;
        }
    }

    void RebuildFilter()
    {
        if (_all == null)
        {
            _filtered = new List<UmaDatabaseEntry>();
            return;
        }

        IEnumerable<UmaDatabaseEntry> q = _all.Values;

        if (_typeFilter.HasValue)
            q = q.Where(e => e.Type == _typeFilter.Value);

        if (!string.IsNullOrEmpty(_search))
            q = q.Where(e => e.Name.IndexOf(_search, StringComparison.OrdinalIgnoreCase) >= 0);

        if (_localOnly && !_missingOnly)
            q = q.Where(e => File.Exists(e.Path));
        else if (_missingOnly && !_localOnly)
            q = q.Where(e => !File.Exists(e.Path));

        _filtered = _sortBySize
            ? q.OrderByDescending(e => e.Size).ToList()
            : q.OrderBy(e => e.Name, StringComparer.Ordinal).ToList();
    }

    // ---------------------------------------------------------------- gui

    void OnGUI()
    {
        EnsureStyles();
        DrawToolbar();

        if (_all == null)
        {
            DrawNoData();
            return;
        }

        EditorGUILayout.BeginHorizontal();

        DrawCategoryColumn();

        EditorGUILayout.BeginVertical();

        // list on top, details below (like the project browser's bottom pane)
        Rect listRect = GUILayoutUtility.GetRect(1f, 10000f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        var detail = new Rect(listRect.x, listRect.yMax - DetailHeight, listRect.width, DetailHeight);
        listRect = new Rect(listRect.x, listRect.y, listRect.width, listRect.height - DetailHeight);

        DrawList(listRect);
        DrawDetails(detail);

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();

        DrawStatusBar();
    }

    void EnsureStyles()
    {
        if (_rowStyle != null) return;

        _rowStyle = new GUIStyle(EditorStyles.label)
        {
            clipping = TextClipping.Clip,
            margin = new RectOffset(),
            padding = new RectOffset(6, 6, 2, 2),
            alignment = TextAnchor.MiddleLeft,
        };
        _rowSelectedStyle = new GUIStyle(_rowStyle)
        {
            normal = { textColor = Color.white },
        };
        _rowEvenStyle = new GUIStyle(_rowStyle);
    }

    void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        EditorGUILayout.LabelField("Search", GUILayout.Width(44f));
        string search = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.Width(230f));
        if (search != _search)
        {
            _search = search;
            RebuildFilter();
        }

        EditorGUILayout.LabelField("Type", GUILayout.Width(34f));
        var options = new List<string> { "All" };
        options.AddRange(Enum.GetNames(typeof(UmaFileType)));
        int selected = _typeFilter.HasValue ? (int)_typeFilter.Value + 1 : 0;
        int next = EditorGUILayout.Popup(selected, options.ToArray(), EditorStyles.toolbarPopup, GUILayout.Width(160f));
        UmaFileType? newFilter = next == 0 ? (UmaFileType?)null : (UmaFileType)(next - 1);
        if (newFilter != _typeFilter)
        {
            _typeFilter = newFilter;
            RebuildFilter();
        }

        bool sort = GUILayout.Toggle(_sortBySize, "By size", EditorStyles.toolbarButton);
        if (sort != _sortBySize) { _sortBySize = sort; RebuildFilter(); }

        bool local = GUILayout.Toggle(_localOnly, "Local only", EditorStyles.toolbarButton);
        if (local != _localOnly) { _localOnly = local; _missingOnly &= !local; RebuildFilter(); }

        bool missing = GUILayout.Toggle(_missingOnly, "Missing only", EditorStyles.toolbarButton);
        if (missing != _missingOnly) { _missingOnly = missing; _localOnly &= !missing; RebuildFilter(); }

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
        {
            RefreshData();
            RebuildFilter();
        }
        if (GUILayout.Button("Open Config.json", EditorStyles.toolbarButton))
        {
            EditorUtility.OpenWithDefaultApp(Config.configPath);
        }

        EditorGUILayout.EndHorizontal();
    }

    void DrawNoData()
    {
        EditorGUILayout.HelpBox(_dataError, MessageType.Warning);

        if (GUILayout.Button("Retry", GUILayout.Width(120f)))
        {
            RefreshData();
            RebuildFilter();
        }
    }

    void DrawCategoryColumn()
    {
        EditorGUILayout.BeginVertical(GUILayout.Width(CategoryWidth));

        GUILayout.Label($"Categories  ({_all.Count} entries)", EditorStyles.boldLabel);

        _categoryScroll = EditorGUILayout.BeginScrollView(_categoryScroll);

        DrawCategoryItem(null, "All", _all.Count);

        foreach (UmaFileType type in Enum.GetValues(typeof(UmaFileType)))
        {
            if (!_counts.TryGetValue(type, out int count) || count == 0) continue;
            DrawCategoryItem(type, type.ToString(), count);
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        GUILayout.Box("", GUILayout.Width(1f), GUILayout.ExpandHeight(true));
    }

    void DrawCategoryItem(UmaFileType? type, string label, int count)
    {
        bool active = _typeFilter.Equals(type);
        var style = active ? EditorStyles.boldLabel : EditorStyles.label;
        var rect = EditorGUILayout.GetControlRect(GUILayout.Height(RowHeight));

        if (active)
            EditorGUI.DrawRect(rect, new Color(0.24f, 0.48f, 0.9f, 0.35f));

        rect.x += 4f;
        rect.width -= 8f;
        GUI.Label(rect, label, style);

        var countRect = new Rect(rect.xMax - 60f, rect.y, 60f, rect.height);
        GUI.Label(countRect, count.ToString(), new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight });

        if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
        {
            _typeFilter = type;
            RebuildFilter();
            Event.current.Use();
        }
    }

    void DrawList(Rect rect)
    {
        // header
        var header = new Rect(rect.x, rect.y, rect.width, HeaderHeight);
        EditorGUI.DrawRect(header, new Color(0f, 0f, 0f, 0.12f));
        DrawRowColumns(header, i => i == 0 ? "Name" : i == 1 ? "Size" : i == 2 ? "State" : "Deps", EditorStyles.miniBoldLabel);

        var body = new Rect(rect.x, rect.y + HeaderHeight, rect.width, rect.height - HeaderHeight);
        int rows = _filtered.Count;
        float contentHeight = Mathf.Max(body.height, rows * RowHeight);

        Vector2 before = _listScroll;
        _listScroll = GUI.BeginScrollView(body, _listScroll, new Rect(0f, 0f, body.width - 16f, contentHeight));

        if (!Mathf.Approximately(before.y, _listScroll.y))
            Repaint();

        int first = Mathf.Clamp((int)(_listScroll.y / RowHeight), 0, Mathf.Max(0, rows - 1));
        int visible = (int)(body.height / RowHeight) + 2;
        int last = Mathf.Min(rows, first + visible);

        for (int i = first; i < last; i++)
        {
            var row = new Rect(0f, i * RowHeight, body.width - 16f, RowHeight);
            var entry = _filtered[i];
            bool isSelected = ReferenceEquals(entry, _selected);

            if (i % 2 == 1 && !isSelected)
                EditorGUI.DrawRect(row, new Color(1f, 1f, 1f, 0.03f));
            if (isSelected)
                EditorGUI.DrawRect(row, new Color(0.24f, 0.48f, 0.9f, 0.9f));

            bool local = File.Exists(entry.Path);
            string state = (entry.IsEncrypted ? "enc " : "") + (local ? "ok" : "missing");
            DrawRowColumns(row, j =>
                j == 0 ? entry.Name
                : j == 1 ? FormatSize(entry.Size)
                : j == 2 ? state
                : entry.CachedPrerequisites != null ? entry.CachedPrerequisites.Count.ToString() : "",
                isSelected ? _rowSelectedStyle : _rowStyle);

            var e = Event.current;
            if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
            {
                SelectEntry(entry);
                if (e.clickCount == 2)
                    LoadSelectedBundle();
                e.Use();
            }
        }

        GUI.EndScrollView();
    }

    static void DrawRowColumns(Rect row, Func<int, string> column, GUIStyle style)
    {
        float right = row.width;
        var deps = new Rect(right - 50f, row.y, 50f, row.height);
        var state = new Rect(right - 190f, row.y, 135f, row.height);
        var size = new Rect(right - 265f, row.y, 70f, row.height);
        var name = new Rect(row.x, row.y, right - 275f, row.height);

        GUI.Label(deps, column(3), new GUIStyle(style) { alignment = TextAnchor.MiddleRight });
        GUI.Label(size, column(1), style);
        GUI.Label(state, column(2), style);
        GUI.Label(name, column(0), style);
    }

    void SelectEntry(UmaDatabaseEntry entry)
    {
        _selected = entry;
        ClearLoadedBundle();
        Repaint();
    }

    void ClearLoadedBundle()
    {
        _loadedEntry = null;
        _loadedBundle = null;
        _bundleAssetNames = null;
        _selectedAssetName = null;
        _previewObject = null;
        _previewText = null;
    }

    // ---------------------------------------------------------------- details

    void DrawDetails(Rect rect)
    {
        GUILayout.Space(rect.height); // consume layout space reserved above
        var box = new Rect(rect.x, rect.y, rect.width, rect.height);
        GUI.Box(box, "", EditorStyles.helpBox);

        if (_selected == null)
        {
            GUI.Label(new Rect(box.x + 10f, box.y + 8f, box.width - 20f, 30f),
                "Select an entry. Double-click to load its bundle.", EditorStyles.miniLabel);
            return;
        }

        float x = box.x + 10f;
        float y = box.y + 6f;
        float w = box.width - 20f;

        GUI.Label(new Rect(x, y, w, 20f), _selected.Name, EditorStyles.boldLabel);
        y += 22f;

        string meta = $"{_selected.Type}  ·  {FormatSize(_selected.Size)}  ·  " +
                      (File.Exists(_selected.Path) ? "on disk" : "not downloaded") +
                      (_selected.IsEncrypted ? "  ·  encrypted" : "");
        GUI.Label(new Rect(x, y, w, 18f), meta, EditorStyles.miniLabel);
        y += 20f;

        GUI.Label(new Rect(x, y, w, 18f), _selected.Path, EditorStyles.miniLabel);
        y += 22f;

        // action buttons
        float bw = 110f;
        float gap = 6f;
        var b = new Rect(x, y, bw, 22f);
        if (GUI.Button(b, _loadedBundle != null && ReferenceEquals(_loadedEntry, _selected) ? "Reload" : "Load Bundle"))
            LoadSelectedBundle();

        b.x += bw + gap;
        if (GUI.Button(b, "Reveal .dat"))
        {
            if (File.Exists(_selected.Path)) EditorUtility.RevealInFinder(_selected.Path);
            else SetStatus("File not on disk (will download when loading).");
        }

        b.x += bw + gap;
        if (GUI.Button(b, "Copy Name"))
            EditorGUIUtility.systemCopyBuffer = _selected.Name;

        b.x += bw + gap;
        if (GUI.Button(b, "Unload") && _loadedBundle != null && ReferenceEquals(_loadedEntry, _selected))
        {
            try
            {
                UmaAssetManager.UnloadAssetBundle(_selected, false);
                SetStatus($"Unloaded {_selected.Name}.");
            }
            catch (Exception ex)
            {
                SetStatus("Unload failed: " + ex.Message);
            }
            ClearLoadedBundle();
        }

        b.x += bw + gap;
        GUI.Label(b, _loadedRecursive ? "(with deps)" : "", EditorStyles.miniLabel);

        y += 28f;

        // prerequisites
        var prereqNames = ResolvePrerequisiteNames(_selected);
        if (prereqNames.Count > 0)
        {
            GUI.Label(new Rect(x, y, w, 18f), $"Prerequisites ({prereqNames.Count}):", EditorStyles.miniBoldLabel);
            y += 18f;
            float listHeight = Mathf.Min(70f, prereqNames.Count * 16f + 4f);
            _detailScroll = GUI.BeginScrollView(new Rect(x, y, w, listHeight), _detailScroll,
                new Rect(0f, 0f, w - 16f, prereqNames.Count * 16f));
            var mini = new GUIStyle(EditorStyles.miniLabel) { clipping = TextClipping.Clip };
            for (int i = 0; i < prereqNames.Count; i++)
                GUI.Label(new Rect(0f, i * 16f, w - 16f, 16f), prereqNames[i], mini);
            GUI.EndScrollView();
            y += listHeight + 6f;
        }

        // bundle contents
        if (_loadedBundle != null && ReferenceEquals(_loadedEntry, _selected) && _bundleAssetNames != null)
        {
            GUI.Label(new Rect(x, y, w, 18f), $"Contents ({_bundleAssetNames.Count}) — click to inspect:", EditorStyles.miniBoldLabel);
            y += 18f;

            float remaining = box.yMax - 8f - y;
            if (remaining > 24f)
            {
                _contentScroll = GUI.BeginScrollView(new Rect(x, y, w, remaining), _contentScroll,
                    new Rect(0f, 0f, w - 16f, _bundleAssetNames.Count * 18f));
                var itemStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    clipping = TextClipping.Clip,
                    normal = { textColor = _selectedAssetName != null ? EditorStyles.miniLabel.normal.textColor : EditorStyles.miniLabel.normal.textColor }
                };
                for (int i = 0; i < _bundleAssetNames.Count; i++)
                {
                    var name = _bundleAssetNames[i];
                    var row = new Rect(0f, i * 18f, w - 16f, 18f);
                    bool active = name == _selectedAssetName;
                    if (active)
                        EditorGUI.DrawRect(row, new Color(0.24f, 0.48f, 0.9f, 0.4f));
                    GUI.Label(row, name, itemStyle);

                    var e = Event.current;
                    if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
                    {
                        InspectBundleAsset(name);
                        e.Use();
                    }
                }
                GUI.EndScrollView();
            }
        }

        DrawPreviewPanel(box);
    }

    List<string> ResolvePrerequisiteNames(UmaDatabaseEntry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.Prerequisites)) return new List<string>();
        if (entry.CachedPrerequisites != null)
            return entry.CachedPrerequisites.Select(p => p.Name).ToList();

        var result = new List<string>();
        foreach (var name in entry.Prerequisites.Split(';'))
            result.Add(name);
        return result;
    }

    // ---------------------------------------------------------------- loading

    void LoadSelectedBundle()
    {
        if (_selected == null) return;
        try
        {
            SetStatus("Loading " + _selected.Name + " ...");
            ClearLoadedBundle();

            // UmaAssetManager handles decryption, prerequisite resolution and
            // download-if-missing through UmaDatabaseEntry.FilePath.
            var bundle = UmaAssetManager.LoadAssetBundle(_selected, neverUnload: false, isRecursive: true);
            if (bundle == null)
            {
                SetStatus("Not a loadable asset bundle: " + _selected.Name);
                return;
            }

            _loadedEntry = _selected;
            _loadedBundle = bundle;
            _loadedRecursive = true;
            _bundleAssetNames = bundle.GetAllAssetNames().OrderBy(n => n, StringComparer.Ordinal).ToList();
            SetStatus($"Loaded {_selected.Name} — {_bundleAssetNames.Count} assets.");
        }
        catch (Exception e)
        {
            SetStatus("Load failed: " + e.Message);
            Debug.LogException(e);
        }
    }

    void InspectBundleAsset(string assetName)
    {
        _selectedAssetName = assetName;
        _previewObject = null;
        _previewText = null;

        try
        {
            Object asset = _loadedBundle.LoadAsset(assetName);
            if (asset == null)
            {
                SetStatus("Failed to load " + assetName);
                return;
            }

            if (asset is Texture2D || asset is Sprite || asset is Material)
            {
                _previewObject = asset;
            }
            else if (asset is TextAsset textAsset)
            {
                string s = textAsset.text ?? "";
                _previewText = s.Length > 2000 ? s.Substring(0, 2000) + "\n... (truncated)" : s;
            }
            else
            {
                _previewObject = asset; // GameObject / AudioClip / Shader / Mesh: preview panel shows actions
            }

            SetStatus("Inspecting " + assetName + " (" + asset.GetType().Name + ")");
        }
        catch (Exception e)
        {
            SetStatus("Inspect failed: " + e.Message);
            Debug.LogException(e);
        }

        Repaint();
    }

    void DrawPreviewPanel(Rect detailBox)
    {
        if (_previewObject == null && _previewText == null) return;

        float panelWidth = 300f;
        var panel = new Rect(detailBox.xMax - panelWidth - 10f, detailBox.y + 6f, panelWidth, detailBox.height - 12f);
        EditorGUI.DrawRect(panel, new Color(0f, 0f, 0f, 0.25f));

        float x = panel.x + 8f;
        float y = panel.y + 6f;
        float w = panel.width - 16f;

        GUI.Label(new Rect(x, y, w, 18f), _previewObject != null ? _previewObject.name : "(text)", EditorStyles.boldLabel);
        y += 20f;

        GUI.Label(new Rect(x, y, w, 16f), _previewObject != null ? _previewObject.GetType().Name : "TextAsset", EditorStyles.miniLabel);
        y += 20f;

        if (_previewText != null)
        {
            float h = panel.yMax - y - 8f;
            var style = new GUIStyle(EditorStyles.wordWrappedMiniLabel);
            GUI.Label(new Rect(x, y, w, h), _previewText, style);
            return;
        }

        // texture-ish previews
        Texture tex = null;
        if (_previewObject is Texture2D t2) tex = t2;
        else if (_previewObject is Sprite sp) tex = sp.texture;
        else if (_previewObject is Material mat && mat.mainTexture != null) tex = mat.mainTexture;

        if (tex != null)
        {
            float h = panel.yMax - y - 8f;
            var r = new Rect(x, y, w, h);
            float scale = Mathf.Min(r.width / tex.width, r.height / tex.height);
            float tw = tex.width * scale, th = tex.height * scale;
            var texRect = new Rect(r.x + (r.width - tw) * 0.5f, r.y + (r.height - th) * 0.5f, tw, th);
            GUI.DrawTexture(texRect, tex, ScaleMode.ScaleToFit, true);
            return;
        }

        // actions for everything else
        if (_previewObject is GameObject go)
        {
            if (GUI.Button(new Rect(x, y, w, 24f), "Instantiate into scene"))
            {
                var instance = Object.Instantiate(go);
                instance.name = go.name;
                Undo.RegisterCreatedObjectUndo(instance, "Instantiate Uma Asset");
                Selection.activeObject = instance;
                EditorGUIUtility.PingObject(instance);
                SetStatus("Instantiated " + go.name);
            }
            y += 30f;
        }

        var info = new StringBuilder();
        if (_previewObject is Mesh mesh)
        {
            info.AppendLine($"Vertices: {mesh.vertexCount}");
            info.AppendLine($"Triangles: {mesh.triangles.Length / 3}");
            info.AppendLine($"Submeshes: {mesh.subMeshCount}");
            info.AppendLine($"Bounds: {mesh.bounds.size}");
        }
        else if (_previewObject is AudioClip clip)
        {
            info.AppendLine($"Length: {clip.length:F1}s");
            info.AppendLine($"Channels: {clip.channels}");
            info.AppendLine($"Frequency: {clip.frequency} Hz");
        }
        else if (_previewObject is Shader shader)
        {
            info.AppendLine($"Supported: {shader.isSupported}");
        }

        if (info.Length > 0)
            GUI.Label(new Rect(x, y, w, panel.yMax - y - 8f), info.ToString(), EditorStyles.wordWrappedMiniLabel);
    }

    // ---------------------------------------------------------------- status

    void DrawStatusBar()
    {
        var rect = GUILayoutUtility.GetRect(1f, 20f, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(rect, new Color(0f, 0f, 0f, 0.15f));

        string src = string.IsNullOrEmpty(_dataSource) ? "" : $" · source: {_dataSource}";
        string left = $"{_filtered.Count:N0} of {_all?.Count ?? 0:N0} entries{src}";
        GUI.Label(new Rect(rect.x + 8f, rect.y + 2f, rect.width * 0.6f, rect.height), left, EditorStyles.miniLabel);
        GUI.Label(new Rect(rect.x + rect.width * 0.6f, rect.y + 2f, rect.width * 0.4f - 8f, rect.height), _status,
            new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight, clipping = TextClipping.Clip });
    }

    void SetStatus(string message)
    {
        _status = message;
        Repaint();
    }

    static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        if (bytes < 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
        return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
    }
}
