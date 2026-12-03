using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

/// <summary>One support card eligible for a draw preview.</summary>
public sealed class SupportGachaCard
{
    public int Id;
    public int CharaId;
    public int Rarity; // 1=R, 2=SR, 3=SSR
    public int SupportCardType;
    public int SkillSetId;
    public string Group;
    public string Name;
    public string Title;
    public string Description;
    public string FullArtAsset;
    public string SmallArtAsset;
    public string ThumbAsset;
    public string NameTextureAsset; // may be empty
    public bool IsAvailable;
    public string AvailabilityError;

    public string RarityLabel => Rarity == 3 ? "SSR" : Rarity == 2 ? "SR" : "R";
    public string SearchText => string.Join("\n", new[]
    {
        Id.ToString(CultureInfo.InvariantCulture), Name, Title, Group, RarityLabel
    }.Where(part => !string.IsNullOrEmpty(part)));
}

/// <summary>
/// Pure mapping from `support_card_data` rows and the installed asset index to drawable
/// support cards. Never touches Unity, the file system or a database; the caller supplies
/// the existence probe.
/// </summary>
public static class SupportGachaCatalog
{
    public const int PageSize = 60;

    public static List<SupportGachaCard> Build(IEnumerable<DataRow> rows, Func<string, bool> exists)
    {
        if (rows == null) return new List<SupportGachaCard>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var cards = new List<SupportGachaCard>();
        foreach (var row in rows.Where(r => r != null && r.RowState != DataRowState.Deleted).OrderBy(r => Number(r, "id")))
        {
            int id = Number(row, "id");
            if (id <= 0) continue;
            cards.Add(Create(id, Number(row, "chara_id"), Number(row, "rarity"),
                Number(row, "support_card_type"), Number(row, "skill_set_id"),
                Text(row, "Group"), Text(row, "Name"), Text(row, "Title"), Text(row, "Description"), exists));
        }
        return cards;
    }

    /// <summary>Same mapping over the Gallery's joined support rows.</summary>
    public static List<SupportGachaCard> Build(IEnumerable<SupportCardRow> rows, Func<string, bool> exists)
    {
        if (rows == null) return new List<SupportGachaCard>();
        if (exists == null) throw new ArgumentNullException(nameof(exists));
        return rows.Where(row => row != null && row.Id > 0).OrderBy(row => row.Id)
            .Select(row => Create(row.Id, row.CharaId, row.Rarity, row.SupportCardType,
                row.SkillSetId, row.Group, row.Name, row.Title, row.Description, exists))
            .ToList();
    }

    static SupportGachaCard Create(int id, int charaId, int rarity, int supportCardType, int skillSetId,
        string group, string name, string title, string description, Func<string, bool> exists)
    {
        string id5 = id.ToString("D5", CultureInfo.InvariantCulture);
        string full = "supportcard/support" + id5 + "/tex_support_card_" + id5;
        string small = "supportcard/support" + id5 + "/support_card_s_" + id5;
        string thumb = "supportcard/support" + id5 + "/support_thumb_" + id5;
        string nameTex = "gacha/supportname/rarity_" + rarity + "/gacha_supportname_" + id + "_"
            + rarity.ToString("D2", CultureInfo.InvariantCulture);

        bool fullAvail = exists(full);
        bool smallAvail = exists(small);
        bool thumbAvail = exists(thumb);
        bool nameAvail = exists(nameTex);
        string error = !fullAvail ? "Full art is not installed." : null;
        if (error == null && !smallAvail) error = "Small art is not installed.";
        if (error == null && !thumbAvail) error = "Thumbnail is not installed.";

        return new SupportGachaCard
        {
            Id = id,
            CharaId = charaId,
            Rarity = rarity,
            SupportCardType = supportCardType,
            SkillSetId = skillSetId,
            Group = group,
            Name = FirstNonEmpty(name, title, "Support " + id),
            Title = title,
            Description = description,
            FullArtAsset = full,
            SmallArtAsset = small,
            ThumbAsset = thumb,
            NameTextureAsset = nameAvail ? nameTex : null,
            IsAvailable = fullAvail && smallAvail && thumbAvail,
            AvailabilityError = error
        };
    }

    public static int PageCount(int count)
    {
        if (count <= 0) return 1;
        return (count + PageSize - 1) / PageSize;
    }

    public static int ClampPage(int page, int count)
        => Math.Max(0, Math.Min(PageCount(count) - 1, page));

    public static bool Matches(SupportGachaCard entry, string query)
    {
        if (entry == null) return false;
        if (string.IsNullOrWhiteSpace(query)) return true;
        return entry.SearchText.IndexOf(query.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static string FirstNonEmpty(params string[] values)
        => values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;

    static int Number(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column) || row.IsNull(column)) return 0;
        return Convert.ToInt32(row[column], CultureInfo.InvariantCulture);
    }

    static string Text(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column) || row.IsNull(column)) return string.Empty;
        return Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? string.Empty;
    }
}