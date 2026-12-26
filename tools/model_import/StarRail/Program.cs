// Adapted from Star Rail extractor Program.cs and CatalogBuilder.cs (catalog v1),
// revision 56bd00b409b1275869388d22ef86272a48ca9cf6. Selected characters only.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace UmaViewer.Import.StarRail;

internal sealed class CatalogEntry
{
    [JsonProperty("id", Required = Required.Always)] public string Id { get; init; }
    [JsonProperty("name", Required = Required.Always)] public string Name { get; init; }
    [JsonProperty("category", Required = Required.Always)] public string Category { get; init; }
    [JsonProperty("container", Required = Required.Always)] public string Container { get; init; }
    [JsonProperty("blockFile", Required = Required.Always)] public string BlockFile { get; init; }
    [JsonProperty("bundleId", Required = Required.Always)] public uint BundleId { get; init; }
    [JsonProperty("bundleOffset", Required = Required.Always)] public uint BundleOffset { get; init; }
    [JsonProperty("bundleSize", Required = Required.Always)] public uint BundleSize { get; init; }
    [JsonProperty("depCount", Required = Required.Always)] public ushort DepCount { get; init; }
    [JsonProperty("cabFile", Required = Required.Always)] public string CabFile { get; init; }
    [JsonProperty("pathId", Required = Required.Always)] public long PathId { get; init; }
}

internal sealed record CatalogDocument(int FormatVersion, string Game, string ClientVersion,
    uint Revision, List<CatalogEntry> Models);

internal static class Program
{
    private const string Usage = "Expected --game-dir <game folder> --catalog <catalog.json> --extract <exact character ID> --out <new directory> OR --build-catalog --game <genshin> --game-dir <game folder> --out <output dir>";

    internal static string Stage = "arguments";
    internal static string ReaderError = "";

    static int Main(string[] args)
    {
        try
        {
            if (args.Length >= 1 && args[0] == "--build-catalog")
            {
                return RunBuildCatalog(args[1..]);
            }
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            if (args.Length != 8) throw new ArgumentException(Usage);
            for (int i = 0; i < args.Length; i += 2)
            {
                if (args[i] is not ("--game-dir" or "--catalog" or "--extract" or "--out") ||
                    string.IsNullOrWhiteSpace(args[i + 1]) || args[i + 1].StartsWith("--", StringComparison.Ordinal) ||
                    !options.TryAdd(args[i], args[i + 1]))
                    throw new ArgumentException(Usage);
            }

            Stage = "paths";
            string gameDir = LocalPath(options["--game-dir"]);
            string catalogPath = LocalPath(options["--catalog"]);
            string catalogDir = Path.GetDirectoryName(catalogPath);
            string output = LocalPath(options["--out"]);
            string parent = Path.GetDirectoryName(output);
            if (!Directory.Exists(parent) || Path.Exists(output))
                throw new IOException("--out must not exist; its parent directory must exist.");
            CheckPath(parent);
            CheckPath(gameDir);
            CheckPath(catalogPath);
            if (Inside(output, gameDir) || Inside(output, catalogDir))
                throw new IOException("--out must be outside the game and catalog directories.");

            Stage = "catalog";
            string catFile = Path.GetFileName(catalogPath);
            if (catFile.Equals("zzz.json", StringComparison.OrdinalIgnoreCase))
            {
                Zzz.Extract(gameDir, catalogPath, options["--extract"], output);
                return 0;
            }
            if (catFile.Equals("genshin.json", StringComparison.OrdinalIgnoreCase))
            {
                Genshin.Extract(gameDir, catalogPath, options["--extract"], output);
                return 0;
            }
            var catalog = JsonConvert.DeserializeObject<CatalogDocument>(File.ReadAllText(catalogPath));
            if (catalog?.Game != "starrail" || catalog.FormatVersion != 1 || catalog.Models == null)
                throw new InvalidDataException("Expected a Star Rail v1 model catalog.");
            Stage = "exact character ID";
            var matches = catalog.Models.Where(m => m?.Id == options["--extract"]).Take(2).ToArray();
            if (matches.Length != 1 || matches[0].Category != "character")
                throw new InvalidDataException("Expected exactly one character with that case-sensitive catalog ID.");
            var entry = matches[0];
            Stage = "game index";
            var index = SramIndex.Load(gameDir, catalog, entry);
            Stage = "shader map";
            string mapPath = Path.Combine(catalogDir, "shader_pathid_map.json");
            var map = File.Exists(mapPath)
                ? JsonConvert.DeserializeObject<ShaderMapCache>(File.ReadAllText(CheckPath(mapPath)))
                : null;

            Stage = "output";
            Directory.CreateDirectory(output);
            CheckPath(output);
            Stage = "scratch";
            string scratch = Path.Combine(output, $".scratch-{Guid.NewGuid():N}");
            Directory.CreateDirectory(scratch);
            try
            {
                // Confine relative and temporary file use by the format library to this invocation.
                Environment.CurrentDirectory = scratch;
                Environment.SetEnvironmentVariable("TMP", scratch);
                Environment.SetEnvironmentVariable("TEMP", scratch);
                Environment.SetEnvironmentVariable("TMPDIR", scratch);
                Stage = "reader startup";
                ModelExtractor.Extract(entry, index, map, output, scratch);
                return 0;
            }
            finally
            {
                string previous = Stage;
                Stage = "scratch cleanup";
                Environment.CurrentDirectory = output;
                Directory.Delete(scratch, recursive: true);
                Stage = previous;
            }
        }
        catch (Exception ex)
        {
            // check.py accepts this prefix. Never forward exception text, file paths or asset names.
            Console.Error.WriteLine($"Character export failed. {Stage}: {ex.GetBaseException().GetType().Name}{ReaderError}");
            return 1;
        }
    }

    private static int RunBuildCatalog(string[] args)
    {
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        bool dumpAll = false;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--dump-all") { dumpAll = true; continue; }
            if (i + 1 >= args.Length || args[i] is not ("--game" or "--game-dir" or "--out") ||
                string.IsNullOrWhiteSpace(args[i + 1]) || args[i + 1].StartsWith("--", StringComparison.Ordinal) ||
                !options.TryAdd(args[i], args[i + 1]))
                throw new ArgumentException(Usage);
            i++;
        }
        if (!options.TryGetValue("--game", out var game) || !options.TryGetValue("--game-dir", out var rawGame) || !options.TryGetValue("--out", out var rawOut))
            throw new ArgumentException(Usage);
        Stage = "paths";
        string gameDir = LocalPath(rawGame);
        string outDir = LocalPath(rawOut);
        CheckPath(gameDir);
        string parent = Path.GetDirectoryName(outDir);
        if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
            throw new IOException("Output parent directory must exist.");
        CheckPath(parent);
        if (Inside(outDir, gameDir))
            throw new IOException("--out must be outside the game directory.");
        if (game.Equals("genshin", StringComparison.OrdinalIgnoreCase))
        {
            Genshin.BuildCatalog(gameDir, outDir, dumpAll);
            return 0;
        }
        throw new ArgumentException("Unsupported --build-catalog game: " + game);
    }

    private static string LocalPath(string value)
    {
        var path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));
        string root = Path.GetPathRoot(path);
        if (root.StartsWith(@"\\", StringComparison.Ordinal) || path[root.Length..].Contains(":") ||
            (OperatingSystem.IsWindows() && new DriveInfo(root).DriveType == DriveType.Network))
            throw new IOException("Expected a local filesystem path.");
        return path;
    }

    internal static string CheckPath(string path)
    {
        for (string p = path; p != null; p = Path.GetDirectoryName(p))
            if ((File.GetAttributes(p) & FileAttributes.ReparsePoint) != 0)
                throw new IOException($"Links and junctions are not allowed: {p}");
        return path;
    }

    private static bool Inside(string path, string root) =>
        path.StartsWith(Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase);
}
