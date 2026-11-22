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
    public class LiveBodyTextureBindingTests
    {
        readonly List<Object> owned = new List<Object>();
        UmaViewerBuilder previousBuilder;
        string previousPalette;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        static DataRow Row(params object[] values)
        {
            var table = new DataTable();
            for (int i = 0; i < values.Length; i += 2) table.Columns.Add((string)values[i], typeof(int));
            return table.Rows.Add(values.Where((v, i) => i % 2 == 1).ToArray());
        }
        static DataRow Character(int id) => Row("id", id, "skin", 1, "height", 1, "shape", 0, "bust", 2, "sex", 1, "personal_dress", 0);
        static DataRow Dress(int id = 7) => Row("id", id, "chara_id", 0, "color_num", 4, "body_type", 6,
            "body_type_sub", 0, "body_setting", 2, "head_sub_id", 0, "use_gender", 0, "body_shape", 0,
            "tail_model_id", -1, "tail_model_sub_id", 0, "use_live", 1);
        static DataRow RosterRow(int position, int character, int color) => Row("music_id", 7331,
            "position_id", position, "chara_type", 1, "chara_id", character, "dress_id", 7,
            "dress_color", color, "second_dress_id", -1, "second_dress_color", 0,
            "resolved_dress_id", 7, "dress_chara_id", 0, "body_type", 6, "body_type_sub", 0,
            "body_setting", 2, "body_shape", 0, "use_gender", 0, "head_sub_id", 0,
            "dress_tail_model_id", -1, "dress_tail_model_sub_id", 0, "color_num", 4);
        static string Key(int skin, int color, string role)
            => $"3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_{skin}_2_{color:D2}_{role}";
        static Dictionary<string, UmaDatabaseEntry> Assets()
        {
            var result = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            Action<string> add = key => result.Add(key, new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt });
            add("3d/chara/body/bdy0006_00/pfb_bdy0006_00_00_1_0_2");
            foreach (int id in new[] { 1001, 1002 })
            {
                add($"3d/chara/head/chr{id}_00/pfb_chr{id}_00");
                add($"3d/chara/head/chr{id}_00/clothes/pfb_chr{id}_00_cloth00");
            }
            for (int color = 0; color < 4; color++)
                foreach (string role in new[] { "diff", "shad_c" }) { add(Key(1, color, role)); add(Key(1, color, role) + "_wet"); }
            foreach (string role in new[] { "base", "ctrl" }) { add(Key(0, 0, role)); add(Key(0, 0, role) + "_wet"); }
            return result;
        }
        [SetUp]
        public void SetUp()
        {
            previousBuilder = UmaViewerBuilder.Instance;
            previousPalette = UmaViewerUI.CurrentSelectedColorSetId;
        }
        [TearDown]
        public void TearDown()
        {
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear(); UmaViewerBuilder.Instance = previousBuilder; UmaViewerUI.CurrentSelectedColorSetId = previousPalette;
        }
        MeshRenderer Renderer(GameObject body, string name, int count = 1)
        {
            var go = Own(new GameObject(name)); go.transform.SetParent(body.transform, false);
            var renderer = go.AddComponent<MeshRenderer>();
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            Assert.That(shader, Is.Not.Null);
            renderer.sharedMaterials = Enumerable.Range(0, count).Select(i => Own(new Material(shader) { name = "fixture" + i })).ToArray();
            return renderer;
        }
        UmaContainerCharacter Container(LiveBodyTexturePlan plan, Dictionary<string, Texture2D> textures,
            out MeshRenderer bodyRenderer)
        {
            var go = Own(new GameObject("Actor")); var c = go.AddComponent<UmaContainerCharacter>();
            c.IsGeneric = true; c.IsLive = true; c.ExactLiveBodyTextures = plan;
            c.Body = Own(new GameObject("OwnedBody")); c.Body.transform.SetParent(go.transform, false);
            bodyRenderer = Renderer(c.Body, "M_Body");
            foreach (var pair in textures)
                c.GenericBodyTextures.Add(pair.Value, new UmaDatabaseEntry { Name = pair.Key, Type = UmaFileType._3d_cutt });
            return c;
        }
        Dictionary<string, Texture2D> Textures(IEnumerable<string> keys)
            => keys.Distinct().ToDictionary(key => key, key => Own(new Texture2D(1, 1) { name = key.Substring(key.LastIndexOf('/') + 1) }));
        void Bind(UmaContainerCharacter c)
        {
            c.ApplyBodyTextureBindings();
            foreach (var renderer in c.Body.GetComponentsInChildren<Renderer>(true))
                foreach (var material in renderer.sharedMaterials) if (!owned.Contains(material)) owned.Add(material);
        }
        static void AssertRoles(Material material, Dictionary<string, Texture2D> textures, int color)
        {
            Assert.That(material.GetTexture("_MainTex"), Is.SameAs(textures[Key(1, color, "diff")]));
            Assert.That(material.GetTexture("_ToonMap"), Is.SameAs(textures[Key(1, color, "shad_c")]));
            Assert.That(material.GetTexture("_TripleMaskMap"), Is.SameAs(textures[Key(0, 0, "base")]));
            Assert.That(material.GetTexture("_OptionMaskMap"), Is.SameAs(textures[Key(0, 0, "ctrl")]));
        }
        [Test]
        public void StrictRosterThroughSelectorSnapshotBindsTwoDifferentActualRendererColors()
        {
            var rows = new[] { RosterRow(1, 1001, 1), RosterRow(2, 1002, 3) };
            var sourceRows = rows.Select(row => row.ItemArray.ToArray()).ToArray();
            var assets = Assets();
            var roster = LiveReferenceRoster.BuildRoster(LiveReferenceRosterRequest.Recommended(7331, 2), rows,
                new[] { new CharaEntry { Id = 1001, Name = "A" }, new CharaEntry { Id = 1002, Name = "B" } },
                new[] { Character(1001), Character(1002) }, assets);
            Assert.That(roster.Success, Is.True, string.Join("; ", roster.Errors));
            var selected = roster.Members.Select((member, index) =>
            {
                var selector = Own(new GameObject("Selector" + index)).AddComponent<LiveCharacterSelect>();
                selector.SetReference(member);
                var snapshot = LiveCharacterLoad.FromSelection(index, selector, true);
                selector.BodyTextures = null; selector.CostumeId = "wrong";
                return snapshot;
            }).ToArray();
            var expanded = LiveCharacterLoad.Expand(LiveSettingsParser.Parse("id,type,param1\n1,13,0\n"), selected, 20, null, null, null);
            Assert.That(expanded.Count, Is.EqualTo(3));
            Assert.That(expanded[2].BodyTextures, Is.SameAs(selected[0].BodyTextures));
            var textures = Textures(assets.Keys.Where(k => k.Contains("/textures/")));
            var first = Container(expanded[0].BodyTextures, textures, out var firstRenderer);
            var second = Container(expanded[1].BodyTextures, textures, out var secondRenderer);
            var unrelated = Renderer(first.Body, "M_Unrelated");
            var sentinel = Own(new Texture2D(1, 1)); unrelated.sharedMaterial.SetTexture("_MainTex", sentinel);
            // Deliberately conflicting legacy state. No Main singleton/database is constructed.
            var builder = Own(new GameObject("BuilderFixture")).AddComponent<UmaViewerBuilder>();
            UmaViewerBuilder.Instance = builder; builder.CurrentUMAContainer = second;
            UmaViewerUI.CurrentSelectedColorSetId = "deliberately-wrong-global-palette";
            Bind(first); Bind(second); first.RefreshDressColor(); second.RefreshDressColor();
            AssertRoles(firstRenderer.sharedMaterial, textures, 1); AssertRoles(secondRenderer.sharedMaterial, textures, 3);
            Assert.That(unrelated.sharedMaterial.GetTexture("_MainTex"), Is.SameAs(sentinel));
            Assert.That(firstRenderer.sharedMaterial.IsKeywordEnabled("USE_MASK_COLOR"), Is.False);
            for (int i = 0; i < rows.Length; i++) Assert.That(rows[i].ItemArray, Is.EqualTo(sourceRows[i]));
        }
        [Test]
        public void ExpansionOverrideBindsSelectedColorAndNativeAlphaPropBillboardTargets()
        {
            var assets = Assets();
            var source = new LiveCharacterLoad(0, new CharaEntry { Id = 1001, Name = "A" }, "00", "00", true, 100101);
            var expanded = LiveCharacterLoad.Expand(LiveSettingsParser.Parse("id,type,param1,param2\n1,13,0,7:3\n"),
                new[] { source }, 20, id => Dress(id), Character, assets.ContainsKey);
            Assert.That(expanded[1].BodyTextures.DressColorId, Is.EqualTo(3));
            var textures = Textures(assets.Keys.Where(k => k.Contains("/textures/")));
            var c = Container(expanded[1].BodyTextures, textures, out var body);
            var alpha = Renderer(c.Body, "M_Body_Alpha0");
            var prop = Renderer(c.Body, "M_Body_Prop00");
            var billboard = Renderer(c.Body, "M_Body_Billboard");
            Bind(c);
            foreach (var renderer in new[] { body, alpha, prop, billboard })
                foreach (var material in renderer.sharedMaterials) AssertRoles(material, textures, 3);
            // Existing wet toggling must derive from these bound selected textures, not colour00.
            foreach (var pair in textures) c.SwitchWetTextures.Add(pair.Value, new UmaDatabaseEntry { Name = pair.Key });
            c.SetSwitchWetEnable(true);
            Assert.That(body.sharedMaterial.GetTexture("_MainTex"), Is.SameAs(textures[Key(1, 3, "diff") + "_wet"]));
            c.SetSwitchWetEnable(false); AssertRoles(body.sharedMaterial, textures, 3);
        }
        [TestCase(-1)] [TestCase(4)]
        public void InvalidColorFailsBeforeModelLoading(int color)
        {
            var rows = new[] { RosterRow(1, 1001, color) };
            var result = LiveReferenceRoster.BuildRoster(LiveReferenceRosterRequest.Recommended(7331, 1), rows,
                new[] { new CharaEntry { Id = 1001, Name = "A" } }, new[] { Character(1001) }, Assets());
            Assert.That(result.Success, Is.False); Assert.That(result.Members, Is.Empty);
        }
        [Test]
        public void MissingRequestedColorDoesNotUseAvailableZeroColor()
        {
            var assets = Assets(); assets.Remove(Key(1, 3, "shad_c"));
            Assert.Throws<InvalidOperationException>(() => LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 3, 4, assets.ContainsKey));
        }
        [Test]
        public void DuplicateExactEntryCannotUseFirstTextureAndDoesNotPartiallyBind()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            var before = body.sharedMaterial.GetTexture("_MainTex");
            c.GenericBodyTextures.Add(Own(new Texture2D(1, 1)), new UmaDatabaseEntry { Name = Key(1, 1, "diff") });
            Assert.Throws<InvalidOperationException>(() => c.ApplyBodyTextureBindings());
            Assert.That(body.sharedMaterial.GetTexture("_MainTex"), Is.SameAs(before));
        }
        [Test]
        public void UnknownBodyPartFailsClosedBeforeChangingAnyTexture()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            Renderer(c.Body, "M_Body_UnknownPart"); var before = body.sharedMaterial.GetTexture("_MainTex");
            Assert.Throws<NotSupportedException>(() => c.ApplyBodyTextureBindings());
            Assert.That(body.sharedMaterial.GetTexture("_MainTex"), Is.SameAs(before));
        }
        [Test]
        public void UnresolvedMultipleSlotsRejectBeforeInstantiatingAnyMaterial()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            var alpha = Renderer(c.Body, "M_Body_Alpha0", 2);
            var bodyBefore = body.sharedMaterial;
            var alphaBefore = alpha.sharedMaterials;
            Assert.Throws<NotSupportedException>(() => c.ApplyBodyTextureBindings());
            Assert.That(body.sharedMaterial, Is.SameAs(bodyBefore));
            Assert.That(alpha.sharedMaterials[0], Is.SameAs(alphaBefore[0]));
            Assert.That(alpha.sharedMaterials[1], Is.SameAs(alphaBefore[1]));
        }

        [Test]
        public void RepeatedContainerBindingReusesLeaseAndDoesNotMutateSource()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            var source = body.sharedMaterial;
            var sentinel = Own(new Texture2D(1, 1)); source.SetTexture("_MainTex", sentinel);
            Bind(c); var first = body.sharedMaterial;
            Bind(c);
            Assert.That(body.sharedMaterial, Is.SameAs(first));
            Assert.That(first, Is.Not.SameAs(source));
            Assert.That(source.GetTexture("_MainTex"), Is.SameAs(sentinel));
            c.ReleaseBodyTextureBindings();
            Assert.That(body.sharedMaterial, Is.SameAs(source));
            Assert.That(first == null, Is.True, "Released explicit clone must be destroyed in EditMode.");
        }

        [Test]
        public void ContainerReleaseDoesNotOverwriteExternalSlotReplacement()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            Bind(c); var clone = body.sharedMaterial;
            var replacement = Own(new Material(clone.shader)); body.sharedMaterial = replacement;
            Assert.Throws<InvalidOperationException>(() => c.ApplyBodyTextureBindings());
            c.ReleaseBodyTextureBindings();
            Assert.That(body.sharedMaterial, Is.SameAs(replacement));
            Assert.That(clone == null, Is.True);
        }

        [Test]
        public void ContainerDestroyRestoresBorrowedRendererMaterial()
        {
            var plan = LiveBodyTexturePlan.ResolveBaseColor(6, 0, 1, 2, 1, 4, _ => true);
            var textures = Textures(plan.AssetKeys); var c = Container(plan, textures, out var body);
            var original = body.sharedMaterial; Bind(c); var clone = body.sharedMaterial;
            Object.DestroyImmediate(c);
            Assert.That(body.sharedMaterial, Is.SameAs(original));
            Assert.That(clone == null, Is.True);
        }

        [Test]
        public void PositiveSecondaryStillFailsInsteadOfSilentlyDiscardingModel()
        {
            var row = RosterRow(1, 1001, 1); row["second_dress_id"] = 100102;
            var result = LiveReferenceRoster.BuildRoster(LiveReferenceRosterRequest.Recommended(7331, 1), new[] { row },
                new[] { new CharaEntry { Id = 1001, Name = "A" } }, new[] { Character(1001) }, Assets());
            Assert.That(result.Success, Is.False); Assert.That(result.Members, Is.Empty);
            Assert.That(string.Join("; ", result.Errors), Does.Contain("second_dress_id"));
        }
    }
}
