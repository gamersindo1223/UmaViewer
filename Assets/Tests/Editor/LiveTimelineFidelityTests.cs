using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class LiveTimelineFidelityTests
{
    private static LiveTimelineKeyFormationOffsetDataList Keys(params int[] frames)
    {
        var keys = new LiveTimelineKeyFormationOffsetDataList();
        foreach (int frame in frames)
        {
            keys.Add(new LiveTimelineKeyFormationOffsetData { frame = frame });
        }
        return keys;
    }

    private static void AssertKey(LiveTimelineKeyFormationOffsetDataList keys,
        LiveTimelineKeyIndex result, int index)
    {
        Assert.That(result, Is.SameAs(keys.TimeKeyIndex));
        Assert.That(result.index, Is.EqualTo(index));
        Assert.That(result.key, Is.SameAs(keys.At(index)));
        Assert.That(result.prevKey, Is.EqualTo(keys.At(index - 1)));
        Assert.That(result.nextKey, Is.EqualTo(keys.At(index + 1)));
    }

    private static void AssertReset(LiveTimelineKeyFormationOffsetDataList keys)
    {
        Assert.That(keys.TimeKeyIndex.index, Is.EqualTo(-1));
        Assert.That(keys.TimeKeyIndex.key, Is.Null);
        Assert.That(keys.TimeKeyIndex.prevKey, Is.Null);
        Assert.That(keys.TimeKeyIndex.nextKey, Is.Null);
    }

    private static void AssertVector(Vector3 actual, Vector3 expected)
    {
        Assert.That(actual.x, Is.EqualTo(expected.x).Within(0.00001f));
        Assert.That(actual.y, Is.EqualTo(expected.y).Within(0.00001f));
        Assert.That(actual.z, Is.EqualTo(expected.z).Within(0.00001f));
    }

    [Test]
    public void UpdateCurrentKey_RewindsFromLastKey()
    {
        var keys = Keys(0, 60, 120, 180, 240, 300);
        AssertKey(keys, keys.FindCurrentKey(5f), 5);

        AssertKey(keys, keys.UpdateCurrentKey(1.5f), 1);
    }

    [Test]
    public void UpdateCurrentKey_CrossesFourKeysInOneCall()
    {
        var keys = Keys(0, 60, 120, 180, 240, 300);
        keys.FindCurrentKey(0f);

        AssertKey(keys, keys.UpdateCurrentKey(4.25f), 4);
    }

    [Test]
    public void UpdateCurrentKey_ExactBoundarySelectsNewKey()
    {
        var keys = Keys(0, 60, 120);
        keys.FindCurrentKey(0.5f);

        AssertKey(keys, keys.UpdateCurrentKey(1f), 1);
    }

    [Test]
    public void UpdateCurrentKey_ColdCacheUsesFrameLookup()
    {
        var keys = Keys(0, 60, 120);

        AssertKey(keys, keys.UpdateCurrentKey(1.5f), 1);
    }

    [Test]
    public void UpdateCurrentKey_SameFrameRetainsCacheObjectAndNeighbors()
    {
        var keys = Keys(0, 60, 120);
        var cached = keys.FindCurrentKey(1.5f);
        var previous = cached.prevKey;
        var current = cached.key;
        var next = cached.nextKey;

        Assert.That(keys.UpdateCurrentKey(1.5f), Is.SameAs(cached));
        Assert.That(keys.UpdateCurrentKey(1.5f), Is.SameAs(cached));
        Assert.That(cached.prevKey, Is.SameAs(previous));
        Assert.That(cached.key, Is.SameAs(current));
        Assert.That(cached.nextKey, Is.SameAs(next));
    }

    [Test]
    public void UpdateCurrentKey_DuplicateFramesSelectsLastKeyAtBoundary()
    {
        var keys = Keys(0, 60, 60, 120);
        keys.FindCurrentKey(0f);

        AssertKey(keys, keys.UpdateCurrentKey(1f), 2);
        AssertKey(keys, keys.FindCurrentKey(1f), 2);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void BeforeFirstKey_ResetsAllCacheFieldsAndCanResume(bool update)
    {
        var keys = Keys(60, 120, 180);
        keys.FindCurrentKey(3f);
        var cached = keys.TimeKeyIndex;

        Assert.That(update ? keys.UpdateCurrentKey(0.5f) : keys.FindCurrentKey(0.5f), Is.Null);
        AssertReset(keys);
        Assert.That(keys.TimeKeyIndex, Is.SameAs(cached));
        AssertKey(keys, keys.UpdateCurrentKey(1f), 0);
    }

    [Test]
    public void EmptyList_AfterDirectClearResetsBothLookupPaths()
    {
        var keys = Keys(0, 60);
        keys.FindCurrentKey(1f);
        keys.FindKeyCached(60f, true);
        keys.thisList.Clear(); // Serialized/public list edits can bypass the mutator methods.

        Assert.That(keys.UpdateCurrentKey(2f), Is.Null);
        AssertReset(keys);
        Assert.That(keys.FindCurrentKey(2f), Is.Null);
        AssertReset(keys);
        Assert.That(keys.FindKeyCached(120f, false).index, Is.EqualTo(-1));
    }

    [Test]
    public void FindCurrentKeyLinear_BeforeFirstAlsoClearsCache()
    {
        var keys = Keys(60, 120);
        keys.FindCurrentKey(2f);

        Assert.That(keys.FindCurrentKeyLinear(0f), Is.Null);
        AssertReset(keys);
    }

    [Test]
    public void UpdateCurrentKey_UsesFrameInsteadOfStaleFrameSecond()
    {
        var keys = Keys(0, 120, 180);
        keys.FindCurrentKey(0f);
        Assert.That(keys.At(1).FrameSecond, Is.EqualTo(2d));
        keys.At(1).frame = 60;

        AssertKey(keys, keys.UpdateCurrentKey(1f), 1);
    }

    [Test]
    public void UpdateCurrentKey_DirectReplacementRefreshesSameFrameCache()
    {
        var keys = Keys(0, 60, 120);
        keys.FindCurrentKey(1.5f);
        keys.thisList[1] = new LiveTimelineKeyFormationOffsetData { frame = 60 };

        AssertKey(keys, keys.UpdateCurrentKey(1.5f), 1);
    }

    [TestCase("Add")]
    [TestCase("Insert")]
    [TestCase("Remove")]
    [TestCase("RemoveAt")]
    [TestCase("Clear")]
    [TestCase("Replace")]
    public void ListMutations_InvalidateCaches(string mutation)
    {
        var keys = Keys(0, 60, 120);
        keys.FindCurrentKey(1.5f);
        keys.FindKeyCached(90f, true);

        switch (mutation)
        {
            case "Add": keys.Add(new LiveTimelineKeyFormationOffsetData { frame = 180 }); break;
            case "Insert": keys.Insert(1, new LiveTimelineKeyFormationOffsetData { frame = 30 }); break;
            case "Remove": Assert.That(keys.Remove(keys.At(1)), Is.True); break;
            case "RemoveAt": keys.RemoveAt(1); break;
            case "Clear": keys.Clear(); break;
            case "Replace": keys[1] = new LiveTimelineKeyFormationOffsetData { frame = 90 }; break;
        }

        AssertReset(keys);
        var expected = keys.FindCurrentKey(90); // Integer overload takes frames, not seconds.
        var actual = keys.FindKeyCached(90f, false);
        Assert.That(actual.index, Is.EqualTo(expected.index));
        Assert.That(actual.key, Is.EqualTo(expected.key));
        if (expected.index >= 0)
            AssertKey(keys, keys.UpdateCurrentKey(1.5f), expected.index);
        else
            Assert.That(keys.UpdateCurrentKey(1.5f), Is.Null);
    }

    [Test]
    public void FormationOffset_DisabledPreservesAuthoredFrame778Y29Point6()
    {
        // Reported authored slot1/f778: no parent and height correction disabled.
        var key = new LiveTimelineKeyFormationOffsetData
        {
            frame = 778,
            Position = new Vector3(0f, 29.6f, 0f),
            ParentObjectName = string.Empty,
            isEnabledOffset = false,
            offsetMaxPosition = Vector3.one,
            offsetMinPosition = Vector3.one
        };

        Assert.That(LiveTimelineControl.ApplyFormationHeightOffset(
            key.Position, key, null, 0f, 190f, 158f), Is.EqualTo(key.Position));
    }

    [TestCase(174f, 0.5f, 0f)]
    [TestCase(144f, 0f, 0.5f)]
    [TestCase(158f, 0f, 0f)]
    [TestCase(0f, 0f, 0f)]
    [TestCase(-1f, 0f, 0f)]
    [TestCase(190f, 1f, 0f)]
    [TestCase(130f, 0f, 1f)]
    [TestCase(222f, 2f, 0f)]
    [TestCase(102f, 0f, 2f)]
    public void FormationOffset_UsesCharacterHeightWithoutClamping(float height, float maxRate, float minRate)
    {
        var key = new LiveTimelineKeyFormationOffsetData
        {
            isEnabledOffset = true,
            offsetMaxPosition = new Vector3(4f, 6f, 8f),
            offsetMinPosition = new Vector3(-6f, -8f, -10f)
        };
        var position = new Vector3(4f, 500f, -6f);
        var expected = position + key.offsetMaxPosition * maxRate + key.offsetMinPosition * minRate;

        AssertVector(LiveTimelineControl.ApplyFormationHeightOffset(
            position, key, null, 0f, height, 158f), expected);
    }

    [TestCase(190f, 1f)]
    [TestCase(130f, -1f)]
    public void FormationOffset_InterpolatesBothVectorsWithFormationRatio(float height, float sign)
    {
        var current = new LiveTimelineKeyFormationOffsetData
        {
            frame = 0,
            Position = new Vector3(0f, 8f, 0f),
            isEnabledOffset = true,
            offsetMaxPosition = new Vector3(2f, 4f, 6f),
            offsetMinPosition = new Vector3(-2f, -4f, -6f)
        };
        var next = new LiveTimelineKeyFormationOffsetData
        {
            frame = 60,
            Position = new Vector3(4f, 12f, 8f),
            interpolateType = LiveCameraInterpolateType.Linear,
            isEnabledOffset = false, // Native gates on the current key, not the next key.
            offsetMaxPosition = new Vector3(6f, 8f, 10f),
            offsetMinPosition = new Vector3(-6f, -8f, -10f)
        };
        float ratio = LiveTimelineControl.CalculateInterpolationValue(current, next, 15f);
        var position = Vector3.Lerp(current.Position, next.Position, ratio);

        AssertVector(LiveTimelineControl.ApplyFormationHeightOffset(
            position, current, next, ratio, height, 158f), position + new Vector3(3f, 5f, 7f) * sign);
    }

    [Test]
    public void FormationOffset_StepKeyDoesNotInterpolateOffsetVectors()
    {
        var current = new LiveTimelineKeyFormationOffsetData
        {
            isEnabledOffset = true,
            offsetMaxPosition = new Vector3(2f, 4f, 6f)
        };
        var next = new LiveTimelineKeyFormationOffsetData
        {
            interpolateType = LiveCameraInterpolateType.None,
            offsetMaxPosition = new Vector3(100f, 100f, 100f)
        };

        AssertVector(LiveTimelineControl.ApplyFormationHeightOffset(
            Vector3.zero, current, next, 1f, 190f, 158f), current.offsetMaxPosition);
    }

    [Test]
    public void FormationOffset_SuppliedBaselineKeepsNativeDivisor()
    {
        var key = new LiveTimelineKeyFormationOffsetData
        {
            isEnabledOffset = true,
            isEnabledOffsetCameraTargetChara = true,
            offsetMaxPosition = new Vector3(2f, 4f, 6f)
        };

        AssertVector(LiveTimelineControl.ApplyFormationHeightOffset(
            Vector3.zero, key, null, 0f, 186f, 170f), new Vector3(1f, 2f, 3f));
    }
}
