// Gallop.CutIn.Cutt camera-background channel (dump_windows.cs @492198-492227). Fields verbatim from dump.cs.
using System;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    [Serializable]
    public class TimelineKeyCameraBackGroundData : TimelineKeyWithInterpolate
    {
        public Color BackGroundColor;
        public bool IsOrthoSize;
        public float OrthoSize;

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraBackGround;
    }

    [Serializable]
    public class TimelineKeyCameraBackGroundDataList : TimelineKeyDataListTemplate<TimelineKeyCameraBackGroundData> { }

    [Serializable]
    public class TimelineCameraBackGroundData
    {
        public TimelineKeyCameraBackGroundDataList _keys;
        public string _name;
    }
}
