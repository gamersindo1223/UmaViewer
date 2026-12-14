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
                    if (tip != node) Add(node, true);
                }
                else if (parent.name == "Bip001 Head" && name.StartsWith("Ctr_",StringComparison.Ordinal) &&
                         name.Contains("_Hair") && name.EndsWith("_01",StringComparison.Ordinal) ||
                         parent.name == "Head" && name.StartsWith("Hair_back_01_",StringComparison.Ordinal) ||
                         name == "EX_Left_BS_hair_01" || name == "EX_Right_BS_hair_01")
                    Add(node, false);
            }
        }

        void Add(Transform root, bool tail)
        {
            var spring = root.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root;
            spring.ExternalClock = true;
            spring.m_UpdateMode = DynamicBone.UpdateMode.Normal;
            // Compatibility rig settings from CySpringDataContainer's tail and hair paths.
            // ponytail: no foreign collider definitions; retain DynamicBone defaults for missing data.
            spring.m_Damping = tail ? .05f : .3f;
            if (tail) { spring.m_Elasticity = .2f; spring.m_Inert = .5f; }
            spring.SetupParticles();
            springs.Add(spring);
        }

        internal void Apply(Director director, bool rebind)
        {
            if (springs.Count == 0) return;
            int tick = director.PresentationTick;
            if (!rebind && lastTick == tick) return;
            float delta = director._liveCurrentTime - lastTime;
            bool reset = rebind || lastTick < 0 || delta < 0 || director.NativePlaybackPaused && delta != 0;
            foreach (var spring in springs)
            {
                spring.PrepareExternalUpdate();
                if (reset) spring.ResetParticlesPosition();
                else spring.SimulateExternalUpdate(delta);
            }
            lastTime = director._liveCurrentTime;
            lastTick = tick;
        }
    }
}
