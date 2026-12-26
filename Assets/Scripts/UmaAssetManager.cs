using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;


public class UmaAssetManager : MonoBehaviour
{
    public static UmaAssetManager instance;

    private Dictionary<string, AssetBundle> LoadedBundles = new Dictionary<string, AssetBundle>();
    private Dictionary<string, AssetBundle> NeverUnload = new Dictionary<string, AssetBundle>();

    public static int LoadedBundleCount => instance ? instance.LoadedBundles.Count + instance.NeverUnload.Count : 0;
    public static IReadOnlyList<string> LoadedBundleNames =>
        instance ? instance.LoadedBundles.Keys.Concat(instance.NeverUnload.Keys).OrderBy(k => k, StringComparer.Ordinal).ToArray()
                 : Array.Empty<string>();

    public static Shader HairShader,
        FaceShader,
        EyeShader,
        CheekShader,
        EyebrowShader,
        AlphaShader,
        BodyAlphaShader,
        BodyBehindAlphaShader;

    public static event Action<UmaDatabaseEntry> OnLoadedBundleUpdate;
    public static event Action<UmaDatabaseEntry> OnLoadedBundleRemove;
    public static event Action OnLoadedBundleClear;
    public static event Action<int, int, string> OnLoadProgressChange;

    public static Coroutine LoadCoroutine;

    private void Awake()
    {
        if (instance)
        {
            DestroyImmediate(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(this);
    }

    private void OnDestroy()
    {
        // PreLoadAsset's final assignment is not reached when Play/scene teardown cancels
        // its coroutine. Only this singleton owns the static loader; duplicate managers do not.
        if (instance != this) return;
        LoadCoroutine = null;
        instance = null;
    }

    public static void PreLoadAndRun(List<UmaDatabaseEntry> entries, Action OnDone)
    {
        if (LoadCoroutine != null)
        {
            UmaViewerUI.Instance?.ShowMessage("Already loading assets. Please wait.", UIMessageType.Warning);
            return;
        }
        LoadCoroutine = instance.StartCoroutine(instance.PreLoadAsset(entries, OnDone));
    }

    private IEnumerator PreLoadAsset(List<UmaDatabaseEntry> entries, Action OnDone)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        var files = entries.SelectMany(e => SearchAB(UmaViewerMain.Instance, e)).Distinct().ToList();
        int total = files.Count;
        try
        {
            OnLoadProgressChange?.Invoke(0, total, "Checking assets ");
            yield return null;
            bool download = Config.Instance.WorkMode == WorkMode.Standalone || Config.Instance.DownloadMissingResources;
            if (download)
            {
                var missing = files.Where(e => !Exist(e) && !File.Exists(e.Path)).ToList();
                if (missing.Count > 0)
                {
                    Debug.Log($"[Preload] Downloading {missing.Count} of {total} assets");
                    var batch = UmaViewerDownload.DownloadAssets(missing, (n, count, stage) => OnLoadProgressChange?.Invoke(n, count, stage));
                    using (batch as IDisposable)
                        while (batch.MoveNext()) yield return batch.Current;
                }
            }

            Debug.Log($"[Preload] Loading {total} assets");
            OnLoadProgressChange?.Invoke(0, total, "Loading assets ");
            yield return null;
            var frame = timer.ElapsedMilliseconds;
            for (int i = 0; i < total; ++i)
            {
                var entry = files[i];
                // FilePath can synchronously download. Never retry a failed batch on the UI thread.
                if (!Exist(entry))
                {
                    string path = entry.Path;
                    if (!File.Exists(path) || (entry.IsAssetBundle && !LoadAB(entry, filePath: path)))
                    {
                        string hint = download ? "Check your connection and retry." : "Check your game data or enable missing resource downloads.";
                        string error = $"Could not load {entry.Name} ({i + 1}/{total}). {hint}";
                        Debug.LogWarning("[Preload] " + error);
                        UmaViewerUI.Instance?.ShowMessage(error, UIMessageType.Error);
                        yield break;
                    }
                }
                if (i + 1 == total || timer.ElapsedMilliseconds - frame >= 8)
                {
                    OnLoadProgressChange?.Invoke(i + 1, total, i + 1 == total ? "Finishing " : "Loading assets ");
                    yield return null;
                    frame = timer.ElapsedMilliseconds;
                }
            }
        }
        finally
        {
            LoadCoroutine = null;
            OnLoadProgressChange?.Invoke(-1, total, null);
        }
        Debug.Log($"[Preload] Ready: {total}/{total} in {timer.ElapsedMilliseconds} ms");
        OnDone?.Invoke();
    }

    public static AssetBundle LoadAssetBundle(UmaDatabaseEntry entry, bool neverUnload = false, bool isRecursive = true)
    {
        if (Exist(entry)) return Get(entry);
        if (isRecursive)
        {
            var Main = UmaViewerMain.Instance;
            foreach (var e in SearchAB(Main, entry))
            {
                LoadAB(e, neverUnload);
            }
            return Get(entry);
        }

        LoadAB(entry, neverUnload);
        return Get(entry);
    }

    public static void UnloadAssetBundle(UmaDatabaseEntry entry, bool unloadAllObjects)
    {
        if (instance.NeverUnload.ContainsKey(entry.Name) || !instance.LoadedBundles.ContainsKey(entry.Name)) return;
        var bundle = instance.LoadedBundles[entry.Name];
        if(bundle != null)
        {
            bundle.Unload(unloadAllObjects);
        }
        instance.LoadedBundles.Remove(entry.Name);
        OnLoadedBundleRemove.Invoke(entry);
    }

    private static bool LoadAB(UmaDatabaseEntry entry, bool neverUnload = false, string filePath = null)
    {
        if (Exist(entry.Name)) return true;
        filePath ??= entry.FilePath;
        if (File.Exists(filePath))
        {
            if (!entry.IsAssetBundle)
            {
                //used for audio files
                AddOrUpdate(entry.Name, null, neverUnload);
                OnLoadedBundleUpdate?.Invoke(entry);
            }
            else
            {
                AssetBundle bundle;
                if (!entry.IsEncrypted)
                {
                    bundle = AssetBundle.LoadFromFile(filePath);
                }
                else
                {
                    bundle = AssetBundle.LoadFromStream(new UmaAssetBundleStream(filePath, entry.FKey));
                }
                if (!bundle)
                {
                    Debug.Log(filePath + " exists and doesn't work");
                    UmaViewerUI.Instance?.ShowMessage(filePath + " exists and doesn't work", UIMessageType.Error);
                    return false;
                }
                if (bundle.name == "shader.a")
                {
                    neverUnload = true;
                    EyeShader       = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/charactertooneyet.shader");
                    FaceShader      = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/charactertoonfacetser.shader");
                    HairShader      = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/charactertoonhairtser.shader");
                    AlphaShader     = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/characteralphanolinetoonhairtser.shader");
                    CheekShader     = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/charactermultiplycheek.shader");
                    EyebrowShader   = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/charactertoonmayu.shader");
                    BodyAlphaShader = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/characteralphanolinetoontser.shader");
                    BodyBehindAlphaShader = (Shader)bundle.LoadAsset("assets/_gallop/resources/shader/3d/character/characteralphanolinetoonbehindtser.shader");
                }
                AddOrUpdate(entry.Name, bundle, neverUnload);
                if (!neverUnload)
                {
                    OnLoadedBundleUpdate?.Invoke(entry);
                }
            }
            return true;
        }
        else
        {
            Debug.LogError($"{entry.Name} - {filePath} does not exist");
            UmaViewerUI.Instance?.ShowMessage($"{entry.Name} - {filePath} does not exist", UIMessageType.Error);
        }
        return false;
    }

    /// <summary> Returns entry with all dependencies </summary>
    public static List<UmaDatabaseEntry> SearchAB(UmaViewerMain Main, UmaDatabaseEntry entry)
    {
        if (!string.IsNullOrEmpty(entry.Prerequisites))
        {
            if (entry.CachedPrerequisites != null) { 
                return new List<UmaDatabaseEntry>() { entry }.Concat(entry.CachedPrerequisites).ToList(); 
            }
            else
            {
                var prerequisites = new List<UmaDatabaseEntry>();
                foreach (string prerequisite in entry.Prerequisites.Split(';'))
                {
                    prerequisites.AddRange(SearchAB(Main, Main.AbList[prerequisite]));
                }
                entry.CachedPrerequisites = prerequisites;
                return new List<UmaDatabaseEntry>() { entry }.Concat(entry.CachedPrerequisites).ToList();
            }
        }
        return new List<UmaDatabaseEntry>() { entry };
    }

    public static AssetBundle Get(string name) => instance.LoadedBundles[name];

    public static AssetBundle Get(UmaDatabaseEntry entry) => Get(entry.Name);

    public static void AddOrUpdate(string name, AssetBundle bundle, bool neverUnload = false)
    {
        if (instance.LoadedBundles.ContainsKey(name))
        {
            instance.LoadedBundles[name] = bundle;
        }
        else
        {
            instance.LoadedBundles.Add(name, bundle);
        }

        if (neverUnload)
        {
            if (instance.NeverUnload.ContainsKey(name))
            {
                instance.NeverUnload[name] = bundle;
            }
            else
            {
                instance.NeverUnload.Add(name, bundle);
            }
        }
    }

    public static bool Exist(string name) => instance.LoadedBundles.ContainsKey(name) && instance.LoadedBundles[name] != null;

    public static bool Exist(UmaDatabaseEntry entry) => Exist(entry.Name);

    public static bool Exist(AssetBundle bundle) => instance.LoadedBundles.ContainsValue(bundle);

    public static void UnloadAllBundle(bool unloadAllObjects = false)
    {
        foreach (var bundle in instance.LoadedBundles)
        {
            if (!instance.NeverUnload.ContainsKey(bundle.Key) && bundle.Value)
            {
                bundle.Value.Unload(unloadAllObjects);
            }
        }

        if (unloadAllObjects)
        {
            var builder = UmaViewerBuilder.Instance;
            if (builder)
            {
                if (builder.CurrentUMAContainer)
                    builder.UnloadUma();
                if (builder.CurrentOtherContainer)
                    Destroy(builder.CurrentOtherContainer.gameObject);
            }
        }

        instance.LoadedBundles.Clear();
        foreach (var bundle in instance.NeverUnload)
        {
            instance.LoadedBundles.Add(bundle.Key, bundle.Value);
        }
        OnLoadedBundleClear?.Invoke();
    }
}

