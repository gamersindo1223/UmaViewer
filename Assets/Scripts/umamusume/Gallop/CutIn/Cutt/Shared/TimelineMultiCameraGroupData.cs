using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Ported from dump_windows.cs: public class TimelineMultiCameraGroupData // TypeDefIndex: 25479
    // Field names copied VERBATIM from the CutIn dump. Phase-1: deserialize/compile only.
    [System.Serializable]
    public class TimelineMultiCameraGroupData
    {
        // Fields
        public CutInTimelineKeyDataType[] Types; // 0x0
        public MultiCamera TargetCamera; // 0x10
        public TimelineKeyCameraMotionDataList MotionKeys; // 0x18
        public TimelineKeyCameraParamDataList CameraParamKeys; // 0x20
        public TimelineKeyCameraTargetCharaDataList CameraTargetKeys; // 0x28
        public TimelineKeyMultiCameraEnableDataList MultiCameraEnableKeys; // 0x30
        public TimelineKeyCameraParamData _tempTimelineKeyCameraParamData; // 0x38

        // Methods
        public void Cleanup()
        {
            // TODO Phase2 RVA 0x48BDDC0
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48BE4A0
            return default;
        }

        public List<ITimelineKeyDataList> GetKeyLists()
        {
            // TODO Phase2 RVA 0x48BE1C0
            return default;
        }

        public ITimelineKeyDataList GetKeyList(int index)
        {
            // TODO Phase2 RVA 0x48BE0E0
            return default;
        }

        public CutInTimelineKeyDataType GetKeyType(int index)
        {
            // TODO Phase2 RVA 0x48BE430
            return default;
        }

        public int GetKeyTypeNum()
        {
            // TODO Phase2 RVA 0x48BE3D0
            return default;
        }

        public object GetArgumentValue(int index)
        {
            // TODO Phase2 RVA 0x4A5300
            return default;
        }

        public void CameraTargetCharaUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BDB80
        }

        public void CameraParamUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BD6C0
        }

        public void ApplyCameraOffset(MultiCamera targetCamera, TimelineKeyCameraParamData keyData)
        {
            // TODO Phase2 RVA 0x48BD3B0
        }

        public void MotionUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BE5A0
        }

        public void EnableUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BDF80
        }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame, int lineIndex)
        {
            // TODO Phase2 RVA 0x48BD0D0
        }

        public MultiCamera CreateMultiCamera(CutInTimelineController controller, int lineIndex)
        {
            // TODO Phase2 RVA 0x48BDE70
            return default;
        }

        public void AlterLateUpdate(CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BCE60
        }

        public void OnDelete()
        {
            // TODO Phase2 RVA 0x48BE760
        }
    }
}
