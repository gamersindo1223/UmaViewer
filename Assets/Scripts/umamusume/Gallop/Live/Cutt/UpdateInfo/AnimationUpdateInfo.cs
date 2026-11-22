using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-frame ANIMATION payload. Time fields mirror the October game's
    // _dump_oct/artifacts/dump.cs:1104182-92; UpdateStatus (RVA 0x4D5EA60) chooses
    // AnimationTime when enabled, otherwise speed * progressTime + offsetTime.
    // `data` remains UmaViewer's routing payload, not the native TimelineNameHash.
    public struct AnimationUpdateInfo
    {
        public float progressTime;              // (currentFrame - curKey.frame) / 60
        public LiveTimelineAnimationData data;  // the group (carries the "AnimeObjX" label name)
        public int animationId;                 // clip index
        public WrapMode wrapMode;
        public float speed;
        public float offsetTime;
        public float AnimationTime;
        public bool UseAnimationTime;
    }

    public delegate void AnimationUpdateInfoDelegate(ref AnimationUpdateInfo updateInfo);
}
