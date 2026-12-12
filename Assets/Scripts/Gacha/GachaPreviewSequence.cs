using System;
using System.Collections.Generic;
using System.Linq;

public enum GachaPreviewPhase
{
    Introduction,
    StartingGates,
    Promotion,
    GateExit,
    CommonReveal,
    CharacterReveal,
    Completion
}

public sealed class GachaPreviewCut
{
    public int InstanceId { get; }
    public GachaPreviewPhase Phase { get; }
    public int ResultIndex { get; }
    public string AssetKey { get; }
    public int EntryFrame { get; }
    public int DoorRarity { get; }

    internal GachaPreviewCut(int instanceId, GachaPreviewPhase phase, int resultIndex,
        string assetKey, int entryFrame = 0, int doorRarity = 0)
    {
        InstanceId = instanceId;
        Phase = phase;
        ResultIndex = resultIndex;
        AssetKey = assetKey;
        EntryFrame = entryFrame;
        DoorRarity = doorRarity;
    }
}

// Native CreateCutInInfoListForChara 0x3213DC0. This describes an explicit local
// presentation, not a draw: result identities and presentation variants never use RNG.
public static class GachaPreviewSequence
{
    public static IReadOnlyList<GachaPreviewCut> Build(GachaPreviewRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        var cuts = new List<GachaPreviewCut>();
        if (request.IsStandaloneCutIn)
        {
            Add(cuts, GachaPreviewPhase.CharacterReveal, -1, request.StandaloneAssetKey, 0);
            return Array.AsReadOnly(cuts.ToArray());
        }
        if (request.CutInOnly)
        {
            var entry = request.Results[0];
            if (entry.RevealTimeline == null)
                throw new InvalidOperationException("Missing reveal timeline for card " + entry.CardId);
            int revealRarity = Math.Min(entry.Rarity, 3);
            // R/SR use the shared reveal timeline; SSR uses its authored card cut.
            Add(cuts, GachaPreviewPhase.CharacterReveal, 0, entry.RevealTimeline.Name, revealRarity < 3 ? 6 : 0);
            return Array.AsReadOnly(cuts.ToArray());
        }
        if (request.IncludeIntroduction)
        {
            Add(cuts, GachaPreviewPhase.Introduction, -1,
                Key(request.OpenerCharaId == 9001 ? "gac_chr_start_001" : "gac_chr_start_002"));
            Add(cuts, GachaPreviewPhase.StartingGates, -1,
                Key(request.DrawCount == 1 ? "gac_chr_gate_single_001" : "gac_chr_gate_001"));
        }
        for (int index = 0; index < request.DrawCount; index++)
        {
            var entry = request.Results[index];
            if (entry.RevealTimeline == null || entry.CommonRevealTimeline == null)
                throw new InvalidOperationException("Missing reveal timeline for card " + entry.CardId);
            int rarity = Math.Min(entry.Rarity, 3);
            bool promoted = request.InitialDoorRarities[index] != rarity;
            if (request.IncludeIntroduction)
            {
                if (promoted)
                {
                    // GachaCutInStepup.Play 0x32049D0 begins the authored cut at frame24.
                    Add(cuts, GachaPreviewPhase.Promotion, index, Key("gac_chr_gate_more_001"), 24, rarity);
                }
                // Native reuses the open gates for subsequent results. It only needs a
                // gate-start cut for the first result or immediately after promotion.
                if (index == 0 || promoted)
                    Add(cuts, GachaPreviewPhase.GateExit, index,
                        Key(rarity >= 3 ? "gac_chr_gate_out2_001" : "gac_chr_gate_out1_001"));
            }
            if (entry.CommonRevealTimeline.Name != entry.RevealTimeline.Name)
                Add(cuts, GachaPreviewPhase.CommonReveal, index, entry.CommonRevealTimeline.Name);
            // GachaCutInR1/R2.Play 0x3202C20 starts at6, not0. Unique SSR clips start at0.
            Add(cuts, GachaPreviewPhase.CharacterReveal, index, entry.RevealTimeline.Name, rarity < 3 ? 6 : 0);
        }
        if (request.IncludeIntroduction)
            Add(cuts, GachaPreviewPhase.Completion, -1, Key("gac_chr_result_001"));
        return Array.AsReadOnly(cuts.ToArray());
    }

    private static void Add(List<GachaPreviewCut> cuts, GachaPreviewPhase phase, int result,
        string key, int entryFrame = 0, int doorRarity = 0)
        => cuts.Add(new GachaPreviewCut(cuts.Count, phase, result, key, entryFrame, doorRarity));

    private static string Key(string name) => "cutt/cutin/skill/" + name + "/" + name;

    public static IReadOnlyList<UmaDatabaseEntry> ResolveAssets(GachaPreviewRequest request,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, Func<string, bool> exists)
    {
        if (index == null) throw new ArgumentNullException(nameof(index));
        if (exists == null) throw new ArgumentNullException(nameof(exists));
        var assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        var pending = new Stack<string>(Build(request).Select(c => c.AssetKey));
        foreach (var result in request.Results)
        {
            if (!result.IsAvailable) throw new InvalidOperationException(string.Join("\n", result.AvailabilityErrors));
            foreach (var asset in result.RequiredAssets) pending.Push(asset.Name);
        }
        while (pending.Count > 0)
        {
            string key = pending.Pop();
            if (assets.ContainsKey(key)) continue;
            if (!index.TryGetValue(key, out var asset) || asset == null || asset.Name != key)
                throw new InvalidOperationException("Missing exact gacha asset: " + key);
            if (!exists(asset.Path)) throw new System.IO.FileNotFoundException("Required gacha asset is not local: " + key);
            assets.Add(key, asset);
            if (string.IsNullOrEmpty(asset.Prerequisites)) continue;
            foreach (string dependency in asset.Prerequisites.Split(';'))
                if (!string.IsNullOrWhiteSpace(dependency)) pending.Push(dependency);
        }
        return Array.AsReadOnly(assets.Values.OrderBy(a => a.Name, StringComparer.Ordinal).ToArray());
    }
}
