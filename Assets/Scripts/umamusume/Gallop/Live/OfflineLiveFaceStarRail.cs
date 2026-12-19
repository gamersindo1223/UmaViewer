using System.Collections.Generic;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveFace
    {
        // Retargeting gains, not authored animation: Star Rail GMDL stores the skin and rest pose only.
        public static float StarRailOpening = 1f, StarRailWidth = 1f;

        sealed class StarRailMouth
        {
            readonly List<(Transform bone, Vector3 rest, float x, float y)> joints = new();
            readonly float maxGap, rise, teeth, stretch, purse;

            internal static StarRailMouth TryBind(SkinnedMeshRenderer skin)
            {
                // GmdlLoader assigns the entire skeleton to every skin. Only Face weights these joints.
                var mesh = skin.sharedMesh;
                if (mesh.name != "Face" || !mesh.isReadable) return null;
                var bones = skin.bones;
                var root = System.Array.Find(bones, b => b && b.name == "joint_face");
                if (!root) return null;
                var used = new bool[bones.Length];
                foreach (var w in mesh.GetAllBoneWeights())
                {
                    if ((uint)w.boneIndex >= used.Length) return null;
                    if (w.weight > 0) used[w.boneIndex] = true;
                }
                var weighted = new Dictionary<string, Transform>();
                for (int i = 0; i < bones.Length; i++)
                    if (used[i] && bones[i] && bones[i].parent == root) weighted[bones[i].name] = bones[i];
                foreach (var name in Names) if (!weighted.ContainsKey(name)) return null;
                var mouth = new StarRailMouth(weighted);
                return mouth.joints.Count > 0 ? mouth : null;
            }

            // Exact skeleton.json spellings. UpTeeth anchors the opening; the tongue chain follows its root.
            static readonly string[] Names = {
                "lipUpper_M", "lipUpper_00_L", "lipUpper_00_R", "lipUpper_01_L", "lipUpper_01_R",
                "lipLower_M", "lipLower_00_L", "lipLower_00_R", "lipLower_01_L", "lipLower_01_R",
                "lipConner_L", "lipConner_R", "UpTeeth", "DownTeeth", "tongue_01", "JawdnEnd_M", "mouthLower_M"
            };

            StarRailMouth(Dictionary<string, Transform> bones)
            {
                Vector3 Rest(string name) => bones[name].localPosition;
                float width = (Rest("lipConner_R").x - Rest("lipConner_L").x) / 2;
                maxGap = Rest("lipLower_M").y - Rest("mouthLower_M").y;
                rise = Rest("UpTeeth").y - Rest("lipUpper_M").y;
                teeth = Rest("UpTeeth").y - Rest("DownTeeth").y;
                stretch = width - Rest("lipLower_01_R").x;
                purse = width - Rest("lipLower_00_R").x;
                if (!(width > purse && purse > stretch && stretch > 0 && maxGap > rise && rise > 0 && teeth > 0)) return;
                foreach (var name in Names)
                {
                    if (name == "UpTeeth") continue;
                    var rest = Rest(name);
                    float x = name.StartsWith("lip", System.StringComparison.Ordinal) ? Mathf.Clamp(rest.x / width, -1, 1) : 0;
                    // Taper the opening towards both corners. Jaw, teeth and tongue follow the lower lip.
                    float y = name.StartsWith("lipUpper", System.StringComparison.Ordinal) ? rise / maxGap : rise / maxGap - 1;
                    joints.Add((bones[name], rest, x, y * (1 - x * x)));
                }
            }

            internal float Gap(UmaContainerCharacter actor, FacialMorph morph)
            {
                float gap = NativeGap(actor, morph);
                if (gap > 0) return gap;
                // Rotation-only poses still contribute when crossfading with translated poses.
                return (FacialMouthId)morph.index switch
                {
                    FacialMouthId.TalkA_A_L or FacialMouthId.TalkB_A_L or FacialMouthId.TalkA_O_S or FacialMouthId.TalkA_O_L => maxGap,
                    FacialMouthId.TalkA_A_S or FacialMouthId.TalkB_A_S or FacialMouthId.TalkA_E_S or FacialMouthId.TalkA_E_L
                        or FacialMouthId.TalkB_E_S or FacialMouthId.TalkB_E_L => teeth + rise,
                    _ => teeth
                };
            }

            static float NativeGap(UmaContainerCharacter actor, FacialMorph morph)
            {
                // ProcessMorphCore adds _position in parent space. Measure the vertical span in native head space.
                if (!actor.HeadBone || morph.trsArray == null) return 0;
                var head = actor.HeadBone.transform;
                float low = 0, high = 0;
                foreach (var trs in morph.trsArray)
                {
                    if (!trs.transform || !trs.transform.parent) continue;
                    float dy = head.InverseTransformVector(trs.transform.parent.TransformVector(trs._position)).y;
                    low = Mathf.Min(low, dy);
                    high = Mathf.Max(high, dy);
                }
                return high - low;
            }

            internal void Apply(float gap, float wide, float round)
            {
                gap = Mathf.Clamp(gap * StarRailOpening, 0, maxGap);
                float width = Mathf.Clamp((stretch * wide - purse * round) * StarRailWidth, -purse, stretch);
                foreach (var j in joints)
                    j.bone.localPosition = j.rest + new Vector3(width * j.x, gap * j.y, 0);
            }
        }
    }
}
