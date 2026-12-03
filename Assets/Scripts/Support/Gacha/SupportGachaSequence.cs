using System;
using System.Collections.Generic;
using System.Linq;

public enum SupportGachaPhase
{
    Start,
    Page1,
    Page2,
    More,
    Result,
    Close
}

public sealed class SupportGachaCut
{
    public int InstanceId { get; }
    public SupportGachaPhase Phase { get; }
    public int ResultIndex { get; }
    public string AssetKey { get; }
    public int PageRarity { get; } // 0 for non-page cuts, 1..3 for page cuts, -1 for More
    public IReadOnlyList<SupportGachaCard> Cards { get; }

    internal SupportGachaCut(int instanceId, SupportGachaPhase phase, int resultIndex,
        string assetKey, int pageRarity, IReadOnlyList<SupportGachaCard> cards)
    {
        InstanceId = instanceId;
        Phase = phase;
        ResultIndex = resultIndex;
        AssetKey = assetKey;
        PageRarity = pageRarity;
        Cards = cards ?? Array.Empty<SupportGachaCard>();
    }
}

/// <summary>
/// Authored support-card presentation order. The page cut is selected by the highest
/// rarity on that page; the eleventh card uses the generic `more` cut. No RNG, no draw.
/// </summary>
public static class SupportGachaSequence
{
    public const int CardsPerPage = 5;

    public static IReadOnlyList<SupportGachaCut> Build(SupportGachaPreviewRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        var cuts = new List<SupportGachaCut>();
        string suffix = request.IsElevenPlus ? "011" : "001";
        Add(cuts, SupportGachaPhase.Start, -1, Key("gac_spt_start_" + suffix), 0, null);

        var first = Page(request, 0);
        if (first.Count > 0)
            Add(cuts, SupportGachaPhase.Page1, 0, Key("gac_spt_page1_" + RarityName(MaxRarity(first)) + "_" + suffix),
                MaxRarity(first), first);
        var second = Page(request, 1);
        if (second.Count > 0)
            Add(cuts, SupportGachaPhase.Page2, CardsPerPage, Key("gac_spt_page2_" + RarityName(MaxRarity(second)) + "_" + suffix),
                MaxRarity(second), second);
        if (request.DrawCount > 10)
        {
            var more = request.Results.Skip(10).ToArray();
            Add(cuts, SupportGachaPhase.More, 10, Key("gac_spt_page2_more_" + suffix), -1, more);
        }
        Add(cuts, SupportGachaPhase.Result, -1, Key("gac_spt_result_" + suffix), 0, null);
        return Array.AsReadOnly(cuts.ToArray());
    }

    public static IReadOnlyList<SupportGachaCard> Page(SupportGachaPreviewRequest request, int pageIndex)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        if (pageIndex < 0) throw new ArgumentOutOfRangeException(nameof(pageIndex));
        return request.Results.Skip(pageIndex * CardsPerPage).Take(CardsPerPage).ToArray();
    }

    public static int MaxRarity(IEnumerable<SupportGachaCard> cards)
    {
        if (cards == null) return 1;
        int max = 0;
        foreach (var card in cards) if (card != null) max = Math.Max(max, Math.Min(card.Rarity, 3));
        return Math.Max(1, max);
    }

    public static string RarityName(int rarity)
        => rarity >= 3 ? "ssr" : rarity == 2 ? "sr" : "r";

    static void Add(List<SupportGachaCut> cuts, SupportGachaPhase phase, int resultIndex,
        string assetKey, int pageRarity, IReadOnlyList<SupportGachaCard> cards)
        => cuts.Add(new SupportGachaCut(cuts.Count, phase, resultIndex, assetKey, pageRarity, cards));

    static string Key(string name) => "cutt/cutin/skill/" + name + "/" + name;

    /// <summary>Resolve every cut bundle, card texture and prerequisite; fail before any scene change.</summary>
    public static IReadOnlyList<UmaDatabaseEntry> ResolveAssets(SupportGachaPreviewRequest request,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, Func<string, bool> exists)
    {
        if (index == null) throw new ArgumentNullException(nameof(index));
        if (exists == null) throw new ArgumentNullException(nameof(exists));
        var assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        var pending = new Stack<string>(Build(request).Select(cut => cut.AssetKey));
        foreach (var card in request.Results)
        {
            if (!card.IsAvailable) throw new InvalidOperationException(card.AvailabilityError ?? ("Support card " + card.Id + " is not installed."));
            pending.Push(card.FullArtAsset);
            pending.Push(card.SmallArtAsset);
            pending.Push(card.ThumbAsset);
            if (!string.IsNullOrEmpty(card.NameTextureAsset)) pending.Push(card.NameTextureAsset);
        }
        while (pending.Count > 0)
        {
            string key = pending.Pop();
            if (string.IsNullOrEmpty(key) || assets.ContainsKey(key)) continue;
            if (!index.TryGetValue(key, out var asset) || asset == null || asset.Name != key)
                throw new InvalidOperationException("Missing exact support gacha asset: " + key);
            if (!exists(asset.Path)) throw new System.IO.FileNotFoundException("Required support gacha asset is not local: " + key);
            assets.Add(key, asset);
            if (string.IsNullOrEmpty(asset.Prerequisites)) continue;
            foreach (string dependency in asset.Prerequisites.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                if (!string.IsNullOrWhiteSpace(dependency)) pending.Push(dependency);
        }
        return Array.AsReadOnly(assets.Values.OrderBy(asset => asset.Name, StringComparer.Ordinal).ToArray());
    }
}