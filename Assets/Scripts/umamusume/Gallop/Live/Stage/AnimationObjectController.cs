using UnityEngine;

namespace Gallop.Live
{
    // Port of the game's Gallop.Live.AnimationObjectController (dump.cs:764152, umamusume.dll).
    //
    // Drives a legacy Animation component on a stage object from the timeline (UpdateStatus is fed
    // an AnimationUpdateInfo each frame: clip index, progress time, wrap mode, speed). Reported as
    // a missing script (2 instances). Declaring the class binds the bundle component by class
    // identity so the serialized clip-name list / default state survive load and the warning is
    // gone.
    //
    // BIND-ONLY: UmaViewer's timeline does not dispatch AnimationUpdateInfo (there is no
    // AlterUpdate_Animation in LiveTimelineControl), so there is no faithful per-frame driver to
    // hook. The fields are preserved for fidelity and for a future timeline-animation port; the
    // class adds no behaviour that could fight the bundle's own (auto-play) Animation component.
    public class AnimationObjectController : MonoBehaviour
    {
        [SerializeField] private Animation _animation;             // 0x20
        [SerializeField] private string[] _animationClipNameArray; // 0x28
        [SerializeField] private int _playAnimationNo;             // 0x30
        [SerializeField] private float _playAnimationTime;         // 0x34
        private bool _isInitialized;                               // 0x38

        public Animation Animation => _animation;
        public string[] AnimationClipNameArray => _animationClipNameArray;
    }
}
