using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

// Synthetic values distinguish native branches; they are not authored replacement defaults.
// Uses the project's sequential runner; Unity's bundled NUnit lacks NonParallelizable.
public sealed class LiveMultiCameraBloomTests
{
    private static readonly BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    private static LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData Key(int frame, float weight,
        bool bloom = true, bool diffusion = false)
    {
        return new LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData
        {
            frame = frame,
            attribute = (LiveTimelineKeyAttribute)((bloom ? 0x20000 : 0) | (diffusion ? 0x10000 : 0)),
            bloomDofWeight = weight, threshold = weight + 1, intensity = weight + 2,
            BloomBlurSize = weight + 3, BloomBlendMode = 1,
            diffusionBlurSize = weight + 4, diffusionBright = weight + 5,
            diffusionThreshold = weight + 6, diffusionSaturation = weight + 7,
            diffusionContrast = weight + 8
        };
    }

    private static LiveTimelineMultiCameraPostEffectBloomDiffusionData Group(int cameraNo,
        params LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData[] keys)
    {
        var list = new LiveTimelineKeyMultiCameraPostEffectBloomDiffusionDataList();
        foreach (var key in keys) list.Add(key);
        return new LiveTimelineMultiCameraPostEffectBloomDiffusionData { MultiCameraNo = cameraNo, keys = list };
    }

    [Test]
    public void WorksheetRetainsExactNativeGroupListAndInheritedKeyFields()
    {
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"postEffectBloomDiffusionMultiCameraKeys\":[{\"name\":\"Bloom/Diffusion\",\"MultiCameraNo\":3,\"keys\":{\"_attribute\":1,\"_playMode\":1,\"thisList\":[{\"frame\":12,\"attribute\":196608,\"bloomDofWeight\":0.375,\"diffusionThreshold\":0.125}]}}]}", sheet);
            var group = sheet.postEffectBloomDiffusionMultiCameraKeys[0];
            Assert.That(group.MultiCameraNo, Is.EqualTo(3));
            Assert.That(group.name, Is.EqualTo("Bloom/Diffusion"));
            Assert.That(group.keys.attribute, Is.EqualTo(LiveTimelineKeyDataListAttr.Disable));
            Assert.That(group.keys.playMode, Is.EqualTo(TimelineKeyPlayMode.LightOnly));
            Assert.That(group.keys.thisList[0].bloomDofWeight, Is.EqualTo(.375f));
            Assert.That(group.keys.thisList[0].diffusionThreshold, Is.EqualTo(.125f));
            Assert.That(group.keys.thisList[0].IsEnabledBloom, Is.True);
            Assert.That(group.keys.thisList[0].IsEnabledDiffusion, Is.True);
        }
        finally { Object.DestroyImmediate(sheet); }
    }

    [Test]
    public void NativeDefaultIsNotMainCameraConfigOrFirstAuthoredKey()
    {
        var value = LiveMultiCameraBloomEvaluator.NativeDefault();
        Assert.That(value.IsEnableBloom, Is.False);
        Assert.That(value.isEnabledDiffusion, Is.False);
        Assert.That(value.bloomDofWeight, Is.Zero); // Executable0x511CF3F zeroes +0x54/+0x58.
        Assert.That(value.threshold, Is.EqualTo(.25f));
        Assert.That(value.intensity, Is.EqualTo(.75f));
        Assert.That(value.BloomBlurSize, Is.EqualTo(1f));
        Assert.That(value.BloomBlendMode, Is.EqualTo(1));
        Assert.That(value.diffusionThreshold, Is.Zero);
        Assert.That(value.diffusionBlurSize, Is.EqualTo(1f));
        Assert.That(value.diffusionBright, Is.EqualTo(1f));
        Assert.That(value.diffusionSaturation, Is.EqualTo(1f));
        Assert.That(value.diffusionContrast, Is.EqualTo(1f));
    }

    [TestCase(false, false)]
    [TestCase(false, true)]
    [TestCase(true, false)]
    [TestCase(true, true)]
    public void WeightAlwaysInterpolatesButDiffusionRequiresBothEndpointFlags(bool aOn, bool bOn)
    {
        var a = Key(0, 1, false, aOn);
        var b = Key(20, 5, true, bOn);
        b.BloomBlendMode = 0;
        b.interpolateType = LiveCameraInterpolateType.Linear;
        var value = LiveMultiCameraBloomEvaluator.Sample(a, b, 10);
        Assert.That(value.bloomDofWeight, Is.EqualTo(3f));
        Assert.That(value.threshold, Is.EqualTo(4f));
        Assert.That(value.intensity, Is.EqualTo(5f));
        Assert.That(value.BloomBlurSize, Is.EqualTo(6f));
        Assert.That(value.IsEnableBloom, Is.False);
        Assert.That(value.isEnabledDiffusion, Is.EqualTo(aOn));
        Assert.That(value.BloomBlendMode, Is.EqualTo(1));
        float basis = aOn && bOn ? 3 : 1;
        Assert.That(value.diffusionBlurSize, Is.EqualTo(basis + 4));
        Assert.That(value.diffusionBright, Is.EqualTo(basis + 5));
        Assert.That(value.diffusionThreshold, Is.EqualTo(basis + 6));
        Assert.That(value.diffusionSaturation, Is.EqualTo(basis + 7));
        Assert.That(value.diffusionContrast, Is.EqualTo(basis + 8));
    }

    [Test]
    public void DestinationCurveOvershootsWithoutClampAndNoneHolds()
    {
        var a = Key(0, 1, true, true);
        var b = Key(20, 5, true, true);
        a.interpolateType = LiveCameraInterpolateType.Curve;
        a.curve = AnimationCurve.Linear(0, 20, 1, 20);
        b.interpolateType = LiveCameraInterpolateType.Curve;
        b.curve = AnimationCurve.Linear(0, 0, 1, 3);
        var value = LiveMultiCameraBloomEvaluator.Sample(a, b, 10);
        Assert.That(value.bloomDofWeight, Is.EqualTo(7f).Within(1e-6f));
        Assert.That(value.diffusionBright, Is.EqualTo(12f).Within(1e-6f));
        b.interpolateType = LiveCameraInterpolateType.None;
        Assert.That(LiveMultiCameraBloomEvaluator.Sample(a, b, 10).bloomDofWeight, Is.EqualTo(1f));
    }

    [Test]
    public void GroupsKeepOwnIdsAndLaterDuplicateWinsEvenBeyondCameraCountOrdinal()
    {
        using (var fixture = new DispatchFixture(2))
        {
            fixture.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData>
            {
                Group(1, Key(0, .25f)), Group(0, Key(0, .5f)), Group(1, Key(0, .75f))
            };
            // No matching pose list: effect group IDs alone route the values.
            fixture.Dispatch(0);
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.5f));
            Assert.That(fixture.Value(1).bloomDofWeight, Is.EqualTo(.75f));
            fixture.Sheet.postEffectBloomDiffusionMultiCameraKeys[2].keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            fixture.Dispatch(0);
            Assert.That(fixture.Value(1).bloomDofWeight, Is.EqualTo(.25f));
        }
    }

    [Test]
    public void DisabledMismatchAndMissingCurrentHaveDifferentFamilyControlFlow()
    {
        using (var fixture = new DispatchFixture(2))
        {
            var first = Group(1, Key(10, .25f));
            var later = Group(0, Key(0, .75f));
            fixture.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { first, later };
            fixture.Dispatch(9); // Missing current in first RETURNs, so later has not been delivered.
            Assert.That(fixture.Value(0).IsEnableBloom, Is.False);
            first.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            fixture.Dispatch(9); // List disable CONTINUEs; later is delivered.
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.75f));
            Assert.That(fixture.Value(1).IsEnableBloom, Is.False);
            first.keys.attribute = 0;
            first.keys.playMode = TimelineKeyPlayMode.LightOnly;
            later.keys.thisList[0].bloomDofWeight = .5f;
            fixture.Dispatch(9); // Default play mode mismatch also CONTINUEs.
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.5f));
            first.keys.playMode = TimelineKeyPlayMode.Always;
            fixture.Dispatch(10);
            Assert.That(fixture.Value(1).bloomDofWeight, Is.EqualTo(.25f));
            later.keys.thisList[0].bloomDofWeight = .125f;
            fixture.Dispatch(9); // A rewind before the first key retains BOTH last delivered values.
            Assert.That(fixture.Value(1).bloomDofWeight, Is.EqualTo(.25f));
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.5f));
        }
    }

    [Test]
    public void IntegerFrameRepeatedSeekAndHiddenCameraDoNotRebindOrClearState()
    {
        using (var fixture = new DispatchFixture(1))
        {
            var a = Key(0, 0);
            var b = Key(10, 1);
            b.interpolateType = LiveCameraInterpolateType.Linear;
            fixture.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { Group(0, a, b) };
            foreach (float frame in new[] { 5.9f, 5.9f, 0f, 10f, 2.9f })
            {
                fixture.Dispatch(frame);
                Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(Mathf.Floor(frame) / 10f).Within(1e-6f));
            }
            fixture.Cameras[0].targetTexture = null;
            fixture.Cameras[0].enabled = false;
            fixture.Sheet.postEffectBloomDiffusionMultiCameraKeys = null;
            fixture.Dispatch(9);
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.2f).Within(1e-6f));
            // Bind same owner is not an implicit reset on visibility changes.
            LiveCameraBloomOwner.Bind(fixture.Cameras[0], fixture.Director);
            Assert.That(fixture.Value(0).bloomDofWeight, Is.EqualTo(.2f).Within(1e-6f));
        }
    }

    [Test]
    public void OwnerDisposeRestoresBuiltinPostAndNewOwnerStartsFromNativeDefault()
    {
        var cameraObject = new GameObject("Bloom owner lifetime", typeof(Camera));
        var first = new GameObject("Owner A");
        var second = new GameObject("Owner B");
        bool savedActive = LiveBloomRenderFeature.Active;
        LiveMultiCameraBloomContext context = null;
        try
        {
            var camera = cameraObject.GetComponent<Camera>();
            camera.enabled = false;
            var additional = camera.GetUniversalAdditionalCameraData();
            additional.renderPostProcessing = true;
            context = new LiveMultiCameraBloomContext(first, new[] { camera });
            var value = LiveMultiCameraBloomEvaluator.Sample(Key(0, .75f), null, 0);
            context.Apply(ref value, 0);
            Assert.That(additional.renderPostProcessing, Is.False);
            LiveBloomRenderFeature.Active = true;
            Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(camera, false, out var read, out var owned), Is.True);
            Assert.That(owned, Is.True);
            Assert.That(read.bloomDofWeight, Is.EqualTo(.75f));
            context.Dispose(); context.Dispose();
            Assert.That(additional.renderPostProcessing, Is.True);
            Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(camera, true, out _, out _), Is.False,
                "Released owner marker must not inherit legacy global main-camera bloom.");
            context = new LiveMultiCameraBloomContext(second, new[] { camera });
            Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(camera, false, out read, out owned), Is.True);
            Assert.That(read.IsEnableBloom, Is.False);
            Assert.That(read.bloomDofWeight, Is.Zero);
            Assert.That(read.threshold, Is.EqualTo(.25f));
        }
        finally
        {
            context?.Dispose();
            LiveBloomRenderFeature.Active = savedActive;
            Object.DestroyImmediate(cameraObject); Object.DestroyImmediate(first); Object.DestroyImmediate(second);
        }
    }

    [Test]
    public void DuplicateSourceOrForeignOwnerFailsBeforeChangingAnyCamera()
    {
        var aObject = new GameObject("Unique A", typeof(Camera));
        var bObject = new GameObject("Unique B", typeof(Camera));
        var first = new GameObject("First owner");
        var second = new GameObject("Second owner");
        LiveMultiCameraBloomContext bound = null;
        try
        {
            var a = aObject.GetComponent<Camera>();
            var b = bObject.GetComponent<Camera>();
            a.enabled = b.enabled = false;
            a.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            b.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            Assert.Throws<ArgumentException>(() => new LiveMultiCameraBloomContext(first, new[] { a, a }));
            Assert.That(a.GetComponent<LiveCameraBloomOwner>(), Is.Null);
            Assert.That(a.GetUniversalAdditionalCameraData().renderPostProcessing, Is.True);
            bound = new LiveMultiCameraBloomContext(first, new[] { b });
            var value = LiveMultiCameraBloomEvaluator.Sample(Key(0, .625f), null, 0);
            bound.Apply(ref value, 0);
            Assert.Throws<InvalidOperationException>(() => new LiveMultiCameraBloomContext(second, new[] { a, b }));
            Assert.That(a.GetComponent<LiveCameraBloomOwner>(), Is.Null, "Preflight must run before binding slot0.");
            Assert.That(a.GetUniversalAdditionalCameraData().renderPostProcessing, Is.True);
            Assert.That(b.GetComponent<LiveCameraBloomOwner>().TryGetSnapshot(out var read), Is.True);
            Assert.That(read.bloomDofWeight, Is.EqualTo(.625f));
            Assert.That(b.GetUniversalAdditionalCameraData().renderPostProcessing, Is.False);
            Assert.Throws<InvalidOperationException>(() => new LiveMultiCameraBloomContext(first, new[] { a, b }));
            Assert.That(b.GetComponent<LiveCameraBloomOwner>().TryGetSnapshot(out read), Is.True);
            Assert.That(read.bloomDofWeight, Is.EqualTo(.625f));
        }
        finally
        {
            bound?.Dispose();
            Object.DestroyImmediate(aObject); Object.DestroyImmediate(bObject);
            Object.DestroyImmediate(first); Object.DestroyImmediate(second);
        }
    }

    [Test]
    public void CameraOwnedUniformsDoNotUseLegacyMainFilmOrDimmer()
    {
        var block = new MaterialPropertyBlock();
        var value = LiveMultiCameraBloomEvaluator.Sample(Key(0, .25f, true, true), null, 0);
        var oldDimmer = LiveBloomRenderFeature.Dimmer;
        var oldFilm = LiveBloomRenderFeature.PostVigAdd;
        var oldStrength = LiveBloomRenderFeature.PostVigStrength;
        try
        {
            LiveBloomRenderFeature.Dimmer = Color.black;
            LiveBloomRenderFeature.PostVigAdd = Color.magenta;
            LiveBloomRenderFeature.PostVigStrength = 100;
            LiveBloomRenderFeature.SetCompositeProperties(block, value, true);
            Assert.That(block.GetColor("_DimmerColor"), Is.EqualTo(Color.white));
            Assert.That(block.GetColor("_PostVigAdd"), Is.EqualTo(Color.clear));
            Assert.That(block.GetVector("_PostVigParam"), Is.EqualTo(Vector4.zero));
            Assert.That(block.GetFloat("_bloomDofWeight"), Is.EqualTo(.25f));
            Assert.That(block.GetVector("_ColorParam"), Is.EqualTo(new Vector4(5.25f, 7.25f, 8.25f, 6.25f)));
        }
        finally
        {
            LiveBloomRenderFeature.Dimmer = oldDimmer;
            LiveBloomRenderFeature.PostVigAdd = oldFilm;
            LiveBloomRenderFeature.PostVigStrength = oldStrength;
        }
    }

    private sealed class DispatchFixture : IDisposable
    {
        public readonly GameObject Root;
        public readonly Director Director;
        public readonly LiveTimelineControl Control;
        public readonly LiveTimelineWorkSheet Sheet;
        public readonly LiveTimelineData Data;
        public readonly Camera[] Cameras;
        private readonly bool _savedActive;

        public DispatchFixture(int count)
        {
            _savedActive = LiveBloomRenderFeature.Active;
            Root = new GameObject("Multicamera bloom integration"); Root.SetActive(false);
            Director = Root.AddComponent<Director>();
            Control = Root.AddComponent<LiveTimelineControl>();
            Director._liveTimelineControl = Control;
            Data = ScriptableObject.CreateInstance<LiveTimelineData>();
            Sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
            Data.multiCameraSettings = new LiveTimelineMultiCameraSettings { cameraNum = count };
            Control.data = Data;
            Director.InitializeMultiCamera(Control); // Actual consumer subscription/lifetime integration.
            var sources = (MultiCamera[])typeof(LiveTimelineControl).GetField("_multiCamera", Hidden).GetValue(Control);
            Cameras = new Camera[sources.Length];
            for (int i = 0; i < sources.Length; i++) Cameras[i] = sources[i].GetCamera();
            LiveBloomRenderFeature.Active = true;
        }

        public void Dispatch(float frame)
        {
            var method = typeof(LiveTimelineControl).GetMethod("AlterUpdate_MultiCameraPostEffectBloomDiffusion", Hidden);
            Assert.That(method, Is.Not.Null, "Carrier presence is not runtime dispatch.");
            method.Invoke(Control, new object[] { Sheet, frame });
        }

        public PostEffectUpdateInfo_BloomDiffusion Value(int index)
        {
            Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(Cameras[index], false, out var value, out var owned), Is.True);
            Assert.That(owned, Is.True);
            return value;
        }

        public void Dispose()
        {
            // Inactive fixtures may not receive Unity OnDestroy; explicitly cover the real hook.
            typeof(Director).GetMethod("OnDestroy", Hidden).Invoke(Director, null);
            Object.DestroyImmediate(Root); Object.DestroyImmediate(Sheet); Object.DestroyImmediate(Data);
            LiveBloomRenderFeature.Active = _savedActive;
        }
    }
}
