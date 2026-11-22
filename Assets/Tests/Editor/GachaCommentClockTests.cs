using System;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;

[Category("GachaCommentOffline")]
public class GachaCommentClockTests
{
    // Deliberately non-game times: these fixtures detect accidental baked comment timings.
    static AnLabelParameter Label(string name, float start, float end, string next = "",
        params AnObjectControlInfoParameter[] controls) => new AnLabelParameter
        { _name = name, _timeRange = new Vector2(start, end), _nextLabel = next, _objectControlInfoParamList = controls };
    static AnMotionParameter Motion(params AnLabelParameter[] labels) => new AnMotionParameter { _id = "synthetic", _labelParamList = labels };
    static AnMotionParameter Comment() => Motion(Label("in00", 0, 1), Label("in", 2, 4, "in_end"),
        Label("in_end", 4, 6), Label("out", 8, 10), Label("end", 10, 11));

    [Test]
    public void ExplicitRootLabelUsesLoadedRangeAndRetainsEarlierSamples()
    {
        var clock = new AnMotionClock(Comment(), 4, "in").WithLabel("out", 30);
        Assert.That(clock.Sample(30).Time, Is.EqualTo(8));
        Assert.That(clock.Sample(30.75).KeyTime, Is.EqualTo(8.75));
        Assert.That(clock.Sample(30.75).LabelStartElapsed, Is.EqualTo(30));
        Assert.That(clock.Sample(29).Label._name, Is.EqualTo("in_end"));
        Assert.That(clock.Sample(50).Label._name, Is.EqualTo("out"));
        Assert.That(clock.Sample(50).Held, Is.True);
    }
    [Test]
    public void OutDoesNotRestartAVisibleChildAfterALongHeldLabel()
    {
        var child = new AnObjectParameter { _objectName = "comment", _timeRange = new Vector2(3, 10) };
        var clock = new AnMotionClock(Comment(), 4, "in").WithLabel("out", 30);
        Assert.That(clock.TryChildTime(child, 30.75, out double time, out _), Is.True);
        Assert.That(time, Is.EqualTo(29.75));
        Assert.That(clock.TryChildTime(child, 20, out time, out _), Is.True);
        Assert.That(time, Is.EqualTo(19));
    }
    [Test]
    public void AChildCrossingAVisibilityGapRestartsAndAHiddenChildStaysHidden()
    {
        var clock = new AnMotionClock(Comment(), 4, "in").WithLabel("out", 30);
        var child = new AnObjectParameter { _timeRange = new Vector2(7, 10) };
        Assert.That(clock.TryChildTime(child, 30.75, out double time, out _), Is.True);
        Assert.That(time, Is.EqualTo(.75));
        child._timeRange = new Vector2(0, 7);
        Assert.That(clock.TryChildTime(child, 30.75, out _, out _), Is.False);
    }
    [Test]
    public void SwitchingToFirstAuthoredLabelDeliberatelyResetsChildren()
    {
        var child = new AnObjectParameter { _timeRange = new Vector2(0, 11) };
        var clock = new AnMotionClock(Comment(), 4, "in").WithLabel("in00", 30);
        clock.TryChildTime(child, 30.5, out double time, out _);
        Assert.That(time, Is.EqualTo(.5));
    }
    [TestCase(false)]
    [TestCase(true)]
    public void PriorChildControlSurvivesRootSwitchUntilNewAuthoredControl(bool stopped)
    {
        var first = new AnObjectControlInfoParameter { _targetName = "child", _startTime = 3, _targetLabel = "loop", _targetIsStop = stopped };
        var last = new AnObjectControlInfoParameter { _targetName = "child", _startTime = 8.5f, _targetLabel = "end" };
        var motion = Motion(Label("idle", 0, 1), Label("in", 2, 6, "", first), Label("out", 8, 10, "", last));
        var child = new AnObjectParameter { _objectName = "child", _timeRange = new Vector2(2, 10) };
        var clock = new AnMotionClock(motion, 4, "in").WithLabel("out", 20);
        clock.TryChildTime(child, 20.25, out double time, out var control);
        Assert.That(control, Is.SameAs(first)); Assert.That(time, Is.EqualTo(stopped ? 0 : 19.25));
        clock.TryChildTime(child, 20.75, out time, out control);
        Assert.That(control, Is.SameAs(last)); Assert.That(time, Is.EqualTo(.25));
    }
    [Test]
    public void RewindThenNewCommandDiscardsTheAbandonedFuture()
    {
        var clock = new AnMotionClock(Comment(), 4, "in").WithLabel("out", 10).WithLabel("end", 20);
        var revised = clock.WithLabel("in", 8);
        Assert.That(revised.Sample(30).Label._name, Is.EqualTo("in_end"));
        Assert.That(clock.Sample(30).Label._name, Is.EqualTo("end"));
        Assert.That(revised.Sample(7).Label._name, Is.EqualTo("in_end"));
    }
    [Test]
    public void CompanionStartIsDerivedFromAuthoredLocatorVisibility()
    {
        var clock = new AnMotionClock(Motion(Label("unused", 0, 1), Label("in", 7, 10, "held"), Label("held", 10, 12)), 20, "in");
        Assert.That(clock.TryFirstVisibleTime(new Vector2(8.25f, 12), out double start), Is.True);
        Assert.That(start, Is.EqualTo(1.25));
        Assert.That(clock.TryFirstVisibleTime(new Vector2(12, 13), out _), Is.False);
    }
    [Test]
    public void SwitchValidatesLabelAndFiniteNonnegativeClock()
    {
        var clock = new AnMotionClock(Comment(), 4, "in");
        Assert.Throws<InvalidOperationException>(() => clock.WithLabel("missing", 1));
        Assert.Throws<ArgumentException>(() => clock.WithLabel("", 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.WithLabel("out", double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.WithLabel("out", -1));
    }
    [Test]
    public void CommentTexturePathUsesSixDigitCardNotCharacterId()
    {
        Assert.That(GachaCommentOverlay.CommentTexturePath(42), Is.EqualTo("gacha/comment/gacha_comment_000042"));
        Assert.That(GachaCommentOverlay.CommentTexturePath(108902), Is.EqualTo("gacha/comment/gacha_comment_108902"));
    }
    [Test]
    public void InstalledUiCameraSettingsReadWithoutHardcodedProjectionOrPathIds()
    {
        string persistent = Environment.GetEnvironmentVariable("UMA_NATIVE_PERSISTENT");
        if (string.IsNullOrEmpty(persistent)) Assert.Ignore("Set UMA_NATIVE_PERSISTENT for installed native metadata validation.");
        var data = AnNativeUiCameraSettings.ReadInstalled(persistent, "GachaMainView");
        Assert.That(data.OrthographicSize, Is.GreaterThan(0));
        Assert.That(data.Near, Is.LessThan(data.Far));
        Assert.That(data.LocalPosition.z, Is.LessThan(0));
        Assert.That(data.CullingMask, Is.Not.Zero);
        Assert.That(data.CanvasSortingOrder, Is.GreaterThan(0));
    }
}
