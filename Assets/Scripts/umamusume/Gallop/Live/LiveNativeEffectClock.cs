using System;

namespace Gallop.Live
{
    /// <summary>One accepted native simulation tick. This is not a camera/capture timestamp.</summary>
    public readonly struct LiveNativeEffectClock : IEquatable<LiveNativeEffectClock>
    {
        public readonly long Tick;
        // A new epoch explicitly reinitializes a live/worksheet, just as native construction
        // does. A scrub within an epoch is NOT a request to synthesize particle history.
        public readonly int Epoch;
        public readonly float TimelineTime, NativeDeltaTime, TimelineSpeed;
        public readonly bool Paused, ExplicitScrub;

        public LiveNativeEffectClock(long tick, int epoch, float timelineTime, float nativeDeltaTime,
            float timelineSpeed, bool paused, bool explicitScrub = false)
        {
            if (tick < 0 || epoch < 0) throw new ArgumentOutOfRangeException(nameof(tick));
            Finite(timelineTime, nameof(timelineTime)); Finite(nativeDeltaTime, nameof(nativeDeltaTime));
            Finite(timelineSpeed, nameof(timelineSpeed));
            // Native Effect.Update0x4D88672..88742 consumes signed authored speed.
            // Delta remains elapsed simulation time; only SIMULATE startup clamps progress.
            if (nativeDeltaTime < 0) throw new ArgumentOutOfRangeException(nameof(nativeDeltaTime));
            if ((paused || explicitScrub) && nativeDeltaTime != 0)
                throw new ArgumentException("Paused/scrub EFFECT packets cannot spend native simulation time.");
            Tick = tick; Epoch = epoch; TimelineTime = timelineTime; NativeDeltaTime = nativeDeltaTime;
            TimelineSpeed = timelineSpeed; Paused = paused; ExplicitScrub = explicitScrub;
        }
        public bool Equals(LiveNativeEffectClock other) => Tick == other.Tick && Epoch == other.Epoch
            && TimelineTime == other.TimelineTime && NativeDeltaTime == other.NativeDeltaTime
            && TimelineSpeed == other.TimelineSpeed && Paused == other.Paused && ExplicitScrub == other.ExplicitScrub;
        public override bool Equals(object obj) => obj is LiveNativeEffectClock clock && Equals(clock);
        public override int GetHashCode() => Tick.GetHashCode() ^ Epoch;
        internal static void Finite(float value, string name)
        { if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(name); }
    }

    /// <summary>October LiveTimelineKeyEffectData flags, not observed-song heuristics.</summary>
    public static class LiveNativeEffectFlags
    {
        // dump.cs TDI28387 and getters0x4E07820..4E07960.
        public const int Loop = 0x40000, Play = 0x80000, Clear = 0x100000;
        public const int Transparent = 0x400000, ColorPowerRgb = 0x800000, ParticleParameter = 0x1000000;
        public const int CancelOwnerScaleX = 0x2000000, CancelOwnerScaleY = 0x4000000, CancelOwnerScaleZ = 0x8000000;
        public const int Simulate = 0x10000000, ExcludeColorCorrection = 0x20000000, DisableTimescale = 0x40000000;
        public static bool Has(int attribute, int flag) => (attribute & flag) != 0;
        public static float Speed(int attribute, float timelineSpeed) => Has(attribute, DisableTimescale) ? 1f : timelineSpeed;
        public static float InitialProgress(int attribute, int keyFrame, float timelineTime, float speed)
        {
            // AlterUpdate_Effect0x4DCA956..9A3. The SIMULATE bit is mandatory;
            // assigning liveTime to the ongoing particle/animator clock is not equivalent.
            return Has(attribute, Simulate) ? Math.Max(0f, (timelineTime - keyFrame / 60f) * speed) : 0f;
        }
    }
}
