using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // Serialized data carrier; playback is owned by GachaReplaySession.
    public sealed class CutInTimelineWorkSheet : ScriptableObject
    {
        public string _version;
        public bool _enableAtRuntime;
        public bool _enableAtEdit;
        public float _endTimeLength;
        public int _resumePointFrame;
        public int _resumeEndPointFrame;
        public int _playRequireType;
        public int _cuttIndex;
        public int _skillNameFrame;
        public bool IsSubEmitterUse;
        public TimelineKeyCameraPositionDataList _cameraPosKeys;
        public TimelineKeyCameraLookAtDataList _cameraLookAtKeys;
        public TimelineKeyCameraFovDataList _cameraFovKeys;
        public TimelineKeyEventDataList _eventKeys;
        public List<TimelineCharacterGroupData> _characterList = new List<TimelineCharacterGroupData>();
        public TimelineKeyCameraMotionDataList _cameraMotionKeys;
        public List<TimelineSoundData> _soundList = new List<TimelineSoundData>();
        public List<TimelineEffectData> _effectList = new List<TimelineEffectData>();
        public List<TimelineBackGroundData> _bgList = new List<TimelineBackGroundData>();
        public List<TimelinePostEffectData> _postEffectList = new List<TimelinePostEffectData>();
        public List<TimelineLightShaftsData> _lightShaftsList = new List<TimelineLightShaftsData>();
        public List<TimelineBlinkLightData> _blinkLightList = new List<TimelineBlinkLightData>();
        public List<TimelineLightProjectionData> _lightProjectionList = new List<TimelineLightProjectionData>();
        public List<TimelineMirrorScanLightData> _mirrorScanLightList = new List<TimelineMirrorScanLightData>();
        public List<TimelineSpotLightData> _spotLightList = new List<TimelineSpotLightData>();
        public TimelineKeyTimeScaleDataList _timeScaleList;
        public TimelineEnvironmentGroupData _environment;
        public TimelineKeyCameraParamDataList _cameraParamKeys;
        public TimelineKeyCameraTargetCharaDataList _cameraTargetCharaKeys;
        public List<TimelineMultiCameraGroupData> _multiCameraList = new List<TimelineMultiCameraGroupData>();
        public List<TimelineMonitorCameraGroupData> _monitorCameraList = new List<TimelineMonitorCameraGroupData>();
        public TimelineKeyWordList _wordKeys;
        public TimelineKeyMultiLightShadowDataList MultiLightShadowList;
        public List<TimelineAdditionalLightData> AdditionalLightList = new List<TimelineAdditionalLightData>();
        public List<TimelineConditionCameraParamData> ConditionalCameraParamList = new List<TimelineConditionCameraParamData>();
        public List<TimelineCharaPropData> CharaPropList = new List<TimelineCharaPropData>();
        public List<TimelineChoreographyCyalumeData> ChoreographyCyalumeList = new List<TimelineChoreographyCyalumeData>();
        public List<TimelineAudienceData> AudienceList = new List<TimelineAudienceData>();
        public List<TimelineCyalumeControlData> CyalumeControlList = new List<TimelineCyalumeControlData>();
        public List<TimelineMobControlData> MobControlList = new List<TimelineMobControlData>();
        public List<TimelineSupportCardData> SupportCardList = new List<TimelineSupportCardData>();
        public TimelineKeyMaskCameraDataList MaskCameraDataList;
        public List<TimelineMiniCharacterGroupData> MiniCharacterDataList = new List<TimelineMiniCharacterGroupData>();
        public TimelineKeyCameraLayerDataList CameraLayerKeys;
        public TimelineKeyCameraBackGroundDataList CameraBackGroundKeys;
        public List<TimelineBackGround2D> BackGround2DList = new List<TimelineBackGround2D>();
        public List<TimelineStencilMask> StencliMaskDataList = new List<TimelineStencilMask>();
        public List<TimelineUVScrollLightGroupData> UVScrollLightGroupDataList = new List<TimelineUVScrollLightGroupData>();
        public List<TimelineFovOffset> FovOffsetDataList = new List<TimelineFovOffset>();
        public List<TimelineAudienceCharacterGroupData> AudienceModelList = new List<TimelineAudienceCharacterGroupData>();
    }
}
