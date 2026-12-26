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
        [NonSerialized] internal Func<GameObject> loadLocal;
        [NonSerialized] internal Func<byte[]> loadCgssHead;
        public string rig; // empty = direct mapping; "cgss" = split pelvis/torso with an optional head rig
        public float scale = 1f;
        public float hipScale = 1f;
        public bool alignLimbs;
        public Vector3 offset;
        public Vector3 rotation;
        public OfflineBoneMap[] bones;
        internal OfflineSlot ForRole(int role, int song)
        {
            var copy = (OfflineSlot)MemberwiseClone();
            copy.slot = role;
            copy.musicId = song;
            copy.Validate();
            return copy;
        }
        public void Validate()
        {
            if (slot <= 0 || musicId < 0) throw new ArgumentException("Expected a one-based live slot and nonnegative music ID.");
            if (!string.IsNullOrEmpty(rig) && rig != "cgss") throw new ArgumentException("Unknown offline rig profile: " + rig);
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
        [NonSerialized] internal OfflineSlot[] profiles;
        [NonSerialized] internal int? nativeCastSong;
        OfflineSlot[] Profiles => profiles ?? Array.Empty<OfflineSlot>();

        internal void SetLocalModels(IEnumerable<OfflineSlot> models)
        {
            profiles = Profiles.Where(p => p.loadLocal == null).Concat(models).ToArray();
            if (choices == null) return;
            var current = Profiles.Where(p => p.loadLocal != null).ToDictionary(p => p.model);
            foreach (var key in choices.Keys.ToArray())
            {
                var choice = choices[key];
                if (choice?.loadLocal != null && (!current.TryGetValue(choice.model, out var row) || row.loadLocal != choice.loadLocal))
                    choices.Remove(key);
            }
        }

        public List<OfflineSlot> Models(int song)
        {
            // Keep song-specific calibration ahead of a standalone registration with the same ID.
            return (slots ?? Array.Empty<OfflineSlot>()).Where(row => row != null)
                .OrderByDescending(row => row.musicId == song).Concat(Profiles)
                .GroupBy(row => row.model, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First()).OrderBy(row => row.model, StringComparer.OrdinalIgnoreCase).ToList();
        }

        // Absent = catalog default; an explicit null means the user wants the native visual.
        Dictionary<(int song, int role), OfflineSlot> choices;
        public void Choose(int slot, int musicId, OfflineSlot model)
        {
            if (slot <= 0 || musicId <= 0 || (model != null && slots?.Contains(model) != true && !Profiles.Contains(model)))
                throw new ArgumentException("Select a registered model for a valid song and role.");
            choices ??= new Dictionary<(int, int), OfflineSlot>();
            choices[(musicId, slot)] = model?.ForRole(slot, musicId);
        }
        public void ResetSong(int musicId)
        {
            if (choices == null) return;
            foreach (var key in choices.Keys.Where(k => k.song == musicId).ToArray()) choices.Remove(key);
        }
        public OfflineSlot Select(int slot, int musicId)
        {
            // Bypass both assignments and defaults without discarding the custom cast draft.
            if (nativeCastSong == musicId) return null;
            if (choices != null && choices.TryGetValue((musicId, slot), out var chosen)) return chosen;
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
    public sealed partial class OfflineAvatarPose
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
        readonly Transform nativeRoot, anchor, sourceHip, translationRoot;
        readonly Vector3 sourceRest, targetRest;
        readonly float hipScale;
        readonly Joint[] joints;
        public int BoundCount => joints.Length;
        internal Transform HeadAssemblyRoot { get; }
        internal Transform HeadSkinRoot { get; }
        readonly Joint leftWrist, rightWrist;

        // Retain the authored socket offset and rotation; compensate only for different arm lengths.
        internal Vector3 HandOffset(Transform socket)
        {
            if (!socket) return Vector3.zero;
            var wrist = socket.name == "Hand_Attach_R" ? rightWrist : socket.name == "Hand_Attach_L" ? leftWrist : null;
            return wrist != null && socket.parent == wrist.source ? wrist.target.position - wrist.source.position : Vector3.zero;
        }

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
        // Read-only target inspection is shared with the Editor: a catalog must not pass a
        // weaker set of target checks than the one used before hiding a native performer.
        sealed class TargetRig
        {
            public readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
            public Transform translation, extraHead;
            public readonly List<Transform> extraHips = new List<Transform>();
        }

        static Transform Child(Transform parent, string name)
        {
            Transform found = null;
            foreach (Transform child in parent)
            {
                if (child.name != name) continue;
                if (found) throw new ArgumentException("Ambiguous child: " + parent.name + "/" + name);
                found = child;
            }
            if (!found) throw new ArgumentException("Missing child: " + parent.name + "/" + name);
            return found;
        }

        static TargetRig InspectTarget(Transform root, OfflineSlot profile)
        {
            if (!root) throw new ArgumentException("Missing offline rig root.");
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            profile.Validate();
            var map = (profile.bones ?? Array.Empty<OfflineBoneMap>()).ToDictionary(b => b.source, b => b.target, StringComparer.Ordinal);
            var rig = new TargetRig();
            var used = new HashSet<Transform>();
            bool split = profile.rig == "cgss";
            foreach (string name in Required.Concat(Optional).Concat(map.Keys).Distinct(StringComparer.Ordinal))
            {
                if (split && (name == "Neck" || name == "Head")) continue;
                bool mapped = map.TryGetValue(name, out string path);
                var target = Resolve(root, mapped ? path : name, Required.Contains(name) || mapped);
                if (target) Add(name, target);
            }
            rig.translation = rig.bones["Hip"];
            if (profile.alignLimbs)
            {
                // Only infer joints inside an already validated chain. The Sekai face helper
                // duplicates the body skeleton; searching the entire prefab would bind the wrong armature.
                var spine = rig.bones["Chest"].parent;
                if (!map.ContainsKey("Spine") && spine && spine.parent == rig.bones["Waist"] &&
                    (spine.name == "Spine" || spine.name == "Bip001 Spine1")) Add("Spine",spine);
                foreach (string side in new[] { "L", "R" })
                {
                    var wrist = rig.bones["Wrist_" + side];
                    string[] digits = { "Thumb", "Index", "Middle", "Ring", "Pinky" };
                    for (int finger = 0; finger < digits.Length; finger++)
                    {
                        var parent = wrist;
                        for (int segment = 1; segment <= 3; segment++)
                        {
                            string joint = digits[finger] + "_0" + segment;
                            string key = joint + "_" + side;
                            if (rig.bones.TryGetValue(key, out var mapped)) { parent = mapped; continue; }
                            string child = wrist.name == "Bip001 " + side + " Hand"
                                ? "Bip001 " + side + " Finger" + finger + (segment == 1 ? "" : (segment-1).ToString())
                                : wrist.name == "Left_Wrist" || wrist.name == "Right_Wrist"
                                    ? (side == "L" ? "Left_" : "Right_") + joint : key;
                            var next = parent.Find(child);
                            if (!next && split && joint == "Index_01") next = parent.Find("Iindex_01_" + side);
                            if (!next) break;
                            Add(key, next);
                            parent = next;
                        }
                    }
                }
            }
            if (!split)
            {
                // Genshin rigs place +PelvisTwist* (front skirt root) as a sibling of Bip001 Pelvis under Bip001.
                var pelvisParent = rig.bones["Hip"].parent;
                if (pelvisParent && pelvisParent != root && pelvisParent.IsChildOf(root) && !used.Contains(pelvisParent))
                {
                    foreach (Transform sibling in pelvisParent)
                    {
                        if (sibling != rig.bones["Hip"] && sibling.name.StartsWith("+PelvisTwist", StringComparison.Ordinal) && used.Add(sibling))
                            rig.extraHips.Add(sibling);
                    }
                    if (rig.extraHips.Count > 0 && used.Add(pelvisParent)) rig.translation = pelvisParent;
                }
                return rig;
            }

            // CGSS export topology (0020.gltf nodes 7/8/50 and 54-61): Root has sibling
            // Hip and Waist branches. A separately assembled face sits under the body neck.
            // Match structure, not a character/dress ID or the order of duplicate names.
            var common = rig.bones["Hip"].parent;
            if (!common || common != rig.bones["Waist"].parent || !common.IsChildOf(root) || !used.Add(common))
                throw new ArgumentException("CGSS needs separate Hip and Waist children of one unmapped root.");
            rig.translation = common;
            foreach (var side in new[] { "_L", "_R" })
            {
                RequireChain("Hip", "Thigh" + side, "Knee" + side, "Ankle" + side);
                RequireChain("Chest", "Arm" + side, "Elbow" + side, "Wrist" + side);
            }
            var chest = rig.bones["Chest"];
            var neck = map.TryGetValue("Neck", out string neckPath) ? Resolve(root, neckPath, true) : Child(chest, "Neck");
            var head = map.TryGetValue("Head", out string headPath) ? Resolve(root, headPath, true) : Child(neck, "Head");
            if (!chest.IsChildOf(rig.bones["Waist"]) || !neck.IsChildOf(chest) || head.parent != neck)
                throw new ArgumentException("CGSS requires the body Waist/Chest/Neck/Head chain.");
            Add("Neck", neck);
            Add("Head", head);
            foreach (var other in neck.GetComponentsInChildren<Transform>(true))
            {
                if (other == head || other.name != "Head") continue;
                var partNeck = other.parent;
                if (rig.extraHead || !partNeck || partNeck == neck || partNeck.name != "Neck" ||
                    !partNeck.parent || partNeck.parent.name != "Position" || !used.Add(other))
                    throw new ArgumentException("Ambiguous separate head rig beneath the CGSS neck.");
                rig.extraHead = other;
            }
            return rig;

            void RequireChain(params string[] names)
            {
                for (int i = 1; i < names.Length; i++)
                    if (!rig.bones[names[i]].IsChildOf(rig.bones[names[i - 1]]))
                        throw new ArgumentException("Invalid CGSS hierarchy: " + names[i] + " must descend from " + names[i - 1]);
            }

            void Add(string source, Transform target)
            {
                if (!used.Add(target) || target == root) throw new ArgumentException("Target is reused or is the prefab root: " + source);
                rig.bones.Add(source, target);
            }
        }

        public static int ValidateTarget(Transform root, OfflineSlot profile) => InspectTarget(root, profile).bones.Count;

        public OfflineAvatarPose(Transform sourcePosition, Transform placement, Transform targetRoot, OfflineSlot profile)
        {
            if (!sourcePosition || !placement || !targetRoot || placement == targetRoot ||
                !targetRoot.IsChildOf(placement) || placement.IsChildOf(sourcePosition) || sourcePosition.IsChildOf(placement))
                throw new ArgumentException("Expected independent native and visual roots.");
            var rig = InspectTarget(targetRoot, profile);
            nativeRoot = sourcePosition; anchor = placement; hipScale = profile.hipScale;
            translationRoot = rig.translation;
            HeadSkinRoot = rig.bones.TryGetValue("Neck", out var neck) ? neck : rig.bones["Head"];
            if (rig.extraHead)
            {
                // The joined part is the branch directly beneath the body neck, including
                // the face renderer and any hair siblings of its Position transform.
                var branch = rig.extraHead;
                while (branch.parent != rig.bones["Neck"]) branch = branch.parent;
                if (branch != rig.bones["Head"]) HeadAssemblyRoot = branch;
            }
            var links = new List<Joint>();
            var explicitNames = new HashSet<string>((profile.bones ?? Array.Empty<OfflineBoneMap>()).Select(b => b.source), StringComparer.Ordinal);
            foreach (var pair in rig.bones)
            {
                bool needed = Required.Contains(pair.Key) || explicitNames.Contains(pair.Key);
                var source = Resolve(nativeRoot, pair.Key, needed);
                if (!source) continue;
                if (pair.Key == "Hip")
                {
                    sourceHip = source;
                    foreach (var extraHip in rig.extraHips) Bind(source, extraHip);
                }
                Bind(source, pair.Value);
                if (pair.Key == "Head" && rig.extraHead) Bind(source, rig.extraHead);
            }
            if (profile.alignLimbs)
                foreach (var side in new[] { "_L", "_R" })
                {
                    Align("Arm" + side, "Elbow" + side);
                    Align("Elbow" + side, "Wrist" + side, followEnd: true);
                    Align("Thigh" + side, "Knee" + side);
                    Align("Knee" + side, "Ankle" + side);
                }
            sourceRest = nativeRoot.InverseTransformPoint(sourceHip.position);
            targetRest = anchor.InverseTransformPoint(translationRoot.position);
            joints = links.OrderBy(j => j.depth).ToArray();
            leftWrist = links.Find(j => j.target == rig.bones["Wrist_L"]);
            rightWrist = links.Find(j => j.target == rig.bones["Wrist_R"]);

            // Match A/T-pose segment directions without changing the shared target between outfits.
            void Align(string start, string end, bool followEnd = false)
            {
                var a = links.Single(j => j.target == rig.bones[start]);
                var b = links.Single(j => j.target == rig.bones[end]);
                var from = anchor.InverseTransformDirection(b.target.position - a.target.position);
                var to = nativeRoot.InverseTransformDirection(b.source.position - a.source.position);
                if (!b.target.IsChildOf(a.target) || from.sqrMagnitude < 1e-10f || to.sqrMagnitude < 1e-10f)
                    throw new ArgumentException("Invalid limb segment: " + start);
                var turn = Quaternion.FromToRotation(from, to);
                Adjust(a);
                // Each link receives an absolute rotation. Propagate the A-pose correction
                // to the knuckles too, or they stay in the uncalibrated wrist frame.
                if (followEnd)
                    foreach (var link in links)
                        if (link.target.IsChildOf(b.target)) Adjust(link);

                void Adjust(Joint j)
                {
                    var bind = Quaternion.Inverse(nativeRoot.rotation) * j.source.rotation;
                    j.correction = Quaternion.Inverse(bind) * turn * bind * j.correction;
                }
            }

            void Bind(Transform source, Transform target)
            {
                int depth = 0;
                for (var node = target; node && node != targetRoot; node = node.parent) depth++;
                Quaternion srcBind = Quaternion.Inverse(nativeRoot.rotation) * source.rotation;
                Quaternion dstBind = Quaternion.Inverse(anchor.rotation) * target.rotation;
                links.Add(new Joint {source=source, target=target, correction=Quaternion.Inverse(srcBind) * dstBind, depth=depth});
            }
        }
        public void Apply()
        {
            if (!nativeRoot || !anchor || !sourceHip || !translationRoot) throw new InvalidOperationException("Rig root was removed.");
            Quaternion frame = anchor.rotation * Quaternion.Inverse(nativeRoot.rotation);
            foreach (var j in joints)
            {
                if (!j.source || !j.target) throw new InvalidOperationException("A mapped joint was removed.");
                j.target.rotation = frame * j.source.rotation * j.correction;
            }
            // Move the shared CGSS root, not just the legs. Always start from its bind point.
            translationRoot.position = anchor.TransformPoint(targetRest + (nativeRoot.InverseTransformPoint(sourceHip.position) - sourceRest) * hipScale);
        }
    }
}
