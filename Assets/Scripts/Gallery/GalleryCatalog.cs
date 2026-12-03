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
public sealed class GalleryPage
{
    public string AssetName;
    public string Label;
    public bool Available;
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
    /// <summary>Set only for Cut-ins items; the Gallery launches this card's reveal timeline.</summary>
    public GachaReplayEntry CutInEntry;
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
            var pages = group.OrderBy(row => row.PageId).ThenBy(row => row.OrderId).ToList();
            string first = null;
            bool firstAvailable = false;
            var item = new GalleryItem
            {
                Section = GallerySection.Stills,
                Id = stillId
            };

            for (int i = 0; i < pages.Count; i++)
            {
                var page = pages[i];
                string asset = StillAssetName(stillId, page.PageId, page.OrderId);
                bool available = exists(asset);
                AddPage(item, asset, "Page " + (page.PageId + 1) + "." + (page.OrderId + 1), available);
                if (first == null)
                {
                    first = asset;
                    firstAvailable = available;
                }
            }

            string title = null;
            if (storyTitles != null) storyTitles.TryGetValue(stillId, out title);
            item.Title = string.IsNullOrWhiteSpace(title) ? "Still " + stillId : Clean(title);
            item.Subtitle = Join(" \u00b7 ", "Story still",
                pages.Count + (pages.Count == 1 ? " page" : " pages"));
            item.ThumbAsset = first;
            item.FullAsset = first;
            item.ThumbAvailable = firstAvailable;
            item.FullAvailable = firstAvailable;

            AddDetail(item, "Still ID", stillId.ToString(CultureInfo.InvariantCulture));
            AddDetail(item, "Pages", pages.Count.ToString(CultureInfo.InvariantCulture));
            item.SearchText = Join("\n", item.Title, item.Subtitle,
                item.Details.Select(detail => detail.Value));
            items.Add(item);
        }
        return items;
    }

    /// <summary>
    /// Story still texture name: one set has pages, each page has ordered layers. The page and
    /// order pair is packed as page*10+order, matching the installed asset names.
    /// </summary>
    public static string StillAssetName(int stillId, int pageId, int orderId)
    {
        string directory = stillId.ToString("D9", CultureInfo.InvariantCulture);
        int suffix = pageId * 10 + orderId;
        return string.Format(CultureInfo.InvariantCulture,
            "story/still/{0:00}/{1:0000}/{2}/still_{2}_{3:00}",
            stillId / 10000000, (stillId / 1000) % 10000, directory, suffix);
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
