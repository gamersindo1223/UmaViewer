using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Shared CutIn support-card timeline data. Field names copied VERBATIM from
    // dump_windows.cs (CutIn.Cutt, TypeDefIndex 25526/25527/25528).
    // NOTE: CutIn serialized field names differ from the Live ones — these use the
    // CutIn dump names.
    [System.Serializable]
    public class TimelineSupportCardData
    {
        // Fields
        public Gallop.CutIn.Cutt.TimelineKeySupportCardDataList _keys; // 0x10

        // Methods
        public Gallop.CutIn.Cutt.ITimelineKeyDataList get_Keys() // RVA: 0x4841B0
        {
            return _keys;
        }

        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target) // RVA: 0x48D5860
        {
            return default; // TODO Phase2 RVA 0x48D5860
        }

        public void AlterUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int index, int cardId, int currentFrame, Gallop.CutIn.Cutt.SuppotCardUpdateInfo info) // RVA: 0x48D5830
        {
            // TODO Phase2 RVA 0x48D5830
        }
    }

    // Namespace: Gallop.CutIn.Cutt (TypeDefIndex 25527)
    [System.Serializable]
    public class TimelineKeySupportCardDataList : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate<Gallop.CutIn.Cutt.TimelineKeySupportCardData>
    {
        // Methods
        public void AlterUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int index, int cardId, int currentFrame, Gallop.CutIn.Cutt.SuppotCardUpdateInfo info) // RVA: 0x48D3B00
        {
            // TODO Phase2 RVA 0x48D3B00
        }
    }

    // Namespace: Gallop.CutIn.Cutt (TypeDefIndex 25528)
    [System.Serializable]
    public class TimelineKeySupportCardData : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    {
        // Fields
        public bool IsVisible; // 0x20
        public bool UseMask; // 0x21
        public UnityEngine.Vector3 Position; // 0x24
        public UnityEngine.Vector3 Angle; // 0x30
        public UnityEngine.Vector3 Scale; // 0x3C
        public UnityEngine.Quaternion Rotation; // 0x48

        // Methods
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType get_dataType() // RVA: 0x23007A0
        {
            return Gallop.CutIn.Cutt.CutInTimelineKeyDataType.SupportCard; // TODO Phase2 verify enum member
        }

        public void OnLoad(Gallop.CutIn.Cutt.CutInTimelineController timelineController) // RVA: 0x48D3E50
        {
            // TODO Phase2 RVA 0x48D3E50
        }
    }
}
