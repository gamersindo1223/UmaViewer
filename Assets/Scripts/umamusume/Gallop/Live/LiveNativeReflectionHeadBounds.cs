using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// CharacterObject.ExpandHeadBounds0x4D74FC0 -> LiveModelController0x5654860.
    /// Uses the existing native model's body/head renderer identities, not nearest objects.
    /// Only head bounds smaller in Y than the body's captured LOCAL bounds are admitted.
    /// </summary>
    public sealed class LiveNativeReflectionHeadBounds : IDisposable
    {
        sealed class Entry
        {
            internal Renderer Renderer;
            internal Vector3 NativeSize, RestoreSize, AppliedSize;
            internal bool Written;
        }
        readonly LiveLoadedModelParts model;
        readonly Func<Renderer> bodyProvider;
        readonly Func<IEnumerable<Renderer>> headProvider;
        readonly List<Entry> entries = new List<Entry>();
        Vector3 bodySize;
        bool initialized, expanded, disposed;
        public bool IsInitialized => initialized;
        public bool IsExpanded => expanded;
        public int TargetCount => entries.Count;

        public LiveNativeReflectionHeadBounds(LiveLoadedModelParts model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            bodyProvider = Body;
            headProvider = Heads;
            model.RenderersChanged += Refresh;
        }
        // Explicit renderer inputs make the native size/selection contract independently
        // testable without constructing or substituting an entire character.
        public LiveNativeReflectionHeadBounds(Renderer body, IEnumerable<Renderer> heads)
        {
            if (heads == null) throw new ArgumentNullException(nameof(heads));
            var copy = new List<Renderer>(heads);
            bodyProvider = () => body;
            headProvider = () => copy;
        }
        Renderer Body()
        {
            // Native body selection is already resolved by LiveNativeMaterialSlots
            // (CharaPartsHolder0x50634D0, exact M_Body). Preserve first native slot order.
            var slots = model.Materials?.Slots;
            if (slots != null)
                foreach (var slot in slots)
                    if (slot.Role == LiveModelMaterialRole.Body && slot.Renderer != null) return slot.Renderer;
            foreach (var renderer in model.AllRenderers)
                if (renderer != null && renderer.name == "M_Body" && model.RendererPart(renderer) == LiveModelResourceRole.Body)
                    return renderer;
            return null;
        }
        IEnumerable<Renderer> Heads()
        {
            foreach (var renderer in model.AllRenderers)
            {
                if (renderer == null || LiveLoadedModelParts.IsExternallyOwned(renderer)) continue;
                var role = model.RendererPart(renderer);
                // RendererHolder.PartsType.Head=1 includes head and separate hair origins.
                if (role == LiveModelResourceRole.Head || role == LiveModelResourceRole.Hair) yield return renderer;
            }
        }
        public void Apply(bool expand)
        {
            RequireAlive();
            if (!Initialize()) return; //0x56562E8: missing body defers initialization.
            if (expanded == expand) return; //0x56548B4: no repeated writes to foreign bounds.
            expanded = expand;
            foreach (var entry in entries) Set(entry, expand ? bodySize : entry.NativeSize);
        }
        bool Initialize()
        {
            if (initialized) return true;
            var body = bodyProvider();
            if (body == null) return false;
            bodySize = body.localBounds.size; //0x5656302..6347, local extents*2.
            foreach (var head in headProvider()) Admit(head);
            initialized = true;
            return true;
        }
        void Admit(Renderer head)
        {
            if (head == null || !(head.localBounds.size.y < bodySize.y)) return;
            foreach (var entry in entries) if (entry.Renderer == head) return;
            var size = head.localBounds.size;
            var added = new Entry { Renderer = head, NativeSize = size, RestoreSize = size };
            entries.Add(added);
            if (expanded) Set(added, bodySize);
        }
        void Refresh()
        {
            if (disposed || model != null && model.IsDisposed) return;
            if (!Initialize()) return;
            var current = new HashSet<Renderer>(headProvider());
            for (int i = entries.Count - 1; i >= 0; i--)
                if (entries[i].Renderer == null || !current.Contains(entries[i].Renderer))
                { Restore(entries[i]); entries.RemoveAt(i); }
            foreach (var renderer in current) Admit(renderer);
        }
        static void Set(Entry entry, Vector3 size)
        {
            if (entry.Renderer == null) return;
            var bounds = entry.Renderer.localBounds;
            if (entry.Written && !bounds.size.Equals(entry.AppliedSize)) entry.RestoreSize = bounds.size;
            //0x5654927 reads current bounds; 0x5654991 changes size ONLY. Preserve center.
            bounds.size = size; entry.Renderer.localBounds = bounds;
            entry.AppliedSize = size; entry.Written = true;
        }
        static void Restore(Entry entry)
        {
            if (!entry.Written || entry.Renderer == null) return;
            var current = entry.Renderer.localBounds;
            if (!current.size.Equals(entry.AppliedSize)) return;
            current.size = entry.RestoreSize; entry.Renderer.localBounds = current;
            entry.Written = false;
        }
        void RequireAlive()
        { if (disposed || model != null && model.IsDisposed) throw new ObjectDisposedException(nameof(LiveNativeReflectionHeadBounds)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (model != null) model.RenderersChanged -= Refresh;
            foreach (var entry in entries) Restore(entry);
            entries.Clear();
        }
    }
}
