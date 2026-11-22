using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October LiveTimelineMotionSequence0x4E1F1B0 and LiveTimelineUtil0x4E2F510.
    // An actor has ONE clock/key selection; sampling another outfit never changes it.
    public sealed class LiveNativeMotionClock
    {
        int previousFrame = -1;
        float previousFrameTime;
        public int EvaluationCount { get; private set; }
        public void Reset() { previousFrame = -1; previousFrameTime = 0f; }

        public static LiveTimelineKeyCharaMotionData FindPlayingKey(LiveTimelineKeyCharaMotionSeqDataList keys, int frame)
        {
            if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)) return null;
            // FindPlayingMot0x4E1F520: first inclusive interval, not FindCurrentKey's
            // latest preceding key. Neither per-key Disable nor play-mode is read here.
            foreach (var key in keys.thisList)
            {
                if (key == null) throw new InvalidOperationException("Null native body-motion key.");
                if (key.frame > frame) break;
                if ((long)key.frame + key.playFrameLength >= frame) return key;
            }
            return null;
        }

        public float Evaluate(LiveTimelineKeyCharaMotionData key, int actorIndex, int frame, float time,
            float targetFps, LiveTimelineKeyTimescaleDataList timescales)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (actorIndex < 0 || actorIndex >= LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(actorIndex));
            Finite(time, nameof(time)); Finite(targetFps, nameof(targetFps)); Finite(key.playSpeed, nameof(key.playSpeed));
            if (targetFps <= 0) throw new ArgumentOutOfRangeException(nameof(targetFps));
            int head = key.motionHeadFrame;
            if (!key.isMotionHeadFrameAll)
            {
                if (key.motionHeadFrameSeparetes == null || actorIndex >= key.motionHeadFrameSeparetes.Length)
                    throw new InvalidOperationException("Native per-actor motion head-frame array is incomplete.");
                head = key.motionHeadFrameSeparetes[actorIndex];
            }
            float result = GetAnimationTime(key.frame, key.playSpeed, head, key.IsTimescaleDisabled,
                1f / targetFps, frame, time, timescales?.thisList, previousFrame, previousFrameTime, out float frameTime);
            previousFrame = frame; previousFrameTime = frameTime; EvaluationCount++;
            return result;
        }

        public static float GetAnimationTime(int startFrame, float playSpeed, int headFrame, bool timescaleDisabled,
            float spf, int frame, float time, IReadOnlyList<LiveTimelineKeyTimescaleData> timescales,
            int previousFrame, float previousFrameTime, out float frameTime)
        {
            //0x4E2F5A8..5C9 multiplies the subframe by playSpeed BEFORE max(0,...).
            float subframe = Mathf.Max(0f, (time - frame * spf) * playSpeed);
            if (IsDefaultTimescale(timescales, startFrame, frame))
            {
                frameTime = (headFrame + Math.Max(0, frame - startFrame) * playSpeed) * spf;
                return frameTime + subframe;
            }
            float scale = 1f;
            if (frame == previousFrame)
            {
                frameTime = previousFrameTime;
                scale = timescaleDisabled ? 1f : Timescale(timescales, frame);
            }
            else
            {
                int from;
                if (frame > previousFrame && previousFrame > startFrame && previousFrame >= 0)
                { from = previousFrame; frameTime = previousFrameTime; }
                else { from = startFrame; frameTime = headFrame * spf; }
                float step = playSpeed * spf;
                // Keep native float addition order. The LAST integrated frame's scale
                // drives the subframe on advances; repeated frames use current frame's.
                for (int f = from; f < frame; f++)
                {
                    scale = timescaleDisabled ? 1f : Timescale(timescales, f);
                    frameTime += step * scale;
                }
            }
            return frameTime + subframe * scale;
        }
        public static bool IsDefaultTimescale(IReadOnlyList<LiveTimelineKeyTimescaleData> keys, int startFrame, int endFrame)
        {
            //0x4DEE510: no list/play-mode admission here. Before-first-key defaults1.
            if (keys != null)
                for (int i = keys.Count - 1; i >= 0; i--)
                {
                    var key = keys[i] ?? throw new InvalidOperationException("Null native timescale key.");
                    if (key.frame > endFrame) continue;
                    if (key.Timescale != 1f) return false;
                    if (key.frame < startFrame) break;
                }
            return true;
        }
        public static float Timescale(IReadOnlyList<LiveTimelineKeyTimescaleData> keys, int frame)
        {
            if (keys != null)
                for (int i = keys.Count - 1; i >= 0; i--)
                    if (keys[i] != null && keys[i].frame <= frame) return keys[i].Timescale;
            return 1f;
        }
        public static float HeightRate(float bodyScale, float modelScale)
        {
            Finite(bodyScale, nameof(bodyScale)); Finite(modelScale, nameof(modelScale));
            // ModelController.GetHeightRate0x519ADA0; constants read from October
            //0x63C3150(bits3F53B646)/0x63C3218(bits3EAD0E54), NOT root/lossy scale.
            return Mathf.Clamp01((bodyScale * modelScale - 0.8270000219345093f) / 0.33799993991851807f);
        }
        internal static void Finite(float value, string name)
        { if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(name); }
    }
}
