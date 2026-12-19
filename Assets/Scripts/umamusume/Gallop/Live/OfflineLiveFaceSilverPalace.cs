using UnityEngine;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveFace
    {
        static OfflineLiveFace BindSilverPalace(SkinnedMeshRenderer skin)
        {
            var m = skin.sharedMesh;
            int vowelA = m.GetBlendShapeIndex("output_mouth_A");
            if (vowelA < 0) return null;
            // Silver Palace GMDL has independent eyelids and named vowel outputs, not numbered poses.
            var face = new OfflineLiveFace(skin)
            {
                left = m.GetBlendShapeIndex("Eye_Close01_L"), right = m.GetBlendShapeIndex("Eye_Close01_R"),
                angry = m.GetBlendShapeIndex("Eye_Angry01_L"), angryRight = m.GetBlendShapeIndex("Eye_Angry01_R"),
                smile = m.GetBlendShapeIndex("Mouth_Smily01_L"), smileRight = m.GetBlendShapeIndex("Mouth_Smily01_R"),
                a = vowelA, i = m.GetBlendShapeIndex("output_mouth_I"), u = m.GetBlendShapeIndex("output_mouth_U"),
                e = m.GetBlendShapeIndex("output_mouth_E"), o = m.GetBlendShapeIndex("output_mouth_O")
            };
            return face.HasVowels ? face : null;
        }
    }
}
