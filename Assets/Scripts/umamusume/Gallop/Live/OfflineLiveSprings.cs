using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    // Only the private runtime clone receives physics. Never run imported scripts or touch prefab assets.
    internal sealed class OfflineLiveSprings
    {
        readonly List<DynamicBone> springs = new List<DynamicBone>();
        int lastTick = -1;
        float lastTime;
        DynamicBone tail;
        Quaternion[] tailTurns;
        // Viewer tuning, not source-game constants. Distribute a single bend budget
        // over the measured arc length instead of allowing each joint to fold back.
        public static float TailBendDegrees = 65f;
        public static float TailResponseSeconds = .08f;

        internal OfflineLiveSprings(Transform model)
        {
            foreach (var node in model.GetComponentsInChildren<Transform>(true))
            {
                var parent = node.parent;
                if (!parent || node.childCount == 0 && node.name != "Skn_Tail_00") continue;
                string name = node.name;
                if (name == "Skn_Tail_00" && parent.name == "Bip001 Spine1")
                {
                    // The Ellen FBX flattens weighted tail joints under Spine1. Rebuild only
                    // the contiguous chain, preserving world bind matrices and renderer indices.
                    var tip = node;
                    for (int i = 1; ; i++)
                    {
                        var next = parent.Find("Skn_Tail_" + i.ToString("D2"));
                        if (!next) break;
                        next.SetParent(tip, true);
                        tip = next;
                    }
                    if (tip != node) Add(node, tip);
                }
                else if (parent.name == "Bip001 Head" && name.StartsWith("Ctr_",StringComparison.Ordinal) &&
                         name.Contains("_Hair") && name.EndsWith("_01",StringComparison.Ordinal) ||
                         parent.name == "Head" && name.StartsWith("Hair_back_01_",StringComparison.Ordinal) ||
                         name == "EX_Left_BS_hair_01" || name == "EX_Right_BS_hair_01")
                    Add(node);
            }
        }

        void Add(Transform root, Transform tip = null)
        {
            var spring = root.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root;
            spring.ExternalClock = true;
            spring.m_UpdateMode = DynamicBone.UpdateMode.Normal;
            spring.m_Damping = .3f;
            if (tip)
            {
                tail = spring;
                // Ctr_Tail_07 and _08 are opposing fins, not independent chain segments.
                spring.m_Exclusions = new List<Transform>();
                foreach (Transform fin in tip) spring.m_Exclusions.Add(fin);
                spring.m_Elasticity = .2f;
                spring.m_Inert = .5f;
            }
            spring.SetupParticles();
            if (tip) tailTurns = new Quaternion[spring.Particles.Count-1];
            springs.Add(spring);
        }

        void ApplyTail(float delta, bool reset)
        {
            var nodes = tail.Particles;
            float length = nodes[nodes.Count-1].m_BoneLength;
            // Rebase on a formation teleport. A stationary pause must preserve the bent pose.
            if (reset || length <= 0 || Vector3.Distance(tail.m_Root.position, nodes[0].m_Position) > length)
            {
                tail.ResetParticlesPosition();
                for (int i=0; i<tailTurns.Length; i++) tailTurns[i] = Quaternion.identity;
                return;
            }
            if (delta > 0) tail.SimulateExternalUpdate(delta, deferPose: true);
            float blend = 1f - Mathf.Exp(-delta / Mathf.Max(.001f,TailResponseSeconds));
            for (int i=0; i<tailTurns.Length; i++)
            {
                var parent = nodes[i].Transform;
                var child = nodes[i+1];
                if (delta > 0)
                {
                    var aim = parent.InverseTransformDirection(child.m_Position-parent.position);
                    var swing = Quaternion.FromToRotation(child.RestLocalPosition,aim);
                    float share = (child.m_BoneLength-nodes[i].m_BoneLength)/length;
                    var target = Quaternion.RotateTowards(Quaternion.identity,swing,TailBendDegrees*share);
                    tailTurns[i] = Quaternion.Slerp(tailTurns[i],target,blend);
                }
                parent.localRotation = nodes[i].RestLocalRotation * tailTurns[i];
                // Use FK for length and translate both Verlet samples, so the constraint adds no kick.
                var position = child.Transform.position;
                child.m_PrevPosition += position-child.m_Position;
                child.m_Position = position;
            }
        }

        internal void Apply(Director director, bool rebind)
            => Step(director.PresentationTick, director._liveCurrentTime, director.NativePlaybackPaused, rebind);

        internal void Step(int tick, float time, bool paused, bool rebind)
        {
            if (springs.Count == 0 || !rebind && lastTick == tick) return;
            float delta = time - lastTime;
            bool reset = rebind || lastTick < 0 || delta < 0 || paused && delta != 0;
            foreach (var spring in springs)
            {
                spring.PrepareExternalUpdate();
                if (spring == tail) ApplyTail(delta,reset);
                else if (reset) spring.ResetParticlesPosition();
                else spring.SimulateExternalUpdate(delta);
            }
            lastTime = time;
            lastTick = tick;
        }
    }
}
