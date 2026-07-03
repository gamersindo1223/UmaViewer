using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TypeDefIndex: 25469
    [System.Serializable]
    public class TimelineKeyMobControlData : TimelineKeyWithInterpolate
    {
        // Fields
        public Vector3 Position; // 0x20
        public Vector3 Angle; // 0x2C
        public Vector3 Scale; // 0x38
        public Quaternion Rotation; // 0x44

        // Methods
        public CutInTimelineKeyDataType get_dataType()
        {
            // TODO Phase2 RVA 0x2003BF0
            return default;
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x48AEA70
        }
    }

    // TypeDefIndex: 25468
    [System.Serializable]
    public class TimelineKeyMobControlDataList : TimelineKeyDataListTemplate<TimelineKeyMobControlData>
    {
        // Methods
        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Live.Cutt.MobCyalumeUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x48B3D70
        }
    }

    // TypeDefIndex: 25467
    [System.Serializable]
    public class TimelineMobControlData
    {
        // Fields
        public TimelineKeyMobControlDataList _keys; // 0x10

        // Methods
        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48BA100
            return default;
        }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Live.Cutt.MobCyalumeUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x48BA0D0
        }
    }
}
