// Gallop.CutIn.Cutt camera-param channel (dump_windows.cs @492308-492361). Fields verbatim from dump.cs.
using System;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    [Serializable]
    public class TimelineKeyCameraParamData : TimelineKeyWithInterpolate
    {
        public bool _isValidBillBoardMode;
        public RotationType _billBoardRotationType;
        public bool _useCameraOpaqueTexture;
        public KeyFloatSlider _cameraOpaqueTextureSizeRate;
        public KeyFloat _nearClipPlane;
        public KeyFloat _farClipPlane;
        public bool IsChangeLayer;
        public bool UseCHARLayer;
        public bool UseCharacter3D0Layer;
        public bool UseShadowOffset;
        public KeyFloat ShadowOffsetX;
        public KeyFloat ShadowOffsetY;
        public KeyFloat ShadowScale;
        public KeyInt RenderingLayerMask;
        public KeyVector3 PositionOffset;
        public KeyVector3 RotationOffset;

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.CameraParam;
    }

    [Serializable]
    public class TimelineKeyCameraParamDataList : TimelineKeyDataListTemplate<TimelineKeyCameraParamData> { }

    // Group wrapper (worksheet uses the DataList directly, but the group exists in dump.cs @492308).
    [Serializable]
    public class TimelineCameraParamData
    {
        public TimelineKeyCameraParamDataList _keys;
        public string _name;
    }
}
