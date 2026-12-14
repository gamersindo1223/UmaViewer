using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop
{
    // One explicit instance per renderer slot. Native material routing supplies the template;
    // this lease only coordinates lifetime so independent channels do not clone over each other.
    public sealed class RendererMaterialLease : IDisposable
    {
        private sealed class Entry
        {
            public Renderer Renderer;
            public int Slot, Users;
            public Material Original, Source, Material;
        }

        private static readonly Dictionary<Renderer, Dictionary<int, Entry>> Entries =
            new Dictionary<Renderer, Dictionary<int, Entry>>();
        private static readonly List<Material> SharedMaterialsScratch = new List<Material>(8);
        private Entry _entry;

        private RendererMaterialLease(Entry entry)
        {
            _entry = entry;
            IsFirstLease = entry.Users == 0;
            entry.Users++;
        }

        public bool IsFirstLease { get; }
        public Material Material => _entry?.Material;
        public bool IsAlive => IsCurrent(_entry);

        public static RendererMaterialLease Acquire(Renderer renderer, int slot, Material source = null)
        {
            if (renderer == null) throw new ArgumentNullException(nameof(renderer));
            var materials = renderer.sharedMaterials;
            if (slot < 0 || slot >= materials.Length) throw new ArgumentOutOfRangeException(nameof(slot));
            if (materials[slot] == null) throw new InvalidOperationException("The renderer slot has no authored material.");
            if (Entries.TryGetValue(renderer, out var slots) && slots.TryGetValue(slot, out var existing))
            {
                if (!IsCurrent(existing))
                    throw new InvalidOperationException("The renderer material was replaced; release its existing leases before rebinding.");
                if (source != null && source != existing.Source && source != existing.Material)
                    throw new InvalidOperationException("The renderer slot already has a different material template owner.");
                return new RendererMaterialLease(existing);
            }

            source = source != null ? source : materials[slot];
            var entry = new Entry { Renderer = renderer, Slot = slot, Original = materials[slot], Source = source };
            try
            {
                // Explicit cloning is safe in EditMode too; Renderer.material implicitly creates
                // an untracked instance and emits Unity's material-leak diagnostic there.
                entry.Material = new Material(source) { name = source.name, hideFlags = HideFlags.HideAndDontSave };
                materials[slot] = entry.Material;
                renderer.sharedMaterials = materials;
                if (slots == null)
                {
                    slots = new Dictionary<int, Entry>();
                    Entries.Add(renderer, slots);
                }
                slots.Add(slot, entry);
                return new RendererMaterialLease(entry);
            }
            catch
            {
                Restore(entry);
                CoreUtils.Destroy(entry.Material);
                if (slots != null && slots.Count == 0) Entries.Remove(renderer);
                throw;
            }
        }

        // Native StageController.Initialize0x4DAA700 deliberately reapplies templates in
        // wash/laser/foot/neon/movie order. This explicit operation is NOT an Acquire fallback:
        // callers must own initialization order and call it before per-frame channel publication.
        public void ApplyNativeTemplate(Material source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (!IsAlive) throw new InvalidOperationException("The renderer material lease is no longer current.");
            if (source == _entry.Material) return;
            _entry.Material.name = source.name;
            if (_entry.Material.shader != source.shader) _entry.Material.shader = source.shader;
            // RenderUtils.CopyMaterial0x50D5220 copies all properties, even when shader matches.
            _entry.Material.CopyPropertiesFromMaterial(source);
            _entry.Source = source;
        }

        public static bool TryGetMaterial(Renderer renderer, int slot, out Material material)
        {
            material = null;
            if (renderer == null || !Entries.TryGetValue(renderer, out var slots)
                || !slots.TryGetValue(slot, out var entry) || !IsCurrent(entry)) return false;
            material = entry.Material;
            return true;
        }

        private static bool IsCurrent(Entry entry)
        {
            if (entry == null || entry.Renderer == null || entry.Material == null) return false;
            if (entry.Slot == 0) return entry.Renderer.sharedMaterial == entry.Material;
            SharedMaterialsScratch.Clear();
            entry.Renderer.GetSharedMaterials(SharedMaterialsScratch);
            bool current = entry.Slot < SharedMaterialsScratch.Count && SharedMaterialsScratch[entry.Slot] == entry.Material;
            SharedMaterialsScratch.Clear();
            return current;
        }

        private static void Restore(Entry entry)
        {
            if (!IsCurrent(entry)) return;
            var materials = entry.Renderer.sharedMaterials;
            materials[entry.Slot] = entry.Original;
            entry.Renderer.sharedMaterials = materials;
        }

        public void Dispose()
        {
            var entry = _entry;
            if (entry == null) return;
            _entry = null;
            if (--entry.Users != 0) return;
            if (Entries.TryGetValue(entry.Renderer, out var slots)
                && slots.TryGetValue(entry.Slot, out var current) && ReferenceEquals(current, entry))
            {
                slots.Remove(entry.Slot);
                if (slots.Count == 0) Entries.Remove(entry.Renderer);
            }
            try { Restore(entry); }
            finally { CoreUtils.Destroy(entry.Material); entry.Material = null; }
        }
    }
}
