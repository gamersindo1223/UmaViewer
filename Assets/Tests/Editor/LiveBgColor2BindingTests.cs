using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveBgColor2BindingTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<LiveBgColor2Binding> bindings = new List<LiveBgColor2Binding>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    Material Material(string name)
    {
        var shader = Shader.Find("Hidden/UmaViewer/BgColor2BindingTest");
        Assert.That(shader, Is.Not.Null);
        return Own(new Material(shader) { name = name });
    }
    Renderer Renderer(GameObject root, string name, params Material[] materials)
    {
        var go = Own(new GameObject(name)); go.transform.SetParent(root.transform, false);
        var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterials = materials;
        return renderer;
    }
    LiveBgColor2Binding Binding(Material[] wash = null, Material[] foot = null, Material[] laser = null, Action<string> warn = null)
    {
        var value = new LiveBgColor2Binding(wash, foot, laser, warn); bindings.Add(value); return value;
    }
    static BgColor2UpdateInfo Info(LiveBgColor2TargetKind kind, int slot = 0) => new BgColor2UpdateInfo
    {
        TimelineNameHash = LiveBgColor2Consumer.LabelHash(kind, slot),
        color1 = new Color(.2f, .3f, .4f, .25f), color2 = new Color(.7f, .8f, .9f, .6f), value = 8
    };
    [TearDown]
    public void Cleanup()
    {
        foreach (var binding in bindings) binding.Dispose(); bindings.Clear();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        objects.Clear();
    }

    [Test]
    public void ExactFirstMaterialMatchesAllRenderersWithoutTouchingOtherSlotsOrAssets()
    {
        var root = Own(new GameObject("stage"));
        var source = Material("authored light"); source.SetFloat("_Sentinel", 31); source.renderQueue = 2100;
        var previous = Material("authored light"); previous.SetFloat("_Sentinel", 7);
        var unrelated = Material("other");
        var a = Renderer(root, "first", previous, unrelated);
        var b = Renderer(root, "second", previous); b.gameObject.SetActive(false);
        var wrongSlot = Renderer(root, "not first material", unrelated, previous);
        var partial = Renderer(root, "partial name", Material("authored light extra"));
        var binding = Binding(wash: new[] { source });
        var protectedNodes = new HashSet<Transform>();
        binding.Capture(root, protectedNodes); binding.Bind();
        Assert.That(binding.BoundTargetCount, Is.EqualTo(2));
        Assert.That(protectedNodes.Contains(a.transform) && protectedNodes.Contains(b.transform), Is.True);
        Assert.That(b.gameObject.activeSelf, Is.False);
        Assert.That(a.sharedMaterials[1], Is.SameAs(unrelated));
        Assert.That(wrongSlot.sharedMaterial, Is.SameAs(unrelated));
        Assert.That(partial.sharedMaterial.name, Is.EqualTo("authored light extra"));
        Assert.That(a.sharedMaterial.shader, Is.SameAs(source.shader));
        Assert.That(a.sharedMaterial.GetFloat("_Sentinel"), Is.EqualTo(31));
        Assert.That(a.sharedMaterial.renderQueue, Is.EqualTo(3010));
        Assert.That(source.renderQueue, Is.EqualTo(2100));
        var info = Info(LiveBgColor2TargetKind.Wash);
        binding.BeginFrame(); Assert.That(binding.Apply(info, false), Is.True); binding.EndFrame();
        foreach (var renderer in new[] { a, b })
        {
            Assert.That(renderer.sharedMaterial.GetColor("_MulColor0"), Is.EqualTo(info.color1));
            Assert.That(renderer.sharedMaterial.GetColor("_MulColor1"), Is.EqualTo(info.color2));
            Assert.That(renderer.sharedMaterial.GetFloat("_ColorPower"), Is.EqualTo(8), "Wash power is not clamped to one.");
        }
        Assert.That(source.GetFloat("_ColorPower"), Is.EqualTo(1));
        var clone = a.sharedMaterial;
        binding.Dispose();
        Assert.That(a.sharedMaterial, Is.SameAs(previous));
        Assert.That(b.sharedMaterial, Is.SameAs(previous));
        Assert.That(clone == null, Is.True);
    }

    [Test]
    public void AuthoredNullSlotsKeepProtocolIndicesAndFootQueue()
    {
        var root = Own(new GameObject("stage")); var source = Material("foot");
        var renderer = Renderer(root, "foot", source);
        var binding = Binding(foot: new[] { null, source }); binding.Capture(root, null); binding.Bind();
        Assert.That(renderer.sharedMaterial.renderQueue, Is.EqualTo(3032));
        var info = Info(LiveBgColor2TargetKind.Foot, 1);
        binding.BeginFrame(); Assert.That(binding.Apply(info, false), Is.True); binding.EndFrame();
        Assert.That(renderer.sharedMaterial.GetFloat("_ColorPower"), Is.EqualTo(8));
        binding.BeginFrame(); binding.EndFrame();
        Assert.That(renderer.sharedMaterial.GetFloat("_ColorPower"), Is.EqualTo(source.GetFloat("_ColorPower")));
    }

    [Test]
    public void LaserZeroIndexUsesNativeZeroAndPositiveIndexRequiresTheActualTable()
    {
        var root = Own(new GameObject("stage")); var source = Material("laser");
        var renderer = Renderer(root, "laser", source); var warnings = new List<string>();
        var binding = Binding(laser: new[] { source }, warn: warnings.Add); binding.Capture(root, null); binding.Bind();
        var info = Info(LiveBgColor2TargetKind.Laser);
        binding.BeginFrame(); Assert.That(binding.Apply(info, true), Is.True); binding.EndFrame();
        Assert.That(renderer.sharedMaterial.GetFloat("_RandomValue"), Is.EqualTo(info.color1.a));
        info.rndValueIdx = 1;
        binding.BeginFrame(); Assert.That(binding.Apply(info, true), Is.False); binding.EndFrame();
        Assert.That(warnings.Count, Is.EqualTo(1));
        binding.BeginFrame(); Assert.That(binding.Apply(info, true, index => .5f), Is.True); binding.EndFrame();
        Assert.That(renderer.sharedMaterial.GetFloat("_RandomValue"), Is.EqualTo(.75f));
    }

    [Test]
    public void AmbiguousSourceNamesAndChangedOwnerAreNotGuessedOrOverwritten()
    {
        var root = Own(new GameObject("stage")); var source = Material("shared name");
        var renderer = Renderer(root, "renderer", source); var replacement = Material("replacement");
        var warnings = new List<string>();
        var ambiguous = Binding(wash: new[] { source, Material("shared name") }, warn: warnings.Add);
        ambiguous.Capture(root, null); ambiguous.Bind();
        Assert.That(ambiguous.BoundTargetCount, Is.Zero); Assert.That(renderer.sharedMaterial, Is.SameAs(source));
        Assert.That(warnings.Count, Is.EqualTo(1));
        var binding = Binding(wash: new[] { source }); binding.Capture(root, null); binding.Bind();
        renderer.sharedMaterial = replacement;
        binding.BeginFrame(); Assert.That(binding.Apply(Info(LiveBgColor2TargetKind.Wash), false), Is.False); binding.EndFrame();
        binding.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(replacement));
    }

    [Test]
    public void BlinkLookupReadsPublishedPowerColorWithoutGainOrModuloFallback()
    {
        var root = Own(new GameObject("blink root"));
        var material = Material("blink"); Renderer(root, "light000_fixture", material);
        var controller = new BlinkLightController();
        Assert.That(controller.TryGetCurrentColor(0, out _), Is.False);
        UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
            "Instantiating material due to calling renderer.material during edit mode. This will leak materials into the scene. You most likely want to use renderer.sharedMaterial instead.");
        try { Assert.That(controller.Setup(0, root, new RandomRatioTable()), Is.True); }
        finally { Own(root.GetComponentInChildren<Renderer>().sharedMaterial); }
        var info = new BlinkLightUpdateInfo { pattern = BlinkLightPattern.None,
            color0Array = new[] { new Color(.25f, .5f, .75f, 1) }, powerArray = new[] { 2f } };
        controller.UpdateInfo(ref info);
        Assert.That(controller.TryGetCurrentColor(0, out var before), Is.True); Assert.That(before, Is.EqualTo(default(Color)));
        controller.Update(0);
        Assert.That(controller.TryGetCurrentColor(0, out var color), Is.True);
        Assert.That(color, Is.EqualTo(new Color(.5f, 1f, 1.5f, 0)));
        info.powerArray[0] = 3; controller.UpdateInfo(ref info);
        controller.TryGetCurrentColor(0, out var unchanged); Assert.That(unchanged, Is.EqualTo(color));
        Assert.That(controller.TryGetCurrentColor(-1, out _), Is.False);
        Assert.That(controller.TryGetCurrentColor(1, out _), Is.False);
        // The existing Setup path's Edit-mode instancing diagnostic is expected above,
        // and its material is registered for cleanup before any assertions can fail.
    }

    [Test]
    public void BlinkBorrowsTheExactStageOwnedMaterialWithoutInvalidatingTheBinding()
    {
        var root = Own(new GameObject("blink root")); var source = Material("owned wash");
        var renderer = Renderer(root, "light000_fixture", source);
        var binding = Binding(wash: new[] { source }); binding.Capture(root, null); binding.Bind();
        var ownedMaterial = renderer.sharedMaterial;
        var blink = new BlinkLightController();
        Assert.That(blink.Setup(0, root, new RandomRatioTable(), binding.BorrowOwnedMaterial), Is.True);
        Assert.That(renderer.sharedMaterial, Is.SameAs(ownedMaterial), "Renderer.material would clone away from the binding.");
        binding.BeginFrame(); Assert.That(binding.Apply(Info(LiveBgColor2TargetKind.Wash), false), Is.True); binding.EndFrame();
        Assert.That(renderer.sharedMaterial.GetFloat("_ColorPower"), Is.EqualTo(8));
        binding.Dispose();
        Assert.That(renderer.sharedMaterial, Is.SameAs(source));
        Assert.That(binding.BorrowOwnedMaterial(renderer), Is.Null);
    }

    [Test]
    public void RepeatedBlinkRegistrationRestoresNativeAliasesWithoutReinstancing()
    {
        var stageRoot = Own(new GameObject("inactive stage")); stageRoot.SetActive(false);
        var stage = stageRoot.AddComponent<StageController>();
        var root = Own(new GameObject("native blink(Clone)"));
        var source = Material("owned light"); var renderer = Renderer(root, "light000_fixture", source);
        var binding = Binding(wash: new[] { source }); binding.Capture(root, null); binding.Bind();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(StageController).GetField("_bgColor2Binding", flags).SetValue(stage, binding);
        stage.AddBlinkLightRootObjectArray(0, new[] { root }, "");
        var material = renderer.sharedMaterial;
        var aliases = (Dictionary<int, BlinkLightController>)typeof(StageController).GetField("_nativeBlinkColors", flags).GetValue(stage);
        int hash = LiveBgColor2Evaluator.NameHash("native blink");
        var first = aliases[hash]; aliases.Clear();
        stage.AddBlinkLightRootObjectArray(0, new[] { root }, "");
        Assert.That(aliases[hash], Is.SameAs(first));
        Assert.That(renderer.sharedMaterial, Is.SameAs(material));
    }

    [Test]
    public void ActualTimelineDispatchUsesTwoColorsAndClosesDisabledFrames()
    {
        var root = Own(new GameObject("inactive timeline")); root.SetActive(false);
        var control = root.AddComponent<LiveTimelineControl>();
        var sheet = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>()); sheet.enableAtRuntime = true;
        var first = new LiveTimelineKeyBgColor2Data { frame = 0, color1 = Color.red, color2 = Color.blue, power = 2, f32 = -1 };
        var next = new LiveTimelineKeyBgColor2Data { frame = 60, color1 = Color.green, color2 = Color.white, power = 10,
            f32 = -1, interpolateType = LiveCameraInterpolateType.Linear };
        var keys = new LiveTimelineKeyBgColor2DataList(); keys.Add(first); keys.Add(next);
        sheet.bgColor2List = new List<LiveTimelineBgColor2Data> { new LiveTimelineBgColor2Data { name = "BgWashA", keys = keys } };
        int begin = 0, end = 0; var samples = new List<BgColor2UpdateInfo>();
        control.OnBgColor2FrameStarted += () => begin++;
        control.OnBgColor2FrameEnded += () => end++;
        control.OnUpdateBgColor2 += (ref BgColor2UpdateInfo info) => samples.Add(info);
        var method = typeof(LiveTimelineControl).GetMethod("AlterUpdate_BgColor2", BindingFlags.Instance | BindingFlags.NonPublic);
        method.Invoke(control, new object[] { sheet, 30 });
        Assert.That(samples.Count, Is.EqualTo(1)); Assert.That(samples[0].value, Is.EqualTo(6));
        Assert.That(samples[0].color1, Is.EqualTo(new Color(.5f, .5f, 0, 1)));
        Assert.That(samples[0].color2, Is.EqualTo(new Color(.5f, .5f, 1, 1)));
        sheet.enableAtRuntime = false; method.Invoke(control, new object[] { sheet, 40 });
        Assert.That(samples.Count, Is.EqualTo(1)); Assert.That(begin, Is.EqualTo(2)); Assert.That(end, Is.EqualTo(2));
    }
}
