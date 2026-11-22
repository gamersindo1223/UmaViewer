using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Owns exact first-material bindings for the stage's authored wash/foot/laser slots.</summary>
    public sealed class LiveBgColor2Binding : IDisposable
    {
        sealed class Slot
        {
            public Material Source;
            public LiveBgColor2TargetKind Kind;
            public int Index, QueueBase;
        }
        sealed class CapturedRenderer
        {
            public Renderer Renderer;
            public Material FirstMaterial;
        }
        sealed class Lease
        {
            public Renderer Renderer;
            public Material Instance;
            public RendererMaterialLease MaterialLease;
        }

        readonly List<Slot> slots = new List<Slot>();
        readonly List<CapturedRenderer> captured = new List<CapturedRenderer>();
        readonly List<Lease> leases = new List<Lease>();
        readonly LiveBgColor2Consumer consumer = new LiveBgColor2Consumer();
        readonly HashSet<string> reported = new HashSet<string>(StringComparer.Ordinal);
        readonly Action<string> warn;
        readonly List<(Slot Slot, Lease Lease)> nativeTargets = new List<(Slot, Lease)>();
        readonly Dictionary<Material, List<LiveBgColor2Target>> nativeSharedTargets = new Dictionary<Material, List<LiveBgColor2Target>>();
        bool bound, disposed, native, nativeCompleted;
        public int BoundTargetCount => leases.Count;

        public LiveBgColor2Binding(Material[] wash, Material[] foot, Material[] laser, Action<string> warn,
            NeonMaterialController.NeonMaterialInfo[] neon = null)
        {
            this.warn = warn;
            // October StageController.Initialize0x4DAAD29..4DAAF13: authoritative
            // template writes are wash -> laser -> foot -> neon MAIN -> neon BACK.
            // Generic Initialize adds the original source ordinal twice to each queue.
            Add(wash, LiveBgColor2TargetKind.Wash, 3010);
            Add(laser, LiveBgColor2TargetKind.Laser, 3010);
            Add(foot, LiveBgColor2TargetKind.Foot, 3030);
            if (neon != null)
            {
                var main = new Material[neon.Length];
                var back = new Material[neon.Length];
                for (int i = 0; i < neon.Length; i++)
                { main[i] = neon[i]?.MainMaterial; back[i] = neon[i]?.BackMaterial; }
                Add(main, LiveBgColor2TargetKind.NeonMain, 1990);
                Add(back, LiveBgColor2TargetKind.NeonBack, 3040);
            }
        }

        void Add(Material[] materials, LiveBgColor2TargetKind kind, int queueBase)
        {
            if (materials == null) return;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null) continue;
                slots.Add(new Slot { Source = materials[i], Kind = kind, Index = i, QueueBase = queueBase });
            }
        }

        public void Capture(GameObject root, HashSet<Transform> preserveAuthoredVisibility)
        {
            if (disposed || bound) throw new InvalidOperationException("Capture native materials before binding.");
            if (root == null) return;
            // LiveUtil.GetRendererArrayFromMaterial 0x3809630: includeInactive and FIRST
            // sharedMaterial exact name. Capture before other owners instance/rename materials.
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (LiveLoadedModelParts.IsPropOwned(renderer) || LiveNativeEffectSession.IsOwnedRenderer(renderer)) continue;
                var material = renderer.sharedMaterial;
                if (material == null || !slots.Exists(slot => Matches(material, slot.Source))) continue;
                if (!captured.Exists(item => item.Renderer == renderer))
                    captured.Add(new CapturedRenderer { Renderer = renderer, FirstMaterial = material });
                if (preserveAuthoredVisibility == null) continue;
                for (var node = renderer.transform; node != null; node = node.parent)
                {
                    preserveAuthoredVisibility.Add(node);
                    if (node == root.transform) break;
                }
            }
        }

        static bool Matches(Material material, Material source)
            => source != null && LiveBgColor2Consumer.MatchesNativeMaterial(material.name, source.name);

        public void Bind()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Binding));
            if (bound) return;
            bound = true;
            foreach (var item in captured)
            {
                if (item.Renderer == null || item.FirstMaterial == null) continue;
                var matches = slots.FindAll(slot => Matches(item.FirstMaterial, slot.Source));
                if (matches.Count != 1)
                {
                    Warn("Ambiguous BgColor2 first-material ownership: " + item.FirstMaterial.name + ".");
                    continue;
                }
                var slot = matches[0];
                if (slot.Index >= 26) { Warn("Native BgColor2 label alphabet does not address material slot " + slot.Index + "."); continue; }
                if (item.Renderer.sharedMaterial != item.FirstMaterial)
                {
                    Warn("BgColor2 material changed before native binding: " + item.Renderer.name + ".");
                    continue;
                }
                if (!Supported(slot.Source, slot.Kind))
                {
                    Warn("BgColor2 source shader/properties are unavailable: " + slot.Source.name + ".");
                    continue;
                }
                // Preserve one explicit instance across compatible stage consumers. Native
                // templates are reapplied only during ordered initialization, not every frame.
                var owned = RendererMaterialLease.Acquire(item.Renderer, 0, slot.Source);
                var material = owned.Material;
                material.renderQueue = slot.QueueBase + 2 * slot.Index;
                var lease = new Lease { Renderer = item.Renderer, Instance = material, MaterialLease = owned };
                try
                {
                    consumer.AddResolvedSlot(slot.Index, LiveBgColor2Target.FromMaterial(slot.Kind,
                        item.Renderer, material, slot.Source));
                    leases.Add(lease);
                }
                catch
                {
                    owned.Dispose();
                    throw;
                }
            }
        }

        /// <summary>
        /// October native ordered template initialization. Several authored arrays may
        /// deliberately name the same renderer slot: each overwrite targets ONE clone.
        /// CompleteNativeBinding must follow movie initialization and precede first tick.
        /// </summary>
        public void BindNative(Action<Material> translate)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Binding));
            if (bound) throw new InvalidOperationException("Native material initialization is already complete.");
            if (translate == null) throw new ArgumentNullException(nameof(translate));
            native = bound = true;
            try
            {
                foreach (var slot in slots)
                    foreach (var item in captured)
                    {
                        if (item.Renderer == null || item.FirstMaterial == null || !Matches(item.FirstMaterial, slot.Source)) continue;
                        var lease = leases.Find(value => value.Renderer == item.Renderer);
                        if (lease == null)
                        {
                            if (item.Renderer.sharedMaterial != item.FirstMaterial
                                && (!RendererMaterialLease.TryGetMaterial(item.Renderer, 0, out var shared)
                                    || shared != item.Renderer.sharedMaterial))
                                throw new InvalidOperationException("Native stage slot changed before initialization: " + item.Renderer.name);
                            var owned = RendererMaterialLease.Acquire(item.Renderer, 0);
                            lease = new Lease { Renderer = item.Renderer, Instance = owned.Material, MaterialLease = owned };
                            leases.Add(lease);
                        }
                        lease.MaterialLease.ApplyNativeTemplate(slot.Source);
                        translate(lease.Instance);
                        lease.Instance.renderQueue = slot.QueueBase + 2 * slot.Index;
                        nativeTargets.Add((slot, lease));
                    }
            }
            catch { Dispose(); throw; }
        }

        public void CompleteNativeBinding()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Binding));
            if (!native || !bound) throw new InvalidOperationException("Initialize native templates first.");
            if (nativeCompleted) return;
            foreach (var target in nativeTargets)
            {
                // Snapshot the FINAL (possibly movie-overwritten) clone. Native material
                // controllers retain this same slot, not an earlier wash/laser template.
                if (target.Slot.Index >= 26) continue; // Native label table addresses A..Z; later template slots still initialize.
                var material = target.Lease.Instance;
                var holder = new NativeHolder(target.Lease.Renderer, material);
                var value = new LiveBgColor2Target(target.Slot.Kind, holder, holder);
                consumer.AddResolvedSlot(target.Slot.Index, value);
                if (!nativeSharedTargets.TryGetValue(material, out var shared))
                    nativeSharedTargets.Add(material, shared = new List<LiveBgColor2Target>());
                shared.Add(value);
            }
            nativeCompleted = true;
        }

        sealed class NativeHolder : ILiveBgColor2PropertyHolder
        {
            readonly Renderer renderer;
            readonly Material material;
            public NativeHolder(Renderer renderer, Material material) { this.renderer = renderer; this.material = material; }
            public bool IsAlive => renderer != null && material != null && renderer.sharedMaterial == material;
            public bool HasProperty(string name) => material.HasProperty(name);
            public Color GetColor(string name) => material.GetColor(name);
            public float GetFloat(string name) => material.GetFloat(name);
            public void SetColor(string name, Color value) { if (material.HasProperty(name)) material.SetColor(name, value); }
            public void SetFloat(string name, float value) { if (material.HasProperty(name)) material.SetFloat(name, value); }
        }

        static bool Supported(Material source, LiveBgColor2TargetKind kind)
        {
            if (source.shader == null || !source.shader.isSupported) return false;
            if (!source.HasProperty(LiveBgColor2MaterialMath.MulColor0)
                || !source.HasProperty(LiveBgColor2MaterialMath.MulColor1)
                || !source.HasProperty(LiveBgColor2MaterialMath.ColorPower)) return false;
            return kind != LiveBgColor2TargetKind.Laser || source.HasProperty(LiveBgColor2MaterialMath.RandomValue);
        }

        public Material BorrowOwnedMaterial(Renderer renderer)
        {
            if (disposed || renderer == null) return null;
            foreach (var lease in leases)
                if (lease.Renderer == renderer && lease.Instance != null && renderer.sharedMaterial == lease.Instance)
                    return lease.Instance;
            return null;
        }

        public void BeginFrame()
        {
            if (native && !nativeCompleted) throw new InvalidOperationException("Complete native material binding before timeline dispatch.");
            consumer.BeginFrame();
        }
        public bool Apply(BgColor2UpdateInfo info, bool hasDirector, Func<int, float> randomTable = null)
        {
            if (native)
            {
                // An absent native label is an intentional no-op, not a startup diagnostic.
                // Positive random indices still require the true Director table and fail explicitly.
                return consumer.Apply(info, hasDirector, randomTable);
            }
            try
            {
                bool applied = consumer.Apply(info, hasDirector, randomTable);
                if (!applied) Warn("No supported native BgColor2 material target for hash " + info.TimelineNameHash + ".");
                return applied;
            }
            catch (InvalidOperationException error)
            {
                Warn(error.Message); return false;
            }
        }
        public void EndFrame()
        {
            // October dispatch holds the last material state for absent/disabled lists.
            // It does not reset an overlapping alias after another channel has written it.
            if (native)
                foreach (var targets in nativeSharedTargets.Values)
                    foreach (var target in targets) target.Seen = true;
            consumer.EndFrame();
        }
        void Warn(string message) { if (reported.Add(message)) warn?.Invoke(message); }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            consumer.Dispose();
            foreach (var lease in leases) lease.MaterialLease.Dispose();
            leases.Clear(); captured.Clear(); nativeTargets.Clear(); nativeSharedTargets.Clear();
        }
    }
}
