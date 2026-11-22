using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Native BodyMotionPlayType is a sequence of states, not three simultaneous
    // height-blended clips. It consumes the SAME actor motionSec as ordinary motion.
    public readonly struct LiveNativeSystemMotionSample
    {
        public readonly AnimationClip Clip, BlendSource;
        public readonly float Time, SourceTime, Weight;
        public readonly bool Loop, SourceLoop, IsSecond;
        public LiveNativeSystemMotionSample(AnimationClip clip, float time, bool loop, bool second,
            AnimationClip source = null, float sourceTime = 0, bool sourceLoop = false, float weight = 1)
        { Clip = clip; Time = time; Loop = loop; IsSecond = second; BlendSource = source; SourceTime = sourceTime; SourceLoop = sourceLoop; Weight = weight; }
    }
    public sealed class LiveNativeSystemMotionPlayer
    {
        public const float NativeBlendTime = .23000000417232513f; //0x63C1DB8, UpdateSystemTextAnimation0x565281C.
        public sealed class BodySet
        {
            public readonly LiveNativeMotionSet Data;
            public readonly IReadOnlyList<AnimationClip> Clips;
            public BodySet(LiveNativeMotionSet data, IReadOnlyList<AnimationClip> clips)
            {
                Data = data ?? throw new ArgumentNullException(nameof(data)); Clips = clips ?? throw new ArgumentNullException(nameof(clips));
                int required = data.BodyMotionPlayType == 2 ? 3 : 1;
                if (clips.Count < required) throw new InvalidOperationException("Native system-text body set is missing state clips.");
                for (int i = 0; i < required; i++) if (clips[i] == null) throw new InvalidOperationException("Null native system-text state clip.");
            }
        }
        readonly BodySet first, second;
        readonly float secondStart;
        readonly bool sameBody;
        public BodySet Primary => first;
        public BodySet Secondary => second;
        public bool HasSecondary => second != null;
        public bool HasSameBody => sameBody;
        // The common secondary callback is independent of the selected Start/Loop/End
        // segment. A same-body transition still resets facial/ear/tail set-relative time.
        public float SecondaryActivationTime => secondStart + (sameBody || second == null ? 0f
            : first.Clips.Count >= 3 ? Mathf.Max(0f, first.Clips[2].length - NativeBlendTime) : 0f);
        public float SelectedSetTime(float motionSec)
        {
            LiveNativeMotionClock.Finite(motionSec, nameof(motionSec));
            float time = Mathf.Max(0f, motionSec);
            return second != null && time >= SecondaryActivationTime ? time - SecondaryActivationTime : time;
        }
        public LiveNativeSystemMotionPlayer(BodySet first, BodySet second, float secondStartSeconds)
        {
            this.first = first ?? throw new ArgumentNullException(nameof(first)); this.second = second;
            LiveNativeMotionClock.Finite(secondStartSeconds, nameof(secondStartSeconds));
            secondStart = secondStartSeconds;
            // CheckSecondMotionIsIdle0x564FE50 compares the first loaded body clip name.
            sameBody = second != null && first.Clips[0].name == second.Clips[0].name;
        }
        public LiveNativeSystemMotionSample Sample(float motionSec)
        {
            LiveNativeMotionClock.Finite(motionSec, nameof(motionSec));
            float time = Mathf.Max(0, motionSec);
            if (second == null) return State(first, time, null, 0, false);
            if (sameBody) return State(first, time, null, 0, time >= secondStart);
            // GetSecondMotionStartDelay0x5650220 only adds end.length-.23 for triple.
            float switchTime = SecondaryActivationTime;
            if (time < switchTime) return State(first, time, first.Data.BodyMotionPlayType == 2 ? secondStart : (float?)null, 0, false);
            var incoming = State(second, Mathf.Max(0, time - switchTime), null, 0, true);
            float blend = Mathf.Clamp01((time - switchTime) / NativeBlendTime);
            if (blend >= 1) return incoming;
            var outgoing = State(first, time, first.Data.BodyMotionPlayType == 2 ? secondStart : (float?)null, 0, false);
            return new LiveNativeSystemMotionSample(incoming.Clip, incoming.Time, incoming.Loop, true,
                outgoing.Clip, outgoing.Time, outgoing.Loop, blend);
        }
        static LiveNativeSystemMotionSample State(BodySet set, float time, float? endStart, float offset, bool second)
        {
            switch (set.Data.BodyMotionPlayType)
            {
                case 1: return new LiveNativeSystemMotionSample(set.Clips[0], time, false, second);
                case 4: return new LiveNativeSystemMotionSample(set.Clips[0], time, true, second);
                case 2:
                    if (endStart.HasValue && time >= endStart.Value)
                    {
                        float endTime = Mathf.Max(0, time - endStart.Value);
                        float blend = Mathf.Clamp01(endTime / NativeBlendTime);
                        return new LiveNativeSystemMotionSample(set.Clips[2], endTime, false, second,
                            blend < 1 ? set.Clips[1] : null, Mathf.Max(0, time - set.Clips[0].length), true, blend);
                    }
                    if (time < set.Clips[0].length) return new LiveNativeSystemMotionSample(set.Clips[0], time, false, second);
                    return new LiveNativeSystemMotionSample(set.Clips[1], time - set.Clips[0].length, true, second);
                case 3: throw new InvalidOperationException("Native additive system-text set must be bound over its authored idle state.");
                default: throw new InvalidOperationException("Unknown native system-text body play type " + set.Data.BodyMotionPlayType);
            }
        }
    }
}
