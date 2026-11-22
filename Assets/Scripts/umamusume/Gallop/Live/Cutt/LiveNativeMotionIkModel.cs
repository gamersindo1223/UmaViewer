using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // LiveIK0x50A27B0/0x50A2BE0. Each reserved model has its own binding; the
    // session selects the current model, independently of all-outfit body sampling.
    public sealed class LiveNativeMotionIkModel : IDisposable
    {
        public enum Kind { None = 0, Center = 1, Outside = 2, Limb = 3, Attach = 4, Mix = 5 }
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
        readonly Limb[] limbs = new Limb[4], hands = new Limb[2];
        readonly Transform[] attachment = new Transform[2], centerTarget = new Transform[2];
        readonly MicOffset[] mic = { new MicOffset(), new MicOffset() };
        readonly LiveNativeMotionIkCollision collision;
        bool limbEnabled, disposed, originalCaptured, slideCaptured, visiting;
        Vector3 originalPosition, slidePosition;
        float slideScale;
        public readonly float BodyScale, HeightRate, HeightScale;
        public Kind Type { get; private set; }
        public Transform Position { get; }
        public LiveNativeMotionIkModel Center { get; private set; }
        public LiveNativeMotionIkModel Left { get; private set; }
        public LiveNativeMotionIkModel Right { get; private set; }
        public bool ControlsLeft { get; private set; }
        public bool ControlsRight { get; private set; }
        public bool HasCollisionController => collision != null;

        sealed class Limb
        {
            public Transform End, Pole, Target;
            public LiveNativeMotionTwoBoneIk Solver;
            public bool AnimationAlpha, EndIsTarget;
            public int Rotation = 1;
            public float Weight;
        }
        sealed class MicOffset
        {
            public bool Enabled, Written;
            public Vector3 High, Low, Before, After;
            public Transform Node;
            public void Restore()
            {
                // Remove only our last write, not a subsequent animation/prop write.
                if (Written && Node != null && Node.localPosition.Equals(After)) Node.localPosition = Before;
                Written = false;
            }
        }

        public LiveNativeMotionIkModel(LiveLoadedModelParts model)
            : this(model != null ? model.Container.Position : null,
                model != null ? model.NativeBodyScale : 0f,
                model != null ? model.Container.NativeModelScale : 0f)
        {
            collision = LiveNativeMotionIkCollision.Create(model, Find);
        }

        public LiveNativeMotionIkModel(Transform position, float bodyScale, float nativeModelScale,
            LiveNativeMotionIkCollision collision = null)
        {
            Position = position != null ? position : throw new ArgumentNullException(nameof(position));
            BodyScale = bodyScale; HeightScale = bodyScale * nativeModelScale;
            HeightRate = LiveNativeMotionClock.HeightRate(bodyScale, nativeModelScale);
            this.collision = collision;
            foreach (var bone in Position.GetComponentsInChildren<Transform>(true))
                if (!bones.ContainsKey(bone.name)) bones.Add(bone.name, bone);
            // GallopLimbIK.OnInitialize0x50AEE50, in native limb ordinal order.
            string[] ends = { "Wrist_L", "Wrist_R", "Ankle_L", "Ankle_R" };
            for (int i = 0; i < limbs.Length; i++) limbs[i] = CreateLimb(ends[i]);
        }

        Limb CreateLimb(string name)
        {
            var pole = Find(name + "_Pole");
            // GallopTwoBoneIK0x5419235 admits by pole, not an arbitrary bone count.
            if (pole == null) return null;
            var end = Find(name);
            if (end == null) throw new InvalidOperationException("Native IK pole has no effector: " + name);
            return new Limb { End = end, Pole = pole, Target = Find(name + "_Target"),
                Solver = new LiveNativeMotionTwoBoneIk(end) };
        }
        public Transform Find(string name)
        {
            if (name == null) return null;
            if (bones.TryGetValue(name, out var value) && value != null) return value;
            // Main creates Mic locators after motion initialization. Resolve only this
            // model's surviving Position subtree, never another reserved outfit.
            foreach (var node in Position.GetComponentsInChildren<Transform>(true))
                if (string.Equals(node.name, name, StringComparison.Ordinal)) { bones[name] = node; return node; }
            return null;
        }
        public Transform Target(int side) => side >= 0 && side < hands.Length ? hands[side]?.Target : null;
        public void BeginFrame()
        {
            RequireAlive(); originalCaptured = slideCaptured = visiting = false;
            foreach (var offset in mic) offset.Restore();
        }
        public void ResetMicOffsets()
        {
            // ResetMicStandNodeParam0x5658AD0: disable both processes and clear both vectors.
            foreach (var offset in mic) { offset.Restore(); offset.Enabled = false; offset.High = offset.Low = Vector3.zero; }
        }
        public void SetMicOffset(int side, bool enabled, Vector3 high, Vector3 low)
        {
            if (side < 0 || side >= mic.Length) throw new ArgumentOutOfRangeException(nameof(side));
            var offset = mic[side]; offset.Enabled = enabled; offset.High = high; offset.Low = low;
        }
        public void ApplyMicOffsets()
        {
            RequireAlive();
            // MicStandNodePositionProcess0x575AD00, timing PreLateUpdate: ADD to the
            // sampled pose using bodyScale around1, not heightRate/low-high Lerp.
            for (int side = 0; side < mic.Length; side++)
            {
                var offset = mic[side];
                if (!offset.Enabled) continue;
                offset.Restore();
                offset.Node = Find(side == 0 ? "Mic_Node_L" : "Mic_Node_R");
                if (offset.Node == null) throw new InvalidOperationException("Native MicStand offset node is missing.");
                offset.Before = offset.Node.localPosition;
                offset.After = BodyScale > 1f ? offset.Before + (BodyScale - 1f) * offset.High
                    : BodyScale < 1f ? offset.Before + (1f - BodyScale) * offset.Low : offset.Before;
                offset.Node.localPosition = offset.After; offset.Written = true;
            }
        }
        public void SetType(Kind kind, LiveNativeMotionIkModel center = null)
        {
            RequireAlive();
            if (Type == kind) return; //0x50A2C45: same type does NOT rebind center.
            Type = kind; Center = null; Left = Right = null; ControlsLeft = ControlsRight = false;
            hands[0] = hands[1] = null;
            attachment[0] = attachment[1] = centerTarget[0] = centerTarget[1] = null;
            limbEnabled = false;
            if (kind == Kind.None || kind == Kind.Limb)
            {
                // InitializeIKTypeFromIKCol0x50A2330. Collision-only None uses the
                // animated end position and no effector rotation; Limb uses its target.
                if (kind == Kind.Limb || collision != null)
                {
                    limbEnabled = true;
                    foreach (var limb in limbs) if (limb != null)
                    { limb.AnimationAlpha = true; limb.Weight = 0f; limb.EndIsTarget = kind == Kind.None; limb.Rotation = kind == Kind.None ? 0 : 1; }
                }
            }
            else if (kind == Kind.Center || kind == Kind.Attach)
            {
                // Center0x50983E0 / Attach0x5097F50 create TWO wrist solvers with
                // animated alpha, never four fixed-weight limbs.
                hands[0] = CreateLimb("Wrist_L"); hands[1] = CreateLimb("Wrist_R");
                foreach (var hand in hands) if (hand != null) hand.AnimationAlpha = true;
            }
            else if (kind == Kind.Outside) Center = center ?? throw new ArgumentNullException(nameof(center));
            else if (kind != Kind.Mix) throw new ArgumentOutOfRangeException(nameof(kind));
        }
        public void SetAttachment(int side, Transform attach, Transform otherTarget = null)
        {
            if (side < 0 || side > 1) throw new ArgumentOutOfRangeException(nameof(side));
            if (Type != Kind.Attach && Type != Kind.Outside && Type != Kind.Mix) return;
            attachment[side] = attach; centerTarget[side] = otherTarget;
        }
        public void SetRelation(LiveNativeMotionIkModel center, bool ownLeft, LiveNativeMotionIkModel left,
            bool ownRight, LiveNativeMotionIkModel right)
        {
            if (Type != Kind.Mix) return;
            Center = center; Left = left; Right = right; ControlsLeft = ownLeft; ControlsRight = ownRight;
            if (center != null) slideScale = LiveNativeMotionIkMath.OutsidePositionScale(HeightScale, center.HeightScale);
            hands[0] = ownLeft ? CreateLimb("Wrist_L") : null;
            hands[1] = ownRight ? CreateLimb("Wrist_R") : null;
            foreach (var hand in hands) if (hand != null) hand.AnimationAlpha = true;
            // Preserve attachments sent by earlier-priority models before this relation.
        }
        public void ApplyLimbParameters(LiveTimelineKeyFormationOffsetData key)
        {
            int[] values = { key.IKSystemParam1, key.IKSystemParam2, key.IKSystemParam3, key.IKSystemParam4 };
            for (int i = 0; i < limbs.Length; i++) if (limbs[i] != null)
            { limbs[i].AnimationAlpha = values[i] > 0; if (values[i] <= 0) limbs[i].Weight = 0f; }
        }
        public Vector3 AnimationRates()
        {
            switch (Type)
            {
                case Kind.Center: case Kind.Limb: return LiveNativeMotionIkMath.Height(HeightRate);
                case Kind.Outside: return LiveNativeMotionIkMath.Outside(HeightRate, Center.HeightRate);
                case Kind.Mix: return LiveNativeMotionIkMath.Mix(HeightRate, Left?.HeightRate, Right?.HeightRate);
                default: return LiveNativeMotionIkMath.Default;
            }
        }
        Vector3 Original()
        {
            if (!originalCaptured) { originalPosition = Position.localPosition; originalCaptured = true; }
            return originalPosition;
        }
        Vector3 Slide()
        {
            if (Center == null) return Position.localPosition;
            if (visiting) throw new InvalidOperationException("Cyclic native hold-hand priority graph.");
            visiting = true;
            try
            {
                // Other native updater kinds implement both ref getters as no-ops;
                // the caller's zero vector survives if a retained parent left Mix.
                Vector3 parentSlide = Center.Type == Kind.Mix ? Center.Slide() : Vector3.zero;
                if (!slideCaptured)
                {
                    Vector3 parentOriginal = Center.Type == Kind.Mix ? Center.Original() : Vector3.zero;
                    slidePosition = (Original() - parentOriginal) * slideScale; slideCaptured = true;
                }
                return parentSlide + slidePosition;
            }
            finally { visiting = false; }
        }
        public void SolveFirstPass()
        {
            RequireAlive();
            if (limbEnabled)
            {
                collision?.UpdatePosture();
                foreach (var limb in limbs) SolveLimb(limb, collision);
            }
            if (Type == Kind.Outside)
            {
                Position.localPosition = Center.Position.localPosition + (Position.localPosition - Center.Position.localPosition)
                    * LiveNativeMotionIkMath.OutsidePositionScale(HeightScale, Center.HeightScale);
                CopyToCenterTargets();
            }
            else if (Type == Kind.Mix && (attachment[0] != null || attachment[1] != null))
            { Position.localPosition = Slide(); CopyToCenterTargets(); }
        }
        void CopyToCenterTargets()
        {
            for (int i = 0; i < 2; i++) if (attachment[i] != null && centerTarget[i] != null)
                centerTarget[i].SetPositionAndRotation(attachment[i].position, attachment[i].rotation);
        }
        public void SolveSecondPass()
        {
            RequireAlive();
            if (Type == Kind.Mix) originalCaptured = slideCaptured = false; //0x50AC776.
            for (int side = 0; side < hands.Length; side++)
            {
                if (Type == Kind.Attach)
                {
                    if (attachment[side] == null || hands[side]?.Target == null) continue;
                    hands[side].Target.SetPositionAndRotation(attachment[side].position, attachment[side].rotation);
                }
                // LiveIK's updater passes NULL collision0x5097CF2/0x50AC7C7.
                // Only the separate GallopLimbIK holds authored ikcol0x50A28F8.
                SolveLimb(hands[side], null);
            }
        }
        static void SolveLimb(Limb limb, LiveNativeMotionIkCollision collisions)
        {
            if (limb == null || limb.Target == null) return;
            float alpha = limb.AnimationAlpha ? limb.Target.localScale.x - 1f : limb.Weight;
            if (alpha <= 0f) return;
            Vector3 target = limb.EndIsTarget ? limb.End.position : limb.Target.position;
            if (collisions != null) target = collisions.Project(target);
            limb.Solver.Solve(target, limb.Pole.position, alpha, limb.Target.rotation, limb.Rotation);
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionIkModel)); }
        public void Dispose()
        {
            if (disposed) return;
            ResetMicOffsets(); collision?.Dispose(); disposed = true;
            bones.Clear(); Center = Left = Right = null;
            Array.Clear(limbs, 0, limbs.Length); Array.Clear(hands, 0, hands.Length);
            Array.Clear(attachment, 0, attachment.Length); Array.Clear(centerTarget, 0, centerTarget.Length);
        }
    }
}
