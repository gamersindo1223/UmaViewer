using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25289
    [System.Serializable]
    public class TimelineBlinkLightData
    {
        public TimelineKeyBlinkLightDataList _keys; // 0x10
        public string Name; // 0x18
        public int NameHash; // 0x20
        public bool UsesBackGroundResource; // 0x24
        public bool IsEnabledOtherBlinkLightResource { get; set; } // 0x25 (<IsEnabledOtherBlinkLightResource>k__BackingField)

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x487B210
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25290
    [System.Serializable]
    public class TimelineKeyBlinkLightDataList : TimelineKeyDataListTemplate<TimelineKeyBlinkLightData>
    {
    }

    // dump_windows.cs TypeDefIndex: 25291
    [System.Serializable]
    public class BlinkLightData
    {
        public UnityEngine.Color[] Color0Array; // 0x10
        public UnityEngine.Color[] Color1Array; // 0x18
        public float[] PowerArray; // 0x20
        public bool[] IsReverseHueArray; // 0x28
        public Gallop.Live.Cutt.BlinkLightPattern Pattern; // 0x30
        public Gallop.Live.Cutt.BlinkLightColorType ColorType; // 0x34
        public float PowerMin; // 0x38
        public float PowerMax; // 0x3C
        public int LoopCount; // 0x40
        public float WaitTime; // 0x44
        public float TurnOnTime; // 0x48
        public float TurnOffTime; // 0x4C
        public float KeepTime; // 0x50
        public float IntervalTime; // 0x54
    }

    // dump_windows.cs TypeDefIndex: 25292
    [System.Serializable]
    public class TimelineKeyBlinkLightData : TimelineKeyWithInterpolate
    {
        public BlinkLightData _data; // 0x20

        // RVA: 0x2303340 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.BlinkLight;

        public BlinkLightData get_Data()
        {
            // TODO Phase2 RVA 0x484170
            return _data;
        }
    }
}
