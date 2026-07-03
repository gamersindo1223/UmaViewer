using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TypeDefIndex: 25403 (Namespace: global)
    public enum ConditionType
    {
        RaceResultMulti2 = 0, // TODO verify values via IDA
        RaceResultMulti3 = 1, // TODO verify values via IDA
        TeamResultCutin = 2, // TODO verify values via IDA
        LegendRaceResultCutin = 3, // TODO verify values via IDA
        RivalResultPlayer = 4, // TODO verify values via IDA
        RivalResultRival = 5, // TODO verify values via IDA
        NearSquareScreen = 6, // TODO verify values via IDA
    }

    // TypeDefIndex: 25402
    [System.Serializable]
    public class TimelineConditionCameraParamData
    {
        public TimelineConditionCameraParamDataList _keys; // 0x10
        public string _name; // 0x18

        public ITimelineKeyDataList get_Keys()
        {
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            return false; // TODO Phase2 RVA 0x48AA150
        }
    }

    // TypeDefIndex: 25404
    [System.Serializable]
    public class TimelineConditionCameraParamDataList : TimelineKeyDataListTemplate<TimelineKeyConditionCameraParamData>
    {
        public ConditionType _conditionType; // 0x48
        public int _conditionIndex; // 0x4C

        public ConditionType get_Condition()
        {
            return _conditionType;
        }

        public int get_ConditionIndex()
        {
            return _conditionIndex;
        }

        public void AlterUpdate()
        {
            // TODO Phase2 RVA 0x4929B0
        }
    }

    // TypeDefIndex: 25405
    [System.Serializable]
    public class TimelineKeyConditionCameraParamData : TimelineKeyWithInterpolate
    {
        public KeyVector3 _offsetPosition; // 0x20
        public KeyFloat _offsetFov; // 0x28
        public KeyVector3 _offsetAngle; // 0x30
        public UnityEngine.Quaternion _offsetRotation; // 0x38

        public CutInTimelineKeyDataType get_dataType()
        {
            return default; // TODO Phase2 RVA 0x2300090
        }

        public KeyVector3 get_OffsetPosition()
        {
            return _offsetPosition;
        }

        public KeyFloat get_OffsetFov()
        {
            return _offsetFov;
        }

        public UnityEngine.Quaternion get_OffsetRotation()
        {
            return _offsetRotation;
        }

        public bool get_IsRotationValid()
        {
            return false; // TODO Phase2 RVA 0x48AE6E0
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x48AE490
        }

        public TimelineKeyConditionCameraParamData Interpolate(TimelineKeyConditionCameraParamData prevKey, float t)
        {
            return default; // TODO Phase2 RVA 0x48AE190
        }
    }
}
