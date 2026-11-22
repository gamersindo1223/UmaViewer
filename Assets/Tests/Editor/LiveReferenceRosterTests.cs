using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mono.Data.Sqlite;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveReferenceRosterTests
    {
        SqliteConnection database;
        List<CharaEntry> characters;
        Dictionary<string, UmaDatabaseEntry> assets;

        [SetUp]
        public void SetUp()
        {
            database = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            database.Open();
            using (var command = database.CreateCommand())
            {
                // Synthetic two-position fixture; dress 31/32 and dimensions match master.mdb music 1083.
                command.CommandText = @"
                    CREATE TABLE live_recommend_formation (id INTEGER, music_id INTEGER, position_id INTEGER,
                        chara_type INTEGER, chara_id INTEGER, dress_id INTEGER, dress_color INTEGER,
                        second_dress_id INTEGER, second_dress_color INTEGER);
                    CREATE TABLE dress_data (id INTEGER PRIMARY KEY, chara_id INTEGER, body_type INTEGER,
                        body_type_sub INTEGER, body_setting INTEGER, body_shape INTEGER, use_gender INTEGER,
                        head_sub_id INTEGER, tail_model_id INTEGER, tail_model_sub_id INTEGER, color_num INTEGER);
                    CREATE TABLE chara_data (id INTEGER PRIMARY KEY, sex INTEGER, height INTEGER, shape INTEGER, bust INTEGER, skin INTEGER, personal_dress INTEGER);
                    INSERT INTO dress_data VALUES (31,0,11,0,0,0,0,0,-1,0,0), (32,0,11,1,0,0,0,0,-1,0,0);
                    INSERT INTO chara_data VALUES (1077,1,2,0,3,1,0), (1014,1,2,0,3,1,0);
                    INSERT INTO live_recommend_formation VALUES (220,1083,2,1,1014,32,0,0,0), (219,1083,1,1,1077,31,0,0,0);
                    PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            characters = new List<CharaEntry>
            {
                new CharaEntry { Id = 1077, Name = "Fixture A" },
                new CharaEntry { Id = 1014, Name = "Fixture B" }
            };
            assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            AddAsset("3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_3");
            AddAsset("3d/chara/body/bdy0011_01/pfb_bdy0011_01_00_2_0_3");
            AddHead(1077, "00");
            AddHead(1014, "00");
        }

        [TearDown]
        public void TearDown() => database?.Dispose();

        [Test]
        public void RawQueriesWorkReadOnlyWithoutTextDataAndPreserveConnection()
        {
            var rows = Rows();
            Assert.That(rows.Select(r => Convert.ToInt32(r["position_id"])), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(rows.Select(r => Convert.ToInt32(r["dress_id"])), Is.EqualTo(new[] { 31, 32 }));
            Assert.That(Convert.ToInt32(rows[0]["body_type"]), Is.EqualTo(11));
            Assert.That(UmaDatabaseController.ReadLiveReferenceCharaData(database).Count, Is.EqualTo(2));
            Assert.That(database.State, Is.EqualTo(ConnectionState.Open));
            using var command = database.CreateCommand();
            command.CommandText = "PRAGMA query_only";
            Assert.That(Convert.ToInt32(command.ExecuteScalar()), Is.EqualTo(1));
        }

        [Test]
        public void MissingDressSurvivesLeftJoinAndInvalidatesWholeRoster()
        {
            using (var command = database.CreateCommand())
            {
                command.CommandText = "PRAGMA query_only=OFF; DELETE FROM dress_data WHERE id=32; PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            var rows = Rows();
            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[1].IsNull("resolved_dress_id"), Is.True);
            AssertFailure(Build(rows), "resolved_dress_id");
        }

        [Test]
        public void CommonDressesUseBodyTypeAndReturnOrderedOriginalCharacters()
        {
            var rows = Rows();
            rows.Reverse();
            var originalRows = rows.Select(r => r.ItemArray.ToArray()).ToArray();
            var charaRows = CharaRows();
            var result = LiveReferenceRoster.BuildRoster(Request(), rows, characters, charaRows, assets);
            Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Members.Select(m => m.Index), Is.EqualTo(new[] { 0, 1 }));
            Assert.That(result.Members.Select(m => m.OriginalDressId), Is.EqualTo(new[] { 31, 32 }));
            Assert.That(result.Members.Select(m => m.CostumeId), Is.EqualTo(new[] { "0011_00_00", "0011_01_00" }));
            Assert.That(result.Members.Select(m => m.HeadCostumeId), Is.EqualTo(new[] { "00", "00" }));
            Assert.That(result.Members[0].Character, Is.SameAs(characters[0]));
            Assert.That(result.Members[0].BodyAssetKey, Is.EqualTo("3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_3"));
            for (int i = 0; i < rows.Count; i++) Assert.That(rows[i].ItemArray, Is.EqualTo(originalRows[i]));
            Assert.That(assets.Count, Is.EqualTo(6));
            Assert.That(characters[0].Name, Is.EqualTo("Fixture A"));
        }

        [TestCase(0, 0, 1, "00")]
        [TestCase(1, 0, 1, "01")]
        [TestCase(1, 0, 2, "02")]
        [TestCase(0, 1, 1, "03")]
        [TestCase(1, 1, 1, "04")]
        [TestCase(1, 1, 2, "05")]
        public void CommonBodyPartsFollowNativeGenderAndShape(int useGender, int bodyShape, int sex, string expected)
        {
            var rows = Rows().Take(1).ToList();
            rows[0]["use_gender"] = useGender;
            rows[0]["body_shape"] = bodyShape;
            // Deliberately not the expected suffix: body_setting is not the body-parts ID.
            rows[0]["body_setting"] = 3;
            var charaRows = CharaRows();
            charaRows.Find(r => Convert.ToInt32(r["id"]) == 1077)["sex"] = sex;
            AddAsset($"3d/chara/body/bdy0011_00/pfb_bdy0011_00_{expected}_2_0_3");
            var result = LiveReferenceRoster.BuildRoster(Request(1), rows, characters, charaRows, assets);
            Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Members.Single().CostumeId, Is.EqualTo("0011_00_" + expected));
        }

        [Test]
        public void ExclusiveDressUsesCharacterAndBodySubtypeNotOriginalDressId()
        {
            var rows = Rows().Take(1).ToList();
            rows[0]["dress_id"] = rows[0]["resolved_dress_id"] = 107702;
            rows[0]["dress_chara_id"] = 1077;
            rows[0]["body_type"] = 100;
            rows[0]["body_type_sub"] = rows[0]["head_sub_id"] = 2;
            AddAsset("3d/chara/body/bdy1077_02/pfb_bdy1077_02");
            AddAsset("3d/chara/body/bdy1077_02/clothes/pfb_bdy1077_02_cloth00");
            AddAsset("3d/chara/body/bdy1077_02/clothes/pfb_bdy1077_02_bust_cloth00");
            AddHead(1077, "02");
            var result = Build(rows, 1);
            Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Members.Single().CostumeId, Is.EqualTo("02"));
            Assert.That(result.Members.Single().HeadCostumeId, Is.EqualTo("02"));
            rows[0]["dress_chara_id"] = 1014;
            AssertFailure(Build(rows, 1), "different character");
        }

        [TestCase(-1)]
        [TestCase(0)]
        public void NativeAbsentSecondDressSentinelPreservesExactSnapshot(int absent)
        {
            // Native fixed-member append0x3820F00 preserves dress_id2=-1; it means no
            // second dress, not a replacement outfit or a missing first-dress resource.
            var selected = new LiveReferenceRosterSnapshotMember(1, 1, 1077, 31, 0, absent, 0, 1077, 0);
            var request = LiveReferenceRosterRequest.CustomSnapshot(1083, 1, "native absent second dress", new[] { selected });
            var rows = UmaDatabaseController.ReadLiveReferenceRosterRows(database, request);
            var result = LiveReferenceRoster.BuildRoster(request, rows, characters, CharaRows(), assets);
            Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Request.Snapshot[0].SecondDressId, Is.EqualTo(absent));
            Assert.That(Convert.ToInt32(rows[0]["second_dress_id"]), Is.EqualTo(absent));
            Assert.That(result.Members.Single().OriginalDressId, Is.EqualTo(31));
        }

        [TestCase("chara_type", 2, "chara_type")]
        [TestCase("dress_color", 1, "dress_color")]
        [TestCase("second_dress_id", 31, "second_dress_id")]
        [TestCase("second_dress_color", 1, "second_dress_color")]
        [TestCase("head_sub_id", -1, "head_sub_id")]
        [TestCase("body_setting", 2, "body_setting")]
        [TestCase("body_setting", 4, "body_setting")]
        [TestCase("body_shape", 2, "body_shape")]
        [TestCase("dress_tail_model_id", 1002, "tail")]
        [TestCase("dress_tail_model_sub_id", -1, "tail")]
        [TestCase("dress_chara_id", 1077, "personal common-body")]
        [TestCase("music_id", 1001, "music_id")]
        public void UnsupportedOrMismatchedMetadataNeverProducesPartialRoster(string column, int value, string error)
        {
            var rows = Rows();
            rows[1][column] = value;
            AssertFailure(Build(rows), error);
        }

        [Test]
        public void ExactBodyIsRequiredDespiteWrongDressPrefixAndUniformAssets()
        {
            assets.Remove("3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_3");
            AddAsset("3d/chara/body/bdy0031_00/pfb_bdy0031_00_00_2_0_3");
            AddAsset("3d/chara/body/bdy0002_00/pfb_bdy0002_00_00_2_0_3");
            AssertFailure(Build(Rows()), "bdy0011_00/pfb_bdy0011_00_00_2_0_3");
        }

        [Test]
        public void ExactEntryNameAndTypeAreRequired()
        {
            const string key = "3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_3";
            assets[key].Name = key + "_other";
            AssertFailure(Build(Rows()), "Missing exact AbList asset");
            assets[key].Name = key;
            assets[key].Type = UmaFileType.sound;
            AssertFailure(Build(Rows()), "Missing exact AbList asset");
            assets[key] = null;
            AssertFailure(Build(Rows()), "Missing exact AbList asset");
        }

        [Test]
        public void AlternateHeadCannotSilentlyFallBackToDefault()
        {
            var rows = Rows();
            rows[0]["head_sub_id"] = 10;
            AssertFailure(Build(rows), "chr1077_10/pfb_chr1077_10");
            AddHead(1077, "10");
            Assert.That(Build(rows).Members[0].HeadCostumeId, Is.EqualTo("10"));
        }

        [Test]
        public void MissingHeadClothAndConditionalBustClothAreRejected()
        {
            assets.Remove("3d/chara/head/chr1077_00/clothes/pfb_chr1077_00_cloth00");
            AssertFailure(Build(Rows()), "chr1077_00_cloth00");
            AddHead(1077, "00");
            AddAsset("3d/chara/body/bdy0011_00/clothes/pfb_bdy0011_00_cloth00");
            AssertFailure(Build(Rows()), "bdy0011_00_bust3_cloth00");
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(3)]
        public void InvalidDuplicateOrNoncontiguousPositionsAreRejected(int secondPosition)
        {
            var rows = Rows();
            rows[1]["position_id"] = secondPosition;
            AssertFailure(Build(rows), "position");
        }

        [Test]
        public void MissingMembersAreNotRepeatedAndNoRecommendationIsNotSubstituted()
        {
            AssertFailure(Build(Rows().Take(1).ToList()), "Expected 2 members");
            var request = LiveReferenceRosterRequest.Recommended(9999, 2);
            var rows = UmaDatabaseController.ReadLiveReferenceRosterRows(database, request);
            Assert.That(rows, Is.Empty);
            AssertFailure(LiveReferenceRoster.BuildRoster(request, rows, characters, CharaRows(), assets), "received 0");
        }

        [Test]
        public void MissingDuplicateOrMobCharactersAreNotSubstituted()
        {
            characters[1].IsMob = true;
            AssertFailure(Build(Rows()), "1014");
            characters[1].IsMob = false;
            characters.Add(new CharaEntry { Id = 1014, Name = "Duplicate" });
            AssertFailure(Build(Rows()), "1014");
        }

        [Test]
        public void MissingOrDuplicateRawCharacterDataFails()
        {
            var charaRows = CharaRows();
            charaRows.RemoveAll(r => Convert.ToInt32(r["id"]) == 1014);
            AssertFailure(LiveReferenceRoster.BuildRoster(Request(), Rows(), characters, charaRows, assets), "chara_data");
            charaRows = CharaRows();
            charaRows.Add(charaRows[0]);
            AssertFailure(LiveReferenceRoster.BuildRoster(Request(), Rows(), characters, charaRows, assets), "chara_data");
        }

        [Test]
        public void MissingColumnsAndNullInputsReturnErrors()
        {
            var rows = Rows();
            rows[0].Table.Columns.Remove("body_type");
            AssertFailure(Build(rows), "body_type");
            AssertFailure(LiveReferenceRoster.BuildRoster(null, null, null, null, null), "explicit");
        }

        [Test]
        public void CustomSnapshotKeepsItsOwnCastDressAndExplicitHead()
        {
            var selection = new LiveReferenceRosterSnapshotMember(1, 1, 1014, 31, 0, 0, 0, 1014, 10);
            var source = new List<LiveReferenceRosterSnapshotMember> { selection };
            var request = LiveReferenceRosterRequest.CustomSnapshot(1083, 1, "official fixture capture", source);
            source.Clear();
            AddHead(1014, "10");
            var rows = UmaDatabaseController.ReadLiveReferenceRosterRows(database, request);
            var result = LiveReferenceRoster.BuildRoster(request, rows, characters, CharaRows(), assets);
            Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Request.Source, Is.EqualTo(LiveReferenceRosterSource.CustomSnapshot));
            Assert.That(result.Request.SnapshotName, Is.EqualTo("official fixture capture"));
            Assert.That(result.Members.Single().Character.Id, Is.EqualTo(1014));
            Assert.That(result.Members.Single().OriginalDressId, Is.EqualTo(31));
            Assert.That(result.Members.Single().HeadCostumeId, Is.EqualTo("10"));
            AssertFailure(LiveReferenceRoster.BuildRoster(request, Rows().Take(1).ToList(), characters, CharaRows(), assets), "custom snapshot");
        }

        [TestCase(1077, -1, "alternate head")]
        [TestCase(1014, 0, "cross-character head")]
        public void CustomSnapshotRejectsUnknownOrCrossCharacterHeads(int headChara, int headSub, string message)
        {
            var request = LiveReferenceRosterRequest.CustomSnapshot(1083, 1, "fixture", new[]
            {
                new LiveReferenceRosterSnapshotMember(1, 1, 1077, 31, 0, 0, 0, headChara, headSub)
            });
            var rows = UmaDatabaseController.ReadLiveReferenceRosterRows(database, request);
            AssertFailure(LiveReferenceRoster.BuildRoster(request, rows, characters, CharaRows(), assets), message);
        }

        [Test]
        public void CustomSnapshotRequiresIdentityAndNeverFallsBackWhenEmpty()
        {
            var request = LiveReferenceRosterRequest.CustomSnapshot(1083, 2, "", Array.Empty<LiveReferenceRosterSnapshotMember>());
            var rows = UmaDatabaseController.ReadLiveReferenceRosterRows(database, request);
            Assert.That(rows, Is.Empty);
            AssertFailure(LiveReferenceRoster.BuildRoster(request, rows, characters, CharaRows(), assets), "reference name");
        }

        [Test]
        public void QueriesDoNotOpenOrInitializeAConnection()
        {
            using var closed = new SqliteConnection("Data Source=:memory:");
            Assert.Throws<InvalidOperationException>(() => UmaDatabaseController.ReadLiveReferenceRosterRows(closed, Request()));
            Assert.Throws<InvalidOperationException>(() => UmaDatabaseController.ReadLiveReferenceCharaData(closed));
            Assert.That(closed.State, Is.EqualTo(ConnectionState.Closed));
        }

        static LiveReferenceRosterRequest Request(int count = 2) => LiveReferenceRosterRequest.Recommended(1083, count);
        List<DataRow> Rows() => UmaDatabaseController.ReadLiveReferenceRosterRows(database, Request());
        List<DataRow> CharaRows() => UmaDatabaseController.ReadLiveReferenceCharaData(database);
        LiveReferenceRosterResult Build(List<DataRow> rows, int count = 2)
            => LiveReferenceRoster.BuildRoster(Request(count), rows, characters, CharaRows(), assets);

        void AddAsset(string key) => assets[key] = new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt };
        void AddHead(int chara, string sub)
        {
            AddAsset($"3d/chara/head/chr{chara}_{sub}/pfb_chr{chara}_{sub}");
            AddAsset($"3d/chara/head/chr{chara}_{sub}/clothes/pfb_chr{chara}_{sub}_cloth00");
        }
        static void AssertFailure(LiveReferenceRosterResult result, string message)
        {
            Assert.That(result.Success, Is.False);
            Assert.That(result.Members, Is.Empty, "Invalid requests must not expose a partial loadable roster.");
            Assert.That(string.Join("; ", result.Errors), Does.Contain(message));
        }
    }
}
