using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveModelPlanTests
    {
        internal static DataRow Row(params object[] pairs)
        {
            var table = new DataTable();
            for (int i = 0; i < pairs.Length; i += 2) table.Columns.Add((string)pairs[i], pairs[i + 1].GetType());
            return table.Rows.Add(pairs.Where((value, i) => (i & 1) == 1).ToArray());
        }
        internal static DataRow Chara(int id = 1001, int personal = 0) => Row("id", id, "sex", 1, "height", 1,
            "shape", 0, "bust", 2, "skin", 1, "socks", 3, "scale", 158, "personal_dress", personal,
            "tail_model_id", -1, "attachment_model_id", -1);
        internal static DataRow Dress(int id = 7, int body = 6, int sub = 0, int setting = 2, int owner = 0,
            int head = 0, int tail = -1, int tailSub = -1)
            => Row("id", id, "body_type", body, "body_type_sub", sub, "body_setting", setting, "chara_id", owner,
                "head_sub_id", head, "tail_model_id", tail, "tail_model_sub_id", tailSub,
                "color_num", 4, "use_gender", 0, "body_shape", 0, "use_live", 1, "is_wet", 0, "is_dirt", 0);
        internal static Dictionary<string, UmaDatabaseEntry> BaseAssets(params string[] extra)
        {
            var keys = new List<string> { "3d/chara/body/bdy0006_00/pfb_bdy0006_00_00_1_0_2", "3d/chara/head/chr1001_00/pfb_chr1001_00" };
            for (int color = 0; color < 4; color++)
                foreach (string role in new[] { "diff", "shad_c" }) keys.Add($"3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_1_2_{color:D2}_{role}");
            foreach (string role in new[] { "base", "ctrl" }) keys.Add($"3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_0_2_00_{role}");
            keys.AddRange(extra);
            return keys.Distinct().ToDictionary(key => key, key => new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt }, StringComparer.Ordinal);
        }
        internal static LiveActorSelection Selection(int dress = 7, int color = 2, int second = -1, int secondColor = -1,
            int head = -1, int secondHead = -1, int vocal = 0)
            => new LiveActorSelection(0, 1001, 0, new[] { dress, second }, new[] { color, secondColor }, new[] { head, secondHead }, vocal);

        [Test]
        public void PositiveSecondaryBuildsTwoCompleteImmutableModelsWithIndependentColorsHeadsAndVocal()
        {
            var dress = Dress(); var second = Dress(100102, 101, 2, 0, 1001, 2);
            var chara = Chara(); var assets = BaseAssets("3d/chara/body/bdy1001_02/pfb_bdy1001_02", "3d/chara/head/chr1001_02/pfb_chr1001_02");
            var plan = LiveNativeModelResolver.Resolve(Selection(second: 100102, secondColor: 3, vocal: 1077),
                new LiveModelDataSource(new[] { dress, second }, new[] { chara }, assets));
            dress["body_type"] = 999; second["head_sub_id"] = 90; chara["skin"] = 3;
            Assert.That(plan.Models.Count, Is.EqualTo(2));
            Assert.That(plan.Models.Select(model => model.DressId), Is.EqualTo(new[] { 7, 100102 }));
            Assert.That(plan.Models[1].HeadSubId, Is.EqualTo(2));
            Assert.That(plan.Models[1].AuthoredDressColor, Is.EqualTo(3));
            Assert.That(plan.Context.VocalCharacterId, Is.EqualTo(1077));
            Assert.That(plan.Context.Skin, Is.EqualTo(1));
            Assert.That(plan.Models[0].Textures.Single(t => t.Role == LiveNativeTextureRole.Diffuse && t.Target == LiveModelTextureTarget.Body).DryKey,
                Does.EndWith("_02_diff"));
            Assert.That(plan.Models[1].Textures, Is.Empty, "Special body retains native embedded material texture references.");
            var row = plan.Context.CharacterData.ToDataRow(); row["skin"] = 4;
            Assert.That(plan.Context.CharacterData.Int("skin"), Is.EqualTo(1));
        }
        [TestCase(-1, 2)] [TestCase(0, 0)] [TestCase(3, 3)]
        public void HeadSentinelUsesDressButExplicitZeroDoesNot(int requested, int expected)
        {
            var assets = BaseAssets("3d/chara/body/bdy1001_02/pfb_bdy1001_02", $"3d/chara/head/chr1001_{expected:D2}/pfb_chr1001_{expected:D2}");
            var plan = LiveNativeModelResolver.Resolve(Selection(100102, head: requested), new LiveModelDataSource(
                new[] { Dress(100102, 101, 2, 0, 1001, 2) }, new[] { Chara() }, assets));
            Assert.That(plan.Models[0].HeadSubId, Is.EqualTo(expected));
        }
        [Test]
        public void MissingSecondaryResourcesFailRatherThanDiscardingOrSubstitutingOutfit()
        {
            var data = new LiveModelDataSource(new[] { Dress(), Dress(100102, 101, 2, 0, 1001, 2) }, new[] { Chara() }, BaseAssets());
            Assert.Throws<InvalidOperationException>(() => LiveNativeModelResolver.Resolve(Selection(second: 100102), data));
        }
        [TestCase(UmaFileType.sound)] [TestCase(UmaFileType.movie)]
        public void WrongNativeAssetTypeNeverPassesExactValidation(UmaFileType type)
        {
            var assets = BaseAssets(); var key = "3d/chara/body/bdy0006_00/pfb_bdy0006_00_00_1_0_2";
            assets[key].Type = type;
            Assert.Throws<InvalidOperationException>(() => LiveNativeModelResolver.Resolve(Selection(), new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets)));
        }
        [Test]
        public void AttachmentIsOptionalButMustMatchTheExactBodySubtype()
        {
            const string key = "3d/chara/attach/attach1001_00/pfb_attach1001_00_0006_00";
            var chara = Chara();
            chara["attachment_model_id"] = 0;
            var assets = BaseAssets(key + "_other");
            LiveActorPlan Resolve() => LiveNativeModelResolver.Resolve(Selection(),
                new LiveModelDataSource(new[] { Dress() }, new[] { chara }, assets));
            Assert.That(Resolve().Models[0].AssetKey(LiveModelResourceRole.Attachment), Is.Null);
            assets[key] = new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt };
            Assert.That(Resolve().RequiredAssetKeys, Does.Contain(key));
            assets[key].Type = UmaFileType.sound;
            Assert.Throws<InvalidOperationException>(() => Resolve());
        }

        [Test]
        public void InvalidOptionalEntryDoesNotLookLikeNativeAbsence()
        {
            const string cloth = "3d/chara/body/bdy0006_00/clothes/pfb_bdy0006_00_cloth00";
            var assets = BaseAssets(cloth); assets[cloth].Name = "not-the-requested-cloth";
            Assert.Throws<InvalidOperationException>(() => LiveNativeModelResolver.Resolve(Selection(), new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets)));
        }
        [Test]
        public void NativeSpecialTailUsesDressIdsAndDoesNotLoadPerCharacterCommonTailTextures()
        {
            var assets = BaseAssets("3d/chara/body/bdy1001_30/pfb_bdy1001_30", "3d/chara/tail/tail1002_30/pfb_tail1002_30");
            var data = new LiveModelDataSource(new[] { Dress(100130, 170, 30, 0, 1001, 0, 1002, 30) }, new[] { Chara() }, assets);
            var model = LiveNativeModelResolver.Resolve(Selection(100130), data).Models[0];
            Assert.That(model.TailModelId, Is.EqualTo(1002)); Assert.That(model.TailModelSubId, Is.EqualTo(30));
            Assert.That(model.AssetKey(LiveModelResourceRole.Tail), Does.Contain("tail1002_30"));
            Assert.That(model.Textures.Any(t => t.Target == LiveModelTextureTarget.Tail), Is.False);
        }
        [Test]
        public void NativePersonalBodyAddsCharacterToGeometryAndDryTextureStem()
        {
            var keys = new List<string> { "3d/chara/body/bdy0003_01_1001/pfb_bdy0003_01_1001_00_1_0_2" };
            foreach (string role in new[] { "diff", "base", "ctrl", "shad_c" })
                keys.Add("3d/chara/body/bdy0003_01_1001/textures/tex_bdy0003_01_1001_00_" + (role == "base" || role == "ctrl" ? 0 : 1) + "_2_" + role);
            var data = new LiveModelDataSource(new[] { Dress(6, 3, 1, 0) }, new[] { Chara(personal: 1) }, BaseAssets(keys.ToArray()));
            var model = LiveNativeModelResolver.Resolve(Selection(6), data).Models[0];
            Assert.That(model.Actor.IsPersonal, Is.True);
            Assert.That(model.AssetKey(LiveModelResourceRole.Body), Is.EqualTo(keys[0]));
            Assert.That(model.Textures.Select(t => t.DryKey), Is.EquivalentTo(keys.Skip(1)));
        }
        [Test]
        public void ShaderDependencyUsesItsOwnManifestType()
        {
            var assets = BaseAssets("shader"); assets["shader"].Type = UmaFileType.shader;
            assets["3d/chara/head/chr1001_00/pfb_chr1001_00"].Prerequisites = "shader";
            var plan = LiveNativeModelResolver.Resolve(Selection(), new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets));
            Assert.That(plan.RequiredAssetKeys.Count(key => key == "shader"), Is.EqualTo(1));
        }
        [Test]
        public void StaticTearTextureBelongsToPreflightWhenIndexedWithoutChangingBodyTextureBindings()
        {
            const string tear = "3d/chara/common/textures/tex_chr_tear00";
            var assets = BaseAssets(tear);
            var plan = LiveNativeModelResolver.Resolve(Selection(),
                new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets));
            Assert.That(plan.RequiredAssetKeys.Count(key => key == tear), Is.EqualTo(1));
            Assert.That(plan.Models[0].Textures.Any(texture => texture.DryKey == tear || texture.WetKey == tear), Is.False,
                "Static tears consume their own exact texture, never replace a body role.");
            assets.Remove(tear);
            var without = LiveNativeModelResolver.Resolve(Selection(),
                new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets));
            Assert.That(without.RequiredAssetKeys, Does.Not.Contain(tear));
        }
        [Test]
        public void IndexedBlinkSettingsBelongToPreflightWithoutBecomingACharacterTexture()
        {
            const string blink = "3d/Animator/ast_eyeblink_set";
            var assets = BaseAssets(blink);
            var plan = LiveNativeModelResolver.Resolve(Selection(),
                new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets));
            Assert.That(plan.RequiredAssetKeys.Count(key => key == blink), Is.EqualTo(1));
            Assert.That(plan.Models[0].Textures.Any(texture => texture.DryKey == blink || texture.WetKey == blink), Is.False);
            assets.Remove(blink);
            var absent = LiveNativeModelResolver.Resolve(Selection(),
                new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, assets));
            Assert.That(absent.RequiredAssetKeys, Does.Not.Contain(blink));
        }
        [Test]
        public void NativeExpansionWithoutOverridePreservesBothModelsAndMarksOriginalSource()
        {
            var data = new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, BaseAssets());
            var actor = LiveNativeModelResolver.Resolve(Selection(second: 7, secondColor: 3, vocal: 1002), data);
            var original = new LiveCharacterLoad(0, new CharaEntry { Id = 1001, Name = "fixture" }, actor);
            var expanded = LiveCharacterLoad.Expand(LiveSettingsParser.Parse("id,type,param1,param2,param3\n1,13,0,,\n"), new[] { original }, 20, data);
            Assert.That(expanded.Count, Is.EqualTo(2));
            Assert.That(expanded[1].ActorPlan.Context.Selection.Source, Is.EqualTo(LiveActorSource.Expansion));
            Assert.That(expanded[1].ActorPlan.Context.Selection.SourceIndex, Is.Zero);
            Assert.That(expanded[1].ActorPlan.Models.Select(model => model.DressColor), Is.EqualTo(new[] { 2, 3 }));
            Assert.That(expanded[1].VocalCharacterId, Is.EqualTo(1002));
            Assert.That(original.ActorPlan.Context.Selection.Source, Is.EqualTo(LiveActorSource.Snapshot));
        }
        [TestCase(7, "0006_00_00")]
        public void OrdinarySelectorResolvesNativePlanBeforeExpansion(int dressId, string costume)
        {
            var go = new GameObject("Selector");
            try
            {
                var selector = go.AddComponent<LiveCharacterSelect>(); selector.CharaEntry = new CharaEntry { Id = 1001, Name = "A" };
                selector.CostumeId = costume; selector.HeadCostumeId = "00"; selector.OriginalDressId = dressId;
                var result = LiveCharacterLoad.ResolveSelection(0, selector, new LiveModelDataSource(new[] { Dress() }, new[] { Chara() }, BaseAssets()));
                Assert.That(result.ActorPlan, Is.Not.Null);
                Assert.That(result.ActorPlan.Context.Selection.DressColors[0], Is.EqualTo(-1));
                selector.CostumeId = "bad";
                Assert.That(result.CostumeId, Is.EqualTo(costume));
                Assert.Throws<InvalidOperationException>(() => LiveCharacterLoad.Expand(LiveSettingsParser.Parse("id,type,param1\n"), new[] { result }, 20, null, null, null));
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
