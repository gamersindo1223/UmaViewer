using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Source-based October regressions: AlterUpdatePoolWater 0x5008E70;
    // sparse pairs 0x4F9D930 / 0x4FB1C50 / 0x4FB1DE0; interpolation 0x4F98EA0.
    // Values are deliberately synthetic, not replacements for authored game data.
    // These synchronous fixtures do not render, load a scene/bundle, or run a player loop.
    public sealed class GachaPoolWaterTrackTests
    {
        static readonly int[] Channels = { 11, 12, 16, 13, 14, 15 };
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaPrefabTrack> prefabs = new List<GachaPrefabTrack>();
        GameObject root;
        PoolWater water;

        [SetUp]
        public void SetUp()
        {
            root = New("Water timeline fixture");
            water = NewWater(root, "Water");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var prefab in prefabs)
            {
                // Dispose normally schedules Destroy; these EditMode fixtures own
                // their roots and destroy them synchronously, without a player loop.
                if (prefab.Root != null) Object.DestroyImmediate(prefab.Root);
                prefab.Dispose();
            }
            for (int i = objects.Count - 1; i >= 0; i--)
                if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            prefabs.Clear();
            objects.Clear();
        }

        GameObject New(string name)
        {
            var result = new GameObject(name);
            objects.Add(result);
            return result;
        }

        PoolWater NewWater(GameObject parent, string name)
        {
            var child = New(name);
            child.SetActive(false);
            child.transform.SetParent(parent.transform, false);
            // No Renderer or Camera is required for timeline field updates.
            return child.AddComponent<PoolWater>();
        }

        static TimelineKeyBackGroundData Key(int frame) => new TimelineKeyBackGroundData
        {
            _frame = frame,
            _visible = true,
            _params = Enumerable.Range(0, 17).Select(_ => new InterpolateParameter()).ToList(),
            PoolWaterClipPlaneOffset = new KeyFloat { _value = 1000 },
            PoolWaterPlaneOffsetY = new KeyFloat { _value = 1000 },
            PoolWaterWaveScale = new KeyFloat { _value = 1000 },
            PoolWaterDistanceFadeByNear = new KeyFloat { _value = 1000 },
            PoolWaterDistanceFadeByFar = new KeyFloat { _value = 1000 },
            PoolWaterDistanceFadeByAlpha = new KeyFloat { _value = 1000 }
        };

        // Independent expected mapping from dump.cs:1170129-1170134 and native
        // PoolWater fields; do not reflect the production track's channel table.
        static KeyFloat Field(TimelineKeyBackGroundData key, int channel)
        {
            switch (channel)
            {
                case 11: return key.PoolWaterClipPlaneOffset;
                case 12: return key.PoolWaterPlaneOffsetY;
                case 16: return key.PoolWaterWaveScale;
                case 13: return key.PoolWaterDistanceFadeByNear;
                case 14: return key.PoolWaterDistanceFadeByFar;
                case 15: return key.PoolWaterDistanceFadeByAlpha;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
        }

        static void Set(TimelineKeyBackGroundData key, int channel, float value,
            bool valid = true, int interpolation = 0)
        {
            var field = Field(key, channel);
            field._value = value;
            field._isValid = valid;
            key._params[channel]._interpolateType = interpolation;
        }

        static float Read(PoolWater target, int channel)
        {
            switch (channel)
            {
                case 11: return target.clipPlaneOffset;
                case 12: return target.waterPlaneOffsetY;
                case 16: return target.waveScale;
                case 13: return target.distanceFadeByNear;
                case 14: return target.distanceFadeByFar;
                case 15: return target.distanceFadeByAlpha;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
        }

        static void Set(PoolWater target, int channel, float value)
        {
            switch (channel)
            {
                case 11: target.clipPlaneOffset = value; break;
                case 12: target.waterPlaneOffsetY = value; break;
                case 16: target.waveScale = value; break;
                case 13: target.distanceFadeByNear = value; break;
                case 14: target.distanceFadeByFar = value; break;
                case 15: target.distanceFadeByAlpha = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
        }

        static void AssertValue(PoolWater target, int channel, float expected)
            => Assert.That(Read(target, channel), Is.EqualTo(expected).Within(0.00001f), "Channel " + channel);

        [TestCase(11)] [TestCase(12)] [TestCase(16)] [TestCase(13)] [TestCase(14)] [TestCase(15)]
        public void DirectCommandsIncludeZeroAndNegativeAndLeaveOtherAuthoredFieldsAlone(int channel)
        {
            var before = Channels.Select(c => Read(water, c)).ToArray();
            var key = Key(0);
            Set(key, channel, 0);
            var track = new GachaPoolWaterTrack(root);
            track.Evaluate(new[] { key }, 0);
            AssertValue(water, channel, 0);
            Field(key, channel)._value = -2;
            track.Evaluate(new[] { key }, 2);
            AssertValue(water, channel, -2);
            for (int i = 0; i < Channels.Length; i++)
                if (Channels[i] != channel) AssertValue(water, Channels[i], before[i]);
        }

        [TestCase(11)] [TestCase(12)] [TestCase(16)] [TestCase(13)] [TestCase(14)] [TestCase(15)]
        public void SparsePairSkipsInvalidGlobalKeysAndReadsDestinationParameters(int channel)
        {
            var older = Key(-30); Set(older, channel, 100);
            var begin = Key(0); Set(begin, channel, 2, true, 3);
            begin._params = null; // Begin parameters do not select interpolation.
            var current = Key(10); Set(current, channel, 1000, false, 1);
            var ignored = Key(20); Set(ignored, channel, -1000, false, 0);
            var end = Key(30); Set(end, channel, 14, true, 1);
            var later = Key(60); Set(later, channel, 1000, true, 1);
            var keys = new[] { older, begin, current, ignored, end, later };
            var track = new GachaPoolWaterTrack(root);
            track.Evaluate(keys, 0.5f);
            AssertValue(water, channel, 8);
            Assert.That(current._params[channel]._interpolateType, Is.EqualTo(1));
            Assert.That(ignored._params[channel]._interpolateType, Is.Zero);
        }

        [Test]
        public void FirstValidDestinationIsANoneOrMissingParameterBarrier(
            [Values(11, 12, 16, 13, 14, 15)] int channel, [Values(0, 1, 2, 3)] int missing)
        {
            var begin = Key(0); Set(begin, channel, 2);
            var current = Key(10);
            var barrier = Key(20); Set(barrier, channel, 8);
            var later = Key(30); Set(later, channel, 14, true, 1);
            if (missing == 1) barrier._params = null;
            if (missing == 2) barrier._params = barrier._params.GetRange(0, channel);
            if (missing == 3) barrier._params[channel] = null;
            Set(water, channel, 77);
            var track = new GachaPoolWaterTrack(root);
            var keys = new[] { begin, current, barrier, later };
            track.Evaluate(keys, 0.5f);
            AssertValue(water, channel, 77);
            // Do not skip that barrier to find a later interpolating key. A valid
            // CURRENT zero is nevertheless a command when there is no pair.
            Set(current, channel, 0);
            track.Evaluate(keys, 0.5f);
            AssertValue(water, channel, 0);
        }

        [Test]
        public void AnInterpolatingDestinationRequiresAValidBegin(
            [Values(11, 12, 16, 13, 14, 15)] int channel, [Values(false, true)] bool missingField)
        {
            var current = Key(0);
            if (missingField)
            {
                current.PoolWaterClipPlaneOffset = null;
                current.PoolWaterPlaneOffsetY = null;
                current.PoolWaterWaveScale = null;
                current.PoolWaterDistanceFadeByNear = null;
                current.PoolWaterDistanceFadeByFar = null;
                current.PoolWaterDistanceFadeByAlpha = null;
            }
            var end = Key(30); Set(end, channel, 14, true, 1);
            Set(water, channel, 77);
            var track = new GachaPoolWaterTrack(root);
            track.Evaluate(new[] { current, end }, 0.5f);
            AssertValue(water, channel, 77);
        }

        [TestCase(11)] [TestCase(12)] [TestCase(16)] [TestCase(13)] [TestCase(14)] [TestCase(15)]
        public void EarlierDuplicateMaySupplyBeginButDoesNotReplaceLastGlobalCurrent(int channel)
        {
            var older = Key(0); Set(older, channel, 100);
            var duplicate = Key(10); Set(duplicate, channel, 2);
            var current = Key(10);
            var end = Key(30); Set(end, channel, 14, true, 1);
            var keys = new[] { older, duplicate, current, end };
            var track = new GachaPoolWaterTrack(root);
            track.Evaluate(keys, 20f / 30f);
            AssertValue(water, channel, 8);
            end._params[channel]._interpolateType = 0;
            Set(water, channel, 77);
            track.Evaluate(keys, 20f / 30f);
            AssertValue(water, channel, 77);
        }

        [Test]
        public void EachScalarChoosesItsOwnSparseSpan()
        {
            var keys = new[] { Key(0), Key(10), Key(20), Key(30), Key(60) };
            Set(keys[0], 11, 0); Set(keys[3], 11, 12, true, 1);
            Set(keys[1], 12, 2); Set(keys[3], 12, 14, true, 1);
            Set(keys[0], 16, 0); Set(keys[4], 16, 48, true, 1);
            Set(keys[1], 13, 8); Set(keys[2], 13, 18, true, 1);
            Set(keys[0], 14, 10); Set(keys[2], 14, 50, true, 1);
            Set(keys[1], 15, 11); Set(keys[3], 15, 15, true, 1);
            new GachaPoolWaterTrack(root).Evaluate(keys, 0.5f);
            AssertValue(water, 11, 6); AssertValue(water, 12, 5);
            AssertValue(water, 16, 12); AssertValue(water, 13, 13);
            AssertValue(water, 14, 40); AssertValue(water, 15, 12);
        }

        [TestCase(1, false, false, 9)] [TestCase(1, true, false, 6)]
        [TestCase(1, false, true, 9)] [TestCase(1, true, true, 6)]
        [TestCase(2, false, false, 9)] [TestCase(2, true, false, 9)]
        [TestCase(2, false, true, 6)] [TestCase(2, true, true, 6)]
        public void NativeClocksUseNextParameterZeroForLinearAndNextChannelForCurve(
            int interpolation, bool zeroUsesTime, bool channelUsesTime, float expected)
        {
            var begin = Key(-30);
            var end = Key(30);
            foreach (int channel in Channels)
            {
                Set(begin, channel, 0, true, 3);
                Set(end, channel, 12, true, interpolation);
                begin._params[channel]._isUseTimeUpdate = !channelUsesTime;
                end._params[channel]._isUseTimeUpdate = channelUsesTime;
                end._params[channel]._curve = AnimationCurve.Linear(0, 0, 1, 1);
            }
            begin._params[0]._isUseTimeUpdate = !zeroUsesTime;
            end._params[0]._isUseTimeUpdate = zeroUsesTime;
            new GachaPoolWaterTrack(root).Evaluate(new[] { begin, end }, 0.5f);
            // Native curTime=0 gives .5 on -30..30; requested frame15 gives .75.
            foreach (int channel in Channels) AssertValue(water, channel, expected);
        }

        [TestCase(1)] [TestCase(2)]
        public void NativeTimeInputIsZeroNotRequestedSeconds(int interpolation)
        {
            var begin = Key(10);
            var end = Key(30);
            foreach (int channel in Channels)
            {
                Set(begin, channel, 2);
                Set(end, channel, 10, true, interpolation);
                end._params[channel]._isUseTimeUpdate = true;
            }
            end._params[0]._isUseTimeUpdate = true;
            new GachaPoolWaterTrack(root).Evaluate(new[] { begin, end }, 20f / 30f);
            foreach (int channel in Channels) AssertValue(water, channel, 2);
        }

        [TestCase(1)] [TestCase(2)]
        public void FrameModeRoundsToNativeIntegerBeforeInterpolating(int interpolation)
        {
            var begin = Key(0);
            var end = Key(30);
            foreach (int channel in Channels)
            {
                Set(begin, channel, 0);
                Set(end, channel, 30, true, interpolation);
            }
            var track = new GachaPoolWaterTrack(root);
            track.Evaluate(new[] { begin, end }, 10.4f / 30f);
            foreach (int channel in Channels) AssertValue(water, channel, 10);
            track.Evaluate(new[] { begin, end }, 10.6f / 30f);
            foreach (int channel in Channels) AssertValue(water, channel, 11);
        }

        [Test]
        public void DestinationCurveCanOvershootAndNullCurveKeepsTheFactor(
            [Values(11, 12, 16, 13, 14, 15)] int channel, [Values(false, true)] bool nullCurve)
        {
            var begin = Key(0); Set(begin, channel, 2, true, 2);
            begin._params[channel]._curve = AnimationCurve.Constant(0, 1, -10);
            var end = Key(30); Set(end, channel, 10, true, 2);
            end._params[channel]._curve = nullCurve ? null : AnimationCurve.Linear(0, 0, 1, 3);
            new GachaPoolWaterTrack(root).Evaluate(new[] { begin, end }, 0.5f);
            AssertValue(water, channel, nullCurve ? 6 : 14);
        }

        [TestCase(11)] [TestCase(12)] [TestCase(16)] [TestCase(13)] [TestCase(14)] [TestCase(15)]
        public void EarlierNativeChannelUploadsSurviveALaterMalformedLinearClock(int failingChannel)
        {
            var second = NewWater(root, "Water");
            var begin = Key(0);
            var end = Key(30);
            foreach (int channel in Channels)
            {
                Set(water, channel, 100 + channel);
                Set(second, channel, 200 + channel);
                Set(begin, channel, channel + 1);
                Set(end, channel, channel + 20);
            }
            end._params[failingChannel]._interpolateType = 1;
            end._params[0] = null;
            var track = new GachaPoolWaterTrack(root);
            var error = Assert.Throws<InvalidOperationException>(() => track.Evaluate(new[] { begin, end }, 0.5f));
            StringAssert.Contains("parameter 0", error.Message);
            int failure = Array.IndexOf(Channels, failingChannel);
            for (int i = 0; i < Channels.Length; i++)
            {
                int channel = Channels[i];
                AssertValue(water, channel, i < failure ? channel + 1 : 100 + channel);
                AssertValue(second, channel, i < failure ? channel + 1 : 200 + channel);
            }
        }

        [TestCase(11)] [TestCase(12)] [TestCase(16)] [TestCase(13)] [TestCase(14)] [TestCase(15)]
        public void InvalidGapsHoldActualUploadsAndResetDoesNotInventSeekHistory(int channel)
        {
            Set(water, channel, 3);
            var track = new GachaPoolWaterTrack(root);
            var begin = Key(0); Set(begin, channel, 0);
            var end = Key(30); Set(end, channel, 12, true, 1);
            var gap = Key(40);
            var keys = new[] { begin, end, gap };
            track.Evaluate(keys, 0.5f); AssertValue(water, channel, 6);
            track.Evaluate(keys, 1.5f); AssertValue(water, channel, 6);
            track.Reset(); track.Reset();
            track.Evaluate(keys, 1.5f); AssertValue(water, channel, 3);
            track.Evaluate(keys, 1); AssertValue(water, channel, 12);
            track.Evaluate(keys, 1.5f); AssertValue(water, channel, 12);
            track.Evaluate(keys, 0.5f); AssertValue(water, channel, 6);
            track.Evaluate(keys, -1); AssertValue(water, channel, 6);
            track.Reset(); AssertValue(water, channel, 3);
        }

        [Test]
        public void BeforeFirstNullAndEmptyKeysPreserveAuthoredDefaults()
        {
            var baseline = Channels.Select(c => Read(water, c)).ToArray();
            var track = new GachaPoolWaterTrack(root);
            var future = Key(30);
            foreach (int channel in Channels) Set(future, channel, 100, true, 1);
            track.Evaluate(new[] { future }, 0);
            track.Evaluate(null, 0);
            track.Evaluate(Array.Empty<TimelineKeyBackGroundData>(), 0);
            for (int i = 0; i < Channels.Length; i++) AssertValue(water, Channels[i], baseline[i]);
        }

        [Test]
        public void ResetRestoresEachOriginalComponentWithoutRenderingOrRecapturing()
        {
            var second = NewWater(root, "Water"); // Same name must not collapse two identities.
            second.gameObject.SetActive(true);
            foreach (int channel in Channels)
            {
                Set(water, channel, 100 + channel);
                Set(second, channel, 200 + channel);
            }
            water.waveSpeed = new Vector4(1, 2, 3, 4);
            water.reflectLayers = 32;
            var track = new GachaPoolWaterTrack(root);
            var key = Key(0);
            foreach (int channel in Channels) Set(key, channel, 8);
            track.Evaluate(new[] { key }, 0);
            foreach (int channel in Channels)
            {
                AssertValue(water, channel, 8);
                AssertValue(second, channel, 8);
                Set(water, channel, -99);
            }
            track.Reset(); track.Reset();
            foreach (int channel in Channels)
            {
                AssertValue(water, channel, 100 + channel);
                AssertValue(second, channel, 200 + channel);
            }
            Assert.That(water.waveSpeed, Is.EqualTo(new Vector4(1, 2, 3, 4)));
            Assert.That(water.reflectLayers.value, Is.EqualTo(32));
            Assert.That(water.gameObject.activeSelf, Is.False);
            Assert.That(second.gameObject.activeSelf, Is.True);
            foreach (var target in new[] { water, second })
            {
                Assert.That(target.IsInitialized, Is.False);
                Assert.That(target.BaseCamera, Is.Null);
                Assert.That(target.ReceiverMaterial, Is.Null);
                Assert.That(target.ReflectionTexture, Is.Null);
                Assert.That(target.RefractionTexture, Is.Null);
            }
            Assert.That(root.GetComponentsInChildren<Camera>(true), Is.Empty);
        }

        [Test]
        public void DestroyedComponentsAreSkippedAndEmptyRootIsInert()
        {
            var second = NewWater(root, "Surviving water");
            var track = new GachaPoolWaterTrack(root);
            Object.DestroyImmediate(water.gameObject);
            var key = Key(0); Set(key, 16, 8);
            Assert.DoesNotThrow(() => track.Evaluate(new[] { key }, 0));
            AssertValue(second, 16, 8);
            Assert.DoesNotThrow(track.Reset);
            var empty = new GachaPoolWaterTrack(New("No water"));
            Assert.DoesNotThrow(() => empty.Evaluate(null, 0));
            Assert.DoesNotThrow(empty.Reset);
            Assert.Throws<ArgumentNullException>(() => new GachaPoolWaterTrack(null));
        }

        [Test]
        public void ActualPrefabTrackRunsNativeWaterTraceWithoutMirrorOrCameraBinding()
        {
            var source = New("Synthetic authored background prefab");
            var sourceWater = NewWater(source, "Native water component");
            foreach (int channel in Channels) Set(sourceWater, channel, 100 + channel);
            var begin = Key(0); begin._visible = false;
            var current = Key(10);
            var ignored = Key(20); ignored._visible = false;
            var end = Key(30);
            var gap = Key(40); gap._visible = false;
            var direct = Key(60);
            foreach (int channel in Channels)
            {
                Set(begin, channel, channel);
                Set(end, channel, channel + 12, true, 1);
                Set(direct, channel, -channel);
            }
            var keys = new List<TimelineKeyBackGroundData> { begin, current, ignored, end, gap, direct };
            var data = new TimelineBackGroundData { _keys = new TimelineKeyBackGroundDataList
            { _prefab = source, thisList = keys } };
            var originalKeys = keys.ToArray();
            var originalParameters = keys.Select(k => k._params).ToArray();
            var originalFields = keys.SelectMany(k => Channels.Select(c => Field(k, c))).ToArray();
            string serializedBefore = JsonUtility.ToJson(data);
            var prefab = new GachaPrefabTrack(data, New("Replay owner").transform);
            prefabs.Add(prefab);
            var instance = prefab.Root.GetComponentInChildren<PoolWater>(true);
            Assert.That(instance, Is.Not.Null);
            Assert.That(instance, Is.Not.SameAs(sourceWater));

            // Exercise the real background constructor/Evaluate/Reset wiring. There
            // is intentionally no BindMirrors, render feature, reflection, or camera.
            prefab.Evaluate(-0.1f);
            foreach (int channel in Channels) AssertValue(instance, channel, 100 + channel);
            var times = new[] { 0.5f, 1.5f, 10.4f / 30f, 1f, 1.5f, 2f, 0.5f };
            var offsets = new[] { 6f, 6f, 4f, 12f, 12f, 0f, 6f };
            var visible = new[] { true, false, true, true, false, true, true };
            for (int i = 0; i < times.Length; i++)
            {
                prefab.Evaluate(times[i]);
                Assert.That(prefab.Root.activeSelf, Is.EqualTo(visible[i]), "Trace sample " + i);
                foreach (int channel in Channels)
                {
                    AssertValue(instance, channel, i == 5 ? -channel : channel + offsets[i]);
                    AssertValue(sourceWater, channel, 100 + channel);
                }
            }
            prefab.Reset(); prefab.Reset();
            prefab.Evaluate(1.5f); // Invalid gap cannot replay an unobserved prefix after Reset.
            foreach (int channel in Channels) AssertValue(instance, channel, 100 + channel);
            Assert.That(instance.IsInitialized, Is.False);
            Assert.That(instance.BaseCamera, Is.Null);
            Assert.That(data._keys.thisList, Is.SameAs(keys));
            CollectionAssert.AreEqual(originalKeys, keys);
            CollectionAssert.AreEqual(originalParameters, keys.Select(k => k._params).ToArray());
            CollectionAssert.AreEqual(originalFields, keys.SelectMany(k => Channels.Select(c => Field(k, c))).ToArray());
            Assert.That(JsonUtility.ToJson(data), Is.EqualTo(serializedBefore));
        }

        [Test]
        public void BorrowedPrefabResetRestoresBorrowedBaselineNotSourceOrLastUpload()
        {
            var source = New("Uninstantiated source");
            var borrowed = New("Borrowed background");
            var first = NewWater(borrowed, "Water");
            var second = NewWater(borrowed, "Water");
            var key = Key(0);
            foreach (int channel in Channels)
            {
                Set(first, channel, 100 + channel);
                Set(second, channel, 200 + channel);
                Set(key, channel, -channel);
            }
            var data = new TimelineBackGroundData { _keys = new TimelineKeyBackGroundDataList
            { _prefab = source, thisList = new List<TimelineKeyBackGroundData> { key } } };
            var prefab = new GachaPrefabTrack(data, New("Borrowing owner").transform, borrowed);
            prefabs.Add(prefab);
            Assert.That(prefab.Root, Is.SameAs(borrowed));
            prefab.Evaluate(0);
            foreach (int channel in Channels)
            {
                AssertValue(first, channel, -channel);
                AssertValue(second, channel, -channel);
            }
            prefab.Reset(); prefab.Reset();
            foreach (int channel in Channels)
            {
                AssertValue(first, channel, 100 + channel);
                AssertValue(second, channel, 200 + channel);
            }
            Assert.That(source.GetComponentsInChildren<PoolWater>(true), Is.Empty);
        }
    }
}
