using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Native legacy-slot precedence and exact-name fan-out. No timeline-time correlation.</summary>
    public sealed class LiveAnimationTargetIndex
    {
        sealed class NamedTargets
        {
            public readonly string Name;
            public readonly List<AnimationObjectController> Controllers = new List<AnimationObjectController>();
            public NamedTargets(string name) { Name = name; }
        }

        readonly AnimationObjectController[] legacy;
        readonly Dictionary<int, NamedTargets> named = new Dictionary<int, NamedTargets>();

        public LiveAnimationTargetIndex(int legacyCount)
        {
            if (legacyCount < 0) throw new ArgumentOutOfRangeException(nameof(legacyCount));
            legacy = new AnimationObjectController[legacyCount];
        }

        public void SetLegacyTarget(int index, AnimationObjectController controller)
        {
            if ((uint)index >= (uint)legacy.Length) throw new ArgumentOutOfRangeException(nameof(index));
            legacy[index] = controller;
        }

        public void AddNamedTarget(AnimationObjectController controller, string suffix = "")
        {
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            // DeleteCloneToken 0x49E2E80 is literal String.Replace, not regex or basename cleanup.
            string name = controller.name.Replace("(Clone)", "") + suffix;
            int hash = LiveTextureRendererEvaluator.NameHash(name);
            if (!named.TryGetValue(hash, out var targets)) named.Add(hash, targets = new NamedTargets(name));
            if (!string.Equals(targets.Name, name, StringComparison.Ordinal))
                throw new InvalidOperationException("Distinct animation labels share a native FNV hash: " + targets.Name + " / " + name);
            if (!targets.Controllers.Contains(controller)) targets.Controllers.Add(controller);
        }

        public bool Apply(string name, AnimationUpdateInfo info)
        {
            if (string.IsNullOrEmpty(name)) return false;
            // LabelToIDDictionary 0x4D7D770 constructs header + A..Z -> 0..25.
            // StageController .cctor 0x578CD80 supplies AnimeObj; slot count/order is serialized.
            const string header = "AnimeObj";
            if (name.Length == header.Length + 1 && name.StartsWith(header, StringComparison.Ordinal))
            {
                int index = name[header.Length] - 'A';
                if ((uint)index < 26u && index < legacy.Length && legacy[index] != null)
                    return Apply(legacy[index], info); // A valid legacy target never falls through.
            }
            int hash = LiveTextureRendererEvaluator.NameHash(name);
            if (!named.TryGetValue(hash, out var targets)) return false;
            if (!string.Equals(targets.Name, name, StringComparison.Ordinal))
                throw new InvalidOperationException("Ambiguous native animation label hash: " + name + " / " + targets.Name);
            // RegisterObjectWorkInfo 0x4DB36A0 appends; UpdateAnimation 0x4DB3C20 visits ALL matches.
            bool applied = false;
            foreach (var controller in targets.Controllers)
                if (controller != null) applied |= Apply(controller, info);
            return applied;
        }

        static bool Apply(AnimationObjectController controller, AnimationUpdateInfo info)
        {
            if (!controller.IsInitialized && !controller.Initialize()) return false;
            controller.UpdateStatus(info);
            return true;
        }

        /// <summary>Select the legacy component before viewer-specific visibility filtering.</summary>
        public static AnimationObjectController ResolveClone(GameObject source, GameObject instance)
        {
            if (source == null || instance == null) return null;
            // StartStageObject 0x4DB11F0 first resolves prefab identity, then queries its
            // exact clone with GetComponentInChildren (without an includeInactive override).
            return instance.GetComponentInChildren<AnimationObjectController>();
        }
    }
}
