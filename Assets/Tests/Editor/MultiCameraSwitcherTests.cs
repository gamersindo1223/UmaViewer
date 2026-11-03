using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;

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

    [Test]
    public void TimelineDispatchDetachesOnlyCompletedInsetAndReusesItsTarget()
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
                sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { keys = keys });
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
            sheet.multiCameraPosKeys[0].keys.attribute = LiveTimelineKeyDataListAttr.Disable;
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
