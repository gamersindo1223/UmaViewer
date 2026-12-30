using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaModelResolverTests
    {
        // Synthetic identities deliberately do not encode a body subtype or dress relationship.
        const int TemplateOwner = 8101;
        const int TargetCharacter = 8202;
        const int TemplateDress = 705001;
        const int EquivalentDress = 706009;
        DataTable dresses;
        List<CharaEntry> characters;
        List<DataRow> charaRows;
        Dictionary<string, UmaDatabaseEntry> assets;

        [SetUp]
        public void SetUp()
        {
            dresses = Table("id", "chara_id", "body_type", "body_type_sub", "head_sub_id",
                "tail_model_id", "tail_model_sub_id", "body_setting", "body_shape", "use_gender");
            characters = new List<CharaEntry>
            {
                new CharaEntry { Id = TargetCharacter, Name = "Synthetic target" }
            };
            var charas = Table("id", "sex", "height", "shape", "bust");
            charaRows = new List<DataRow> { charas.Rows.Add(TargetCharacter, 1, 2, 0, 3) };
            assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        }

        [Test]
        public void CrossOwnerTemplateProjectsExactTargetRowAndPreservesAuthoredIdentityWithoutMutation()
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            Dress(706008, TargetCharacter, bodySub: 2); // Earlier target row is not equivalent.
            var equivalent = Dress(EquivalentDress, TargetCharacter);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);
            string body = SpecialBodyKey(TargetCharacter, 0);
            AddAsset("synthetic/body-material");
            assets[body].Prerequisites = "synthetic/body-material";
            var dressSnapshot = dresses.Rows.Cast<DataRow>().Select(row => row.ItemArray).ToArray();
            var charaSnapshot = charaRows[0].ItemArray;
            int assetCount = assets.Count;

            var result = ResolveAuthored(authored);

            Assert.That(result.Character, Is.SameAs(characters[0]));
            Assert.That(result.DressId, Is.EqualTo(EquivalentDress));
            Assert.That(result.AuthoredDressId, Is.EqualTo(TemplateDress));
            Assert.That(result.AuthoredDressCharaId, Is.EqualTo(TemplateOwner));
            Assert.That(result.CostumeId, Is.EqualTo("00"));
            Assert.That(result.HeadCostumeId, Is.EqualTo("00"));
            Assert.That(result.HasTail, Is.True);
            Assert.That(result.RequiredAssets.Select(entry => entry.Name), Does.Contain(body));
            Assert.That(result.RequiredAssets.Select(entry => entry.Name), Does.Contain("synthetic/body-material"));
            Assert.That(result.RequiredAssets.Count, Is.EqualTo(6));
            for (int i = 0; i < dressSnapshot.Length; i++)
                Assert.That(dresses.Rows[i].ItemArray, Is.EqualTo(dressSnapshot[i]));
            Assert.That(charaRows[0].ItemArray, Is.EqualTo(charaSnapshot));
            Assert.That(equivalent["chara_id"], Is.EqualTo(TargetCharacter));
            Assert.That(assets.Count, Is.EqualTo(assetCount));
            Assert.That(assets.Values.All(entry => entry.CachedPrerequisites == null), Is.True);
        }

        [Test]
        public void OrdinaryResolveStillRejectsCrossOwnerSpecialDress()
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            Dress(EquivalentDress, TargetCharacter);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<InvalidOperationException>(() =>
                GachaModelResolver.Resolve(TargetCharacter, authored, 0, characters, charaRows, assets));

            Assert.That(error.Message, Is.EqualTo("Exclusive dress belongs to another character."));
            Assert.That(ResolveAuthored(authored).DressId, Is.EqualTo(EquivalentDress));
        }

        [TestCase("body_type", 101)]
        [TestCase("body_type_sub", 1)]
        [TestCase("head_sub_id", 1)]
        [TestCase("tail_model_id", 8203)]
        [TestCase("tail_model_sub_id", -1)]
        [TestCase("body_setting", 1)]
        [TestCase("body_shape", 1)]
        [TestCase("use_gender", 1)]
        public void CrossOwnerProjectionRequiresEveryModelField(string field, int differentValue)
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            var nearMatch = Dress(EquivalentDress, TargetCharacter);
            nearMatch[field] = differentValue;
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<InvalidOperationException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Does.Contain("Missing exact target-owned"));
            Assert.That(error.Message, Does.Contain("authored dress " + TemplateDress));
            Assert.That(error.Message, Does.Contain("owner " + TemplateOwner));
            Assert.That(error.Message, Does.Contain("target character " + TargetCharacter));
            Assert.That(error.Message, Does.Contain(field + "="));
        }

        [Test]
        public void CrossOwnerProjectionCannotUseAnotherOwnersEquivalentOrInventTargetRowFromAssets()
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            Dress(706010, TemplateOwner + 1);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<InvalidOperationException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Does.Contain("Missing exact target-owned"));
            Assert.That(error.Message, Does.Contain("matching dress IDs: []"));
        }

        [Test]
        public void CrossOwnerProjectionRejectsAmbiguousEquivalentsInsteadOfPreferringFirstOrAvailable()
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            Dress(706010, TargetCharacter);
            Dress(EquivalentDress, TargetCharacter);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<InvalidOperationException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Does.Contain("Ambiguous exact target-owned"));
            Assert.That(error.Message, Does.Contain("authored dress " + TemplateDress));
            Assert.That(error.Message, Does.Contain("matching dress IDs: [706009, 706010]"));
        }

        [Test]
        public void CrossOwnerProjectionStillRequiresExactTargetAssets()
        {
            var authored = Dress(TemplateDress, TemplateOwner);
            Dress(EquivalentDress, TargetCharacter);
            AddSpecialBody(TemplateOwner, 0); // The authored owner's body is not a fallback.
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<InvalidOperationException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Does.Contain(SpecialBodyKey(TargetCharacter, 0)));
        }

        [TestCase(100, 0, 80, 0, "00", "80")]
        [TestCase(100, 7, 3, 1, "07", "03")]
        [TestCase(101, 12, 5, 3, "12", "05")]
        public void SameOwnerVariantsKeepAuthoredRowAndBodySubtypeIndependentOfHead(int bodyType,
            int bodySub, int head, int setting, string expectedCostume, string expectedHead)
        {
            var authored = Dress(TemplateDress, TargetCharacter, bodyType, bodySub, head, setting: setting);
            Dress(EquivalentDress, TargetCharacter, bodyType, bodySub, head, setting: setting);
            AddSpecialBody(TargetCharacter, bodySub);
            AddHead(TargetCharacter, head);

            var result = ResolveAuthored(authored, 0, true);

            Assert.That(result.DressId, Is.EqualTo(TemplateDress), "Same-owner rows need no equivalent lookup.");
            Assert.That(result.AuthoredDressId, Is.EqualTo(TemplateDress));
            Assert.That(result.AuthoredDressCharaId, Is.EqualTo(TargetCharacter));
            Assert.That(result.CostumeId, Is.EqualTo(expectedCostume));
            Assert.That(result.HeadCostumeId, Is.EqualTo(expectedHead));
            Assert.That(result.RequiredAssets.Select(entry => entry.Name),
                Does.Contain(SpecialBodyKey(TargetCharacter, bodySub)));
        }

        [TestCase(false, 9, true, 9)]
        [TestCase(false, 9, false, 9)]
        [TestCase(false, 0, true, 4)]
        [TestCase(false, 0, false, 0)]
        [TestCase(true, 9, true, 9)]
        [TestCase(true, 9, false, 9)]
        [TestCase(true, 0, true, 4)]
        [TestCase(true, 0, false, 0)]
        public void HeadPrecedenceUsesNonzeroExplicitBeforeAuthoredDress(bool crossOwner,
            int requestedHead, bool useDressHead, int expectedHead)
        {
            var authored = Dress(TemplateDress, crossOwner ? TemplateOwner : TargetCharacter, head: 4);
            if (crossOwner) Dress(EquivalentDress, TargetCharacter, head: 4);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, expectedHead); // No alternate head exists to hide a wrong choice.

            var result = ResolveAuthored(authored, requestedHead, useDressHead);

            Assert.That(result.HeadCostumeId, Is.EqualTo(Digits(expectedHead)));
            Assert.That(result.CostumeId, Is.EqualTo("00"));
        }

        [TestCase(9, true, 9)]
        [TestCase(0, false, 0)]
        public void UnusedAuthoredHeadIsNotReadForSameOwner(int requestedHead, bool useDressHead, int expectedHead)
        {
            var authored = Dress(TemplateDress, TargetCharacter);
            authored["head_sub_id"] = DBNull.Value;
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, expectedHead);

            Assert.That(ResolveAuthored(authored, requestedHead, useDressHead).HeadCostumeId,
                Is.EqualTo(Digits(expectedHead)));
        }

        [TestCase(-1, true, 4)]
        [TestCase(-1, false, 4)]
        [TestCase(0, true, -1)]
        public void NegativeEffectiveHeadNeverFallsBack(int requestedHead, bool useDressHead, int authoredHead)
        {
            var authored = Dress(TemplateDress, TargetCharacter, head: authoredHead);
            AddSpecialBody(TargetCharacter, 0);
            AddHead(TargetCharacter, 0);

            var error = Assert.Throws<NotSupportedException>(() => ResolveAuthored(authored, requestedHead, useDressHead));

            Assert.That(error.Message, Does.Contain("head subtype"));
        }

        [Test]
        public void CommonDressStaysOnExistingBodyPathWithoutProjection()
        {
            var authored = Dress(TemplateDress, 0, bodyType: 11, bodySub: 2, head: 4);
            AddAsset("3d/chara/body/bdy0011_02/pfb_bdy0011_02_00_2_0_3");
            AddHead(TargetCharacter, 4);

            var result = ResolveAuthored(authored, 0, true);

            Assert.That(result.DressId, Is.EqualTo(TemplateDress));
            Assert.That(result.AuthoredDressCharaId, Is.EqualTo(0));
            Assert.That(result.CostumeId, Is.EqualTo("0011_02_00"));
            Assert.That(result.HeadCostumeId, Is.EqualTo("04"));
        }

        [Test]
        public void ReplayAdapterDoesNotPermitPersonalCommonBody()
        {
            var authored = Dress(TemplateDress, TemplateOwner, bodyType: 11);
            Dress(EquivalentDress, TargetCharacter, bodyType: 11);

            var error = Assert.Throws<NotSupportedException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Is.EqualTo("Unresolved personal common body."));
        }

        [Test]
        public void ProjectedDressRetainsStrictTailOverrideValidation()
        {
            var authored = Dress(TemplateDress, TemplateOwner, tail: 17);
            Dress(EquivalentDress, TargetCharacter, tail: 17);

            var error = Assert.Throws<NotSupportedException>(() => ResolveAuthored(authored));

            Assert.That(error.Message, Does.Contain("dress-specific tail override"));
        }

        [Test]
        public void MissingCutInActorClosureCollectsUninstalledSpecialBodyAndDependencies()
        {
            const string body = "3d/chara/body/bdy9001_00/pfb_bdy9001_00";
            const string bust = "3d/chara/body/bdy9001_00/clothes/pfb_bdy9001_00_bust_cloth00";
            const string local = "3d/chara/body/bdy9001_00/clothes/pfb_bdy9001_00_cloth00";
            const string nonBundle = "sound/c/snd_voi_cutin_9001.awb";
            assets[body] = new UmaDatabaseEntry { Name = body, Url = "11", Prerequisites = bust + ";" + local + ";" + nonBundle };
            assets[bust] = new UmaDatabaseEntry { Name = bust, Url = "22" };
            assets[local] = new UmaDatabaseEntry { Name = local, Url = "33" };
            assets[nonBundle] = new UmaDatabaseEntry { Name = nonBundle, Url = "44" };

            var missing = GachaReplaySession.CollectMissingBundleClosure(new[] { body }, assets,
                entry => entry.Url == "33");

            Assert.That(missing.Select(e => e.Name), Is.EquivalentTo(new[] { body, bust }));
        }

        [Test]
        public void PersonalityMotionKeyCollectionResolvesTypeAndFallsBackToType00()
        {
            const string type02 = "3d/motion/gacha/anm_gac_type02_body";
            const string type00Face = "3d/motion/gacha/anm_gac_type00_face";
            assets[type02] = new UmaDatabaseEntry { Name = type02, Url = "aa" };
            assets[type00Face] = new UmaDatabaseEntry { Name = type00Face, Url = "bb" };
            var group = new Gallop.CutIn.Cutt.TimelineCharacterGroupData
            {
                _characterMotionKeys = new Gallop.CutIn.Cutt.TimelineKeyCharacterMotionDataList
                {
                    thisList = new List<Gallop.CutIn.Cutt.TimelineKeyCharacterMotionData>
                    {
                        new Gallop.CutIn.Cutt.TimelineKeyCharacterMotionData
                        {
                            _isUseTypeMotion = true,
                            _bodyClipName = "3d/Motion/Gacha/anm_gac_type00_body",
                            _facialClipName = "3d/Motion/Gacha/anm_gac_type00_face"
                        }
                    }
                }
            };
            var data = UnityEngine.ScriptableObject.CreateInstance<Gallop.CutIn.Cutt.CutInTimelineData>();
            data.SkillSettings = new Gallop.CutIn.Cutt.SkillCutSettings { CharaTypeRule = 1, CutId = 1 };
            try
            {
                var keys = GachaReplaySession.CollectPersonalityMotionKeys(group, new CharaEntry { Id = TargetCharacter },
                    data, assets, (chara, scene, cut, index) => 2, false).ToArray();
                Assert.That(keys, Is.EquivalentTo(new[] { type02, type00Face }));
            }
            finally { UnityEngine.Object.DestroyImmediate(data); }
        }

        GachaModelSelection ResolveAuthored(DataRow authored, int requestedHead = 0, bool useDressHead = false)
            => GachaModelResolver.ResolveAuthored(TargetCharacter, authored, requestedHead, useDressHead,
                dresses.Rows.Cast<DataRow>().ToArray(), characters, charaRows, assets);

        DataRow Dress(int id, int owner, int bodyType = 100, int bodySub = 0, int head = 0,
            int tail = -1, int tailSub = 0, int setting = 0, int shape = 0, int useGender = 0)
            => dresses.Rows.Add(id, owner, bodyType, bodySub, head, tail, tailSub, setting, shape, useGender);

        static DataTable Table(params string[] fields)
        {
            var table = new DataTable();
            foreach (string field in fields) table.Columns.Add(field, typeof(int));
            return table;
        }

        static string Digits(int value) => value.ToString("D2", CultureInfo.InvariantCulture);
        static string SpecialBodyKey(int character, int sub)
            => $"3d/chara/body/bdy{character}_{Digits(sub)}/pfb_bdy{character}_{Digits(sub)}";

        void AddSpecialBody(int character, int sub)
        {
            string stem = $"bdy{character}_{Digits(sub)}";
            AddAsset(SpecialBodyKey(character, sub));
            AddAsset($"3d/chara/body/{stem}/clothes/pfb_{stem}_cloth00");
            AddAsset($"3d/chara/body/{stem}/clothes/pfb_{stem}_bust_cloth00");
        }

        void AddHead(int character, int sub)
        {
            string stem = $"chr{character}_{Digits(sub)}";
            AddAsset($"3d/chara/head/{stem}/pfb_{stem}");
            AddAsset($"3d/chara/head/{stem}/clothes/pfb_{stem}_cloth00");
        }

        // No Config, file paths, downloads or Unity objects: only the supplied index is consulted.
        void AddAsset(string key)
            => assets[key] = new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt };
    }
}
