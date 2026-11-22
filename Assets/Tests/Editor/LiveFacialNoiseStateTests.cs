using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Random = UnityEngine.Random;

// Independent native contract cases; no live, camera or spring solver is advanced.
public class LiveFacialNoiseStateTests
{
    // Independent binary32 oracle for the unshuffled ramp with native default limit0.5.
    // Matching _dump_oct/GameAssembly_dump.dll, InitFacialNoise:
    // 0x4DED68B divss(i,19), 0x4DED68F subss(0.5), 0x4DED693 addss(self),
    // 0x4DED697 mulss(limit), 0x4DED6A0 movss: each arithmetic operation rounds to f32.
    // A combined C# expression can retain wider intermediates: i=10 then gives0x3CD79436,
    // but the native instructions give0x3CD79440. Do not derive this oracle from the helper.
    private static readonly uint[] NativeDefaultRampBits =
    {
        0xBF000000u, 0xBEE50D79u, 0xBECA1AF2u, 0xBEAF286Cu, 0xBE9435E5u,
        0xBE7286BCu, 0xBE3CA1B0u, 0xBE06BCA2u, 0xBDA1AF28u, 0xBCD79430u,
        0x3CD79440u, 0x3DA1AF28u, 0x3E06BCA0u, 0x3E3CA1B0u, 0x3E7286BCu,
        0x3E9435E6u, 0x3EAF286Cu, 0x3ECA1AF2u, 0x3EE50D7Au, 0x3F000000u
    };

    private static float NativeFloat(uint bits) => BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
    private static uint FloatBits(float value) => BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);

    [Test]
    public void NativeDefaultRampMatchesEveryStoredBinary32Value()
    {
        var state = IdentityShuffle();
        Assert.That(state.Offsets.Count, Is.EqualTo(NativeDefaultRampBits.Length));
        for (int i = 0; i < NativeDefaultRampBits.Length; ++i)
            Assert.That(FloatBits(state.Offsets[i]), Is.EqualTo(i == 0 ? 0u : NativeDefaultRampBits[i]),
                "Native binary32 ramp at index " + i);
    }

    [Test]
    public void EvaluationRequiresExplicitInitializationAndConsumesNoRandomValuesBeforeIt()
    {
        int calls = 0;
        var state = new LiveFacialNoiseState((lo, hi) => { ++calls; return hi - 1; });
        Assert.That(state.IsInitialized, Is.False);
        Assert.Throws<InvalidOperationException>(() => state.EventTime(0, 0));
        Assert.Throws<InvalidOperationException>(() => state.NoisedFrame(0, 0));
        Assert.Throws<InvalidOperationException>(() => state.SampleFrame(null, LiveTimelineData.FacialTimelineType.Character, 0, 0, 0));
        Assert.That(calls, Is.Zero);
        state.Initialize();
        Assert.That(state.IsInitialized, Is.True);
        Assert.That(state.LimitTime, Is.EqualTo(.5f));
        Assert.That(calls, Is.EqualTo(18), "Native shuffle stops after index2, not index1.");
    }

    [Test]
    public void NativeFloatRampShuffleBoundsAndCenterReplacementAreExact()
    {
        var maxima = new List<int>();
        var state = new LiveFacialNoiseState((lo, hi) =>
        {
            Assert.That(lo, Is.Zero);
            maxima.Add(hi);
            return 0;
        });
        state.Initialize();
        Assert.That(maxima, Is.EqualTo(new[] { 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3 }));
        Assert.That(state.Offsets.Count, Is.EqualTo(20));
        Assert.That(state.Offsets[0], Is.Zero);
        Assert.That(state.Offsets[1], Is.EqualTo(-.4473684f).Within(.0000001f));
        Assert.That(state.Offsets[2], Is.EqualTo(-.34210527f).Within(.0000001f));
        Assert.That(state.Offsets[18], Is.EqualTo(.5f));
        Assert.That(state.Offsets[19], Is.EqualTo(-.5f));
        Assert.That(state.NoisedFrame(19, .001f), Is.EqualTo(-30), "Use floor, not truncation toward zero.");
    }

    [Test]
    public void DefaultSourceConsumesTheExistingUnityRandomSequenceAndTestRestoresIt()
    {
        var saved = Random.state;
        try
        {
            var expected = new float[NativeDefaultRampBits.Length];
            for (int i = 0; i < expected.Length; ++i) expected[i] = NativeFloat(NativeDefaultRampBits[i]);
            for (int i = 19; i > 1; --i)
            {
                int other = Random.Range(0, i + 1);
                float value = expected[i]; expected[i] = expected[other]; expected[other] = value;
            }
            expected[0] = 0;
            var expectedEnd = Random.state;
            Random.state = saved;
            var state = new LiveFacialNoiseState();
            state.Initialize();
            Assert.That(state.Offsets, Is.EqualTo(expected));
            Assert.That(Random.state, Is.EqualTo(expectedEnd));
        }
        finally { Random.state = saved; }
    }

    [Test]
    public void RepeatedFramesAndRewindsKeepOffsetsWhileOnlyChangedLimitReshuffles()
    {
        int calls = 0;
        var state = new LiveFacialNoiseState((lo, hi) => { ++calls; return hi - 1; });
        state.Initialize();
        var view = state.Offsets;
        float before = state.EventTime(19, 1);
        state.EventTime(19, 100);
        Assert.That(state.EventTime(19, 1), Is.EqualTo(before));
        state.SetLimitTime(.5f);
        Assert.That(calls, Is.EqualTo(18));
        state.SetLimitTime(1f);
        Assert.That(calls, Is.EqualTo(36));
        Assert.That(state.Offsets, Is.SameAs(view));
        Assert.That(state.Offsets[19], Is.EqualTo(1));
        Assert.That(state.Offsets[0], Is.Zero);
    }

    [Test]
    public void MotionModeUsesPhysicalSlotFlagsAndAlwaysNoisesBackSlots()
    {
        var state = IdentityShuffle();
        var key = new LiveTimelineKeyFacialNoiseData { frame = 0 };
        var keys = Track(key);
        int[] masks = { 0, LiveTimelineKeyFacialNoiseData.NoiseEnableLeft,
            LiveTimelineKeyFacialNoiseData.NoiseEnableRight, LiveTimelineKeyFacialNoiseData.NoiseEnable4th,
            LiveTimelineKeyFacialNoiseData.NoiseEnable5th };
        for (int slot = 0; slot < 20; ++slot)
        {
            key.attribute = 0;
            int withoutFlag = state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Motion, slot, 60, 1f);
            Assert.That(withoutFlag, Is.EqualTo(slot < 5 ? 60 : state.NoisedFrame(slot, 1f)), "physical slot " + slot);
            if (slot > 0 && slot < 5)
            {
                key.attribute = (LiveTimelineKeyAttribute)masks[slot];
                Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Motion, slot, 60, 1f),
                    Is.EqualTo(state.NoisedFrame(slot, 1f)));
            }
        }
    }

    [Test]
    public void CharacterModeUsesIndependentBitMaskAndGlobalDisableOnlyGatesSelection()
    {
        var state = IdentityShuffle();
        var key = new LiveTimelineKeyFacialNoiseData { frame = 0, EnableCharacterBitFlag = 1 << 19 };
        var keys = Track(key);
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, 60, 1f), Is.EqualTo(90));
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 1, 60, 1f), Is.EqualTo(60));
        float eventTime = state.EventTime(19, 1f);
        key.attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyFacialNoiseData.NoiseDisableAll;
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, 60, 1f), Is.EqualTo(60));
        Assert.That(state.EventTime(19, 1f), Is.EqualTo(eventTime));
        Assert.That(eventTime, Is.EqualTo(1.5f), "Native event time remains shifted even for disabled selection noise.");
    }

    [Test]
    public void NoiseRawLookupIgnoresListGatesAndLastEqualFrameKeyWinsAfterRewind()
    {
        var state = IdentityShuffle();
        var first = new LiveTimelineKeyFacialNoiseData { frame = 0 };
        var last = new LiveTimelineKeyFacialNoiseData { frame = 60, EnableCharacterBitFlag = 1 << 19 };
        var keys = Track(first, new LiveTimelineKeyFacialNoiseData { frame = 60 }, last);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        keys.playMode = TimelineKeyPlayMode.LightOnly;
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, 60, 1f), Is.EqualTo(90));
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, 30, .5f), Is.EqualTo(30));
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, 60, 1f), Is.EqualTo(90));
        Assert.That(state.SampleFrame(keys, LiveTimelineData.FacialTimelineType.Character, 19, -1, -.01f), Is.EqualTo(-1));
        Assert.That(state.EventTime(19, -.01f), Is.EqualTo(.49f).Within(.0000001f));
    }

    [Test]
    public void SelectionNoiseDoesNotChangeTailAnimationClock()
    {
        var state = IdentityShuffle();
        var noise = Track(new LiveTimelineKeyFacialNoiseData { frame = 0, EnableCharacterBitFlag = 1 << 19 });
        int frame = state.SampleFrame(noise, LiveTimelineData.FacialTimelineType.Character, 19, 60, 1f);
        var tails = new LiveTimelineKeyTailMotionDataList();
        tails.thisList.Add(new LiveTimelineKeyTailMotionData { frame = 0, UseTailRandomMotion = true, MotionIndex = 2 });
        var sample = new LiveTimelineTailMotionEvaluator().Evaluate(tails, frame, 1f);
        Assert.That(frame, Is.EqualTo(90));
        Assert.That(state.EventTime(19, 1f), Is.EqualTo(1.5f));
        Assert.That(sample.AnimationTime, Is.EqualTo(1f).Within(.000001f), "Tail receives global liveTime, not the facial event clock.");
    }

    [Test]
    public void InvalidInitializationOrSlotDoesNotSilentlyInventZeroNoise()
    {
        var state = new LiveFacialNoiseState((lo, hi) => hi);
        Assert.Throws<InvalidOperationException>(() => state.Initialize());
        Assert.That(state.IsInitialized, Is.False);
        var valid = IdentityShuffle();
        Assert.Throws<ArgumentOutOfRangeException>(() => valid.EventTime(20, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => valid.EventTime(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => valid.SetLimitTime(float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => valid.EventTime(0, float.PositiveInfinity));
    }

    private static LiveFacialNoiseState IdentityShuffle()
    {
        var state = new LiveFacialNoiseState((lo, hi) => hi - 1);
        state.Initialize();
        return state;
    }

    private static LiveTimelineKeyFacialNoiseDataList Track(params LiveTimelineKeyFacialNoiseData[] keys)
    {
        var list = new LiveTimelineKeyFacialNoiseDataList();
        list.thisList.AddRange(keys);
        return list;
    }
}
