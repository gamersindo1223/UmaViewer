using System;
using UnityEngine;
using ViewerVrm;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    public readonly struct UmaVrmFacePose
    {
        public readonly float A, I, U, E, O;
        public readonly float BlinkL, BlinkR;
        public readonly float Happy, Angry, Sad, Surprised;
        public readonly float Yaw, Pitch;

        public UmaVrmFacePose(float a, float i, float u, float e, float o,
            float blinkL, float blinkR,
            float happy, float angry, float sad, float surprised,
            float yaw, float pitch)
        {
            A = a; I = i; U = u; E = e; O = o;
            BlinkL = blinkL; BlinkR = blinkR;
            Happy = happy; Angry = angry; Sad = sad; Surprised = surprised;
            Yaw = yaw; Pitch = pitch;
        }
    }

    /// <summary>
    /// Reads UmaViewer's current applied facial state (all five vowels, moods, blink including
    /// NativeEyeBlink presentation, and eye track gaze) and drives a VRM 1.0 avatar.
    /// Does not advance springs or timeline clocks.
    /// </summary>
    public static class UmaVrmFace
    {
        const float SmallVowelScale = 0.7f;
        const float HalfBlinkScale = 0.45f;
        const float MaxYawDegrees = 30f;
        const float MaxPitchDegrees = 20f;

        public static UmaVrmFacePose Read(FaceDrivenKeyTarget target)
        {
            if (target == null) return default;

            float a = 0f, i = 0f, u = 0f, e = 0f, o = 0f;
            float mouthHappy = 0f, angry = 0f, sad = 0f, surprised = 0f;

            var mouths = target.MouthMorphs;
            if (mouths != null)
            {
                for (int k = 0; k < mouths.Count; k++)
                {
                    var morph = mouths[k];
                    if (morph == null) continue;
                    float w = Mathf.Clamp01(target.GetEffectiveMorphWeight(morph));
                    if (w <= 0f) continue;

                    switch ((FacialMouthId)morph.index)
                    {
                        case FacialMouthId.TalkA_A_S:
                        case FacialMouthId.TalkB_A_S:
                            a = Mathf.Max(a, w * SmallVowelScale); break;
                        case FacialMouthId.TalkA_A_L:
                        case FacialMouthId.TalkB_A_L:
                            a = Mathf.Max(a, w); break;

                        case FacialMouthId.TalkA_I_S:
                        case FacialMouthId.TalkB_I_S:
                            i = Mathf.Max(i, w * SmallVowelScale); break;
                        case FacialMouthId.TalkA_I_L:
                        case FacialMouthId.TalkB_I_L:
                        case FacialMouthId.TalkC_I:
                            i = Mathf.Max(i, w); break;

                        case FacialMouthId.TalkA_U_S:
                            u = Mathf.Max(u, w * SmallVowelScale); break;
                        case FacialMouthId.TalkA_U_L:
                            u = Mathf.Max(u, w); break;

                        case FacialMouthId.TalkA_E_S:
                        case FacialMouthId.TalkB_E_S:
                            e = Mathf.Max(e, w * SmallVowelScale); break;
                        case FacialMouthId.TalkA_E_L:
                        case FacialMouthId.TalkB_E_L:
                            e = Mathf.Max(e, w); break;

                        case FacialMouthId.TalkA_O_S:
                            o = Mathf.Max(o, w * SmallVowelScale); break;
                        case FacialMouthId.TalkA_O_L:
                            o = Mathf.Max(o, w); break;

                        case FacialMouthId.WaraiA:
                        case FacialMouthId.WaraiB:
                        case FacialMouthId.WaraiC:
                        case FacialMouthId.WaraiD:
                        case FacialMouthId.WaraiE:
                        case FacialMouthId.DereA:
                            mouthHappy = Mathf.Max(mouthHappy, w); break;
                        case FacialMouthId.DoyaA:
                            mouthHappy = Mathf.Max(mouthHappy, w * 0.5f); break;

                        case FacialMouthId.IkariA:
                        case FacialMouthId.IkariB:
                            angry = Mathf.Max(angry, w); break;

                        case FacialMouthId.KanasiA:
                        case FacialMouthId.KomariA:
                        case FacialMouthId.UreiA:
                            sad = Mathf.Max(sad, w); break;

                        case FacialMouthId.OdorokiA:
                        case FacialMouthId.OdorokiB:
                            surprised = Mathf.Max(surprised, w); break;
                    }
                }
            }

            float blinkL = 0f, blinkR = 0f;
            float smileEyeL = 0f, smileEyeR = 0f;

            var eyes = target.EyeMorphs;
            if (eyes != null)
            {
                for (int k = 0; k < eyes.Count; k++)
                {
                    var morph = eyes[k];
                    if (morph == null) continue;
                    float w = Mathf.Clamp01(target.GetEffectiveEyeWeight(morph));
                    if (w <= 0f) continue;

                    bool left = morph.direction;
                    switch ((FacialEyeId)morph.index)
                    {
                        case FacialEyeId.CloseA:
                            if (left) blinkL = Mathf.Max(blinkL, w); else blinkR = Mathf.Max(blinkR, w);
                            break;
                        case FacialEyeId.HalfA:
                        case FacialEyeId.HalfB:
                        case FacialEyeId.HalfC:
                            if (left) blinkL = Mathf.Max(blinkL, w * HalfBlinkScale);
                            else blinkR = Mathf.Max(blinkR, w * HalfBlinkScale);
                            break;
                        case FacialEyeId.WaraiA:
                        case FacialEyeId.WaraiB:
                        case FacialEyeId.WaraiC:
                        case FacialEyeId.WaraiD:
                            if (left) smileEyeL = Mathf.Max(smileEyeL, w); else smileEyeR = Mathf.Max(smileEyeR, w);
                            break;
                        case FacialEyeId.IkariA:
                            angry = Mathf.Max(angry, w); break;
                        case FacialEyeId.KanasiA:
                        case FacialEyeId.UreiA:
                            sad = Mathf.Max(sad, w); break;
                        case FacialEyeId.OdorokiA:
                        case FacialEyeId.OdorokiB:
                        case FacialEyeId.OdorokiC:
                            surprised = Mathf.Max(surprised, w); break;
                    }
                }
            }

            var brows = target.EyeBrowMorphs;
            if (brows != null)
            {
                for (int k = 0; k < brows.Count; k++)
                {
                    var morph = brows[k];
                    if (morph == null) continue;
                    float w = Mathf.Clamp01(target.GetEffectiveMorphWeight(morph));
                    if (w <= 0f) continue;

                    switch ((FacialEyebrowId)morph.index)
                    {
                        case FacialEyebrowId.IkariA:
                            angry = Mathf.Max(angry, w); break;
                        case FacialEyebrowId.KanasiA:
                        case FacialEyebrowId.KomariA:
                        case FacialEyebrowId.UreiA:
                            sad = Mathf.Max(sad, w); break;
                        case FacialEyebrowId.OdorokiA:
                        case FacialEyebrowId.OdorokiB:
                            surprised = Mathf.Max(surprised, w); break;
                    }
                }
            }

            // Bilateral smiling eyes map to VRM Happy; asymmetric smiling wink maps to that eye's blink.
            float happy = mouthHappy;
            float bilateralSmileEyes = 0f;
            if (Mathf.Abs(smileEyeL - smileEyeR) > 0.1f)
            {
                blinkL = Mathf.Max(blinkL, smileEyeL);
                blinkR = Mathf.Max(blinkR, smileEyeR);
            }
            else
            {
                bilateralSmileEyes = Mathf.Min(smileEyeL, smileEyeR);
                happy = Mathf.Max(happy, bilateralSmileEyes);
            }

            // VRM 1.0 preset morphs (vowels + full-face moods like happy/surprised) are additive
            // on the same jaw/mouth and eyelid vertices. Keep combined vowel + mood weights within
            // a single authored deformation budget (<= 1.0) so singing while smiling never pushes
            // the mouth cavity through the chin or double-closes the eyelids.
            float vowelSum = a + i + u + e + o;
            if (vowelSum > 1f)
            {
                float inv = 1f / vowelSum;
                a *= inv; i *= inv; u *= inv; e *= inv; o *= inv;
                vowelSum = 1f;
            }

            float moodBudget = Mathf.Clamp01(1f - vowelSum);
            float moodSum = happy + angry + sad + surprised;
            if (moodSum > moodBudget && moodSum > 1e-5f)
            {
                float scale = moodBudget / moodSum;
                happy *= scale;
                angry *= scale;
                sad *= scale;
                surprised *= scale;
            }

            // When singing attenuates full-face happy, preserve smiling-eye closure via blink
            // without exceeding 1.0 total eyelid closure alongside the remaining happy weight.
            if (bilateralSmileEyes > happy)
            {
                float extraEye = bilateralSmileEyes - happy;
                blinkL = Mathf.Max(blinkL, extraEye);
                blinkR = Mathf.Max(blinkR, extraEye);
            }
            float blinkBudget = Mathf.Clamp01(1f - happy);
            blinkL = Mathf.Min(blinkL, blinkBudget);
            blinkR = Mathf.Min(blinkR, blinkBudget);

            // FaceDrivenKeyTarget.SetEyeTrack sets (x, y, x, -y) on (LX, LY, RX, RY).
            float lx = target.LeftEyeXrange != null ? target.LeftEyeXrange.weight : 0f;
            float rx = target.RightEyeXrange != null ? target.RightEyeXrange.weight : 0f;
            float ly = target.LeftEyeYrange != null ? target.LeftEyeYrange.weight : 0f;
            float ry = target.RightEyeYrange != null ? target.RightEyeYrange.weight : 0f;
            float yaw = Mathf.Clamp((lx + rx) * 0.5f, -1f, 1f) * MaxYawDegrees;
            float pitch = Mathf.Clamp((ly - ry) * 0.5f, -1f, 1f) * MaxPitchDegrees;

            return new UmaVrmFacePose(a, i, u, e, o, blinkL, blinkR, happy, angry, sad, surprised, yaw, pitch);
        }

        public static void Apply(FaceDrivenKeyTarget target, VrmAvatar avatar)
        {
            if (avatar == null) return;
            Apply(Read(target), avatar);
        }

        public static void Apply(in UmaVrmFacePose pose, VrmAvatar avatar)
        {
            if (avatar == null) return;
            avatar.Face(pose.A, pose.I, pose.U, pose.E, pose.O,
                pose.BlinkL, pose.BlinkR,
                pose.Happy, pose.Angry, pose.Sad, pose.Surprised,
                pose.Yaw, pose.Pitch);
        }
    }
}
