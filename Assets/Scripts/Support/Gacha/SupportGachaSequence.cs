using System;
using System.Collections.Generic;
using System.Linq;

public enum SupportGachaPhase
{
    Start,
    Page1,
    Page2,
    More,
    Close,
    Result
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
/// Authored support-card presentation order matching GachaMainViewController.CreateCutInInfoListForSupport
/// and ResourcePath (Nov 3 dump):
/// - Daytime (SupportGachaSky.Normal): env gacha_support_card00, cut suffix _001 (result loop _002).
/// - Nighttime (SupportGachaSky.Night / NightAlt): env gacha_support_card02, cut suffix _011 (result loop _012).
/// - Start opens the album cover, Card 0 plays page1_{r|sr|ssr}, Cards 1..N-1 each flip the previous page
///   and reveal via page2_{r|sr|ssr}, Close flips all pages shut and closes the album, and Result rests.
/// </summary>
public static class SupportGachaSequence
{
    public const int CardsPerPage = 5;
    public const int AlbumPageCount = 10;

    public static IReadOnlyList<SupportGachaCut> Build(SupportGachaPreviewRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        var cuts = new List<SupportGachaCut>();
        string suffix = CutSuffix(request.Sky);
        string resultLoopSuffix = ResultLoopSuffix(request.Sky);

        Add(cuts, SupportGachaPhase.Start, -1, Key("gac_spt_start_" + suffix), 0, null);

        for (int i = 0; i < request.Results.Count; i++)
        {
            var card = request.Results[i];
            int rarity = ClampRarity(card.Rarity);
            string prefix = i == 0 ? "gac_spt_page1_" : "gac_spt_page2_";
            if (request.StepUp && rarity >= 2)
                Add(cuts, SupportGachaPhase.More, i, Key(prefix + "more_" + suffix), rarity, new[] { card });
            var phase = i == 0 ? SupportGachaPhase.Page1 : SupportGachaPhase.Page2;
            Add(cuts, phase, i, Key(prefix + RarityName(rarity) + "_" + suffix), rarity, new[] { card });
        }

        Add(cuts, SupportGachaPhase.Close, -1, Key("gac_spt_result_" + suffix), 0, request.Results);
        Add(cuts, SupportGachaPhase.Result, -1, Key("gac_spt_result_" + resultLoopSuffix), 0, request.Results);
        return Array.AsReadOnly(cuts.ToArray());
    }

    public static string CutSuffix(SupportGachaSky sky)
        => IsNight(sky) ? "011" : "001";

    public static string ResultLoopSuffix(SupportGachaSky sky)
        => IsNight(sky) ? "012" : "002";

    public static string EnvironmentFolder(SupportGachaSky sky)
        => IsNight(sky) ? "gacha_support_card02" : "gacha_support_card00";

    public static string EnvironmentPrefabKey(SupportGachaSky sky)
    {
        string folder = EnvironmentFolder(sky);
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder;
    }

    public static string CurtainPrefabKey(SupportGachaSky sky)
    {
        string folder = EnvironmentFolder(sky);
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder + "_curtain";
    }

    public static string AlbumPrefabKey(SupportGachaSky sky, bool ssr)
    {
        string folder = EnvironmentFolder(sky);
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder + "_album_" + (ssr ? "ssr" : "r");
    }

    public static string PagePrefabKey(SupportGachaSky sky, int rarity, bool blank = false)
    {
        string folder = EnvironmentFolder(sky);
        string suffix = blank ? "blank" : RarityName(ClampRarity(rarity));
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder + "_page_" + suffix;
    }

    public static string BookmarkPrefabKey(SupportGachaSky sky, int rarity)
    {
        string folder = EnvironmentFolder(sky);
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder + "_bookmark_" + RarityName(ClampRarity(rarity));
    }

    public static string PhotoPrefabKey(SupportGachaSky sky)
    {
        string folder = EnvironmentFolder(sky);
        return "3d/env/gacha/" + folder + "/pfb_env_" + folder + "_photo";
    }

    public static string CardEffectPrefabKey(int effectId)
        => "3d/effect/gachacard/pfb_eff_gacha_cd_" + effectId.ToString("D3");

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
        foreach (var card in cards) if (card != null) max = Math.Max(max, ClampRarity(card.Rarity));
        return Math.Max(1, max);
    }

    public static string RarityName(int rarity)
        => rarity >= 3 ? "ssr" : rarity == 2 ? "sr" : "r";

    static int ClampRarity(int rarity) => Math.Max(1, Math.Min(rarity, 3));

    static bool IsNight(SupportGachaSky sky)
        => sky == SupportGachaSky.Night || sky == SupportGachaSky.NightAlt;

    static void Add(List<SupportGachaCut> cuts, SupportGachaPhase phase, int resultIndex,
        string assetKey, int pageRarity, IReadOnlyList<SupportGachaCard> cards)
        => cuts.Add(new SupportGachaCut(cuts.Count, phase, resultIndex, assetKey, pageRarity, cards));

    static string Key(string name) => "cutt/cutin/skill/" + name + "/" + name;

    /// <summary>Resolve every cut bundle, stage/album/page/bookmark/photo prefab, card texture and prerequisite.</summary>
    public static IReadOnlyList<UmaDatabaseEntry> ResolveAssets(SupportGachaPreviewRequest request,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, Func<string, bool> exists)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        if (index == null) throw new ArgumentNullException(nameof(index));
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        var pending = new Stack<string>(Build(request).Select(cut => cut.AssetKey));

        bool ssrAlbum = !request.StepUp && MaxRarity(request.Results) >= 3;
        pending.Push(EnvironmentPrefabKey(request.Sky));
        pending.Push(CurtainPrefabKey(request.Sky));
        pending.Push(AlbumPrefabKey(request.Sky, ssrAlbum));
        pending.Push(PhotoPrefabKey(request.Sky));
        if (request.DrawCount < AlbumPageCount)
            pending.Push(PagePrefabKey(request.Sky, 1, blank: true));
        if (request.StepUp && request.Results.Any(card => card.Rarity >= 2))
        {
            pending.Push(PagePrefabKey(request.Sky, 1));
            pending.Push(BookmarkPrefabKey(request.Sky, 1));
        }

        foreach (var card in request.Results)
        {
            if (!card.IsAvailable) throw new InvalidOperationException(card.AvailabilityError ?? ("Support card " + card.Id + " is not installed."));
            pending.Push(card.FullArtAsset);
            pending.Push(card.SmallArtAsset);
            pending.Push(card.ThumbAsset);
            if (!string.IsNullOrEmpty(card.NameTextureAsset)) pending.Push(card.NameTextureAsset);
            pending.Push(PagePrefabKey(request.Sky, card.Rarity));
            pending.Push(BookmarkPrefabKey(request.Sky, card.Rarity));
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
