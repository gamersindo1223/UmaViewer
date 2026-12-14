using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // The supplied Ellen FBX uses paired close and separate wink shapes. Bind by shape, not role.
    internal sealed class OfflineLiveFace
    {
        readonly SkinnedMeshRenderer skin;
        readonly Mesh mesh;
        readonly int close, left, right, half, angry, sad, browAngry, browSad, smile, a, i, u, e, o;

        internal static OfflineLiveFace Bind(Renderer[] parts)
        {
            foreach (var part in parts)
                if (part is SkinnedMeshRenderer s && s.sharedMesh && s.sharedMesh.GetBlendShapeIndex("Fac_Eye_Close") >= 0)
                    return new OfflineLiveFace(s);
            return null;
        }

        OfflineLiveFace(SkinnedMeshRenderer renderer)
        {
            skin = renderer;
            mesh = skin.sharedMesh;
            close = mesh.GetBlendShapeIndex("Fac_Eye_Close");
            left = mesh.GetBlendShapeIndex("Fac_Eye_L_Wink");
            right = mesh.GetBlendShapeIndex("Fac_Eye_R_Wink");
            half = mesh.GetBlendShapeIndex("Fac_Eye_HalfClose");
            angry = mesh.GetBlendShapeIndex("Fac_Eye_Angry");
            sad = mesh.GetBlendShapeIndex("Fac_Eye_Sad");
            browAngry = mesh.GetBlendShapeIndex("Fac_Ebr_Angry");
            browSad = mesh.GetBlendShapeIndex("Fac_Ebr_Sad");
            smile = mesh.GetBlendShapeIndex("Fac_Mth_Smile");
            a = mesh.GetBlendShapeIndex("Fac_Mth_AaTalk");
            i = mesh.GetBlendShapeIndex("Fac_Mth_Ii");
            u = mesh.GetBlendShapeIndex("Fac_Mth_Uu");
            e = mesh.GetBlendShapeIndex("Fac_Mth_Ee");
            o = mesh.GetBlendShapeIndex("Fac_Mth_Oo");
        }

        internal void Apply(UmaContainerCharacter actor)
        {
            if (!skin || skin.sharedMesh != mesh) throw new System.InvalidOperationException("Offline face lost its mesh.");
            var face = actor.FaceDrivenKeyTarget;
            float l = 0, r = 0, partialClose = 0, eyeAngry = 0, eyeSad = 0, browsA = 0, browsS = 0;
            float aa = 0, ii = 0, uu = 0, ee = 0, oo = 0, grin = 0;
            if (face)
            {
                foreach (var morph in face.EyeMorphs)
                {
                    float w = morph.presentedWeight;
                    switch ((FacialEyeId)morph.index)
                    {
                        case FacialEyeId.CloseA: case FacialEyeId.WaraiA: case FacialEyeId.WaraiD: case FacialEyeId.KusyoA:
                            if (morph.direction) l += w; else r += w;
                            break;
                        case FacialEyeId.HalfA: case FacialEyeId.HalfB: case FacialEyeId.HalfC:
                            partialClose = Mathf.Max(partialClose,w); break;
                        case FacialEyeId.IkariA: eyeAngry = Mathf.Max(eyeAngry,w); break;
                        case FacialEyeId.KanasiA: eyeSad = Mathf.Max(eyeSad,w); break;
                    }
                }
                foreach (var morph in face.EyeBrowMorphs)
                {
                    if (morph.index == (int)FacialEyebrowId.IkariA) browsA = Mathf.Max(browsA,morph.presentedWeight);
                    if (morph.index == (int)FacialEyebrowId.KanasiA) browsS = Mathf.Max(browsS,morph.presentedWeight);
                }
                foreach (var morph in face.MouthMorphs)
                {
                    float w = morph.presentedWeight;
                    switch ((FacialMouthId)morph.index)
                    {
                        case FacialMouthId.TalkA_A_S: case FacialMouthId.TalkA_A_L:
                        case FacialMouthId.TalkB_A_S: case FacialMouthId.TalkB_A_L: aa += w; break;
                        case FacialMouthId.TalkA_I_S: case FacialMouthId.TalkA_I_L: case FacialMouthId.TalkC_I:
                        case FacialMouthId.TalkB_I_S: case FacialMouthId.TalkB_I_L: ii += w; break;
                        case FacialMouthId.TalkA_U_S: case FacialMouthId.TalkA_U_L: uu += w; break;
                        case FacialMouthId.TalkA_E_S: case FacialMouthId.TalkA_E_L:
                        case FacialMouthId.TalkB_E_S: case FacialMouthId.TalkB_E_L: ee += w; break;
                        case FacialMouthId.TalkA_O_S: case FacialMouthId.TalkA_O_L: oo += w; break;
                        case FacialMouthId.WaraiA: case FacialMouthId.WaraiB: case FacialMouthId.WaraiC:
                        case FacialMouthId.WaraiD: case FacialMouthId.WaraiE: grin += w; break;
                    }
                }
            }
            l = Mathf.Clamp01(l); r = Mathf.Clamp01(r);
            float both = Mathf.Min(l,r);
            Set(close,both); Set(left,l-both); Set(right,r-both);
            Set(half,Mathf.Min(partialClose,1-Mathf.Max(l,r)));
            Set(angry,eyeAngry); Set(sad,eyeSad); Set(browAngry,browsA); Set(browSad,browsS);
            Set(a,aa); Set(i,ii); Set(u,uu); Set(e,ee); Set(o,oo); Set(smile,grin);
        }

        void Set(int index, float value)
        {
            if (index >= 0) skin.SetBlendShapeWeight(index, Mathf.Clamp01(value) * mesh.GetBlendShapeFrameWeight(index,0));
        }
    }
}
