using System;
using System.Reflection;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveCameraLayerTests
{
    [TestCase(130f, 0f)]
    [TestCase(160f, .5f)]
    [TestCase(190f, 1f)]
    [TestCase(220f, 1.5f)]
    public void UsesMatchingBinaryHeightRangeWithoutClamping(float height, float ratio)
    {
        var keys = new LiveTimelineKeyCameraLayerDataList();
        keys.Add(new LiveTimelineKeyCameraLayerData { frame = 0, offsetMinPosition = new Vector3(1, 2, 3), offsetMaxPosition = new Vector3(5, 6, 7) });
        var state = new LiveCameraLayerState();
        Assert.That(state.Evaluate(keys, 0, TimelinePlayerMode.Default), Is.True);
        Assert.That(state.Offset(height), Is.EqualTo(new Vector3(1, 2, 3) + Vector3.one * (4 * ratio)));
        Assert.That(state.Offset(0), Is.EqualTo(Vector3.zero));
    }

    [Test]
    public void DestinationInterpolationRepeatRewindAndDisabledHoldPreserveNativeState()
    {
        var keys = new LiveTimelineKeyCameraLayerDataList();
        keys.Add(new LiveTimelineKeyCameraLayerData { frame = 0, offsetMinPosition = Vector3.zero, offsetMaxPosition = Vector3.one * 2 });
        keys.Add(new LiveTimelineKeyCameraLayerData { frame = 60, offsetMinPosition = Vector3.one * 2, offsetMaxPosition = Vector3.one * 6,
            interpolateType = LiveCameraInterpolateType.Linear });
        var state = new LiveCameraLayerState(); state.Evaluate(keys, 30, TimelinePlayerMode.Default);
        Assert.That(state.Minimum, Is.EqualTo(Vector3.one)); Assert.That(state.Difference, Is.EqualTo(Vector3.one * 3));
        state.Evaluate(keys, 30, TimelinePlayerMode.Default); Assert.That(state.Minimum, Is.EqualTo(Vector3.one));
        state.Evaluate(keys, 0, TimelinePlayerMode.Default); Assert.That(state.Minimum, Is.EqualTo(Vector3.zero));
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(state.Evaluate(keys, 60, TimelinePlayerMode.Default), Is.False);
        Assert.That(state.Minimum, Is.EqualTo(Vector3.zero));
        state.Reset(); Assert.That(state.Difference, Is.EqualTo(Vector3.zero));
    }

    [Test]
    public void OffsetsUseUnrolledCameraBasisThenReaimWithoutAWorldYAxisShortcut()
    {
        var go = new GameObject("camera-layer pose");
        try
        {
            go.transform.position = new Vector3(1, 2, 3);
            Vector3 look = new Vector3(8, 4, 7); go.transform.LookAt(look, Vector3.up);
            Quaternion aim = go.transform.rotation;
            Vector3 pos = go.transform.position + aim * new Vector3(.2f, .3f, .4f);
            Vector3 target = look + aim * new Vector3(.5f, -.3f, .1f);
            LiveCameraLayerState.Apply(go.transform, ref look, new Vector3(.2f, .3f, .4f), new Vector3(.5f, -.3f, .1f));
            Assert.That(Vector3.Distance(go.transform.position, pos), Is.LessThan(.00001f));
            Assert.That(Vector3.Distance(look, target), Is.LessThan(.00001f));
            Assert.That(Vector3.Angle(go.transform.forward, target - pos), Is.LessThan(.001f));
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void NativeMasterHeightDoesNotChangeWithAnimatedModelScale()
    {
        var go = new GameObject("height source");
        using (var table = new System.Data.DataTable())
        try
        {
            table.Columns.Add("scale", typeof(int)); var row = table.Rows.Add(171);
            var container = go.AddComponent<UmaContainerCharacter>(); container.CharaData = row;
            var locator = (LiveTimelineCharaLocator)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(LiveTimelineCharaLocator));
            locator.UmaContainer = container;
            go.transform.localScale = Vector3.one * 7;
            Assert.That(locator.liveCharaHeightValue, Is.EqualTo(171));
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void WorksheetRetainsNativeCameraLayerOffsets()
    {
        var field = typeof(LiveTimelineWorkSheet).GetField("cameraLayerKeys");
        Assert.That(field, Is.Not.Null, "Native cameraLayerKeys is authored in72worksheets and must not disappear on import.");
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"cameraLayerKeys\":{\"thisList\":[{\"frame\":0,\"offsetMaxPosition\":{\"x\":1,\"y\":2,\"z\":3},\"offsetMinPosition\":{\"x\":-1,\"y\":-2,\"z\":-3}}]}}", sheet);
            var keys = (ILiveTimelineKeyDataList)field.GetValue(sheet);
            Assert.That(keys.Count, Is.EqualTo(1));
            var key = keys.At(0);
            Assert.That((Vector3)key.GetType().GetField("offsetMaxPosition").GetValue(key), Is.EqualTo(new Vector3(1, 2, 3)));
            Assert.That((Vector3)key.GetType().GetField("offsetMinPosition").GetValue(key), Is.EqualTo(new Vector3(-1, -2, -3)));
        }
        finally { Object.DestroyImmediate(sheet); }
    }
}
