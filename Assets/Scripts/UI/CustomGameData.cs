using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UmaViewerPanelStyle;

public sealed partial class CustomModelsPanel
{
    RectTransform gameData;
    Text gameStatus;
    InputField dataPath, assetPath;
    string selectedGame;
    readonly Dictionary<string, Button> gameButtons = new Dictionary<string, Button>();
    readonly Dictionary<string, List<OfflineSlot>> discovered = new Dictionary<string, List<OfflineSlot>>();
    readonly Dictionary<string, GameObject> templates = new Dictionary<string, GameObject>();
    Transform libraryRoot;
    OfflineSlot activeModel;
    Button export;
    bool indexed;

    void AttachGameData(Transform panels)
    {
        var content = panels.Find("Settings/Viewport/Content");
        var modelHeader = content?.Find("--Model--");
        if (!modelHeader) return;
        var header = Instantiate(modelHeader.GetComponent<Button>(), content, false);
        header.name = "Custom Game Data";
        header.transform.SetSiblingIndex(0);
        var label = header.GetComponentInChildren<TMP_Text>(true);
        label.text = header.name;
        label.enableAutoSizing = true;
        label.fontSizeMin = 16;
        header.onClick = new Button.ButtonClickedEvent();
        header.onClick.AddListener(() =>
        {
            if (!gameData) BuildGameData(content);
            gameData.gameObject.SetActive(!gameData.gameObject.activeSelf);
            if (gameData.gameObject.activeSelf) SelectDataGame(selectedGame ?? Config.ExternalGames.Keys.First());
        });
    }

    void BuildGameData(Transform content)
    {
        gameData = CreateRect("GameData", content);
        gameData.gameObject.SetActive(false);
        gameData.SetSiblingIndex(1);
        ApplyDetailSurface(gameData.gameObject.AddComponent<Image>());
        float top = 6;
        foreach (var pair in Config.ExternalGames)
        {
            string key = pair.Key;
            var button = CreateTabButton(key, gameData, pair.Value, font, () => SelectDataGame(key), false, 18);
            var label = button.GetComponentInChildren<Text>(true);
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = 18;
            Place(button, 8, top, 266, 42);
            gameButtons.Add(key, button);
            top += 44;
        }
        dataPath = Folder("DataPath", "Game data folder");
        assetPath = Folder("AssetPath", "Assets folder");
        Place(CreateActionButton("Apply", gameData, "Save & load models", font, ApplyGameData, 18), 8, top, 266, 44);
        top += 48;
        gameStatus = Caption("Status", gameData, "", 16);
        Place(gameStatus, 12, top, 256, 86);
        gameData.sizeDelta = new Vector2(280, top + 94);

        InputField Folder(string id, string caption)
        {
            Place(Caption(id + "Label", gameData, caption, 17), 12, top, 256, 30);
            top += 30;
            var input = CreateSearchInput(ui, gameData, id, "Local folder", font);
            input.textComponent.supportRichText = false;
            input.textComponent.fontSize = 17;
            input.characterLimit = 1024;
            Place(input, 8, top, 198, 40);
            var browse = CreateActionButton(id + "Browse", gameData, "Browse", font, null, 15);
            Place(browse, 208, top, 66, 40);
#if UNITY_EDITOR || UNITY_STANDALONE
            browse.onClick.AddListener(() =>
            {
                var dirs = SFB.StandaloneFileBrowser.OpenFolderPanel(caption, LocalFolder(input.text) ? input.text : Application.dataPath, false);
                if (dirs != null && dirs.Length > 0 && !string.IsNullOrEmpty(dirs[0])) input.text = dirs[0];
            });
#else
            browse.interactable = false;
#endif
            top += 46;
            return input;
        }
    }

    static bool LocalFolder(string path) => !string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path)
        && !path.Replace('\\', '/').StartsWith("//", StringComparison.Ordinal) && Directory.Exists(path);

    static string Hint(string key) => key switch
    {
        "pjsk" => "Data: cache/desktop/data. Assets: cache/decoded_cache/unityfs. No FBX required.",
        "cgss" => "Data: viewer/Data. Assets: local cache or unpacked bundles. No FBX required.",
        "honkai" or "wuwa" or "silver-palace" => "Select the local viewer project or its cache/re_samples folder. Only decoded model packages are read.",
        _ => "Uses installed rigs. Use + Add Path to link a registered model."
    };

    void SelectDataGame(string key)
    {
        selectedGame = key;
        foreach (var pair in gameButtons) SetTabState(pair.Value, pair.Key == key);
        var config = Config.Instance;
        dataPath.SetTextWithoutNotify(config.external_game_datapath[key]);
        assetPath.SetTextWithoutNotify(config.external_game_assetpath[key]);
        gameStatus.text = Hint(key);
    }

    void ApplyGameData()
    {
        string data = dataPath.text.Trim(), assets = assetPath.text.Trim(), key = selectedGame;
        if ((data.Length != 0 && !LocalFolder(data)) || (assets.Length != 0 && !LocalFolder(assets)))
        {
            gameStatus.text = "Select an existing local folder for each path or clear it.";
            return;
        }
        var config = Config.Instance;
        string oldData = config.external_game_datapath[key], oldAssets = config.external_game_assetpath[key];
        try
        {
            var rows = Scan(key, data, assets);
            config.external_game_datapath[key] = data;
            config.external_game_assetpath[key] = assets;
            try { config.UpdateConfig(false); }
            catch
            {
                config.external_game_datapath[key] = oldData;
                config.external_game_assetpath[key] = oldAssets;
                throw;
            }
            Install(key, rows);
            Open();
            FilterGames(false);
            string tag = key.ToUpperInvariant();
            var row = games.content.Cast<Transform>().FirstOrDefault(t => string.Equals(t.name, tag, StringComparison.OrdinalIgnoreCase));
            if (row) SelectGame(row.name);
            RefreshSlots();
            gameStatus.text = rows.Count > 0 ? $"{rows.Count} local models found. Choose a character on the left." : Hint(key);
        }
        catch (Exception error) { gameStatus.text = error.Message; }
    }

    void DiscoverConfiguredGames()
    {
        if (indexed) return;
        indexed = true;
        foreach (var key in Config.ExternalGames.Keys)
        {
            if (discovered.ContainsKey(key)) continue;
            string data = Config.Instance.external_game_datapath[key], assets = Config.Instance.external_game_assetpath[key];
            if (string.IsNullOrWhiteSpace(data) && string.IsNullOrWhiteSpace(assets)) continue;
            try { Install(key, Scan(key, data, assets)); }
            catch (Exception error) { Debug.LogWarning($"Custom Models [{key}]: {error.Message}"); }
        }
    }

    static bool IsPackage(string key) => key == "silver-palace" || key == "honkai" || key == "wuwa";

    List<OfflineSlot> Scan(string key, string data, string assets)
    {
        var result = new List<OfflineSlot>();
        if (string.IsNullOrEmpty(data) && string.IsNullOrEmpty(assets)) return result;
        if ((data.Length > 0 && !LocalFolder(data)) || (assets.Length > 0 && !LocalFolder(assets)))
            throw new DirectoryNotFoundException("Game or assets folder unavailable.");
        IEnumerable<(string id, string name)> entries;
        string folder = assets.Length > 0 ? assets : data;
        if (IsPackage(key))
        {
            folder = ExternalModelLibrary.PackageFolder(folder);
            entries = ExternalModelLibrary.Packages(folder, key);
        }
        else if (key == "cgss" || key == "pjsk")
        {
            if (data.Length == 0 || assets.Length == 0) throw new ArgumentException("Choose both game data and assets folders.");
            entries = key == "cgss" ? ExternalCgss.List(data, assets) : ExternalSekai.List(data, assets);
        }
        else return result;
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            var row = new OfflineSlot { slot = 1, model = "local_" + key + "_" + entry.id, alignLimbs = true, rig = key == "cgss" ? "cgss" : "" };
            row.Validate();
            if (!ids.Add(row.model)) throw new InvalidDataException("Duplicate local model ID: " + row.model);
            row.loadLocal = () => LoadLocal(row, key, entry.id, data, folder);
            sources[row.model] = new Source { tag = key.ToUpperInvariant(), gameName = Config.ExternalGames[key], gamePath = data,
                characterId = entry.id, characterName = entry.name };
            result.Add(row);
        }
        if (result.Count == 0) throw new InvalidDataException("No compatible characters were found. " + Hint(key));
        return result;
    }

    void Install(string key, List<OfflineSlot> rows)
    {
        if (discovered.TryGetValue(key, out var old))
        {
            if (old.Contains(activeModel)) Unload();
            foreach (var row in old) ReleaseTemplate(row);
        }
        discovered[key] = rows;
        OfflineLiveVisual.LocalCatalog().SetLocalModels(discovered.Values.SelectMany(group => group));
    }

    GameObject LoadLocal(OfflineSlot row, string key, string id, string data, string folder)
    {
        if (templates.TryGetValue(row.model, out var existing) && existing) return existing;
        var root = key switch
        {
            "cgss" => ExternalCgss.Load(data, folder, id),
            "pjsk" => ExternalSekai.Load(data, folder, id),
            _ => ExternalGmdl.Load(Path.Combine(folder, id), key)
        };
        if (!root) throw new InvalidDataException("Model not available.");
        if (!libraryRoot)
        {
            libraryRoot = new GameObject("Custom Model Templates").transform;
            libraryRoot.gameObject.SetActive(false);
            DontDestroyOnLoad(libraryRoot.gameObject);
        }
        root.transform.SetParent(libraryRoot, false);
        root.name = row.model;
        root.SetActive(true);
        templates[row.model] = root;
        try
        {
            OfflineLiveVisual.ValidatePrefab(root);
            ExternalModelLibrary.Map(row, root.transform, key);
            return root;
        }
        catch { ReleaseTemplate(row); throw; }
    }

    void OnDestroy()
    {
        foreach (var row in discovered.Values.SelectMany(group => group)) ReleaseTemplate(row);
        if (libraryRoot) Destroy(libraryRoot.gameObject);
    }

    void ReleaseTemplate(OfflineSlot row)
    {
        if (!templates.TryGetValue(row.model, out var root)) return;
        templates.Remove(row.model);
        if (!root) return;
        switch (Details(row).tag.ToLowerInvariant())
        {
            case "pjsk": ExternalSekai.Release(root); break;
            case "cgss": ExternalCgss.Release(root); break;
            default: ExternalGmdl.Release(root); break;
        }
    }

    void ExportActive()
    {
        if (activeModel == null || !templates.TryGetValue(activeModel.model, out var model)) return;
        try
        {
#if UNITY_EDITOR
            string exports = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "ModelExports"));
#else
            string exports = Path.Combine(Application.persistentDataPath, "ModelExports");
#endif
            string output = Path.Combine(exports, activeModel.model + "_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            string path = ExternalGmdl.Export(model, output);
            heading.text = "FBX + GLB saved";
            Debug.Log("Custom Models export: " + path);
        }
        catch (Exception error) { heading.text = error.Message; }
    }
}
