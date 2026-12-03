using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace UmaViewer.Fidelity.Tests
{
    // Pure support-gacha rules: card mapping, draw/page order, asset names and cue names.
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
        public void SequenceUsesAuthoredCutNamesForOneTenAndEleven()
        {
            var one = SupportGachaSequence.Build(SupportGachaPreviewRequest.Single(Card(10001, 3)));
            CollectionAssert.AreEqual(new[] { "gac_spt_start_001", "gac_spt_page1_ssr_001", "gac_spt_result_001" },
                one.Select(cut => Name(cut.AssetKey)).ToArray());

            var ten = SupportGachaSequence.Build(SupportGachaPreviewRequest.Ten(
                Enumerable.Range(0, 10).Select(i => Card(10001 + i, i < 5 ? 1 : 2))));
            CollectionAssert.AreEqual(new[]
            {
                "gac_spt_start_001", "gac_spt_page1_r_001", "gac_spt_page2_sr_001", "gac_spt_result_001"
            }, ten.Select(cut => Name(cut.AssetKey)).ToArray());
            Assert.AreEqual(5, ten[1].Cards.Count);
            Assert.AreEqual(5, ten[2].Cards.Count);
            Assert.AreEqual(1, ten[1].PageRarity);
            Assert.AreEqual(2, ten[2].PageRarity);

            var eleven = SupportGachaSequence.Build(SupportGachaPreviewRequest.Eleven(
                Enumerable.Range(0, 11).Select(i => Card(10001 + i, i == 10 ? 3 : 1))));
            CollectionAssert.AreEqual(new[]
            {
                "gac_spt_start_011", "gac_spt_page1_r_011", "gac_spt_page2_r_011",
                "gac_spt_page2_more_011", "gac_spt_result_011"
            }, eleven.Select(cut => Name(cut.AssetKey)).ToArray());
            Assert.AreEqual(-1, eleven[3].PageRarity);
            Assert.AreEqual(1, eleven[3].Cards.Count);
        }

        [Test]
        public void PageRarityUsesTheHighestCardOnThatPage()
        {
            var request = SupportGachaPreviewRequest.Ten(new[]
            {
                Card(1, 1), Card(2, 1), Card(3, 2), Card(4, 1), Card(5, 1),
                Card(6, 1), Card(7, 1), Card(8, 1), Card(9, 1), Card(10, 3)
            });
            var cuts = SupportGachaSequence.Build(request);
            Assert.AreEqual("gac_spt_page1_sr_001", Name(cuts[1].AssetKey));
            Assert.AreEqual("gac_spt_page2_ssr_001", Name(cuts[2].AssetKey));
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