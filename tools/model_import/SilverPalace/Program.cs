// Adapted from SilverPalace/tools/extractor (source SHA-256 prefixes):
// VfsLoader.cs f5a25b91c382795e, YamlConfig.cs d176d348fe5f39fb (Paks subdirectories),
// CatalogBuilder.cs 420dd9a95d3145ac (v1 entry identity), ModelExtractor.cs 354b1eaf189c9605 (assembly).
using System.Text.Json;
using CUE4Parse.Compression;
using CUE4Parse.Encryption.Aes;
using CUE4Parse.FileProvider;
using CUE4Parse.MappingsProvider.Usmap;
using CUE4Parse.UE4.Assets.Exports.SkeletalMesh;
using CUE4Parse.UE4.Objects.Core.Misc;
using CUE4Parse.UE4.Versions;
using Newtonsoft.Json.Linq;
using OodleDotNet;

namespace UmaViewer.Import.SilverPalace;

internal sealed class ImportError(string message) : Exception(message) { }
internal sealed record CatalogEntry(string Id, string Name, string Category, string AssetClass,
    string PackagePath, string ObjectPath, string? GroupKey);

internal static class Program
{
    private sealed record Catalog(int FormatVersion, string Game, CatalogEntry[] Models);
    private const string Usage = "--game-dir <absolute path> --catalog <catalog.json> --extract <exact catalog ID> " +
        "--out <fresh folder> [--keys <configured file> [--settings-extra <file>]] [--usmap <file>] [--oodle <file>]";

    public static int Main(string[] args)
    {
        string stage = "arguments";
        try
        {
            var options = Parse(args);
            var gameDir = options["--game-dir"];
            var output = options["--out"];
            stage = "catalog selection";
            var (selected, parts) = Select(options["--catalog"], options["--extract"]);

            stage = "local reader initialization";
            if (options.TryGetValue("--oodle", out var oodle))
            {
                if (!Path.GetFileName(oodle).Equals(OodleHelper.OodleFileName, StringComparison.OrdinalIgnoreCase) &&
                    !Path.GetFileName(oodle).Equals("oo2core_9_win64.dll", StringComparison.OrdinalIgnoreCase))
                    throw new ImportError("Expected an explicit local Oodle library.");
                // The string overload may download a missing library. Use the instance overload only.
                OodleHelper.Initialize(new Oodle(oodle));
            }
            DirectoryInfo[] locations = [new(Path.Combine(gameDir, "SilverPalace/Content/Paks")),
                new(Path.Combine(gameDir, "SilverPalace/Saved/PersistentDownloadDir/Paks"))];
            var paks = locations.Where(d => d.Exists).ToArray();
            if (paks.Length == 0) paks = [new DirectoryInfo(gameDir)];
            using var provider = new DefaultFileProvider(paks[0], paks[1..], SearchOption.AllDirectories,
                new VersionContainer(EGame.GAME_SilverPalace), StringComparer.OrdinalIgnoreCase) { ReadShaderMaps = false };
            if (options.TryGetValue("--usmap", out var usmap))
                provider.MappingsContainer = new FileUsmapTypeMappingsProvider(usmap);

            stage = "mounting local data";
            provider.Initialize();
            if (options.TryGetValue("--keys", out var settings))
            {
                var configured = ReadSettings(settings);
                if (options.TryGetValue("--settings-extra", out var extra))
                    foreach (var (id, value) in ReadSettings(extra)) configured[id] = value;
                provider.SubmitKeys(configured);
            }
            else provider.Mount();

            var meshes = new USkeletalMesh[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                stage = $"locating {part.Name}";
                var packageName = $"{part.PackagePath}/{part.Name}";
                if (!provider.TryGetGameFile(packageName, out var file))
                    throw new ImportError($"{part.Name} absent at exact package path. " +
                        $"Mounted={provider.MountedVfs.Count}, unloaded={provider.UnloadedVfs.Count}, files={provider.Files.Count}. " +
                        "Check the matching install and explicit reader files.");

                stage = $"reading package data for {part.Name}";
                var package = provider.LoadPackage(file);
                if (package.Name != packageName) throw new ImportError($"Package identity mismatch for {part.Name}.");
                stage = $"reading export and dependencies for {part.Name}";
                var mesh = package.GetExportOrNull<USkeletalMesh>(part.Name);
                if (mesh == null || mesh.GetPathName() != part.ObjectPath)
                    throw new ImportError($"Exact skeletal export missing or mismatched for {part.Name}.");
                meshes[i] = mesh;
            }

            stage = "writing model package";
            CheckOutput(output, gameDir);
            ModelExtractor.Extract(provider, selected, meshes, output);
            return 0;
        }
        catch (ImportError error)
        {
            Console.Error.WriteLine(error.Message);
            return 2;
        }
        catch (Exception error)
        {
            // Reader exceptions may contain private configuration values.
            Console.Error.WriteLine($"Silver Palace import failed during {stage} ({error.GetType().Name}).");
            return 1;
        }
    }

    private static Dictionary<string, string> Parse(string[] args)
    {
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < args.Length; i += 2)
        {
            var flag = args[i];
            if (flag is not ("--game-dir" or "--catalog" or "--extract" or "--out" or "--keys" or "--settings-extra" or "--usmap" or "--oodle") ||
                i + 1 == args.Length || options.ContainsKey(flag)) throw new ImportError(Usage);
            var value = args[i + 1];
            if (string.IsNullOrWhiteSpace(value) || value.StartsWith("--", StringComparison.Ordinal))
                throw new ImportError(Usage);
            if (flag != "--extract")
            {
                if (flag == "--game-dir" && !Path.IsPathFullyQualified(value)) throw new ImportError(Usage);
                value = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));
                if (value.StartsWith(@"\\", StringComparison.Ordinal) || value[Path.GetPathRoot(value)!.Length..].Contains(":"))
                    throw new ImportError($"Expected a local path for {flag}.");
                if (flag == "--game-dir" ? !Directory.Exists(value) : flag != "--out" && !File.Exists(value))
                    throw new ImportError($"Missing input for {flag}.");
            }
            options.Add(flag, value);
        }
        if (!options.ContainsKey("--game-dir") || !options.ContainsKey("--out") ||
            !options.ContainsKey("--catalog") || !options.ContainsKey("--extract")) throw new ImportError(Usage);
        if (options.ContainsKey("--settings-extra") && !options.ContainsKey("--keys")) throw new ImportError(Usage);
        CheckOutput(options["--out"], options["--game-dir"]);
        return options;
    }

    private static void CheckOutput(string output, string gameDir)
    {
        if (Path.Exists(output)) throw new ImportError("--out must be a new directory.");
        for (var dir = new DirectoryInfo(output); dir != null; dir = dir.Parent)
            if (dir.FullName.Equals(gameDir, StringComparison.OrdinalIgnoreCase) || dir.LinkTarget != null)
                throw new ImportError("--out must be outside the game directory and not traverse links.");
    }

    private static (CatalogEntry Selected, CatalogEntry[] Parts) Select(string path, string id)
    {
        using var input = File.OpenRead(path);
        var catalog = JsonSerializer.Deserialize<Catalog>(input, new JsonSerializerOptions { AllowDuplicateProperties = false });
        if (catalog is not { FormatVersion: 1, Game: "silverpalace", Models: not null })
            throw new ImportError("Expected a Silver Palace v1 catalog.");
        var matches = catalog.Models.Where(m => m.Id == id).ToArray();
        if (matches.Length != 1 || !CharacterPart(matches[0]))
            throw new ImportError("Expected one exact character SkeletalMesh catalog ID.");
        var selected = matches[0];
        CatalogEntry[] parts = string.IsNullOrEmpty(selected.GroupKey) ? [selected] : catalog.Models
            .Where(m => string.Equals(m.GroupKey, selected.GroupKey, StringComparison.OrdinalIgnoreCase) && CharacterPart(m))
            .ToArray();

        // Validate the original package-derived ID as well as every loaded export. No name/path fallback.
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var part in parts)
        {
            if (!part.PackagePath.StartsWith("/Game/", StringComparison.Ordinal) ||
                part.PackagePath.Contains("//") || !part.PackagePath.All(c => char.IsLetterOrDigit(c) || "_-/".Contains(c)) ||
                !part.Name.All(c => char.IsLetterOrDigit(c) || "_-".Contains(c)) ||
                (!string.IsNullOrEmpty(part.GroupKey) && part.GroupKey != part.PackagePath) ||
                part.ObjectPath != $"{part.PackagePath}/{part.Name}.{part.Name}" ||
                part.Id != $"{part.PackagePath[6..]}/{part.Name}".Replace("/", "_").ToLowerInvariant() || !seen.Add(part.Id))
                throw new ImportError("Inconsistent or duplicate character part in catalog.");
        }
        if (!seen.Contains(id)) throw new ImportError("Selected part missing from assembly.");
        return (selected, parts);
    }

    private static bool CharacterPart(CatalogEntry m) =>
        m is { Category: "character", AssetClass: "SkeletalMesh", Name.Length: > 0 } &&
        !m.Name.Contains("LOD", StringComparison.OrdinalIgnoreCase) &&
        !m.Name.Contains("Shadow", StringComparison.OrdinalIgnoreCase) &&
        !m.Name.Contains("Physics", StringComparison.OrdinalIgnoreCase);

    // VfsLoader.ParseKeysFile layouts. Read only the explicitly supplied files.
    private static Dictionary<FGuid, FAesKey> ReadSettings(string path)
    {
        var root = JToken.Parse(File.ReadAllText(path), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
        var keys = new Dictionary<FGuid, FAesKey>();
        string? main = null;
        JToken? entries = root;
        if (root is JObject obj)
        {
            main = obj.GetValue("mainKey", StringComparison.OrdinalIgnoreCase)?.Value<string>();
            entries = obj.GetValue("dynamicKeys", StringComparison.OrdinalIgnoreCase);
        }
        else if (root is JArray pair && pair.Count == 2 && pair[0].Type == JTokenType.String)
        {
            main = pair[0].Value<string>();
            entries = pair[1];
        }
        if (!string.IsNullOrWhiteSpace(main)) keys[default] = new FAesKey(main.Trim());
        if (entries is JArray dynamicEntries)
        {
            foreach (JObject item in dynamicEntries)
            {
                var guid = item.GetValue("guid", StringComparison.OrdinalIgnoreCase)?.Value<string>()?.Trim().Replace("-", "");
                var value = item.GetValue("key", StringComparison.OrdinalIgnoreCase)?.Value<string>();
                if (guid == null || !Guid.TryParseExact(guid, "N", out _) || string.IsNullOrWhiteSpace(value))
                    throw new ImportError("Invalid reader configuration.");
                keys[new FGuid(guid)] = new FAesKey(value.Trim());
            }
        }
        else if (entries != null && entries.Type != JTokenType.Null) throw new ImportError("Invalid reader configuration.");
        if (keys.Count == 0) throw new ImportError("Empty reader configuration.");
        return keys;
    }
}
