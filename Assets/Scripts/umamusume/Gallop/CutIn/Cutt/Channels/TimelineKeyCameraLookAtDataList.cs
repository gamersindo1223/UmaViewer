using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // CameraLookAtType enum (dump_windows.cs TypeDefIndex 25206).
    // Members 'Locator' and 'Rotation' present in the dump (values 0x0 → ordinal unknown).
    public enum CameraLookAtType
    {
        Locator = 0,  // TODO verify values via IDA
        Rotation = 1, // TODO verify values via IDA
    }

    // TimelineKeyCameraLookAtData (dump_windows.cs TypeDefIndex 25218)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeyCameraLookAtData : TimelineKeyWithInterpolate
    {
        public CameraLookAtType lookAtType;     // 0x20
        public Transform lookAtTransform;       // 0x28
        public string lookAtTransformName;      // 0x30
        public Vector3 rotation;                // 0x38
        public float eyeLength;                 // 0x44
        public Vector3 offset;                  // 0x48
        public Vector3[] bezierPoints;          // 0x58
        public bool IsValid;                    // 0x60

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraLookAt;

        // Trivial pure helpers (RVA 0x486C420 / 0x486BF00 in dump_windows.cs).
        public bool HasBezier()
        {
            return bezierPoints != null && bezierPoints.Length != 0;
        }

        public int GetBezierPointCount()
        {
            if (!HasBezier())
            {
                return 0;
            }
            return bezierPoints.Length;
        }

        // Methods below depend on CutInTimelineController internals / interpolation eval — stubbed for Phase 1.
        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x486C460
        }

        public bool IsDelay()
        {
            // TODO Phase2 RVA 0x486C450
            return default;
        }

        public bool IsDelayContinuous()
        {
            // TODO Phase2 RVA 0x486C440
            return default;
        }

        public Vector3 GetBezierPoint(int index, Vector3 camPos)
        {
            // TODO Phase2 RVA 0x486BF20
            return default;
        }

        public Vector3 GetValue(Vector3 camPos, bool isIgnoreCameraPos)
        {
            // TODO Phase2 RVA 0x486C0E0
            return default;
        }

        public Vector3 GetValue(CameraLookAtType type, Vector3 camPos, bool containOffset)
        {
            // TODO Phase2 RVA 0x486C1C0
            return default;
        }
    }

    // TimelineKeyCameraLookAtDataList (dump_windows.cs TypeDefIndex 25555)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeyCameraLookAtData>
    [System.Serializable]
    public class TimelineKeyCameraLookAtDataList : TimelineKeyDataListTemplate<TimelineKeyCameraLookAtData>
    {
    }
}
