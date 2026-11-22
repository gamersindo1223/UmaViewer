using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

public class LiveTextureRendererTimelineTests
{
    private static LiveTimelineTextureAnimationData Texture(params LiveTimelineKeyTextureAnimationData[] keys)
    {
        var source = new LiveTimelineTextureAnimationData { name = "native_material_label" };
        foreach (var key in keys) source.keys.Add(key);
        return source;
    }

    private static LiveTimelineRendererData RendererKeys(string name, params LiveTimelineKeyRendererData[] keys)
    {
        var source = new LiveTimelineRendererData { name = name };
        foreach (var key in keys) source.keys.Add(key);
        return source;
    }

    private static void Vector(Vector2 actual, float x, float y)
    {
        Assert.That(actual.x, Is.EqualTo(x).Within(0.000001f));
        Assert.That(actual.y, Is.EqualTo(y).Within(0.000001f));
    }

    // Managed test seam; production defaults to the existing native interpolation utility.
    private static float Linear(LiveTimelineKey a, LiveTimelineKeyWithInterpolate b, float frame)
    {
        return (frame - a.frame) / (b.frame - a.frame);
    }

    [Test]
    public void Schema_UsesNativeFieldNamesDefaultsAndIdentity()
    {
        const System.Reflection.BindingFlags own = System.Reflection.BindingFlags.Public
            | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly;
        Assert.That(typeof(LiveTimelineKeyTextureAnimationData).GetFields(own).Select(f => f.Name),
            Is.EquivalentTo(new[] { "textureName", "textureNameEmpty", "offset", "tiling", "scrollSpeed", "scrollInterval", "textureID" }));
        Assert.That(typeof(LiveTimelineKeyRendererData).GetFields(own).Select(f => f.Name), Is.EqualTo(new[] { "renderEnable" }));
        var expectedTypes = new[] { typeof(string), typeof(bool), typeof(Vector2), typeof(Vector2),
            typeof(Vector2), typeof(float), typeof(int) };
        Assert.That(typeof(LiveTimelineKeyTextureAnimationData).GetFields(own).Select(f => f.FieldType), Is.EqualTo(expectedTypes));
        Assert.That(typeof(LiveTimelineKeyRendererData).GetField("renderEnable").FieldType, Is.EqualTo(typeof(bool)));
        Assert.That(typeof(LiveTimelineKeyTextureAnimationData).BaseType, Is.EqualTo(typeof(LiveTimelineKeyWithInterpolate)));
        Assert.That(typeof(LiveTimelineKeyRendererData).BaseType, Is.EqualTo(typeof(LiveTimelineKeyWithInterpolate)));
        Assert.That(typeof(LiveTimelineTextureAnimationData).Namespace, Is.EqualTo("Gallop.Live.Cutt"));
        Assert.That(typeof(LiveTimelineRendererData).BaseType, Is.EqualTo(typeof(ILiveTimelineGroupDataWithName)));
        var key = new LiveTimelineKeyTextureAnimationData();
        Assert.That(key.textureName, Is.Empty);
        Assert.That(key.textureNameEmpty, Is.True);
        Vector(key.tiling, 1, 1);
        Assert.That(key.scrollInterval, Is.EqualTo(1));
        Assert.That(key.textureID, Is.EqualTo(-1));
        Assert.That(key.dataType, Is.EqualTo(LiveTimelineKeyDataType.TextureAnimation));
        Assert.That(new LiveTimelineKeyRendererData().renderEnable, Is.True);
        Assert.That(new LiveTimelineKeyRendererData().dataType, Is.EqualTo(LiveTimelineKeyDataType.Renderer));
        Assert.That(new LiveTimelineTextureAnimationData().name, Is.EqualTo("Texture Animation"));
        Assert.That(new LiveTimelineRendererData().name, Is.EqualTo("Renderer Object"));
    }

    [TestCase("", 2166136261u)]
    [TestCase("a", 84696446u)]
    [TestCase("foobar", 837857890u)]
    public void NativeHash_IsUtf8Fnv1NotFnv1aOrAnimator(string label, uint expected)
    {
        Assert.That(unchecked((uint)LiveTextureRendererEvaluator.NameHash(label)), Is.EqualTo(expected));
    }

    [Test]
    public void Texture_InterpolatesOnlyScrollAndPreservesCurrentSelector()
    {
        var a = new LiveTimelineKeyTextureAnimationData { frame = 60, textureName = "_AuthoredTex", textureNameEmpty = false,
            textureID = 37, offset = new Vector2(-0.3f, 0.4f), tiling = new Vector2(2, 3),
            scrollSpeed = new Vector2(0.02f, -0.04f), scrollInterval = 2 };
        var b = new LiveTimelineKeyTextureAnimationData { frame = 120, textureName = "_OtherTex", textureID = 91,
            offset = new Vector2(100, 200), tiling = new Vector2(10, 20), scrollSpeed = new Vector2(0.06f, 0.08f),
            scrollInterval = 6, interpolateType = LiveCameraInterpolateType.Linear };
        var source = Texture(a, b);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 90, TimelinePlayerMode.Default, out var info, Linear), Is.True);
        Assert.That(info.data, Is.SameAs(source));
        Assert.That(info.textureName, Is.EqualTo(a.textureName));
        Assert.That(info.textureNameEmpty, Is.False);
        Assert.That(info.textureID, Is.EqualTo(37));
        Assert.That(info.offset, Is.EqualTo(a.offset));
        Assert.That(info.tiling, Is.EqualTo(a.tiling));
        Vector(info.scrollSpeed, 0.04f, 0.02f);
        Assert.That(info.scrollInterval, Is.EqualTo(4));
        Assert.That(info.progressTime, Is.EqualTo(0.5f));
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 120, TimelinePlayerMode.Default, out info, Linear), Is.True);
        Assert.That(info.textureID, Is.EqualTo(91));
        Assert.That(info.progressTime, Is.Zero);
    }

    [Test]
    [Category("Engine")]
    public void Texture_UsesExistingNativeInterpolationUtilityByDefault()
    {
        // LiveTimelineControl has unrelated shader-ID statics, so this requires engine initialization.
        var source = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, scrollInterval = 2 },
            new LiveTimelineKeyTextureAnimationData { frame = 60, scrollInterval = 6, interpolateType = LiveCameraInterpolateType.Linear });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 30, TimelinePlayerMode.Default, out var info), Is.True);
        Assert.That(info.scrollInterval, Is.EqualTo(4));
    }

    [Test]
    public void Texture_OvershootIsNotClampedAndStepDoesNotInvokeInterpolation()
    {
        var source = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, scrollInterval = 2 },
            new LiveTimelineKeyTextureAnimationData { frame = 60, scrollInterval = 6, interpolateType = LiveCameraInterpolateType.Curve });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 30, TimelinePlayerMode.Default, out var info, (a, b, f) => 1.5f), Is.True);
        Assert.That(info.scrollInterval, Is.EqualTo(8));
        source.keys.thisList[1].interpolateType = LiveCameraInterpolateType.None;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 30, TimelinePlayerMode.Default, out info,
            (a, b, f) => throw new Exception("Step must not interpolate")), Is.True);
        Assert.That(info.scrollInterval, Is.EqualTo(2));
    }

    [TestCase(59, 2, 0.25f)]
    [TestCase(60, 2, 0.5f)]
    [TestCase(60, 0, 0f)]
    [TestCase(-3, 2, -0.25f)]
    public void TextureOffset_UsesQuantizedFramesTruncationAndSignedFmod(int frames, float interval, float expectedX)
    {
        var info = new TextureAnimationUpdateInfo { progressTime = frames / 60f, scrollInterval = interval,
            scrollSpeed = new Vector2(0.25f, 0), offset = new Vector2(0, -1.25f) };
        Vector(LiveTextureRendererEvaluator.CalculateTextureOffset(info), expectedX, -0.25f);
    }

    [Test]
    public void Evaluation_HonorsListDisablePlayModeBeforeFirstAndRewind()
    {
        var source = Texture(new LiveTimelineKeyTextureAnimationData { frame = 60 }, new LiveTimelineKeyTextureAnimationData { frame = 120 });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 120, TimelinePlayerMode.Default, out _, Linear), Is.True);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 59, TimelinePlayerMode.Default, out _, Linear), Is.False);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 61, TimelinePlayerMode.Default, out var info, Linear), Is.True);
        Assert.That(info.progressTime, Is.EqualTo(1f / 60));
        source.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 60, TimelinePlayerMode.Default, out _, Linear), Is.False);
        source.keys.attribute = 0;
        source.keys.playMode = TimelineKeyPlayMode.LightOnly;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 60, TimelinePlayerMode.Default, out _, Linear), Is.False);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 60, TimelinePlayerMode.Light, out _, Linear), Is.True);
        // Native channels do not test key.attribute: it is not a renderer visibility bit.
        source.keys.thisList[0].attribute = LiveTimelineKeyAttribute.Disable;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 60, TimelinePlayerMode.Light, out _, Linear), Is.True);
        source.keys.Clear();
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 60, TimelinePlayerMode.Light, out _, Linear), Is.False);
    }

    [Test]
    public void Renderer_AuthoredSon1005PetalWitnessStepsAndRewinds()
    {
        // Raw union v1_003: son1005_Camera object c3934c5a..., petal_001 f0=false,
        // f3970=false, f4475=true. Stage10104 _stageObjects[4] PPtr 4614866497411068684
        // -> petal_001 GO -8878506719987924939 -> MeshRenderer -4136945931145548939
        // in CAB-1154f005e7ba0f4f7e8dabde70f9919a (not a nearest-name guess).
        var source = RendererKeys("petal_001", new LiveTimelineKeyRendererData { frame = 0, renderEnable = false },
            new LiveTimelineKeyRendererData { frame = 3970, renderEnable = false },
            new LiveTimelineKeyRendererData { frame = 4475, renderEnable = true });
        foreach (int frame in new[] { 0, 3970, 4474, 4475, 4474, -1 })
        {
            bool found = LiveTextureRendererEvaluator.TryEvaluateRenderer(source, frame, TimelinePlayerMode.Default, out var info);
            Assert.That(found, Is.EqualTo(frame >= 0));
            if (found) Assert.That(info.renderEnable, Is.EqualTo(frame >= 4475));
        }
    }

    [Test]
    public void DuplicateFrames_SelectLastKeyForBothChannels()
    {
        var texture = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, textureID = 1 },
            new LiveTimelineKeyTextureAnimationData { frame = 0, textureID = 2 });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(texture, 0, TimelinePlayerMode.Default, out var info, Linear), Is.True);
        Assert.That(info.textureID, Is.EqualTo(2));
        var renderer = RendererKeys("r", new LiveTimelineKeyRendererData { frame = 0, renderEnable = true },
            new LiveTimelineKeyRendererData { frame = 0, renderEnable = false });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateRenderer(renderer, 0, TimelinePlayerMode.Default, out var visibility), Is.True);
        Assert.That(visibility.renderEnable, Is.False);
    }

    [Test]
    public void Binding_ExactNativeLabelsFanOutAndKeepNativePrecedence()
    {
        var index = new LiveTextureRendererTargetIndex();
        index.AddTextureTarget("same", 5, LiveTextureBindingRoute.WashLabel);
        index.AddTextureTarget("same", 8);
        index.AddTextureTarget("same", 11);
        index.AddTextureTarget("same", 8);
        index.AddTextureTarget("movie", 9, LiveTextureBindingRoute.MovieLabel);
        var textures = new List<LiveTextureTargetBinding>();
        Assert.That(index.ResolveTexture("same", textures), Is.True);
        Assert.That(textures.Select(x => x.TargetIndex), Is.EqualTo(new[] { 8, 11 }));
        Assert.That(textures.All(x => !x.ForceMainTexture), Is.True);
        Assert.That(index.ResolveTexture("SAME", textures), Is.False);
        Assert.That(index.ResolveTexture("folder/same", textures), Is.False);
        Assert.That(index.ResolveTexture("movie", textures), Is.True);
        Assert.That(textures.Single().ForceMainTexture, Is.True);
        index.AddRendererTarget("group", 1);
        index.AddRendererTarget("group", 2, LiveRendererBindingRoute.StagePrefab);
        index.AddRendererTarget("group", 3, LiveRendererBindingRoute.StagePrefab);
        var renderers = new List<int>();
        Assert.That(index.ResolveRenderer("group", renderers), Is.True);
        Assert.That(renderers, Is.EqualTo(new[] { 2, 3 }));
        index.SetRendererUnit("unit", new[] { "group", "absent" });
        index.AddRendererTarget("unit", 99);
        Assert.That(index.ResolveRenderer("unit", renderers), Is.True);
        Assert.That(renderers, Is.EqualTo(new[] { 2, 3 }));
        // Native expansion is one-level, not recursive. Child "unit" resolves its ordinary target.
        index.SetRendererUnit("parent", new[] { "unit" });
        Assert.That(index.ResolveRenderer("parent", renderers), Is.True);
        Assert.That(renderers, Is.EqualTo(new[] { 99 }));
    }

    [Test]
    public void Texture_CensusSon1027And9051DefaultsAreUnboundNotAnimationEvidence()
    {
        // Both source union witnesses contain just f0, name="Texture Animation", empty selector,
        // textureNameEmpty=1, offset/speed=(0,0), tiling=(1,1), interval=1, ID=-1.
        // No matching target is established in the material records of the five raw probe inputs.
        // Retain the channel and report it unbound: do not bind it to the nearest UV-light renderer.
        var source = new LiveTimelineTextureAnimationData();
        source.keys.Add(new LiveTimelineKeyTextureAnimationData { frame = 0 });
        int calls = 0;
        var index = new LiveTextureRendererTargetIndex();
        index.AddTextureTarget("mat_env_live10108", 0);
        using (var session = new LiveTextureRendererTimelineSession(index, i => { ++calls; return new FakeTexture(); }, null, Linear))
        {
            session.Start();
            var result = session.Evaluate(new[] { source }, null, 360, TimelinePlayerMode.Default);
            Assert.That(result.TextureChannels, Is.EqualTo(1));
            Assert.That(result.UnboundTextureChannels, Is.EqualTo(1));
            Assert.That(result.AppliedTextureSamples, Is.Zero);
            Assert.That(calls, Is.Zero);
        }
    }

    private sealed class FakeTexture : ILiveTextureAnimationTarget
    {
        public readonly Dictionary<string, TextureAnimationUpdateInfo> Values = new Dictionary<string, TextureAnimationUpdateInfo>();
        public int Frames;
        public bool Disposed;
        public void BeginFrame() { ++Frames; Values.Clear(); }
        public bool Apply(TextureAnimationUpdateInfo info, bool forceMainTexture)
        {
            Values[forceMainTexture || info.textureNameEmpty ? "main" : info.textureName] = info;
            return true;
        }
        public void Restore() { Values.Clear(); }
        public void Dispose() { Disposed = true; Restore(); }
    }

    private sealed class FakeRenderer : ILiveRendererTimelineTarget
    {
        private readonly bool original;
        public bool Enabled;
        public bool Disposed;
        public FakeRenderer(bool enabled) { original = Enabled = enabled; }
        public bool Apply(bool enabled) { Enabled = enabled; return true; }
        public void Restore() { Enabled = original; }
        public void Dispose() { Disposed = true; Restore(); }
    }

    [Test]
    public void Session_PreservesEarlierPropertiesButRewindDoesNotLeakFutureWrites()
    {
        var source = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, textureNameEmpty = false,
                textureName = "_First", scrollSpeed = new Vector2(0.01f, 0) },
            new LiveTimelineKeyTextureAnimationData { frame = 60, textureNameEmpty = false, textureName = "_Second" });
        var index = new LiveTextureRendererTargetIndex();
        index.AddTextureTarget(source.name, 7);
        var target = new FakeTexture();
        using (var session = new LiveTextureRendererTimelineSession(index, i => { Assert.That(i, Is.EqualTo(7)); return target; }, null, Linear))
        {
            session.Start();
            session.Evaluate(new[] { source }, null, 90, TimelinePlayerMode.Default);
            Assert.That(target.Values.Keys, Is.EquivalentTo(new[] { "_First", "_Second" }));
            Assert.That(target.Values["_First"].progressTime, Is.EqualTo(59f / 60));
            session.Evaluate(new[] { source }, null, 30, TimelinePlayerMode.Default);
            Assert.That(target.Values.Keys, Is.EqualTo(new[] { "_First" }));
            Assert.That(target.Values["_First"].progressTime, Is.EqualTo(0.5f));
            session.Evaluate(new[] { source }, null, 30, TimelinePlayerMode.Default);
            Assert.That(target.Values["_First"].progressTime, Is.EqualTo(0.5f));
            source.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            session.Evaluate(new[] { source }, null, 90, TimelinePlayerMode.Default);
            Assert.That(target.Values, Is.Empty);
        }
        Assert.That(target.Disposed, Is.True);
    }

    [Test]
    public void Session_StoppedInactiveAndBeforeFirstReleaseTargetsAndRestartUsesFreshLeases()
    {
        var source = RendererKeys("petal_001", new LiveTimelineKeyRendererData { frame = 10, renderEnable = false },
            new LiveTimelineKeyRendererData { frame = 20, renderEnable = true });
        var index = new LiveTextureRendererTargetIndex();
        index.AddRendererTarget(source.name, 4);
        var created = new List<FakeRenderer>();
        using (var session = new LiveTextureRendererTimelineSession(index, null,
            i => { var value = new FakeRenderer(true); created.Add(value); return value; }))
        {
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default);
            Assert.That(created, Is.Empty);
            session.Start();
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default);
            Assert.That(created.Single().Enabled, Is.False);
            session.Evaluate(null, new[] { source }, 9, TimelinePlayerMode.Default);
            Assert.That(created.Single().Enabled, Is.True);
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default);
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default, false);
            Assert.That(created.Single().Enabled, Is.True);
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default);
            session.Stop();
            Assert.That(created[0].Enabled, Is.True);
            Assert.That(created[0].Disposed, Is.True);
            session.Start();
            session.Evaluate(null, new[] { source }, 10, TimelinePlayerMode.Default);
            Assert.That(created.Count, Is.EqualTo(2));
            Assert.That(created[1].Enabled, Is.False);
        }
        Assert.That(created[1].Enabled, Is.True);
        Assert.That(created[1].Disposed, Is.True);
    }

    [Test]
    public void Session_MissingFactoryReportsUnavailableWithoutPretendingApplied()
    {
        var source = RendererKeys("exact", new LiveTimelineKeyRendererData());
        var index = new LiveTextureRendererTargetIndex();
        index.AddRendererTarget("exact", 0);
        using (var session = new LiveTextureRendererTimelineSession(index, null, i => null))
        {
            session.Start();
            var result = session.Evaluate(null, new[] { source }, 0, TimelinePlayerMode.Default);
            Assert.That(result.UnavailableRendererTargets, Is.EqualTo(1));
            Assert.That(result.AppliedRendererTargets, Is.Zero);
        }
    }

    [Test]
    [Category("Engine")]
    public void NativeCurveAndEaseAreDestinationDrivenAndNotClampedByConsumer()
    {
        var current = new LiveTimelineKeyTextureAnimationData { frame = 0, scrollInterval = 2 };
        var next = new LiveTimelineKeyTextureAnimationData { frame = 60, scrollInterval = 6,
            interpolateType = LiveCameraInterpolateType.Curve, curve = AnimationCurve.Linear(0, 0, 1, 2) };
        var source = Texture(current, next);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 45, TimelinePlayerMode.Default, out var info), Is.True);
        Assert.That(info.scrollInterval, Is.EqualTo(8).Within(0.00001f));
        next.interpolateType = LiveCameraInterpolateType.Ease;
        float ratio = LiveTimelineControl.CalculateInterpolationValue(current, next, 15);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateTexture(source, 15, TimelinePlayerMode.Default, out info), Is.True);
        Assert.That(info.scrollInterval, Is.EqualTo(2 + 4 * ratio).Within(0.00001f));
    }

    [Test]
    public void Session_FanOutAndOverlappingChannelsFollowSourceOrder()
    {
        var first = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, tiling = new Vector2(2, 3) });
        var second = Texture(new LiveTimelineKeyTextureAnimationData { frame = 0, tiling = new Vector2(4, 5) });
        var index = new LiveTextureRendererTargetIndex();
        index.AddTextureTarget(first.name, 4);
        index.AddTextureTarget(first.name, 9);
        var targets = new Dictionary<int, FakeTexture> { { 4, new FakeTexture() }, { 9, new FakeTexture() } };
        using (var session = new LiveTextureRendererTimelineSession(index, i => targets[i], null, Linear))
        {
            session.Start();
            var result = session.Evaluate(new[] { first, second }, null, 30, TimelinePlayerMode.Default);
            Assert.That(result.AppliedTextureSamples, Is.EqualTo(4));
            foreach (var target in targets.Values)
            {
                Assert.That(target.Frames, Is.EqualTo(1));
                Assert.That(target.Values["main"].tiling, Is.EqualTo(second.keys.thisList[0].tiling));
            }
            session.Evaluate(new[] { first }, null, 30, TimelinePlayerMode.Default);
            foreach (var target in targets.Values)
                Assert.That(target.Values["main"].tiling, Is.EqualTo(first.keys.thisList[0].tiling));
            session.Evaluate(null, null, 30, TimelinePlayerMode.Default);
            foreach (var target in targets.Values) Assert.That(target.Values, Is.Empty);
        }
    }

    [Test]
    public void Renderer_InterpolatedKeyStillStepsAndListGatesAreIndependentOfKeyAttribute()
    {
        var source = RendererKeys("renderer", new LiveTimelineKeyRendererData { frame = 0, renderEnable = false,
                attribute = LiveTimelineKeyAttribute.Disable },
            new LiveTimelineKeyRendererData { frame = 60, renderEnable = true, interpolateType = LiveCameraInterpolateType.Linear });
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateRenderer(source, 30, TimelinePlayerMode.Default, out var info), Is.True);
        Assert.That(info.renderEnable, Is.False);
        source.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateRenderer(source, 30, TimelinePlayerMode.Default, out _), Is.False);
        source.keys.attribute = 0;
        source.keys.playMode = TimelineKeyPlayMode.DefaultOver;
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateRenderer(source, 30, TimelinePlayerMode.Light, out _), Is.False);
        Assert.That(LiveTextureRendererEvaluator.TryEvaluateRenderer(source, 60, TimelinePlayerMode.Default, out info), Is.True);
        Assert.That(info.renderEnable, Is.True);
    }

    [Test]
    public void Binding_EmptyNativePrefabEntryDoesNotFallThroughToWorkInfo()
    {
        var index = new LiveTextureRendererTargetIndex();
        index.AddRendererTarget("empty_prefab", 4);
        index.SetRendererTargets("empty_prefab", Array.Empty<int>(), LiveRendererBindingRoute.StagePrefab);
        var targets = new List<int>();
        Assert.That(index.ResolveRenderer("empty_prefab", targets), Is.True);
        Assert.That(targets, Is.Empty);
    }
}
