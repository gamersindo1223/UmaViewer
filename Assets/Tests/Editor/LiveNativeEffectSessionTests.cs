using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveNativeEffectSessionTests
{
    [Test]
    public void ClearEdgesRetriggerOnceStopPreservesTailAndDuplicateTicksNeverAdvance()
    {
        using (var fixture = new Fixture())
        {
            var first = Key(60, LiveNativeEffectFlags.Play | LiveNativeEffectFlags.Clear | LiveNativeEffectFlags.Loop);
            fixture.Frame(1, first, 1, .05f, 1);
            var state = fixture.State(); Assert.That(state.Plays, Is.EqualTo(1)); Assert.That(state.Clears, Is.EqualTo(1));
            fixture.Frame(1, first, 1, .05f, 1);
            Assert.That(fixture.State().Advances, Is.EqualTo(state.Advances));
            fixture.Frame(2, first, 1.1f, .05f, 1);
            Assert.That(fixture.State().Plays, Is.EqualTo(1), "Hold of Clear flag is not a repeated burst.");
            var next = Key(120, LiveNativeEffectFlags.Play | LiveNativeEffectFlags.Clear | LiveNativeEffectFlags.Loop);
            fixture.Frame(3, next, 2, 0, 1);
            Assert.That(fixture.State().Plays, Is.EqualTo(2)); Assert.That(fixture.State().Clears, Is.EqualTo(2));
            var particle = fixture.State().Root.GetComponentInChildren<ParticleSystem>(); particle.Emit(3);
            fixture.Frame(4, Key(121, 0), 2.02f, 0, 1);
            Assert.That(fixture.State().Playing, Is.False); Assert.That(fixture.State().Root.activeSelf, Is.True);
            Assert.That(particle.particleCount, Is.EqualTo(3), "Failing-before: StopEmitting tail was hidden/cleared by legacy SetActive(false).");
            fixture.Frame(5, Key(122, LiveNativeEffectFlags.Clear), 2.04f, 0, 1);
            Assert.That(particle.particleCount, Is.Zero);
        }
    }
    [Test]
    public void ParticleRateIsSavedPrefabTimesTimelineButAnimatorClockDoesNotScaleAndScrubIsNotRestart()
    {
        using (var fixture = new Fixture())
        {
            var key = Key(60, LiveNativeEffectFlags.Play | LiveNativeEffectFlags.Loop | LiveNativeEffectFlags.Simulate);
            fixture.Frame(1, key, 1.5f, .1f, .5f);
            var state = fixture.State();
            Assert.That(state.ParticleTime, Is.EqualTo(.3f).Within(.00001));
            Assert.That(state.AnimatorTime, Is.EqualTo(.35f).Within(.00001));
            var ps = state.Root.GetComponentInChildren<ParticleSystem>();
            Assert.That(ps.main.simulationSpeed, Is.EqualTo(1.5f), "authored speed3 * timeline0.5");
            fixture.Frame(2, key, 9, 0, .5f, scrub: true);
            Assert.That(fixture.State().Plays, Is.EqualTo(1)); Assert.That(fixture.State().ParticleTime, Is.EqualTo(state.ParticleTime));
            Assert.That(fixture.State().AnimatorTime, Is.EqualTo(state.AnimatorTime));
            fixture.Frame(3, key, 9, 0, .5f, paused: true);
            Assert.That(fixture.State().Advances, Is.EqualTo(state.Advances));
            fixture.Frame(4, key, 1.5f, 0, .5f, epoch: 1);
            Assert.That(fixture.State().Plays, Is.EqualTo(1)); Assert.That(fixture.State().ParticleTime, Is.EqualTo(.25f));
        }
    }
    [Test]
    public void ExplicitMaterialsNullSlotsGradientColorsAndNativeLayersNeverMutateSourcePrefab()
    {
        using (var fixture = new Fixture())
        {
            var original = fixture.Template.GetComponentInChildren<ParticleSystem>();
            var sourceRenderer = original.GetComponent<ParticleSystemRenderer>();
            var before = sourceRenderer.sharedMaterial; int sourceLayer = fixture.Template.layer;
            var key = Key(1, LiveNativeEffectFlags.Play | LiveNativeEffectFlags.Transparent | LiveNativeEffectFlags.ColorPowerRgb);
            key.color = new Color(.2f, .4f, .6f, .3f); key.colorPower = 2;
            fixture.Frame(1, key, 1, 0, 1);
            var state = fixture.State(); var ps = state.Root.GetComponentInChildren<ParticleSystem>(); var renderer = ps.GetComponent<ParticleSystemRenderer>();
            Assert.That(renderer.sharedMaterial, Is.Not.SameAs(before)); Assert.That(sourceRenderer.sharedMaterial, Is.SameAs(before));
            Assert.That(ps.main.startColor.mode, Is.EqualTo(ParticleSystemGradientMode.RandomColor), "Native tint does not overwrite gradients.");
            Assert.That(renderer.sharedMaterials.Length, Is.EqualTo(2)); Assert.That(renderer.sharedMaterials[1], Is.Null);
            var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block);
            Assert.That(block.GetColor("_Color"), Is.EqualTo(new Color(.4f, .8f, 1.2f, .3f)));
            Assert.That(state.Root.layer, Is.EqualTo(fixture.Layers.ResolveGraphicLayer(8))); Assert.That(state.Root.layer, Is.Not.EqualTo(29));
            Assert.That(fixture.Template.layer, Is.EqualTo(sourceLayer));
            Assert.That(fixture.Session.TransparentCameraRequired, Is.True);
            Assert.That(fixture.Session.ExcludeColorCorrectionRequired, Is.False);
        }
    }
    [Test]
    public void MultipleGroupsUseIndependentStateAndTeardownReleasesOnlyOwnedObjects()
    {
        using (var fixture = new Fixture(2))
        {
            var key = Key(10, LiveNativeEffectFlags.Play);
            fixture.Frame(1, key, 2, 0, 1);
            Assert.That(fixture.Session.InstanceCount, Is.EqualTo(2));
            Assert.That(fixture.Session.TryGetState(1, out var other), Is.True); Assert.That(other.Playing, Is.False);
            var root = fixture.State().Root; fixture.Controller.Clear();
            Assert.That(fixture.Session.IsDisposed, Is.True); Assert.That(root == null, Is.True);
            Assert.That(fixture.Template != null, Is.True); Assert.That(fixture.Resources.Disposed, Is.True);
            fixture.Controller.Clear();
        }
    }
    static LiveTimelineKeyEffectData Key(int frame, int flags) => new LiveTimelineKeyEffectData
    { frame = frame, attribute = (LiveTimelineKeyAttribute)flags, owner = LiveCharaPosition.World,
        offsetScale = Vector3.one, color = Color.white, colorPower = 1, ParticleParamArray = Array.Empty<ParticleParam>() };

    sealed class FakeResources : ILiveNativeEffectResources
    {
        public bool Disposed;
        public LiveNativeEffectResources.Prefab Prefab;
        public LiveNativeEffectResources.Prefab Acquire(LiveNativeEffectPlan.Entry entry) => Prefab;
        public void Dispose() => Disposed = true;
    }
    sealed class Fixture : IDisposable
    {
        readonly GameObject owner;
        readonly Material material;
        readonly LiveCameraPostRegistry cameras;
        readonly LiveNativeFrameBuffer buffer;
        readonly List<LiveTimelineEffectData> groups = new List<LiveTimelineEffectData>();
        public readonly LiveEffectController Controller = new LiveEffectController();
        public readonly LiveNativeEffectSession Session;
        public readonly GameObject Template;
        public readonly FakeResources Resources = new FakeResources();
        public readonly LiveNativeModelLayerMap Layers;
        public Fixture(int count = 1)
        {
            owner = new GameObject("native EFFECT test owner"); Template = new GameObject("native synthetic prefab");
            var child = new GameObject("controller"); child.transform.SetParent(Template.transform, false);
            var ps = child.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.playOnAwake = false; main.simulationSpeed = 3; main.startLifetime = 10; main.loop = true;
            var gradient = new Gradient(); gradient.SetKeys(new[] { new GradientColorKey(Color.red, 0), new GradientColorKey(Color.blue, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
            var color = new ParticleSystem.MinMaxGradient(gradient) { mode = ParticleSystemGradientMode.RandomColor }; main.startColor = color;
            var emission = ps.emission; emission.enabled = false;
            var shaderLibrary = new LiveNativeEffectShaderLibrary(); var family = shaderLibrary.Family("Cygames/Effect/Transparent/Transparent");
            material = new Material(shaderLibrary.Resolve(family.NativeName, family.NativePathId));
            var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterials = new[] { material, null };
            var index = new LiveResourceIndex(new[] { "3d/effect/live/pfb_identical" }); var location = index.Resolve("3d/effect/live/pfb_identical").Location;
            Resources.Prefab = LiveNativeEffectResources.Prefab.FromExplicitBindings(Template, location, 847, new[]
            { new LiveNativeEffectResources.RendererSource(new[] { 0 }, new[] { "controller" }, typeof(ParticleSystemRenderer), 0,
                new[] { new LiveNativeEffectResources.MaterialSlot(material, family.NativeName, family.NativePathId, location), null }, 911) });
            for (int i = 0; i < count; i++) groups.Add(new LiveTimelineEffectData { name = "identical", _folder = "", keys = new LiveTimelineKeyEffectDataList() });
            var plan = LiveNativeEffectPlan.Build(new object(), groups, index, Array.Empty<int>(), TimelinePlayerMode.Default, true);
            Layers = new LiveNativeModelLayerMap(Enumerable.Range(0, 25).ToArray(), new[] { 1, 15, 16 });
            cameras = new LiveCameraPostRegistry(owner, default);
            buffer = new LiveNativeFrameBuffer(LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)), LiveNativeFrameBufferTestData.Settings());
            var attachments = new LiveNativeEffectAttachments(Array.Empty<LiveActiveOutfitOwner>(), null, () => owner.transform,
                (int hash, string name, out LiveNativeEffectAttachment value) => { value = default; return false; });
            Session = new LiveNativeEffectSession(plan, owner.transform, Resources, attachments, shaderLibrary, Layers, cameras, buffer);
            Controller.BindNative(Session);
        }
        public void Frame(long tick, LiveTimelineKeyEffectData key, float time, float delta, float rate, bool paused = false, bool scrub = false, int epoch = 0)
        {
            Controller.BeginNativeFrame(new LiveNativeEffectClock(tick, epoch, time, delta, rate, paused, scrub));
            Controller.DriveNative(0, groups[0], key, null, time * 60, 0);
            Controller.ApplyNativeScale(0, groups[0], key); Controller.EndNativeFrame();
        }
        public LiveNativeEffectState State() { Assert.That(Session.TryGetState(0, out var state), Is.True); return state; }
        public void Dispose()
        {
            Controller.Clear(); Session?.Dispose(); buffer?.Dispose(); cameras?.Dispose();
            Object.DestroyImmediate(Template); Object.DestroyImmediate(material); Object.DestroyImmediate(owner);
        }
    }
}
