using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

/// <summary>
/// Folder of movie/m/... under the asset tree. The value is the third path segment of the asset
/// name, which is how the game groups its Sofdec movies.
/// </summary>
public enum MovieCategory
{
    Heroes,
    Tutorial,
    MainStory,
    StoryEvent,
    Gacha,
    Live,
    Race,
    SingleMode,
    Announce,
    Wipe,
    Other
}

public sealed class MovieEntry
{
    /// <summary>Asset name, e.g. movie/m/live/mov_live_0001.usm.</summary>
    public string AssetName;
    public string FileName;
    public string DisplayName;
    public MovieCategory Category;
    public long Size;
    public UmaDatabaseEntry Asset;

    /// <summary>Local payload path; empty when the file has not been downloaded.</summary>
    public string Path => Asset != null ? Asset.FilePath : string.Empty;

    public string CategoryName => MovieCatalog.CategoryName(Category);

    public bool IsDownloaded
    {
        get
        {
            string path = Path;
            return !string.IsNullOrEmpty(path) && File.Exists(path);
        }
    }
}

/// <summary>
/// Every .usm in the asset list. There is no master.mdb table for movies, so unlike the story and
/// jukebox catalogs this one is built straight from the meta entries.
/// </summary>
public static class MovieCatalog
{
    /// <summary>Categories in display order; Other is last because it is a catch-all.</summary>
    public static readonly MovieCategory[] Categories =
    {
        MovieCategory.MainStory, MovieCategory.StoryEvent, MovieCategory.Gacha, MovieCategory.Live,
        MovieCategory.Race, MovieCategory.SingleMode, MovieCategory.Heroes, MovieCategory.Announce,
        MovieCategory.Wipe, MovieCategory.Tutorial, MovieCategory.Other
    };

    public static List<MovieEntry> Read(IEnumerable<UmaDatabaseEntry> assets)
    {
        var entries = new List<MovieEntry>();
        if (assets == null) return entries;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var asset in assets)
        {
            if (asset == null || asset.Type != UmaFileType.movie) continue;
            string name = asset.Name;
            if (string.IsNullOrEmpty(name)) continue;
            if (!name.EndsWith(".usm", StringComparison.OrdinalIgnoreCase)) continue;
            if (!seen.Add(name)) continue;

            entries.Add(new MovieEntry
            {
                AssetName = name,
                FileName = System.IO.Path.GetFileName(name),
                DisplayName = DisplayNameOf(name),
                Category = CategoryOf(name),
                Size = asset.Size,
                Asset = asset
            });
        }

        entries.Sort(Compare);
        return entries;
    }

    public static MovieCategory CategoryOf(string assetName)
    {
        if (string.IsNullOrEmpty(assetName)) return MovieCategory.Other;
        string[] parts = assetName.Split('/');
        if (parts.Length < 4) return MovieCategory.Other;
        switch (parts[2].ToLowerInvariant())
        {
            case "heroes": return MovieCategory.Heroes;
            case "tutorial": return MovieCategory.Tutorial;
            case "mainstory": return MovieCategory.MainStory;
            case "storyevent": return MovieCategory.StoryEvent;
            case "gacha": return MovieCategory.Gacha;
            case "live": return MovieCategory.Live;
            case "race": return MovieCategory.Race;
            case "singlemode": return MovieCategory.SingleMode;
            case "announce": return MovieCategory.Announce;
            case "wipe": return MovieCategory.Wipe;
            default: return MovieCategory.Other;
        }
    }

    /// <summary>"movie/m/heroes/mov_heroes_op_01_01.usm" becomes "Heroes Op 01 01".</summary>
    public static string DisplayNameOf(string assetName)
    {
        if (string.IsNullOrEmpty(assetName)) return string.Empty;
        string name = System.IO.Path.GetFileNameWithoutExtension(assetName);
        if (name.StartsWith("mov_", StringComparison.OrdinalIgnoreCase)) name = name.Substring(4);
        else if (name.StartsWith("movie_", StringComparison.OrdinalIgnoreCase)) name = name.Substring(6);

        string[] parts = name.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return name;

        var text = new StringBuilder(name.Length + 8);
        for (int i = 0; i < parts.Length; i++)
        {
            if (i > 0) text.Append(' ');
            string part = parts[i];
            text.Append(char.ToUpperInvariant(part[0]));
            if (part.Length > 1) text.Append(part, 1, part.Length - 1);
        }
        return text.ToString();
    }

    public static string CategoryName(MovieCategory value)
    {
        switch (value)
        {
            case MovieCategory.Heroes: return "Heroes";
            case MovieCategory.Tutorial: return "Tutorial";
            case MovieCategory.MainStory: return "Main story";
            case MovieCategory.StoryEvent: return "Story event";
            case MovieCategory.Gacha: return "Gacha";
            case MovieCategory.Live: return "Live";
            case MovieCategory.Race: return "Race";
            case MovieCategory.SingleMode: return "Single mode";
            case MovieCategory.Announce: return "Announce";
            case MovieCategory.Wipe: return "Wipe";
            default: return "Other";
        }
    }

    /// <summary>Short label for the filter buttons.</summary>
    public static string CategoryLabel(MovieCategory value)
    {
        switch (value)
        {
            case MovieCategory.MainStory: return "Main";
            case MovieCategory.StoryEvent: return "Story";
            case MovieCategory.SingleMode: return "Single";
            default: return CategoryName(value);
        }
    }

    static int Compare(MovieEntry left, MovieEntry right)
    {
        int order = Rank(left.Category).CompareTo(Rank(right.Category));
        if (order != 0) return order;
        order = string.Compare(left.DisplayName, right.DisplayName, StringComparison.OrdinalIgnoreCase);
        return order != 0 ? order : string.Compare(left.AssetName, right.AssetName, StringComparison.OrdinalIgnoreCase);
    }

    static int Rank(MovieCategory value)
    {
        for (int i = 0; i < Categories.Length; i++)
            if (Categories[i] == value) return i;
        return Categories.Length;
    }
}
