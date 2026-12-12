using Mono.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

/// <summary>
/// Story episodes available in master.mdb. Main/character/event/extra rows list only their
/// timeline parts (story_type_N == 1): main story type 3/4/5 parts are movies or races and
/// have no StoryTimelineData asset. The single-mode scenario category is every
/// single_mode_story_data row with gallery_flag = 1. Titles come from text_data; the
/// row/column mapping is fixed by the master schema, not by asset existence (type-4 story
/// ids 1..4 collide with unrelated short episodes).
/// </summary>
public enum StoryCategory { Main, Character, Event, Extra, Scenario }

/// <summary>
/// Page arithmetic for the story list. The panel renders PageSize rows at a time; keeping the
/// count, clamp and slice rules here makes them testable without a canvas.
/// </summary>
public static class StoryPaging
{
    public const int PageSize = 100;

    public static int PageCount(int count)
    {
        if (count <= 0) return 1;
        return (count + PageSize - 1) / PageSize;
    }

    public static int ClampPage(int page, int count)
    {
        int last = PageCount(count) - 1;
        if (page < 0) return 0;
        if (page > last) return last;
        return page;
    }

    public static int PageStart(int page) => page * PageSize;

    public static int CountOnPage(int page, int count)
    {
        int remaining = count - PageStart(page);
        if (remaining <= 0) return 0;
        return remaining < PageSize ? remaining : PageSize;
    }
}

public sealed class StoryEntry
{
    public StoryCategory Category;
    /// <summary>Row id in the category table (main_story_data.id and friends).</summary>
    public int RowId;
    /// <summary>Timeline id; also the storytimeline_{id} asset name.</summary>
    public int StoryId;
    /// <summary>part_id / chara_id / story_event_id / story_extra_id.</summary>
    public int GroupId;
    public int Episode;
    public int CharaId;
    public string Title;
    public string Subtitle;

    public string TimelineKey => StoryCatalog.TimelineAssetName(StoryId);

    public string DisplayTitle => string.IsNullOrEmpty(Title) ? "Episode " + StoryId : Title;

    public string CategoryName
    {
        get
        {
            switch (Category)
            {
                case StoryCategory.Main: return "Main";
                case StoryCategory.Character: return "Character";
                case StoryCategory.Event: return "Event";
                case StoryCategory.Scenario: return "Scenario";
                default: return "Extra";
            }
        }
    }
}

public static class StoryCatalog
{
    const int Parts = 5;

    /// <summary>
    /// story/data/{id/10000000:00}/{(id/1000)%10000:0000}/storytimeline_{id:000000000}.
    /// Verified against installed main (02/0001), character (04/1001), event (09/0001)
    /// and extra (10/0000) bundles.
    /// </summary>
    public static string TimelineAssetName(int storyId) =>
        string.Format("story/data/{0:00}/{1:0000}/storytimeline_{2:000000000}",
            storyId / 10000000, (storyId / 1000) % 10000, storyId);

    public static List<StoryEntry> Read(SqliteConnection connection)
    {
        if (TryRead(connection, out var entries, out string error)) return entries;
        Debug.LogWarning("[Story] " + error);
        return new List<StoryEntry>();
    }

    public static bool TryRead(SqliteConnection connection, out List<StoryEntry> entries, out string error)
    {
        entries = new List<StoryEntry>();
        error = null;
        if (connection == null || connection.State != ConnectionState.Open)
        {
            error = "An already-open master database connection is required.";
            return false;
        }

        var failures = new List<string>();
        int succeeded = 0;
        ReadCategory(() => ReadMain(connection), entries, failures, ref succeeded);
        ReadCategory(() => ReadCharacter(connection), entries, failures, ref succeeded);
        ReadCategory(() => ReadEvent(connection), entries, failures, ref succeeded);
        ReadCategory(() => ReadExtra(connection), entries, failures, ref succeeded);
        ReadCategory(() => ReadScenario(connection), entries, failures, ref succeeded);

        if (succeeded == 0)
        {
            entries.Clear();
            error = string.Join(" ", failures);
            return false;
        }

        entries.Sort(Compare);
        // A partially present master still yields the categories it has; report the rest.
        if (failures.Count > 0) error = string.Join(" ", failures);
        return true;
    }

    static void ReadCategory(Func<List<StoryEntry>> read, List<StoryEntry> entries,
        List<string> failures, ref int succeeded)
    {
        try
        {
            entries.AddRange(read());
            succeeded++;
        }
        catch (Exception exception)
        {
            failures.Add(exception.Message);
        }
    }

    static int Compare(StoryEntry a, StoryEntry b)
    {
        int result = ((int)a.Category).CompareTo((int)b.Category);
        if (result == 0) result = a.GroupId.CompareTo(b.GroupId);
        if (result == 0) result = a.Episode.CompareTo(b.Episode);
        if (result == 0) result = a.StoryId.CompareTo(b.StoryId);
        if (result == 0) result = a.RowId.CompareTo(b.RowId);
        return result;
    }

    static List<StoryEntry> ReadMain(SqliteConnection connection)
    {
        const string sql = @"SELECT m.id, m.part_id, m.episode_index, m.story_number,
                m.story_type_1, m.story_id_1, m.story_type_2, m.story_id_2,
                m.story_type_3, m.story_id_3, m.story_type_4, m.story_id_4,
                m.story_type_5, m.story_id_5, t.text AS title
            FROM main_story_data m
            LEFT JOIN text_data t ON t.category = 94 AND t.""index"" = m.id
            ORDER BY m.part_id, m.episode_index, m.id";

        var result = new List<StoryEntry>();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int rowId = ReadInt(reader, "id");
            int part = ReadInt(reader, "part_id");
            int episode = ReadInt(reader, "episode_index");
            string title = ReadString(reader, "title");

            var storyIds = TimelineParts(reader);
            for (int i = 0; i < storyIds.Count; i++)
            {
                string subtitle = "Main story · Episode " + episode;
                if (storyIds.Count > 1) subtitle += " · Part " + (i + 1) + "/" + storyIds.Count;
                result.Add(new StoryEntry
                {
                    Category = StoryCategory.Main,
                    RowId = rowId,
                    StoryId = storyIds[i],
                    GroupId = part,
                    Episode = episode,
                    Title = title,
                    Subtitle = subtitle
                });
            }
        }
        return result;
    }

    static List<StoryEntry> ReadCharacter(SqliteConnection connection)
    {
        const string sql = @"SELECT s.id, s.chara_id, s.episode_index, s.story_id,
                t.text AS title, n.text AS chara_name
            FROM chara_story_data s
            LEFT JOIN text_data t ON t.category = 92 AND t.""index"" = s.story_id
            LEFT JOIN text_data n ON n.category = 6 AND n.""index"" = s.chara_id
            ORDER BY s.chara_id, s.episode_index, s.story_id";

        var result = new List<StoryEntry>();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int charaId = ReadInt(reader, "chara_id");
            string charaName = ReadString(reader, "chara_name");
            if (string.IsNullOrEmpty(charaName)) charaName = "Character " + charaId;
            result.Add(new StoryEntry
            {
                Category = StoryCategory.Character,
                RowId = ReadInt(reader, "id"),
                StoryId = ReadInt(reader, "story_id"),
                GroupId = charaId,
                Episode = ReadInt(reader, "episode_index"),
                CharaId = charaId,
                Title = ReadString(reader, "title"),
                Subtitle = charaName + " · Episode " + ReadInt(reader, "episode_index")
            });
        }
        return result;
    }

    static List<StoryEntry> ReadEvent(SqliteConnection connection)
    {
        const string sql = @"SELECT e.id, e.story_event_id, e.episode_index_id,
                e.story_type_1, e.story_id_1, e.story_type_2, e.story_id_2,
                e.story_type_3, e.story_id_3, e.story_type_4, e.story_id_4,
                e.story_type_5, e.story_id_5, t.text AS title, n.text AS event_name
            FROM story_event_story_data e
            LEFT JOIN text_data t ON t.category = 191 AND t.""index"" = e.id
            LEFT JOIN text_data n ON n.category = 189 AND n.""index"" = e.story_event_id
            ORDER BY e.story_event_id, e.episode_index_id, e.id";

        var result = new List<StoryEntry>();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int eventId = ReadInt(reader, "story_event_id");
            int episode = ReadInt(reader, "episode_index_id");
            string eventName = ReadString(reader, "event_name");
            if (string.IsNullOrEmpty(eventName)) eventName = "Event " + eventId;
            string title = ReadString(reader, "title");

            var storyIds = TimelineParts(reader);
            for (int i = 0; i < storyIds.Count; i++)
            {
                string subtitle = eventName + " · Episode " + episode;
                if (storyIds.Count > 1) subtitle += " · Part " + (i + 1) + "/" + storyIds.Count;
                result.Add(new StoryEntry
                {
                    Category = StoryCategory.Event,
                    RowId = ReadInt(reader, "id"),
                    StoryId = storyIds[i],
                    GroupId = eventId,
                    Episode = episode,
                    Title = title,
                    Subtitle = subtitle
                });
            }
        }
        return result;
    }

    static List<StoryEntry> ReadExtra(SqliteConnection connection)
    {
        const string sql = @"SELECT e.id, e.story_extra_id, e.episode_index_id,
                e.story_type_1, e.story_id_1, e.story_type_2, e.story_id_2,
                e.story_type_3, e.story_id_3, e.story_type_4, e.story_id_4,
                e.story_type_5, e.story_id_5, n.text AS event_name
            FROM story_extra_story_data e
            LEFT JOIN text_data n ON n.category = 189 AND n.""index"" = e.story_extra_id
            ORDER BY e.story_extra_id, e.episode_index_id, e.id";

        var result = new List<StoryEntry>();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int extraId = ReadInt(reader, "story_extra_id");
            int episode = ReadInt(reader, "episode_index_id");
            string extraName = ReadString(reader, "event_name");
            if (string.IsNullOrEmpty(extraName)) extraName = "Extra " + extraId;

            var storyIds = TimelineParts(reader);
            for (int i = 0; i < storyIds.Count; i++)
            {
                string subtitle = extraName + " · Episode " + episode;
                if (storyIds.Count > 1) subtitle += " · Part " + (i + 1) + "/" + storyIds.Count;
                result.Add(new StoryEntry
                {
                    Category = StoryCategory.Extra,
                    RowId = ReadInt(reader, "id"),
                    StoryId = storyIds[i],
                    GroupId = extraId,
                    Episode = episode,
                    Title = string.Empty,
                    Subtitle = subtitle
                });
            }
        }
        return result;
    }

    /// <summary>
    /// single_mode_story_data rows flagged for the gallery, grouped by gallery_list_id and
    /// ordered by gallery_sort. text_data category 181 is the scenario title, keyed by
    /// story_id; category 6 is the character and category 4 the card name.
    /// </summary>
    static List<StoryEntry> ReadScenario(SqliteConnection connection)
    {
        const string sql = @"SELECT s.id, s.story_id, s.card_id, s.card_chara_id,
                s.gallery_list_id, s.gallery_sort, t.text AS title,
                n.text AS chara_name, c.text AS card_name
            FROM single_mode_story_data s
            LEFT JOIN text_data t ON t.category = 181 AND t.""index"" = s.story_id
            LEFT JOIN text_data n ON n.category = 6 AND n.""index"" = s.card_chara_id
            LEFT JOIN text_data c ON c.category = 4 AND c.""index"" = s.card_id
            WHERE s.gallery_flag = 1
            ORDER BY s.gallery_list_id, s.gallery_sort, s.id";

        var result = new List<StoryEntry>();
        if (TableExists(connection, "single_mode_scenario"))
        {
            using var prologueCmd = connection.CreateCommand();
            prologueCmd.CommandText = @"SELECT s.id, s.prologue_id, t.text AS title
                FROM single_mode_scenario s
                LEFT JOIN text_data t ON t.category = 119 AND t.""index"" = s.id
                WHERE s.prologue_id > 0
                ORDER BY s.id";
            using var prologueReader = prologueCmd.ExecuteReader();
            while (prologueReader.Read())
            {
                int scenarioId = ReadInt(prologueReader, "id");
                int prologueId = ReadInt(prologueReader, "prologue_id");
                string rawTitle = ReadString(prologueReader, "title").Replace("\\n", " ").Replace("\r", "").Replace("\n", " ").Trim();
                result.Add(new StoryEntry
                {
                    Category = StoryCategory.Scenario,
                    RowId = scenarioId,
                    StoryId = prologueId,
                    GroupId = scenarioId,
                    Episode = 0,
                    Title = string.IsNullOrEmpty(rawTitle) ? "Scenario " + scenarioId + " Prologue" : rawTitle,
                    Subtitle = "Scenario " + scenarioId + " · Prologue"
                });
            }
        }

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int charaId = ReadInt(reader, "card_chara_id");
            int listId = ReadInt(reader, "gallery_list_id");
            string charaName = ReadString(reader, "chara_name");
            string cardName = ReadString(reader, "card_name");
            if (string.IsNullOrEmpty(charaName) && charaId > 0) charaName = "Character " + charaId;

            string subtitle = "Scenario · List " + listId;
            if (!string.IsNullOrEmpty(charaName)) subtitle += " · " + charaName;
            if (!string.IsNullOrEmpty(cardName) && cardName != charaName) subtitle += " · " + cardName;

            result.Add(new StoryEntry
            {
                Category = StoryCategory.Scenario,
                RowId = ReadInt(reader, "id"),
                StoryId = ReadInt(reader, "story_id"),
                GroupId = listId,
                Episode = ReadInt(reader, "gallery_sort"),
                CharaId = charaId,
                Title = ReadString(reader, "title"),
                Subtitle = subtitle
            });
        }
        return result;
    }

    /// <summary>Every story_type_N == 1 timeline part in the row, in column order.</summary>
    static List<int> TimelineParts(IDataRecord record)
    {
        var ids = new List<int>();
        for (int i = 1; i <= Parts; i++)
        {
            int type = ReadInt(record, "story_type_" + i);
            int story = ReadInt(record, "story_id_" + i);
            if (type == 1 && story > 0) ids.Add(story);
        }
        return ids;
    }

    static bool TableExists(SqliteConnection connection, string tableName)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = @name";
        cmd.Parameters.AddWithValue("@name", tableName);
        return cmd.ExecuteScalar() != null;
    }

    static int ReadInt(IDataRecord record, string column)
    {
        int ordinal = record.GetOrdinal(column);
        return record.IsDBNull(ordinal) ? 0 : Convert.ToInt32(record.GetValue(ordinal));
    }

    static string ReadString(IDataRecord record, string column)
    {
        int ordinal = record.GetOrdinal(column);
        return record.IsDBNull(ordinal) ? string.Empty : Convert.ToString(record.GetValue(ordinal));
    }
}
