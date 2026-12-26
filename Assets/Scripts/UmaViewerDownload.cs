using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using static UmaViewerUI;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;

public class UmaViewerDownload : MonoBehaviour
{
    public static string MANIFEST_ROOT_URL = "https://prd-storage-app-umamusume.akamaized.net/dl/resources/Manifest";
    public static string GENERIC_BASE_URL = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/Generic";
#if UNITY_ANDROID && !UNITY_EDITOR
    public static string ASSET_BASE_URL = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/Android/assetbundles/";
#else
    public static string ASSET_BASE_URL = "https://prd-storage-game-umamusume.akamaized.net/dl/resources/Windows/assetbundles/";
#endif

    private const int maxConcurrentDownloads = 30;
    private static SemaphoreSlim semaphore = new SemaphoreSlim(maxConcurrentDownloads);
    private const int requestTimeout = 45;
    private static List<Task> downloadTasks = new List<Task>();

    public static IEnumerator DownloadText(string url, System.Action<string> callback)
    {
#if UNITY_EDITOR
        if (Config.LocalRehearsal) throw new InvalidOperationException("Downloads are disabled in local rehearsal.");
#endif
        UnityWebRequest www = UnityWebRequest.Get(url);
        www.timeout = 3;
        yield return www.SendWebRequest();
        
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
            callback("");
        }
        else
        {
            callback(www.downloadHandler.text);
        }
    }

    public static void DownloadAssetSync(UmaDatabaseEntry entry, Action<string , UIMessageType> callback = null)
    {
        string baseurl = entry.IsAssetBundle ? GetAssetRequestUrl(entry.Url) : GetGenericRequestUrl(entry.Url);

        using UnityWebRequest www = UnityWebRequest.Get(baseurl);
        www.timeout = requestTimeout;
        www.SendWebRequest();
        while (!www.isDone) { }
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
            callback?.Invoke($"Failed to download resources : {www.error}", UIMessageType.Error);
        }
        else
        {
            SaveAsset(entry, www.downloadHandler.data, callback);
        }
    }
  
    public static IEnumerator DownloadAssets(List<UmaDatabaseEntry> entries, Action<int, int, string> callback = null)
    {
        entries = entries.Where(e => !File.Exists(e.Path)).GroupBy(e => e.Url).Select(g => g.First()).ToList();
        if (entries.Count == 0) yield break;
        var active = new List<(UmaDatabaseEntry entry, UnityWebRequest request)>();
        int next = 0, completed = 0, reported = -1, seconds = -1;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            while (next < entries.Count || active.Count > 0)
            {
                while (next < entries.Count && active.Count < maxConcurrentDownloads)
                {
                    var entry = entries[next++];
                    var request = UnityWebRequest.Get(entry.IsAssetBundle ? GetAssetRequestUrl(entry.Url) : GetGenericRequestUrl(entry.Url));
                    active.Add((entry, request));
                    request.timeout = requestTimeout;
                    request.SendWebRequest();
                }
                for (int i = active.Count - 1; i >= 0; --i)
                {
                    var (entry, request) = active[i];
                    if (!request.isDone) continue;
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        SaveAsset(entry, request.downloadHandler.data);
                        if (File.Exists(entry.Path)) ++completed;
                    }
                    else
                    {
                        Debug.LogWarning($"[Preload] Download failed: {entry.Name}, {request.error}");
                    }
                    request.Dispose();
                    active.RemoveAt(i);
                }
                if (reported != completed || seconds != (int)timer.Elapsed.TotalSeconds)
                {
                    seconds = (int)timer.Elapsed.TotalSeconds;
                    reported = completed;
                    callback?.Invoke(completed, entries.Count, $"Downloading  {seconds}s  ");
                }
                yield return null;
            }
        }
        finally
        {
            foreach (var item in active) item.request.Dispose();
        }
    }

    public static async void DownloadAssets(IEnumerable<UmaDatabaseEntry> entrys)
    {
        downloadTasks.Clear();
        foreach (var entry in entrys)
        {
            await semaphore.WaitAsync();
            downloadTasks.Add(DownloadTask(entry, semaphore));
        }
        await Task.WhenAll(downloadTasks);
    }

    public static async Task DownloadTask(UmaDatabaseEntry entry, SemaphoreSlim semaphore)
    {
        if (!File.Exists(entry.Path))
        {
            string baseurl = (string.IsNullOrEmpty(Path.GetExtension(entry.Name)) ? GetAssetRequestUrl(entry.Url) : GetGenericRequestUrl(entry.Url));
            using UnityWebRequest www = UnityWebRequest.Get(baseurl);
            www.SendWebRequest();
            await Task.Run(() => { while (!www.isDone) { } });
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                SaveAsset(entry, www.downloadHandler.data);
            }
        }   
        semaphore.Release();
    }

    static void SaveAsset(UmaDatabaseEntry entry, byte[] bytes, Action<string, UIMessageType> callback = null)
    {
        try
        {
            if (Gallop.Live.LiveSoundCache.IsLiveSound(entry))
            {
                Gallop.Live.LiveSoundCache.Store(entry, bytes);
                return;
            }
            if (bytes.Length == 0 || entry.Size > 0 && bytes.LongLength != entry.Size)
                throw new InvalidDataException("Unexpected downloaded asset size.");
            string path = entry.DownloadPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporary = path + "." + Guid.NewGuid().ToString("N");
            try
            {
                using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    file.Write(bytes, 0, bytes.Length);
                if (!File.Exists(path)) File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        catch (Exception e) when (e is IOException || e is InvalidDataException || e is UnauthorizedAccessException)
        {
            string error = $"Could not cache {entry.Name}: {e.GetType().Name}";
            Debug.LogWarning("[Preload] " + error);
            callback?.Invoke(error, UIMessageType.Error);
        }
    }

    public static string GetManifestRequestUrl(string hash)
    {
        return $"{MANIFEST_ROOT_URL}/{hash.Substring(0, 2)}/{hash}";
    }

    public static string GetGenericRequestUrl(string hash)
    {
#if UNITY_EDITOR
        if (Config.LocalRehearsal) throw new InvalidOperationException("Downloads are disabled in local rehearsal.");
#endif
        return $"{GENERIC_BASE_URL}/{hash.Substring(0, 2)}/{hash}";
    }
    
    public static string GetAssetRequestUrl(string hash)
    {
#if UNITY_EDITOR
        if (Config.LocalRehearsal) throw new InvalidOperationException("Downloads are disabled in local rehearsal.");
#endif
        return $"{ASSET_BASE_URL}/{hash.Substring(0, 2)}/{hash}";
    }
}
