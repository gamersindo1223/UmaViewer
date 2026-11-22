using System;
using System.Collections.Generic;

namespace Gallop
{
    /// <summary>
    /// Caller-driven spring clock for a fully built character. Acquire after suspending automatic
    /// animation writers; PrepareFrame precedes sampling, SolveFrame follows the final face/formation
    /// pose. No PlayerLoop callbacks, solver conversion, particle rebuilding or pose reset on release.
    /// </summary>
    public sealed class CharacterSpringOwner : IDisposable
    {
        // Exclusive leases prevent an older LIVE/GACHA owner from restoring a newer owner's flags.
        // All operations, like the underlying Unity components, belong on the main thread.
        private static readonly Dictionary<UnityEngine.Object, CharacterSpringOwner> Owners =
            new Dictionary<UnityEngine.Object, CharacterSpringOwner>();

        private sealed class SpringState
        {
            public readonly DynamicBone Spring;
            public readonly bool ExternalClock;
            public bool Prepared;
            public bool PosePending;

            public SpringState(DynamicBone spring)
            {
                Spring = spring;
                ExternalClock = spring.ExternalClock;
            }
        }

        private sealed class NativeState
        {
            public CySpringDataContainer Container;
            public NativeSpringRuntime Runtime;
            public bool ExternalClock, Prepared;
        }

        private static readonly Dictionary<UmaContainerCharacter, CharacterSpringOwner> CharacterOwners =
            new Dictionary<UmaContainerCharacter, CharacterSpringOwner>();
        private NativeState[] _native = Array.Empty<NativeState>();
        private bool _automatic, _ownsNativeWind;
        private readonly SpringState[] _springs;
        private CharacterSpringWindBinding _wind;
        private readonly UmaContainerCharacter _expressionCharacter;
        private readonly Action _afterGatherBeforeWriteback;
        private readonly SkirtController _skirt;
        private readonly bool _skirtExternalClock;
        private bool _owns, _hasTick, _solved, _preparedSkirt;
        private int _tick;

        public bool OwnsClock => _owns;

        public CharacterSpringOwner(UmaContainerCharacter character) : this(character, false) { }

        internal CharacterSpringOwner(UmaContainerCharacter character, bool automatic)
            : this(PrepareAcquisition(character, automatic), character != null ? character.SkirtController : null)
        {
            _expressionCharacter = character;
            _automatic = automatic;
            if (character == null) return;
            try
            {
                if (CharacterOwners.ContainsKey(character))
                    throw new InvalidOperationException("The character already has a spring clock owner.");
                var native = new List<NativeState>();
                if (character.cySpringDataContainers != null)
                {
                    var seen = new HashSet<CySpringDataContainer>();
                    foreach (var container in character.cySpringDataContainers)
                        if (container != null && seen.Add(container) && container.NativeSpring != null && !container.NativeSpring.IsDisposed)
                        {
                            RequireUnowned(container);
                            native.Add(new NativeState { Container = container, Runtime = container.NativeSpring,
                                ExternalClock = container.NativeExternalClock });
                        }
                }
                _native = native.ToArray();
                CharacterOwners.Add(character, this);
                foreach (var state in _native)
                {
                    Owners.Add(state.Container, this);
                    state.Container.NativeExternalClock = true;
                }
            }
            catch { Dispose(); throw; }
        }

        private static IEnumerable<DynamicBone> PrepareAcquisition(UmaContainerCharacter character, bool automatic)
        {
            if (character == null) return null;
            if (CharacterOwners.TryGetValue(character, out var owner))
            {
                if (automatic || !owner._automatic)
                    throw new InvalidOperationException("Dispose the existing explicit character spring owner before handoff.");
                // Explicit LIVE/GACHA clocks may yield an AUTOMATIC lease only. Disposing
                // does not reset particle/node history, rest bindings, or motion wind state.
                owner.Dispose();
            }
            return character.GetComponentsInChildren<DynamicBone>(true);
        }

        public static bool HasOwner(UmaContainerCharacter character)
        {
            if (character == null) return false;
            if (CharacterOwners.ContainsKey(character)) return true;
            foreach (var spring in character.GetComponentsInChildren<DynamicBone>(true))
                if (Owners.ContainsKey(spring)) return true;
            if (character.SkirtController != null && Owners.ContainsKey(character.SkirtController)) return true;
            if (character.cySpringDataContainers != null)
                foreach (var container in character.cySpringDataContainers)
                    if (container != null && Owners.ContainsKey(container)) return true;
            return false;
        }

        public static bool HasOwner(UnityEngine.Object component) => component != null && Owners.ContainsKey(component);
        internal bool IsAutomatic => _automatic;

        /// <summary>
        /// Snapshot every spring, including disabled/inactive and skirt-linked ones. The input must
        /// include the supplied skirt's linked springs. Build/relink the rig before acquisition; do
        /// not replace springs or run another explicit clock until Dispose. Duplicate inputs are safe.
        /// Existing true ExternalClock flags are saved too; their former driver must be suspended.
        /// Overlapping helper leases throw before changing flags; callers must Dispose before handoff.
        /// </summary>
        public CharacterSpringOwner(IEnumerable<DynamicBone> springs, SkirtController skirt = null,
            Action afterGatherBeforeWriteback = null)
        {
            _afterGatherBeforeWriteback = afterGatherBeforeWriteback;
            var states = new List<SpringState>();
            var seen = new HashSet<DynamicBone>();
            if (springs != null)
                foreach (var spring in springs)
                    if (spring != null && seen.Add(spring)) states.Add(new SpringState(spring));
            _springs = states.ToArray();
            _skirt = skirt;
            _skirtExternalClock = skirt != null && skirt.ExternalClock;

            // Finish snapshot/validation before changing flags, including enumeration failures.
            foreach (var state in _springs) RequireUnowned(state.Spring);
            if (_skirt != null) RequireUnowned(_skirt);
            _owns = true;
            try
            {
                foreach (var state in _springs)
                {
                    Owners.Add(state.Spring, this);
                    state.Spring.ExternalClock = true;
                }
                if (_skirt != null)
                {
                    Owners.Add(_skirt, this);
                    _skirt.ExternalClock = true;
                    _skirt.ReleaseClockTickState();
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private static void RequireUnowned(UnityEngine.Object component)
        {
            if (Owners.ContainsKey(component))
                throw new InvalidOperationException("Dispose the existing CharacterSpringOwner before acquiring the same components.");
        }

        private bool Owns(UnityEngine.Object component)
        {
            return Owners.TryGetValue(component, out var owner) && ReferenceEquals(owner, this);
        }

        public void ApplyWind(Gallop.Live.Cutt.LiveCharaWindSample sample)
        {
            if (!_owns || sample == null || sample.Command == Gallop.Live.Cutt.LiveCharaWindCommand.None) return;
            foreach (var state in _native)
                if (Owns(state.Container) && !state.Runtime.IsDisposed)
                {
                    state.Runtime.Wind.Apply(sample, state.Runtime.Part);
                    sample.HasSolverBinding = state.Runtime.Chains.Count != 0 || sample.HasSolverBinding;
                    if (sample.Command == Gallop.Live.Cutt.LiveCharaWindCommand.ApplyNativePayload) _ownsNativeWind = true;
                }
            // Compatibility force adapter only binds explicit legacy DynamicBones. Native
            // containers' DynamicBones lists are empty and never pass through m_Force.
            if (_wind == null && sample.Command == Gallop.Live.Cutt.LiveCharaWindCommand.ApplyNativePayload)
                _wind = CharacterSpringWindBinding.Create(_expressionCharacter);
            _wind?.Apply(sample);
        }

        public void ResetWindTimeline()
        {
            if (!_owns) return;
            _wind?.ResetTimeline();
            foreach (var state in _native) if (Owns(state.Container)) state.Runtime.Wind.ResetTimeline();
            _ownsNativeWind = false;
        }

        // Match DynamicBone.HasUpdateOwner exactly. PhysicsEnabled is deliberately NOT part of
        // ownership: an initialized owner with physics off must not fall through to ordinary solving.
        internal static bool HasEligibleSkirtOwner(DynamicBone spring)
        {
            var owner = spring != null ? spring.UpdateOwner : null;
            return owner != null && owner.isActiveAndEnabled && owner.IsInitialized;
        }

        private bool CanDrive(DynamicBone spring)
        {
            return spring != null && spring.isActiveAndEnabled && Owns(spring);
        }

        private bool CanDriveNative(NativeState state)
        {
            return state.Container != null && state.Container.isActiveAndEnabled && Owns(state.Container) &&
                state.Container.NativeSpring == state.Runtime && !state.Runtime.IsDisposed && state.Runtime.PhysicsEnabled;
        }

        private bool CanDriveSkirt()
        {
            return _skirt != null && _skirt.isActiveAndEnabled && _skirt.IsInitialized &&
                _skirt.PhysicsEnabled && Owns(_skirt);
        }

        /// <summary>
        /// Prepare once per logical tick, not once per Unity frame. Use increasing nonnegative IDs
        /// (SkirtController reserves -1), shared by both phases and fresh across clock handoffs.
        /// Repeated IDs are no-ops; a new sampling/substep, even at zero dt, needs a new ID.
        /// </summary>
        public bool PrepareFrame(int tick)
        {
            if (!_owns) return false;
            if (tick < 0 || (_hasTick && tick < _tick))
                throw new ArgumentOutOfRangeException(nameof(tick), tick, "Logical ticks must be nonnegative and increasing.");
            if (_hasTick && tick == _tick) return false;
            _hasTick = true;
            _tick = tick;
            _solved = false;
            _preparedSkirt = CanDriveSkirt();
            foreach (var state in _native)
            {
                state.Prepared = CanDriveNative(state);
                if (state.Prepared) state.Runtime.PrepareFrame();
            }

            foreach (var state in _springs)
            {
                var spring = state.Spring;
                bool ordinary = !HasEligibleSkirtOwner(spring);
                state.Prepared = CanDrive(spring) && (ordinary || (_preparedSkirt && spring.UpdateOwner == _skirt));
                if (state.Prepared && ordinary) spring.PrepareExternalUpdate();
            }
            // SkirtController.PrepareFrame owns linked preparation; never prepare those twice.
            if (_preparedSkirt && CanDriveSkirt()) _skirt.PrepareFrame(tick);
            return true;
        }

        /// <summary>
        /// Solve only a prepared, unsolved tick. Rebase, when requested, uses the destination pose
        /// without restoring rest transforms (unlike SkirtController.ResetSimulation). Delta is passed
        /// through unchanged; use zero for a seek/presentation-only tick. Repeated/unprepared calls
        /// are no-ops, including a repeated reset request. Invalid dt throws without consuming the
        /// tick. Disposed owners cannot drive anything. The caller controls animation/formation order.
        /// </summary>
        public bool SolveFrame(int tick, float deltaTime, bool resetHistory = false)
        {
            if (!_owns) return false;
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "Timestep must be finite and nonnegative.");
            if (!_hasTick || tick != _tick || _solved) return false;
            // Input-only splice: preserve deferred expression/integration/publication order.
            // Native CySpring setup precedes gathering0x495F1EA/0x4968320.
            _wind?.BeforeSolve(deltaTime, resetHistory);
            _solved = true;

            if (resetHistory)
                foreach (var state in _springs)
                {
                    var spring = state.Spring;
                    if (state.Prepared && CanDrive(spring) && (!HasEligibleSkirtOwner(spring) ||
                        (_preparedSkirt && CanDriveSkirt() && spring.UpdateOwner == _skirt)))
                        spring.ResetParticlesPosition();
                }
            foreach (var state in _native)
                if (state.Prepared && CanDriveNative(state)) state.Runtime.Gather(deltaTime, resetHistory);
            if (deltaTime > 0f && _preparedSkirt && CanDriveSkirt()) _skirt.GatherNativeConstraints(tick);
            foreach (var state in _native)
                if (state.Prepared && CanDriveNative(state)) state.Runtime.Integrate(deltaTime);
            bool deferPose = _native.Length != 0 || _afterGatherBeforeWriteback != null
                || (_expressionCharacter != null && _expressionCharacter.HasTransformExpressions);
            foreach (var state in _springs)
            {
                state.PosePending = false;
                if (state.Prepared && CanDrive(state.Spring) && !HasEligibleSkirtOwner(state.Spring))
                {
                    if (deferPose) state.PosePending = state.Spring.SimulateExternalUpdate(deltaTime, true);
                    else state.Spring.SimulateExternalUpdate(deltaTime);
                }
            }
            if (_preparedSkirt && CanDriveSkirt()) _skirt.SolveFrame(tick, deltaTime, deferPose);
            if (deferPose)
            {
                // Native Begin0x495EE80 gathers before expressions; End0x49601C0 publishes
                // after them. The no-expression path above retains its exact old scheduling.
                try
                {
                    if (_owns)
                    {
                        _expressionCharacter?.ApplyTransformExpressions();
                        _afterGatherBeforeWriteback?.Invoke();
                    }
                }
                finally
                {
                    foreach (var state in _native)
                        if (state.Prepared && CanDriveNative(state)) state.Runtime.PublishPose();
                    foreach (var state in _springs)
                    {
                        if (state.PosePending && CanDrive(state.Spring) && !HasEligibleSkirtOwner(state.Spring))
                            state.Spring.ApplySimulationPose();
                        state.PosePending = false;
                    }
                    if (_preparedSkirt && CanDriveSkirt()) _skirt.PublishDeferredFrame(tick);
                }
            }
            return true;
        }

        /// <summary>
        /// Native warm-up is explicit and bracketted by the same gather/expression/publication
        /// phases. The caller supplies fresh logical IDs, so no Time.frameCount clock is added.
        /// </summary>
        public int WarmUp(ref int tick, float seconds = 1f, Action beforeSample = null)
        {
            if (!_owns || _native.Length == 0) return 0;
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            float fps = _native[0].Runtime.TargetFrameRate;
            int frames = (int)((UnityEngine.Mathf.Approximately(seconds, 0f) ? 1f : seconds) * fps);
            for (int i = 0; i < frames && _owns; ++i)
            {
                PrepareFrame(++tick);
                beforeSample?.Invoke();
                SolveFrame(tick, 1f / fps);
            }
            return frames;
        }

        public int TryRunReservedWarmUp(ref int tick, Action beforeSample = null)
        {
            if (!_owns) return 0;
            int frames = 0;
            float fps = 30f;
            foreach (var state in _native)
                if (CanDriveNative(state))
                {
                    int requested = state.Runtime.BeginWarmUp();
                    if (requested > frames) { frames = requested; fps = state.Runtime.TargetFrameRate; }
                }
            if (frames == 0) return 0;
            for (int i = 0; i < frames && _owns; ++i)
            {
                PrepareFrame(++tick); beforeSample?.Invoke(); SolveFrame(tick, 1f / fps);
            }
            foreach (var state in _native) state.Runtime.CompleteWarmUp();
            return frames;
        }

        public void Dispose()
        {
            if (!_owns) return;
            _owns = false;
            _wind?.Dispose();
            foreach (var state in _native)
            {
                if (!Owns(state.Container)) continue;
                if (_ownsNativeWind) state.Runtime.Wind.EndTimeline();
                if (state.Container != null) state.Container.NativeExternalClock = state.ExternalClock;
                Owners.Remove(state.Container);
            }
            if (!ReferenceEquals(_expressionCharacter, null) &&
                CharacterOwners.TryGetValue(_expressionCharacter, out var characterOwner) && ReferenceEquals(characterOwner, this))
                CharacterOwners.Remove(_expressionCharacter);
            foreach (var state in _springs)
            {
                if (!Owns(state.Spring)) continue;
                // Remove destroyed Unity objects from the lease map too; never dereference them.
                if (state.Spring != null) state.Spring.ExternalClock = state.ExternalClock;
                Owners.Remove(state.Spring);
            }
            if (!ReferenceEquals(_skirt, null) && Owns(_skirt))
            {
                if (_skirt != null) _skirt.ExternalClock = _skirtExternalClock;
                Owners.Remove(_skirt);
            }
        }
    }
}
