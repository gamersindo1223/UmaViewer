using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

/// <summary>Top-level Gallery sections; the panel creates one sub-tab per value.</summary>
public enum GallerySection
{
    Cards,
    Support,
    Stills,
    Comics,
    Banners,
    CutIns
}

/// <summary>One image page belonging to a gallery item.</summary>
public sealed class GalleryPageLayer
{
    public int OrderId;
    public string AssetName;
    public bool Available;
}

public sealed class GalleryPage
{
    public string AssetName;
    public string Label;
    public bool Available;
    public readonly List<GalleryPageLayer> Layers = new List<GalleryPageLayer>();
}

/// <summary>A labelled metadata line shown in the detail pane.</summary>
public sealed class GalleryDetail
{
    public string Label;
    public string Value;
}

/// <summary>One browsable card, still set, comic or banner.</summary>
public sealed class GalleryItem
{
    public GallerySection Section;
    public int Id;
    public string Title;
    public string Subtitle;
    public string ThumbAsset;
    public string FullAsset;
    public bool ThumbAvailable;
    public bool FullAvailable;
    public string SearchText;
    public readonly List<GalleryPage> Pages = new List<GalleryPage>();
    public readonly List<GalleryDetail> Details = new List<GalleryDetail>();
    /// <summary>Set only for card Cut-ins items; the Gallery launches this card's reveal timeline.</summary>
    public GachaReplayEntry CutInEntry;
    /// <summary>Set for standalone outgame/set Cut-ins items (<c>cutt/cutin/outgame/*</c>, <c>cutt/cutin/set/*</c>).</summary>
    public string StandaloneCutInAsset;
    public bool StandaloneCutInAvailable;
}

/// <summary>
/// Pure catalog mapping from master rows and asset-index lookups to Gallery items. The panel
/// supplies a name-existence delegate, so this type never touches Unity or the file system.
/// </summary>
public static class GalleryCatalog
{
    public const int SupportCardPageSize = 60;

    public static List<GalleryItem> BuildSupport(IEnumerable<SupportCardRow> rows, Func<string, bool> exists)
    {
        if (rows == null) return new List<GalleryItem>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var items = new List<GalleryItem>();
        foreach (var row in rows.Where(row => row != null).OrderBy(row => row.Id))
        {
            string id = row.Id.ToString("D5", System.Globalization.CultureInfo.InvariantCulture);
            string root = "supportcard/support" + id;
            string full = root + "/tex_support_card_" + id;
            string thumb = root + "/support_thumb_" + id;
            string small = root + "/support_card_s_" + id;

            string group = Clean(row.Group);
            string rarity = RarityLabel(row.Rarity);
            string cardType = SupportTypeLabel(row.SupportCardType);
            string command = CommandLabel(row.CommandType);
            string kind = cardType == command ? cardType : cardType + " / " + command;

            var item = new GalleryItem
            {
                Section = GallerySection.Support,
                Id = row.Id,
                Title = FirstText(Clean(row.Name), Clean(row.Title), "Support " + row.Id),
                Subtitle = Join(" \u00b7 ", group, rarity, kind),
                ThumbAsset = thumb,
                FullAsset = full,
                ThumbAvailable = exists(thumb),
                FullAvailable = exists(full)
            };

            AddPage(item, full, "Full art", exists(full));
            AddPage(item, small, "Small art", exists(small));
            AddPage(item, thumb, "Thumbnail", exists(thumb));

            AddDetail(item, "Card ID", row.Id.ToString());
            AddDetail(item, "Character ID", row.CharaId.ToString());
            AddDetail(item, "Rarity", rarity);
            AddDetail(item, "Card type", cardType);
            AddDetail(item, "Command type", command);
            if (row.SkillSetId > 0) AddDetail(item, "Skill set", row.SkillSetId.ToString());
            if (!string.IsNullOrEmpty(group)) AddDetail(item, "Group", group);
            string title = Clean(row.Title);
            if (!string.IsNullOrEmpty(title) && title != item.Title) AddDetail(item, "Card title", title);
            string description = Clean(row.Description);
            if (!string.IsNullOrEmpty(description)) AddDetail(item, "Description", description);

            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    public static List<GalleryItem> BuildCards(IEnumerable<DataRow> rows, Func<string, bool> exists)
    {
        if (rows == null) return new List<GalleryItem>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var items = new List<GalleryItem>();
        var seen = new HashSet<int>();
        foreach (var row in rows.Where(row => row != null && row.RowState != DataRowState.Deleted)
                     .OrderBy(row => Number(row, "card_id")))
        {
            int cardId = Number(row, "card_id");
            if (cardId <= 0 || !seen.Add(cardId)) continue;
            int charaId = Number(row, "chara_id");
            int rarity = Number(row, "default_rarity");
            int dressId = Number(row, "dress_id");
            string cardName = Clean(Text(row, "card_name"));
            string titleName = Clean(Text(row, "title_name"));
            string id = cardId.ToString(CultureInfo.InvariantCulture);

            string thumb = "outgame/note/gacha_thumb/chara_card/gacha_thumb_" + id;
            string stand = string.Format(CultureInfo.InvariantCulture,
                "chara/chr{0:0000}/chara_stand_{0:0000}_{1:000000}", charaId, cardId);
            string icon = string.Format(CultureInfo.InvariantCulture,
                "chara/chr{0:0000}/chr_icon_{0:0000}", charaId);

            bool hasThumb = exists(thumb);
            bool hasStand = exists(stand);
            bool hasIcon = exists(icon);
            string full = hasStand ? stand : (hasThumb ? thumb : icon);

            var item = new GalleryItem
            {
                Section = GallerySection.Cards,
                Id = cardId,
                Title = FirstText(cardName, titleName, "Card " + id),
                Subtitle = Join(" \u00b7 ", RarityLabel(rarity), "Character " + charaId),
                ThumbAsset = hasThumb ? thumb : icon,
                FullAsset = full,
                ThumbAvailable = hasThumb || hasIcon,
                FullAvailable = hasStand || hasThumb || hasIcon
            };

            var pages = new[]
            {
                new { Asset = stand, Label = "Stand art", Available = hasStand },
                new { Asset = thumb, Label = "Card thumb", Available = hasThumb },
                new { Asset = icon, Label = "Character icon", Available = hasIcon }
            };
            foreach (var page in pages.OrderByDescending(page => page.Asset == full)
                         .ThenByDescending(page => page.Available))
                AddPage(item, page.Asset, page.Label, page.Available);

            AddDetail(item, "Card ID", id);
            AddDetail(item, "Character ID", charaId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Rarity", RarityLabel(rarity));
            if (dressId > 0) AddDetail(item, "Dress ID", dressId.ToString(CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(titleName) && titleName != item.Title) AddDetail(item, "Outfit", titleName);
            if (!string.IsNullOrEmpty(cardName) && cardName != item.Title) AddDetail(item, "Card name", cardName);

            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    public static List<GalleryItem> BuildStills(IEnumerable<StoryStillRow> rows, Func<string, bool> exists,
        IReadOnlyDictionary<int, string> storyTitles)
    {
        if (rows == null) return new List<GalleryItem>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var items = new List<GalleryItem>();
        foreach (var group in rows.Where(row => row != null && row.StillId > 0)
                     .GroupBy(row => row.StillId).OrderBy(group => group.Key))
        {
            int stillId = group.Key;
            var pageGroups = group.OrderBy(row => row.PageId).ThenBy(row => row.OrderId)
                .GroupBy(row => row.PageId).OrderBy(page => page.Key).ToList();
            string first = null;
            bool firstAvailable = false;
            int layerCount = 0;
            var item = new GalleryItem
            {
                Section = GallerySection.Stills,
                Id = stillId
            };

            foreach (var pageGroup in pageGroups)
            {
                var layers = new List<GalleryPageLayer>();
                foreach (var row in pageGroup.OrderBy(row => row.OrderId))
                {
                    string asset = StillAssetName(stillId, pageGroup.Key, row.OrderId);
                    layers.Add(new GalleryPageLayer
                    {
                        OrderId = row.OrderId,
                        AssetName = asset,
                        Available = exists(asset)
                    });
                }
                if (layers.Count == 0) continue;

                bool available = layers.All(layer => layer.Available);
                var page = new GalleryPage
                {
                    AssetName = layers[0].AssetName,
                    Label = "Page " + (pageGroup.Key + 1),
                    Available = available
                };
                page.Layers.AddRange(layers);
                item.Pages.Add(page);
                layerCount += layers.Count;
                if (first == null)
                {
                    first = page.AssetName;
                    firstAvailable = available;
                }
            }

            string title = null;
            if (storyTitles != null) storyTitles.TryGetValue(stillId, out title);
            item.Title = string.IsNullOrWhiteSpace(title) ? "Still " + stillId : Clean(title);
            item.Subtitle = Join(" \u00b7 ", "Story still",
                item.Pages.Count + (item.Pages.Count == 1 ? " page" : " pages"),
                layerCount + (layerCount == 1 ? " layer" : " layers"));
            item.ThumbAsset = first;
            item.FullAsset = first;
            item.ThumbAvailable = firstAvailable;
            item.FullAvailable = firstAvailable;

            AddDetail(item, "Still ID", stillId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Pages", item.Pages.Count.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Layers", layerCount.ToString(CultureInfo.InvariantCulture));
            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    /// <summary>
    /// Story still layer asset name: one set has pages, each page has ordered prefab layers. The
    /// page and order pair is packed as page*10+order, matching the installed asset names.
    /// </summary>
    public static string StillAssetName(int stillId, int pageId, int orderId)
    {
        string directory = stillId.ToString("D9", CultureInfo.InvariantCulture);
        int suffix = pageId * 10 + orderId;
        int category = stillId / 10000000;
        int group = (stillId / 1000) % 10000;
        if (category == 40)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "story/still/{0:00}/{1:0000}/singlemode_still_{2}_{3:00}",
                category, group, directory, suffix);
        }
        return string.Format(CultureInfo.InvariantCulture,
            "story/still/{0:00}/{1:0000}/{2}/still_{2}_{3:00}",
            category, group, directory, suffix);
    }

    public static List<GalleryItem> BuildSingleModeStills(IEnumerable<string> assetNames, Func<string, bool> exists)
    {
        if (assetNames == null) return new List<GalleryItem>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var groups = new SortedDictionary<int, SortedDictionary<int, string>>();
        foreach (string name in assetNames)
        {
            if (string.IsNullOrEmpty(name) || !name.StartsWith("story/still/", StringComparison.Ordinal)) continue;
            string leaf = name.Substring(name.LastIndexOf('/') + 1);
            if (!leaf.StartsWith("singlemode_still_", StringComparison.Ordinal)) continue;
            string rest = leaf.Substring("singlemode_still_".Length);
            int us = rest.LastIndexOf('_');
            if (us <= 0) continue;
            if (!int.TryParse(rest.Substring(0, us), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stillId) || stillId <= 0)
                continue;
            if (!int.TryParse(rest.Substring(us + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int suffix) || suffix < 0)
                continue;
            if (!groups.TryGetValue(stillId, out var pages))
            {
                pages = new SortedDictionary<int, string>();
                groups[stillId] = pages;
            }
            pages[suffix] = name;
        }

        var items = new List<GalleryItem>(groups.Count);
        foreach (var pair in groups)
        {
            int stillId = pair.Key;
            int scenarioId = (stillId / 1000) % 10000;
            var item = new GalleryItem
            {
                Section = GallerySection.Stills,
                Id = stillId,
                Title = "Scenario " + scenarioId + " Still " + (stillId % 1000).ToString("D3", CultureInfo.InvariantCulture)
            };
            string first = null;
            bool firstAvail = false;
            int idx = 1;
            foreach (var pagePair in pair.Value)
            {
                bool avail = exists(pagePair.Value);
                var page = new GalleryPage
                {
                    AssetName = pagePair.Value,
                    Label = "Page " + idx++,
                    Available = avail
                };
                page.Layers.Add(new GalleryPageLayer { OrderId = pagePair.Key, AssetName = pagePair.Value, Available = avail });
                item.Pages.Add(page);
                if (first == null) { first = pagePair.Value; firstAvail = avail; }
            }
            item.ThumbAsset = first;
            item.FullAsset = first;
            item.ThumbAvailable = firstAvail;
            item.FullAvailable = firstAvail;
            item.Subtitle = Join(" \u00b7 ", "Scenario " + scenarioId + " still",
                item.Pages.Count + (item.Pages.Count == 1 ? " page" : " pages"));
            AddDetail(item, "Still ID", stillId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Scenario", scenarioId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Pages", item.Pages.Count.ToString(CultureInfo.InvariantCulture));
            item.SearchText = Join("\n", item.Title, item.Subtitle, item.Details.Select(d => d.Value));
            items.Add(item);
        }
        return items;
    }

    public static List<GalleryItem> BuildComics(IEnumerable<string> assetNames)
    {
        if (assetNames == null) return new List<GalleryItem>();
        var names = new HashSet<string>(assetNames, StringComparer.Ordinal);
        var groups = new SortedDictionary<int, SortedDictionary<int, string>>();
        foreach (var name in names)
        {
            if (!name.StartsWith("outgame/comic/", StringComparison.Ordinal)) continue;
            string leaf = name.Substring("outgame/comic/".Length);
            if (leaf.StartsWith("tex_comic_thumb_", StringComparison.Ordinal)) continue;
            var parts = leaf.Split(new[] { '_' });
            if (parts.Length != 4 || parts[0] != "tex" || parts[1] != "comic") continue;
            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)) continue;
            if (!int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int page)) continue;
            if (id <= 0) continue;
            if (!groups.TryGetValue(id, out var pages))
            {
                pages = new SortedDictionary<int, string>();
                groups[id] = pages;
            }
            pages[page] = name;
        }

        var items = new List<GalleryItem>();
        foreach (var group in groups)
        {
            int id = group.Key;
            var pages = group.Value;
            var item = new GalleryItem
            {
                Section = GallerySection.Comics,
                Id = id,
                Title = "Comic " + id
            };
            string firstFull = null;
            string firstThumb = null;
            foreach (var page in pages)
            {
                string full = page.Value;
                string suffix = full.Substring(full.LastIndexOf('_') + 1);
                string thumb = "outgame/comic/tex_comic_thumb_"
                    + id.ToString(CultureInfo.InvariantCulture) + "_" + suffix;
                AddPage(item, full, "Page " + page.Key, true);
                if (firstFull == null)
                {
                    firstFull = full;
                    firstThumb = names.Contains(thumb) ? thumb : full;
                }
            }

            item.FullAsset = firstFull;
            item.ThumbAsset = firstThumb;
            item.ThumbAvailable = firstThumb != null;
            item.FullAvailable = firstFull != null;
            item.Subtitle = Join(" \u00b7 ", "Comic strip",
                pages.Count + (pages.Count == 1 ? " page" : " pages"));
            AddDetail(item, "Comic ID", id.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Pages", pages.Count.ToString(CultureInfo.InvariantCulture));
            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    public static List<GalleryItem> BuildCutIns(IEnumerable<GachaReplayEntry> entries)
    {
        if (entries == null) return new List<GalleryItem>();

        var items = new List<GalleryItem>();
        foreach (var entry in entries.Where(entry => entry != null)
                     .OrderBy(entry => entry.CardId).ThenBy(entry => entry.CharaId)
                     .ThenBy(entry => entry.Rarity).ThenBy(entry => entry.DressId))
        {
            string id = entry.CardId.ToString(CultureInfo.InvariantCulture);
            string character = entry.Character?.GetName();
            string icon = entry.ThumbnailEntry?.Name;
            var item = new GalleryItem
            {
                Section = GallerySection.CutIns,
                Id = entry.CardId,
                Title = FirstText(Clean(entry.TitleName), Clean(entry.DisplayName), "Card " + id),
                Subtitle = Join(" \u00b7 ", RarityLabel(entry.Rarity),
                    FirstText(Clean(character), "Character " + entry.CharaId)),
                ThumbAsset = icon,
                FullAsset = icon,
                ThumbAvailable = !string.IsNullOrEmpty(icon),
                FullAvailable = !string.IsNullOrEmpty(icon),
                CutInEntry = entry
            };

            AddDetail(item, "Card ID", id);
            AddDetail(item, "Character ID", entry.CharaId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Rarity", RarityLabel(entry.Rarity));
            if (entry.DressId > 0) AddDetail(item, "Dress ID", entry.DressId.ToString(CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(entry.CostumeId)) AddDetail(item, "Costume", entry.CostumeId);
            AddDetail(item, "Cut-in timeline", entry.RevealTimeline?.Name ?? "missing reveal timeline");
            AddDetail(item, "Playback", entry.RevealTimeline == null
                ? "Unavailable: this card has no resolvable reveal timeline."
                : entry.IsAvailable ? "Ready" : "Unavailable: required local assets are missing.");
            if (entry.AvailabilityErrors.Count > 0)
                AddDetail(item, "Missing", string.Join("\n", entry.AvailabilityErrors));

            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    public static List<GalleryItem> BuildScenarioCutIns(IEnumerable<string> assetNames, Func<string, bool> isAvailable)
    {
        if (assetNames == null) return new List<GalleryItem>();
        if (isAvailable == null) throw new ArgumentNullException(nameof(isAvailable));

        var sorted = assetNames
            .Where(IsStandaloneCutInTimelineAsset)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        var items = new List<GalleryItem>(sorted.Count);
        int syntheticId = 9000000;
        foreach (string assetKey in sorted)
        {
            var parts = assetKey.Split(new[] { '/' });
            string kind = parts[2]; // "outgame" or "set"
            string folder = parts[3];
            string leaf = parts[4];
            bool available = isAvailable(assetKey);
            string kindLabel = string.Equals(kind, "outgame", StringComparison.OrdinalIgnoreCase)
                ? "Outgame cut-in"
                : "Scenario set cut-in";
            string tag = DescribeScenarioCutInTag(folder, leaf);

            var item = new GalleryItem
            {
                Section = GallerySection.CutIns,
                Id = ++syntheticId,
                Title = leaf,
                Subtitle = Join(" \u00b7 ", kindLabel, tag),
                StandaloneCutInAsset = assetKey,
                StandaloneCutInAvailable = available,
                ThumbAvailable = available,
                FullAvailable = available
            };
            AddDetail(item, "Category", kindLabel);
            if (!string.IsNullOrEmpty(tag)) AddDetail(item, "Group", tag);
            AddDetail(item, "Cut-in timeline", assetKey);
            AddDetail(item, "Playback", available ? "Ready" : "Unavailable: required local assets are missing.");
            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value).Prepend(folder));
            items.Add(item);
        }
        return items;
    }

    public static bool IsStandaloneCutInTimelineAsset(string assetKey)
    {
        if (string.IsNullOrEmpty(assetKey)) return false;
        if (!assetKey.StartsWith("cutt/cutin/", StringComparison.Ordinal)) return false;
        var parts = assetKey.Split(new[] { '/' });
        if (parts.Length != 5) return false;
        string category = parts[2];
        if (category == "outgame") return true;
        if (category == "set")
            return !string.Equals(parts[3], "variant", StringComparison.OrdinalIgnoreCase);
        return false;
    }

    static string DescribeScenarioCutInTag(string folder, string leaf)
    {
        if (folder.StartsWith("prologue", StringComparison.OrdinalIgnoreCase))
        {
            string digits = new string(folder.Substring("prologue".Length).TakeWhile(char.IsDigit).ToArray());
            if (int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out int num))
                return "Scenario " + num + " Prologue";
            return "Prologue";
        }
        if (folder.StartsWith("set_", StringComparison.OrdinalIgnoreCase))
        {
            var segs = folder.Split(new[] { '_' });
            if (segs.Length >= 2 && int.TryParse(segs[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int scen))
            {
                string theme = segs.Length >= 4 ? segs[3] : null;
                return string.IsNullOrEmpty(theme) ? "Scenario " + scen : "Scenario " + scen + " (" + theme + ")";
            }
        }
        return folder != leaf ? folder : null;
    }

    public static List<GalleryItem> BuildBanners(IEnumerable<GachaBannerRow> rows, Func<string, bool> exists)
    {
        if (rows == null) return new List<GalleryItem>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var items = new List<GalleryItem>();
        foreach (var row in rows.Where(row => row != null && row.Id > 0).OrderBy(row => row.Id))
        {
            string id = row.Id.ToString(CultureInfo.InvariantCulture);
            string banner = "gachaselect/" + id + "/img_bnr_gacha_" + id;
            string logo = "gachaselect/" + id + "/img_logo_gacha_" + id;
            bool hasBanner = exists(banner);
            bool hasLogo = exists(logo);
            string full = hasBanner ? banner : (hasLogo ? logo : banner);
            string cardType = CardTypeLabel(row.CardType);
            string period = Period(row.StartDate, row.EndDate);

            var item = new GalleryItem
            {
                Section = GallerySection.Banners,
                Id = row.Id,
                Title = "Gacha " + id,
                Subtitle = Join(" \u00b7 ", cardType, period),
                ThumbAsset = full,
                FullAsset = full,
                ThumbAvailable = hasBanner || hasLogo,
                FullAvailable = hasBanner || hasLogo
            };

            var pages = new[]
            {
                new { Asset = banner, Label = "Banner", Available = hasBanner },
                new { Asset = logo, Label = "Logo", Available = hasLogo }
            };
            foreach (var page in pages.OrderByDescending(page => page.Asset == full)
                         .ThenByDescending(page => page.Available))
                AddPage(item, page.Asset, page.Label, page.Available);

            AddDetail(item, "Gacha ID", id);
            if (row.Type > 0) AddDetail(item, "Gacha type", row.Type.ToString(CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(cardType)) AddDetail(item, "Card type", cardType);
            if (!string.IsNullOrEmpty(period)) AddDetail(item, "Period", period);
            if (!hasBanner) AddDetail(item, "Banner asset", banner);
            if (!hasLogo) AddDetail(item, "Logo asset", logo);
            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    static string CardTypeLabel(int cardType)
    {
        switch (cardType)
        {
            case 1: return "Character card";
            case 2: return "Support card";
            default: return cardType > 0 ? "Card type " + cardType : null;
        }
    }

    static string Period(long start, long end)
    {
        if (start <= 0 || end <= 0) return null;
        return FormatDate(start) + " \u2013 " + FormatDate(end);
    }

    static string FormatDate(long seconds)
    {
        try
        {
            return DateTimeOffset.FromUnixTimeSeconds(seconds).ToLocalTime()
                .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        catch (ArgumentOutOfRangeException)
        {
            return seconds.ToString(CultureInfo.InvariantCulture);
        }
    }

    public static bool Matches(GalleryItem item, string query)
    {
        if (item == null) return false;
        if (string.IsNullOrWhiteSpace(query)) return true;
        return (item.SearchText ?? string.Empty)
            .IndexOf(query.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public static int PageCount(int total, int pageSize)
    {
        if (total <= 0 || pageSize <= 0) return 1;
        return (total + pageSize - 1) / pageSize;
    }

    public static int ClampPage(int page, int total, int pageSize)
    {
        return Math.Max(0, Math.Min(page, PageCount(total, pageSize) - 1));
    }

    public static List<GalleryItem> Page(IReadOnlyList<GalleryItem> items, int page, int pageSize)
    {
        var result = new List<GalleryItem>();
        if (items == null || items.Count == 0 || pageSize <= 0) return result;
        int start = ClampPage(page, items.Count, pageSize) * pageSize;
        for (int i = start; i < items.Count && i < start + pageSize; i++) result.Add(items[i]);
        return result;
    }

    public static string SectionLabel(GallerySection section)
    {
        switch (section)
        {
            case GallerySection.Cards: return "Cards";
            case GallerySection.Support: return "Support";
            case GallerySection.Stills: return "Stills";
            case GallerySection.Comics: return "Comics";
            case GallerySection.Banners: return "Banners";
            case GallerySection.CutIns: return "Cut-ins";
            default: return section.ToString();
        }
    }

    public static string RarityLabel(int rarity)
    {
        switch (rarity)
        {
            case 0: return "Special";
            case 1: return "R";
            case 2: return "SR";
            case 3: return "SSR";
            default: return "Rarity " + rarity;
        }
    }

    public static string SupportTypeLabel(int type)
    {
        switch (type)
        {
            case 1: return "Speed";
            case 2: return "Stamina";
            case 3: return "Power";
            case 4: return "Guts";
            case 5: return "Wit";
            case 6: return "Friend";
            case 7: return "Group";
            default: return "Type " + type;
        }
    }

    public static string CommandLabel(int command)
    {
        switch (command)
        {
            case 1: return "Speed";
            case 2: return "Stamina";
            case 3: return "Power";
            case 4: return "Guts";
            case 5: return "Wit";
            case 6: return "Friend";
            case 7: return "Group";
            default: return "Command " + command;
        }
    }

    static void AddPage(GalleryItem item, string asset, string label, bool available)
    {
        if (string.IsNullOrEmpty(asset)) return;
        item.Pages.Add(new GalleryPage { AssetName = asset, Label = label, Available = available });
    }

    static void AddDetail(GalleryItem item, string label, string value)
    {
        if (!string.IsNullOrEmpty(value)) item.Details.Add(new GalleryDetail { Label = label, Value = value });
    }

    static int Number(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted
            || !row.Table.Columns.Contains(column) || row.IsNull(column)) return 0;
        return Convert.ToInt32(row[column], CultureInfo.InvariantCulture);
    }

    static string Text(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted
            || !row.Table.Columns.Contains(column) || row.IsNull(column)) return null;
        return Convert.ToString(row[column], CultureInfo.InvariantCulture);
    }

    static string Clean(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        // master text_data stores escaped line breaks as a literal backslash + n.
        return value.Replace("\\n", "\n").Trim();
    }

    static string FirstText(params string[] values)
    {
        foreach (var value in values)
            if (!string.IsNullOrEmpty(value)) return value;
        return string.Empty;
    }

    static string Join(string separator, params string[] values)
    {
        return string.Join(separator, values.Where(value => !string.IsNullOrEmpty(value)));
    }

    static string Join(string separator, string first, string second, IEnumerable<string> rest)
    {
        var values = new List<string>();
        if (!string.IsNullOrEmpty(first)) values.Add(first);
        if (!string.IsNullOrEmpty(second)) values.Add(second);
        if (rest != null) values.AddRange(rest.Where(value => !string.IsNullOrEmpty(value)));
        return string.Join(separator, values);
    }
}
