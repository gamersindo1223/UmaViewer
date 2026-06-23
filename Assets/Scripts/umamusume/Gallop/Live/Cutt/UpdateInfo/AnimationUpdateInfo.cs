using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-frame payload for the timeline ANIMATION channel. Built by
    // LiveTimelineControl.AlterUpdate_AnimationControl from a LiveTimelineKeyAnimationData and
    // fanned to StageController.UpdateAnimation -> AnimationObjectController.UpdateStatus.
    // Mirrors Gallop.Live.Cutt.AnimationUpdateInfo (decoded_windows/LiveTimeline/AnimationUpdateInfo.cs):
    //   sampleTime applied to the clip = speed * progressTime + offsetTime.
    public struct AnimationUpdateInfo
    {
        public float progressTime;              // (currentFrame - curKey.frame) / 60
        public LiveTimelineAnimationData data;  // the group (carries the "AnimeObjX" label name)
        public int animationId;                 // clip index
        public WrapMode wrapMode;
        public float speed;
        public float offsetTime;
    }

    public delegate void AnimationUpdateInfoDelegate(ref AnimationUpdateInfo updateInfo);
}
