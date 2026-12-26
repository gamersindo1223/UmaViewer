using System;
using System.IO;
using System.Runtime.InteropServices;
using Mono.Data.Sqlite;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    // Only task-owned temporary databases. Never attempt a write against the installed game.
    public class NativeDatabaseReadOnlyTests
    {
        string directory, path;

        [DllImport("sqlite3mc_x64", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_db_readonly(IntPtr database, string name);

        [SetUp]
        public void Setup()
        {
            directory = Path.Combine(Path.GetTempPath(), "UmaReadOnlyTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "native fixture.sqlite");
            using (var writer = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ConnectionString))
            {
                writer.Open();
                using var command = writer.CreateCommand();
                command.CommandText = "CREATE TABLE sample(value INTEGER); INSERT INTO sample VALUES(7);";
                command.ExecuteNonQuery();
            }
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void InstalledConnectionReadsButRejectsWritesWithoutChangingBytes()
        {
            byte[] before = File.ReadAllBytes(path);
            using (var reader = UmaDatabaseController.CreateReadConnection(path))
            {
                var options = new SqliteConnectionStringBuilder(reader.ConnectionString);
                Assert.That(options.ReadOnly && options.FailIfMissing, Is.True);
                Assert.That(options.Pooling, Is.False);
                reader.Open();
                using var command = reader.CreateCommand();
                command.CommandText = "SELECT value FROM sample";
                Assert.That(Convert.ToInt32(command.ExecuteScalar()), Is.EqualTo(7));
                command.CommandText = "UPDATE sample SET value=8";
                var error = Assert.Throws<SqliteException>(() => command.ExecuteNonQuery());
                StringAssert.Contains("readonly", error.Message.ToLowerInvariant().Replace("read-only", "readonly"));
            }
            Assert.That(File.ReadAllBytes(path), Is.EqualTo(before));
        }

        [Test]
        public void InstalledConnectionDoesNotCreateMissingDatabase()
        {
            string missing = Path.Combine(directory, "missing.sqlite");
            using var reader = UmaDatabaseController.CreateReadConnection(missing);
            Assert.Throws<SqliteException>(() => reader.Open());
            Assert.That(File.Exists(missing), Is.False);
        }

        [Test]
        public void EncryptedReaderOpenFlagsRejectWritesAndDoNotCreateMissingFiles()
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
                Assert.Ignore("sqlite3mc_x64 is the Windows native reader.");
            byte[] before = File.ReadAllBytes(path);
            IntPtr reader = Sqlite3MC.Open(path, Sqlite3MC.SQLITE_OPEN_READONLY);
            try
            {
                Assert.That(sqlite3_db_readonly(reader, "main"), Is.EqualTo(1));
                Assert.That(Sqlite3MC.QuerySingleString(reader, "SELECT value FROM sample"), Is.EqualTo("7"));
                int result = Sqlite3MC.Exec(reader, "UPDATE sample SET value=8", out string error);
                Assert.That(result, Is.EqualTo(8), "SQLITE_READONLY, not a generic SQL failure.");
                Assert.That(error, Is.Not.Null.And.Not.Empty);
            }
            finally { Assert.That(Sqlite3MC.Close(reader), Is.EqualTo(Sqlite3MC.SQLITE_OK)); }
            Assert.That(File.ReadAllBytes(path), Is.EqualTo(before));
            string missing = Path.Combine(directory, "missing-encrypted.sqlite");
            for (int i = 0; i < 2; i++)
                Assert.Throws<InvalidOperationException>(() => Sqlite3MC.Open(missing, Sqlite3MC.SQLITE_OPEN_READONLY));
            Assert.That(File.Exists(missing), Is.False);
        }

        [Test]
        public void ExplicitWriterStillWorksForOwnedExports()
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
                Assert.Ignore("sqlite3mc_x64 is the Windows native reader.");
            string destination = Path.Combine(directory, "export.sqlite");
            IntPtr writer = Sqlite3MC.Open(destination);
            try
            {
                Assert.That(Sqlite3MC.Exec(writer, "CREATE TABLE exported(value INTEGER)", out _), Is.EqualTo(Sqlite3MC.SQLITE_OK));
                Assert.That(sqlite3_db_readonly(writer, "main"), Is.Zero);
            }
            finally { Sqlite3MC.Close(writer); }
            Assert.That(File.Exists(destination), Is.True);
        }

        // Unity's installed custom NUnit runner executes these fixtures sequentially;
        // its NUnit build does not contain NonParallelizableAttribute.
        [System.Runtime.InteropServices.DllImport("sqlite3", CallingConvention = System.Runtime.InteropServices.CallingConvention.Cdecl)]
        static extern int sqlite3_get_autocommit(IntPtr database);
        [System.Runtime.InteropServices.DllImport("sqlite3", CallingConvention = System.Runtime.InteropServices.CallingConvention.Cdecl)]
        static extern IntPtr sqlite3_next_stmt(IntPtr database, IntPtr statement);
        [System.Runtime.InteropServices.UnmanagedFunctionPointer(System.Runtime.InteropServices.CallingConvention.Cdecl)]
        delegate int Authorizer(IntPtr user, int action, IntPtr first, IntPtr second, IntPtr database, IntPtr trigger);
        [System.Runtime.InteropServices.DllImport("sqlite3", CallingConvention = System.Runtime.InteropServices.CallingConvention.Cdecl)]
        static extern int sqlite3_set_authorizer(IntPtr database, Authorizer authorizer, IntPtr user);

        static IntPtr NativeHandle(SqliteConnection connection)
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            object engine = typeof(SqliteConnection).GetField("_sql", flags).GetValue(connection);
            object handle = engine.GetType().GetField("_sql", flags).GetValue(engine);
            return (IntPtr)typeof(System.Runtime.InteropServices.CriticalHandle).GetField("handle", flags).GetValue(handle);
        }

        static object Scalar(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            return command.ExecuteScalar();
        }

        static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        SqliteConnection OpenWriter()
        {
            var settings = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false, DefaultTimeout = 0,
                SyncMode = SynchronizationModes.Full, Enlist = false };
            var writer = new SqliteConnection(settings.ConnectionString + ";Journal Mode=Default;");
            try { writer.Open(); return writer; }
            catch { writer.Dispose(); throw; }
        }

        SqliteConnection ReadWithoutWaiting()
        {
            var reader = UmaDatabaseController.CreateReadConnection(path);
            // Test-only bound for a lock held deliberately by this fixture. Production
            // retains the provider timeout; this is not a wait/retry-based repair.
            reader.ConnectionString += "Default Timeout=0;";
            return reader;
        }

        System.Collections.Generic.Dictionary<string, byte[]> SnapshotDatabaseFiles(bool includeSharedMemory = true)
        {
            var result = new System.Collections.Generic.Dictionary<string, byte[]>();
            foreach (string suffix in new[] { "", "-journal", "-wal", "-shm" })
            {
                if ((!includeSharedMemory && suffix == "-shm") || !File.Exists(path + suffix)) continue;
                using var file = new FileStream(path + suffix, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var bytes = new MemoryStream();
                file.CopyTo(bytes); result.Add(suffix, bytes.ToArray());
            }
            return result;
        }

        void AssertDatabaseFilesEqual(System.Collections.Generic.Dictionary<string, byte[]> before, bool includeSharedMemory = true)
        {
            var after = SnapshotDatabaseFiles(includeSharedMemory);
            Assert.That(after.Keys, Is.EquivalentTo(before.Keys), "A read must not create/delete database sidecars.");
            foreach (var pair in before) Assert.That(after[pair.Key], Is.EqualTo(pair.Value), "Changed database/sidecar " + pair.Key);
        }

        static object ReadPrivate(string method, SqliteConnection connection)
        {
            try
            {
                return typeof(UmaDatabaseController).GetMethod(method,
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, new object[] { connection });
            }
            catch (System.Reflection.TargetInvocationException error)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();
                throw;
            }
        }

        [Test]
        public void ReadOnlyOpenSkipsJournalAndSynchronousAssignmentsAndAmbientEnlistment()
        {
            var actions = new System.Collections.Generic.List<string>();
            using var reader = UmaDatabaseController.CreateReadConnection(path);
            var options = new SqliteConnectionStringBuilder(reader.ConnectionString);
            Assert.That(options.ReadOnly && options.FailIfMissing, Is.True);
            Assert.That(options.Enlist || options.Pooling, Is.False);
            Assert.That(options.SyncMode, Is.EqualTo(SynchronizationModes.Full));
            // Default is recognized by Open, but absent from the old typed JournalMode enum.
            StringAssert.Contains("Journal Mode=Default", reader.ConnectionString);
            Authorizer callback = (user, action, first, second, database, trigger) =>
            {
                actions.Add(action + ":" + Marshal.PtrToStringAnsi(first) + ":" + Marshal.PtrToStringAnsi(second));
                return 0;
            };
            reader.StateChange += (sender, state) =>
            {
                if (state.CurrentState == System.Data.ConnectionState.Open)
                    Assert.That(sqlite3_set_authorizer(NativeHandle(reader), callback, IntPtr.Zero), Is.Zero);
            };
            try
            {
                reader.Open();
                Assert.That(sqlite3_get_autocommit(NativeHandle(reader)), Is.EqualTo(1));
                Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(7));
                Assert.That(sqlite3_get_autocommit(NativeHandle(reader)), Is.EqualTo(1));
                Assert.That(actions.Exists(value => value.StartsWith("19:journal_mode:") || value.StartsWith("19:synchronous:")), Is.False);
                Assert.That(actions.Exists(value => value.StartsWith("22:BEGIN")), Is.False);
            }
            finally
            {
                if (reader.State == System.Data.ConnectionState.Open)
                    sqlite3_set_authorizer(NativeHandle(reader), null, IntPtr.Zero);
                GC.KeepAlive(callback);
            }
        }

        [TestCase("DELETE")]
        [TestCase("PERSIST")]
        [TestCase("WAL")]
        public void ReadOpenAndClosePreserveOwnerJournalModeAndAllDatabaseFiles(string mode)
        {
            using var writer = OpenWriter();
            Assert.That(Convert.ToString(Scalar(writer, "PRAGMA journal_mode=" + mode)), Is.EqualTo(mode.ToLowerInvariant()));
            Execute(writer, "UPDATE sample SET value=8");
            // Hold a real shared read at the latest committed WAL frame, so this test measures
            // reader open/close rather than creating a previously unused SHM read mark.
            Execute(writer, "BEGIN; SELECT value FROM sample");
            try
            {
                var before = SnapshotDatabaseFiles();
                using (var reader = ReadWithoutWaiting())
                {
                    reader.Open();
                    Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(8));
                    // PERSIST is connection-local; unlike WAL it is not inherited by a new handle.
                    // Preserve the owner's mode below rather than setting a mode on this reader.
                    Assert.That(Convert.ToString(Scalar(reader, "PRAGMA journal_mode")), Is.EqualTo(mode == "WAL" ? "wal" : "delete"));
                }
                AssertDatabaseFilesEqual(before);
                Assert.That(Convert.ToString(Scalar(writer, "PRAGMA journal_mode")), Is.EqualTo(mode.ToLowerInvariant()));
            }
            finally { Execute(writer, "ROLLBACK"); }
        }

        [Test]
        public void WalReaderCoexistsWithWriterAndSeesOnlyCommittedRowsIncludingRealMasterQueries()
        {
            using var writer = OpenWriter();
            Execute(writer, "CREATE TABLE live_fix_member_data(id INTEGER, music_id INTEGER); INSERT INTO live_fix_member_data VALUES(1,7331)");
            Assert.That(Scalar(writer, "PRAGMA journal_mode=WAL"), Is.EqualTo("wal"));
            Execute(writer, "UPDATE sample SET value=8");
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=9; INSERT INTO live_fix_member_data VALUES(2,7331)");
            try
            {
                using var reader = ReadWithoutWaiting();
                reader.Open();
                // A held WAL writer locks bytes in -shm on Windows. Never bypass those locks
                // for a filesystem snapshot; compare DB/WAL/journal here. Full SHM bytes are
                // checked during the separately controlled open/close shared-reader test.
                var before = SnapshotDatabaseFiles(false);
                Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(8));
                Assert.That(UmaDatabaseController.ReadLiveFixedMemberRows(reader, 7331).Count, Is.EqualTo(1));
                Assert.That(sqlite3_get_autocommit(NativeHandle(reader)), Is.EqualTo(1));
                Assert.That(sqlite3_next_stmt(NativeHandle(reader), IntPtr.Zero), Is.EqualTo(IntPtr.Zero));
                AssertDatabaseFilesEqual(before, false);
            }
            finally { Execute(writer, "COMMIT"); }
            using var committed = ReadWithoutWaiting();
            committed.Open();
            Assert.That(Convert.ToInt32(Scalar(committed, "SELECT value FROM sample")), Is.EqualTo(9));
            Assert.That(UmaDatabaseController.ReadLiveFixedMemberRows(committed, 7331).Count, Is.EqualTo(2));
        }

        [Test]
        public void RollbackReservedWriterDoesNotPreventAnOrdinaryRead()
        {
            using var writer = OpenWriter();
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=8");
            try
            {
                var before = SnapshotDatabaseFiles();
                using (var reader = ReadWithoutWaiting())
                {
                    reader.Open();
                    Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(7));
                }
                AssertDatabaseFilesEqual(before);
            }
            finally { Execute(writer, "ROLLBACK"); }
        }

        [Test]
        public void ExternalExclusiveLockRemainsOriginalBusyErrorAndReaderWorksAfterRelease()
        {
            using var writer = OpenWriter();
            Execute(writer, "CREATE TABLE live_fix_member_data(id INTEGER, music_id INTEGER); INSERT INTO live_fix_member_data VALUES(1,7331)");
            using var reader = ReadWithoutWaiting();
            reader.Open();
            Execute(writer, "BEGIN EXCLUSIVE; UPDATE sample SET value=8");
            try
            {
                var error = Assert.Throws<SqliteException>(() => UmaDatabaseController.ReadLiveFixedMemberRows(reader, 7331));
                Assert.That((int)error.ErrorCode, Is.EqualTo(5), "SQLITE_BUSY must not become an empty result or a random roster.");
                StringAssert.Contains("database is locked", error.Message);
                Assert.That(error.StackTrace, Is.Not.Null.And.Not.Empty);
            }
            finally { Execute(writer, "ROLLBACK"); }
            Assert.That(UmaDatabaseController.ReadLiveFixedMemberRows(reader, 7331).Count, Is.EqualTo(1));
        }

        [Test]
        public void AmbientTransactionScopeDoesNotPromoteReaderToImmediateWriteTransaction()
        {
            using var writer = OpenWriter();
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=8");
            try
            {
                using var scope = new System.Transactions.TransactionScope();
                using var reader = ReadWithoutWaiting();
                reader.Open();
                Assert.That(System.Transactions.Transaction.Current, Is.Not.Null);
                Assert.That(sqlite3_get_autocommit(NativeHandle(reader)), Is.EqualTo(1));
                Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(7));
                Assert.That(sqlite3_get_autocommit(NativeHandle(reader)), Is.EqualTo(1));
                scope.Complete();
            }
            finally { Execute(writer, "ROLLBACK"); }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DressColorSchemaCheckReleasesReaderBeforeReturning(bool hasTable)
        {
            using var writer = OpenWriter();
            if (hasTable) Execute(writer, "CREATE TABLE chara_dress_color_set(id INTEGER); INSERT INTO chara_dress_color_set VALUES(7)");
            using var reader = ReadWithoutWaiting();
            reader.Open();
            var rows = (System.Collections.Generic.List<System.Data.DataRow>)ReadPrivate("ReadAllCharaDressColor", reader);
            Assert.That(rows.Count, Is.EqualTo(hasTable ? 1 : 0));
            Assert.That(sqlite3_next_stmt(NativeHandle(reader), IntPtr.Zero), Is.EqualTo(IntPtr.Zero));
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=8; COMMIT");
            Assert.That(Convert.ToInt32(Scalar(reader, "SELECT value FROM sample")), Is.EqualTo(8));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void PlainMetadataSchemaAndRowsReleaseReaders(bool encryptionColumn, bool lengthColumn)
        {
            using var writer = OpenWriter();
            Execute(writer, "CREATE TABLE a(m TEXT,n TEXT,h TEXT,d TEXT" + (encryptionColumn ? ",e INTEGER" : "")
                + (lengthColumn ? ",l INTEGER" : "") + ");"
                + "INSERT INTO a VALUES('sound','fixture.awb','hash',''" + (encryptionColumn ? ",23" : "")
                + (lengthColumn ? ",4294967297" : "") + ");"
                + "INSERT INTO a(m,n,h,d) VALUES('sound','unknown.awb','hash2',''),('manifest','ignored','hash3',NULL)");
            using var reader = ReadWithoutWaiting();
            reader.Open();
            var rows = (System.Collections.Generic.Dictionary<string, UmaDatabaseEntry>)ReadPrivate("ReadMeta", reader);
            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows["fixture.awb"].Key, Is.EqualTo(encryptionColumn ? 23L : 0L));
            Assert.That(rows["fixture.awb"].Size, Is.EqualTo(lengthColumn ? 4294967297L : 0L));
            Assert.That(rows["unknown.awb"].Size, Is.Zero);
            Assert.That(sqlite3_next_stmt(NativeHandle(reader), IntPtr.Zero), Is.EqualTo(IntPtr.Zero));
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=8; COMMIT");
        }

        [Test]
        public void MalformedFaceRowAndMetadataQueryDisposeOnExceptions()
        {
            using var writer = OpenWriter();
            Execute(writer, "CREATE TABLE face_type_data(label TEXT); INSERT INTO face_type_data VALUES('missing fields'); CREATE TABLE a(m TEXT)");
            using var reader = ReadWithoutWaiting();
            reader.Open();
            Exception faceError = null;
            try { ReadPrivate("ReadFaceTypeData", reader); }
            catch (Exception error) { faceError = error; }
            Assert.That(faceError, Is.Not.Null, "Malformed row must remain a genuine failure.");
            Assert.That(sqlite3_next_stmt(NativeHandle(reader), IntPtr.Zero), Is.EqualTo(IntPtr.Zero));
            Assert.Throws<SqliteException>(() => ReadPrivate("ReadMeta", reader));
            Assert.That(sqlite3_next_stmt(NativeHandle(reader), IntPtr.Zero), Is.EqualTo(IntPtr.Zero));
            Execute(writer, "BEGIN IMMEDIATE; UPDATE sample SET value=8; COMMIT");
        }

        [Test]
        public void UiDatabaseFailureDetailKeepsOriginalCodeMessageAndStackWithoutExceptionDataSecrets()
        {
            using var writer = OpenWriter();
            using var reader = ReadWithoutWaiting();
            reader.Open();
            Execute(writer, "BEGIN EXCLUSIVE; UPDATE sample SET value=8");
            try
            {
                var error = Assert.Throws<SqliteException>(() => Scalar(reader, "SELECT value FROM sample"));
                const string secret = "synthetic-key-never-log-this";
                error.Data["connection"] = "Data Source=fixture;Password=" + secret;
                var formatter = typeof(UmaViewerUI).GetMethod("NativeRosterFailureDetail",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                string detail = (string)formatter.Invoke(null, new object[] { error });
                StringAssert.Contains(error.GetType().FullName, detail);
                StringAssert.Contains("SQLite 5", detail);
                StringAssert.Contains(error.Message, detail);
                StringAssert.Contains(error.StackTrace, detail);
                Assert.That(detail.Contains(secret) || detail.Contains("Password="), Is.False);
            }
            finally { Execute(writer, "ROLLBACK"); }
        }
    }
}
