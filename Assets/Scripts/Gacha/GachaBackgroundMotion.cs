using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

// October TimelineBackGroundData.AlterUpdate 0x500A280: independent valid-only
// clip/head/speed state. A serialized clip pointer is not itself a command.
public static class GachaBackgroundMotion
{
    public readonly struct Sample
    {
        public readonly AnimationClip Clip;
        public readonly int OriginFrame;
        public readonly float HeadTime, Speed, Seconds;
        public readonly bool HasClipCommand, IsTimeBound;

        internal Sample(AnimationClip clip, int origin, float head, float speed, float seconds, bool hasCommand, bool bound)
        {
            Clip = clip; OriginFrame = origin; HeadTime = head; Speed = speed;
            Seconds = seconds; HasClipCommand = hasCommand; IsTimeBound = bound;
        }
    }

    public static Sample Evaluate(IReadOnlyList<TimelineKeyBackGroundData> keys, float time)
    {
        if (float.IsNaN(time) || float.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(time));
        int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(time));
        AnimationClip clip = null;
        int origin = -1;
        float head = 0, speed = 1;
        bool hasCommand = false;
        for (int i = 0; i <= index; i++)
        {
            var key = keys[i];
            if (key._isValidClip)
            {
                clip = key._clip;
                origin = key._frame;
                hasCommand = true;
            }
            if (key._motionHeadTime?._isValid == true) head = key._motionHeadTime._value;
            if (key._playSpeed?._isValid == true) speed = key._playSpeed._value;
        }
        // Reverse predicate0x5013E70 selects the nearest valid same-clip key; since
        // every valid assignment replaces Clip, the last valid key is that origin.
        // _isPlay/_playLength do not gate this native path. Loop controls _appTime,
        // not motion modulo; the clip/Animator owns wrapping.
        bool bound = index >= 0 && !keys[index].IsUnbindTime && clip != null && origin >= 0;
        float seconds = bound ? (time - GachaTimelineMath.Seconds(origin) - head) * speed : 0;
        if (float.IsNaN(seconds) || float.IsInfinity(seconds)) throw new InvalidOperationException("Nonfinite native background motion time.");
        return new Sample(clip, origin, head, speed, seconds, hasCommand, bound);
    }
}
