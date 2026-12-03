using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

/// <summary>One authored home talk trigger and the assets needed to view it.</summary>
public sealed class HomeTalkEntry
{
    public int Id;
    public int PosId;
    public int EventId;
    public int Num;
    public int StoryId;
    public int[] CharaIds;
    public int GalleryCharaId;
    public int DisplayOrder;
    public bool GalleryKey;
    public long StartDate;
    public string Title;
    public string TimelineAsset;
    public string VoiceSheet;
    public string LipSyncAsset;
    public bool TimelineAvailable;
    public bool LipSyncAvailable;

    public int CharacterCount => CharaIds.Length;
    public string CameraName => HomeTalkCatalog.CameraName(PosId);
}

/// <summary>
/// Pure mapping from `home_story_trigger` rows and the installed asset index to browsable
/// home talks. The timeline and lipsync paths are the authored ResourcePath formats; the panel
/// supplies the local-file probe so this type never touches the file system or Unity.
/// </summary>
public static class HomeTalkCatalog
{
    public const int PageSize = 100;
    const string TimelineFormat = "home/data/{0:D5}/{1:D2}/hometimeline_{0:D5}_{1:D2}_{2:D7}";
    const string LipSyncFormat = "lipsync/home/{0:D5}/{1:D2}/home_{0:D5}_{1:D2}_{2:D7}";
    const string VoiceFormat = "{0:D5}_{1:D2}_{2:D7}";

    /// <summary>Authored camera locators in the home layout, in a stable cycling order.</summary>
    public static readonly string[] CameraNames =
    {
        "Mypage", "Character", "Story", "Race", "LoginBonus", "Valentine", "PosterBoard", "Jukebox",
        "Area_A_Num1", "Area_A_Num2", "Area_A_Num3",
        "Area_B_Num1", "Area_B_Num2", "Area_B_Num3",
        "Area_C_Num1", "Area_C_Num2", "Area_C_Num3",
        "Area_D_Num1", "Area_D_Num2", "Area_D_Num3",
        "Area_E_Num1", "Area_E_Num2", "Area_E_Num3"
    };

    public static string TimelineAsset(int eventId, int num, int storyId)
        => string.Format(CultureInfo.InvariantCulture, TimelineFormat, eventId, num, storyId);

    public static string LipSyncAsset(int eventId, int num, int storyId)
        => string.Format(CultureInfo.InvariantCulture, LipSyncFormat, eventId, num, storyId);

    public static string VoiceSheet(int eventId, int num, int storyId)
        => string.Format(CultureInfo.InvariantCulture, VoiceFormat, eventId, num, storyId);

    /// <summary>HomeDefine.CameraPos uses area digit + num digit + 0, e.g. 410 -> Area_D_Num1.</summary>
    public static string CameraName(int posId)
    {
        if (posId <= 0) return "Mypage";
        if (posId >= 10000) return "HomeStart";
        int area = posId / 100;
        int num = (posId / 10) % 10;
        if (area >= 1 && area <= 5 && num >= 1 && num <= 3)
            return "Area_" + (char)('A' + area - 1) + "_Num" + num;
        switch (posId)
        {
            case 0: return "Mypage";
            case 1: return "Character";
            case 2: return "Story";
            case 3: return "Race";
            case 7: return "LoginBonus";
            case 8: return "Valentine";
            case 50: return "PosterBoard";
            case 51: return "Poster01";
            case 52: return "Poster02";
            case 53: return "Poster03";
            case 900: return "Jukebox";
            default: return "Mypage";
        }
    }

    /// <summary>Stand locators are named CameraName plus a one-based character suffix.</summary>
    public static string StandName(int posId, int characterIndex)
    {
        string camera = CameraName(posId);
        if (characterIndex < 0) characterIndex = 0;
        if (!camera.StartsWith("Area_", StringComparison.Ordinal)) return camera;
        return camera + "_" + (characterIndex + 1);
    }

    public static List<HomeTalkEntry> Build(IEnumerable<DataRow> rows,
        IReadOnlyList<CharaEntry> characters, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
        Func<string, bool> exists)
    {
        if (rows == null) return new List<HomeTalkEntry>();
        if (characters == null) throw new ArgumentNullException(nameof(characters));
        if (assets == null) throw new ArgumentNullException(nameof(assets));
        if (exists == null) throw new ArgumentNullException(nameof(exists));

        var entries = new List<HomeTalkEntry>();
        foreach (var row in rows.Where(row => row != null && row.RowState != DataRowState.Deleted))
        {
            int id = Number(row, "id");
            int eventId = Number(row, "home_event_type");
            int num = Number(row, "num");
            int storyId = Number(row, "story_id");
            if (id <= 0 || storyId <= 0) continue;
            string timeline = TimelineAsset(eventId, num, storyId);
            string lip = LipSyncAsset(eventId, num, storyId);
            int[] charas = new[]
            {
                Number(row, "chara_id_1"), Number(row, "chara_id_2"), Number(row, "chara_id_3")
            }.Where(chara => chara > 0).Distinct().ToArray();
            int gallery = Number(row, "gallery_chara_id");
            var primary = characters.FirstOrDefault(c => c != null && c.Id == (gallery > 0 ? gallery : charas.FirstOrDefault()));
            string name = primary != null ? primary.GetName() : null;

            entries.Add(new HomeTalkEntry
            {
                Id = id,
                PosId = Number(row, "pos_id"),
                EventId = eventId,
                Num = num,
                StoryId = storyId,
                CharaIds = charas,
                GalleryCharaId = gallery,
                DisplayOrder = Number(row, "disp_order"),
                GalleryKey = IsTrue(row, "available_gallery_key"),
                StartDate = Long(row, "start_date"),
                Title = string.IsNullOrEmpty(name) ? "Talk " + storyId : name,
                TimelineAsset = timeline,
                VoiceSheet = VoiceSheet(eventId, num, storyId),
                LipSyncAsset = lip,
                TimelineAvailable = exists(timeline),
                LipSyncAvailable = exists(lip)
            });
        }
        return entries.OrderBy(entry => entry.GalleryCharaId).ThenBy(entry => entry.DisplayOrder)
            .ThenBy(entry => entry.StoryId).ThenBy(entry => entry.Id).ToList();
    }

    public static int PageCount(int count)
    {
        if (count <= 0) return 1;
        return (count + PageSize - 1) / PageSize;
    }

    public static int ClampPage(int page, int count)
        => Math.Max(0, Math.Min(PageCount(count) - 1, page));

    public static bool Matches(HomeTalkEntry entry, string query)
    {
        if (entry == null) return false;
        if (string.IsNullOrWhiteSpace(query)) return true;
        string text = entry.Title + " " + entry.StoryId + " " + entry.CameraName + " "
            + string.Join(" ", entry.CharaIds.Select(id => id.ToString(CultureInfo.InvariantCulture)));
        return text.IndexOf(query.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static int Number(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column)
            || row.IsNull(column)) return 0;
        return Convert.ToInt32(row[column], CultureInfo.InvariantCulture);
    }

    static long Long(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column)
            || row.IsNull(column)) return 0;
        return Convert.ToInt64(row[column], CultureInfo.InvariantCulture);
    }

    static bool IsTrue(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column)
            || row.IsNull(column)) return false;
        return Convert.ToInt32(row[column], CultureInfo.InvariantCulture) != 0;
    }
}
