using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Native EyeBlinkController state machine, not a closed-eye morph heuristic.
    // Predicate is ModelController0x519F600: present && updated && enabled && step!=5.
    public sealed class LiveNativeEyeBlink
    {
        public enum BlinkStep { CloseCall, CloseUpdate, CloseWait, OpenCall, OpenUpdate, OpenWait }
        public enum FacePlayType { SetFace, PlayAnim }
        // cctor0x577DDE0, exact metadata field179966 at0x1874F68, SHA256/name
        //882D70DACE9EE879F29E9146350571D662432C1170F0FBBBE0F87581036848C7.
        public static readonly IReadOnlyList<int> DefaultIgnore = Array.AsReadOnly(new[] { 5, 8, 2, 16, 22 });
        readonly Func<float, float, float> randomRange;
        readonly Action<int?, float> faceCommand;
        readonly HashSet<int> ignore;
        readonly EyeBlinkSettingData setting;
        int singleCount, doubleStep;
        float timeCount, timeMax;
        bool force;
        long lastTick = long.MinValue;
        public BlinkStep Step { get; private set; } = BlinkStep.OpenWait;
        public bool Enabled { get; set; } = true;
        public bool Paused { get; set; }
        public bool AutoBlink { get; set; } = true;
        public bool AutoDoubleBlink { get; set; } = true;
        public bool WaitOpenEye { get; set; }
        public bool DisableByOverride { get; set; }
        public bool RequestClear { get; set; }
        public bool CanEyeBlink { get; set; } = true;
        public bool SuppressByHighlight { get; set; }
        public FacePlayType LastFacePlayType { get; set; }
        public bool Updated { get; private set; }
        public bool IsBlinking => Enabled && Updated && Step != BlinkStep.OpenWait;
        public float IntervalMin { get; set; } = 3f; // ctor0x508B6AA.
        public float IntervalMax { get; set; } = 5f; // ctor0x508B6B4.
        public float Duration => .03f; // GetDurationTime0x35AF830/default.

        public LiveNativeEyeBlink(EyeBlinkSettingData setting, IEnumerable<int> nativeIgnore,
            Action<int?, float> faceCommand, Func<float, float, float> randomRange = null)
        {
            this.setting = setting;
            ignore = new HashSet<int>(nativeIgnore ?? throw new ArgumentNullException(nameof(nativeIgnore)));
            this.faceCommand = faceCommand ?? throw new ArgumentNullException(nameof(faceCommand));
            this.randomRange = randomRange ?? UnityEngine.Random.Range;
            timeMax = this.randomRange(IntervalMin, IntervalMax); // OnInitialize0x508A7EE.
        }
        static bool Has(IReadOnlyDictionary<int, float> weights, IEnumerable<int> types)
            => weights != null && types != null && types.Any(type => weights.TryGetValue(type, out float value) && value > .000001f);
        public void Clear()
        {
            timeMax = randomRange(IntervalMin, IntervalMax); Step = BlinkStep.OpenWait; doubleStep = 0;
            force = false; WaitOpenEye = false; RequestClear = false;
            // Native Clear0x5089F00 does NOT zero timeCount.
        }
        public void Request(bool isForce, IReadOnlyDictionary<int, float> right, IReadOnlyDictionary<int, float> left)
        {
            if (!Enabled || Paused || DisableByOverride) return;
            if (Step != BlinkStep.OpenWait)
            {
                if (isForce)
                {
                    if (Step != BlinkStep.OpenUpdate && Step != BlinkStep.CloseUpdate) Clear();
                    force = true;
                }
                return;
            }
            if (isForce && setting != null)
            {
                if (randomRange(0f, 100f) > setting.ProbabilityOfOccurrence) return;
                var types = setting.IgnoreEyeBlinkType?.Select(type => (int)type);
                if (Has(right, types) || Has(left, types)) return;
            }
            // RequestBlinkInternal0x508A8C0 resets step0, single0, double2 and starts duration.
            force = isForce; doubleStep = 2; singleCount = 0; Step = BlinkStep.CloseCall; timeCount = 0f; timeMax = Duration;
        }
        public void Advance(long tick, float smoothModelDeltaTime, IReadOnlyDictionary<int, float> right, IReadOnlyDictionary<int, float> left)
        {
            if (tick == lastTick) return;
            lastTick = tick;
            if (float.IsNaN(smoothModelDeltaTime) || float.IsInfinity(smoothModelDeltaTime) || smoothModelDeltaTime < 0)
                throw new ArgumentOutOfRangeException(nameof(smoothModelDeltaTime));
            // BeforeApplyDrivenKey early gates intentionally retain the previous Updated bit.
            if (!Enabled || Paused || DisableByOverride || !CanEyeBlink) return;
            if (RequestClear) Clear();
            Updated = false;
            bool ignored = Has(right, ignore) || Has(left, ignore);
            if (ignored)
            {
                if (LastFacePlayType == FacePlayType.SetFace && Step == BlinkStep.CloseCall)
                {
                    var overrideTypes = setting?.IgnoreFaceEyeTypeOnFaceChangeArray?.Select(type => (int)type);
                    if (overrideTypes == null || Has(right, overrideTypes) || Has(left, overrideTypes)) { Clear(); timeCount = 0f; }
                }
                return;
            }
            if (Step == BlinkStep.OpenCall && WaitOpenEye || Step == BlinkStep.OpenWait && (SuppressByHighlight || !AutoBlink))
            { Updated = true; return; }
            timeCount += smoothModelDeltaTime;
            if (timeCount < timeMax && !force) { Updated = true; return; }
            var old = Step;
            if (old == BlinkStep.CloseWait) force = false;
            bool second = AutoDoubleBlink && doubleStep == 1;
            BlinkStep next = old == BlinkStep.OpenUpdate ? second ? BlinkStep.CloseCall : BlinkStep.OpenWait
                : old == BlinkStep.OpenWait ? BlinkStep.CloseCall : (BlinkStep)((int)old + 1);
            float wait = next == BlinkStep.CloseWait ? .03f + (force && setting != null ? setting.ForceEyeCloseTime : 0f)
                : next == BlinkStep.OpenWait ? randomRange(IntervalMin, IntervalMax) : 0f;
            timeCount = 0f; timeMax = wait + Duration;
            if (AutoDoubleBlink)
            {
                if (old == BlinkStep.CloseCall)
                {
                    if (doubleStep >= 2) doubleStep = 0;
                    else if (doubleStep == 0) { if (singleCount < 1) singleCount++; else { doubleStep = 1; singleCount = 0; } }
                }
                else if (old == BlinkStep.OpenUpdate && doubleStep == 1) doubleStep = 2;
            }
            // UpdateFaceEye0x508B4B0 commands by OLD step: HalfA at close/open-call,
            // CloseA at close-update, restore prior face/animation at open-update.
            if (old == BlinkStep.CloseCall || old == BlinkStep.OpenCall) faceCommand((int)LiveTimelineDefine.FacialEyeId.HalfA, Duration);
            else if (old == BlinkStep.CloseUpdate) faceCommand((int)LiveTimelineDefine.FacialEyeId.CloseA, Duration);
            else if (old == BlinkStep.OpenUpdate) faceCommand(null, Duration);
            Step = next; Updated = true;
        }
    }
}
