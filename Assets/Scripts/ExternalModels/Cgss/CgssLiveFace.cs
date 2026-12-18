using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UmaViewerExternal.Cgss;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // The CGSS head controller's face00 clips pose three disjoint sets of bones on one textured mesh.
    internal sealed class CgssLiveFace
    {
        readonly Part left, right, mouth;

        internal static CgssLiveFace TryBind(Transform model, OfflineSlot slot)
        {
            AssetBundle bundle = null;
            GameObject probe = null;
            try
            {
                if (slot.loadCgssHead == null) throw new InvalidDataException("No matching CGSS head in Custom Game Data.");
                var head = model.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Head" && t.Find("Mouth_bottom_01_C"));
                var bytes = BundlePlatform.Retarget(slot.loadCgssHead(), true, (_, _, _) => { });
                if (bytes == null || !(bundle = AssetBundle.LoadFromMemory(bytes))) throw new InvalidDataException("Invalid head bundle.");
                var path = bundle.GetAllAssetNames().Single(p => p.EndsWith(".controller", StringComparison.OrdinalIgnoreCase));
                var controller = bundle.LoadAsset<RuntimeAnimatorController>(path);
                var clips = controller.animationClips.Where(c => c && c.name.Contains("_face00_") && c.events.Length == 0)
                    .Distinct().ToDictionary(c => c.name.Substring(c.name.IndexOf("_face00_", StringComparison.Ordinal) + 8));
                // Never run a foreign prefab/controller or sample animation onto the live performer.
                probe = new GameObject("CGSS face samples");
                probe.SetActive(false);
                return new CgssLiveFace(head, probe, clips);
            }
            catch (Exception error)
            {
                Debug.LogWarning($"CGSS face sync unavailable for {slot.model}: {error.Message}");
                return null;
            }
            finally
            {
                if (probe) UnityEngine.Object.Destroy(probe);
                if (bundle) bundle.Unload(true);
            }
        }

        CgssLiveFace(Transform head, GameObject probe, Dictionary<string, AnimationClip> clips)
        {
            var parent = probe.transform;
            foreach (string name in new[] { "Position", "Neck", "Head" })
            {
                var child = new GameObject(name).transform;
                child.SetParent(parent, false);
                parent = child;
            }
            // Some heads (0270_3606) also bind Eye_R/EX_eye_R_01 and its siblings.
            var targets = new Dictionary<Transform, Transform>();
            void CopyBones(Transform source, Transform target)
            {
                foreach (Transform bone in source)
                {
                    if (!bone.name.StartsWith("Eye") && !bone.name.StartsWith("EX_eye_") && !bone.name.StartsWith("Mouth_") &&
                        !bone.name.StartsWith("Tooth_") && !bone.name.StartsWith("Cheek_") && bone.name != "Nose") continue;
                    var sample = new GameObject(bone.name).transform;
                    sample.SetParent(target, false);
                    targets.Add(sample, bone);
                    CopyBones(bone, sample);
                }
            }
            CopyBones(head, parent);
            // Unity's non-legacy clips need an Animator on the sampling root. No controller runs.
            probe.SetActive(true);
            probe.AddComponent<Animator>().cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Registered FBX rigs can have the export scale baked into each joint (e.g. Akane).
            clips["eyeL_open"].SampleAnimation(probe, 0);
            clips["eyeR_open"].SampleAnimation(probe, 0);
            float Span(Transform t) => Vector3.Distance(t.Find("Eye_L").localPosition, t.Find("Eye_R").localPosition);
            float scale = Span(head) / Span(parent);
            if (!(scale > 0) || float.IsInfinity(scale)) throw new InvalidDataException("Unbound CGSS eyes.");

            Part Read(string prefix, string rest, params string[] keys)
            {
                // Detect each layer's actual animated paths, including optional extra eyelid joints.
                foreach (var bone in targets.Keys) bone.localPosition = Vector3.one;
                clips[prefix + rest].SampleAnimation(probe, 0);
                var samples = targets.Keys.Where(t => t.localPosition != Vector3.one).ToArray();
                if (samples.Length == 0) throw new InvalidDataException("No bindings for " + prefix);
                var part = new Part(samples.Select(t => targets[t]).ToArray());
                foreach (string key in keys.Prepend(rest))
                {
                    if (!clips.TryGetValue(prefix + key, out var clip)) continue;
                    foreach (var t in samples) { t.localPosition = Vector3.one; t.localRotation = Quaternion.identity; }
                    clip.SampleAnimation(probe, 0);
                    if (samples.Any(t => !(t.localPosition.sqrMagnitude < 1f) || !(Quaternion.Dot(t.localRotation, t.localRotation) > 0)))
                        throw new InvalidDataException("Invalid CGSS pose: " + key);
                    part.poses[key] = samples.Select(t => new Pose(t.localPosition * scale, t.localRotation)).ToArray();
                }
                part.rest = part.poses[rest];
                return part;
            }
            Part Eye(string prefix) => Read(prefix, "open", "close", "closeSmile", "half", "halfDeep", "openBig", "openLaugh");
            left = Eye("eyeL_");
            right = Eye("eyeR_");
            mouth = Read("mouth_", "close", "a", "i", "u", "e", "o", "smile", "laugh");
            if (left.bones.Intersect(right.bones).Any() || mouth.bones.Intersect(left.bones.Concat(right.bones)).Any())
                throw new InvalidDataException("Overlapping CGSS face layers.");
        }

        sealed class Part
        {
            internal readonly Dictionary<string, Pose[]> poses = new Dictionary<string, Pose[]>();
            internal readonly Transform[] bones;
            internal Pose[] rest;
            readonly Pose[] mixed;
            float total;

            internal Part(Transform[] bones) { this.bones = bones; mixed = new Pose[bones.Length]; }

            internal void Mix(string key, float weight)
            {
                if (!(weight > 0) || key == null || !poses.TryGetValue(key, out var pose)) return;
                weight = Mathf.Clamp01(weight);
                total += weight;
                for (int i = 0; i < mixed.Length; i++)
                    mixed[i] = total == weight ? pose[i] : Blend(mixed[i], pose[i], weight / total);
            }

            static Pose Blend(Pose a, Pose b, float w) => new Pose(Vector3.Lerp(a.position, b.position, w), Quaternion.Slerp(a.rotation, b.rotation, w));

            internal void Publish()
            {
                for (int i = 0; i < bones.Length; i++)
                {
                    if (!bones[i]) continue;
                    var pose = total > 0 ? Blend(rest[i], mixed[i], total) : rest[i];
                    bones[i].localPosition = pose.position;
                    bones[i].localRotation = pose.rotation;
                }
                total = 0;
            }
        }

        internal void Apply(FaceDrivenKeyTarget face)
        {
            if (face)
            {
                foreach (var morph in face.EyeMorphs)
                {
                    var key = (FacialEyeId)morph.index switch
                    {
                        FacialEyeId.CloseA => "close",
                        FacialEyeId.WaraiA or FacialEyeId.WaraiD or FacialEyeId.KusyoA => "closeSmile",
                        FacialEyeId.WaraiB or FacialEyeId.WaraiC => "openLaugh",
                        FacialEyeId.HalfA or FacialEyeId.HalfB or FacialEyeId.HalfC or FacialEyeId.IkariA or FacialEyeId.JitoA => "half",
                        FacialEyeId.KanasiA or FacialEyeId.UreiA => "halfDeep",
                        FacialEyeId.OdorokiA or FacialEyeId.OdorokiB or FacialEyeId.OdorokiC => "openBig",
                        _ => null
                    };
                    (morph.direction ? left : right).Mix(key, morph.presentedWeight);
                }
                foreach (var morph in face.MouthMorphs)
                {
                    var key = (FacialMouthId)morph.index switch
                    {
                        FacialMouthId.TalkA_A_S or FacialMouthId.TalkA_A_L or FacialMouthId.TalkB_A_S or FacialMouthId.TalkB_A_L => "a",
                        FacialMouthId.TalkA_I_S or FacialMouthId.TalkA_I_L or FacialMouthId.TalkB_I_S or FacialMouthId.TalkB_I_L or FacialMouthId.TalkC_I => "i",
                        FacialMouthId.TalkA_U_S or FacialMouthId.TalkA_U_L => "u",
                        FacialMouthId.TalkA_E_S or FacialMouthId.TalkA_E_L or FacialMouthId.TalkB_E_S or FacialMouthId.TalkB_E_L => "e",
                        FacialMouthId.TalkA_O_S or FacialMouthId.TalkA_O_L or FacialMouthId.OdorokiA or FacialMouthId.OdorokiB => "o",
                        FacialMouthId.WaraiA or FacialMouthId.WaraiB or FacialMouthId.WaraiC => "smile",
                        FacialMouthId.WaraiD or FacialMouthId.WaraiE => "laugh",
                        _ => null
                    };
                    mouth.Mix(key, morph.presentedWeight);
                }
            }
            left.Publish();
            right.Publish();
            mouth.Publish();
        }
    }
}
