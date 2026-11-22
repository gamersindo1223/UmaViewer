using System;
using System.Data;
using System.Collections.Generic;
using Gallop.Live;
using static Gallop.Live.Cutt.LiveTimelineDefine;
using System.Reflection;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveCharacterColorRoutingTests
{
    [TestCase("CharaCenter", 1)]
    [TestCase("CharaLeft", 2)]
    [TestCase("CharaRight", 4)]
    [TestCase("CharaBack", 1048568)]
    [TestCase("CharaOther", 1048574)]
    [TestCase("CharaColor", 1048575)]
    public void NativeNamesSelectTheirOwnPositionMasks(string name, int expected)
    {
        Assert.That(LiveCharacterColor.TryGetFlags(LiveBgColor2Evaluator.NameHash(name), 0, out var mask), Is.True);
        Assert.That((int)mask, Is.EqualTo(expected));
        for (int slot = 0; slot < LiveCharaSlots.Count; slot++)
        {
            var info = new BgColor1UpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash(name), CurrentFlags = 0 };
            Assert.That(LiveCharacterColor.Includes(info, slot, 1001, 2), Is.EqualTo((expected & (1 << slot)) != 0));
        }
    }

    [Test]
    public void IdFiltersAreInclusiveOrAndOnlyColorGroupUsesAuthoredFlags()
    {
        var info = new BgColor1UpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash("CharaColor"),
            CurrentFlags = 1, NextFlags = 2, flags = 4, TargetCharaIdArray = new[] { 1001 }, TargetDressIdArray = new[] { 7 } };
        Assert.That(LiveCharacterColor.Includes(info, 0, 1001, 2), Is.True);
        Assert.That(LiveCharacterColor.Includes(info, 0, 1002, 7), Is.True);
        Assert.That(LiveCharacterColor.Includes(info, 0, 1002, 2), Is.False);
        Assert.That(LiveCharacterColor.Includes(info, 1, 1001, 7), Is.False, "Next-only slot is not selected early.");
        info.TimelineNameHash = LiveBgColor2Evaluator.NameHash("CharaRight");
        Assert.That(LiveCharacterColor.Includes(info, 2, 1001, 7), Is.True, "Named group ignores flags.");
        Assert.That(LiveCharacterColor.TryGetFlags(LiveBgColor2Evaluator.NameHash("not a character track"), 0, out _), Is.False);
    }

    [Test]
    public void CharacterEndpointsResolvePerSlotBeforeClampedColorAndUnclampedPower()
    {
        var group = new LiveTimelineBgColor1Data { name = "CharaColor" };
        var current = new LiveTimelineKeyBgColor1Data { frame = 0, color = Color.red, power = .2f, flags = 1,
            ColorType = ColorType.CharacterImageColorMain, vertexColorToonPower = 1, outlineWidthPower = .4f, scale = 2 };
        var next = new LiveTimelineKeyBgColor1Data { frame = 60, color = Color.blue, power = .6f, flags = 2,
            ColorType = ColorType.CharacterImageColorSub, vertexColorToonPower = 3, outlineWidthPower = .8f, scale = 4,
            interpolateType = LiveCameraInterpolateType.Linear };
        var info = LiveBgColor1Evaluator.Evaluate(group, current, next, 30);
        Assert.That(info.CurrentColor, Is.EqualTo(Color.red)); Assert.That(info.NextColor, Is.EqualTo(Color.blue));
        Assert.That(info.CurrentFlags, Is.EqualTo(1)); Assert.That(info.NextFlags, Is.EqualTo(2));
        Assert.That(info.colorPower, Is.EqualTo(.4f).Within(1e-6));
        Assert.That(info.vertexColorToonPower, Is.EqualTo(2)); Assert.That(info.scale, Is.EqualTo(3));
        var calls = new List<int>();
        bool Palette(ColorType type, int slot, out Color value) { calls.Add(slot); value = Color.green; return true; }
        var color = LiveCharacterColor.Evaluate(info, 0, Palette);
        Assert.That(color, Is.EqualTo(Color.Lerp(Color.green, Color.blue, .5f) * info.colorPower));
        Assert.That(calls, Is.EqualTo(new[] { 0 }), "Missing next mask keeps authored next colour instead of looking up a different actor.");
        next.IsSyncBlinkLight = true;
        info = LiveBgColor1Evaluator.Evaluate(group, current, next, 30);
        Assert.That(LiveCharacterColor.Evaluate(info, 0, Palette), Is.EqualTo(Color.green * info.colorPower));
        current.ColorType = next.ColorType = ColorType.Direct; next.IsSyncBlinkLight = false;
        info = LiveBgColor1Evaluator.Evaluate(group, current, next, 30, interpolate: (a, b, f) => 1.5f);
        Assert.That(info.colorPower, Is.EqualTo(.8f).Within(1e-6));
        Assert.That(LiveCharacterColor.Evaluate(info, 0), Is.EqualTo(Color.blue * info.colorPower));
    }

    [Test]
    public void KeyAttributesTargetArraysAndLoadedPowerRetainNativeSemantics()
    {
        var group = JsonUtility.FromJson<LiveTimelineBgColor1Data>(
            "{\"name\":\"CharaColor\",\"_targetCharaIdArray\":[1001],\"_targetDressIdArray\":[7]}");
        Assert.That(group.TargetCharaIdArray, Is.EqualTo(new[] { 1001 }));
        Assert.That(group.TargetDressIdArray, Is.EqualTo(new[] { 7 }));
        var key = new LiveTimelineKeyBgColor1Data { attribute = (LiveTimelineKeyAttribute)(65536 | 131072), power = 2, f32 = 3 };
        Assert.That(key.IsSilhouette && key.IsSyncBlinkLight, Is.True);
        key.IsSilhouette = false; Assert.That(key.IsSyncBlinkLight, Is.True);
        var info = LiveBgColor1Evaluator.Evaluate(group, key, null, 0);
        Assert.That(info.colorPower, Is.EqualTo(3)); Assert.That(key.f32, Is.EqualTo(3));
        Assert.That(info.TargetCharaIdArray, Is.SameAs(group.TargetCharaIdArray));
    }

    [Test]
    public void MaterialPublicationMultipliesRgbaEncodesOutlineAndPreservesOtherOwners()
    {
        var root = new GameObject("colour target");
        try
        {
            var renderer = root.AddComponent<MeshRenderer>(); var block = new MaterialPropertyBlock();
            block.SetFloat("_RimStep", .123f); renderer.SetPropertyBlock(block);
            var info = new BgColor1UpdateInfo { CurrentColor = new Color(.8f, .4f, .2f, .6f), colorPower = .25f,
                toonDarkColor = Color.red, toonBrightColor = Color.blue, vertexColorToonPower = 1.78f,
                outlineWidthPower = .8f, outlineColor = new Color(.1f, .2f, .3f, .8f),
                outlineColorBlend = OutlineColorBlend.Multiply, IsSilhouette = true, Saturation = .7f };
            LiveCharacterColor.Apply(renderer, info, LiveCharacterColor.Evaluate(info, 0), block);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetColor("_CharaColor"), Is.EqualTo(info.CurrentColor * .25f));
            Assert.That(block.GetFloat("_OutlineWidth"), Is.EqualTo(.8f * .325f));
            Assert.That(block.GetColor("_OutlineColor").a, Is.EqualTo(.9f).Within(1e-6));
            Assert.That(block.GetFloat("_VertexColorToonPower"), Is.EqualTo(1.78f));
            Assert.That(block.GetFloat("_Silhouette"), Is.EqualTo(1));
            Assert.That(block.GetFloat("_RimStep"), Is.EqualTo(.123f));
            info.IsSilhouette = false; info.outlineColorBlend = OutlineColorBlend.Blend;
            LiveCharacterColor.Apply(renderer, info, LiveCharacterColor.Evaluate(info, 0), block);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetColor("_OutlineColor").a, Is.EqualTo(.1f).Within(1e-6));
            Assert.That(block.GetFloat("_Silhouette"), Is.Zero);
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void IndexedOverridesReceiveColorWithoutMaskingOtherSlotsOrChannels()
    {
        var root = new GameObject("indexed character colour");
        var shader = Shader.Find("Hidden/InternalErrorShader");
        Assert.That(shader, Is.Not.Null);
        var material = new Material(shader);
        try
        {
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[] { material, material };
            var block = new MaterialPropertyBlock();
            block.SetFloat("_RimStep", .23f); renderer.SetPropertyBlock(block);
            block.Clear(); block.SetFloat("_HightLightParamTest", .61f); renderer.SetPropertyBlock(block, 1);
            var info = new BgColor1UpdateInfo { toonBrightColor = Color.cyan, toonDarkColor = Color.magenta,
                outlineWidthPower = .7f, outlineColor = Color.red, Saturation = .83f };
            LiveCharacterColor.Apply(renderer, info, Color.yellow, block);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat("_RimStep"), Is.EqualTo(.23f));
            Assert.That(block.GetColor("_CharaColor"), Is.EqualTo(Color.yellow));
            renderer.GetPropertyBlock(block, 0);
            Assert.That(block.isEmpty, Is.True, "Absent indexed blocks must remain absent.");
            renderer.GetPropertyBlock(block, 1);
            Assert.That(block.GetFloat("_HightLightParamTest"), Is.EqualTo(.61f));
            Assert.That(block.GetColor("_CharaColor"), Is.EqualTo(Color.yellow));
            Assert.That(block.GetColor("_ToonBrightColor"), Is.EqualTo(Color.cyan));
            Assert.That(renderer.sharedMaterials[0], Is.SameAs(material));
            Assert.That(renderer.sharedMaterials[1], Is.SameAs(material));
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(material); }
    }

    [Test]
    public void NativeDressIdentityComesFromRowsAndAmbiguousSharedCostumesStayUnresolved()
    {
        using (var table = new DataTable())
        {
            foreach (var column in new[] { "id", "chara_id", "body_type", "body_type_sub" }) table.Columns.Add(column, typeof(int));
            var unique = table.Rows.Add(500001, 1001, 101, 2);
            Assert.That(LiveCharacterColor.TryResolveDressId(new[] { unique }, 1001, "02", out int dress), Is.True);
            Assert.That(dress, Is.EqualTo(500001), "Do not synthesize100102 from the character and costume.");
            var common = table.Rows.Add(200, 0, 2, 0);
            Assert.That(LiveCharacterColor.TryResolveDressId(new[] { unique, common }, 1001, "0002_00_00", out dress), Is.True);
            Assert.That(dress, Is.EqualTo(200));
            var ambiguous = table.Rows.Add(201, 0, 2, 0);
            Assert.That(LiveCharacterColor.TryResolveDressId(new[] { common, ambiguous }, 1001, "0002_00_00", out dress), Is.False);
            Assert.That(dress, Is.Zero);
        }
    }

    [Test]
    public void PaletteReadsActualMasterColumnsAndUnknownTypesDoNotInventColor()
    {
        using (var table = new DataTable())
        {
            string[] columns = { "image_color_main", "image_color_sub", "ui_color_main", "ui_color_sub",
                "ui_training_color_1", "ui_training_color_2" };
            foreach (var column in columns) table.Columns.Add(column, typeof(string));
            var row = table.NewRow();
            for (int i = 0; i < columns.Length; i++) row[columns[i]] = (i + 1).ToString("X2") + "8040";
            table.Rows.Add(row);
            for (int i = 0; i < columns.Length; i++)
            {
                Assert.That(LiveCharacterColor.TryReadPalette(row, (ColorType)(i + 1), out var color), Is.True);
                Assert.That(color.r, Is.EqualTo((i + 1) / 255f).Within(1e-6));
            }
            Assert.That(LiveCharacterColor.TryReadPalette(row, (ColorType)99, out _), Is.False);
            Assert.That(Enum.GetValues(typeof(ColorType)).Length, Is.EqualTo(7));
        }
    }

    [Test]
    public void NamedCharacterTracksPublishNativeIdentityPowerAndBackGroup()
    {
        var root = new GameObject("inactive colour dispatch"); root.SetActive(false);
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var control = root.AddComponent<LiveTimelineControl>();
            sheet.bgColor1List = new List<LiveTimelineBgColor1Data>();
            foreach (var name in new[] { "CharaCenter", "CharaLeft", "CharaRight", "CharaBack", "CharaOther", "CharaColor" })
            {
                var keys = new LiveTimelineKeyBgColor1DataList();
                keys.Add(new LiveTimelineKeyBgColor1Data { frame = 0, color = Color.white, power = .1f, flags = 0,
                    vertexColorToonPower = 1.78f, outlineWidthPower = .8f });
                sheet.bgColor1List.Add(new LiveTimelineBgColor1Data { name = name, keys = keys });
            }
            var received = new List<BgColor1UpdateInfo>();
            control.OnUpdateBgColor1 += delegate(ref BgColor1UpdateInfo value) { received.Add(value); };
            typeof(LiveTimelineControl).GetMethod("AlterUpdate_BgColor1", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(control, new object[] { sheet, 0f });
            Assert.That(received.Count, Is.EqualTo(6), "Back/Other must not be silently dropped.");
            for (int i = 0; i < received.Count; i++)
            {
                Assert.That(received[i].TimelineNameHash, Is.EqualTo(LiveBgColor2Evaluator.NameHash(sheet.bgColor1List[i].name)));
                Assert.That(received[i].colorPower, Is.EqualTo(.1f));
                Assert.That(received[i].vertexColorToonPower, Is.EqualTo(1.78f));
                Assert.That(received[i].outlineWidthPower, Is.EqualTo(.8f));
            }
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(sheet); }
    }
}
