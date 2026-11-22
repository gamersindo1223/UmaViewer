using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Monitor group destinations are their LIST ORDINAL. There is no MultiCameraNo field in TDI28884..28886.
    [Serializable] public sealed class LiveTimelineKeyMonitorCameraLayerData : LiveTimelineKeyCameraLayerData { }
    [Serializable] public sealed class LiveTimelineKeyMonitorCameraLayerDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMonitorCameraLayerData> { }
    [Serializable] public sealed class LiveTimelineMonitorCameraLayerData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyMonitorCameraLayerDataList keys = new LiveTimelineKeyMonitorCameraLayerDataList(); }

    // Native inherited fields are flattened here to avoid the viewer-only base.cullingMask field.
    // Unity's serialized member names/types/order match TDI28358+28441; old main/inset assets stay untouched.
    // This is deliberately not CLR-inheritance parity, and its import shape must be exercised by native reimport.
    [Serializable] public sealed class LiveTimelineKeyMonitorCameraPositionData : LiveTimelineKeyWithInterpolate
    {
        public LiveCameraPositionType setType;
        public Vector3 position;
        public Vector3 charaPos;
        public Vector3 CharaPositionAtStartFrame;
        public bool IsUseCharaPositionAtPrevKeyStartFrame;
        public Vector3[] bezierPoints;
        public LiveCharaPositionFlag charaRelativeBase;
        public LiveCameraCharaParts charaRelativeParts;
        public float traceSpeed;
        public float nearClip, farClip;
        public LiveCameraCullingLayer cullingLayer;
        public LiveCameraBgColorType BgColorType;
        public Color BgColor;
        public int BgColorTargetCharacterIndex;
        public bool IsAttachedToProps;
        public int PropsIndex, PropsAttachNodeIndex;
        public bool enable;
        public float fov = 30f; // constructor0x4E1D345
        public float roll;
        public LiveCameraCullingLayer cullingMask; // native derived +0xB4, serialized exactly once

        public Color ResolveBackground(LiveCharacterColor.PaletteLookup palette)
        {
            var value = new LiveTimelineKeyCameraPositionData
            {
                BgColorType = BgColorType, BgColor = BgColor,
                BgColorTargetCharacterIndex = BgColorTargetCharacterIndex, attribute = attribute
            };
            return LiveCameraBackgroundColor.Resolve(value, palette);
        }

        public void ApplyNativeCullingMigration()
        {
            //0x4E1D2C0: one-time legacy-mask copy, then enable the culling field and preserve the high signed bit.
            if (((int)attribute & int.MinValue) != 0) return;
            cullingLayer = cullingMask;
            attribute = (LiveTimelineKeyAttribute)((int)attribute | 0x20000 | int.MinValue);
        }
    }
    [Serializable] public sealed class LiveTimelineKeyMonitorCameraPositionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMonitorCameraPositionData> { }
    [Serializable] public sealed class LiveTimelineMonitorCameraPositionData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyMonitorCameraPositionDataList keys = new LiveTimelineKeyMonitorCameraPositionDataList(); }

    [Serializable] public sealed class LiveTimelineKeyMonitorCameraLookAtData : LiveTimelineKeyCameraLookAtData
    {
        public Vector3 CharaPositionAtStartFrame;
        public bool IsUseCharaPositionAtPrevKeyStartFrame;
        public bool IsAttachedToProps;
        public int PropsIndex, PropsAttachNodeIndex;
    }
    [Serializable] public sealed class LiveTimelineKeyMonitorCameraLookAtDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMonitorCameraLookAtData> { }
    [Serializable] public sealed class LiveTimelineMonitorCameraLookAtData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyMonitorCameraLookAtDataList keys = new LiveTimelineKeyMonitorCameraLookAtDataList(); }
}
