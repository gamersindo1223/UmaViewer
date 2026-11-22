using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveRenderResizeOwnershipTests
{
    private readonly List<Object> objects = new List<Object>();
    private T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    private Camera Camera(string name) { var camera = Own(new GameObject(name)).AddComponent<Camera>(); camera.enabled = false; return camera; }
    private LiveTimelineControl Control()
    {
        var control = Own(new GameObject("monitor timeline")).AddComponent<LiveTimelineControl>();
        control.data = Own(ScriptableObject.CreateInstance<LiveTimelineData>());
        var sheet = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
        sheet.monitorCameraPosKeys.Add(new LiveTimelineMonitorCameraPositionData());
        control.data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
        return control;
    }
    private static LiveMonitorCameraSettings MonitorSettings() => new LiveMonitorCameraSettings
    { Near = .1f, Far = 20, Fov = 30, LocalScale = Vector3.one, LocalRotation = Quaternion.identity, Rect = new Rect(0, 0, 1, 1) };
    [TearDown]
    public void TearDown()
    {
        foreach (var value in objects) if (value != null) Object.DestroyImmediate(value);
        objects.Clear();
    }

    [Test]
    public void CompositePrepareIsUnpublishedAndDisposalRetainsBorrowedImages()
    {
        LiveMonitorGpuFixture.RequireGpu();
        var output = Camera("output"); var ownedCamera = Camera("owned inset"); var borrowedCamera = Camera("borrowed inset");
        var borrowed = Own(LiveNativeFrameBufferTestData.Target(17, 13));
        using (var composite = new LiveMultiCameraCompositeSession(output, 4, new Vector2Int(37, 29)))
        using (composite.BindSource(0, ownedCamera))
        using (composite.BindSource(3, borrowedCamera, borrowed))
        {
            var oldSource = composite.SourceTexture(0); var oldAccumulation = composite.Accumulation; var oldCapture = composite.CapturedMain;
            RenderTexture preparedSource, preparedAccumulation, preparedCapture;
            using (var prepared = composite.PrepareResize(new Vector2Int(43, 31)))
            {
                preparedSource = prepared.SourceTexture(0); preparedAccumulation = prepared.Accumulation; preparedCapture = prepared.CapturedMain;
                Assert.That(preparedSource, Is.Not.SameAs(oldSource));
                Assert.That(prepared.SourceTexture(3), Is.SameAs(borrowed));
                Assert.That(ownedCamera.targetTexture, Is.SameAs(oldSource));
                Assert.That(composite.Accumulation, Is.SameAs(oldAccumulation));
                Assert.That(composite.CapturedMain, Is.SameAs(oldCapture));
                Assert.Throws<InvalidOperationException>(() => composite.PrepareResize(new Vector2Int(47, 33)));
                Assert.Throws<InvalidOperationException>(() => composite.SetOutputCamera(borrowedCamera));
                Assert.Throws<InvalidOperationException>(() => composite.Dispose());
            }
            Assert.That(preparedSource == null && preparedAccumulation == null && preparedCapture == null, Is.True);
            Assert.That(oldSource.IsCreated() && oldAccumulation.IsCreated() && oldCapture.IsCreated() && borrowed.IsCreated(), Is.True);
            Assert.That(composite.Resize(new Vector2Int(37, 29)), Is.False);
        }
        Assert.That(borrowed.IsCreated(), Is.True);
        Assert.That(ownedCamera.targetTexture, Is.Null); Assert.That(borrowedCamera.targetTexture, Is.Null);
    }

    [Test]
    public void LateFramebufferFailureRestoresAllProducersConsumersAndCaptureStamps()
    {
        LiveMonitorGpuFixture.RequireGpu();
        var control = Control(); var context = new LiveMonitorSourceContext();
        var output = Camera("output"); var inset = Camera("inset");
        var quality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(128, 72));
        var nextQuality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(257, 143));
        var swaps = new List<(Texture before, Texture after)>();
        Texture consumer = null;
        context.ReplaceTexture = (before, after) => { swaps.Add((before, after)); if (ReferenceEquals(consumer, before)) consumer = after; };
        using (var monitor = new LiveMonitorSession(control, context, new Vector2Int(128, 72), false, true, "", MonitorSettings()))
        using (var composite = new LiveMultiCameraCompositeSession(output, 1, new Vector2Int(128, 72)))
        using (composite.BindSource(0, inset))
        using (var framebuffer = new LiveNativeFrameBuffer(quality, LiveNativeFrameBufferTestData.Settings()))
        {
            var oldNormal = framebuffer.NormalColor; var oldSource = composite.SourceTexture(0);
            var oldMonitor = monitor.SourceTexture(0); var oldPublished = context.MonitorTextures[0];
            var oldSaved = context.SavedMainCameraTexture; var oldCapture = composite.CapturedMain; var oldAccumulation = composite.Accumulation;
            consumer = oldPublished;
            framebuffer.BindSource(output, LiveNativeFrameBuffer.SourceRole.Main, oldNormal, LiveNativeFrameBuffer.AntiAliasRequest.Auto);
            framebuffer.SetMain(output);
            framebuffer.BindSource(inset, LiveNativeFrameBuffer.SourceRole.Inset, oldSource, LiveNativeFrameBuffer.AntiAliasRequest.Auto);
            framebuffer.BindSource(monitor.Cameras[0], LiveNativeFrameBuffer.SourceRole.Monitor, oldMonitor, LiveNativeFrameBuffer.AntiAliasRequest.Auto);
            LiveMonitorCaptureHooks.Bind(output, monitor);
            using (var command = new CommandBuffer())
            {
                framebuffer.BeginFrame(11, 90); framebuffer.CompletePublish(command, output, oldNormal);
                monitor.RecordSavedMain(command, output, LiveMonitorImageView.Full(oldNormal), framebuffer.NormalStamp);
                composite.Mode = LiveMultiCameraCompositeSession.FadeMode.CaptureFrame;
                composite.RecordOutput(command, output, LiveMonitorImageView.Full(oldNormal), oldNormal, new Rect(0, 0, 128, 72), 11);
            }
            var normalStamp = framebuffer.NormalStamp; var captureStamp = composite.CaptureStamp; var savedStamp = monitor.SavedMainStamp;
            int notifications = 0;
            Action rejectCommit = () => { if (++notifications == 1) throw new InvalidOperationException("late framebuffer consumer"); };
            framebuffer.Resized += rejectCommit;
            RenderTexture rejectedNormal, rejectedInset, rejectedMonitor;
            try
            {
                using (var m = monitor.PrepareResize(new Vector2Int(257, 143), false, false))
                using (var c = composite.PrepareResize(new Vector2Int(257, 143)))
                using (var f = framebuffer.PrepareResize(nextQuality))
                {
                    rejectedNormal = f.ReplacementNormal; rejectedInset = c.SourceTexture(0); rejectedMonitor = m.SourceTexture(0);
                    f.StageLogicalTarget(inset, oldSource, rejectedInset);
                    f.StageLogicalTarget(monitor.Cameras[0], oldMonitor, rejectedMonitor);
                    Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(m, c, f));
                }
            }
            finally { framebuffer.Resized -= rejectCommit; }
            Assert.That(rejectedNormal == null && rejectedInset == null && rejectedMonitor == null, Is.True);
            Assert.That(framebuffer.NormalColor, Is.SameAs(oldNormal)); Assert.That(output.targetTexture, Is.SameAs(oldNormal));
            Assert.That(composite.SourceTexture(0), Is.SameAs(oldSource)); Assert.That(inset.targetTexture, Is.SameAs(oldSource));
            Assert.That(monitor.SourceTexture(0), Is.SameAs(oldMonitor)); Assert.That(monitor.Cameras[0].targetTexture, Is.SameAs(oldMonitor));
            Assert.That(context.MonitorTextures[0], Is.SameAs(oldPublished)); Assert.That(context.SavedMainCameraTexture, Is.SameAs(oldSaved));
            Assert.That(composite.CapturedMain, Is.SameAs(oldCapture)); Assert.That(composite.Accumulation, Is.SameAs(oldAccumulation));
            Assert.That(consumer, Is.SameAs(oldPublished)); Assert.That(swaps.Count, Is.EqualTo(4));
            Assert.That(framebuffer.NormalStamp, Is.EqualTo(normalStamp)); Assert.That(composite.CaptureStamp, Is.EqualTo(captureStamp));
            Assert.That(monitor.SavedMainStamp, Is.EqualTo(savedStamp)); Assert.That(framebuffer.Quality, Is.SameAs(quality));
            Assert.That(framebuffer.ResourceGeneration, Is.EqualTo(1)); Assert.That(monitor.ResourceGeneration, Is.EqualTo(1));
            Assert.That(composite.ResourceGeneration, Is.EqualTo(1));
            Assert.That(oldNormal.IsCreated() && oldSource.IsCreated() && oldMonitor.IsCreated() && oldPublished.IsCreated(), Is.True);
            using (var m = monitor.PrepareResize(new Vector2Int(257, 143), false, false))
            using (var c = composite.PrepareResize(new Vector2Int(257, 143)))
            using (var f = framebuffer.PrepareResize(nextQuality))
            {
                f.StageLogicalTarget(inset, oldSource, c.SourceTexture(0));
                f.StageLogicalTarget(monitor.Cameras[0], oldMonitor, m.SourceTexture(0));
                Assert.That(LiveRenderResizeTransaction.Apply(m, c, f), Is.True);
            }
            Assert.That(oldNormal == null && oldSource == null && oldMonitor == null && oldPublished == null && oldSaved == null, Is.True);
            Assert.That(oldCapture == null && oldAccumulation == null, Is.True);
            Assert.That(consumer, Is.SameAs(context.MonitorTextures[0]));
            Assert.That(framebuffer.TryGetSource(inset, out var binding), Is.True);
            Assert.That(binding.LogicalTarget, Is.SameAs(composite.SourceTexture(0)));
            framebuffer.Dispose();
            Assert.That(inset.targetTexture, Is.SameAs(composite.SourceTexture(0)), "Framebuffer must not resurrect a retired producer target.");
            Assert.That(monitor.Cameras[0].targetTexture, Is.SameAs(monitor.SourceTexture(0)));
        }
    }

    [Test]
    public void MonitorConsumerFailureReversesOnlyAttemptedNotificationsAndPreservesForeignCamera()
    {
        LiveMonitorGpuFixture.RequireGpu();
        var control = Control(); var context = new LiveMonitorSourceContext();
        using (var monitor = new LiveMonitorSession(control, context, new Vector2Int(128, 72), false, true, "", MonitorSettings()))
        {
            var oldPublished = context.MonitorTextures[0]; var oldSource = monitor.SourceTexture(0);
            var foreign = Own(LiveNativeFrameBufferTestData.Target(19, 23));
            var swaps = new List<(Texture before, Texture after)>();
            context.ReplaceTexture = (before, after) =>
            {
                swaps.Add((before, after));
                if (ReferenceEquals(before, oldPublished))
                {
                    monitor.Cameras[0].targetTexture = foreign;
                    throw new InvalidOperationException("consumer changed unrelated camera ownership");
                }
            };
            try
            {
                Assert.Throws<InvalidOperationException>(() => monitor.Resize(new Vector2Int(257, 143), false, true));
                Assert.That(monitor.Cameras[0].targetTexture, Is.SameAs(foreign));
                Assert.That(monitor.SourceTexture(0), Is.SameAs(oldSource));
                Assert.That(context.MonitorTextures[0], Is.SameAs(oldPublished));
                Assert.That(swaps.Count, Is.EqualTo(2));
                Assert.That(swaps[1].after, Is.SameAs(oldPublished));
                Assert.That(oldPublished.IsCreated() && oldSource.IsCreated(), Is.True);
            }
            finally { context.ReplaceTexture = null; }
        }
    }
}
