using System;
using System.Collections.Generic;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;

public class GachaBannerTimelineTests
{
    static AnKeyParameter Keys(params Vector2[] values) => new AnKeyParameter { _keyList = new List<Vector2>(values) };
    static AnLabelParameter Label(string name, float start, float end, string next = "",
        params AnObjectControlInfoParameter[] controls) => new AnLabelParameter
        { _name = name, _timeRange = new Vector2(start, end), _nextLabel = next, _objectControlInfoParamList = controls };
    static AnMotionParameter Motion(params AnLabelParameter[] labels) => new AnMotionParameter { _id = "fixture", _labelParamList = labels };

    [Test]
    public void EmptyKeysKeepOriginalAndEndpointsClamp()
    {
        Assert.That(AnTimeline.Sample(null, 1, 7), Is.EqualTo(7));
        var keys = Keys(new Vector2(2, 10), new Vector2(4, 30));
        Assert.That(AnTimeline.Sample(keys, 0, 99), Is.EqualTo(10));
        Assert.That(AnTimeline.Sample(keys, 3, 99), Is.EqualTo(20));
        Assert.That(AnTimeline.Sample(keys, 5, 99), Is.EqualTo(30));
        Assert.That(AnTimeline.Sample(keys, 2.5f, 99), Is.EqualTo(15)); // rewind has no mutable cursor
    }
    [Test]
    public void DuplicateAndNearCoincidentKeysUseNativeRightValue()
    {
        var duplicate = Keys(new Vector2(0, 0), new Vector2(1, 3), new Vector2(1, 8), new Vector2(2, 10));
        Assert.That(AnTimeline.Sample(duplicate, 1, 0), Is.EqualTo(8));
        var near = Keys(new Vector2(0, 0), new Vector2(.0005f, 9), new Vector2(1, 10));
        Assert.That(AnTimeline.Sample(near, .00025f, 0), Is.EqualTo(9));
    }
    [Test]
    public void RotationStabilizationIsOptIn()
    {
        var keys = Keys(new Vector2(0, 350), new Vector2(1, 10));
        Assert.That(AnTimeline.Sample(keys, .5f, 0), Is.EqualTo(180));
        float value = AnTimeline.Sample(keys, .5f, 0, true);
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(value, 0)), Is.LessThan(.001f));
    }
    [Test]
    public void TextureScalarInterpolatesThenTruncates()
    {
        var p = new AnPlaneParameter { _textureNameList = new List<string> { "a", "b", "c" },
            _textureKeyParam = Keys(new Vector2(0, 0), new Vector2(1, 2)) };
        Assert.That(AnTimeline.TextureIndex(p, .4f), Is.EqualTo(0));
        Assert.That(AnTimeline.TextureIndex(p, .6f), Is.EqualTo(1));
        Assert.That(AnTimeline.TextureIndex(p, 2), Is.EqualTo(2));
    }
    [Test]
    public void ForwardLabelsCarryOvershootAndEmptyNextHoldsFinalFrame()
    {
        var clock = new AnMotionClock(Motion(Label("in00", 0, 2), Label("in", 2, 3, "eff_in"),
            Label("eff_in", 3, 4, "in_end"), Label("in_end", 8, 9)), 10, "in");
        Assert.That(clock.Sample(0).Time, Is.EqualTo(2));
        var sample = clock.Sample(1.25);
        Assert.That(sample.Label._name, Is.EqualTo("eff_in"));
        Assert.That(sample.Time, Is.EqualTo(3.25));
        Assert.That(clock.TryFirstLabelTime("eff_in", out double trigger), Is.True);
        Assert.That(trigger, Is.EqualTo(1));
        var end = clock.Sample(100);
        Assert.That(end.Label._name, Is.EqualTo("in_end")); Assert.That(end.Held, Is.True);
        Assert.That(end.KeyTime, Is.EqualTo(8.9f).Within(.00001));
        Assert.That(end.ObjectTime, Is.LessThan(9));
    }
    [Test]
    public void ExplicitLoopIsBoundedAndOmitsNativeLastFrame()
    {
        var clock = new AnMotionClock(Motion(Label("start", 0, 1, "loop"), Label("loop", 1, 3, "loop")), 10);
        Assert.That(clock.Sample(3).Time, Is.EqualTo(1.1f).Within(.00001));
        Assert.That(clock.Sample(1000000000).Label._name, Is.EqualTo("loop"));
        Assert.That(clock.Sample(.5).Time, Is.EqualTo(.5f));
    }
    [Test]
    public void InvalidGraphsFailRatherThanHangOrSubstituteLabels()
    {
        Assert.Throws<InvalidOperationException>(() => new AnMotionClock(Motion(Label("x", 0, 1, "missing")), 30));
        Assert.Throws<InvalidOperationException>(() => new AnMotionClock(Motion(Label("x", 0, 0, "x")), 30));
        Assert.Throws<InvalidOperationException>(() => new AnMotionClock(Motion(Label("x", 0, 1), Label("x", 1, 2)), 30));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AnMotionClock(Motion(Label("x", 0, 1)), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AnMotionClock(Motion(Label("x", 0, 1)), 30).Sample(double.NaN));
    }
    [Test]
    public void ChildBirthUsesObjectTimeNotCurrentLabelRelativeTime()
    {
        var clock = new AnMotionClock(Motion(Label("in", 2, 3, "wait"), Label("wait", 3, 4)), 30);
        var child = new AnObjectParameter { _objectName = "name", _timeRange = new Vector2(2.5f, 4) };
        Assert.That(clock.TryChildTime(child, .2, out _, out _), Is.False);
        Assert.That(clock.TryChildTime(child, 1.2, out double local, out var control), Is.True);
        Assert.That(local, Is.EqualTo(.7).Within(.00001)); Assert.That(control, Is.Null);
        Assert.That(clock.TryChildTime(child, 10, out local, out _), Is.True);
        Assert.That(local, Is.EqualTo(9.5)); // parent held; child remains independently animated
    }
    [Test]
    public void AuthoredChildLabelControlWinsAtItsStartAndSurvivesRewind()
    {
        var command = new AnObjectControlInfoParameter { _targetName = "star", _startTime = .4f, _targetLabel = "loop" };
        var clock = new AnMotionClock(Motion(Label("in", 0, 1, "", command)), 30);
        var child = new AnObjectParameter { _objectName = "star", _timeRange = new Vector2(.1f, 1) };
        clock.TryChildTime(child, .5, out double local, out var actual);
        Assert.That(actual, Is.SameAs(command)); Assert.That(local, Is.EqualTo(.1).Within(.00001));
        clock.TryChildTime(child, .2, out local, out actual);
        Assert.That(actual, Is.Null); Assert.That(local, Is.EqualTo(.1).Within(.00001));
        command._targetIsStop = true;
        clock.TryChildTime(child, .8, out local, out actual);
        Assert.That(local, Is.Zero);
    }
    [Test]
    public void LoopReentryResetsOnlyChildrenThatCrossAHiddenInterval()
    {
        var clock = new AnMotionClock(Motion(Label("loop", 0, 2, "loop")), 10);
        var child = new AnObjectParameter { _timeRange = new Vector2(.2f, .8f) };
        Assert.That(clock.TryChildTime(child, 2.3, out double local, out _), Is.True);
        Assert.That(local, Is.EqualTo(.2).Within(.00001));
        child._timeRange = new Vector2(0, 2);
        clock.TryChildTime(child, 2.3, out local, out _);
        Assert.That(local, Is.EqualTo(2.3).Within(.00001));
    }
    [Test]
    public void ParentColorTransformsOffsetsAndPlaneShearUsesTwoAngles()
    {
        AnTimeline.ComposeColor(new Color(.5f, .25f, 1, .5f), new Color(.1f, 0, 0, 0),
            Color.white, new Color(.4f, .4f, 0, .2f), out var color, out var offset);
        Assert.That(offset.r, Is.EqualTo(.3f).Within(.000001)); Assert.That(offset.g, Is.EqualTo(.1f));
        Assert.That(offset.a, Is.EqualTo(.1f)); Assert.That(color.a, Is.EqualTo(.5f));
        var p = new AnPlaneParameter { _scale = Vector3.one, _shear = new Vector2(90, 0) };
        Vector3 result = AnTimeline.Transform(p, 0, true).MultiplyPoint3x4(Vector3.up);
        Assert.That(result.x, Is.EqualTo(-1).Within(.000001)); Assert.That(result.y, Is.EqualTo(0).Within(.000001));
    }
    [Test]
    public void NativeResourcePathsUseCardRarityWithoutInventingAnAssetFolder()
    {
        Assert.That(GachaNameplatePresenter.ActionPath(1), Does.EndWith("fa_gacha_chara_name00_00"));
        Assert.That(GachaNameplatePresenter.ActionPath(2), Does.EndWith("fa_gacha_chara_name01_00"));
        Assert.That(GachaNameplatePresenter.ActionPath(5), Does.EndWith("fa_gacha_chara_name02_00"));
        Assert.That(GachaNameplatePresenter.NameTexturePath(89, 3), Is.EqualTo("gacha/charaname/rarity_3/gacha_chrname_0089_03"));
    }
    [Test]
    public void SerializationTypesKeepTheOriginalBundleAssemblyIdentity()
    {
        Assert.That(typeof(AnRoot).Assembly.GetName().Name, Is.EqualTo("Plugins"));
        Assert.That(typeof(AnRootParameter).Assembly.GetName().Name, Is.EqualTo("Plugins"));
        Assert.That(typeof(AnMeshParameter).Assembly.GetName().Name, Is.EqualTo("Plugins"));
        Assert.That(typeof(Gallop.FlashActionPlayer).Assembly.GetName().Name, Is.EqualTo("umamusume"));
        Assert.That(typeof(AnMotionParameter).GetField("_labelParamList").FieldType, Is.EqualTo(typeof(AnLabelParameter[])));
        Assert.That(typeof(AnLabelParameter).GetField("_objectControlInfoParamList").FieldType,
            Is.EqualTo(typeof(AnObjectControlInfoParameter[])));
    }

}
