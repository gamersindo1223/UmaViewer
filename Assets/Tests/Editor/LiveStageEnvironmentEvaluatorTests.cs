using System.Collections.Generic;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public sealed class LiveStageEnvironmentEvaluatorTests
{
    private LiveTimelineWorkSheet sheet;

    [SetUp]
    public void SetUp()
    {
        sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        sheet.environmentDataLists = new List<LiveTimelineEnvironmentData>();
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(sheet);

    private LiveTimelineKeyStageEnvironmentData Add(int frame, int flags, bool soft = false, bool valid = false)
    {
        var key = new LiveTimelineKeyStageEnvironmentData
        {
            frame = frame, characterShadow = (LiveCharaPositionFlag)flags,
            isSoftShadow = soft, isValidShadow = valid
        };
        var keys = new LiveTimelineKeyStageEnvironmentDataList();
        keys.Add(key);
        sheet.environmentDataLists.Add(new LiveTimelineEnvironmentData { keys = keys });
        return key;
    }

    [Test]
    public void HeldGroupsDispatchShadowMirrorWaterFovAndDoNotStopAtFutureGroup()
    {
        var evaluator = new LiveStageEnvironmentEvaluator();
        Add(100, 9);
        Add(0, 2);
        Add(0, 5);
        var calls = new List<string>();
        evaluator.OnShadow += (ref EnvironmentCharacterShadowUpdateInfo info) => calls.Add("shadow:" + (int)info.positionFlag);
        evaluator.OnMirror += (ref EnvironmentMirrorUpdateInfo info) => calls.Add("mirror");
        evaluator.OnWater += (ref EnvironmentWaterReflectionUpdateInfo info) =>
        {
            Assert.That(info.isValid, Is.False, "Invalid payloads dispatch; consumers retain their state.");
            calls.Add("water");
        };
        evaluator.OnFov += (ref EnvironmentStageFovShiftUpdateInfo info) => calls.Add("fov");
        evaluator.Evaluate(sheet, 4, TimelinePlayerMode.Default);
        CollectionAssert.AreEqual(new[] { "shadow:2", "mirror", "water", "fov", "shadow:5", "mirror", "water", "fov" }, calls);
        calls.Clear();
        evaluator.Evaluate(sheet, 4, TimelinePlayerMode.Default);
        CollectionAssert.AreEqual(new[] { "shadow:2", "mirror", "water", "fov", "shadow:5", "mirror", "water", "fov" }, calls,
            "Shadow cache is shared across groups, so both authored changes occur again.");
    }

    [Test]
    public void ShadowValidityAloneDoesNotRedispatchAndNoSubscriberDoesNotPrimeCache()
    {
        var evaluator = new LiveStageEnvironmentEvaluator();
        var key = Add(0, 3);
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        int shadowCalls = 0;
        evaluator.OnShadow += (ref EnvironmentCharacterShadowUpdateInfo info) => shadowCalls++;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Assert.That(shadowCalls, Is.EqualTo(1));
        key.isValidShadow = true;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Assert.That(shadowCalls, Is.EqualTo(1));
        key.isSoftShadow = true;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Assert.That(shadowCalls, Is.EqualTo(2));
        sheet.environmentDataLists.Clear();
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Add(0, 3, true, true);
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Assert.That(shadowCalls, Is.EqualTo(2), "An absent family does not reset the control's cache.");
    }

    [Test]
    public void ListGatesDoNotInventResetsOrKeyDisableFiltering()
    {
        var evaluator = new LiveStageEnvironmentEvaluator();
        var key = Add(0, 7);
        var keys = sheet.environmentDataLists[0].keys;
        int calls = 0;
        evaluator.OnMirror += (ref EnvironmentMirrorUpdateInfo info) => calls++;
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        keys.attribute = 0;
        keys.playMode = TimelineKeyPlayMode.LightOnly;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Default);
        Assert.That(calls, Is.Zero);
        key.attribute = LiveTimelineKeyAttribute.Disable;
        evaluator.Evaluate(sheet, 0, TimelinePlayerMode.Light);
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void LegacyMirrorFieldsMigrateExactlyOnceWithoutChangingNewFlags()
    {
        JsonUtility.FromJsonOverwrite("{\"environmentDataLists\":[{\"keys\":{\"thisList\":[{\"_isValidMirror\":false,\"_mirror\":true,\"_bgMirror\":false,\"_characterMirror\":5,\"_mirrorReflectionRate\":0.375,\"IsMirrorBg3d\":true,\"IsToonMirror\":true,\"CharacterMirrorHead\":7}]}}]}", sheet);
        var key = sheet.environmentDataLists[0].keys.thisList[0];
        Assert.That(key.isValidMirror, Is.False);
        Assert.That(key.isMirror, Is.True);
        Assert.That(key.isBgMirror, Is.False);
        Assert.That((int)key.characterMirror, Is.EqualTo(5));
        Assert.That(key.mirrorReflectionRate, Is.EqualTo(.375f));
        Assert.That(key._mirrorReflectionRate, Is.EqualTo(-1f));
        Assert.That(key.IsMirrorBg3d && key.IsToonMirror, Is.True);
        Assert.That((int)key.CharacterMirrorHead, Is.EqualTo(7));
        key.mirrorReflectionRate = .9f;
        key.OnAfterDeserialize();
        Assert.That(key.mirrorReflectionRate, Is.EqualTo(.9f));
        key._mirrorReflectionRate = float.NaN;
        key.OnAfterDeserialize();
        Assert.That(key.mirrorReflectionRate, Is.EqualTo(.9f));
    }

    [Test]
    public void TimelineAssetRetainsMirrorPolicyAndArenaFields()
    {
        var data = ScriptableObject.CreateInstance<LiveTimelineData>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"StageArenaPosition\":{\"x\":2.5,\"y\":-3,\"z\":7},\"IsChangedCharaLayerOnlyMirrorRendering\":true,\"IsRenderMirrorObjectOnlyOnBaseCamera\":true,\"UseDepthOnlyCube\":true,\"DepthOnlyCubeCount\":4}", data);
            Assert.That(data.StageArenaPosition, Is.EqualTo(new Vector3(2.5f, -3, 7)));
            Assert.That(data.IsChangedCharaLayerOnlyMirrorRendering, Is.True);
            Assert.That(data.IsRenderMirrorObjectOnlyOnBaseCamera, Is.True);
            Assert.That(data.UseDepthOnlyCube, Is.True);
            Assert.That(data.DepthOnlyCubeCount, Is.EqualTo(4));
            JsonUtility.FromJsonOverwrite("{\"IsChangedCharaLayerOnlyMirrorRendering\":false,\"IsRenderMirrorObjectOnlyOnBaseCamera\":false}", data);
            Assert.That(data.IsChangedCharaLayerOnlyMirrorRendering, Is.False);
            Assert.That(data.IsRenderMirrorObjectOnlyOnBaseCamera, Is.False);
            Assert.That(data.DepthOnlyCubeCount, Is.EqualTo(4));
        }
        finally { Object.DestroyImmediate(data); }
    }

    [Test]
    public void PerMirrorRateUsesFractionalTimeAndHoldsFlags()
    {
        var group = new LiveTimelineMirrorReflectionData();
        var first = new LiveTimelineKeyMirrorReflectionData
        {
            frame = 0, EnableKey = true, EnableMirror = true, MirrorReflectionRate = .2f,
            TargetChara = (LiveCharaPositionFlag)5
        };
        var next = new LiveTimelineKeyMirrorReflectionData
        {
            frame = 60, EnableKey = true, EnableMirror = false, MirrorReflectionRate = .8f,
            interpolateType = LiveCameraInterpolateType.Linear, TargetChara = (LiveCharaPositionFlag)9
        };
        group.keys.Add(first);
        group.keys.Add(next);
        Assert.That(LiveMirrorReflectionEvaluator.TryEvaluate(group, 30, .5083333f, TimelinePlayerMode.Default, out var info), Is.True);
        Assert.That(info.MirrorReflectionRate, Is.EqualTo(.505f).Within(.00001f));
        Assert.That(info.EnableMirror, Is.True);
        Assert.That((int)info.TargetChara, Is.EqualTo(5));
        next.attribute = LiveTimelineKeyAttribute.Disable;
        Assert.That(LiveMirrorReflectionEvaluator.TryEvaluate(group, 30, .5f, TimelinePlayerMode.Default, out info), Is.True);
        Assert.That(info.MirrorReflectionRate, Is.EqualTo(.2f));
        first.EnableKey = false;
        Assert.That(LiveMirrorReflectionEvaluator.TryEvaluate(group, 30, .5f, TimelinePlayerMode.Default, out _), Is.False);
    }
}
