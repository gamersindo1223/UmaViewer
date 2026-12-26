using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Gallop.Live
{
    // Only the private runtime clone receives physics. Never run imported scripts or touch prefab assets.
    internal sealed partial class OfflineLiveSprings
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

        static Regex Names(string pattern) => new Regex(@"\A(?:" + pattern + @")\z", RegexOptions.CultureInvariant);

        internal OfflineLiveSprings(Transform model)
        {
            if (BindPmx(model)) return;
            HashSet<Transform> weighted = null;
            foreach (var node in model.GetComponentsInChildren<Transform>(true))
            {
                if (node == model) continue;
                string name = node.name;
                string anchor = node.parent.name;
                if (BindZzzTail(node, anchor, name) || node.childCount == 0) continue;

                var wuwa = WuWa(anchor);
                var silver = SilverPalace(anchor);
                var genshin = Genshin(anchor, name);
                var chain = wuwa ?? silver ?? genshin ?? StarRail(anchor) ?? Zzz(anchor) ?? Cgss(anchor, name) ?? Sekai(name);
                if (chain == null || !chain.IsMatch(name)) continue;
                var active = (wuwa == null && genshin == null) ? null : (weighted ??= WuWaWeightedBranches(model));
                if (active != null && !active.Contains(node)) continue;

                var excluded = new List<Transform>();
                if (!Collect(node, chain, active, excluded)) continue;
                var spring = Add(node, excluded);
                if (silver != null) SilverPalaceEnds(spring);
            }
        }

        // DynamicBone walks the entire subtree, not just the selected root. Stop at foreign branches.
        static bool Collect(Transform node, Regex chain, HashSet<Transform> active, List<Transform> excluded)
        {
            bool found = false;
            foreach (Transform child in node)
            {
                if (chain != null && !chain.IsMatch(child.name) || child.localPosition == Vector3.zero ||
                    active != null && !active.Contains(child))
                {
                    excluded.Add(child);
                    continue;
                }
                found = true;
                Collect(child, chain, active, excluded);
            }
            return found;
        }

        DynamicBone Add(Transform root, List<Transform> excluded, bool isTail = false)
        {
            var spring = root.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root;
            spring.m_Exclusions = excluded;
            spring.ExternalClock = true;
            spring.m_UpdateMode = DynamicBone.UpdateMode.Normal;
            // GMDL v1 supplies bind transforms, not solver coefficients. Keep the viewer's existing tuning.
            spring.m_Damping = .3f;
            if (isTail)
            {
                tail = spring;
                spring.m_Elasticity = .2f;
                spring.m_Inert = .5f;
            }
            spring.SetupParticles();
            if (isTail) tailTurns = new Quaternion[spring.Particles.Count-1];
            springs.Add(spring);
            return spring;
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
