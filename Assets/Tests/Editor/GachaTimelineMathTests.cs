using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;

public class GachaTimelineMathTests
{
    [TestCase(0.5f, 0)]
    [TestCase(1.5f, 2)]
    [TestCase(2.5f, 2)]
    [TestCase(-0.5f, 0)]
    public void FrameUsesNativeRoundToEven(float frames, int expected)
    {
        Assert.That(GachaTimelineMath.Frame(frames / 30f), Is.EqualTo(expected));
    }

    [TestCase(1.001f, 31f / 30f)]
    [TestCase(2f, 2f)]
    [TestCase(9.167f, 276f / 30f)]
    public void EndUsesNativeCeilingWithoutEndingAtTheRoundedHalfFrame(float duration, float expected)
    {
        Assert.That(GachaTimelineMath.EndTime(duration), Is.EqualTo(expected).Within(0.000001f));
    }

    [Test]
    public void LookupHandlesRewindDuplicatesAndBeforeFirst()
    {
        var keys = new[] { new CutInTimelineKey { _frame = 10 }, new CutInTimelineKey { _frame = 20 }, new CutInTimelineKey { _frame = 20 }, new CutInTimelineKey { _frame = 60 } };
        Assert.That(GachaTimelineMath.Find(keys, 60), Is.EqualTo(3));
        Assert.That(GachaTimelineMath.Find(keys, 20), Is.EqualTo(2));
        Assert.That(GachaTimelineMath.Find(keys, 15), Is.EqualTo(0));
        Assert.That(GachaTimelineMath.Find(keys, 0), Is.EqualTo(-1));
    }

    [Test]
    public void DifferentClipLengthsUseTheSameSecondsNotNormalizedFractions()
    {
        float body = GachaTimelineMath.MotionTime(2f, 30, 0f, 1f, null, null, null, 4f, false);
        float face = GachaTimelineMath.MotionTime(2f, 30, 0f, 1f, null, null, null, 10f, false);
        Assert.That(body, Is.EqualTo(1f));
        Assert.That(face, Is.EqualTo(body));
        Assert.That(body / 4, Is.Not.EqualTo(face / 10));
    }

    [Test]
    public void ValidHeadOffsetsSubtractAndEndRelativeOffsetsUseClipLength()
    {
        var head = new KeyFloat { _isValid = true, _value = 0.5f };
        Assert.That(GachaTimelineMath.MotionTime(2, 30, 0, 1, null, head, null, 4, false), Is.EqualTo(0.5f));
        Assert.That(GachaTimelineMath.MotionTime(1, 30, 0, 1, new KeyBool { _isValid = true, _value = true }, head, null, 4, false), Is.EqualTo(3.5f));
    }

    [Test]
    public void MotionSpeedScalesTheHeadAdjustedTime()
    {
        Assert.That(GachaTimelineMath.MotionTime(3f, 30, 0.5f, 2f, null, null, null, 10, false), Is.EqualTo(3f));
    }

    [Test]
    public void DestinationParameterChoosesInterpolation()
    {
        var from = new CutInTimelineKey { _frame = 0 };
        var to = new CutInTimelineKey { _frame = 30 };
        var parameters = new[]
        {
            new InterpolateParameter { _interpolateType = 0 },
            new InterpolateParameter { _interpolateType = 1 },
            new InterpolateParameter { _interpolateType = 3, _easingType = (int)Gallop.Live.Cutt.LiveTimelineEasing.Type.QuadEaseIn }
        };
        Assert.That(GachaTimelineMath.Ratio(from, to, parameters, 0, 0.5f), Is.EqualTo(0));
        Assert.That(GachaTimelineMath.Ratio(from, to, parameters, 1, 0.5f), Is.EqualTo(0.5f));
        Assert.That(GachaTimelineMath.Ratio(from, to, parameters, 2, 0.5f), Is.EqualTo(0.25f).Within(0.0001f));
    }

    [Test]
    public void FovIsAuthoredScaleXInDegrees()
    {
        Assert.That(GachaTimelineMath.CameraFov(new Vector3(22.6198654f, 0, 1), 60, 2), Is.EqualTo(24.6198654f));
        Assert.That(GachaTimelineMath.CameraFov(Vector3.zero, 60, 2), Is.EqualTo(62));
    }

    [Test]
    public void NativeGlobalCameraFovDividesByThirtyAndClampsToOne()
    {
        Assert.That(UmaViewerGlobalShader.ComputeNativeGlobalCameraFov(15f), Is.EqualTo(0.5f).Within(0.00001f));
        Assert.That(UmaViewerGlobalShader.ComputeNativeGlobalCameraFov(26.9914665f), Is.EqualTo(0.89971555f).Within(0.00001f));
        Assert.That(UmaViewerGlobalShader.ComputeNativeGlobalCameraFov(30f), Is.EqualTo(1f).Within(0.00001f));
        Assert.That(UmaViewerGlobalShader.ComputeNativeGlobalCameraFov(51.2820129f), Is.EqualTo(1f).Within(0.00001f));
        Assert.That(UmaViewerGlobalShader.NormalizeLegacyOutlineWidth(0f), Is.EqualTo(0f));
        Assert.That(UmaViewerGlobalShader.NormalizeLegacyOutlineWidth(0.1f), Is.EqualTo(1f).Within(0.00001f));
        Assert.That(UmaViewerGlobalShader.NormalizeLegacyOutlineWidth(0.25f), Is.EqualTo(2.5f).Within(0.00001f));
    }

    [TestCase(0.9704335f, true, 0f, 1f)]
    [TestCase(0.9704335f, false, 1f, 1f)]
    [TestCase(0.9704335f, true, 1f, 0.9704335f)]
    [TestCase(0.8f, true, 0.5f, 0.9f)]
    [TestCase(1.2f, true, 0.25f, 1.05f)]
    [TestCase(0.8f, true, -2f, 1f)]
    [TestCase(0.8f, true, 3f, 0.8f)]
    [TestCase(0f, true, 1f, 1f)]
    public void CharacterTotalScaleBlendsUnitAndBodyScaleByClampedHeightRatio(
        float bodyScale, bool enableHeightScale, float heightScale, float expected)
    {
        Assert.That(GachaTimelineMath.CharacterTotalScale(bodyScale, enableHeightScale, heightScale),
            Is.EqualTo(expected).Within(0.00001f));
    }
}
