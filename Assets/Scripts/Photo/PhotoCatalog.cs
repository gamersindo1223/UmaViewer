using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// Pure rules for Photo mode: output sizes and file names, costume suffixes parsed from body
/// prefab names, pose-motion filtering and camera presets. No Unity object is touched here so
/// the rules can be tested offline; the panel and session apply them to the live scene.
/// </summary>
public static class PhotoCatalog
{
    public const int MinDimension = 64;
    public const int MaxDimension = 7680;

    public static readonly PhotoSizePreset[] SizePresets =
    {
        new PhotoSizePreset("1920 × 1080", 1920, 1080),
        new PhotoSizePreset("2560 × 1440", 2560, 1440),
        new PhotoSizePreset("3840 × 2160", 3840, 2160)
    };

    public static readonly PhotoCameraPreset[] CameraPresets =
    {
        new PhotoCameraPreset("Full body", 5.2f, 1.15f, 0.95f, 0f, 35f),
        new PhotoCameraPreset("Portrait", 2.6f, 1.45f, 1.35f, 0f, 30f),
        new PhotoCameraPreset("Close-up", 1.4f, 1.55f, 1.45f, 0f, 28f),
        new PhotoCameraPreset("Profile", 3.2f, 1.25f, 1.05f, 0f, 35f, 90f),
        new PhotoCameraPreset("From above", 3.4f, 2.7f, 1.0f, 0f, 40f),
        new PhotoCameraPreset("From below", 3.4f, 0.35f, 1.15f, 0f, 40f)
    };

    /// <summary>Photos are written beside the viewer's own saved data, never into the install.</summary>
    public static string OutputFolder => Path.Combine(Application.persistentDataPath, "photos");

    public static int ClampDimension(int value)
    {
        return Math.Max(MinDimension, Math.Min(MaxDimension, value));
    }

    public static PhotoSize ResolveSize(int width, int height)
    {
        return new PhotoSize(ClampDimension(width), ClampDimension(height));
    }

    /// <summary>Parses the custom-size fields. Values are clamped; a parse failure returns false.</summary>
    public static bool TryParseSize(string widthText, string heightText, out PhotoSize size, out string error)
    {
        size = new PhotoSize(0, 0);
        error = null;
        int width, height;
        if (!int.TryParse((widthText ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out width)
            || !int.TryParse((heightText ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out height))
        {
            error = "Width and height must be whole numbers.";
            return false;
        }
        if (width <= 0 || height <= 0)
        {
            error = "Width and height must be greater than zero.";
            return false;
        }
        size = ResolveSize(width, height);
        return true;
    }

    public static string FileName(DateTime timestamp, int width, int height)
    {
        return "uma_" + timestamp.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)
            + "_" + width.ToString(CultureInfo.InvariantCulture)
            + "x" + height.ToString(CultureInfo.InvariantCulture) + ".png";
    }

    public static string FileName(DateTime timestamp, PhotoSize size)
    {
        return FileName(timestamp, size.Width, size.Height);
    }

    /// <summary>
    /// A solid-color background is painted by the camera, so the PNG must stay opaque even when
    /// the transparent-background toggle is on; scene and transparent backgrounds can carry alpha.
    /// </summary>
    public static bool CaptureAlpha(bool transparent, PhotoBackgroundKind background)
    {
        return transparent && background != PhotoBackgroundKind.SolidColor;
    }

    /// <summary>
    /// The two-digit costume suffixes that have a real per-character body prefab. Generic bodies
    /// (bdy0001_...) have multi-part suffixes and are intentionally excluded.
    /// </summary>
    public static IReadOnlyList<string> CostumeIds(string characterId, IEnumerable<string> assetNames)
    {
        var ids = new SortedSet<string>(StringComparer.Ordinal);
        if (string.IsNullOrEmpty(characterId) || assetNames == null) return ids.ToList();
        string marker = "bdy" + characterId + "_";
        foreach (string name in assetNames)
        {
            if (string.IsNullOrEmpty(name)) continue;
            int slash = name.LastIndexOf('/');
            if (slash <= 0 || slash == name.Length - 1) continue;
            string folder = name.Substring(0, slash);
            folder = folder.Substring(folder.LastIndexOf('/') + 1);
            if (!folder.StartsWith(marker, StringComparison.Ordinal)) continue;
            string suffix = folder.Substring(marker.Length);
            if (suffix.Length != 2 || !suffix.All(char.IsDigit)) continue;
            string expected = "pfb_bdy" + characterId + "_" + suffix;
            if (string.Equals(name.Substring(slash + 1), expected, StringComparison.Ordinal))
                ids.Add(suffix);
        }
        return ids.ToList();
    }

    public static string CostumeLabel(string costumeId, string dressName)
    {
        if (!string.IsNullOrEmpty(dressName)) return dressName;
        return "Outfit " + costumeId;
    }

    /// <summary>
    /// Keeps the looping event body motions that read as a pose and drops mirror, entrance,
    /// standing, pose, camera, facial, mini and prop variants. Suffixes are matched at the end
    /// of the name so that the event path segment ("anm_eve") is not mistaken for "_e".
    /// </summary>
    public static bool IsPoseMotion(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        string lower = name.ToLowerInvariant();
        if (lower.Contains("mini") || lower.Contains("prop")) return false;
        if (!lower.EndsWith("_loop", StringComparison.Ordinal)) return false;
        string[] excluded = { "_mirror", "_e", "_s", "_pose", "_sl", "_cam", "_facial" };
        foreach (string suffix in excluded)
            if (lower.EndsWith(suffix, StringComparison.Ordinal)) return false;
        return lower.StartsWith("3d/motion/", StringComparison.Ordinal);
    }

    /// <summary>Character-specific pose motions when any exist, otherwise every usable pose motion.</summary>
    public static IReadOnlyList<string> PoseAssetNames(string characterId, IEnumerable<string> assetNames)
    {
        var all = new List<string>();
        var own = new List<string>();
        string marker = string.IsNullOrEmpty(characterId) ? null : "/chr" + characterId + "_";
        if (assetNames != null)
        {
            foreach (string name in assetNames)
            {
                if (!IsPoseMotion(name)) continue;
                all.Add(name);
                if (marker != null && name.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0)
                    own.Add(name);
            }
        }
        var result = own.Count > 0 ? own : all;
        return result.Distinct(StringComparer.Ordinal).OrderBy(a => a, StringComparer.Ordinal).ToList();
    }

    /// <summary>Turns anm_eve_chr1001_00_idle01_loop into "Idle01".</summary>
    public static string PoseLabel(string assetName)
    {
        if (string.IsNullOrEmpty(assetName)) return string.Empty;
        string file = assetName.Substring(assetName.LastIndexOf('/') + 1);
        string[] parts = file.Split(new[] { '_' }, StringSplitOptions.None);
        int start = 0;
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length == 7 && parts[i].StartsWith("chr", StringComparison.OrdinalIgnoreCase)
                && parts[i].Skip(3).All(char.IsDigit))
            {
                start = Math.Min(parts.Length, i + 2);
                break;
            }
        }
        var words = parts.Skip(start).Where(a => !string.IsNullOrEmpty(a) && a != "loop").ToList();
        if (words.Count == 0) words.Add(file);
        string label = string.Join(" ", words);
        return char.ToUpperInvariant(label[0]) + label.Substring(1);
    }
}

public struct PhotoSize
{
    public readonly int Width;
    public readonly int Height;

    public PhotoSize(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public override string ToString()
    {
        return Width + " × " + Height;
    }
}

public sealed class PhotoSizePreset
{
    public readonly string Label;
    public readonly int Width;
    public readonly int Height;

    public PhotoSizePreset(string label, int width, int height)
    {
        Label = label;
        Width = width;
        Height = height;
    }

    public PhotoSize Size => new PhotoSize(Width, Height);
}

public sealed class PhotoCameraPreset
{
    public readonly string Label;
    public readonly float Distance;
    public readonly float Height;
    public readonly float TargetHeight;
    public readonly float Rotation;
    public readonly float Fov;
    public readonly float Yaw;

    public PhotoCameraPreset(string label, float distance, float height, float targetHeight, float rotation, float fov, float yaw = 0f)
    {
        Label = label;
        Distance = distance;
        Height = height;
        TargetHeight = targetHeight;
        Rotation = rotation;
        Fov = fov;
        Yaw = yaw;
    }
}

public enum PhotoBackgroundKind
{
    Scene,
    SolidColor,
    Transparent
}
