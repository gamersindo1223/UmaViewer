using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

/// <summary>One scene-level native BGM selector, resolved against the local asset index.</summary>
public sealed class GachaBgmSelection
{
    public int AudioId { get; }
    public string SheetName { get; }
    public string CueName { get; }
    public UmaDatabaseEntry Acb { get; }
    public UmaDatabaseEntry Awb { get; }

    internal GachaBgmSelection(int audioId, string sheetName, string cueName,
        UmaDatabaseEntry acb, UmaDatabaseEntry awb)
    {
        AudioId = audioId;
        SheetName = sheetName;
        CueName = cueName;
        Acb = acb;
        Awb = awb;
    }
}

public static class GachaBgmResolver
{
    /// <summary>
    /// Resolves protocol identifiers only; cue IDs, wave IDs, delays, gain and loop bounds are
    /// subsequently read from the selected ACB. Does not consult account state or download files.
    /// </summary>
    public static GachaBgmSelection Resolve(IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
        int openerCharaId)
    {
        if (assets == null) throw new ArgumentNullException(nameof(assets));
        int audioId;
        string cue;
        // Matching October dump.cs + GameAssembly_dump.dll, not the older 0x320... build:
        // GachaCutContext.GetBGMAudioId 0x35A6F50 chooses by CharaPartner Tazuna/Rijityo;
        // GachaMainViewController.BeginView 0x35BB7C0 -> PlayBGM 0x35A72F0.
        // These are compiled native protocol mappings, NOT an invented content/rarity table.
        // AudioManager.CreateAudioIdDictionary 0x48FDD20 copies AudioDefine's literal dictionary
        // (.cctor 0x48D86A0), not a Config/ResourceManager/master-data sound table.
        // Inserts 0x48DB65B/0x48DB6C2 use October string indices 37267/37268, sheet 37265.
        switch (openerCharaId)
        {
            case 9001: audioId = 100000002; cue = "snd_bgm_GM025_gacha_01"; break;
            case 9002: audioId = 100000003; cue = "snd_bgm_GM025_gacha_02"; break;
            default: throw new ArgumentOutOfRangeException(nameof(openerCharaId), "No decoded native gacha BGM selector for this opener.");
        }
        const string sheet = "snd_bgm_GM025";
        // Asset index names are lower-case; ACB Header.Name and CueName retain authored case.
        // Resolve the whole indexed bank name case-insensitively, NEVER a sound-ID/suffix guess.
        var entries = assets.Values.Where(e => e != null && !string.IsNullOrEmpty(e.Name)).Distinct().ToArray();
        var acbs = entries.Where(e => string.Equals(Path.GetExtension(Normalize(e.Name)), ".acb", StringComparison.OrdinalIgnoreCase)
            && string.Equals(Path.GetFileNameWithoutExtension(Normalize(e.Name)), sheet, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (acbs.Length != 1)
            throw new InvalidDataException($"Scene BGM '{sheet}': expected one exact indexed ACB, found {acbs.Length}.");
        string stem = Normalize(acbs[0].Name);
        stem = stem.Substring(0, stem.Length - 4);
        var awbs = entries.Where(e => string.Equals(Normalize(e.Name), stem + ".awb", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (awbs.Length != 1)
            throw new InvalidDataException($"Scene BGM '{sheet}': expected one same-bank indexed AWB, found {awbs.Length}.");
        return new GachaBgmSelection(audioId, sheet, cue, acbs[0], awbs[0]);
    }

    private static string Normalize(string name) => name.Replace('\\', '/');
}
