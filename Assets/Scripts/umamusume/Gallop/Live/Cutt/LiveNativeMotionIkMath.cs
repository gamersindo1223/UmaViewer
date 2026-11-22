using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Exact LiveIK.GetAnimRate0x50A2130 and Center/Outside/Mix implementations.
    // Values are intentionally not normalized/clamped: the native animation mixer
    // owns blend normalization, and Mix can contribute both neighbour clips.
    public static class LiveNativeMotionIkMath
    {
        public static Vector3 Default => new Vector3(1f, 0f, 0f);
        public static Vector3 Height(float rate) => new Vector3(rate, 1f - rate, 0f);
        public static Vector3 Outside(float ownRate, float centerRate)
        {
            if (ownRate >= centerRate) return Default;
            float first = 1f - centerRate + ownRate;
            return new Vector3(first, 1f - first, 0f);
        }
        public static Vector3 Mix(float ownRate, float? leftRate, float? rightRate)
        {
            float left = 0f, right = 0f, sum = 0f; int count = 0;
            if (leftRate.HasValue) { left = Neighbor(ownRate, leftRate.Value); sum += left; count++; }
            if (rightRate.HasValue) { right = Neighbor(ownRate, rightRate.Value); sum += right; count++; }
            // The dispatcher never installs neighbourless Mix. Diagnose a manually
            // malformed graph here rather than propagating native0x50AC12D's0/0.
            if (count == 0) throw new InvalidOperationException("Native Mix IK requires at least one resolved neighbour.");
            return new Vector3(1f - sum / count, left, right);
        }
        static float Neighbor(float own, float neighbour)
        {
            //0x50AC0A3..CB: a shorter/equal neighbour uses1-(1-own)*.1;
            // a taller neighbour uses1-(neighbour-own)*1.2, not an inverse height lerp.
            float difference = neighbour - own;
            return 1f - (difference > 0f ? difference * 1.2000000476837158f : (1f - own) * .10000000149011612f);
        }
        public static float Interpolation(LiveTimelineKeyFormationOffsetData current,
            LiveTimelineKeyFormationOffsetData next, int frame)
        {
            // Mic0x4DD0C3D calls integer-frame CalculateInterpolationValue0x4DE86C0.
            // Keep integer subtraction before conversion; easing uses the unclamped
            // elapsed frame, while Linear/Curve clamp the normalized interval.
            if (current == null || next == null) throw new ArgumentNullException();
            int elapsed = unchecked(frame - current.frame);
            int duration = unchecked(next.frame - current.frame);
            switch (next.interpolateType)
            {
                case LiveCameraInterpolateType.Linear: return Mathf.Clamp01((float)elapsed / duration);
                case LiveCameraInterpolateType.Curve:
                    if (next.curve == null) throw new InvalidOperationException("Native Mic offset interpolation curve is missing.");
                    return next.curve.Evaluate(Mathf.Clamp01((float)elapsed / duration));
                case LiveCameraInterpolateType.Ease:
                    return LiveTimelineEasing.GetValue(next.easingType, elapsed, 0f, 1f, duration);
                default: return 0f;
            }
        }
        public static float OutsidePositionScale(float ownHeightScale, float centerHeightScale)
        {
            //0x50AD15A..1B2, native instruction order retained.
            float own = (ownHeightScale - .8270000219345093f) / .32499998807907104f * .16249999403953552f;
            float center = (centerHeightScale - .8270000219345093f) / .32499998807907104f * .16249999403953552f;
            return center + ownHeightScale - own;
        }
    }
}
