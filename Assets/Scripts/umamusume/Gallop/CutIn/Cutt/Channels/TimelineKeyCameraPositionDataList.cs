using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // CutIn-namespace CameraPositionType (dump TypeDefIndex 25205). Members: Locator, Direct.
    public enum CameraPositionType
    {
        Locator = 0, // TODO verify values via IDA
        Direct = 1,  // TODO verify values via IDA
    }

    [System.Serializable]
    public class TimelineKeyCameraPositionData : TimelineKeyWithInterpolate
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25217)
        public CameraPositionType setType;      // 0x20
        public Vector3 posDirect;               // 0x24
        public Transform posTransform;          // 0x30
        public string posTransformName;         // 0x38
        public Vector3 offset;                  // 0x40
        public Vector3[] bezierPoints;          // 0x50
        public bool isPrevCPLink;               // 0x58
        public bool isNextCPLink;               // 0x59
        public bool IsValid;                    // 0x5A
        public bool IsDisableLookAt;            // 0x5B

        public bool HasBezier()
        {
            return bezierPoints != null && bezierPoints.Length > 0;
        }

        public int GetBezierPointCount()
        {
            return bezierPoints != null ? bezierPoints.Length : 0;
        }

        public Vector3 GetBezierPoint(int index)
        {
            return bezierPoints[index];
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x486C9C0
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

        public Vector3 GetValue()
        {
            // TODO Phase2 RVA 0x486C720
            return default;
        }

        public Vector3 GetValue(CameraPositionType type, bool containOffset)
        {
            // TODO Phase2 RVA 0x486C850
            return default;
        }
    }

    [System.Serializable]
    public class TimelineKeyCameraPositionDataList : TimelineKeyDataListTemplate<TimelineKeyCameraPositionData>
    {
    }
}
