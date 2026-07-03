using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TimelineKeyCameraRollData (dump_windows.cs TypeDefIndex 25220)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeyCameraRollData : TimelineKeyWithInterpolate
    {
        public float degree; // 0x20

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraRoll;
    }

    // TimelineKeyCameraRollDataList (dump_windows.cs TypeDefIndex 25557)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeyCameraRollData>
    [System.Serializable]
    public class TimelineKeyCameraRollDataList : TimelineKeyDataListTemplate<TimelineKeyCameraRollData>
    {
    }
}
