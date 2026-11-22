using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Mono.Data.Sqlite;

namespace Gallop.Live
{
    public sealed class LiveNativeSavedQuality
    {
        public LiveNativeGameQuality GameQuality { get; }
        public bool EnableLive4K { get; }
        public bool HasSavedGameQuality { get; }
        public bool HasSavedEnableLive4K { get; }
        public bool LiveStartOrientationLandscape { get; }
        public bool HasSavedLiveStartOrientation { get; }
        public string SourcePath { get; }
        public string SourceSha256 { get; }
        public DateTime SourceLastWriteUtc { get; }
        public long SourceLength { get; }

        internal LiveNativeSavedQuality(LiveNativeGameQuality quality, bool enable4K, bool savedQuality, bool saved4K,
            string sourcePath, string sourceSha256, DateTime sourceLastWriteUtc, long sourceLength,
            bool liveStartOrientationLandscape = true, bool savedLiveStartOrientation = false)
        {
            GameQuality = quality; EnableLive4K = enable4K;
            HasSavedGameQuality = savedQuality; HasSavedEnableLive4K = saved4K;
            LiveStartOrientationLandscape = liveStartOrientationLandscape; HasSavedLiveStartOrientation = savedLiveStartOrientation;
            SourcePath = sourcePath; SourceSha256 = sourceSha256;
            SourceLastWriteUtc = sourceLastWriteUtc; SourceLength = sourceLength;
        }
    }

    /// <summary>
    /// Read just the installed game's graphics preferences. Never loads proprietary native
    /// code, imports game assemblies, modifies settings, creates a DB, or recovers a journal.
    /// Uses the project's existing read-only SQLite connection, not a second storage engine.
    /// </summary>
    public static class LiveNativeQualitySettingsReader
    {
        const string GameQualityKey = "GAME_QUALITY"; // SaveDataKey, dump.cs122128.
        const string Enable4KKey = "IS_ENABLE_LIVE_4K"; // SaveDataKey, dump.cs122220.
        // An innocuous graphics-only encoding witness when both preferences were never saved.
        const string OrientationWitnessKey = "LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE";
        const int MaximumOptionBytes = 64; // Reader safety bound, not an authored quality value.
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        // SQLiteSaveLoadHelper.CalculateEncodeDecode0x10EFBC0: UTF8 byte XOR key[i%44].
        // .cctor0x578C420 allocates44-byte key/value arrays using InitializeArray.
        // Exact <PrivateImplementationDetails> field defaults (TDI31539):
        // KEY D40B8F22F54CC71661F68D5546B35394B9981EC49DAA1817F53FCF24FB110E22,
        // token0402BF9A/field180121, metadata offset0x19357A0.
        // VALUE27616FFD85230184D0B800D0D6AF8E3E68F339CDA78E151CDC62401628F4D0CD,
        // token0402BE51/field179792, metadata offset0x1873960.
        // Independent installed oracle: OrientationWitnessKey -> blob2f5a43b67a71d2d24066186c6f3ee748
        // 1fa64838a2dde5e36d2e08f704a676189dcf1c760c8315f3315780, value43295f2d -> True.
        // Scanning ALL77640 metadata defaults (including larger prefixes) uniquely identifies
        // both fields; no assumption that InitializeArray verifies source-array size.
        // These are codec constants, not copied user preferences; no dump paths are used at runtime.
        static readonly byte[] KeyMask =
        {
            0x63,0x13,0x15,0xf3,0x25,0x22,0x86,0x93,0x12,0x32,0x47,0x3f,0x2a,0x6a,0xb3,0x01,
            0x51,0xe1,0x17,0x71,0xf1,0x82,0xaa,0xb1,0x24,0x6b,0x46,0xa3,0x45,0xf2,0x3f,0x57,
            0xd3,0x90,0x50,0x37,0x42,0xc7,0x46,0xb0,0x70,0x07,0xc5,0x22
        };
        static readonly byte[] ValueMask =
        {
            0x17,0x5b,0x2a,0x48,0x18,0xd3,0xe2,0x9f,0xcc,0xea,0x2b,0x35,0x51,0x27,0x85,0x33,
            0xdc,0x11,0xba,0x6d,0x61,0x09,0xf2,0x42,0x87,0x56,0xf9,0x0d,0xbb,0x14,0x1a,0xb9,
            0x36,0x81,0xfe,0x49,0x26,0xda,0x64,0x97,0x32,0x58,0xbf,0xcd
        };

        public static LiveNativeSavedQuality ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentException("Supply the installed Persistent directory.", nameof(persistentPath));
            // SaveDataManager.get_DirectoryName0x52086D0 literal 'd'; APP_DATA_SAVE_NAME
            // dump.cs129877 'SaveData.db'. Not a guessed asset index or a viewer Config key.
            return ReadDatabase(Path.Combine(Path.GetFullPath(persistentPath), "d", "SaveData.db"));
        }

        /// <summary>
        /// Also accepts an explicitly located database (e.g. a caller-owned offline snapshot).
        /// Sidecars/busy/changed/corrupt/unknown-encoding sources require an explicit context;
        /// there is deliberately no fallback to NativeDefault on IO/SQL/format failure.
        /// </summary>
        public static LiveNativeSavedQuality ReadDatabase(string databasePath)
        {
            if (string.IsNullOrWhiteSpace(databasePath)) throw new ArgumentException("Supply a native settings database.", nameof(databasePath));
            string path = Path.GetFullPath(databasePath);
            RequireNoSidecars(path);
            Receipt before = Receipt.Read(path);
            byte[] qualityBytes = null, enable4KBytes = null, orientationBytes = null;
            try
            {
                using (SqliteConnection connection = UmaDatabaseController.CreateReadConnection(path))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandTimeout = 1;
                        command.CommandText = "PRAGMA query_only=ON";
                        command.ExecuteNonQuery();
                        command.CommandText = "PRAGMA query_only";
                        if (Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) != 1)
                            throw new InvalidDataException("Native settings connection is not query-only.");
                    }
                    ValidateTable(connection);
                    qualityBytes = ReadOption(connection, GameQualityKey);
                    enable4KBytes = ReadOption(connection, Enable4KKey);
                    orientationBytes = ReadOption(connection, OrientationWitnessKey);
                    if (qualityBytes == null && enable4KBytes == null && orientationBytes == null)
                    {
                        // An empty native table has no saved overrides. A populated table
                        // with no recognized graphics key cannot establish this codec version.
                        using (var command = connection.CreateCommand())
                        {
                            command.CommandTimeout = 1;
                            command.CommandText = "SELECT EXISTS(SELECT 1 FROM AppSetting LIMIT 1)";
                            if (Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) != 0)
                                throw new NotSupportedException("No recognized native graphics encoding witness; supply an explicit live quality context.");
                        }
                    }
                }
            }
            finally
            {
                RequireNoSidecars(path);
                if (!before.SameAs(Receipt.Read(path)))
                    throw new IOException("Native graphics settings changed during the read; supply a stable snapshot or explicit context.");
            }
            var quality = qualityBytes == null ? LiveNativeQualityContext.NativeDefaultGameQuality : ParseQuality(qualityBytes);
            bool enable4K = enable4KBytes == null ? LiveNativeQualityContext.NativeDefaultEnableLive4K : ParseBoolean(enable4KBytes, Enable4KKey);
            // StaticVariableDefine.cctor0x57726B3..6D4 defaults this preference to true.
            // LiveView.GetChangeViewOrientation0x37EF9F0 consumes it before changing Screen.
            bool landscape = orientationBytes == null ? LiveNativeQualityContext.NativeDefaultLiveStartOrientationLandscape
                : ParseBoolean(orientationBytes, OrientationWitnessKey);
            return new LiveNativeSavedQuality(quality, enable4K, qualityBytes != null, enable4KBytes != null,
                path, before.Hash, before.LastWriteUtc, before.Length, landscape, orientationBytes != null);
        }

        public static bool TryReadInstalled(string persistentPath, out LiveNativeSavedQuality settings, out string contextRequiredReason)
        {
            try { settings = ReadInstalled(persistentPath); contextRequiredReason = null; return true; }
            catch (Exception error) when (error is IOException || error is InvalidDataException || error is UnauthorizedAccessException
                || error is SqliteException || error is NotSupportedException || error is ArgumentException
                || error is InvalidOperationException || error is System.Security.SecurityException)
            {
                settings = null;
                contextRequiredReason = "Explicit live native quality context required: " + error.Message;
                return false;
            }
        }

        static void ValidateTable(SqliteConnection connection)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandTimeout = 1;
                command.CommandText = "PRAGMA table_info('AppSetting')";
                using (var reader = command.ExecuteReader())
                {
                    int fields = 0;
                    bool key = false, value = false;
                    while (reader.Read())
                    {
                        fields++;
                        string name = reader.GetString(1), type = reader.GetString(2);
                        if (name == "save_key" && string.Equals(type, "BLOB", StringComparison.OrdinalIgnoreCase)
                            && reader.GetInt32(5) == 1) key = true;
                        if (name == "save_value" && string.Equals(type, "BLOB", StringComparison.OrdinalIgnoreCase)) value = true;
                    }
                    if (!key || !value || fields != 2)
                        throw new InvalidDataException("Unsupported native AppSetting schema; supply an explicit live quality context.");
                }
            }
        }
        static byte[] ReadOption(SqliteConnection connection, string key)
        {
            byte[] encodedKey = Utf8.GetBytes(key);
            Xor(encodedKey, KeyMask);
            using (var command = connection.CreateCommand())
            {
                command.CommandTimeout = 1;
                // Limit allocation in SQLite as well as after reading. No unrelated values
                // leave the DB; the equality predicate uses its native primary-key index.
                command.CommandText = "SELECT typeof(save_value), length(save_value), CASE WHEN length(save_value)<=@maximum THEN save_value END FROM AppSetting WHERE save_key=@key LIMIT 2";
                command.Parameters.Add(new SqliteParameter("@key", DbType.Binary) { Value = encodedKey });
                command.Parameters.Add(new SqliteParameter("@maximum", DbType.Int32) { Value = MaximumOptionBytes });
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    if (reader.GetString(0) != "blob" || reader.IsDBNull(1)) throw new InvalidDataException("Invalid native graphics value storage for " + key);
                    long length = reader.GetInt64(1);
                    if (length < 1 || length > MaximumOptionBytes || reader.IsDBNull(2)) throw new InvalidDataException("Invalid native graphics value length for " + key);
                    var bytes = reader.GetValue(2) as byte[];
                    if (bytes == null || bytes.Length != length || reader.Read()) throw new InvalidDataException("Ambiguous native graphics option " + key);
                    return bytes;
                }
            }
        }
        static string Decode(byte[] bytes)
        {
            // Input is private storage, never shared/caller-owned; retain no account values.
            Xor(bytes, ValueMask);
            try { return Utf8.GetString(bytes); }
            catch (DecoderFallbackException error) { throw new InvalidDataException("Unsupported native graphics value encoding.", error); }
        }
        static LiveNativeGameQuality ParseQuality(byte[] bytes)
        {
            // SQLiteSaveLoadHelper.Load0x10F09F0 dispatches Int32.Parse at0x10F191B.
            if (!int.TryParse(Decode(bytes), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                || value < 0 || value > 3) throw new InvalidDataException("Invalid native GAME_QUALITY value.");
            return (LiveNativeGameQuality)value;
        }
        static bool ParseBoolean(byte[] bytes, string key)
        {
            // Same loader calls Boolean.Parse at0x10F184D ("True"/"False", not numeric1/0).
            if (!bool.TryParse(Decode(bytes), out bool value)) throw new InvalidDataException("Invalid native boolean graphics option " + key);
            return value;
        }
        static void Xor(byte[] bytes, byte[] mask)
        {
            for (int i = 0; i < bytes.Length; i++) bytes[i] ^= mask[i % mask.Length];
        }
        static void RequireNoSidecars(string path)
        {
            if (File.Exists(path + "-wal") || File.Exists(path + "-shm") || File.Exists(path + "-journal"))
                throw new IOException("Native settings has an active SQLite sidecar; supply a stable snapshot or explicit live quality context.");
        }
        readonly struct Receipt
        {
            public readonly long Length;
            public readonly DateTime LastWriteUtc;
            public readonly string Hash;
            Receipt(long length, DateTime lastWriteUtc, string hash) { Length = length; LastWriteUtc = lastWriteUtc; Hash = hash; }
            public bool SameAs(Receipt other) => Length == other.Length && LastWriteUtc == other.LastWriteUtc && Hash == other.Hash;
            public static Receipt Read(string path)
            {
                var info = new FileInfo(path);
                if (!info.Exists) throw new FileNotFoundException("Installed native settings unavailable; select an explicit live quality context.", path);
                long length = info.Length; DateTime write = info.LastWriteTimeUtc;
                string hash;
                using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sha = SHA256.Create())
                    hash = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
                info.Refresh();
                if (!info.Exists || info.Length != length || info.LastWriteTimeUtc != write)
                    throw new IOException("Native settings changed while fingerprinting.");
                return new Receipt(length, write, hash);
            }
        }
    }
}
