using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TypeDefIndex: 25474
    public enum TrainingMotionType
    {
        None = 0,         // TODO verify values via IDA
        Common = 1,       // TODO verify values via IDA
        SuccessBad = 2,   // TODO verify values via IDA
        Success = 3,      // TODO verify values via IDA
        Bad = 4,          // TODO verify values via IDA
        GreatSuccess = 5, // TODO verify values via IDA
    }

    // TypeDefIndex: 25475
    // Base: Gallop.CutIn.Cutt.CutInTimelineKey (foundation)
    [System.Serializable]
    public class TimelineKeyMotionBase : CutInTimelineKey
    {
        public string _motionName;      // 0x18
        public float _motionHeadTime;   // 0x20
        public float _playLength;       // 0x24
        public float _playSpeed;        // 0x28
        public bool _loop;              // 0x2C
        public AnimationClip _clip;     // 0x30

        // RVA: 0x47ECF20
        public override CutInTimelineKeyDataType dataType
        {
            get { return default; } // TODO Phase2 RVA 0x47ECF20
        }
    }

    // TypeDefIndex: 25300
    // Base: Gallop.CutIn.Cutt.TimelineKeyMotionBase
    [System.Serializable]
    public class TimelineKeyCameraMotionData : TimelineKeyMotionBase
    {
        public bool _isUseTypeMotion;                                  // 0x38
        public string _label;                                         // 0x40
        public TrainingMotionType _motionType;                       // 0x48
        public List<AnimationClip> _replacableClips;                 // 0x50
        public bool _isGenderDiffCameraMotion;                        // 0x58
        public AnimationClip[] _genderDiffMotionClipArray;           // 0x60
        public bool _isValidTimeScaleCurve;                          // 0x68
        public bool _isUseTimeScaleToTotalMotionTime;               // 0x69
        public bool _isUseCharaTypeReplacableClips;                  // 0x6A
        public int _charaTypeReferenceCharaIndex;                    // 0x6C
        public List<AnimationClip> _charaTypeReplacableClips;        // 0x70
        public bool _enable;                                         // 0x78

        // RVA: 0x1D51AB0
        public override CutInTimelineKeyDataType dataType
        {
            get { return default; } // TODO Phase2 RVA 0x1D51AB0
        }

        public bool IsUseTypeMotion { get { return _isUseTypeMotion; } }                 // RVA: 0x5D3010
        public TrainingMotionType MotionType { get { return _motionType; } }             // RVA: 0x5A67C0
        public List<AnimationClip> ReplacableClips { get { return _replacableClips; } set { _replacableClips = value; } }
        public bool IsGenderCameraMotion { get { return _isGenderDiffCameraMotion; } }   // RVA: 0x62E560
        public AnimationClip[] GenderDiffMotionClipArray { get { return _genderDiffMotionClipArray; } }
        public bool IsValidTimeScaleCurve { get { return _isValidTimeScaleCurve; } }     // RVA: 0x7D6650
        public bool IsUseTimeScaleToTotalMotionTime { get { return _isUseTimeScaleToTotalMotionTime; } }
        public bool IsUseCharaTypeReplacableClips { get { return _isUseCharaTypeReplacableClips; } }
        public int CharaTypeReferenceCharaIndex { get { return _charaTypeReferenceCharaIndex; } }
        public List<AnimationClip> CharaTypeReplacableClips { get { return _charaTypeReplacableClips; } set { _charaTypeReplacableClips = value; } }
        public bool Enable { get { return _enable; } set { _enable = value; } }
    }

    // TypeDefIndex: 25299
    [System.Serializable]
    public class TimelineKeyCameraMotionDataList : TimelineKeyDataListTemplate<TimelineKeyCameraMotionData>
    {
        // 0x0 (static/const offset in dump — not a per-instance serialized field)
        public const int INVALID_TARGET_ID = -1; // TODO verify value via IDA
    }
}
