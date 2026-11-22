using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    public interface ILiveNativeSystemTextTarget : IDisposable
    {
        void Begin();
        void StartSubMotion(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame);
        void StartFace(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame);
        void Sample(LiveNativeSystemTextFrame frame);
        void StopFacial();
        void Reset();
    }

    public interface ILiveNativeSystemTextTweenTarget
    {
        // Re-publish only the already accepted tail tween after Late/Manual clock dispatch.
        // Never re-sample face/lip/body or replay a dynamics state transition in this phase.
        void SampleTween(LiveNativeSystemTextFrame frame);
    }

    /// <summary>
    /// One actor, all reserved outfits. Accept only latches the timeline payload; SampleAccepted
    /// runs after the body's sampler and before spring gathering. No autonomous Update/clock.
    /// </summary>
    public sealed class LiveNativeSystemTextOwner : IDisposable
    {
        readonly LiveNativeSystemTextResources resources;
        readonly ILiveNativeSystemTextTarget[] targets;
        LiveNativeSystemTextFrame pending, previous;
        bool hasPending, hasPrevious, active, disposed, ownsFace, ownsEar, resetPending;
        public bool IsActive => active;
        public bool HasAcceptedOverride => hasPending && pending.UseOverrideFacialMotion;
        public bool OwnsFace => HasAcceptedOverride && active && ownsFace;
        public bool OwnsEyeTrace => HasAcceptedOverride && active;
        public bool OwnsCheek => HasAcceptedOverride && active;
        public bool OwnsEar => HasAcceptedOverride && active && ownsEar;
        public bool OwnsTail => HasAcceptedOverride && active && LiveNativeSystemTextResources.TailPath(pending.Selected) != null;
        public FaceDrivenKeyTarget.FacialUpdateMask FacialMask =>
            (OwnsFace ? FaceDrivenKeyTarget.FacialUpdateMask.Face : 0)
            | (OwnsEar ? FaceDrivenKeyTarget.FacialUpdateMask.Ear : 0)
            | (OwnsEyeTrace ? FaceDrivenKeyTarget.FacialUpdateMask.EyeTrace : 0)
            | (OwnsCheek ? FaceDrivenKeyTarget.FacialUpdateMask.Cheek : 0);
        public int ModelCount => targets.Length;

        public static void ValidateReservedModels(IReadOnlyList<LiveLoadedModelParts> reservedModels)
        {
            if (reservedModels == null || reservedModels.Count == 0)
                throw new ArgumentException("Every ordered reserved model is required.", nameof(reservedModels));
            var containers = new HashSet<UmaContainerCharacter>();
            var faces = new HashSet<FaceDrivenKeyTarget>();
            for (int outfit = 0; outfit < reservedModels.Count; outfit++)
            {
                var parts = reservedModels[outfit];
                if (parts == null || parts.IsDisposed || parts.Plan == null || parts.Container == null
                    || !ReferenceEquals(parts.Container.NativeLiveParts, parts)
                    || parts.Materials == null || !parts.Materials.IsAlive
                    || parts.Container.FaceDrivenKeyTarget == null
                    || !ReferenceEquals(parts.Container.FaceDrivenKeyTarget.Container, parts.Container)
                    || !containers.Add(parts.Container) || !faces.Add(parts.Container.FaceDrivenKeyTarget))
                    throw new InvalidOperationException("Native system-text reserved model is missing, released, or shared at outfit " + outfit);
            }
        }
        public static LiveNativeSystemTextOwner Create(LiveNativeSystemTextResources resources,
            IReadOnlyList<LiveLoadedModelParts> reservedModels,
            Func<LiveLoadedModelParts, ILiveNativeSystemTextTarget> createTarget)
        {
            if (resources == null) throw new ArgumentNullException(nameof(resources));
            if (createTarget == null) throw new ArgumentNullException(nameof(createTarget));
            ValidateReservedModels(reservedModels); // Do not allocate the first target if the second outfit is damaged.
            var created = new List<ILiveNativeSystemTextTarget>();
            try
            {
                foreach (var model in reservedModels)
                {
                    var target = createTarget(model);
                    if (target == null || created.Contains(target))
                        throw new InvalidOperationException("The native system-text factory must return a distinct target for every outfit.");
                    created.Add(target);
                }
                return new LiveNativeSystemTextOwner(resources, created);
            }
            catch (Exception startup)
            {
                var failures = new List<Exception> { startup };
                for (int i = created.Count - 1; i >= 0; i--)
                    try { created[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (failures.Count > 1) throw new AggregateException("Native system-text model creation and rollback failed.", failures);
                throw;
            }
        }
        public LiveNativeSystemTextOwner(LiveNativeSystemTextResources resources, IEnumerable<ILiveNativeSystemTextTarget> reservedModels)
        {
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            if (reservedModels == null) throw new ArgumentNullException(nameof(reservedModels));
            var list = new List<ILiveNativeSystemTextTarget>();
            foreach (var model in reservedModels)
            {
                if (model == null || list.Contains(model)) throw new ArgumentException("Distinct reserved model owners are required.", nameof(reservedModels));
                list.Add(model);
            }
            if (list.Count == 0) throw new ArgumentException("The actor has no reserved models.", nameof(reservedModels));
            targets = list.ToArray();
        }
        public void Accept(LiveNativeSystemTextFrame frame)
        {
            RequireAlive();
            if (frame.Text == null || frame.Primary == null || frame.Selected == null || frame.SequenceToken == null)
                throw new ArgumentException("A complete native system-text payload is required.", nameof(frame));
            pending = frame; hasPending = true;
        }
        public void Apply(LiveNativeSystemTextFrame frame) { Accept(frame); SampleAccepted(); }
        public void SampleAccepted()
        {
            RequireAlive(); if (!hasPending) return;
            var frame = pending;
            if (!frame.UseOverrideFacialMotion)
            {
                // Generated common0x57721D0: false stops facial once; NO
                // PlaySystemTextSubMotion even when the master contains ear/tail names.
                bool stop = active;
                active = ownsFace = ownsEar = false; previous = frame; hasPrevious = true;
                if (stop)
                {
                    resetPending = true;
                    var failures = new List<Exception>();
                    for (int i = targets.Length - 1; i >= 0; i--)
                        try { targets[i].StopFacial(); } catch (Exception cleanup) { failures.Add(cleanup); }
                    if (failures.Count != 0) throw new AggregateException("Native system-text facial stop failed.", failures);
                }
                return;
            }
            bool restart = !active || !hasPrevious || !ReferenceEquals(previous.SequenceToken, frame.SequenceToken)
                || previous.Text.VoiceId != frame.Text.VoiceId || previous.MotionCharacterId != frame.MotionCharacterId
                || frame.DirectorTime < previous.DirectorTime || frame.MotionTime < previous.MotionTime;
            bool change = restart || previous.IsSecond != frame.IsSecond || previous.Selected.Id != frame.Selected.Id;
            try
            {
                // Resolve before mutating ANY model. A failed resource also retires all
                // pending masks, so the old actor cannot remain a half-admitted owner.
                var selected = resources.Resolve(frame.Text.VoiceId, frame.Selected, frame.MotionCharacterId, frame.IsSecond);
                var primary = restart && frame.IsSecond
                    ? resources.Resolve(frame.Text.VoiceId, frame.Primary, frame.MotionCharacterId, false) : null;
                bool nextFace = !restart && ownsFace;
                bool nextEar = !restart && ownsEar;
                if (selected.Ear != null || primary?.Ear != null) nextEar = true;
                if (selected.Preset != null || selected.Face != null || primary?.Preset != null || primary?.Face != null) nextFace = true;
                if (restart)
                {
                    if (active || resetPending)
                    {
                        var failures = new List<Exception>();
                        ResetTargets(failures);
                        if (failures.Count != 0) throw new AggregateException("Native system-text restart reset failed.", failures);
                    }
                    resetPending = false;
                    foreach (var target in targets) target.Begin();
                    // A direct seek into secondary still needs the authored primary source
                    // pose at the actual switch, not a base pose or prior unrelated outfit.
                    if (frame.IsSecond)
                    {
                        var atSwitch = frame.PrimaryAt(frame.SecondaryStartTime);
                        foreach (var target in targets)
                        {
                            target.StartSubMotion(primary, atSwitch);
                            target.StartFace(primary, atSwitch);
                            target.Sample(atSwitch);
                        }
                    }
                }
                if (change)
                    foreach (var target in targets)
                    {
                        // 0x5772248 precedes0x5772289 for each native model.
                        target.StartSubMotion(selected, frame);
                        target.StartFace(selected, frame);
                    }
                foreach (var target in targets) target.Sample(frame);
                ownsFace = nextFace; ownsEar = nextEar;
                active = true; previous = frame; hasPrevious = true;
            }
            catch (Exception sampling)
            {
                var failures = new List<Exception> { sampling };
                ClearState(); ResetTargets(failures);
                if (failures.Count > 1) throw new AggregateException("Native system-text sampling and rollback failed.", failures);
                throw;
            }
        }
        public void SampleAcceptedTween()
        {
            RequireAlive();
            if (!active || !HasAcceptedOverride) return;
            foreach (var target in targets)
                if (target is ILiveNativeSystemTextTweenTarget tween) tween.SampleTween(pending);
        }
        void ClearState()
        {
            active = hasPending = hasPrevious = ownsFace = ownsEar = resetPending = false;
            pending = previous = default;
        }
        void ResetTargets(List<Exception> failures)
        {
            for (int i = targets.Length - 1; i >= 0; i--)
                try { targets[i].Reset(); } catch (Exception cleanup) { failures.Add(cleanup); }
        }
        public void Reset()
        {
            if (disposed) return;
            ClearState();
            var failures = new List<Exception>(); ResetTargets(failures);
            if (failures.Count != 0) throw new AggregateException("Native system-text actor reset failed.", failures);
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeSystemTextOwner)); }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; ClearState();
            var failures = new List<Exception>();
            for (int i = targets.Length - 1; i >= 0; i--)
                try { targets[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            // The session owns the shared resource library; targets only borrow it.
            if (failures.Count != 0) throw new AggregateException("Native system-text actor teardown failed.", failures);
        }
    }

    /// <summary>
    /// Exact native eye-trace operations bound to the model's real eye owner. Requiring
    /// actual operations prevents a default-false provider or preview angle/camera fallback.
    /// Store/restore covers the native StateParameter, not just the current eye morph.
    /// </summary>
    public sealed class LiveNativeSystemTextEyeTraceBinding
    {
        readonly Func<object> store;
        readonly Action<object> restore;
        readonly Action resetTarget, clearDuration, zeroDuration;
        readonly Action<float> horizontal, vertical, delay;
        readonly Action<bool> setDefault;
        object saved;
        bool active;
        public LiveNativeSystemTextEyeTraceBinding(Func<object> store, Action<object> restore,
            Action resetTarget, Action<float> horizontal, Action<float> vertical, Action<float> delay,
            Action<bool> setDefault, Action clearDuration, Action zeroDuration)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            this.restore = restore ?? throw new ArgumentNullException(nameof(restore));
            this.resetTarget = resetTarget ?? throw new ArgumentNullException(nameof(resetTarget));
            this.horizontal = horizontal ?? throw new ArgumentNullException(nameof(horizontal));
            this.vertical = vertical ?? throw new ArgumentNullException(nameof(vertical));
            this.delay = delay ?? throw new ArgumentNullException(nameof(delay));
            this.setDefault = setDefault ?? throw new ArgumentNullException(nameof(setDefault));
            this.clearDuration = clearDuration ?? throw new ArgumentNullException(nameof(clearDuration));
            this.zeroDuration = zeroDuration ?? throw new ArgumentNullException(nameof(zeroDuration));
        }
        public void Begin()
        {
            if (active) return;
            saved = store(); active = true;
            // BeginSystemTextFacial0x4D8C140: reset target + rates, delay0.85.
            try { resetTarget(); horizontal(0f); vertical(0f); delay(.85f); }
            catch { Stop(); throw; }
        }
        public void Start(LiveNativeSystemTextFrame frame)
        {
            setDefault(frame.EyeDefault);
            if (frame.ClearEyeTraceDuration) clearDuration(); else zeroDuration();
        }
        public void Sample(LiveNativeSystemTextFrame frame)
        {
            // UpdateFacialMotionSystemText0x4D8F597 reapplies zero duration only when !smooth.
            if (!frame.EyeTraceSmoothness) zeroDuration();
        }
        public void Stop()
        {
            if (!active) return;
            active = false; var state = saved; saved = null; restore(state);
        }
    }
}
