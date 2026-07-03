using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25537
    [System.Serializable]
    public class TimelineKeyWordData : CutInTimelineKey
    {
        public int _wordIndex; // 0x18

        public CutInTimelineKeyDataType get_dataType()
        {
            // TODO Phase2 RVA 0xB1CFC0
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25538
    [System.Serializable]
    public class TimelineKeyWordList : TimelineKeyDataListTemplate<TimelineKeyWordData>
    {
        public void AlterUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48D51B0
        }
    }
}
