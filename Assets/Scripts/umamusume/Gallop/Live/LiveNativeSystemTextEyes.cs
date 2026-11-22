using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Concrete system-text eye owner for the initialized native facial locator rig.
    /// System-text Begin deliberately releases the external eye target and zeros trace rates
    /// (LiveFaceController0x4D8C140). The animated per-eye/all-eye locators remain a separate
    /// input; IsDefault disables target tracing, not the clip's authored eye animation.
    /// No preview camera lookup, angle limit, or closed-eye heuristic is used here.
    /// </summary>
    public sealed class LiveNativeSystemTextEyes : IDisposable
    {
        sealed class Snapshot
        {
            public Vector3 Left, Right, All;
            public Vector4 Range, Trace, Previous, Published;
            public float Horizontal, Vertical, Delay, Duration, Elapsed;
            public bool IsDefault, DurationEnabled;
            public object Target;
        }
        readonly FaceDrivenKeyTarget face;
        readonly Action publish;
        readonly LiveNativeSystemTextEyeTraceBinding binding;
        object target;
        Vector4 trace, previous, published, inputWithoutLocators;
        float horizontal, vertical, delay, duration, elapsed;
        bool isDefault, durationEnabled, disposed, running;
        public bool IsDefault => isDefault;
        public bool DurationEnabled => durationEnabled;
        public float Duration => duration;
        public float DelayRate => delay;
        public Vector4 TraceOffsets => trace;
        public Vector4 PublishedRange => published;
        public LiveNativeSystemTextEyeTraceBinding Binding => binding;

        public LiveNativeSystemTextEyes(FaceDrivenKeyTarget face, Action publishEye = null)
        {
            this.face = face ?? throw new ArgumentNullException(nameof(face));
            publish = publishEye ?? face.ChangeMorphEye;
            binding = new LiveNativeSystemTextEyeTraceBinding(Store, Restore, ResetTarget,
                value => horizontal = value, value => vertical = value, value => delay = value,
                value => isDefault = value, ClearDuration, ZeroDuration);
        }
        Vector4 ReadRanges() => new Vector4(face.LeftEyeXrange?.weight ?? 0f, face.LeftEyeYrange?.weight ?? 0f,
            face.RightEyeXrange?.weight ?? 0f, face.RightEyeYrange?.weight ?? 0f);
        static Vector3 Position(Transform value) => value != null ? value.localPosition : Vector3.zero;
        object Store()
        {
            running = true;
            inputWithoutLocators = ReadRanges();
            return new Snapshot { Left = Position(face.EyeballCtrl_L_Locator), Right = Position(face.EyeballCtrl_R_Locator),
                All = Position(face.EyeballCtrl_All_Locator), Range = ReadRanges(), Trace = trace, Previous = previous,
                Published = published, Horizontal = horizontal, Vertical = vertical, Delay = delay,
                Duration = duration, Elapsed = elapsed, IsDefault = isDefault, DurationEnabled = durationEnabled, Target = target };
        }
        void Restore(object value)
        {
            var saved = (Snapshot)value;
            // These locators are only READ by this eye adapter; the face-clip owner
            // restores its own locator writes. Do not erase a later external eye input.
            var current = ReadRanges();
            var range = saved.Range;
            for (int i = 0; i < 4; i++) if (current[i] != published[i]) range[i] = current[i];
            trace = saved.Trace; previous = saved.Previous; horizontal = saved.Horizontal; vertical = saved.Vertical;
            delay = saved.Delay; duration = saved.Duration; elapsed = saved.Elapsed;
            isDefault = saved.IsDefault; durationEnabled = saved.DurationEnabled; target = saved.Target;
            running = false;
            try { WriteRanges(range); }
            finally { published = saved.Published; }
        }
        void ResetTarget()
        {
            // Native system-text has no external target after Begin. Preserve animated
            // eye locators; only the independent eye-trace offsets/rates are reset.
            target = null; trace = previous = Vector4.zero;
        }
        void ClearDuration() { durationEnabled = false; elapsed = 0f; }
        void ZeroDuration() { durationEnabled = true; duration = elapsed = 0f; previous = trace; }

        /// <summary>
        /// Bind another REAL eye-trace owner's already-evaluated offsets before this tick,
        /// when that owner is present. Offsets are native range units, not world positions;
        /// projection/smoothing is not guessed by this system-text-only adapter.
        /// </summary>
        public void SetEvaluatedTrace(object targetIdentity, Vector4 offsets)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeSystemTextEyes));
            for (int i = 0; i < 4; i++) LiveNativeMotionClock.Finite(offsets[i], nameof(offsets));
            target = targetIdentity; previous = trace; trace = offsets;
        }
        public void Sample()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeSystemTextEyes));
            if (!running) return;
            Vector4 input;
            var left = face.EyeballCtrl_L_Locator; var right = face.EyeballCtrl_R_Locator; var all = face.EyeballCtrl_All_Locator;
            if (left != null && right != null && all != null)
            {
                // DrivenKey locator conversion used by the native initialized facial path.
                input = new Vector4(-(left.localPosition.x * -100f + all.localPosition.x * -100f),
                    -(left.localPosition.y * -100f + all.localPosition.y * -100f),
                    -(right.localPosition.x * -100f + all.localPosition.x * -100f),
                    right.localPosition.y * -100f + all.localPosition.y * -100f);
            }
            else input = inputWithoutLocators; // Do not re-add trace to this owner's previous publication.
            var offset = !isDefault && target != null ? trace : Vector4.zero;
            // Begin authors zero rates; explicit caller rates use the same mirrored Y convention.
            offset += new Vector4(horizontal, vertical, horizontal, -vertical);
            WriteRanges(input + offset);
        }
        void WriteRanges(Vector4 value)
        {
            if (face.LeftEyeXrange != null) face.LeftEyeXrange.weight = value.x;
            if (face.LeftEyeYrange != null) face.LeftEyeYrange.weight = value.y;
            if (face.RightEyeXrange != null) face.RightEyeXrange.weight = value.z;
            if (face.RightEyeYrange != null) face.RightEyeYrange.weight = value.w;
            published = value;
            if (face != null) publish();
        }
        public void Dispose()
        {
            if (disposed) return;
            try { binding.Stop(); }
            finally { disposed = true; target = null; }
        }
    }
}
