using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveFacialEyeTrackSelectorTests
{
    private static LiveTimelineKeyFacialEyeTrackData Eye(int frame, int value, int flags = 0)
        => new LiveTimelineKeyFacialEyeTrackData { frame = frame, horizontalRatePer = value, attribute = (LiveTimelineKeyAttribute)flags };

    private static LiveTimelineKeyFacialEyeTrackDataList Track(params LiveTimelineKeyFacialEyeTrackData[] keys)
    {
        var result = new LiveTimelineKeyFacialEyeTrackDataList();
        result.thisList.AddRange(keys);
        return result;
    }

    private static FacialDataUpdateInfo Select(LiveTimelineKeyFacialEyeTrackDataList own,
        LiveTimelineKeyFacialEyeTrackDataList global, int slot, int selectedFrame = 90, int currentFrame = 60,
        TimelinePlayerMode mode = TimelinePlayerMode.Default)
    {
        var sentinel = Eye(0, -999);
        var info = new FacialDataUpdateInfo { eyeTrackPrev = sentinel, eyeTrackCur = sentinel,
            eyeTrackNext = sentinel, eyeTrackKeyIndex = 999 };
        var facial = new LiveTimelineFacialData { eyeTrackKeys = own };
        LiveFacialEyeTrackSelector.Apply(ref info, facial, global, slot, selectedFrame, currentFrame, mode);
        return info;
    }

    [Test]
    public void NonCenterMissingKeyFallsBackAtUnnoisedFrameAndKeepsOriginalNeighbors()
    {
        var previous = Eye(0, 1); var current = Eye(60, 2); var next = Eye(80, 3);
        var global = Track(previous, current, next);
        foreach (var own in new[] { null, Track(), Track(Eye(100, 4)) })
        {
            var info = Select(own, global, 1);
            Assert.That(info.eyeTrackPrev, Is.SameAs(previous));
            Assert.That(info.eyeTrackCur, Is.SameAs(current), "Fallback must use60, not noised90.");
            Assert.That(info.eyeTrackNext, Is.SameAs(next));
            Assert.That(info.eyeTrackKeyIndex, Is.EqualTo(1));
        }
    }

    [Test]
    public void NonCenterNopUsesGlobalButOrdinaryKeyStaysOwnAtNoisedFrame()
    {
        var global = Eye(60, 1); var own0 = Eye(0, 2); var own90 = Eye(80, 3);
        var own = Track(own0, own90);
        Assert.That(Select(own, Track(global), 1).eyeTrackCur, Is.SameAs(own90));
        own90.attribute = (LiveTimelineKeyAttribute)LiveFacialEyeTrackSelector.NativeNopAttribute;
        Assert.That(Select(own, Track(global), 1).eyeTrackCur, Is.SameAs(global));
        Assert.That(own90.attribute, Is.EqualTo((LiveTimelineKeyAttribute)0x10000));
    }

    [Test]
    public void PhysicalCenterNeverFallsBackEvenWhenMappedFacialTrackIsNonCenter()
    {
        var global = Eye(0, 7);
        Assert.That(Select(Track(), Track(global), 0).eyeTrackCur, Is.Null);
        var nop = Eye(0, 8, 0x10000);
        Assert.That(Select(Track(nop), Track(global), 0).eyeTrackCur, Is.SameAs(nop));
        // Conversely, a noncenter physical actor using facial1Set still gets fallback.
        Assert.That(Select(Track(nop), Track(global), 19).eyeTrackCur, Is.SameAs(global));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void DisabledOrModeIneligibleOwnListDoesNotSelectGlobalWhenRawOwnKeyExists(bool disabled)
    {
        var key = Eye(0, 1);
        var own = Track(key);
        if (disabled) own.attribute = LiveTimelineKeyDataListAttr.Disable;
        else own.playMode = TimelineKeyPlayMode.LightOnly;
        var result = Select(own, Track(Eye(0, 2)), 1);
        Assert.That(result.eyeTrackCur, Is.Null, "Native checks raw key before final list gate, not first enabled track.");
        Assert.That(result.eyeTrackPrev, Is.Null); Assert.That(result.eyeTrackNext, Is.Null);
        own.attribute = 0;
        Assert.That(Select(own, Track(Eye(0, 2)), 1, mode: TimelinePlayerMode.Light).eyeTrackCur, Is.SameAs(key));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FinallyChosenGlobalListHonorsItsOwnGateWithoutBorrowingStaleState(bool disabled)
    {
        var own = Track(Eye(0, 1, 0x10000));
        var key = Eye(0, 2); var global = Track(key);
        if (disabled) global.attribute = LiveTimelineKeyDataListAttr.Disable;
        else global.playMode = TimelineKeyPlayMode.LightOnly;
        var result = Select(own, global, 1);
        Assert.That(result.eyeTrackCur, Is.Null); Assert.That(result.eyeTrackKeyIndex, Is.EqualTo(-1));
        global.attribute = 0;
        Assert.That(Select(own, global, 1, mode: TimelinePlayerMode.Light).eyeTrackCur, Is.SameAs(key));
    }

    [Test]
    public void MissingGlobalAfterNopClearsEveryEyeTrackField()
    {
        var result = Select(Track(Eye(0, 1, 0x10000)), null, 1);
        Assert.That(result.eyeTrackPrev, Is.Null); Assert.That(result.eyeTrackCur, Is.Null);
        Assert.That(result.eyeTrackNext, Is.Null); Assert.That(result.eyeTrackKeyIndex, Is.EqualTo(-1));
    }

    [Test]
    public void SharedTrackDoesNotLeakStateBetweenSlotsOrAfterRewind()
    {
        var early = Eye(0, 1); var nop = Eye(60, 2, 0x10000); var later = Eye(120, 3);
        var own = Track(early, nop, later); var fallback = Eye(0, 4); var global = Track(fallback);
        Assert.That(Select(own, global, 0).eyeTrackCur, Is.SameAs(nop));
        Assert.That(Select(own, global, 1).eyeTrackCur, Is.SameAs(fallback));
        Assert.That(Select(own, global, 1, 120, 120).eyeTrackCur, Is.SameAs(later));
        Assert.That(Select(own, global, 1, 30, 30).eyeTrackCur, Is.SameAs(early));
        Assert.That(Select(own, global, 1).eyeTrackCur, Is.SameAs(fallback));
    }

    [Test]
    public void ProductionDispatchUsesActualWorksheetFallbackAndPhysicalActorSlot()
    {
        var instance = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        var saved = Director.instance;
        GameObject root = null;
        LiveTimelineData data = null;
        LiveTimelineWorkSheet sheet = null;
        try
        {
            root = new GameObject("Synthetic production eye fallback") { hideFlags = HideFlags.HideAndDontSave };
            root.SetActive(false);
            var director = root.AddComponent<Director>();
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
            var control = root.AddComponent<LiveTimelineControl>();
            var noise = new LiveFacialNoiseState((lo, hi) => hi - 1);
            noise.Initialize();
            typeof(LiveTimelineControl).GetField("_facialNoiseState", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(control, noise);
            director._liveTimelineControl = control;
            instance.SetValue(null, director);
            sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
            sheet.SheetType = LiveTimelineDefine.SheetIndex.MainLive; sheet.enableAtRuntime = true;
            var shared = EmptyFacial();
            sheet.facial1Set = shared;
            sheet.other4FacialArray = new[] { EmptyFacial() };
            sheet.timescaleKeys = new LiveTimelineKeyTimescaleDataList();
            var nop = Eye(0, 10, 0x10000); shared.eyeTrackKeys.thisList.Add(nop);
            var fallback = Eye(0, 20);
            var field = typeof(LiveTimelineWorkSheet).GetField("other4EyeTrackKeys");
            Assert.That(field, Is.Not.Null, "The native worksheet field must survive deserialization, not only helper fixtures.");
            field.SetValue(sheet, Track(fallback));
            data = ScriptableObject.CreateInstance<LiveTimelineData>();
            data.FacialLineType = LiveTimelineData.FacialTimelineType.Motion;
            data.characterSettings = new LiveTimelineCharacterSettings { motionSequenceIndices = new[] { 0, 0 } };
            data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
            control.data = data;
            control.SelectWorksheet(0);
            var deliveries = new Dictionary<int, FacialDataUpdateInfo>();
            control.OnUpdateFacial += (info, time, slot) => deliveries[slot] = info;
            control.AlterUpdate_FacialData(1f);
            Assert.That(deliveries.Count, Is.EqualTo(2));
            Assert.That(deliveries[0].eyeTrackCur, Is.SameAs(nop));
            Assert.That(deliveries[1].eyeTrackCur, Is.SameAs(fallback));
        }
        finally
        {
            instance.SetValue(null, saved);
            if (root != null) Object.DestroyImmediate(root);
            if (data != null) Object.DestroyImmediate(data);
            if (sheet != null) Object.DestroyImmediate(sheet);
        }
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
