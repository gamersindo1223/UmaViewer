using System;
using RootMotion.FinalIK;
using UnityEngine;

// Suspends automatic pose writers for the lifetime of a manually sampled character.
// The caller still owns the external clock flag, controllers, parameters and sampling.
public sealed class GachaAnimationOwnership : IDisposable
{
    private readonly AnimatorState _body, _face;
    private readonly Behaviour _ik;
    private readonly bool _ikEnabled;
    private bool _disposed;

    public GachaAnimationOwnership(UmaContainerCharacter character)
        : this(character != null ? character.UmaAnimator : null,
            character != null ? character.UmaFaceAnimator : null,
            // UmaContainerCharacter.CreateIK attaches the generic solver to the container.
            character != null ? character.GetComponent<BipedIK>() : null)
    {
    }

    public GachaAnimationOwnership(Animator body, Animator face, Behaviour ik)
    {
        // Capture before changing anything; a shared body/face Animator is owned only once.
        _body = body != null ? new AnimatorState(body) : null;
        _face = face != null && face != body ? new AnimatorState(face) : null;
        _ik = ik;
        _ikEnabled = ik != null && ik.enabled;

        if (_ik != null) _ik.enabled = false;
        _body?.Take();
        _face?.Take();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _body?.Restore();
        _face?.Restore();
        if (_ik != null) _ik.enabled = _ikEnabled;
    }

    private sealed class AnimatorState
    {
        private readonly Animator _animator;
        private readonly bool _enabled, _fireEvents, _keepControllerState;
        private readonly float _speed;
        private readonly AnimatorCullingMode _cullingMode;

        public AnimatorState(Animator animator)
        {
            _animator = animator;
            _enabled = animator.enabled;
            _speed = animator.speed;
            _cullingMode = animator.cullingMode;
            _fireEvents = animator.fireEvents;
            // Unity 2022.3 AnimationModule: the deprecated keepAnimatorControllerStateOnDisable
            // getter/setter forward directly to keepAnimatorStateOnDisable.
            _keepControllerState = animator.keepAnimatorStateOnDisable;
        }

        public void Take()
        {
            if (_animator == null) return;
            _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _animator.fireEvents = false;
            _animator.speed = 0;
            // Reproduced in-engine: speed=0 still lets the PlayerLoop overwrite spring-parent
            // poses after the manual solve; disabling IK alone does not stop those writes.
            // Preserving controller state BEFORE disabling both Animators excluded all such
            // writes in all831 paired spring samples, while Play/Update(0) still sampled.
            // Keep this native evaluation cutoff through actor SetActive(false/true) as well.
            _animator.keepAnimatorStateOnDisable = true;
            _animator.enabled = false;
            // Do not change applyRootMotion: its setter can reinitialize the Animator. The
            // native cutoff needs no root-motion change, Rebind, controller swap or clip edit.
        }

        public void Restore()
        {
            if (_animator == null) return; // Unity destroyed-object (fake null) semantics.
            _animator.speed = _speed;
            _animator.cullingMode = _cullingMode;
            _animator.fireEvents = _fireEvents;
            // Retain the last manually selected state while handing evaluation back. Restoring
            // the preservation policy last also leaves initially disabled Animators disabled.
            _animator.enabled = _enabled;
            _animator.keepAnimatorStateOnDisable = _keepControllerState;
        }
    }
}
