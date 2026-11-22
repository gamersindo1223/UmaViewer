using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveUvGroupRoutingTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<UVScrollLightController> controllers = new List<UVScrollLightController>();
    readonly List<LiveUvScrollLightBinding> bindings = new List<LiveUvScrollLightBinding>();
    readonly List<LiveBgColor2Binding> colorBindings = new List<LiveBgColor2Binding>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    Material Material(string name) => Own(new Material(Shader.Find("Hidden/UmaViewer/Tests/UVScrollLight")) { name = name });

    [TearDown]
    public void Cleanup()
    {
        foreach (var controller in controllers) controller.Release();
        controllers.Clear();
        foreach (var binding in bindings) binding.Dispose();
        bindings.Clear();
        foreach (var binding in colorBindings) binding.Dispose();
        colorBindings.Clear();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i]) Object.DestroyImmediate(objects[i]);
        objects.Clear();
    }

    [Test]
    public void FiveNativeNamedGroupsNeverWriteTheStationaryGroupsValuesToRain()
    {
        var root = Own(new GameObject("inactive stage")); root.SetActive(false);
        var stage = root.AddComponent<StageController>();
        stage._stageObjects = new List<GameObject>();
        stage._stageObjectUnits = Array.Empty<StageObjectUnit>();
        var materials = new Material[5];
        var renderers = new Renderer[5];
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i] = Material("native_uv_light_group_" + i);
            var prefab = Own(new GameObject("native_uv_light_part_" + i));
            prefab.AddComponent<MeshRenderer>().sharedMaterial = materials[i];
            stage._stageObjects.Add(prefab);
        }
        var field = typeof(StageController).GetField("_uvScrollLightMaterials", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, "Native serialized material-group list must be retained.");
        field.SetValue(stage, materials);
        stage.InitializeStage();
        for (int i = 0; i < materials.Length; i++)
            renderers[i] = root.transform.GetChild(i).GetComponent<Renderer>();
        for (int i = 0; i < materials.Length; i++)
        {
            var info = new UVScrollLightUpdateInfo { color0 = Color.blue, color1 = Color.white,
                colorPower = i < 3 ? 1 : i == 3 ? 0 : .15f,
                scrollSpeedX = i < 3 ? -.2f : 0, scrollOffsetX = i < 3 ? 3.5f : 0, progressTime = 6 };
            stage.UpdateUVScrollLight(ref info, LiveBgColor2Evaluator.NameHash(materials[i].name));
        }
        stage.TickUVScrollLights(6);
        for (int i = 0; i < materials.Length; i++)
        {
            var material = renderers[i].sharedMaterial;
            Assert.That(material.GetFloat("_ColorPower"), Is.EqualTo(i < 3 ? 1 : i == 3 ? 0 : .15f), "group " + i);
            Assert.That(material.GetFloat("_UVScrollX"), Is.EqualTo(i < 3 ? -.2f : 0), "group " + i);
            Assert.That(material.GetFloat("_UVScrollOffsetX"), Is.EqualTo(i < 3 ? 3.5f : 0), "group " + i);
            Assert.That(materials[i].GetFloat("_AppTime"), Is.Zero, "source asset changed");
        }
    }

    Renderer Renderer(GameObject root, string name, params Material[] materials)
    {
        var node = Own(new GameObject(name)); node.transform.SetParent(root.transform, false);
        var renderer = node.AddComponent<MeshRenderer>(); renderer.sharedMaterials = materials;
        return renderer;
    }

    LiveUvScrollLightBinding Binding(params Material[] materials)
    {
        var binding = new LiveUvScrollLightBinding(materials); bindings.Add(binding); return binding;
    }

    [Test]
    public void ExactNamesBindEverySlotButNeverSimilarNamesOrSourceAssets()
    {
        var root = Own(new GameObject("stage"));
        var first = Material("rain"); var second = Material("steel"); var unrelated = Material("rain extra");
        var renderer = Renderer(root, "slots", unrelated, first, second);
        renderer.gameObject.SetActive(false);
        var repeated = Renderer(root, "same source", first);
        var binding = Binding(first, second);
        var visible = new HashSet<Transform>(); binding.Capture(root, visible); binding.Bind();
        Assert.That(binding.GroupCount, Is.EqualTo(2)); Assert.That(binding.TargetCount, Is.EqualTo(3));
        Assert.That(visible.Contains(renderer.transform), Is.True);
        Assert.That(renderer.gameObject.activeSelf, Is.False);
        var info = new UVScrollLightUpdateInfo { color0 = Color.cyan, color1 = Color.white,
            colorPower = .7f, progressTime = 7, scrollSpeedX = -.2f, scrollOffsetX = 3.5f };
        Assert.That(binding.Apply(ref info, LiveBgColor2Evaluator.NameHash(first.name)), Is.True);
        binding.Update(700);
        var slots = renderer.sharedMaterials;
        Assert.That(slots[0], Is.SameAs(unrelated));
        Assert.That(slots[1].name, Is.EqualTo(first.name));
        Assert.That(slots[1].GetFloat("_AppTime"), Is.EqualTo(7));
        Assert.That(repeated.sharedMaterial.GetFloat("_AppTime"), Is.EqualTo(7));
        Assert.That(slots[2].GetFloat("_AppTime"), Is.Zero);
        Assert.That(first.GetFloat("_AppTime"), Is.Zero);
        Assert.That(binding.Apply(ref info, LiveBgColor2Evaluator.NameHash(unrelated.name)), Is.False);
        info.progressTime = 5; binding.Apply(ref info, LiveBgColor2Evaluator.NameHash(first.name)); binding.Update(5);
        Assert.That(slots[1].GetFloat("_AppTime"), Is.EqualTo(5), "Backward seek uses key-relative progress, not global time.");
        binding.Update(900);
        Assert.That(slots[1].GetFloat("_AppTime"), Is.EqualTo(5), "Repeated/paused frames must not accumulate.");
        binding.Dispose();
        Assert.That(renderer.sharedMaterials[1], Is.SameAs(first));
        Assert.That(renderer.sharedMaterials[2], Is.SameAs(second));
        Assert.That(repeated.sharedMaterial, Is.SameAs(first));
        Assert.That(slots[1] == null && slots[2] == null, Is.True);
    }

    [Test]
    public void BorrowedBgColorSlotAndOwnedOtherSlotHaveIndependentLifetimes()
    {
        var root = Own(new GameObject("stage"));
        var first = Material("borrowed rain"); var second = Material("owned steel");
        var renderer = Renderer(root, "shared owners", first, second);
        var colors = new LiveBgColor2Binding(new[] { first }, null, null, null); colorBindings.Add(colors);
        var binding = Binding(first, second);
        colors.Capture(root, null); binding.Capture(root, null);
        colors.Bind(); var borrowed = renderer.sharedMaterial;
        binding.Bind(colors.BorrowOwnedMaterial); var owned = renderer.sharedMaterials[1];
        Assert.That(binding.TargetCount, Is.EqualTo(2));
        Assert.That(renderer.sharedMaterial, Is.SameAs(borrowed));
        binding.Dispose();
        Assert.That(borrowed != null, Is.True);
        Assert.That(renderer.sharedMaterial, Is.SameAs(borrowed));
        Assert.That(renderer.sharedMaterials[1], Is.SameAs(second));
        Assert.That(owned == null, Is.True);
        colors.Dispose();
        Assert.That(renderer.sharedMaterial, Is.SameAs(first));
        Assert.That(borrowed == null, Is.True);
    }

    [Test]
    public void CleanupDoesNotOverwriteAMaterialAssignedByAnotherOwner()
    {
        var root = Own(new GameObject("stage")); var source = Material("rain");
        var renderer = Renderer(root, "renderer", source);
        var binding = Binding(source); binding.Capture(root, null); binding.Bind();
        var owned = renderer.sharedMaterial; var replacement = Material("replacement");
        renderer.sharedMaterial = replacement;
        binding.Dispose(); binding.Dispose();
        Assert.That(renderer.sharedMaterial, Is.SameAs(replacement));
        Assert.That(owned == null, Is.True); Assert.That(source != null, Is.True);
        Assert.That(binding.GroupCount, Is.Zero); Assert.That(binding.TargetCount, Is.Zero);
    }

    [Test]
    public void StageBlinkRegistrationMustBorrowTheUvOwnedMaterial()
    {
        var stageRoot = Own(new GameObject("inactive stage")); stageRoot.SetActive(false);
        var stage = stageRoot.AddComponent<StageController>();
        var root = Own(new GameObject("native blink"));
        var source = Material("native uv"); var renderer = Renderer(root, "light000_fixture", source);
        var binding = Binding(source); binding.Capture(root, null); binding.Bind();
        typeof(StageController).GetField("_uvScrollLightBinding", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(stage, binding);
        var material = renderer.sharedMaterial;
        stage.AddBlinkLightRootObjectArray(0, new[] { root }, "");
        Assert.That(renderer.sharedMaterial, Is.SameAs(material), "Blink must not clone away from the UV controller's live slot.");
        var info = new UVScrollLightUpdateInfo { progressTime = 6, colorPower = .7f, scrollSpeedX = -.2f };
        stage.UpdateUVScrollLight(ref info, LiveBgColor2Evaluator.NameHash(source.name)); stage.TickUVScrollLights(6);
        Assert.That(renderer.sharedMaterial.GetFloat("_AppTime"), Is.EqualTo(6));
        binding.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(source));
    }

    [Test]
    public void NativeMaterialArrayControllerBorrowsRatherThanClonesOrDestroys()
    {
        var material = Material("native_uv_light_borrowed");
        var constructor = typeof(UVScrollLightController).GetConstructor(new[] { typeof(Material[]) });
        Assert.That(constructor, Is.Not.Null);
        var controller = (UVScrollLightController)constructor.Invoke(new object[] { new[] { material } });
        controllers.Add(controller);
        var info = new UVScrollLightUpdateInfo { color0 = Color.cyan, color1 = Color.white, progressTime = 3, colorPower = .3f };
        controller.UpdateInfo(ref info); controller.Update(3);
        Assert.That(material.GetFloat("_AppTime"), Is.EqualTo(3));
        controller.Release();
        Assert.That(material != null, Is.True);
    }
}
