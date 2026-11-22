using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// These tests call the real Control event path. Resolver-only tests cannot certify runtime binding.
// Synthetic rigs do not establish native visual/spring parity and never start a live or change Time.
public class LiveFacialRoutingTests
{
    private GameObject root;
    private Director savedDirector, director;
    private FieldInfo instanceField;
    private LiveTimelineControl control;
    private LiveTimelineData data;
    private LiveTimelineWorkSheet sheet;
    private readonly List<Delivery> deliveries = new List<Delivery>();
    private readonly List<FaceDrivenKeyTarget> lipTargets = new List<FaceDrivenKeyTarget>();
    private Action<LiveTimelineKeyIndex, float> lipConsumer;

    private struct Delivery
    {
        public int Slot;
        public float Time;
        public FacialDataUpdateInfo Info;
    }

    [SetUp]
    public void SetUp()
    {
        instanceField = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        savedDirector = Director.instance;
        root = new GameObject("Synthetic facial routing") { hideFlags = HideFlags.HideAndDontSave };
        root.SetActive(false);
        director = root.AddComponent<Director>();
        director.sliderControl = root.AddComponent<SliderControl>();
        director.characterCount = director.allowCount = 3;
        director.charaObjs = new List<Transform>();
        for (int i = 0; i < 3; ++i)
        {
            var actor = new GameObject("Actor slot " + i);
            actor.transform.SetParent(root.transform, false);
            director.charaObjs.Add(actor.transform);
            director.CharaContainerScript.Add(actor.AddComponent<UmaContainerCharacter>());
        }
        control = root.AddComponent<LiveTimelineControl>();
        var noise = new LiveFacialNoiseState((lo, hi) => hi - 1);
        noise.Initialize(0);
        typeof(LiveTimelineControl).GetField("_facialNoiseState", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(control, noise); // Routing-only fixture; noise has its own native-contract tests.
        director._liveTimelineControl = control;
        instanceField.SetValue(null, director);
        sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        sheet.SheetType = LiveTimelineDefine.SheetIndex.MainLive;
        sheet.SheetVariationId = 0;
        sheet.enableAtRuntime = true;
        sheet.facial1Set = EmptyFacial();
        sheet.other4FacialArray = new[] { EmptyFacial(), EmptyFacial() };
        sheet.timescaleKeys = new LiveTimelineKeyTimescaleDataList();
        data = ScriptableObject.CreateInstance<LiveTimelineData>();
        data.FacialLineType = LiveTimelineData.FacialTimelineType.Character;
        data.characterSettings = new LiveTimelineCharacterSettings { motionSequenceIndices = new[] { 0, 1, 2 } };
        data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
        control.data = data;
        control.SelectWorksheet(0);
        control.OnUpdateFacial += Record;
    }

    [TearDown]
    public void TearDown()
    {
        if (control != null) control.OnUpdateFacial -= Record;
        if (control != null && lipConsumer != null) control.OnUpdateLipSync -= lipConsumer;
        lipConsumer = null;
        foreach (var face in lipTargets) if (face != null) Object.DestroyImmediate(face);
        lipTargets.Clear();
        // Restore the previous owner before destroying the synthetic Director.
        instanceField?.SetValue(null, savedDirector);
        if (root != null) Object.DestroyImmediate(root);
        if (data != null) Object.DestroyImmediate(data);
        if (sheet != null) Object.DestroyImmediate(sheet);
        deliveries.Clear();
    }

    private void Record(FacialDataUpdateInfo info, float time, int slot)
    {
        deliveries.Add(new Delivery { Slot = slot, Time = time, Info = info });
    }

    private void Dispatch(float time, TimelinePlayerMode mode = TimelinePlayerMode.Default)
    {
        deliveries.Clear();
        typeof(LiveTimelineControl).GetField("_playMode", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(control, mode);
        control.AlterUpdate_FacialData(time);
    }

    private static LiveTimelineFacialData EmptyFacial()
    {
        return new LiveTimelineFacialData
        {
            faceKeys = new LiveTimelineKeyFacialFaceDataList(),
            mouthKeys = new LiveTimelineKeyFacialMouthDataList(),
            eyeKeys = new LiveTimelineKeyFacialEyeDataList(),
            eyebrowKeys = new LiveTimelineKeyFacialEyebrowDataList(),
            earKeys = new LiveTimelineKeyFacialEarDataList(),
            eyeTrackKeys = new LiveTimelineKeyFacialEyeTrackDataList(),
            effectKeys = new LiveTimelineKeyFacialEffectDataList(),
            tailMotionKeys = new LiveTimelineKeyTailMotionDataList()
        };
    }

    private static LiveTimelineKeyFacialMouthData Mouth(LiveTimelineFacialData facial, int id, int frame = 0)
    {
        var key = new LiveTimelineKeyFacialMouthData { frame = frame, facialId = id };
        facial.mouthKeys.thisList.Add(key);
        return key;
    }

    [Test]
    public void ProductionDispatchMapsMotionGroupsToActorSlotsRatherThanFacialOrdinals()
    {
        // GetFacialData 0x4DEBD20, verified against the matching GameAssembly_dump.dll.
        data.FacialLineType = LiveTimelineData.FacialTimelineType.Motion;
        data.characterSettings.motionSequenceIndices = new[] { 1, 0, 1 };
        var center = Mouth(sheet.facial1Set, 101);
        var shared = Mouth(sheet.other4FacialArray[0], 202);
        Mouth(sheet.other4FacialArray[1], 303);
        Dispatch(.25f);
        Assert.That(deliveries.Count, Is.EqualTo(3));
        Assert.That(deliveries.ConvertAll(x => x.Slot), Is.EqualTo(new[] { 0, 1, 2 }));
        Assert.That(deliveries[0].Info.mouthCur, Is.SameAs(shared), "Actor0 maps to motion1, not center.");
        Assert.That(deliveries[1].Info.mouthCur, Is.SameAs(center));
        Assert.That(deliveries[2].Info.mouthCur, Is.SameAs(shared), "Shared track must dispatch to both actors.");
    }

    [Test]
    public void ProductionDispatchCharacterModeIgnoresMotionMapping()
    {
        data.characterSettings.motionSequenceIndices = new[] { 2, 0, 0 };
        var keys = new[] { Mouth(sheet.facial1Set, 10), Mouth(sheet.other4FacialArray[0], 20), Mouth(sheet.other4FacialArray[1], 30) };
        Dispatch(.25f);
        Assert.That(deliveries.Count, Is.EqualTo(3));
        for (int i = 0; i < keys.Length; ++i) Assert.That(deliveries[i].Info.mouthCur, Is.SameAs(keys[i]));
    }

    [Test]
    public void ProductionDispatchEmptyActorDoesNotInheritPriorActorPayload()
    {
        var first = sheet.facial1Set;
        Mouth(first, 10);
        first.eyeKeys.thisList.Add(new LiveTimelineKeyFacialEyeData { frame = 0 });
        first.eyebrowKeys.thisList.Add(new LiveTimelineKeyFacialEyebrowData { frame = 0 });
        first.earKeys.thisList.Add(new LiveTimelineKeyFacialEarData { frame = 0 });
        first.eyeTrackKeys.thisList.Add(new LiveTimelineKeyFacialEyeTrackData { frame = 0 });
        first.effectKeys.thisList.Add(new LiveTimelineKeyFacialEffectData { frame = 0 });
        var last = Mouth(sheet.other4FacialArray[1], 30);
        Dispatch(.25f);
        Assert.That(deliveries.Count, Is.EqualTo(3));
        Assert.That(deliveries[0].Info.mouthCur, Is.Not.Null, "Positive control.");
        var empty = deliveries[1].Info;
        Assert.That(empty.mouthPrev, Is.Null); Assert.That(empty.mouthCur, Is.Null); Assert.That(empty.mouthNext, Is.Null);
        Assert.That(empty.eyeCur, Is.Null); Assert.That(empty.eyebrowCur, Is.Null); Assert.That(empty.earCur, Is.Null);
        Assert.That(empty.eyeTrackCur, Is.Null); Assert.That(empty.effect, Is.Null);
        Assert.That(deliveries[2].Info.mouthCur, Is.SameAs(last));
        Assert.That(deliveries[2].Info.earCur, Is.Null);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ProductionDispatchGatesListsAndReenablesWithoutStalePayload(bool disableAttribute)
    {
        var facial = sheet.other4FacialArray[0];
        var key = Mouth(facial, 20);
        Mouth(sheet.facial1Set, 10);
        if (disableAttribute) facial.mouthKeys.attribute = LiveTimelineKeyDataListAttr.Disable;
        else facial.mouthKeys.playMode = TimelineKeyPlayMode.LightOnly;
        Dispatch(.25f);
        Assert.That(deliveries[1].Info.mouthCur, Is.Null, "Native list gate clears channel, not inherited center key.");
        facial.mouthKeys.attribute = 0;
        Dispatch(.25f, disableAttribute ? TimelinePlayerMode.Default : TimelinePlayerMode.Light);
        Assert.That(deliveries[1].Info.mouthCur, Is.SameAs(key));
    }

    [Test]
    public void ProductionDispatchKeepsDestinationAndNeighborIdentityAcrossRepeatedTimeAndRewind()
    {
        var keys = sheet.facial1Set.earKeys;
        var previous = new LiveTimelineKeyFacialEarData { frame = 0, time = 60, interpolateType = DrivenKeyComponent.InterpolateType.EaseIn };
        var current = new LiveTimelineKeyFacialEarData { frame = 60, time = 12, interpolateType = DrivenKeyComponent.InterpolateType.Linear };
        var next = new LiveTimelineKeyFacialEarData { frame = 120, time = 3, interpolateType = DrivenKeyComponent.InterpolateType.EaseOut };
        keys.thisList.AddRange(new[] { previous, current, next });
        foreach (float time in new[] { 1.1f, 1.1f, 2.2f, 1.1f })
        {
            Dispatch(time);
            var info = deliveries[0].Info;
            if (time > 2)
            {
                Assert.That(info.earCur, Is.SameAs(next));
                Assert.That(info.earPrev, Is.SameAs(current));
                Assert.That(info.earNext, Is.Null);
            }
            else
            {
                Assert.That(info.earPrev, Is.SameAs(previous)); Assert.That(info.earCur, Is.SameAs(current)); Assert.That(info.earNext, Is.SameAs(next));
                // Existing facial interpolation remains owned by the destination/current key.
                // This checks preserved inputs, not a new claim about the unported native face solver.
                float weight = FaceDrivenKeyTarget.CalcMorphWeight(time, current.speed, current.time, current.interpolateType, info.earCur, info.earNext);
                Assert.That(weight, Is.EqualTo(.5f).Within(.000001f));
            }
        }
        Assert.That(current.time, Is.EqualTo(12));
        Assert.That(current.interpolateType, Is.EqualTo(DrivenKeyComponent.InterpolateType.Linear));
    }

    [Test]
    public void ProductionDispatchRetainsPerKeyDisableFlagInsteadOfFilteringAuthoredKeys()
    {
        var key = Mouth(sheet.facial1Set, 10);
        key.attribute = LiveTimelineKeyAttribute.Disable;
        Dispatch(.25f);
        Assert.That(deliveries[0].Info.mouthCur, Is.SameAs(key));
        Assert.That(key.attribute, Is.EqualTo(LiveTimelineKeyAttribute.Disable));
    }

    [TestCase(-1)]
    [TestCase(20)]
    public void ResolverDoesNotInventFallbackForInvalidMotionGroup(int group)
    {
        data.FacialLineType = LiveTimelineData.FacialTimelineType.Motion;
        data.characterSettings.motionSequenceIndices[0] = group;
        Assert.That(LiveTimelineFacialRouting.Resolve(data, sheet, 0), Is.Null);
        Assert.That(LiveTimelineFacialRouting.ResolveFacialIndex(data, 0), Is.EqualTo(-1));
    }

    [Test]
    public void ResolverKeepsAllTwentySlotsAndRefreshesReplacedFacialObject()
    {
        sheet.other4FacialArray = new LiveTimelineFacialData[19];
        var highest = EmptyFacial(); sheet.other4FacialArray[18] = highest;
        Assert.That(LiveTimelineFacialRouting.Resolve(data, sheet, 19), Is.SameAs(highest));
        data.FacialLineType = LiveTimelineData.FacialTimelineType.Motion;
        data.characterSettings.motionSequenceIndices = new[] { 19 };
        Assert.That(LiveTimelineFacialRouting.Resolve(data, sheet, 0), Is.SameAs(highest));
        Assert.That(LiveTimelineFacialRouting.Resolve(data, sheet, 1), Is.Null, "Absent mapping is not actor ordinal fallback.");
        var replacement = EmptyFacial(); sheet.other4FacialArray[18] = replacement;
        Assert.That(LiveTimelineFacialRouting.Resolve(data, sheet, 0), Is.SameAs(replacement));
    }

    [Test]
    public void NativeTailSchemaSurvivesRealWorksheetSerializationAndDoesNotReplaceOtherFields()
    {
        JsonUtility.FromJsonOverwrite("{\"facial1Set\":{\"mouthKeys\":{\"thisList\":[{\"frame\":3,\"facialId\":17}]},\"tailMotionKeys\":{\"thisList\":[{\"frame\":10,\"UseTailRandomMotion\":true,\"MotionIndex\":5,\"PlaySpeed\":1.5,\"IsTimescaleDisabled\":true}]}},\"other4FacialArray\":[{\"tailMotionKeys\":{\"thisList\":[{\"frame\":20,\"UseTailRandomMotion\":false}]}}]}", sheet);
        Assert.That(sheet.facial1Set.mouthKeys.thisList[0].facialId, Is.EqualTo(17));
        var tail = sheet.facial1Set.tailMotionKeys.thisList[0];
        Assert.That(tail.frame, Is.EqualTo(10)); Assert.That(tail.MotionIndex, Is.EqualTo(5));
        Assert.That(tail.UseTailRandomMotion && tail.IsTimescaleDisabled, Is.True);
        Assert.That(tail.PlaySpeed, Is.EqualTo(1.5f));
        Assert.That(sheet.other4FacialArray[0].tailMotionKeys.thisList[0].frame, Is.EqualTo(20));
        Assert.That(typeof(FacialDataUpdateInfo).GetField("tail").FieldType, Is.EqualTo(typeof(LiveTimelineKeyTailMotionData)));
        Assert.That(typeof(FacialDataUpdateInfo).GetField("tailKeyIndex").FieldType, Is.EqualTo(typeof(int)));
        Assert.That(typeof(FacialDataUpdateInfo).GetField("tailMotionSec").FieldType, Is.EqualTo(typeof(float)));
    }

    [Test]
    public void TailAttachmentKeepsOriginalKeyWithoutPretendingToSampleAClipOrSolver()
    {
        var facial = EmptyFacial();
        var tail = new LiveTimelineKeyTailMotionData { frame = 0, UseTailRandomMotion = true, MotionIndex = 3 };
        facial.tailMotionKeys.thisList.Add(tail);
        var evaluator = new LiveTimelineTailMotionEvaluator();
        var sample = evaluator.Evaluate(facial.tailMotionKeys, 30, .505f);
        var info = LiveTimelineFacialRouting.Sample(facial, 30);
        LiveTimelineFacialRouting.ApplyTailSample(ref info, sample);
        Assert.That(info.tail, Is.SameAs(tail)); Assert.That(info.tailKeyIndex, Is.EqualTo(0));
        Assert.That(info.tailMotionSec, Is.EqualTo(sample.AnimationTime));
        LiveTimelineFacialRouting.ApplyTailSample(ref info, null);
        Assert.That(info.tail, Is.Null); Assert.That(info.tailKeyIndex, Is.EqualTo(-1)); Assert.That(info.tailMotionSec, Is.Zero);
    }

    private void BindOrdinaryLipSync(int variation, int actorCount = 3)
    {
        // Exercise the real Director callback without initializing unrelated cameras/props.
        var method = typeof(Director).GetMethod("ApplyLipSync", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(method, Is.Not.Null);
        lipConsumer = (Action<LiveTimelineKeyIndex, float>)Delegate.CreateDelegate(
            typeof(Action<LiveTimelineKeyIndex, float>), director, method);
        control.OnUpdateLipSync += lipConsumer;
        director.ResourcePlan = LiveResourceResolver.Resolve(LiveSettingsParser.Parse(
            "id,type,param1,param2\n1,0,Synthetic\n2,1,1,0\n"), 9001,
            new LiveResourceIndex(Array.Empty<string>()), new LiveResourceContext(false, songPartVariationId: variation));
        Assert.That(director.SongPartVariationId, Is.EqualTo(variation));
        while (director.charaObjs.Count < actorCount)
        {
            var actor = new GameObject("Lip actor slot " + director.charaObjs.Count);
            actor.transform.SetParent(root.transform, false);
            director.charaObjs.Add(actor.transform);
            director.CharaContainerScript.Add(actor.AddComponent<UmaContainerCharacter>());
        }
        foreach (var container in director.CharaContainerScript)
        {
            var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            face.Container = container;
            face.MouthMorphs.Add(new FacialMorph { trsArray = new List<TrsArray>() });
            typeof(FaceDrivenKeyTarget).GetField("BaseMouthMorph", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(face, new FacialMorph { trsArray = new List<TrsArray>() });
            container.FaceDrivenKeyTarget = face;
            lipTargets.Add(face);
        }
        sheet.ripSyncKeys = new LiveTimelineKeyLipSyncDataList();
        sheet.ripSync2Keys = new LiveTimelineKeyLipSyncDataList();
    }

    private static LiveTimelineKeyLipSyncData LipKey(int baseMask, int variantMask, int weight = 100)
    {
        var key = new LiveTimelineKeyLipSyncData
        {
            frame = 0, character = (LiveCharaPositionFlag)baseMask, weight = weight,
            facialPartsDataArray = new[] { new FacialPartsData { FacialPartsId = 1, WeightPer = 100 } }
        };
        key.SongPartVariationTargetFlagList.Add(new LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget
            { SongPartVariationId = 1, PositionFlag = (LiveCharaPositionFlag)variantMask });
        return key;
    }

    [TestCase(false, 0, 1)] [TestCase(true, 0, 1)]
    [TestCase(false, 1, 7)] [TestCase(true, 1, 7)]
    [TestCase(false, 2, 1)] [TestCase(true, 2, 1)]
    public void BothOrdinaryLipTracksReachRealMorphConsumerWithSelectedSongPartMask(bool second, int variation, int expectedMask)
    {
        BindOrdinaryLipSync(variation);
        (second ? sheet.ripSync2Keys : sheet.ripSyncKeys).thisList.Add(LipKey(1, 7));
        if (second) control.AlterUpdate_LipSync2(.25f);
        else control.AlterUpdate_LipSync(.25f);
        for (int i = 0; i < lipTargets.Count; i++)
            Assert.That(lipTargets[i].MouthMorphs[0].weight,
                Is.EqualTo((expectedMask & (1 << i)) != 0 ? 1f : 0f), "Actor index " + i);
    }

    [Test]
    public void OrdinaryLipTracksKeepTheirOwnReplacementMasksAndExistingMouthLock()
    {
        BindOrdinaryLipSync(1);
        sheet.ripSyncKeys.thisList.Add(LipKey(1, 2));
        sheet.ripSync2Keys.thisList.Add(LipKey(4, 1, 50));
        control.AlterUpdate_LipSync(.25f);
        control.AlterUpdate_LipSync2(.25f);
        Assert.That(lipTargets[0].MouthMorphs[0].weight, Is.EqualTo(.5f));
        Assert.That(lipTargets[1].MouthMorphs[0].weight, Is.EqualTo(1f));
        Assert.That(lipTargets[2].MouthMorphs[0].weight, Is.Zero, "Do not OR either base mask into the replacement.");
        lipTargets[0].lockMouth = true;
        lipTargets[0].MouthMorphs[0].weight = .375f;
        control.AlterUpdate_LipSync2(.5f);
        Assert.That(lipTargets[0].MouthMorphs[0].weight, Is.EqualTo(.375f));
    }

    [Test]
    public void LockedMouthsDoNotReadMalformedSongPartTargets()
    {
        BindOrdinaryLipSync(1);
        var key = LipKey(1, 7);
        key.SongPartVariationTargetFlagList = null;
        sheet.ripSyncKeys.thisList.Add(key);
        foreach (var face in lipTargets) face.lockMouth = true;
        Assert.DoesNotThrow(() => control.AlterUpdate_LipSync(.25f));
        lipTargets[0].lockMouth = false;
        Assert.Throws<NullReferenceException>(() => control.AlterUpdate_LipSync(.25f));
    }

    [Test]
    public void OrdinaryLipVariationUsesHighestActorIndexNotSpecialPositionOrdinal()
    {
        BindOrdinaryLipSync(1, 20);
        sheet.ripSyncKeys.thisList.Add(LipKey(1, (int)LiveCharaPositionFlag.Place20));
        control.AlterUpdate_LipSync(.25f);
        for (int i = 0; i < lipTargets.Count; i++)
            Assert.That(lipTargets[i].MouthMorphs[0].weight, Is.EqualTo(i == 19 ? 1f : 0f), "Actor index " + i);
    }
}
