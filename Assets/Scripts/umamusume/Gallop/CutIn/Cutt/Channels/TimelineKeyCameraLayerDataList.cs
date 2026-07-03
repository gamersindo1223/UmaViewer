// Gallop.CutIn.Cutt camera-layer channel (dump_windows.cs @492230-492261). Fields verbatim from dump.cs.
using System;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    [Serializable]
    public class TimelineKeyCameraLayerData : TimelineKeyWithInterpolate
    {
        public Vector3 OffsetMaxPosition;
        public Vector3 OffsetMinPosition;
        public int[] TargetCharaIds;
        public float OffsetMaxFov;
        public float OffsetMinFov;

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraLayer;
    }

    [Serializable]
    public class TimelineKeyCameraLayerDataList : TimelineKeyDataListTemplate<TimelineKeyCameraLayerData> { }

    [Serializable]
    public class TimelineCameraLayerData
    {
        public TimelineKeyCameraLayerDataList _keys;
        public int CharaNumber;
    }
}
