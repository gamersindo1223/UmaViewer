using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using LibMMD.Model;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // Genshin splits face morphs across Face (mouth), Face_Eye (eyes), and Brow (eyebrows).
    internal sealed class GenshinFace
    {
        internal readonly SkinnedMeshRenderer MouthSkin;
        readonly Mesh mouthMesh, eyeMesh, browMesh;
        readonly SkinnedMeshRenderer eyeSkin, browSkin;
        readonly int mouthA, mouthLargeA, mouthI, mouthU, mouthSmile;
        readonly int winkBL, winkBR, winkAL, winkAR, eyeHalf, eyeAngry, eyeSad;
        readonly int browAngryL, browAngryR, browSadL, browSadR, browSmileL, browSmileR;
        readonly Transform head;
        readonly Quaternion headBind;
        readonly MaterialPropertyBlock light;
        readonly SkinnedMeshRenderer[] litFaces;

        internal static GenshinFace TryBind(Renderer[] parts)
        {
            SkinnedMeshRenderer mouth = null, eye = null, brow = null;
            foreach (var part in parts)
            {
                if (part is not SkinnedMeshRenderer s || !s.sharedMesh || s.sharedMesh.blendShapeCount == 0) continue;
                var m = s.sharedMesh;
                if (!mouth && (m.GetBlendShapeIndex("Mouth_A01") >= 0 || m.GetBlendShapeIndex("Mouth_Smile02") >= 0)) mouth = s;
                if (!eye && (m.GetBlendShapeIndex("Eye_WinkB_L") >= 0 || m.GetBlendShapeIndex("Eye_WinkA_L") >= 0)) eye = s;
                if (!brow && (m.GetBlendShapeIndex("Brow_Angry_L") >= 0 || m.GetBlendShapeIndex("Brow_Trouble_L") >= 0)) brow = s;
            }
            return mouth && eye ? new GenshinFace(mouth, eye, brow) : null;
        }

        GenshinFace(SkinnedMeshRenderer mouth, SkinnedMeshRenderer eye, SkinnedMeshRenderer brow)
        {
            MouthSkin = mouth;
            mouthMesh = mouth.sharedMesh;
            eyeSkin = eye;
            eyeMesh = eye.sharedMesh;
            browSkin = brow;
            browMesh = brow ? brow.sharedMesh : null;

            mouthA = mouthMesh.GetBlendShapeIndex("Mouth_A01");
            mouthLargeA = mouthMesh.GetBlendShapeIndex("Mouth_Smile02");
            mouthI = mouthMesh.GetBlendShapeIndex("Mouth_Angry02");
            mouthU = mouthMesh.GetBlendShapeIndex("Mouth_Open01");
            mouthSmile = mouthMesh.GetBlendShapeIndex("Mouth_Smile01");

            winkBL = eyeMesh.GetBlendShapeIndex("Eye_WinkB_L");
            winkBR = eyeMesh.GetBlendShapeIndex("Eye_WinkB_R");
            winkAL = eyeMesh.GetBlendShapeIndex("Eye_WinkA_L");
            winkAR = eyeMesh.GetBlendShapeIndex("Eye_WinkA_R");
            eyeHalf = eyeMesh.GetBlendShapeIndex("Eye_Jito");
            eyeAngry = eyeMesh.GetBlendShapeIndex("Eye_Hostility");
            eyeSad = eyeMesh.GetBlendShapeIndex("Eye_Wail");

            if (browMesh)
            {
                browAngryL = browMesh.GetBlendShapeIndex("Brow_Angry_L");
                browAngryR = browMesh.GetBlendShapeIndex("Brow_Angry_R");
                browSadL = browMesh.GetBlendShapeIndex("Brow_Trouble_L");
                browSadR = browMesh.GetBlendShapeIndex("Brow_Trouble_R");
                browSmileL = browMesh.GetBlendShapeIndex("Brow_Smily_L");
                browSmileR = browMesh.GetBlendShapeIndex("Brow_Smily_R");
            }
            else
            {
                browAngryL = browAngryR = browSadL = browSadR = browSmileL = browSmileR = -1;
            }

            var faces = new List<SkinnedMeshRenderer>();
            foreach (var r in new[] { mouth, eye, brow })
                if (r && r.sharedMaterial && r.sharedMaterial.shader.name == "UmaViewer/Offline/Genshin")
                    faces.Add(r);
            if (faces.Count > 0 && mouth.bones != null)
            {
                foreach (var bone in mouth.bones)
                    if (bone && bone.name == "Bip001 Head") { head = bone; break; }
                if (head)
                {
                    headBind = Quaternion.Inverse(head.rotation);
                    light = new MaterialPropertyBlock();
                    litFaces = faces.ToArray();
                }
            }
        }

        internal void Apply(UmaContainerCharacter actor)
        {
            if (!MouthSkin || MouthSkin.sharedMesh != mouthMesh || !eyeSkin || eyeSkin.sharedMesh != eyeMesh)
                throw new InvalidOperationException("Offline Genshin face lost its mesh.");
            var face = actor.FaceDrivenKeyTarget;
            float closeL = 0, closeR = 0, smileEyeL = 0, smileEyeR = 0, partial = 0, angry = 0, sad = 0;
            float browA = 0, browS = 0;
            float aa = 0, aaLarge = 0, ii = 0, uu = 0, ee = 0, oo = 0, grin = 0;
            if (face)
            {
                foreach (var morph in face.EyeMorphs)
                {
                    float w = morph.presentedWeight;
                    switch ((FacialEyeId)morph.index)
                    {
                        case FacialEyeId.CloseA:
                            if (morph.direction) closeL += w; else closeR += w;
                            break;
                        case FacialEyeId.WaraiA: case FacialEyeId.WaraiD: case FacialEyeId.KusyoA:
                            if (morph.direction) smileEyeL += w; else smileEyeR += w;
                            break;
                        case FacialEyeId.HalfA: case FacialEyeId.HalfB: case FacialEyeId.HalfC:
                            partial = Mathf.Max(partial, w); break;
                        case FacialEyeId.IkariA: angry = Mathf.Max(angry, w); break;
                        case FacialEyeId.KanasiA: sad = Mathf.Max(sad, w); break;
                    }
                }
                foreach (var morph in face.EyeBrowMorphs)
                {
                    if (morph.index == (int)FacialEyebrowId.IkariA) browA = Mathf.Max(browA, morph.presentedWeight);
                    if (morph.index == (int)FacialEyebrowId.KanasiA) browS = Mathf.Max(browS, morph.presentedWeight);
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
                        case FacialMouthId.WaraiD: case FacialMouthId.WaraiE: grin += w; break;
                    }
                }
            }

            float open = Mathf.Clamp01(aa + aaLarge + ii + uu + ee + oo);
            Set(MouthSkin, mouthMesh, mouthA, aa + oo * 0.85f + uu * 0.45f);
            Set(MouthSkin, mouthMesh, mouthLargeA, aaLarge + ee * 0.65f);
            Set(MouthSkin, mouthMesh, mouthI, ii * 0.7f);
            Set(MouthSkin, mouthMesh, mouthU, uu);
            Set(MouthSkin, mouthMesh, mouthSmile, grin * (1f - open));

            float closedMax = Mathf.Clamp01(Mathf.Max(Mathf.Max(closeL, closeR), Mathf.Max(smileEyeL, smileEyeR)));
            Set(eyeSkin, eyeMesh, winkBL, closeL);
            Set(eyeSkin, eyeMesh, winkBR, closeR);
            Set(eyeSkin, eyeMesh, winkAL, smileEyeL * (1f - Mathf.Clamp01(closeL)));
            Set(eyeSkin, eyeMesh, winkAR, smileEyeR * (1f - Mathf.Clamp01(closeR)));
            Set(eyeSkin, eyeMesh, eyeHalf, Mathf.Min(partial, 1f - closedMax));
            Set(eyeSkin, eyeMesh, eyeAngry, angry);
            Set(eyeSkin, eyeMesh, eyeSad, sad);

            if (browSkin && browMesh)
            {
                Set(browSkin, browMesh, browAngryL, browA);
                Set(browSkin, browMesh, browAngryR, browA);
                Set(browSkin, browMesh, browSadL, browS);
                Set(browSkin, browMesh, browSadR, browS);
                float browHappy = Mathf.Clamp01(grin) * (1f - Mathf.Clamp01(Mathf.Max(browA, browS))) * 0.5f;
                Set(browSkin, browMesh, browSmileL, browHappy);
                Set(browSkin, browMesh, browSmileR, browHappy);
            }

            if (light != null && head)
            {
                MouthSkin.GetPropertyBlock(light);
                Vector3 direction = light.GetVector("_OriginalDirectionalLightDir");
                var rotation = head.rotation * headBind;
                var forward = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);
                var horizontal = Vector3.ProjectOnPlane(direction, Vector3.up);
                float angle = Vector3.SignedAngle(forward, horizontal, Vector3.up);
                var faceLight = new Vector4(-Mathf.Sign(angle), Mathf.Abs(angle) / 180f, 1f, 0f);
                foreach (var target in litFaces)
                {
                    if (!target) continue;
                    target.GetPropertyBlock(light);
                    light.SetVector("_FaceLight", faceLight);
                    target.SetPropertyBlock(light);
                }
            }
        }

        static void Set(SkinnedMeshRenderer renderer, Mesh mesh, int index, float value)
        {
            if (index >= 0) renderer.SetBlendShapeWeight(index, Mathf.Clamp01(value) * mesh.GetBlendShapeFrameWeight(index, 0));
        }
    }

    internal sealed partial class OfflineLiveFace
    {
        static OfflineLiveFace BindMmd(SkinnedMeshRenderer renderer)
        {
            int Shape(string name) => renderer.sharedMesh.GetBlendShapeIndex(name);
            if (Shape("\u307e\u3070\u305f\u304d") < 0 && Shape("\u3042") < 0) return null;
            return new OfflineLiveFace(renderer)
            {
                close = Shape("\u307e\u3070\u305f\u304d"), left = Shape("\u30a6\u30a3\u30f3\u30af"), right = Shape("\u30a6\u30a3\u30f3\u30af\u53f3"),
                half = Shape("\u3058\u3068\u76ee"), browAngry = Shape("\u6012\u308a"), browSad = Shape("\u56f0\u308b"), smile = Shape("\u306b\u3084\u308a"),
                a = Shape("\u3042"), i = Shape("\u3044"), u = Shape("\u3046"), e = Shape("\u3048"), o = Shape("\u304a")
            };
        }
    }

    internal sealed partial class OfflineLiveSprings
    {
        // Clones share the mesh, not the transforms. Never attach a PMX physics component to a template.
        static readonly ConditionalWeakTable<Mesh, int[]> PmxChains = new();

        // Genshin Gen-1 (+Hair/+Skirt/+Hem/+Amice/+Sleeve/+Bowknot/+Ribbon/+Tail/+Ear/+Eardrop/+VisionPelvis/+LegBag/...)
        // and Gen-2 (Bone_Hair/Bone_Skirt/Bone_Cloak/Bone_Overcoat/Bone_Ribbon/Bone_Pendant/Bone_Hem/Bone_Chain/Bone_Bag/...).
        // Rigid twist, eye, tooth, breast, flycloak, and glass bones are excluded; weighted-branch filtering drops unskinned props.
        static readonly Regex GenshinGen1 = Names(@"\+(?!.*Twist)(?!(?:EyeBone|ToothBone|Flycloak|Breast|Glass|Weapon|Mount|Camera)\b)[A-Za-z][A-Za-z0-9 _]*");
        static readonly Regex GenshinGen2 = Names(@"Bone_(?!.*Twist)(?:Hair|Skirt|Cloak|Overcoat|Hem|Ribbon|Pendant|Chain|Bag|Badg|Armour|ArmLets|Sleeve|Bow|Scarf|Cape|Tail|Veil|Dress|Cloth|Belt|Tie|Tassel|Feather|Wing|Let)[A-Za-z0-9_]*");

        static bool IsGenshinAnchor(string anchor) => anchor switch
        {
            "Bip001" or "Bip001 Pelvis" or "Bip001 Spine" or "Bip001 Spine1" or "Bip001 Spine2" or
            "Bip001 Neck" or "Bip001 Head" or "Bip001 L Clavicle" or "Bip001 R Clavicle" or
            "Bip001 L UpperArm" or "Bip001 R UpperArm" or "Bip001 L Forearm" or "Bip001 R Forearm" or
            "Bip001 L Hand" or "Bip001 R Hand" or "Bip001 L Thigh" or "Bip001 R Thigh" or
            "Bip001 L Calf" or "Bip001 R Calf" or "Bip001 L Foot" or "Bip001 R Foot" => true,
            _ when (anchor.StartsWith("+", StringComparison.Ordinal) || anchor.StartsWith("Bone_", StringComparison.Ordinal)) &&
                   anchor.IndexOf("Twist", StringComparison.Ordinal) >= 0 => true,
            _ => false
        };

        static Regex Genshin(string anchor, string name)
        {
            if (!IsGenshinAnchor(anchor)) return null;
            if (name.Length > 1 && name[0] == '+' && GenshinGen1.IsMatch(name)) return GenshinGen1;
            if (name.StartsWith("Bone_", StringComparison.Ordinal) && GenshinGen2.IsMatch(name)) return GenshinGen2;
            return null;
        }

        internal static void RegisterPmx(Mesh mesh, RawMMDModel raw)
        {
            var ids = raw.Rigidbodies.Where(b => b.Type is MMDRigidBody.RigidBodyType.RigidTypePhysics or
                MMDRigidBody.RigidBodyType.RigidTypePhysicsStrict).Select(b => b.AssociatedBoneIndex)
                .Where(i => (uint)i < raw.Bones.Length).Distinct().ToArray();
            PmxChains.Add(mesh, ids);
        }

        bool BindPmx(Transform model)
        {
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (!skin || !skin.sharedMesh || !PmxChains.TryGetValue(skin.sharedMesh, out var ids)) return false;
            var bones = skin.bones;
            var dynamic = new HashSet<Transform>(ids.Select(i => bones[i]));
            foreach (var node in dynamic)
            {
                if (dynamic.Contains(node.parent) || node.childCount == 0) continue;
                var excluded = new List<Transform>();
                if (Collect(node, null, dynamic, excluded)) Add(node, excluded);
            }
            return true;
        }
    }
}
