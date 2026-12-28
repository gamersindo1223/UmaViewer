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
        gameStatus = Caption("Status", gameData, "", 15);
        Place(gameStatus, 12, top, 256, 136);
        gameData.sizeDelta = new Vector2(280, top + 144);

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
        "pjsk" => "Data: ProSek cache/desktop/data (has prosek/songs.json).\nAssets: ProSek cache/decoded_cache/unityfs.\nLocal cache only; no FBX required.",
        "cgss" => "Data: Aidoru viewer/Data (has master/tables & bundles.bin).\nAssets: Aidoru cache or work/assets/every.\nLocal cache only; no FBX required.",
        "zzz" => "Data: ZZZ install folder (has ZenlessZoneZero_Data), usually HoYoPlay Games/ZenlessZoneZero Game.\nAssets: optional prepared GMDL models.",
        "genshin" => "Data: Genshin install folder (has GenshinImpact_Data or YuanShen_Data), usually HoYoPlay Games/Genshin Impact game.\nAssets: optional PMX 2.0 or GMDL models.",
        "honkai" => "Data: Star Rail install folder (has StarRail_Data), usually HoYoPlay Games/Star Rail Games.\nAssets: local cache folder with catalog.json.",
        "wuwa" => "Data: Wuthering Waves install folder (has Client/Content/Paks), usually Wuthering Waves/Wuthering Waves Game.\nAssets: local cache folder with catalog.json.",
        "silver-palace" => "Data: Silver Palace install folder (has SilverPalace/Content/Paks).\nAssets: local cache folder with catalog.json.",
        _ => "Data: optional source folder.\nAssets: registered rigs (not raw FBX/VRM). Use + Add Path to link a model."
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
            bool needsGenshinIndex = key == "genshin" && data.Length > 0 &&
                CharacterImport.ResolveGenshinBlocks(data) != null && CharacterImport.GenshinCatalogFor(data) == null;
            var rows = needsGenshinIndex
                ? (assets.Length > 0 ? Scan(key, "", assets) : new List<OfflineSlot>())
                : Scan(key, data, assets);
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
            if (needsGenshinIndex)
            {
                IndexGenshinAsync(data, assets, openAfter: true);
                return;
            }
            Open();
            FilterGames(false);
            string tag = key.ToUpperInvariant();
            var row = games.content.Cast<Transform>().FirstOrDefault(t => string.Equals(t.name, tag, StringComparison.OrdinalIgnoreCase));
            if (row) SelectGame(row.name);
            RefreshSlots();
            gameStatus.text = catalogOnly.TryGetValue(key, out var other) && other.Count > 0
                ? $"{rows.Count} ready, {other.Count} available for local import. Select a character on the left."
                : rows.Count > 0 ? $"{rows.Count} local models found. Choose a character on the left." : Hint(key);
        }
        catch (Exception error) { gameStatus.text = error.Message; }
    }

    System.Threading.CancellationTokenSource genshinIndexJob;

    void OnDestroy()
    {
        genshinIndexJob?.Cancel();
        genshinIndexJob?.Dispose();
        genshinIndexJob = null;
    }

    async void IndexGenshinAsync(string data, string assets, bool openAfter)
    {
        genshinIndexJob?.Cancel();
        var request = genshinIndexJob = new System.Threading.CancellationTokenSource();
        if (gameStatus) gameStatus.text = "Indexing Genshin Impact blocks directly...";
        IProgress<string> progress = new Progress<string>(line =>
        {
            if (this && gameStatus && genshinIndexJob == request) gameStatus.text = line;
        });
        try
        {
            string tools = CharacterImport.Tools, cache = CharacterImport.Cache("genshin");
            await System.Threading.Tasks.Task.Run(() =>
                CharacterImport.BuildGenshinCatalog(tools, cache, data, request.Token, msg => progress.Report(msg)));
            if (!this || request.IsCancellationRequested) return;
            if (!string.Equals(Config.Instance.external_game_datapath["genshin"], data, StringComparison.OrdinalIgnoreCase)) return;
            var rows = Scan("genshin", data, assets);
            Install("genshin", rows);
            if (openAfter)
            {
                Open();
                FilterGames(false);
                var row = games.content.Cast<Transform>().FirstOrDefault(t => string.Equals(t.name, "GENSHIN", StringComparison.OrdinalIgnoreCase));
                if (row) SelectGame(row.name);
                RefreshSlots();
            }
            else if (isActiveAndEnabled)
            {
                ShowGames();
                if (string.Equals(currentGame, "GENSHIN", StringComparison.OrdinalIgnoreCase)) SelectGame("GENSHIN");
            }
            if (gameStatus)
            {
                gameStatus.text = catalogOnly.TryGetValue("genshin", out var other) && other.Count > 0
                    ? $"{rows.Count} ready, {other.Count} available for direct import. Select a character on the left."
                    : rows.Count > 0 ? $"{rows.Count} local models found. Choose a character on the left." : Hint("genshin");
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            if (this && gameStatus && genshinIndexJob == request) gameStatus.text = error.Message;
            Debug.LogWarning("Custom Models [genshin] indexing: " + error.Message);
        }
        finally
        {
            if (genshinIndexJob == request) genshinIndexJob = null;
            request.Dispose();
        }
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
            if (key == "genshin" && data.Length > 0 &&
                CharacterImport.ResolveGenshinBlocks(data) != null && CharacterImport.GenshinCatalogFor(data) == null)
            {
                if (assets.Length > 0)
                {
                    try { Install(key, Scan(key, "", assets)); }
                    catch (Exception error) { Debug.LogWarning($"Custom Models [{key}]: {error.Message}"); }
                }
                IndexGenshinAsync(data, assets, openAfter: false);
                continue;
            }
            try { Install(key, Scan(key, data, assets)); }
            catch (Exception error) { Debug.LogWarning($"Custom Models [{key}]: {error.Message}"); }
        }
    }

    readonly Dictionary<string, List<(string id, string name, string catalog, string displayId)>> catalogOnly = new(StringComparer.OrdinalIgnoreCase);
    System.Threading.CancellationTokenSource importing;
    static bool IsPackage(string key) => key is "silver-palace" or "honkai" or "wuwa" or "zzz" or "genshin";

    List<OfflineSlot> Scan(string key, string data, string assets)
    {
        var result = new List<OfflineSlot>();
        if (string.IsNullOrEmpty(data) && string.IsNullOrEmpty(assets))
        {
            if (key == "cgss") cgssIcons = null;
            catalogOnly.Remove(key);
            return result;
        }
        if ((data.Length > 0 && !LocalFolder(data)) || (assets.Length > 0 && !LocalFolder(assets)))
            throw new DirectoryNotFoundException("Game or assets folder unavailable.");
        var uncached = new List<(string id, string name, string catalog, string displayId)>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        UmaViewerExternal.Cgss.Catalog cgss = null;
        OfflineSlot Add(string id, string name, string folder, string displayId, string dressId = null, string dressName = null)
        {
            var row = new OfflineSlot { slot = 1, model = "local_" + key + "_" + id, alignLimbs = true, rig = key == "cgss" ? "cgss" : "" };
            row.Validate();
            if (!ids.Add(row.model)) throw new InvalidDataException("Duplicate local model ID: " + row.model);
            row.loadLocal = () => LoadLocal(row, key, id, data, folder, cgss);
            sources[row.model] = new Source { tag = key.ToUpperInvariant(), gameName = Config.ExternalGames[key], gamePath = data,
                characterId = displayId, characterName = name, dressId = dressId, dressName = dressName };
            result.Add(row);
            return row;
        }
        if (IsPackage(key))
        {
            if (key == "genshin" && assets.Length > 0)
            {
                foreach (var file in GenshinModel.List(assets))
                    Add(CharacterImport.ModelId(file), Path.GetFileNameWithoutExtension(file), file, null);
            }
            foreach (var item in ExternalModelLibrary.Packages(data, assets, key, uncached))
                Add(item.id, item.name, item.folder, item.displayId);
        }
        else if (key == "cgss" || key == "pjsk")
        {
            if (data.Length == 0 || assets.Length == 0) throw new ArgumentException("Choose both game data and assets folders.");
            if (key == "cgss")
            {
                cgss = new UmaViewerExternal.Cgss.Catalog(data, assets);
                foreach (var item in cgss.models)
                {
                    var row = Add(item.id, item.name, assets, item.characterId, item.dressId, item.dressName);
                    row.loadCgssHead = () => cgss.Bundle(item.head);
                }
            }
            else foreach (var item in ExternalSekai.List(data, assets))
                Add(item.id, item.name, assets, item.id.Substring("pjsk_".Length));
        }
        else return result;
        if (result.Count == 0 && uncached.Count == 0 && key != "zzz") throw new InvalidDataException("No compatible characters were found. " + Hint(key));
        if (key == "cgss") cgssIcons = cgss;
        catalogOnly[key] = uncached;
        return result;
    }

    async void ImportCharacter(string tag, (string id, string name, string catalog, string displayId) entry)
    {
        if (importing != null) { heading.text = "Import in progress. Unload to cancel."; return; }
        if (ui.LiveSelectPannel.activeSelf && !Assigning) { heading.text = "Select Full Live mode first"; return; }
        previewJob?.Cancel();
        var key = tag.ToLowerInvariant();
        var rows = discovered[key];
        var song = live;
        int slot = target;
        var request = importing = new System.Threading.CancellationTokenSource();
        heading.text = "Importing " + entry.name + "...";
        try
        {
            string game = Config.Instance.external_game_datapath[key];
            string cache = CharacterImport.Cache(key), tools = CharacterImport.Tools;
            string folder = await System.Threading.Tasks.Task.Run(() =>
                CharacterImport.Prepare(tools, cache, key, game, entry.catalog, entry.id, request.Token));
            if (!this || request.IsCancellationRequested || discovered[key] != rows) return;
            string id = CharacterImport.ModelId(entry.id);
            var model = new OfflineSlot { slot = 1, model = "local_" + key + "_" + id, alignLimbs = true };
            model.Validate();
            model.loadLocal = () => LoadLocal(model, key, id, game, folder);
            sources[model.model] = new Source { tag = tag, gameName = Config.ExternalGames[key], gamePath = game,
                characterId = entry.displayId, characterName = entry.name };
            rows.Add(model);
            catalogOnly[key].Remove(entry);
            OfflineLiveVisual.LocalCatalog().SetLocalModels(discovered.Values.SelectMany(group => group));
            if (!isActiveAndEnabled || currentGame != tag) return;
            importing = null;
            var query = characterSearch.text;
            SelectGame(tag, variants: currentVariants);
            characterSearch.text = query;
            // Never apply a delayed result to a different cast or a newly targeted role.
            if (live == song && target == slot && Choose(model))
            {
                var selected = characters.content.Find(model.model);
                if (selected) ui.HighlightChildImage(characters.content, selected.GetComponent<UmaUIContainer>());
            }
        }
        catch (OperationCanceledException) { if (this && heading) heading.text = "Import cancelled"; }
        catch (Exception error)
        {
            if (!this || !isActiveAndEnabled) return;
            heading.text = "Import failed: " + entry.name;
            ui.ShowMessage(error.Message, UIMessageType.Warning);
            Debug.LogWarning(heading.text + ": " + error.Message);
        }
        finally
        {
            if (importing == request) importing = null;
            request.Dispose();
        }
    }

    void Install(string key, List<OfflineSlot> rows)
    {
        if (discovered.TryGetValue(key, out var old))
        {
            if (old.Contains(activeModel)) Unload();
            foreach (var row in old) ReleaseTemplate(row);
        }
        if (key == "cgss")
        {
            var outfits = rows.Select(Details).ToLookup(s => s.characterId);
            foreach (var rig in Models.Where(m => m.loadLocal == null && IsCgss(Details(m).tag)))
            {
                var source = Details(rig);
                // Older registrations used a unique costume suffix instead of chara_data.chara_id.
                if (!outfits.Contains(source.characterId) && rig.model.EndsWith("_" + source.characterId, StringComparison.Ordinal))
                {
                    var owners = rows.Select(Details).Where(s => s.dressId == source.characterId).Take(2).ToArray();
                    if (owners.Length == 1) source.characterId = owners[0].characterId;
                }
                foreach (var outfit in outfits[source.characterId]) outfit.characterName = source.characterName;
                // Legacy registrations either name a specific dress or use the idol's unsuffixed head.
                var suffix = rig.model.Substring(rig.model.LastIndexOf('_') + 1);
                var dress = suffix != rig.model && suffix.Length >= 4 && suffix.All(char.IsDigit) ? suffix : "0001";
                rig.loadCgssHead = rows.Find(m => Details(m).characterId == source.characterId && Details(m).dressId == dress)?.loadCgssHead;
            }
        }
        discovered[key] = rows;
        OfflineLiveVisual.LocalCatalog().SetLocalModels(discovered.Values.SelectMany(group => group));
    }

    GameObject LoadLocal(OfflineSlot row, string key, string id, string data, string folder, UmaViewerExternal.Cgss.Catalog cgss = null)
    {
        if (templates.TryGetValue(row.model, out var existing) && existing) return existing;
        var root = key switch
        {
            "cgss" => ExternalCgss.Load(cgss, id),
            "pjsk" => ExternalSekai.Load(data, folder, id),
            _ => ExternalGmdl.Load(folder, key)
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

    // The picker canvas is unloaded on entering Live. ViewerMain stays until the actors are done.
    internal void ReleaseLibrary()
    {
        if (!libraryRoot) return;
        foreach (var row in discovered.Values.SelectMany(group => group)) ReleaseTemplate(row);
        Destroy(libraryRoot.gameObject);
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
