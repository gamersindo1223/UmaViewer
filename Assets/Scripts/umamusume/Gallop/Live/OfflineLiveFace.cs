using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // Bind by shape, not role. The Sekai 2.1 FBX keeps the face and five submeshes unified.
    internal sealed partial class OfflineLiveFace
    {
        readonly SkinnedMeshRenderer skin;
        readonly Mesh mesh;
        int close = -1, left = -1, right = -1, half = -1, angry = -1, angryRight = -1, sad = -1;
        int browAngry = -1, browSad = -1, smile = -1, smileRight = -1;
        int a = -1, largeA = -1, i = -1, u = -1, e = -1, o = -1;
        bool HasVowels => a >= 0 && i >= 0 && u >= 0 && e >= 0 && o >= 0;
        readonly StarRailMouth starRail;
        readonly GenshinFace genshin;

        readonly Transform head;
        readonly Quaternion headBind;
        readonly MaterialPropertyBlock light;

        internal static OfflineLiveFace Bind(Renderer[] parts)
        {
            var gi = GenshinFace.TryBind(parts);
            if (gi != null) return new OfflineLiveFace(gi);
            foreach (var part in parts)
            {
                if (!(part is SkinnedMeshRenderer s) || !s.sharedMesh) continue;
                if (s.sharedMesh.blendShapeCount == 0)
                {
                    var mouth = StarRailMouth.TryBind(s);
                    if (mouth != null) return new OfflineLiveFace(s, mouth);
                    continue;
                }
                if (s.sharedMesh.GetBlendShapeIndex("Fac_Eye_Close") >= 0) return new OfflineLiveFace(s,false);
                if (SekaiShape(s.sharedMesh,"mouth_a") >= 0) return new OfflineLiveFace(s,true);
                var mapped = BindWuWa(s) ?? BindSilverPalace(s) ?? BindMmd(s);
                if (mapped != null) return mapped;
            }
            return null;
        }

        static int SekaiShape(Mesh mesh, string name)
        {
            for (int n=0;n<mesh.blendShapeCount;n++)
            {
                var shape=mesh.GetBlendShapeName(n);
                if (shape==name || shape.EndsWith("."+name,System.StringComparison.Ordinal)) return n;
            }
            return -1;
        }

        OfflineLiveFace(SkinnedMeshRenderer renderer, StarRailMouth mouth = null)
        {
            skin = renderer;
            mesh = skin.sharedMesh;
            starRail = mouth;
        }

        OfflineLiveFace(GenshinFace face)
        {
            skin = face.MouthSkin;
            mesh = skin.sharedMesh;
            genshin = face;
        }

        OfflineLiveFace(SkinnedMeshRenderer renderer, bool sekai) : this(renderer)
        {
            if (sekai)
            {
                close=SekaiShape(mesh,"eye_close"); left=SekaiShape(mesh,"eye_wink_L"); right=SekaiShape(mesh,"eye_wink_R");
                half=SekaiShape(mesh,"eye_jitome"); angry=SekaiShape(mesh,"eye_chikara_L"); sad=SekaiShape(mesh,"eye_sad");
                angryRight=SekaiShape(mesh,"eye_chikara_R");
                browAngry=SekaiShape(mesh,"eyeblow_ikari"); browSad=SekaiShape(mesh,"eyeblow_sad");
                smile=SekaiShape(mesh,"mouth_niko");
                a=SekaiShape(mesh,"mouth_a"); i=SekaiShape(mesh,"mouth_i"); u=SekaiShape(mesh,"mouth_u");
                e=SekaiShape(mesh,"mouth_e"); o=SekaiShape(mesh,"mouth_o");
                if (!HasVowels || close<0) throw new System.ArgumentException("Incomplete Sekai face channels");
                foreach (var bone in skin.bones) if (bone.name=="Head") { head=bone; break; }
                if (!head) throw new System.ArgumentException("Missing Sekai head");
                headBind=Quaternion.Inverse(head.rotation);
                light=new MaterialPropertyBlock();
                return;
            }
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
            // Some ZZZ GMDL faces pair Uu with UuOo instead of a separate Oo.
            if (o < 0) o = mesh.GetBlendShapeIndex("Fac_Mth_UuOo");
            if (skin.sharedMaterial && skin.sharedMaterial.shader.name == "UmaViewer/Offline/ZZZ")
            {
                foreach (var bone in skin.bones) if (bone.name == "Bip001 Head") { head = bone; break; }
                if (head)
                {
                    headBind = Quaternion.Inverse(head.rotation);
                    light = new MaterialPropertyBlock();
                }
            }
        }

        internal void Apply(UmaContainerCharacter actor)
        {
            if (genshin != null)
            {
                genshin.Apply(actor);
                return;
            }
            if (!skin || skin.sharedMesh != mesh) throw new System.InvalidOperationException("Offline face lost its mesh.");
            var face = actor.FaceDrivenKeyTarget;
            float l = 0, r = 0, partialClose = 0, eyeAngry = 0, eyeSad = 0, browsA = 0, browsS = 0;
            float aa = 0, aaLarge = 0, gap = 0, ii = 0, uu = 0, ee = 0, oo = 0, grin = 0;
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
                        case FacialMouthId.TalkA_A_S: case FacialMouthId.TalkB_A_S: aa += w; break;
                        case FacialMouthId.TalkA_A_L: case FacialMouthId.TalkB_A_L: aaLarge += w; break;
                        case FacialMouthId.TalkA_I_S: case FacialMouthId.TalkA_I_L: case FacialMouthId.TalkC_I:
                        case FacialMouthId.TalkB_I_S: case FacialMouthId.TalkB_I_L: ii += w; break;
                        case FacialMouthId.TalkA_U_S: case FacialMouthId.TalkA_U_L: uu += w; break;
                        case FacialMouthId.TalkA_E_S: case FacialMouthId.TalkA_E_L:
                        case FacialMouthId.TalkB_E_S: case FacialMouthId.TalkB_E_L: ee += w; break;
                        case FacialMouthId.TalkA_O_S: case FacialMouthId.TalkA_O_L: oo += w; break;
                        case FacialMouthId.WaraiA: case FacialMouthId.WaraiB: case FacialMouthId.WaraiC:
                        case FacialMouthId.WaraiD: case FacialMouthId.WaraiE: grin += w; continue;
                        default: continue;
                    }
                    if (starRail != null && w > 0) gap += w * starRail.Gap(actor, morph);
                }
            }
            if (starRail != null)
            {
                starRail.Apply(gap, ii + ee, uu + oo);
                return;
            }
            l = Mathf.Clamp01(l); r = Mathf.Clamp01(r);
            float both = close >= 0 ? Mathf.Min(l,r) : 0;
            Set(close,both); Set(left,l-both); Set(right,r-both);
            Set(half,Mathf.Min(partialClose,1-Mathf.Max(l,r)));
            Set(angry,eyeAngry); Set(angryRight,eyeAngry); Set(sad,eyeSad); Set(browAngry,browsA); Set(browSad,browsS);
            if (largeA < 0) aa += aaLarge;
            Set(a,aa); Set(largeA,aaLarge); Set(i,ii); Set(u,uu); Set(e,ee); Set(o,oo);
            Set(smile,grin); Set(smileRight,grin);
            if (light != null)
            {
                // Face SDF side and yaw from the retargeted head, not the camera or the wrist pose.
                skin.GetPropertyBlock(light);
                Vector3 direction = light.GetVector("_OriginalDirectionalLightDir");
                var rotation = head.rotation * headBind;
                var forward = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);
                var horizontal = Vector3.ProjectOnPlane(direction, Vector3.up);
                float angle = Vector3.SignedAngle(forward,horizontal,Vector3.up);
                light.SetVector("_FaceLight",new Vector4(-Mathf.Sign(angle),Mathf.Abs(angle)/180f,0,0));
                skin.SetPropertyBlock(light);
            }
        }

        void Set(int index, float value)
        {
            if (index >= 0) skin.SetBlendShapeWeight(index, Mathf.Clamp01(value) * mesh.GetBlendShapeFrameWeight(index,0));
        }
    }
}
