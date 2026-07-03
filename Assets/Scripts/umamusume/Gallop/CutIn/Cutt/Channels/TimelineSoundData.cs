using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25500
    [System.Serializable]
    public class TimelineSoundData
    {
        public TimelineKeySoundDataList _keys; // 0x10
        public string _name; // 0x18

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48D5440
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25501
    [System.Serializable]
    public class TimelineKeySoundDataList : TimelineKeyDataListTemplate<TimelineKeySoundData>
    {
        public List<string> _labelList; // 0x48
    }

    // dump_windows.cs TypeDefIndex: 25499 (channel-specific enum)
    public enum CutInVoiceType
    {
        Race = 0, // TODO verify values via IDA
        Gacha = 1, // TODO verify values via IDA
        Turf_Success = 2, // TODO verify values via IDA
        Turf_Failure = 3, // TODO verify values via IDA
        Dirt_Success = 4, // TODO verify values via IDA
        Dirt_Failure = 5, // TODO verify values via IDA
        Slope_Success = 6, // TODO verify values via IDA
        Slope_Failure = 7, // TODO verify values via IDA
        Swimming1_Success = 8, // TODO verify values via IDA
        Swimming2_Success = 9, // TODO verify values via IDA
        Swimming3_Success = 10, // TODO verify values via IDA
        Swimming4_Success = 11, // TODO verify values via IDA
        Swimming5_Success = 12, // TODO verify values via IDA
        SwimmingFailure = 13, // TODO verify values via IDA
        Study_Success = 14, // TODO verify values via IDA
        Study_Failure = 15, // TODO verify values via IDA
        OutingRiver = 16, // TODO verify values via IDA
        OutingKaraoke = 17, // TODO verify values via IDA
        OutingShrine = 18, // TODO verify values via IDA
        OutingSea = 19, // TODO verify values via IDA
        OutingOnsen = 20, // TODO verify values via IDA
        Campaing_ValentineSpPresent = 21, // TODO verify values via IDA
        Legend_OverRunAudience_M = 22, // TODO verify values via IDA
        Legend_OverRunAudience_F = 23, // TODO verify values via IDA
    }

    // dump_windows.cs TypeDefIndex: 25503 (Namespace: global)
    [System.Serializable]
    public class SoundData
    {
        public bool _enable; // 0x10
        public string _sheetName; // 0x18
        public string _id; // 0x20
        public bool _play; // 0x28
        public bool _isVolume; // 0x29
        public bool _loop; // 0x2A
        public bool _playRaceOnly; // 0x2B
        public bool _keepBgm; // 0x2C
        public float _volume; // 0x30
        public int _fadeDurationMilliseconds; // 0x34
        public int _fadeCurveId; // 0x38
        public int _stopFadeDurationMilliseconds; // 0x3C

        public void CopyTo(SoundData dest)
        {
            // TODO Phase2 RVA 0x48CD070
        }
    }

    // dump_windows.cs TypeDefIndex: 25504 (Namespace: global)
    [System.Serializable]
    public class SoundCharaLinkSettings
    {
        public bool _enable; // 0x10
        public int _charaTimelineIndex; // 0x14
    }

    // dump_windows.cs TypeDefIndex: 25505 (Namespace: global)
    [System.Serializable]
    public class MotionSeSettings
    {
        public bool _enable; // 0x10
        public Gallop.MotionSe.MaterialType _defaultFloorMaterialType; // 0x14

        public void CopyTo(MotionSeSettings dest)
        {
            // TODO Phase2 RVA 0x48C9C30
        }
    }

    // dump_windows.cs TypeDefIndex: 25506 (Namespace: global)
    [System.Serializable]
    public class SoundCharaTypeData
    {
        public bool _enabledCharaType; // 0x10
        public bool _enabledSpecificChara; // 0x11
        public List<int> _specificCharaIdList; // 0x18
    }

    // dump_windows.cs TypeDefIndex: 25507 (Namespace: global)
    [System.Serializable]
    public class Sound3DPanningSettings
    {
        public bool _enable; // 0x10
        public float _angleScale; // 0x14
        public bool _enableManualAngle; // 0x18
        public float _manualAngle; // 0x1C
        public bool _enableManualVolume; // 0x20
        public float _manualVolume; // 0x24
        public float _minDistance; // 0x28
        public float _maxDistance; // 0x2C
    }

    // dump_windows.cs TypeDefIndex: 25508 (Namespace: global)
    [System.Serializable]
    public class VoiceData
    {
        public bool _enable; // 0x10
        public bool _play; // 0x11
        public int _charaId; // 0x14
        public Gallop.CutIn.Cutt.CutInVoiceType _type; // 0x18
        public int _skillId; // 0x1C
        // <AudioPlayback>k__BackingField; // 0x20 (runtime, non-serialized)
        public Cute.Cri.AudioPlayback AudioPlayback;

        public void CopyTo(VoiceData dest)
        {
            // TODO Phase2 RVA 0x48D8C10
        }
    }

    // dump_windows.cs TypeDefIndex: 25509
    [System.Serializable]
    public class TimelineKeySoundData : CutInTimelineKey
    {
        // FADE_CURVE_DICT; // 0x0 (static dictionary, non-serialized)
        public Dictionary<int, Cute.Cri.FadeCurve> FADE_CURVE_DICT;
        public SoundData _bgmData; // 0x18
        public SoundData _seData; // 0x20
        public SoundCharaLinkSettings _seCharaLinkSettings; // 0x28
        public MotionSeSettings _motionSeSettings; // 0x30
        public SoundCharaTypeData _seCharaTypeData; // 0x38
        public Sound3DPanningSettings _se3DPanningSettings; // 0x40
        public VoiceData _voiceData; // 0x48
        public SoundData _envData; // 0x50

        // RVA: 0x839FD0 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Sound;
    }
}
