using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

// Synthetic Edit-mode coverage of the real worksheet dispatch and legacy clip sampler.
// No Director, Play-mode transition, catalog/Config access or StageController binding.
[Category("Engine")]
public class LiveAnimationTimeTests
{
    private GameObject _timelineRoot, _animationRoot;
    private LiveTimelineControl _control;
    private LiveTimelineWorkSheet _sheet;
    private LiveTimelineAnimationData _group;
    private MethodInfo _update;
    private readonly List<AnimationUpdateInfo> _updates = new List<AnimationUpdateInfo>();
    private readonly List<AnimationClip> _clips = new List<AnimationClip>();

    [SetUp]
    public void SetUp()
    {
        _timelineRoot = new GameObject("Synthetic animation timeline");
        _timelineRoot.SetActive(false); // Avoid LiveTimelineControl.Awake / global Director state.
        _control = _timelineRoot.AddComponent<LiveTimelineControl>();
        _sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        _group = new LiveTimelineAnimationData { name = "Synthetic animation", keys = new LiveTimelineKeyAnimationDataList() };
        _sheet.animationList = new List<LiveTimelineAnimationData> { _group };
        _control.OnUpdateAnimation += (ref AnimationUpdateInfo info) => _updates.Add(info);
        _update = typeof(LiveTimelineControl).GetMethod("AlterUpdate_AnimationControl", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(_update, Is.Not.Null);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_timelineRoot);
        Object.DestroyImmediate(_animationRoot);
        Object.DestroyImmediate(_sheet);
        foreach (var clip in _clips) Object.DestroyImmediate(clip);
        _clips.Clear();
        _updates.Clear();
    }

    [Test]
    public void Schema_UsesNativeUppercaseFieldsAndDefaultsToLegacyTime()
    {
        // October dump.cs:1098041-42 / 1104191-92: exact serialized names and types.
        foreach (var type in new[] { typeof(LiveTimelineKeyAnimationData), typeof(AnimationUpdateInfo) })
        {
            Assert.That(type.GetField("AnimationTime").FieldType, Is.EqualTo(typeof(float)));
            Assert.That(type.GetField("UseAnimationTime").FieldType, Is.EqualTo(typeof(bool)));
        }
        var key = JsonUtility.FromJson<LiveTimelineKeyAnimationData>("{\"AnimationTime\":1.25,\"UseAnimationTime\":true}");
        Assert.That(key.AnimationTime, Is.EqualTo(1.25f));
        Assert.That(key.UseAnimationTime, Is.True);
        key = JsonUtility.FromJson<LiveTimelineKeyAnimationData>("{\"speed\":2,\"offsetTime\":0.25}");
        Assert.That(key.AnimationTime, Is.Zero);
        Assert.That(key.UseAnimationTime, Is.False);
        Assert.That(default(AnimationUpdateInfo).UseAnimationTime, Is.False);
    }

    [Test]
    public void Timeline_HoldsCurrentSpeedAndSelectorsWhileInterpolatingOnlyTime()
    {
        SetKeys(new LiveTimelineKeyAnimationData { frame = 60, animationID = 0, speed = 2, offsetTime = 0.25f,
                wrapMode = WrapMode.Loop, AnimationTime = 0.5f, UseAnimationTime = true },
            new LiveTimelineKeyAnimationData { frame = 120, animationID = 1, speed = 8, offsetTime = 4,
                wrapMode = WrapMode.ClampForever, AnimationTime = 1.5f, UseAnimationTime = false,
                interpolateType = LiveCameraInterpolateType.Linear });
        var info = Evaluate(90);
        Assert.That(info.data, Is.SameAs(_group));
        Assert.That(info.animationId, Is.Zero);
        Assert.That(info.speed, Is.EqualTo(2));
        Assert.That(info.offsetTime, Is.EqualTo(0.25f));
        Assert.That(info.wrapMode, Is.EqualTo(WrapMode.Loop));
        Assert.That(info.progressTime, Is.EqualTo(0.5f));
        Assert.That(info.AnimationTime, Is.EqualTo(1));
        Assert.That(info.UseAnimationTime, Is.True);
        info = Evaluate(120);
        Assert.That(info.animationId, Is.EqualTo(1));
        Assert.That(info.speed, Is.EqualTo(8));
        Assert.That(info.offsetTime, Is.EqualTo(4));
        Assert.That(info.wrapMode, Is.EqualTo(WrapMode.ClampForever));
        Assert.That(info.progressTime, Is.Zero);
        Assert.That(info.AnimationTime, Is.EqualTo(1.5f));
        Assert.That(info.UseAnimationTime, Is.False);
    }

    [Test]
    public void Timeline_UsesNextKeyCurveAndPreservesOvershootEvenWhenOverrideIsDisabled()
    {
        var next = new LiveTimelineKeyAnimationData { frame = 60, speed = 9, AnimationTime = 2.5f,
            UseAnimationTime = true, interpolateType = LiveCameraInterpolateType.Curve,
            curve = new AnimationCurve(new Keyframe(0, 0, 0, 0), new Keyframe(1, 1, 0, 0)) };
        SetKeys(new LiveTimelineKeyAnimationData { frame = 0, speed = 2, AnimationTime = 0.5f,
            interpolateType = LiveCameraInterpolateType.Curve, curve = AnimationCurve.Linear(0, 0, 1, 0) }, next);
        var info = Evaluate(15); // Destination smoothstep(0.25) = 0.15625, not linear or the current curve.
        Assert.That(info.AnimationTime, Is.EqualTo(0.8125f).Within(0.00001f));
        Assert.That(info.speed, Is.EqualTo(2));
        Assert.That(info.UseAnimationTime, Is.False);
        next.curve = AnimationCurve.Linear(0, 0, 1, 2);
        Assert.That(Evaluate(45).AnimationTime, Is.EqualTo(3.5f).Within(0.00001f));
    }

    [Test]
    public void Timeline_NextStepKeyDoesNotInterpolateOrEnableOverrideEarly()
    {
        SetKeys(new LiveTimelineKeyAnimationData { frame = 0, AnimationTime = 0.25f,
                interpolateType = LiveCameraInterpolateType.Curve },
            new LiveTimelineKeyAnimationData { frame = 60, AnimationTime = 2, UseAnimationTime = true });
        var info = Evaluate(30);
        Assert.That(info.AnimationTime, Is.EqualTo(0.25f));
        Assert.That(info.UseAnimationTime, Is.False);
        Assert.That(Evaluate(60).UseAnimationTime, Is.True);
    }

    [Test]
    public void Timeline_DuplicateFramesBoundariesAndBackwardSeekSelectCurrentKey()
    {
        SetKeys(new LiveTimelineKeyAnimationData { frame = 60, AnimationTime = 0.25f },
            new LiveTimelineKeyAnimationData { frame = 120, AnimationTime = 1 },
            new LiveTimelineKeyAnimationData { frame = 120, AnimationTime = 2, UseAnimationTime = true,
                interpolateType = LiveCameraInterpolateType.Linear },
            new LiveTimelineKeyAnimationData { frame = 180, AnimationTime = 3 });
        Dispatch(59);
        Assert.That(_updates, Is.Empty);
        Assert.That(Evaluate(60).AnimationTime, Is.EqualTo(0.25f));
        Assert.That(Evaluate(119).UseAnimationTime, Is.False);
        var info = Evaluate(120);
        Assert.That(info.AnimationTime, Is.EqualTo(2));
        Assert.That(info.UseAnimationTime, Is.True);
        Assert.That(info.progressTime, Is.Zero);
        Assert.That(Evaluate(121).progressTime, Is.EqualTo(1f / 60).Within(0.000001f));
        info = Evaluate(240);
        Assert.That(info.AnimationTime, Is.EqualTo(3));
        Assert.That(info.progressTime, Is.EqualTo(1));
        Assert.That(info.UseAnimationTime, Is.False);
        Assert.That(Evaluate(120).AnimationTime, Is.EqualTo(2));
        Assert.That(Evaluate(60).AnimationTime, Is.EqualTo(0.25f));
        Dispatch(59);
        Assert.That(_updates, Is.Empty);
    }

    [Test]
    public void Timeline_HonorsEmptyDisabledAndPlayModeListGates()
    {
        Dispatch(0);
        Assert.That(_updates, Is.Empty);
        SetKeys(new LiveTimelineKeyAnimationData());
        _group.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Dispatch(0);
        Assert.That(_updates, Is.Empty);
        _group.keys.attribute = 0;
        _group.keys.playMode = TimelineKeyPlayMode.LightOnly;
        Dispatch(0);
        Assert.That(_updates, Is.Empty);
        typeof(LiveTimelineControl).GetField("_playMode", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(_control, TimelinePlayerMode.Light);
        Evaluate(0);
        _sheet.animationList = null;
        Dispatch(0);
        Assert.That(_updates, Is.Empty);
    }

    [Test]
    public void WorksheetToController_OverrideEnableDisableLegacyFallbackAndBackwardSeek()
    {
        var controller = CreateController();
        _control.OnUpdateAnimation += (ref AnimationUpdateInfo info) => controller.UpdateStatus(info);
        SetKeys(new LiveTimelineKeyAnimationData { frame = 0, speed = 2, offsetTime = 0.25f, AnimationTime = 3 },
            new LiveTimelineKeyAnimationData { frame = 60, speed = 9, offsetTime = 5, AnimationTime = 1.5f, UseAnimationTime = true },
            new LiveTimelineKeyAnimationData { frame = 120, speed = 1, offsetTime = 0.5f, AnimationTime = 3 });
        float[] frames = { 30, 60, 90, 120, 150, 75, 15 };
        float[] times = { 1.25f, 1.5f, 1.5f, 0.5f, 1, 1.5f, 0.75f };
        for (int i = 0; i < frames.Length; i++)
        {
            Evaluate(frames[i]);
            Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(times[i]).Within(0.00001f), "Frame " + frames[i]);
            Assert.That(controller.Animation[controller.AnimationClipNameArray[0]].time, Is.EqualTo(times[i]).Within(0.00001f));
        }
        Assert.That(controller.Animation.playAutomatically, Is.False);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Controller_ClipChangeAtEqualTimeStillResamples(bool useOverride)
    {
        var controller = CreateController();
        var info = new AnimationUpdateInfo { speed = 1, progressTime = 1.25f, AnimationTime = 1.25f,
            UseAnimationTime = useOverride, wrapMode = WrapMode.ClampForever };
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(1.25f).Within(0.00001f));
        info.animationId = 1;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(11.25f).Within(0.00001f));
        info.animationId = 0;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(1.25f).Within(0.00001f));
        Assert.That(controller.Animation[controller.AnimationClipNameArray[1]].enabled, Is.False);
    }

    [Test]
    public void Controller_UnchangedOrApproximatelyEqualTimeSkipsSampleButRewindSamples()
    {
        var controller = CreateController();
        var info = new AnimationUpdateInfo { AnimationTime = 1.25f, UseAnimationTime = true };
        controller.UpdateStatus(info);
        _animationRoot.transform.localPosition = new Vector3(42, 0, 0);
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(42));
        info.AnimationTime = 1.2500001f;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(42));
        info.AnimationTime = 0.25f;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(0.25f).Within(0.00001f));
    }

    [TestCase(-1)]
    [TestCase(2)]
    public void Controller_InvalidClipIdDoesNotChangePoseOrSampleCache(int invalidId)
    {
        var controller = CreateController();
        var info = new AnimationUpdateInfo { AnimationTime = 1.25f, UseAnimationTime = true };
        controller.UpdateStatus(info);
        info.animationId = invalidId;
        info.AnimationTime = 2;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(1.25f).Within(0.00001f));
        _animationRoot.transform.localPosition = new Vector3(42, 0, 0);
        info.animationId = 0;
        info.AnimationTime = 1.25f;
        controller.UpdateStatus(info);
        Assert.That(_animationRoot.transform.localPosition.x, Is.EqualTo(42));
    }

    private void SetKeys(params LiveTimelineKeyAnimationData[] keys)
    {
        foreach (var key in keys) _group.keys.Add(key);
    }

    private void Dispatch(float frame)
    {
        _updates.Clear();
        _update.Invoke(_control, new object[] { _sheet, frame });
    }

    private AnimationUpdateInfo Evaluate(float frame)
    {
        Dispatch(frame);
        Assert.That(_updates.Count, Is.EqualTo(1));
        return _updates[0];
    }

    private AnimationObjectController CreateController()
    {
        _animationRoot = new GameObject("Synthetic animated object");
        var animation = _animationRoot.AddComponent<Animation>();
        animation.playAutomatically = false;
        animation.cullingType = AnimationCullingType.AlwaysAnimate;
        for (int i = 0; i < 2; i++)
        {
            var clip = new AnimationClip { legacy = true, name = "Synthetic clip " + i };
            _clips.Add(clip);
            clip.SetCurve("", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, i * 10, 4, i * 10 + 4));
            animation.AddClip(clip, clip.name);
        }
        var controller = _animationRoot.AddComponent<AnimationObjectController>();
        Assert.That(controller.Initialize(), Is.True);
        Assert.That(controller.AnimationClipNameArray, Is.EqualTo(new[] { _clips[0].name, _clips[1].name }));
        return controller;
    }
}
