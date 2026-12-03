using System;

/// <summary>
/// Native support-gacha SFX cue names. The cut-in timelines carry no sound tracks, so the
/// presentation dispatches these cues explicitly. Names are CRI cue names, not file paths.
/// </summary>
public static class SupportGachaSfx
{
    public const string Bank = "sound/s/snd_sfx_gacha_000.acb";

    public static string Start(SupportGachaSky sky)
        => sky == SupportGachaSky.Normal ? "snd_sfx_gacha_030" : "snd_sfx_gacha_046";

    public static string Rarity(SupportGachaSky sky, int rarity, bool isNew)
    {
        if (rarity >= 3) return isNew ? "snd_sfx_gacha_036" : "snd_sfx_gacha_035";
        if (rarity == 2) return "snd_sfx_gacha_034";
        return "snd_sfx_gacha_033";
    }

    public static string Flash(int rarity, bool isNew)
    {
        if (rarity >= 3) return isNew ? "snd_sfx_gacha_041" : "snd_sfx_gacha_040";
        if (rarity == 2) return "snd_sfx_gacha_039";
        return "snd_sfx_gacha_038";
    }

    public const string ResultClose = "snd_sfx_gacha_032";

    /// <summary>Pick the page cue from the highest rarity on that page.</summary>
    public static string Page(SupportGachaSky sky, int pageRarity, bool isNew)
        => Rarity(sky, pageRarity, isNew);
}