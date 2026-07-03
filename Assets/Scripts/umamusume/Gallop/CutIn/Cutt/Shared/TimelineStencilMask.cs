using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineKeyStencilMaskData : TimelineKeyWithInterpolate
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25517)
        public bool IsEnable;            // 0x20
        public int RenderQueue;          // 0x24
        public Texture2D MaskTexture;    // 0x28
        public Vector3 Position;         // 0x30
        public Vector3 Angle;            // 0x3C
        public Vector3 Scale;            // 0x48
        public float Cutoff;             // 0x54
        public int StencilMask;          // 0x58
        public Quaternion Rotation;      // 0x5C
        public bool IsVisibleMask;       // 0x6C

        public CutInTimelineKeyDataType get_dataType()
        {
            // TODO Phase2 RVA 0xB1CE50
            return default;
        }

        public void OnLoad(CutInTimelineController timelineController)
        {
            // TODO Phase2 RVA 0x48D37B0
        }
    }

    [System.Serializable]
    public class TimelineKeyStencilMaskDataList : TimelineKeyDataListTemplate<TimelineKeyStencilMaskData>
    {
        public void AlterLateUpdate(CutInTimelineController controller, int currentFrame, int index, StencilMaskUpdateInfo info, CutInTimelineStencilMask stencilMask)
        {
            // TODO Phase2 RVA 0x48D2DC0
        }

        public void SetStencilMaskUpdateInfo(TimelineKeyStencilMaskData curData, CutInTimelineKey nextKey, int currentFrame, StencilMaskUpdateInfo info)
        {
            // TODO Phase2 RVA 0x48D34E0
        }

        public void SetCameraToWorldTransform(CutInTimelineController controller, StencilMaskUpdateInfo info)
        {
            // TODO Phase2 RVA 0x48D3170
        }
    }

    [System.Serializable]
    public class TimelineStencilMask
    {
        // Fields (verbatim from dump_windows.cs TypeDefIndex 25515)
        public TimelineKeyStencilMaskDataList DataList; // 0x10

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return DataList;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48D5740
            return default;
        }

        public void AlterLateUpdate(CutInTimelineController controller, int currentFrame, int index, StencilMaskUpdateInfo info, CutInTimelineStencilMask stencilMask)
        {
            // TODO Phase2 RVA 0x48D5690
        }
    }
}
