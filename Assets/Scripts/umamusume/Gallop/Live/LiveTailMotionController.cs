using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // SimpleModelController.TailMotionPlayState / RandomMotionController constants in dump.cs.
    public enum LiveTailMotionPlayState { NoCommand = 0, PlayWaitDynamicsTop = 1, PlayWaitDynamicsAll = 2, Playing = 3 }
    public enum LiveTailDynamicsMode { Top = 0, All = 1 }
    public enum LiveTailMotionCommand { None, ResetFrame, PlayAndSample, Sample, OwnedBySystemText }

    public readonly struct LiveTailDynamicsRequest
    {
        public bool HasValue { get; }
        public LiveTailDynamicsMode Mode { get; }
        public float TargetRatio { get; }
        public float Duration { get; }
        public LiveTailDynamicsRequest(LiveTailDynamicsMode mode, float targetRatio, float duration)
        { HasValue = true; Mode = mode; TargetRatio = targetRatio; Duration = duration; }
    }

    public sealed class LiveTailMotionUpdate
    {
        public LiveTailMotionCommand Command { get; internal set; }
        public LiveTimelineKeyTailMotionData Key { get; internal set; }
        public float AnimationTime { get; internal set; }
        public int Frame { get; internal set; }
        public float Time { get; internal set; }
        public bool RequiresNativeReset { get; internal set; }
        public bool HasAnimationAndSolverBinding => false;
    }

    /// <summary>
    /// Passive two-phase native controller. Prepare returns clip/time commands. After an actual
    /// tail Animator/PlayableGraph is sampled, EvaluateDynamics takes that layer's state/time.
    /// No graph or solver is substituted here: main must bind both, including native tween time.
    /// </summary>
    public sealed class LiveTailMotionController
    {
        // LiveCharacterAnimation.LEGACY_MOTION_TAIL_BLEND_DURATION, 0x5652910/0x5652AD0.
        public const float NativeBlendDuration = 0.5f;
        private readonly LiveTailMotionUpdate update = new LiveTailMotionUpdate();
        private int currentKeyFrame = -1;
        public LiveTailMotionPlayState State { get; private set; }

        public LiveTailMotionUpdate Prepare(LiveTailMotionSample sample, bool systemTextOwnsTail = false)
        {
            if (sample == null) throw new ArgumentNullException(nameof(sample));
            update.Key = sample.Key;
            update.AnimationTime = sample.AnimationTime;
            update.Frame = sample.Frame;
            update.Time = sample.Time;
            update.Command = LiveTailMotionCommand.None;
            update.RequiresNativeReset = sample.Rewound;
            if (sample.Rewound)
            {
                currentKeyFrame = -1;
                State = LiveTailMotionPlayState.NoCommand;
            }
            if (sample.Key == null) return update;
            if (!sample.Key.UseTailRandomMotion)
            {
                // Director.UpdateRandomTailMotion 0x4D3C628 -> ResetFrameTail 0x5658AA0.
                // False means reset the command frame, NOT StopTailMotion or strength=1.
                currentKeyFrame = -1;
                update.Command = LiveTailMotionCommand.ResetFrame;
                return update;
            }
            if (sample.KeyChanged || currentKeyFrame != sample.Key.frame)
            {
                // System-text tail ownership wins only at the native new-command gate.
                if (systemTextOwnsTail)
                {
                    update.Command = LiveTailMotionCommand.OwnedBySystemText;
                    return update;
                }
                currentKeyFrame = sample.Key.frame;
                // 0x56579A0: dictionary[MotionIndex], SetClip(Tail), CrossFade(2,4,0,0).
                // Timeline random tail always uses Top; MotionIndex is NOT a dynamics mode.
                State = LiveTailMotionPlayState.PlayWaitDynamicsTop;
                update.Command = LiveTailMotionCommand.PlayAndSample;
            }
            else if (State != LiveTailMotionPlayState.NoCommand) update.Command = LiveTailMotionCommand.Sample;
            // Consumer uses SetPlayTime(Tail, AnimationTime), then UpdateMotion(0), NOT dt
            // advancement of the already authored time (LiveCharacterAnimation 0x5652910).
            return update;
        }

        public LiveTailDynamicsRequest EvaluateDynamics(bool isNativeTailState,
            float normalizedPlayTimeWithLoop, float clipLength)
        {
            var state = State;
            var result = EvaluateDynamics(ref state, isNativeTailState, normalizedPlayTimeWithLoop, clipLength);
            State = state;
            return result;
        }

        public static LiveTailDynamicsRequest EvaluateDynamics(ref LiveTailMotionPlayState state,
            bool isNativeTailState, float normalizedPlayTimeWithLoop, float clipLength)
        {
            if (!isNativeTailState) return default;
            if (state == LiveTailMotionPlayState.PlayWaitDynamicsTop || state == LiveTailMotionPlayState.PlayWaitDynamicsAll)
            {
                var mode = state == LiveTailMotionPlayState.PlayWaitDynamicsAll ? LiveTailDynamicsMode.All : LiveTailDynamicsMode.Top;
                state = LiveTailMotionPlayState.Playing;
                return new LiveTailDynamicsRequest(mode, 0f, NativeBlendDuration);
            }
            if (state == LiveTailMotionPlayState.Playing && clipLength > 0f &&
                normalizedPlayTimeWithLoop >= (clipLength - NativeBlendDuration) / clipLength)
            {
                state = LiveTailMotionPlayState.NoCommand;
                // Even All returns using the default Top action, matching 0x5652B8A.
                return new LiveTailDynamicsRequest(LiveTailDynamicsMode.Top, 1f, NativeBlendDuration);
            }
            return default;
        }

        public void Reset()
        {
            currentKeyFrame = -1;
            State = LiveTailMotionPlayState.NoCommand;
            update.Command = LiveTailMotionCommand.None;
            update.Key = null;
            update.Frame = 0;
            update.Time = update.AnimationTime = 0f;
            update.RequiresNativeReset = false;
        }
    }

    /// <summary>
    /// Identity-preserving per-node native blend binding. T is the actual solver node (not a
    /// copy or a transform name). The integrator supplies the native ordered tail bones and
    /// CYSPRING_ANIM_TAIL_BONE_NAME_ARRAY from that model's authored/controller data.
    /// No fallback chooses every DynamicBone or replaces a missing array with a strength.
    /// </summary>
    public sealed class LiveTailDynamicsBinding<T> where T : class
    {
        private readonly T[] nodes;
        private readonly bool[] animated;
        private readonly bool[] needsUpdate;
        private readonly int topNodeCount;
        private readonly Func<T, float> readRatio;
        private readonly Action<T, float> writeRatio;
        private LiveTailDynamicsMode mode;
        private bool started;
        public int Count => nodes.Length;
        public int AnimatedNodeCount { get; }

        public LiveTailDynamicsBinding(IReadOnlyList<T> nativeOrderedTailNodes,
            IReadOnlyList<string> authoredAnimationBoneNames, int nativeDynamicsTailTotalBoneCount, Func<T, string> getName,
            Func<T, float> getDynamicRatio, Action<T, float> setDynamicRatio)
        {
            if (nativeOrderedTailNodes == null) throw new ArgumentNullException(nameof(nativeOrderedTailNodes));
            if (authoredAnimationBoneNames == null || authoredAnimationBoneNames.Count == 0)
                throw new ArgumentException("Authored tail animation bone names are required.", nameof(authoredAnimationBoneNames));
            if (getName == null) throw new ArgumentNullException(nameof(getName));
            readRatio = getDynamicRatio ?? throw new ArgumentNullException(nameof(getDynamicRatio));
            writeRatio = setDynamicRatio ?? throw new ArgumentNullException(nameof(setDynamicRatio));
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (string name in authoredAnimationBoneNames)
                if (string.IsNullOrEmpty(name) || !names.Add(name))
                    throw new ArgumentException("Tail animation bone names must be distinct and nonempty.", nameof(authoredAnimationBoneNames));
            if (nativeDynamicsTailTotalBoneCount < 0 || nativeDynamicsTailTotalBoneCount > nativeOrderedTailNodes.Count)
                throw new ArgumentOutOfRangeException(nameof(nativeDynamicsTailTotalBoneCount));
            topNodeCount = nativeDynamicsTailTotalBoneCount;
            nodes = new T[nativeOrderedTailNodes.Count];
            animated = new bool[nodes.Length];
            needsUpdate = new bool[nodes.Length];
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int count = 0;
            for (int i = 0; i < nodes.Length; ++i)
            {
                nodes[i] = nativeOrderedTailNodes[i] ?? throw new ArgumentException("A tail solver node is null.");
                string name = getName(nodes[i]);
                if (string.IsNullOrEmpty(name) || !seen.Add(name))
                    throw new ArgumentException("Tail nodes must have unique native names.");
                animated[i] = names.Contains(name);
                if (animated[i]) ++count;
            }
            if (count != names.Count)
                throw new ArgumentException("An authored animation bone is absent from the tail solver binding.");
            AnimatedNodeCount = count;
        }

        public void Begin(LiveTailDynamicsMode newMode, float targetRatio)
        {
            if (newMode != LiveTailDynamicsMode.Top && newMode != LiveTailDynamicsMode.All)
                throw new ArgumentOutOfRangeException(nameof(newMode));
            mode = newMode;
            // CySpringDynamicsRatioTailSetter.SetDynamicsRatioTail old 0x4EEB1B0:
            // snapshot which individual nodes differ from target before the native tween.
            for (int i = 0; i < nodes.Length; ++i)
                needsUpdate[i] = !Mathf.Approximately(readRatio(nodes[i]), targetRatio);
            started = true;
        }

        /// <summary>
        /// Apply a ratio produced by the native tween clock. This does not invent a tween
        /// curve or derive it from the physics dt. Bind the native tween dependency separately.
        /// </summary>
        public void ApplyTweenValue(float ratio)
        {
            if (!started) throw new InvalidOperationException("Begin the native dynamics transition first.");
            // Top uses Init's explicit total-bone count; All uses the complete node list.
            // ModelController passes its native count (5 for the inspected normal controller),
            // but this binding never assumes every model has that shape.
            int count = mode == LiveTailDynamicsMode.Top ? topNodeCount : nodes.Length;
            for (int i = 0; i < count; ++i)
            {
                // Default Top action old 0x4EEAF00 / current 0x54185F0:
                // non-animation nodes stay fully dynamic; targeted nodes get the tween.
                // All action old 0x4EEB040 changes all nodes that differ from the target.
                if (mode == LiveTailDynamicsMode.Top && !animated[i]) writeRatio(nodes[i], 1f);
                else if (needsUpdate[i]) writeRatio(nodes[i], ratio);
            }
        }
    }
}
