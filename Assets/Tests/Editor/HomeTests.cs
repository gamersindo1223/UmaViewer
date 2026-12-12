using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace UmaViewer.Fidelity.Tests
{
    // Pure home talk rules: authored path formats, locator names, trigger mapping, paging and
    // the compound home voice sheet. No bundle, scene or game file is opened.
    public class HomeTests
    {
        [Test]
        public void AssetPathsUseTheAuthoredHomeFormats()
        {
            Assert.AreEqual("home/data/00000/01/hometimeline_00000_01_1001001",
                HomeTalkCatalog.TimelineAsset(0, 1, 1001001));
            Assert.AreEqual("lipsync/home/00000/01/home_00000_01_1001001",
                HomeTalkCatalog.LipSyncAsset(0, 1, 1001001));
            Assert.AreEqual("00000_01_1001001", HomeTalkCatalog.VoiceSheet(0, 1, 1001001));
            Assert.AreEqual("home/data/00123/04/hometimeline_00123_04_0000042",
                HomeTalkCatalog.TimelineAsset(123, 4, 42));
        }

        [Test]
        public void CameraAndStandNamesFollowTheLayout()
        {
            Assert.AreEqual("Area_A_Num1", HomeTalkCatalog.CameraName(110));
            Assert.AreEqual("Area_D_Num1", HomeTalkCatalog.CameraName(410));
            Assert.AreEqual("Area_E_Num3", HomeTalkCatalog.CameraName(530));
            Assert.AreEqual("Mypage", HomeTalkCatalog.CameraName(0));
            Assert.AreEqual("Character", HomeTalkCatalog.CameraName(1));
            Assert.AreEqual("PosterBoard", HomeTalkCatalog.CameraName(50));
            Assert.AreEqual("HomeStart", HomeTalkCatalog.CameraName(10000));

            Assert.AreEqual("Area_A_Num1_1", HomeTalkCatalog.StandName(110, 0));
            Assert.AreEqual("Area_A_Num1_3", HomeTalkCatalog.StandName(110, 2));
            Assert.AreEqual("Mypage", HomeTalkCatalog.StandName(0, 0));
            Assert.AreEqual("Character", HomeTalkCatalog.StandName(1, 1));
            CollectionAssert.AllItemsAreUnique(HomeTalkCatalog.CameraNames);
        }

        [Test]
        public void BuildMapsRowsAndAvailability()
        {
            var table = TriggerTable();
            AddTrigger(table, 7, 0, 0, 1001001, 1001, 0, 0, 1001, 10, 1, 1700000000);
            AddTrigger(table, 8, 110, 2, 1001002, 1001, 1002, 0, 1002, 20, 0, 1700000100);

            var characters = new List<CharaEntry>
            {
                new CharaEntry { Id = 1001, Name = "Special Week", EnName = "Special Week" },
                new CharaEntry { Id = 1002, Name = "Silence Suzuka", EnName = "Silence Suzuka" }
            };
            var assets = new Dictionary<string, UmaDatabaseEntry>();
            var entries = HomeTalkCatalog.Build(table.Rows.Cast<DataRow>(), characters, assets,
                key => key == HomeTalkCatalog.TimelineAsset(0, 1, 1001001));

            Assert.AreEqual(2, entries.Count);
            var first = entries.Single(entry => entry.Id == 7);
            Assert.AreEqual(1001001, first.StoryId);
            Assert.AreEqual("Special Week", first.Title);
            CollectionAssert.AreEqual(new[] { 1001 }, first.CharaIds);
            Assert.AreEqual(1, first.CharacterCount);
            Assert.IsTrue(first.TimelineAvailable);
            Assert.IsFalse(first.LipSyncAvailable);
            Assert.AreEqual("Mypage", first.CameraName);
            Assert.AreEqual("00000_01_1001001", first.VoiceSheet);

            var second = entries.Single(entry => entry.Id == 8);
            Assert.AreEqual("Area_A_Num1", second.CameraName);
            CollectionAssert.AreEqual(new[] { 1001, 1002 }, second.CharaIds);
            Assert.AreEqual(1002, second.GalleryCharaId);
            Assert.IsFalse(second.TimelineAvailable);
            Assert.AreEqual(1700000100L, second.StartDate);
        }

        [Test]
        public void BuildSkipsInvalidRowsAndToleratesMissingColumns()
        {
            var table = TriggerTable();
            AddTrigger(table, 0, 0, 1, 1001001, 1001, 0, 0, 1, 10, 1, 0);
            AddTrigger(table, 9, 0, 1, 0, 1001, 0, 0, 1, 10, 1, 0);
            AddTrigger(table, 10, 0, 1, 1001003, 1001, 0, 0, 1, 10, 1, 0);
            table.Rows[2].Delete();

            var entries = HomeTalkCatalog.Build(table.Rows.Cast<DataRow>(),
                new List<CharaEntry> { new CharaEntry { Id = 1001, Name = "Uma" } },
                new Dictionary<string, UmaDatabaseEntry>(), _ => false);
            Assert.AreEqual(0, entries.Count);
        }

        [Test]
        public void PagingAndSearchCoverTheWholeCatalog()
        {
            Assert.AreEqual(1, HomeTalkCatalog.PageCount(0));
            Assert.AreEqual(1, HomeTalkCatalog.PageCount(100));
            Assert.AreEqual(2, HomeTalkCatalog.PageCount(101));
            Assert.AreEqual(2, HomeTalkCatalog.PageCount(200));
            Assert.AreEqual(3, HomeTalkCatalog.PageCount(201));
            Assert.AreEqual(0, HomeTalkCatalog.ClampPage(-4, 201));
            Assert.AreEqual(2, HomeTalkCatalog.ClampPage(99, 201));

            var table = TriggerTable();
            for (int i = 1; i <= 205; i++)
                AddTrigger(table, i, 110, 1, 1001000 + i, 1001, 0, 0, 1001, i, 1, 0);
            var entries = HomeTalkCatalog.Build(table.Rows.Cast<DataRow>(),
                new List<CharaEntry> { new CharaEntry { Id = 1001, Name = "Special Week" } },
                new Dictionary<string, UmaDatabaseEntry>(), _ => true);
            Assert.AreEqual(205, entries.Count);
            Assert.AreEqual(3, HomeTalkCatalog.PageCount(entries.Count));
            Assert.IsTrue(HomeTalkCatalog.Matches(entries[0], "Special Week"));
            Assert.IsTrue(HomeTalkCatalog.Matches(entries[0], "Area_A"));
            Assert.IsTrue(HomeTalkCatalog.Matches(entries[0], "1001"));
            Assert.IsFalse(HomeTalkCatalog.Matches(entries[0], "no such talk"));
            Assert.IsTrue(HomeTalkCatalog.Matches(entries[0], "  "));
        }

        [Test]
        public void HomeVoiceSheetUsesTheCompoundBankName()
        {
            Assert.AreEqual("sound/c/snd_voi_story_00000_01_1001001.awb",
                StoryVoiceCatalog.BankName("00000_01_1001001", 1001001));
            Assert.AreEqual("sound/c/snd_voi_story_000000123.awb",
                StoryVoiceCatalog.BankName("123", 1001001));
            Assert.AreEqual("sound/c/snd_voi_story_001001001.awb",
                StoryVoiceCatalog.BankName("", 1001001));
            Assert.IsNull(StoryVoiceCatalog.BankName("-1", 0));

            Assert.IsTrue(StoryVoiceCatalog.HasSheet("00000_01_1001001"));
            Assert.IsTrue(StoryVoiceCatalog.HasSheet("123"));
            Assert.IsFalse(StoryVoiceCatalog.HasSheet("-1"));
            Assert.IsFalse(StoryVoiceCatalog.HasSheet(""));
            Assert.IsFalse(StoryVoiceCatalog.HasSheet("home/00000"));

            var line = new StoryLine { VoiceSheetId = "00000_01_1001001", CueId = 3 };
            Assert.IsTrue(StoryVoiceCatalog.HasVoice(line));
            line.CueId = -1;
            Assert.IsFalse(StoryVoiceCatalog.HasVoice(line));
        }

        [Test]
        public void CharacterClickCyclesInstalledTalksAndResolvesSpeaker()
        {
            var table = TriggerTable();
            AddTrigger(table, 1, 110, 0, 1001001, 1001, 1002, 0, 1001, 1, 1, 0);
            AddTrigger(table, 2, 0, 0, 1001002, 1001, 0, 0, 1001, 2, 1, 0);
            AddTrigger(table, 3, 0, 0, 1001003, 1001, 0, 0, 1001, 3, 1, 0);

            var characters = new List<CharaEntry>
            {
                new CharaEntry { Id = 1001, Name = "Special Week", EnName = "Special Week" },
                new CharaEntry { Id = 1002, Name = "Silence Suzuka", EnName = "Silence Suzuka" }
            };
            var entries = HomeTalkCatalog.Build(table.Rows.Cast<DataRow>(), characters,
                new Dictionary<string, UmaDatabaseEntry>(),
                key => key != HomeTalkCatalog.TimelineAsset(0, 1, 1001003));

            var initial = HomeTalkCatalog.InitialTalk(entries);
            Assert.IsNotNull(initial);
            Assert.AreEqual(1001002, initial.StoryId, "Initial talk prefers an installed Mypage entry.");

            var next = HomeTalkCatalog.NextTalkForCharacter(entries, 1001, initial);
            Assert.AreEqual(1001001, next.StoryId, "Clicking cycles through installed talks for that Uma, skipping uninstalled ones.");
            var wrap = HomeTalkCatalog.NextTalkForCharacter(entries, 1001, next);
            Assert.AreEqual(1001002, wrap.StoryId);

            Assert.AreEqual(1002, HomeTalkCatalog.ResolveSpeakerCharaId(
                new StoryLine { CharaId = 0, Speaker = "Silence Suzuka" }, entries[0], characters));
            Assert.AreEqual(1001, HomeTalkCatalog.ResolveSpeakerCharaId(
                new StoryLine { CharaId = 1001, Speaker = "" }, entries[0], characters));
            Assert.AreEqual(1001, HomeTalkCatalog.ResolveSpeakerCharaId(
                new StoryLine { CharaId = 0, Speaker = "" }, initial, characters));
        }

        static DataTable TriggerTable()
        {
            var table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("pos_id", typeof(int));
            table.Columns.Add("home_event_type", typeof(int));
            table.Columns.Add("num", typeof(int));
            table.Columns.Add("story_id", typeof(int));
            table.Columns.Add("chara_id_1", typeof(int));
            table.Columns.Add("chara_id_2", typeof(int));
            table.Columns.Add("chara_id_3", typeof(int));
            table.Columns.Add("gallery_chara_id", typeof(int));
            table.Columns.Add("disp_order", typeof(int));
            table.Columns.Add("available_gallery_key", typeof(int));
            table.Columns.Add("start_date", typeof(long));
            return table;
        }

        static void AddTrigger(DataTable table, int id, int pos, int eventId, int storyId,
            int chara1, int chara2, int chara3, int gallery, int order, int key, long start)
            => table.Rows.Add(id, pos, eventId, 1, storyId, chara1, chara2, chara3, gallery, order, key, start);
    }
}
