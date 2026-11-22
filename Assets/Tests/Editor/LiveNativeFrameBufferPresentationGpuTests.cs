using System;
using System.Collections;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using P = Gallop.Live.LiveNativeFrameBufferPresentation;

public sealed class LiveNativeFrameBufferPresentationGpuTests
{
    [UnityTest]
    public IEnumerator ExplicitNativeCaptureRendersSourcesThenUiWithFreshStampsAndKeepsMainTarget()
    {
        LiveNativeFrameBufferGpuTests.RequireGpu();
        using (var f = new LiveNativeFrameBufferPipelineFixture())
        {
            yield return null;
            f.Owner.BindPresentation((q, size) => P.Evaluate(q, size, P.DisplayMode.Landscape,
                new P.UiFrame(new Vector2(size.x, size.y), false, 0, false, 0)));
            var capture = new LiveNativeFrameBufferCapture(f.Owner, f.Registry);
            var original = f.Main.targetTexture; float aspect = f.Main.aspect; int readbacks = 0;
            var request = new LiveNativeFrameBufferCapture.Request(new[] { f.Main }, f.Ui, f.Output, 77, 231,
                () => { readbacks++; Assert.That(f.Main.targetTexture, Is.SameAs(original)); });
            var result = capture.Capture(request);
            Assert.That(readbacks, Is.EqualTo(2)); Assert.That(result.RetainedNormal.Frame, Is.EqualTo(77)); Assert.That(result.IsRetainedCaptureFrame, Is.False);
            Assert.That(f.Main.targetTexture, Is.SameAs(original)); Assert.That(f.Main.aspect, Is.EqualTo(aspect));
            var image = LiveNativeFrameBufferGpuTests.Read(f.Output);
            Assert.That(LiveModelSourceShaderGpuFixture.MaxDifference(image, Solid(image.Length, image[0])), Is.GreaterThan(.005f), "real asymmetric presented geometry required");
            using (f.Owner.RedirectMain(f.Capture))
            {
                var retained = f.Owner.NormalStamp;
                var second = capture.Capture(new LiveNativeFrameBufferCapture.Request(new[] { f.Main }, f.Ui, f.Output, 78, 234, () => { }));
                Assert.That(second.RetainedNormal.Sequence, Is.EqualTo(retained.Sequence)); Assert.That(second.IsRetainedCaptureFrame, Is.True);
            }
            Assert.Throws<ArgumentException>(() => capture.Capture(new LiveNativeFrameBufferCapture.Request(new[] { f.Main, f.Main }, f.Ui, f.Output, 79, 237, () => { })));
        }
    }
    [Test]
    public void EvaluatedPortraitAndFixedWidthPassesPreservePaddedViewportAndBlackBandClipping()
    {
        LiveNativeFrameBufferGpuTests.RequireGpu();
        var feature = ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>();
        var input = LiveNativeFrameBufferGpuTests.Pattern(71, 89); var source = LiveNativeFrameBufferGpuTests.Target(71, 89); var output = LiveNativeFrameBufferGpuTests.Target(93, 77);
        try
        {
            Graphics.Blit(input, source);
            var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(71, 89)); var rect = new RectInt(13, 9, 41, 63); var viewport = new Rect(11, 7, 61, 53);
            var ui = new P.UiFrame(new Vector2(71, 47), true, 89, true, .83f);
            var evaluation = P.EvaluateDirection(q, new Vector2Int(41, 63), LiveNativeFrameBuffer.DrawDirection.Portrait, ui, false);
            using (var cmd = new CommandBuffer())
            {
                LiveNativeFrameBufferGpuTests.Clear(output);
                feature.RecordCopy(cmd, source, rect, output, viewport, evaluation.Parameters); Graphics.ExecuteCommandBuffer(cmd); cmd.Clear();
                var first = LiveNativeFrameBufferGpuTests.Read(output);
                Assert.That(first[0].r, Is.EqualTo(.09f).Within(.004f), "destination padding untouched");
                var fixedWidth = P.EvaluateDirection(q, new Vector2Int(41, 63), LiveNativeFrameBuffer.DrawDirection.VerticalFixWidth, ui, false, 1.7f);
                LiveNativeFrameBufferGpuTests.Clear(output);
                feature.RecordCopy(cmd, source, rect, output, viewport, fixedWidth.Parameters); Graphics.ExecuteCommandBuffer(cmd);
                var second = LiveNativeFrameBufferGpuTests.Read(output);
                Assert.That(LiveModelSourceShaderGpuFixture.MaxDifference(first, second), Is.GreaterThan(.01f));
                bool sawBlack = false, sawColor = false;
                for (int y = 9; y < 58; y++) for (int x = 13; x < 69; x++)
                { var c = second[y * output.width + x]; sawBlack |= c.r < .003f && c.g < .003f; sawColor |= c.r > .05f && c.g > .05f; }
                Assert.That(sawBlack && sawColor, Is.True, "fixed-width native branch must both shade and clip, not merely equal-clear");
            }
        }
        finally { feature.Dispose(); Object.DestroyImmediate(feature); Object.DestroyImmediate(input); Object.DestroyImmediate(source); Object.DestroyImmediate(output); }
    }
    static Color[] Solid(int count, Color color) { var values = new Color[count]; for (int i = 0; i < count; i++) values[i] = color; return values; }
}
