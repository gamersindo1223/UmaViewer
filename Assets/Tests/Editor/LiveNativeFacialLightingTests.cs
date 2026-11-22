using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Ownership and decoded uniform math only. No imports, camera renders or native assets.
    public sealed class LiveNativeFacialLightingTests
    {
        readonly List<Object> owned = new List<Object>();
        LiveNativeMaterialBinding binding;
        LiveNativeFacialLighting lighting;
        Transform head;
        Material face, faceProp, hair, hairProp, eye, body, billboard;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        static Shader Source(string name)
        {
            var shader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName(name));
            Assert.That(shader, Is.Not.Null, name); return shader;
        }
        Renderer Render(string name, Shader shader, params string[] names)
        {
            var renderer = Own(new GameObject(name)).AddComponent<MeshRenderer>();
            renderer.sharedMaterials = names.Select(value => Own(new Material(shader) { name = value })).ToArray();
            return renderer;
        }
        [SetUp] public void Setup()
        {
            var assets = LiveModelPlanTests.BaseAssets();
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, assets)).Models[0];
            var bodyShader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures"); Assert.That(bodyShader, Is.Not.Null);
            // Face/Hair roles deliberately use the same source shader and remain distinct
            // because role metadata, not the shader's name, owns their native publication.
            var common = Source("Gallop/3D/Chara/ToonHair/TSER");
            var all = new[] {
                Render("M_Body", bodyShader, "mtl_bdy0006_00"),
                Render("M_Face", common, "mtl_chr1001_00_face", "mtl_chr1001_00_eye"),
                Render("M_Face_Prop", common, "face_prop"),
                Render("M_Hair", common, "mtl_chr1001_00_hair"),
                Render("M_Hair_Prop", common, "hair_prop"),
                Render("M_Hair_Billboard", common, "billboard") };
            var textures = plan.Textures.SelectMany(item => new[] { item.DryKey, item.WetKey }).Where(key => key != null).Distinct()
                .ToDictionary(key => key, key => (Texture)Own(new Texture2D(1, 1)));
            var library = LiveNativeShaderLibrary.ForReferenceTests(name => name == "Gallop/3D/Chara/Toon/TSER" ? bodyShader : common);
            binding = new LiveNativeMaterialBinding(plan, all, textures, library);
            Material Role(LiveModelMaterialRole role) => binding.MaterialFor(binding.Slots.Single(slot => slot.Role == role));
            face = Role(LiveModelMaterialRole.Face); faceProp = Role(LiveModelMaterialRole.FaceProp);
            hair = Role(LiveModelMaterialRole.Hair); hairProp = Role(LiveModelMaterialRole.HairProp);
            eye = Role(LiveModelMaterialRole.Eye); body = Role(LiveModelMaterialRole.Body); billboard = Role(LiveModelMaterialRole.HairBillboard);
            // Real eye property surface is needed for exact eye-specific setters.
            eye.shader = Source("Gallop/3D/Chara/ToonEye/T");
            face.shader = faceProp.shader = Source("Gallop/3D/Chara/ToonFace/TSER");
            head = Own(new GameObject("Surviving Head")).transform;
            var holder = head.gameObject.AddComponent<AssetHolder>();
            holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair> {
                new StringValuePair { Key = "head_center_offset_y", Value = .2f },
                new StringValuePair { Key = "head_center_offset_z", Value = .3f },
                new StringValuePair { Key = "head_tube_center_offset_z", Value = .4f } } };
            lighting = new LiveNativeFacialLighting(binding, holder, head);
        }
        [TearDown] public void TearDown()
        {
            binding?.Dispose(); binding = null;
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        static Vector3 V(Material material, string key) => material.GetVector(key);
        static void Vec(Vector3 actual, Vector3 expected) => Assert.That(Vector3.Distance(actual, expected), Is.LessThan(1e-6f));

        [Test] public void EveryNativeHeadRoleReceivesItsOwnFieldsWithoutTouchingBody()
        {
            head.SetPositionAndRotation(new Vector3(2, 3, 4), Quaternion.Euler(11, 37, 13));
            head.localScale = Vector3.one * 7;
            body.SetFloat("_CylinderBlend", .73f);
            billboard.SetFloat("_CylinderBlend", .81f);
            lighting.SetFacialToon(new FacialToonDataUpdateInfo { CheekPretenseThreshold = .22f, NosePretenseThreshold = .12f,
                CylinderBlend = .33f, HairNormalBlend = .44f, EyeToonStep = 2, EyeToonFeather = 0, EyeSaturation = -1,
                UseOriginalDirectionalLight = LiveTimelineDefine.FacialToonLightType.FaceTrace,
                OriginalDirectionalLightDir = new Vector3(14, 25, 3) });
            lighting.SetGlobalDirection(Vector3.left); lighting.Apply();
            Vector3 direction = head.rotation * (Quaternion.Euler(14, 25, 3) * Vector3.forward);
            foreach (var material in new[] { face, faceProp, hair, hairProp, eye, billboard })
            { Vec(V(material, "_OriginalDirectionalLightDir"), direction); Assert.That(material.GetFloat("_UseOriginalDirectionalLight"), Is.EqualTo(1)); }
            foreach (var material in new[] { face, faceProp, eye }) Vec(V(material, "_FaceCenterPos"), head.position + head.forward * .4f);
            foreach (var material in new[] { hair, hairProp }) Vec(V(material, "_FaceCenterPos"), head.position + head.up * .2f + head.forward * .3f);
            Assert.That(hair.GetFloat("_HairNormalBlend"), Is.EqualTo(.44f));
            Assert.That(eye.GetFloat("_ToonStep"), Is.EqualTo(1)); Assert.That(eye.GetFloat("_ToonFeather"), Is.EqualTo(.0001f));
            Assert.That(eye.GetFloat("_Saturation"), Is.Zero);
            Assert.That(body.GetFloat("_CylinderBlend"), Is.EqualTo(.73f));
            Assert.That(billboard.GetFloat("_CylinderBlend"), Is.EqualTo(.81f), "Billboard gets direction/flag only.");
        }

        [Test] public void NativeDefaultsAndScaleOffsetsAreExplicitNotMaterialOrWorldScaleGuesses()
        {
            face.SetFloat("_NosePretenseThreshold", .11f); eye.SetFloat("_Saturation", .6f);
            lighting.Apply();
            Assert.That(face.GetFloat("_NosePretenseThreshold"), Is.EqualTo(BitConverter.ToSingle(BitConverter.GetBytes(0x3f466666), 0)));
            Assert.That(face.GetFloat("_CheekPretenseThreshold"), Is.EqualTo(.5f));
            Assert.That(eye.GetFloat("_Saturation"), Is.EqualTo(.6f), "Constructor saturation is not published before its change flag.");
            lighting.ApplyScale(2f, false); Assert.That(lighting.HeadOffsets, Is.EqualTo(new Vector3(.2f, .3f, .4f)));
            lighting.ApplyScale(2f, true); Assert.That(lighting.HeadOffsets, Is.EqualTo(new Vector3(.4f, .6f, .8f)));
            lighting.ApplyScale(3f, false); Assert.That(lighting.HeadOffsets, Is.EqualTo(new Vector3(.4f, .6f, .8f)), "Disabled scale adjustment leaves final offsets unchanged.");
        }

        [Test] public void OffModeUsesAllDirectionButDoesNotInventItWithoutTheNativeFlag()
        {
            Vector3 sentinel = new Vector3(.1f, .2f, .3f); face.SetVector("_OriginalDirectionalLightDir", sentinel);
            lighting.Apply();
            Assert.That(face.GetFloat("_UseOriginalDirectionalLight"), Is.Zero); Vec(V(face, "_OriginalDirectionalLightDir"), sentinel);
            lighting.SetGlobalDirection(Vector3.back); lighting.Apply(); Vec(V(face, "_OriginalDirectionalLightDir"), Vector3.back);
            lighting.SetFacialToon(new FacialToonDataUpdateInfo { UseOriginalDirectionalLight = LiveTimelineDefine.FacialToonLightType.Original,
                OriginalDirectionalLightDir = new Vector3(0, 40, 0) });
            lighting.SetGlobalDirection(Vector3.down); lighting.Apply();
            Vec(V(face, "_OriginalDirectionalLightDir"), Quaternion.Euler(0, 40, 0) * Vector3.forward);
            Vec(V(hair, "_OriginalDirectionalLightDir"), Quaternion.Euler(0, 40, 0) * Vector3.forward);
        }

        [TestCase(-12)] [TestCase(0)] [TestCase(1234)] [TestCase(16777217)]
        public void MobCutoffUsesSignedIntToFloatThenNativeMultiply(int value)
        {
            float multiplier = BitConverter.ToSingle(BitConverter.GetBytes(0x38d1b717), 0);
            Assert.That(LiveNativeFacialLighting.MobHairCutoff(value), Is.EqualTo((float)value * multiplier));
        }
    }
}
