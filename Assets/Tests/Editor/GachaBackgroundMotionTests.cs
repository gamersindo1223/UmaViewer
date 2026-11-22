using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaBackgroundMotionTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<GachaClipSampler> samplers = new List<GachaClipSampler>();
    readonly List<GachaPrefabTrack> tracks = new List<GachaPrefabTrack>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    AnimationClip Clip(string name, float from)
    {
        var clip = Own(new AnimationClip { name = name });
        clip.SetCurve("", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, from, 10, from + 10));
        return clip;
    }
    static KeyFloat Value(float value, bool valid = true) => new KeyFloat { _value = value, _isValid = valid };
    static TimelineKeyBackGroundData Key(int frame, AnimationClip clip, bool valid = true) => new TimelineKeyBackGroundData
    {
        _frame = frame, _isValidClip = valid, _clip = clip, _visible = true, _isPlay = true,
        _motionHeadTime = Value(0, false), _playSpeed = Value(1, false)
    };
    [TearDown]
    public void Cleanup()
    {
        foreach (var track in tracks) { if (track.Root != null) Object.DestroyImmediate(track.Root); track.Dispose(); }
        foreach (var sampler in samplers) sampler.Dispose();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        tracks.Clear(); samplers.Clear(); objects.Clear();
    }

    [Test]
    public void GateInvalidNonNullPayloadNeverSelectsTheUnrelatedClip()
    {
        var invalid = Clip("unrelated authored payload", 100);
        var keys = new[] { Key(0, null), Key(63, invalid, false), Key(128, null), Key(146, null) };
        foreach (float time in new[] { 0f, 2.1f, 2.9f, 3.7833333f, 4.3f, 5f })
        {
            var sample = GachaBackgroundMotion.Evaluate(keys, time);
            Assert.That(sample.HasClipCommand, Is.True);
            Assert.That(sample.Clip, Is.Null);
            Assert.That(sample.IsTimeBound, Is.False);
        }
    }
    [Test]
    public void InvalidClipRetainsOriginWhileHeadAndSpeedAreIndependentCommands()
    {
        var a = Clip("first", 0); var b = Clip("invalid second", 100);
        var first = Key(30, a); first._motionHeadTime = Value(.25f); first._playSpeed = Value(2);
        var next = Key(60, b, false); next._playSpeed = Value(3);
        var sample = GachaBackgroundMotion.Evaluate(new[] { first, next }, 3);
        Assert.That(sample.Clip, Is.SameAs(a)); Assert.That(sample.OriginFrame, Is.EqualTo(30));
        Assert.That(sample.HeadTime, Is.EqualTo(.25f)); Assert.That(sample.Speed, Is.EqualTo(3));
        Assert.That(sample.Seconds, Is.EqualTo(5.25f));
    }
    [Test]
    public void ValidSameClipRestartsOriginButDoesNotResetHeadOrSpeed()
    {
        var a = Clip("first", 0);
        var first = Key(0, a); first._motionHeadTime = Value(.1f); first._playSpeed = Value(2);
        var sample = GachaBackgroundMotion.Evaluate(new[] { first, Key(60, a) }, 2.5f);
        Assert.That(sample.OriginFrame, Is.EqualTo(60)); Assert.That(sample.Seconds, Is.EqualTo(.8f).Within(.000001f));
    }
    [Test]
    public void ValidNullRemovesContributionAndInvalidPointerCannotResurrectIt()
    {
        var a = Clip("first", 0); var b = Clip("ignored", 100);
        var keys = new[] { Key(0, a), Key(30, null), Key(60, b, false) };
        Assert.That(GachaBackgroundMotion.Evaluate(keys, 2.5f).Clip, Is.Null);
        Assert.That(GachaBackgroundMotion.Evaluate(keys, .5f).Clip, Is.SameAs(a), "Backward seek reconstructs the prefix.");
    }
    [Test]
    public void PlayFlagAndApplicationLoopDoNotGateOrModuloAnimationTime()
    {
        var a = Clip("first", 0); var key = Key(0, a); key._isPlay = false; key.IsTimeAnimationLoop = true;
        var sample = GachaBackgroundMotion.Evaluate(new[] { key }, 12);
        Assert.That(sample.IsTimeBound, Is.True); Assert.That(sample.Seconds, Is.EqualTo(12));
        key.IsUnbindTime = true;
        Assert.That(GachaBackgroundMotion.Evaluate(new[] { key }, 12).IsTimeBound, Is.False);
    }
    [Test]
    public void ClearIsIdempotentAndTheSameClipCanReconnectWithoutResettingAuthoredTransform()
    {
        var root = Own(new GameObject("background graph"));
        var sampler = new GachaClipSampler(root.AddComponent<Animator>(), "test background"); samplers.Add(sampler);
        var clip = Clip("first", 10);
        sampler.Sample(clip, 2); Assert.That(root.transform.localPosition.x, Is.EqualTo(12).Within(.0001f));
        sampler.Clear(); sampler.Clear();
        root.transform.localPosition = new Vector3(55, 2, 3);
        Assert.That(root.transform.localPosition, Is.EqualTo(new Vector3(55, 2, 3)));
        sampler.Sample(clip, 1); Assert.That(root.transform.localPosition.x, Is.EqualTo(11).Within(.0001f));
    }
    [Test]
    public void BackgroundTrackIgnoresInvalidClipAndPreservesTimelineTransformsAfterNull()
    {
        var source = Own(new GameObject("background source"));
        var parent = Own(new GameObject("session"));
        var a = Clip("valid", 10); var b = Clip("invalid", 100);
        var first = Key(0, a); var invalid = Key(30, b, false); var clear = Key(90, null);
        clear._usePosition = true; clear._pos = new Vector3(55, 2, 3);
        var data = new TimelineBackGroundData { _keys = new TimelineKeyBackGroundDataList
            { _prefab = source, thisList = new List<TimelineKeyBackGroundData> { first, invalid, clear } } };
        var track = new GachaPrefabTrack(data, parent.transform); tracks.Add(track);
        track.Evaluate(.5f); track.Evaluate(2);
        Assert.That(track.Root.transform.localPosition.x, Is.EqualTo(12).Within(.0001f));
        track.Evaluate(3); Assert.That(track.Root.transform.localPosition, Is.EqualTo(clear._pos));
        track.Evaluate(3.5f); Assert.That(track.Root.transform.localPosition, Is.EqualTo(clear._pos));
        track.Reset(); track.Evaluate(.5f);
        Assert.That(track.Root.transform.localPosition.x, Is.EqualTo(10.5f).Within(.0001f));
    }
}
