using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.Live.ShaderParam;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveStageRuntimeExtensionTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<IDisposable> leases = new List<IDisposable>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    T Lease<T>(T value) where T : IDisposable { leases.Add(value); return value; }
    Material Material()
    {
        var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveStageRuntimeProperties"); Assert.That(shader, Is.Not.Null);
        return Own(new Material(shader));
    }
    GameObject Root(string name, bool inactive = false)
    { var value = Own(new GameObject(name)); if (inactive) value.SetActive(false); return value; }
    Renderer Renderer(GameObject root, Material material)
    { var value = root.AddComponent<MeshRenderer>(); value.sharedMaterial = material; return value; }
    [TearDown]
    public void Cleanup()
    {
        for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose(); leases.Clear();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
    }
    [Test]
    public void AmbientRequiresAuthoredParameterWritesRgbaPowerAndRestoresSharedOwner()
    {
        var root = Root("stage", true); var controller = root.AddComponent<ShaderParamController>();
        var authored = new ShaderParamVector4 { Name = "_AmbientColor", Param = new Vector4(.1f, .2f, .3f, .4f) };
        var original = new[] { authored }; controller.m_ShaderParamVector = original;
        var material = Material(); var renderer = Renderer(root, material);
        var primary = Lease(RendererMaterialLease.Acquire(renderer, 0));
        var ambient = Lease(new LiveStageRuntimeAmbient(controller, new[] { renderer }));
        controller.StartParameters();
        var info = new BgColor1UpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash("BgBL"), color = new Color(.4f, .8f, .2f, .3f), colorPower = 2 };
        Assert.That(ambient.Apply(ref info), Is.True); ambient.Publish(12);
        Assert.That(Shader.GetGlobalVector("_LocalTimer"), Is.EqualTo(Vector4.zero), "Stage stores Param; generic Update owns global publication.");
        controller.UpdateParameters();
        Assert.That(primary.Material.GetVector("_AmbientColor"), Is.EqualTo(new Vector4(.8f, 1.6f, .4f, .6f)));
        Assert.That(Shader.GetGlobalVector("_LocalTimer"), Is.EqualTo(new Vector4(.6f, 12, 24, 36)));
        ambient.Dispose(); Assert.That(controller.m_ShaderParamVector, Is.SameAs(original));
        Assert.That(authored.Param, Is.EqualTo(new Vector4(.1f, .2f, .3f, .4f)));
        Assert.That(renderer.sharedMaterial, Is.SameAs(primary.Material)); Assert.That(material.GetVector("_AmbientColor"), Is.EqualTo(Vector4.one));
    }
    [Test]
    public void AmbientDoesNotOverwriteForeignGlobalsOrMaterialOnRelease()
    {
        var beforeAmbient = Shader.GetGlobalVector("_AmbientColor");
        var beforeTimer = Shader.GetGlobalVector("_LocalTimer");
        var root = Root("foreign ambient", true); var controller = root.AddComponent<ShaderParamController>();
        var authored = new ShaderParamVector4 { Name = "_AmbientColor", Param = Vector4.one };
        controller.m_ShaderParamVector = new[] { authored };
        var material = Material(); var renderer = Renderer(root, material);
        var primary = Lease(RendererMaterialLease.Acquire(renderer, 0));
        var ambient = Lease(new LiveStageRuntimeAmbient(controller, new[] { renderer }));
        var foreign = new Vector4(3, 5, 7, 11);
        try
        {
            controller.StartParameters();
            var info = new BgColor1UpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash("BgBL"), color = Color.red, colorPower = 2 };
            ambient.Apply(ref info); ambient.Publish(12); controller.UpdateParameters();
            Shader.SetGlobalVector("_AmbientColor", foreign); Shader.SetGlobalVector("_LocalTimer", foreign);
            primary.Material.SetVector("_AmbientColor", foreign);
            ambient.Publish(12); controller.UpdateParameters();
            Assert.That(Shader.GetGlobalVector("_AmbientColor"), Is.EqualTo(foreign), "Unchanged authored values must not overwrite a later publisher.");
            ambient.Dispose();
            Assert.That(Shader.GetGlobalVector("_AmbientColor"), Is.EqualTo(foreign));
            Assert.That(Shader.GetGlobalVector("_LocalTimer"), Is.EqualTo(foreign));
            Assert.That(primary.Material.GetVector("_AmbientColor"), Is.EqualTo(foreign));
        }
        finally
        {
            ambient.Dispose();
            Shader.SetGlobalVector("_AmbientColor", beforeAmbient); Shader.SetGlobalVector("_LocalTimer", beforeTimer);
        }
    }

    [Test]
    public void NoAuthoredAmbientDoesNotInventWhiteOrWriteRendererColor()
    {
        var root = Root("stage", true); var controller = root.AddComponent<ShaderParamController>(); controller.m_ShaderParamVector = Array.Empty<ShaderParamVector4>();
        var material = Material(); var renderer = Renderer(root, material);
        var ambient = Lease(new LiveStageRuntimeAmbient(controller, new[] { renderer }));
        var info = new BgColor1UpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash("BgBL"), color = Color.red, colorPower = 4 };
        Assert.That(ambient.HasAuthoredAmbient, Is.False); Assert.That(ambient.Apply(ref info), Is.False);
        Assert.That(renderer.sharedMaterial.GetVector("_AmbientColor"), Is.EqualTo(Vector4.one));
    }
    [Test]
    public void SelectionUsesNativeRandomDirectFallbackRulesWithoutCompaction()
    {
        var type = typeof(StageController).Assembly.GetType("Gallop.Live.LiveStageRuntimeSource", true);
        var method = type.GetMethod("ResolveSelectionIndex", BindingFlags.Static | BindingFlags.NonPublic);
        int draws = 0; Func<int, int, int> random = (min, max) => { Assert.That(min, Is.Zero); Assert.That(max, Is.EqualTo(4)); draws++; return 3; };
        int Select(int mode, int selected) => (int)method.Invoke(null, new object[] { mode, selected, 4, random });
        Assert.That(Select(0, 2), Is.EqualTo(3)); Assert.That(draws, Is.EqualTo(1));
        Assert.That(Select(1, 2), Is.EqualTo(2)); Assert.That(Select(1, -1), Is.Zero); Assert.That(Select(1, 4), Is.Zero);
        Assert.That(Select(7, 2), Is.Zero); Assert.That(draws, Is.EqualTo(1));
    }
    [Test]
    public void SpotlightSamplesAuthoredActorOrdinalCharacterOffsetAndTargetCamera()
    {
        var camera = Root("explicit camera").transform;
        var keys = new LiveTimelineKeySpotlight3dDataList();
        keys.Add(new LiveTimelineKeySpotlight3dData { frame = 0, isActive = true, color = Color.red, colorPower = 2,
            position = new Vector3(1, 2, 3), characterPosition = new Vector3(4, 5, 6), localHeight = 1, targetCameraType = 1, targetCameraIndex = 7 });
        keys.Add(new LiveTimelineKeySpotlight3dData { frame = 60, isActive = false, color = Color.blue, colorPower = 4,
            position = new Vector3(3, 4, 5), characterPosition = new Vector3(8, 9, 10), localHeight = 3, interpolateType = LiveCameraInterpolateType.Linear });
        var group = new LiveTimelineSpotlight3dData { name = "unrelated label", _characterIndex = 4, _assetId = 2, keys = keys };
        Assert.That(LiveStageRuntimeSpotlights.TryEvaluate(group, 9, 30, TimelinePlayerMode.Default,
            (type, index) => { Assert.That(type, Is.EqualTo(1)); Assert.That(index, Is.EqualTo(7)); return camera; }, out var info), Is.True);
        Assert.That(info.timelineIndex, Is.EqualTo(9)); Assert.That((int)info.characterFlag, Is.EqualTo(1 << 4));
        Assert.That(info.position, Is.EqualTo(new Vector3(8, 10, 12))); Assert.That(info.localHeight, Is.EqualTo(2));
        Assert.That(info.colorPower, Is.EqualTo(3)); Assert.That(info.isActive, Is.True); Assert.That(info.TargetCameraTransform, Is.SameAs(camera));
    }
    [Test]
    public void SpotlightWritesRawColorAndPowerAndRotatesHeightBeforeWorldPosition()
    {
        var root = Root("spotlight"); var child = Root("authored renderer"); child.transform.SetParent(root.transform, false);
        var source = Material(); var renderer = Renderer(child, source);
        var billboard = root.AddComponent<BillboardController>();
        var spot = Lease(new LiveStageRuntimeSpotlights.Spotlight(root, null, _ => { }));
        var color = new Color(.2f, .4f, .6f, .8f);
        spot.Apply(new Spotlight3dUpdateInfo { isActive = true, color = color, colorPower = .25f,
            position = new Vector3(3, 4, 5), localHeight = 2, rotation = new Vector3(0, 0, 90), scale = new Vector3(1, 0, 2), IsEnabledBillboard = false });
        spot.Publish();
        Assert.That(renderer.enabled, Is.True); Assert.That(root.transform.position.x, Is.EqualTo(1).Within(1e-5));
        Assert.That(root.transform.position.y, Is.EqualTo(4).Within(1e-5)); Assert.That(root.transform.localScale, Is.EqualTo(new Vector3(1, 0, 2)));
        Assert.That(renderer.sharedMaterial.GetColor("_MulColor0"), Is.EqualTo(color)); Assert.That(renderer.sharedMaterial.GetFloat("_ColorPower"), Is.EqualTo(.25f));
        spot.Apply(new Spotlight3dUpdateInfo { isActive = false, color = Color.green, colorPower = 5 }); spot.Publish();
        Assert.That(renderer.enabled, Is.False); spot.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(source)); Assert.That(billboard.enabled, Is.True);
    }
    [Test]
    public void NativeParticleClassificationUsesMpbAndPreservesImportedMaterial()
    {
        var root = Root("stage", true); var stage = root.AddComponent<StageController>();
        var particle = Root("particle", true); particle.transform.SetParent(root.transform, false); particle.AddComponent<ParticleSystem>();
        var renderer = particle.GetComponent<ParticleSystemRenderer>(); var source = Material(); renderer.sharedMaterial = source;
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(StageController).GetMethod("RegisterNativeTransforms", flags).Invoke(stage, new object[] { new[] { particle.transform }, "" });
        var blocks = (System.Collections.IDictionary)typeof(StageController).GetField("_nativeParticleBlocks", flags).GetValue(stage);
        Assert.That(blocks.Contains(renderer), Is.True); Assert.That(renderer.sharedMaterial, Is.SameAs(source));
        typeof(StageController).GetMethod("RemoveNativeTransforms", flags).Invoke(stage, new object[] { new[] { particle.transform } });
        Assert.That(blocks.Count, Is.Zero);
    }
    sealed class Sink : ILiveStageRuntimeReflectionSink
    {
        public readonly List<GameObject> Roots = new List<GameObject>(); public int Mirror;
        public void AddRoot(GameObject instance, LiveResourceLocation source) { Roots.Add(instance); }
        public void RemoveRoot(GameObject instance) { Roots.Remove(instance); }
        public void ApplyEnvironmentMirror(ref EnvironmentMirrorUpdateInfo info) { Mirror++; }
        public void ApplyEnvironmentWater(ref EnvironmentWaterReflectionUpdateInfo info) { }
        public void ApplyEnvironmentFovShift(ref EnvironmentStageFovShiftUpdateInfo info) { }
    }
    [Test]
    public void ReflectionLateBindReplaysExactRootOrderAndDetachReleasesWithoutOwningSink()
    {
        var root = Root("stage", true); var stage = root.AddComponent<StageController>(); var a = Root("first"); var b = Root("second");
        var add = typeof(StageController).GetMethod("AddNativeReflectionRoot", BindingFlags.NonPublic | BindingFlags.Instance);
        add.Invoke(stage, new object[] { a, null }); add.Invoke(stage, new object[] { b, null });
        var sink = new Sink(); stage.BindNativeReflections(sink); CollectionAssert.AreEqual(new[] { a, b }, sink.Roots);
        var info = new EnvironmentMirrorUpdateInfo { isValid = true }; stage.ApplyEnvironmentMirror(ref info); Assert.That(sink.Mirror, Is.EqualTo(1));
        stage.DetachNativeReflections(sink); Assert.That(sink.Roots, Is.Empty); stage.DetachNativeReflections(sink);
    }
}
