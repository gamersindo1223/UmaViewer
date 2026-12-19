using System;
using UnityEngine;

internal static class StarRailLive
{
    // The Herta's separate Weapon skin uses only Weapon*_JNT combat tracks under Root_M.
    // Native Live has no such tracks. Never hide a mixed body skin or change the template.
    internal static void HideCombatGear(Renderer[] parts)
    {
        foreach (var part in parts)
        {
            if (part is not SkinnedMeshRenderer skin || skin.name != "Weapon" || !skin.sharedMesh) continue;
            var weights = skin.sharedMesh.GetAllBoneWeights();
            var gear = Array.ConvertAll(skin.bones, b => b && (b.name.StartsWith("Weapon", StringComparison.Ordinal) ||
                b.name.StartsWith("warhammer", StringComparison.Ordinal)));
            bool combat = weights.Length != 0;
            foreach (var weight in weights)
            {
                int i = weight.boneIndex;
                if ((uint)i < gear.Length && gear[i]) continue;
                combat = false;
                break;
            }
            if (combat) skin.enabled = false;
        }
    }
}
