using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-keyframe prop attach change. Field names/order mirror the game
    // (dump.cs:777393 LiveTimelineKeyPropsAttachData). Consumed by
    // PropsManager.ChangeAttach -> Props.ChangeAttach.
    [Serializable]
    public class LiveTimelineKeyPropsAttachData : LiveTimelineKeyWithInterpolate
    {
        public string _attachJointName;        // bone the prop mounts onto (e.g. Hand_Attach_R, Mic_Attach_00)
        public int _attachJointHash;
        public string _copyPositionJointName;
        public int _copyPositionJointHash;
        public int _settingFlags;              // chara-position mask
        public int _propsId;                   // index into the per-chara prop list; -1 == all
        public Vector3 _offsetPosition;
        public Vector3 OffsetRotate;           // euler
        public Vector3 OffsetScale;
        public bool IsLinkAttachBone;

        // OffsetRotation is derived from OffsetRotate (Quaternion.Euler) at use time.
        public Quaternion OffsetRotation => Quaternion.Euler(OffsetRotate);
    }

    [Serializable]
    public class LiveTimelineKeyPropsAttachDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPropsAttachData>
    {
    }

    // Group wrapper (one per "PropsFlags"/center/other bucket). dump.cs:785157.
    [Serializable]
    public class LiveTimelinePropsAttachData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "PropsAttach";
        public LiveTimelineKeyPropsAttachDataList keys;
    }
}
