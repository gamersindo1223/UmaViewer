// ============================================================================
//  Gallop.CutIn.Cutt.CutInTimelineWorkSheet — one per-camera CutIn timeline sheet.
//  Faithful Phase-1 port of dump_windows.cs / decoded_windows CutInTimelineWorkSheet.
//  Serialized FIELD names copied VERBATIM from the CutIn dump (Unity binds bundle
//  MonoBehaviour data by field name). The 42 channel-list types are created in the
//  Channels phase (listed in typesReferenced); this sheet only declares the fields.
// ============================================================================
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    public class CutInTimelineWorkSheet : ScriptableObject
    {
        // ---- scalar header fields ----
        public string[] sVersionList;
        public string _version;
        public bool _enableAtRuntime;
        public bool _enableAtEdit;
        public float _endTimeLength;
        public int _resumePointFrame;
        public int _resumeEndPointFrame;
        public PlayRequireType _playRequireType;
        public int _cuttIndex;
        public int _skillNameFrame;
        public bool IsSubEmitterUse;

        // ---- 42 channel list fields (types created in the Channels phase) ----
        public TimelineKeyCameraPositionDataList _cameraPosKeys;
        public TimelineKeyCameraLookAtDataList _cameraLookAtKeys;
        public TimelineKeyCameraFovDataList _cameraFovKeys;
        public TimelineKeyCameraRollDataList _cameraRollKeys;
        public TimelineKeyEventDataList _eventKeys;
        public List<TimelineCharacterGroupData> _characterList;
        public TimelineKeyCameraMotionDataList _cameraMotionKeys;
        public List<TimelineSoundData> _soundList;
        public List<TimelineEffectData> _effectList;
        public List<TimelineBackGroundData> _bgList;
        public List<TimelinePostEffectData> _postEffectList;
        public List<TimelineLightShaftsData> _lightShaftsList;
        public List<TimelineBlinkLightData> _blinkLightList;
        public List<TimelineLightProjectionData> _lightProjectionList;
        public List<TimelineMirrorScanLightData> _mirrorScanLightList;
        public List<TimelineSpotLightData> _spotLightList;
        public TimelineKeyTimeScaleDataList _timeScaleList;
        public TimelineEnvironmentGroupData _environment;
        public TimelineKeyCameraParamDataList _cameraParamKeys;
        public TimelineKeyCameraTargetCharaDataList _cameraTargetCharaKeys;
        public List<TimelineMultiCameraGroupData> _multiCameraList;
        public List<TimelineMonitorCameraGroupData> _monitorCameraList;
        public TimelineKeyWordList _wordKeys;
        public TimelineKeyMultiLightShadowDataList MultiLightShadowList;
        public List<TimelineAdditionalLightData> AdditionalLightList;
        public List<TimelineConditionCameraParamData> ConditionalCameraParamList;
        public List<TimelineCharaPropData> CharaPropList;
        public List<TimelineChoreographyCyalumeData> ChoreographyCyalumeList;
        public List<TimelineAudienceData> AudienceList;
        public List<TimelineCyalumeControlData> CyalumeControlList;
        public List<TimelineMobControlData> MobControlList;
        public List<TimelineSupportCardData> SupportCardList;
        public TimelineKeyMaskCameraDataList MaskCameraDataList;
        public List<TimelineMiniCharacterGroupData> MiniCharacterDataList;
        public TimelineKeyCameraLayerDataList CameraLayerKeys;
        public TimelineKeyCameraBackGroundDataList CameraBackGroundKeys;
        public List<TimelineBackGround2D> BackGround2DList;
        public List<TimelineStencilMask> StencliMaskDataList;
        public List<TimelineUVScrollLightGroupData> UVScrollLightGroupDataList;
        public List<TimelineFovOffset> FovOffsetDataList;
        public List<TimelineAudienceCharacterGroupData> AudienceModelList;
        public ITimelineKeyDataList[] _keysArray;

        public bool IsEnable() => _enableAtRuntime;
    }
}
