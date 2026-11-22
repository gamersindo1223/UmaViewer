using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class LiveTimelineMotionSequenceTests
{
    private GameObject _root;
    private GameObject _actor;
    private Transform _position;
    private Director _savedDirector;
    private Director _director;
    private LiveTimelineControl _timeline;
    private Animation _animation;
    private AnimationClip _clip;
    private LiveTimelineMotionSequence _sequence;
    private LiveTimelineKeyCharaMotionSeqDataList _motion;
    private LiveTimelineKeyTimescaleDataList _timescales;
    private FieldInfo _instanceField;

    [SetUp]
    public void SetUp()
    {
        _instanceField = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        _savedDirector = Director.instance;
        _root = new GameObject("Motion timing test");
        _root.SetActive(false);
        _director = _root.AddComponent<Director>();
        _director.sliderControl = _root.AddComponent<SliderControl>();
        _director.liveMode = 1;
        _timeline = _root.AddComponent<LiveTimelineControl>();
        _instanceField.SetValue(null, _director);

        _actor = new GameObject("Motion timing actor");
        _position = new GameObject("Position").transform;
        _position.SetParent(_actor.transform, false);
        _position.localPosition = new Vector3(0f, 2f, 3f);
        _animation = _actor.AddComponent<Animation>();
        _animation.cullingType = AnimationCullingType.AlwaysAnimate;
        _clip = CreateClip(180f);
        _director.charaAnims = new List<Animation> { _animation };
        _motion = new LiveTimelineKeyCharaMotionSeqDataList();
        _timescales = new LiveTimelineKeyTimescaleDataList();
        _timeline._keyArray = new[] { _motion };
    }

    [TearDown]
    public void TearDown()
    {
        _instanceField.SetValue(null, _savedDirector);
        Object.DestroyImmediate(_actor);
        Object.DestroyImmediate(_clip);
        Object.DestroyImmediate(_root);
    }

    private static AnimationClip CreateClip(float length)
    {
        var clip = new AnimationClip { name = "Motion timing clip", legacy = true, frameRate = 60f };
        clip.SetCurve("Position", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0f, 0f, length, length));
        clip.SetCurve("Position", typeof(Transform), "localPosition.y", AnimationCurve.Constant(0f, length, 2f));
        clip.SetCurve("Position", typeof(Transform), "localPosition.z", AnimationCurve.Constant(0f, length, 3f));
        return clip;
    }

    private LiveTimelineKeyCharaMotionData Motion(int frame, int headFrame, float speed = 1f)
    {
        var key = new LiveTimelineKeyCharaMotionData
        {
            frame = frame, motionHeadFrame = headFrame, playSpeed = speed,
            isMotionHeadFrameAll = true, clip = _clip
        };
        _motion.Add(key);
        return key;
    }

    private void Scale(int frame, float scale)
    {
        _timescales.Add(new LiveTimelineKeyTimescaleData { frame = frame, Timescale = scale });
    }

    private void Initialize()
    {
        _sequence = new LiveTimelineMotionSequence();
        _sequence.Initialize(_actor.transform, 0, 0, _timeline);
    }

    private void AssertSample(float time, float expected)
    {
        _sequence.AlterUpdate(time, _timescales);
        Assert.That(_animation[_clip.name].time, Is.EqualTo(expected).Within(0.00001f), "clip time at " + time);
        Assert.That(_position.localPosition.x, Is.EqualTo(expected).Within(0.0001f), "sampled root at " + time);
        Assert.That(_position.localPosition.y, Is.EqualTo(2f));
        Assert.That(_position.localPosition.z, Is.EqualTo(3f));
        Assert.That(_actor.transform.position, Is.EqualTo(Vector3.zero));
        Assert.That(_animation[_clip.name].enabled, Is.False);
    }

    [Test]
    public void NoTimescaleKeysRetainsHeadOffsetAndPlaySpeed()
    {
        Motion(120, 30, 2f);
        Initialize();
        AssertSample(3f, 2.5f);
    }

    [Test]
    public void FutureTimescaleKeyDoesNotScaleThePrefix()
    {
        Motion(120, 60, 1.5f);
        Scale(600, 0.25f);
        Initialize();
        AssertSample(3f, 2.5f);
    }

    [TestCase(1.99f, 2.48f)]
    [TestCase(2f, 2.5f)]
    [TestCase(2.25f, 2.625f)]
    [TestCase(3f, 3f)]
    public void FirstTimescaleKeyRetainsTheWholeUnscaledPrefix(float time, float expected)
    {
        // Native GetAnimationTime 0x4A47290; GetCurrentTimescale 0x49FAC40 defaults to 1.
        Motion(60, 30, 2f);
        Scale(120, 0.25f);
        Initialize();
        AssertSample(time, expected);
    }

    [TestCase(0)]
    [TestCase(60)]
    [TestCase(120)]
    public void TimescaleAtOrBeforeMotionStartDoesNotDoubleCountThePrefix(int scaleFrame)
    {
        Motion(120, 60, 2f);
        Scale(scaleFrame, 0.25f);
        Initialize();
        AssertSample(3f, 1.5f);
    }

    [Test]
    public void MultipleTimescalesIncludeStoppedAndAcceleratedIntervals()
    {
        Motion(60, 30, 2f);
        Scale(120, 0.5f);
        Scale(180, 0f);
        Scale(240, 2f);
        Initialize();
        AssertSample(5f, 7.5f);
    }

    [Test]
    public void PerCharacterHeadOffsetIsNotScaled()
    {
        var key = Motion(60, 0);
        key.isMotionHeadFrameAll = false;
        key.motionHeadFrameSeparetes = new[] { 90 };
        Scale(120, 0.5f);
        Initialize();
        AssertSample(3f, 3f);
    }

    [Test]
    public void ZeroPlaySpeedPreservesHeadOffset()
    {
        Motion(60, 90, 0f);
        Scale(120, 0.3f);
        Initialize();
        AssertSample(3f, 1.5f);
    }

    [Test]
    public void LoopWrapsOnlyAfterTheCompleteIntervalIsIntegrated()
    {
        Object.DestroyImmediate(_clip);
        _clip = CreateClip(2f);
        Motion(60, 30, 2f).loop = true;
        Scale(120, 0.25f);
        Initialize();
        AssertSample(3f, 1f);
    }

    [Test]
    public void RewindAndRepeatedTimestampsDoNotRetainAnOldInterval()
    {
        Motion(60, 30, 2f);
        Scale(120, 0.5f);
        Scale(180, 0f);
        Scale(240, 2f);
        Initialize();
        AssertSample(5f, 7.5f);
        AssertSample(2f, 2.5f);
        AssertSample(3f, 3.5f);
        AssertSample(1.5f, 1.5f);
        AssertSample(3f, 3.5f);
        AssertSample(3f, 3.5f);
        AssertSample(4f, 3.5f);
    }

    [TestCase(1301, 1301, 56.1f)]
    [TestCase(3202, 584, 12.4666667f)]
    [TestCase(0, 0, 56.1f)]
    public void Song1083SlowMotionDoesNotRewindTheAnimatedPosition(int motionFrame, int headFrame, float atSlowStart)
    {
        // Loaded cutt_son1083 worksheet: groups 0/1/3, 2 (jump), and 4 (back dancers).
        // Evidence: teleport56_nov04_gzaf_ssn/motion-timescale-keys.json.
        Motion(motionFrame, headFrame);
        Motion(3393, 3393);
        Scale(3366, 0.3f);
        Scale(3393, 1f);
        Initialize();

        for (int frame = 3360; frame < 3393; frame++)
        {
            float time = frame / 60f;
            float expected = atSlowStart + (time - 56.1f) * (frame < 3366 ? 1f : 0.3f);
            AssertSample(time, expected);
        }
        AssertSample(56.347f, atSlowStart + 0.247f * 0.3f);
        AssertSample(56.55f, 56.55f); // The authored next motion key resets its head frame.
        AssertSample(57f, 57f);
        AssertSample(56.35f, atSlowStart + 0.25f * 0.3f);
        AssertSample(56.35f, atSlowStart + 0.25f * 0.3f);
        AssertSample(56.1f, atSlowStart);
    }
}
