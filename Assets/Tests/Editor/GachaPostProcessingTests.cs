using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.CutIn.Cutt;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GachaPostProcessingTests
{
    [TestCase(1, GachaPostFilmMode.Lerp)]
    [TestCase(2, GachaPostFilmMode.Add)]
    [TestCase(9, GachaPostFilmMode.VignetteScreenBlend)]
    public void ActiveOrdinalsAreTheNativeOverlayEnum(int ordinal, GachaPostFilmMode mode)
    {
        Assert.That((int)mode, Is.EqualTo(ordinal));
    }

    [TestCase(1, true)]
    [TestCase(2, true)]
    [TestCase(4, true)]
    [TestCase(5, true)]
    [TestCase(6, true)]
    [TestCase(9, true)]
    [TestCase(3, false)]
    [TestCase(7, false)]
    [TestCase(8, false)]
    [TestCase(99, false)]
    public void OnlyDecodedColorVariantsAreClaimed(int mode, bool supported)
    {
        var film = Film(mode);
        Assert.That(GachaPostProcessingState.SupportsFilm(film), Is.EqualTo(supported));
        film.inverseVignette = true;
        if (mode == 1 || mode == 2) Assert.That(GachaPostProcessingState.SupportsFilm(film), Is.False);
        film.layerMode = LiveTimelineKeyPostFilmData.LayerMode.UVMovie;
        Assert.That(GachaPostProcessingState.SupportsFilm(film), Is.False);
    }

    [Test]
    public void ColorCorrectionHoldsCurrentCurvesAndEnableButSaturationCanOvershoot()
    {
        var a = Correction(0, 0.4f); var b = Correction(30, 1.6f);
        b._colorCorrectionEnable = false;
        b._colorCorrectionRedChannel = AnimationCurve.Linear(0, 1, 1, 0);
        var sample = GachaPostProcessingState.SampleColorCorrection(a, b, 1.5f);
        Assert.That(sample.Enabled, Is.True);
        Assert.That(sample.Saturation, Is.EqualTo(2.2f).Within(0.00001f));
        Assert.That(sample.Red, Is.SameAs(a._colorCorrectionRedChannel));
        Assert.That(sample.Green, Is.SameAs(a._colorCorrectionGreenChannel));
        Assert.That(sample.Blue, Is.SameAs(a._colorCorrectionBlueChannel));
        var state = new GachaPostProcessingState(); state.SetColorCorrection(sample);
        state.SetColorCorrection(GachaPostProcessingState.SampleColorCorrection(b, null, 0));
        Assert.That(state.ColorCorrection.Enabled, Is.False);
        Assert.That(state.ColorCorrection.Saturation, Is.EqualTo(sample.Saturation));
        Assert.That(state.ColorCorrection.Red, Is.SameAs(sample.Red));
    }

    [Test]
    public void CurveLutUsesNativeIOver256TruncationAndUnwrittenFourthRow()
    {
        var sample = GachaPostProcessingState.SampleColorCorrection(Correction(0, 1), null, 0);
        var pixels = new Color32[256 * 4];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(9, 9, 9, 9);
        GachaPostProcessingState.WriteCurvePixels(sample, pixels);
        foreach (int i in new[] { 0, 1, 64, 128, 255 })
        {
            byte expected = (byte)((float)i / 256 * 255);
            for (int row = 0; row < 3; row++)
                Assert.That(pixels[row * 256 + i], Is.EqualTo(new Color32(expected, expected, expected, 255)));
        }
        Assert.That(pixels[255].r, Is.EqualTo(254), "The native LUT does not sample time=1.");
        for (int i = 768; i < 1024; i++) Assert.That(pixels[i], Is.EqualTo(default(Color32)));
    }

    [Test]
    public void CurvesClampPerChannelAndRetainAuthoredTangents()
    {
        var red = new AnimationCurve(new Keyframe(0, 0, 0.37f, 0.37f), new Keyframe(1, 1, 0.32f, 0.32f));
        var sample = new GachaPostProcessingState.ColorCorrectionSample(true, 1, red,
            AnimationCurve.Linear(0, -2, 1, -2), AnimationCurve.Linear(0, 3, 1, 3));
        var pixels = new Color32[1024];
        GachaPostProcessingState.WriteCurvePixels(sample, pixels);
        float t = 64f / 256;
        float hermite = (-2 * t * t * t + 3 * t * t) + (t * t * t - 2 * t * t + t) * 0.37f
            + (t * t * t - t * t) * 0.32f;
        Assert.That(pixels[64].r, Is.EqualTo((byte)(hermite * 255)));
        Assert.That(pixels[256 + 64].g, Is.Zero);
        Assert.That(pixels[512 + 64].b, Is.EqualTo(255));
        Assert.That(pixels[64].r, Is.Not.EqualTo((byte)(t * 255)));
    }

    [Test]
    public void MissingCurvesAndExclusionLayersNeverFallBackToAnInventedGrade()
    {
        var missing = new GachaPostProcessingState.ColorCorrectionSample(true, 1, null, null, null);
        Assert.That(missing.IsSupported, Is.False);
        Assert.Throws<ArgumentException>(() => GachaPostProcessingState.WriteCurvePixels(missing, new Color32[1024]));
        var curve = AnimationCurve.Linear(0, 0, 1, 1);
        var excluded = new GachaPostProcessingState.ColorCorrectionSample(true, 1, curve, curve, curve, 1);
        var state = new GachaPostProcessingState(); state.SetColorCorrection(excluded);
        Assert.That(state.HasColorCorrection, Is.False);
        state.SetColorCorrection(new GachaPostProcessingState.ColorCorrectionSample(true, 1, curve, curve, curve, 0, true));
        Assert.That(state.HasColorCorrection, Is.False);
    }

    [Test]
    public void IndependentStatesRetainSlotsAndResetWithoutTouchingLiveFilms()
    {
        var a = new GachaPostProcessingState(); var b = new GachaPostProcessingState();
        var live = (PostFilmUpdateInfo[])LiveFilmLayer.Layers.Clone();
        a.SetFilm(2, Film(9)); b.SetFilm(0, Film(1));
        a.SetFilm(0, Film(2)); a.SetFilm(1, Film(5));
        Assert.That((int)a.GetFilm(2).filmMode, Is.EqualTo(9));
        a.Reset();
        Assert.That(a.HasWork, Is.False); Assert.That(b.HasFilm, Is.True);
        Assert.That(LiveFilmLayer.Layers, Is.EqualTo(live));
    }

    [Test]
    public void FilmUniformsKeepFourColorsRawPowerReciprocalScaleAndNativeDepthClip()
    {
        var film = Film(9); film.filmPower = 7.5f; film.FilmScale = new Vector2(2, 0.5f);
        film.depthPower = 3; film.DepthClip = 0.25f; film.RollAngle = 90;
        var block = new MaterialPropertyBlock();
        GachaPostProcessingState.SetFilmProperties(block, film, 1920, 1080);
        Assert.That(block.GetColor("_GachaFilmColor3"), Is.EqualTo(film.color3));
        Assert.That(block.GetVector("_GachaFilmPowerDepth"), Is.EqualTo(new Vector4(7.5f, 3, 1.25f, 0)));
        Assert.That(block.GetVector("_GachaFilmScale"), Is.EqualTo(new Vector4(0.5f, 2, 1, 1)));
        Assert.That(block.GetVector("_GachaFilmRoll").x, Is.EqualTo(1).Within(0.00001f));
        Assert.That(block.GetVector("_GachaFilmRoll").z, Is.EqualTo(16f / 9).Within(0.00001f));
    }

    [Test]
    public void PresentationUsesDestinationInterpolationAndCurrentRgbCurves()
    {
        using (var f = new PresentationFixture())
        {
            var a = Correction(0, 0.2f); var b = Correction(30, 1.4f);
            b._params = new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = 1 } };
            f.Track(5, a, b); f.Evaluate(0.5f);
            Assert.That(f.Presentation.PostProcessing.ColorCorrection.Saturation, Is.EqualTo(0.8f).Within(0.00001f));
            Assert.That(f.Presentation.PostProcessing.ColorCorrection.Red, Is.SameAs(a._colorCorrectionRedChannel));
            f.Evaluate(1);
            Assert.That(f.Presentation.PostProcessing.ColorCorrection.Red, Is.SameAs(b._colorCorrectionRedChannel));
            f.Evaluate(-1);
            Assert.That(f.Presentation.PostProcessing.HasColorCorrection, Is.False);
            f.Evaluate(0.5f);
            Assert.That(f.Presentation.PostProcessing.ColorCorrection.Saturation, Is.EqualTo(0.8f).Within(0.00001f));
            Assert.That(LiveBloomRenderFeature.Dimmer, Is.EqualTo(Color.white));
            Assert.That(LiveBloomRenderFeature.PostVigStrength, Is.Zero);
        }
    }

    [Test]
    public void DisabledCorrectionDoesNotEvaluateAnUnusedInterpolationCurve()
    {
        using (var f = new PresentationFixture())
        {
            f.Track(5, new TimelineKeyPostEffectData(), new TimelineKeyPostEffectData
            {
                _frame = 30, _params = new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = 99 } }
            });
            Assert.DoesNotThrow(() => f.Evaluate(0.5f));
            Assert.That(f.Presentation.PostProcessing.HasColorCorrection, Is.False);
        }
    }

    [Test]
    public void PresentationAdapterRetainsEarlierOptionalThirdSlotOnDirectSeek()
    {
        using (var f = new PresentationFixture())
        {
            f.Track(6,
                new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam> { Param(0), Param(0), Param(9) } },
                new TimelineKeyPostEffectData { _frame = 30, _postFilmParam = new List<PostFilmParam> { Param(1), Param(2) } });
            f.Evaluate(1);
            Assert.That((int)f.Presentation.PostProcessing.GetFilm(0).filmMode, Is.EqualTo(1));
            Assert.That((int)f.Presentation.PostProcessing.GetFilm(1).filmMode, Is.EqualTo(2));
            Assert.That((int)f.Presentation.PostProcessing.GetFilm(2).filmMode, Is.EqualTo(9));
        }
    }

    [Test]
    public void CurveTextureAndScratchDescriptorsMatchNativeNotCameraHdrOrMsaa()
    {
        var texture = GachaPostProcessingState.CreateCurveTexture();
        try
        {
            Assert.That(texture.width, Is.EqualTo(256)); Assert.That(texture.height, Is.EqualTo(4));
            Assert.That(texture.format, Is.EqualTo(TextureFormat.ARGB32));
            Assert.That(texture.mipmapCount, Is.EqualTo(1));
            Assert.That(texture.wrapMode, Is.EqualTo(TextureWrapMode.Clamp));
            Assert.That(texture.filterMode, Is.EqualTo(FilterMode.Bilinear));
        }
        finally { UnityEngine.Object.DestroyImmediate(texture); }
        var input = new RenderTextureDescriptor(319, 181, RenderTextureFormat.ARGBHalf, 24)
        { msaaSamples = 4, bindMS = true, useMipMap = true, autoGenerateMips = true };
        var output = GachaPostProcessingRenderFeature.NativeTarget(input);
        Assert.That(output.width, Is.EqualTo(319)); Assert.That(output.height, Is.EqualTo(181));
        Assert.That(output.graphicsFormat, Is.EqualTo(SystemInfo.GetGraphicsFormat(DefaultFormat.LDR)));
        Assert.That(output.msaaSamples, Is.EqualTo(1)); Assert.That(output.depthBufferBits, Is.Zero);
        Assert.That(output.useMipMap || output.autoGenerateMips || output.bindMS, Is.False);
        Assert.That(input.msaaSamples, Is.EqualTo(4), "Do not change camera settings.");
    }

    [Test]
    public void RuntimeInstallIsCameraScopedOrderedIdempotentAndRestoresFeatureList()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Requires a supported rendering device.");
        using (var f = new PresentationFixture())
        {
            var renderer = f.Camera.GetUniversalAdditionalCameraData().scriptableRenderer;
            if (renderer == null) Assert.Ignore("Requires the project's URP renderer.");
            var list = (List<ScriptableRendererFeature>)typeof(ScriptableRenderer).GetProperty("rendererFeatures",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(renderer);
            var before = list.ToArray();
            Assert.That(f.Presentation.InstallPostProcessing(), Is.True);
            Assert.That(f.Presentation.InstallPostProcessing(), Is.True);
            Assert.That(list.Count, Is.EqualTo(before.Length + 2));
            var added = list.FindAll(x => x is GachaPostProcessingRenderFeature g && g.TargetCamera == f.Camera);
            Assert.That(added.Count, Is.EqualTo(2));
            foreach (GachaPostProcessingRenderFeature feature in added)
            {
                Assert.That(feature.AppliesTo(f.Camera), Is.True);
                Assert.That(feature.AppliesTo(null), Is.False);
                var pass = (ScriptableRenderPass)typeof(GachaPostProcessingRenderFeature).GetField("_pass",
                    BindingFlags.Instance | BindingFlags.NonPublic).GetValue(feature);
                Assert.That(pass.renderPassEvent, Is.EqualTo(RenderPassEvent.BeforeRenderingPostProcessing));
            }
            int composite = list.FindLastIndex(x => x is LiveBloomRenderFeature || x is LiveDofRenderFeature);
            if (composite >= 0) Assert.That(list.IndexOf(added[0]), Is.EqualTo(composite + 1));
            Assert.That(list[list.Count - 1], Is.SameAs(added[1]));
            f.Track(6, new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam> { Param(4), Param(9), Param(6) } });
            f.Track(5, Correction(0, 1)); f.Evaluate(0);
            Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(new[] { false, false, false }), "Never apply a live slot twice.");
            Assert.That(f.Presentation.PostProcessing.HasFilm, Is.True);
            Assert.That(f.Presentation.PostProcessing.HasColorCorrection, Is.True);
            f.Presentation.Dispose(); f.Presentation.Dispose();
            Assert.That(list, Is.EqualTo(before));
        }
    }

    private static TimelineKeyPostEffectData Correction(int frame, float saturation) => new TimelineKeyPostEffectData
    {
        _frame = frame, _colorCorrectionEnable = true, _colorCorrectionSaturation = saturation,
        _colorCorrectionRedChannel = AnimationCurve.Linear(0, 0, 1, 1),
        _colorCorrectionGreenChannel = AnimationCurve.Linear(0, 0, 1, 1),
        _colorCorrectionBlueChannel = AnimationCurve.Linear(0, 0, 1, 1)
    };

    private static PostFilmUpdateInfo Film(int mode) => new PostFilmUpdateInfo
    {
        filmMode = (PostFilmMode)mode, filmPower = 0.8f, DepthClip = 2, FilmScale = Vector2.one,
        color0 = new Color(0.2f, 0.8f, 0.3f, 0.7f), color1 = new Color(0.7f, 0.3f, 0.9f, 0.2f),
        color2 = new Color(0.6f, 0.1f, 0.2f, 0.4f), color3 = new Color(0.1f, 0.6f, 0.4f, 0.9f),
        filmOptionParam = new Vector4(0.7f, 0.4f, 0, 0)
    };

    private static PostFilmParam Param(int mode)
    {
        var f = Film(mode);
        return new PostFilmParam { _blendMode = mode, _postFilmPower = f.filmPower, DepthClip = f.DepthClip,
            FilmScale = f.FilmScale, _postFilmOptionParam = f.filmOptionParam,
            _color = new List<Color> { f.color0, f.color1, f.color2, f.color3 } };
    }

    private sealed class PresentationFixture : IDisposable
    {
        public readonly Camera Camera;
        public readonly Light Light;
        public readonly GachaPresentation Presentation;
        public readonly CutInTimelineData Data = ScriptableObject.CreateInstance<CutInTimelineData>();
        public readonly CutInTimelineWorkSheet Sheet = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>();
        public readonly List<string> Warnings = new List<string>();
        public PresentationFixture()
        {
            Camera = new GameObject("Gacha post test camera").AddComponent<Camera>(); Camera.enabled = false;
            Light = new GameObject("Gacha post test light").AddComponent<Light>(); Light.type = LightType.Directional;
            Presentation = new GachaPresentation(Camera, Warnings.Add, Light);
        }
        public void Track(int type, params TimelineKeyPostEffectData[] keys) => Sheet._postEffectList.Add(
            new TimelinePostEffectData { _keys = new TimelineKeyPostEffectDataList
                { _type = type, thisList = new List<TimelineKeyPostEffectData>(keys) } });
        public void Evaluate(float time) => Presentation.Evaluate(Data, Sheet, time, Array.Empty<UmaContainerCharacter>());
        public void Dispose()
        {
            Presentation.Dispose(); UnityEngine.Object.DestroyImmediate(Camera.gameObject);
            UnityEngine.Object.DestroyImmediate(Light.gameObject); UnityEngine.Object.DestroyImmediate(Data);
            UnityEngine.Object.DestroyImmediate(Sheet);
        }
    }
}
