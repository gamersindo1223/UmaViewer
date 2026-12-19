using UnityEngine;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveFace
    {
        static OfflineLiveFace BindWuWa(SkinnedMeshRenderer skin)
        {
            var m = skin.sharedMesh;
            int close = m.GetBlendShapeIndex("E_Close");
            if (close < 0) return null;
            // WuWa GMDL: the Aa deltas span a larger vertical range than A on all three rigs.
            var face = new OfflineLiveFace(skin)
            {
                close = close, left = m.GetBlendShapeIndex("E_Close_L"), right = m.GetBlendShapeIndex("E_Close_R"),
                angry = m.GetBlendShapeIndex("E_Anger"), sad = m.GetBlendShapeIndex("E_Sad"),
                browAngry = m.GetBlendShapeIndex("B_Anger"), browSad = m.GetBlendShapeIndex("B_Sad"),
                smile = m.GetBlendShapeIndex("M_Smile_L"), smileRight = m.GetBlendShapeIndex("M_Smile_R"),
                a = m.GetBlendShapeIndex("A"), largeA = m.GetBlendShapeIndex("Aa"),
                i = m.GetBlendShapeIndex("I"), u = m.GetBlendShapeIndex("U"),
                e = m.GetBlendShapeIndex("E"), o = m.GetBlendShapeIndex("O")
            };
            return face.HasVowels ? face : null;
        }
    }
}
