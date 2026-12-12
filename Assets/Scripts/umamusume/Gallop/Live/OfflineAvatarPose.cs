// Offline-only model profile and bind-space adapter. No database, file, or network access.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    [Serializable] public sealed class OfflineBoneMap
    {
        public string source; // canonical source bone name
        public string target; // unique target name or an exact path beneath the prefab
    }

    [Serializable] public sealed class OfflineSlot
    {
        public int slot; // one-based; zero is invalid
        public int musicId; // zero = every song
        public string model; // local, extensionless Resources ID
        public float scale = 1f;
        public float hipScale = 1f;
        public Vector3 offset;
        public Vector3 rotation;
        public OfflineBoneMap[] bones;
        public void Validate()
        {
            if (slot <= 0 || musicId < 0) throw new ArgumentException("Expected a one-based live slot and nonnegative music ID.");
            if (string.IsNullOrEmpty(model) || model.Length > 96 || model.Any(c =>
                !(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '-' || c == '_')))
                throw new ArgumentException("Use an ASCII letter, digit, dash or underscore for the local model ID.");
            if (!Finite(scale) || !Finite(hipScale) || scale <= 0 || hipScale <= 0 ||
                !Finite(offset.sqrMagnitude) || !Finite(rotation.sqrMagnitude))
                throw new ArgumentException("Invalid scale or calibration.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var b in bones ?? Array.Empty<OfflineBoneMap>())
                if (b == null || string.IsNullOrWhiteSpace(b.source) || string.IsNullOrWhiteSpace(b.target)
                    || b.target.StartsWith("/", StringComparison.Ordinal) || b.target.Contains("..") || !seen.Add(b.source))
                    throw new ArgumentException("Missing, duplicate or invalid bone mapping.");
        }
        static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
    }

    [Serializable] public sealed class OfflineCatalog
    {
        public OfflineSlot[] slots;
        public OfflineSlot Select(int slot, int musicId)
        {
            OfflineSlot match = null, fallback = null;
            foreach (var row in slots ?? Array.Empty<OfflineSlot>())
            {
                if (row == null || row.slot != slot || row.musicId != 0 && row.musicId != musicId) continue;
                row.Validate();
                if (row.musicId == 0)
                {
                    if (fallback != null) throw new ArgumentException("Duplicate all-song entry for slot " + slot);
                    fallback = row;
                }
                else
                {
                    if (match != null) throw new ArgumentException("Duplicate song entry for slot " + slot);
                    match = row;
                }
            }
            return match ?? fallback;
        }
    }

    // The native actor already owns clip sampling, audio, IK and presentation timing.
    // Copy the final parent-first rotations, relative to the two measured rest frames.
    public sealed class OfflineAvatarPose
    {
        static readonly string[] Required = {
            "Hip", "Waist", "Chest", "Head",
            "Arm_L", "Elbow_L", "Wrist_L", "Arm_R", "Elbow_R", "Wrist_R",
            "Thigh_L", "Knee_L", "Ankle_L", "Thigh_R", "Knee_R", "Ankle_R"
        };
        static readonly string[] Optional = { "Neck", "Shoulder_L", "Shoulder_R", "Toe_L", "Toe_R" };
        public static IEnumerable<string> RequiredNames => Array.AsReadOnly(Required);
        sealed class Joint
        {
            public Transform source, target;
            public Quaternion correction;
            public int depth;
        }
        readonly Transform nativeRoot, anchor, sourceHip, targetHip;
        readonly Vector3 sourceRest, targetRest;
        readonly float hipScale;
        readonly Joint[] joints;
        public int BoundCount => joints.Length;

        static Transform Resolve(Transform root, string name, bool required)
        {
            Transform found = null;
            if (name.IndexOf('/') >= 0)
            {
                found = root;
                foreach (string segment in name.Split('/'))
                {
                    Transform next = null;
                    if (found == null) break;
                    foreach (Transform child in found)
                        if (child.name == segment)
                        {
                            if (next != null) throw new ArgumentException("Ambiguous rig path: " + name);
                            next = child;
                        }
                    found = next;
                }
            }
            else
            {
                foreach (var node in root.GetComponentsInChildren<Transform>(true))
                    if (node.name == name)
                    {
                        if (found != null) throw new ArgumentException("Ambiguous rig bone: " + name);
                        found = node;
                    }
            }
            if (required && found == null) throw new ArgumentException("Missing required rig bone: " + name);
            return found;
        }
        public OfflineAvatarPose(Transform sourcePosition, Transform placement, Transform targetRoot, OfflineSlot profile)
        {
            if (!sourcePosition || !placement || !targetRoot || placement == targetRoot ||
                !targetRoot.IsChildOf(placement) || placement.IsChildOf(sourcePosition) || sourcePosition.IsChildOf(placement))
                throw new ArgumentException("Expected independent native and visual roots.");
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            profile.Validate();
            nativeRoot = sourcePosition; anchor = placement; hipScale = profile.hipScale;
            var map = (profile.bones ?? Array.Empty<OfflineBoneMap>()).ToDictionary(b => b.source, b => b.target, StringComparer.Ordinal);
            var links = new List<Joint>(); var used = new HashSet<Transform>();
            foreach (var name in Required.Concat(Optional).Concat(map.Keys).Distinct(StringComparer.Ordinal))
            {
                bool needed = Required.Contains(name) || map.ContainsKey(name);
                var s = Resolve(nativeRoot, name, needed);
                var t = Resolve(targetRoot, map.TryGetValue(name, out string path) ? path : name, needed);
                if (!s || !t) continue;
                if (!used.Add(t) || t == targetRoot) throw new ArgumentException("Target is reused or is the prefab root: " + name);
                if (name == "Hip") { sourceHip = s; targetHip = t; }
                int depth = 0;
                for (var node = t; node && node != targetRoot; node = node.parent) depth++;
                Quaternion srcBind = Quaternion.Inverse(nativeRoot.rotation) * s.rotation;
                Quaternion dstBind = Quaternion.Inverse(anchor.rotation) * t.rotation;
                links.Add(new Joint {source=s, target=t, correction=Quaternion.Inverse(srcBind) * dstBind, depth=depth});
            }
            sourceRest = nativeRoot.InverseTransformPoint(sourceHip.position);
            targetRest = anchor.InverseTransformPoint(targetHip.position);
            joints = links.OrderBy(j => j.depth).ToArray();
        }
        public void Apply()
        {
            if (!nativeRoot || !anchor || !sourceHip || !targetHip) throw new InvalidOperationException("Rig root was removed.");
            Quaternion inv = Quaternion.Inverse(nativeRoot.rotation);
            foreach (var j in joints)
            {
                if (!j.source || !j.target) throw new InvalidOperationException("A mapped joint was removed.");
                j.target.rotation = anchor.rotation * (inv * j.source.rotation) * j.correction;
            }
            targetHip.position = anchor.TransformPoint(targetRest + (nativeRoot.InverseTransformPoint(sourceHip.position) - sourceRest) * hipScale);
        }
    }
}
