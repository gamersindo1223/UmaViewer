using System;
using System.Collections.Generic;
using System.Linq;

// An explicit local preview selection, never a request to the game's draw/account API.
public sealed class GachaPreviewRequest
{
    public IReadOnlyList<GachaReplayEntry> Results { get; }
    public int DrawCount => Results.Count;
    public bool IncludeIntroduction { get; }
    public bool CutInOnly { get; }
    public int OpenerCharaId { get; }
    public IReadOnlyList<int> InitialDoorRarities { get; }
    public int CorridorVariant { get; }
    public int GateVariant { get; }

    private GachaPreviewRequest(IEnumerable<GachaReplayEntry> results, bool introduction, int opener,
        IEnumerable<int> doorRarities = null, int corridorVariant = 1, int gateVariant = 1,
        bool cutInOnly = false)
    {
        var entries = results?.ToArray() ?? throw new ArgumentNullException(nameof(results));
        if (entries.Length != 1 && entries.Length != 10) throw new ArgumentException("Choose one or ten results.", nameof(results));
        if (entries.Any(e => e == null)) throw new ArgumentException("Choose a character and outfit for every result slot.", nameof(results));
        if (opener != 9001 && opener != 9002) throw new ArgumentOutOfRangeException(nameof(opener));
        if (entries.Any(e => e.Rarity < 1)) throw new ArgumentException("A result needs a positive authored rarity.", nameof(results));
        if (cutInOnly && entries.Length != 1)
            throw new ArgumentException("A cut-in browser plays exactly one card.", nameof(results));
        // Native GachaDefine enums: corridor1=normal/2=SSR; gates1..7; door1/2/3.
        // Preview defaults are explicit normal surroundings and revealed-rarity doors, not random draws.
        if (corridorVariant < 1 || corridorVariant > 2) throw new ArgumentOutOfRangeException(nameof(corridorVariant));
        if (gateVariant < 1 || gateVariant > 7) throw new ArgumentOutOfRangeException(nameof(gateVariant));
        var doors = doorRarities?.ToArray() ?? entries.Select(e => Math.Min(e.Rarity, 3)).ToArray();
        if (doors.Length != entries.Length || doors.Where((rarity, index) => rarity < 1 || rarity > Math.Min(entries[index].Rarity, 3)).Any())
            throw new ArgumentException("Each initial door must be a native rarity no higher than its selected result.", nameof(doorRarities));
        Results = Array.AsReadOnly(entries);
        InitialDoorRarities = Array.AsReadOnly(doors);
        CorridorVariant = corridorVariant;
        GateVariant = gateVariant;
        IncludeIntroduction = introduction;
        CutInOnly = cutInOnly;
        // Native GachaBackground constants: Tazuna9001; alternate director9002.
        OpenerCharaId = opener;
    }

    public static GachaPreviewRequest Single(GachaReplayEntry entry, bool includeIntroduction = true)
        => new GachaPreviewRequest(new[] { entry }, includeIntroduction, 9001);

    /// <summary>
    /// One card reveal and nothing else: no introduction, gates, common reveal or result cut.
    /// The Gallery cut-in browser uses this; a full replay keeps <see cref="Single"/>.
    /// </summary>
    public static GachaPreviewRequest SingleCutIn(GachaReplayEntry entry)
        => new GachaPreviewRequest(new[] { entry }, false, 9001, cutInOnly: true);

    public static GachaPreviewRequest Ten(IEnumerable<GachaReplayEntry> entries, bool includeIntroduction = true)
    {
        var results = entries?.ToArray() ?? throw new ArgumentNullException(nameof(entries));
        if (results.Length != 10) throw new ArgumentException("The ten-pull preview requires ten explicit results.", nameof(entries));
        return new GachaPreviewRequest(results, includeIntroduction, 9001);
    }

    public GachaPreviewRequest WithOpener(int charaId)
        => new GachaPreviewRequest(Results, IncludeIntroduction, charaId, InitialDoorRarities, CorridorVariant, GateVariant, CutInOnly);

    public GachaPreviewRequest WithPresentation(int corridorVariant, int gateVariant, IEnumerable<int> initialDoorRarities)
        => new GachaPreviewRequest(Results, IncludeIntroduction, OpenerCharaId, initialDoorRarities, corridorVariant, gateVariant, CutInOnly);
}
