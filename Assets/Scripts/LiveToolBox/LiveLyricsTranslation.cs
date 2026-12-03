using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// English live-song subtitles from the hachimi-tl-en community translation. That mod ships one
/// file per song at localized_data/assets/lyrics/m{id}_lyrics.json, keyed by the same millisecond
/// timestamps the game's own lyric asset uses, so the lines align by time instead of by index.
/// Files are cached next to Config.json; when a song has no translation, or the network is down,
/// the Japanese lines are kept rather than machine-translated.
/// </summary>
public static class LiveLyricsTranslation
{
    public const string BaseUrl =
        "https://raw.githubusercontent.com/UmaTL/hachimi-tl-en/refs/heads/main/localized_data/assets/lyrics/";

    static readonly Dictionary<int, Dictionary<int, string>> cache = new Dictionary<int, Dictionary<int, string>>();
    static bool networkUnavailable;

    public static string CacheDirectory => Path.Combine(Path.GetDirectoryName(Config.configPath), "live_lyrics_en");

    public static void ResetNetworkLatch() => networkUnavailable = false;

    /// <summary>Translated lines for one song, keyed by millisecond timestamp, or null.</summary>
    public static Dictionary<int, string> TryGet(int songId)
    {
        if (cache.TryGetValue(songId, out var cached)) return cached;

        string path = PathFor(songId);
        if (File.Exists(path))
        {
            var parsed = Parse(File.ReadAllText(path));
            if (parsed != null)
            {
                cache[songId] = parsed;
                return parsed;
            }
        }

        if (networkUnavailable) return null;

        var downloaded = Download(songId);
        if (downloaded == null) return null;
        cache[songId] = downloaded;
        return downloaded;
    }

    public static int ParseMilliseconds(string value)
    {
        if (string.IsNullOrEmpty(value)) return -1;
        value = value.Trim();
        if (int.TryParse(value, out int milliseconds)) return milliseconds;
        if (float.TryParse(value, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out float parsed))
            return Mathf.RoundToInt(parsed);
        return -1;
    }

    static string PathFor(int songId) => Path.Combine(CacheDirectory, $"m{songId}_lyrics.json");

    static Dictionary<int, string> Download(int songId)
    {
        string url = BaseUrl + $"m{songId}_lyrics.json";
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 4;
            request.SendWebRequest();
            while (!request.isDone) { }

            if (request.result != UnityWebRequest.Result.Success)
            {
                // 404 means this song simply has no translation yet; anything else (timeout,
                // no route) is a network problem, and the rest of the session should not stall.
                if (request.responseCode != 404) networkUnavailable = true;
                Debug.LogWarning($"[Lyrics] English lyrics for m{songId} unavailable: {request.error}");
                return null;
            }

            string text = request.downloadHandler.text;
            var parsed = Parse(text);
            if (parsed == null) return null;

            try
            {
                Directory.CreateDirectory(CacheDirectory);
                File.WriteAllText(PathFor(songId), text);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"[Lyrics] Could not cache English lyrics for m{songId}: {exception.Message}");
            }
            return parsed;
        }
    }

    static Dictionary<int, string> Parse(string json)
    {
        try
        {
            var root = JObject.Parse(json);
            var result = new Dictionary<int, string>(root.Count);
            foreach (var property in root.Properties())
            {
                if (property.Value.Type == JTokenType.String && int.TryParse(property.Name, out int milliseconds))
                {
                    result[milliseconds] = (string)property.Value;
                }
            }
            return result.Count > 0 ? result : null;
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"[Lyrics] Could not parse English lyrics: {exception.Message}");
            return null;
        }
    }
}
