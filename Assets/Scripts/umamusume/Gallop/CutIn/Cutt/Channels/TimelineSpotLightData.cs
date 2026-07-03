using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // SpotLightData (dump_windows.cs TypeDefIndex 25513)
    [System.Serializable]
    public class SpotLightData
    {
        public Color Color; // 0x10
        public float Power; // 0x20
        public float Scale; // 0x24

        public void Copy(SpotLightData src) { /* TODO Phase2 RVA 0x48CD2A0 */ }

        public void Interpolate(SpotLightData prevData, SpotLightData nextData, float t)
        {
            // TODO Phase2 RVA 0x48CD2D0
        }
    }

    // TimelineKeySpotLightData (dump_windows.cs TypeDefIndex 25514)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeySpotLightData : TimelineKeyWithInterpolate
    {
        public SpotLightData _data; // 0x20

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.SpotLight;

        public SpotLightData Data => _data;
    }

    // TimelineKeySpotLightDataList (dump_windows.cs TypeDefIndex 25512)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeySpotLightData>
    [System.Serializable]
    public class TimelineKeySpotLightDataList : TimelineKeyDataListTemplate<TimelineKeySpotLightData>
    {
    }

    // TimelineSpotLightData (dump_windows.cs TypeDefIndex 25511)
    [System.Serializable]
    public class TimelineSpotLightData
    {
        public TimelineKeySpotLightDataList _keys; // 0x10
        public int CharaNumber;                    // 0x18

        public ITimelineKeyDataList get_Keys() { return _keys; }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48D55A0
            return default;
        }
    }
}
