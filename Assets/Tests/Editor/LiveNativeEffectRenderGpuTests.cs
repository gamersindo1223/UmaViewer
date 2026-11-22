using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

public sealed class LiveNativeEffectRenderGpuTests
{
    [UnityTest]
    public IEnumerator ActualOpaqueCopyUsesSameCameraFrameAndNeverAddsPostDofOverlay()
    {
        using (var fixture = new LiveNativeFrameBufferPipelineFixture())
        {
            var feature = fixture.Own(UnityEngine.ScriptableObject.CreateInstance<LiveNativeEffectRenderFeature>());
            bool enabled = true;
            feature.Bind(fixture.Registry, fixture.Owner, camera => camera == fixture.Main
                ? new LiveNativeEffectRenderFeature.CameraContext(enabled, .25f) : null);
            // Fixture's renderer assets are private runtime clones; no saved asset is edited.
            var field = typeof(LiveNativeFrameBufferPipelineFixture).GetField("pipeline", BindingFlags.Instance | BindingFlags.NonPublic);
            var pipeline = (UniversalRenderPipelineAsset)field.GetValue(fixture);
            var list = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
            var renderer = (UniversalRendererData)((ScriptableRendererData[])list.GetValue(pipeline))[0];
            renderer.rendererFeatures.Add(feature); fixture.Rebuild();
            yield return null;
            fixture.Main.rect = new Rect(.07f, .11f, .81f, .73f);
            fixture.Owner.BeginFrame(17, 307); fixture.RenderMain();
            Assert.That(feature.TryGetOpaqueTexture(fixture.Main, out var opaque, out ulong frame), Is.True);
            Assert.That(frame, Is.EqualTo(17)); Assert.That(opaque.width, Is.EqualTo(16)); Assert.That(opaque.height, Is.EqualTo(13));
            var first = LiveNativeFrameBufferGpuTests.Read(opaque);
            Assert.That(first.Max(c => c.r) - first.Min(c => c.r), Is.GreaterThan(.01f), "Native grab must contain asymmetric rasterized scene, not a clear.");
            var source = LiveNativeFrameBufferGpuTests.Read(fixture.Owner.NormalColor);
            fixture.RenderUi();
            Assert.That(feature.TryGetOpaqueTexture(fixture.Ui, out _, out _), Is.False, "Final/UI role must never receive a guessed FX copy.");
            fixture.RenderMain();
            LiveNativeFrameBufferGpuTests.Compare(LiveNativeFrameBufferGpuTests.Read(opaque), first, .001f, "same frame repeat noise");
            LiveNativeFrameBufferGpuTests.Compare(LiveNativeFrameBufferGpuTests.Read(fixture.Owner.NormalColor), source, .001f, "copy must not alter native color/depth draw sequence");
            fixture.Actor.transform.position += new Vector3(.31f, -.13f, .07f);
            fixture.Owner.BeginFrame(18, 309); fixture.RenderMain();
            Assert.That(feature.TryGetOpaqueTexture(fixture.Main, out var changed, out frame), Is.True); Assert.That(frame, Is.EqualTo(18));
            Assert.That(LiveStageSourceShaderGpuFixture.MaxDifference(first, LiveNativeFrameBufferGpuTests.Read(changed)), Is.GreaterThan(.01f), "Grab must be current camera, not retained previous framebuffer.");
            enabled = false; fixture.Owner.BeginFrame(19); fixture.RenderMain();
            Assert.That(feature.TryGetOpaqueTexture(fixture.Main, out _, out _), Is.False);
            enabled = true; fixture.Owner.BeginFrame(20); fixture.RenderMain();
            Assert.That(feature.TryGetOpaqueTexture(fixture.Main, out _, out _), Is.True);
            feature.Unbind(); Assert.That(feature.TryGetOpaqueTexture(fixture.Main, out _, out _), Is.False);
        }
    }
}
