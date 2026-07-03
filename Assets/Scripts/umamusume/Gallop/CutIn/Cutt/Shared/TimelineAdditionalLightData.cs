using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    public enum MyLightType
    {
        Directional = 0, // TODO verify values via IDA
        Spot = 1,        // TODO verify values via IDA
        Point = 2,       // TODO verify values via IDA
    }

    [System.Serializable]
    public class TimelineKeyAdditionalLightData : TimelineKeyWithInterpolate
    {
        public const int CAMERA_TARGET_INDEX = -1; // const (offset 0x0); TODO verify value via IDA

        // Fields
        public Vector3 Position; // 0x20
        public Vector3 Rotate; // 0x2C
        public bool IsEnable; // 0x38
        public MyLightType Type; // 0x3C
        public float Range; // 0x40
        public int SpotAngle; // 0x44
        public int IndirectMultiplier; // 0x48
        public LightShadows ShadowType; // 0x4C
        public float Strength; // 0x50
        public float Bias; // 0x54
        public float NormalBias; // 0x58
        public float NearPlane; // 0x5C
        public bool IsAttach; // 0x60
        public int AttachCharacterIndex; // 0x64

        // Methods
        public CutInTimelineKeyDataType get_dataType()
        {
            return default; // TODO Phase2 RVA 0x2300A60
        }

        public Vector3 GetTargetPosition(List<TimelineCharacter> charaList, Transform cameraTrs)
        {
            return default; // TODO Phase2 RVA 0x486B170
        }
    }

    [System.Serializable]
    public class TimelineKeyAdditionalLightDataList : TimelineKeyDataListTemplate<TimelineKeyAdditionalLightData>
    {
    }

    [System.Serializable]
    public class TimelineAdditionalLightData
    {
        // Fields
        public TimelineKeyAdditionalLightDataList _keys; // 0x10
        public string _name; // 0x18

        // Methods
        public bool IsExistKey(CutInTimelineKey target)
        {
            return default; // TODO Phase2 RVA 0x4868480
        }

        public ITimelineKeyDataList get_Keys()
        {
            return _keys; // RVA 0x4841B0
        }
    }
}
