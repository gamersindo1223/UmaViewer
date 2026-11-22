using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaEyeShadingTests
{
    static KeyFloatSlider Value(float value, bool valid = true) => new KeyFloatSlider { _value = value, _isValid = valid };
    static TimelineCharacterGroupData Group(params TimelineKeyCharacterColorData[] keys)
    {
        var group = new TimelineCharacterGroupData();
        group._characterColorKeys.Add(new TimelineKeyCharacterColorDataList { thisList = new List<TimelineKeyCharacterColorData>(keys) });
        return group;
    }

    [TestCase(-1f, 0f, 0f, .0001f)]
    [TestCase(.625f, .25f, .625f, .25f)]
    [TestCase(2f, 2f, 1f, 1f)]
    public void EyeSlotsReceiveNativeNamesAndClamps(float step, float feather, float expectedStep, float expectedFeather)
    {
        using (var f = new Fixture())
        {
            f.Apply(Group(new TimelineKeyCharacterColorData { EyeToonStep = Value(step), EyeToonFeather = Value(feather) }), 0);
            var block = f.Block();
            Assert.That(block.HasFloat("_ToonStep"), Is.True);
            Assert.That(block.GetFloat("_ToonStep"), Is.EqualTo(expectedStep));
            Assert.That(block.GetFloat("_ToonFeather"), Is.EqualTo(expectedFeather));
            Assert.That(block.HasFloat("_EyeToonStep") || block.HasFloat("_EyeToonFeather"), Is.False);
        }
    }

    [Test]
    public void InvalidPayloadsUseNativeDefaultsInsteadOfMaterialValues()
    {
        using (var f = new Fixture())
        {
            f.Apply(Group(new TimelineKeyCharacterColorData { EyeToonStep = Value(.9f, false), EyeToonFeather = Value(.8f, false) }), 0);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.EqualTo(.4f));
            Assert.That(f.Block().GetFloat("_ToonFeather"), Is.EqualTo(.1f));
        }
    }

    [TestCase(true, false, .3f, .15f)]
    [TestCase(false, true, .7f, .35f)]
    [TestCase(false, false, .4f, .1f)]
    [TestCase(true, true, .6f, .4f)]
    public void InvalidEndpointsSubstituteDefaultsAndDoNotGatePublication(bool currentValid, bool nextValid, float step, float feather)
    {
        using (var f = new Fixture())
        {
            var current = new TimelineKeyCharacterColorData { EyeToonStep = Value(.2f, currentValid), EyeToonFeather = Value(.2f, currentValid) };
            var next = new TimelineKeyCharacterColorData { _frame = 30, EyeToonStep = Value(1f, nextValid), EyeToonFeather = Value(.6f, nextValid),
                _params = new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = 1 } } };
            f.Apply(Group(current, next), .5f);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.EqualTo(step).Within(.000001f));
            Assert.That(f.Block().GetFloat("_ToonFeather"), Is.EqualTo(feather).Within(.000001f));
        }
    }

    [Test]
    public void EyeClampIsAfterInterpolationRatherThanClampingEachEndpoint()
    {
        using (var f = new Fixture())
        {
            var a = new TimelineKeyCharacterColorData { EyeToonStep = Value(-2), EyeToonFeather = Value(-1) };
            var b = new TimelineKeyCharacterColorData { _frame = 30, EyeToonStep = Value(1), EyeToonFeather = Value(2),
                _params = new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = 1 } } };
            f.Apply(Group(a, b), .5f);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.Zero);
            Assert.That(f.Block().GetFloat("_ToonFeather"), Is.EqualTo(.5f));
        }
    }

    [Test]
    public void MergedRendererOnlyChangesTheEyeSlotAndPreservesHighlightArrays()
    {
        using (var f = new Fixture())
        {
            var highlight = new[] { new Vector4(.1f, .2f, .3f, .4f), new Vector4(.5f, .6f, .7f, .8f) };
            var prior = new MaterialPropertyBlock(); prior.SetVectorArray("_MainParam", highlight); prior.SetFloat("_ToonStep", .71f);
            f.Renderer.SetPropertyBlock(prior, 1);
            var body = new MaterialPropertyBlock(); body.SetFloat("_ToonStep", .83f); body.SetFloat("_ToonFeather", .27f);
            f.Renderer.SetPropertyBlock(body, 0);
            f.Apply(Group(new TimelineKeyCharacterColorData { EyeToonStep = Value(0), EyeToonFeather = Value(.2f) }), 0);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.Zero);
            Assert.That(f.Block().GetVectorArray("_MainParam"), Is.EqualTo(highlight));
            Assert.That(f.Block(0).GetFloat("_ToonStep"), Is.EqualTo(.83f));
            Assert.That(f.Block(0).GetFloat("_ToonFeather"), Is.EqualTo(.27f));
            Assert.That(f.Other.HasPropertyBlock(), Is.False);
            Assert.That(f.EyeMaterial.GetFloat("_CylinderBlend"), Is.EqualTo(.31f), "Shared source material is untouched.");
        }
    }

    [Test]
    public void BeforeFirstKeyAndDisposeRestoreExactSlotAndRendererBlocks()
    {
        using (var f = new Fixture())
        {
            var prior = new MaterialPropertyBlock(); prior.SetFloat("_ToonStep", .71f); prior.SetFloat("_ToonFeather", .29f);
            f.Renderer.SetPropertyBlock(prior, 1);
            var wide = new MaterialPropertyBlock(); wide.SetFloat("_EyePupliScale", .37f); f.Renderer.SetPropertyBlock(wide);
            var group = Group(new TimelineKeyCharacterColorData { _frame = 30, EyeToonStep = Value(0), EyeToonFeather = Value(.2f) });
            f.Apply(group, 1);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.Zero);
            f.Apply(group, 0);
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.EqualTo(.71f));
            Assert.That(f.Block().GetFloat("_ToonFeather"), Is.EqualTo(.29f));
            f.Apply(group, 1); f.Presentation.Dispose();
            Assert.That(f.Block().GetFloat("_ToonStep"), Is.EqualTo(.71f));
            Assert.That(f.Block().GetFloat("_ToonFeather"), Is.EqualTo(.29f));
            f.Renderer.GetPropertyBlock(wide);
            Assert.That(wide.GetFloat("_EyePupliScale"), Is.EqualTo(.37f));
        }
    }

    [Test]
    public void EyeCylinderAndDirectionFollowTheFaceTrackWithoutChangingBodySlots()
    {
        using (var f = new Fixture())
        {
            var angles = new Vector3(15, -25, 5);
            var bodyAngles = new Vector3(-70, 20, 0);
            f.Apply(Group(new TimelineKeyCharacterColorData
            {
                CylinderBlend = Value(.62f),
                LightDir = new KeyVector3 { _isValid = true, _value = bodyAngles },
                UseOriginalDirectionalLight = new KeyEnum { _isValid = true, _intValue = 1 },
                OriginalDirectionalLightDir = new KeyVector3 { _isValid = true, _value = angles }
            }), 0);
            Assert.That(f.Block().GetFloat("_CylinderBlend"), Is.EqualTo(.62f));
            Assert.That(f.Block().GetFloat("_UseOriginalDirectionalLight"), Is.EqualTo(1));
            Assert.That(Vector3.Distance(f.Block().GetVector("_OriginalDirectionalLightDir"),
                GachaPresentation.ResolveCharacterLightDirection(1, angles, Quaternion.identity, Vector3.zero)), Is.LessThan(.000001f));
            Assert.That(Vector3.Distance(f.Block(0).GetVector("_OriginalDirectionalLightDir"),
                -(Quaternion.Euler(bodyAngles) * Vector3.forward)), Is.LessThan(.000001f));
            Assert.That(f.Block(0).HasFloat("_CylinderBlend"), Is.False);
            f.Apply(Group(new TimelineKeyCharacterColorData { CylinderBlend = Value(.9f, false) }), 0);
            Assert.That(f.Block().GetFloat("_CylinderBlend"), Is.Zero, "Invalid authored field uses native zero, not loader .25.");
            Assert.That(f.EyeMaterial.GetFloat("_CylinderBlend"), Is.EqualTo(.31f));
        }
    }

    [Test]
    public void AuthoredScaleCommandsWarnOnceEvenWithoutColorTracks()
    {
        using (var f = new Fixture())
        {
            var invalid = new TimelineCharacterGroupData { _characterColorKeys = null };
            invalid.CharacterScaleFactorKeyArray.Add(new TimelineKeyCharacterScaleFactorDataList
            {
                thisList = new List<TimelineKeyCharacterScaleFactorData>
                {
                    new TimelineKeyCharacterScaleFactorData
                    {
                        ScaleFactor = Value(2, false),
                        IsHeadCenterPosAdjust = new KeyBool { _isValid = false, _value = true }
                    }
                }
            });
            f.Apply(invalid, 0);
            Assert.That(f.Warnings.Exists(w => w.Contains("CharacterScaleFactorKeyArray")), Is.False);

            var authored = new TimelineCharacterGroupData { _characterColorKeys = null };
            authored.CharacterScaleFactorKeyArray.Add(new TimelineKeyCharacterScaleFactorDataList
            {
                thisList = new List<TimelineKeyCharacterScaleFactorData>
                {
                    // A valid false value is still a native command. The warning is
                    // a whole-track support audit, not a claim the future key ran now.
                    new TimelineKeyCharacterScaleFactorData
                    {
                        _frame = 30,
                        IsHeadCenterPosAdjust = new KeyBool { _isValid = true, _value = false }
                    }
                }
            });
            f.Apply(authored, 0);
            f.Apply(authored, 1);
            Assert.That(f.Warnings.FindAll(w => w.Contains("CharacterScaleFactorKeyArray")).Count, Is.EqualTo(1));
            Assert.That(f.Block().isEmpty, Is.True, "An unsupported track must not invent material or scale updates.");
        }
    }

    [Test]
    public void EyeControlsStopWarningButStatefulSilhouetteAndSaturationRemainExplicit()
    {
        using (var f = new Fixture())
        {
            f.Apply(Group(new TimelineKeyCharacterColorData { EyeToonStep = Value(0), EyeToonFeather = Value(.2f),
                EyeSilhouette = Value(.3f), EyeSaturation = Value(.4f) }), 0);
            Assert.That(f.Warnings.Exists(w => w.EndsWith(": EyeToonStep") || w.EndsWith(": EyeToonFeather")), Is.False);
            Assert.That(f.Warnings.Exists(w => w.EndsWith(": EyeSilhouette")), Is.True);
            Assert.That(f.Warnings.Exists(w => w.EndsWith(": EyeSaturation")), Is.True);
            Assert.That(f.Block().HasFloat("_Silhouette") || f.Block().HasFloat("_Saturation"), Is.False);
        }
    }

    sealed class Fixture : IDisposable
    {
        readonly List<Object> objects = new List<Object>();
        readonly Shader savedEyeShader;
        public readonly Material EyeMaterial;
        public readonly UmaContainerCharacter Character;
        public readonly Renderer Renderer, Other;
        public readonly GachaPresentation Presentation;
        public readonly List<string> Warnings = new List<string>();
        T Own<T>(T value) where T : Object { objects.Add(value); return value; }
        public Fixture()
        {
            savedEyeShader = UmaAssetManager.EyeShader;
            // Synthetic material identity exercises the exact loaded EyeShader route, not shader pixels.
            var eye = Shader.Find("Gallop/3D/Chara/ToonFace/FidelityTest");
            var body = Shader.Find("Hidden/UmaViewer/BgColor2BindingTest");
            Assert.That(eye, Is.Not.Null); Assert.That(body, Is.Not.Null);
            var actor = Own(new GameObject("merged eye shading fixture")); actor.SetActive(false);
            Character = actor.AddComponent<UmaContainerCharacter>();
            Renderer = actor.AddComponent<MeshRenderer>();
            EyeMaterial = Own(new Material(eye)); EyeMaterial.SetFloat("_CylinderBlend", .31f);
            Renderer.sharedMaterials = new[] { Own(new Material(body)), EyeMaterial };
            var other = Own(new GameObject("shared eye material bystander")); other.SetActive(false);
            Other = other.AddComponent<MeshRenderer>(); Other.sharedMaterial = EyeMaterial;
            var camera = Own(new GameObject("eye shading camera")).AddComponent<Camera>(); camera.enabled = false;
            var light = Own(new GameObject("eye shading light")).AddComponent<Light>(); light.type = LightType.Directional;
            UmaAssetManager.EyeShader = eye;
            Presentation = new GachaPresentation(camera, Warnings.Add, light);
        }
        public void Apply(TimelineCharacterGroupData group, float time) => Presentation.ApplyCharacter(Character, group, time);
        public MaterialPropertyBlock Block(int slot = 1)
        {
            var block = new MaterialPropertyBlock(); Renderer.GetPropertyBlock(block, slot); return block;
        }
        public void Dispose()
        {
            Presentation?.Dispose(); UmaAssetManager.EyeShader = savedEyeShader;
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        }
    }
}
