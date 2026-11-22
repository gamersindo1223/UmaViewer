using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public readonly struct LiveParentConstraintSourceSample
    {
        public readonly LiveTimelineKeyParentConstraintData.SourceType Type;
        public readonly int TargetIndex, PropId;
        public readonly string NodeName;
        public readonly float Weight;
        public LiveParentConstraintSourceSample(LiveTimelineKeyParentConstraintData.SourceData source, float weight)
        { Type = source.Type; TargetIndex = source.TargetIndex; PropId = source.PropId; NodeName = source.NodeName; Weight = weight; }
    }
    public sealed class LiveParentConstraintSample
    {
        public LiveTimelineParentConstraintData Group { get; }
        public bool Enable { get; }
        public float Weight { get; }
        public bool InfluenceOfSourceScale { get; }
        public IReadOnlyList<LiveParentConstraintSourceSample> Sources { get; }
        internal LiveParentConstraintSample(LiveTimelineParentConstraintData group, bool enable, float weight,
            bool influence, LiveParentConstraintSourceSample[] sources)
        { Group = group; Enable = enable; Weight = weight; InfluenceOfSourceScale = influence; Sources = Array.AsReadOnly(sources); }
    }

    public static class LiveParentConstraintEvaluator
    {
        public static bool TryEvaluate(LiveTimelineParentConstraintData group, int frame, float time,
            TimelinePlayerMode playMode, out LiveParentConstraintSample sample)
        {
            sample = null;
            var keys = group?.keys;
            if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(playMode)) return false;
            keys.FindKey(out var found, out var following, frame);
            if (!(found.key is LiveTimelineKeyParentConstraintData key)) return false;
            var next = following.key as LiveTimelineKeyParentConstraintData;
            var currentSources = key.SourceDataArray ?? throw new InvalidOperationException("Native constraint has a null source array.");
            bool blend = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            float ratio = blend ? Interpolation(key, next, time) : 0f;
            float weight = blend ? key.Weight + (next.Weight - key.Weight) * ratio : key.Weight;
            var result = new LiveParentConstraintSourceSample[currentSources.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var source = currentSources[i] ?? throw new InvalidOperationException("Null native constraint source.");
                float sourceWeight = source.Weight;
                if (blend)
                {
                    if (next.SourceDataArray == null) throw new InvalidOperationException("Next native constraint has a null source array.");
                    //0x4DDBFB2..0x4DDC029: first matching TargetIndex+NodeName. Type,
                    // PropId and array ordinal are NOT part of the match; topology stays current.
                    foreach (var candidate in next.SourceDataArray)
                    {
                        if (candidate == null) throw new InvalidOperationException("Null next native constraint source.");
                        if (candidate.TargetIndex == source.TargetIndex && candidate.NodeName == source.NodeName)
                        { sourceWeight += (candidate.Weight - sourceWeight) * ratio; break; }
                    }
                }
                result[i] = new LiveParentConstraintSourceSample(source, sourceWeight);
            }
            sample = new LiveParentConstraintSample(group, key.Enable, weight, key.InfluenceOfSourceScale, result);
            return true;
        }
        public static float Interpolation(LiveTimelineKeyParentConstraintData current, LiveTimelineKeyParentConstraintData next, float time)
        {
            //0x4DDBEE7 calls the SECONDS overload0x4DE8500, not integer-frame0x4DE86C0.
            float start = current.frame / LiveTimelineControl.kTargetFpsF;
            float duration = (next.frame - current.frame) / LiveTimelineControl.kTargetFpsF;
            float ratio = Mathf.Clamp01((time - start) / duration);
            switch (next.interpolateType)
            {
                case LiveCameraInterpolateType.Linear: return ratio;
                case LiveCameraInterpolateType.Curve:
                    if (next.curve == null) throw new InvalidOperationException("Native constraint curve is missing.");
                    return next.curve.Evaluate(ratio);
                case LiveCameraInterpolateType.Ease:
                    return LiveTimelineEasing.GetValue(next.easingType, time - start, 0f, 1f, duration);
                default: return 0f;
            }
        }
    }

    // Timeline-owned constraint phase. No automatic LateUpdate, no root-scanning or
    // single-object stage fallback. Stage supplies its complete native hash registry.
    public sealed class LiveParentConstraintSession : IDisposable
    {
        readonly PropsManager props;
        readonly Func<int, int?> activeDress;
        readonly Func<int, IReadOnlyList<Transform>> stageTargets;
        readonly Func<int, Transform> miniTarget;
        readonly Dictionary<Transform, State> targets = new Dictionary<Transform, State>();
        long previousTick = -1;
        bool disposed;
        sealed class State
        {
            public bool Enable, Influence, IsStage;
            public int StageHash;
            public float Weight;
            public IReadOnlyList<LivePropConstraintSource> Sources;
            public Transform Parent;
            public Vector3 BeforePosition, BeforeScale, AppliedPosition, AppliedScale;
            public Quaternion BeforeRotation, AppliedRotation;
            public bool Applied;
        }
        public LiveParentConstraintSession(PropsManager props, Func<int, int?> activeDress,
            Func<int, IReadOnlyList<Transform>> stageTargets, Func<int, Transform> miniTarget = null)
        {
            this.props = props ?? throw new ArgumentNullException(nameof(props));
            this.activeDress = activeDress ?? throw new ArgumentNullException(nameof(activeDress));
            this.stageTargets = stageTargets ?? throw new ArgumentNullException(nameof(stageTargets));
            this.miniTarget = miniTarget;
        }
        public void Dispatch(LiveParentConstraintSample sample)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveParentConstraintSession));
            if (sample == null) throw new ArgumentNullException(nameof(sample));
            var sources = new List<LivePropConstraintSource>();
            foreach (var source in sample.Sources)
            {
                if (string.IsNullOrEmpty(source.NodeName)) continue;
                // Director0x4D3B907..BA33: source actor uses its CURRENT model/dress;
                // the target group's dress has no influence on source resolution.
                int? dress = activeDress(source.TargetIndex);
                if (!dress.HasValue) continue;
                if (props.TryResolveConstraintSource((int)source.Type, source.TargetIndex, dress.Value,
                    source.PropId, source.NodeName, out var node)) sources.Add(new LivePropConstraintSource(node, source.Weight));
            }
            var group = sample.Group;
            switch (group.ObjectType)
            {
                case LiveParentConstraintObjectType.Props:
                    //0x4D9D640 rejects ALL negative selectors here; this is NOT TargetPropsAction.
                    props.ApplyParentConstraint(group.CharaIndex, group.DressIndex, group.PropsIndex,
                        sample.Enable, sample.Weight, sample.InfluenceOfSourceScale, sources);
                    break;
                case LiveParentConstraintObjectType.StageObject:
                    var stage = stageTargets(group.StageObjectNameHash);
                    if (stage != null) foreach (var target in stage) Set(target, sample, sources);
                    break;
                case LiveParentConstraintObjectType.MiniChara:
                    if (miniTarget == null)
                        throw new NotSupportedException("Native MiniChara parent-constraint owner is not installed (index " + group.CharaIndex + ").");
                    Set(miniTarget(group.CharaIndex), sample, sources);
                    break;
                default: throw new InvalidOperationException("Unknown native parent-constraint object type " + group.ObjectType);
            }
        }
        void Set(Transform target, LiveParentConstraintSample sample, IReadOnlyList<LivePropConstraintSource> sources)
        {
            if (target == null) return; // Native registry/mini lookup can legitimately miss.
            if (!targets.TryGetValue(target, out var state)) targets.Add(target, state = new State());
            state.Enable = sample.Enable; state.Weight = sample.Weight;
            state.Influence = sample.InfluenceOfSourceScale; state.Sources = sources;
            state.IsStage = sample.Group.ObjectType == LiveParentConstraintObjectType.StageObject;
            state.StageHash = sample.Group.StageObjectNameHash;
        }
        public void ApplyBeforeAnimation(long tick)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveParentConstraintSession));
            if (tick == previousTick) return;
            if (tick < previousTick) throw new ArgumentOutOfRangeException(nameof(tick));
            previousTick = tick;
            var dead = new List<Transform>();
            foreach (var pair in targets)
            {
                var target = pair.Key; var state = pair.Value;
                if (target == null) { dead.Add(target); continue; }
                if (state.IsStage)
                {
                    bool registered = false;
                    var current = stageTargets(state.StageHash);
                    if (current != null) foreach (var node in current) if (node == target) { registered = true; break; }
                    if (!registered) { dead.Add(target); continue; }
                }
                if (!state.Enable) continue;
                state.Parent = target.parent; state.BeforePosition = target.localPosition;
                state.BeforeRotation = target.localRotation; state.BeforeScale = target.localScale;
                state.Applied = LivePropConstraint.Apply(target, state.Weight, state.Influence, state.Sources);
                state.AppliedPosition = target.localPosition; state.AppliedRotation = target.localRotation; state.AppliedScale = target.localScale;
            }
            foreach (var target in dead) targets.Remove(target);
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var pair in targets)
            {
                var target = pair.Key; var state = pair.Value;
                // Restore only the last write still owned; later animation/transform owners win.
                if (target == null || !state.Applied || target.parent != state.Parent) continue;
                if (target.localPosition == state.AppliedPosition) target.localPosition = state.BeforePosition;
                if (target.localRotation == state.AppliedRotation) target.localRotation = state.BeforeRotation;
                if (state.Influence && target.localScale == state.AppliedScale) target.localScale = state.BeforeScale;
            }
            targets.Clear();
        }
    }
}
