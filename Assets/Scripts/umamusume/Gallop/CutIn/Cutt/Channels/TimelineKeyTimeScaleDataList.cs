using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TypeDefIndex: 25529
    [System.Serializable]
    public class TimelineKeyTimeScaleDataList : TimelineKeyDataListTemplate<TimelineKeyTimeScaleData>
    {
    }

    // TypeDefIndex: 25530
    [System.Serializable]
    public class TimelineKeyTimeScaleData : TimelineKeyWithInterpolate
    {
        public KeyFloat _timeScaleSetting; // 0x20
        public KeyFloat _cySpringTimeScaleSetting; // 0x28
        public KeyFloat CurrentTimeScale; // 0x30
        public KeyFloat CurrentCySpringTimeScale; // 0x38

        public CutInTimelineKeyDataType get_dataType()
        {
            return default; // TODO Phase2 RVA 0xB1CDA0
        }

        public KeyFloat get_TimeScaleSetting()
        {
            return _timeScaleSetting;
        }

        public KeyFloat get_CySpringTimeScaleSetting()
        {
            return _cySpringTimeScaleSetting;
        }

        public void Interpolate(TimelineKeyTimeScaleData prevKey, TimelineKeyTimeScaleData outKey, float t)
        {
            // TODO Phase2 RVA 0x48D4070
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x48D4110
        }
    }
}
