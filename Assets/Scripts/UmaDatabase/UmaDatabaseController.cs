using System;
using System.Collections.Generic;
using Mono.Data.Sqlite;
using System.Data;
using System.IO;
using Debug = UnityEngine.Debug;

public class UmaDatabaseController
{
    private static UmaDatabaseController instance;

    /// <summary>
    /// Database Loader instance
    /// </summary>
    public static UmaDatabaseController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new UmaDatabaseController();
            }
            return instance;
        }
    }
    /// <summary> 3d/chara/body/ </summary>
    public static string BodyPath = "3d/chara/body/";
    /// <summary> 3d/chara/mini/body/ </summary>
    public static string MiniBodyPath = "3d/chara/mini/body/";
    /// <summary> 3d/chara/head/ </summary>
    public static string HeadPath = "3d/chara/head/";
    /// <summary> 3d/motion/ </summary>
    public static string MotionPath = "3d/motion/";
    /// <summary> 3d/chara/ </summary>
    public static string CharaPath = "3d/chara/";
    /// <summary> 3d/effect/ </summary>
    public static string EffectPath = "3d/effect/";
    /// <summary> outgame/dress/ </summary>
    public static string CostumePath = "outgame/dress/";

    public Dictionary<string, UmaDatabaseEntry> MetaEntries;
    public List<DataRow> CharaData;
    public List<DataRow> MobCharaData;
    public List<FaceTypeData> FaceTypeData;
    public List<DataRow> LiveData;
    public List<DataRow> DressData;


    //修改(载入通用服装ColorSet相关)
    public List<DataRow> CharaDressColor;


    /// <summary> Meta Database Connection </summary>
    public SqliteConnection metaDb;
    /// <summary> Master Database Connection </summary>
    private SqliteConnection masterDb;
    /// <summary> Loads the file database </summary>
    public UmaDatabaseController()
    {
        try
        {
            var dbKey = Config.Instance.DBKey;
            if (Config.Instance.Region == Region.Global)
            {
                dbKey = Config.Instance.GlobalDBKey;
            }
            if (Config.Instance.WorkMode == WorkMode.Standalone)
            {
                if (!File.Exists($@"{Config.Instance.MainPath}/meta_umaviewer")) throw new Exception();
                metaDb = new SqliteConnection($@"Data Source={Config.Instance.MainPath}/meta_umaviewer;");
                masterDb = new SqliteConnection($@"Data Source={Config.Instance.MainPath}/master/master_umaviewer.mdb;");
            }
            else
            {
                if (!File.Exists($@"{Config.Instance.MainPath}/meta")) throw new Exception();
                metaDb = CreateReadConnection($@"{Config.Instance.MainPath}/meta");
                masterDb = CreateReadConnection($@"{Config.Instance.MainPath}/master/master.mdb");
            }

            try
            {
                metaDb.Open();
                MetaEntries = ReadMeta(metaDb);
            }
            catch (Exception)
            {
                try
                {
                    var dbPath = $@"{Config.Instance.MainPath}/meta";
                    var key = GenFinalKey(dbKey);
                    MetaEntries = ReadMetaFromEncryptedDb(dbPath, key, 3);
                }
                catch (Exception)
                {
                    throw;
                }
            }


            masterDb.Open();
            CharaData = ReadCharaMaster(masterDb);
            MobCharaData = ReadMobCharaMaster(masterDb);
            FaceTypeData = ReadFaceTypeData(masterDb);
            LiveData = ReadAllLiveData(masterDb);
            DressData = ReadAllDressData(masterDb);


            //修改(载入通用服装ColorSet相关)
            CharaDressColor = ReadAllCharaDressColor(masterDb);


#if UNITY_STANDALONE_WIN
            if (!Config.Instance.RegionDetectionPassed)
            {
                SetDefaultGameRegion(masterDb);
            }
#endif
        }
        catch (Exception error)
        {
            LogStartupFailure(error);
            CloseAllConnection();
            var msg = $"Database not found at: {Config.Instance.MainPath}";
            if (Config.Instance.WorkMode == WorkMode.Standalone)
            {
                if (Config.Instance.Region == Region.Global)
                {
                    msg = "Only `Default` mode is supported for now. Please change Work Mode to Default in `Other` settings.";
                }
                else
                {
                    msg = "\nOnly `Default` mode is supported for now. Please change Work Mode to Default in `Other` settings.";
                }
            }
            else
            {
                msg += "\nPlease make sure the game client is installed and follow the instructions on GitHub.";
            }
            UmaViewerUI.Instance.ShowMessage(msg, UIMessageType.Error);
        }
    }



    //修改(载入通用服装ColorSet相关)
    static List<DataRow> ReadAllCharaDressColor(SqliteConnection conn)
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='chara_dress_color_set'";
            // ExecuteScalar finishes/disposes its reader before the next query. Leaving a
            // HasRows reader open pins a SHARED lock and can prevent another owner's commit.
            if (command.ExecuteScalar() == null) return new List<DataRow>();
        }
        return ReadMaster(conn, "SELECT * FROM chara_dress_color_set");
    }

    static Dictionary<string, UmaDatabaseEntry> ReadMeta(SqliteConnection conn)
    {
        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var schema = conn.CreateCommand())
        {
            schema.CommandText = "SELECT name FROM pragma_table_info('a')";
            using var reader = schema.ExecuteReader();
            while (reader.Read()) columns.Add(reader.GetString(0));
        }

        // Older manifests may omit either the bundle key (e) or the byte length (l).
        string key = columns.Contains("e") ? "COALESCE(e,0)" : "0";
        string length = columns.Contains("l") ? "COALESCE(l,0)" : "0";
        using var sqlite_cmd = conn.CreateCommand();
        sqlite_cmd.CommandText = $"SELECT m,n,h,d,{key},{length} FROM a WHERE d IS NOT NULL";
        using var sqlite_datareader = sqlite_cmd.ExecuteReader();
        Dictionary<string, UmaDatabaseEntry> meta = new Dictionary<string, UmaDatabaseEntry>();
        while (sqlite_datareader.Read())
        {
            UmaDatabaseEntry entry = null;
            try
            {
                var typestr = sqlite_datareader.GetString(0);
                if (Enum.TryParse<UmaFileType>(typestr, false, out var type))
                {
                    var name = sqlite_datareader.GetString(1);
                    var url = sqlite_datareader.GetString(2);
                    var prerequisites = sqlite_datareader.GetString(3);

                    if (string.IsNullOrEmpty(name))
                    {
                        throw new Exception($"Invalid entry name {name} or URL {url}");
                    }

                    entry = new UmaDatabaseEntry
                    {
                        Type = type,
                        Name = name,
                        Url = url,
                        Prerequisites = prerequisites,
                        Key = sqlite_datareader.GetInt64(4),
                        Size = sqlite_datareader.GetInt64(5)
                    };
                }
                else
                {
                    Debug.LogWarning($"Unrecognized EntryType Enum Value :{typestr}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error caught while reading Entry : \n {e}");
            }

            if (entry != null && !meta.ContainsKey(entry.Name))
            {

                meta.Add(entry.Name, entry);
            }
        }
        return meta;
    }

    // The installed game owns these databases. This viewer reads them; missing files
    // must fail rather than being created, and read handles must reject accidental writes.
    public static SqliteConnection CreateReadConnection(string path)
    {
        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = path, ReadOnly = true, FailIfMissing = true, Pooling = false,
            SyncMode = SynchronizationModes.Full, Enlist = false
        };
        // Installed Mono.Data.Sqlite2.0/file1.0.61 Open IL_046b..04b8 defaults to
        // PRAGMA journal_mode=Delete even on a readonly handle. "Default" skips that
        // write-lock request and preserves the owner's WAL/rollback mode. Its old typed
        // JournalMode enum lacks Default, so append the supported parser value instead.
        // Synchronous=Full skips Open's setter (IL_03cd..041a); Enlist=false prevents
        // an ambient TransactionScope from promoting this reader to BEGIN IMMEDIATE.
        return new SqliteConnection(settings.ConnectionString + ";Journal Mode=Default;");
    }

    // Each live owns this read-only handle independently of the database controller's lifetime.
    // Clone the configured source, including standalone mode, rather than inventing a master path.
    public SqliteConnection OpenLiveMasterReadConnection()
    {
        if (masterDb == null || masterDb.State != ConnectionState.Open)
            throw new InvalidOperationException("The configured live master database is not open.");
        var source = new SqliteConnectionStringBuilder(masterDb.ConnectionString);
        var connection = CreateReadConnection(source.DataSource);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    public static Dictionary<string, UmaDatabaseEntry> ReadMetaFromEncryptedDb(string dbPath, byte[] keyBytes, int cipherIndex = -1)
    {
        var meta = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        IntPtr db = IntPtr.Zero;

        try
        {
            db = Sqlite3MC.Open(dbPath, Sqlite3MC.SQLITE_OPEN_READONLY);

            if (cipherIndex >= 0)
            {
                try
                {
                    int cfgRc = Sqlite3MC.MC_Config(db, "cipher", cipherIndex);
                }
                catch (Exception e)
                {
                    Debug.LogError($"MC_Config thrown: {e}");
                }
            }

            int rcKey = Sqlite3MC.Key_SetBytes(db, keyBytes);
            if (rcKey != Sqlite3MC.SQLITE_OK)
            {
                string em = Sqlite3MC.GetErrMsg(db);
                throw new InvalidOperationException($"sqlite3_key returned rc={rcKey}, errmsg={em}");
            }

            if (!Sqlite3MC.ValidateReadable(db, out string validateErr))
            {
                Debug.LogError($"DB validation after key failed: {validateErr}");
                throw new InvalidOperationException("DB validation after key failed: " + validateErr);
            }

            string sql = "SELECT m,n,h,c,d,e,l FROM a";
            Sqlite3MC.ForEachRow(sql, db, (stmt) =>
            {
                try
                {
                    string m = Sqlite3MC.ColumnText(stmt, 0);
                    string n = Sqlite3MC.ColumnText(stmt, 1);
                    string h = Sqlite3MC.ColumnText(stmt, 2);
                    string c = Sqlite3MC.ColumnText(stmt, 3);
                    string d = Sqlite3MC.ColumnText(stmt, 4);
                    long e = Sqlite3MC.ColumnInt64(stmt, 5);
                    long l = Sqlite3MC.ColumnInt64(stmt, 6);

                    if (string.IsNullOrEmpty(m))
                    {
                        Debug.LogWarning("Skipping row: empty type string (m).");
                        return;
                    }

                    if (!Enum.TryParse<UmaFileType>(m, /*ignoreCase*/ false, out UmaFileType type))
                    {
                        Debug.LogWarning($"Unrecognized EntryType Enum Value :{m}");
                        return;
                    }

                    if (string.IsNullOrEmpty(n))
                    {
                        Debug.LogError($"Invalid entry name '{n}' or URL '{h}'. Skipping row.");
                        return;
                    }

                    var entry = new UmaDatabaseEntry
                    {
                        Type = type,
                        Name = n,
                        Url = h,
                        Checksum = c,
                        Prerequisites = d,
                        Key = e,
                        Size = l,
                    };

                    if (!meta.ContainsKey(entry.Name))
                    {
                        meta.Add(entry.Name, entry);
                    }
                }
                catch (Exception exRow)
                {
                    Debug.LogError("Error caught while reading row: " + exRow);
                }
            });
        }
        catch (Exception ex)
        {
            Debug.LogError("ReadMetaFromEncryptedDb failed: " + ex);
            throw;
        }
        finally
        {
            if (db != IntPtr.Zero)
            {
                try { Sqlite3MC.Close(db); }
                catch (Exception e) { Debug.LogError("Closing DB failed: " + e); }
            }
        }

        return meta;
    }

    static void SetDefaultGameRegion(SqliteConnection conn)
    {
        var str = ReadMaster(conn, "SELECT text FROM text_data LIMIT 1");
        //check if first character of the first text_data entry is in English
        bool isAscii = str[0][0].ToString()[0] < 128;
        Region detectedRegion = isAscii ? Region.Global : Region.Jp;

        if (Config.Instance.Region != detectedRegion)
        {
            if (detectedRegion == Region.Global)
                Popup.Create($"Different game region was detected. Current region is {Config.Instance.Region}.\nDo you want to change it? (It can be changed again in `Other` settings)", -1, 200,
                    "Set to Global (Steam)", () =>
                    {
                        Config.Instance.RegionDetectionPassed = true;
                        Config.Instance.Region = detectedRegion;
                        Config.Instance.UpdateConfig(false);
                        UmaViewerUI.Instance.OtherSettings.ApplySettings();
                        UmaViewerUI.Instance.StartCoroutine(UmaViewerUI.Instance.ApplyGraphicsSettings());
                    },
                    "Keep Japan (DMM)", () =>
                    {
                        Config.Instance.RegionDetectionPassed = true;
                        Config.Instance.UpdateConfig(false);
                    });
            else
            {
                Popup.Create($"Different game region was detected. Current region is {Config.Instance.Region}.\nDo you want to change it? (It can be changed again in `Other` settings)", -1, 200,
                    "Set to Japan (DMM)", () =>
                    {
                        Config.Instance.RegionDetectionPassed = true;
                        Config.Instance.Region = detectedRegion;
                        Config.Instance.UpdateConfig(false);
                        UmaViewerUI.Instance.OtherSettings.ApplySettings();
                        UmaViewerUI.Instance.StartCoroutine(UmaViewerUI.Instance.ApplyGraphicsSettings());
                    },
                    "Keep Global (Steam)", () =>
                    {
                        Config.Instance.RegionDetectionPassed = true;
                        Config.Instance.UpdateConfig(false);
                    });
            }
        }
    }

    static List<DataRow> ReadCharaMaster(SqliteConnection conn)
    {
        return ReadMaster(conn, "SELECT * FROM chara_data C,(SELECT D.'index' charaid,D.'text' charaname FROM text_data D WHERE id like 6) T WHERE C.id like T.charaid");
    }

    static List<DataRow> ReadMobCharaMaster(SqliteConnection conn)
    {
        return ReadMaster(conn, "SELECT * FROM mob_data M,(SELECT D.'index' charaid,D.'text' charaname FROM text_data D WHERE id like 59) T WHERE M.mob_id like T.charaid");
    }

    static List<DataRow> ReadMaster(SqliteConnection conn, string sql)
    {
        using var command = conn.CreateCommand();
        command.CommandText = sql;
        return ReadMaster(command);
    }

    static List<DataRow> ReadMaster(SqliteCommand command)
    {
        var rows = new List<DataRow>();
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        for (int i = 0; i < reader.FieldCount; i++)
            table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
        while (reader.Read())
        {
            var row = table.NewRow();
            for (int i = 0; i < reader.FieldCount; i++) row[i] = reader[i];
            rows.Add(row);
        }
        return rows;
    }

    // Raw master.mdb rows: retain missing dresses via LEFT JOIN; never filter through text_data/icons.
    const string LiveReferenceDressColumns = @"d.id AS resolved_dress_id, d.chara_id AS dress_chara_id,
        d.body_type, d.body_type_sub, d.body_setting, d.body_shape, d.use_gender, d.head_sub_id, d.color_num,
        d.tail_model_id AS dress_tail_model_id, d.tail_model_sub_id AS dress_tail_model_sub_id";

    public Gallop.Live.LiveModelDataSource ReadLiveModelDataSource(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
        => ReadLiveModelDataSource(masterDb, assets);

    public static Gallop.Live.LiveModelDataSource ReadLiveModelDataSource(SqliteConnection connection,
        IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        // Keep native table/query order and rows without UI names. Dress palette selection
        // is defined by master data, never the translated browser cache or current UI palette.
        return new Gallop.Live.LiveModelDataSource(ReadMaster(connection, "SELECT * FROM dress_data"),
            ReadMaster(connection, "SELECT * FROM chara_data"), assets,
            ReadMaster(connection, "SELECT * FROM mob_data"),
            ReadMaster(connection, "SELECT * FROM chara_dress_color_set"),
            ReadMaster(connection, "SELECT * FROM chara_dress_color_set_default"),
            ReadMaster(connection, "SELECT * FROM mob_hair_color_set"),
            ReadMaster(connection, "SELECT * FROM mob_dress_color_set"));
    }

    public Gallop.Live.LiveNativeVocalPolicy ReadLiveNativeVocalPolicy(int musicResourceId, long currentTimeStamp)
        => ReadLiveNativeVocalPolicy(masterDb, musicResourceId, currentTimeStamp);

    public static Gallop.Live.LiveNativeVocalPolicy ReadLiveNativeVocalPolicy(SqliteConnection connection,
        int musicResourceId, long currentTimeStamp)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        if (musicResourceId <= 0 || currentTimeStamp <= 0)
            throw new ArgumentOutOfRangeException(nameof(musicResourceId), "Native vocal eligibility requires a song and explicit timestamp.");
        using var live = connection.CreateCommand();
        live.CommandText = "SELECT music_id, song_chara_type FROM live_data WHERE music_id = @musicId";
        live.Parameters.AddWithValue("@musicId", musicResourceId);
        var rows = ReadMaster(live);
        if (rows.Count != 1) throw new InvalidOperationException("Native vocal policy requires one exact live_data row.");
        using var permissions = connection.CreateCommand();
        permissions.CommandText = "SELECT music_id, chara_id FROM live_permission_data WHERE music_id = @musicId";
        permissions.Parameters.AddWithValue("@musicId", musicResourceId);
        // IsExistSongData0x3DE9680/IsAvailableChara0x517B1A0 use these raw tables,
        // not UI text/icon visibility or whichever audio files happen to exist.
        return Gallop.Live.LiveNativeVocalPolicy.FromRows(rows[0], ReadMaster(permissions),
            ReadMaster(connection, "SELECT id, start_date FROM chara_data"), currentTimeStamp);
    }

    public List<DataRow> ReadLiveFixedMemberRows(int musicId) => ReadLiveFixedMemberRows(masterDb, musicId);

    public static List<DataRow> ReadLiveFixedMemberRows(SqliteConnection connection, int musicId)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        using var command = connection.CreateCommand();
        // October literal17123/ChangeLive0x3820F00: append returned rows, no ORDER BY order.
        command.CommandText = "SELECT * FROM live_fix_member_data WHERE music_id = @musicId";
        command.Parameters.AddWithValue("@musicId", musicId);
        return ReadMaster(command);
    }

    public List<DataRow> ReadLiveStoryMemberRows(int setId) => ReadLiveStoryMemberRows(masterDb, setId);

    public static List<DataRow> ReadLiveStoryMemberRows(SqliteConnection connection, int setId)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        using var command = connection.CreateCommand();
        // October literal17098/GetModelDataArray0x50F02E0: explicit set, packed in position order.
        command.CommandText = "SELECT * FROM story_live_position WHERE set_id = @setId ORDER BY position_id ASC";
        command.Parameters.AddWithValue("@setId", setId);
        return ReadMaster(command);
    }

    public List<DataRow> ReadLiveReferenceRosterRows(LiveReferenceRosterRequest request)
        => ReadLiveReferenceRosterRows(masterDb, request);

    public static List<DataRow> ReadLiveReferenceRosterRows(SqliteConnection connection, LiveReferenceRosterRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");

        if (request.Source == LiveReferenceRosterSource.Recommended)
        {
            using var command = connection.CreateCommand();
            command.CommandText = $@"SELECT f.*, {LiveReferenceDressColumns}
                FROM live_recommend_formation f LEFT JOIN dress_data d ON d.id = f.dress_id
                WHERE f.music_id = @musicId ORDER BY f.position_id";
            command.Parameters.AddWithValue("@musicId", request.MusicId);
            return ReadMaster(command);
        }
        if (request.Source == LiveReferenceRosterSource.Story)
            return ReadLiveStoryMemberRows(connection, request.StorySetId);
        if (request.Source != LiveReferenceRosterSource.CustomSnapshot && request.Source != LiveReferenceRosterSource.FreeChoice)
            throw new ArgumentException("An explicit roster source is required.", nameof(request));

        var rows = new List<DataRow>();
        foreach (var member in request.Snapshot)
        {
            if (member == null) throw new ArgumentException("A snapshot member is null.", nameof(request));
            using var command = connection.CreateCommand();
            command.CommandText = $@"SELECT f.*, {LiveReferenceDressColumns} FROM
                (SELECT @musicId AS music_id, @positionId AS position_id, @charaType AS chara_type,
                    @charaId AS chara_id, @dressId AS dress_id, @dressColor AS dress_color,
                    @secondDressId AS second_dress_id, @secondDressColor AS second_dress_color) f
                LEFT JOIN dress_data d ON d.id = f.dress_id";
            command.Parameters.AddWithValue("@musicId", request.MusicId);
            command.Parameters.AddWithValue("@positionId", member.PositionId);
            command.Parameters.AddWithValue("@charaType", member.CharaType);
            command.Parameters.AddWithValue("@charaId", member.CharaId);
            command.Parameters.AddWithValue("@dressId", member.DressId);
            command.Parameters.AddWithValue("@dressColor", member.DressColor);
            command.Parameters.AddWithValue("@secondDressId", member.SecondDressId);
            command.Parameters.AddWithValue("@secondDressColor", member.SecondDressColor);
            rows.AddRange(ReadMaster(command));
        }
        return rows;
    }

    public List<DataRow> ReadGachaReplayRows() => ReadGachaReplayRows(masterDb);

    public bool TryReadJukeboxMusic(out List<JukeboxMusic> music, out string error) =>
        JukeboxCatalog.TryRead(masterDb, out music, out error);

    public bool TryReadStoryCatalog(out List<StoryEntry> entries, out string error) =>
        StoryCatalog.TryRead(masterDb, out entries, out error);

    public static List<DataRow> ReadGachaReplayRows(SqliteConnection connection)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        // CreateGachaResultInfoList RVA 0x31FFB70 selects card_data.id/default_rarity, then
        // card_rarity_data(card_id, rarity). race_dress_id and chara_id are master fields, not ID arithmetic.
        // text_data category 4 is the full card name, category 5 the outfit/card title.
        // LEFT JOINs retain cards with missing metadata (an absent optional title never removes a card).
        return ReadMaster(connection, $@"SELECT c.id AS card_id, c.chara_id, c.default_rarity,
                r.id AS card_rarity_id, r.rarity AS resolved_rarity, r.race_dress_id AS dress_id,
                t.text AS card_name, title.text AS title_name, {LiveReferenceDressColumns}
            FROM card_data c
            LEFT JOIN card_rarity_data r ON r.card_id = c.id AND r.rarity = c.default_rarity
            LEFT JOIN dress_data d ON d.id = r.race_dress_id
            LEFT JOIN text_data t ON t.category = 4 AND t.'index' = c.id
            LEFT JOIN text_data title ON title.category = 5 AND title.'index' = c.id
            ORDER BY c.id, r.id");
    }

    public int ReadCutInCharaType(int charaId, int scene, int cut, int type)
    {
        using var command = masterDb.CreateCommand();
        command.CommandText = @"SELECT value FROM chara_type WHERE chara_id=@chara AND target_scene=@scene
            AND target_cut=@cut AND target_type=@type";
        command.Parameters.AddWithValue("@chara", charaId);
        command.Parameters.AddWithValue("@scene", scene);
        command.Parameters.AddWithValue("@cut", cut);
        command.Parameters.AddWithValue("@type", type);
        var rows = ReadMaster(command);
        if (rows.Count > 1) throw new InvalidOperationException("Ambiguous chara_type row.");
        // RaceSkillCutInHelper.GetVariationId 0x4710C80 returns1 for an absent master row.
        return rows.Count == 0 ? 1 : Convert.ToInt32(rows[0]["value"]);
    }

    public List<DataRow> ReadHomeStoryTriggers() => ReadHomeStoryTriggers(masterDb);

    public static List<DataRow> ReadHomeStoryTriggers(SqliteConnection connection)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        return ReadMaster(connection, "SELECT * FROM home_story_trigger ORDER BY id");
    }

    public List<DataRow> ReadLiveReferenceCharaData() => ReadLiveReferenceCharaData(masterDb);

    public static List<DataRow> ReadLiveReferenceCharaData(SqliteConnection connection)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        return ReadMaster(connection, "SELECT * FROM chara_data");
    }

    static List<FaceTypeData> ReadFaceTypeData(SqliteConnection conn)
    {
        List<FaceTypeData> data = new List<FaceTypeData>();
        using var sqlite_cmd = conn.CreateCommand();
        sqlite_cmd.CommandText = "SELECT * FROM face_type_data";
        using var sqlite_datareader = sqlite_cmd.ExecuteReader();
        while (sqlite_datareader.Read())
        {
            FaceTypeData entry = new FaceTypeData()
            {
                label = sqlite_datareader.GetString(0),
                eyebrow_l = sqlite_datareader.GetString(1),
                eyebrow_r = sqlite_datareader.GetString(2),
                eye_l = sqlite_datareader.GetString(3),
                eye_r = sqlite_datareader.GetString(4),
                mouth = sqlite_datareader.GetString(5),
                mouth_shape_type = sqlite_datareader.GetInt32(6),
                inverce_face_type = sqlite_datareader.GetString(7),
                set_face_group = sqlite_datareader.GetInt32(8),
            };
            data.Add(entry);
        }
        return data;
    }

    static List<DataRow> ReadAllLiveData(SqliteConnection conn)
    {
        return ReadMaster(conn, $"SELECT * FROM live_data L,(SELECT D.'index' songid,D.'text' songname FROM text_data D WHERE id like 16) T WHERE L.music_id like T.songid");
    }

    static List<DataRow> ReadAllDressData(SqliteConnection conn)
    {
        return ReadMaster(conn, $"SELECT * FROM dress_data C,(SELECT D.'index' dressid,D.'text' dressname FROM text_data D WHERE id like 14) T WHERE C.id like T.dressid");
    }

    // Native Live3dData.TryGetCharacterExpansionDressId (October RVA 0x4D893F0)
    // looks up raw dress_data by id, including dresses without a text_data/UI entry.
    public DataRow ReadLiveExpansionDressData(int dressId) => ReadLiveExpansionDressData(masterDb, dressId);

    public static DataRow ReadLiveExpansionDressData(SqliteConnection connection, int dressId)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM dress_data WHERE id = @id";
        command.Parameters.AddWithValue("@id", dressId);
        var rows = ReadMaster(command);
        if (rows.Count > 1) throw new InvalidOperationException("Ambiguous dress_data id " + dressId + ".");
        return rows.Count == 0 ? null : rows[0];
    }

    // Keep native chara_data entries (including id 1) that UI character filtering omits.
    public DataRow ReadCharaDataById(int charaId) => ReadCharaDataById(masterDb, charaId);

    public static DataRow ReadCharaDataById(SqliteConnection connection, int charaId)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("An already-open master database connection is required.");
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM chara_data WHERE id = @id";
        command.Parameters.AddWithValue("@id", charaId);
        var rows = ReadMaster(command);
        if (rows.Count > 1) throw new InvalidOperationException("Ambiguous chara_data id " + charaId + ".");
        return rows.Count == 0 ? null : rows[0];
    }

    public static DataRow ReadCharaData(CharaEntry chara)
    {
        if (chara.IsMob)
        {
            return instance.MobCharaData.Find(e => { return Convert.ToInt32(e["mob_id"]) == chara.Id; });
        }
        return instance.CharaData.Find(e => { return Convert.ToInt32(e["id"]) == chara.Id; });
    }

    public static DataRow ReadMobDressColor(string mobid)
    {
        var results = ReadMaster(instance.masterDb, $"SELECT * FROM mob_dress_color_set WHERE id LIKE {mobid}");

        return results.Count > 0 ? results[0] : null;
    }

    public static DataRow ReadMobHairColor(string colorid)
    {
        var results = ReadMaster(instance.masterDb, $"SELECT * FROM mob_hair_color_set WHERE id LIKE {colorid}");
        foreach (var data in results)
        {
            return data;
        }
        return null;
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    private static void LogStartupFailure(Exception error)
    {
        // Driver messages can contain paths or connection strings. Keep the location and code only.
        for (var e = error; e != null; e = e.InnerException)
            UnityEngine.Debug.LogError($"[Startup] Database failed: {e.GetType().FullName} (0x{e.HResult:X8})\n{e.StackTrace}");
    }

    public void CloseAllConnection()
    {
        masterDb?.Close();
        metaDb?.Close();
        masterDb?.Dispose();
        metaDb?.Dispose();
        SqliteConnection.ClearAllPools();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    public byte[] GenFinalKey(byte[] key)
    {
        var baseKey = Config.Instance.DBBaseKey;
        if (baseKey.Length < 13)
            throw new Exception("Invalid Base Key length");
        for (int i = 0; i < key.Length; i++)
        {
            key[i] = (byte)(key[i] ^ baseKey[i % 13]);
        }
        return key;
    }
}
