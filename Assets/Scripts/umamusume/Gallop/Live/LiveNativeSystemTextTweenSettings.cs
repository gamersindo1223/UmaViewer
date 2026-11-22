using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AnimateToUnity;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // DOTween.UpdateType ordinals from the installed settings/native DOTweenComponent,
    // not timeline or model-animation channel ordinals.
    public enum LiveNativeSystemTextTweenPhase { Normal = 0, Late = 1, Fixed = 2, Manual = 3 }

    /// <summary>
    /// Live-owned admission and phase dispatch for the accumulated native tween clock.
    /// Unity callbacks supply their actual delta/smooth/realtime inputs; song time only
    /// rejects seeks/repeats. No camera callback or per-outfit sample advances this clock.
    /// Settings are bound lazily by the first admitted override, without losing that tick.
    /// </summary>
    public sealed class LiveNativeSystemTextClock
    {
        readonly struct Step
        {
            public readonly float Delta, Smooth, Independent, Scale;
            public Step(float delta, float smooth, float independent, float scale)
            {
                Nonnegative(delta, nameof(delta)); Nonnegative(smooth, nameof(smooth));
                Nonnegative(independent, nameof(independent)); Nonnegative(scale, nameof(scale));
                Delta = delta; Smooth = smooth; Independent = independent; Scale = scale;
            }
        }
        readonly List<Step> fixedSteps = new List<Step>();
        LiveNativeSystemTextTweenSettings settings;
        Step normal, late, manual;
        int observedFrame = -1, acceptedFrame = -1, fixedFrame = -1, tick = -1;
        float previousRealtime, realtimeDelta, previousDirectorTime;
        double previousFixedTime = double.NegativeInfinity;
        bool hasRealtime, hasDirectorTime, admitted, hasNormal, hasLate, hasManual;
        bool normalApplied, lateApplied, manualApplied;
        public float Value { get; private set; }
        public int AcceptedTick => tick;
        public bool IsAdmitted => admitted;

        public void Bind(LiveNativeSystemTextTweenSettings value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (settings != null && !ReferenceEquals(settings, value))
                throw new InvalidOperationException("A live tween clock cannot change installed settings while owned.");
            settings = value;
            ApplyPrepared();
        }
        public void ObserveUpdate(int unityFrame, float realtime)
        {
            Nonnegative(realtime, nameof(realtime));
            if (observedFrame == unityFrame) return;
            // DOTweenComponent.Update0x8D6863/0x8D69DE refreshes this even with no
            // active Normal tweens. Paused/idle frames cannot accumulate a resume jump.
            realtimeDelta = hasRealtime ? Math.Max(0f, realtime - previousRealtime) : 0f;
            previousRealtime = realtime; hasRealtime = true; observedFrame = unityFrame;
            admitted = false;
            if (fixedFrame != unityFrame) fixedSteps.Clear();
        }
        public void QueueFixed(int unityFrame, double fixedTime, float delta, float smooth, float unityTimeScale, bool canAdvance)
        {
            if (double.IsNaN(fixedTime) || double.IsInfinity(fixedTime)) throw new ArgumentOutOfRangeException(nameof(fixedTime));
            var step = new Step(delta, smooth, 0f, unityTimeScale);
            // Several real FixedUpdates can occur in one rendered frame; frameCount alone
            // would drop them. The actual fixed timestamp identifies each callback once.
            if (fixedTime <= previousFixedTime) return;
            previousFixedTime = fixedTime;
            if (fixedFrame != unityFrame) { fixedSteps.Clear(); fixedFrame = unityFrame; }
            if (canAdvance) fixedSteps.Add(step);
        }
        public void BeginFrame(int simulationTick, int unityFrame, float directorTime, bool canAdvance,
            float delta, float smooth, float unityTimeScale)
        {
            LiveNativeMotionClock.Finite(directorTime, nameof(directorTime));
            var step = new Step(delta, smooth, realtimeDelta, unityTimeScale);
            if (unityFrame != observedFrame) throw new InvalidOperationException("Observe the actual Unity Update before accepting a tween tick.");
            if (simulationTick == tick) return;
            bool unique = simulationTick > tick && unityFrame != acceptedFrame;
            bool forward = !hasDirectorTime || directorTime > previousDirectorTime;
            tick = simulationTick; acceptedFrame = unityFrame;
            previousDirectorTime = directorTime; hasDirectorTime = true;
            admitted = canAdvance && unique && forward;
            normal = step; hasNormal = true; hasLate = hasManual = false;
            normalApplied = lateApplied = manualApplied = false;
            if (!admitted || fixedFrame != unityFrame) fixedSteps.Clear();
            ApplyPrepared();
        }
        public void Late(int simulationTick, int unityFrame, float delta, float smooth, float unityTimeScale, bool canAdvance)
        {
            var step = new Step(delta, smooth, realtimeDelta, unityTimeScale);
            if (simulationTick != tick || unityFrame != acceptedFrame || unityFrame != observedFrame || hasLate) return;
            hasLate = true;
            if (!canAdvance) { lateApplied = true; return; }
            // Late0x8D60FD reuses Update's realtime delta, not a second wall-clock read.
            late = step; ApplyPrepared();
        }
        public void Manual(int simulationTick, float delta, float independentDelta)
        {
            var step = new Step(delta, delta, independentDelta, normal.Scale);
            if (simulationTick != tick || acceptedFrame != observedFrame)
                throw new InvalidOperationException("Manual tween time requires this live's current accepted simulation tick.");
            if (hasManual) return;
            manual = step; hasManual = true; ApplyPrepared();
        }
        void ApplyPrepared()
        {
            if (settings == null || !admitted) return;
            foreach (var step in fixedSteps) Advance(LiveNativeSystemTextTweenPhase.Fixed, step);
            fixedSteps.Clear();
            if (hasNormal && !normalApplied) { normalApplied = true; Advance(LiveNativeSystemTextTweenPhase.Normal, normal); }
            if (hasLate && !lateApplied) { lateApplied = true; Advance(LiveNativeSystemTextTweenPhase.Late, late); }
            if (hasManual && !manualApplied) { manualApplied = true; Advance(LiveNativeSystemTextTweenPhase.Manual, manual); }
        }
        void Advance(LiveNativeSystemTextTweenPhase phase, Step step)
        {
            Value = settings.AdvanceClock(Value, (int)phase, step.Delta, step.Smooth, step.Independent, step.Scale);
            LiveNativeMotionClock.Finite(Value, nameof(Value));
        }
        public void RebaseRealtime(float realtime)
        {
            Nonnegative(realtime, nameof(realtime));
            previousRealtime = realtime; hasRealtime = true; realtimeDelta = 0f;
            admitted = false; fixedSteps.Clear();
        }
        public void Reset()
        {
            settings = null; Value = previousRealtime = realtimeDelta = previousDirectorTime = 0f;
            observedFrame = acceptedFrame = fixedFrame = tick = -1; previousFixedTime = double.NegativeInfinity;
            hasRealtime = hasDirectorTime = admitted = hasNormal = hasLate = hasManual = false;
            normalApplied = lateApplied = manualApplied = false; fixedSteps.Clear();
            normal = late = manual = default;
        }
        static void Nonnegative(float value, string name)
        {
            LiveNativeMotionClock.Finite(value, name);
            if (value < 0f) throw new ArgumentOutOfRangeException(name);
        }
    }

    /// <summary>
    /// Runtime-authored DOTween defaults used by the native tail setter. Read from the
    /// installed ScriptableObject, never copied from this viewer's project settings.
    /// DOTween.AutoInit0x8B72F0 loads DOTweenSettings; Init0x8B7FE9 copies its ease fields.
    /// </summary>
    public sealed class LiveNativeSystemTextTweenSettings
    {
        public string SourcePath { get; private set; }
        public float TimeScale { get; private set; }
        public bool UseSmoothDeltaTime { get; private set; }
        public float MaxSmoothUnscaledTime { get; private set; }
        public int UpdateType { get; private set; }
        public bool TimeScaleIndependent { get; private set; }
        public int EaseType { get; private set; }
        public float OvershootOrAmplitude { get; private set; }
        public float Period { get; private set; }

        public static LiveNativeSystemTextTweenSettings ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrEmpty(persistentPath)) throw new ArgumentNullException(nameof(persistentPath));
            string directory = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName
                ?? throw new DirectoryNotFoundException(persistentPath);
            string scriptsPath = Path.Combine(directory, "globalgamemanagers.assets");
            string resourcesPath = Path.Combine(directory, "resources.assets");
            using (var scriptsLock = File.Open(scriptsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var resourceLock = File.Open(resourcesPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var scripts = new AnNativeFontSettings.SerializedFile(scriptsPath))
            {
                long script = scripts.FindScript("DOTweenSettings", "DG.Tweening.Core", "DOTween.dll");
                using (var resources = new AnNativeFontSettings.SerializedFile(resourcesPath, script, "globalgamemanagers.assets"))
                    return FromSerializedObject(resources.ReadScriptableObject(script, "globalgamemanagers.assets"), resourcesPath);
            }
        }
        public static LiveNativeSystemTextTweenSettings FromSerializedObject(byte[] payload, string provenance)
        {
            if (payload == null || payload.Length < 112) throw new InvalidDataException("Truncated native DOTweenSettings.");
            using (var reader = new BinaryReader(new MemoryStream(payload, false), Encoding.UTF8))
            {
                if (reader.ReadInt32() != 0 || reader.ReadInt64() != 0) throw new InvalidDataException("DOTweenSettings is not a ScriptableObject.");
                reader.BaseStream.Position = 28; // MonoBehaviour serialized header; field offsets below are not native object offsets.
                int count = reader.ReadInt32();
                if (count < 0 || count > 256 || count > payload.Length - reader.BaseStream.Position) throw new InvalidDataException("Invalid settings name.");
                string name = Encoding.UTF8.GetString(reader.ReadBytes(count)); Align(reader);
                if (name != "DOTweenSettings") throw new InvalidDataException("Wrong native tween settings object.");
                // Current installed payload (Unity2022 v22) aligns EACH serialized boolean
                // to four bytes. Do not use IL2CPP's packed field offsets for these bytes.
                Bool(reader); var result = new LiveNativeSystemTextTweenSettings { SourcePath = provenance, TimeScale = Number(reader) };
                result.UseSmoothDeltaTime = Bool(reader); result.MaxSmoothUnscaledTime = Number(reader);
                reader.ReadInt32(); Bool(reader); reader.ReadInt32(); // rewind/report/log
                Bool(reader); Bool(reader); reader.ReadInt32(); // gizmos/recycle/autoplay
                result.UpdateType = reader.ReadInt32(); result.TimeScaleIndependent = Bool(reader);
                result.EaseType = reader.ReadInt32(); result.OvershootOrAmplitude = Number(reader); result.Period = Number(reader);
                if (result.UpdateType < 0 || result.UpdateType > 3 || result.EaseType < 0 || result.EaseType > 36)
                    throw new InvalidDataException("Invalid native tween update/ease enum.");
                return result;
            }
        }
        static void Align(BinaryReader reader) => reader.BaseStream.Position = (reader.BaseStream.Position + 3) & ~3L;
        static bool Bool(BinaryReader reader) { byte value = reader.ReadByte(); if (value > 1) throw new InvalidDataException("Invalid native boolean."); Align(reader); return value != 0; }
        static float Number(BinaryReader reader) { float value = reader.ReadSingle(); if (float.IsNaN(value) || float.IsInfinity(value)) throw new InvalidDataException("Invalid native tween value."); return value; }

        /// <summary>
        /// Advance an accumulated tween clock once for its actual update phase (Normal0,
        /// Late1, Fixed2, Manual3). realtimeDelta is the accepted difference of REALTIME
        /// timestamps, reused from Update for Late, not an invented smooth unscaled delta.
        /// For Manual pass its explicit delta/independent delta as deltaTime/realtimeDelta.
        /// The caller suppresses this call for frozen capture or a rejected simulation tick.
        /// </summary>
        public float AdvanceClock(float current, int updatePhase, float deltaTime, float smoothDeltaTime,
            float realtimeDelta, float unityTimeScale)
        {
            LiveNativeMotionClock.Finite(current, nameof(current));
            LiveNativeMotionClock.Finite(deltaTime, nameof(deltaTime));
            LiveNativeMotionClock.Finite(smoothDeltaTime, nameof(smoothDeltaTime));
            LiveNativeMotionClock.Finite(realtimeDelta, nameof(realtimeDelta));
            LiveNativeMotionClock.Finite(unityTimeScale, nameof(unityTimeScale));
            if (updatePhase != UpdateType) return current;
            // DOTweenComponent.Update0x8D6863/Late0x8D60FD share the realtime delta;
            // useSmoothDeltaTime caps ONLY that independent delta to the authored max.
            float scaled = updatePhase == 3 ? deltaTime : UseSmoothDeltaTime ? smoothDeltaTime : deltaTime;
            float independent = UseSmoothDeltaTime && updatePhase != 3 ? Mathf.Min(realtimeDelta, MaxSmoothUnscaledTime) : realtimeDelta;
            if (updatePhase == 2)
            {
                // Fixed0x8D5EEE first tests Unity timeScale>0; independent=selectedDelta/timeScale.
                if (unityTimeScale <= 0f) return current;
                independent = scaled / unityTimeScale;
            }
            return current + (TimeScaleIndependent ? independent : scaled) * TimeScale;
        }

        public float Evaluate(float from, float to, float elapsed, float duration)
        {
            LiveNativeMotionClock.Finite(from, nameof(from)); LiveNativeMotionClock.Finite(to, nameof(to));
            LiveNativeMotionClock.Finite(elapsed, nameof(elapsed)); LiveNativeMotionClock.Finite(duration, nameof(duration));
            if (duration <= 0f) return to;
            return from + (to - from) * Ease(EaseType, Mathf.Clamp(elapsed, 0f, duration), duration, OvershootOrAmplitude, Period);
        }
        // Native EaseManager0x8D7780 dispatcher /0x8D8474 table. In particular the
        // installed OutQuad6 routes0x8D840F: (t-2)*(-t), NOT an invented linear blend.
        static float Ease(int type, float time, float duration, float amplitude, float period)
        {
            float t = time / duration;
            switch (type)
            {
                case 1: return t;
                case 2: return -(float)Math.Cos(t * 1.5707963705062866f) + 1f;
                case 3: return (float)Math.Sin(t * 1.5707963705062866f);
                case 4: return ((float)Math.Cos(time * 3.1415927410125732f / duration) - 1f) * -.5f;
                case 5: return t * t;
                case 7: t = time / (duration * .5f); if (t < 1f) return .5f * t * t; t -= 1f; return -.5f * (t * (t - 2f) - 1f);
                case 8: return t * t * t;
                case 9: t -= 1f; return t * t * t + 1f;
                case 10: t = time / (duration * .5f); if (t < 1f) return .5f * t * t * t; t -= 2f; return .5f * (t * t * t + 2f);
                case 11: return t * t * t * t;
                case 12: t -= 1f; return -(t * t * t * t - 1f);
                case 13: t = time / (duration * .5f); if (t < 1f) return .5f * t * t * t * t; t -= 2f; return -.5f * (t * t * t * t - 2f);
                case 14: return t * t * t * t * t;
                case 15: t -= 1f; return t * t * t * t * t + 1f;
                case 16: t = time / (duration * .5f); if (t < 1f) return .5f * t * t * t * t * t; t -= 2f; return .5f * (t * t * t * t * t + 2f);
                case 17: return time == 0f ? 0f : (float)Math.Pow(2d, 10f * (t - 1f));
                case 18: return time == duration ? 1f : -(float)Math.Pow(2d, -10f * t) + 1f;
                case 19:
                    if (time == 0f) return 0f; if (time == duration) return 1f;
                    t = time / (duration * .5f); return t < 1f ? .5f * (float)Math.Pow(2d, 10f * (t - 1f)) : .5f * (-(float)Math.Pow(2d, -10f * (t - 1f)) + 2f);
                case 20: return -((float)Math.Sqrt(1f - t * t) - 1f);
                case 21: t -= 1f; return (float)Math.Sqrt(1f - t * t);
                case 22: t = time / (duration * .5f); if (t < 1f) return -.5f * ((float)Math.Sqrt(1f - t * t) - 1f); t -= 2f; return .5f * ((float)Math.Sqrt(1f - t * t) + 1f);
                case 23: case 24: case 25: return Elastic(type, time, duration, amplitude, period);
                case 26: return t * t * ((amplitude + 1f) * t - amplitude);
                case 27: t -= 1f; return t * t * ((amplitude + 1f) * t + amplitude) + 1f;
                case 28:
                    t = time / (duration * .5f); amplitude *= 1.525f;
                    if (t < 1f) return .5f * (t * t * ((amplitude + 1f) * t - amplitude));
                    t -= 2f; return .5f * (t * t * ((amplitude + 1f) * t + amplitude) + 2f);
                case 29: return 1f - Bounce(1f - t);
                case 30: return Bounce(t);
                case 31: return time < duration * .5f ? (1f - Bounce(1f - t * 2f)) * .5f : Bounce(t * 2f - 1f) * .5f + .5f;
                case 36: return 1f;
                case 32: case 33: case 34: case 35: return Flash(type, time, duration, amplitude, period);
                default: return (t - 2f) * -t; // Native Unset/default and OutQuad6 share0x8D840F.
            }
        }
        static float Elastic(int type, float time, float duration, float amplitude, float period)
        {
            if (time == 0f) return 0f;
            float t = time / (type == 25 ? duration * .5f : duration);
            if (t == (type == 25 ? 2f : 1f)) return 1f;
            if (period == 0f) period = duration * (type == 25 ? .3f * 1.5f : .3f);
            float s;
            if (amplitude < 1f) { amplitude = 1f; s = period / 4f; }
            else s = period / 6.2831854820251465f * (float)Math.Asin(1f / amplitude);
            if (type == 23) { t -= 1f; return -(amplitude * (float)Math.Pow(2d, 10f * t) * (float)Math.Sin((t * duration - s) * 6.2831854820251465f / period)); }
            if (type == 24) return amplitude * (float)Math.Pow(2d, -10f * t) * (float)Math.Sin((t * duration - s) * 6.2831854820251465f / period) + 1f;
            t -= 1f;
            if (t < 0f) return -.5f * (amplitude * (float)Math.Pow(2d, 10f * t) * (float)Math.Sin((t * duration - s) * 6.2831854820251465f / period));
            return amplitude * (float)Math.Pow(2d, -10f * t) * (float)Math.Sin((t * duration - s) * 6.2831854820251465f / period) * .5f + 1f;
        }
        // Flash0x8EA160/280/3C0 and WeightedEase0x8EA4E0. All parameters are
        // the loaded settings' amplitude/period; no fixed flash count is authored here.
        static float Flash(int type, float time, float duration, float amplitude, float period)
        {
            int step = (int)Math.Ceiling(time / duration * amplitude);
            float stepDuration = duration / amplitude;
            time -= stepDuration * (step - 1);
            float direction = (step & 1) == 0 ? -1f : 1f;
            if (direction < 0f) time -= stepDuration;
            float t = time * direction / stepDuration;
            float result = type == 33 ? t * t : type == 34 ? (t - 2f) * -t : t;
            if (type == 35)
            {
                t *= 2f;
                if (t < 1f) result = .5f * t * t;
                else { t -= 1f; result = -.5f * (t * (t - 2f) - 1f); }
            }
            if (direction > 0f && ((int)amplitude & 1) == 0 || direction < 0f && ((int)amplitude & 1) != 0) step++;
            float weighted = 0f, finalStep = 0f;
            if (period > 0f)
            {
                float truncated = (float)Math.Truncate(amplitude);
                float fraction = amplitude - truncated;
                if (truncated % 2f > 0f) fraction = 1f - fraction;
                finalStep = step * fraction / amplitude;
                weighted = (amplitude - step) * result / amplitude;
            }
            else if (period < 0f)
            {
                period = -period;
                weighted = step * result / amplitude;
            }
            return Mathf.Min(1f, (weighted - result) * period + finalStep + result);
        }
        static float Bounce(float t)
        {
            if (t < 1f / 2.75f) return 7.5625f * t * t;
            if (t < 2f / 2.75f) { t -= 1.5f / 2.75f; return 7.5625f * t * t + .75f; }
            if (t < 2.5f / 2.75f) { t -= 2.25f / 2.75f; return 7.5625f * t * t + .9375f; }
            t -= 2.625f / 2.75f; return 7.5625f * t * t + .984375f;
        }
    }
}
