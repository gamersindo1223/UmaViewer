using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public readonly struct LiveFormationState
    {
        public readonly LiveTimelineKeyFormationOffsetData Key;
        public readonly Vector3 Position, OffsetMax, OffsetMin, WorldOrigin, DirtEnergy;
        public readonly float RotationY, LocalRotationY, WorldRotationY, ScaleFactor;
        public readonly Color EmissiveColor, DirtColor, DirtRimSpecularColor, DirtToonColor;
        public readonly float EmissiveSpeed, EmissiveEnergy, EmissiveIntensity, EmissiveRimPower, EmissiveRimIntensity;
        public readonly bool EmissiveCenter;
        internal LiveFormationState(LiveTimelineKeyFormationOffsetData current, LiveTimelineKeyFormationOffsetData next, float t)
        {
            Key = current;
            bool blend = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            float Float(float a, float b) => blend ? a + (b - a) * t : a;
            Vector3 Vector(Vector3 a, Vector3 b) => blend ? Vector3.LerpUnclamped(a, b, t) : a;
            Color Colour(Color a, Color b) => blend ? Color.LerpUnclamped(a, b, t) : a;
            next = next ?? current;
            Position = Vector(current.Position, next.Position);
            RotationY = Float(current.RotationY, next.RotationY); LocalRotationY = Float(current.LocalRotationY, next.LocalRotationY);
            ScaleFactor = current.IsEnabledScaleFactor && next.IsEnabledScaleFactor ? Float(current.ScaleFactor, next.ScaleFactor) : current.ScaleFactor;
            OffsetMax = current.isEnabledOffset ? Vector(current.offsetMaxPosition, next.offsetMaxPosition) : Vector3.zero;
            OffsetMin = current.isEnabledOffset ? Vector(current.offsetMinPosition, next.offsetMinPosition) : Vector3.zero;
            WorldOrigin = current.IsWorldSpace ? Vector(current.WorldSpaceOrigin, next.WorldSpaceOrigin) : Vector3.zero;
            WorldRotationY = current.IsWorldSpace ? Float(current.WorldRotationY, next.WorldRotationY) : 0;
            // AlterUpdate_FormationOffset0x4DCD570 and UpdateCharactorLocater0x4DF481C:
            // IsEmissiveColor is the controlling gate, not the later inspector booleans.
            EmissiveColor = current.IsEmissiveColor ? Colour(current.EmissiveColor, next.EmissiveColor) : Color.black;
            EmissiveSpeed = current.IsEmissiveColor ? Float(current.EmissiveScrollTimeScale, next.EmissiveScrollTimeScale) : 0;
            EmissiveEnergy = current.IsEmissiveColor ? Float(current.EmissiveScrollEnergyScale, next.EmissiveScrollEnergyScale) : 0;
            EmissiveIntensity = current.IsEmissiveColor ? Float(current.EmissiveIntensity, next.EmissiveIntensity) : 1;
            EmissiveRimPower = current.IsEmissiveColor ? Float(current.EmissiveRimPower, next.EmissiveRimPower) : 1;
            EmissiveRimIntensity = current.IsEmissiveColor ? Float(current.EmissiveRimIntensity, next.EmissiveRimIntensity) : 1;
            EmissiveCenter = current.IsEmissiveColor && current.IsEmissiveCenter;
            DirtEnergy = new Vector3(Float(current.DirtEnergyR, next.DirtEnergyR), Float(current.DirtEnergyG, next.DirtEnergyG), Float(current.DirtEnergyB, next.DirtEnergyB));
            DirtColor = Colour(current.DirtColor, next.DirtColor);
            DirtRimSpecularColor = Colour(current.DirtRimSpecularColor, next.DirtRimSpecularColor);
            DirtToonColor = Colour(current.DirtToonColor, next.DirtToonColor);
        }
    }
    public static class LiveFormationEvaluator
    {
        // Caller supplies CalculateInterpolationValue's ratio (destination-key interpolation).
        // No seconds/frame conversions or a second interpolation curve in this evaluator.
        public static LiveFormationState Evaluate(LiveTimelineKeyFormationOffsetData current,
            LiveTimelineKeyFormationOffsetData next, float ratio)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            return new LiveFormationState(current, next, ratio);
        }
    }
}
