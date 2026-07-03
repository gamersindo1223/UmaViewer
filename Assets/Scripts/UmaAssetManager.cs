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
    private Dictionary<string, AssetBundle> LoadedByPath = new Dictionary<string, AssetBundle>(); // physical file -> bundle (hash-deduped bundles share one file)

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

    public static void PreLoadAndRun(List<UmaDatabaseEntry> entries, Action OnDone)
    {
        if (LoadCoroutine != null) return;
        LoadCoroutine = instance.StartCoroutine(instance.PreLoadAsset(entries, OnDone));
    }

    private IEnumerator PreLoadAsset(List<UmaDatabaseEntry> entries, Action OnDone)
    {
        var Main = UmaViewerMain.Instance;
        List<UmaDatabaseEntry> result = new List<UmaDatabaseEntry>();
        foreach (var entry in entries)
        {
            result.AddRange(SearchAB(Main, entry));
        }

        if (Config.Instance.WorkMode == WorkMode.Standalone)
        {
            yield return UmaViewerDownload.DownloadAssets(result.ToList(), UmaSceneController.instance.LoadingProgressChange);
        }

        var percent_num = result.Count / 100;
        for (int i = 0; i < result.Count; i++)
        {   
            var entry = result[i];
            if (!entry.IsAssetBundle)
            {
                var file = entry.FilePath;  // trigger download
                OnLoadProgressChange?.Invoke(i, result.Count, null);
                yield return null;
            }
            else
            {
                var exist = LoadAB(result[i]);
                if (!exist && percent_num > 0 && i % percent_num == 0)
                {
                    OnLoadProgressChange?.Invoke(i, result.Count, null);
                    yield return null;
                }
            }
        }

        OnLoadProgressChange?.Invoke(-1, result.Count, null);
        LoadCoroutine = null;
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
        instance.LoadedBundles.Remove(entry.Name);
        if (bundle != null)
        {
            // Hash-deduped bundles: several names can reference ONE bundle. Only truly Unload it when no other
            // name (or NeverUnload) still references it — otherwise the siblings would break.
            bool stillReferenced = instance.LoadedBundles.ContainsValue(bundle) || instance.NeverUnload.ContainsValue(bundle);
            if (!stillReferenced)
            {
                bundle.Unload(unloadAllObjects);
                foreach (var p in instance.LoadedByPath.Where(kv => kv.Value == bundle).Select(kv => kv.Key).ToList())
                    instance.LoadedByPath.Remove(p);
            }
        }
        OnLoadedBundleRemove.Invoke(entry);
    }

    private static bool LoadAB(UmaDatabaseEntry entry, bool neverUnload = false)
    {
        string filePath = entry.FilePath; //downloads the file
        if (Exist(entry.Name))
        {
            return true;
        }
        // Hash-deduped bundles: multiple entry names can map to ONE physical file. If that file is already
        // loaded (under a different name), reuse the loaded AssetBundle — Unity returns null and logs
        // "same files already loaded" if you load it twice. Fixes cut-in clips whose body/face/camera
        // share a single bundle (previously NRE'd at bundle.name).
        else if (entry.IsAssetBundle && instance.LoadedByPath.TryGetValue(filePath, out var sharedBundle) && sharedBundle != null)
        {
            AddOrUpdate(entry.Name, sharedBundle, neverUnload);
            if (!neverUnload) OnLoadedBundleUpdate?.Invoke(entry);
            return true;
        }
        else if (File.Exists(filePath))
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
                instance.LoadedByPath[filePath] = bundle;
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
        // keep only filePath->bundle reuse entries whose bundle survived (NeverUnload); drop the unloaded rest
        instance.LoadedByPath = instance.LoadedByPath
            .Where(kv => kv.Value != null && instance.NeverUnload.ContainsValue(kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value);
        OnLoadedBundleClear?.Invoke();
    }
}

