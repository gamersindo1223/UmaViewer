using System;
using UnityEngine;

namespace Gallop.Live
{
    // Native RandomTable<float> (TDI28245). This is separate from Blink's ratio table:
    // one row per positive bucket, a precomputed stack, and one advance per live tick.
    public sealed class LiveNativeRandomTable
    {
        // Director.Start0x4D3788E/98 requests16 buckets and256 stack entries. Bucket0
        // is the protocol's zero value, so Build0x10589E0 allocates only15 random rows.
        public const int DirectorBucketCount = 16, DirectorStackSize = 256;
        private readonly float[,] values;
        public int BucketCount => values.GetLength(0);
        public int StackSize => values.GetLength(1);
        public int StackIndex { get; private set; }
        public long PublishedTick { get; private set; } = -1;

        public LiveNativeRandomTable(int bucketCount, int stackSize, Func<int, int, float> generator)
        {
            if (bucketCount < 1 || stackSize < 1) throw new ArgumentOutOfRangeException(nameof(bucketCount));
            if (generator == null) throw new ArgumentNullException(nameof(generator));
            values = new float[bucketCount - 1, stackSize];
            // Native generator receives the ONE-based bucket, then zero-based stack.
            for (int bucket = 0; bucket < BucketCount; bucket++)
                for (int stack = 0; stack < StackSize; stack++)
                    values[bucket, stack] = generator(bucket + 1, stack);
        }

        public static LiveNativeRandomTable CreateDirectorTable()
            // Director.<>c.<Start>b__230_0 at0x4D6FE50 tailcalls UnityEngine.Random.value
            // (0x5D5ABB0), ignoring both indices. Never System.Random, a fixed seed or noise.
            => new LiveNativeRandomTable(DirectorBucketCount, DirectorStackSize, (bucket, stack) => UnityEngine.Random.value);

        public float Get(int bucket)
        {
            // get_Item0x1058B90 returns0 for nonpositive OR above-range buckets;
            // valid positive indices read [bucket-1,currentStack], never wrap the bucket.
            return bucket <= 0 || bucket > BucketCount ? 0 : values[bucket - 1, StackIndex];
        }

        public void Advance(long tick)
        {
            if (tick < 0 || tick < PublishedTick) throw new ArgumentOutOfRangeException(nameof(tick));
            if (tick == PublishedTick) return;
            // Director.AlterUpdateTimeline0x4D1F168 advances before channel evaluation.
            // RandomTable.Update0x1058B10: (++stack)%stackSize, even on a zero-delta tick.
            StackIndex = (StackIndex + 1) % StackSize;
            PublishedTick = tick;
        }
    }
}
