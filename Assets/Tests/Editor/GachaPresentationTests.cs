using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.CutIn.Cutt;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class GachaPresentationTests
{
    [TestCase(false, false, false, false)]
    [TestCase(true, false, false, true)]
    [TestCase(false, true, false, true)]
    [TestCase(true, true, false, true)]
    [TestCase(false, false, true, false)]
    [TestCase(true, false, true, false)]
    [TestCase(false, true, true, false)]
    [TestCase(true, true, true, false)]
    public void NativeLightFlagsAreCommandsWithDisableLast(bool initial, bool enable, bool disable, bool expected)
    {
        Assert.That(GachaPresentation.ReduceLightActive(initial, enable, disable), Is.EqualTo(expected));
    }

    [Test]
    public void LightHistoryPreservesNoOpKeysAndReconstructsBackwardSeeks()
    {
        var initial = new GachaPresentation.LightState(true, Quaternion.identity, Color.white);
        var keys = new[]
        {
            new TimelineKeyLightData { _frame = 0, _color = C(Color.red), _angle = V(new Vector3(10, 20, 30)) },
            new TimelineKeyLightData { _frame = 10, _isDisable = true },
            new TimelineKeyLightData { _frame = 20, _color = C(Color.black, false) },
            new TimelineKeyLightData { _frame = 30, _isEnable = true }
        };
        Assert.That(GachaPresentation.SampleLight(initial, keys, 25f / 30).Active, Is.False);
        Assert.That(GachaPresentation.SampleLight(initial, keys, 1).Active, Is.True);
        var rewind = GachaPresentation.SampleLight(initial, keys, 5f / 30);
        Assert.That(rewind.Active, Is.True);
        Assert.That(rewind.Color, Is.EqualTo(Color.red));
        Assert.That(Quaternion.Angle(rewind.Rotation, Quaternion.Euler(10, 20, 30)), Is.LessThan(0.001f));
        Assert.That(GachaPresentation.SampleLight(initial, keys, -1).Color, Is.EqualTo(initial.Color));
    }

    [Test]
    public void LightInterpolationUsesDestinationValidityButRawEndpoints()
    {
        var initial = new GachaPresentation.LightState(true, Quaternion.identity, Color.green);
        var current = new TimelineKeyLightData { _frame = 0, _color = C(Color.red, false), _angle = V(Vector3.zero, false) };
        var next = new TimelineKeyLightData { _frame = 30, _isDisable = true, _params = Linear(),
            _color = C(Color.blue), _angle = V(new Vector3(0, 90, 0)) };
        var sample = GachaPresentation.SampleLight(initial, new[] { current, next }, 0.5f);
        Assert.That(sample.Active, Is.True, "The destination disable is not an interpolated command.");
        Assert.That(sample.Color, Is.EqualTo(Color.Lerp(Color.red, Color.blue, 0.5f)));
        Assert.That(Quaternion.Angle(sample.Rotation, Quaternion.Euler(0, 45, 0)), Is.LessThan(0.001f));
        next._color._isValid = false;
        Assert.That(GachaPresentation.SampleLight(initial, new[] { current, next }, 0.5f).Color, Is.EqualTo(Color.green));
    }

    [Test]
    public void InterpolatedLightKeyDoesNotReissueItsCurrentEnableCommand()
    {
        var initial = new GachaPresentation.LightState(false, Quaternion.identity, Color.green);
        var current = new TimelineKeyLightData { _frame = 0, _isEnable = true, _color = C(Color.red) };
        var next = new TimelineKeyLightData { _frame = 30, _params = Linear(), _color = C(Color.blue) };
        Assert.That(GachaPresentation.SampleLight(initial, new[] { current, next }, 0.5f).Active, Is.False,
            "0x48B0D60 creates an interpolated key with both command flags false.");
        next._params[0]._interpolateType = 0;
        Assert.That(GachaPresentation.SampleLight(initial, new[] { current, next }, 0.5f).Active, Is.True);
    }

    [Test]
    public void DuplicateLightFramesOnlyEvaluateTheLastKey()
    {
        var initial = new GachaPresentation.LightState(true, Quaternion.identity, Color.green);
        var keys = new[] { new TimelineKeyLightData { _frame = 0, _isDisable = true },
            new TimelineKeyLightData { _frame = 0 } };
        Assert.That(GachaPresentation.SampleLight(initial, keys, 0).Active, Is.True);
    }

    [TestCase(true, true, 6f, true)]
    [TestCase(false, true, 6.5f, true)]
    [TestCase(true, false, 2.5f, false)]
    [TestCase(false, false, 3f, false)]
    public void CharacterValidityUsesDestinationAndNativeDefaultsPerEndpoint(bool a, bool b, float expected, bool valid)
    {
        var sample = GachaPresentation.SampleCharacterParameter(new KeyFloat { _isValid = a, _value = 2 },
            new KeyFloat { _isValid = b, _value = 10 }, true, 0.5f, 3);
        Assert.That(sample.Value, Is.EqualTo(expected));
        Assert.That(sample.IsValid, Is.EqualTo(valid));
    }

    [Test]
    public void CharacterTypesClampOvershootAndUseDefaultsNotInvalidPayloads()
    {
        var scalar = GachaPresentation.SampleCharacterParameter(new KeyFloatSlider { _isValid = true, _value = 1 },
            new KeyFloatSlider { _isValid = true, _value = 4 }, true, 2, 7);
        Assert.That(scalar.Value, Is.EqualTo(4));
        var color = GachaPresentation.SampleCharacterParameter(C(Color.red, false), C(Color.blue), true, 0.5f, Color.white);
        Assert.That(color.Value, Is.EqualTo(Color.Lerp(Color.white, Color.blue, 0.5f)));
        var vector = GachaPresentation.SampleCharacterParameter(V(Vector3.one), V(Vector3.zero, false), true, -1, Vector3.right);
        Assert.That(vector.Value, Is.EqualTo(Vector3.one));
        Assert.That(vector.IsValid, Is.False);
        Assert.That(GachaPresentation.SampleCharacterParameter((KeyFloat)null, null, false, 0, 9).Value, Is.EqualTo(9));
        Assert.That(GachaPresentation.SampleCharacterParameter(C(Color.clear), C(Color.white), false, 1, Color.red).Value, Is.EqualTo(Color.clear));
    }

    [Test]
    public void CutInFaceLightAdds180XAndFaceTraceOnlyThenUsesHeadRotation()
    {
        var angles = new Vector3(17, -31, 8); var head = Quaternion.Euler(2, 70, 11);
        var adjusted = angles; adjusted.x += 180;
        var direction = Quaternion.Euler(adjusted) * Vector3.forward;
        AssertVector(GachaPresentation.ResolveCharacterLightDirection(1, angles, head, Vector3.up), direction);
        AssertVector(GachaPresentation.ResolveCharacterLightDirection(2, angles, head, Vector3.up), head * direction);
        AssertVector(GachaPresentation.ResolveCharacterLightDirection(0, angles, head, Vector3.up), Vector3.up);
    }

    [Test]
    public void FilmRetainsFourColorsAndUsesNativeMixedClamping()
    {
        var a = Film(5, 1); var b = Film(9, 3); b._inverseVignette = true;
        a._color = new List<Color> { Color.red, Color.green, Color.blue, Color.black };
        b._color = new List<Color> { Color.green, Color.blue, Color.white, Color.red };
        a._depthPower = 2; b._depthPower = 6; a.DepthClip = 1; b.DepthClip = 2;
        a.RollAngle = 10; b.RollAngle = 30; a.FilmScale = Vector2.one; b.FilmScale = Vector2.one * 3;
        a._postFilmOffsetParam = Vector2.one; b._postFilmOffsetParam = Vector2.one * 2;
        a._postFilmOptionParam = Vector4.zero; b._postFilmOptionParam = Vector4.one;
        var s = GachaPresentation.SampleFilm(a, b, 1.5f);
        Assert.That((int)s.filmMode, Is.EqualTo(5)); Assert.That(s.inverseVignette, Is.False);
        Assert.That(s.color0, Is.EqualTo(Color.LerpUnclamped(a._color[0], b._color[0], 1.5f)));
        Assert.That(s.color1, Is.EqualTo(Color.LerpUnclamped(a._color[1], b._color[1], 1.5f)));
        Assert.That(s.color2, Is.EqualTo(Color.LerpUnclamped(a._color[2], b._color[2], 1.5f)));
        Assert.That(s.color3, Is.EqualTo(Color.LerpUnclamped(a._color[3], b._color[3], 1.5f)));
        Assert.That(s.filmPower, Is.EqualTo(4)); Assert.That(s.depthPower, Is.EqualTo(8));
        Assert.That(s.DepthClip, Is.EqualTo(2.5f)); Assert.That(s.RollAngle, Is.EqualTo(40));
        Assert.That(s.FilmScale, Is.EqualTo(Vector2.one * 4));
        Assert.That(s.filmOffsetParam, Is.EqualTo(Vector2.one * 2.5f));
        Assert.That(s.filmOptionParam, Is.EqualTo(Vector4.one), "Only the option Vector4 clamps its ratio.");
    }

    [Test]
    public void FilmRejectsMissingAuthoredColorsRatherThanInventingClearCorners()
    {
        Assert.Throws<ArgumentException>(() => GachaPresentation.SampleFilm(
            new PostFilmParam { _blendMode = 5, _color = new List<Color> { Color.red } }, null, 0));
    }

    [TestCase(0, 2f, 1f, false)]
    [TestCase(3, 0f, 0f, true)]
    [TestCase(4, 0f, 0f, true)]
    [TestCase(5, 0f, 1f, false)]
    [TestCase(6, 0f, 0f, true)]
    [TestCase(7, 0f, 1f, true)]
    [TestCase(7, 1f, 0f, false)]
    [TestCase(9, 10f, 1f, true)]
    public void FilmValidityMatchesNativeRatherThanPowerOnly(int mode, float power, float alpha, bool expected)
    {
        Assert.That(GachaPresentation.IsFilmActive(new PostFilmUpdateInfo { filmMode = (PostFilmMode)mode,
            filmPower = power, color0 = new Color(0, 0, 0, alpha) }), Is.EqualTo(expected));
    }

    [Test]
    public void BloomInterpolatesAllNumericsAndHoldsCurrentFlagsAndMode()
    {
        using (var f = new Fixture())
        {
            var a = Bloom(0, 1); var b = Bloom(30, 3); b._params = Linear();
            b._bloomEnable = false; b._diffusion = false; b.BloomBlendMode = 7;
            f.Track(3, a, b); f.Evaluate(0.5f);
            Assert.That(LiveBloomRenderFeature.Threshold, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.Intensity, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.BlurSize, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.DiffThreshold, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.DiffBlurSize, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.DiffBright, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.DiffSat, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.DiffContrast, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.BloomDofWeight, Is.EqualTo(2));
            Assert.That(LiveBloomRenderFeature.BloomEnabled, Is.True);
            Assert.That(LiveBloomRenderFeature.DiffusionEnabled, Is.True);
            Assert.That(LiveBloomRenderFeature.BlendMode, Is.Zero);
            f.Evaluate(1); Assert.That(LiveBloomRenderFeature.BloomEnabled, Is.False);
            Assert.That(LiveBloomRenderFeature.Intensity, Is.EqualTo(2), "Native disabled key retains inactive values.");
        }
    }

    [Test]
    public void PostCurvesCanOvershootWhileCharacterParametersClampAndUseDestinationSetting()
    {
        using (var f = new Fixture())
        {
            var a = Bloom(0, 1); var b = Bloom(30, 3);
            b._params = new List<InterpolateParameter> { new InterpolateParameter
                { _interpolateType = 2, _curve = AnimationCurve.Linear(0, 0, 1, 3) } };
            f.Track(3, a, b); f.Evaluate(0.5f);
            Assert.That(LiveBloomRenderFeature.Intensity, Is.EqualTo(4).Within(0.00001f));
            var scalar = GachaPresentation.SampleCharacterParameter(S(1), S(3), true, 1.5f, 0);
            Assert.That(scalar.Value, Is.EqualTo(3));
        }
    }

    [Test]
    public void PresentationNativeCallersPassZeroCurTimeToTimeUpdateCurves()
    {
        using (var f = new Fixture())
        {
            var a = Bloom(0, 1); var b = Bloom(30, 3); b._params = Linear();
            b._params[0]._isUseTimeUpdate = true;
            f.Track(3, a, b); f.Evaluate(0.5f);
            Assert.That(LiveBloomRenderFeature.Intensity, Is.EqualTo(1));
        }
    }

    [Test]
    public void AllFilmSlotsUpdateAndUnsupportedScreenBlendRemainsExplicit()
    {
        using (var f = new Fixture())
        {
            f.Track(6, new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam>
                { Film(4, 0), Film(9, 10), Film(6, 0) } });
            f.Evaluate(0);
            Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(new[] { true, false, true }));
            Assert.That((int)LiveFilmLayer.Layers[1].filmMode, Is.EqualTo(9));
            Assert.That(LiveFilmLayer.Layers[1].color3, Is.EqualTo(Color.magenta));
            Assert.That(f.Warnings.Exists(x => x.Contains("not rendered by LiveFilmLayer: 9")), Is.True);
            int warnings = f.Warnings.Count; f.Evaluate(0.1f);
            Assert.That(f.Warnings.Count, Is.EqualTo(warnings), "Warnings must not grow every evaluation.");
        }
    }

    [Test]
    public void MissingTracksDoNotClearUnrelatedFilmSlotsAndCutSwitchResetsThem()
    {
        using (var f = new Fixture())
        {
            f.Evaluate(0);
            LiveFilmLayer.Set(2, GachaPresentation.SampleFilm(Film(4, 0), null, 0));
            f.Evaluate(0.1f);
            Assert.That(LiveFilmLayer.Enabled[2], Is.True);
            var next = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>();
            try
            {
                f.Presentation.Evaluate(f.Data, next, 0, Array.Empty<UmaContainerCharacter>());
                Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(new[] { false, false, false }));
            }
            finally { UnityEngine.Object.DestroyImmediate(next); }
        }
    }

    [Test]
    public void DirectSeekRetainsOptionalThirdFilmSlotFromAnEarlierKey()
    {
        using (var f = new Fixture())
        {
            f.Track(6,
                new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam> { Film(0, 0), Film(0, 0), Film(4, 0) } },
                new TimelineKeyPostEffectData { _frame = 30, _postFilmParam = new List<PostFilmParam> { Film(0, 0), Film(0, 0) } });
            f.Evaluate(1);
            Assert.That(LiveFilmLayer.Enabled[2], Is.True);
            Assert.That((int)LiveFilmLayer.Layers[2].filmMode, Is.EqualTo(4));
        }
    }

    [Test]
    public void LaterMissingFilmSlotCannotOverwriteAnEarlierTracksCurrentUploadWithHistory()
    {
        using (var f = new Fixture())
        {
            f.Track(6, new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam> { Film(0, 0), Film(0, 0), Film(5, 0.7f) } });
            f.Track(6,
                new TimelineKeyPostEffectData { _postFilmParam = new List<PostFilmParam> { Film(0, 0), Film(0, 0), Film(4, 0) } },
                new TimelineKeyPostEffectData { _frame = 30, _postFilmParam = new List<PostFilmParam> { Film(0, 0), Film(0, 0) } });
            f.Evaluate(1);
            Assert.That((int)LiveFilmLayer.Layers[2].filmMode, Is.EqualTo(5));
            Assert.That(LiveFilmLayer.Layers[2].filmPower, Is.EqualTo(0.7f));
        }
    }

    [Test]
    public void UnsupportedOrDisabledChannelsDoNotEvaluateUnusedInterpolation()
    {
        using (var f = new Fixture())
        {
            var future = new TimelineKeyPostEffectData { _frame = 30, _params = new List<InterpolateParameter>
                { new InterpolateParameter { _interpolateType = 99 } } };
            f.Track(9, new TimelineKeyPostEffectData(), future);
            f.Track(3, new TimelineKeyPostEffectData(), future);
            Assert.DoesNotThrow(() => f.Evaluate(0.5f));
            Assert.That(f.Warnings.Exists(x => x.Contains("channel not yet implemented: 9")), Is.True);
        }
    }

    [Test]
    public void DisabledFadeDoesNotUploadTransparentAndRewindRestoresInitialState()
    {
        using (var f = new Fixture())
        {
            f.Track(1, new TimelineKeyPostEffectData { _frame = 10, _fadeEnable = true, _fadeColor = Color.red },
                new TimelineKeyPostEffectData { _frame = 20, _fadeEnable = false });
            f.Evaluate(20f / 30); // Direct seek must reconstruct the earlier enabled upload.
            Assert.That(f.Camera.GetComponentInChildren<Image>().color, Is.EqualTo(Color.red));
            f.Evaluate(0);
            Assert.That(f.Camera.GetComponentInChildren<Image>().color, Is.EqualTo(Color.clear));
        }
    }

    [Test]
    public void DofUsesAuthoredPointFocusAndNativeSmoothnessMinimum()
    {
        using (var f = new Fixture())
        {
            f.Camera.nearClipPlane = 0.3f; f.Camera.farClipPlane = 100;
            f.Data.maxForcalSize = 30; // Authored Cheval worksheet maximum; auto-disable remains a reported gap.
            f.Track(2, new TimelineKeyPostEffectData { _dofEnable = true, _dofQuality = 1, DofBlurType = 1,
                _dofFocalType = 2, _dofFocalTarget = 10, _dofFocalSize = 5, _dofMaxBlurSpread = 0.25f,
                _dofSmoothness = 0, _dofForegroundSize = 0 });
            f.Evaluate(0);
            Assert.That(LiveDofRenderFeature.Active, Is.True);
            Assert.That(LiveDofRenderFeature.FocusDistance, Is.EqualTo(9.7f).Within(0.00001f));
            Assert.That(LiveDofRenderFeature.FocalSize, Is.EqualTo(5));
            Assert.That(LiveDofRenderFeature.Smoothness, Is.EqualTo(0.1f));
            Assert.That(LiveDofRenderFeature.BlurSpread, Is.EqualTo(0.25f));
            Assert.That(f.Warnings.Exists(x => x.Contains("quality path")), Is.True);
        }
    }

    [Test]
    public void DofPositionFocusUsesCameraDepthNotDistanceAndUnsupportedFocusIsNotSubstituted()
    {
        using (var f = new Fixture())
        {
            var key = new TimelineKeyPostEffectData { _dofEnable = true, _dofQuality = 1, DofBlurType = 1,
                _dofFocalType = 1, _dofFocalPosition = new Vector3(50, 0, 4), _dofFocalSize = 2,
                _dofMaxBlurSpread = 1, _dofSmoothness = 0.5f };
            f.Track(2, key); f.Evaluate(0);
            Assert.That(LiveDofRenderFeature.FocusDistance, Is.EqualTo(4).Within(0.00001f));
            key._dofFocalType = 0; f.Evaluate(1);
            Assert.That(LiveDofRenderFeature.Active, Is.False);
            Assert.That(f.Warnings.Exists(x => x.Contains("character-index")), Is.True);
        }
    }

    [Test]
    public void HeightFogUsesAuthoredModeAndCombinedDistanceFogRemainsUnsupported()
    {
        using (var f = new Fixture())
        {
            var a = new TimelineKeyPostEffectData { HeightFog = true, SceneFogMode = 3, FogHeight = 2,
                FogHeightDensity = 1, FogColor = Color.red, SceneFogDensity = 0.1f, SceneFogEnd = 100 };
            var b = new TimelineKeyPostEffectData { _frame = 30, _params = Linear(), HeightFog = true,
                DistanceFog = true, SceneFogMode = 1, FogHeight = 4, FogHeightDensity = 3,
                FogColor = Color.blue, SceneFogDensity = 0.3f, SceneFogEnd = 200 };
            f.Track(7, a, b); f.Evaluate(0.5f);
            Assert.That(GlobalFogRenderFeature.Active, Is.True);
            Assert.That(GlobalFogRenderFeature.FogMode, Is.EqualTo(3));
            Assert.That(GlobalFogRenderFeature.Height, Is.EqualTo(3));
            Assert.That(GlobalFogRenderFeature.FogColor, Is.EqualTo(Color.Lerp(Color.red, Color.blue, 0.5f)));
            f.Evaluate(1); Assert.That(GlobalFogRenderFeature.Active, Is.False);
            Assert.That(f.Warnings.Exists(x => x.Contains("height+distance")), Is.True);
        }
    }

    [Test]
    public void ColorCorrectionIsExplicitlyUnsupportedNotAPostGradeApproximation()
    {
        using (var f = new Fixture())
        {
            f.Track(5, new TimelineKeyPostEffectData { _colorCorrectionEnable = true, _colorCorrectionSaturation = 1.1f });
            f.Evaluate(0);
            Assert.That(f.Warnings.Exists(x => x.Contains("current-key RGB curves")), Is.True);
            Assert.That(LiveBloomRenderFeature.Dimmer, Is.EqualTo(Color.white));
            Assert.That(LiveBloomRenderFeature.PostVigStrength, Is.Zero);
        }
    }

    [Test]
    public void CharacterOverridesArePerInstanceRestoreBlocksAndDoNotChangeSharedMaterials()
    {
        using (var f = new Fixture())
        {
            var shader = Shader.Find("Gallop/3D/Chara/ToonFace/FidelityTest");
            Assert.That(shader, Is.Not.Null);
            var material = new Material(shader);
            var actor = new GameObject("Presentation test actor"); actor.SetActive(false);
            var other = new GameObject("Unchanged shared material actor"); other.SetActive(false);
            try
            {
                material.SetFloat("_CheekPretenseThreshold", 0.21f);
                var character = actor.AddComponent<UmaContainerCharacter>();
                var renderer = actor.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material;
                var otherRenderer = other.AddComponent<MeshRenderer>(); otherRenderer.sharedMaterial = material;
                var wide = new MaterialPropertyBlock(); wide.SetFloat("_NoseVisibility", 0.63f); renderer.SetPropertyBlock(wide);
                var existing = new MaterialPropertyBlock(); existing.SetFloat("_CylinderBlend", 0.42f); renderer.SetPropertyBlock(existing, 0);
                var group = new TimelineCharacterGroupData();
                var a = new TimelineKeyCharacterColorData { _frame = 10, CheekPretenseThreshold = S(0.2f),
                    NosePretenseThreshold = S(0.3f), UseOriginalDirectionalLight = new KeyEnum { _isValid = true, _intValue = 1 },
                    OriginalDirectionalLightDir = V(new Vector3(10, 20, 0)) };
                var b = new TimelineKeyCharacterColorData { _frame = 40, _params = Linear(), CheekPretenseThreshold = S(0.8f),
                    NosePretenseThreshold = S(0.9f), UseOriginalDirectionalLight = new KeyEnum { _isValid = true, _intValue = 2 },
                    OriginalDirectionalLightDir = V(new Vector3(30, 40, 0)) };
                group._characterColorKeys.Add(new TimelineKeyCharacterColorDataList { thisList = new List<TimelineKeyCharacterColorData> { a, b } });
                f.Presentation.ApplyCharacter(character, group, 25f / 30);
                var actual = new MaterialPropertyBlock(); renderer.GetPropertyBlock(actual, 0);
                Assert.That(actual.GetFloat("_CheekPretenseThreshold"), Is.EqualTo(0.5f).Within(0.00001f));
                Assert.That(actual.GetColor("_CharaColor"), Is.EqualTo(Color.white));
                Assert.That(actual.GetFloat("_RimStep"), Is.EqualTo(0.4f));
                Assert.That(actual.GetFloat("_OutlineWidth"), Is.EqualTo(0.325f));
                Assert.That(actual.GetColor("_Color"), Is.EqualTo(Color.clear), "Do not write the wrong _Color property.");
                Assert.That(material.GetFloat("_CheekPretenseThreshold"), Is.EqualTo(0.21f));
                Assert.That(otherRenderer.HasPropertyBlock(), Is.False);
                Assert.That(f.Warnings.Exists(x => x.Contains("head transform")), Is.False, "Previous mode 1 is held until the boundary.");
                f.Presentation.ApplyCharacter(character, group, 0);
                renderer.GetPropertyBlock(actual, 0);
                Assert.That(actual.GetFloat("_CylinderBlend"), Is.EqualTo(0.42f));
                Assert.That(actual.GetFloat("_CheekPretenseThreshold"), Is.Zero);
                f.Presentation.ApplyCharacter(character, group, 25f / 30);
                f.Presentation.Dispose(); f.Presentation.Dispose();
                renderer.GetPropertyBlock(actual, 0);
                Assert.That(actual.GetFloat("_CylinderBlend"), Is.EqualTo(0.42f));
                Assert.That(actual.GetFloat("_CheekPretenseThreshold"), Is.Zero);
                renderer.GetPropertyBlock(actual);
                Assert.That(actual.GetFloat("_NoseVisibility"), Is.EqualTo(0.63f));
            }
            finally
            { UnityEngine.Object.DestroyImmediate(actor); UnityEngine.Object.DestroyImmediate(other); UnityEngine.Object.DestroyImmediate(material); }
        }
    }

    [Test]
    public void DisposeRestoresEveryPublicPostFieldFilmSlotAndBoundLight()
    {
        var saved = new Dictionary<FieldInfo, object>();
        foreach (var type in new[] { typeof(LiveBloomRenderFeature), typeof(LiveDofRenderFeature), typeof(GlobalFogRenderFeature) })
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                if (!field.IsLiteral && !field.IsInitOnly) saved[field] = field.GetValue(null);
        var layers = (PostFilmUpdateInfo[])LiveFilmLayer.Layers.Clone();
        var enabled = (bool[])LiveFilmLayer.Enabled.Clone();
        using (var f = new Fixture())
        {
            var rotation = f.Light.transform.rotation; var color = f.Light.color;
            f.Sheet._environment = new TimelineEnvironmentGroupData { _lightKeys = new TimelineKeyLightDataList
                { thisList = new List<TimelineKeyLightData> { new TimelineKeyLightData { _isDisable = true,
                    _color = C(Color.magenta), _angle = V(new Vector3(55, 66, 77)) } } } };
            f.Evaluate(0);
            Assert.That(f.Light.gameObject.activeSelf, Is.False);
            Assert.That(f.Light.enabled, Is.True, "Native command toggles the GameObject, not Light.enabled.");
            f.Presentation.Dispose();
            foreach (var pair in saved) Assert.That(pair.Key.GetValue(null), Is.EqualTo(pair.Value), pair.Key.Name);
            Assert.That(LiveFilmLayer.Layers, Is.EqualTo(layers)); Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(enabled));
            Assert.That(f.Light.gameObject.activeSelf, Is.True);
            Assert.That(f.Light.color, Is.EqualTo(color));
            Assert.That(Quaternion.Angle(f.Light.transform.rotation, rotation), Is.LessThan(0.001f));
        }
    }

    private static KeyColor C(Color value, bool valid = true) => new KeyColor { _isValid = valid, _value = value };
    private static KeyFloatSlider S(float value) => new KeyFloatSlider { _isValid = true, _value = value };
    private static KeyVector3 V(Vector3 value, bool valid = true) => new KeyVector3 { _isValid = valid, _value = value };
    private static List<InterpolateParameter> Linear() => new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = 1 } };
    private static PostFilmParam Film(int mode, float power) => new PostFilmParam
    {
        _blendMode = mode, _postFilmPower = power, FilmScale = Vector2.one, DepthClip = 2,
        _color = new List<Color> { Color.red, Color.green, Color.blue, Color.magenta }
    };
    private static TimelineKeyPostEffectData Bloom(int frame, float value) => new TimelineKeyPostEffectData
    {
        _frame = frame, _bloomEnable = true, _diffusion = true, _bloomThreshHold = value,
        _bloomIntensity = value, _bloomBlurSize = value, _bloomDofWeight = value,
        _diffusionThreshold = value, _diffusionBlurSize = value, _diffusionBright = value,
        _diffusionSaturation = value, _diffusionContrast = value
    };
    private static void AssertVector(Vector3 actual, Vector3 expected)
    { Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00001f)); }

    private sealed class Fixture : IDisposable
    {
        public readonly Camera Camera;
        public readonly Light Light;
        public readonly CutInTimelineData Data;
        public readonly CutInTimelineWorkSheet Sheet;
        public readonly GachaPresentation Presentation;
        public readonly List<string> Warnings = new List<string>();
        public Fixture()
        {
            Camera = new GameObject("Presentation test camera").AddComponent<Camera>();
            Camera.enabled = false; Camera.nearClipPlane = 0.3f; Camera.farClipPlane = 100;
            Light = new GameObject("Presentation test light").AddComponent<Light>(); Light.type = LightType.Directional;
            Light.color = Color.cyan; Light.transform.rotation = Quaternion.Euler(1, 2, 3);
            Data = ScriptableObject.CreateInstance<CutInTimelineData>();
            Sheet = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>();
            Presentation = new GachaPresentation(Camera, Warnings.Add, Light);
        }
        public void Track(int type, params TimelineKeyPostEffectData[] keys)
        {
            Sheet._postEffectList.Add(new TimelinePostEffectData { _keys = new TimelineKeyPostEffectDataList
                { _type = type, thisList = new List<TimelineKeyPostEffectData>(keys) } });
        }
        public void Evaluate(float time) => Presentation.Evaluate(Data, Sheet, time, Array.Empty<UmaContainerCharacter>());
        public void Dispose()
        {
            Presentation.Dispose();
            UnityEngine.Object.DestroyImmediate(Camera.gameObject); UnityEngine.Object.DestroyImmediate(Light.gameObject);
            UnityEngine.Object.DestroyImmediate(Sheet); UnityEngine.Object.DestroyImmediate(Data);
        }
    }
}
