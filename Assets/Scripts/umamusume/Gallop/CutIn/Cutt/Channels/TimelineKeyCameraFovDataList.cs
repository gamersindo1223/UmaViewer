using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // CameraFovType enum (dump_windows.cs TypeDefIndex 25207).
    // Only member 'Direct' present in the dump (value 0x0 → ordinal unknown).
    public enum CameraFovType
    {
        Direct = 0, // TODO verify values via IDA
    }

    // TimelineKeyCameraFovData (dump_windows.cs TypeDefIndex 25219)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeyCameraFovData : TimelineKeyWithInterpolate
    {
        public CameraFovType fovType; // 0x20
        public float fov;             // 0x24
        public bool IsValid;          // 0x28

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraFov;
    }

    // TimelineKeyCameraFovDataList (dump_windows.cs TypeDefIndex 25556)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeyCameraFovData>
    [System.Serializable]
    public class TimelineKeyCameraFovDataList : TimelineKeyDataListTemplate<TimelineKeyCameraFovData>
    {
    }
}
