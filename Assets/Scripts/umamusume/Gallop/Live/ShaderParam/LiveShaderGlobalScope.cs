using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Gallop.Live.ShaderParam
{
    /// <summary>The native global storage used by the opt-in live lease. Calls are synchronous,
    /// on Unity's main thread. SetInt is the legacy numeric-float setter, not SetGlobalInteger.</summary>
    public interface ILiveShaderGlobalStore
    {
        float GetFloat(int propertyId);
        Vector4 GetVector(int propertyId);
        void SetFloat(int propertyId, float value);
        void SetInt(int propertyId, int value);
        void SetVector(int propertyId, Vector4 value);
    }

    /// <summary>
    /// Viewer lifetime transport, not a native global default table. Create before live producers
    /// start; Register exact scene instances before their Start/publication. Stopping/removing a
    /// producer restores only the most recent surviving publication, or the captured baseline.
    /// Foreign values observed between operations become a new baseline, never overwritten by
    /// cleanup. Raw Shader writes of an identical value (or unobserved ABA writes) cannot be
    /// identified by Unity's getter API; cooperating writers must use CreateWriter for identity.
    /// No process-wide "active live" inference and no _EnableScrollAppTime default are used.
    /// </summary>
    public sealed class LiveShaderGlobalScope : IDisposable
    {
        // GraphicSettings.DefaultEffectTimeScale; InitializeAfterShaderLoad0x49EE210.
        public const float NativeDefaultEffectTimeScale = 1f;
        private static readonly int EffectTimeScaleId = Shader.PropertyToID("_GlobalTimeScale");
        private static readonly Dictionary<ILiveShaderGlobalStore, Ledger> Ledgers =
            new Dictionary<ILiveShaderGlobalStore, Ledger>(ReferenceIdentity<ILiveShaderGlobalStore>.Instance);
        private readonly Dictionary<ShaderParamController, LiveShaderGlobalWriter> controllers =
            new Dictionary<ShaderParamController, LiveShaderGlobalWriter>(ReferenceIdentity<ShaderParamController>.Instance);
        private readonly HashSet<LiveShaderGlobalWriter> writers = new HashSet<LiveShaderGlobalWriter>();
        private readonly Ledger ledger;
        private LiveShaderGlobalWriter effectTimeScale;
        public ILiveShaderGlobalStore Store { get; }
        public bool IsDisposed { get; private set; }
        public int RegisteredControllerCount => controllers.Count;

        public LiveShaderGlobalScope(ILiveShaderGlobalStore store = null)
        {
            Store = store ?? UnityGlobalStore.Instance;
            if (!Ledgers.TryGetValue(Store, out var shared))
            {
                shared = new Ledger(Store);
                Ledgers.Add(Store, shared);
            }
            ledger = shared;
            ledger.ScopeCount++;
        }

        /// <summary>Acquire without publishing. The returned writer also serves as exact producer
        /// identity for non-controller native producers (for example a stage timer).</summary>
        public LiveShaderGlobalWriter CreateWriter()
        {
            RequireAlive();
            var writer = new LiveShaderGlobalWriter(this);
            writers.Add(writer);
            return writer;
        }

        public void Register(ShaderParamController controller)
        {
            RequireAlive();
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            if (controllers.ContainsKey(controller)) return;
            if (!controller.gameObject.scene.IsValid())
                throw new ArgumentException("A shader-global producer must be an instantiated scene controller.", nameof(controller));
            var writer = CreateWriter();
            try
            {
                controller.BindLiveWriter(writer); // Captures all currently authored addresses; no publication.
                controllers.Add(controller, writer);
            }
            catch { writer.Dispose(); throw; }
        }

        /// <summary>Stop this instance's opt-in publication before releasing its contributions.
        /// Does not destroy/disable the GameObject. A retired controller cannot fall back to
        /// unleased Update after re-enabling; a new live instance must register before Start.</summary>
        public bool Unregister(ShaderParamController controller)
        {
            if (ReferenceEquals(controller, null) || !controllers.TryGetValue(controller, out var writer)) return false;
            controllers.Remove(controller);
            controller.StopLivePublication(writer);
            writer.Dispose();
            return true;
        }

        public void InitializeEffectTimeScale()
        {
            RequireAlive();
            if (effectTimeScale != null) return;
            var writer = CreateWriter();
            try
            {
                writer.CaptureFloat(EffectTimeScaleId);
                writer.SetFloat(EffectTimeScaleId, NativeDefaultEffectTimeScale);
                effectTimeScale = writer;
            }
            catch { writer.Dispose(); throw; }
        }

        public void SetEffectTimeScale(bool paused)
        {
            RequireAlive();
            if (effectTimeScale == null)
                throw new InvalidOperationException("InitializeEffectTimeScale must acquire the live global before pause publication.");
            // StageController.Pause0x4DADDDE / UpdateEffectStatus0x4DB5707 ->
            // GraphicSettings.SetEffectTimeScale0x49F0210. Repeated operations still publish.
            effectTimeScale.SetFloat(EffectTimeScaleId, paused ? 0f : NativeDefaultEffectTimeScale);
        }

        internal void Capture(LiveShaderGlobalWriter writer, int id, bool vector)
        {
            RequireWriter(writer);
            ledger.Capture(writer, new PropertyKey(id, vector));
        }
        internal void SetFloat(LiveShaderGlobalWriter writer, int id, float value)
        {
            RequireWriter(writer);
            ledger.Publish(writer, new PropertyKey(id, false), () => Store.SetFloat(id, value));
        }
        internal void SetInt(LiveShaderGlobalWriter writer, int id, int value)
        {
            RequireWriter(writer);
            // October Shader.SetGlobalInt0x5D383A0 converts int to float before the SAME
            // float engine setter. Its baseline must remain float, including fractional values.
            ledger.Publish(writer, new PropertyKey(id, false), () => Store.SetInt(id, value));
        }
        internal void SetVector(LiveShaderGlobalWriter writer, int id, Vector4 value)
        {
            RequireWriter(writer);
            ledger.Publish(writer, new PropertyKey(id, true), () => Store.SetVector(id, value));
        }
        internal void Release(LiveShaderGlobalWriter writer)
        {
            if (!writers.Remove(writer)) return;
            writer.Stop();
            try { ledger.Release(new[] { writer }); }
            finally { writer.FinishRelease(); }
        }
        private void RequireWriter(LiveShaderGlobalWriter writer)
        {
            RequireAlive();
            if (writer == null || writer.IsDisposed || !writers.Contains(writer))
                throw new ObjectDisposedException(nameof(LiveShaderGlobalWriter));
        }
        private void RequireAlive()
        {
            if (IsDisposed) throw new ObjectDisposedException(nameof(LiveShaderGlobalScope));
        }
        public void Dispose()
        {
            if (IsDisposed) return;
            IsDisposed = true;
            foreach (var pair in controllers) pair.Key.StopLivePublication(pair.Value);
            controllers.Clear();
            var stopped = new List<LiveShaderGlobalWriter>(writers);
            foreach (var writer in stopped) writer.Stop();
            try { ledger.Release(stopped); } // Remove the entire scope atomically per typed address.
            finally
            {
                foreach (var writer in stopped) writer.FinishRelease();
                writers.Clear(); effectTimeScale = null;
                if (--ledger.ScopeCount == 0) Ledgers.Remove(Store);
            }
        }

        internal readonly struct PropertyKey : IEquatable<PropertyKey>
        {
            internal readonly int Id;
            internal readonly bool Vector;
            internal PropertyKey(int id, bool vector) { Id = id; Vector = vector; }
            public bool Equals(PropertyKey other) => Id == other.Id && Vector == other.Vector;
            public override bool Equals(object value) => value is PropertyKey other && Equals(other);
            public override int GetHashCode() => unchecked(Id * 397 ^ (Vector ? 1 : 0));
        }
        private readonly struct Snapshot
        {
            private readonly Vector4 value;
            private Snapshot(Vector4 value) { this.value = value; }
            internal static Snapshot Read(ILiveShaderGlobalStore store, PropertyKey key) =>
                new Snapshot(key.Vector ? store.GetVector(key.Id) : new Vector4(store.GetFloat(key.Id), 0, 0, 0));
            internal bool EqualsBits(Snapshot other) => Bits(value.x) == Bits(other.value.x)
                && Bits(value.y) == Bits(other.value.y) && Bits(value.z) == Bits(other.value.z) && Bits(value.w) == Bits(other.value.w);
            internal void Restore(ILiveShaderGlobalStore store, PropertyKey key)
            {
                if (key.Vector) store.SetVector(key.Id, value);
                else store.SetFloat(key.Id, value.x);
            }
            private static int Bits(float value) => new FloatBits { Float = value }.Int;
            [StructLayout(LayoutKind.Explicit)]
            private struct FloatBits
            {
                [FieldOffset(0)] internal float Float;
                [FieldOffset(0)] internal int Int;
            }
        }
        private sealed class Publication
        {
            internal readonly LiveShaderGlobalWriter Writer;
            internal Snapshot Value;
            internal LinkedListNode<Publication> Node;
            internal Publication(LiveShaderGlobalWriter writer) { Writer = writer; }
        }
        private sealed class PropertyLease
        {
            internal readonly Dictionary<LiveShaderGlobalWriter, Publication> Owners = new Dictionary<LiveShaderGlobalWriter, Publication>();
            private readonly LinkedList<Publication> order = new LinkedList<Publication>();
            private readonly ILiveShaderGlobalStore store;
            private readonly PropertyKey key;
            private Snapshot baseline, expected;
            internal PropertyLease(ILiveShaderGlobalStore store, PropertyKey key)
            { this.store = store; this.key = key; baseline = expected = Snapshot.Read(store, key); }
            internal void ObserveForeignWrite()
            {
                var current = Snapshot.Read(store, key);
                if (current.EqualsBits(expected)) return;
                // An unleased writer is an ownership barrier. Older live values must never
                // be resurrected over it, even when a live producer writes again later.
                baseline = expected = current;
                foreach (var publication in order) publication.Node = null;
                order.Clear();
            }
            internal void Published(LiveShaderGlobalWriter writer)
            {
                var value = Snapshot.Read(store, key);
                var publication = Owners[writer];
                if (publication.Node != null) order.Remove(publication.Node);
                publication.Value = expected = value;
                publication.Node = order.AddLast(publication);
            }
            private void RemoveOwners(HashSet<LiveShaderGlobalWriter> stopped)
            {
                foreach (var writer in stopped)
                {
                    if (!Owners.TryGetValue(writer, out var publication)) continue;
                    if (publication.Node != null) order.Remove(publication.Node);
                    publication.Node = null;
                    Owners.Remove(writer);
                }
            }
            internal void Abandon(HashSet<LiveShaderGlobalWriter> stopped)
            {
                RemoveOwners(stopped);
                // If a getter/setter failed, no surviving claim is trustworthy. Retain no
                // restore candidates that could later clobber state we could not observe.
                foreach (var publication in order) publication.Node = null;
                order.Clear();
            }
            internal void Remove(HashSet<LiveShaderGlobalWriter> stopped)
            {
                ObserveForeignWrite();
                bool restore = order.Last != null && stopped.Contains(order.Last.Value.Writer);
                RemoveOwners(stopped);
                if (!restore) return;
                var survivor = order.Last != null ? order.Last.Value.Value : baseline;
                survivor.Restore(store, key);
                expected = Snapshot.Read(store, key);
            }
        }
        private sealed class Ledger
        {
            private readonly ILiveShaderGlobalStore store;
            private readonly Dictionary<PropertyKey, PropertyLease> properties = new Dictionary<PropertyKey, PropertyLease>();
            internal int ScopeCount;
            internal Ledger(ILiveShaderGlobalStore store) { this.store = store; }
            internal PropertyLease Capture(LiveShaderGlobalWriter writer, PropertyKey key)
            {
                if (!properties.TryGetValue(key, out var lease))
                { lease = new PropertyLease(store, key); properties.Add(key, lease); }
                if (!lease.Owners.ContainsKey(writer))
                {
                    lease.ObserveForeignWrite();
                    lease.Owners.Add(writer, new Publication(writer));
                    writer.Keys.Add(key);
                }
                return lease;
            }
            internal void Publish(LiveShaderGlobalWriter writer, PropertyKey key, Action write)
            {
                var lease = Capture(writer, key);
                lease.ObserveForeignWrite();
                write();
                lease.Published(writer);
            }
            internal void Release(IReadOnlyList<LiveShaderGlobalWriter> stopped)
            {
                var owners = new HashSet<LiveShaderGlobalWriter>(stopped);
                var keys = new HashSet<PropertyKey>();
                foreach (var writer in stopped) keys.UnionWith(writer.Keys);
                List<Exception> failures = null;
                foreach (var key in keys)
                {
                    if (!properties.TryGetValue(key, out var lease)) continue;
                    try { lease.Remove(owners); }
                    catch (Exception exception)
                    {
                        // Cleanup continues for other properties, but failures are surfaced.
                        if (failures == null) failures = new List<Exception>();
                        failures.Add(exception);
                        lease.Abandon(owners);
                    }
                    finally { if (lease.Owners.Count == 0) properties.Remove(key); }
                }
                if (failures != null) throw new AggregateException("Shader-global restoration failed.", failures);
            }
        }
        private sealed class UnityGlobalStore : ILiveShaderGlobalStore
        {
            internal static readonly UnityGlobalStore Instance = new UnityGlobalStore();
            public float GetFloat(int id) => Shader.GetGlobalFloat(id);
            public Vector4 GetVector(int id) => Shader.GetGlobalVector(id);
            public void SetFloat(int id, float value) => Shader.SetGlobalFloat(id, value);
            public void SetInt(int id, int value) => Shader.SetGlobalInt(id, value);
            public void SetVector(int id, Vector4 value) => Shader.SetGlobalVector(id, value);
        }
    }

    /// <summary>One explicitly owned publisher. Capture methods do not write. Dispose retires all
    /// of this publisher's contributions, including equal-valued writes and indexed scalars.</summary>
    public sealed class LiveShaderGlobalWriter : IDisposable
    {
        private LiveShaderGlobalScope scope;
        internal readonly HashSet<LiveShaderGlobalScope.PropertyKey> Keys = new HashSet<LiveShaderGlobalScope.PropertyKey>();
        internal LiveShaderGlobalScope Scope => scope;
        public bool IsDisposed { get; private set; }
        internal LiveShaderGlobalWriter(LiveShaderGlobalScope scope) { this.scope = scope; }
        private LiveShaderGlobalScope Alive => !IsDisposed && scope != null ? scope : throw new ObjectDisposedException(nameof(LiveShaderGlobalWriter));
        public void CaptureFloat(string name) => CaptureFloat(Shader.PropertyToID(name));
        public void CaptureFloat(int id) => Alive.Capture(this, id, false);
        public void CaptureInt(string name) => CaptureFloat(name);
        public void CaptureInt(int id) => CaptureFloat(id);
        public void CaptureVector(string name) => CaptureVector(Shader.PropertyToID(name));
        public void CaptureVector(int id) => Alive.Capture(this, id, true);
        public void SetFloat(string name, float value) => SetFloat(Shader.PropertyToID(name), value);
        public void SetFloat(int id, float value) => Alive.SetFloat(this, id, value);
        public void SetInt(string name, int value) => SetInt(Shader.PropertyToID(name), value);
        public void SetInt(int id, int value) => Alive.SetInt(this, id, value);
        public void SetVector(string name, Vector4 value) => SetVector(Shader.PropertyToID(name), value);
        public void SetVector(int id, Vector4 value) => Alive.SetVector(this, id, value);
        internal void Stop() { IsDisposed = true; }
        internal void FinishRelease() { scope = null; Keys.Clear(); }
        public void Dispose()
        {
            if (IsDisposed) return;
            scope.Release(this);
        }
    }

    internal sealed class ReferenceIdentity<T> : IEqualityComparer<T> where T : class
    {
        internal static readonly ReferenceIdentity<T> Instance = new ReferenceIdentity<T>();
        public bool Equals(T left, T right) => ReferenceEquals(left, right);
        public int GetHashCode(T value) => RuntimeHelpers.GetHashCode(value);
    }
}
