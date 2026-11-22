using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveMultiCameraLayerTests
{
    private static LiveTimelineKeyMultiCameraLayerData Key(int frame, Vector3 minimum, Vector3 maximum)
    {
        return new LiveTimelineKeyMultiCameraLayerData
        {
            frame = frame, offsetMinPosition = minimum, offsetMaxPosition = maximum
        };
    }

    private static LiveTimelineMultiCameraLayerData Group(int cameraNo, params LiveTimelineKeyMultiCameraLayerData[] keys)
    {
        var list = new LiveTimelineKeyMultiCameraLayerDataList();
        foreach (var key in keys) list.Add(key);
        return new LiveTimelineMultiCameraLayerData { MultiCameraNo = cameraNo, keys = list };
    }

    private static void AssertVector(Vector3 actual, Vector3 expected, string message = null)
    {
        Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00001f), message);
    }

    private static void AssertOffset(LiveMultiCameraLayerState state, int cameraNo, float height, Vector3 expected)
    {
        Assert.That(state.TryOffset(cameraNo, height, out var offset), Is.True);
        AssertVector(offset, expected, "camera " + cameraNo + ", height " + height);
    }

    [Test]
    public void SourceCountSizesStateAndResetClearsEveryDestination()
    {
        var state = new LiveMultiCameraLayerState(4);
        Assert.That(state.Size, Is.EqualTo(4));
        for (int i = 0; i < state.Size; i++) AssertOffset(state, i, 160, Vector3.zero);
        state.Evaluate(new[]
        {
            Group(3, Key(0, Vector3.one, Vector3.one * 5)),
            Group(1, Key(0, Vector3.left, Vector3.right * 3))
        }, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 3, 190, Vector3.one * 5);
        AssertOffset(state, 1, 190, Vector3.right * 3);
        state.Reset();
        state.Reset();
        for (int i = 0; i < state.Size; i++)
        {
            AssertOffset(state, i, 130, Vector3.zero);
            AssertOffset(state, i, 220, Vector3.zero);
        }
        Assert.That(new LiveMultiCameraLayerState(0).TryOffset(0, 160, out var empty), Is.False);
        Assert.That(empty, Is.EqualTo(Vector3.zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LiveMultiCameraLayerState(-1));
    }

    [TestCase(1f, -2.15f)]
    [TestCase(100f, -0.5f)]
    [TestCase(130f, 0f)]
    [TestCase(160f, 0.5f)]
    [TestCase(190f, 1f)]
    [TestCase(220f, 1.5f)]
    public void NativeHeightRangeExtrapolatesWithoutClamping(float height, float ratio)
    {
        // Matching binary GetCameraLayerOffset 0x4DEB097 / 0x4DEB0A4: (height - 130) / 60.
        var min = new Vector3(1, 2, 3);
        var max = new Vector3(5, 8, 11);
        var state = new LiveMultiCameraLayerState(1);
        state.Evaluate(new[] { Group(0, Key(0, min, max)) }, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 0, height, min + (max - min) * ratio);
    }

    [TestCase(-1, 160f)]
    [TestCase(2, 160f)]
    [TestCase(0, 0f)]
    [TestCase(0, -1f)]
    [TestCase(0, float.NaN)]
    [TestCase(0, float.PositiveInfinity)]
    [TestCase(0, float.NegativeInfinity)]
    public void InvalidDestinationOrHeightReturnsFalseAndZero(int cameraNo, float height)
    {
        var state = new LiveMultiCameraLayerState(2);
        state.Evaluate(new[] { Group(0, Key(0, Vector3.one, Vector3.one * 3)) }, 0, TimelinePlayerMode.Default);
        var offset = Vector3.one;
        Assert.That(state.TryOffset(cameraNo, height, out offset), Is.False);
        Assert.That(offset, Is.EqualTo(Vector3.zero));
        AssertOffset(state, 0, 160, Vector3.one * 2);
    }

    [Test]
    public void NonidentityAndSparseLayerIdsWriteTheirOwnDestinations()
    {
        var state = new LiveMultiCameraLayerState(4);
        var first = Key(0, new Vector3(1, 2, 3), new Vector3(5, 6, 7));
        var second = Key(0, new Vector3(-2, 3, 1), new Vector3(4, 9, -5));
        state.Evaluate(new[] { Group(3, first), Group(1, second) }, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 3, 130, first.offsetMinPosition);
        AssertOffset(state, 3, 190, first.offsetMaxPosition);
        AssertOffset(state, 1, 130, second.offsetMinPosition);
        AssertOffset(state, 1, 190, second.offsetMaxPosition);
        AssertOffset(state, 0, 160, Vector3.zero);
        AssertOffset(state, 2, 160, Vector3.zero);
    }

    [TestCase(-1)]
    [TestCase(2)]
    public void InvalidIdsAndGroupOrdinalsBeyondSourceCountAreSkipped(int invalidId)
    {
        var state = new LiveMultiCameraLayerState(2);
        state.Evaluate(new[]
        {
            Group(invalidId, Key(0, Vector3.one * 9, Vector3.one * 11)),
            Group(1, Key(0, Vector3.one, Vector3.one * 3)),
            Group(0, Key(0, Vector3.one * 5, Vector3.one * 7))
        }, 0, TimelinePlayerMode.Default);
        // Ordinal 2 is beyond sourceCount despite its valid destination ID.
        AssertOffset(state, 0, 160, Vector3.zero);
        AssertOffset(state, 1, 160, Vector3.one * 2);
    }

    [Test]
    public void AbsentNullAndEmptyGroupsClearPreviousState()
    {
        var state = new LiveMultiCameraLayerState(4);
        var populated = new[] { Group(3, Key(0, Vector3.one, Vector3.one * 2)) };
        state.Evaluate(populated, 0, TimelinePlayerMode.Default);
        state.Evaluate(new[]
        {
            null,
            new LiveTimelineMultiCameraLayerData { MultiCameraNo = 1 },
            Group(2),
            new LiveTimelineMultiCameraLayerData
            {
                MultiCameraNo = 3, keys = new LiveTimelineKeyMultiCameraLayerDataList { thisList = null }
            }
        }, 0, TimelinePlayerMode.Default);
        for (int i = 0; i < state.Size; i++) AssertOffset(state, i, 190, Vector3.zero);
        state.Evaluate(populated, 0, TimelinePlayerMode.Default);
        state.Evaluate(null, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 3, 190, Vector3.zero);
        state.Evaluate(populated, 0, TimelinePlayerMode.Default);
        state.Evaluate(new LiveTimelineMultiCameraLayerData[0], 0, TimelinePlayerMode.Default);
        AssertOffset(state, 3, 190, Vector3.zero);
    }

    [Test]
    public void LaterDuplicateWinsButSkippedDuplicateDoesNotEraseEarlierGroup()
    {
        // 0x4DD7C25..0x4DD7C7C stores each valid group in list order, without a duplicate-ID gate.
        var first = Key(0, new Vector3(1, 2, 3), new Vector3(5, 6, 7));
        var last = Key(0, new Vector3(8, -2, 4), new Vector3(9, 3, -1));
        var groups = new[] { Group(2, first), Group(2, last) };
        var state = new LiveMultiCameraLayerState(3);
        state.Evaluate(groups, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 2, 130, last.offsetMinPosition);
        AssertOffset(state, 2, 190, last.offsetMaxPosition);
        groups[1].keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        state.Evaluate(groups, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 2, 130, first.offsetMinPosition);
        AssertOffset(state, 2, 190, first.offsetMaxPosition);
        groups[1].keys.attribute = 0;
        last.frame = 10;
        state.Evaluate(groups, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 2, 190, first.offsetMaxPosition);
        last.frame = 0;
        Array.Reverse(groups);
        state.Evaluate(groups, 0, TimelinePlayerMode.Default);
        AssertOffset(state, 2, 190, first.offsetMaxPosition);
    }

    [Test]
    public void DisabledPlayModeAndBeforeFirstResetInsteadOfHoldingMainCameraState()
    {
        var group = Group(0, Key(10, Vector3.one, Vector3.one * 5));
        var state = new LiveMultiCameraLayerState(1);
        var groups = new[] { group };
        state.Evaluate(groups, 10, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 160, Vector3.one * 3);
        group.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        state.Evaluate(groups, 10, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 160, Vector3.zero);
        group.keys.attribute = 0;
        group.keys.playMode = TimelineKeyPlayMode.LightOnly;
        state.Evaluate(groups, 10, TimelinePlayerMode.Light);
        AssertOffset(state, 0, 160, Vector3.one * 3);
        state.Evaluate(groups, 10, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 160, Vector3.zero);
        group.keys.playMode = TimelineKeyPlayMode.DefaultOver;
        state.Evaluate(groups, 10, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 160, Vector3.one * 3);
        state.Evaluate(groups, 10, TimelinePlayerMode.Light);
        AssertOffset(state, 0, 160, Vector3.zero);
        state.Evaluate(groups, 10, TimelinePlayerMode.Default);
        state.Evaluate(groups, 9, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 160, Vector3.zero);
    }

    [Test]
    public void DestinationCurveCanOvershootAndRepeatOrRewindWithoutAccumulation()
    {
        var first = Key(0, new Vector3(1, 2, 3), new Vector3(5, 6, 7));
        first.interpolateType = LiveCameraInterpolateType.Curve;
        first.curve = AnimationCurve.Linear(0, 10, 1, 10); // Deliberately not the destination curve.
        var next = Key(60, new Vector3(3, -2, 7), new Vector3(9, 4, -1));
        next.interpolateType = LiveCameraInterpolateType.Curve;
        next.curve = AnimationCurve.Linear(0, 0, 1, 3);
        var state = new LiveMultiCameraLayerState(1);
        var groups = new[] { Group(0, first, next) };
        int[] frames = { 30, 30, 0, 60, 15 };
        float[] ratios = { 1.5f, 1.5f, 0f, 1f, 0.75f };
        for (int i = 0; i < frames.Length; i++)
        {
            state.Evaluate(groups, frames[i], TimelinePlayerMode.Default);
            AssertOffset(state, 0, 130, Vector3.LerpUnclamped(first.offsetMinPosition, next.offsetMinPosition, ratios[i]));
            AssertOffset(state, 0, 190, Vector3.LerpUnclamped(first.offsetMaxPosition, next.offsetMaxPosition, ratios[i]));
        }
    }

    [Test]
    public void DestinationNoneHoldsCurrentDespiteCurrentKeysInterpolationSetting()
    {
        var first = Key(0, Vector3.one, Vector3.one * 2);
        first.interpolateType = LiveCameraInterpolateType.Linear;
        var next = Key(60, Vector3.one * 3, Vector3.one * 6);
        var state = new LiveMultiCameraLayerState(1);
        var groups = new[] { Group(0, first, next) };
        state.Evaluate(groups, 30, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 190, first.offsetMaxPosition);
        state.Evaluate(groups, 60, TimelinePlayerMode.Default);
        AssertOffset(state, 0, 190, next.offsetMaxPosition);
    }

    private static FieldInfo NativeLayerField()
    {
        // Reflection keeps the regression assembly compilable while the worksheet field is absent.
        var field = typeof(LiveTimelineWorkSheet).GetField("multiCameraLayerKeys", BindingFlags.Public | BindingFlags.Instance);
        Assert.That(field, Is.Not.Null,
            "October worksheet field 0x260 multiCameraLayerKeys is missing; authored camera-height offsets are discarded on import.");
        var assembly = typeof(LiveTimelineWorkSheet).Assembly;
        var groupType = assembly.GetType("Gallop.Live.Cutt.LiveTimelineMultiCameraLayerData");
        var listType = assembly.GetType("Gallop.Live.Cutt.LiveTimelineKeyMultiCameraLayerDataList");
        var keyType = assembly.GetType("Gallop.Live.Cutt.LiveTimelineKeyMultiCameraLayerData");
        Assert.That(groupType, Is.Not.Null);
        Assert.That(listType, Is.Not.Null);
        Assert.That(keyType, Is.Not.Null);
        Assert.That(field.FieldType, Is.EqualTo(typeof(List<>).MakeGenericType(groupType)));
        Assert.That(groupType.BaseType, Is.EqualTo(typeof(ILiveTimelineGroupDataWithName)));
        Assert.That(groupType.GetField("MultiCameraNo").FieldType, Is.EqualTo(typeof(int)));
        Assert.That(groupType.GetField("keys").FieldType, Is.EqualTo(listType));
        Assert.That(listType.BaseType, Is.EqualTo(typeof(LiveTimelineKeyDataListTemplate<>).MakeGenericType(keyType)));
        Assert.That(keyType.BaseType, Is.EqualTo(typeof(LiveTimelineKeyCameraLayerData)));
        return field;
    }

    [Test]
    public void WorksheetRetainsNativeMultiCameraLayerFieldAndInheritedOffsets()
    {
        var field = NativeLayerField();
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"multiCameraLayerKeys\":[{\"name\":\"MultiCameraLayer\",\"MultiCameraNo\":3,\"keys\":{\"_attribute\":1,\"_playMode\":1,\"thisList\":[{\"frame\":12,\"interpolateType\":1,\"offsetMaxPosition\":{\"x\":5,\"y\":6,\"z\":7},\"offsetMinPosition\":{\"x\":1,\"y\":2,\"z\":3}}]}}]}", sheet);
            var groups = (IList)field.GetValue(sheet);
            Assert.That(groups, Is.Not.Null);
            Assert.That(groups.Count, Is.EqualTo(1));
            var group = groups[0];
            Assert.That(group.GetType().GetField("MultiCameraNo").GetValue(group), Is.EqualTo(3));
            Assert.That(group.GetType().GetField("name").GetValue(group), Is.EqualTo("MultiCameraLayer"));
            var keys = (ILiveTimelineKeyDataList)group.GetType().GetField("keys").GetValue(group);
            Assert.That(keys.Count, Is.EqualTo(1));
            Assert.That(keys.attribute, Is.EqualTo(LiveTimelineKeyDataListAttr.Disable));
            Assert.That(keys.playMode, Is.EqualTo(TimelineKeyPlayMode.LightOnly));
            var key = (LiveTimelineKeyCameraLayerData)keys.At(0);
            Assert.That(key.frame, Is.EqualTo(12));
            Assert.That(key.interpolateType, Is.EqualTo(LiveCameraInterpolateType.Linear));
            Assert.That(key.offsetMinPosition, Is.EqualTo(new Vector3(1, 2, 3)));
            Assert.That(key.offsetMaxPosition, Is.EqualTo(new Vector3(5, 6, 7)));
        }
        finally { Object.DestroyImmediate(sheet); }
    }

    private static ILiveTimelineKeyDataList AddReflectedLayer(FieldInfo field, LiveTimelineWorkSheet sheet, int cameraNo,
        Vector3 minimum, Vector3 maximum)
    {
        var groups = (IList)field.GetValue(sheet);
        if (groups == null)
        {
            groups = (IList)Activator.CreateInstance(field.FieldType);
            field.SetValue(sheet, groups);
        }
        var groupType = field.FieldType.GetGenericArguments()[0];
        var group = Activator.CreateInstance(groupType);
        groupType.GetField("MultiCameraNo").SetValue(group, cameraNo);
        var keysField = groupType.GetField("keys");
        var keys = (ILiveTimelineKeyDataList)Activator.CreateInstance(keysField.FieldType);
        keysField.SetValue(group, keys);
        groups.Add(group);
        var keyType = keysField.FieldType.BaseType.GetGenericArguments()[0];
        var key = (LiveTimelineKeyCameraLayerData)Activator.CreateInstance(keyType);
        key.offsetMinPosition = minimum;
        key.offsetMaxPosition = maximum;
        keys.Add(key);
        return keys;
    }

    private sealed class DispatchFixture : IDisposable
    {
        public readonly GameObject Root = new GameObject("Multicamera layer dispatch");
        public readonly LiveTimelineWorkSheet Sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        public readonly LiveTimelineControl Control;
        public readonly MultiCamera[] Cameras;
        private readonly LiveTimelineControl.InsetCamMode savedMode = LiveTimelineControl.InsetMode;

        public DispatchFixture(int sourceCount)
        {
            LiveTimelineControl.InsetMode = LiveTimelineControl.InsetCamMode.Faithful;
            MultiCameraCompositeRenderFeature.Disable();
            Control = Root.AddComponent<LiveTimelineControl>();
            Cameras = new MultiCamera[sourceCount];
            for (int i = 0; i < sourceCount; i++)
            {
                var cameraObject = new GameObject("Source " + i);
                cameraObject.transform.SetParent(Root.transform);
                Cameras[i] = cameraObject.AddComponent<MultiCamera>();
                Cameras[i].Initialize();
            }
            Control.SetMultiCamera(Cameras);
            Sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
            Sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
        }

        public void AddPair(int cameraNo, Vector3 position, Vector3 target, float roll)
        {
            var positionKeys = new LiveTimelineKeyMultiCameraPositionDataList();
            positionKeys.Add(new LiveTimelineKeyMultiCameraPositionData
            {
                frame = 0, enableMultiCamera = true, fadeTime = 0,
                maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Right,
                setType = LiveCameraPositionType.Direct, position = position,
                fov = 45, nearClip = 0.1f, farClip = 100, roll = roll, cullingLayer = (LiveCameraCullingLayer)127
            });
            Sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { MultiCameraNo = cameraNo, keys = positionKeys });
            var lookAtKeys = new LiveTimelineKeyMultiCameraLookAtDataList();
            lookAtKeys.Add(new LiveTimelineKeyMultiCameraLookAtData
            {
                frame = 0, lookAtType = LiveCameraLookAtType.Direct, position = target
            });
            // Native look-at uses the position group at the same ordinal, not this carrier ID.
            Sheet.multiCameraLookAtKeys.Add(new LiveTimelineMultiCameraLookAtData { MultiCameraNo = -1, keys = lookAtKeys });
        }

        public void Dispatch(float frame, float oldFrame)
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(LiveTimelineControl).GetField("_oldFrame", flags).SetValue(Control, oldFrame);
            typeof(LiveTimelineControl).GetMethod("AlterUpdate_MultiCamera", flags)
                .Invoke(Control, new object[] { Sheet, frame });
        }

        public void AssertPose(int ordinal, Vector3 positionOffset, Vector3 lookAtOffset)
        {
            var group = Sheet.multiCameraPosKeys[ordinal];
            var key = group.keys.thisList[0];
            var target = Sheet.multiCameraLookAtKeys[ordinal].keys.thisList[0].position;
            var unrolledAim = Quaternion.LookRotation(target - key.position, Vector3.up);
            var expectedPosition = key.position + unrolledAim * positionOffset;
            var expectedTarget = target + unrolledAim * lookAtOffset;
            var expectedRotation = Quaternion.LookRotation(expectedTarget - expectedPosition, Vector3.up)
                * Quaternion.Euler(0, 0, key.roll);
            var camera = Cameras[group.MultiCameraNo].GetCamera();
            AssertVector(camera.transform.position, expectedPosition, "position destination " + group.MultiCameraNo);
            Assert.That(Quaternion.Angle(camera.transform.rotation, expectedRotation), Is.LessThan(0.001f),
                "offsets must use the initial unrolled aim, then re-aim, then apply roll");
        }

        public void Dispose()
        {
            Control.TeardownInsetIsolation();
            MultiCameraCompositeRenderFeature.ReleaseAll();
            Object.DestroyImmediate(Root);
            Object.DestroyImmediate(Sheet);
            LiveTimelineControl.InsetMode = savedMode;
        }
    }

    [Test]
    public void ControlDispatchSamplesLayersBeforePoseByOwnIdAndClearsSkippedLayerTicks()
    {
        var field = NativeLayerField(); // Fails before integration without a compile-time field reference.
        using (var fixture = new DispatchFixture(4))
        {
            fixture.AddPair(3, new Vector3(1, 2, -6), new Vector3(8, 4, 7), 37);
            fixture.AddPair(1, new Vector3(-3, 1, -4), new Vector3(2, 8, 11), -19);
            // Layer IDs are deliberately the reverse of the position groups' IDs.
            var fixedOffset = new Vector3(-1, 2, 0.5f);
            AddReflectedLayer(field, fixture.Sheet, 1, fixedOffset, fixedOffset);
            var firstMin = new Vector3(1, 2, 3);
            var firstMax = new Vector3(3, 5, 7);
            var keys = AddReflectedLayer(field, fixture.Sheet, 3, firstMin, firstMax);
            var next = (LiveTimelineKeyCameraLayerData)Activator.CreateInstance(keys.At(0).GetType());
            next.frame = 60;
            next.offsetMinPosition = new Vector3(2, -3, 1);
            next.offsetMaxPosition = new Vector3(6, 2, 4);
            next.interpolateType = LiveCameraInterpolateType.Curve;
            next.curve = AnimationCurve.Linear(0, 0, 1, 3);
            keys.Add(next);
            // 0x4DD76B0 takes int frame: floor 30.9 -> 30; destination curve yields 1.5.
            var minimum = Vector3.LerpUnclamped(firstMin, next.offsetMinPosition, 1.5f);
            var maximum = Vector3.LerpUnclamped(firstMax, next.offsetMaxPosition, 1.5f);
            // 0x4DEC310: no character flags gives height 1, not a disabled layer.
            var offset = minimum + (maximum - minimum) * ((1f - 130f) / 60f);
            fixture.Dispatch(30.9f, -1);
            fixture.AssertPose(0, offset, offset);
            fixture.AssertPose(1, fixedOffset, fixedOffset);
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, offset, offset);
            fixture.AssertPose(1, fixedOffset, fixedOffset);
            Assert.That(fixture.Cameras[0].transform.position, Is.EqualTo(Vector3.zero));
            Assert.That(fixture.Cameras[2].transform.position, Is.EqualTo(Vector3.zero));

            // 0x4DD77B0 clears the stored position offset as well as min/diff each tick.
            var positionKey = fixture.Sheet.multiCameraPosKeys[0].keys.thisList[0];
            positionKey.charaRelativeBase = LiveCharaPositionFlag.Place20; // Selected but missing -> height 0.
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, Vector3.zero, offset);
            positionKey.charaRelativeBase = 0;
            var lookAtKey = fixture.Sheet.multiCameraLookAtKeys[0].keys.thisList[0];
            lookAtKey.lookAtCharaPos = LiveCharaPositionFlag.Place20;
            fixture.Dispatch(30.9f, 30.9f);
            // 0x4DD80F0..0x4DD80F7: failed look-at height skips BOTH pose corrections.
            fixture.AssertPose(0, Vector3.zero, Vector3.zero);
            lookAtKey.lookAtCharaPos = 0;

            keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, Vector3.zero, Vector3.zero);
            fixture.AssertPose(1, fixedOffset, fixedOffset);
            keys.attribute = 0;
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, offset, offset);
            keys.At(0).frame = 40;
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, Vector3.zero, Vector3.zero);
            fixture.AssertPose(1, fixedOffset, fixedOffset);
            field.SetValue(fixture.Sheet, null);
            fixture.Dispatch(30.9f, 30.9f);
            fixture.AssertPose(0, Vector3.zero, Vector3.zero);
            fixture.AssertPose(1, Vector3.zero, Vector3.zero);
        }
    }
}
