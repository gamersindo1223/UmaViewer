using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public class MultiCameraSwitcherTests
{
    private static LiveTimelineKeyMultiCameraPositionData Key(bool enabled, float fadeTime = 0.059f, int frame = 100)
    {
        return new LiveTimelineKeyMultiCameraPositionData
        {
            frame = frame, enableMultiCamera = enabled, fadeTime = fadeTime,
            maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Right
        };
    }

    [SetUp]
    [TearDown]
    public void ResetCompositeState()
    {
        MultiCameraCompositeRenderFeature.Disable();
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FadeUsesFlooredDurationAndSettlesAtExactEnd(bool enabled)
    {
        // Synthetic .059 seconds gives three native frames, not four rounded frames.
        var key = Key(enabled);
        bool active = !enabled;
        for (int frame = 100; frame <= 103; frame++)
        {
            bool crossed = LiveTimelineControl.ApplyMultiCameraSwitcher(key, frame, frame - 1,
                ref active, out float opacity, out bool isFading);
            float expected = enabled ? (frame - 100) / 3f : 1f - (frame - 100) / 3f;
            Assert.That(opacity, Is.EqualTo(expected).Within(0.000001f), "frame " + frame);
            Assert.That(active, Is.EqualTo(frame < 103 || enabled));
            Assert.That(isFading, Is.True);
            Assert.That(crossed, Is.EqualTo(frame == 103));
        }
        Assert.That(LiveTimelineControl.ApplyMultiCameraSwitcher(key, 103, 103,
            ref active, out _, out bool settled), Is.False);
        Assert.That(settled, Is.False);
    }

    [TestCase(0f, true)]
    [TestCase(0f, false)]
    [TestCase(0.001f, true)]
    [TestCase(0.001f, false)]
    public void ZeroAndSubframeDurationSettleImmediately(float duration, bool enabled)
    {
        var key = Key(enabled, duration);
        bool active = !enabled;
        bool crossed = LiveTimelineControl.ApplyMultiCameraSwitcher(key, 100, 99,
            ref active, out float opacity, out bool isFading);
        Assert.That(active, Is.EqualTo(enabled));
        Assert.That(opacity, Is.EqualTo(enabled ? 1f : 0f));
        Assert.That(crossed, Is.True);
        Assert.That(isFading, Is.True);
    }

    [Test]
    public void RepeatedFrameRetainsActivationAndOpacity()
    {
        var key = Key(true);
        bool active = false;
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 100, 99, ref active, out _, out _);
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 101, 100, ref active, out float first, out _);
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 101, 101, ref active, out float second, out _);
        Assert.That(active, Is.True);
        Assert.That(second, Is.EqualTo(first));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void RewindInsideFadeRetainsPreviousActiveState(bool previousActive)
    {
        var key = Key(true);
        bool active = previousActive;
        bool crossed = LiveTimelineControl.ApplyMultiCameraSwitcher(key, 101, 150,
            ref active, out float opacity, out bool isFading);
        Assert.That(active, Is.EqualTo(previousActive));
        Assert.That(opacity, Is.EqualTo(1f / 3f).Within(0.000001f));
        Assert.That(crossed, Is.False);
        Assert.That(isFading, Is.True);
    }

    [Test]
    public void ConsecutiveEnabledKeysRestartTheirOwnRamps()
    {
        bool active = false;
        LiveTimelineControl.ApplyMultiCameraSwitcher(Key(true), 105, 104, ref active, out _, out _);
        LiveTimelineControl.ApplyMultiCameraSwitcher(Key(true, 0.059f, 106), 106, 105,
            ref active, out float opacity, out _);
        Assert.That(active, Is.True);
        Assert.That(opacity, Is.Zero);
    }

    [Test]
    public void SingleModeFadesAwayAndNeverSettlesAsAnInset()
    {
        var key = Key(true);
        key.maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Single;
        bool active = true;
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 101, 100, ref active, out float opacity, out _);
        Assert.That(opacity, Is.EqualTo(2f / 3f).Within(0.000001f));
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 103, 102, ref active, out opacity, out _);
        Assert.That(active, Is.False);
        Assert.That(opacity, Is.EqualTo(1f)); // The native separate full-frame capture path uses this value.
    }

    [Test]
    public void DisablingOneInsetDoesNotDisableItsSibling()
    {
        MultiCameraCompositeRenderFeature.Insets[0].active = true;
        MultiCameraCompositeRenderFeature.Insets[0].fadeValue = 1f;
        MultiCameraCompositeRenderFeature.Insets[1].active = true;
        MultiCameraCompositeRenderFeature.Insets[1].fadeValue = 1f;
        ref var first = ref MultiCameraCompositeRenderFeature.Insets[0];
        LiveTimelineControl.ApplyMultiCameraSwitcher(Key(false), 103, 102,
            ref first.active, out first.fadeValue, out bool crossing);
        MultiCameraCompositeRenderFeature.RefreshActiveState(null);
        Assert.That(crossing, Is.True);
        Assert.That(first.active, Is.False);
        Assert.That(MultiCameraCompositeRenderFeature.Insets[1].IsDrawable, Is.True);
        Assert.That(MultiCameraCompositeRenderFeature.Active, Is.True);
    }

    [Test]
    public void LastInsetKeepsAggregateActiveDuringFadeButNotAtEnd()
    {
        ref var state = ref MultiCameraCompositeRenderFeature.Insets[0];
        state.active = true;
        var key = Key(false);
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 102, 101,
            ref state.active, out state.fadeValue, out _);
        MultiCameraCompositeRenderFeature.RefreshActiveState(null);
        Assert.That(MultiCameraCompositeRenderFeature.Active, Is.True);
        Assert.That(state.IsDrawable, Is.True);
        LiveTimelineControl.ApplyMultiCameraSwitcher(key, 103, 102,
            ref state.active, out state.fadeValue, out bool crossing);
        MultiCameraCompositeRenderFeature.RefreshActiveState(null);
        Assert.That(crossing, Is.True);
        Assert.That(MultiCameraCompositeRenderFeature.Active, Is.False);
        Assert.That(state.IsDrawable, Is.False);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TimelineDispatchDetachesOnlyCompletedInsetAndReusesItsTarget(bool reverseTracks)
    {
        var root = new GameObject("Multicamera switcher test");
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        var control = root.AddComponent<LiveTimelineControl>();
        var cameras = new MultiCamera[2];
        try
        {
            for (int i = 0; i < cameras.Length; i++)
            {
                var obj = new GameObject("Inset " + i);
                obj.transform.SetParent(root.transform);
                cameras[i] = obj.AddComponent<MultiCamera>();
                cameras[i].Initialize();
            }
            control.SetMultiCamera(cameras);
            sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
            sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
            for (int i = 0; i < cameras.Length; i++)
            {
                var keys = new LiveTimelineKeyMultiCameraPositionDataList();
                var first = Key(true, 0f, 0);
                first.setType = LiveCameraPositionType.Direct;
                first.position = new Vector3(i, 2f, -3f);
                first.fov = 45f;
                keys.Add(first);
                sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { keys = keys, MultiCameraNo = i });
                var lookAtKeys = new LiveTimelineKeyMultiCameraLookAtDataList();
                lookAtKeys.Add(new LiveTimelineKeyMultiCameraLookAtData
                {
                    frame = 0, lookAtType = LiveCameraLookAtType.Direct, position = new Vector3(i, 3f, 4f)
                });
                // Look-at IDs do not own fade/RT state, even when duplicated and outside camera bounds.
                sheet.multiCameraLookAtKeys.Add(new LiveTimelineMultiCameraLookAtData { keys = lookAtKeys, MultiCameraNo = -1 });
            }
            var stop = Key(false, 0.059f, 10);
            stop.setType = LiveCameraPositionType.Direct;
            stop.position = new Vector3(3f, 2f, -3f);
            stop.fov = 45f;
            sheet.multiCameraPosKeys[0].keys.Add(stop);
            var restart = Key(true, 0f, 20);
            restart.setType = LiveCameraPositionType.Direct;
            restart.position = stop.position;
            restart.fov = 45f;
            sheet.multiCameraPosKeys[0].keys.Add(restart);
            var stopSecond = Key(false, 0.059f, 30);
            stopSecond.setType = LiveCameraPositionType.Direct;
            stopSecond.position = new Vector3(1f, 2f, -3f);
            stopSecond.fov = 45f;
            sheet.multiCameraPosKeys[1].keys.Add(stopSecond);
            var stopFirstAgain = Key(false, 0.059f, 30);
            stopFirstAgain.setType = LiveCameraPositionType.Direct;
            stopFirstAgain.position = stop.position;
            stopFirstAgain.fov = 45f;
            sheet.multiCameraPosKeys[0].keys.Add(stopFirstAgain);
            if (reverseTracks) sheet.multiCameraPosKeys.Reverse();

            Dispatch(control, sheet, 0f, -1f);
            var target = MultiCameraCompositeRenderFeature.GetInsetRT(0);
            Assert.That(target, Is.Not.Null);
            Assert.That(cameras[0].GetCamera().enabled, Is.True);
            Assert.That(cameras[1].GetCamera().enabled, Is.True);
            Dispatch(control, sheet, 11.9f, 10f);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].fadeValue,
                Is.EqualTo(2f / 3f).Within(0.000001f)); // Floor 11.9, not round to 12.
            Assert.That(cameras[0].transform.position, Is.EqualTo(stop.position));
            Dispatch(control, sheet, 13f, 12f);
            Assert.That(cameras[0].GetCamera().enabled, Is.False);
            Assert.That(cameras[0].GetCamera().targetTexture, Is.Null);
            Assert.That(MultiCameraCompositeRenderFeature.GetInsetRT(0), Is.SameAs(target));
            Assert.That(cameras[1].GetCamera().enabled, Is.True);
            Assert.That(MultiCameraCompositeRenderFeature.Active, Is.True);
            Dispatch(control, sheet, 20f, 19f);
            Assert.That(cameras[0].GetCamera().targetTexture, Is.SameAs(target));
            Dispatch(control, sheet, 31f, 30f);
            Assert.That(MultiCameraCompositeRenderFeature.Active, Is.True);
            Dispatch(control, sheet, 33f, 32f);
            Assert.That(MultiCameraCompositeRenderFeature.Active, Is.False);
            Assert.That(cameras[0].GetCamera().enabled, Is.False);
            Assert.That(cameras[1].GetCamera().enabled, Is.False);

            Dispatch(control, sheet, 20f, 33f);
            sheet.multiCameraPosKeys.Find(g => g.MultiCameraNo == 0).keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            Dispatch(control, sheet, 50f, 49f);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].active, Is.True,
                "Native disabled-track skipping preserves the previous active state.");
        }
        finally
        {
            control.TeardownInsetIsolation();
            MultiCameraCompositeRenderFeature.ReleaseAll();
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(sheet);
        }
    }

    private sealed class RoutingFixture : IDisposable
    {
        public readonly GameObject Root = new GameObject("Multicamera ID routing");
        public readonly LiveTimelineWorkSheet Sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        public readonly LiveTimelineControl Control;
        public readonly MultiCamera[] Cameras;
        private readonly LiveTimelineControl.InsetCamMode savedMode = LiveTimelineControl.InsetMode;

        public RoutingFixture(int cameraCount)
        {
            LiveTimelineControl.InsetMode = LiveTimelineControl.InsetCamMode.Faithful;
            Control = Root.AddComponent<LiveTimelineControl>();
            Cameras = new MultiCamera[cameraCount];
            Sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
            Sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
            for (int i = 0; i < cameraCount; i++)
            {
                var obj = new GameObject("Source camera " + i);
                obj.transform.SetParent(Root.transform);
                Cameras[i] = obj.AddComponent<MultiCamera>();
                Cameras[i].Initialize();
            }
            Control.SetMultiCamera(Cameras);
        }

        public LiveTimelineKeyMultiCameraPositionData AddPosition(int cameraNo)
        {
            var key = Key(true, 0f, 0);
            key.setType = LiveCameraPositionType.Direct;
            key.position = new Vector3(cameraNo * 3f, 2f, -6f);
            key.fov = 40f + cameraNo;
            key.nearClip = 0.1f;
            key.farClip = 100f;
            key.roll = -20f + 15f * cameraNo;
            key.maskOffset = new Vector2(0.05f * cameraNo, -0.03f * cameraNo);
            key.maskRoll = 10f * cameraNo;
            key.lineThickness = 0.01f * (cameraNo + 1);
            key.LineColor = new Color(0.1f * cameraNo, 0.2f, 0.3f, 1f);
            key.BgColor = new Color(0.2f, 0.1f * cameraNo, 0.4f, 1f);
            key.attribute = (LiveTimelineKeyAttribute)0x40000;
            key.cullingLayer = (LiveCameraCullingLayer)127;
            var keys = new LiveTimelineKeyMultiCameraPositionDataList();
            keys.Add(key);
            Sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { MultiCameraNo = cameraNo, keys = keys });
            return key;
        }

        public LiveTimelineKeyMultiCameraLookAtData AddLookAt(int cameraNo)
        {
            var key = new LiveTimelineKeyMultiCameraLookAtData
            {
                frame = 0, lookAtType = LiveCameraLookAtType.Direct,
                position = new Vector3(2f - cameraNo, 3f + cameraNo, 4f)
            };
            var keys = new LiveTimelineKeyMultiCameraLookAtDataList();
            keys.Add(key);
            Sheet.multiCameraLookAtKeys.Add(new LiveTimelineMultiCameraLookAtData { MultiCameraNo = cameraNo, keys = keys });
            return key;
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

    private static void SetField(LiveTimelineControl control, string name, object value)
    {
        typeof(LiveTimelineControl).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(control, value);
    }

    private static void DispatchLookAt(RoutingFixture fixture, float frame)
    {
        typeof(LiveTimelineControl).GetMethod("AlterUpdate_MultiCameraLookAt", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(fixture.Control, new object[] { fixture.Sheet, frame });
    }

    [Test]
    public void AuthoredCameraNumberDeserializesAsPublicIntegerOnBothGroups()
    {
        const string json = "{\"MultiCameraNo\":3}";
        Assert.That(JsonUtility.FromJson<LiveTimelineMultiCameraPositionData>(json).MultiCameraNo, Is.EqualTo(3));
        Assert.That(JsonUtility.FromJson<LiveTimelineMultiCameraLookAtData>(json).MultiCameraNo, Is.EqualTo(3));
        foreach (var type in new[] { typeof(LiveTimelineMultiCameraPositionData), typeof(LiveTimelineMultiCameraLookAtData) })
        {
            var field = type.GetField("MultiCameraNo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            Assert.That(field, Is.Not.Null);
            Assert.That(field.FieldType, Is.EqualTo(typeof(int)));
        }
    }

    [TestCase(new int[] { 0, 1 }, new int[] { 0, 1 })]
    [TestCase(new int[] { 1, 0 }, new int[] { 1, 0 })]
    [TestCase(new int[] { 1, 0 }, new int[] { 0, 1 })]
    [TestCase(new int[] { 0, 1, 2 }, new int[] { 2, 0, 1 })]
    [TestCase(new int[] { 3, 1 }, new int[] { 1, 3 })]
    [TestCase(new int[] { 1, 0 }, new int[] { -1, -1 })]
    [TestCase(new int[] { 1, 0 }, new int[] { 99, -7 })]
    public void PositionIdsRouteOrdinalLookAtPayloadsRollMasksAndComposite(int[] positionIds, int[] lookAtIds)
    {
        // Includes all1157's reversed [1,0], all1181's three groups/four sources, and sparse IDs.
        // Oct 0x4DD7E89 / 0x4DE9137: both lists pair by ordinal; only POSITION IDs route output.
        using (var fixture = new RoutingFixture(MultiCameraCompositeRenderFeature.MaxInsets))
        {
            foreach (int id in positionIds) fixture.AddPosition(id);
            for (int i = 0; i < lookAtIds.Length; i++)
                fixture.AddLookAt(lookAtIds[i]).position = new Vector3(2f - i, 3f + i, 4f);
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            for (int i = 0; i < positionIds.Length; i++)
            {
                var group = fixture.Sheet.multiCameraPosKeys[i];
                int id = group.MultiCameraNo;
                var key = group.keys.thisList[0];
                var look = fixture.Sheet.multiCameraLookAtKeys[i].keys.thisList[0];
                var camera = fixture.Cameras[id].GetCamera();
                var expectedRotation = Quaternion.LookRotation(look.position - key.position) * Quaternion.Euler(0f, 0f, key.roll);
                Assert.That(camera.transform.position, Is.EqualTo(key.position), "source " + id);
                Assert.That(Quaternion.Angle(camera.transform.rotation, expectedRotation), Is.LessThan(0.001f), "roll/aim " + id);
                Assert.That(camera.fieldOfView, Is.EqualTo(key.fov));
                Assert.That(camera.backgroundColor, Is.EqualTo(key.BgColor));
                Assert.That(camera.targetTexture, Is.SameAs(MultiCameraCompositeRenderFeature.GetInsetRT(id)));
                Assert.That(camera.enabled, Is.True);
                Assert.That(MultiCameraCompositeRenderFeature.IsInsetCamera(camera), Is.True);
                ref var state = ref MultiCameraCompositeRenderFeature.Insets[id];
                Assert.That(state.active, Is.True);
                Assert.That(state.fadeValue, Is.EqualTo(1f));
                Assert.That(state.lineColor, Is.EqualTo(key.LineColor));
                Assert.That(state.lineThickness, Is.EqualTo(key.lineThickness));
                Assert.That(state.transform, Is.EqualTo(new Vector4(key.maskOffset.x, key.maskOffset.y, (90f + key.maskRoll) / 360f, 0f)));
            }
            for (int id = 0; id < fixture.Cameras.Length; id++)
            {
                if (Array.IndexOf(positionIds, id) >= 0) continue;
                Assert.That(fixture.Cameras[id].GetCamera().enabled, Is.False, "unused source " + id);
                Assert.That(fixture.Cameras[id].transform.position, Is.EqualTo(Vector3.zero));
                Assert.That(MultiCameraCompositeRenderFeature.Insets[id].active, Is.False);
                Assert.That(MultiCameraCompositeRenderFeature.GetInsetRT(id), Is.Null);
            }
        }
    }

    [Test]
    public void PositionDelayUsesMappedCacheButKeepsTimelineIndexAndTrackKeys()
    {
        using (var fixture = new RoutingFixture(4))
        {
            fixture.AddPosition(3);
            fixture.AddPosition(1);
            fixture.Cameras[0].transform.position = Vector3.left * 20f;
            fixture.Cameras[3].transform.position = Vector3.right * 10f;
            SetField(fixture.Control, "_isNowAlterUpdate", true);
            SetField(fixture.Control, "_oldFrame", 1f);
            SetField(fixture.Control, "_deltaTimeRatio", 1f);
            var key = fixture.Sheet.multiCameraPosKeys[0].keys.thisList[0];
            key.attribute = LiveTimelineKeyAttribute.CameraDelayEnable;
            key.traceSpeed = 0f;
            var funcField = typeof(LiveTimelineControl).GetField("fnGetMultiCameraPositionValueFunc", BindingFlags.Static | BindingFlags.NonPublic);
            object saved = funcField.GetValue(null);
            int observedIndex = -1;
            ILiveTimelineKeyDataList observedKeys = null;
            Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, LiveTimelineControl.FindTimelineConfig, Vector3> evaluator =
                (data, control, config) => { observedIndex = config.extraCameraIndex; observedKeys = config.posKeys; return data.position; };
            try
            {
                funcField.SetValue(null, evaluator);
                Assert.That(fixture.Control.CalculateMultiCameraPos(out var pos, fixture.Sheet, key, null, 1f, 0), Is.True);
                Assert.That(pos, Is.EqualTo(fixture.Cameras[3].transform.position));
                Assert.That(observedIndex, Is.Zero, "ID 3 must not replace track index 0 in config");
                Assert.That(observedKeys, Is.SameAs(fixture.Sheet.multiCameraPosKeys[0].keys));
            }
            finally { funcField.SetValue(null, saved); }
        }
    }

    [TestCase(0f)]
    [TestCase(0.5f)]
    [TestCase(1f)]
    public void LookAtEvaluatesOrdinalCacheAndAppliesToPositionDestination(float traceSpeed)
    {
        using (var fixture = new RoutingFixture(4))
        {
            fixture.AddPosition(1);
            var positionKey = fixture.AddPosition(3);
            fixture.AddLookAt(3);
            var key = fixture.AddLookAt(1);
            fixture.Sheet.multiCameraLookAtKeys[0].keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            fixture.Cameras[1].transform.position = new Vector3(-4f, 2f, -3f);
            fixture.Cameras[1].transform.rotation = Quaternion.LookRotation(Vector3.right);
            fixture.Cameras[3].transform.position = new Vector3(7f, -1f, -6f);
            fixture.Cameras[3].transform.rotation = Quaternion.LookRotation(Vector3.left);
            var contextPosition = fixture.Cameras[1].transform.position;
            var contextRotation = fixture.Cameras[1].transform.rotation;
            var destinationPosition = fixture.Cameras[3].transform.position;
            // A valid, deliberately different main camera catches the old helper's ignored targetCamera.
            var mainObject = new GameObject("Unrelated main timeline camera");
            mainObject.transform.SetParent(fixture.Root.transform);
            var mainCamera = mainObject.AddComponent<Camera>();
            mainObject.transform.position = new Vector3(40f, 30f, 20f);
            mainObject.transform.rotation = Quaternion.LookRotation(Vector3.back);
            SetField(fixture.Control, "_cameraArray", new[] { new CacheCamera(mainCamera) });
            key.attribute = LiveTimelineKeyAttribute.CameraDelayEnable;
            key.traceSpeed = traceSpeed;
            SetField(fixture.Control, "_isNowAlterUpdate", true);
            SetField(fixture.Control, "_oldFrame", 1f);
            SetField(fixture.Control, "_deltaTimeRatio", 1f);
            SetField(fixture.Control, "_multiCameraRoll", new[] { 0f, -67f, 0f, positionKey.roll });
            var field = typeof(LiveTimelineControl).GetField("fnGetMultiCameraLookAtValueFunc", BindingFlags.Static | BindingFlags.NonPublic);
            object saved = field.GetValue(null);
            int observedIndex = -1;
            Vector3 observedPosition = Vector3.zero;
            ILiveTimelineKeyDataList observedPosKeys = null, observedLookKeys = null;
            Func<LiveTimelineKeyCameraLookAtData, LiveTimelineControl, Vector3, LiveTimelineControl.FindTimelineConfig, Vector3> evaluator =
                (data, control, source, config) =>
                {
                    observedIndex = config.extraCameraIndex;
                    observedPosition = source;
                    observedPosKeys = config.posKeys;
                    observedLookKeys = config.lookAtKeys;
                    return source + Vector3.forward * 10f;
                };
            try
            {
                field.SetValue(null, evaluator);
                var expectedPoint = contextPosition + Vector3.Slerp(Vector3.right, Vector3.forward, traceSpeed) * 10f;
                Assert.That(fixture.Control.CalculateMultiCameraLookAt(out var calculated, fixture.Sheet, key, null, 1f, 1), Is.True);
                Assert.That(Vector3.Distance(calculated, expectedPoint), Is.LessThan(0.00001f));
                DispatchLookAt(fixture, 1f);
                Assert.That(observedIndex, Is.EqualTo(1));
                Assert.That(observedPosition, Is.EqualTo(contextPosition), "evaluation must use cache[i], not cache[n] or the main camera");
                Assert.That(observedPosKeys, Is.SameAs(fixture.Sheet.multiCameraPosKeys[1].keys));
                Assert.That(observedLookKeys, Is.SameAs(fixture.Sheet.multiCameraLookAtKeys[1].keys));
                var expectedRotation = Quaternion.LookRotation(expectedPoint - destinationPosition) * Quaternion.Euler(0f, 0f, positionKey.roll);
                Assert.That(Quaternion.Angle(fixture.Cameras[3].transform.rotation, expectedRotation), Is.LessThan(0.001f));
                Assert.That(fixture.Cameras[1].transform.rotation, Is.EqualTo(contextRotation), "evaluation cache is not the destination");
                Assert.That(mainObject.transform.position, Is.EqualTo(new Vector3(40f, 30f, 20f)));
                Assert.That(Vector3.Distance(mainObject.transform.forward, Vector3.back), Is.LessThan(0.00001f));
            }
            finally { field.SetValue(null, saved); }
        }
    }

    [Test]
    public void LookAtIdChangesAreInertButPayloadReorderingChangesOrdinalPairing()
    {
        using (var fixture = new RoutingFixture(2))
        {
            var firstPosition = fixture.AddPosition(1);
            var secondPosition = fixture.AddPosition(0);
            var firstLookAt = fixture.AddLookAt(0);
            var secondLookAt = fixture.AddLookAt(1);
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            var firstRotation = fixture.Cameras[1].transform.rotation;
            var secondRotation = fixture.Cameras[0].transform.rotation;
            var firstTarget = fixture.Cameras[1].GetCamera().targetTexture;
            var secondTarget = fixture.Cameras[0].GetCamera().targetTexture;
            foreach (var group in fixture.Sheet.multiCameraLookAtKeys) group.MultiCameraNo = -99;
            Dispatch(fixture.Control, fixture.Sheet, 0f, 0f);
            Assert.That(Quaternion.Angle(fixture.Cameras[1].transform.rotation, firstRotation), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(fixture.Cameras[0].transform.rotation, secondRotation), Is.LessThan(0.001f));
            fixture.Sheet.multiCameraLookAtKeys.Reverse();
            Dispatch(fixture.Control, fixture.Sheet, 0f, 0f);
            var expectedFirst = Quaternion.LookRotation(secondLookAt.position - firstPosition.position) * Quaternion.Euler(0f, 0f, firstPosition.roll);
            var expectedSecond = Quaternion.LookRotation(firstLookAt.position - secondPosition.position) * Quaternion.Euler(0f, 0f, secondPosition.roll);
            Assert.That(Quaternion.Angle(fixture.Cameras[1].transform.rotation, expectedFirst), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(fixture.Cameras[0].transform.rotation, expectedSecond), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(firstRotation, expectedFirst), Is.GreaterThan(0.1f), "distinct payloads must distinguish ordinal pairing from an ID join");
            Assert.That(fixture.Cameras[1].GetCamera().targetTexture, Is.SameAs(firstTarget));
            Assert.That(fixture.Cameras[0].GetCamera().targetTexture, Is.SameAs(secondTarget));
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].fadeValue, Is.EqualTo(1f));
            Assert.That(MultiCameraCompositeRenderFeature.Insets[1].fadeValue, Is.EqualTo(1f));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void LookAtWithoutPositionAtSameOrdinalIsSkippedWithoutIdRecovery(bool nullGroup)
    {
        using (var fixture = new RoutingFixture(4))
        {
            var position = fixture.AddPosition(3);
            var look = fixture.AddLookAt(1);
            fixture.AddLookAt(3); // This ID matches position[0], but cannot repair missing position[1].
            if (nullGroup) fixture.Sheet.multiCameraPosKeys.Add(null);
            LogAssert.Expect(LogType.Error, "MultiCamera look-at track 1: position track at the same ordinal is missing or has no keys; track skipped.");
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            var expected = Quaternion.LookRotation(look.position - position.position) * Quaternion.Euler(0f, 0f, position.roll);
            Assert.That(Quaternion.Angle(fixture.Cameras[3].transform.rotation, expected), Is.LessThan(0.001f));
            Assert.That(fixture.Cameras[1].transform.rotation, Is.EqualTo(Quaternion.identity));
            Assert.That(fixture.Cameras[3].GetCamera().targetTexture, Is.SameAs(MultiCameraCompositeRenderFeature.GetInsetRT(3)));
        }
    }

    [Test]
    public void LookAtWithoutOrdinalEvaluationCacheDoesNotUseValidDestinationCache()
    {
        using (var fixture = new RoutingFixture(4))
        {
            fixture.AddPosition(3);
            fixture.AddLookAt(3);
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            var destination = fixture.Cameras[3].GetCamera();
            var rotation = destination.transform.rotation;
            var target = destination.targetTexture;
            var caches = (CacheCamera[])typeof(LiveTimelineControl).GetField("_multiCameraCache", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(fixture.Control);
            caches[0] = null;
            LogAssert.Expect(LogType.Error, "MultiCamera look-at track 0: ordinal evaluation cache is unavailable (cache=4); track skipped.");
            DispatchLookAt(fixture, 1f);
            Assert.That(destination.transform.rotation, Is.EqualTo(rotation));
            Assert.That(destination.targetTexture, Is.SameAs(target));
            Assert.That(destination.enabled, Is.True);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[3].active, Is.True);
        }
    }

    [TestCase(LiveTimelineControl.InsetCamMode.FaithfulRelative)]
    [TestCase(LiveTimelineControl.InsetCamMode.HeadAnchor)]
    [TestCase(LiveTimelineControl.InsetCamMode.HeadForceFace)]
    public void AlternativePlacementKeepsOrdinalPairingAndMappedMaskState(LiveTimelineControl.InsetCamMode mode)
    {
        using (var fixture = new RoutingFixture(2))
        {
            fixture.AddPosition(1);
            fixture.AddPosition(0);
            fixture.AddLookAt(0);
            fixture.AddLookAt(1);
            LiveTimelineControl.InsetMode = mode;
            var maskField = typeof(MultiCamera).GetField("_maskIndex", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var camera in fixture.Cameras) maskField.SetValue(camera, 0);
            try
            {
                Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
                for (int i = 0; i < fixture.Sheet.multiCameraPosKeys.Count; i++)
                {
                    var group = fixture.Sheet.multiCameraPosKeys[i];
                    int id = group.MultiCameraNo;
                    var key = group.keys.thisList[0];
                    var look = fixture.Sheet.multiCameraLookAtKeys[i].keys.thisList[0];
                    Assert.That(fixture.Cameras[id].transform.position, Is.EqualTo(key.position - look.position));
                    Assert.That(fixture.Cameras[id].MaskOffset, Is.EqualTo(key.maskOffset));
                    Assert.That(fixture.Cameras[id].MaskRoll, Is.EqualTo(key.maskRoll));
                }
            }
            finally { foreach (var camera in fixture.Cameras) maskField.SetValue(camera, -1); }
        }
    }

    [TestCase(false, -1, 2)]
    [TestCase(true, -1, 2)]
    [TestCase(false, 2, 2)]
    [TestCase(true, 2, 2)]
    [TestCase(false, MultiCameraCompositeRenderFeature.MaxInsets, MultiCameraCompositeRenderFeature.MaxInsets + 1)]
    [TestCase(true, MultiCameraCompositeRenderFeature.MaxInsets, MultiCameraCompositeRenderFeature.MaxInsets + 1)]
    public void InvalidPositionDestinationIdsDiagnoseForBothChannels(bool lookAt, int invalidId, int sourceCount)
    {
        using (var fixture = new RoutingFixture(sourceCount))
        {
            fixture.AddPosition(invalidId);
            var validPosition = fixture.AddPosition(1);
            if (lookAt)
            {
                fixture.AddLookAt(0); // Valid look-at IDs must not repair an invalid position destination.
                fixture.AddLookAt(0);
                fixture.Cameras[1].transform.position = validPosition.position;
                foreach (var group in fixture.Sheet.multiCameraPosKeys) group.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            }
            string channel = lookAt ? "look-at" : "position";
            LogAssert.Expect(LogType.Error, $"MultiCamera {channel} track 0: MultiCameraNo={invalidId} is out of range (cache={sourceCount}, sources={sourceCount}, rolls={sourceCount}, MaxInsets={MultiCameraCompositeRenderFeature.MaxInsets}); track skipped.");
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            Assert.That(fixture.Cameras[0].transform.position, Is.EqualTo(Vector3.zero));
            Assert.That(fixture.Cameras[0].transform.rotation, Is.EqualTo(Quaternion.identity));
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].active, Is.False);
            if (lookAt)
            {
                var target = fixture.Sheet.multiCameraLookAtKeys[1].keys.thisList[0];
                var expected = Quaternion.LookRotation(target.position - validPosition.position);
                Assert.That(Quaternion.Angle(fixture.Cameras[1].transform.rotation, expected), Is.LessThan(0.001f), "valid later ordinal must still run");
            }
            else
            {
                Assert.That(fixture.Cameras[1].GetCamera().enabled, Is.True, "valid later group must still run");
                Assert.That(MultiCameraCompositeRenderFeature.Insets[1].active, Is.True);
            }
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void DuplicatePositionDestinationsRetainSafetyGuardForBothChannels(bool lookAt)
    {
        using (var fixture = new RoutingFixture(3))
        {
            fixture.AddPosition(1);
            fixture.AddPosition(1);
            var validPosition = fixture.AddPosition(2);
            if (lookAt)
            {
                fixture.AddLookAt(0);
                fixture.AddLookAt(1);
                fixture.AddLookAt(2);
                fixture.Cameras[2].transform.position = validPosition.position;
                foreach (var group in fixture.Sheet.multiCameraPosKeys) group.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            }
            string channel = lookAt ? "look-at" : "position";
            for (int i = 0; i < 2; i++)
                LogAssert.Expect(LogType.Error, $"MultiCamera {channel} tracks 0 and 1: duplicate MultiCameraNo=1; tracks skipped.");
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            Assert.That(fixture.Cameras[0].transform.position, Is.EqualTo(Vector3.zero));
            Assert.That(fixture.Cameras[0].GetCamera().enabled, Is.False);
            Assert.That(fixture.Cameras[1].transform.rotation, Is.EqualTo(Quaternion.identity));
            if (lookAt)
            {
                var target = fixture.Sheet.multiCameraLookAtKeys[2].keys.thisList[0];
                var expected = Quaternion.LookRotation(target.position - validPosition.position);
                Assert.That(Quaternion.Angle(fixture.Cameras[2].transform.rotation, expected), Is.LessThan(0.001f));
            }
            else
            {
                Assert.That(fixture.Cameras[1].transform.position, Is.EqualTo(Vector3.zero));
                Assert.That(fixture.Cameras[1].GetCamera().enabled, Is.False);
                Assert.That(fixture.Cameras[2].GetCamera().enabled, Is.True);
                Assert.That(MultiCameraCompositeRenderFeature.Insets[2].active, Is.True);
            }
        }
    }

    [Test]
    public void MappedSourceUsesAuthoredCullMaskWithoutRelayeringCharacters()
    {
        using (var fixture = new RoutingFixture(4))
        {
            fixture.AddPosition(3);
            var actor = new GameObject("Synthetic actor renderer");
            actor.transform.SetParent(fixture.Root.transform);
            actor.layer = 7;
            var renderer = actor.AddComponent<MeshRenderer>();
            SetField(fixture.Control, "_insetCharaRenderers", new Renderer[] { renderer });
            SetField(fixture.Control, "_insetCharaOrigLayers", new int[] { actor.layer });
            Dispatch(fixture.Control, fixture.Sheet, 0f, -1f);
            var type = typeof(LiveTimelineControl);
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var begin = type.GetMethod("OnBeginInsetCameraRender", flags);
            var end = type.GetMethod("OnEndInsetCameraRender", flags);
            object context = default(UnityEngine.Rendering.ScriptableRenderContext);
            var unrelated = new GameObject("Unrelated camera");
            unrelated.transform.SetParent(fixture.Root.transform);
            var mainCamera = unrelated.AddComponent<Camera>();
            begin.Invoke(fixture.Control, new object[] { context, mainCamera });
            Assert.That(actor.layer, Is.EqualTo(7));
            var source = fixture.Cameras[3].GetCamera();
            begin.Invoke(fixture.Control, new object[] { context, source });
            Assert.That(source.cullingMask, Is.EqualTo(LiveTimelineControl.GameCullingMask(127)));
            Assert.That(actor.layer, Is.EqualTo(7));
            end.Invoke(fixture.Control, new object[] { context, source });
            Assert.That(actor.layer, Is.EqualTo(7));
            Assert.That(fixture.Cameras[0].GetCamera().enabled, Is.False);
        }
    }

    [Test]
    public void AllMaskUsesNativeFullFrameBlendInsteadOfAnUpperHalfWedge()
    {
        using (var fixture = new RoutingFixture(1))
        {
            var key = fixture.AddPosition(0);
            key.maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.All;
            key.fadeTime = 2;
            key.frame = 309;
            key.cullingLayer = (LiveCameraCullingLayer)127;
            Dispatch(fixture.Control, fixture.Sheet, 309, 308);
            Dispatch(fixture.Control, fixture.Sheet, 369, 368);
            var state = MultiCameraCompositeRenderFeature.Insets[0];
            Assert.That(state.active, Is.True);
            Assert.That(state.fadeValue, Is.EqualTo(.5f));
            Assert.That(state.lineThickness, Is.EqualTo(-1f), "October0x4D95CD9: All selects NO_MASK_THICKNESS.");
            Assert.That(fixture.Cameras[0].GetCamera().cullingMask,
                Is.EqualTo(LiveTimelineControl.GameCullingMask(127)), "The authored full-scene source must not become character-only.");
        }
    }

    [TestCase(0f)]
    [TestCase(.0001f)]
    public void DividedMaskUsesNativeMinimumLineThickness(float thickness)
    {
        using (var fixture = new RoutingFixture(1))
        {
            var key = fixture.AddPosition(0); key.lineThickness = thickness;
            Dispatch(fixture.Control, fixture.Sheet, 0, -1);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].lineThickness, Is.EqualTo(.001f));
        }
    }

    [Test]
    public void CameraBackgroundWithoutEnableAttributeRetainsExistingColour()
    {
        using (var fixture = new RoutingFixture(1))
        {
            var key = fixture.AddPosition(0); key.attribute = 0;
            var camera = fixture.Cameras[0].GetCamera(); camera.backgroundColor = Color.cyan;
            Dispatch(fixture.Control, fixture.Sheet, 0, -1);
            Assert.That(camera.backgroundColor, Is.EqualTo(Color.cyan));
        }
    }

    [Test]
    public void AllToSingleRetainsFullFrameOnlyUntilFadeCompletion()
    {
        using (var fixture = new RoutingFixture(1))
        {
            var all = fixture.AddPosition(0);
            all.maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.All;
            Dispatch(fixture.Control, fixture.Sheet, 0, -1);
            var single = Key(true, 1, 10);
            single.maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Single;
            single.setType = LiveCameraPositionType.Direct;
            single.position = all.position; single.fov = all.fov;
            fixture.Sheet.multiCameraPosKeys[0].keys.Add(single);
            Dispatch(fixture.Control, fixture.Sheet, 40, 39);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].lineThickness, Is.EqualTo(-1));
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].fadeValue, Is.EqualTo(.5f));
            Dispatch(fixture.Control, fixture.Sheet, 70, 69);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].active, Is.False);
            Assert.That(fixture.Cameras[0].GetCamera().enabled, Is.False);
            Assert.That(fixture.Cameras[0].GetCamera().targetTexture, Is.Null);
        }
    }

    [Test]
    public void OnlyRecordedOutputCameraCanCompositeAndTeardownClearsMaskHistory()
    {
        var output = new GameObject("output owner");
        var unrelated = new GameObject("unrelated post camera");
        try
        {
            var camera = output.AddComponent<Camera>();
            var other = unrelated.AddComponent<Camera>();
            MultiCameraCompositeRenderFeature.Insets[0] = new MultiCameraCompositeRenderFeature.InsetState
                { active = true, fullFrame = true, fadeValue = 1, lineThickness = -1 };
            MultiCameraCompositeRenderFeature.RefreshActiveState(camera);
            Assert.That(MultiCameraCompositeRenderFeature.IsOutputCamera(camera), Is.True);
            Assert.That(MultiCameraCompositeRenderFeature.IsOutputCamera(other), Is.False);
            camera.targetTexture = MultiCameraCompositeRenderFeature.EnsureInsetRT(0, 32, 24);
            Assert.That(MultiCameraCompositeRenderFeature.IsOutputCamera(camera), Is.False);
            MultiCameraCompositeRenderFeature.ReleaseAll();
            Assert.That(camera.targetTexture, Is.Null);
            Assert.That(MultiCameraCompositeRenderFeature.Insets[0].fullFrame, Is.False,
                "A later live's Single key must not inherit an earlier All mask.");
            Assert.That(MultiCameraCompositeRenderFeature.IsOutputCamera(camera), Is.False);
        }
        finally
        {
            MultiCameraCompositeRenderFeature.ReleaseAll();
            Object.DestroyImmediate(output); Object.DestroyImmediate(unrelated);
        }
    }

    private static void Dispatch(LiveTimelineControl control, LiveTimelineWorkSheet sheet, float frame, float oldFrame)
    {
        var type = typeof(LiveTimelineControl);
        type.GetField("_oldFrame", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(control, oldFrame);
        type.GetMethod("AlterUpdate_MultiCamera", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(control, new object[] { sheet, frame });
    }

    [TestCase(0)]
    [TestCase(1)]
    public void ZeroOpacitySkipsBothDividerPassesWithoutDeactivatingFadeIn(int lineType)
    {
        ref var state = ref MultiCameraCompositeRenderFeature.Insets[0];
        state.lineType = lineType;
        bool crossed = LiveTimelineControl.ApplyMultiCameraSwitcher(Key(true), 100, 99,
            ref state.active, out state.fadeValue, out _);
        MultiCameraCompositeRenderFeature.RefreshActiveState(null);
        Assert.That(crossed, Is.False);
        Assert.That(state.active, Is.True);
        Assert.That(MultiCameraCompositeRenderFeature.Active, Is.True);
        Assert.That(state.IsDrawable, Is.False);
    }
}
