using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using UnityEngine;

// The only executable is the viewer's own .NET host. Neither configured folder is a tool search path.
internal static class CharacterImport
{
    internal static string Project(string key) => key switch
    {
        "honkai" => "StarRail", "silver-palace" => "SilverPalace", "wuwa" => "WuWa", "zzz" => "ZZZ", "genshin" => "Genshin",
        _ => throw new ArgumentException("No native reader for this game.")
    };

    internal static string Tools => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "tools", "model_import", ".local"));
    internal static string Cache(string key)
    {
#if UNITY_EDITOR
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "LiveCache"));
#else
        string root = Application.persistentDataPath;
#endif
        return Path.Combine(root, "models", Project(key));
    }

    // Match ProSek's thumbnail layout without sharing reader packages or installation-specific catalogs.
    internal static string PortraitDir(string key)
    {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!Path.IsPathFullyQualified(local)) throw new IOException("Local application data folder unavailable.");
        return Path.Combine(local, "gamersindo1223", "LiveCache", "models", Project(key), key == "zzz" ? "portraits" : "portraits-v2");
    }

    internal static string ModelId(string id)
    {
        using var hash = SHA256.Create();
        return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(id)), 0, 12).Replace("-", "");
    }

    static string Quote(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains("\"") || value.Any(char.IsControl))
            throw new ArgumentException("Invalid character import argument.");
        return "\"" + value.Replace('\\', '/') + "\"";
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    static extern bool GlobalMemoryStatusEx([System.Runtime.InteropServices.In, System.Runtime.InteropServices.Out] ulong[] status);

    // Same MEMORYSTATUSEX fields and reserves as tools/model_import/portraits.py.
    internal static bool PreviewMemoryAvailable(bool running = false)
    {
        var status = new ulong[8];
        status[0] = 64;
        return Environment.OSVersion.Platform == PlatformID.Win32NT && GlobalMemoryStatusEx(status) &&
            (running ? status[4] >= 2UL << 30 : status[2] >= 2UL << 30 && status[4] >= 3UL << 30);
    }

    static string TrimDir(string path) => Path.GetFullPath(path).TrimEnd('\\', '/');

    internal static string ResolveGenshinBlocks(string data)
    {
        if (string.IsNullOrWhiteSpace(data) || !Path.IsPathFullyQualified(data) || data.Replace('\\', '/').StartsWith("//", StringComparison.Ordinal))
            return null;
        foreach (string sub in new[] { "GenshinImpact_Data", "YuanShen_Data" })
        {
            string candidate = Path.Combine(data, sub, "StreamingAssets", "AssetBundles", "blocks");
            if (Directory.Exists(candidate)) return TrimDir(candidate);
        }
        string direct = Path.Combine(data, "StreamingAssets", "AssetBundles", "blocks");
        return Directory.Exists(direct) ? TrimDir(direct) : null;
    }

    internal static bool GenshinBinMatches(string binPath, string blocks)
    {
        try
        {
            var info = new FileInfo(binPath);
            if (!info.Exists || info.Length < 4 || info.Length > (512L << 20) || (info.Attributes & FileAttributes.ReparsePoint) != 0)
                return false;
            using var br = new BinaryReader(File.OpenRead(binPath));
            string mapped = TrimDir(br.ReadString());
            return mapped.Equals(blocks, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    internal static string GenshinCatalogFor(string data, string tools = null, string cache = null)
    {
        string blocks = ResolveGenshinBlocks(data);
        if (blocks == null) return null;
        tools ??= Tools;
        cache ??= Cache("genshin");
        foreach (string dir in new[] { Path.Combine(cache, "catalog"), Path.Combine(tools, "Genshin") })
        {
            var json = new FileInfo(Path.Combine(dir, "genshin.json"));
            string bin = Path.Combine(dir, "genshin.bin");
            if (json.Exists && json.Length > 0 && json.Length <= (16 << 20) &&
                (json.Attributes & FileAttributes.ReparsePoint) == 0 && GenshinBinMatches(bin, blocks))
                return json.FullName;
        }
        return null;
    }

    // Run off the Unity thread. Directly scans Genshin Blb3 blocks via AnimeStudio to build genshin.json + genshin.bin.
    internal static string BuildGenshinCatalog(string tools, string cache, string data, CancellationToken token, Action<string> onProgress = null)
    {
        if (Environment.OSVersion.Platform != PlatformID.Win32NT) throw new PlatformNotSupportedException("Local readers require Windows.");
        string blocks = ResolveGenshinBlocks(data) ?? throw new DirectoryNotFoundException("Choose a Genshin Impact installation containing GenshinImpact_Data or YuanShen_Data.");
        string runtime = Path.Combine(tools, "dotnet", "dotnet.exe");
        string reader = Path.Combine(tools, "readers", "StarRail", "UmaViewer.Import.StarRail.dll");
        if (!File.Exists(runtime) || !File.Exists(reader)) throw new FileNotFoundException("Build the UmaViewer model readers first.");
        for (var dir = new DirectoryInfo(cache); dir != null; dir = dir.Parent)
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0 ||
                dir.FullName.Equals(new DirectoryInfo(data).FullName, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Expected an independent local cache.");
        string outDir = Path.Combine(cache, "catalog");
        Directory.CreateDirectory(outDir);
        string args = Quote(reader) + " --build-catalog --game genshin --game-dir " + Quote(data) + " --out " + Quote(outDir);
        var start = new ProcessStartInfo(runtime, args)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            WorkingDirectory = outDir
        };
        start.EnvironmentVariables["TEMP"] = start.EnvironmentVariables["TMP"] = outDir;
        start.EnvironmentVariables["DOTNET_ROOT"] = Path.GetDirectoryName(runtime);
        start.EnvironmentVariables["DOTNET_MULTILEVEL_LOOKUP"] = "0";
        token.ThrowIfCancellationRequested();
        using var process = Process.Start(start) ?? throw new IOException("Unable to start Genshin indexer.");
        process.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data)) onProgress?.Invoke(e.Data.Trim());
        };
        process.BeginOutputReadLine();
        var timer = Stopwatch.StartNew();
        while (!process.WaitForExit(200))
        {
            if (!token.IsCancellationRequested && timer.Elapsed.TotalMinutes < 15) continue;
            if (!process.HasExited)
            {
                process.Kill();
                process.WaitForExit(5000);
            }
            token.ThrowIfCancellationRequested();
            throw new TimeoutException("Genshin catalog indexing timed out.");
        }
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidDataException($"Genshin indexer failed (exit {process.ExitCode}). Check the installation.");
        string catalog = Path.Combine(outDir, "genshin.json");
        string bin = Path.Combine(outDir, "genshin.bin");
        if (!File.Exists(catalog) || !GenshinBinMatches(bin, blocks))
            throw new InvalidDataException("Genshin indexer did not produce a matching catalog.");
        return catalog;
    }

    // Run off the Unity thread. Publish a complete package by renaming a fresh sibling folder.
    internal static string Prepare(string tools, string cache, string key, string data, string catalog, string id, CancellationToken token, bool preview = false)
    {
        if (Environment.OSVersion.Platform != PlatformID.Win32NT) throw new PlatformNotSupportedException("Local readers require Windows.");
        if (!Path.IsPathFullyQualified(data) || data.Replace('\\','/').StartsWith("//",StringComparison.Ordinal) || !Directory.Exists(data))
            throw new DirectoryNotFoundException("Choose the game installation in Custom Game Data.");
        if (id.Length > 160 || id.Any(c => c > 127 || !char.IsLetterOrDigit(c) && c!='_' && c!='-'))
            throw new InvalidDataException("Invalid catalog ID.");
        string project = Project(key);
        string runtime = Path.Combine(tools, "dotnet", "dotnet.exe");
        string worker = key is "zzz" or "genshin" ? "StarRail" : project; // Shared Unity package writer, separate game caches.
        string reader = Path.Combine(tools, "readers", worker, "UmaViewer.Import." + worker + ".dll");
        if (!File.Exists(runtime) || !File.Exists(reader)) throw new FileNotFoundException("Build the UmaViewer model readers first.");
        string dest = Path.Combine(cache, ModelId(id));
        if (Directory.Exists(dest)) throw new IOException("Model cache already exists. Refresh Custom Game Data.");
        for (var dir = new DirectoryInfo(cache); dir != null; dir = dir.Parent)
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0 ||
                dir.FullName.Equals(new DirectoryInfo(data).FullName, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Expected an independent local cache.");
        Directory.CreateDirectory(cache);
        string work = Path.Combine(cache, ".import-" + Guid.NewGuid().ToString("N"));
        string output = Path.Combine(work, "result");
        string args = Quote(reader) + " --game-dir " + Quote(data) + " --catalog " + Quote(catalog) +
            " --extract " + Quote(id) + " --out " + Quote(output);
        if (worker != "StarRail")
        {
            var settings = Path.Combine(tools, "settings", project);
            args += " --keys " + Quote(Path.Combine(settings, "reader.json"));
            args += " --oodle " + Quote(Path.Combine(tools, "readers", project, "oodle-data-shared.dll"));
            if (key == "silver-palace")
            {
                args += " --usmap " + Quote(Path.Combine(settings, "mapping.usmap"));
                var extra = Path.Combine(settings, "extra.json");
                if (File.Exists(extra)) args += " --settings-extra " + Quote(extra);
            }
        }
        var start = new ProcessStartInfo(runtime, args) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = work };
        start.EnvironmentVariables["TEMP"] = start.EnvironmentVariables["TMP"] = work;
        start.EnvironmentVariables["DOTNET_ROOT"] = Path.GetDirectoryName(runtime);
        start.EnvironmentVariables["DOTNET_MULTILEVEL_LOOKUP"] = "0";
        token.ThrowIfCancellationRequested();
        Directory.CreateDirectory(work);
        using var process = Process.Start(start) ?? throw new IOException("Unable to start local model reader.");
        var timer = Stopwatch.StartNew();
        while (!process.WaitForExit(200))
        {
            bool pressure = preview && !PreviewMemoryAvailable(running: true);
            if (!pressure && !token.IsCancellationRequested && timer.Elapsed.TotalMinutes < 4) continue;
            if (!process.HasExited)
            {
                process.Kill();
                process.WaitForExit(5000); // Release the preview folder before the caller disposes it.
            }
            token.ThrowIfCancellationRequested();
            if (pressure) throw new InsufficientMemoryException("Portrait paused at memory reserve.");
            throw new TimeoutException("Model import timed out.");
        }
        if (process.ExitCode != 0) throw new InvalidDataException($"{project} could not read this character (exit {process.ExitCode}). Check the game version and local data.");
        var file = new FileInfo(Path.Combine(output,"model.json"));
        if (!file.Exists || file.Length > (2 << 20) || (file.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Incomplete model package.");
        var meta = JObject.Parse(File.ReadAllText(file.FullName));
        if ((string)meta["id"] != id || (string)meta["category"] != "character" || (int?)meta["formatVersion"] != 1 ||
            !File.Exists(Path.Combine(output,"skeleton.json")) || !File.Exists(Path.Combine(output,"materials.json")))
            throw new InvalidDataException("Reader returned the wrong character or an incomplete package.");
        token.ThrowIfCancellationRequested();
        Directory.Move(output, dest);
        if (!Directory.EnumerateFileSystemEntries(work).Any()) Directory.Delete(work);
        return dest;
    }
}
