using System;
using System.Collections.Generic;

namespace Gallop.Live.Cutt
{
    public sealed class LiveTailMotionSample
    {
        public LiveTimelineKeyTailMotionData Key { get; internal set; }
        public int KeyIndex { get; internal set; } = -1;
        public int Frame { get; internal set; }
        public float Time { get; internal set; }
        public float AnimationTime { get; internal set; }
        public float FrameAnimationTime { get; internal set; }
        public bool KeyChanged { get; internal set; }
        public bool Rewound { get; internal set; }
        public bool HasMotion => Key != null && Key.UseTailRandomMotion;
    }

    /// <summary>
    /// One evaluator per bound facial track/character. The returned sample is a stable,
    /// borrowed object, valid until the next Evaluate; Key is the original authored object.
    /// No Time.deltaTime, physics stepping, animation sampling or scene ownership here.
    /// </summary>
    public sealed class LiveTimelineTailMotionEvaluator
    {
        // SetupFacialUpdateInfo_Tail 0x4DF2B3E reads the native 1/60-second frame constant.
        public const float SecondsPerFrame = 1f / LiveTimelineControl.kTargetFpsF;
        private readonly LiveTailMotionSample sample = new LiveTailMotionSample();
        private LiveTimelineKeyTailMotionDataList previousTrack;
        private LiveTimelineKeyTimescaleDataList previousScales;
        private LiveTimelineKeyTailMotionData previousKey;
        private int previousClockFrame = -1;
        private float previousFrameTime;
        private float previousTime;
        private int previousFrame;
        private bool hasPrevious;

        public LiveTailMotionSample Evaluate(LiveTimelineKeyTailMotionDataList keys,
            int frame, float time, LiveTimelineKeyTimescaleDataList timescales = null,
            TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            LiveTimelineAdapterUtility.RequireFinite(time, nameof(time));
            int index = LiveTimelineAdapterUtility.CanPlay(keys, playMode)
                ? LiveTimelineAdapterUtility.FindIndex(keys.thisList, frame) : -1;
            var key = index >= 0 ? keys.thisList[index] : null;
            bool rewound = hasPrevious && (time < previousTime || frame < previousFrame);
            bool changed = !ReferenceEquals(keys, previousTrack) || !ReferenceEquals(key, previousKey);
            if (changed || rewound || !ReferenceEquals(timescales, previousScales))
            {
                previousClockFrame = -1;
                previousFrameTime = 0f;
            }
            sample.Key = key;
            sample.KeyIndex = index;
            sample.Frame = frame;
            sample.Time = time;
            sample.KeyChanged = changed;
            sample.Rewound = rewound;
            sample.AnimationTime = sample.FrameAnimationTime = 0f;
            if (key != null && key.UseTailRandomMotion)
            {
                LiveTimelineAdapterUtility.RequireFinite(key.PlaySpeed, nameof(key.PlaySpeed));
                // Selection uses currentFrame, but animation truncates time/spf. Preserve both
                // inputs: quantizing the entire time loses the native subframe animation.
                double clock = (double)time / SecondsPerFrame;
                if (clock < int.MinValue || clock > int.MaxValue)
                    throw new ArgumentOutOfRangeException(nameof(time));
                int clockFrame = (int)(time / SecondsPerFrame);
                CalculateAnimationTime(out float animationTime, out float frameTime,
                    key.frame, key.PlaySpeed, 0, key.IsTimescaleDisabled, SecondsPerFrame,
                    clockFrame, time, timescales?.thisList, previousClockFrame, previousFrameTime);
                sample.AnimationTime = animationTime;
                sample.FrameAnimationTime = frameTime;
                previousClockFrame = clockFrame;
                previousFrameTime = frameTime;
            }
            else
            {
                previousClockFrame = -1;
                previousFrameTime = 0f;
            }
            previousTrack = keys;
            previousScales = timescales;
            previousKey = key;
            previousFrame = frame;
            previousTime = time;
            hasPrevious = true;
            return sample;
        }

        /// <summary>Invalidate after editing timescale values, rebinding or an explicit seek.</summary>
        public void Reset()
        {
            previousTrack = null;
            previousScales = null;
            previousKey = null;
            previousClockFrame = -1;
            previousFrameTime = 0f;
            hasPrevious = false;
            sample.Key = null;
            sample.KeyIndex = -1;
            sample.Frame = 0;
            sample.Time = sample.AnimationTime = sample.FrameAnimationTime = 0f;
            sample.KeyChanged = sample.Rewound = false;
        }

        // Current LiveTimelineUtil.GetAnimationTime 0x4E2F510; older motion-key overload
        // 0x4A47290 in decoded_windows. Keep FLOAT per-frame accumulation, not a continuous
        // double integral. This is an animation clock, NOT DynamicBone dt scaling.
        // Native subframe behavior is asymmetric: an advancing call uses the last integrated
        // frame's scale, a repeated same-frame call uses that frame's scale (0x4E2F76D).
        public static void CalculateAnimationTime(out float animationTime, out float frameAnimationTime,
            int startFrame, float playSpeed, int motionHeadFrame, bool isTimescaleDisabled,
            float secondsPerFrame, int currentFrame, float currentTime,
            IReadOnlyList<LiveTimelineKeyTimescaleData> timescales,
            int prevFrame = -1, float prevFrameAnimationTime = 0f)
        {
            LiveTimelineAdapterUtility.RequireFinite(playSpeed, nameof(playSpeed));
            LiveTimelineAdapterUtility.RequireFinite(currentTime, nameof(currentTime));
            LiveTimelineAdapterUtility.RequireFinite(secondsPerFrame, nameof(secondsPerFrame));
            if (secondsPerFrame <= 0f) throw new ArgumentOutOfRangeException(nameof(secondsPerFrame));
            float remainder = (currentTime - currentFrame * secondsPerFrame) * playSpeed;
            if (remainder <= 0f) remainder = 0f;
            if (IsDefaultTimescale(timescales, startFrame, currentFrame))
            {
                frameAnimationTime = (Math.Max(currentFrame - startFrame, 0) * playSpeed + motionHeadFrame) * secondsPerFrame;
                animationTime = frameAnimationTime + remainder;
                return;
            }
            float scale = 1f;
            if (currentFrame == prevFrame)
            {
                frameAnimationTime = prevFrameAnimationTime;
                scale = isTimescaleDisabled ? 1f : GetTimescale(timescales, currentFrame);
            }
            else
            {
                int first = startFrame;
                frameAnimationTime = motionHeadFrame * secondsPerFrame;
                if (currentFrame > prevFrame && prevFrame > startFrame && prevFrame >= 0)
                {
                    first = prevFrame;
                    frameAnimationTime = prevFrameAnimationTime;
                }
                float step = playSpeed * secondsPerFrame;
                for (int f = first; f < currentFrame; ++f)
                {
                    scale = isTimescaleDisabled ? 1f : GetTimescale(timescales, f);
                    frameAnimationTime += step * scale;
                }
            }
            animationTime = frameAnimationTime + remainder * scale;
        }

        private static bool IsDefaultTimescale(IReadOnlyList<LiveTimelineKeyTimescaleData> keys, int start, int end)
        {
            // IsDefaultTimescale 0x4DEE510 includes the last key at/before start.
            if (keys == null) return true;
            for (int i = keys.Count - 1; i >= 0; --i)
            {
                var key = keys[i];
                if (key == null || key.frame > end) continue;
                if (key.Timescale != 1f) return false;
                if (key.frame < start) break;
            }
            return true;
        }

        private static float GetTimescale(IReadOnlyList<LiveTimelineKeyTimescaleData> keys, int frame)
        {
            int index = LiveTimelineAdapterUtility.FindIndex(keys, frame);
            return index < 0 ? 1f : keys[index].Timescale; // 0x4DEBA90 / older 0x49FAC40
        }
    }

    internal static class LiveTimelineAdapterUtility
    {
        internal static bool CanPlay<T>(LiveTimelineKeyDataListTemplate<T> keys, TimelinePlayerMode mode)
            where T : LiveTimelineKey
        {
            return keys != null && keys.thisList != null &&
                !keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && keys.EnablePlayModeTimeline(mode);
        }

        internal static int FindIndex<T>(IReadOnlyList<T> keys, int frame) where T : LiveTimelineKey
        {
            // No key cloning or per-key Disable filter: native Tail/Wind dispatch gates on
            // list attributes/playMode. Last equal-frame key wins, including after a rewind.
            if (keys == null) return -1;
            for (int i = keys.Count - 1; i >= 0; --i)
                if (keys[i] != null && keys[i].frame <= frame) return i;
            return -1;
        }

        internal static void RequireFinite(float value, string name)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(name);
        }
    }
}
