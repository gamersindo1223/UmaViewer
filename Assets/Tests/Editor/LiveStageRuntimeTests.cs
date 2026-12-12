using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using static Gallop.Live.Cutt.LiveTimelineDefine;

public sealed class LiveStageRuntimeTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<IDisposable> leases = new List<IDisposable>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    T Lease<T>(T value) where T : IDisposable { leases.Add(value); return value; }
    Material Material(string name, float sentinel)
    {
        var shader = Shader.Find("Hidden/UmaViewer/BgColor2BindingTest"); Assert.That(shader, Is.Not.Null);
        var value = Own(new Material(shader) { name = name }); value.SetFloat("_Sentinel", sentinel); return value;
    }
    Renderer Renderer(GameObject root, string name, params Material[] materials)
    {
        var go = Own(new GameObject(name)); go.transform.SetParent(root.transform, false);
        var value = go.AddComponent<MeshRenderer>(); value.sharedMaterials = materials; return value;
    }
    static LiveTimelineKeyBlinkLightData BlinkKey(int frame, Color color, float power = 1)
    {
        return new LiveTimelineKeyBlinkLightData { frame = frame,
            color0Array = Enumerable.Repeat(color, 10).ToArray(), color1Array = Enumerable.Repeat(Color.blue, 10).ToArray(),
            powerArray = Enumerable.Repeat(power, 10).ToArray(), isReverseHueArray = new bool[10],
            CmnColorType0Array = new ColorType[10], CmnColorType1Array = new ColorType[10],
            CharacterIndex0Array = new int[10], CharacterIndex1Array = new int[10],
            IsColorBlend0Array = new bool[10], IsColorBlend1Array = new bool[10],
            ColorBlendRate0Array = new float[10], ColorBlendRate1Array = new float[10],
            AltCharaColor0Array = new Color[10], AltCharaColor1Array = new Color[10],
            pattern = BlinkLightPattern.None, powerMax = 1, turnOnTime = .1f, turnOffTime = .1f };
    }
    static LiveTimelineBlinkLightData Group(string name, params LiveTimelineKeyBlinkLightData[] keys)
    {
        var list = new LiveTimelineKeyBlinkLightDataList(); foreach (var key in keys) list.Add(key);
        return new LiveTimelineBlinkLightData { name = name, keys = list };
    }
    [TearDown]
    public void Cleanup()
    {
        for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose(); leases.Clear();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
    }

    [Test]
    public void NativeTemplateOverlapInitializesInOrderAndRetainsOneSlotClone()
    {
        var root = Own(new GameObject("stage"));
        var wash = Material("shared", 1); var laser = Material("shared", 2); var foot = Material("shared", 3);
        var prior = Material("shared", 0); var unrelated = Material("other", 99);
        var renderer = Renderer(root, "light", prior, unrelated);
        var warnings = new List<string>(); var order = new List<float>();
        var binding = Lease(new LiveBgColor2Binding(new[] { wash }, new[] { foot }, new[] { laser }, warnings.Add));
        binding.Capture(root, null); binding.BindNative(material => order.Add(material.GetFloat("_Sentinel")));
        var clone = renderer.sharedMaterial;
        CollectionAssert.AreEqual(new[] { 1f, 2f, 3f }, order);
        Assert.That(binding.BoundTargetCount, Is.EqualTo(1)); Assert.That(clone.renderQueue, Is.EqualTo(3030));
        var later = Material("shared", 4); var movie = Lease(RendererMaterialLease.Acquire(renderer, 0)); movie.ApplyNativeTemplate(later);
        binding.CompleteNativeBinding();
        var info = new BgColor2UpdateInfo { TimelineNameHash = LiveBgColor2Consumer.LabelHash(LiveBgColor2TargetKind.Wash, 0),
            color1 = Color.red, color2 = Color.blue, value = 6 };
        binding.BeginFrame(); Assert.That(binding.Apply(info, false), Is.True); binding.EndFrame();
        Assert.That(renderer.sharedMaterial, Is.SameAs(clone)); Assert.That(clone.GetFloat("_ColorPower"), Is.EqualTo(6));
        binding.BeginFrame(); binding.EndFrame();
        Assert.That(clone.GetFloat("_ColorPower"), Is.EqualTo(6), "Native absent lists hold state, including overlapping aliases.");
        Assert.That(renderer.sharedMaterials[1], Is.SameAs(unrelated)); Assert.That(warnings, Is.Empty);
        binding.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(clone), "Borrower still owns this same slot.");
        movie.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(prior)); Assert.That(prior.GetFloat("_Sentinel"), Is.Zero);
    }

    [Test]
    public void NativeNullAndUnaddressableTemplateSlotsKeepOriginalOrdinals()
    {
        var root = Own(new GameObject("stage")); var source = Material("foot", 4);
        var renderer = Renderer(root, "fixture", source); var foot = new Material[28]; foot[27] = source;
        var binding = Lease(new LiveBgColor2Binding(null, foot, null, _ => Assert.Fail("No normal diagnostic expected.")));
        binding.Capture(root, null); binding.BindNative(_ => { }); binding.CompleteNativeBinding();
        Assert.That(renderer.sharedMaterial.renderQueue, Is.EqualTo(3030 + 2 * 27));
        binding.BeginFrame(); Assert.That(binding.Apply(new BgColor2UpdateInfo { TimelineNameHash = 0 }, false), Is.False); binding.EndFrame();
    }

    [Test]
    public void NativeTextureTargetBorrowsStageSlotInsteadOfCloningAgain()
    {
        var root = Own(new GameObject("stage"));
        var shader = Shader.Find("Hidden/UmaViewer/Tests/UVScrollLight"); Assert.That(shader, Is.Not.Null);
        var source = Own(new Material(shader) { name = "slot" });
        var renderer = Renderer(root, "renderer", source);
        var owner = Lease(RendererMaterialLease.Acquire(renderer, 0)); var clone = owner.Material;
        var target = Lease(new LiveStageRuntimeTextureTarget(renderer, 0));
        Assert.That(target.Apply(new TextureAnimationUpdateInfo { textureNameEmpty = true,
            tiling = new Vector2(2, 3), offset = new Vector2(.25f, .75f) }, false), Is.True);
        Assert.That(renderer.sharedMaterial, Is.SameAs(clone)); Assert.That(clone.mainTextureScale, Is.EqualTo(new Vector2(2, 3)));
        target.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(clone)); owner.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(source));
    }

    [Test]
    public void NativeBlinkIsFNVBoundPublishesAfterEvaluationAndDoesNotRequireLightComponent()
    {
        var root = Own(new GameObject("authored_blink_root")); var material = Material("blink", 2);
        var renderer = Renderer(root, "light003_fixture", material);
        var runtime = Lease(new LiveStageRuntimeBlink(_ => { }, random: (major, minor) => .25f));
        var lease = runtime.AddRoot(8, root, root.name, "", false); Assert.That(lease, Is.Not.Null);
        var group = Group(root.name, BlinkKey(0, new Color(.25f, .5f, .75f, 1), 2));
        int hash = LiveBgColor2Evaluator.NameHash(root.name);
        runtime.Evaluate(new[] { group }, 0, 0, TimelinePlayerMode.Default);
        Assert.That(runtime.TryGetColor(hash, 3, out var before), Is.True); Assert.That(before, Is.EqualTo(default(Color)));
        runtime.Publish(0);
        Assert.That(runtime.TryGetColor(hash, 3, out var after), Is.True); Assert.That(after, Is.EqualTo(new Color(.5f, 1, 1.5f, 0)));
        Assert.That(runtime.TryGetColor(hash, 9, out _), Is.True, "Native allocates all ten cells, not max matched index+1.");
        Assert.That(runtime.TryGetColor(hash, 10, out _), Is.False);
        runtime.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(material));
    }

    [Test]
    public void NativeBlinkNoTokenFallbackDoesNotTouchUnmatchedMeshesOrInactiveChildren()
    {
        var root = Own(new GameObject("lantern_wash_led")); var material = Material("body", 8);
        var body = Renderer(root, "housing", material);
        var inactive = Renderer(root, "light000_fixture", material); inactive.gameObject.SetActive(false);
        var runtime = Lease(new LiveStageRuntimeBlink(_ => Assert.Fail("No renderer qualifies."), random: (a, b) => 0));
        Assert.That(runtime.AddRoot(0, root, root.name, "", false), Is.Null);
        Assert.That(body.sharedMaterial, Is.SameAs(material)); Assert.That(inactive.sharedMaterial, Is.SameAs(material));
        Assert.That(inactive.gameObject.activeSelf, Is.False);
    }

    [Test]
    public void NativeBlinkSameLabelOutfitsKeepSeparateLeasesAndRemoveIndependently()
    {
        var first = Own(new GameObject("prop")); var second = Own(new GameObject("prop"));
        var source = Material("propblink", 1); var a = Renderer(first, "light000_fixture", source); var b = Renderer(second, "light000_fixture", source);
        var runtime = Lease(new LiveStageRuntimeBlink(_ => { }, random: (x, y) => 0));
        var one = runtime.AddRoot(100, first, "prop", "_0", false); var two = runtime.AddRoot(100, second, "prop", "_0", false);
        Assert.That(one, Is.Not.Null); Assert.That(two, Is.Not.Null); Assert.That(a.sharedMaterial, Is.Not.SameAs(b.sharedMaterial));
        runtime.Evaluate(new[] { Group("prop_0", BlinkKey(0, Color.red)) }, 0, 0, TimelinePlayerMode.Default); runtime.Publish(0);
        one.Dispose(); Assert.That(a.sharedMaterial, Is.SameAs(source));
        Assert.That(runtime.TryGetColor(LiveBgColor2Evaluator.NameHash("prop_0"), 0, out var color), Is.True); Assert.That(color.r, Is.EqualTo(1));
        two.Dispose(); Assert.That(b.sharedMaterial, Is.SameAs(source));
    }

    [Test]
    public void NativeBlinkPaletteBlendUsesAlternateFallbackAndInterpolatesTimingAtBothEndpoints()
    {
        bool Palette(ColorType type, int actor, out Color color) { color = Color.green; return actor == 4; }
        Assert.That(LiveStageRuntimeBlink.ResolveColor(Color.red, ColorType.CharacterImageColorMain, 99, true, Color.blue, .25f, Palette),
            Is.EqualTo(new Color(.25f, 0, .75f, 1)));
        Assert.That(LiveStageRuntimeBlink.ResolveColor(Color.red, ColorType.CharacterImageColorMain, 4, true, Color.blue, 0, Palette), Is.EqualTo(Color.green));
        var a = BlinkKey(10, Color.red); var b = BlinkKey(70, Color.blue); b.interpolateType = LiveCameraInterpolateType.Linear;
        a.turnOnTime = 1; b.turnOnTime = 5; a.intervalTime = 2; b.intervalTime = 6;
        a.CmnColorType0Array[0] = ColorType.CharacterImageColorMain; a.CharacterIndex0Array[0] = 4;
        var group = Group("blink", BlinkKey(0, Color.black), a, b); group.UseWashLightBlendMode = true;
        Assert.That(LiveStageRuntimeBlink.TryEvaluate(group, 40, 40f / 60, TimelinePlayerMode.Default, out var info, Palette), Is.True);
        Assert.That(info.keyIndex, Is.EqualTo(1)); Assert.That(info.turnOnTime, Is.EqualTo(3)); Assert.That(info.intervalTime, Is.EqualTo(4));
        Assert.That(info.UseWashLightBlendMode, Is.True); Assert.That(info.color0Array[0], Is.EqualTo(new Color(0, .5f, .5f, 1)));
    }

    [Test]
    public void NativeActorRayMaskIncludesNonreflectingLayerRatherThanAnEnumOrdinalBit()
    {
        var map = Enumerable.Range(0, 25).Select(i => (i + 3) % 32).ToArray();
        var layers = new LiveNativeModelLayerMap(map, new[] { 1, 15, 16 });
        int mask = layers.GraphicMask(1, 14, 15, 16);
        Assert.That(mask, Is.EqualTo((1 << map[1]) | (1 << map[14]) | (1 << map[15]) | (1 << map[16])));
        Assert.That(mask, Is.Not.EqualTo(layers.CharacterCullingMask));
    }

    [Test]
    public void StageAbsentAndUnattachedLifecycleCallsAreSafeAndOwnershipIsExact()
    {
        var root = Own(new GameObject("inactive stage")); root.SetActive(false); var stage = root.AddComponent<StageController>();
        Assert.That(stage.OwnsNativeRendering(null), Is.False); Assert.That(stage.HasNativeRendering, Is.False);
        stage.EvaluateNativeLighting(null, 0, 0, TimelinePlayerMode.Default); stage.PrepareNativeWorksheet(null);
        stage.PublishNativeLighting(null, 0); stage.OnNativePropsCreated(null); stage.OnNativePropsRemoving(null); stage.DisposeNativeRendering();
        Assert.That(stage.NativeEnvironmentCollisions, Is.Empty); Assert.That(stage.GetNativeStageTransforms(1), Is.Empty);
    }

    [Test]
    public void NativeTransformRegistryFansOutExactLabelsAndSuffixes()
    {
        var root = Own(new GameObject("inactive stage")); root.SetActive(false); var stage = root.AddComponent<StageController>();
        var first = Own(new GameObject("same")); var second = Own(new GameObject("same"));
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var add = typeof(StageController).GetMethod("RegisterNativeTransforms", flags);
        var remove = typeof(StageController).GetMethod("RemoveNativeTransforms", flags);
        add.Invoke(stage, new object[] { new[] { first.transform, second.transform }, "_2" });
        int hash = LiveBgColor2Evaluator.NameHash("same_2"); Assert.That(stage.GetNativeStageTransforms(hash).Count, Is.EqualTo(2));
        Assert.That(stage.GetNativeStageTransforms(LiveBgColor2Evaluator.NameHash("same")), Is.Empty);
        remove.Invoke(stage, new object[] { new[] { first.transform } });
        Assert.That(stage.GetNativeStageTransforms(hash), Is.EqualTo(new[] { second.transform }));
    }

    [Test]
    public void NativeUpdateObjectTogglesRendererEnabledWithoutDeactivatingGameObjectOrBreakingUnits()
    {
        var root = Own(new GameObject("inactive stage")); root.SetActive(false); var stage = root.AddComponent<StageController>();
        var parentNode = Own(new GameObject("parent_node"));
        var childMesh = Own(new GameObject("child_mesh")); childMesh.transform.SetParent(parentNode.transform, false);
        var parentRenderer = parentNode.AddComponent<MeshRenderer>(); parentRenderer.enabled = true;
        var childRenderer = childMesh.AddComponent<MeshRenderer>(); childRenderer.enabled = true;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(StageController).GetField("_nativeRequested", flags).SetValue(stage, true);
        var add = typeof(StageController).GetMethod("RegisterNativeTransforms", flags);
        var remove = typeof(StageController).GetMethod("RemoveNativeTransforms", flags);
        add.Invoke(stage, new object[] { new[] { parentNode.transform, childMesh.transform }, "" });
        stage.StageObjectUnitMap["unit_group"] = new StageObjectUnit { UnitName = "unit_group", _childObjectNames = new[] { "child_mesh" } };

        var parentData = new LiveTimelineObjectData { name = "parent_node", enablePosition = true };
        var parentInfo = new ObjectUpdateInfo { data = parentData, renderEnable = false };
        parentInfo.updateData.position = new Vector3(3f, 4f, 5f);
        stage.UpdateObject(ref parentInfo);

        Assert.That(parentNode.activeSelf, Is.True, "Native UpdateObject 0x49CA610 never deactivates GameObjects.");
        Assert.That(parentRenderer.enabled, Is.False);
        Assert.That(childRenderer.enabled, Is.True, "Child renderers remain independent of parent node renderer.enabled.");
        Assert.That(parentNode.transform.localPosition, Is.EqualTo(new Vector3(3f, 4f, 5f)));

        var unitData = new LiveTimelineObjectData { name = "unit_group" };
        var unitInfo = new ObjectUpdateInfo { data = unitData, renderEnable = false };
        stage.UpdateObject(ref unitInfo);
        Assert.That(childRenderer.enabled, Is.False);

        remove.Invoke(stage, new object[] { new[] { parentNode.transform, childMesh.transform } });
        Assert.That(parentRenderer.enabled, Is.True, "Removing native transforms restores original Renderer.enabled.");
        Assert.That(childRenderer.enabled, Is.True);
    }
}
