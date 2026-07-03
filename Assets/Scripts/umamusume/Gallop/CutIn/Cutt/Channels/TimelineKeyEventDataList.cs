using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25558
    [System.Serializable]
    public class TimelineKeyEventDataList : TimelineKeyDataListTemplate<TimelineKeyEventData>
    {
        // No serialized fields beyond the template base.
    }

    // dump_windows.cs TypeDefIndex: 25222
    [System.Serializable]
    public class TimelineKeyEventData : CutInTimelineKey
    {
        public List<EventData> eventList; // 0x18

        // RVA: 0x839FB0 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Event;

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x486CB40
        }
    }

    // dump_windows.cs TypeDefIndex: 25221 (Namespace: global)
    [System.Serializable]
    public class EventData
    {
        public TimelineEventID eventId; // 0x10
        public CuttEventParamBase eventParam; // 0x18
        public string serializedParamter; // 0x20

        public T GetParameter<T>() where T : CuttEventParamBase
        {
            // TODO Phase2 RVA -1
            return default;
        }

        public void OnLoad()
        {
            // TODO Phase2 RVA 0x4865A60
        }

        public void SetEventParam(CuttEventParamBase param)
        {
            // TODO Phase2 RVA 0x48A200
            eventParam = param;
        }
    }

    // dump_windows.cs TypeDefIndex: 25178
    [System.Serializable]
    public class CuttEventParamBase
    {
        public int Frame; // 0x10

        public bool IsFireOldFrame()
        {
            // TODO Phase2 RVA 0x5E42C0
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25194 (channel-specific enum)
    public enum TimelineEventID
    {
        NotAvailable = 0, // TODO verify values via IDA
        CameraShake = 1, // TODO verify values via IDA
        JumpFrame = 2, // TODO verify values via IDA
        ResetCySpring = 3, // TODO verify values via IDA
        SetEnableEnvCollision = 4, // TODO verify values via IDA
        SetPlaneCollision = 5, // TODO verify values via IDA
        SetCutInBackgroundMode = 6, // TODO verify values via IDA
        WaitTap = 7, // TODO verify values via IDA
        SetTapJumpFrame = 8, // TODO verify values via IDA
        OnGachaGateAction = 9, // TODO verify values via IDA
        WaitVoiceEnd = 10, // TODO verify values via IDA
        WarmUpCySpring = 11, // TODO verify values via IDA
        OnGachaGateCameraZoomOffset = 12, // TODO verify values via IDA
        OnGachaGateCameraPanSettings = 13, // TODO verify values via IDA
        SimpleCommand = 14, // TODO verify values via IDA
    }
}
