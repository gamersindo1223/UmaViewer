using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveModelMaterialBindingTests
    {
        readonly List<Object> owned = new List<Object>();
        LiveNativeMaterialBinding binding;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        [TearDown] public void TearDown()
        {
            binding?.Dispose(); binding = null;
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        Renderer Render(string name, params string[] names)
        {
            var r = Own(new GameObject(name)).AddComponent<MeshRenderer>();
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures"); Assert.That(shader, Is.Not.Null);
            r.sharedMaterials = names.Select(n => Own(new Material(shader) { name = n })).ToArray(); return r;
        }
        internal static LiveNativeShaderLibrary ReferenceShaders()
        {
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            Assert.That(shader, Is.Not.Null);
            return LiveNativeShaderLibrary.ForReferenceTests(name => shader);
        }
        LiveModelPlan Plan(Dictionary<string, UmaDatabaseEntry> assets = null)
            => LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() },
                new[] { LiveModelPlanTests.Chara() }, assets ?? LiveModelPlanTests.BaseAssets())).Models[0];
        Dictionary<string, Texture> Textures(LiveModelPlan plan) => plan.Textures.SelectMany(t => new[] { t.DryKey, t.WetKey })
            .Where(key => key != null).Distinct().ToDictionary(key => key, key => (Texture)Own(new Texture2D(1, 1) { name = key }));

        [TestCase(false)]
        [TestCase(true)]
        public void SourcePropertyPreflightPreservesBorrowedStateAndReleasesScratchOnFailure(bool failLaterSlot)
        {
            var body = Render("M_Body", "mtl_bdy0006_00");
            var alpha = Render("M_Body_Alpha0", "mtl_bdy0006_00_Alpha0");
            var original = new[] { body.sharedMaterial, alpha.sharedMaterial };
            var nativeOption = .625f;
            original[0].SetFloat("_UseOptionMaskMap", nativeOption);
            original[1].SetFloat("_UseOptionMaskMap", nativeOption);
            var sourceJson = original.Select(material => UnityEditor.EditorJsonUtility.ToJson(material)).ToArray();
            var materialsBefore = Resources.FindObjectsOfTypeAll<Material>().Select(material => material.GetInstanceID()).OrderBy(id => id).ToArray();
            var plan = Plan(); var textures = Textures(plan);
            int resolved = 0;
            var library = LiveNativeShaderLibrary.ForReferenceTests(name =>
            {
                if (failLaterSlot && ++resolved == 2) throw new InvalidOperationException("Injected later shader failure");
                return original[0].shader;
            });
            if (failLaterSlot)
                Assert.Throws<InvalidOperationException>(() => new LiveNativeMaterialBinding(plan, new[] { body, alpha }, textures, library));
            else
            {
                binding = new LiveNativeMaterialBinding(plan, new[] { body, alpha }, textures, library);
                Assert.That(body.sharedMaterial.GetFloat("_UseOptionMaskMap"), Is.EqualTo(nativeOption));
                Assert.That(alpha.sharedMaterial.GetFloat("_UseOptionMaskMap"), Is.EqualTo(nativeOption));
                binding.Dispose();
            }
            Assert.That(body.sharedMaterial, Is.SameAs(original[0])); Assert.That(alpha.sharedMaterial, Is.SameAs(original[1]));
            CollectionAssert.AreEqual(sourceJson, original.Select(material => UnityEditor.EditorJsonUtility.ToJson(material)).ToArray());
            CollectionAssert.AreEqual(materialsBefore, Resources.FindObjectsOfTypeAll<Material>()
                .Select(material => material.GetInstanceID()).OrderBy(id => id).ToArray());
        }

        [Test]
        public void BodyNumericSortingPreservesActualSubmeshSlotsAndBindsOnlyNativeIndexZero()
        {
            var renderer = Render("M_Body", "mtl_bdy0006_00_2", "mtl_bdy0006_00_0", "mtl_bdy0006_00_1");
            var original = renderer.sharedMaterials;
            var slots = LiveNativeMaterialSlots.ResolveBody(new[] { renderer }, "mtl_bdy0006_00");
            Assert.That(slots.Select(s => s.Slot), Is.EqualTo(new[] { 1, 2, 0 }));
            var plan = Plan(); var textures = Textures(plan);
            binding = new LiveNativeMaterialBinding(plan, slots, textures, ReferenceShaders());
            var diffuse = plan.Textures.Single(t => t.Role == LiveNativeTextureRole.Diffuse).DryKey;
            Assert.That(renderer.sharedMaterials[1].GetTexture("_MainTex"), Is.SameAs(textures[diffuse]));
            Assert.That(renderer.sharedMaterials[0].GetTexture("_MainTex"), Is.SameAs(original[0].GetTexture("_MainTex")));
            Assert.That(renderer.sharedMaterials[2].GetTexture("_MainTex"), Is.SameAs(original[2].GetTexture("_MainTex")));
            binding.Dispose(); Assert.That(renderer.sharedMaterials, Is.EqualTo(original));
        }
        [Test]
        public void AlphaTwoNativePassesBindByNameNotSlotZeroAndLeaveUnrelatedThirdSlot()
        {
            var body = Render("M_Body", "mtl_bdy0006_00");
            var alpha = Render("M_Body_Alpha12", "unrelated", "mtl_bdy0006_00", "mtl_bdy0006_00_Alpha0");
            var original = alpha.sharedMaterials; alpha.sortingOrder = 17;
            var plan = Plan(); var textures = Textures(plan);
            binding = new LiveNativeMaterialBinding(plan, LiveNativeMaterialSlots.ResolveBody(new[] { body, alpha }, plan.BodyMaterialName), textures, ReferenceShaders());
            Assert.That(alpha.sharedMaterials[0], Is.SameAs(original[0]));
            var diffuse = textures[plan.Textures.Single(t => t.Role == LiveNativeTextureRole.Diffuse).DryKey];
            Assert.That(alpha.sharedMaterials[1].GetTexture("_MainTex"), Is.SameAs(diffuse));
            Assert.That(alpha.sharedMaterials[2].GetTexture("_MainTex"), Is.SameAs(diffuse));
            Assert.That(binding.Slots.Where(s => s.Renderer == alpha).Select(s => s.Role),
                Is.EqualTo(new[] { LiveModelMaterialRole.BodyAlpha, LiveModelMaterialRole.BodyAlphaSecond }));
            Assert.That(binding.Slots.First(s => s.Renderer == alpha).RenderQueueOffset, Is.EqualTo(12));
            Assert.That(alpha.sharedMaterials[2].renderQueue, Is.EqualTo(2513));
            Assert.That(alpha.sharedMaterials[1].renderQueue, Is.LessThanOrEqualTo((int)UnityEngine.Rendering.RenderQueue.AlphaTest));
            Assert.That(alpha.sortingOrder, Is.EqualTo(1000));
            binding.Dispose(); Assert.That(alpha.sharedMaterials, Is.EqualTo(original)); Assert.That(alpha.sortingOrder, Is.EqualTo(17));
        }
        [Test]
        public void FullModelLeasesAuxiliarySlotWithoutChangingItsShaderIdentityOrTextures()
        {
            var body = Render("M_Body", "mtl_bdy0006_00");
            var alpha = Render("M_Body_Alpha12", "unrelated", "mtl_bdy0006_00", "mtl_bdy0006_00_Alpha0");
            var original = alpha.sharedMaterials; var texture = Own(new Texture2D(1, 1)); original[0].mainTexture = texture;
            var plan = Plan(); binding = new LiveNativeMaterialBinding(plan, new[] { body, alpha }, Textures(plan), ReferenceShaders());
            var slot = binding.Slots.Single(value => value.Renderer == alpha && value.Slot == 0);
            Assert.That(slot.Role, Is.EqualTo(LiveModelMaterialRole.Other));
            Assert.That(alpha.sharedMaterials[0], Is.Not.SameAs(original[0]), "All authored model slots have an explicit lifetime lease.");
            Assert.That(alpha.sharedMaterials[0].mainTexture, Is.SameAs(texture));
            Assert.That(alpha.sharedMaterials[0].shader, Is.SameAs(original[0].shader));
            binding.Dispose(); Assert.That(alpha.sharedMaterials, Is.EqualTo(original));
        }
        [Test]
        public void MixedFaceSubmeshesBindFaceAndEyeByOriginalNameInEitherOrder()
        {
            var body = Render("M_Body", "mtl_bdy0006_00");
            var face = Render("M_Face", "mtl_chr1001_00_eye", "mtl_chr1001_00_face", "authored_extra");
            var plan = Plan(); var source = face.sharedMaterials;
            binding = new LiveNativeMaterialBinding(plan, new[] { body, face }, Textures(plan), ReferenceShaders());
            var faceSlot = binding.Slots.Single(slot => slot.Role == LiveModelMaterialRole.Face);
            var eyeSlot = binding.Slots.Single(slot => slot.Role == LiveModelMaterialRole.Eye);
            Assert.That(faceSlot.Slot, Is.EqualTo(1)); Assert.That(eyeSlot.Slot, Is.Zero);
            Assert.That(binding.MaterialFor(faceSlot), Is.SameAs(face.sharedMaterials[1]));
            Assert.That(faceSlot.Source, Is.SameAs(source[1]));
            binding.RefreshRenderers(new[] { body, face });
            Assert.That(binding.MaterialFor(faceSlot), Is.SameAs(face.sharedMaterials[1]), "Repeated discovery must not replace face consumer references.");
        }
        [Test]
        public void WetRebindingPreservesEffectShaderAndTimelineMaterialValues()
        {
            var body = Render("M_Body", "mtl_bdy0006_00"); var plan = Plan();
            binding = new LiveNativeMaterialBinding(plan, new[] { body }, Textures(plan), ReferenceShaders());
            var material = body.sharedMaterial; Shader effect = Shader.Find("Hidden/InternalErrorShader"); Assert.That(effect, Is.Not.Null);
            material.SetColor("_EmissiveColor", Color.cyan);
            material.shader = effect; material.renderQueue = 2451;
            binding.SetWet(true); binding.Reapply();
            Assert.That(material.shader, Is.SameAs(effect));
            Assert.That(material.renderQueue, Is.EqualTo(2451));
            material.shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            Assert.That(material.GetColor("_EmissiveColor"), Is.EqualTo(Color.cyan));
        }
        [Test]
        public void LateModelSlotsBindOnceAndReceiveCurrentWetStateWithoutReplacingExistingLease()
        {
            var body = Render("M_Body", "mtl_bdy0006_00"); var plan = Plan();
            binding = new LiveNativeMaterialBinding(plan, new[] { body }, Textures(plan), ReferenceShaders());
            var first = body.sharedMaterial; binding.SetWet(true);
            var late = Render("MangaExtra", "late_emotion"); var original = late.sharedMaterial;
            binding.RefreshRenderers(new[] { body, late }); var clone = late.sharedMaterial;
            binding.RefreshRenderers(new[] { body, late });
            Assert.That(body.sharedMaterial, Is.SameAs(first)); Assert.That(late.sharedMaterial, Is.SameAs(clone));
            Assert.That(clone, Is.Not.SameAs(original)); Assert.That(binding.IsWet, Is.True);
            binding.Dispose(); Assert.That(late.sharedMaterial, Is.SameAs(original));
        }
        [Test]
        public void CompiledReferencesAndFixturesCannotBeUsedAsProductionSourcePorts()
        {
            var fixture = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            var library = new LiveNativeShaderLibrary(new[] { fixture }, name => fixture);
            var error = Assert.Throws<InvalidOperationException>(() => library.Require("Gallop/3D/Chara/Toon/TSER"));
            Assert.That(error.Message, Does.Contain("Missing production character shader family"));
            Assert.That(library.MissingFamilies(new[] { "Gallop/3D/Chara/Toon/TSER" }), Is.EqualTo(new[] { "Gallop/3D/Chara/Toon/TSER" }));
            Assert.That(LiveNativeShaderLibrary.SourceResourcePath("Gallop/3D/Chara/Toon/TSER"),
                Is.EqualTo("LiveModelShaders/Gallop__3D__Chara__Toon__TSER"));
            Assert.That(LiveNativeShaderLibrary.Effect("Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/Toon/TSEREm"), Is.Zero);
        }
        [Test]
        public void NativeFallbackAlphaUsesFirstOnlyWhenNamedAlphaIsAbsent()
        {
            var renderer = Render("M_Body_Alpha0", "authored-other", "different-pass"); var body = Render("M_Body", "body");
            var slots = LiveNativeMaterialSlots.ResolveBody(new[] { body, renderer }, "mtl_bdy0006_00");
            Assert.That(slots.Where(s => s.Renderer == renderer).Select(s => s.Slot), Is.EqualTo(new[] { 0 }));
        }
        [Test]
        public void ExternalSlotReplacementFailsAtomicallyAndReleaseKeepsReplacement()
        {
            var body = Render("M_Body", "mtl_bdy0006_00"); var alpha = Render("M_Body_Alpha0", "mtl_bdy0006_00_Alpha0");
            var plan = Plan(); binding = new LiveNativeMaterialBinding(plan, new[] { body, alpha }, Textures(plan), ReferenceShaders());
            var bodyClone = body.sharedMaterial; var before = bodyClone.GetTexture("_MainTex");
            var replacement = Own(new Material(alpha.sharedMaterial.shader)); alpha.sharedMaterial = replacement;
            Assert.Throws<InvalidOperationException>(() => binding.SetWet(true));
            Assert.That(bodyClone.GetTexture("_MainTex"), Is.SameAs(before));
            binding.Dispose(); Assert.That(alpha.sharedMaterial, Is.SameAs(replacement));
        }
        [Test]
        public void NativeWetBodyRequiresDiffuseBaseAndToonBeforeSwitchingAnyRole()
        {
            const string wet = "3d/chara/body/bdy0006_00/textures/tex_bdy0006_00_00_1_2_02_diff_wet";
            var dress = LiveModelPlanTests.Dress(); dress["is_wet"] = 1;
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(new[] { dress },
                new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets(wet))).Models[0];
            var body = Render("M_Body", "mtl_bdy0006_00"); var textures = Textures(plan);
            binding = new LiveNativeMaterialBinding(plan, new[] { body }, textures, ReferenceShaders());
            Texture dry = body.sharedMaterial.GetTexture("_MainTex"); binding.SetWet(true);
            Assert.That(body.sharedMaterial.GetTexture("_MainTex"), Is.SameAs(dry));
        }
        [TestCase("Gallop/3D/Chara/Toon/TSEREm", "Gallop/3D/Chara/Toon/TSEREm")]
        [TestCase("Gallop/3D/Chara/NolineToon/TSER", "Gallop/3D/Chara/Toon/TSER")]
        [TestCase("Gallop/3D/Chara/Toon/TSERRfl", "Gallop/3D/Chara/Toon/TSERRfl")]
        public void NativeShaderEffectIdentityUsesExactSourceShader(string source, string expected)
            => Assert.That(LiveNativeShaderLibrary.Name(LiveModelMaterialRole.Body, source, 1), Is.EqualTo(expected));
        [Test]
        public void NativeAlphaReflectionShaderIsNotBlanketBodyAlphaReplacement()
        {
            Assert.That(LiveNativeShaderLibrary.Name(LiveModelMaterialRole.BodyAlpha, "Gallop/3D/Chara/Toon/TSERRfl", 1),
                Is.EqualTo("Gallop/3D/Chara/AlphaNolineToon/TSERRfl"));
            Assert.That(LiveNativeMaterialSlots.CompareBodyNames("nonnumeric", "mtl_12"), Is.Zero);
        }
    }
}
