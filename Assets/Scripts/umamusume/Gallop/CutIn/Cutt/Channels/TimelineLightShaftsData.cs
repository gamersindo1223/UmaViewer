using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25436
    [System.Serializable]
    public class TimelineLightShaftsData
    {
        public TimelineKeyLightShaftsDataList _keys; // 0x10

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48B4370
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25437
    [System.Serializable]
    public class TimelineKeyLightShaftsDataList : TimelineKeyDataListTemplate<TimelineKeyLightShaftsData>
    {
    }

    // dump_windows.cs TypeDefIndex: 25438
    [System.Serializable]
    public class TimelineKeyLightShaftsData : TimelineKeyWithInterpolate
    {
        public bool Enabled; // 0x20
        public UnityEngine.Vector4 Speed; // 0x24
        public UnityEngine.Vector4 Angle; // 0x34
        public UnityEngine.Vector4 Offset; // 0x44
        public UnityEngine.Vector4 Alpha; // 0x54
        public UnityEngine.Vector4 Alpha2; // 0x64
        public UnityEngine.Vector4 MaskAlpha; // 0x74
        public float MaskAnimeTime; // 0x84
        public UnityEngine.Vector2 MaskAlphaRange; // 0x88
        public float Scale; // 0x90

        // RVA: 0xB1CDB0 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.LightShafts;
    }
}
