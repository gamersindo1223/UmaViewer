using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Shared CutIn choreography-cyalume timeline data. Field names copied VERBATIM
    // from dump_windows.cs (CutIn.Cutt, TypeDefIndex 25399/25400/25401).
    // NOTE: CutIn serialized field names differ from the Live ones — these use the
    // CutIn dump names.
    [System.Serializable]
    public class TimelineChoreographyCyalumeData
    {
        // Fields
        public Gallop.CutIn.Cutt.TimelineKeyChoreographyCyalumeDataList _keys; // 0x10

        // Methods
        public Gallop.CutIn.Cutt.ITimelineKeyDataList get_Keys() // RVA: 0x4841B0
        {
            return _keys;
        }

        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target) // RVA: 0x48AA020
        {
            return default; // TODO Phase2 RVA 0x48AA020
        }

        public void AlterUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame) // RVA: 0x48A9F90
        {
            // TODO Phase2 RVA 0x48A9F90
        }
    }

    // Namespace: Gallop.CutIn.Cutt (TypeDefIndex 25400)
    [System.Serializable]
    public class TimelineKeyChoreographyCyalumeDataList : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate<Gallop.CutIn.Cutt.TimelineKeyChoreographyCyalumeData>
    {
        public void AlterUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame) // RVA: 0x48AE0B0
        {
            // TODO Phase2 RVA 0x48AE0B0
        }
    }

    // Namespace: Gallop.CutIn.Cutt (TypeDefIndex 25401)
    [System.Serializable]
    public class TimelineKeyChoreographyCyalumeData : Gallop.CutIn.Cutt.CutInTimelineKey
    {
        // Fields
        public int Bpm; // 0x18
        public UnityEngine.Texture2D CyalumeTexture; // 0x20

        // Methods
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType get_dataType() // RVA: 0x22F9650
        {
            return default; // TODO Phase2 verify enum member
        }
    }
}
