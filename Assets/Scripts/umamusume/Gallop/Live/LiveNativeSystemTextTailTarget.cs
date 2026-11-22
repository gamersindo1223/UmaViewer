using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Per-model tail animation and CySpring rest-pose owner for system-text motion.
    /// All roots, ordered nodes, animation-node names and the native top-node count are
    /// explicit model bindings. Tween time/easing belong to the accepted native clock;
    /// this owner never substitutes Time.deltaTime, a linear curve or a scene search.
    /// </summary>
    public sealed class LiveNativeSystemTextTailTarget : IDisposable
    {
        sealed class NodeState
        {
            public ISpringRestPoseNode Node;
            public LiveNativeSystemTextSamplingRig.Pose OriginalPose;
            public Vector3 OriginalPosition, OriginalScale, WrittenPosition, WrittenScale;
            public Quaternion OriginalRotation, WrittenRotation;
            public float OriginalRatio, WrittenRatio;
            public bool PoseWritten, RatioWritten;
        }
        readonly Transform animationRoot;
        readonly LiveNativeSystemTextResources resources;
        readonly Func<bool> ownerAlive;
        readonly Func<ISpringRestPoseNode, float> readRatio;
        readonly Action<ISpringRestPoseNode, float> writeRatio;
        readonly Func<float, float, float, float, float> evaluateTween;
        readonly Func<LiveNativeSystemTextFrame, float> tweenClock;
        readonly NodeState[] nodes;
        readonly LiveTailDynamicsBinding<ISpringRestPoseNode> dynamics;
        readonly float initialTargetRatio;
        readonly Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose> blendSource = new Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose>();
        LiveNativeSystemTextSamplingRig rig, sourceRig;
        AnimationClip clip, sourceClip;
        int selectedSetId;
        bool selectedSecond;
        float startMotionTime, sourceStartMotionTime, animationTime;
        float targetRatio, tweenFrom, tweenStart, tweenDuration;
        bool begun, disposed, tweening, sampled;
        LiveNativeSystemTextFrame previousFrame;
        LiveTailMotionPlayState state;

        public AnimationClip CurrentClip => clip;
        public float AnimationTime => animationTime;
        public LiveTailMotionPlayState State => state;
        public float DynamicsTargetRatio => targetRatio;
        public int NodeCount => nodes.Length;
        public bool IsDisposed => disposed;

        // ModelController.InitializeCySpringInternal0x519DA3E passes5; fresh setter
        // ctor0x5418D90 starts target ratio1. Static cctor0x5785713..5794 uses exactly
        // these two names (October literals19702/19703; paired usage slots764D498/764D708).
        public static readonly IReadOnlyList<string> NativeAnimationBoneNames = Array.AsReadOnly(new[]
            { "Sp_Hi_Tail0_B_00", "Sp_Hi_Tail0_B_01" });
        public const int NativeTopNodeCount = 5;
        public const float NativeInitialTargetRatio = 1f;

        public static LiveNativeSystemTextTailTarget FromModel(LiveLoadedModelParts parts,
            LiveNativeSystemTextResources resources, LiveNativeSystemTextTweenSettings settings,
            Func<LiveNativeSystemTextFrame, float> acceptedTweenClock)
        {
            if (parts == null || parts.IsDisposed || parts.Container == null) throw new ArgumentException("An alive initialized native model is required.", nameof(parts));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (acceptedTweenClock == null) throw new ArgumentNullException(nameof(acceptedTweenClock));
            var nodes = new List<NativeSpringNode>();
            var container = parts.Container;
            // FindSpring0x49608B0 is scoped to Parts.Tail; its predicate0x54185A0 is
            // Contains("Sp_Hi_Tail0_B_"). Preserve the first matched chain's node order.
            foreach (var cloth in container.cySpringDataContainers ?? new List<CySpringDataContainer>())
            {
                var runtime = cloth != null ? cloth.NativeSpring : null;
                if (runtime == null || runtime.IsDisposed || runtime.Part != CharacterSpringWindPart.Tail) continue;
                foreach (var chain in runtime.Chains)
                {
                    if (chain.Root == null || chain.Root.name.IndexOf("Sp_Hi_Tail0_B_", StringComparison.Ordinal) < 0) continue;
                    nodes.AddRange(chain.Nodes);
                    break;
                }
                if (nodes.Count != 0) break;
            }
            // Use the SAME retained model root that LiveTimelineControl passes to the
            // body LiveNativeMotionSequence. Tail clips carry the same Position/Hip paths;
            // neither the emptied tail prefab wrapper nor Hip.parent is that binding root.
            Transform root = container.transform;
            if (nodes.Count != 0 && container.NativeLiveHip == null)
                throw new InvalidOperationException("Native tail sampler has no retained body Hip.");
            return ForNativeNodes(root, nodes, nodes.Count == 0 ? Array.Empty<string>() : NativeAnimationBoneNames,
                nodes.Count == 0 ? 0 : NativeTopNodeCount, settings.Evaluate, acceptedTweenClock,
                NativeInitialTargetRatio, resources, () => !parts.IsDisposed && parts.Materials != null && parts.Materials.IsAlive);
        }

        /// <param name="nativeTweenValue">(previous native target, new target, elapsed, duration) -> actual native tween value.</param>
        /// <param name="nativeTweenClock">The accepted native tween clock for this sample, including pause/seek policy.</param>
        /// <param name="nativeTargetRatio">The real tail setter's retained target ratio, not an average of node ratios.</param>
        public LiveNativeSystemTextTailTarget(Transform animationRoot,
            IReadOnlyList<ISpringRestPoseNode> nativeOrderedTailNodes,
            IReadOnlyList<string> authoredAnimationBoneNames, int nativeTopNodeCount,
            Func<ISpringRestPoseNode, float> getDynamicsRatio,
            Action<ISpringRestPoseNode, float> setDynamicsRatio,
            Func<float, float, float, float, float> nativeTweenValue,
            Func<LiveNativeSystemTextFrame, float> nativeTweenClock, float nativeTargetRatio,
            LiveNativeSystemTextResources resources, Func<bool> ownerAlive)
        {
            if (nativeOrderedTailNodes == null) throw new ArgumentNullException(nameof(nativeOrderedTailNodes));
            if (authoredAnimationBoneNames == null) throw new ArgumentNullException(nameof(authoredAnimationBoneNames));
            this.animationRoot = animationRoot;
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.ownerAlive = ownerAlive ?? throw new ArgumentNullException(nameof(ownerAlive));
            readRatio = getDynamicsRatio ?? throw new ArgumentNullException(nameof(getDynamicsRatio));
            writeRatio = setDynamicsRatio ?? throw new ArgumentNullException(nameof(setDynamicsRatio));
            evaluateTween = nativeTweenValue ?? throw new ArgumentNullException(nameof(nativeTweenValue));
            tweenClock = nativeTweenClock ?? throw new ArgumentNullException(nameof(nativeTweenClock));
            LiveNativeMotionClock.Finite(nativeTargetRatio, nameof(nativeTargetRatio));
            initialTargetRatio = targetRatio = nativeTargetRatio;
            nodes = new NodeState[nativeOrderedTailNodes.Count];
            var bound = new ISpringRestPoseNode[nodes.Length];
            var seen = new HashSet<Transform>();
            for (int i = 0; i < nodes.Length; i++)
            {
                var node = nativeOrderedTailNodes[i];
                if (node == null || node.Transform == null || animationRoot == null ||
                    !(node.Transform == animationRoot || node.Transform.IsChildOf(animationRoot)) || !seen.Add(node.Transform))
                    throw new ArgumentException("Tail nodes must be distinct live nodes under the exact animation root.", nameof(nativeOrderedTailNodes));
                nodes[i] = new NodeState { Node = node }; bound[i] = node;
            }
            if (nodes.Length == 0)
            {
                // Explicitly absent tail: do not fabricate solver nodes for a model with none.
                if (authoredAnimationBoneNames.Count != 0 || nativeTopNodeCount != 0)
                    throw new ArgumentException("An absent tail cannot have animation-node bindings.");
            }
            else
                dynamics = new LiveTailDynamicsBinding<ISpringRestPoseNode>(bound, authoredAnimationBoneNames,
                    nativeTopNodeCount, node => node.Transform.name, readRatio, WriteRatio);
        }

        public static LiveNativeSystemTextTailTarget ForNativeNodes(Transform animationRoot,
            IReadOnlyList<NativeSpringNode> nativeOrderedTailNodes, IReadOnlyList<string> authoredAnimationBoneNames,
            int nativeTopNodeCount, Func<float, float, float, float, float> nativeTweenValue,
            Func<LiveNativeSystemTextFrame, float> nativeTweenClock, float nativeTargetRatio,
            LiveNativeSystemTextResources resources, Func<bool> ownerAlive)
        {
            if (nativeOrderedTailNodes == null) throw new ArgumentNullException(nameof(nativeOrderedTailNodes));
            var nodes = new ISpringRestPoseNode[nativeOrderedTailNodes.Count];
            for (int i = 0; i < nodes.Length; i++) nodes[i] = nativeOrderedTailNodes[i];
            return new LiveNativeSystemTextTailTarget(animationRoot, nodes, authoredAnimationBoneNames, nativeTopNodeCount,
                node => ((NativeSpringNode)node).DynamicsRatio,
                (node, value) => ((NativeSpringNode)node).DynamicsRatio = value,
                nativeTweenValue, nativeTweenClock, nativeTargetRatio, resources, ownerAlive);
        }
        void RequireAlive()
        { if (disposed || !ownerAlive()) throw new ObjectDisposedException(nameof(LiveNativeSystemTextTailTarget)); }
        public void Begin()
        {
            RequireAlive(); if (begun) return;
            foreach (var entry in nodes)
            {
                var node = entry.Node;
                entry.OriginalPose = new LiveNativeSystemTextSamplingRig.Pose(node.Transform);
                entry.OriginalPosition = node.RestLocalPosition; entry.OriginalRotation = node.RestLocalRotation;
                entry.OriginalScale = node.RestLocalScale; entry.OriginalRatio = readRatio(node);
                entry.PoseWritten = entry.RatioWritten = false;
            }
            begun = true;
        }
        public void Start(AnimationClip authoredClip, int tailMotionType, LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); Begin();
            if (authoredClip == null)
            {
                // PlaySystemTextSubMotion0x56577E5 calls StopTailMotion only while active.
                if (state != LiveTailMotionPlayState.NoCommand)
                    SetDynamics(new LiveTailDynamicsRequest(LiveTailDynamicsMode.Top, 1f, 0f), frame);
                clip = sourceClip = null; state = LiveTailMotionPlayState.NoCommand;
                blendSource.Clear(); sampled = false; return;
            }
            sourceClip = clip; sourceStartMotionTime = startMotionTime;
            blendSource.Clear();
            foreach (var entry in nodes)
                blendSource.Add(entry.Node.Transform, new LiveNativeSystemTextSamplingRig.Pose(entry.Node.Transform));
            clip = authoredClip; startMotionTime = frame.MotionTime - frame.SelectedSetTime;
            selectedSetId = frame.Selected.Id; selectedSecond = frame.IsSecond;
            animationTime = frame.SelectedSetTime; sampled = false;
            // PlaySystemTextSubMotion0x56578DF..7944: Tail state4, layer2, blend0.5;
            // tail_motion_type==1 selects All, every other value selects Top.
            state = tailMotionType == 1 ? LiveTailMotionPlayState.PlayWaitDynamicsAll : LiveTailMotionPlayState.PlayWaitDynamicsTop;
            if (nodes.Length != 0 && rig == null) rig = new LiveNativeSystemTextSamplingRig(animationRoot, resources, nodes.Select(entry => entry.Node.Transform));
            if (sourceClip != null && nodes.Length != 0 && sourceRig == null)
                sourceRig = new LiveNativeSystemTextSamplingRig(animationRoot, resources, nodes.Select(entry => entry.Node.Transform));
        }
        public void Sample(LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (!begun) return;
            if (clip != null)
            {
                animationTime = frame.Selected.Id == selectedSetId && frame.IsSecond == selectedSecond
                    ? frame.SelectedSetTime : frame.MotionTime - startMotionTime;
                if (nodes.Length != 0)
                {
                    rig.Sample(clip, animationTime);
                    float blend = Mathf.Clamp01(animationTime / LiveTailMotionController.NativeBlendDuration);
                    if (sourceClip != null && blend < 1f) sourceRig.Sample(sourceClip, frame.MotionTime - sourceStartMotionTime);
                    foreach (var entry in nodes)
                    {
                        Transform actual = entry.Node.Transform;
                        var incoming = rig.CopyOf(actual);
                        if (incoming == null) throw new InvalidOperationException("A retained tail node is absent from its private sampler.");
                        var source = sourceClip != null && blend < 1f ? sourceRig.CopyOf(actual) : null;
                        var old = source != null ? new LiveNativeSystemTextSamplingRig.Pose(source) : blendSource[actual];
                        WritePose(entry, Vector3.LerpUnclamped(old.Position, incoming.localPosition, blend),
                            Quaternion.SlerpUnclamped(old.Rotation, incoming.localRotation, blend),
                            Vector3.LerpUnclamped(old.Scale, incoming.localScale, blend));
                    }
                }
                bool changed = !sampled || frame.DirectorTime != previousFrame.DirectorTime ||
                    frame.MotionTime != previousFrame.MotionTime || frame.SelectedSetTime != previousFrame.SelectedSetTime ||
                    frame.IsSecond != previousFrame.IsSecond || !ReferenceEquals(frame.SequenceToken, previousFrame.SequenceToken);
                if (changed)
                {
                    // Same native one-transition-per-sample gate as the random-tail owner.
                    float normalized = clip.length > 0f ? animationTime / clip.length : 0f;
                    var request = LiveTailMotionController.EvaluateDynamics(ref state, true, normalized, clip.length);
                    if (request.HasValue) SetDynamics(request, frame);
                    previousFrame = frame; sampled = true;
                }
            }
            SampleTween(frame);
        }
        public void SampleTween(LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (!begun || !tweening) return;
            float clock = tweenClock(frame); LiveNativeMotionClock.Finite(clock, nameof(clock));
            float elapsed = Mathf.Max(0f, clock - tweenStart);
            float value = evaluateTween(tweenFrom, targetRatio, Mathf.Min(elapsed, tweenDuration), tweenDuration);
            LiveNativeMotionClock.Finite(value, nameof(value));
            dynamics?.ApplyTweenValue(value);
            if (elapsed >= tweenDuration) tweening = false;
        }
        void SetDynamics(LiveTailDynamicsRequest request, LiveNativeSystemTextFrame frame)
        {
            // CySpringDynamicsRatioTailSetter0x5418BB4/8C59 retains previous TARGET
            // as the tween start, rather than averaging the current node ratios.
            tweenFrom = targetRatio; targetRatio = request.TargetRatio;
            tweenStart = tweenClock(frame); tweenDuration = request.Duration;
            LiveNativeMotionClock.Finite(tweenStart, nameof(tweenStart));
            dynamics?.Begin(request.Mode, request.TargetRatio);
            tweening = tweenDuration > 0f;
            if (!tweening) dynamics?.ApplyTweenValue(targetRatio);
        }
        void WriteRatio(ISpringRestPoseNode node, float value)
        {
            writeRatio(node, value);
            foreach (var entry in nodes)
                if (ReferenceEquals(entry.Node, node)) { entry.WrittenRatio = value; entry.RatioWritten = true; break; }
        }
        static void WritePose(NodeState entry, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            var node = entry.Node;
            node.RestLocalPosition = position; node.RestLocalRotation = rotation; node.RestLocalScale = scale;
            node.Transform.localPosition = position; node.Transform.localRotation = rotation; node.Transform.localScale = scale;
            entry.WrittenPosition = position; entry.WrittenRotation = rotation; entry.WrittenScale = scale; entry.PoseWritten = true;
        }
        public void Reset()
        {
            if (disposed) return;
            var failures = new List<Exception>();
            if (begun && ownerAlive())
                foreach (var entry in nodes)
                    try
                    {
                        var node = entry.Node;
                        if (entry.RatioWritten && readRatio(node) == entry.WrittenRatio) writeRatio(node, entry.OriginalRatio);
                        if (!entry.PoseWritten) continue;
                        if (node.RestLocalPosition == entry.WrittenPosition) node.RestLocalPosition = entry.OriginalPosition;
                        if (node.RestLocalRotation == entry.WrittenRotation) node.RestLocalRotation = entry.OriginalRotation;
                        if (node.RestLocalScale == entry.WrittenScale) node.RestLocalScale = entry.OriginalScale;
                        if (node.Transform != null && node.Transform.localPosition == entry.WrittenPosition &&
                            node.Transform.localRotation == entry.WrittenRotation && node.Transform.localScale == entry.WrittenScale)
                            entry.OriginalPose.Apply(node.Transform);
                    }
                    catch (Exception cleanup) { failures.Add(cleanup); }
            begun = sampled = tweening = false; clip = sourceClip = null; blendSource.Clear();
            animationTime = startMotionTime = sourceStartMotionTime = tweenStart = tweenDuration = 0f;
            selectedSetId = 0; selectedSecond = false;
            targetRatio = initialTargetRatio; state = LiveTailMotionPlayState.NoCommand; previousFrame = default;
            if (failures.Count != 0) throw new AggregateException("Native system-text tail restoration failed.", failures);
        }
        public void Dispose()
        {
            if (disposed) return;
            var failures = new List<Exception>();
            try { Reset(); } catch (Exception cleanup) { failures.Add(cleanup); }
            disposed = true;
            try { sourceRig?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            try { rig?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            sourceRig = rig = null;
            // The model owns nodes/transforms and the session owns original clips/resources.
            if (failures.Count != 0) throw new AggregateException("Native system-text tail teardown failed.", failures);
        }
    }
}
