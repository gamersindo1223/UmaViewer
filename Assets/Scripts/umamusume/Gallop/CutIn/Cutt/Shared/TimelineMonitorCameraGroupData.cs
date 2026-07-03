using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineMonitorCameraGroupData
    {
        // Fields (verbatim from dump_windows.cs class TimelineMonitorCameraGroupData)
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType[] Types; // 0x0
        public MonitorCamera TargetCamera; // 0x10
        public Gallop.CutIn.Cutt.TimelineKeyCameraMotionDataList MotionKeys; // 0x18
        public Gallop.CutIn.Cutt.TimelineKeyCameraParamDataList CameraParamKeys; // 0x20
        public Gallop.CutIn.Cutt.TimelineKeyCameraTargetCharaDataList CameraTargetKeys; // 0x28
        public Gallop.CutIn.Cutt.TimelineKeyMonitorCameraEnableDataList MonitorCameraEnableKeys; // 0x30
        public Gallop.CutIn.Cutt.TimelineKeyCameraPositionDataList CameraPositionKeys; // 0x38
        public Gallop.CutIn.Cutt.TimelineKeyCameraLookAtDataList CameraLookAtKeys; // 0x40
        public Gallop.CutIn.Cutt.TimelineKeyCameraFovDataList CameraFovKeys; // 0x48
        public Gallop.CutIn.Cutt.TimelineKeyCameraParamData _tempTimelineKeyCameraParamData; // 0x50

        // Methods
        public void Cleanup()
        {
            // TODO Phase2 RVA 0x48BC040
        }

        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48BC7F0
            return default;
        }

        public System.Collections.Generic.List<Gallop.CutIn.Cutt.ITimelineKeyDataList> GetKeyLists()
        {
            // TODO Phase2 RVA 0x48BC3F0
            return default;
        }

        public Gallop.CutIn.Cutt.ITimelineKeyDataList GetKeyList(int index)
        {
            // TODO Phase2 RVA 0x48BC2D0
            return default;
        }

        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType GetKeyType(int index)
        {
            // TODO Phase2 RVA 0x48BC780
            return default;
        }

        public int GetKeyTypeNum()
        {
            // TODO Phase2 RVA 0x48BC720
            return default;
        }

        public object GetArgumentValue(int index)
        {
            // TODO Phase2 RVA 0x4A5300
            return default;
        }

        public void CameraTargetCharaUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BBE00
        }

        public void CameraParamUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BB8A0
        }

        public void MotionUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BC990
        }

        public void EnableUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BC1A0
        }

        public void SetEnable(bool enable)
        {
            // TODO Phase2 RVA 0x48BCB50
        }

        public void CameraPositionUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BBCF0
        }

        public bool CalculateCameraPos(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame, UnityEngine.Vector3 position)
        {
            // TODO Phase2 RVA 0x48BAE10
            return default;
        }

        public void CameraLookAtUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BB5C0
        }

        public bool CalculateCameraLookAt(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame, UnityEngine.Vector3 lookAtPos)
        {
            // TODO Phase2 RVA 0x48BA720
            return default;
        }

        public void CameraFovUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48BB310
        }

        public void AlterUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame, int lineIndex)
        {
            // TODO Phase2 RVA 0x48BA550
        }

        public void AlterLateUpdate(Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame, int lineIndex)
        {
            // TODO Phase2 RVA 0x48BA1F0
        }

        public void CreateTargetCamera(Gallop.CutIn.Cutt.CutInTimelineController controller, int lineIndex)
        {
            // TODO Phase2 RVA 0x48BC080
        }

        public void OnDelete()
        {
            // TODO Phase2 RVA 0x48BC040
        }

        public TimelineMonitorCameraGroupData()
        {
        }
    }
}
