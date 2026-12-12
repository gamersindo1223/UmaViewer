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
    readonly List<int> spawnedCharaIds = new List<int>();
    readonly Dictionary<UmaContainerCharacter, float> mouthWeights = new Dictionary<UmaContainerCharacter, float>();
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
    public bool IsCharacterLoading { get; private set; }
    public IReadOnlyList<UmaContainerCharacter> SpawnedCharacters => spawnedCharacters;
    public IReadOnlyList<string> MissingAssets => missingAssets;
    public HomeTalkEntry CurrentTalk { get; private set; }

    void Update()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 lookPos = cam.transform.position;
        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var container = spawnedCharacters[i];
            if (container != null && container.TrackTarget != null)
                container.TrackTarget.position = lookPos;
        }
    }

    /// <summary>Builds the static scene once, then applies a talk. A null talk keeps the static home.</summary>
    public void Show(HomeTalkEntry talk, Action onCharactersReady = null)
    {
        LastError = null;
        try
        {
            bool stageWasLoaded = stageRoot != null;
            EnsureStage(!stageWasLoaded && talk == null);
            CurrentTalk = talk;
            if (talk == null)
            {
                loadToken++;
                IsCharacterLoading = false;
                ClearCharacters(true);
                ApplyCamera("Mypage");
                onCharactersReady?.Invoke();
                return;
            }
            if (HasSameSpawnedCast(talk.CharaIds))
            {
                ResetAllMouths();
                ApplyCamera(talk.CameraName);
                for (int i = 0; i < spawnedCharacters.Count; i++)
                {
                    Transform stand = FindStand(talk.PosId, i);
                    if (stand != null && spawnedCharacters[i] != null)
                    {
                        spawnedCharacters[i].transform.position = stand.position;
                        spawnedCharacters[i].transform.rotation = stand.rotation;
                    }
                }
                onCharactersReady?.Invoke();
                return;
            }
            StartCoroutine(ShowRoutine(talk, onCharactersReady));
        }
        catch (Exception exception)
        {
            UmaViewerPanelStyle.HideLoading();
            IsCharacterLoading = false;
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
        IsCharacterLoading = false;
        UmaViewerPanelStyle.HideLoading();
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

    void EnsureStage(bool hidePopupWhenDone = false)
    {
        if (stageRoot != null) return;
        var main = UmaViewerMain.Instance;
        if (main == null || main.AbList == null || main.AbList.Count == 0)
            throw new InvalidOperationException("The asset list is not loaded.");

        // A scene loaded from the Scenes tab would overlap the home prefabs.
        var builder = UmaViewerBuilder.Instance;
        if (builder != null) builder.UnloadProp();

        int totalSteps = EnvironmentKeys.Length + 2;
        UmaViewerPanelStyle.ShowLoading(0, totalSteps, "Loading Home Stage");
        try
        {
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
            {
                UmaViewerPanelStyle.ShowLoading(i + 1, totalSteps, "Loading Home Stage");
                LoadProp(EnvironmentKeys[i], stageRoot.transform);
            }
            UmaViewerPanelStyle.ShowLoading(EnvironmentKeys.Length + 1, totalSteps, "Loading Home Camera Layout");
            cameraLayout = LoadProp(CameraLayoutKey, stageRoot.transform);
            UmaViewerPanelStyle.ShowLoading(totalSteps, totalSteps, "Loading Home Stand Layout");
            characterLayout = LoadProp(CharacterLayoutKey, stageRoot.transform);
            if (cameraLayout == null) missingAssets.Add(CameraLayoutKey);
            if (characterLayout == null) missingAssets.Add(CharacterLayoutKey);
        }
        finally
        {
            if (hidePopupWhenDone) UmaViewerPanelStyle.HideLoading();
        }
    }

    IEnumerator ShowRoutine(HomeTalkEntry talk, Action onCharactersReady)
    {
        int token = ++loadToken;
        IsCharacterLoading = true;
        try
        {
            ClearCharacters(true);
            if (stageRoot == null) yield break;

            ApplyCamera(talk.CameraName);

            var builder = UmaViewerBuilder.Instance;
            if (builder == null) yield break;
            int totalToSpawn = Math.Min(3, talk.CharaIds != null ? talk.CharaIds.Length : 0);
            int standIndex = 0;
            for (int i = 0; talk.CharaIds != null && i < talk.CharaIds.Length && standIndex < 3; i++)
            {
                CharaEntry chara = FindCharacter(talk.CharaIds[i]);
                if (chara == null) continue;
                string costume = FindCostume(chara.Id);
                if (string.IsNullOrEmpty(costume)) continue;

                UmaViewerPanelStyle.ShowLoading(standIndex + 1, Math.Max(1, totalToSpawn), "Loading " + chara.GetName());
                yield return null;
                if (token != loadToken) yield break;

                yield return builder.LoadUma(chara, costume, false, string.Empty, false, true);
                if (token != loadToken) yield break;

                var container = builder.CurrentUMAContainer;
                if (container == null) continue;
                spawnedCharacters.Add(container);
                spawnedCharaIds.Add(chara.Id);
                mouthWeights[container] = 0f;
                container.transform.SetParent(stageRoot.transform, true);

                Transform stand = FindStand(talk.PosId, standIndex);
                if (stand != null)
                {
                    container.transform.position = stand.position;
                    container.transform.rotation = stand.rotation;
                }
                standIndex++;
            }
            if (token == loadToken) onCharactersReady?.Invoke();
        }
        finally
        {
            if (token == loadToken)
            {
                IsCharacterLoading = false;
                UmaViewerPanelStyle.HideLoading();
            }
        }
    }

    bool HasSameSpawnedCast(int[] requestedIds)
    {
        if (requestedIds == null) return false;
        int expected = Math.Min(3, requestedIds.Length);
        if (expected == 0 || spawnedCharacters.Count != expected || spawnedCharaIds.Count != expected)
            return false;
        for (int i = 0; i < expected; i++)
        {
            if (spawnedCharacters[i] == null || spawnedCharaIds[i] != requestedIds[i])
                return false;
        }
        return true;
    }

    /// <summary>Ray-tests all spawned 3D Uma characters on the Home stage.</summary>
    public bool TryRaycastCharacter(Ray ray, out UmaContainerCharacter hitCharacter, out int charaId)
    {
        hitCharacter = null;
        charaId = 0;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var container = spawnedCharacters[i];
            if (container == null || !container.gameObject.activeInHierarchy) continue;

            bool anyRendererTested = false;
            var renderers = container.GetComponentsInChildren<Renderer>(false);
            for (int r = 0; r < renderers.Length; r++)
            {
                var renderer = renderers[r];
                if (renderer == null || !renderer.enabled) continue;
                Bounds bounds = renderer.bounds;
                if (bounds.size.sqrMagnitude < 0.0001f) continue;
                anyRendererTested = true;
                bounds.Expand(0.08f);
                if (bounds.IntersectRay(ray, out float distance) && distance >= 0f && distance < bestDistance)
                {
                    bestDistance = distance;
                    hitCharacter = container;
                    charaId = container.CharaEntry != null ? container.CharaEntry.Id : (i < spawnedCharaIds.Count ? spawnedCharaIds[i] : 0);
                }
            }

            if (!anyRendererTested)
            {
                Bounds fallback = new Bounds(container.transform.position + Vector3.up * 0.85f, new Vector3(0.6f, 1.7f, 0.6f));
                if (fallback.IntersectRay(ray, out float distance) && distance >= 0f && distance < bestDistance)
                {
                    bestDistance = distance;
                    hitCharacter = container;
                    charaId = container.CharaEntry != null ? container.CharaEntry.Id : (i < spawnedCharaIds.Count ? spawnedCharaIds[i] : 0);
                }
            }
        }
        return hitCharacter != null;
    }

    /// <summary>Animates mouth vowel morph on the speaking Uma and closes non-speaking mouths.</summary>
    public void SetSpeakingMouth(int speakerCharaId, float open01)
    {
        float dt = Mathf.Max(0.001f, Time.unscaledDeltaTime);
        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var container = spawnedCharacters[i];
            if (container == null) continue;
            int id = container.CharaEntry != null ? container.CharaEntry.Id : (i < spawnedCharaIds.Count ? spawnedCharaIds[i] : 0);
            bool isSpeaker = (speakerCharaId > 0 && id == speakerCharaId)
                || (speakerCharaId <= 0 && spawnedCharacters.Count == 1);
            float target = isSpeaker ? Mathf.Clamp01(open01) : 0f;
            mouthWeights.TryGetValue(container, out float current);
            float speed = target > current ? 22f : 14f;
            float next = Mathf.MoveTowards(current, target, speed * dt);
            mouthWeights[container] = next;
            ApplyMouthWeight(container, next);
        }
    }

    public void ResetAllMouths()
    {
        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var container = spawnedCharacters[i];
            if (container == null) continue;
            mouthWeights[container] = 0f;
            ApplyMouthWeight(container, 0f);
        }
    }

    static void ApplyMouthWeight(UmaContainerCharacter container, float weight)
    {
        var face = container != null ? container.FaceDrivenKeyTarget : null;
        if (face == null || face.MouthMorphs == null || face.MouthMorphs.Count == 0) return;
        for (int i = 0; i < face.MouthMorphs.Count; i++)
            face.MouthMorphs[i].weight = i == 0 ? weight : 0f;
        face.ChangeMorphMouth();
    }

    void ClearCharacters(bool includeCurrent)
    {
        for (int i = 0; i < spawnedCharacters.Count; i++)
        {
            var character = spawnedCharacters[i];
            if (character) DestroyObject(character.gameObject);
        }
        spawnedCharacters.Clear();
        spawnedCharaIds.Clear();
        mouthWeights.Clear();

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
