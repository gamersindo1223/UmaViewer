using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>Authored CRI beat grid used when native selector tracks retain timing
    /// metadata (TLV136). Values are read from the command, never a per-song BPM table.
    /// Native decode0x79790->7B3E5/7BE33: BE float BPM plus signed BE64 offset.</summary>
    public sealed class LiveNativeRosterBeatGrid
    {
        public float BeatsPerMinute { get; }
        public long OffsetMicroseconds { get; }
        public LiveNativeRosterBeatGrid(float beatsPerMinute,long offsetMicroseconds)
        {
            if(float.IsNaN(beatsPerMinute)||float.IsInfinity(beatsPerMinute)||beatsPerMinute<=0)
                throw new ArgumentOutOfRangeException(nameof(beatsPerMinute));
            BeatsPerMinute=beatsPerMinute;OffsetMicroseconds=offsetMicroseconds;
        }
        public double BeatAtMicroseconds(long time)=>((double)time-OffsetMicroseconds)*BeatsPerMinute/60000000d;
        public long MicrosecondsAtBeat(double beat)=>checked((long)(beat*60000000d/BeatsPerMinute)+OffsetMicroseconds);
    }
}
