using System;
using System.Collections.Generic;

/// <summary>
/// The viewer's scene bundles. Two authored families are loadable as a scene: the
/// environment prefabs under 3d/env (pfb_*), and the cutscene prefabs whose asset name
/// repeats its folder (cutt/cutt_son1001/cutt_son1001). Everything else under 3d/env is a
/// dependency of one of those prefabs or an envparam setting asset, so it stays out.
/// </summary>
public enum SceneCategory
{
    Home,
    Race,
    Set,
    Live,
    Mini,
    Gacha,
    Cutin,
    Cutscene
}

public sealed class SceneEntry
{
    public UmaDatabaseEntry Asset;
    public string Key;
    public string Name;
    public string Folder;
    public SceneCategory Category;

    /// <summary>The authored name without the shared prefab prefix, for the list row.</summary>
    public string DisplayName =>
        Name != null && Name.StartsWith("pfb_env_", StringComparison.Ordinal)
            ? Name.Substring("pfb_env_".Length)
            : Name;
}

public static class SceneCatalog
{
    public static bool TryBuild(IEnumerable<UmaDatabaseEntry> assets, out List<SceneEntry> scenes, out string error)
    {
        scenes = new List<SceneEntry>();
        error = null;
        if (assets == null)
        {
            error = "The asset list is not loaded.";
            return false;
        }

        foreach (var asset in assets)
        {
            if (asset == null || !IsSceneKey(asset.Name)) continue;
            scenes.Add(new SceneEntry
            {
                Asset = asset,
                Key = asset.Name,
                Name = FileName(asset.Name),
                Folder = FolderName(asset.Name),
                Category = CategoryOf(asset.Name)
            });
        }

        // Group by family so the paged list reads home, race, set, live, mini, gacha,
        // cut-in, cutscene instead of interleaving the folders by name.
        scenes.Sort((left, right) =>
        {
            int category = left.Category.CompareTo(right.Category);
            return category != 0 ? category : string.CompareOrdinal(left.Name, right.Name);
        });

        if (scenes.Count == 0) error = "No scene bundles are installed.";
        return true;
    }

    public static bool IsSceneKey(string key)
    {
        if (string.IsNullOrEmpty(key)) return false;

        if (key.StartsWith("3d/env/", StringComparison.Ordinal))
            return FileName(key).StartsWith("pfb_", StringComparison.Ordinal);

        if (key.StartsWith("cutt/cutt_son", StringComparison.Ordinal))
        {
            var parts = key.Split('/');
            return parts.Length == 3 && string.Equals(parts[1], parts[2], StringComparison.Ordinal);
        }

        return false;
    }

    public static SceneCategory CategoryOf(string key)
    {
        if (key.StartsWith("cutt/", StringComparison.Ordinal)) return SceneCategory.Cutscene;
        if (key.StartsWith("3d/env/home/", StringComparison.Ordinal)) return SceneCategory.Home;
        if (key.StartsWith("3d/env/race/", StringComparison.Ordinal)) return SceneCategory.Race;
        if (key.StartsWith("3d/env/live/", StringComparison.Ordinal)) return SceneCategory.Live;
        if (key.StartsWith("3d/env/mini/", StringComparison.Ordinal)) return SceneCategory.Mini;
        if (key.StartsWith("3d/env/gacha/", StringComparison.Ordinal)) return SceneCategory.Gacha;
        if (key.StartsWith("3d/env/cutin/", StringComparison.Ordinal)) return SceneCategory.Cutin;
        return SceneCategory.Set;
    }

    public static string CategoryName(SceneCategory category)
    {
        switch (category)
        {
            case SceneCategory.Home: return "home";
            case SceneCategory.Race: return "race";
            case SceneCategory.Set: return "set";
            case SceneCategory.Live: return "live";
            case SceneCategory.Mini: return "mini";
            case SceneCategory.Gacha: return "gacha";
            case SceneCategory.Cutin: return "cut-in";
            default: return "cutscene";
        }
    }

    static string FileName(string key)
    {
        int slash = key.LastIndexOf('/');
        return slash >= 0 ? key.Substring(slash + 1) : key;
    }

    static string FolderName(string key)
    {
        int slash = key.LastIndexOf('/');
        return slash > 0 ? key.Substring(0, slash) : string.Empty;
    }
}
