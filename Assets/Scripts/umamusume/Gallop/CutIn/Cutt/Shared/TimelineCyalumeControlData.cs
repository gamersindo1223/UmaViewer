using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineKeyCyalumeControlData : TimelineKeyWithInterpolate
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25408)
        public UnityEngine.Vector3 Position; // 0x20
        public UnityEngine.Vector3 Angle; // 0x2C
        public UnityEngine.Vector3 Scale; // 0x38
        public UnityEngine.Quaternion Rotation; // 0x44

        // Methods
        public CutInTimelineKeyDataType get_dataType()
        {
            // TODO Phase2 RVA 0x22F9660
            return default;
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x48AEA70
        }
    }

    [System.Serializable]
    public class TimelineKeyCyalumeControlDataList : TimelineKeyDataListTemplate<TimelineKeyCyalumeControlData>
    {
        // Methods
        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Live.Cutt.MobCyalumeUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x48AE720
        }
    }

    [System.Serializable]
    public class TimelineCyalumeControlData
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25406)
        public TimelineKeyCyalumeControlDataList _keys; // 0x10

        // Methods
        public ITimelineKeyDataList get_Keys()
        {
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48AA2A0
            return default;
        }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Live.Cutt.MobCyalumeUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x48AA270
        }
    }
}
