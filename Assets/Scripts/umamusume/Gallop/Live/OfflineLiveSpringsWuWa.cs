using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // WuWa skeleton.json: Hair and Piao can fork into each other. Numbering is not contiguous.
        static readonly Regex WuWaHair = Names("Bone_(Hair|Piao)[0-9]+(_[LMR])?");
        static readonly Regex WuWaCloth = Names("Bone_(Skirt|Piao)[0-9]+(_[LMR])?");
        static readonly Regex WuWaTrim = Names("Bone_Piao[0-9]+(_[LMR])?");

        static Regex WuWa(string anchor) => anchor switch
        {
            "Bip001Head" => WuWaHair,
            "Bip001Spine" or "Bip001Spine1" or "Bip001Spine2" => WuWaCloth,
            "Bip001Neck" or "Bip001LClavicle" or "Bip001RClavicle" or "Bip001LThigh" or "Bip001RThigh" or
            "Bip001LUpArmTwist" or "Bip001RUpArmTwist" or "Bone_Chest001_L" or "Bone_Chest001_R" or
            "Bone_Foot_L" or "Bone_Foot_R" => WuWaTrim,
            _ => null
        };

        // Some variants retain whole unused strands. GmdlLoader assigns the complete skeleton to
        // every skin, so presence in skin.bones alone doesn't imply any vertex follows a branch.
        static HashSet<Transform> WuWaWeightedBranches(Transform model)
        {
            var result = new HashSet<Transform>();
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var bones = skin.bones;
                var used = new bool[bones.Length];
                foreach (var weight in skin.sharedMesh.GetAllBoneWeights())
                    if (weight.weight > 0 && (uint)weight.boneIndex < bones.Length) used[weight.boneIndex] = true;
                for (int i = 0; i < bones.Length; i++)
                {
                    if (!used[i]) continue;
                    var bone = bones[i];
                    while (bone && bone != model && result.Add(bone)) bone = bone.parent;
                }
            }
            return result;
        }
    }
}
