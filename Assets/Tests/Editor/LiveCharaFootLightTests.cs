using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using FootEasing = Gallop.Live.Cutt.Easing;

public class LiveCharaFootLightTests
{
    [Test]
    public void PayloadUsesTheNativeScalarLayoutAndTransparentReset()
    {
        Assert.That(Marshal.SizeOf<CharaFootLightUpdateInfo>(), Is.EqualTo(32));
        Assert.That(Marshal.OffsetOf<CharaFootLightUpdateInfo>("CharacterIndex").ToInt32(), Is.EqualTo(0));
        Assert.That(Marshal.OffsetOf<CharaFootLightUpdateInfo>("hightMax").ToInt32(), Is.EqualTo(4));
        Assert.That(Marshal.OffsetOf<CharaFootLightUpdateInfo>("lightColor").ToInt32(), Is.EqualTo(8));
        Assert.That(Marshal.OffsetOf<CharaFootLightUpdateInfo>("LightBlendMode").ToInt32(), Is.EqualTo(24));
        Assert.That(Marshal.OffsetOf<CharaFootLightUpdateInfo>("Easing").ToInt32(), Is.EqualTo(28));
        Assert.That(typeof(CharaFootLightUpdateInfo).GetFields().Any(field => field.FieldType.IsArray), Is.False);
        CharaFootLightUpdateInfo.Initialize(out var info);
        AssertReset(info, 0);
    }

    [Test]
    public void AuthoredKeyArraysStayTwentyElementsAndAreNotMutated()
    {
        var key = new LiveTimelineKeyCharaFootLightData();
        Assert.That(key.hightMax.Length, Is.EqualTo(20));
        Assert.That(key.lightColor.Length, Is.EqualTo(20));
        Assert.That(key.LightBlendModeArray.Length, Is.EqualTo(20));
        Assert.That(key.EasingArray.Length, Is.EqualTo(20));
        Assert.That(key.hightMax.All(value => value == 1f), Is.True);
        var keys = new LiveTimelineKeyCharaFootLightDataList();
        key.positionFlag = LiveCharaPositionFlag.Place20;
        key.lightColor[19] = new Color(2f, 3f, 4f, 0.4f);
        keys.Add(key);
        var received = Capture(keys, 0);
        Assert.That(received.Count, Is.EqualTo(20));
        Assert.That(received[19].lightColor, Is.EqualTo(key.lightColor[19]));
        Assert.That(key.lightColor[0], Is.EqualTo(Color.clear));
        Assert.That(key.positionFlag, Is.EqualTo(LiveCharaPositionFlag.Place20));
    }

    [Test]
    public void DispatcherInterpolatesAlphaAndHeightButKeepsCurrentModesAndMask()
    {
        var keys = new LiveTimelineKeyCharaFootLightDataList();
        var current = Key(0, LiveCharaPositionFlag.Place01 | LiveCharaPositionFlag.Place20);
        var next = Key(10, LiveCharaPositionFlag.Place02);
        current.hightMax[19] = 2f;
        next.hightMax[19] = 6f;
        current.lightColor[19] = new Color(2f, 4f, 6f, 0.2f);
        next.lightColor[19] = new Color(6f, 8f, 10f, 0.8f);
        current.LightBlendModeArray[19] = HightLightBlendMode.Multiply;
        next.LightBlendModeArray[19] = HightLightBlendMode.Normal;
        current.EasingArray[19] = FootEasing.EaseOut;
        next.EasingArray[19] = FootEasing.EaseIn;
        next.interpolateType = LiveCameraInterpolateType.Linear;
        keys.Add(current); keys.Add(next);
        var received = Capture(keys, 5);
        Assert.That(received.Count, Is.EqualTo(20));
        Assert.That(received[19].CharacterIndex, Is.EqualTo(19));
        Assert.That(received[19].hightMax, Is.EqualTo(4f));
        Assert.That(received[19].lightColor, Is.EqualTo(new Color(4f, 6f, 8f, 0.5f)));
        Assert.That(received[19].LightBlendMode, Is.EqualTo(HightLightBlendMode.Multiply));
        Assert.That(received[19].Easing, Is.EqualTo(FootEasing.EaseOut));
        AssertReset(received[1], 1); // next's mask must not turn on the current segment
        Assert.That(Capture(keys, 0)[19].lightColor, Is.EqualTo(current.lightColor[19]));
    }

    [Test]
    public void MaskRemovalAndDisabledListsResetEveryActor()
    {
        var keys = new LiveTimelineKeyCharaFootLightDataList();
        var first = Key(0, LiveCharaPositionFlag.Place20);
        first.lightColor[19] = Color.red;
        keys.Add(first); keys.Add(Key(10, 0));
        Assert.That(Capture(keys, 0)[19].lightColor, Is.EqualTo(Color.red));
        var reset = Capture(keys, 10);
        for (int i = 0; i < reset.Count; i++) AssertReset(reset[i], i);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        reset = Capture(keys, 0);
        Assert.That(reset.Count, Is.EqualTo(20));
        for (int i = 0; i < reset.Count; i++) AssertReset(reset[i], i);
    }

    [Test]
    public void EmptyAndNullTracksHoldStateButDisabledEmptyTrackResets()
    {
        Assert.That(Capture(null, 0), Is.Empty);
        var keys = new LiveTimelineKeyCharaFootLightDataList();
        Assert.That(Capture(keys, 0), Is.Empty);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(Capture(keys, 0).Count, Is.EqualTo(20));
        Assert.DoesNotThrow(() => LiveCharaFootLight.Dispatch(keys, 0, null));
    }

    [Test]
    public void ListPlayModeIsNotAnInventedFootLightGate()
    {
        var keys = new LiveTimelineKeyCharaFootLightDataList { playMode = TimelineKeyPlayMode.LightOnly };
        keys.Add(Key(0, LiveCharaPositionFlag.Place01));
        Assert.That(Capture(keys, 0).Count, Is.EqualTo(20));
    }

    [TestCase(-2f, 0.000001f)]
    [TestCase(0f, 0.000001f)]
    [TestCase(0.000001f, 0.000001f)]
    [TestCase(2.5f, 2.5f)]
    public void ShaderParameterUsesBodyWorldYAndNativeEnumPacking(float height, float expectedHeight)
    {
        CharaFootLightUpdateInfo.Initialize(out var info);
        info.hightMax = height;
        info.Easing = FootEasing.EaseOut;
        info.LightBlendMode = HightLightBlendMode.Multiply;
        var actual = LiveCharaFootLight.BuildParameter(-3.75f, info);
        Assert.That(actual, Is.EqualTo(new Vector4(-3.75f, expectedHeight, 2f, 1f)));
    }

    [Test]
    public void ShaderWriteMergesUnrelatedPropertiesAndDoesNotSpawnLights()
    {
        var go = new GameObject("Foot-light block test");
        try
        {
            var renderer = go.AddComponent<MeshRenderer>();
            var block = new MaterialPropertyBlock();
            int sentinel = Shader.PropertyToID("_FootLightTestUnrelated");
            block.SetFloat(sentinel, 17f); renderer.SetPropertyBlock(block);
            CharaFootLightUpdateInfo.Initialize(out var info);
            info.hightMax = 2f; info.lightColor = new Color(4f, 0.2f, 1.5f, 0.37f);
            info.Easing = FootEasing.EaseIn; info.LightBlendMode = HightLightBlendMode.Normal;
            LiveCharaFootLight.Apply(renderer, 1.25f, info, block);
            var result = new MaterialPropertyBlock(); renderer.GetPropertyBlock(result);
            Assert.That(result.GetFloat(sentinel), Is.EqualTo(17f));
            Assert.That(result.GetVector("_HightLightParam"), Is.EqualTo(new Vector4(1.25f, 2f, 1f, 2f)));
            Assert.That(result.GetColor("_HightLightColor"), Is.EqualTo(info.lightColor));
            Assert.That(go.GetComponentsInChildren<Light>(true), Is.Empty);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void ExistingIndexedBlocksReceiveFootStateWithoutCreatingAbsentOverrides()
    {
        var go = new GameObject("Foot-light indexed block ownership test");
        try
        {
            var renderer = go.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMaterials = new Material[2];
            int globalSentinel = Shader.PropertyToID("_FootLightGlobalOwner");
            int slotSentinel = Shader.PropertyToID("_FootLightSlotOwner");
            var scratch = new MaterialPropertyBlock();
            scratch.SetFloat(globalSentinel, 13f); renderer.SetPropertyBlock(scratch);
            scratch.Clear(); scratch.SetFloat(slotSentinel, 27f);
            scratch.SetColor("_HightLightColor", Color.red);
            renderer.SetPropertyBlock(scratch, 0);

            CharaFootLightUpdateInfo.Initialize(out var info);
            info.hightMax = 2f; info.lightColor = Color.cyan;
            LiveCharaFootLight.Apply(renderer, 3f, info, scratch);
            var result = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(result, 0);
            Assert.That(result.GetFloat(slotSentinel), Is.EqualTo(27f));
            Assert.That(result.GetColor("_HightLightColor"), Is.EqualTo(Color.cyan));
            Assert.That(result.GetVector("_HightLightParam"), Is.EqualTo(new Vector4(3f, 2f, 0f, 0f)));
            renderer.GetPropertyBlock(result, 1);
            Assert.That(result.isEmpty, Is.True, "No new slot override may mask the global block");
            renderer.GetPropertyBlock(result);
            Assert.That(result.GetFloat(globalSentinel), Is.EqualTo(13f));
            Assert.That(result.GetFloat(slotSentinel), Is.Zero, "Indexed owner must not leak to the global block");

            CharaFootLightUpdateInfo.Initialize(out info);
            LiveCharaFootLight.Apply(renderer, -2f, info, scratch);
            renderer.GetPropertyBlock(result, 0);
            Assert.That(result.GetFloat(slotSentinel), Is.EqualTo(27f));
            Assert.That(result.GetColor("_HightLightColor"), Is.EqualTo(Color.clear));
            Assert.That(result.GetVector("_HightLightParam"), Is.EqualTo(new Vector4(-2f, 1f, 0f, 0f)));
            renderer.GetPropertyBlock(result, 1);
            Assert.That(result.isEmpty, Is.True);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void ControlSnippetDeliversNativeScalarStateUsingIntegerFrames()
    {
        var go = new GameObject("Foot-light control integration test"); go.SetActive(false);
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var control = go.AddComponent<LiveTimelineControl>();
            sheet.charaFootLightKeys = new LiveTimelineKeyCharaFootLightDataList();
            var current = Key(0, LiveCharaPositionFlag.Place20);
            var next = Key(10, LiveCharaPositionFlag.Place20);
            current.hightMax[19] = 1f; next.hightMax[19] = 11f;
            next.interpolateType = LiveCameraInterpolateType.Linear;
            sheet.charaFootLightKeys.Add(current); sheet.charaFootLightKeys.Add(next);
            var received = new List<CharaFootLightUpdateInfo>();
            control.OnUpdateCharaFootLight += delegate(ref CharaFootLightUpdateInfo info) { received.Add(info); };
            var method = typeof(LiveTimelineControl).GetMethod("AlterUpdate_CharaFootLight", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null);
            method.Invoke(control, new object[] { sheet, 5.9f });
            Assert.That(received.Count, Is.EqualTo(20));
            Assert.That(received[19].hightMax, Is.EqualTo(6f));
        }
        finally { Object.DestroyImmediate(go); Object.DestroyImmediate(sheet); }
    }

    [Test]
    public void DirectorSnippetUsesBodyOriginAndActorIndexWithoutPointLightFallback()
    {
        var root = new GameObject("Foot-light director integration test"); root.SetActive(false);
        try
        {
            var director = root.AddComponent<Director>();
            var actor = new GameObject("Actor"); actor.SetActive(false); actor.transform.SetParent(root.transform, false);
            var container = actor.AddComponent<UmaContainerCharacter>();
            var body = new GameObject("Body"); body.transform.SetParent(actor.transform, false);
            body.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            container.Body = body;
            var renderObject = new GameObject("Renderer"); renderObject.transform.SetParent(actor.transform, false);
            var renderer = renderObject.AddComponent<MeshRenderer>();
            container.Renderers.Add(renderer);
            for (int i = 0; i < 19; i++) director.CharaContainerScript.Add(null);
            director.CharaContainerScript.Add(container);
            CharaFootLightUpdateInfo.Initialize(out var info);
            info.CharacterIndex = 19; info.lightColor = Color.cyan; info.hightMax = 4f;
            var method = typeof(Director).GetMethod("ApplyCharaFootLight", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null);
            method.Invoke(director, new object[] { info });
            var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block);
            Assert.That(block.GetVector("_HightLightParam"), Is.EqualTo(new Vector4(2.5f, 4f, 0f, 0f)));
            Assert.That(block.GetColor("_HightLightColor"), Is.EqualTo(Color.cyan));
            Assert.That(root.GetComponentsInChildren<Light>(true), Is.Empty);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static LiveTimelineKeyCharaFootLightData Key(int frame, LiveCharaPositionFlag mask)
        => new LiveTimelineKeyCharaFootLightData { frame = frame, positionFlag = mask };

    private static List<CharaFootLightUpdateInfo> Capture(LiveTimelineKeyCharaFootLightDataList keys, int frame)
    {
        var result = new List<CharaFootLightUpdateInfo>();
        LiveCharaFootLight.Dispatch(keys, frame, delegate(ref CharaFootLightUpdateInfo info) { result.Add(info); });
        return result;
    }

    private static void AssertReset(CharaFootLightUpdateInfo info, int index)
    {
        Assert.That(info.CharacterIndex, Is.EqualTo(index));
        Assert.That(info.hightMax, Is.EqualTo(1f));
        Assert.That(info.lightColor, Is.EqualTo(Color.clear));
        Assert.That(info.LightBlendMode, Is.EqualTo(HightLightBlendMode.Addition));
        Assert.That(info.Easing, Is.EqualTo(FootEasing.Linear));
    }
}
