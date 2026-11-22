using System;

namespace Gallop.Live.Cutt
{
    // Native actor masks are contiguous, but LiveCharaPosition reserves18/19 for World/Camera.
    // artifacts/dump.cs Gallop.Live.Cutt.LiveCharaPosition + LiveCharaPositionFlag.
    public static class LiveCharaSlots
    {
        public static readonly int Count = CountBits((int)LiveCharaPositionFlag.All);
        private static readonly int Slot19 = CountBits((int)LiveCharaPositionFlag.Place19 - 1);
        private static readonly int Slot20 = CountBits((int)LiveCharaPositionFlag.Place20 - 1);

        public static int Index(LiveCharaPosition position)
        {
            if (position >= LiveCharaPosition.Place01 && position <= LiveCharaPosition.Place18) return (int)position;
            if (position == LiveCharaPosition.Place19) return Slot19;
            if (position == LiveCharaPosition.Place20) return Slot20;
            return -1;
        }

        public static LiveCharaPosition Position(int index)
        {
            if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
            if (index == Slot19) return LiveCharaPosition.Place19;
            if (index == Slot20) return LiveCharaPosition.Place20;
            return (LiveCharaPosition)index;
        }

        public static bool Contains(LiveCharaPositionFlag flags, int index)
            => index >= 0 && index < Count && ((int)flags & (1 << index)) != 0;

        private static int CountBits(int value)
        {
            int count = 0;
            for (uint bits = (uint)value; bits != 0; bits >>= 1) count += (int)(bits & 1);
            return count;
        }
    }
}
