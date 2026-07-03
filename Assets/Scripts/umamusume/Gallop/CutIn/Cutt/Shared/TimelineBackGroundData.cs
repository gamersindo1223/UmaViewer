using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25279
    [System.Serializable]
    public class TimelineBackGroundData
    {
        public Gallop.CutIn.CutInBgModel _bgModel; // 0x10
        public UnityEngine.GameObject _mirrorLocator; // 0x18
        public Gallop.CutIn.Cutt.TimelineKeyBackGroundDataList _keys; // 0x20
        public string _name; // 0x28
        public string SearchId; // 0x30
        public string _loadedPrefabName; // 0x38
        public int BgId { get; set; } // 0x40 (<BgId>k__BackingField)
        public bool IsStopEnvSEOnEndCutIn { get; set; } // 0x44 (<IsStopEnvSEOnEndCutIn>k__BackingField)
        public string EnvCueName { get; set; } // 0x48 (<EnvCueName>k__BackingField)
        public string EnvCueSheetName { get; set; } // 0x50 (<EnvCueSheetName>k__BackingField)
        public Gallop.CutIn.Cutt.CutInTimelineAttachModule _attachModule; // 0x58
        public bool _isAttachTargetModel; // 0x60
        public MonitorInfo _monitorInfo; // 0x68

        public Gallop.CutIn.CutInBgModel get_BgModel()
        {
            // TODO Phase2 RVA 0x4841B0
            return _bgModel;
        }

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x484170
            return _keys;
        }

        public ITimelineKeyDataList GetKeyList()
        {
            // TODO Phase2 RVA 0x484170
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x487AC60
            return default;
        }

        public MonitorInfo get_MonitorInfo()
        {
            // TODO Phase2 RVA 0x4924E0
            return _monitorInfo;
        }

        public void set_MonitorInfo(MonitorInfo value)
        {
            // TODO Phase2 RVA 0x492530
            _monitorInfo = value;
        }

        public void Load()
        {
            // TODO Phase2 RVA 0x487AE70
        }

        public void SetupBgModel(CutInTimelineController controller, UnityEngine.GameObject obj, bool isBillBoard)
        {
            // TODO Phase2 RVA 0x487AF70
        }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x4878FF0
        }

        public void Cleanup(CutInTimelineController controller)
        {
            // TODO Phase2 RVA 0x487AAC0
        }
    }
}
