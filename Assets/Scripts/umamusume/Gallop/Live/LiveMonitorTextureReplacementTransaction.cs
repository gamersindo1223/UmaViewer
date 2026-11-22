using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    public sealed partial class LiveMonitorBinding
    {
        private sealed class FreshReplacement
        {
            internal readonly Texture Before, After;
            internal FreshReplacement(Texture before, Texture after) { Before = before; After = after; }
        }
        [ThreadStatic] private static FreshReplacement freshReplacement;

        // Opaque identity-replacement callbacks have an inverse only when after is a fresh,
        // unpublished allocation. A null destination always needs an exact transactional adapter.
        public static ILiveRenderResizeTransaction PrepareReplacement(LiveMonitorSourceContext context,
            Texture before, Texture after, bool replacementIsFresh = false)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            var previous = freshReplacement;
            freshReplacement = replacementIsFresh ? new FreshReplacement(before, after) : null;
            try { return PrepareCaptured(context.PrepareTextureReplacement, context.ReplaceTexture, before, after); }
            finally { freshReplacement = previous; }
        }
        private static ILiveRenderResizeTransaction PrepareCaptured(Func<Texture, Texture, ILiveRenderResizeTransaction> prepare,
            Action<Texture, Texture> replace, Texture before, Texture after)
        {
            if (prepare != null)
                return prepare(before, after) ?? throw new InvalidOperationException("Monitor texture preparation returned no transaction.");
            bool fresh = freshReplacement != null && ReferenceEquals(freshReplacement.Before, before)
                && ReferenceEquals(freshReplacement.After, after);
            return new CallbackReplacementTransaction(replace, before, after, fresh);
        }
        private ILiveRenderResizeTransaction PrepareTextureReplacement(Texture before, Texture after)
        {
            if (disposed) return PrepareCaptured(previousPrepare, previousReplace, before, after);
            if (operating || replacementOperations != 0)
                throw new InvalidOperationException("Monitor callbacks cannot prepare another texture replacement.");
            return new TextureReplacementTransaction(this, before, after);
        }

        private sealed class TextureSlot
        {
            internal RendererMaterialLease Shared;
            internal Material Material;
            internal string Property;
            internal Texture Original, Applied;
            internal bool IsOwned => Shared.IsAlive && Shared.Material == Material && Material.HasProperty(Property);
        }

        private sealed class TextureReplacementTransaction : ILiveRenderResizeTransaction, ILiveRenderResizeTransactionGroup
        {
            private readonly LiveMonitorBinding owner;
            private readonly Action<Texture, Texture> installedReplace;
            private readonly Func<Texture, Texture, ILiveRenderResizeTransaction> installedPrepare;
            private readonly List<TextureSlot> slots = new List<TextureSlot>(), attempted = new List<TextureSlot>();
            private readonly ILiveRenderResizeTransaction previous;
            private bool committed, commitSucceeded, completed, rolledBack, disposed, operating, previousAttempted;
            public bool HasChanges { get; }
            public IReadOnlyList<ILiveRenderResizeTransaction> Children { get; } = Array.Empty<ILiveRenderResizeTransaction>();

            internal TextureReplacementTransaction(LiveMonitorBinding owner, Texture before, Texture after)
            {
                this.owner = owner;
                installedReplace = owner.context.ReplaceTexture; installedPrepare = owner.context.PrepareTextureReplacement;
                owner.replacements.Add(this); owner.replacementOperations++;
                try
                {
                    // Snapshot only this binding's live shared leases. Consumer groups cache metadata
                    // and source indices, never Texture values; there is no second texture cache to undo.
                    var seen = new HashSet<(Material material, string property)>();
                    if (before != null && before != after)
                        foreach (var lease in owner.leases)
                        {
                            if (!lease.Shared.IsAlive) continue;
                            var material = lease.Owned;
                            foreach (var property in material.GetTexturePropertyNames())
                            {
                                var original = material.GetTexture(property);
                                if (original == before && seen.Add((material, property)))
                                    slots.Add(new TextureSlot { Shared = lease.Shared, Material = material, Property = property,
                                        Original = original, Applied = after });
                            }
                        }
                    if (owner.previousPrepare != null || owner.previousReplace != null)
                    {
                        previous = PrepareCaptured(owner.previousPrepare, owner.previousReplace, before, after);
                        Children = Array.AsReadOnly(new[] { previous });
                    }
                    HasChanges = slots.Count != 0 || previous != null && previous.HasChanges;
                    ValidateOwnership(); ValidateSlots();
                }
                catch (Exception failure)
                {
                    try { previous?.Dispose(); }
                    catch (Exception cleanup) { throw new AggregateException("Monitor replacement preparation cleanup failed.", failure, cleanup); }
                    finally { disposed = true; owner.replacements.Remove(this); }
                    throw;
                }
                finally { owner.replacementOperations--; }
            }

            private void Begin(LiveRenderResizeOperation operation)
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, operation);
                if (operating || owner.replacementOperations != 0)
                    throw new InvalidOperationException("Monitor replacement callbacks cannot advance their own or sibling tokens.");
                operating = true; owner.replacementOperations++;
            }
            private void End() { owner.replacementOperations--; operating = false; }
            private void ValidateOwnership()
            {
                if (owner.disposed || !owner.replacements.Contains(this)
                    || !ReferenceEquals(owner.context.ReplaceTexture, installedReplace)
                    || !ReferenceEquals(owner.context.PrepareTextureReplacement, installedPrepare))
                    throw new InvalidOperationException("Monitor texture replacement lost its binding or callback ownership.");
            }
            private void ValidateSlots()
            {
                foreach (var slot in slots)
                    if (!slot.IsOwned || slot.Original == null || !ReferenceEquals(slot.Applied, null) && slot.Applied == null
                        || slot.Material.GetTexture(slot.Property) != slot.Original)
                        throw new InvalidOperationException("Monitor material texture changed while replacement was prepared.");
            }
            private void ValidateCore()
            {
                if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Monitor texture replacement is not prepared.");
                ValidateOwnership(); ValidateSlots();
                if (previous != null) LiveRenderResizeTransaction.RunChild(this, previous, LiveRenderResizeOperation.Validate);
                ValidateOwnership(); ValidateSlots();
            }
            public void Validate()
            {
                Begin(LiveRenderResizeOperation.Validate);
                try { ValidateCore(); }
                finally { End(); }
            }
            public void Commit()
            {
                Begin(LiveRenderResizeOperation.Commit);
                try
                {
                    ValidateCore(); committed = true;
                    if (previous != null)
                    {
                        previousAttempted = true;
                        LiveRenderResizeTransaction.RunChild(this, previous, LiveRenderResizeOperation.Commit);
                    }
                    ValidateOwnership();
                    foreach (var slot in slots)
                    {
                        if (!slot.IsOwned) throw new InvalidOperationException("Monitor material lease changed during replacement.");
                        var current = slot.Material.GetTexture(slot.Property);
                        // An earlier binding in this chain may share the very same material lease.
                        // It owns that write and its rollback; never journal an unattempted write here.
                        if (current == slot.Applied) continue;
                        if (current != slot.Original) throw new InvalidOperationException("Monitor texture acquired a foreign replacement during commit.");
                        attempted.Add(slot);
                        slot.Material.SetTexture(slot.Property, slot.Applied);
                    }
                    commitSucceeded = true;
                }
                finally { End(); }
            }
            private void RollbackCore()
            {
                if (disposed || completed || rolledBack) return;
                rolledBack = true;
                var failures = new List<Exception>();
                for (int i = attempted.Count - 1; i >= 0; i--)
                {
                    var slot = attempted[i];
                    try
                    {
                        if (slot.IsOwned && slot.Material.GetTexture(slot.Property) == slot.Applied)
                            slot.Material.SetTexture(slot.Property, slot.Original);
                    }
                    catch (Exception failure) { failures.Add(failure); }
                }
                attempted.Clear();
                if (previousAttempted)
                {
                    previousAttempted = false;
                    try { LiveRenderResizeTransaction.RunChild(this, previous, LiveRenderResizeOperation.Rollback); }
                    catch (Exception failure) { failures.Add(failure); }
                }
                if (failures.Count != 0) throw new AggregateException("Monitor texture replacement rollback failed.", failures);
            }
            public void Rollback()
            {
                Begin(LiveRenderResizeOperation.Rollback);
                try { RollbackCore(); }
                finally { End(); }
            }
            public void Complete()
            {
                Begin(LiveRenderResizeOperation.Complete);
                try
                {
                    if (disposed || completed || rolledBack || !commitSucceeded) throw new InvalidOperationException("Monitor texture replacement was not committed.");
                    completed = true;
                    if (previous != null) LiveRenderResizeTransaction.RunChild(this, previous, LiveRenderResizeOperation.Complete);
                }
                finally { End(); }
            }
            public void Dispose()
            {
                Begin(LiveRenderResizeOperation.Dispose);
                try
                {
                    if (disposed) return;
                    var failures = new List<Exception>();
                    try { if (!completed) RollbackCore(); }
                    catch (Exception failure) { failures.Add(failure); }
                    if (previous != null)
                        try { LiveRenderResizeTransaction.RunChild(this, previous, LiveRenderResizeOperation.Dispose); }
                        catch (Exception failure) { failures.Add(failure); }
                    disposed = true; owner.replacements.Remove(this);
                    slots.Clear(); attempted.Clear();
                    if (failures.Count != 0) throw new AggregateException("Monitor texture replacement cleanup failed.", failures);
                }
                finally { End(); }
            }
        }

        private sealed class CallbackReplacementTransaction : ILiveRenderResizeTransaction
        {
            private readonly Action<Texture, Texture> replace;
            private readonly Texture before, after;
            private bool committed, commitSucceeded, completed, rolledBack, disposed, operating, attempted;
            public bool HasChanges { get; }
            internal CallbackReplacementTransaction(Action<Texture, Texture> replace, Texture before, Texture after, bool fresh)
            {
                this.replace = replace; this.before = before; this.after = after;
                HasChanges = replace != null && before != after;
                if (HasChanges && (before == null || after == null || !fresh))
                    throw new InvalidOperationException("Opaque monitor texture replacement requires non-null old/new and an explicitly fresh target, or a transactional adapter.");
            }
            private void Begin(LiveRenderResizeOperation operation)
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, operation);
                if (operating) throw new InvalidOperationException("Monitor replacement callbacks cannot advance their own token.");
                operating = true;
            }
            private void ValidateCore()
            {
                if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Monitor callback replacement is not prepared.");
                if (HasChanges && (before == null || after == null)) throw new InvalidOperationException("Monitor callback replacement texture was destroyed.");
            }
            public void Validate()
            {
                Begin(LiveRenderResizeOperation.Validate);
                try { ValidateCore(); }
                finally { operating = false; }
            }
            public void Commit()
            {
                Begin(LiveRenderResizeOperation.Commit);
                try
                {
                    ValidateCore(); committed = true;
                    if (HasChanges) { attempted = true; replace(before, after); }
                    commitSucceeded = true;
                }
                finally { operating = false; }
            }
            private void RollbackCore()
            {
                if (disposed || completed || rolledBack) return;
                rolledBack = true;
                if (attempted)
                {
                    attempted = false;
                    if (before == null || after == null) throw new InvalidOperationException("A destroyed monitor callback texture has no safe inverse.");
                    replace(after, before);
                }
            }
            public void Rollback()
            {
                Begin(LiveRenderResizeOperation.Rollback);
                try { RollbackCore(); }
                finally { operating = false; }
            }
            public void Complete()
            {
                Begin(LiveRenderResizeOperation.Complete);
                try
                {
                    if (disposed || completed || rolledBack || !commitSucceeded) throw new InvalidOperationException("Monitor callback replacement was not committed.");
                    completed = true;
                }
                finally { operating = false; }
            }
            public void Dispose()
            {
                Begin(LiveRenderResizeOperation.Dispose);
                try
                {
                    if (disposed) return;
                    try { if (!completed) RollbackCore(); }
                    finally { disposed = true; }
                }
                finally { operating = false; }
            }
        }
    }
}
