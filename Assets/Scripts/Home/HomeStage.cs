using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// The authored home scene used by the Home tab. It loads the base home environment, the
/// camera and character layouts, and places the talk's first three characters on the authored
/// stand locators. The camera is driven from the layout's named target plus its child "cm"
/// offset, which is the same target/offset pair the game's Cinemachine rig uses. Leaving the
/// tab restores the orbit camera and viewer settings.
/// </summary>
public sealed class HomeStage : MonoBehaviour
{
    const string HomeRoot = "3d/env/home/home10001/";
    const string CameraLayoutKey = "home/camera/home_camera_layout10001";
    const string CharacterLayoutKey = "home/character/home_character_layout10001";

    static readonly string[] EnvironmentKeys =
    {
        HomeRoot + "main/pfb_env_home10001_main000_000",
        HomeRoot + "middle/pfb_env_home10001_mid000_000",
        HomeRoot + "sky/pfb_env_home10001_sky000_000",
        HomeRoot + "addition/pfb_env_home10001_add000_000"
    };

    readonly List<UmaDatabaseEntry> loadedEntries = new List<UmaDatabaseEntry>();
    readonly List<UmaContainerCharacter> spawnedCharacters = new List<UmaContainerCharacter>();
    readonly List<string> missingAssets = new List<string>();

    GameObject stageRoot;
    GameObject cameraLayout;
    GameObject characterLayout;
    PhotoSession cameraState;
    CameraOrbit orbit;
    bool orbitWasEnabled;
    int loadToken;
    string currentCamera;

    public string LastError { get; private set; }
    public string CurrentCamera => currentCamera;
    public bool IsLoaded => stageRoot != null;
    public IReadOnlyList<string> MissingAssets => missingAssets;
    public HomeTalkEntry CurrentTalk { get; private set; }

    /// <summary>Builds the static scene once, then applies a talk. A null talk keeps the static home.</summary>
    public void Show(HomeTalkEntry talk)
    {
        LastError = null;
        try
        {
            EnsureStage();
            CurrentTalk = talk;
            if (talk == null)
            {
                loadToken++;
                ClearCharacters(true);
                ApplyCamera("Mypage");
                return;
            }
            StartCoroutine(ShowRoutine(talk));
        }
        catch (Exception exception)
        {
            LastError = exception.Message;
            Debug.LogWarning("[Home] Could not build the home stage: " + exception.Message);
        }
    }

    /// <summary>Applies one authored camera locator by name.</summary>
    public bool ApplyCamera(string name)
    {
        if (string.IsNullOrEmpty(name) || cameraLayout == null || Camera.main == null) return false;
        Transform locator = FindNamed(cameraLayout.transform, name);
        if (locator == null) return false;

        // The layout stores the aim target on the named node and the camera at its "cm"
        // child, offset roughly 15.8 m backwards. The camera inherits the target rotation.
        Transform source = locator.Find("cm") ?? locator;
        Camera camera = Camera.main;
        camera.transform.position = source.position;
        camera.transform.rotation = source.rotation;
        camera.fieldOfView = 50f;
        currentCamera = name;
        return true;
    }

    public void Hide()
    {
        loadToken++;
        CurrentTalk = null;
        ClearCharacters(true);
        if (cameraState != null)
        {
            cameraState.Restore();
            cameraState = null;
        }
        if (orbit != null)
        {
            orbit.enabled = orbitWasEnabled;
            orbit = null;
        }
        if (stageRoot != null)
        {
            DestroyObject(stageRoot);
            stageRoot = null;
        }
        cameraLayout = null;
        characterLayout = null;
        currentCamera = null;
        for (int i = 0; i < loadedEntries.Count; i++)
        {
            var entry = loadedEntries[i];
            if (entry != null) UmaAssetManager.UnloadAssetBundle(entry, false);
        }
        loadedEntries.Clear();
        missingAssets.Clear();
    }

    void OnDestroy() => Hide();

    void EnsureStage()
    {
        if (stageRoot != null) return;
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null || main.AbList.Count == 0)
            throw new InvalidOperationException("The asset list is not loaded.");

        // A scene loaded from the Scenes tab would overlap the home prefabs.
        var builder = UmaViewerBuilder.Instance;
        if (builder != null) builder.UnloadProp();

        stageRoot = new GameObject("Home Stage");
        cameraState = new PhotoSession(Camera.main, UmaViewerUI.Instance ? UmaViewerUI.Instance.CameraSettings : null);
        cameraState.Begin();
        orbit = Camera.main ? Camera.main.GetComponent<CameraOrbit>() : null;
        if (orbit == null) orbit = CameraOrbit.instance;
        if (orbit != null)
        {
            orbitWasEnabled = orbit.enabled;
            orbit.enabled = false;
        }

        for (int i = 0; i < EnvironmentKeys.Length; i++)
            LoadProp(EnvironmentKeys[i], stageRoot.transform);
        cameraLayout = LoadProp(CameraLayoutKey, stageRoot.transform);
        characterLayout = LoadProp(CharacterLayoutKey, stageRoot.transform);
        if (cameraLayout == null) missingAssets.Add(CameraLayoutKey);
        if (characterLayout == null) missingAssets.Add(CharacterLayoutKey);
    }

    IEnumerator ShowRoutine(HomeTalkEntry talk)
    {
        int token = ++loadToken;
        ClearCharacters(true);
        if (stageRoot == null) yield break;

        ApplyCamera(talk.CameraName);

        var builder = UmaViewerBuilder.Instance;
        if (builder == null) yield break;
        int standIndex = 0;
        for (int i = 0; i < talk.CharaIds.Length && standIndex < 3; i++)
        {
            CharaEntry chara = FindCharacter(talk.CharaIds[i]);
            if (chara == null) continue;
            string costume = FindCostume(chara.Id);
            if (string.IsNullOrEmpty(costume)) continue;

            yield return builder.LoadUma(chara, costume, false, string.Empty, false, true);
            if (token != loadToken) yield break;

            var container = builder.CurrentUMAContainer;
            if (container == null) continue;
            spawnedCharacters.Add(container);
            container.transform.SetParent(stageRoot.transform, true);

            Transform stand = FindStand(talk.PosId, standIndex);
            if (stand != null)
            {
                container.transform.position = stand.position;
                container.transform.rotation = stand.rotation;
            }
            standIndex++;
        }
    }

    void ClearCharacters(bool includeCurrent)
    {
        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var character = spawnedCharacters[i];
            if (character) DestroyObject(character.gameObject);
        }
        spawnedCharacters.Clear();

        var builder = UmaViewerBuilder.Instance;
        if (includeCurrent && builder != null && builder.CurrentUMAContainer != null)
            builder.UnloadUma();
    }

    GameObject LoadProp(string key, Transform parent)
    {
        UmaDatabaseEntry entry;
        var main = UmaViewerMain.Instance;
        if (main == null || !main.AbList.TryGetValue(key, out entry) || entry == null)
        {
            missingAssets.Add(key);
            return null;
        }
        if (!File.Exists(entry.Path))
        {
            missingAssets.Add(key);
            return null;
        }
        try
        {
            GameObject prefab = entry.Get<GameObject>();
            if (prefab == null) { missingAssets.Add(key); return null; }
            GameObject instance = Instantiate(prefab, parent, false);
            instance.name = Path.GetFileName(key);
            foreach (var camera in instance.GetComponentsInChildren<Camera>(true)) camera.enabled = false;
            loadedEntries.Add(entry);
            return instance;
        }
        catch (Exception exception)
        {
            missingAssets.Add(key);
            LastError = exception.Message;
            Debug.LogWarning("[Home] Could not load " + key + ": " + exception.Message);
            return null;
        }
    }

    Transform FindStand(int posId, int index)
    {
        if (characterLayout == null) return null;
        string name = HomeTalkCatalog.StandName(posId, index);
        Transform stand = FindNamed(characterLayout.transform, name);
        if (stand == null && index > 0)
            stand = FindNamed(characterLayout.transform, HomeTalkCatalog.StandName(posId, 0));
        if (stand == null && string.Equals(HomeTalkCatalog.CameraName(posId), "Mypage", StringComparison.OrdinalIgnoreCase))
            stand = FindNamed(characterLayout.transform, "MyPage");
        return stand;
    }

    static CharaEntry FindCharacter(int charaId)
    {
        var main = UmaViewerMain.Instance;
        if (main == null) return null;
        return main.Characters.FirstOrDefault(chara => chara != null && chara.Id == charaId)
            ?? main.MobCharacters.FirstOrDefault(chara => chara != null && chara.Id == charaId);
    }

    static string FindCostume(int charaId)
    {
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null) return null;
        string id = charaId.ToString("0000");
        string prefix = "3d/chara/body/bdy" + id + "_";
        string fallback = null;
        foreach (var pair in main.AbList)
        {
            if (pair.Key == null || !pair.Key.StartsWith(prefix, StringComparison.Ordinal)) continue;
            string rest = pair.Key.Substring(prefix.Length);
            int slash = rest.IndexOf('/');
            if (slash <= 0) continue;
            string costume = rest.Substring(0, slash);
            string expected = "/pfb_bdy" + id + "_" + costume;
            if (!rest.EndsWith(expected, StringComparison.Ordinal)) continue;
            if (costume == "00") return costume;
            if (fallback == null) fallback = costume;
        }
        return fallback;
    }

    static Transform FindNamed(Transform root, string name)
    {
        if (root == null || string.IsNullOrEmpty(name)) return null;
        return root.GetComponentsInChildren<Transform>(true)
            .FirstOrDefault(transform => string.Equals(transform.name, name, StringComparison.OrdinalIgnoreCase));
    }

    static void DestroyObject(GameObject target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
    }
}
