using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class LiveTailMotionAdapterTests
{
    // Minimal copied payloads, not generated from the adapter. Source paths/hashes are in JSON.
    public class RawTail { public int frame, attribute, UseTailRandomMotion, MotionIndex, IsTimescaleDisabled; public float PlaySpeed; }
    public class RawTailList { public int _attribute, _playMode; public RawTail[] thisList; }
    public class RawRow { public int id; public string motion_name; }
    public class RawAsset { public string n, h, record_id; }
    public class RawVector { public float x, y, z; public Vector3 Value => new Vector3(x, y, z); }
    public class RawWindParam
    {
        public int _isEnableVertical, _isEnableHorizontal, _partsMask, _isLocalDirection;
        public float _verticalCycle, _horizontalCycle, _verticalAngleWidth, _horizontalAngleWidth;
        public float[] _powerScaleArray;
        public RawVector _direction, _right;
    }
    public class RawWind
    {
        public int frame, attribute, IsEnableWind, interpolateType, easingType;
        public RawWindParam WindParam;
    }
    public class Fixture
    {
        public string worksheet, activeTailPath, windPath;
        public int facialIndex, windSlot;
        public RawTailList tailMotionDataList;
        public RawTail[] tailKeys;
        public RawWind[] windKeys;
        public RawRow[] nativeOrderedTailRows;
        public RawAsset[] tailAssets;
    }

    public static Fixture ReadFixture()
    {
        foreach (string start in new[] { TestContext.CurrentContext.TestDirectory, Directory.GetCurrentDirectory() })
            for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
            {
                string path = Path.Combine(dir.FullName, "Assets/Tests/Editor/Fixtures/LiveTailWindNative.json");
                if (!File.Exists(path)) continue;
                using (var stream = File.OpenRead(path))
                    return (Fixture)new DataContractJsonSerializer(typeof(Fixture)).ReadObject(stream);
            }
        throw new FileNotFoundException("LiveTailWindNative.json is required.");
    }

    private static LiveTimelineKeyTailMotionDataList NativeKeys()
    {
        var list = new LiveTimelineKeyTailMotionDataList();
        foreach (var key in ReadFixture().tailKeys)
            list.thisList.Add(new LiveTimelineKeyTailMotionData { frame = key.frame,
                attribute = (LiveTimelineKeyAttribute)key.attribute, MotionIndex = key.MotionIndex,
                PlaySpeed = key.PlaySpeed, IsTimescaleDisabled = key.IsTimescaleDisabled != 0,
                UseTailRandomMotion = key.UseTailRandomMotion != 0 });
        return list;
    }

    private static LiveTimelineKeyTailMotionDataList Track(params LiveTimelineKeyTailMotionData[] keys)
    { return new LiveTimelineKeyTailMotionDataList { thisList = keys.ToList() }; }

    private static LiveTimelineKeyTailMotionData Key(int frame = 0, int motion = 0)
    { return new LiveTimelineKeyTailMotionData { frame = frame, MotionIndex = motion, UseTailRandomMotion = true }; }

    [Test]
    public void NativeActiveTrackIsPerCharacterNotGlobal()
    {
        var f = ReadFixture();
        Assert.That(f.worksheet, Is.EqualTo("son1193_Camera"));
        Assert.That(f.tailMotionDataList.thisList, Is.Empty);
        var active = NativeKeys();
        Assert.That(active.GetRandomTailMotionIndex(), Is.EquivalentTo(new[] { 1, 2, 5, 3 }));
        var tracks = new LiveTimelineSpringTracks { tailMotionDataList = new LiveTimelineKeyTailMotionDataList(),
            facial1Set = new LiveTimelineFacialTailData(), other4FacialArray = new LiveTimelineFacialTailData[f.facialIndex] };
        tracks.other4FacialArray[f.facialIndex - 1] = new LiveTimelineFacialTailData { tailMotionKeys = active };
        Assert.That(tracks.GetFacialTailTrack(f.facialIndex), Is.SameAs(active));
        Assert.That(tracks.GetFacialTailTrack(0), Is.Null);
        Assert.That(tracks.GetFacialTailTrack(-1), Is.Null);
        Assert.That(tracks.GetFacialTailTrack(20), Is.Null);
    }

    [Test]
    public void NativeSequenceKeepsKeyAndSampleIdentityAcrossStepsAndRewinds()
    {
        var keys = NativeKeys();
        var evaluator = new LiveTimelineTailMotionEvaluator();
        var first = evaluator.Evaluate(keys, 584, 584 * LiveTimelineTailMotionEvaluator.SecondsPerFrame);
        Assert.That(first.Key, Is.SameAs(keys.thisList[1]));
        Assert.That(first.HasMotion, Is.True);
        var same = evaluator.Evaluate(keys, 584, first.Time + .002f);
        Assert.That(same, Is.SameAs(first));
        Assert.That(same.KeyChanged, Is.False);
        Assert.That(same.AnimationTime, Is.GreaterThan(0));
        evaluator.Evaluate(keys, 1300, 22f);
        var rewind = evaluator.Evaluate(keys, 757, 757 * LiveTimelineTailMotionEvaluator.SecondsPerFrame);
        Assert.That(rewind.Rewound, Is.True);
        Assert.That(rewind.Key, Is.SameAs(keys.thisList[2]));
        Assert.That(rewind.AnimationTime, Is.EqualTo(0f).Within(0.00001f));
        Assert.That(evaluator.Evaluate(keys, -1, -.1f).Key, Is.Null);
    }

    [Test]
    public void ReplacementAndDuplicateFramesDoNotReuseStaleKey()
    {
        var a = Key(0, 1); var b = Key(0, 2); var keys = Track(a, b);
        var evaluator = new LiveTimelineTailMotionEvaluator();
        Assert.That(evaluator.Evaluate(keys, 0, 0).Key, Is.SameAs(b));
        keys.thisList[1] = Key(0, 3);
        var value = evaluator.Evaluate(keys, 0, 0);
        Assert.That(value.Key, Is.SameAs(keys.thisList[1]));
        Assert.That(value.KeyChanged, Is.True);
        keys.thisList.Clear();
        Assert.That(evaluator.Evaluate(keys, 0, 0).Key, Is.Null);
    }

    [Test]
    public void ListDisableAndPlayModeGateWithoutReinterpretingKeyFlags()
    {
        var keys = Track(Key()); var evaluator = new LiveTimelineTailMotionEvaluator();
        keys.thisList[0].attribute = LiveTimelineKeyAttribute.Disable;
        Assert.That(evaluator.Evaluate(keys, 0, 0).HasMotion, Is.True);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Assert.That(evaluator.Evaluate(keys, 0, 0).Key, Is.Null);
        keys.attribute = 0; keys.playMode = TimelineKeyPlayMode.LightOnly;
        Assert.That(evaluator.Evaluate(keys, 0, 0).Key, Is.Null);
        Assert.That(evaluator.Evaluate(keys, 0, 0, null, TimelinePlayerMode.Light).HasMotion, Is.True);
        evaluator.Reset(); Assert.That(evaluator.Evaluate(null, 0, 0).KeyIndex, Is.EqualTo(-1));
    }

    [Test]
    public void AnimationClockUsesNativeFrameSumAndDefaultPrefix()
    {
        float spf = LiveTimelineTailMotionEvaluator.SecondsPerFrame;
        var scales = new[] { new LiveTimelineKeyTimescaleData { frame = 30, Timescale = .5f },
            new LiveTimelineKeyTimescaleData { frame = 60, Timescale = 0f } };
        LiveTimelineTailMotionEvaluator.CalculateAnimationTime(out float time, out float frameTime,
            0, 2f, 0, false, spf, 90, 90 * spf + .003f, scales);
        float reference = 0f;
        for (int frame = 0; frame < 90; ++frame)
            reference += (2f * spf) * (frame < 30 ? 1f : frame < 60 ? .5f : 0f);
        Assert.That(frameTime, Is.EqualTo(reference));
        Assert.That(time, Is.EqualTo(reference));
        LiveTimelineTailMotionEvaluator.CalculateAnimationTime(out time, out frameTime,
            0, 2f, 0, true, spf, 90, 90 * spf, scales);
        reference = 0f; for (int i = 0; i < 90; ++i) reference += 2f * spf;
        Assert.That(frameTime, Is.EqualTo(reference));
    }

    [Test]
    public void AdvancingAndRepeatedFrameRespectNativeSubframeScaleBoundary()
    {
        float spf = LiveTimelineTailMotionEvaluator.SecondsPerFrame;
        var scales = new[] { new LiveTimelineKeyTimescaleData { frame = 30, Timescale = .25f } };
        float now = 30 * spf + .005f;
        LiveTimelineTailMotionEvaluator.CalculateAnimationTime(out float advance, out float integral,
            0, 1, 0, false, spf, 30, now, scales);
        LiveTimelineTailMotionEvaluator.CalculateAnimationTime(out float repeated, out float integralAgain,
            0, 1, 0, false, spf, 30, now, scales, 30, integral);
        float remainder = now - 30 * spf;
        Assert.That(advance, Is.EqualTo(integral + remainder));
        Assert.That(repeated, Is.EqualTo(integral + remainder * .25f));
        Assert.That(integralAgain, Is.EqualTo(integral));
    }

    [Test]
    public void RewindClockRecomputesAndKeyChangeRestarts()
    {
        float spf = LiveTimelineTailMotionEvaluator.SecondsPerFrame;
        var scales = new LiveTimelineKeyTimescaleDataList();
        scales.thisList.Add(new LiveTimelineKeyTimescaleData { frame = 0, Timescale = .3f });
        var keys = Track(Key(0), Key(90));
        var evaluator = new LiveTimelineTailMotionEvaluator();
        evaluator.Evaluate(keys, 70, 70 * spf);
        var rewind = evaluator.Evaluate(keys, 20, 20 * spf);
        float expected = 0; for (int i = 0; i < 20; ++i) expected += spf;
        Assert.That(rewind.AnimationTime, Is.EqualTo(20 * spf).Within(.000001f));
        evaluator.Reset(); evaluator.Evaluate(keys, 70, 70 * spf, scales);
        rewind = evaluator.Evaluate(keys, 20, 20 * spf, scales);
        var fresh = new LiveTimelineTailMotionEvaluator().Evaluate(keys, 20, 20 * spf, scales);
        Assert.That(rewind.AnimationTime, Is.EqualTo(fresh.AnimationTime));
        Assert.That(evaluator.Evaluate(keys, 90, 90 * spf, scales).FrameAnimationTime, Is.EqualTo(0));
    }

    [Test]
    public void NativeMasterIndexIsNotPrimaryKeyOrEditorRange()
    {
        var f = ReadFixture();
        var library = new LiveTailMotionLibrary(f.nativeOrderedTailRows.Select(x => new LiveTailMotionRow(x.id, x.motion_name)),
            new LiveResourceIndex(f.tailAssets.Select(x => x.n)));
        Assert.That(library.Count, Is.EqualTo(f.nativeOrderedTailRows.Length));
        foreach (var key in f.tailKeys.Where(x => x.UseTailRandomMotion != 0))
        {
            var resource = library.Resolve(key.MotionIndex);
            Assert.That(resource.Status, Is.EqualTo(LiveResourceStatus.Found));
            Assert.That(resource.Location.CatalogKey.ToLowerInvariant(), Does.EndWith(f.nativeOrderedTailRows[key.MotionIndex].motion_name.ToLowerInvariant()));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => library.Resolve(library.Count));
        var many = Enumerable.Range(0, 12).Select(i => new LiveTailMotionRow(500-i, "fixture_" + i)).ToArray();
        var extended = new LiveTailMotionLibrary(many, new LiveResourceIndex(new[] {
            string.Format(LiveTailMotionLibrary.EventTailMotionFormat, many[11].MotionName) }));
        Assert.That(extended.Resolve(11).Status, Is.EqualTo(LiveResourceStatus.Found));
    }

    [Test]
    public void MissingAndAmbiguousAssetsFailBeforeLoaderAndRetainIndexEvidence()
    {
        var rows = new[] { new LiveTailMotionRow(73, "fixture_tail") };
        string path = string.Format(LiveTailMotionLibrary.EventTailMotionFormat, rows[0].MotionName);
        var missing = new LiveTailMotionLibrary(rows, new LiveResourceIndex(new[] { "unrelated/fixture_tail" }));
        int loads = 0;
        Assert.Throws<InvalidOperationException>(() => missing.GetOrLoad(0, _ => { ++loads; return null; }));
        var ambiguous = new LiveTailMotionLibrary(rows, new LiveResourceIndex(new[] { path, path.ToLowerInvariant() }));
        Assert.That(ambiguous.Resolve(0).Status, Is.EqualTo(LiveResourceStatus.Ambiguous));
        Assert.Throws<InvalidOperationException>(() => ambiguous.GetOrLoad(0, _ => { ++loads; return null; }));
        Assert.That(loads, Is.EqualTo(0));
    }

    [Test, Category("RequiresUnityEngine")]
    public void ClipCachePreservesLoadedAssetIdentity()
    {
        var row = new LiveTailMotionRow(50, "fixture_tail");
        var library = new LiveTailMotionLibrary(new[] { row }, new LiveResourceIndex(new[] {
            string.Format(LiveTailMotionLibrary.EventTailMotionFormat, row.MotionName) }));
        var clip = new AnimationClip();
        try
        {
            int loads = 0;
            Assert.That(library.GetOrLoad(0, _ => { ++loads; return clip; }), Is.SameAs(clip));
            Assert.That(library.GetOrLoad(0, _ => { ++loads; return clip; }), Is.SameAs(clip));
            Assert.That(loads, Is.EqualTo(1));
        }
        finally { UnityEngine.Object.DestroyImmediate(clip); }
    }
}
