using System;
using System.Collections.Generic;

namespace Gallop.Live.Cutt
{
    // Dispatch routes, not authored channel ordinals.
    public enum LiveTextureBindingRoute { MaterialName, WashLabel, FootLabel, MovieLabel }
    public enum LiveRendererBindingRoute { StagePrefab, ObjectWorkInfo }

    public readonly struct LiveTextureTargetBinding
    {
        public readonly int TargetIndex;
        public readonly bool ForceMainTexture;
        public LiveTextureTargetBinding(int targetIndex, bool forceMainTexture)
        {
            TargetIndex = targetIndex;
            ForceMainTexture = forceMainTexture;
        }
    }

    /// <summary>
    /// Explicit native-label to bound-target index. Indices address caller factories, NOT key.textureID.
    /// Build from the selected stage's authored PPtrs; never from basename/first-match or nearby keys.
    /// Multiple indices for one label intentionally fan out to ALL native matches.
    /// </summary>
    public sealed class LiveTextureRendererTargetIndex
    {
        private readonly Dictionary<int, List<int>>[] textures =
        {
            new Dictionary<int, List<int>>(), new Dictionary<int, List<int>>(),
            new Dictionary<int, List<int>>(), new Dictionary<int, List<int>>()
        };
        private readonly Dictionary<int, List<int>>[] renderers =
        {
            new Dictionary<int, List<int>>(), new Dictionary<int, List<int>>()
        };
        private readonly Dictionary<int, int[]> units = new Dictionary<int, int[]>();

        public void AddTextureTarget(string nativeLabel, int targetIndex,
            LiveTextureBindingRoute route = LiveTextureBindingRoute.MaterialName)
        {
            int r = (int)route;
            if (r < 0 || r >= textures.Length) throw new ArgumentOutOfRangeException(nameof(route));
            Add(textures[r], nativeLabel, targetIndex);
        }

        public void AddRendererTarget(string nativeLabel, int targetIndex,
            LiveRendererBindingRoute route = LiveRendererBindingRoute.ObjectWorkInfo)
        {
            int r = (int)route;
            if (r < 0 || r >= renderers.Length) throw new ArgumentOutOfRangeException(nameof(route));
            Add(renderers[r], nativeLabel, targetIndex);
        }

        // Native _stageObjectHashToID lookup can succeed even if its renderer array is empty.
        // Preserve that successful no-op instead of falling through to work-info targets.
        public void SetRendererTargets(string nativeLabel, IEnumerable<int> targetIndices,
            LiveRendererBindingRoute route = LiveRendererBindingRoute.ObjectWorkInfo)
        {
            int r = (int)route;
            if (r < 0 || r >= renderers.Length) throw new ArgumentOutOfRangeException(nameof(route));
            int hash = LiveTextureRendererEvaluator.NameHash(nativeLabel);
            var values = new List<int>();
            if (targetIndices != null)
                foreach (int target in targetIndices)
                {
                    if (target < 0) throw new ArgumentOutOfRangeException(nameof(targetIndices));
                    if (!values.Contains(target)) values.Add(target);
                }
            renderers[r][hash] = values;
        }

        private static void Add(Dictionary<int, List<int>> map, string label, int index)
        {
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            int hash = LiveTextureRendererEvaluator.NameHash(label);
            if (!map.TryGetValue(hash, out var values)) map.Add(hash, values = new List<int>());
            if (!values.Contains(index)) values.Add(index);
        }

        // StageObjectUnit.Initialize 0x4A16BC0: ChildObjects' exact native names followed by
        // nonempty _childObjectNames. An empty unit is disabled. Caller resolves PPtrs first.
        public void SetRendererUnit(string nativeUnitName, IEnumerable<string> childNativeLabels)
        {
            int hash = LiveTextureRendererEvaluator.NameHash(nativeUnitName);
            var children = new List<int>();
            if (childNativeLabels != null)
                foreach (string child in childNativeLabels)
                    if (!string.IsNullOrEmpty(child)) children.Add(LiveTextureRendererEvaluator.NameHash(child));
            if (string.IsNullOrEmpty(nativeUnitName) || children.Count == 0) units.Remove(hash);
            else units[hash] = children.ToArray();
        }

        public bool ResolveTexture(string nativeLabel, List<LiveTextureTargetBinding> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            output.Clear();
            if (nativeLabel == null) return false;
            int hash = LiveTextureRendererEvaluator.NameHash(nativeLabel);
            // UpdateTextureAnimation 0x49CB9B0: material-name dictionary FIRST, then native
            // sLabelToIDBgWash/_washLightMaterials, BgFoot/_footLightMaterials, BgMonitor/movie.
            // Register fallback labels only after resolving LabelToIDDictionary's native header
            // + A..Z -> array slot (0x49923C0); this class does not invent those bindings.
            for (int route = 0; route < textures.Length; ++route)
            {
                if (!textures[route].TryGetValue(hash, out var indices)) continue;
                foreach (int index in indices)
                    output.Add(new LiveTextureTargetBinding(index, route == (int)LiveTextureBindingRoute.MovieLabel));
                return true;
            }
            return false;
        }

        public bool ResolveRenderer(string nativeLabel, List<int> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            output.Clear();
            if (nativeLabel == null) return false;
            int hash = LiveTextureRendererEvaluator.NameHash(nativeLabel);
            // 0x49CADD0: expand a matching enabled unit ONCE. Child dispatch calls the
            // hash overload directly, not this method: units must not expand recursively.
            if (units.TryGetValue(hash, out var children))
            {
                bool resolved = false;
                foreach (int child in children) resolved |= ResolveRendererHash(child, output);
                return resolved;
            }
            return ResolveRendererHash(hash, output);
        }

        private bool ResolveRendererHash(int hash, List<int> output)
        {
            // 0x49CAEB0: stage prefab's _stageObjectInfos[].renderers takes precedence;
            // otherwise ALL _objectsWorkInfoDictionary[hash].renderer entries, not descendants
            // of an arbitrary name match. Work-info labels include native nameSuffixToken.
            foreach (var map in renderers)
            {
                if (!map.TryGetValue(hash, out var indices)) continue;
                foreach (int index in indices) if (!output.Contains(index)) output.Add(index);
                return true;
            }
            return false;
        }
    }
}
