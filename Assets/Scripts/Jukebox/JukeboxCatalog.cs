using Mono.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

/// <summary>
/// Reads the jukebox catalog from master.mdb. Song titles are text_data category 16; the
/// row's "index" is the music_id. No game-authored UI values are stored here.
/// </summary>
public static class JukeboxCatalog
{
    const string SelectSql = @"SELECT j.music_id, j.sort, j.is_hidden, j.song_type, j.short_length,
            j.bgm_cue_name_short, j.bgm_cuesheet_name_short,
            j.bgm_cue_name_gamesize, j.bgm_cuesheet_name_gamesize,
            t.text AS title
        FROM jukebox_music_data j
        LEFT JOIN text_data t ON t.category = 16 AND t.""index"" = j.music_id
        ORDER BY j.sort, j.music_id";

    public static List<JukeboxMusic> Read(SqliteConnection connection)
    {
        if (TryRead(connection, out var music, out string error)) return music;
        Debug.LogWarning("[Jukebox] " + error);
        return new List<JukeboxMusic>();
    }

    public static bool TryRead(SqliteConnection connection, out List<JukeboxMusic> music, out string error)
    {
        music = new List<JukeboxMusic>();
        error = null;
        if (connection == null || connection.State != ConnectionState.Open)
        {
            error = "An already-open master database connection is required.";
            return false;
        }

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = SelectSql;
            using var reader = command.ExecuteReader();
            var seen = new HashSet<int>();
            while (reader.Read())
            {
                int musicId = Convert.ToInt32(reader["music_id"]);
                // A duplicated text_data row must not duplicate the song in the list.
                if (!seen.Add(musicId)) continue;
                music.Add(new JukeboxMusic
                {
                    MusicId = musicId,
                    Title = ReadString(reader, "title"),
                    Sort = ReadInt(reader, "sort"),
                    IsHidden = ReadInt(reader, "is_hidden") != 0,
                    SongType = ReadInt(reader, "song_type"),
                    ShortLengthMilliseconds = ReadInt(reader, "short_length"),
                    CueNameShort = ReadString(reader, "bgm_cue_name_short"),
                    CueSheetShort = ReadString(reader, "bgm_cuesheet_name_short"),
                    CueNameGameSize = ReadString(reader, "bgm_cue_name_gamesize"),
                    CueSheetGameSize = ReadString(reader, "bgm_cuesheet_name_gamesize")
                });
            }
            return true;
        }
        catch (Exception exception)
        {
            music.Clear();
            error = "Could not read jukebox_music_data: " + exception.Message;
            return false;
        }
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
