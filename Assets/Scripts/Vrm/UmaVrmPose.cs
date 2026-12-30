using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using ViewerVrm;

namespace Gallop.Live
{
    /// <summary>
    /// Semantic rest-pose retargeting from UmaViewer's generic skeleton to a VRM 1.0 humanoid rig.
    /// Captures facing, height scale, limb-axis corrections and forearm-to-finger propagation at bind time.
    /// </summary>
    public sealed class UmaVrmPose
    {
        readonly Transform _vrmRoot;
        readonly Transform _srcHip;
        readonly Transform _srcLeftWrist, _dstLeftWrist, _srcRightWrist, _dstRightWrist;
        readonly Vector3 _baseLocalScale;
        readonly (Transform joint, Vector3 offset)[] _move;
        readonly (Transform from, Transform to, Quaternion offset)[] _pose;

        public Transform SourceHip => _srcHip;
        public float BaseScale { get; }
        public int JointCount => _pose.Length;

        UmaVrmPose(Transform vrmRoot, Transform srcHip, float baseScale, Vector3 baseLocalScale,
            (Transform joint, Vector3 offset)[] move, (Transform from, Transform to, Quaternion offset)[] pose,
            Transform srcLeftWrist, Transform dstLeftWrist, Transform srcRightWrist, Transform dstRightWrist)
        {
            _vrmRoot = vrmRoot;
            _srcHip = srcHip;
            BaseScale = baseScale;
            _baseLocalScale = baseLocalScale;
            _move = move;
            _pose = pose;
            _srcLeftWrist = srcLeftWrist;
            _dstLeftWrist = dstLeftWrist;
            _srcRightWrist = srcRightWrist;
            _dstRightWrist = dstRightWrist;
        }

        // Retain the authored handheld prop socket offset and rotation while compensating for arm-length differences.
        internal Vector3 HandOffset(Transform socket)
        {
            if (!socket) return Vector3.zero;
            if (socket.name == "Hand_Attach_R" && _srcRightWrist && _dstRightWrist && socket.parent == _srcRightWrist)
                return _dstRightWrist.position - _srcRightWrist.position;
            if (socket.name == "Hand_Attach_L" && _srcLeftWrist && _dstLeftWrist && socket.parent == _srcLeftWrist)
                return _dstLeftWrist.position - _srcLeftWrist.position;
            return Vector3.zero;
        }

        static IEnumerable<(string uma, HumanBodyBones human)> LimbAndFingerBones()
        {
            yield return ("Hip", HumanBodyBones.Hips);
            yield return ("Neck", HumanBodyBones.Neck);
            yield return ("Head", HumanBodyBones.Head);

            var limbs = new[]
            {
                ("Shoulder", HumanBodyBones.LeftShoulder, HumanBodyBones.RightShoulder),
                ("Arm", HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm),
                ("Elbow", HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm),
                ("Wrist", HumanBodyBones.LeftHand, HumanBodyBones.RightHand),
                ("Thigh", HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg),
                ("Knee", HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg),
                ("Ankle", HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot),
                ("Toe", HumanBodyBones.LeftToes, HumanBodyBones.RightToes),
                ("Thumb_01", HumanBodyBones.LeftThumbProximal, HumanBodyBones.RightThumbProximal),
                ("Thumb_02", HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.RightThumbIntermediate),
                ("Thumb_03", HumanBodyBones.LeftThumbDistal, HumanBodyBones.RightThumbDistal),
                ("Index_01", HumanBodyBones.LeftIndexProximal, HumanBodyBones.RightIndexProximal),
                ("Index_02", HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.RightIndexIntermediate),
                ("Index_03", HumanBodyBones.LeftIndexDistal, HumanBodyBones.RightIndexDistal),
                ("Middle_01", HumanBodyBones.LeftMiddleProximal, HumanBodyBones.RightMiddleProximal),
                ("Middle_02", HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.RightMiddleIntermediate),
                ("Middle_03", HumanBodyBones.LeftMiddleDistal, HumanBodyBones.RightMiddleDistal),
                ("Ring_01", HumanBodyBones.LeftRingProximal, HumanBodyBones.RightRingProximal),
                ("Ring_02", HumanBodyBones.LeftRingIntermediate, HumanBodyBones.RightRingIntermediate),
                ("Ring_03", HumanBodyBones.LeftRingDistal, HumanBodyBones.RightRingDistal),
                ("Pinky_01", HumanBodyBones.LeftLittleProximal, HumanBodyBones.RightLittleProximal),
                ("Pinky_02", HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.RightLittleIntermediate),
                ("Pinky_03", HumanBodyBones.LeftLittleDistal, HumanBodyBones.RightLittleDistal),
            };

            foreach (var (part, left, right) in limbs)
            {
                yield return (part + "_L", left);
                yield return (part + "_R", right);
            }
        }

        static readonly (string parent, string child, bool forearm)[] LimbAxes =
        {
            ("Arm_L", "Elbow_L", false), ("Elbow_L", "Wrist_L", true),
            ("Arm_R", "Elbow_R", false), ("Elbow_R", "Wrist_R", true),
            ("Thigh_L", "Knee_L", false), ("Knee_L", "Ankle_L", false),
            ("Thigh_R", "Knee_R", false), ("Knee_R", "Ankle_R", false),
        };

        static readonly string[] RequiredSourceBones =
        {
            "Hip", "Head", "Arm_L", "Arm_R", "Thigh_L", "Thigh_R", "Knee_L", "Knee_R", "Ankle_L", "Ankle_R"
        };

        public static UmaVrmPose Bind(UmaContainerCharacter driver, VrmAvatar avatar)
        {
            if (driver == null) throw new ArgumentNullException(nameof(driver));
            if (avatar == null) throw new ArgumentNullException(nameof(avatar));
            return Bind(name => FindSourceBone(driver, name), avatar.Bone, avatar.Root.transform);
        }

        static Transform FindSourceBone(UmaContainerCharacter driver, string name)
        {
            var found = driver.FindBoneByName(name);
            if (found != null) return found;
            var root = driver.Position != null ? driver.Position : driver.transform;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        /// <summary>
        /// Pure rig binder for both runtime avatars and Edit Mode synthetic skeleton tests.
        /// Call while both source and destination skeletons are in their rest pose.
        /// </summary>
        public static UmaVrmPose Bind(Func<string, Transform> srcLookup, Func<HumanBodyBones, Transform> dstLookup, Transform vrmRoot)
        {
            if (srcLookup == null) throw new ArgumentNullException(nameof(srcLookup));
            if (dstLookup == null) throw new ArgumentNullException(nameof(dstLookup));
            if (vrmRoot == null) throw new ArgumentNullException(nameof(vrmRoot));

            var src = new Dictionary<string, Transform>(StringComparer.Ordinal);
            var dst = new Dictionary<string, Transform>(StringComparer.Ordinal);
            var usedDst = new HashSet<Transform>();

            void TryMap(string umaName, HumanBodyBones human)
            {
                if (src.ContainsKey(umaName)) return;
                var s = srcLookup(umaName);
                var d = dstLookup(human);
                if (s != null && d != null && usedDst.Add(d))
                {
                    src.Add(umaName, s);
                    dst.Add(umaName, d);
                }
            }

            foreach (var (uma, human) in LimbAndFingerBones())
                TryMap(uma, human);

            // Preserve upper-chest articulation both with and without VRM UpperChest.
            bool hasUpperChest = dstLookup(HumanBodyBones.UpperChest) != null;
            bool hasWaist = srcLookup("Waist") != null;
            if (hasUpperChest && hasWaist)
            {
                TryMap("Waist", HumanBodyBones.Spine);
                TryMap("Spine", HumanBodyBones.Chest);
                TryMap("Chest", HumanBodyBones.UpperChest);
            }
            else
            {
                TryMap("Spine", HumanBodyBones.Spine);
                TryMap("Chest", HumanBodyBones.Chest);
                if (!src.ContainsKey("Spine") && hasWaist)
                    TryMap("Waist", HumanBodyBones.Spine);
            }

            foreach (string required in RequiredSourceBones)
                if (!src.ContainsKey(required) || !dst.ContainsKey(required))
                    throw new InvalidDataException("Missing required retarget joint: " + required);

            Quaternion Facing(Dictionary<string, Transform> map)
            {
                var axis = map["Arm_R"].position - map["Arm_L"].position;
                var up = (map["Head"].position - map["Hip"].position).normalized;
                var forward = Vector3.Cross(axis.normalized, up);
                if (!(forward.sqrMagnitude > 1e-10f))
                    throw new InvalidDataException("Degenerate rig facing.");
                return Quaternion.LookRotation(forward, up);
            }

            float Height(Dictionary<string, Transform> map) => Vector3.Distance(
                map["Head"].position,
                (map["Ankle_L"].position + map["Ankle_R"].position) * 0.5f);

            float dstHeight = Height(dst);
            float srcHeight = Height(src);
            float scale = dstHeight > 1e-5f ? srcHeight / dstHeight : 0f;
            if (!(scale > 0.0001f && scale < 10000f) || !float.IsFinite(scale))
                throw new InvalidDataException("Invalid VRM height scale: " + scale);

            vrmRoot.rotation = Facing(src) * Quaternion.Inverse(Facing(dst)) * vrmRoot.rotation;
            vrmRoot.localScale = vrmRoot.localScale * scale;
            var srcHip = src["Hip"];
            vrmRoot.position += srcHip.position - dst["Hip"].position;

            var dstToKey = new Dictionary<Transform, string>(dst.Count);
            foreach (var pair in dst) dstToKey[pair.Value] = pair.Key;

            var allDst = vrmRoot.GetComponentsInChildren<Transform>(true);
            var move = new List<(Transform joint, Vector3 offset)>(2);
            var pose = new List<(Transform from, Transform to, Quaternion offset)>(dst.Count);
            var wristTurns = new List<(Transform wrist, Quaternion turn)>(2);

            // Unity's GetComponentsInChildren is parent-first, matching hierarchical world-rotation writes.
            foreach (var node in allDst)
            {
                if (!dstToKey.TryGetValue(node, out string key)) continue;
                var from = src[key];

                bool hasMappedParent = false;
                for (var p = node.parent; p != null; p = p.parent)
                {
                    if (dstToKey.ContainsKey(p)) { hasMappedParent = true; break; }
                }
                if (!hasMappedParent)
                    move.Add((node, Quaternion.Inverse(srcHip.rotation) * (node.position - srcHip.position)));

                Quaternion rest = node.rotation;
                for (int i = 0; i < LimbAxes.Length; i++)
                {
                    if (LimbAxes[i].parent != key) continue;
                    string childKey = LimbAxes[i].child;
                    if (dst.TryGetValue(childKey, out var dstChild) && src.TryGetValue(childKey, out var srcChild))
                    {
                        var dstVec = dstChild.position - node.position;
                        var srcVec = srcChild.position - from.position;
                        if (dstVec.sqrMagnitude > 1e-10f && srcVec.sqrMagnitude > 1e-10f)
                        {
                            var turn = Quaternion.FromToRotation(dstVec, srcVec);
                            rest = turn * rest;
                            if (LimbAxes[i].forearm && dstChild.IsChildOf(node))
                                wristTurns.Add((dstChild, turn));
                        }
                    }
                    break;
                }

                // Carry forearm correction through the wrist and descendant fingers.
                for (int i = 0; i < wristTurns.Count; i++)
                    if (node.IsChildOf(wristTurns[i].wrist)) rest = wristTurns[i].turn * rest;

                pose.Add((from, node, Quaternion.Inverse(from.rotation) * rest));
            }

            src.TryGetValue("Wrist_L", out var srcLw); dst.TryGetValue("Wrist_L", out var dstLw);
            src.TryGetValue("Wrist_R", out var srcRw); dst.TryGetValue("Wrist_R", out var dstRw);
            return new UmaVrmPose(vrmRoot, srcHip, scale, vrmRoot.localScale, move.ToArray(), pose.ToArray(), srcLw, dstLw, srcRw, dstRw);
        }

        public void Apply(float scaleFactor = 1f)
        {
            if (!float.IsFinite(scaleFactor) || scaleFactor <= 0f) scaleFactor = 1f;
            if (_vrmRoot != null)
            {
                var targetScale = _baseLocalScale * scaleFactor;
                if (_vrmRoot.localScale != targetScale) _vrmRoot.localScale = targetScale;
            }
            var hipPos = _srcHip.position;
            var hipRot = _srcHip.rotation;
            for (int i = 0; i < _move.Length; i++)
                _move[i].joint.position = hipPos + hipRot * (_move[i].offset * scaleFactor);
            for (int i = 0; i < _pose.Length; i++)
                _pose[i].to.rotation = _pose[i].from.rotation * _pose[i].offset;
        }
    }
}
