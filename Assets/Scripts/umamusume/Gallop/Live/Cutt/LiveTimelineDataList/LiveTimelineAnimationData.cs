using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Timeline ANIMATION channel. Field names/order match the October game's
    // _dump_oct/artifacts/dump.cs:1098034-42, including the authored time override.
    // Consumed by AlterUpdate_AnimationControl -> AnimationObjectController.UpdateStatus.
    [Serializable]
    public class LiveTimelineKeyAnimationData : LiveTimelineKeyWithInterpolate
    {
        public int animationID;            // index into AnimationObjectController._animationClipNameArray
        public WrapMode wrapMode;          // UnityEngine.WrapMode (1=Once,2=Loop,8=ClampForever)
        public float speed;                // clip playback speed (sampleTime = speed*progressTime + offsetTime)
        public float offsetTime;           // phase offset (seconds)
        public float AnimationTime;        // authored absolute sample time (seconds)
        public bool UseAnimationTime;
    }

    [Serializable]
    public class LiveTimelineKeyAnimationDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyAnimationData>
    {
    }

    // Named animation group. UmaViewer retains its existing StageController routing;
    // native exact-name/multi-target binding is a separate, unresolved contract.
    [Serializable]
    public class LiveTimelineAnimationData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyAnimationDataList keys;
    }
}
