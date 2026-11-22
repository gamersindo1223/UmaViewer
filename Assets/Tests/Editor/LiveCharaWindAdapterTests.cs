using System;
using Gallop;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class LiveCharaWindAdapterTests
{
    [Test]
    public void NativeWindPayloadAndEnableDisableTransitionsStayDistinct()
    {
        var fixture = LiveTailMotionAdapterTests.ReadFixture();
        var keys = new LiveTimelineKeyCharaWindDataList();
        foreach (var row in fixture.windKeys)
        {
            var p = row.WindParam;
            keys.thisList.Add(new LiveTimelineKeyCharaWind { frame = row.frame,
                IsEnableWind = row.IsEnableWind != 0, interpolateType = (LiveCameraInterpolateType)row.interpolateType,
                WindParam = new CySpringWindParam { IsEnableVertical = p._isEnableVertical != 0,
                    IsEnableHorizontal = p._isEnableHorizontal != 0, VerticalCycle = p._verticalCycle,
                    HorizontalCycle = p._horizontalCycle, VerticalAngleWidth = p._verticalAngleWidth,
                    HorizontalAngleWidth = p._horizontalAngleWidth, PartsMask = p._partsMask,
                    PowerScaleArray = p._powerScaleArray, Direction = p._direction.Value,
                    Right = p._right.Value, IsLocalDirection = p._isLocalDirection != 0 } });
        }
        var evaluator = new LiveTimelineCharaWindEvaluator();
        Assert.That(evaluator.Evaluate(keys, 0, 0).Command, Is.EqualTo(LiveCharaWindCommand.EndWind));
        var active = evaluator.Evaluate(keys, 4903, 4903/60f);
        Assert.That(active.Key, Is.SameAs(keys.thisList[1]));
        Assert.That(active.NativePayload, Is.SameAs(keys.thisList[1].WindParam));
        Assert.That(active.NativePayload.PowerScaleArray, Is.SameAs(keys.thisList[1].WindParam.PowerScaleArray));
        Assert.That(active.NativePayload.PowerScaleArray, Is.EqualTo(new[] { .5f, .5f, .5f }));
        Assert.That(active.HasSolverBinding, Is.False);
        var workspace = active.InterpolatedPayload;
        Assert.That(workspace, Is.Not.SameAs(active.NativePayload));
        Assert.That(workspace.Right, Is.EqualTo(active.NativePayload.Right));
        Assert.That(evaluator.Evaluate(keys, 4904, 4904/60f), Is.SameAs(active));
        Assert.That(active.InterpolatedPayload, Is.SameAs(workspace));
        Assert.That(evaluator.Evaluate(keys, 5011, 5011/60f).Command, Is.EqualTo(LiveCharaWindCommand.EndWind));
        Assert.That(active.NativePayload, Is.Null);
        Assert.That(evaluator.Evaluate(keys, 4903, 4903/60f).Rewound, Is.True);
        Assert.That(active.Command, Is.EqualTo(LiveCharaWindCommand.ApplyNativePayload));
    }

    [Test]
    public void WindUsesNextInterpolationButDispatchesCurrentNativePayload()
    {
        var previous = new LiveTimelineKeyCharaWind { frame = 10, IsEnableWind = true };
        var next = new LiveTimelineKeyCharaWind { frame = 30, IsEnableWind = false, interpolateType = LiveCameraInterpolateType.Linear };
        previous.WindParam.Direction = new Vector3(2, 4, 6);
        previous.WindParam.Right = new Vector3(90, 80, 70);
        previous.WindParam.PartsMask = 1;
        previous.WindParam.PowerScaleArray = new[] { 1f, 2f, 3f };
        next.WindParam.Direction = new Vector3(6, 8, 10);
        next.WindParam.PartsMask = 4;
        next.WindParam.IsLocalDirection = true;
        next.WindParam.IsEnableVertical = true;
        next.WindParam.PowerScaleArray = new[] { 5f, 6f, 7f };
        var keys = new LiveTimelineKeyCharaWindDataList(); keys.thisList.Add(previous); keys.thisList.Add(next);
        var evaluator = new LiveTimelineCharaWindEvaluator(); var sample = evaluator.Evaluate(keys, 20, .34f);
        Assert.That(sample.Interpolation, Is.EqualTo(.5f));
        Assert.That(sample.NativePayload, Is.SameAs(previous.WindParam));
        Assert.That(sample.InterpolatedPayload.Direction, Is.EqualTo(new Vector3(4, 6, 8)));
        Assert.That(sample.InterpolatedPayload.Right, Is.EqualTo(new Vector3(8, 0, -4)));
        Assert.That(sample.InterpolatedPayload.PartsMask, Is.EqualTo(4));
        Assert.That(sample.InterpolatedPayload.IsLocalDirection, Is.True);
        Assert.That(sample.InterpolatedPayload.IsEnableVertical, Is.True);
        Assert.That(sample.InterpolatedPayload.PowerScaleArray, Is.EqualTo(new[] { 3f, 4f, 5f }));
        Assert.That(previous.WindParam.Right, Is.EqualTo(new Vector3(90, 80, 70)));
        Assert.That(previous.WindParam.PowerScaleArray, Is.EqualTo(new[] { 1f, 2f, 3f }));
        Assert.That(evaluator.Evaluate(keys, 30, .5f).Command, Is.EqualTo(LiveCharaWindCommand.EndWind));
    }

    [Test]
    public void InterpolateCopiesDiscreteFieldsFromNextAtZeroAndClampsOnlyLerp()
    {
        var a = new CySpringWindParam { Direction = new Vector3(2, 3, 4), VerticalCycle = 2, PartsMask = 1 };
        var b = new CySpringWindParam { Direction = new Vector3(8, 9, 10), VerticalCycle = 6, PartsMask = 4, IsEnableHorizontal = true };
        var output = new CySpringWindParam(); var array = output.PowerScaleArray;
        LiveTimelineCharaWindEvaluator.Interpolate(a, b, output, -1);
        Assert.That(output.VerticalCycle, Is.EqualTo(2));
        Assert.That(output.Direction, Is.EqualTo(a.Direction));
        Assert.That(output.PartsMask, Is.EqualTo(4));
        Assert.That(output.IsEnableHorizontal, Is.True);
        LiveTimelineCharaWindEvaluator.Interpolate(a, b, output, 2);
        Assert.That(output.VerticalCycle, Is.EqualTo(6));
        Assert.That(output.PowerScaleArray, Is.SameAs(array));
        Assert.Throws<ArgumentException>(() => LiveTimelineCharaWindEvaluator.Interpolate(a, b, a, .5f));
        output.PowerScaleArray = a.PowerScaleArray;
        Assert.Throws<ArgumentException>(() => LiveTimelineCharaWindEvaluator.Interpolate(a, b, output, .5f));
        output.PowerScaleArray = new float[2];
        Assert.Throws<ArgumentException>(() => LiveTimelineCharaWindEvaluator.Interpolate(a, b, output, .5f));
    }

    [Test]
    public void SparseTwentySlotCacheRetainsIdentityWithoutCrossCharacterBroadcast()
    {
        var last = new LiveTimelineKeyCharaWindDataList();
        // Native .ctor0x4E289B0 now creates all20 lists. Make this intentionally
        // sparse rebinding fixture explicit; constructor defaults have separate coverage.
        var data = new LiveTimelineCharaWindData { centerKeys = null, place20Keys = last };
        var cache = data.GetKeyListArray();
        Assert.That(cache.Length, Is.EqualTo(20));
        Assert.That(data.GetKeyList(19), Is.SameAs(last));
        Assert.That(data.GetKeyList(0), Is.Null);
        Assert.That(data.GetKeyList(20), Is.Null);
        data.place20Keys = new LiveTimelineKeyCharaWindDataList();
        Assert.That(data.GetKeyListArray(), Is.SameAs(cache));
        Assert.That(cache[19], Is.SameAs(data.place20Keys));
        Assert.That(cache[19], Is.Not.SameAs(last));
    }

    [Test]
    public void DisabledMissingAndRewoundWindNeverLeaveAStalePayload()
    {
        var keys = new LiveTimelineKeyCharaWindDataList();
        keys.thisList.Add(new LiveTimelineKeyCharaWind { frame = 10, IsEnableWind = true });
        var evaluator = new LiveTimelineCharaWindEvaluator(); var value = evaluator.Evaluate(keys, 10, 1);
        Assert.That(value.NativePayload, Is.Not.Null);
        Assert.That(evaluator.Evaluate(keys, 0, 0).Command, Is.EqualTo(LiveCharaWindCommand.None));
        Assert.That(value.NativePayload, Is.Null);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(evaluator.Evaluate(keys, 20, 2).KeyIndex, Is.EqualTo(-1));
        keys.attribute = 0; keys.playMode = TimelineKeyPlayMode.LightOnly;
        Assert.That(evaluator.Evaluate(keys, 20, 2).Command, Is.EqualTo(LiveCharaWindCommand.None));
        Assert.That(evaluator.Evaluate(keys, 20, 2, TimelinePlayerMode.Light).Command, Is.EqualTo(LiveCharaWindCommand.ApplyNativePayload));
        evaluator.Reset(); Assert.That(value.Key, Is.Null);
    }
}
