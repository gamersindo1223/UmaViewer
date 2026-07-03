using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Ported from dump_windows.cs TypeDefIndex: 25482 (Gallop.CutIn.Cutt.TimelinePostEffectData)
    [System.Serializable]
    public class TimelinePostEffectData
    {
        // Fields
        public TimelineKeyPostEffectDataList _keys; // 0x10
        public string _name; // 0x18

        // Methods
        public ITimelineKeyDataList get_Keys() // RVA: 0x4841B0
        {
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target) // RVA: 0x48D5330
        {
            // TODO Phase2 RVA 0x48D5330 — needs key-list iteration semantics
            return default;
        }
    }
}
