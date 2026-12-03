using System;
using System.Globalization;

/// <summary>
/// Pure naming and eligibility rules for story voice. A story voice bank is a tiny ACB cue
/// sheet next to an external AWB: the ACB cue names are snd_voi_story_{sheet}_{cue:00} and the
/// installed AWBs store those cues as wave ids, so the clip's CueId selects the wave directly.
/// Kept free of Unity types so the rules are testable offline.
/// </summary>
public static class StoryVoiceCatalog
{
    public const string BankPrefix = "sound/c/snd_voi_story_";

    /// <summary>
    /// The external AWB for a voice sheet; falls back to the story id when it is absent.
    /// Story sheets are numeric (nine digits); home talk sheets are authored as
    /// "event_num_story" and already carry their full bank suffix.
    /// </summary>
    public static string BankName(string voiceSheetId, int storyId)
    {
        string sheet = NormalizeSheet(voiceSheetId);
        int numeric = ParseSheet(sheet);
        if (numeric > 0) sheet = numeric.ToString("D9", CultureInfo.InvariantCulture);
        else if (!HasSheet(sheet))
            sheet = storyId > 0 ? storyId.ToString("D9", CultureInfo.InvariantCulture) : null;
        if (!HasSheet(sheet)) return null;
        return BankPrefix + sheet + ".awb";
    }

    /// <summary>Sheet ids are decimal strings, sometimes with a leading zero or a -1 marker.</summary>
    public static int ParseSheet(string value)
    {
        int parsed;
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) ? parsed : 0;
    }

    /// <summary>
    /// A sheet is usable when it is a positive decimal id or a home talk's
    /// "00000_01_1001001" compound id. "-1" and empty markers are not sheets.
    /// </summary>
    public static bool HasSheet(string value)
    {
        string sheet = NormalizeSheet(value);
        if (sheet.Length == 0 || sheet == "-1") return false;
        if (ParseSheet(sheet) > 0) return true;
        return sheet.IndexOf('_') > 0 && sheet.IndexOfAny(new[] { '/', '\\', ':' }) < 0;
    }

    static string NormalizeSheet(string value)
    {
        string sheet = (value ?? string.Empty).Trim();
        while (sheet.StartsWith("/", StringComparison.Ordinal)) sheet = sheet.Substring(1);
        while (sheet.EndsWith("/", StringComparison.Ordinal)) sheet = sheet.Substring(0, sheet.Length - 1);
        return sheet;
    }

    /// <summary>A line has a voice only when the clip names a sheet and a nonnegative cue.</summary>
    public static bool HasVoice(StoryLine line)
    {
        return line != null && line.CueId >= 0 && HasSheet(line.VoiceSheetId);
    }
}
