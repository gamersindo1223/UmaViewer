using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Actual LiveTimelineControl event delivery, not a helper-to-helper composition certificate.
// No PlayerLoop, timing settings, global RNG seed, live loading or native solver is involved.
public class LiveFacialNoiseIntegrationTests
{
    private GameObject root;
    private Director savedDirector, director;
    private FieldInfo instanceField;
    private LiveTimelineControl control;
    private LiveTimelineData data;
    private LiveTimelineWorkSheet sheet;
    private LiveFacialNoiseState noise;
    private int randomCalls;
    private readonly Dictionary<int, Delivery> deliveries = new Dictionary<int, Delivery>();

    // Identity-shuffled native 20-entry ramp at limit .5: ((1/19f-.5f)*2f)*.5f.
    private const float Slot1Offset = -0.44736841320991516f;
    private struct Delivery { public FacialDataUpdateInfo Info; public float Time; }

    [SetUp]
    public void SetUp()
    {
        instanceField = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        savedDirector = Director.instance;
        root = new GameObject("Synthetic actual facial noise dispatch") { hideFlags = HideFlags.HideAndDontSave };
        root.SetActive(false);
        director = root.AddComponent<Director>();
        director.sliderControl = root.AddComponent<SliderControl>();
        director.characterCount = director.allowCount = 2;
        director.charaObjs = new List<Transform>();
        for (int i = 0; i < 2; ++i)
        {
            var actor = new GameObject("Actor slot " + i);
            actor.transform.SetParent(root.transform, false);
            director.charaObjs.Add(actor.transform);
            director.CharaContainerScript.Add(actor.AddComponent<UmaContainerCharacter>());
        }
        control = root.AddComponent<LiveTimelineControl>();
        director._liveTimelineControl = control;
        instanceField.SetValue(null, director);
        randomCalls = 0;
        noise = new LiveFacialNoiseState((lo, hi) => { ++randomCalls; return hi - 1; });
        noise.Initialize();
        typeof(LiveTimelineControl).GetField("_facialNoiseState", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(control, noise);
        sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        sheet.SheetType = LiveTimelineDefine.SheetIndex.MainLive;
        sheet.enableAtRuntime = true;
        sheet.facial1Set = EmptyFacial();
        sheet.other4FacialArray = new[] { EmptyFacial() };
        sheet.timescaleKeys = new LiveTimelineKeyTimescaleDataList();
        sheet.facialNoiseKeys = new LiveTimelineKeyFacialNoiseDataList();
        sheet.facialNoiseKeys.thisList.Add(new LiveTimelineKeyFacialNoiseData { frame = 0, EnableCharacterBitFlag = 1 << 1 });
        sheet.other4EyeTrackKeys = new LiveTimelineKeyFacialEyeTrackDataList();
        data = ScriptableObject.CreateInstance<LiveTimelineData>();
        data.FacialLineType = LiveTimelineData.FacialTimelineType.Character;
        data.characterSettings = new LiveTimelineCharacterSettings { motionSequenceIndices = new[] { 0, 1 } };
        data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
        control.data = data;
        control.SelectWorksheet(0);
        control.OnUpdateFacial += Record;
    }

    [TearDown]
    public void TearDown()
    {
        if (control != null) control.OnUpdateFacial -= Record;
        instanceField?.SetValue(null, savedDirector);
        if (root != null) Object.DestroyImmediate(root);
        if (data != null) Object.DestroyImmediate(data);
        if (sheet != null) Object.DestroyImmediate(sheet);
        deliveries.Clear();
    }

    private void Record(FacialDataUpdateInfo info, float time, int slot)
        => deliveries[slot] = new Delivery { Info = info, Time = time };

    private void Dispatch(float time)
    {
        deliveries.Clear();
        control.AlterUpdate_FacialData(time);
        Assert.That(deliveries.Count, Is.EqualTo(2));
        Assert.That(deliveries[0].Time, Is.EqualTo(time), "Native center offset is exactly0.");
        Assert.That(deliveries[1].Time, Is.EqualTo(time + Slot1Offset).Within(.000001f));
    }

    [Test]
    public void ActualControlUsesNoisedSelectionAndSeparateShiftedConsumerTime()
    {
        var early = new LiveTimelineKeyFacialMouthData { frame = 0, facialId = 11 };
        var late = new LiveTimelineKeyFacialMouthData { frame = 40, facialId = 22 };
        sheet.other4FacialArray[0].mouthKeys.thisList.AddRange(new[] { early, late });
        Dispatch(1f); // current60, noised33, event0.5526316.
        var info = deliveries[1].Info;
        Assert.That(info.mouthCur, Is.SameAs(early));
        Assert.That(info.mouthNext, Is.SameAs(late));
        Assert.That(info.mouthKeyIndex, Is.Zero);
        Assert.That(deliveries[1].Time, Is.EqualTo(.5526316f).Within(.000001f));
    }

    [Test]
    public void ActualControlGlobalDisableOnlyChangesSelectionNotEventTime()
    {
        var early = new LiveTimelineKeyFacialEarData { frame = 0 };
        var late = new LiveTimelineKeyFacialEarData { frame = 40 };
        sheet.other4FacialArray[0].earKeys.thisList.AddRange(new[] { early, late });
        Dispatch(1f);
        Assert.That(deliveries[1].Info.earCur, Is.SameAs(early));
        float firstEventTime = deliveries[1].Time;
        sheet.facialNoiseKeys.thisList[0].attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyFacialNoiseData.NoiseDisableAll;
        Dispatch(1f);
        Assert.That(deliveries[1].Info.earCur, Is.SameAs(late));
        Assert.That(deliveries[1].Time, Is.EqualTo(firstEventTime));
        Assert.That(randomCalls, Is.EqualTo(18));
    }

    [Test]
    public void ActualControlEyeFallbackUsesUnnoisedFrameWhileOtherChannelsUseNoisedFrame()
    {
        var nop = new LiveTimelineKeyFacialEyeTrackData { frame = 0,
            attribute = (LiveTimelineKeyAttribute)LiveFacialEyeTrackSelector.NativeNopAttribute };
        var ownLater = new LiveTimelineKeyFacialEyeTrackData { frame = 40 };
        sheet.other4FacialArray[0].eyeTrackKeys.thisList.AddRange(new[] { nop, ownLater });
        var globalEarly = new LiveTimelineKeyFacialEyeTrackData { frame = 0 };
        var globalNow = new LiveTimelineKeyFacialEyeTrackData { frame = 60 };
        var globalNext = new LiveTimelineKeyFacialEyeTrackData { frame = 80 };
        sheet.other4EyeTrackKeys.thisList.AddRange(new[] { globalEarly, globalNow, globalNext });
        Dispatch(1f);
        var info = deliveries[1].Info;
        Assert.That(info.eyeTrackPrev, Is.SameAs(globalEarly));
        Assert.That(info.eyeTrackCur, Is.SameAs(globalNow), "Fallback uses raw current60, not33.");
        Assert.That(info.eyeTrackNext, Is.SameAs(globalNext));
        Assert.That(info.eyeTrackKeyIndex, Is.EqualTo(1));
        Assert.That(deliveries[0].Info.eyeTrackCur, Is.Null, "Center never receives global noncenter fallback.");
    }

    [Test]
    public void ActualControlTailKeyUsesNoisedFrameButTailAnimationUsesUnshiftedLiveClock()
    {
        var early = new LiveTimelineKeyTailMotionData { frame = 0, UseTailRandomMotion = true, MotionIndex = 5 };
        var later = new LiveTimelineKeyTailMotionData { frame = 45, UseTailRandomMotion = true, MotionIndex = 7 };
        sheet.other4FacialArray[0].tailMotionKeys.thisList.AddRange(new[] { early, later });
        // A conflicting legacy worksheet carrier must never replace the resolved facial track.
        sheet.tailMotionDataList = new LiveTimelineKeyTailMotionDataList();
        sheet.tailMotionDataList.thisList.Add(new LiveTimelineKeyTailMotionData { frame = 0, UseTailRandomMotion = true, MotionIndex = 9 });
        Dispatch(1f);
        var info = deliveries[1].Info;
        Assert.That(info.tail, Is.SameAs(early));
        Assert.That(info.tailKeyIndex, Is.Zero);
        Assert.That(info.tailMotionSec, Is.EqualTo(1f).Within(.000001f));
        Assert.That(info.tailMotionSec, Is.Not.EqualTo(deliveries[1].Time));
        sheet.other4FacialArray[0].tailMotionKeys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Dispatch(1f);
        Assert.That(deliveries[1].Info.tail, Is.Null);
        Assert.That(deliveries[0].Info.tail, Is.Null);
    }

    [Test]
    public void ActualControlRepeatBackwardSeekAndSheetReselectionKeepSessionNoiseOffsets()
    {
        var early = new LiveTimelineKeyFacialMouthData { frame = 0 };
        var late = new LiveTimelineKeyFacialMouthData { frame = 60 };
        sheet.other4FacialArray[0].mouthKeys.thisList.AddRange(new[] { early, late });
        var offsets = new List<float>(noise.Offsets);
        Dispatch(1f); var initial = deliveries[1];
        Dispatch(2f); Assert.That(deliveries[1].Info.mouthCur, Is.SameAs(late));
        Dispatch(1f);
        Assert.That(deliveries[1].Info.mouthCur, Is.SameAs(initial.Info.mouthCur));
        Assert.That(deliveries[1].Time, Is.EqualTo(initial.Time));
        control.SelectWorksheet(0);
        Dispatch(1f);
        Assert.That(deliveries[1].Info.mouthCur, Is.SameAs(early));
        Assert.That(deliveries[1].Time, Is.EqualTo(initial.Time));
        Assert.That(noise.Offsets, Is.EqualTo(offsets));
        Assert.That(randomCalls, Is.EqualTo(18), "Seeking/rebinding the same sheet must not initialize new random offsets.");
    }

    private static LiveTimelineFacialData EmptyFacial()
    {
        return new LiveTimelineFacialData
        {
            faceKeys = new LiveTimelineKeyFacialFaceDataList(), mouthKeys = new LiveTimelineKeyFacialMouthDataList(),
            eyeKeys = new LiveTimelineKeyFacialEyeDataList(), eyebrowKeys = new LiveTimelineKeyFacialEyebrowDataList(),
            earKeys = new LiveTimelineKeyFacialEarDataList(), effectKeys = new LiveTimelineKeyFacialEffectDataList(),
            eyeTrackKeys = new LiveTimelineKeyFacialEyeTrackDataList(), tailMotionKeys = new LiveTimelineKeyTailMotionDataList()
        };
    }
}
