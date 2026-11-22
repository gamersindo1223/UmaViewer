using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Samples a stage object's legacy Animation from the timeline ANIMATION channel.
    // October GameAssembly_dump.dll UpdateStatus RVA 0x4D5EA60 selects authored
    // AnimationTime or speed * progressTime + offsetTime, with a clip/time change gate.
    // Sampling stays timeline-driven for seeking; target binding belongs to StageController.
    public class AnimationObjectController : MonoBehaviour
    {
        [SerializeField] private Animation _animation;             // 0x20
        [SerializeField] private string[] _animationClipNameArray; // 0x28
        [SerializeField] private int _playAnimationNo;             // 0x30
        [SerializeField] private float _playAnimationTime;         // 0x34
        private bool _isInitialized;                               // 0x38

        public Animation Animation => _animation;
        public string[] AnimationClipNameArray => _animationClipNameArray;
        public bool IsInitialized => _isInitialized;

        // Decoded Initialize (0x4979270): resolve the Animation, build the clip-name array IN CLIP ORDER
        // (so animationID indexes correctly), disable the bundle's auto-play so it doesn't fight the
        // timeline driver, and reset the play caches.
        public bool Initialize()
        {
            if (_animation == null) _animation = GetComponent<Animation>();
            if (_animation == null) _animation = GetComponentInChildren<Animation>(true);
            if (_animation == null) return false;

            var names = new System.Collections.Generic.List<string>();
            foreach (AnimationState state in _animation)
                if (state != null) names.Add(state.name);
            _animationClipNameArray = names.ToArray();

            // The game stops + disables auto-play; the clip is then driven only by UpdateStatus.
            _animation.playAutomatically = false;
            _animation.Stop();

            _playAnimationNo = -1;
            _playAnimationTime = -1f;
            _isInitialized = true;
            return _animationClipNameArray.Length > 0;
        }

        // October GameAssembly_dump.dll UpdateStatus (RVA 0x4D5EA60): authored override
        // or speed * progressTime + offsetTime. Preserve changed || !Approximately so
        // a different clip is sampled even when its time equals the preceding clip's.
        public void UpdateStatus(AnimationUpdateInfo info)
        {
            if (!_isInitialized || _animation == null || _animationClipNameArray == null) return;
            int id = info.animationId;
            if (id < 0 || id >= _animationClipNameArray.Length) return;

            bool changed = false;
            if (_playAnimationNo != id)
            {
                if (_playAnimationNo != -1 && _playAnimationNo < _animationClipNameArray.Length)
                {
                    string prev = _animationClipNameArray[_playAnimationNo];
                    if (!string.IsNullOrEmpty(prev) && _animation.IsPlaying(prev)) _animation.Stop(prev);
                }
                _playAnimationTime = -1f;
                changed = true;
                _playAnimationNo = id;
            }

            float sampleTime = info.UseAnimationTime
                ? info.AnimationTime
                : info.speed * info.progressTime + info.offsetTime;
            if (changed || !Mathf.Approximately(_playAnimationTime, sampleTime))
            {
                string clipName = _animationClipNameArray[id];
                var state = _animation[clipName];
                if (state == null) return;
                _playAnimationTime = sampleTime;
                state.wrapMode = info.wrapMode;
                state.enabled = true;
                state.weight = 1f;
                state.time = sampleTime;          // sample the clip at the timeline-driven time
                _animation.Sample();
                state.enabled = false;
            }
        }
    }
}
