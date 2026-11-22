using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;
using Feature = Gallop.RenderPipeline.LiveNativeCharacterRenderFeature;

// CPU/API contracts only. Real submission/first-match/depth behavior is covered in
// LiveNativeCharacterRenderGpuTests, not asserted from source text or counters.
public sealed class LiveNativeCharacterRenderTests
{
    readonly List<Object> owned = new List<Object>();
    readonly List<IDisposable> leases = new List<IDisposable>();
    T Own<T>(T value) where T : Object { owned.Add(value); return value; }
    Camera Camera() => Own(new GameObject("Native scheduler CPU camera", typeof(Camera))).GetComponent<Camera>();
    LiveCameraPostRegistry Registry()
    {
        var registry = new LiveCameraPostRegistry(Own(new GameObject("Native scheduler CPU owner")), default);
        leases.Add(registry); return registry;
    }
    [TearDown]
    public void TearDown()
    {
        for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose();
        for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
        leases.Clear(); owned.Clear();
    }

    [TestCase(typeof(LiveNativeReflectionRenderFeature))]
    [TestCase(typeof(LiveNativeCharacterRenderFeature))]
    [Order(-100)]
    public void RuntimeFeatureCreationDoesNotRequireShaderTagWarmup(Type type)
    {
        // A fresh-domain run must enter through CreateInstance before any draw/settings helper.
        // Static tag construction used to poison both creation AND Dispose/OnDestroy here.
        var feature = Own((ScriptableRendererFeature)ScriptableObject.CreateInstance(type));
        Assert.That(feature, Is.Not.Null);
        feature.Create();
        feature.Dispose();
        feature.Create();
        feature.Dispose();
        Object.DestroyImmediate(feature);
        Assert.That(feature == null, Is.True);
    }

    [Test]
    public void MatchingOctoberGroupsAreAlternativesNotUnconditionalPassOverlays()
    {
        Assert.That(Feature.NativeOpaqueEvent, Is.EqualTo(250));
        Assert.That(Feature.NativeTransparentEvent, Is.EqualTo(450));
        Assert.That(Feature.NativeBoldOutlineEvent, Is.EqualTo(250));
        Assert.That(Feature.NativeDefaultRenderingLayerMask, Is.EqualTo(1u));
        CollectionAssert.AreEqual(new[] { "SRPDefaultUnlit" }, Feature.DefaultLightModes);
        CollectionAssert.AreEqual(new[] { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" }, Feature.ForwardLightModes);
        CollectionAssert.AreEqual(new[] { "BoldOutline" }, Feature.BoldOutlineLightModes);
        foreach (string unrelated in new[] { "SimpleMirrorCaster", "Projector", "BlendProjector", "MulProjector", "AddProjector", "ShadowCaster", "SHADOWCASTER", "BoldOutline" })
            CollectionAssert.DoesNotContain(Feature.ForwardLightModes, unrelated);
    }

    [TestCase(true, 0u)]
    [TestCase(true, 1u)]
    [TestCase(false, 0x80000000u)]
    [TestCase(false, 0xffffffffu)]
    public void NativeFilterKeepsCameraRenderingMaskSeparateFromUnityLayers(bool opaque, uint mask)
    {
        var filter = Feature.NativeFilter(opaque, mask);
        Assert.That(filter.renderingLayerMask, Is.EqualTo(mask));
        Assert.That(filter.layerMask, Is.EqualTo(-1));
        Assert.That(filter.renderQueueRange, Is.EqualTo(opaque ? RenderQueueRange.opaque : RenderQueueRange.transparent));
        Assert.That(filter.excludeMotionVectorObjects, Is.False);
        var state = new RenderStateBlock(RenderStateMask.Nothing);
        Assert.That(state.mask, Is.EqualTo(RenderStateMask.Nothing));
    }

    [TestCase(Feature.DrawGroup.Default)]
    [TestCase(Feature.DrawGroup.Forward)]
    [TestCase(Feature.DrawGroup.BoldOutline)]
    public void DrawingSettingsPreserveThisCameraLightingBatchingAndOrderedFirstMatch(Feature.DrawGroup group)
    {
        var camera = Camera();
        var data = new RenderingData
        {
            cameraData = new CameraData { camera = camera },
            perObjectData = PerObjectData.LightData | PerObjectData.LightIndices | PerObjectData.LightProbe | PerObjectData.ReflectionProbes,
            lightData = new LightData { mainLightIndex = 3 },
            supportsDynamicBatching = true
        };
        var draw = Feature.NativeDrawingSettings(group, ref data, SortingCriteria.CommonTransparent);
        var modes = group == Feature.DrawGroup.Default ? Feature.DefaultLightModes : group == Feature.DrawGroup.Forward ? Feature.ForwardLightModes : Feature.BoldOutlineLightModes;
        for (int i = 0; i < modes.Count; i++) Assert.That(draw.GetShaderPassName(i), Is.EqualTo(new ShaderTagId(modes[i])));
        Assert.That(draw.perObjectData, Is.EqualTo(data.perObjectData));
        Assert.That(draw.mainLightIndex, Is.EqualTo(3));
        Assert.That(draw.enableDynamicBatching, Is.True);
        Assert.That(draw.enableInstancing, Is.True);
        Assert.That(draw.overrideMaterial, Is.Null);
        Assert.That(draw.overrideShader, Is.Null);
        Assert.That(draw.sortingSettings.criteria, Is.EqualTo(SortingCriteria.CommonTransparent));
        Assert.Throws<ArgumentOutOfRangeException>(() => Feature.NativeDrawingSettings((Feature.DrawGroup)99, ref data, SortingCriteria.None));
    }

    [TestCase(LivePostCameraRole.Main, true)]
    [TestCase(LivePostCameraRole.Inset, true)]
    [TestCase(LivePostCameraRole.Monitor, true)]
    [TestCase(LivePostCameraRole.Mirror, true)]
    [TestCase(LivePostCameraRole.FinalOutput, false)]
    [TestCase(LivePostCameraRole.Other, false)]
    public void BindingUsesSuppliedRegistryIdentityAndNotCameraNamesOrSceneGlobals(LivePostCameraRole role, bool allowed)
    {
        var registry = Registry(); var camera = Camera(); var foreign = Camera();
        camera.name = foreign.name = "Main Camera";
        registry.Bind(camera, role, role == LivePostCameraRole.Inset ? 0 : -1);
        var feature = Own(ScriptableObject.CreateInstance<Feature>());
        int calls = 0;
        var value = new Feature.CameraContext(4);
        feature.Bind(registry, candidate => { calls++; Assert.That(candidate, Is.SameAs(camera)); return value; });
        Assert.That(feature.TryGetContext(foreign, out _), Is.False); Assert.That(calls, Is.Zero);
        Assert.That(feature.TryGetContext(camera, out var found), Is.EqualTo(allowed));
        Assert.That(calls, Is.EqualTo(allowed ? 1 : 0));
        if (allowed) Assert.That(found, Is.SameAs(value));
    }

    [Test]
    public void SessionBindingSurvivesFeatureCreateDisposeAndOnlyUnbindOrRegistryReleaseEndsIt()
    {
        var registry = Registry(); var camera = Camera(); registry.Bind(camera, LivePostCameraRole.Main);
        var feature = Own(ScriptableObject.CreateInstance<Feature>());
        var value = new Feature.CameraContext(Feature.NativeDefaultRenderingLayerMask);
        feature.Bind(registry, _ => value);
        feature.Create(); feature.Dispose(); feature.Create();
        Assert.That(feature.Registry, Is.SameAs(registry));
        Assert.That(feature.TryGetContext(camera, out var stillBound), Is.True); Assert.That(stillBound, Is.SameAs(value));
        feature.Unbind(); Assert.That(feature.TryGetContext(camera, out _), Is.False);
        feature.Bind(registry, _ => value); registry.Dispose();
        Assert.That(feature.TryGetContext(camera, out _), Is.False);
        Assert.Throws<ObjectDisposedException>(() => feature.Bind(registry, _ => value));
    }

    [TestCase(false, false, false, true)]
    [TestCase(true, false, false, false)]
    [TestCase(false, true, false, false)]
    [TestCase(false, false, true, false)]
    public void NativeCameraSkipUiAndSimpleMirrorGatesDoNotSilentlyBecomeOrdinaryDraws(bool skip, bool ui, bool mirror, bool ordinary)
    {
        var context = new Feature.CameraContext(1, skip, ui, mirror);
        Assert.That(context.DrawOrdinary, Is.EqualTo(ordinary));
        Assert.That(context.BoldOutline, Is.Null, "A material pass never auto-enables the native callback.");
        var prepare = new Action<Camera>(_ => { });
        var bold = new Feature.BoldOutlineContext(prepare);
        var explicitContext = new Feature.CameraContext(1, skip, ui, mirror, bold);
        Assert.That(explicitContext.DrawOrdinary, Is.EqualTo(ordinary));
        Assert.That(explicitContext.BoldOutline.Prepare, Is.SameAs(prepare));
        Assert.Throws<ArgumentNullException>(() => new Feature.BoldOutlineContext(null));
    }

    [Test]
    public void NullContextIsExplicitlyUnscheduledAndInvalidBindingsFailBeforeMutation()
    {
        var feature = Own(ScriptableObject.CreateInstance<Feature>());
        var registry = Registry(); var camera = Camera(); registry.Bind(camera, LivePostCameraRole.Main);
        Assert.Throws<ArgumentNullException>(() => feature.Bind(null, _ => null));
        Assert.Throws<ArgumentNullException>(() => feature.Bind(registry, null));
        feature.Bind(registry, _ => null); Assert.That(feature.TryGetContext(camera, out _), Is.False);
        Assert.Throws<NotSupportedException>(() => Feature.ValidateRenderer(null));
    }
}
