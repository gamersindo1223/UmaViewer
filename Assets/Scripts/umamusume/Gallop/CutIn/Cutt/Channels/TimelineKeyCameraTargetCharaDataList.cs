using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // TimelineKeyCameraTargetCharaData (dump_windows.cs TypeDefIndex 25305)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeyCameraTargetCharaData : TimelineKeyWithInterpolate
    {
        public bool _useTargetCharacter; // 0x20
        public int _targetCharacterId; // 0x24
        public bool _isBlendPersonalityMotion; // 0x28
        public bool _individualScale; // 0x29
        public int[] _targetCharacterIndices; // 0x30
        public bool _isHighestCharacter; // 0x38
        public bool _isMainAndSubAverage; // 0x39

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraTargetChara;
    }

    // TimelineKeyCameraTargetCharaDataList (dump_windows.cs TypeDefIndex 25304)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeyCameraTargetCharaData>
    [System.Serializable]
    public class TimelineKeyCameraTargetCharaDataList : TimelineKeyDataListTemplate<TimelineKeyCameraTargetCharaData>
    {
        public int INVALID_TARGET_ID; // 0x0
        public List<TimelineKeyCameraTargetCharaData> TMP_SEARCH_KEY_LIST; // 0x0
        public int _targetCharacterId; // 0x48

        public int TargetCharacterId
        {
            get { return _targetCharacterId; }
            set { _targetCharacterId = value; }
        }

        // TODO Phase2 RVA 0x488A360
        public List<TimelineKeyCameraTargetCharaData> GetTempKeyListBetweenFrame(int startFrame, int endFrame)
        {
            return default;
        }
    }
}
