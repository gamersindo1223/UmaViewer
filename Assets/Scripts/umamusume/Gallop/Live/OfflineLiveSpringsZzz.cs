using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // ZZZ skeleton.json has several rig generations. Keep the original Ctr_ hair trees intact;
        // PT_* and *_Root placement nodes are anchors only, never particles.
        static readonly Regex ZzzHair = Names("((Ctr|Skn)_[A-Z]+(_[A-Z])?_Hair[A-Z]*(_[A-Z]+)?|Ext_Hair_[A-Z]_[A-Z]+|Hair|Ctr_Accessories)_([0-9]+|New)");
        static readonly Regex ZzzSkirt = Names("((Ctr|Skn)_[A-Z](_[A-Z])?_(Skirt|Uniform|Belt)[A-Z]?(_[A-Z])?|Skn_Ornaments|Ext_SKIRT_[A-Z])_[0-9]+");
        static readonly Regex ZzzJacket = Names("(Ctr_[LMR]_Jac[A-Z]?|(Ext_Majia|Bn_MaJia)[A-Z]|Ctr_Tie|Skn_Badge|Skn_[LR]_Chest_Tape)_[0-9]+");
        static readonly Regex ZzzSleeve = Names("(Skn|Ctr)_[LR]_Sleeve[A-Z]?(_[A-Z])?_[0-9]+");
        static readonly Regex ZzzBow = Names("(Ctr_[LR]_Bowknot[A-Z]?|Skn_[LR]_(Foot|Leg)_Bow)_[0-9]+");
        static readonly Regex ZzzChain = Names("Tielian[A-Z]_[0-9]+");

        static Regex Zzz(string anchor) => anchor switch
        {
            "Bip001 Head" or "Ctr_F_Hair_Root" or "Ctr_L_HairBF_Root" or "Ctr_R_HairBF_Root" => ZzzHair,
            "Bip001 Pelvis" or "Bip001 Spine" or "Bip001 Spine1" => ZzzSkirt,
            "Bip001 Spine2" => ZzzJacket,
            "Bip001 L UpperArm" or "Bip001 R UpperArm" or "Bip001 L Forearm" or "Bip001 R Forearm" or
            "Skn_L_Sleeve_S" or "Skn_R_Sleeve_S" => ZzzSleeve,
            "Bip001 L Foot" or "Bip001 R Foot" or "Skn_L_ForeArm_Twist03" or "Skn_R_ForeArm_Twist03" or
            "Skn_L_Thigh_Twist02" or "Skn_R_Thigh_Twist02" => ZzzBow,
            "YaoDai_02" => ZzzChain,
            _ when anchor.StartsWith("PT_SKIRT_", System.StringComparison.Ordinal) => ZzzSkirt,
            _ when anchor.StartsWith("PT_Majia", System.StringComparison.Ordinal) => ZzzJacket,
            _ => null
        };

        bool BindZzzTail(Transform root, string anchor, string name)
        {
            bool flat = anchor == "Bip001 Spine1" && name == "Skn_Tail_00";
            if (!flat && !(anchor == "Bip001 Spine2" && name == "Ctr_Tail_01")) return false;
            if (tail) return true;

            // Ellen's Skn joints are siblings; Ctr tails already have a hierarchy. ApplyTail requires
            // one contiguous path. Leave fins and other side branches rigid at their authored parent.
            var excluded = new List<Transform>();
            var tip = root;
            for (int i = flat ? 1 : 2; ; i++)
            {
                string segment = (flat ? "Skn_Tail_" : "Ctr_Tail_") + i.ToString("D2");
                var next = tip.Find(segment);
                if (!next && flat)
                {
                    next = root.parent.Find(segment);
                    if (next) next.SetParent(tip, true);
                }
                foreach (Transform child in tip)
                    if (child != next) excluded.Add(child);
                if (!next) break;
                tip = next;
            }
            if (tip != root) Add(root, excluded, isTail: true);
            return true;
        }
    }
}
