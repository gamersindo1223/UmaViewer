using Mono.Data.Sqlite;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic support rows and an in-memory master. No game file, bundle or Unity object is read.
    public class GalleryTests
    {
        [Test]
        public void BuildsOneItemPerSupportRowWithExpectedAssetNames()
        {
            var rows = new[]
            {
                Row(10001, 1001, 3, 1, 1, "Special Week", "[Tracen]", "Hello"),
                Row(10002, 1002, 2, 2, 2, "Silence Suzuka", "[Tracen]", "Quiet")
            };
            var available = new HashSet<string>(StringComparer.Ordinal)
            {
                "supportcard/support10001/tex_support_card_10001",
                "supportcard/support10001/support_thumb_10001",
                "supportcard/support10001/support_card_s_10001",
                "supportcard/support10002/tex_support_card_10002"
            };

            var items = GalleryCatalog.BuildSupport(rows, available.Contains);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items.Select(item => item.Id), Is.EqualTo(new[] { 10001, 10002 }));
            Assert.That(items[0].ThumbAsset, Is.EqualTo("supportcard/support10001/support_thumb_10001"));
            Assert.That(items[0].FullAsset, Is.EqualTo("supportcard/support10001/tex_support_card_10001"));
            Assert.That(items[0].ThumbAvailable, Is.True);
            Assert.That(items[0].FullAvailable, Is.True);
            Assert.That(items[0].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "supportcard/support10001/tex_support_card_10001",
                "supportcard/support10001/support_card_s_10001",
                "supportcard/support10001/support_thumb_10001"
            }));
            Assert.That(items[1].ThumbAvailable, Is.False);
            Assert.That(items[1].FullAvailable, Is.True);
        }

        [Test]
        public void MissingAssetsAreMarkedAndTheRowIsKept()
        {
            var items = GalleryCatalog.BuildSupport(
                new[] { Row(10001, 1001, 1, 1, 1, "Special Week", null, null) }, _ => false);

            Assert.That(items, Has.Count.EqualTo(1));
            Assert.That(items[0].ThumbAvailable, Is.False);
            Assert.That(items[0].FullAvailable, Is.False);
            Assert.That(items[0].Pages, Has.Count.EqualTo(3));
            Assert.That(items[0].Pages.All(page => !page.Available), Is.True);
        }

        [Test]
        public void UsesNameGroupAndDescriptionAndCleansEscapedNewlines()
        {
            var items = GalleryCatalog.BuildSupport(new[]
            {
                Row(10001, 1001, 3, 1, 1, "Special Week", "[Tracen]", "Line one\\nLine two")
            }, _ => true);

            var item = items.Single();
            Assert.That(item.Title, Is.EqualTo("Special Week"));
            StringAssert.Contains("SSR", item.Subtitle);
            StringAssert.Contains("Speed", item.Subtitle);
            Assert.That(item.Details.Single(detail => detail.Label == "Description").Value,
                Is.EqualTo("Line one\nLine two"));
        }

        [Test]
        public void FallsBackToTheIdWhenTheNameIsMissing()
        {
            var item = GalleryCatalog.BuildSupport(
                new[] { Row(10001, 1001, 1, 1, 1, null, null, null) }, _ => true).Single();
            Assert.That(item.Title, Is.EqualTo("Support 10001"));
        }

        [Test]
        public void SearchMatchesTitleGroupDescriptionAndId()
        {
            var item = GalleryCatalog.BuildSupport(new[]
            {
                Row(10001, 1001, 3, 1, 1, "Special Week", "[Tracen]", "My dream")
            }, _ => true).Single();

            Assert.That(GalleryCatalog.Matches(item, "special"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "TRACEN"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "dream"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "10001"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "missing"), Is.False);
            Assert.That(GalleryCatalog.Matches(item, "  "), Is.True);
        }

        [Test]
        public void PageMathHandlesTheSupportCardCount()
        {
            Assert.That(GalleryCatalog.PageCount(568, 60), Is.EqualTo(10));
            Assert.That(GalleryCatalog.PageCount(0, 60), Is.EqualTo(1));
            Assert.That(GalleryCatalog.ClampPage(99, 568, 60), Is.EqualTo(9));
            Assert.That(GalleryCatalog.ClampPage(-3, 568, 60), Is.EqualTo(0));

            var items = Enumerable.Range(0, 568)
                .Select(i => new GalleryItem { Id = i, Title = "Card " + i })
                .ToList();
            Assert.That(GalleryCatalog.Page(items, 9, 60), Has.Count.EqualTo(28));
            Assert.That(GalleryCatalog.Page(items, 0, 60).First().Id, Is.EqualTo(0));
        }

        [Test]
        public void DatabaseReadsSupportRowsAndJoinsAllFourTextCategories()
        {
            using var connection = Database();
            Execute(connection, "CREATE TABLE support_card_data (id INTEGER, chara_id INTEGER, rarity INTEGER, command_type INTEGER, support_card_type INTEGER, skill_set_id INTEGER)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
            Execute(connection, "INSERT INTO support_card_data VALUES (10001, 1001, 3, 1, 1, 9081001)");
            Execute(connection, "INSERT INTO support_card_data VALUES (10002, 1002, 2, 2, 2, 9081002)");
            Execute(connection, "INSERT INTO text_data VALUES (1, 76, 10001, '[Tracen]')");
            Execute(connection, "INSERT INTO text_data VALUES (2, 77, 10001, 'Special Week')");
            Execute(connection, "INSERT INTO text_data VALUES (3, 78, 10001, 'Special Week')");
            Execute(connection, "INSERT INTO text_data VALUES (4, 88, 10001, 'Hello')");

            Assert.That(GalleryDatabase.TryReadSupportCards(connection, out var rows, out string error), Is.True, error);
            Assert.That(rows, Has.Count.EqualTo(2));
            Assert.That(rows[0].Id, Is.EqualTo(10001));
            Assert.That(rows[0].Name, Is.EqualTo("Special Week"));
            Assert.That(rows[0].Group, Is.EqualTo("[Tracen]"));
            Assert.That(rows[0].Description, Is.EqualTo("Hello"));
            Assert.That(rows[0].SkillSetId, Is.EqualTo(9081001));
            Assert.That(rows[1].Name, Is.Null);
            Assert.That(rows[1].Description, Is.Null);
        }

        [Test]
        public void DatabaseReportsAMissingTableInsteadOfThrowing()
        {
            using var connection = Database();
            Assert.That(GalleryDatabase.TryReadSupportCards(connection, out var rows, out string error), Is.False);
            Assert.That(rows, Is.Empty);
            StringAssert.Contains("support_card_data", error);
        }

        [Test]
        public void DatabaseRequiresAnOpenConnection()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            Assert.That(GalleryDatabase.TryReadSupportCards(connection, out _, out string error), Is.False);
            StringAssert.Contains("already-open", error);
        }

        [Test]
        public void BuildsCardItemsWithThumbStandAndIconFallback()
        {
            var table = CardTable();
            CardRow(table, 100101, 1001, 3, 100101, "Card A", "Outfit A");
            CardRow(table, 9100101, 1001, 0, DBNull.Value, "Card B", DBNull.Value);
            var available = new HashSet<string>(StringComparer.Ordinal)
            {
                "outgame/note/gacha_thumb/chara_card/gacha_thumb_100101",
                "chara/chr1001/chara_stand_1001_100101",
                "chara/chr1001/chr_icon_1001"
            };

            var items = GalleryCatalog.BuildCards(table.Rows.Cast<DataRow>(), available.Contains);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items[0].Section, Is.EqualTo(GallerySection.Cards));
            Assert.That(items[0].Id, Is.EqualTo(100101));
            Assert.That(items[0].Title, Is.EqualTo("Card A"));
            Assert.That(items[0].ThumbAsset,
                Is.EqualTo("outgame/note/gacha_thumb/chara_card/gacha_thumb_100101"));
            Assert.That(items[0].FullAsset, Is.EqualTo("chara/chr1001/chara_stand_1001_100101"));
            Assert.That(items[0].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "chara/chr1001/chara_stand_1001_100101",
                "outgame/note/gacha_thumb/chara_card/gacha_thumb_100101",
                "chara/chr1001/chr_icon_1001"
            }));
            Assert.That(items[0].Details.Single(detail => detail.Label == "Outfit").Value,
                Is.EqualTo("Outfit A"));

            Assert.That(items[1].Id, Is.EqualTo(9100101));
            Assert.That(items[1].ThumbAsset, Is.EqualTo("chara/chr1001/chr_icon_1001"));
            Assert.That(items[1].FullAsset, Is.EqualTo("chara/chr1001/chr_icon_1001"));
            Assert.That(items[1].ThumbAvailable, Is.True);
            Assert.That(items[1].Pages[0].AssetName, Is.EqualTo("chara/chr1001/chr_icon_1001"));
            Assert.That(items[1].Pages[0].Available, Is.True);
            StringAssert.Contains("Special", items[1].Subtitle);
        }

        [Test]
        public void BuildsStillItemsGroupedByStillIdAndPageWithOrderedLayers()
        {
            var rows = new[]
            {
                new StoryStillRow { Id = 0, StillId = 20001011, PageId = 0, OrderId = 0 },
                new StoryStillRow { Id = 1, StillId = 20001011, PageId = 0, OrderId = 1 },
                new StoryStillRow { Id = 2, StillId = 20001011, PageId = 1, OrderId = 0 },
                new StoryStillRow { Id = 3, StillId = 20001011, PageId = 1, OrderId = 1 },
                new StoryStillRow { Id = 4, StillId = 20002011, PageId = 1, OrderId = 0 },
                new StoryStillRow { Id = 5, StillId = 20002011, PageId = 1, OrderId = 1 }
            };
            var available = new HashSet<string>(StringComparer.Ordinal)
            {
                "story/still/02/0001/020001011/still_020001011_00",
                "story/still/02/0001/020001011/still_020001011_01",
                "story/still/02/0001/020001011/still_020001011_10",
                "story/still/02/0001/020001011/still_020001011_11",
                "story/still/02/0002/020002011/still_020002011_10"
            };
            var titles = new Dictionary<int, string> { { 20001011, "Episode One" } };

            var items = GalleryCatalog.BuildStills(rows, available.Contains, titles);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items[0].Id, Is.EqualTo(20001011));
            Assert.That(items[0].Title, Is.EqualTo("Episode One"));
            Assert.That(items[0].Subtitle, Is.EqualTo("Story still \u00b7 2 pages \u00b7 4 layers"));
            Assert.That(items[0].ThumbAsset,
                Is.EqualTo("story/still/02/0001/020001011/still_020001011_00"));
            Assert.That(items[0].Pages.Select(page => page.Label), Is.EqualTo(new[] { "Page 1", "Page 2" }));
            Assert.That(items[0].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "story/still/02/0001/020001011/still_020001011_00",
                "story/still/02/0001/020001011/still_020001011_10"
            }));
            Assert.That(items[0].Pages[0].Layers.Select(layer => layer.OrderId), Is.EqualTo(new[] { 0, 1 }));
            Assert.That(items[0].Pages[0].Layers.Select(layer => layer.AssetName), Is.EqualTo(new[]
            {
                "story/still/02/0001/020001011/still_020001011_00",
                "story/still/02/0001/020001011/still_020001011_01"
            }));
            Assert.That(items[0].Pages.All(page => page.Available), Is.True);
            Assert.That(items[0].Details.Single(detail => detail.Label == "Layers").Value, Is.EqualTo("4"));

            Assert.That(items[1].Title, Is.EqualTo("Still 20002011"));
            Assert.That(items[1].Pages, Has.Count.EqualTo(1));
            Assert.That(items[1].Pages[0].Layers.Select(layer => layer.AssetName), Is.EqualTo(new[]
            {
                "story/still/02/0002/020002011/still_020002011_10",
                "story/still/02/0002/020002011/still_020002011_11"
            }));
            Assert.That(items[1].Pages[0].Layers[0].Available, Is.True);
            Assert.That(items[1].Pages[0].Layers[1].Available, Is.False);
            Assert.That(items[1].Pages[0].Available, Is.False);
            Assert.That(items[1].ThumbAvailable, Is.False);
        }

        [Test]
        public void DatabaseReadsStoryStills()
        {
            using var connection = Database();
            Execute(connection, "CREATE TABLE story_still (id INTEGER NOT NULL, still_id INTEGER NOT NULL, page_id INTEGER NOT NULL, order_id INTEGER NOT NULL, PRIMARY KEY(id))");
            Execute(connection, "INSERT INTO story_still VALUES (0, 20001011, 0, 0)");
            Execute(connection, "INSERT INTO story_still VALUES (1, 20001011, 0, 1)");

            Assert.That(GalleryDatabase.TryReadStoryStills(connection, out var rows, out string error),
                Is.True, error);
            Assert.That(rows, Has.Count.EqualTo(2));
            Assert.That(rows[0].StillId, Is.EqualTo(20001011));
            Assert.That(rows[1].OrderId, Is.EqualTo(1));
        }

        [Test]
        public void StoryStillQueryReportsAMissingTable()
        {
            using var connection = Database();
            Assert.That(GalleryDatabase.TryReadStoryStills(connection, out var rows, out string error),
                Is.False);
            Assert.That(rows, Is.Empty);
            StringAssert.Contains("story_still", error);
        }

        [Test]
        public void BuildsComicStripsFromFullPagesAndThumbs()
        {
            var names = new[]
            {
                "outgame/comic/tex_comic_0000_00",
                "outgame/comic/tex_comic_1001_01",
                "outgame/comic/tex_comic_1001_02",
                "outgame/comic/tex_comic_thumb_1001_01",
                "outgame/comic/tex_comic_thumb_1001_02",
                "outgame/comic/tex_comic_1030_01",
                "outgame/comic/tex_comic_1030_02",
                "outgame/comic/tex_comic_1030_51",
                "outgame/comic/tex_comic_thumb_1030_01",
                "outgame/comic/tex_comic_thumb_1030_51"
            };

            var items = GalleryCatalog.BuildComics(names);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items[0].Section, Is.EqualTo(GallerySection.Comics));
            Assert.That(items[0].Id, Is.EqualTo(1001));
            Assert.That(items[0].Title, Is.EqualTo("Comic 1001"));
            Assert.That(items[0].ThumbAsset, Is.EqualTo("outgame/comic/tex_comic_thumb_1001_01"));
            Assert.That(items[0].FullAsset, Is.EqualTo("outgame/comic/tex_comic_1001_01"));
            Assert.That(items[0].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "outgame/comic/tex_comic_1001_01",
                "outgame/comic/tex_comic_1001_02"
            }));
            Assert.That(items[0].Pages.Select(page => page.Label), Is.EqualTo(new[] { "Page 1", "Page 2" }));

            Assert.That(items[1].Id, Is.EqualTo(1030));
            Assert.That(items[1].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "outgame/comic/tex_comic_1030_01",
                "outgame/comic/tex_comic_1030_02",
                "outgame/comic/tex_comic_1030_51"
            }));
            Assert.That(items[1].Pages.Select(page => page.Label),
                Is.EqualTo(new[] { "Page 1", "Page 2", "Page 51" }));
            Assert.That(items[1].ThumbAsset, Is.EqualTo("outgame/comic/tex_comic_thumb_1030_01"));
        }

        [Test]
        public void BuildsGachaBannersWithLogoFallbackAndUnmatchedPaths()
        {
            var rows = new[]
            {
                new GachaBannerRow
                {
                    Id = 10001, Type = 1, CardType = 1,
                    StartDate = 1614654000L, EndDate = 2524618799L
                },
                new GachaBannerRow
                {
                    Id = 50074, Type = 10, CardType = 2,
                    StartDate = 1614654000L, EndDate = 2524618799L
                }
            };
            var available = new HashSet<string>(StringComparer.Ordinal)
            {
                "gachaselect/10001/img_bnr_gacha_10001",
                "gachaselect/10001/img_logo_gacha_10001"
            };

            var items = GalleryCatalog.BuildBanners(rows, available.Contains);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items[0].Section, Is.EqualTo(GallerySection.Banners));
            Assert.That(items[0].Id, Is.EqualTo(10001));
            Assert.That(items[0].Title, Is.EqualTo("Gacha 10001"));
            Assert.That(items[0].ThumbAsset, Is.EqualTo("gachaselect/10001/img_bnr_gacha_10001"));
            Assert.That(items[0].FullAsset, Is.EqualTo("gachaselect/10001/img_bnr_gacha_10001"));
            Assert.That(items[0].Pages.Select(page => page.AssetName), Is.EqualTo(new[]
            {
                "gachaselect/10001/img_bnr_gacha_10001",
                "gachaselect/10001/img_logo_gacha_10001"
            }));
            Assert.That(items[0].Pages.All(page => page.Available), Is.True);
            StringAssert.Contains("Character card", items[0].Subtitle);

            Assert.That(items[1].Id, Is.EqualTo(50074));
            Assert.That(items[1].FullAvailable, Is.False);
            Assert.That(items[1].ThumbAvailable, Is.False);
            Assert.That(items[1].Pages.All(page => !page.Available), Is.True);
            Assert.That(items[1].Details.Any(detail => detail.Label == "Banner asset"
                && detail.Value == "gachaselect/50074/img_bnr_gacha_50074"), Is.True);
            Assert.That(items[1].Details.Any(detail => detail.Label == "Logo asset"
                && detail.Value == "gachaselect/50074/img_logo_gacha_50074"), Is.True);
        }

        [Test]
        public void DatabaseReadsGachaBanners()
        {
            using var connection = Database();
            Execute(connection, "CREATE TABLE gacha_data (id INTEGER NOT NULL, type INTEGER NOT NULL, card_type INTEGER NOT NULL, start_date INTEGER NOT NULL, end_date INTEGER NOT NULL, PRIMARY KEY(id))");
            Execute(connection, "INSERT INTO gacha_data VALUES (10001, 1, 1, 1614654000, 2524618799)");
            Execute(connection, "INSERT INTO gacha_data VALUES (10002, 2, 2, 1614654000, 2524618799)");

            Assert.That(GalleryDatabase.TryReadGachaBanners(connection, out var rows, out string error),
                Is.True, error);
            Assert.That(rows, Has.Count.EqualTo(2));
            Assert.That(rows[0].Id, Is.EqualTo(10001));
            Assert.That(rows[0].EndDate, Is.EqualTo(2524618799L));
            Assert.That(rows[1].CardType, Is.EqualTo(2));
        }

        [Test]
        public void GachaBannerQueryReportsAMissingTable()
        {
            using var connection = Database();
            Assert.That(GalleryDatabase.TryReadGachaBanners(connection, out var rows, out string error),
                Is.False);
            Assert.That(rows, Is.Empty);
            StringAssert.Contains("gacha_data", error);
        }

        [Test]
        public void BuildsCutInsWithCardTitleTimelineAndThumbnail()
        {
            var entry = CutIn(1001, 3, "Beyond the horizon", "chara/chr1001/chr_icon_1001");
            var item = GalleryCatalog.BuildCutIns(new[] { entry }).Single();

            Assert.That(item.Section, Is.EqualTo(GallerySection.CutIns));
            Assert.That(item.Id, Is.EqualTo(1001));
            Assert.That(item.Title, Is.EqualTo("Beyond the horizon"));
            Assert.That(item.ThumbAsset, Is.EqualTo("chara/chr1001/chr_icon_1001"));
            Assert.That(item.ThumbAvailable, Is.True);
            Assert.That(item.Pages, Is.Empty);
            Assert.That(item.CutInEntry, Is.SameAs(entry));
            Assert.That(CutInPlayback.CanPlay(entry), Is.True);
            Assert.That(item.Details.Single(detail => detail.Label == "Cut-in timeline").Value,
                Is.EqualTo("cutt/cutin/skill/crd1001_001/crd1001_001"));
            Assert.That(GalleryCatalog.Matches(item, "horizon"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "1001"), Is.True);
            Assert.That(GalleryCatalog.Matches(item, "crd1001"), Is.True);
        }

        [Test]
        public void CutInsStayInTheCatalogWhenAssetsAreMissing()
        {
            var entry = CutIn(1002, 1, null, null, "Required local asset is absent: card model");
            var item = GalleryCatalog.BuildCutIns(new[] { entry }).Single();

            Assert.That(item.ThumbAvailable, Is.False);
            Assert.That(item.FullAvailable, Is.False);
            Assert.That(CutInPlayback.CanPlay(entry), Is.False);
            Assert.That(item.Details.Single(detail => detail.Label == "Playback").Value,
                Does.StartWith("Unavailable"));
            StringAssert.Contains("card model", item.Details.Single(detail => detail.Label == "Missing").Value);
            StringAssert.Contains("card model", CutInPlayback.Availability(entry));
        }

        [Test]
        public void CutInLoopWaitsForTheAuthoredAudioTail()
        {
            Assert.That(CutInPlayback.ShouldRestart(true, true, false), Is.True);
            Assert.That(CutInPlayback.ShouldRestart(true, true, true), Is.False);
            Assert.That(CutInPlayback.ShouldRestart(true, false, false), Is.False);
            Assert.That(CutInPlayback.ShouldRestart(false, true, false), Is.False);
        }

        [Test]
        public void BuildsScenarioAndSetCutInsWhileExcludingNonTimelineAssets()
        {
            var names = new[]
            {
                "cutt/cutin/outgame/prologue014_c013_c029/prologue014_c013_c029",
                "cutt/cutin/set/set_014_01_ramen_makingscene01/set_014_01_ramen_makingscene05",
                "cutt/cutin/set/ast_set_swap_motion_data",
                "cutt/cutin/set/variant/pfb_var_10001/pfb_var_10001_race10005_412",
                "cutt/cutin/skill/crd1001_001/crd1001_001"
            };
            var local = new HashSet<string>(StringComparer.Ordinal)
            {
                "cutt/cutin/outgame/prologue014_c013_c029/prologue014_c013_c029"
            };

            var items = GalleryCatalog.BuildScenarioCutIns(names, local.Contains);

            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(items[0].Section, Is.EqualTo(GallerySection.CutIns));
            Assert.That(items[0].Title, Is.EqualTo("prologue014_c013_c029"));
            Assert.That(items[0].StandaloneCutInAsset,
                Is.EqualTo("cutt/cutin/outgame/prologue014_c013_c029/prologue014_c013_c029"));
            Assert.That(items[0].StandaloneCutInAvailable, Is.True);
            Assert.That(CutInPlayback.CanPlayStandalone(items[0].StandaloneCutInAsset, items[0].StandaloneCutInAvailable), Is.True);
            StringAssert.Contains("Scenario 14 Prologue", items[0].Subtitle);
            Assert.That(GalleryCatalog.Matches(items[0], "prologue014"), Is.True);

            Assert.That(items[1].Title, Is.EqualTo("set_014_01_ramen_makingscene05"));
            Assert.That(items[1].StandaloneCutInAvailable, Is.False);
            StringAssert.Contains("Scenario 14 (ramen)", items[1].Subtitle);
            Assert.That(GalleryCatalog.Matches(items[1], "ramen"), Is.True);

            var standaloneReq = GachaPreviewRequest.StandaloneCutIn(items[0].StandaloneCutInAsset);
            Assert.That(standaloneReq.IsStandaloneCutIn, Is.True);
            Assert.That(standaloneReq.CutInOnly, Is.True);
            Assert.That(standaloneReq.DrawCount, Is.Zero);
            var cuts = GachaPreviewSequence.Build(standaloneReq);
            Assert.That(cuts, Has.Count.EqualTo(1));
            Assert.That(cuts[0].AssetKey, Is.EqualTo(items[0].StandaloneCutInAsset));
        }

        [Test]
        public void BuildsSingleModeStillsAndFormats40SeriesStillAssetNames()
        {
            Assert.That(GalleryCatalog.StillAssetName(400014024, 0, 0),
                Is.EqualTo("story/still/40/0014/singlemode_still_400014024_00"));

            var names = new[]
            {
                "story/still/40/0014/singlemode_still_400014024_00",
                "story/still/40/0014/singlemode_still_400014024_01",
                "story/still/02/0001/020001011/still_020001011_00"
            };
            var items = GalleryCatalog.BuildSingleModeStills(names, _ => true);
            Assert.That(items, Has.Count.EqualTo(1));
            Assert.That(items[0].Id, Is.EqualTo(400014024));
            Assert.That(items[0].Pages, Has.Count.EqualTo(2));
            StringAssert.Contains("Scenario 14", items[0].Title);
        }

        static GachaReplayEntry CutIn(int cardId, int rarity, string title, string icon,
            params string[] errors)
        {
            var common = new UmaDatabaseEntry
            {
                Name = rarity >= 3 ? GachaReplayCatalog.SSRCommonRevealTimelineKey
                    : GachaReplayCatalog.CommonRevealTimelineKey
            };
            var reveal = rarity >= 3
                ? new UmaDatabaseEntry { Name = $"cutt/cutin/skill/crd{cardId}_001/crd{cardId}_001" }
                : common;
            return (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry),
                BindingFlags.Instance | BindingFlags.NonPublic, null,
                new object[] { cardId, 1001, rarity, 1, null, null, "Character", reveal, common,
                    string.IsNullOrEmpty(icon) ? null : new UmaDatabaseEntry { Name = icon },
                    Array.Empty<UmaDatabaseEntry>(), errors, title }, null);
        }

        static SupportCardRow Row(int id, int chara, int rarity, int command, int type,
            string name, string group, string description)
            => new SupportCardRow
            {
                Id = id,
                CharaId = chara,
                Rarity = rarity,
                CommandType = command,
                SupportCardType = type,
                SkillSetId = 9000000 + id,
                Name = name,
                Title = name,
                Group = group,
                Description = description
            };

        static DataTable CardTable()
        {
            var table = new DataTable();
            table.Columns.Add("card_id", typeof(int));
            table.Columns.Add("chara_id", typeof(int));
            table.Columns.Add("default_rarity", typeof(int));
            table.Columns.Add("dress_id", typeof(int));
            table.Columns.Add("card_name", typeof(string));
            table.Columns.Add("title_name", typeof(string));
            return table;
        }

        static DataRow CardRow(DataTable table, int id, int chara, int rarity, object dress,
            object name, object title)
            => table.Rows.Add(id, chara, rarity, dress, name, title);

        static SqliteConnection Database()
        {
            var connection = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            connection.Open();
            return connection;
        }

        static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
