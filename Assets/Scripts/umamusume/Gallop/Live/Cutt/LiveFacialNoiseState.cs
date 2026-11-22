using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Named October artifacts/dump.cs TypeDefIndex 28403 / 28766. Channel 26.
    [Serializable]
    public sealed class LiveTimelineKeyFacialNoiseData : LiveTimelineKey
    {
        public int EnableCharacterBitFlag;
        public const int NoiseDisableAll = 0x10000;
        public const int NoiseEnableLeft = 0x20000;
        public const int NoiseEnableRight = 0x40000;
        public const int NoiseEnable4th = 0x80000;
        public const int NoiseEnable5th = 0x100000;

        public LiveTimelineKeyFacialNoiseData()
        {
            dataType = LiveTimelineDefine.LiveTimelineKeyDataType.FacialNoise;
        }

        // Matching DLL 0x4E1B870..0x4E1B8E0, not list-level Disable or play-mode flags.
        public bool IsNoiseDisableAll() => ((int)attribute & NoiseDisableAll) != 0;
        public bool IsNoiseEnableLeft() => ((int)attribute & NoiseEnableLeft) != 0;
        public bool IsNoiseEnableRight() => ((int)attribute & NoiseEnableRight) != 0;
        public bool IsNoiseEnable4th() => ((int)attribute & NoiseEnable4th) != 0;
        public bool IsNoiseEnable5th() => ((int)attribute & NoiseEnable5th) != 0;
        public bool IsCharacterNoiseEnable(int index) => (EnableCharacterBitFlag & (1 << (index & 31))) != 0;
    }

    [Serializable]
    public sealed class LiveTimelineKeyFacialNoiseDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyFacialNoiseData> { }

    /// <summary>
    /// Timeline-lifetime native facial noise. Initialize at the native timeline initialization
    /// boundary, not per actor, frame or camera. A seek reuses offsets; only a changed limit
    /// reshuffles. Runtime uses Unity's existing random sequence; tests may inject Range.
    /// </summary>
    public sealed class LiveFacialNoiseState
    {
        // LiveTimelineControl .ctor 0x4DF76A8 writes 0x3F000000 at this+0x380.
        public const float NativeDefaultLimitTime = 0.5f;
        private readonly Func<int, int, int> randomRange;
        private readonly float[] offsets = new float[LiveCharaSlots.Count];
        private readonly ReadOnlyCollection<float> view;
        public bool IsInitialized { get; private set; }
        public float LimitTime { get; private set; }
        public ReadOnlyCollection<float> Offsets
        {
            get { RequireInitialized(); return view; }
        }

        public LiveFacialNoiseState(Func<int, int, int> randomRange = null)
        {
            this.randomRange = randomRange ?? UnityEngine.Random.Range;
            view = Array.AsReadOnly(offsets);
        }

        public void Initialize(float limitTime = NativeDefaultLimitTime)
        {
            LiveTimelineAdapterUtility.RequireFinite(limitTime, nameof(limitTime));
            // InitFacialNoise 0x4DED600: FLOAT operations in this order, 20 entries.
            for (int i = 0; i < offsets.Length; ++i)
            {
                float value = (float)i / (offsets.Length - 1);
                value -= 0.5f;
                value += value;
                offsets[i] = value * limitTime;
            }
            // Native loop intentionally stops at i==2, NOT a full i>=1 Fisher-Yates.
            // Range is max-exclusive; the center is replaced with zero after the shuffle.
            for (int i = offsets.Length - 1; i > 1; --i)
            {
                int other = randomRange(0, i + 1);
                if (other < 0 || other > i)
                    throw new InvalidOperationException("Facial noise Range returned an out-of-range index.");
                float value = offsets[i];
                offsets[i] = offsets[other];
                offsets[other] = value;
            }
            offsets[0] = 0f;
            LimitTime = limitTime;
            IsInitialized = true;
        }

        public void SetLimitTime(float limitTime)
        {
            RequireInitialized();
            LiveTimelineAdapterUtility.RequireFinite(limitTime, nameof(limitTime));
            // set_facialNoiseLimitTime 0x4DFF590 compares exact floats, no approximate test.
            if (limitTime != LimitTime) Initialize(limitTime);
        }

        public float EventTime(int actorSlot, float liveTime)
        {
            RequireSlot(actorSlot);
            LiveTimelineAdapterUtility.RequireFinite(liveTime, nameof(liveTime));
            // GetFacialNoiseCurrentTime 0x4DEBE20 is called unconditionally at dispatch,
            // even when the selected noise key disables shifted KEY selection.
            return liveTime + offsets[actorSlot];
        }

        public int NoisedFrame(int actorSlot, float liveTime)
        {
            // AlterUpdate 0x4DE5414..0x4DE548E does FLOAT addition/multiplication, then floor.
            // Matching floor thunk 0x459190 -> 0x474FD0: roundsd xmm0,xmm0,9 (toward -inf).
            return Mathf.FloorToInt(EventTime(actorSlot, liveTime) * LiveTimelineControl.kTargetFpsF);
        }

        public int SampleFrame(LiveTimelineKeyFacialNoiseDataList keys,
            LiveTimelineData.FacialTimelineType lineType, int actorSlot, int currentFrame, float liveTime)
        {
            RequireSlot(actorSlot);
            LiveTimelineAdapterUtility.RequireFinite(liveTime, nameof(liveTime));
            // AlterUpdate_FacialData 0x4DCBECE..0x4DCC056 does a raw lookup. It does NOT
            // consult the list Disable/play-mode gate before evaluating this control channel.
            int index = LiveTimelineAdapterUtility.FindIndex(keys?.thisList, currentFrame);
            var key = index >= 0 ? keys.thisList[index] : null;
            if (key == null || key.IsNoiseDisableAll()) return currentFrame;
            bool enabled;
            switch (lineType)
            {
                case LiveTimelineData.FacialTimelineType.Motion:
                    // GetFacialNoise 0x4DEBE80: physical slots, not motion-group indices.
                    switch (actorSlot)
                    {
                        case 0: enabled = false; break;
                        case 1: enabled = key.IsNoiseEnableLeft(); break;
                        case 2: enabled = key.IsNoiseEnableRight(); break;
                        case 3: enabled = key.IsNoiseEnable4th(); break;
                        case 4: enabled = key.IsNoiseEnable5th(); break;
                        default: enabled = true; break;
                    }
                    break;
                case LiveTimelineData.FacialTimelineType.Character:
                    enabled = key.IsCharacterNoiseEnable(actorSlot);
                    break;
                default:
                    enabled = false;
                    break;
            }
            return enabled ? NoisedFrame(actorSlot, liveTime) : currentFrame;
        }

        private void RequireInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Initialize native facial noise before timeline evaluation.");
        }

        private void RequireSlot(int actorSlot)
        {
            RequireInitialized();
            if (actorSlot < 0 || actorSlot >= offsets.Length)
                throw new ArgumentOutOfRangeException(nameof(actorSlot), "Expected a native physical actor slot.");
        }
    }
}
