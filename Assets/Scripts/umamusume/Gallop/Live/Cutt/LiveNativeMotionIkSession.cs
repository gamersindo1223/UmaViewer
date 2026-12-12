using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // AlterUpdate_IKController0x4DD01B0. Actor indices are original cast order;
    // GetLiveModelController0x4D24350 resolves that actor's CURRENT outfit only.
    public sealed class LiveNativeMotionIkSession : IDisposable
    {
        readonly IReadOnlyList<LiveActiveOutfitOwner> actors;
        readonly Dictionary<LiveLoadedModelParts, LiveNativeMotionIkModel> models = new Dictionary<LiveLoadedModelParts, LiveNativeMotionIkModel>();
        readonly LiveLoadedModelParts[] preparedParts;
        readonly LiveNativeMotionIkModel[] prepared;
        readonly List<MixRelation> mix = new List<MixRelation>();
        bool disposed, pendingSolve;

        sealed class MixRelation
        {
            public int Priority;
            public LiveNativeMotionIkModel Self, Left, Right;
            public Transform LeftAttach, RightAttach;
            public MixRelation Parent;
        }

        public LiveNativeMotionIkSession(IReadOnlyList<LiveActiveOutfitOwner> actors)
        {
            this.actors = actors ?? throw new ArgumentNullException(nameof(actors));
            preparedParts = new LiveLoadedModelParts[actors.Count];
            prepared = new LiveNativeMotionIkModel[actors.Count];
            try
            {
                foreach (var actor in actors)
                {
                    if (actor == null) throw new ArgumentException("Native IK requires original cast slots, not a compacted model list.", nameof(actors));
                    foreach (var model in actor.Models) models.Add(model, new LiveNativeMotionIkModel(model));
                }
            }
            catch { Dispose(); throw; }
        }
        LiveNativeMotionIkModel Current(int actor)
        {
            if (actor < 0 || actor >= actors.Count) return null;
            var part = actors[actor]?.CurrentModel;
            return part != null && models.TryGetValue(part, out var value) ? value : null;
        }
        public Vector3 AnimationRates(int actor)
        {
            RequireAlive();
            return Current(actor)?.AnimationRates() ?? LiveNativeMotionIkMath.Default;
        }

        // Call after the formation channel selects DressIndex, before shared body sampling.
        // No SetActiveModel, renderer gating, or independent PlayerLoop lives in this owner.
        public void Prepare(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode playMode)
        {
            RequireAlive(); pendingSolve = false; mix.Clear();
            // Restore only writes owned by the previous sample, including an outfit which
            // just became reserved. Do not dispatch its keys or let it rebind a peer.
            foreach (var model in models.Values) model.BeginFrame();
            for (int i = 0; i < actors.Count; i++)
            {
                preparedParts[i] = actors[i]?.CurrentModel;
                prepared[i] = Current(i);
            }
            var offsetSet = sheet?.formationOffsetSet;
            int count = offsetSet != null ? Math.Min(LiveCharaSlots.Count, actors.Count) : 0;
            for (int i = 0; i < count; i++)
            {
                var self = prepared[i];
                if (self == null) continue;
                //0x4DD03C2 is before list disable/play-mode/key admission.
                self.ResetMicOffsets();
                var list = offsetSet.GetList(i);
                if (list == null || list.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !list.EnablePlayModeTimeline(playMode)) continue;
                list.FindKey(out var found, out var following, frame);
                if (!(found.key is LiveTimelineKeyFormationOffsetData key) || !key.visible) continue;
                var next = following.key as LiveTimelineKeyFormationOffsetData;
                switch (key.IKSystem)
                {
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.None:
                        self.SetType(LiveNativeMotionIkModel.Kind.None); break;
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHands3p_Center:
                        if (self.Type == LiveNativeMotionIkModel.Kind.None) BindCenter(i, self, key);
                        break;
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHands3p_Outside:
                        break; // Assigned by its center, not by this key alone.
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.Limb:
                        if (self.Type == LiveNativeMotionIkModel.Kind.None)
                        { self.SetType(LiveNativeMotionIkModel.Kind.Limb); self.ApplyLimbParameters(key); }
                        break;
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand:
                        if (self.Type == LiveNativeMotionIkModel.Kind.None)
                        {
                            self.SetType(LiveNativeMotionIkModel.Kind.Attach);
                            self.SetAttachment(0, key.IKSystemParam1 > 0 ? self.Find("Mic_Node_L") : null);
                            self.SetAttachment(1, key.IKSystemParam2 > 0 ? self.Find("Mic_Node_R") : null);
                        }
                        PrepareMicOffsets(self, key, next, frame);
                        break;
                    case LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHandsMix:
                        if (self.Type == LiveNativeMotionIkModel.Kind.None) AddMix(i, self, key);
                        break;
                    default:
                        //0x4DD05AD skips enum values beyond the dispatch table.
                        break;
                }
            }
            BindMix();
            pendingSolve = true;
        }

        LiveNativeMotionIkModel Peer(int index, int self)
            => index != self && index >= 0 && index < prepared.Length ? prepared[index] : null;
        static Transform Hand(LiveNativeMotionIkModel model, int selector)
        {
            if (model == null || selector == 0) return null;
            if (selector == 1) return model.Find("Hand_Attach_L");
            if (selector == 2) return model.Find("Hand_Attach_R");
            throw new ArgumentOutOfRangeException(nameof(selector), "Invalid authored hold-hand node selector.");
        }
        void BindCenter(int index, LiveNativeMotionIkModel center, LiveTimelineKeyFormationOffsetData key)
        {
            var left = Peer(key.IKSystemParam1, index); var right = Peer(key.IKSystemParam2, index);
            var leftAttach = Hand(left, key.IKSystemParam3); var rightAttach = Hand(right, key.IKSystemParam4);
            if (leftAttach == null && rightAttach == null) return;
            center.SetType(LiveNativeMotionIkModel.Kind.Center);
            // Same-actor two-hand relation changes type only once; SetType's native
            // same-type no-op preserves the first attachment while adding the second.
            if (leftAttach != null)
            { left.SetType(LiveNativeMotionIkModel.Kind.Outside, center); left.SetAttachment(0, leftAttach, center.Target(0)); }
            if (rightAttach != null)
            { right.SetType(LiveNativeMotionIkModel.Kind.Outside, center); right.SetAttachment(1, rightAttach, center.Target(1)); }
        }
        void AddMix(int index, LiveNativeMotionIkModel self, LiveTimelineKeyFormationOffsetData key)
        {
            var left = Peer(key.IKSystemParam1, index); var right = Peer(key.IKSystemParam2, index);
            var leftAttach = Hand(left, key.IKSystemParam3); var rightAttach = Hand(right, key.IKSystemParam4);
            if (leftAttach == null && rightAttach == null) return;
            self.SetType(LiveNativeMotionIkModel.Kind.Mix);
            mix.Add(new MixRelation { Self = self, Priority = key.PositionPriority,
                Left = leftAttach != null ? left : null, LeftAttach = leftAttach,
                Right = rightAttach != null ? right : null, RightAttach = rightAttach });
        }
        void BindMix()
        {
            // Comparator0x3E29EC0 is signed a.Priority-b.Priority. No fabricated
            // height/order tie-break, graph traversal, or spatial-nearest-neighbour rule.
            mix.Sort((a, b) => unchecked(a.Priority - b.Priority));
            for (int i = 0; i < mix.Count; i++)
            {
                var row = mix[i];
                bool ownLeft = row.LeftAttach != null && (row.Parent == null || row.Parent.Self != row.Left);
                bool ownRight = row.RightAttach != null && (row.Parent == null || row.Parent.Self != row.Right);
                row.Self.SetRelation(row.Parent?.Self, ownLeft, row.Left, ownRight, row.Right);
                //0x4DD138F..1542: left BEFORE right; the first later record with
                // matching Self gets Parent, even if a prior row already assigned it.
                if (ownLeft)
                {
                    row.Left.SetAttachment(0, row.LeftAttach, row.Self.Target(0));
                    AssignLaterParent(i, row.Left, row);
                }
                if (ownRight)
                {
                    row.Right.SetAttachment(1, row.RightAttach, row.Self.Target(1));
                    AssignLaterParent(i, row.Right, row);
                }
            }
        }
        void AssignLaterParent(int current, LiveNativeMotionIkModel child, MixRelation parent)
        {
            for (int j = current + 1; j < mix.Count; j++)
                if (mix[j].Self == child) { mix[j].Parent = parent; break; }
        }

        static void PrepareMicOffsets(LiveNativeMotionIkModel self, LiveTimelineKeyFormationOffsetData key,
            LiveTimelineKeyFormationOffsetData next, int frame)
        {
            //0x4DD0B05..E5A: current flags stay current; next values blend only for
            // a Mic next key with non-None interpolation AND that hand enabled.
            bool blend = next != null && next.IKSystem == LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand
                && next.interpolateType != LiveCameraInterpolateType.None;
            float rate = blend ? LiveNativeMotionIkMath.Interpolation(key, next, frame) : 0f;
            var highL = key.IKMicStandLOffsetHigh; var lowL = key.IKMicStandLOffsetLow;
            var highR = key.IKMicStandROffsetHigh; var lowR = key.IKMicStandROffsetLow;
            if (blend && next.IKSystemParam1 > 0 && next.IsEnabledIKMicStandLOffset)
            { highL += (next.IKMicStandLOffsetHigh - highL) * rate; lowL += (next.IKMicStandLOffsetLow - lowL) * rate; }
            if (blend && next.IKSystemParam2 > 0 && next.IsEnabledIKMicStandROffset)
            { highR += (next.IKMicStandROffsetHigh - highR) * rate; lowR += (next.IKMicStandROffsetLow - lowR) * rate; }
            self.SetMicOffset(0, key.IKSystemParam1 > 0 && key.IsEnabledIKMicStandLOffset, highL, lowL);
            self.SetMicOffset(1, key.IKSystemParam2 > 0 && key.IsEnabledIKMicStandROffset, highR, lowR);
        }

        // Called once after body/facial/formation transforms, before springs. Repeated
        // calls without Prepare cannot compound the same correction or advance a clock.
        public void Solve()
        {
            if (disposed || !pendingSolve) return;
            for (int i = 0; i < preparedParts.Length; i++)
                if (actors[i]?.CurrentModel != preparedParts[i])
                    throw new InvalidOperationException("Native outfit changed between IK preparation and solving. Select DressIndex before Prepare.");
            pendingSolve = false;
            foreach (var model in prepared) model?.ApplyMicOffsets();
            foreach (var model in prepared) model?.SolveFirstPass();
            foreach (var model in prepared) model?.SolveSecondPass();
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionIkSession)); }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; pendingSolve = false;
            foreach (var model in models.Values) model.Dispose();
            models.Clear(); mix.Clear();
            Array.Clear(prepared, 0, prepared.Length); Array.Clear(preparedParts, 0, preparedParts.Length);
        }
    }
}
