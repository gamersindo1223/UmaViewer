using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Synthetic rigs exercise the public timeline dispatcher, not a replacement pose helper.
// No live, audio clock, scene asset, or model bundle is loaded by this fixture.
public class LiveMultiCameraPoseTests
{
    private GameObject root;
    private Director savedDirector;
    private FieldInfo directorInstance;
    private LiveTimelineControl control;
    private LiveTimelineData data;
    private LiveTimelineWorkSheet sheet;
    private MultiCamera[] sources;
    private Camera main, unrelated;
    private LiveTimelineControl.InsetCamMode savedMode;
    private readonly List<DataTable> heightTables = new List<DataTable>();

    private static readonly Vector3 MainPosition = new Vector3(40, 30, 20);
    private static readonly Vector3 MainScale = new Vector3(2, 3, 4);
    private static readonly Quaternion MainRotation = Quaternion.Euler(12, -23, 34);
    private const float MainFov = 81;

    [SetUp]
    public void SetUp()
    {
        savedMode = LiveTimelineControl.InsetMode;
        LiveTimelineControl.InsetMode = LiveTimelineControl.InsetCamMode.Faithful;
        MultiCameraCompositeRenderFeature.Disable();
        savedDirector = Director.instance;
        directorInstance = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(directorInstance, Is.Not.Null);
        root = new GameObject("Synthetic multicamera pose dispatch") { hideFlags = HideFlags.HideAndDontSave };
        root.SetActive(false);
        var director = root.AddComponent<Director>();
        director.characterCount = 0; // No formation/animation callbacks; locators below only supply heights.
        directorInstance.SetValue(null, director);
        control = root.AddComponent<LiveTimelineControl>();
        director._liveTimelineControl = control;

        sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        sheet.enableAtRuntime = true;
        sheet.SheetType = LiveTimelineDefine.SheetIndex.MainLive;
        sheet.targetCameraIndex = 1;
        sheet.formationOffsetSet = new LiveTimelineFormationOffsetData();
        sheet.cameraSwitcherKeys = new LiveTimelineKeyCameraSwitcherDataList();
        sheet.cameraPosKeys = new LiveTimelineKeyCameraPositionDataList();
        sheet.cameraLookAtKeys = new LiveTimelineKeyCameraLookAtDataList();
        sheet.cameraFovKeys = new LiveTimelineKeyCameraFovDataList();
        sheet.cameraRollKeys = new LiveTimelineKeyCameraRollDataList();
        sheet.multiCameraLayerKeys = new List<LiveTimelineMultiCameraLayerData>();
        sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
        sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
        sheet.globalLightDataLists = new List<LiveTimelineGlobalLightData>();
        sheet.transformList = new List<LiveTimelineTransformData>();
        sheet.objectList = new List<LiveTimelineObjectData>();
        data = ScriptableObject.CreateInstance<LiveTimelineData>();
        data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
        control.data = data;
        control.SelectWorksheet(0);

        main = CreateCamera("Worksheet target camera");
        unrelated = CreateCamera("Other timeline camera");
        unrelated.transform.position = new Vector3(-20, 10, -30);
        unrelated.transform.rotation = Quaternion.Euler(-10, 55, 5);
        unrelated.fieldOfView = 33;
        control.cameraArray[0] = new CacheCamera(unrelated);
        control.cameraArray[1] = new CacheCamera(main);
        // Deliberately different from sheet.targetCameraIndex: copying must target the worksheet cache,
        // not whichever camera the Director currently exposes as its render output.
        typeof(Director).GetField("_mainCameraTransform", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(director, unrelated.transform);
        SetMainSentinel();
        sources = new MultiCamera[4];
        for (int i = 0; i < sources.Length; i++)
        {
            var obj = new GameObject("Source camera " + i);
            obj.transform.SetParent(root.transform, false);
            sources[i] = obj.AddComponent<MultiCamera>();
            sources[i].Initialize();
        }
        control.SetMultiCamera(sources);
    }

    [TearDown]
    public void TearDown()
    {
        if (control != null) control.TeardownInsetIsolation();
        MultiCameraCompositeRenderFeature.ReleaseAll();
        directorInstance?.SetValue(null, savedDirector);
        if (root != null) Object.DestroyImmediate(root);
        if (sheet != null) Object.DestroyImmediate(sheet);
        if (data != null) Object.DestroyImmediate(data);
        foreach (var table in heightTables) table.Dispose();
        heightTables.Clear();
        LiveTimelineControl.InsetMode = savedMode;
    }

    private Camera CreateCamera(string name)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(root.transform, false);
        var camera = obj.AddComponent<Camera>();
        camera.enabled = false;
        return camera;
    }

    private void SetMainSentinel()
    {
        main.transform.position = MainPosition;
        main.transform.rotation = MainRotation;
        main.transform.localScale = MainScale;
        main.fieldOfView = MainFov;
    }

    private static void AssertVector(Vector3 actual, Vector3 expected, string message = null)
    {
        Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00001f), message);
    }

    private static void AssertRotation(Quaternion actual, Quaternion expected, string message = null)
    {
        Assert.That(Quaternion.Angle(actual, expected), Is.LessThan(0.01f), message);
    }

    private void AssertMainSentinel()
    {
        AssertVector(main.transform.position, MainPosition, "main position must not be copied this tick");
        AssertRotation(main.transform.rotation, MainRotation, "main rotation must not be copied this tick");
        Assert.That(main.fieldOfView, Is.EqualTo(MainFov));
        AssertVector(main.transform.localScale, MainScale, "native copy never writes main localScale");
    }

    private void SetClockField(string name, float value)
    {
        var field = typeof(LiveTimelineControl).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, name);
        field.SetValue(control, value);
    }

    private void Dispatch(float frame, float oldFrame)
    {
        // Only clock setup uses reflection. The test invokes the existing public dispatcher, which
        // must run layer -> position -> look-at -> main-copy in its normal order (0x4DDAA80).
        SetClockField("_currentFrame", frame);
        SetClockField("_oldFrame", oldFrame);
        SetClockField("_currentLiveTime", frame / 60f);
        control.AlterLateUpdate();
    }

    private Transform AddHeight(int slot, int height, float animatedScale)
    {
        var table = new DataTable();
        heightTables.Add(table);
        table.Columns.Add("scale", typeof(int));
        var actor = new GameObject("Synthetic height slot " + slot);
        actor.transform.SetParent(root.transform, false);
        actor.transform.localScale = Vector3.one * animatedScale;
        var container = actor.AddComponent<UmaContainerCharacter>();
        container.CharaData = table.Rows.Add(height);
        // Same real-height accessor used in LiveCameraLayerTests, without requiring a character rig.
        var locator = (LiveTimelineCharaLocator)FormatterServices.GetUninitializedObject(typeof(LiveTimelineCharaLocator));
        locator.UmaContainer = container;
        locator.Bones = new Dictionary<string, Transform> { { "Position", actor.transform } };
        locator.liveCharaInitialPosition = Vector3.zero;
        control.liveCharactorLocators[slot] = locator;
        return actor.transform;
    }

    private static LiveTimelineKeyMultiCameraPositionData PositionKey(int frame, Vector3 position, float fov, float roll)
    {
        return new LiveTimelineKeyMultiCameraPositionData
        {
            frame = frame, enableMultiCamera = true, fadeTime = 0,
            maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Right,
            setType = LiveCameraPositionType.Direct, position = position,
            fov = fov, roll = roll, nearClip = 0.1f, farClip = 100,
            cullingLayer = (LiveCameraCullingLayer)127
        };
    }

    private LiveTimelineKeyMultiCameraPositionData AddPair(int cameraNo, Vector3 position, Vector3 target, float roll)
    {
        var key = PositionKey(0, position, 45, roll);
        var posKeys = new LiveTimelineKeyMultiCameraPositionDataList();
        posKeys.Add(key);
        sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { MultiCameraNo = cameraNo, keys = posKeys });
        var lookKeys = new LiveTimelineKeyMultiCameraLookAtDataList();
        lookKeys.Add(new LiveTimelineKeyMultiCameraLookAtData
        {
            frame = 0, lookAtType = LiveCameraLookAtType.Direct, position = target,
            lookAtCharaParts = LiveCameraCharaParts.InitFaceHeight
        });
        // Native position[ordinal].MultiCameraNo owns the destination; look-at IDs are inert.
        sheet.multiCameraLookAtKeys.Add(new LiveTimelineMultiCameraLookAtData { MultiCameraNo = -1, keys = lookKeys });
        return key;
    }

    [Test]
    public void PublicDispatchInterpolatesLoadedHeightRatesWithFractionalDestinationCurve()
    {
        // 0x4DEC257..0x4DEC2CF: divide each physical height by 158, then average loaded slots.
        var actor = AddHeight(0, 142, 7);
        AddHeight(1, 176, 11);
        AddHeight(19, 205, 3);
        AddPair(3, new Vector3(1, 2, -5), new Vector3(4, 3, 7), 27);
        var keys = sheet.multiCameraLookAtKeys[0].keys;
        var first = keys.thisList[0];
        first.lookAtType = LiveCameraLookAtType.Character;
        first.lookAtCharaPos = LiveCharaPositionFlag.Place01 | LiveCharaPositionFlag.Place02 | LiveCharaPositionFlag.Place19;
        first.interpolateType = LiveCameraInterpolateType.Curve;
        first.curve = AnimationCurve.Linear(0, 10, 1, 10); // Not the destination's curve.
        var next = new LiveTimelineKeyMultiCameraLookAtData
        {
            frame = 60, lookAtType = LiveCameraLookAtType.Character,
            lookAtCharaPos = LiveCharaPositionFlag.Place20,
            lookAtCharaParts = LiveCameraCharaParts.InitFaceHeight,
            position = new Vector3(6, 4, 8), interpolateType = LiveCameraInterpolateType.Curve,
            curve = AnimationCurve.Linear(0, 0, 1, 3)
        };
        keys.Add(next);
        sources[0].transform.localScale = new Vector3(2, 4, 6);
        sources[3].transform.localScale = Vector3.one * 9;
        float firstRate = (142f / 158f + 176f / 158f) / 2f;
        float nextRate = 205f / 158f;
        // 0x4DE6980 uses fractional pose time; 0x4DE6D2D..0x4DE6D79 uses its SAME
        // destination ratio for height-rate lerp, without clamping curve overshoot.
        float[] frames = { 15.5f, 30.5f, 30.5f, 0, 60, 15.5f };
        float[] ratios = { 0.775f, 1.525f, 1.525f, 0, 1, 0.775f };
        float oldFrame = -1;
        for (int i = 0; i < frames.Length; i++)
        {
            actor.localScale = Vector3.one * (20 + i); // Animated model size must not affect physical height.
            Dispatch(frames[i], oldFrame);
            float expected = firstRate + (nextRate - firstRate) * ratios[i];
            AssertVector(sources[3].transform.localScale, Vector3.one * expected, "frame " + frames[i]);
            AssertVector(sources[0].transform.localScale, new Vector3(2, 4, 6), "ordinal cache is not destination 3");
            AssertMainSentinel();
            oldFrame = frames[i];
        }
    }

    [TestCase(LiveCameraLookAtType.Direct, LiveCharaPositionFlag.Place01, 1f)]
    [TestCase(LiveCameraLookAtType.Direct, LiveCharaPositionFlag.Place20, 1f)]
    [TestCase(LiveCameraLookAtType.Character, (LiveCharaPositionFlag)0, 1f)]
    [TestCase(LiveCameraLookAtType.Character, (LiveCharaPositionFlag)(-1), 1f)]
    [TestCase(LiveCameraLookAtType.Character, LiveCharaPositionFlag.Place20, 0f)]
    [TestCase(LiveCameraLookAtType.Character, LiveCharaPositionFlag.Place01 | LiveCharaPositionFlag.Place20, 142f / 158f)]
    public void PublicDispatchUsesNativeDirectEmptyAndMissingHeightSemantics(LiveCameraLookAtType type,
        LiveCharaPositionFlag flags, float expectedRate)
    {
        // GetHeightRate0x4E03F10: Direct -> 1. GetHeightRateWithCharacters0x4DEC200:
        // flags <= 0 -> 1, selected-but-missing -> 0, missing slots do not enter the average.
        AddHeight(0, 142, 9);
        var key = AddPair(3, new Vector3(1, 2, -5), new Vector3(4, 3, 7), 29);
        var look = sheet.multiCameraLookAtKeys[0].keys.thisList[0];
        look.lookAtType = type;
        look.lookAtCharaPos = flags;
        sources[3].transform.localScale = Vector3.one * 7;
        Dispatch(0, -1);
        AssertVector(sources[3].transform.localScale, Vector3.one * expectedRate);
        var expectedRotation = Quaternion.LookRotation(look.position - key.position, Vector3.up)
            * Quaternion.Euler(0, 0, key.roll);
        // False layer-height branch 0x4DD80F7 -> 0x4DD83AD -> 0x4DD826C still runs
        // roll0x4DD82CA and localScale0x4DD833A; it only skips the two layer corrections.
        AssertRotation(sources[3].transform.rotation, expectedRotation);
        AssertVector(sources[3].transform.position, key.position);
        AssertMainSentinel();
    }

    [Test]
    public void DestinationNoneHoldsCurrentHeightUntilExactNextKey()
    {
        AddHeight(0, 150, 8);
        AddHeight(1, 180, 12);
        AddPair(3, new Vector3(1, 2, -5), new Vector3(4, 3, 7), 0);
        var keys = sheet.multiCameraLookAtKeys[0].keys;
        var first = keys.thisList[0];
        first.lookAtType = LiveCameraLookAtType.Character;
        first.lookAtCharaPos = LiveCharaPositionFlag.Place01;
        first.interpolateType = LiveCameraInterpolateType.Linear;
        keys.Add(new LiveTimelineKeyMultiCameraLookAtData
        {
            frame = 60, lookAtType = LiveCameraLookAtType.Character,
            lookAtCharaPos = LiveCharaPositionFlag.Place02, lookAtCharaParts = LiveCameraCharaParts.InitFaceHeight,
            position = first.position, interpolateType = LiveCameraInterpolateType.None
        });
        Dispatch(30.5f, -1);
        AssertVector(sources[3].transform.localScale, Vector3.one * (150f / 158f));
        Dispatch(60, 30.5f);
        AssertVector(sources[3].transform.localScale, Vector3.one * (180f / 158f));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FadeBoundaryCopiesRawPositionAndFovButFinalLayerAdjustedRolledRotation(bool enabled)
    {
        AddHeight(0, 190, 7);
        AddHeight(1, 130, 11);
        var first = AddPair(3, new Vector3(1, 2, -6), new Vector3(8, 4, 7), 37);
        first.frame = 10;
        first.fadeTime = 0.059f; // Native floor gives 3 frames: copy boundary is frame 13.
        first.enableMultiCamera = enabled;
        first.updateMainCamera = true;
        first.charaRelativeBase = LiveCharaPositionFlag.Place02;
        var next = PositionKey(20, new Vector3(5, 3, -4), 60, -20);
        next.interpolateType = LiveCameraInterpolateType.Linear;
        sheet.multiCameraPosKeys[0].keys.Add(next);
        var look = sheet.multiCameraLookAtKeys[0].keys.thisList[0];
        look.lookAtCharaPos = LiveCharaPositionFlag.Place01;
        var minimum = new Vector3(0.2f, 0.3f, 0.4f);
        var maximum = new Vector3(1.2f, -0.2f, 0.8f);
        var layers = new LiveTimelineKeyMultiCameraLayerDataList();
        layers.Add(new LiveTimelineKeyMultiCameraLayerData { frame = 0, offsetMinPosition = minimum, offsetMaxPosition = maximum });
        sheet.multiCameraLayerKeys.Add(new LiveTimelineMultiCameraLayerData { MultiCameraNo = 3, keys = layers });
        Vector3 untouchedPosition = unrelated.transform.position;
        Quaternion untouchedRotation = unrelated.transform.rotation;
        Dispatch(12, 11);
        AssertMainSentinel();
        Dispatch(13, 12);

        var rawPosition = Vector3.LerpUnclamped(first.position, next.position, 0.3f);
        float fov = first.fov + (next.fov - first.fov) * 0.3f;
        float roll = first.roll + (next.roll - first.roll) * 0.3f;
        var aim = Quaternion.LookRotation(look.position - rawPosition, Vector3.up);
        var adjustedPosition = rawPosition + aim * minimum;
        var adjustedTarget = look.position + aim * maximum;
        var finalRotation = Quaternion.LookRotation(adjustedTarget - adjustedPosition, Vector3.up)
            * Quaternion.Euler(0, 0, roll);
        // 0x4DD8F09..0x4DD8F2A saves raw CalculateMultiCameraPos + FOV at the crossing.
        // 0x4DD833F..0x4DD835D saves the final rotated inset orientation. 0x4DDAA80
        // copies these three values to sheet.targetCameraIndex, never inset scale/adjusted position.
        AssertVector(sources[3].transform.position, adjustedPosition);
        AssertRotation(sources[3].transform.rotation, finalRotation);
        Assert.That(Vector3.Distance(adjustedPosition, rawPosition), Is.GreaterThan(0.1f));
        AssertVector(main.transform.position, rawPosition);
        AssertRotation(main.transform.rotation, finalRotation);
        Assert.That(main.fieldOfView, Is.EqualTo(fov).Within(0.00001f));
        AssertVector(main.transform.localScale, MainScale);
        AssertVector(unrelated.transform.position, untouchedPosition);
        AssertRotation(unrelated.transform.rotation, untouchedRotation);
        Assert.That(unrelated.fieldOfView, Is.EqualTo(33));
    }

    [TestCase("repeat")]
    [TestCase("later")]
    [TestCase("disabled")]
    [TestCase("absent")]
    public void MainCopySelectionResetsEveryTickIncludingSkippedTracks(string nextTick)
    {
        var key = AddPair(3, new Vector3(1, 2, -6), new Vector3(8, 4, 7), 17);
        key.frame = 10;
        key.fadeTime = 0.059f;
        key.updateMainCamera = true;
        Dispatch(13, 12);
        AssertVector(main.transform.position, key.position, "positive boundary-copy control");
        SetMainSentinel();
        if (nextTick == "disabled") sheet.multiCameraPosKeys[0].keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        if (nextTick == "absent")
        {
            sheet.multiCameraPosKeys.Clear();
            sheet.multiCameraLookAtKeys.Clear();
        }
        // 0x4DDAABE writes selected source = -1 before evaluating each tick. No new
        // crossing means there is no copy, even if a previous source remains active.
        Dispatch(nextTick == "repeat" ? 13 : 14, 13);
        AssertMainSentinel();
    }

    [Test]
    public void DestinationUpdateMainFlagCannotTriggerCopyForCurrentKey()
    {
        var first = AddPair(3, new Vector3(1, 2, -6), new Vector3(8, 4, 7), 17);
        first.frame = 10;
        first.fadeTime = 0.059f;
        first.updateMainCamera = false;
        var next = PositionKey(20, new Vector3(6, 1, -4), 60, -12);
        next.updateMainCamera = true;
        next.interpolateType = LiveCameraInterpolateType.Linear;
        sheet.multiCameraPosKeys[0].keys.Add(next);
        Dispatch(13, 12);
        AssertMainSentinel(); // Crossing occurred, but 0x4DD8F09 checks the CURRENT key's flag.
        Dispatch(20, 19);
        AssertVector(main.transform.position, next.position);
        Assert.That(main.fieldOfView, Is.EqualTo(next.fov));
        var expectedRotation = Quaternion.LookRotation(sheet.multiCameraLookAtKeys[0].keys.thisList[0].position - next.position,
            Vector3.up) * Quaternion.Euler(0, 0, next.roll);
        AssertRotation(main.transform.rotation, expectedRotation);
    }
}
