using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    public sealed partial class OfflineAvatarPose
    {
        // Combat rigs can park an independent branch near the floor under the pelvis.
        // Compare anchors, not mesh bounds: long skirts and tails also reach the floor.
        internal static void HideParkedGear(Transform root, OfflineSlot profile, Renderer[] parts)
        {
            if (parts.Length < 2) return;
            var mapped = InspectTarget(root, profile).bones;
            var hip = mapped["Hip"];
            var left = mapped["Knee_L"].position - hip.position;
            var right = mapped["Knee_R"].position - hip.position;
            var down = (left + right).normalized;
            float knee = Mathf.Max(Vector3.Dot(left, down), Vector3.Dot(right, down));
            if (!(knee > 0)) return;

            var parked = new HashSet<Transform>();
            foreach (Transform branch in hip)
            {
                if (!(Vector3.Dot(branch.position - hip.position, down) > knee)) continue;
                bool driven = false;
                foreach (var joint in mapped.Values)
                    if (joint.IsChildOf(branch)) { driven = true; break; }
                if (!driven) parked.Add(branch);
            }
            if (parked.Count == 0) return;

            // GMDL lists the whole skeleton on every renderer. Only actual influences count.
            // Preserve shared branches if even one vertex also depends on a body joint.
            var candidates = new List<(SkinnedMeshRenderer skin, HashSet<Transform> roots)>();
            var shared = new HashSet<Transform>();
            bool body = false;
            foreach (var part in parts)
            {
                if (part is not SkinnedMeshRenderer skin || !skin.sharedMesh || !skin.sharedMesh.isReadable) continue;
                var weights = skin.sharedMesh.GetAllBoneWeights();
                if (weights.Length == 0) continue;
                var bones = skin.bones;
                var seen = new bool[bones.Length];
                var roots = new HashSet<Transform>();
                bool mixed = false;
                foreach (var weight in weights)
                {
                    int index = weight.boneIndex;
                    if ((uint)index >= bones.Length) return;
                    if (seen[index]) continue;
                    seen[index] = true;
                    var node = bones[index];
                    while (node && node != hip && node.parent != hip) node = node.parent;
                    if (node && parked.Contains(node)) roots.Add(node);
                    else mixed = true;
                }
                if (mixed)
                {
                    shared.UnionWith(roots);
                    body |= skin.enabled && !skin.forceRenderingOff && skin.gameObject.activeSelf;
                }
                else if (roots.Count != 0) candidates.Add((skin, roots));
            }
            // ponytail: only isolated skinned parts; ambiguous layouts need authored roles.
            if (!body) return;
            foreach (var item in candidates)
                if (!item.roots.Overlaps(shared)) item.skin.enabled = false;
        }
    }
}
