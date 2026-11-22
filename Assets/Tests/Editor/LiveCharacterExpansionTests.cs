using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveCharacterExpansionTests
    {
        static LiveSettingsData Settings(string rows)
            => LiveSettingsParser.Parse("id,type,param1,param2,param3,param4,param5\n" + rows);

        static DataRow Row(params object[] values)
        {
            var table = new DataTable();
            for (int i = 0; i < values.Length; i += 2) table.Columns.Add((string)values[i], typeof(int));
            return table.Rows.Add(values.Where((value, index) => index % 2 == 1).ToArray());
        }

        static DataRow Dress(int id, int owner = 0, int colors = 0, int body = 3, int sub = 1,
            int setting = 0, int head = 0, int gender = 0, int shape = 0)
            => Row("id", id, "chara_id", owner, "color_num", colors, "body_type", body,
                "body_type_sub", sub, "body_setting", setting, "head_sub_id", head,
                "use_gender", gender, "body_shape", shape, "tail_model_id", -1,
                "tail_model_sub_id", 0, "use_live", 1);

        static DataRow Chara(int id) => Row("id", id, "skin", 1, "height", 1, "shape", 0, "bust", 2, "sex", 2, "personal_dress", 0);

        [Test]
        public void NoExpansionDoesNotUseWorksheetMotionCount()
        {
            // Extra motion groups select clips, NOT extra actors. Capacity is also not a roster target.
            var plan = LiveCharacterExpansion.Resolve(Settings("1,0,Cutt_son1174\n"), new[] { 1001, 1002, 1003, 1004, 1005 }, 20);
            Assert.That(plan.Select(member => member.SourceIndex), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));
        }

        [Test]
        public void Authored1174AppendsOnlySourcesZeroAndOne()
        {
            // Installed Live/Settings/1174.csv lines6/7 (source SHA256 64003f25e4978dcd...):
            // 5,13,0,,,, / 6,13,1,,,,. Five base slots plus TWO native expansions.
            var plan = LiveCharacterExpansion.Resolve(Settings("5,13,0,,,,\n6,13,1,,,,\n"),
                new[] { 1001, 1002, 1003, 1004, 1005 }, 20);
            Assert.That(plan.Select(member => member.SourceIndex), Is.EqualTo(new[] { 0, 1, 2, 3, 4, 0, 1 }));
            Assert.That(plan.All(member => member.DressOverride == null), Is.True);
            Assert.That(plan[5].Row.LineNumber, Is.EqualTo(2));
        }

        [Test]
        public void Authored1157MakesTenActorsNotElevenMotionGroups()
        {
            // Live/Settings/1157.csv lines7/8: primary90[CharaID], fallback7:00.
            var rows = new Dictionary<int, DataRow> { { 901080, Dress(901080, 1080, body: 230, sub: 90) }, { 7, Dress(7, colors: 4) } };
            var plan = LiveCharacterExpansion.Resolve(Settings("6,13,0,90[CharaID],7:00,,\n7,13,1,90[CharaID],7:00,,\n"),
                new[] { 1080, 1100, 1003, 1099, 1026, 1106, 1001, 1002 }, 20,
                id => rows.TryGetValue(id, out var row) ? row : null);
            Assert.That(plan.Count, Is.EqualTo(10));
            Assert.That(plan[8].SourceIndex, Is.EqualTo(0));
            Assert.That(plan[8].DressOverride.DressId, Is.EqualTo(901080));
            Assert.That(plan[8].DressOverride.DressColorId, Is.EqualTo(-1));
            Assert.That(plan[9].SourceIndex, Is.EqualTo(1));
            Assert.That(plan[9].DressOverride.DressId, Is.EqualTo(7));
            Assert.That(plan[9].DressOverride.DressColorId, Is.Zero);
        }

        [Test]
        public void CsvOrderAndDuplicateSourcesArePreservedWithoutRecursingIntoAppendedSlots()
        {
            var plan = LiveCharacterExpansion.Resolve(Settings("8,13,1\n2,13,1\n1,13,0\n9,13,2\n10,13,-1\n"),
                new[] { 1001, 1002 }, 20);
            Assert.That(plan.Select(member => member.SourceIndex), Is.EqualTo(new[] { 0, 1, 1, 1, 0 }));
        }

        [Test]
        public void NativeCapacityGuardSkipsEntireExpansionBeforeLabelsAreResolved()
        {
            var plan = LiveCharacterExpansion.Resolve(Settings("1,13,0,[CharaID]01\n2,13,-1\n"), new[] { 1001, 1002 }, 3);
            Assert.That(plan.Count, Is.EqualTo(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => LiveCharacterExpansion.Resolve(Settings("1,0,cutt"), new[] { 1001, 1002 }, 1));
        }

        [Test]
        public void MissingRawDressContextFailsBeforeAnyModelLoading()
        {
            Assert.Throws<NotSupportedException>(() => LiveCharacterExpansion.Resolve(Settings("1,13,0,90[CharaID],7:00"), new[] { 1080 }, 20));
            Assert.Throws<NotSupportedException>(() => LiveCharacterExpansion.Resolve(Settings("1,13,bogus"), new[] { 1080 }, 20));
            Assert.Throws<NotSupportedException>(() => LiveCharacterExpansion.Resolve(Settings("1,13,0,,,unexpected"), new[] { 1080 }, 20));
        }

        [Test]
        public void InvalidOrWrongOwnerPrimaryTriesAuthoredFallbackThenKeepsOriginal()
        {
            var wrong = Dress(901001, 1001);
            var common = Dress(7, colors: 4);
            Func<int, DataRow> read = id => id == 901001 ? wrong : id == 7 ? common : null;
            Assert.That(LiveCharacterExpansion.ResolveDress("901001", "7:2", 1002, read).DressId, Is.EqualTo(7));
            Assert.That(LiveCharacterExpansion.ResolveDress("901001", "7:2", 1002, read).DressColorId, Is.EqualTo(2));
            Assert.That(LiveCharacterExpansion.ResolveDress("missing", "0", 1002, read), Is.Null);
            Assert.That(LiveCharacterExpansion.ResolveDress("[charaid]01", "", 1002, read), Is.Null, "Token matching is case-sensitive natively.");
        }

        [TestCase("7", 0)]
        [TestCase("7:3", 3)]
        [TestCase("7:3:ignored", 3)]
        [TestCase("7:4", 0)]
        [TestCase("7:-1", 0)]
        [TestCase("7:bad", 0)]
        public void NativeColorUsesOnlyValidAuthoredSecondField(string label, int expected)
        {
            Assert.That(LiveCharacterExpansion.ResolveDress(label, "", 1001, id => Dress(7, colors: 4)).DressColorId, Is.EqualTo(expected));
        }

        [Test]
        public void PrimarySuccessDoesNotReadFallbackAndUncoloredSentinelIsMinusOne()
        {
            var requested = new List<int>();
            var selected = LiveCharacterExpansion.ResolveDress("90[CharaID]", "7:00", 1080,
                id => { requested.Add(id); return Dress(id, 1080); });
            Assert.That(requested, Is.EqualTo(new[] { 901080 }));
            Assert.That(selected.DressColorId, Is.EqualTo(-1));
        }

        [Test]
        public void SuccessfulDressOverrideUsesItsOwnBodyAndHeadInsteadOfSourceCostume()
        {
            var selected = LiveCharacterExpansion.ResolveDress("90[CharaID]", "7:00", 1099,
                id => Dress(id, 1099, body: 230, sub: 90, head: 90));
            var model = LiveExpansionModelResolver.Resolve(selected, 1099, Chara(1099), _ => true);
            Assert.That(model.CostumeId, Is.EqualTo("90"));
            Assert.That(model.HeadCostumeId, Is.EqualTo("90"));
            Assert.That(model.RequiredAssetKeys, Does.Contain("3d/chara/body/bdy1099_90/pfb_bdy1099_90"));
            Assert.That(model.RequiredAssetKeys, Does.Contain("3d/chara/head/chr1099_90/pfb_chr1099_90"));
        }

        [Test]
        public void MissingPrimaryModelDoesNotFallBackToAnotherDressOrDefaultHead()
        {
            var selected = LiveCharacterExpansion.ResolveDress("90[CharaID]", "7:00", 1099,
                id => Dress(id, 1099, body: 230, sub: 90, head: 90));
            Assert.Throws<InvalidOperationException>(() => LiveExpansionModelResolver.Resolve(selected, 1099, Chara(1099), _ => false));
            Assert.Throws<InvalidOperationException>(() => LiveExpansionModelResolver.Resolve(selected, 1099, Chara(1099), key => !key.Contains("chr1099_90")));
        }

        [Test]
        public void CommonDressUsesNativeGenderAndShapeNotDressIdAsBodyId()
        {
            var selected = LiveCharacterExpansion.ResolveDress("6", "", 1001, id => Dress(6, gender: 1, shape: 1));
            var model = LiveExpansionModelResolver.Resolve(selected, 1001, Chara(1001), _ => true);
            Assert.That(model.CostumeId, Is.EqualTo("0003_01_05"));
            Assert.That(model.HeadCostumeId, Is.EqualTo("00"));
            Assert.That(model.RequiredAssetKeys, Does.Contain("3d/chara/body/bdy0003_01/pfb_bdy0003_01_05_1_0_2"));
        }

        [Test]
        public void FallbackColorDressUsesSelectedDiffuseAndNativeSharedBaseControl()
        {
            var selected = LiveCharacterExpansion.ResolveDress("absent", "7:3", 1001,
                id => Dress(7, colors: 4, body: 6, sub: 0, setting: 2));
            var model = LiveExpansionModelResolver.Resolve(selected, 1001, Chara(1001), _ => true);
            Assert.That(model.CostumeId, Is.EqualTo("0006_00_00"));
            Assert.That(model.BodyTextureKeys, Does.Contain("3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_1_2_03_diff"));
            Assert.That(model.BodyTextureKeys, Does.Contain("3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_1_2_03_shad_c"));
            Assert.That(model.BodyTextureKeys, Does.Contain("3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_0_2_00_base"));
            Assert.That(model.BodyTextureKeys, Does.Contain("3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_0_2_00_ctrl"));
            Assert.That(model.BodyTextureKeys.Any(key => key.Contains("_01_diff")), Is.False);
        }

        [Test]
        public void CanonicalRosterSnapshotsCallerAndCarriesExpandedDressToResourceContext()
        {
            var character = new CharaEntry { Id = 1099, Name = "native fixture" };
            var source = new LiveCharacterLoad(0, character, "0018_00_00", "00", true, 55);
            var roster = LiveCharacterLoad.Expand(Settings("6,13,0,90[CharaID],7:00\n"), new[] { source }, 20,
                id => Dress(id, 1099, body: 230, sub: 90, head: 90), Chara, _ => true);
            character.Id = 1001;
            Assert.That(roster.Count, Is.EqualTo(2));
            Assert.That(roster[0].CharaEntry.Id, Is.EqualTo(1099));
            Assert.That(roster[0].OriginalDressId, Is.EqualTo(55));
            Assert.That(roster[0].CostumeId, Is.EqualTo("0018_00_00"));
            Assert.That(roster[1].CharaEntry.Id, Is.EqualTo(1099));
            Assert.That(roster[1].OriginalDressId, Is.EqualTo(901099));
            Assert.That(roster[1].CostumeId, Is.EqualTo("90"));
            Assert.That(roster[1].HeadCostumeId, Is.EqualTo("90"));
            Assert.That(roster[1].IsExpansion && roster[1].RequireExactModel, Is.True);
            Assert.That(roster[1].SourceIndex, Is.Zero);
        }

        [Test]
        public void CanonicalPlainExpansionRetainsExactCostumeHeadAndOriginalDress()
        {
            var source = new LiveCharacterLoad(0, new CharaEntry { Id = 1001, Name = "native fixture" }, "02", "03", true, 100102);
            var roster = LiveCharacterLoad.Expand(Settings("1,13,0\n"), new[] { source }, 20, null, null, null);
            Assert.That(roster[1].CostumeId, Is.EqualTo("02"));
            Assert.That(roster[1].HeadCostumeId, Is.EqualTo("03"));
            Assert.That(roster[1].OriginalDressId, Is.EqualTo(100102));
            Assert.That(roster[1].ExpansionModel, Is.Null);
        }

        [Test]
        public void ExplicitInitialSheetSelects3155AudioWithoutChangingLogical1155()
        {
            // Installed Live/Settings/1155.csv: 15,15,3155,0,1,,. No character selector.
            var settings = Settings("1,0,Cutt_son1155\n2,1,20007,0\n15,15,3155,0,1,,\n");
            var index = new LiveResourceIndex(Array.Empty<string>());
            var ordinary = LiveResourceResolver.Resolve(settings, 1155, index, new LiveResourceContext(false));
            var requested = LiveResourceResolver.Resolve(settings, 1155, index, new LiveResourceContext(false, sheetVariationId: 1));
            Assert.That(ordinary.SheetVariationId, Is.Zero);
            Assert.That(ordinary.MusicResourceId, Is.EqualTo(1155));
            Assert.That(requested.SheetVariationId, Is.EqualTo(1));
            Assert.That(requested.MusicResourceId, Is.EqualTo(3155));
            Assert.That(requested.Settings, Is.SameAs(settings));
        }
    }
}
