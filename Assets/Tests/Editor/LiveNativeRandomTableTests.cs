using System;
using System.Collections.Generic;
using Gallop.Live;
using NUnit.Framework;

public sealed class LiveNativeRandomTableTests
{
    [Test]
    public void GeneratorReceivesPositiveBucketAndZeroBasedStackInNativeOrder()
    {
        var calls = new List<(int, int)>();
        var table = new LiveNativeRandomTable(4, 2, (bucket, stack) =>
        {
            calls.Add((bucket, stack));
            return bucket * 10 + stack;
        });
        Assert.That(table.BucketCount, Is.EqualTo(3));
        Assert.That(table.StackSize, Is.EqualTo(2));
        Assert.That(calls, Is.EqualTo(new[] { (1, 0), (1, 1), (2, 0), (2, 1), (3, 0), (3, 1) }));
        Assert.That(table.Get(1), Is.EqualTo(10));
        Assert.That(table.Get(3), Is.EqualTo(30));
        Assert.That(table.Get(0), Is.Zero);
        Assert.That(table.Get(-9), Is.Zero);
        Assert.That(table.Get(4), Is.Zero, "Native bounds do not wrap positive bucket indices.");
    }

    [Test]
    public void AcceptedTicksAdvanceBeforeSamplingAndNeverUseTickAsArrayIndex()
    {
        var table = new LiveNativeRandomTable(2, 3, (bucket, stack) => stack);
        Assert.That(table.Get(1), Is.Zero);
        table.Advance(17);
        Assert.That(table.Get(1), Is.EqualTo(1));
        table.Advance(17);
        Assert.That(table.Get(1), Is.EqualTo(1), "A camera callback cannot consume another table entry.");
        table.Advance(100);
        Assert.That(table.Get(1), Is.EqualTo(2));
        table.Advance(101);
        Assert.That(table.Get(1), Is.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Advance(100));
        Assert.That(table.PublishedTick, Is.EqualTo(101));
    }

    [Test]
    public void NativeDirectorDimensionsReserveTheZeroBucketWithoutCallingGenerator()
    {
        int calls = 0;
        var table = new LiveNativeRandomTable(LiveNativeRandomTable.DirectorBucketCount,
            LiveNativeRandomTable.DirectorStackSize, (bucket, stack) => { calls++; return bucket; });
        Assert.That(table.BucketCount, Is.EqualTo(15));
        Assert.That(table.StackSize, Is.EqualTo(256));
        Assert.That(calls, Is.EqualTo(3840));
        Assert.That(table.Get(15), Is.EqualTo(15));
        Assert.That(table.Get(16), Is.Zero);
    }

    [Test]
    public void OnlyZeroBucketIsValidAndInvalidAllocationInputsFailBeforeGeneration()
    {
        var table = new LiveNativeRandomTable(1, 1, (bucket, stack) => throw new InvalidOperationException());
        table.Advance(0);
        Assert.That(table.Get(0), Is.Zero);
        Assert.That(table.Get(1), Is.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => new LiveNativeRandomTable(0, 2, (a, b) => 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LiveNativeRandomTable(2, 0, (a, b) => 0));
        Assert.Throws<ArgumentNullException>(() => new LiveNativeRandomTable(2, 2, null));
    }
}
