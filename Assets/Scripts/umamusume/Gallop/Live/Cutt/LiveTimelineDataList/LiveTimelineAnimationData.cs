using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Timeline ANIMATION channel (LiveTimelineKeyDataType.Animation = 29). Drives a legacy
    // UnityEngine.Animation clip on a stage object (e.g. the son1083 gag daruma-ball
    // pfb_chr_prop1401_00, and the wash-light figure-8 sweep) from the .cutt `animationList`.
    // Field names/order mirror the game (decoded_windows/LiveTimeline/LiveTimelineKeyAnimationData.cs,
    // TypeDefIndex from dump_windows.cs) so Unity deserializes the bundle by name. Consumed by
    // LiveTimelineControl.AlterUpdate_AnimationControl -> AnimationObjectController.UpdateStatus.
    [Serializable]
    public class LiveTimelineKeyAnimationData : LiveTimelineKeyWithInterpolate
    {
        public int animationID;            // index into AnimationObjectController._animationClipNameArray
        public WrapMode wrapMode;          // UnityEngine.WrapMode (1=Once,2=Loop,8=ClampForever)
        public float speed;                // clip playback speed (sampleTime = speed*progressTime + offsetTime)
        public float offsetTime;           // phase offset (seconds)
    }

    [Serializable]
    public class LiveTimelineKeyAnimationDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyAnimationData>
    {
    }

    // Group wrapper (one per "AnimeObjA"/"AnimeObjB" bucket). The group `name` is the label the
    // game maps via sLabelToIDAnimeObj -> _animationObjectControllerArray[ID]; UmaViewer instead
    // binds it to the matching AnimationObjectController in StageController.UpdateAnimation.
    [Serializable]
    public class LiveTimelineAnimationData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyAnimationDataList keys;
    }
}
