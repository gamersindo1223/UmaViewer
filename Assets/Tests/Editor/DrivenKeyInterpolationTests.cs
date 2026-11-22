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
}
