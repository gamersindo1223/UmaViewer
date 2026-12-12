using Mono.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;

/// <summary>One support_card_data row with its text_data strings.</summary>
public sealed class SupportCardRow
{
    public int Id;
    public int CharaId;
    public int Rarity;
    public int CommandType;
    public int SupportCardType;
    public int SkillSetId;
    public string Group;
    public string Name;
    public string Title;
    public string Description;
}

/// <summary>One story_still row: an ordered prefab layer belonging to a still page.</summary>
public sealed class StoryStillRow
{
    public int Id;
    public int StillId;
    public int PageId;
    public int OrderId;
}

/// <summary>One gacha_data row shown in the Banners sub-tab.</summary>
public sealed class GachaBannerRow
{
    public int Id;
    public int Type;
    public int CardType;
    public long StartDate;
    public long EndDate;
}

/// <summary>
/// Read-only master queries for the Gallery. The text categories are fixed by the master
/// schema: 76 group, 77 character name, 78 card title, 88 self-introduction.
/// </summary>
public static class GalleryDatabase
{
    public const int SupportGroupCategory = 76;
    public const int SupportNameCategory = 77;
    public const int SupportTitleCategory = 78;
    public const int SupportDescriptionCategory = 88;

    public static bool TryReadSupportCards(SqliteConnection connection, out List<SupportCardRow> rows,
        out string error)
    {
        rows = new List<SupportCardRow>();
        error = null;
        if (connection == null || connection.State != ConnectionState.Open)
        {
            error = "An already-open master database connection is required.";
            return false;
        }

        try
        {
            using var command = connection.CreateCommand();
            // Scalar subqueries keep one row per support card even if text_data has duplicates.
            command.CommandText = @"
SELECT s.id, s.chara_id, s.rarity, s.command_type, s.support_card_type, s.skill_set_id,
       (SELECT text FROM text_data WHERE category = 76 AND [index] = s.id LIMIT 1),
       (SELECT text FROM text_data WHERE category = 77 AND [index] = s.id LIMIT 1),
       (SELECT text FROM text_data WHERE category = 78 AND [index] = s.id LIMIT 1),
       (SELECT text FROM text_data WHERE category = 88 AND [index] = s.id LIMIT 1)
FROM support_card_data s
ORDER BY s.id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new SupportCardRow
                {
                    Id = Int(reader, 0),
                    CharaId = Int(reader, 1),
                    Rarity = Int(reader, 2),
                    CommandType = Int(reader, 3),
                    SupportCardType = Int(reader, 4),
                    SkillSetId = Int(reader, 5),
                    Group = Text(reader, 6),
                    Name = Text(reader, 7),
                    Title = Text(reader, 8),
                    Description = Text(reader, 9)
                });
            }
            return true;
        }
        catch (Exception exception)
        {
            rows.Clear();
            error = "Could not read support cards: " + exception.Message;
            return false;
        }
    }

    public static bool TryReadStoryStills(SqliteConnection connection, out List<StoryStillRow> rows,
        out string error)
    {
        rows = new List<StoryStillRow>();
        error = null;
        if (connection == null || connection.State != ConnectionState.Open)
        {
            error = "An already-open master database connection is required.";
            return false;
        }

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, still_id, page_id, order_id FROM story_still " +
                "ORDER BY still_id, page_id, order_id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new StoryStillRow
                {
                    Id = Int(reader, 0),
                    StillId = Int(reader, 1),
                    PageId = Int(reader, 2),
                    OrderId = Int(reader, 3)
                });
            }
            return true;
        }
        catch (Exception exception)
        {
            rows.Clear();
            error = "Could not read story stills: " + exception.Message;
            return false;
        }
    }

    public static bool TryReadGachaBanners(SqliteConnection connection, out List<GachaBannerRow> rows,
        out string error)
    {
        rows = new List<GachaBannerRow>();
        error = null;
        if (connection == null || connection.State != ConnectionState.Open)
        {
            error = "An already-open master database connection is required.";
            return false;
        }

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, type, card_type, start_date, end_date FROM gacha_data " +
                "ORDER BY id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new GachaBannerRow
                {
                    Id = Int(reader, 0),
                    Type = Int(reader, 1),
                    CardType = Int(reader, 2),
                    StartDate = reader.IsDBNull(3) ? 0L : Convert.ToInt64(reader.GetValue(3)),
                    EndDate = reader.IsDBNull(4) ? 0L : Convert.ToInt64(reader.GetValue(4))
                });
            }
            return true;
        }
        catch (Exception exception)
        {
            rows.Clear();
            error = "Could not read gacha banners: " + exception.Message;
            return false;
        }
    }

    public static List<SupportCardRow> ReadSupportCards(SqliteConnection connection)
    {
        if (!TryReadSupportCards(connection, out var rows, out string error))
            throw new InvalidOperationException(error);
        return rows;
    }

    static int Int(IDataRecord reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));
    }

    static string Text(IDataRecord reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }
}
