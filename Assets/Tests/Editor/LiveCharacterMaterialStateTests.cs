using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveCharacterMaterialStateTests
{
    [Test]
    public void GlobalLightSamplesOneBlinkColorAndHoldsOnlySyncedDestinations()
    {
        var key = new LiveTimelineKeyGlobalLightData
        {
            attribute = (LiveTimelineKeyAttribute)0x30000, BlinkLightNameHash = -19, BlinkLightContainerIndex = 2,
            rimColor = new Color(1, 0, 0, .25f), rimColor2 = new Color(0, 1, 0, .75f)
        };
        var next = new LiveTimelineKeyGlobalLightData
        {
            attribute = (LiveTimelineKeyAttribute)0x20000, interpolateType = LiveCameraInterpolateType.Linear,
            rimColor = Color.white, rimColor2 = Color.black
        };
        int calls = 0;
        bool Lookup(int hash, int index, out Color color)
        {
            ++calls;
            color = Color.blue;
            return hash == -19 && index == 2;
        }
        key.EvaluateRims(Lookup, next, .5f, out var a, out var b);
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(a, Is.EqualTo(new Color(.5f, .5f, 1, .625f)));
        Assert.That(b, Is.EqualTo(new Color(0, 0, 1, .75f)));
        key.BlinkLightContainerIndex = 3;
        key.EvaluateRims(Lookup, null, 0, out a, out b);
        Assert.That(a, Is.EqualTo(key.rimColor));
        Assert.That(b, Is.EqualTo(key.rimColor2));
        key.attribute = (LiveTimelineKeyAttribute)0x10000;
        key.BlinkLightContainerIndex = 2;
        key.EvaluateRims(Lookup, null, 0, out a, out b);
        Assert.That(a, Is.EqualTo(new Color(0, 0, 1, .25f)));
        Assert.That(b, Is.EqualTo(key.rimColor2));
    }

    [Test]
    public void ConstructorMatchesIndependentNativeStateNotMaterialDefaults()
    {
        var value = new LiveCharacterMaterialState().Value;
        Assert.That(value.Color, Is.EqualTo(new Color(1, 1, 1, 1)));
        Assert.That(value.ToonBrightColor, Is.EqualTo(new Color(1, 1, 1, 0)));
        Assert.That(value.ToonDarkColor, Is.EqualTo(new Color(1, 1, 1, 0)));
        Assert.That(value.UseDirectionalLight, Is.False);
        Assert.That(value.DirectionalLightRotation, Is.EqualTo(Quaternion.identity));
    }

    [Test]
    public void OutfitStatesRetainIndependentColorAndExactLightQuaternion()
    {
        var first = new LiveCharacterMaterialState();
        var second = new LiveCharacterMaterialState();
        var key = new BgColor1UpdateInfo { toonDarkColor = Color.blue, toonBrightColor = Color.yellow };
        first.SetColor(new Color(.7f, .3f, .2f, .4f), key);
        var rotation = new Quaternion(.2f, .4f, .1f, .7f);
        first.SetLight(rotation);
        Assert.That(first.Value.Color, Is.EqualTo(new Color(.7f, .3f, .2f, .4f)));
        Assert.That(first.Value.ToonDarkColor, Is.EqualTo(Color.blue));
        Assert.That(first.Value.ToonBrightColor, Is.EqualTo(Color.yellow));
        Assert.That(first.Value.DirectionalLightRotation, Is.EqualTo(rotation));
        Assert.That(first.Value.UseDirectionalLight, Is.True);
        Assert.That(second.Value.Color, Is.EqualTo(Color.white));
        Assert.That(second.Value.UseDirectionalLight, Is.False);
        Assert.That(LiveCharacterMaterialState.Direction(rotation), Is.EqualTo(rotation * Vector3.back));
        Assert.That(Mathf.Abs(LiveCharacterMaterialState.Direction(rotation).magnitude - 1f), Is.GreaterThan(1e-5f));
    }

    [TestCase(LiveModelMaterialRole.Body, true)]
    [TestCase(LiveModelMaterialRole.BodyAlpha, true)]
    [TestCase(LiveModelMaterialRole.BodyAlphaSecond, true)]
    [TestCase(LiveModelMaterialRole.BodyProp, true)]
    [TestCase(LiveModelMaterialRole.BodyBillboard, true)]
    [TestCase(LiveModelMaterialRole.Tail, true)]
    [TestCase(LiveModelMaterialRole.Attachment, true)]
    [TestCase(LiveModelMaterialRole.AttachmentAlpha, true)]
    [TestCase(LiveModelMaterialRole.Face, false)]
    [TestCase(LiveModelMaterialRole.Hair, false)]
    [TestCase(LiveModelMaterialRole.Eye, false)]
    [TestCase(LiveModelMaterialRole.Mayu, false)]
    [TestCase(LiveModelMaterialRole.Other, false)]
    public void BodyDirectionUsesNativePartsRatherThanShaderNameExclusion(LiveModelMaterialRole role, bool expected)
        => Assert.That(LiveCharacterMaterialState.UsesBodyDirection(role), Is.EqualTo(expected));

    [Test]
    public void RimPublicationMergesBothLayersAndRetainsIndexedForeignValues()
    {
        var root = new GameObject("native rim fixture");
        var shader = Shader.Find("Hidden/InternalErrorShader");
        Assert.That(shader, Is.Not.Null);
        var material = new Material(shader);
        try
        {
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[] { material, material };
            var block = new MaterialPropertyBlock();
            block.SetColor("_CharaColor", Color.cyan); renderer.SetPropertyBlock(block);
            block.Clear(); block.SetFloat("_UVEmissivePower", .67f); renderer.SetPropertyBlock(block, 1);
            var info = new GlobalLightUpdateInfo
            {
                rimColor = Color.magenta, rimColor2 = Color.yellow,
                rimStep = .11f, rimStep2 = .24f, rimFeather = .08f, rimFeather2 = .16f,
                rimSpecRate = .33f, rimSpecRate2 = .58f,
                globalRimShadowRate = .42f, globalRimShadowRate2 = .72f,
                RimHorizonOffset = .2f, RimVerticalOffset = -.1f,
                RimHorizonOffset2 = -.3f, RimVerticalOffset2 = .4f
            };
            LiveCharacterMaterialState.ApplyRim(renderer, info, block);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetColor("_CharaColor"), Is.EqualTo(Color.cyan));
            Assert.That(block.GetColor("_RimColor"), Is.EqualTo(Color.magenta));
            Assert.That(block.GetFloat("_RimShadowRate2"), Is.EqualTo(.72f));
            renderer.GetPropertyBlock(block, 0);
            Assert.That(block.isEmpty, Is.True);
            renderer.GetPropertyBlock(block, 1);
            Assert.That(block.GetFloat("_UVEmissivePower"), Is.EqualTo(.67f));
            Assert.That(block.GetFloat("_RimStep2"), Is.EqualTo(.24f));
            Assert.That(block.GetFloat("_RimVerticalOffset2"), Is.EqualTo(.4f));
            Assert.That(renderer.sharedMaterials[0], Is.SameAs(material));
            Assert.That(renderer.sharedMaterials[1], Is.SameAs(material));
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(material); }
    }
}
