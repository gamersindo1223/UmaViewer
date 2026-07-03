using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Ported from dump_windows.cs TypeDefIndex: 25409 (Gallop.CutIn.Cutt.TimelineEffectData)
    // Phase-1: faithful serialized fields; methods stubbed (return default) — TODO Phase2.
    [System.Serializable]
    public class TimelineEffectData
    {
        // Fields (offsets from dump)
        public TimelineKeyEffectDataList _keys;          // 0x10
        public string _name;                             // 0x18
        public bool IsUseRefCharaPersonality;            // 0x20
        public int TargetRefCharaPersonality;            // 0x24
        public int TargetCharacterIndex;                 // 0x28
        public bool IsUseRefBgId;                         // 0x2C
        public int TargetBgId;                           // 0x30
        public int TargetBgSubId;                        // 0x34
        public bool UseVariantRaceGroundType;            // 0x38
        public GroundType VariantRaceGroundType;         // 0x3C

        // Methods
        // public ITimelineKeyDataList get_Keys(); RVA: 0x4841B0
        public ITimelineKeyDataList Keys
        {
            get { return _keys; }
        }

        // public bool IsExistKey(CutInTimelineKey target); RVA: 0x48AA390
        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48AA390
            return default;
        }

        // public void SetGetCharaTypeFunc(GetCharaTypeCallback getCharaTypeFunc); RVA: 0x48AA3F0
        public void SetGetCharaTypeFunc(GetCharaTypeCallback getCharaTypeFunc)
        {
            // TODO Phase2 RVA 0x48AA3F0
        }
    }
}
