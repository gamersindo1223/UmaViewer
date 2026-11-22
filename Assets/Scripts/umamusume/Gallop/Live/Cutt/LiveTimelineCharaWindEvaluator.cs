using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public enum LiveCharaWindCommand { None, ApplyNativePayload, EndWind }

    public sealed class LiveCharaWindSample
    {
        public LiveCharaWindCommand Command { get; internal set; }
        public LiveTimelineKeyCharaWind Key { get; internal set; }
        public LiveTimelineKeyCharaWind NextKey { get; internal set; }
        public int KeyIndex { get; internal set; } = -1;
        public int Frame { get; internal set; }
        public float Time { get; internal set; }
        public bool Rewound { get; internal set; }
        public float Interpolation { get; internal set; }
        public CySpringWindParam NativePayload => Command == LiveCharaWindCommand.ApplyNativePayload ? Key.WindParam : null;
        public CySpringWindParam InterpolatedPayload { get; internal set; }
        // True only after a character's native runtime or explicit legacy compatibility
        // binding consumes this sample. This flag alone does not assert native fidelity.
        public bool HasSolverBinding { get; internal set; }
    }

    /// <summary>
    /// Pure per-character native payload adapter. Return value and interpolation workspace have
    /// stable identities; do not retain them as immutable snapshots. No m_Force approximation.
    /// </summary>
    public sealed class LiveTimelineCharaWindEvaluator
    {
        private readonly LiveCharaWindSample sample = new LiveCharaWindSample();
        private readonly CySpringWindParam interpolated = new CySpringWindParam();
        private bool hasPrevious;
        private int previousFrame;
        private float previousTime;

        public LiveCharaWindSample Evaluate(LiveTimelineKeyCharaWindDataList keys,
            int frame, float time, TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            LiveTimelineAdapterUtility.RequireFinite(time, nameof(time));
            int index = LiveTimelineAdapterUtility.CanPlay(keys, playMode)
                ? LiveTimelineAdapterUtility.FindIndex(keys.thisList, frame) : -1;
            sample.KeyIndex = index;
            sample.Key = index >= 0 ? keys.thisList[index] : null;
            sample.NextKey = index >= 0 && index + 1 < keys.thisList.Count ? keys.thisList[index + 1] : null;
            sample.Frame = frame;
            sample.Time = time;
            sample.Rewound = hasPrevious && (frame < previousFrame || time < previousTime);
            sample.Interpolation = 0f;
            sample.InterpolatedPayload = null;
            sample.Command = LiveCharaWindCommand.None;
            sample.HasSolverBinding = false;
            previousFrame = frame;
            previousTime = time;
            hasPrevious = true;
            var key = sample.Key;
            if (key == null) return sample;
            if (!key.IsEnableWind)
            {
                sample.Command = LiveCharaWindCommand.EndWind;
                return sample;
            }
            CySpringWindParam.Validate(key.WindParam);
            var next = sample.NextKey;
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                CySpringWindParam.Validate(next.WindParam);
                sample.Interpolation = CalculateInterpolation(key, next, frame);
                Interpolate(key.WindParam, next.WindParam, interpolated, sample.Interpolation);
            }
            else interpolated.CopyFrom(key.WindParam);
            sample.InterpolatedPayload = interpolated;
            sample.Command = LiveCharaWindCommand.ApplyNativePayload;
            // IMPORTANT: old 0x49D7840 and current 0x4DC85C0 compute _tempWindParam,
            // but ApplyWindData receives CURRENT key.WindParam (current 0x4DC8AC5).
            // Do not dispatch the interpolation workspace instead or mutate either source.
            // Expose both so integration can verify this native behavior.
            return sample;
        }

        // Same native destination-key interpolation (old 0x49F7980/current 0x4DE86C0),
        // without LiveTimelineControl's renderer-dependent static initializer. Curve uses the
        // actual Unity AnimationCurve; only that branch requires an engine-backed curve object.
        private static float CalculateInterpolation(LiveTimelineKeyCharaWind previous, LiveTimelineKeyCharaWind next, int frame)
        {
            float duration = next.frame - previous.frame;
            float elapsed = frame - previous.frame;
            switch (next.interpolateType)
            {
                case LiveCameraInterpolateType.Linear: return Mathf.Clamp01(elapsed / duration);
                case LiveCameraInterpolateType.Curve:
                    if (next.curve == null) throw new ArgumentException("An authored wind interpolation curve is missing.");
                    return next.curve.Evaluate(Mathf.Clamp01(elapsed / duration));
                case LiveCameraInterpolateType.Ease:
                    return LiveTimelineEasing.GetValue(next.easingType, elapsed, 0f, 1f, duration);
                default: return 0f;
            }
        }

        public void Reset()
        {
            hasPrevious = false;
            sample.Command = LiveCharaWindCommand.None;
            sample.HasSolverBinding = false;
            sample.Key = sample.NextKey = null;
            sample.KeyIndex = -1;
            sample.InterpolatedPayload = null;
            sample.Frame = 0;
            sample.Time = sample.Interpolation = 0f;
            sample.Rewound = false;
        }

        // CySpringWindParam.SetInterp old 0x451A1E0 / current 0x49AD0F0.
        // Switches, mask and local-space flag come from NEXT even at t=0. Direction,
        // cycles, widths and three powers lerp; Right is recomputed, never lerped.
        public static void Interpolate(CySpringWindParam previous, CySpringWindParam next,
            CySpringWindParam output, float t)
        {
            CySpringWindParam.Validate(previous);
            CySpringWindParam.Validate(next);
            CySpringWindParam.Validate(output);
            if (ReferenceEquals(output, previous) || ReferenceEquals(output, next) ||
                ReferenceEquals(output.PowerScaleArray, previous.PowerScaleArray) ||
                ReferenceEquals(output.PowerScaleArray, next.PowerScaleArray))
                throw new ArgumentException("Wind interpolation must not overwrite authored payloads.", nameof(output));
            t = Mathf.Clamp01(t);
            output.IsEnableVertical = next.IsEnableVertical;
            output.IsEnableHorizontal = next.IsEnableHorizontal;
            output.VerticalCycle = Mathf.Lerp(previous.VerticalCycle, next.VerticalCycle, t);
            output.HorizontalCycle = Mathf.Lerp(previous.HorizontalCycle, next.HorizontalCycle, t);
            output.VerticalAngleWidth = Mathf.Lerp(previous.VerticalAngleWidth, next.VerticalAngleWidth, t);
            output.HorizontalAngleWidth = Mathf.Lerp(previous.HorizontalAngleWidth, next.HorizontalAngleWidth, t);
            output.Direction = Vector3.Lerp(previous.Direction, next.Direction, t);
            output.IsLocalDirection = next.IsLocalDirection;
            for (int i = 0; i < CySpringWindParam.NativePartCount; ++i)
                output.PowerScaleArray[i] = Mathf.Lerp(previous.PowerScaleArray[i], next.PowerScaleArray[i], t);
            output.PartsMask = next.PartsMask;
        }
    }
}
