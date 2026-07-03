using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineKeyMultiLightShadowData : TimelineKeyWithInterpolate
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25481)
        public bool IsUseParam;                 // 0x20
        public Vector3 ShadowCenterPosition;    // 0x24
        public Vector3 ShadowForward;           // 0x30
        public float ShadowFadeStart;           // 0x3C
        public float ShadowFadeLength;          // 0x40
        public bool IsUseShadowFront;           // 0x44
        public bool IsShadowNearStart;          // 0x45
        public Color ShadowStartColor;          // 0x48
        public Color ShadowEndColor;            // 0x58
        public float ShadowDistance;            // 0x68
        public Color FillColor;                 // 0x6C

        // RVA: 0xB1CF90 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.MultiLightShadow;
    }

    [System.Serializable]
    public class TimelineKeyMultiLightShadowDataList : TimelineKeyDataListTemplate<TimelineKeyMultiLightShadowData>
    {
    }
}
