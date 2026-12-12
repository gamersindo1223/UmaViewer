using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace UmaViewer.Fidelity.Tests
{
    // Pure support-gacha rules: card mapping, per-card draw/page order, day/night sky asset names and cue names.
    // No bundle, scene, database or game file is opened.
    public class SupportGachaTests
    {
        [Test]
        public void BuildMapsSupportCardsAndAssetNames()
        {
            var table = CardTable();
            AddCard(table, 10001, 1001, 3, 1, 1, "Special Week", "[Tracen]", "Hello");
            AddCard(table, 10002, 1002, 2, 2, 2, "Silence Suzuka", "[Tracen]", "Quiet");

            var available = new HashSet<string>(StringComparer.Ordinal)
            {
                "supportcard/support10001/tex_support_card_10001",
                "supportcard/support10001/support_thumb_10001",
                "supportcard/support10001/support_card_s_10001",
                "gacha/supportname/rarity_3/gacha_supportname_10001_03",
                "supportcard/support10002/tex_support_card_10002"
            };

            var cards = SupportGachaCatalog.Build(table.Rows.Cast<DataRow>(), available.Contains);

            Assert.AreEqual(2, cards.Count);
            Assert.AreEqual(10001, cards[0].Id);
            Assert.AreEqual("SSR", cards[0].RarityLabel);
            Assert.AreEqual("supportcard/support10001/tex_support_card_10001", cards[0].FullArtAsset);
            Assert.AreEqual("supportcard/support10001/support_thumb_10001", cards[0].ThumbAsset);
            Assert.AreEqual("gacha/supportname/rarity_3/gacha_supportname_10001_03", cards[0].NameTextureAsset);
            Assert.IsTrue(cards[0].IsAvailable);
            Assert.IsNull(cards[0].AvailabilityError);

            Assert.AreEqual(10002, cards[1].Id);
            Assert.IsFalse(cards[1].IsAvailable);
            Assert.AreEqual("Small art is not installed.", cards[1].AvailabilityError);
            Assert.IsNull(cards[1].NameTextureAsset);
        }

        [Test]
        public void MissingCardsStayInTheCatalog()
        {
            var table = CardTable();
            AddCard(table, 10001, 1001, 1, 1, 1, "Special Week", null, null);
            var cards = SupportGachaCatalog.Build(table.Rows.Cast<DataRow>(), _ => false);
            Assert.AreEqual(1, cards.Count);
            Assert.IsFalse(cards[0].IsAvailable);
            Assert.AreEqual("Full art is not installed.", cards[0].AvailabilityError);
        }

        [Test]
        public void PagingAndSearchCoverTheWholeCatalog()
        {
            Assert.AreEqual(1, SupportGachaCatalog.PageCount(0));
            Assert.AreEqual(1, SupportGachaCatalog.PageCount(60));
            Assert.AreEqual(2, SupportGachaCatalog.PageCount(61));
            Assert.AreEqual(0, SupportGachaCatalog.ClampPage(-1, 61));
            Assert.AreEqual(1, SupportGachaCatalog.ClampPage(99, 61));

            var card = new SupportGachaCard { Id = 10001, Name = "Special Week", Title = "Tracen", Group = "Group A", Rarity = 3 };
            Assert.IsTrue(SupportGachaCatalog.Matches(card, "special"));
            Assert.IsTrue(SupportGachaCatalog.Matches(card, "10001"));
            Assert.IsTrue(SupportGachaCatalog.Matches(card, "ssr"));
            Assert.IsFalse(SupportGachaCatalog.Matches(card, "silence"));
            Assert.IsTrue(SupportGachaCatalog.Matches(card, "  "));
        }

        [Test]
        public void RequestAcceptsOnlyOneTenOrElevenDistinctCards()
        {
            var cards = Enumerable.Range(0, 11).Select(i => Card(10001 + i, i < 10 ? 1 : 3)).ToArray();
            Assert.AreEqual(1, SupportGachaPreviewRequest.Single(cards[0]).DrawCount);
            Assert.AreEqual(10, SupportGachaPreviewRequest.Ten(cards.Take(10)).DrawCount);
            var eleven = SupportGachaPreviewRequest.Eleven(cards);
            Assert.AreEqual(11, eleven.DrawCount);
            Assert.IsTrue(eleven.IsElevenPlus);

            Assert.Throws<ArgumentException>(() => new SupportGachaPreviewRequest(cards.Take(2)));
            Assert.Throws<ArgumentException>(() => new SupportGachaPreviewRequest(new[] { cards[0], cards[0] }));
            Assert.Throws<ArgumentException>(() => new SupportGachaPreviewRequest(new[] { new SupportGachaCard { Id = 1, Rarity = 0 } }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SupportGachaPreviewRequest(new[] { cards[0] }, (SupportGachaSky)9));
        }

        [Test]
        public void SequenceUsesAuthoredPerCardCutsForOneTenAndEleven()
        {
            var one = SupportGachaSequence.Build(SupportGachaPreviewRequest.Single(Card(10001, 3)));
            CollectionAssert.AreEqual(
                new[] { "gac_spt_start_001", "gac_spt_page1_ssr_001", "gac_spt_result_001", "gac_spt_result_002" },
                one.Select(cut => Name(cut.AssetKey)).ToArray());
            Assert.AreEqual(SupportGachaPhase.Start, one[0].Phase);
            Assert.AreEqual(SupportGachaPhase.Page1, one[1].Phase);
            Assert.AreEqual(SupportGachaPhase.Close, one[2].Phase);
            Assert.AreEqual(SupportGachaPhase.Result, one[3].Phase);

            var ten = SupportGachaSequence.Build(SupportGachaPreviewRequest.Ten(
                Enumerable.Range(0, 10).Select(i => Card(10001 + i, i == 0 ? 1 : i == 1 ? 2 : 3))));
            Assert.AreEqual(13, ten.Count, "Start + 10 per-card reveals + Close + Result");
            Assert.AreEqual("gac_spt_start_001", Name(ten[0].AssetKey));
            Assert.AreEqual("gac_spt_page1_r_001", Name(ten[1].AssetKey));
            Assert.AreEqual("gac_spt_page2_sr_001", Name(ten[2].AssetKey));
            Assert.AreEqual("gac_spt_page2_ssr_001", Name(ten[3].AssetKey));
            Assert.AreEqual("gac_spt_result_001", Name(ten[11].AssetKey));
            Assert.AreEqual("gac_spt_result_002", Name(ten[12].AssetKey));
            for (int i = 0; i < 10; i++)
            {
                Assert.AreEqual(i, ten[1 + i].ResultIndex);
                Assert.AreEqual(1, ten[1 + i].Cards.Count);
            }

            var eleven = SupportGachaSequence.Build(SupportGachaPreviewRequest.Eleven(
                Enumerable.Range(0, 11).Select(i => Card(10001 + i, i == 10 ? 3 : 1))));
            Assert.AreEqual(14, eleven.Count, "Start + 11 per-card reveals + Close + Result");
            Assert.AreEqual("gac_spt_start_001", Name(eleven[0].AssetKey));
            Assert.AreEqual("gac_spt_page1_r_001", Name(eleven[1].AssetKey));
            Assert.AreEqual("gac_spt_page2_ssr_001", Name(eleven[11].AssetKey));
            Assert.AreEqual(10, eleven[11].ResultIndex);
            Assert.AreEqual("gac_spt_result_001", Name(eleven[12].AssetKey));
            Assert.AreEqual("gac_spt_result_002", Name(eleven[13].AssetKey));
        }

        [Test]
        public void DaytimeAndNighttimeSelectDistinctCutAndEnvironmentAssets()
        {
            var dayReq = SupportGachaPreviewRequest.Single(Card(10001, 3), SupportGachaSky.Normal);
            var nightReq = dayReq.WithSky(SupportGachaSky.Night);
            var nightAltReq = dayReq.WithSky(SupportGachaSky.NightAlt);

            CollectionAssert.AreEqual(
                new[] { "gac_spt_start_001", "gac_spt_page1_ssr_001", "gac_spt_result_001", "gac_spt_result_002" },
                SupportGachaSequence.Build(dayReq).Select(cut => Name(cut.AssetKey)).ToArray());

            CollectionAssert.AreEqual(
                new[] { "gac_spt_start_011", "gac_spt_page1_ssr_011", "gac_spt_result_011", "gac_spt_result_012" },
                SupportGachaSequence.Build(nightReq).Select(cut => Name(cut.AssetKey)).ToArray());

            CollectionAssert.AreEqual(
                new[] { "gac_spt_start_011", "gac_spt_page1_ssr_011", "gac_spt_result_011", "gac_spt_result_012" },
                SupportGachaSequence.Build(nightAltReq).Select(cut => Name(cut.AssetKey)).ToArray());

            Assert.AreEqual("3d/env/gacha/gacha_support_card00/pfb_env_gacha_support_card00",
                SupportGachaSequence.EnvironmentPrefabKey(SupportGachaSky.Normal));
            Assert.AreEqual("3d/env/gacha/gacha_support_card02/pfb_env_gacha_support_card02",
                SupportGachaSequence.EnvironmentPrefabKey(SupportGachaSky.Night));
            Assert.AreEqual("3d/env/gacha/gacha_support_card00/pfb_env_gacha_support_card00_album_ssr",
                SupportGachaSequence.AlbumPrefabKey(SupportGachaSky.Normal, ssr: true));
            Assert.AreEqual("3d/env/gacha/gacha_support_card02/pfb_env_gacha_support_card02_album_ssr",
                SupportGachaSequence.AlbumPrefabKey(SupportGachaSky.Night, ssr: true));
            Assert.AreEqual("3d/env/gacha/gacha_support_card02/pfb_env_gacha_support_card02_page_blank",
                SupportGachaSequence.PagePrefabKey(SupportGachaSky.Night, 1, blank: true));
            Assert.AreEqual("3d/env/gacha/gacha_support_card02/pfb_env_gacha_support_card02_bookmark_ssr",
                SupportGachaSequence.BookmarkPrefabKey(SupportGachaSky.Night, 3));
            Assert.AreEqual("3d/effect/gachacard/pfb_eff_gacha_cd_012",
                SupportGachaSequence.CardEffectPrefabKey(12));
        }

        [Test]
        public void SfxNamesFollowNativeRarityAndSky()
        {
            Assert.AreEqual("snd_sfx_gacha_030", SupportGachaSfx.Start(SupportGachaSky.Normal));
            Assert.AreEqual("snd_sfx_gacha_046", SupportGachaSfx.Start(SupportGachaSky.Night));
            Assert.AreEqual("snd_sfx_gacha_033", SupportGachaSfx.Rarity(SupportGachaSky.Normal, 1, false));
            Assert.AreEqual("snd_sfx_gacha_034", SupportGachaSfx.Rarity(SupportGachaSky.Normal, 2, false));
            Assert.AreEqual("snd_sfx_gacha_035", SupportGachaSfx.Rarity(SupportGachaSky.Normal, 3, false));
            Assert.AreEqual("snd_sfx_gacha_036", SupportGachaSfx.Rarity(SupportGachaSky.Normal, 3, true));
            Assert.AreEqual("snd_sfx_gacha_038", SupportGachaSfx.Flash(1, false));
            Assert.AreEqual("snd_sfx_gacha_039", SupportGachaSfx.Flash(2, false));
            Assert.AreEqual("snd_sfx_gacha_040", SupportGachaSfx.Flash(3, false));
            Assert.AreEqual("snd_sfx_gacha_041", SupportGachaSfx.Flash(3, true));
            Assert.AreEqual("snd_sfx_gacha_032", SupportGachaSfx.ResultClose);
        }

        [Test]
        public void StepUpInsertsMoreFakeOutBeforeSrAndSsrPagesOnly()
        {
            var rCard = Card(10001, 1);
            var srCard = Card(20001, 2);
            var ssrCard = Card(30001, 3);

            var singleStepUp = SupportGachaSequence.Build(
                SupportGachaPreviewRequest.Single(ssrCard, SupportGachaSky.Normal, stepUp: true));
            CollectionAssert.AreEqual(
                new[] { "gac_spt_start_001", "gac_spt_page1_more_001", "gac_spt_page1_ssr_001", "gac_spt_result_001", "gac_spt_result_002" },
                singleStepUp.Select(cut => Name(cut.AssetKey)).ToArray());
            Assert.AreEqual(SupportGachaPhase.More, singleStepUp[1].Phase);
            Assert.AreEqual(0, singleStepUp[1].ResultIndex);
            Assert.AreEqual(3, singleStepUp[1].PageRarity);

            var nightCards = Enumerable.Range(0, 10).Select(i =>
                i == 0 ? srCard : i == 1 ? rCard : i == 2 ? ssrCard : Card(10010 + i, 1)).ToArray();
            var tenNightStepUp = SupportGachaSequence.Build(
                SupportGachaPreviewRequest.Ten(nightCards, SupportGachaSky.Night, stepUp: true));
            Assert.AreEqual("gac_spt_start_011", Name(tenNightStepUp[0].AssetKey));
            Assert.AreEqual("gac_spt_page1_more_011", Name(tenNightStepUp[1].AssetKey));
            Assert.AreEqual("gac_spt_page1_sr_011", Name(tenNightStepUp[2].AssetKey));
            Assert.AreEqual("gac_spt_page2_r_011", Name(tenNightStepUp[3].AssetKey));
            Assert.AreEqual("gac_spt_page2_more_011", Name(tenNightStepUp[4].AssetKey));
            Assert.AreEqual("gac_spt_page2_ssr_011", Name(tenNightStepUp[5].AssetKey));

            var toggled = SupportGachaPreviewRequest.Single(ssrCard, SupportGachaSky.Normal, stepUp: true)
                .WithSky(SupportGachaSky.Night);
            Assert.IsTrue(toggled.StepUp);
            Assert.IsTrue(toggled.IsNight);
            Assert.IsFalse(toggled.WithStepUp(false).StepUp);
        }

        [Test]
        public void ResolveAssetsRejectsMissingCardArt()
        {
            var request = SupportGachaPreviewRequest.Single(Card(10001, 1));
            var index = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            Assert.Throws<InvalidOperationException>(() => SupportGachaSequence.ResolveAssets(request, index, _ => true));
        }

        static SupportGachaCard Card(int id, int rarity)
            => new SupportGachaCard
            {
                Id = id, Rarity = rarity, Name = "Card " + id,
                FullArtAsset = "supportcard/support" + id.ToString("D5") + "/tex_support_card_" + id.ToString("D5"),
                SmallArtAsset = "supportcard/support" + id.ToString("D5") + "/support_card_s_" + id.ToString("D5"),
                ThumbAsset = "supportcard/support" + id.ToString("D5") + "/support_thumb_" + id.ToString("D5"),
                IsAvailable = true
            };

        static string Name(string key) => key.Substring(key.LastIndexOf('/') + 1);

        static DataTable CardTable()
        {
            var table = new DataTable();
            foreach (string column in new[] { "id", "chara_id", "rarity", "support_card_type", "skill_set_id", "Group", "Name", "Title", "Description" })
                table.Columns.Add(column, typeof(object));
            return table;
        }

        static void AddCard(DataTable table, int id, int charaId, int rarity, int type, int skill,
            string name, string group, string title)
            => table.Rows.Add(id, charaId, rarity, type, skill, group, name, title, title == null ? null : "Description");
    }
}
