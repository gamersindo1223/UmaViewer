using System;
using Gallop;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class DrivenKeyInterpolationTests
{
    [Test]
    public void NativeCurveOrdinalKeepsDrivenKeyEnumIdentityAndSerializedStorage()
    {
        Assert.That(typeof(DrivenKeyComponent.InterpolateType).Assembly.GetName().Name, Is.EqualTo("umamusume"));
        Assert.That(Enum.GetUnderlyingType(typeof(DrivenKeyComponent.InterpolateType)), Is.EqualTo(typeof(int)));
        Assert.That((int)DrivenKeyComponent.InterpolateType.Curve, Is.EqualTo(4));
        var key = JsonUtility.FromJson<LiveTimelineKeyFacialFaceData>("{\"frame\":60,\"interpolateType\":4}");
        Assert.That(key.interpolateType, Is.EqualTo(DrivenKeyComponent.InterpolateType.Curve));
        Assert.That(JsonUtility.FromJson<LiveTimelineKeyFacialFaceData>(JsonUtility.ToJson(key)).interpolateType,
            Is.EqualTo(DrivenKeyComponent.InterpolateType.Curve));
    }

    [TestCase(0f)]
    [TestCase(.125f)]
    [TestCase(.5f)]
    [TestCase(.875f)]
    [TestCase(1f)]
    [TestCase(1.5f)]
    public void NativeCurveUsesLinearDefaultDuringTheActiveTransition(float elapsed)
    {
        // Native DrivenKeyComponent.GetInterpolateRate 0x49C01F0 special-cases only 1/2/3.
        // The independently named Curve=4 falls through to the same rate as Linear=0.
        var current = new LiveTimelineKeyFacialFaceData { frame = 60 };
        var next = new LiveTimelineKeyFacialFaceData { frame = 180 };
        float curve = FaceDrivenKeyTarget.CalcMorphWeight(1 + elapsed, 0, 60,
            DrivenKeyComponent.InterpolateType.Curve, current, next);
        float linear = FaceDrivenKeyTarget.CalcMorphWeight(1 + elapsed, 0, 60,
            DrivenKeyComponent.InterpolateType.Linear, current, next);
        Assert.That(curve, Is.EqualTo(linear));
        Assert.That(curve, Is.EqualTo(Mathf.Min(elapsed, 1f)).Within(.000001));
    }

    [TestCase(DrivenKeyComponent.InterpolateType.Linear)]
    [TestCase(DrivenKeyComponent.InterpolateType.EaseIn)]
    [TestCase(DrivenKeyComponent.InterpolateType.EaseOut)]
    [TestCase(DrivenKeyComponent.InterpolateType.EaseInOut)]
    [TestCase(DrivenKeyComponent.InterpolateType.Curve)]
    public void NegativePassTimeFromFacialNoiseOffsetClampsToZeroInsteadOfExtrapolating(DrivenKeyComponent.InterpolateType type)
    {
        // Native DrivenKeyComponent.GetInterpolateRate 0x4549600 clamps ratio to [0, 1].
        // When facial noise shifts consumer time before curKey.FrameSecond, CalcMorphWeight
        // must return 0 (holding prevKey) rather than a negative weight that explodes morphs.
        var current = new LiveTimelineKeyFacialMouthData { frame = 8479 };
        var next = new LiveTimelineKeyFacialMouthData { frame = 8600 };
        float weight = FaceDrivenKeyTarget.CalcMorphWeight((float)current.FrameSecond - 0.45f, 21, 9, type, current, next);
        Assert.That(weight, Is.EqualTo(0f));
    }
}
