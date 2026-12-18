using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.Networking;

namespace Gallop.Live
{
    // Only ordinary viewer Play opts into fetching audio. Reference and rehearsal reads stay local.
    public sealed class LiveSoundCache
    {
        internal long? Timestamp;
        internal LiveNativeRosterAudioContext Context;
        readonly Dictionary<string, UmaDatabaseEntry> pending = new Dictionary<string, UmaDatabaseEntry>();
        readonly HashSet<string> requested = new HashSet<string>();
        internal bool Pending => pending.Count != 0;
        internal string Failure { get; private set; }

        internal static bool Enabled
        {
            get
            {
#if UNITY_EDITOR
                if (Config.LocalRehearsal) return false;
#endif
                return Config.Instance.DownloadMissingResources;
            }
        }

        internal static bool IsLiveSound(UmaDatabaseEntry e) => e.Type == UmaFileType.sound &&
            e.Name != null && e.Name.StartsWith("sound/l/", StringComparison.Ordinal) &&
            (e.Name.EndsWith(".acb", StringComparison.Ordinal) || e.Name.EndsWith(".awb", StringComparison.Ordinal));

        internal static string CachePath(UmaDatabaseEntry entry)
        {
            var hash = entry.Url;
            if (hash == null || hash.Length != 32 || hash.Any(c => !(c >= 'A' && c <= 'Z' || c >= '2' && c <= '7')))
                throw new InvalidDataException("Invalid Live audio manifest hash.");
#if UNITY_EDITOR
            string folder = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Config.configPath), "..", "LiveCache"));
#else
            string folder = Path.Combine(UnityEngine.Application.persistentDataPath, "LiveCache");
#endif
            return Path.Combine(folder, "sound", hash.Substring(0, 2), hash);
        }

        internal bool Check(UmaDatabaseEntry entry)
        {
            if (LiveNativeRosterSoundBank.IsLocal(entry)) return true;
            if (Enabled && IsLiveSound(entry) && entry.Size >= 4 && entry.Size <= (128L << 20) &&
                !File.Exists(entry.Path) && requested.Add(entry.Url)) pending[entry.Url] = entry;
            return false;
        }

        internal IEnumerator Fetch(bool progress)
        {
            try
            {
                int index = 0;
                foreach (var entry in pending.Values)
                {
                    if (!Enabled) { Failure = "Audio downloads are disabled."; yield break; }
                    if (progress) UmaViewerPanelStyle.ShowLoading(index++, pending.Count, "Caching Live audio ");
                    if (LiveNativeRosterSoundBank.IsLocal(entry)) continue;
                    using var request = UnityWebRequest.Get(UmaViewerDownload.GetGenericRequestUrl(entry.Url));
                    request.redirectLimit = 0;
                    request.timeout = 45;
                    var operation = request.SendWebRequest();
                    while (!operation.isDone)
                    {
                        if (request.downloadedBytes > (ulong)entry.Size) { request.Abort(); break; }
                        yield return null;
                    }
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        Failure = "Cannot cache " + entry.Name + ": " + request.error;
                        yield break;
                    }
                    try { Store(entry, request.downloadHandler.data); }
                    catch (Exception e) when (e is IOException || e is InvalidDataException || e is UnauthorizedAccessException || e is ArgumentException)
                    {
                        Failure = "Cannot cache " + entry.Name + ": " + e.Message;
                        yield break;
                    }
                }
            }
            finally
            {
                pending.Clear();
                if (progress) UmaViewerPanelStyle.HideLoading();
            }
        }

        internal static void Store(UmaDatabaseEntry entry, byte[] bytes)
        {
            if (!IsLiveSound(entry) || bytes == null || bytes.Length < 4 || bytes.Length != entry.Size ||
                System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != (entry.Name.EndsWith(".acb", StringComparison.Ordinal) ? "@UTF" : "AFS2"))
                throw new InvalidDataException("Unexpected Live audio format or size.");
            string path = CachePath(entry);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".part";
            try
            {
                using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    file.Write(bytes, 0, bytes.Length);
                if (!File.Exists(path)) File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
