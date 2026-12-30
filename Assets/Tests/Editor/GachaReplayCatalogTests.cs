using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using Mono.Data.Sqlite;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaReplayCatalogTests
    {
        const string SSR = "cutt/cutin/skill/crd900123_001/crd900123_001";
        const string CommonBody = "3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_3";
        SqliteConnection database;
        Config previousConfig;
        Dictionary<string, UmaDatabaseEntry> assets;
        List<CharaEntry> characters;
        List<string> probes;

        [SetUp]
        public void SetUp()
        {
            // Do not run Config's constructor: it reads/writes configuration and invokes viewer UI.
            previousConfig = Config.Instance;
            Config.Instance = (Config)FormatterServices.GetUninitializedObject(typeof(Config));
            Config.Instance.MainPath = "SyntheticCache";
            Config.Instance.DownloadMissingResources = true;
            probes = new List<string>();
            database = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            database.Open();
            using (var command = database.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE card_data (id INTEGER PRIMARY KEY, chara_id INTEGER, default_rarity INTEGER);
                    CREATE TABLE card_rarity_data (id INTEGER PRIMARY KEY, card_id INTEGER, rarity INTEGER, race_dress_id INTEGER);
                    CREATE TABLE text_data (id INTEGER, category INTEGER, 'index' INTEGER, text TEXT, PRIMARY KEY(category, 'index'));
                    CREATE TABLE dress_data (id INTEGER PRIMARY KEY, chara_id INTEGER, body_type INTEGER,
                        body_type_sub INTEGER, body_setting INTEGER, body_shape INTEGER, use_gender INTEGER,
                        head_sub_id INTEGER, tail_model_id INTEGER, tail_model_sub_id INTEGER, color_num INTEGER);
                    CREATE TABLE chara_data (id INTEGER PRIMARY KEY, sex INTEGER, height INTEGER, shape INTEGER, bust INTEGER);
                    INSERT INTO card_data VALUES (900123,1001,3), (120045,1077,1);
                    INSERT INTO card_rarity_data VALUES (1,900123,3,7700), (2,120045,1,31), (3,120045,3,9999);
                    INSERT INTO dress_data VALUES (7700,1001,100,2,0,0,0,2,-1,0,0), (31,0,11,0,0,0,0,0,-1,0,0);
                    INSERT INTO text_data VALUES (4,4,900123,'Synthetic SSR'), (4,4,120045,'Synthetic R'), (5,5,900123,'Not the card name');
                    INSERT INTO chara_data VALUES (1001,1,2,0,3), (1077,1,2,0,3);
                    PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            characters = new List<CharaEntry>
            {
                new CharaEntry { Id = 1001, Name = "Character A" },
                new CharaEntry { Id = 1077, Name = "Character B" }
            };
            assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            AddAsset(SSR);
            AddAsset(GachaReplayCatalog.CommonRevealTimelineKey);
            AddAsset(GachaReplayCatalog.SSRCommonRevealTimelineKey);
            AddAsset(CommonBody);
            AddAsset("3d/chara/body/bdy1001_02/pfb_bdy1001_02");
            AddAsset("3d/chara/body/bdy1001_02/clothes/pfb_bdy1001_02_cloth00");
            AddAsset("3d/chara/body/bdy1001_02/clothes/pfb_bdy1001_02_bust_cloth00");
            AddHead(1001, "02");
            AddHead(1077, "00");
        }

        [TearDown]
        public void TearDown()
        {
            database?.Dispose();
            Config.Instance = previousConfig;
        }

        [Test]
        public void QueryUsesDefaultRarityAndPreservesReadOnlyConnection()
        {
            var rows = Rows();
            Assert.That(rows.Select(r => Convert.ToInt32(r["card_id"])), Is.EqualTo(new[] { 120045, 900123 }));
            Assert.That(rows.Select(r => Convert.ToInt32(r["dress_id"])), Is.EqualTo(new[] { 31, 7700 }));
            Assert.That(rows[1]["card_name"], Is.EqualTo("Synthetic SSR"));
            Assert.That(database.State, Is.EqualTo(ConnectionState.Open));
            using var command = database.CreateCommand();
            command.CommandText = "PRAGMA query_only";
            Assert.That(Convert.ToInt32(command.ExecuteScalar()), Is.EqualTo(1));
        }

        [TestCase("card_rarity_data", "card_id=900123", "dress_id")]
        [TestCase("dress_data", "id=7700", "resolved_dress_id")]
        [TestCase("text_data", "category=4 AND 'index'=900123", "card_name")]
        public void MissingMasterMetadataRemainsVisible(string table, string where, string missing)
        {
            // Quote the index identifier, not a SQL string, in the predicate.
            where = where.Replace("'index'", "\"index\"");
            using (var command = database.CreateCommand())
            {
                command.CommandText = $"PRAGMA query_only=OFF; DELETE FROM {table} WHERE {where}; PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            var rows = Rows();
            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows.Single(r => Convert.ToInt32(r["card_id"]) == 900123).IsNull(missing), Is.True);
            var entry = Build(rows).Single(e => e.CardId == 900123);
            Assert.That(entry.IsAvailable, Is.False);
            Assert.That(entry.AvailabilityErrors, Is.Not.Empty);
        }

        [Test]
        public void CatalogUsesAuthoredCharacterDressAndFinalRevealWithoutMutatingInputs()
        {
            var rows = Rows();
            rows.Reverse();
            var original = rows.Select(r => r.ItemArray.ToArray()).ToArray();
            int columns = rows[0].Table.Columns.Count;
            var result = Build(rows);
            Assert.That(result.Select(e => e.CardId), Is.EqualTo(new[] { 120045, 900123 }));
            foreach (var entry in result) Assert.That(entry.IsAvailable, Is.True, string.Join("; ", entry.AvailabilityErrors));
            var ssr = result[1];
            Assert.That(ssr.CharaId, Is.EqualTo(1001), "Must not derive character from 900123 / 100.");
            Assert.That(ssr.Character, Is.SameAs(characters[0]));
            Assert.That(ssr.DressId, Is.EqualTo(7700));
            Assert.That(ssr.CostumeId, Is.EqualTo("02"));
            Assert.That(ssr.HeadCostumeId, Is.EqualTo("02"));
            Assert.That(ssr.DisplayName, Is.EqualTo("Synthetic SSR"));
            Assert.That(ssr.TimelineEntry, Is.SameAs(assets[SSR]));
            Assert.That(ssr.RevealTimeline, Is.SameAs(ssr.TimelineEntry));
            Assert.That(ssr.CommonRevealTimeline, Is.SameAs(assets[GachaReplayCatalog.SSRCommonRevealTimelineKey]));
            Assert.That(result[0].Rarity, Is.EqualTo(1), "Do not select the upgraded rarity row.");
            Assert.That(result[0].CostumeId, Is.EqualTo("0011_00_00"));
            Assert.That(result[0].TimelineEntry, Is.SameAs(assets[GachaReplayCatalog.CommonRevealTimelineKey]));
            for (int i = 0; i < rows.Count; i++) Assert.That(rows[i].ItemArray, Is.EqualTo(original[i]));
            Assert.That(rows[0].Table.Columns.Count, Is.EqualTo(columns));
            Assert.That(assets.Values.All(e => e.CachedPrerequisites == null), Is.True);
        }

        [Test]
        public void SRUsesSharedRevealAndUnsupportedRarityNeverSubstitutes()
        {
            var rows = Rows();
            rows[0]["default_rarity"] = rows[0]["resolved_rarity"] = 2;
            Assert.That(Build(rows)[0].RevealTimeline, Is.SameAs(assets[GachaReplayCatalog.CommonRevealTimelineKey]));
            rows[0]["default_rarity"] = rows[0]["resolved_rarity"] = 4;
            var entry = Build(rows)[0];
            AssertUnavailable(entry, "Unsupported");
            Assert.That(entry.RevealTimeline, Is.Null);
        }

        [Test]
        public void AbsentUniqueRevealDoesNotFallBackToAnotherCardOrCommonTimeline()
        {
            assets.Remove(SSR);
            AddAsset("cutt/cutin/skill/crd100101_001/crd100101_001");
            var entry = Build(Rows())[1];
            AssertUnavailable(entry, SSR);
            Assert.That(entry.RevealTimeline, Is.Null);
            Assert.That(entry.CommonRevealTimeline, Is.Not.Null);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WrongTimelineNameOrTypeIsRejected(bool changeName)
        {
            if (changeName) assets[SSR].Name += "_other";
            else assets[SSR].Type = UmaFileType.sound;
            var entry = Build(Rows())[1];
            AssertUnavailable(entry, SSR);
            Assert.That(entry.RevealTimeline, Is.Null);
        }

        [Test]
        public void DependencyWalkIsTransitiveDistinctCycleSafeAndDoesNotUseCachedPrerequisites()
        {
            AddAsset("dep/a");
            AddAsset("dep/b");
            assets[SSR].Prerequisites = "dep/b;dep/a;dep/b;";
            assets["dep/a"].Prerequisites = "dep/b";
            assets["dep/b"].Prerequisites = SSR + ";dep/missing";
            assets[SSR].CachedPrerequisites = new List<UmaDatabaseEntry> { new UmaDatabaseEntry { Name = "wrong-cache" } };
            var errors = new List<string>();
            var required = GachaReplayCatalog.GetDependencies(new[] { assets[SSR], assets["dep/a"] }, assets, errors);
            Assert.That(required.Select(e => e.Name), Is.EqualTo(new[] { SSR, "dep/a", "dep/b" }));
            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(errors[0], Does.Contain("dep/missing"));
            Assert.That(assets[SSR].CachedPrerequisites.Single().Name, Is.EqualTo("wrong-cache"));
            AssertUnavailable(Build(Rows())[1], "dep/missing");
        }

        [Test]
        public void LocalPreflightChecksPathOnlyAndIncludesModelClothAndNestedDependencies()
        {
            AddAsset("dep/body-material");
            assets[CommonBody].Prerequisites = "dep/body-material";
            string absent = assets["dep/body-material"].Path;
            var entries = GachaReplayCatalog.Build(Rows(), characters, CharaRows(), assets, path =>
            {
                probes.Add(path);
                return path != absent;
            });
            AssertUnavailable(entries[0], "dep/body-material");
            Assert.That(entries[1].IsAvailable, Is.True, string.Join("; ", entries[1].AvailabilityErrors));
            Assert.That(entries[1].RequiredAssets.Select(e => e.Name), Does.Contain("3d/chara/head/chr1001_02/clothes/pfb_chr1001_02_cloth00"));
            Assert.That(probes, Does.Contain(absent));
            Assert.That(probes.Distinct().Count(), Is.EqualTo(probes.Count));
            Assert.That(probes.All(p => p.StartsWith("SyntheticCache/dat/", StringComparison.Ordinal)), Is.True);
            Assert.That(Config.Instance.DownloadMissingResources, Is.True, "The enabled downloader must not be consulted.");
        }

        [Test]
        public void OnlyMissingFilesForTheSelectedCardAreOfferedAndRefreshRequiresLocalProof()
        {
            Config.Instance.MainPath = @"SyntheticCache\JP";
            Config.Instance.Region = Region.Jp;
            AddAsset("dep/body-material");
            var material = assets["dep/body-material"];
            assets[CommonBody].Prerequisites = material.Name;
            string absent = material.Path;
            Assert.That(absent, Does.StartWith("SyntheticCache/JP/dat/"));
            var entries = GachaReplayCatalog.Build(Rows(), characters, CharaRows(), assets,
                path => path != absent && path != assets[SSR].Path);
            var card = entries[0];
            AssertUnavailable(card, material.Name);
            Assert.That(card.AvailabilityErrors[0], Does.Not.Contain("SyntheticCache"));
            Assert.That(card.MissingAssets, Is.EqualTo(new[] { material }));
            Assert.That(entries[1].MissingAssets, Is.EqualTo(new[] { assets[SSR] }));
            Assert.That(card.CanDownload, Is.EqualTo(!Config.LocalRehearsal));
            Config.Instance.DownloadMissingResources = false;
            Assert.That(card.CanDownload, Is.False);
            Config.Instance.WorkMode = WorkMode.Standalone;
            Assert.That(GachaReplaySession.CanDownloadGachaAssets(), Is.False);
            Assert.That(card.CanDownload, Is.False);
            Config.Instance.DownloadMissingResources = true;
            Config.Instance.Region = Region.Global;
            Assert.That(card.CanDownload, Is.False);
            var refreshed = Build(Rows())[0];
            Assert.That(refreshed.IsAvailable, Is.True);
            Assert.That(refreshed.MissingAssets, Is.Empty);
            Assert.That(card.IsAvailable, Is.False, "The old snapshot must not become playable.");
        }

        [Test]
        public void MissingIndexOrInaccessiblePathNeverOffersPartialDownload()
        {
            Config.Instance.Region = Region.Jp;
            assets[SSR].Prerequisites = "dep/not-indexed";
            var blocked = GachaReplayCatalog.Build(Rows(), characters, CharaRows(), assets, _ => false)[1];
            AssertUnavailable(blocked, "dep/not-indexed");
            Assert.That(blocked.MissingAssets, Is.Empty);
            Assert.That(blocked.CanDownload, Is.False);
            var denied = GachaReplayCatalog.Build(Rows(), characters, CharaRows(), assets,
                path => path == assets[CommonBody].Path ? throw new UnauthorizedAccessException(path) : false)[0];
            AssertUnavailable(denied, CommonBody);
            Assert.That(denied.AvailabilityErrors[0], Does.Not.Contain("SyntheticCache"));
            Assert.That(denied.CanDownload, Is.False);
        }

        [Test]
        public void OptionalThumbnailDoesNotBlockMissingLocalImage()
        {
            const string icon = "chara/chr1001/chr_icon_1001";
            AddAsset(icon);
            assets[icon].Type = UmaFileType.chara;
            var withImage = Build(Rows())[1];
            Assert.That(withImage.ThumbnailEntry, Is.SameAs(assets[icon]));
            var withoutImage = GachaReplayCatalog.Build(Rows(), characters, CharaRows(), assets, p => p != assets[icon].Path)[1];
            Assert.That(withoutImage.IsAvailable, Is.True, string.Join("; ", withoutImage.AvailabilityErrors));
            Assert.That(withoutImage.ThumbnailEntry, Is.Null);
        }

        [Test]
        public void UnsupportedDressAndMissingAlternateHeadAreReportedNotReplaced()
        {
            var rows = Rows();
            rows[1]["dress_tail_model_id"] = 1002;
            AssertUnavailable(Build(rows)[1], "tail");
            rows = Rows();
            rows[1]["head_sub_id"] = 10;
            AssertUnavailable(Build(rows)[1], "chr1001_10");
        }

        [Test]
        public void AmbiguousCharacterAndDuplicateCardRowsRemainUnavailable()
        {
            characters.Add(new CharaEntry { Id = 1001, Name = "Duplicate" });
            AssertUnavailable(Build(Rows())[1], "unique");
            characters.RemoveAt(characters.Count - 1);
            var rows = Rows();
            rows.Add(rows[1]);
            Assert.That(Build(rows).Where(e => e.CardId == 900123).All(e => !e.IsAvailable), Is.True);
        }

        [Test]
        public void UnconfiguredPathAndInvalidHashReturnAvailabilityErrors()
        {
            Config.Instance.MainPath = null;
            AssertUnavailable(Build(Rows())[0], "not configured");
            Config.Instance.MainPath = "SyntheticCache";
            assets[SSR].Url = "x";
            AssertUnavailable(Build(Rows())[1], "content hash");
        }

        [Test]
        public void QueryDoesNotOpenAClosedConnection()
        {
            using var closed = new SqliteConnection("Data Source=:memory:");
            Assert.Throws<InvalidOperationException>(() => UmaDatabaseController.ReadGachaReplayRows(closed));
            Assert.That(closed.State, Is.EqualTo(ConnectionState.Closed));
        }

        [Test]
        public void CategoryFiveTitleIsOptionalAndSeparateFromCharacterAndCardNames()
        {
            var rows = Rows();
            Assert.That(rows[1]["title_name"], Is.EqualTo("Not the card name"));
            Assert.That(rows[0].IsNull("title_name"), Is.True, "LEFT JOIN must preserve a card without a title.");
            var entries = Build(rows);
            Assert.That(entries.Count, Is.EqualTo(2));
            Assert.That(entries[1].TitleName, Is.EqualTo("Not the card name"));
            Assert.That(entries[1].DisplayName, Is.EqualTo("Synthetic SSR"));
            characters[0].EnName = "Localized Character A";
            Assert.That(entries[1].Character.GetName(), Is.EqualTo("Localized Character A"));
            Assert.That(entries[0].TitleName, Is.Null);
            Assert.That(entries[0].IsAvailable, Is.True, string.Join("; ", entries[0].AvailabilityErrors));
        }

        [Test]
        public void GroupingPreservesDistinctCardsSharingTheSameCharacterAndCostume()
        {
            var rows = Rows();
            var alternate = rows[1].Table.NewRow();
            alternate.ItemArray = rows[1].ItemArray;
            alternate["card_id"] = 900124;
            rows.Add(alternate);
            AddAsset("cutt/cutin/skill/crd900124_001/crd900124_001");
            var entries = Build(rows);
            var grouped = GachaReplayCatalog.GroupByCharacter(entries.Reverse());
            Assert.That(grouped.Select(g => g.Key), Is.EqualTo(new[] { 1001, 1077 }));
            Assert.That(grouped.Sum(g => g.Count()), Is.EqualTo(entries.Count));
            var outfits = grouped[0].ToArray();
            Assert.That(outfits.Select(e => e.CardId), Is.EqualTo(new[] { 900123, 900124 }));
            Assert.That(outfits[0].CostumeId, Is.EqualTo(outfits[1].CostumeId));
            Assert.That(outfits[0].DressId, Is.EqualTo(outfits[1].DressId));
            Assert.That(GachaReplayCatalog.GroupByCharacter(Array.Empty<GachaReplayEntry>()), Is.Empty);
            Assert.Throws<ArgumentNullException>(() => GachaReplayCatalog.GroupByCharacter(null));
        }

        [Test]
        public void TenSlotsStartEmptyAndRequireExplicitCompleteLocallyAvailableLineup()
        {
            var entries = Build(Rows());
            var lineup = new GachaReplayLineup();
            Assert.That(lineup.Slots.Count, Is.EqualTo(10));
            Assert.That(lineup.FilledCount, Is.EqualTo(0));
            Assert.That(lineup.Slots.All(e => e == null), Is.True);
            Assert.That(lineup.IsReady, Is.False);
            Assert.Throws<InvalidOperationException>(() => lineup.CreateRequest());
            for (int i = 0; i < 9; i++) lineup.SetSlot(i, entries[i % entries.Count]);
            Assert.That(lineup.IsReady, Is.False);
            Assert.Throws<InvalidOperationException>(() => lineup.CreateRequest());
            lineup.SetSlot(9, entries[1]);
            Assert.That(lineup.IsReady, Is.True);
            var request = lineup.CreateRequest();
            Assert.That(request.DrawCount, Is.EqualTo(10));
            Assert.That(request.IncludeIntroduction, Is.True);
            Assert.That(request.Results.Select(e => e.CardId), Is.EqualTo(lineup.Slots.Select(e => e.CardId)));
            lineup.SetSlot(0, null);
            Assert.That(request.Results[0], Is.SameAs(entries[0]), "A running request must not change when a slot is edited.");
            Assert.That(lineup.IsReady, Is.False);
            assets.Remove(SSR);
            lineup.FillSelected(entries[0]);
            lineup.SetSlot(4, Build(Rows())[1]);
            Assert.That(lineup.FilledCount, Is.EqualTo(10));
            Assert.That(lineup.IsReady, Is.False, "An unavailable card must not enable Play.");
            Assert.Throws<InvalidOperationException>(() => lineup.CreateRequest());
        }

        [Test]
        public void FillSelectedIsExplicitRepeatableAndRefreshRebindsByCardIdentity()
        {
            var entries = Build(Rows());
            var lineup = new GachaReplayLineup();
            Assert.Throws<ArgumentNullException>(() => lineup.FillSelected(null));
            lineup.FillSelected(entries[1]);
            Assert.That(lineup.Slots.All(e => ReferenceEquals(e, entries[1])), Is.True);
            lineup.SetSlot(3, entries[0]);
            var refreshed = Build(Rows());
            lineup.Rebind(refreshed);
            Assert.That(lineup.Slots[3], Is.SameAs(refreshed[0]));
            Assert.That(lineup.Slots[0], Is.SameAs(refreshed[1]));
            Assert.That(lineup.CreateRequest(false).IncludeIntroduction, Is.False);
            lineup.Rebind(new[] { refreshed[1] });
            Assert.That(lineup.Slots[3], Is.Null, "Missing cards must not be replaced or randomly filled.");
            Assert.That(lineup.FilledCount, Is.EqualTo(9));
            lineup.Rebind(new[] { refreshed[1], refreshed[1] });
            Assert.That(lineup.FilledCount, Is.EqualTo(0), "An ambiguous card ID must not pick an arbitrary row.");
        }

        List<DataRow> Rows() => UmaDatabaseController.ReadGachaReplayRows(database);
        List<DataRow> CharaRows() => UmaDatabaseController.ReadLiveReferenceCharaData(database);
        IReadOnlyList<GachaReplayEntry> Build(IReadOnlyList<DataRow> rows)
            => GachaReplayCatalog.Build(rows, characters, CharaRows(), assets, path => { probes.Add(path); return true; });

        void AddAsset(string key)
        {
            assets[key] = new UmaDatabaseEntry
            {
                Name = key, Type = UmaFileType._3d_cutt,
                Url = (assets.Count + 1).ToString("x32"), Prerequisites = string.Empty
            };
        }
        void AddHead(int chara, string sub)
        {
            AddAsset($"3d/chara/head/chr{chara}_{sub}/pfb_chr{chara}_{sub}");
            AddAsset($"3d/chara/head/chr{chara}_{sub}/clothes/pfb_chr{chara}_{sub}_cloth00");
        }
        static void AssertUnavailable(GachaReplayEntry entry, string message)
        {
            Assert.That(entry.IsAvailable, Is.False);
            Assert.That(string.Join("; ", entry.AvailabilityErrors), Does.Contain(message));
        }
    }
}
