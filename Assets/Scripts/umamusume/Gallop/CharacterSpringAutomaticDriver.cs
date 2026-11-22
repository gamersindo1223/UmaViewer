using System;
using UnityEngine;

namespace Gallop
{
    /// <summary>
    /// Ordinary native-rig clock. Install only after merge, physics and facial initialization.
    /// Explicit LIVE/GACHA CharacterSpringOwner acquisition releases this automatic lease
    /// without resetting simulation history. Legacy-only characters are not migrated here.
    /// </summary>
    [DefaultExecutionOrder(-10001)]
    public sealed class CharacterSpringAutomaticDriver : MonoBehaviour
    {
        private UmaContainerCharacter _character;
        private CharacterSpringOwner _owner;
        private CharacterSpringAutomaticLateUpdate _late;
        private int _tick;
        private bool _prepared;
        public bool OwnsClock => _owner != null && _owner.OwnsClock;

        public static CharacterSpringAutomaticDriver Install(UmaContainerCharacter character)
        {
            if (character == null) throw new ArgumentNullException(nameof(character));
            bool native = false;
            if (character.cySpringDataContainers != null)
                foreach (var container in character.cySpringDataContainers)
                    if (container != null && container.NativeSpring != null && !container.NativeSpring.IsDisposed) { native = true; break; }
            if (!native) return null;
            var driver = character.GetComponent<CharacterSpringAutomaticDriver>();
            if (driver == null) driver = character.gameObject.AddComponent<CharacterSpringAutomaticDriver>();
            driver._character = character;
            if (driver._late == null)
            {
                driver._late = character.gameObject.AddComponent<CharacterSpringAutomaticLateUpdate>();
                driver._late.Driver = driver;
            }
            driver.enabled = true;
            return driver;
        }

        public bool PrepareAutomaticFrame()
        {
            _prepared = false;
            if (_character == null || !isActiveAndEnabled || _character.ExternalAnimationClock)
            {
                ReleaseClock(); return false;
            }
            if (_owner != null && !_owner.OwnsClock) _owner = null;
            // A partial component lease also blocks acquisition: never clock one container
            // while another part of this character belongs to an explicit owner.
            if (_owner == null)
            {
                if (CharacterSpringOwner.HasOwner(_character)) return false;
                _owner = new CharacterSpringOwner(_character, true);
                _tick = 0;
            }
            _owner.TryRunReservedWarmUp(ref _tick);
            _prepared = _owner.PrepareFrame(++_tick);
            return _prepared;
        }

        public bool SolveAutomaticFrame(float deltaTime)
        {
            if (!_prepared || _owner == null || !_owner.OwnsClock || _character == null || _character.ExternalAnimationClock) return false;
            _prepared = false;
            return _owner.SolveFrame(_tick, deltaTime);
        }

        public void ReleaseClock()
        {
            _prepared = false;
            _owner?.Dispose(); _owner = null;
        }

        private void Update() { PrepareAutomaticFrame(); }
        private void OnDisable() { ReleaseClock(); }
        private void OnDestroy()
        {
            ReleaseClock();
            if (_late != null)
            {
                _late.Driver = null;
                if (Application.isPlaying) Destroy(_late); else DestroyImmediate(_late);
            }
        }
    }
}
