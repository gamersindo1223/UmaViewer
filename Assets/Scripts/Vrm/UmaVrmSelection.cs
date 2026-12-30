using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ViewerVrm;

namespace Gallop.Live
{
    /// <summary>
    /// Immutable VRM 1.0 override resolved via the shared ViewerVrm outfit scanner.
    /// Keeps source folder/file provenance separate from native actor identity.
    /// </summary>
    public sealed class UmaVrmSelection
    {
        public string SourcePath { get; }
        public string ResolvedPath { get; }
        public string DisplayName { get; }
        public int? OutfitSlot { get; }
        public bool IsManualFile { get; }
        public string Reason { get; }

        UmaVrmSelection(string sourcePath, string resolvedPath, string displayName, int? outfitSlot, bool isManualFile, string reason)
        {
            SourcePath = sourcePath;
            ResolvedPath = resolvedPath;
            DisplayName = displayName;
            OutfitSlot = outfitSlot;
            IsManualFile = isManualFile;
            Reason = reason;
        }

        public static UmaVrmSelection FromFolder(string folder, int? requestedOutfit = null)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new InvalidDataException("Select a local VRM outfit folder.");
            var entries = VrmOutfits.Scan(folder);
            var entry = VrmOutfits.Resolve(entries, requestedOutfit);
            string reason = requestedOutfit.HasValue ? "auto-exact"
                : entries.Length == 1 ? "auto-unique"
                : "auto-default-00";
            return new UmaVrmSelection(Path.GetFullPath(folder), entry.Path, entry.Name, entry.Slot, false, reason);
        }

        public static UmaVrmSelection FromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new InvalidDataException("Select a local .vrm file.");
            var entry = VrmOutfits.Read(filePath);
            if (entry == null)
                throw new InvalidDataException("Selected file is not a valid VRM 1.0 model: " + filePath);
            return new UmaVrmSelection(entry.Path, entry.Path, entry.Name, entry.Slot, true, "manual");
        }

        public static UmaVrmSelection FromPath(string path, int? requestedOutfit = null)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidDataException("Supply a local VRM 1.0 file or outfit folder.");
            if (Directory.Exists(path)) return FromFolder(path, requestedOutfit);
            if (File.Exists(path))
            {
                if (requestedOutfit.HasValue)
                    throw new InvalidDataException("--vrm-outfit applies to an outfit folder, not a direct .vrm file.");
                return FromFile(path);
            }
            throw new InvalidDataException("VRM path does not exist: " + path);
        }

        public string ShortLabel => OutfitSlot.HasValue
            ? string.Format(CultureInfo.InvariantCulture, "{0} ({1:00})", DisplayName, OutfitSlot.Value)
            : DisplayName;

        /// <summary>
        /// Parses explicit CLI overrides: --vrm-center &lt;path&gt;, --vrm-slot &lt;0-based-index&gt;=&lt;path&gt;,
        /// optional --vrm-outfit &lt;slot&gt; for folder inputs, and optional --vrm-fill-random &lt;folder&gt;
        /// (+ optional --vrm-seed &lt;int&gt;) to fill all remaining slots with unique random outfits.
        /// Fails closed on malformed input or insufficient unique outfits.
        /// </summary>
        public static Dictionary<int, UmaVrmSelection> ParseCommandLine(IReadOnlyList<string> args, int rosterCount = -1)
        {
            var raw = new Dictionary<int, string>();
            int? outfit = null;
            string fillRandomFolder = null;
            int? randomSeed = null;
            if (args == null) return new Dictionary<int, UmaVrmSelection>();

            for (int i = 0; i < args.Count; i++)
            {
                string arg = args[i];
                if (string.Equals(arg, "--vrm-outfit", StringComparison.Ordinal))
                {
                    if (i + 1 >= args.Count || !int.TryParse(args[++i], NumberStyles.None, CultureInfo.InvariantCulture, out int parsed))
                        throw new InvalidDataException("Expected a nonnegative integer after --vrm-outfit.");
                    if (outfit.HasValue) throw new InvalidDataException("Duplicate --vrm-outfit argument.");
                    outfit = parsed;
                }
                else if (string.Equals(arg, "--vrm-center", StringComparison.Ordinal))
                {
                    if (i + 1 >= args.Count) throw new InvalidDataException("Expected a path after --vrm-center.");
                    if (raw.ContainsKey(0)) throw new InvalidDataException("Duplicate VRM override for center slot 0.");
                    raw[0] = args[++i];
                }
                else if (string.Equals(arg, "--vrm-slot", StringComparison.Ordinal))
                {
                    if (i + 1 >= args.Count) throw new InvalidDataException("Expected <slot>=<path> after --vrm-slot.");
                    string value = args[++i];
                    int eq = value.IndexOf('=');
                    if (eq <= 0 || eq == value.Length - 1
                        || !int.TryParse(value.Substring(0, eq), NumberStyles.None, CultureInfo.InvariantCulture, out int slot))
                        throw new InvalidDataException("Expected <nonnegative-slot>=<path> after --vrm-slot.");
                    if (raw.ContainsKey(slot)) throw new InvalidDataException("Duplicate VRM override for slot " + slot + ".");
                    raw[slot] = value.Substring(eq + 1);
                }
                else if (string.Equals(arg, "--vrm-fill-random", StringComparison.Ordinal))
                {
                    if (i + 1 >= args.Count) throw new InvalidDataException("Expected a folder path after --vrm-fill-random.");
                    if (fillRandomFolder != null) throw new InvalidDataException("Duplicate --vrm-fill-random argument.");
                    fillRandomFolder = args[++i];
                }
                else if (string.Equals(arg, "--vrm-seed", StringComparison.Ordinal))
                {
                    if (i + 1 >= args.Count || !int.TryParse(args[++i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int seed))
                        throw new InvalidDataException("Expected an integer after --vrm-seed.");
                    if (randomSeed.HasValue) throw new InvalidDataException("Duplicate --vrm-seed argument.");
                    randomSeed = seed;
                }
            }

            if (outfit.HasValue && raw.Count == 0)
                throw new InvalidDataException("--vrm-outfit requires --vrm-center or --vrm-slot.");
            if (randomSeed.HasValue && fillRandomFolder == null)
                throw new InvalidDataException("--vrm-seed requires --vrm-fill-random.");

            var result = new Dictionary<int, UmaVrmSelection>(raw.Count);
            foreach (var pair in raw)
                result[pair.Key] = FromPath(pair.Value, Directory.Exists(pair.Value) ? outfit : (int?)null);

            if (fillRandomFolder != null)
            {
                if (!Directory.Exists(fillRandomFolder))
                    throw new InvalidDataException("--vrm-fill-random folder does not exist: " + fillRandomFolder);
                var all = VrmOutfits.Scan(fillRandomFolder);
                if (rosterCount > 0)
                {
                    var usedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var sel in result.Values)
                        if (!string.IsNullOrEmpty(sel.ResolvedPath)) usedPaths.Add(Path.GetFullPath(sel.ResolvedPath));

                    var pool = new List<VrmOutfits.Entry>(all.Length);
                    for (int i = 0; i < all.Length; i++)
                        if (!usedPaths.Contains(Path.GetFullPath(all[i].Path))) pool.Add(all[i]);

                    var openSlots = new List<int>(rosterCount);
                    for (int s = 0; s < rosterCount; s++)
                        if (!result.ContainsKey(s)) openSlots.Add(s);

                    if (pool.Count < openSlots.Count)
                        throw new InvalidDataException($"--vrm-fill-random needs {openSlots.Count} unique unused VRM 1.0 outfits, found {pool.Count}.");

                    var rng = randomSeed.HasValue ? new System.Random(randomSeed.Value) : new System.Random();
                    for (int i = pool.Count - 1; i > 0; i--)
                    {
                        int j = rng.Next(i + 1);
                        var tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
                    }

                    string fullFolder = Path.GetFullPath(fillRandomFolder);
                    for (int i = 0; i < openSlots.Count; i++)
                    {
                        var entry = pool[i];
                        result[openSlots[i]] = new UmaVrmSelection(fullFolder, entry.Path, entry.Name, entry.Slot, false, "auto-random-unique");
                    }
                }
            }
            return result;
        }
    }
}
