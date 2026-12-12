using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using ColorType = Gallop.Live.Cutt.LiveTimelineDefine.ColorType;
using Object = UnityEngine.Object;

// Native contract: October GetBgColor0x4E04E70, GetCharaData0x4E04FE0,
// selected slot0x4D382A0, mob identity0x4D72DDD, main gate0x4DC5DC3, multi gate0x4DD8897.
// Reflection keeps the dispatch regressions compilable before Control/Director integration;
// an absent injection property or ignored palette is a failing assertion, not a skipped test.
public class LiveCameraBackgroundColorTests
{
    private static readonly Color Authored = new Color(.13f, .27f, .41f, .63f);
    private static readonly Color Previous = new Color(.81f, .72f, .53f, .34f);
    private static readonly Color PaletteA = new Color(.24f, .57f, .91f, .46f);
    private static readonly Color PaletteB = new Color(.78f, .31f, .12f, .89f);

    private static LiveTimelineKeyMultiCameraPositionData Key(int mode = 1, int slot = 0, int frame = 0)
    {
        return new LiveTimelineKeyMultiCameraPositionData
        {
            frame = frame, BgColorType = (LiveCameraBgColorType)mode,
            BgColorTargetCharacterIndex = slot, BgColor = Authored,
            attribute = (LiveTimelineKeyAttribute)LiveCameraBackgroundColor.EnableAttribute,
            setType = LiveCameraPositionType.Direct, position = new Vector3(0, 2, -6),
            charaRelativeBase = LiveCharaPositionFlag.Center, nearClip = 1, farClip = 900,
            cullingLayer = (LiveCameraCullingLayer)639, enableMultiCamera = true,
            maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.All, fov = 45,
            lineThickness = .015f, fadeTime = 0
        };
    }

    [TestCase(1, ColorType.CharacterImageColorMain)]
    [TestCase(2, ColorType.CharacterImageColorSub)]
    [TestCase(3, ColorType.CharacterUIColorMain)]
    [TestCase(4, ColorType.CharacterUIColorSub)]
    public void NativeCameraModesMapToMasterPaletteWithoutRgbaOrGammaChanges(int mode, ColorType expected)
    {
        var key = Key(mode, 19);
        var value = new Color(1.5f, -.25f, .3f, .4f);
        int calls = 0;
        bool Lookup(ColorType type, int slot, out Color color)
        {
            calls++;
            Assert.That(type, Is.EqualTo(expected));
            Assert.That(slot, Is.EqualTo(19), "Camera target index is not its relative character mask.");
            color = value; return true;
        }
        Assert.That(LiveCameraBackgroundColor.Resolve(key, Lookup), Is.EqualTo(value));
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(key.BgColor, Is.EqualTo(Authored), "Resolution must not rewrite the worksheet.");
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(5)]
    [TestCase(6)]
    [TestCase(99)]
    public void DirectAndUnknownModesReturnAuthoredColourWithoutLookup(int mode)
    {
        bool Unexpected(ColorType type, int slot, out Color color)
        { color = default; Assert.Fail("Native default branch does not query a palette."); return false; }
        Assert.That(LiveCameraBackgroundColor.Resolve(Key(mode, 3), Unexpected), Is.EqualTo(Authored));
    }

    [TestCase(0, false)]
    [TestCase(0x20000, false)]
    [TestCase(0x80000, false)]
    [TestCase(0x40000, true)]
    [TestCase(0x40001, true)]
    public void BackgroundEnableTestsOnlyItsNativeAttribute(int attribute, bool expected)
    {
        var key = Key(); key.attribute = (LiveTimelineKeyAttribute)attribute;
        Assert.That(LiveCameraBackgroundColor.IsEnabled(key), Is.EqualTo(expected));
        Assert.That(LiveCameraBackgroundColor.IsEnabled(null), Is.False);
        bool Lookup(ColorType type, int slot, out Color color) { color = PaletteA; return true; }
        Assert.That(LiveCameraBackgroundColor.Resolve(key, Lookup), Is.EqualTo(PaletteA),
            "The getter itself is not gated; callers hold the previous camera value when disabled.");
    }

    [Test]
    public void InvalidTargetAndMissingPaletteUseAuthoredFallbackNotPreviousCameraColour()
    {
        int calls = 0;
        bool Missing(ColorType type, int slot, out Color color) { calls++; color = PaletteA; return false; }
        Assert.That(LiveCameraBackgroundColor.Resolve(Key(1, -1), Missing), Is.EqualTo(Authored));
        Assert.That(calls, Is.Zero);
        Assert.That(LiveCameraBackgroundColor.Resolve(Key(1, 99), Missing), Is.EqualTo(Authored));
        Assert.That(calls, Is.EqualTo(1), "Only the selected-array owner knows its upper bound.");
        Assert.That(LiveCameraBackgroundColor.Resolve(Key()), Is.EqualTo(Authored));
        Assert.Throws<ArgumentNullException>(() => LiveCameraBackgroundColor.Resolve(null));
    }

    private static DataTable PaletteTable()
    {
        var table = new DataTable();
        table.Columns.Add("id", typeof(int));
        foreach (string column in new[] { "image_color_main", "image_color_sub", "ui_color_main", "ui_color_sub" })
            table.Columns.Add(column, typeof(string));
        return table;
    }

    [TestCase(ColorType.CharacterImageColorMain, 0x24, 0x80, 0xF0, 0xFF)]
    [TestCase(ColorType.CharacterImageColorSub, 0x9A, 0x2B, 0x3C, 0xFF)]
    [TestCase(ColorType.CharacterUIColorMain, 0xE0, 0x14, 0xB6, 0x80)]
    [TestCase(ColorType.CharacterUIColorSub, 0x0F, 0xA3, 0x21, 0x40)]
    public void ReadsExactlyTheFourNativeMasterColumns(ColorType type, int r, int g, int b, int a)
    {
        using (var table = PaletteTable())
        {
            var row = table.Rows.Add(1234, "2480F0", "9A2B3C", "E014B680", "0FA32140");
            Assert.That(LiveCameraBackgroundColor.TryReadPalette(row, type, out var color), Is.True);
            Assert.That(color.r, Is.EqualTo(r / 255f).Within(1e-6f));
            Assert.That(color.g, Is.EqualTo(g / 255f).Within(1e-6f));
            Assert.That(color.b, Is.EqualTo(b / 255f).Within(1e-6f));
            Assert.That(color.a, Is.EqualTo(a / 255f).Within(1e-6f));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("not-hex")]
    [TestCase("#ABCDEF")]
    public void ExistingInvalidMasterColourReturnsNativeWhiteRatherThanKeyFallback(string text)
    {
        using (var table = PaletteTable())
        {
            var row = table.Rows.Add(1234, text == null ? (object)DBNull.Value : text, "000000", "000000", "000000");
            bool Lookup(ColorType type, int slot, out Color color)
                => LiveCameraBackgroundColor.TryReadPalette(row, type, out color);
            // Installed native UnityPlayer (SHA256:4a17770dea05bc9dfcfe4f94f2e11c3855617dafff441741be022d707a75cd96)
            // 0xEE59D calls0x596050;0x59605D writes out Color32=0xFFFFFFFF before validation.
            // Invalid hex0x5960FE / length0x596177 ->0x5966E4 returns false without another colour write.
            // GameAssembly0x5D3A3B1..0x5D3A41B converts all four bytes to1, overwriting TextUtil's zero init.
            Assert.That(ColorUtility.TryParseHtmlString("#" + text, out var nativeCompatible), Is.False);
            Assert.That(nativeCompatible, Is.EqualTo(Color.white), "The compatible engine must retain the native failed-parser RGBA.");
            Assert.That(Lookup(ColorType.CharacterImageColorMain, 0, out var color), Is.True);
            Assert.That(color, Is.EqualTo(Color.white), "A present malformed master value is not a missing palette row.");
            Assert.That(LiveCameraBackgroundColor.Resolve(Key(), Lookup), Is.EqualTo(Color.white));
        }
    }

    [Test]
    public void MissingRowIsDifferentFromBrokenMasterSchemaAndUnknownMode()
    {
        Assert.That(LiveCameraBackgroundColor.TryReadPalette(null, ColorType.CharacterImageColorMain, out _), Is.False);
        using (var table = new DataTable())
        {
            table.Columns.Add("id", typeof(int)); var row = table.Rows.Add(1);
            Assert.Throws<InvalidOperationException>(() =>
                LiveCameraBackgroundColor.TryReadPalette(row, ColorType.CharacterImageColorMain, out _));
            Assert.That(LiveCameraBackgroundColor.TryReadPalette(row, ColorType.CharacterUITrainingColor1, out _), Is.False);
        }
    }

    [Test]
    public void SelectedSlotsUseCharaIdentityAndMobsUseNativeCharaOneNotMobId()
    {
        using (var table = PaletteTable())
        {
            var player = table.Rows.Add(7123, "2480F0", "000000", "000000", "000000");
            var mobBase = table.Rows.Add(1, "E014B6", "000000", "000000", "000000");
            var cast = new[] { new CharaEntry { Id = 7123, ThemeColor = "FFFFFF" },
                new CharaEntry { Id = 991234, IsMob = true }, null };
            var ids = new List<int>();
            DataRow Master(int id) { ids.Add(id); return id == 7123 ? player : id == 1 ? mobBase : null; }
            Assert.That(LiveCameraBackgroundColor.TryReadSelectedPalette(cast, ColorType.CharacterImageColorMain, 0, Master, out var first), Is.True);
            Assert.That(LiveCameraBackgroundColor.TryReadSelectedPalette(cast, ColorType.CharacterImageColorMain, 1, Master, out var mob), Is.True);
            Assert.That(ids, Is.EqualTo(new[] { 7123, 1 }));
            Assert.That(first.r, Is.EqualTo(0x24 / 255f).Within(1e-6f));
            Assert.That(mob.r, Is.EqualTo(0xE0 / 255f).Within(1e-6f));
            foreach (int invalid in new[] { -1, 2, 3, int.MaxValue })
                Assert.That(LiveCameraBackgroundColor.TryReadSelectedPalette(cast, ColorType.CharacterImageColorMain, invalid, Master, out _), Is.False);
            Assert.That(ids.Count, Is.EqualTo(2), "Invalid/null selected slots must not query another character.");
            Assert.That(LiveCameraBackgroundColor.TryReadSelectedPalette(cast, ColorType.CharacterImageColorMain, 1, id => null, out _), Is.False);
            Assert.That(LiveCameraBackgroundColor.TryReadSelectedPalette(cast, ColorType.CharacterUITrainingColor1, 0, Master, out _), Is.False);
        }
    }

    private static void InjectPalette(LiveTimelineControl control, LiveCharacterColor.PaletteLookup lookup)
    {
        var property = typeof(LiveTimelineControl).GetProperty("CameraBackgroundPaletteLookup", BindingFlags.Instance | BindingFlags.Public);
        Assert.That(property, Is.Not.Null, "Control must bind a selected-cast camera palette callback; a detached helper is not integration.");
        Assert.That(property.PropertyType, Is.EqualTo(typeof(LiveCharacterColor.PaletteLookup)));
        property.SetValue(control, lookup);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void RealMainAndMultiDispatchHoldCurrentPaletteUntilNextKeyAndRewindExactly(bool multi)
    {
        using (var f = new DispatchFixture())
        {
            var first = Key(1, 3); var next = Key(4, 0, 60);
            next.position = new Vector3(6, 4, -8); next.interpolateType = LiveCameraInterpolateType.Linear;
            f.SetKeys(multi, 1, first, next);
            var calls = new List<string>();
            bool Lookup(ColorType type, int slot, out Color color)
            { calls.Add(type + "/" + slot); color = slot == 3 ? PaletteA : PaletteB; return true; }
            InjectPalette(f.Control, Lookup);
            var camera = f.Target(multi, 1);
            f.Dispatch(multi, 30.5f, 0);
            Assert.That(camera.backgroundColor, Is.EqualTo(PaletteA), "Camera colour is not lerped with its pose.");
            Assert.That(calls, Is.EqualTo(new[] { "CharacterImageColorMain/3" }));
            f.Dispatch(multi, 60, 30.5f);
            Assert.That(camera.backgroundColor, Is.EqualTo(PaletteB));
            Assert.That(calls[1], Is.EqualTo("CharacterUIColorSub/0"));
            f.Dispatch(multi, 30.5f, 60);
            Assert.That(camera.backgroundColor, Is.EqualTo(PaletteA));
            f.Dispatch(multi, 30.5f, 30.5f);
            Assert.That(camera.backgroundColor, Is.EqualTo(PaletteA));
            Assert.That(first.BgColor, Is.EqualTo(Authored));
        }
    }

    [TestCase(false, 0, false)]
    [TestCase(false, 0x20000, false)]
    [TestCase(false, 0x40000, true)]
    [TestCase(true, 0, false)]
    [TestCase(true, 0x20000, false)]
    [TestCase(true, 0x40000, true)]
    public void RealCameraDispatchChecksCurrentBackgroundBitIndependentlyOfCulling(bool multi, int attribute, bool enabled)
    {
        using (var f = new DispatchFixture())
        {
            var first = Key(1, 3); first.attribute = (LiveTimelineKeyAttribute)attribute;
            var next = Key(4, 0, 60); next.interpolateType = LiveCameraInterpolateType.Linear;
            f.SetKeys(multi, 1, first, next);
            int calls = 0;
            bool Lookup(ColorType type, int slot, out Color color) { calls++; color = PaletteA; return true; }
            InjectPalette(f.Control, Lookup);
            f.Dispatch(multi, 30, 0);
            Assert.That(f.Target(multi, 1).backgroundColor, Is.EqualTo(enabled ? PaletteA : Previous));
            Assert.That(calls, Is.EqualTo(enabled ? 1 : 0), "A future enabled colour cannot activate this key.");
        }
    }

    [TestCase(false, 0)]
    [TestCase(false, 99)]
    [TestCase(true, 0)]
    [TestCase(true, 99)]
    public void RealDispatchPreservesDirectAndUnknownModeFallbackWithoutPaletteBinding(bool multi, int mode)
    {
        using (var f = new DispatchFixture())
        {
            f.SetKeys(multi, 1, Key(mode));
            f.Dispatch(multi, 0, -1);
            Assert.That(f.Target(multi, 1).backgroundColor, Is.EqualTo(Authored));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void RealDispatchMissingPaletteStillAssignsKeyColourWhileDisabledListHolds(bool multi)
    {
        using (var f = new DispatchFixture())
        {
            var key = Key(3, 99, 10); f.SetKeys(multi, 1, key);
            int calls = 0;
            bool Lookup(ColorType type, int slot, out Color color) { calls++; color = PaletteA; return false; }
            InjectPalette(f.Control, Lookup);
            f.Dispatch(multi, 0, -1);
            Assert.That(f.Target(multi, 1).backgroundColor, Is.EqualTo(Previous));
            Assert.That(calls, Is.Zero);
            f.Dispatch(multi, 10, 9);
            Assert.That(f.Target(multi, 1).backgroundColor, Is.EqualTo(Authored));
            var keys = multi ? (ILiveTimelineKeyDataList)f.Sheet.multiCameraPosKeys[0].keys : f.Sheet.cameraPosKeys;
            keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            f.Target(multi, 1).backgroundColor = Previous;
            f.Dispatch(multi, 20, 19);
            Assert.That(f.Target(multi, 1).backgroundColor, Is.EqualTo(Previous));
            Assert.That(calls, Is.EqualTo(1));
        }
    }

    [Test]
    public void ReorderedSourceIdsKeepIndependentSelectedTargetPalettesAndDoNotTouchMain()
    {
        using (var f = new DispatchFixture())
        {
            f.SetKeys(true, 1, Key(1, 3)); f.SetKeys(true, 0, Key(2, 2));
            var slots = new List<int>();
            bool Lookup(ColorType type, int slot, out Color color)
            { slots.Add(slot); color = slot == 3 ? PaletteA : PaletteB; return true; }
            InjectPalette(f.Control, Lookup);
            f.Dispatch(true, 0, -1);
            Assert.That(f.Target(true, 1).backgroundColor, Is.EqualTo(PaletteA));
            Assert.That(f.Target(true, 0).backgroundColor, Is.EqualTo(PaletteB));
            Assert.That(f.Target(false, 1).backgroundColor, Is.EqualTo(Previous));
            Assert.That(slots, Is.EqualTo(new[] { 3, 2 }));
            Assert.That(f.Target(true, 1).targetTexture, Is.SameAs(MultiCameraCompositeRenderFeature.GetInsetRT(1)));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void LegacyShowcaseAlsoHonoursNativeBackgroundAttribute(bool enabled)
    {
        var instance = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        object previousDirector = instance.GetValue(null);
        using (var f = new DispatchFixture())
        try
        {
            var director = f.Root.AddComponent<Director>();
            var actor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            actor.transform.SetParent(f.Root.transform, false);
            var container = actor.AddComponent<UmaContainerCharacter>();
            director.CharaContainerScript.Add(container);
            instance.SetValue(null, director);
            LiveTimelineControl.UseFaithfulCullMask = false;
            var camera = f.Target(false, 1); camera.transform.position = new Vector3(0, 0, -5);
            camera.transform.LookAt(Vector3.zero);
            var key = Key(1, 3); key.position = camera.transform.position;
            key.cullingLayer = (LiveCameraCullingLayer)632;
            if (!enabled) key.attribute = 0;
            f.SetKeys(false, 1, key);
            int calls = 0;
            bool Lookup(ColorType type, int slot, out Color color) { calls++; color = PaletteA; return true; }
            InjectPalette(f.Control, Lookup);
            f.Dispatch(false, 0, -1);
            Assert.That(MultiCameraCompositeRenderFeature.ShowcaseCamera, Is.SameAs(camera), "Fixture must enter the existing showcase path.");
            Assert.That(camera.backgroundColor, Is.EqualTo(enabled ? PaletteA : Previous));
            Assert.That(calls, Is.EqualTo(enabled ? 1 : 0));
        }
        finally { instance.SetValue(null, previousDirector); }
    }

    private sealed class DispatchFixture : IDisposable
    {
        public readonly GameObject Root;
        public readonly LiveTimelineWorkSheet Sheet;
        public readonly LiveTimelineControl Control;
        private readonly Camera[] _main = new Camera[2];
        private readonly MultiCamera[] _multi = new MultiCamera[2];
        private readonly bool _savedFaithful = LiveTimelineControl.UseFaithfulCullMask;
        private readonly LiveTimelineControl.InsetCamMode _savedMode = LiveTimelineControl.InsetMode;
        private readonly MultiCameraCompositeRenderFeature.InsetState[] _savedInsets;
        private readonly RenderTexture[] _targets, _savedTargets;
        private readonly bool _savedActive = MultiCameraCompositeRenderFeature.Active;
        private readonly Camera _savedMain = MultiCameraCompositeRenderFeature.MainCamera;
        private readonly Camera _savedShowcase = MultiCameraCompositeRenderFeature.ShowcaseCamera;
        private readonly string _savedStatus = MultiCameraCompositeRenderFeature.DebugStatus;

        public DispatchFixture()
        {
            _savedInsets = (MultiCameraCompositeRenderFeature.InsetState[])MultiCameraCompositeRenderFeature.Insets.Clone();
            _targets = (RenderTexture[])typeof(MultiCameraCompositeRenderFeature).GetField("LegacyTargets", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            _savedTargets = (RenderTexture[])_targets.Clone();
            Array.Clear(_targets, 0, _targets.Length);
            Array.Clear(MultiCameraCompositeRenderFeature.Insets, 0, MultiCameraCompositeRenderFeature.Insets.Length);
            MultiCameraCompositeRenderFeature.Active = false;
            MultiCameraCompositeRenderFeature.MainCamera = MultiCameraCompositeRenderFeature.ShowcaseCamera = null;
            LiveTimelineControl.UseFaithfulCullMask = true;
            LiveTimelineControl.InsetMode = LiveTimelineControl.InsetCamMode.Faithful;
            Root = new GameObject("camera background dispatch fixture"); Root.SetActive(false);
            Control = Root.AddComponent<LiveTimelineControl>();
            Sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
            Sheet.targetCameraIndex = 1;
            Sheet.cameraPosKeys = new LiveTimelineKeyCameraPositionDataList();
            Sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
            Sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
            var cache = new CacheCamera[_main.Length];
            for (int i = 0; i < _main.Length; i++)
            {
                var main = new GameObject("main " + i); main.transform.SetParent(Root.transform, false);
                _main[i] = main.AddComponent<Camera>(); _main[i].enabled = false; _main[i].backgroundColor = Previous;
                cache[i] = new CacheCamera(_main[i]);
                var source = new GameObject("source " + i); source.transform.SetParent(Root.transform, false);
                _multi[i] = source.AddComponent<MultiCamera>(); _multi[i].Initialize();
                _multi[i].GetCamera().backgroundColor = Previous;
            }
            typeof(LiveTimelineControl).GetField("_cameraArray", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(Control, cache);
            Control.SetMultiCamera(_multi);
        }

        public Camera Target(bool multi, int index) => multi ? _multi[index].GetCamera() : _main[index];

        public void SetKeys(bool multi, int source, params LiveTimelineKeyMultiCameraPositionData[] keys)
        {
            if (!multi) { foreach (var key in keys) Sheet.cameraPosKeys.Add(key); return; }
            var list = new LiveTimelineKeyMultiCameraPositionDataList();
            foreach (var key in keys) list.Add(key);
            Sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { MultiCameraNo = source, keys = list });
        }

        public void Dispatch(bool multi, float frame, float oldFrame)
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(LiveTimelineControl).GetField("_oldFrame", flags).SetValue(Control, oldFrame);
            var method = typeof(LiveTimelineControl).GetMethod(multi ? "AlterUpdate_MultiCamera" : "AlterUpdate_CameraPos", flags);
            Assert.That(method, Is.Not.Null);
            method.Invoke(Control, new object[] { Sheet, frame });
        }

        public void Dispose()
        {
            try
            {
                Control.TeardownInsetIsolation();
                MultiCameraCompositeRenderFeature.ReleaseAll(); // Only this fixture's targets are installed.
                Object.DestroyImmediate(Root); Object.DestroyImmediate(Sheet);
            }
            finally
            {
                Array.Copy(_savedTargets, _targets, _targets.Length);
                Array.Copy(_savedInsets, MultiCameraCompositeRenderFeature.Insets, _savedInsets.Length);
                MultiCameraCompositeRenderFeature.Active = _savedActive;
                MultiCameraCompositeRenderFeature.MainCamera = _savedMain;
                MultiCameraCompositeRenderFeature.ShowcaseCamera = _savedShowcase;
                MultiCameraCompositeRenderFeature.DebugStatus = _savedStatus;
                LiveTimelineControl.UseFaithfulCullMask = _savedFaithful;
                LiveTimelineControl.InsetMode = _savedMode;
            }
        }
    }
}
