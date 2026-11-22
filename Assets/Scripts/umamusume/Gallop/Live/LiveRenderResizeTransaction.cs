using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Gallop.Live
{
    // Viewer ownership adapter, not a new native resolution policy. Native dimensions and
    // formats are prepared by each producer; no old images are released until every commit.
    public interface ILiveRenderResizeTransaction : IDisposable
    {
        bool HasChanges { get; }
        void Validate();
        void Commit();
        void Rollback();
        void Complete();
    }

    public interface ILiveRenderResizeTransactionGroup
    {
        IReadOnlyList<ILiveRenderResizeTransaction> Children { get; }
    }

    public enum LiveRenderResizeOperation { Validate, Commit, Rollback, Complete, Dispose }

    public static class LiveRenderResizeTransaction
    {
        private sealed class Identity : IEqualityComparer<ILiveRenderResizeTransaction>
        {
            public bool Equals(ILiveRenderResizeTransaction a, ILiveRenderResizeTransaction b) => ReferenceEquals(a, b);
            public int GetHashCode(ILiveRenderResizeTransaction value) => RuntimeHelpers.GetHashCode(value);
        }
        private sealed class Reservation
        {
            internal readonly Dictionary<ILiveRenderResizeTransaction, HashSet<ILiveRenderResizeTransaction>> Children
                = new Dictionary<ILiveRenderResizeTransaction, HashSet<ILiveRenderResizeTransaction>>(Comparer);
        }
        private sealed class Invocation
        {
            internal Reservation Group;
            internal ILiveRenderResizeTransaction Participant;
            internal LiveRenderResizeOperation Operation;
            internal bool Entered;
        }
        private static readonly Identity Comparer = new Identity();
        private static readonly Dictionary<ILiveRenderResizeTransaction, Reservation> Reserved
            = new Dictionary<ILiveRenderResizeTransaction, Reservation>(Comparer);
        [ThreadStatic] private static Invocation invocation;

        // A callback on a later participant must not Complete an earlier participant whose
        // Commit has already returned. Local busy flags alone cannot protect that interval.
        public static void AssertParticipantOperation(ILiveRenderResizeTransaction participant, LiveRenderResizeOperation operation)
        {
            if (participant == null) throw new ArgumentNullException(nameof(participant));
            Reservation group;
            lock (Reserved) if (!Reserved.TryGetValue(participant, out group)) return;
            var current = invocation;
            if (current == null || !ReferenceEquals(current.Group, group) || !ReferenceEquals(current.Participant, participant)
                || current.Operation != operation || current.Entered)
                throw new InvalidOperationException("A reserved resize participant can only be advanced by its transaction coordinator.");
            current.Entered = true;
        }

        public static void RunChild(ILiveRenderResizeTransaction parent, ILiveRenderResizeTransaction child, LiveRenderResizeOperation operation)
        {
            if (parent == null || child == null) throw new ArgumentNullException("Resize parent and child are required.");
            Reservation group;
            lock (Reserved) Reserved.TryGetValue(parent, out group);
            if (group == null)
            {
                if (!(parent is ILiveRenderResizeTransactionGroup children) || !Contains(children.Children, child))
                    throw new InvalidOperationException("The resize token does not own this child.");
                Invoke(child, operation);
                return;
            }
            var current = invocation;
            if (current == null || !ReferenceEquals(current.Group, group) || !ReferenceEquals(current.Participant, parent)
                || !current.Entered || !group.Children[parent].Contains(child) || !AllowsChild(current.Operation, operation))
                throw new InvalidOperationException("Child resize dispatch is outside its parent's active lifecycle operation.");
            Dispatch(group, child, operation);
        }
        private static bool Contains(IReadOnlyList<ILiveRenderResizeTransaction> values, ILiveRenderResizeTransaction value)
        {
            if (values == null) return false;
            for (int i = 0; i < values.Count; i++) if (ReferenceEquals(values[i], value)) return true;
            return false;
        }
        private static bool AllowsChild(LiveRenderResizeOperation parent, LiveRenderResizeOperation child)
            => parent == child || parent == LiveRenderResizeOperation.Commit && child == LiveRenderResizeOperation.Validate
                || parent == LiveRenderResizeOperation.Dispose && child == LiveRenderResizeOperation.Rollback;

        private static Reservation Reserve(IReadOnlyList<ILiveRenderResizeTransaction> roots)
        {
            var group = new Reservation();
            void Add(ILiveRenderResizeTransaction participant)
            {
                if (participant == null) throw new ArgumentException("Missing resize participant.", nameof(roots));
                if (group.Children.ContainsKey(participant)) throw new InvalidOperationException("Resize participants cannot be repeated or cyclic.");
                var children = new HashSet<ILiveRenderResizeTransaction>(Comparer);
                group.Children.Add(participant, children);
                if (!(participant is ILiveRenderResizeTransactionGroup parent)) return;
                if (parent.Children == null) throw new InvalidOperationException("Resize child inventory is unavailable.");
                foreach (var child in parent.Children) { Add(child); children.Add(child); }
            }
            foreach (var root in roots) Add(root);
            lock (Reserved)
            {
                foreach (var participant in group.Children.Keys)
                    if (Reserved.ContainsKey(participant)) throw new InvalidOperationException("A resize participant is already reserved by another transaction.");
                foreach (var participant in group.Children.Keys) Reserved.Add(participant, group);
            }
            return group;
        }
        private static void Dispatch(Reservation group, ILiveRenderResizeTransaction participant, LiveRenderResizeOperation operation)
        {
            var previous = invocation;
            invocation = new Invocation { Group = group, Participant = participant, Operation = operation };
            try { Invoke(participant, operation); }
            finally { invocation = previous; }
        }
        private static void Invoke(ILiveRenderResizeTransaction participant, LiveRenderResizeOperation operation)
        {
            switch (operation)
            {
                case LiveRenderResizeOperation.Validate: participant.Validate(); break;
                case LiveRenderResizeOperation.Commit: participant.Commit(); break;
                case LiveRenderResizeOperation.Rollback: participant.Rollback(); break;
                case LiveRenderResizeOperation.Complete: participant.Complete(); break;
                case LiveRenderResizeOperation.Dispose: participant.Dispose(); break;
                default: throw new ArgumentOutOfRangeException(nameof(operation));
            }
        }

        public static bool Apply(params ILiveRenderResizeTransaction[] transactions)
        {
            if (transactions == null) throw new ArgumentNullException(nameof(transactions));
            var participants = (ILiveRenderResizeTransaction[])transactions.Clone();
            // Reservation failure leaves any already-owned transaction alone. The caller still
            // owns its prepared tokens; using scopes release new tokens that were never admitted.
            var group = Reserve(participants);
            try
            {
                bool changed = false;
                int attempted = -1;
                try
                {
                    foreach (var participant in participants)
                    {
                        Dispatch(group, participant, LiveRenderResizeOperation.Validate);
                        changed |= participant.HasChanges;
                    }
                    for (int i = 0; i < participants.Length; i++)
                    {
                        attempted = i;
                        Dispatch(group, participants[i], LiveRenderResizeOperation.Commit);
                    }
                }
                catch (Exception failure)
                {
                    var failures = new List<Exception> { failure };
                    for (int i = attempted; i >= 0; i--)
                        try { Dispatch(group, participants[i], LiveRenderResizeOperation.Rollback); }
                        catch (Exception rollback) { failures.Add(rollback); }
                    foreach (var participant in participants)
                        try { Dispatch(group, participant, LiveRenderResizeOperation.Dispose); }
                        catch (Exception cleanup) { failures.Add(cleanup); }
                    if (failures.Count > 1) throw new AggregateException("Render resize failed during rollback.", failures);
                    throw;
                }
                // Complete may retire old resources, never publish additional camera/material state.
                // Once retirement starts, a failure cannot be disguised as a successful rollback.
                var completionFailures = new List<Exception>();
                foreach (var participant in participants)
                    try { Dispatch(group, participant, LiveRenderResizeOperation.Complete); }
                    catch (Exception failure) { completionFailures.Add(failure); }
                foreach (var participant in participants)
                    try { Dispatch(group, participant, LiveRenderResizeOperation.Dispose); }
                    catch (Exception failure) { completionFailures.Add(failure); }
                if (completionFailures.Count != 0) throw new AggregateException("Render resize retirement failed.", completionFailures);
                return changed;
            }
            finally
            {
                lock (Reserved)
                    foreach (var participant in group.Children.Keys)
                        if (Reserved.TryGetValue(participant, out var current) && ReferenceEquals(current, group)) Reserved.Remove(participant);
            }
        }
    }
}
