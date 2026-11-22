using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // October StageController.Initialize0x4DAA700 groups runtime material slots by
    // FNV(source _uvScrollLightMaterials[i].name). Controllers borrow those slots.
    public sealed class LiveUvScrollLightBinding : IDisposable
    {
        sealed class Target
        {
            public Renderer Renderer;
            public int Slot, Hash;
            public Material Previous, Material;
            public RendererMaterialLease Lease;
        }
        readonly Dictionary<string, int> names = new Dictionary<string, int>(StringComparer.Ordinal);
        readonly Dictionary<int, UVScrollLightController> controllers = new Dictionary<int, UVScrollLightController>();
        readonly List<Target> targets = new List<Target>();
        readonly Action<string> warn;
        bool bound, disposed;
        public int GroupCount => controllers.Count;
        public int TargetCount { get; private set; }

        public LiveUvScrollLightBinding(Material[] sources, Action<string> warn = null)
        {
            this.warn = warn;
            if (sources == null) return;
            var hashes = new Dictionary<int, string>();
            foreach (var source in sources)
            {
                if (source == null || names.ContainsKey(source.name)) continue;
                int hash = LiveBgColor2Evaluator.NameHash(source.name);
                if (hashes.TryGetValue(hash, out var other) && other != source.name)
                    throw new InvalidOperationException("Ambiguous native UV material hash: " + source.name);
                names.Add(source.name, hash); hashes[hash] = source.name;
            }
        }

        public void Capture(GameObject root, HashSet<Transform> preserveVisibility)
        {
            if (disposed || bound) throw new InvalidOperationException("Capture UV targets before binding.");
            if (root == null) return;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (int slot = 0; slot < materials.Length; slot++)
                {
                    var material = materials[slot];
                    if (material == null || !names.TryGetValue(material.name, out int hash)) continue;
                    if (targets.Exists(t => t.Renderer == renderer && t.Slot == slot)) continue;
                    targets.Add(new Target { Renderer = renderer, Slot = slot, Hash = hash, Previous = material });
                    if (preserveVisibility == null) continue;
                    for (var node = renderer.transform; node != null; node = node.parent)
                    {
                        preserveVisibility.Add(node);
                        if (node == root.transform) break;
                    }
                }
            }
        }

        public void Bind(Func<Renderer, Material> borrowFirstMaterial = null, bool retainSharedLeases = false)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveUvScrollLightBinding));
            if (bound) return;
            bound = true;
            var groups = new Dictionary<int, List<Material>>();
            foreach (var target in targets)
            {
                if (target.Renderer == null) continue;
                var slots = target.Renderer.sharedMaterials;
                if (target.Slot >= slots.Length) continue;
                var borrowed = target.Slot == 0 ? borrowFirstMaterial?.Invoke(target.Renderer) : null;
                if (borrowed != null && slots[0] == borrowed && names.TryGetValue(borrowed.name, out int hash) && hash == target.Hash)
                {
                    target.Material = borrowed;
                    if (retainSharedLeases) target.Lease = RendererMaterialLease.Acquire(target.Renderer, target.Slot, borrowed);
                }
                else if (slots[target.Slot] == target.Previous)
                {
                    // RenderUtils.GetMaterialArray0x50D6FF0 preserves slot/name identity.
                    // Explicit leases let movie/projected-light owners borrow this same instance.
                    target.Lease = RendererMaterialLease.Acquire(target.Renderer, target.Slot);
                    target.Material = target.Lease.Material;
                }
                else { warn?.Invoke("UV material changed before binding: " + target.Renderer.name); continue; }
                if (!groups.TryGetValue(target.Hash, out var group)) groups.Add(target.Hash, group = new List<Material>());
                if (!group.Contains(target.Material)) group.Add(target.Material);
                TargetCount++;
            }
            foreach (var group in groups) controllers.Add(group.Key, new UVScrollLightController(group.Value.ToArray()));
        }

        public Material BorrowOwnedMaterial(Renderer renderer)
        {
            if (disposed || renderer == null) return null;
            foreach (var target in targets)
                if (target.Renderer == renderer && target.Slot == 0 && target.Material != null
                    && renderer.sharedMaterial == target.Material) return target.Material;
            return null;
        }

        public bool Apply(ref UVScrollLightUpdateInfo info, int nameHash)
        {
            if (disposed || !controllers.TryGetValue(nameHash, out var controller)) return false;
            controller.UpdateInfo(ref info);
            return true;
        }

        public void Update(float time)
        {
            if (disposed) return;
            foreach (var controller in controllers.Values) controller.Update(time);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            foreach (var controller in controllers.Values) controller.Release();
            controllers.Clear();
            foreach (var target in targets) target.Lease?.Dispose();
            targets.Clear(); TargetCount = 0;
        }
    }
}
