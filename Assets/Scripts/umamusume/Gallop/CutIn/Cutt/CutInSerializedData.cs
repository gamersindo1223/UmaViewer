using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{

    // Data only: field layouts read from installed gac_chr_* and crd100101/crd100701 bundles.
    // tools/fidelity/generate_gacha_schema.py records input hashes; no authored values are baked here.
    [Serializable]
    public class CutInTimelineKey
    {
        public int _frame;
        public int _attribute;
    }

    [Serializable]
    public class InterpolateParameter
    {
        public int _interpolateType;
        public AnimationCurve _curve;
        public int _easingType;
        public bool _isPrevCurveLink;
        public bool _isNextCurveLink;
        public bool _isUseTimeUpdate;
    }

    [Serializable]
    public class TimelineKeyCameraPositionData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int setType;
        public Vector3 posDirect;
        public string posTransformName;
        public Vector3 offset;
        public List<Vector3> bezierPoints = new List<Vector3>();
        public bool isPrevCPLink;
        public bool isNextCPLink;
        public bool IsValid;
        public bool IsDisableLookAt;
    }

    [Serializable]
    public class TimelineKeyCameraPositionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraPositionData> thisList = new List<TimelineKeyCameraPositionData>();
    }

    [Serializable]
    public class TimelineKeyCameraLookAtData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int lookAtType;
        public string lookAtTransformName;
        public Vector3 rotation;
        public float eyeLength;
        public Vector3 offset;
        public List<Vector3> bezierPoints = new List<Vector3>();
        public bool IsValid;
    }

    [Serializable]
    public class TimelineKeyCameraLookAtDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraLookAtData> thisList = new List<TimelineKeyCameraLookAtData>();
    }

    [Serializable]
    public class TimelineKeyCameraFovData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int fovType;
        public float fov;
        public bool IsValid;
    }

    [Serializable]
    public class TimelineKeyCameraFovDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraFovData> thisList = new List<TimelineKeyCameraFovData>();
    }

    [Serializable]
    public class EventData
    {
        public int eventId;
        public string serializedParamter;
    }

    [Serializable]
    public class TimelineKeyEventData : CutInTimelineKey
    {
        public List<EventData> eventList = new List<EventData>();
    }

    [Serializable]
    public class TimelineKeyEventDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyEventData> thisList = new List<TimelineKeyEventData>();
    }

    [Serializable]
    public class CutInTimelineAttachData
    {
        public bool IsAttach;
        public bool IsDetach;
        public bool IsAttachPreLateUpdate;
        public bool IsDetachStayTransform;
        public string AttachLocator;
        public string AttachLocatorSearchId;
        public int AttachIndex;
        public bool IsApplyAttachPos;
        public bool IsApplyAttachPosX;
        public bool IsApplyAttachPosY;
        public bool IsApplyAttachPosZ;
        public bool IsApplyAttachRotation;
        public bool IsApplyAttachScale;
        public bool IsApplyCharaScale;
    }

    [Serializable]
    public class TimelineKeyCharacterData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool _usePosition;
        public bool _useRotation;
        public bool _useAddPos;
        public Vector3 _addPos;
        public bool _useFillColor;
        public Color _fillColor;
        public bool _useAddColor;
        public Color _addColor;
        public bool _changeShader;
        public string _shaderName;
        public bool _changeSortOrder;
        public int _sortOrder;
        public bool _useNeckRotation;
        public Vector3 _minNeckRot;
        public Vector3 _maxNeckRot;
        public bool _resetNeckRotation;
        public bool _visible;
        public List<bool> _enableCySpringList = new List<bool>();
        public List<string> _targetCySpringNameList = new List<string>();
        public bool _useCySpringSwapTargetData;
        public bool _enableCySpringSwapTarget;
        public UnityEngine.Object _cutInCySpringSwapTargetData;
        public bool _pauseCySpring;
        public List<int> _targetPauseCySpringCharaIdList = new List<int>();
        public bool _resumeCySpring;
        public List<int> _targetResumeCySpringCharaIdList = new List<int>();
        public bool _isAffectOwnerRotation;
        public float CySpringRate;
        public bool _isValidSkirtEnable;
        public bool _isEnableSkirt;
        public bool IsValidTransformExpression;
        public bool IsEnableBodyExpression;
        public bool IsEnableHeadExpression;
        public bool _isSkillCutInOption;
        public bool _isOrtho;
        public bool _isMask;
        public bool IsHideMayu;
        public bool IsMayuControl;
        public bool IsEyePupli;
        public bool IsPartsScale;
        public bool IsPartsControl;
        public bool IsEmissiveColor;
        public Color EmissiveColor;
        public bool _isEnableHeightScale;
        public float _heightScale;
        public bool _isOverrideCharacterMaxMinHeight;
        public float _overrideMinHeight;
        public float _overrideMaxHeight;
        public bool IsChangeLayer;
        public int Layer;
        public bool IsUseUpdateOrder;
        public int UpdateOrder;
        public bool IsUseClothCategoryOverride;
        public int _overrideClothCategory;
    }

    [Serializable]
    public class TimelineKeyCharacterDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterData> thisList = new List<TimelineKeyCharacterData>();
        public int _selectCharaId;
        public int _selectClothId;
        public bool _isOverrideZekkenByTimeline;
        public int _zekkenColor;
        public int _zekkenFontColor;
        public int _frameColor;
        public int _zekkenNo;
        public int _backDancerColorId;
        public bool _isUseIKAnimation;
        public int _selectHeadId;
        public bool _isUseDressDataHeadModelSubId;
        public bool _isDirt;
        public bool _isWet;
        public bool _isForceTransformOffset;
        public bool _isForceDisableTransformOffset;
        public bool _isUseClothCategoryOverride;
        public int _overrideClothCategory;
        public int _characterType;
        public bool _isDisabledFaceOverride;
        public int _charaIndex;
        public bool _isSwapCharacterTimeline;
        public int _swapTimelineCharaIndex;
        public bool _isKeepCuttDressId;
        public bool _isLateUpdateCharacterIK;
        public bool _useLoadedModel;
        public bool IsRandom;
    }

    [Serializable]
    public class OverrideBodyHeadTimeDataForRunMode
    {
        public int PersonalityType;
        public int RunningType;
        public float OffsetTime;
    }

    [Serializable]
    public class AnimatorParameter
    {
        public string _name;
        public int _type;
        public string _value;
    }

    [Serializable]
    public class GenderMotionSet
    {
        public List<AnimationClip> _genderClipArray = new List<AnimationClip>();
    }

    [Serializable]
    public class KeyBool
    {
        public bool _isValid;
        public bool _value;
    }

    [Serializable]
    public class KeyFloat
    {
        public bool _isValid;
        public float _value;
    }

    [Serializable]
    public class ReplaceClipCySpringDisableData
    {
        public List<string> _disableBoneNameArray = new List<string>();
    }

    [Serializable]
    public class SwapAnimationCharaDressParameter
    {
        public int _charaId;
        public int _dressId;
        public int _bodyReplaceAnimationIndex;
    }

    [Serializable]
    public class TimelineKeyCharacterMotionData : CutInTimelineKey
    {
        public float _motionHeadTime;
        public float _playLength;
        public float _playSpeed;
        public bool _loop;
        public AnimationClip _clip;
        public bool _isUseTypeMotion;
        public bool _isOverrideCharaType;
        public int _overrideCharaTypeTargetScene;
        public int _overrideCharaTypeTargetCut;
        public int _overrideCharaTypeTargetType;
        public int _typeMotionFlags;
        public bool _isUseHeightDiffMotion;
        public bool _isUseCompareHeightDiffMotion;
        public bool _isUseCompareHeightDiffMotionByCharaSelfScale;
        public bool _isUseRunMode;
        public List<OverrideBodyHeadTimeDataForRunMode> _overrideBodyHeadTimeListForRunMode = new List<OverrideBodyHeadTimeDataForRunMode>();
        public bool _isEnableWaitingTime;
        public bool _isResetCyspring;
        public List<AnimatorParameter> _animatorParameterList = new List<AnimatorParameter>();
        public bool _interpolate;
        public bool ResetEyeHighlightAnimation;
        public bool IsEyeHighlightPlayTime;
        public bool IsNeedUpdateEyeHighlightFromTimeline;
        public bool IsForceApplyFacialAimation;
        public List<AnimationClip> _bodyClips = new List<AnimationClip>();
        public AnimationClip _bodyClip;
        public bool _isGenderDiffBody;
        public List<GenderMotionSet> _bodyGenderMotionSetArray = new List<GenderMotionSet>();
        public UnityEngine.Object _facialClip;
        public bool _isGenderDiffFacial;
        public List<UnityEngine.Object> _facialClipGenderArray = new List<UnityEngine.Object>();
        public Gallop.FacialAdditiveMotionAsset _facialAdditiveMotionAsset;
        public AnimationClip _positionClip;
        public bool _isGenderDiffPosition;
        public List<AnimationClip> _positionClipGenderArray = new List<AnimationClip>();
        public UnityEngine.Object _earClip;
        public bool _isGenderDiffEar;
        public List<UnityEngine.Object> _earClipGenderArray = new List<UnityEngine.Object>();
        public int _bodyMotionType;
        public int _facialMotionType;
        public int _earMotionType;
        public int _positionMotionType;
        public string _bodyClipName;
        public string _heightDiffMotionName;
        public KeyBool _isBodyClipHeadTime;
        public KeyFloat _bodyClipHeadTime;
        public KeyFloat _bodyClipLength;
        public KeyFloat _bodyClipPlaySpeed;
        public string _facialClipName;
        public KeyBool _isFacialClipHeadTime;
        public KeyFloat _facialClipHeadTime;
        public KeyFloat _facialClipLength;
        public KeyFloat _facialClipPlaySpeed;
        public string _earClipName;
        public KeyBool _isEarClipHeadTime;
        public KeyFloat _earClipHeadTime;
        public KeyFloat _earClipLength;
        public KeyFloat _earClipPlaySpeed;
        public string _positionClipName;
        public KeyBool _isPositionClipHeadTime;
        public KeyFloat _positionClipHeadTime;
        public KeyFloat _positionClipLength;
        public KeyFloat _positionClipPlaySpeed;
        public KeyBool _isApplyPositionClipScale;
        public List<AnimationClip> _bodyReplaceClip1 = new List<AnimationClip>();
        public List<AnimationClip> _bodyReplaceClip2 = new List<AnimationClip>();
        public List<AnimationClip> _bodyReplaceClip3 = new List<AnimationClip>();
        public List<ReplaceClipCySpringDisableData> _bodyReplaceClipCySpringDisableDataList1 = new List<ReplaceClipCySpringDisableData>();
        public List<ReplaceClipCySpringDisableData> _bodyReplaceClipCySpringDisableDataList2 = new List<ReplaceClipCySpringDisableData>();
        public List<ReplaceClipCySpringDisableData> _bodyReplaceClipCySpringDisableDataList3 = new List<ReplaceClipCySpringDisableData>();
        public List<AnimationClip> _bodyReplacableClips = new List<AnimationClip>();
        public List<UnityEngine.Object> _facialReplacableClips = new List<UnityEngine.Object>();
        public List<UnityEngine.Object> _earReplacableClips = new List<UnityEngine.Object>();
        public List<AnimationClip> _positionReplacableClips = new List<AnimationClip>();
        public string _label;
        public bool _isUseSwapMotion;
        public int _swapType;
        public bool _isUseTimeScaleToTotalMotionTime;
        public bool _isValidBodyTimeScaleCurve;
        public bool _isValidPositionTimeScaleCurve;
        public bool _isValidFacialTimeScaleCurve;
        public bool _isValidCySpringTimeScaleCurve;
        public bool _isUseEventSwapMotion;
        public bool _isUseSwapMotionWithCharaIdDressId;
        public List<SwapAnimationCharaDressParameter> _swapMotionCharaDressParameterList1 = new List<SwapAnimationCharaDressParameter>();
        public List<SwapAnimationCharaDressParameter> _swapMotionCharaDressParameterList2 = new List<SwapAnimationCharaDressParameter>();
        public List<SwapAnimationCharaDressParameter> _swapMotionCharaDressParameterList3 = new List<SwapAnimationCharaDressParameter>();
        public bool _isUseSwapBodyMotionByCharaId;
        public bool _isUseSwapFaceMotionByCharaId;
        public bool _isUseSwapEarMotionByCharaId;
        public bool _isUseSwapPositionMotionByCharaId;
    }

    [Serializable]
    public class TimelineKeyCharacterMotionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterMotionData> thisList = new List<TimelineKeyCharacterMotionData>();
    }

    [Serializable]
    public class TimelineKeyCharacterEyeData : CutInTimelineKey
    {
        public bool IsEnableEyeCorrection;
        public int TargetType;
        public string TargetGameObjectName;
        public string SearchId;
        public int VerticalRatePer;
        public int HorizontalRatePer;
        public int SpeedRatePer;
        public int Speed;
        public int Time;
        public bool IsEnabledDurationTime;
        public int InterpolateType;
        public int VerticalType;
        public int HorizontalType;
    }

    [Serializable]
    public class TimelineKeyCharacterEyeDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterEyeData> thisList = new List<TimelineKeyCharacterEyeData>();
    }

    [Serializable]
    public class KeyVector3
    {
        public bool _isValid;
        public Vector3 _value;
    }

    [Serializable]
    public class KeyColor
    {
        public bool _isValid;
        public Color _value;
    }

    [Serializable]
    public class KeyFloatSlider
    {
        public bool _isValid;
        public float _value;
    }

    [Serializable]
    public class KeyEnum
    {
        public bool _isValid;
        public int _intValue;
    }

    [Serializable]
    public class KeyString
    {
        public bool _isValid;
        public string _value;
    }

    [Serializable]
    public class TimelineKeyCharacterColorData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyVector3 LightDir;
        public KeyColor RimColor;
        public KeyFloatSlider RimStep;
        public KeyFloatSlider RimFeather;
        public KeyFloatSlider RimSpecRate;
        public KeyFloat GlobalRimShadowRate;
        public KeyBool CameraFollow;
        public KeyFloat RimHorizonOffset;
        public KeyFloat RimVerticalOffset;
        public KeyFloat RimHorizonOffset2;
        public KeyFloat RimVerticalOffset2;
        public KeyColor RimColor2;
        public KeyFloatSlider RimStep2;
        public KeyFloatSlider RimFeather2;
        public KeyFloatSlider RimSpecRate2;
        public KeyFloat GlobalRimShadowRate2;
        public KeyColor CharaColor;
        public KeyFloat ColorPower;
        public KeyFloatSlider ToonFeather;
        public KeyFloatSlider ToonStep;
        public KeyColor ToonDarkColor;
        public KeyColor ToonBrightColor;
        public KeyFloat VertexColorToonPower;
        public KeyFloatSlider EnvRate;
        public KeyFloatSlider EnvBias;
        public KeyFloatSlider Silhouette;
        public KeyFloatSlider Saturation;
        public KeyFloat OutlineWidthPower;
        public KeyColor OutlineColor;
        public KeyEnum OutlineColorBlendType;
        public KeyColor SpecularColor;
        public KeyBool RestoreSpecularColor;
        public KeyFloat SpecularPower;
        public KeyBool RestoreSpecularPower;
        public KeyBool IsUseModelGradient;
        public KeyEnum GradientInputMode;
        public KeyVector3 GradientStartWorldPosition;
        public KeyVector3 GradientEndWorldPosition;
        public KeyColor GradientTopColor;
        public KeyColor GradientBottomColor;
        public KeyString GradientStartNodeName;
        public KeyVector3 GradientStartNodeOffset;
        public KeyString GradientEndNodeName;
        public KeyVector3 GradientEndNodeOffset;
        public KeyFloat GradientScale;
        public KeyFloat GradientOffset;
        public KeyFloatSlider GradientBlendAlpha;
        public KeyEnum GradientBlendMode;
        public KeyBool IsGradientScreenMode;
        public KeyBool IsGradientOutline;
        public KeyFloatSlider CheekPretenseThreshold;
        public KeyFloatSlider NosePretenseThreshold;
        public KeyFloatSlider CylinderBlend;
        public KeyFloatSlider HairNormalBlend;
        public KeyEnum UseOriginalDirectionalLight;
        public KeyVector3 OriginalDirectionalLightDir;
        public KeyFloatSlider EyeToonStep;
        public KeyFloatSlider EyeToonFeather;
        public KeyFloatSlider EyeSilhouette;
        public KeyFloatSlider EyeSaturation;
        public KeyColor CharacterShadowColor;
        public KeyFloatSlider EmissiveScrollTimeScale;
        public KeyFloatSlider EmissiveScrollEnergyScale;
        public KeyFloatSlider EmissiveIntensity;
        public KeyFloatSlider EmissiveRimPower;
        public KeyFloatSlider EmissiveRimIntensity;
        public KeyBool IsEmissiveCenter;
    }

    [Serializable]
    public class TimeData
    {
        public int _season;
        public int _time;
        public int _weather;
        public List<int> RaceInstanceIdArray = new List<int>();
    }

    [Serializable]
    public class TimelineKeyCharacterColorDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterColorData> thisList = new List<TimelineKeyCharacterColorData>();
        public TimeData TimeData;
    }

    [Serializable]
    public class CySpringWindParam
    {
        public bool _isEnableVertical;
        public bool _isEnableHorizontal;
        public float _verticalCycle;
        public float _horizontalCycle;
        public float _verticalAngleWidth;
        public float _horizontalAngleWidth;
        public int _partsMask;
        public List<float> _powerScaleArray = new List<float>();
        public Vector3 _direction;
        public Vector3 _right;
        public bool _isLocalDirection;
    }

    [Serializable]
    public class TimelineKeyWindData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public string _label;
        public CySpringWindParam _windParam;
    }

    [Serializable]
    public class TimelineKeyWindDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyWindData> thisList = new List<TimelineKeyWindData>();
    }

    [Serializable]
    public class KeyInt
    {
        public bool _isValid;
        public int _value;
    }

    [Serializable]
    public class TimelineKeyCharacterShadowData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int _shadowType;
        public KeyFloat _angle;
        public KeyVector3 _angles;
        public KeyColor _color;
        public KeyFloat _loopTime;
        public KeyVector3 _offset;
        public KeyVector3 _scale;
        public KeyInt _renderQueue;
        public bool _hipLink;
        public bool _heightLink;
        public KeyFloat _shadowPower;
    }

    [Serializable]
    public class TimelineKeyCharacterShadowDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterShadowData> thisList = new List<TimelineKeyCharacterShadowData>();
    }

    [Serializable]
    public class TimelineKeyCharacterFootSmokeData : CutInTimelineKey
    {
        public float _smokeTiming;
        public bool _playSmoke;
    }

    [Serializable]
    public class TimelineKeyCharacterFootSmokeDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterFootSmokeData> thisList = new List<TimelineKeyCharacterFootSmokeData>();
    }

    [Serializable]
    public class SweatInfo
    {
        public bool _isEnable;
        public KeyVector3 _offset;
        public KeyFloat _strength;
        public KeyFloat _threshHold;
        public KeyFloat _colorPower;
        public KeyColor _color;
    }

    [Serializable]
    public class TimelineKeyCharacterSweatData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public List<SweatInfo> _sweatInfo = new List<SweatInfo>();
    }

    [Serializable]
    public class TimelineKeyCharacterSweatDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterSweatData> thisList = new List<TimelineKeyCharacterSweatData>();
    }

    [Serializable]
    public class CollisionInfo
    {
        public bool _isEnable;
        public KeyVector3 _center;
        public KeyVector3 _rotation;
        public int _attachObjectType;
        public string _attachPrefabId;
        public string _attachNodeName;
        public int CollisionType;
        public float Radius;
        public KeyVector3 Offset;
        public KeyVector3 Offset2;
        public bool IsInner;
        public bool IsApplyHead;
        public bool IsApplyBody;
        public bool IsApplyTail;
        public List<string> FilterSpringNodeList = new List<string>();
        public List<string> FilterSpringGroupList = new List<string>();
        public int FilterSpringNodeCacheIndex;
        public bool IsFilterSpringNodeExclusive;
    }

    [Serializable]
    public class TimelineKeyCharacterCollisionData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public CollisionInfo _collisionInfo;
    }

    [Serializable]
    public class TimelineKeyCharacterCollisionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterCollisionData> thisList = new List<TimelineKeyCharacterCollisionData>();
    }

    [Serializable]
    public class CollisionInfo_52d3ee26
    {
        public List<string> CollisionNameArray = new List<string>();
        public List<bool> EnableCollisionArray = new List<bool>();
        public List<string> SpringCollisionNameArray = new List<string>();
        public List<bool> EnableSpringCollisionArray = new List<bool>();
    }

    [Serializable]
    public class TimelineKeyCharacterSpringCollisionData : CutInTimelineKey
    {
        public CollisionInfo_52d3ee26 _collisionInfo;
    }

    [Serializable]
    public class TimelineKeyCharacterSpringCollisionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterSpringCollisionData> thisList = new List<TimelineKeyCharacterSpringCollisionData>();
    }

    [Serializable]
    public class IKTargetInfo
    {
        public int TargetType;
        public string TargetName;
    }

    [Serializable]
    public class IKInfo
    {
        public List<KeyFloat> _ikAlphaList = new List<KeyFloat>();
        public List<IKTargetInfo> IKTargetInfoArray = new List<IKTargetInfo>();
    }

    [Serializable]
    public class TimelineKeyCharacterIKData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public IKInfo _ikInfo;
    }

    [Serializable]
    public class TimelineKeyCharacterIKDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterIKData> thisList = new List<TimelineKeyCharacterIKData>();
    }

    [Serializable]
    public class TimelineKeyCharacterPartsData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsVisible;
        public bool IsApplyToSpecificCharaId;
        public int SpecificCharaId;
    }

    [Serializable]
    public class TimelineKeyCharacterPartsDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterPartsData> thisList = new List<TimelineKeyCharacterPartsData>();
        public string RendererName;
        public int RendererHash;
    }

    [Serializable]
    public class TimelineKeyCharacterDirtData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyFloatSlider DirtEnergyR;
        public KeyFloatSlider DirtEnergyG;
        public KeyFloatSlider DirtEnergyB;
        public KeyColor DirtColor;
        public KeyColor DirtRimSpecularColor;
        public KeyColor DirtToonColor;
    }

    [Serializable]
    public class TimelineKeyCharacterDirtDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterDirtData> thisList = new List<TimelineKeyCharacterDirtData>();
    }

    [Serializable]
    public class NameNodeParam
    {
        public string Name;
        public int NameHash;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
        public bool AddTransformPosition;
        public bool AddTransformRotation;
        public bool AddTransformScale;
    }

    [Serializable]
    public class CharacterNodeData
    {
        public KeyVector3 HeadRotateOffset;
        public KeyVector3 NeckRotateOffset;
        public KeyVector3 ChestRotateOffset;
        public KeyVector3 SpineRotateOffset;
        public KeyVector3 WaistRotateOffset;
        public List<NameNodeParam> NameNodeParamArray = new List<NameNodeParam>();
    }

    [Serializable]
    public class TimelineKeyCharacterNodeData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyVector3 HeadRotateOffset;
        public KeyVector3 NeckRotateOffset;
        public KeyVector3 ChestRotateOffset;
        public KeyVector3 SpineRotateOffset;
        public KeyVector3 WaistRotateOffset;
        public List<NameNodeParam> NameNodeParamArray = new List<NameNodeParam>();
        public bool IsUseParamForPersonal;
        public List<CharacterNodeData> PersonalNodeDataArray = new List<CharacterNodeData>();
    }

    [Serializable]
    public class TimelineKeyCharacterNodeDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterNodeData> thisList = new List<TimelineKeyCharacterNodeData>();
    }

    [Serializable]
    public class TimelineKeyCharacterAuraData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsEnable;
        public float Fresnel;
        public float Threshold;
        public float Intensity;
        public float Spread;
        public float Distortion;
        public float Fluctuation;
        public float Speed;
        public Color Color;
        public Vector3 OffsetViewDirection;
    }

    [Serializable]
    public class TimelineKeyCharacterAuraDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterAuraData> thisList = new List<TimelineKeyCharacterAuraData>();
    }

    [Serializable]
    public class TimelineKeyCharacterHologramData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsEnable;
        public bool IsHologramOnly;
        public float FlickerSpeed;
        public float FlickerIntensity;
        public Texture2D NoiseTex;
        public Vector3 Direction;
        public float ScanTiling;
        public float ScanSpeed;
        public float RimPower;
        public float RimIntensity;
        public float Grain;
        public float GlowTiling;
        public float GlowSpeed;
        public float GlitchSpeed;
        public float GlitchIntensity;
        public int GlitchType;
        public float BaseEmission;
        public float HologramAlpha;
        public Color HologramBaseColor;
        public Color HologramRimColor;
        public float HologramGlowIntensity;
        public bool VoxelEnable;
        public float VoxelSmoothness;
        public float VoxelIntensity;
        public float GlitchNoiseIntensity;
    }

    [Serializable]
    public class TimelineKeyCharacterHologramDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterHologramData> thisList = new List<TimelineKeyCharacterHologramData>();
    }

    [Serializable]
    public class TimelineKeyCharacterMotionBlendData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public float _motionSpeed;
        public float _runBlendRate;
        public bool _isCancelX;
        public bool _isCancelY;
        public bool _isCancelZ;
        public float _cancelRate;
        public bool _isCancelScaleAveragePos;
        public int _cancelOffsetCheckTarget;
        public Vector3 _cancelFixPos;
    }

    [Serializable]
    public class TimelineKeyCharacterMotionBlendDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterMotionBlendData> thisList = new List<TimelineKeyCharacterMotionBlendData>();
    }

    [Serializable]
    public class Param
    {
        public bool IsEnabled;
        public Color Color;
        public float ColorPower;
        public int BlendMode;
        public int PatternType;
        public bool IsReversePattern;
        public float PatternInterval;
        public float PatternLength;
    }

    [Serializable]
    public class TimelineKeyCharacterScreenMappingData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool AppliesNoseShadow;
        public bool AppliesMouthShadow;
        public bool UsesBodyParam;
        public bool UsesFaceParam;
        public bool UsesEyeParam;
        public bool UsesHairParam;
        public bool UsesTailParam;
        public bool UsesAttachmentParam;
        public bool UsesHeadObjParam;
        public Param AllParam;
        public Param BodyParam;
        public Param FaceParam;
        public Param EyeParam;
        public Param HairParam;
        public Param TailParam;
        public Param AttachmentParam;
        public Param HeadObjParam;
    }

    [Serializable]
    public class TimelineKeyCharacterScreenMappingDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterScreenMappingData> thisList = new List<TimelineKeyCharacterScreenMappingData>();
    }

    [Serializable]
    public class TimelineKeyCharacterAlphaData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyFloat CharacterAlpha;
    }

    [Serializable]
    public class TimelineKeyCharacterAlphaDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterAlphaData> thisList = new List<TimelineKeyCharacterAlphaData>();
        public TimeData TimeData;
    }

    [Serializable]
    public class TimelineKeyCharacterScaleFactorData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyFloatSlider ScaleFactor;
        public KeyBool IsCollisionScaleUpdate;
        public KeyBool IsHeadCenterPosAdjust;
    }

    [Serializable]
    public class TimelineKeyCharacterScaleFactorDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterScaleFactorData> thisList = new List<TimelineKeyCharacterScaleFactorData>();
    }

    [Serializable]
    public class TimelineCharacterGroupData
    {
        public int _characterColorNum;
        public int SuperviseHeaderNum;
        public int SuperviseEyeMotionNum;
        public int SuperviseEyebrowMotionNum;
        public int SuperviseMouthMotionNum;
        public int SuperviseEyeTargetNum;
        public int CharacterAlphaNum;
        public int CharacterWindNum;
        public int _characterShadowNum;
        public int _characterFootSmokeNum;
        public int _characterSweatNum;
        public int _characterCollisionNum;
        public int CharacterSpringCollisionNum;
        public int _characterIKNum;
        public int CharacterPartsNum;
        public int CharacterDirtNum;
        public int CharacterNodeNum;
        public int CharacterAuraNum;
        public int CharacterHologramNum;
        public int CharacterMotionBlendNum;
        public int CharacterScreenMappingNum;
        public int CharacterScaleFactorNum;
        public TimelineKeyCharacterDataList _characterKeys;
        public TimelineKeyCharacterMotionDataList _characterMotionKeys;
        public TimelineKeyCharacterEyeDataList CharacterEyeKeys;
        public List<TimelineKeyCharacterColorDataList> _characterColorKeys = new List<TimelineKeyCharacterColorDataList>();
        public List<TimelineKeyWindDataList> CharacterWindKeysArray = new List<TimelineKeyWindDataList>();
        public List<TimelineKeyCharacterShadowDataList> _characterShadowKeys = new List<TimelineKeyCharacterShadowDataList>();
        public List<TimelineKeyCharacterFootSmokeDataList> _characterFootSmokeKeys = new List<TimelineKeyCharacterFootSmokeDataList>();
        public List<TimelineKeyCharacterSweatDataList> _characterSweatKeys = new List<TimelineKeyCharacterSweatDataList>();
        public List<TimelineKeyCharacterCollisionDataList> _characterCollisionKeys = new List<TimelineKeyCharacterCollisionDataList>();
        public List<TimelineKeyCharacterSpringCollisionDataList> CharacterSpringCollisionKeysArray = new List<TimelineKeyCharacterSpringCollisionDataList>();
        public List<TimelineKeyCharacterIKDataList> _characterIKKeys = new List<TimelineKeyCharacterIKDataList>();
        public List<TimelineKeyCharacterPartsDataList> CharacterPartsKeyArray = new List<TimelineKeyCharacterPartsDataList>();
        public List<TimelineKeyCharacterDirtDataList> CharacterDirtKeyArray = new List<TimelineKeyCharacterDirtDataList>();
        public List<TimelineKeyCharacterNodeDataList> CharacterNodeKeyArray = new List<TimelineKeyCharacterNodeDataList>();
        public List<TimelineKeyCharacterAuraDataList> CharacterAuraKeyArray = new List<TimelineKeyCharacterAuraDataList>();
        public List<TimelineKeyCharacterHologramDataList> CharacterHologramKeyArray = new List<TimelineKeyCharacterHologramDataList>();
        public List<TimelineKeyCharacterMotionBlendDataList> CharacterMotionBlendKeyArray = new List<TimelineKeyCharacterMotionBlendDataList>();
        public List<TimelineKeyCharacterScreenMappingDataList> CharacterScreenMappingKeyArray = new List<TimelineKeyCharacterScreenMappingDataList>();
        public List<TimelineKeyCharacterAlphaDataList> _characterAlphaKeyArray = new List<TimelineKeyCharacterAlphaDataList>();
        public List<TimelineKeyCharacterScaleFactorDataList> CharacterScaleFactorKeyArray = new List<TimelineKeyCharacterScaleFactorDataList>();
        public string _characterName;
        public string _characterMotionName;
        public string _characterColorName;
        public string _characterAlphaName;
        public string _characterShadowName;
        public string _characterFootSmokeName;
        public string _characterSweatName;
        public string _characterCollisionName;
    }

    [Serializable]
    public class TimelineKeyCameraMotionData : CutInTimelineKey
    {
        public float _motionHeadTime;
        public float _playLength;
        public float _playSpeed;
        public bool _loop;
        public AnimationClip _clip;
        public bool _isUseTypeMotion;
        public string _label;
        public int _motionType;
        public List<AnimationClip> _replacableClips = new List<AnimationClip>();
        public bool _isGenderDiffCameraMotion;
        public List<AnimationClip> _genderDiffMotionClipArray = new List<AnimationClip>();
        public bool _isValidTimeScaleCurve;
        public bool _isUseTimeScaleToTotalMotionTime;
        public bool _isUseCharaTypeReplacableClips;
        public int _charaTypeReferenceCharaIndex;
        public List<AnimationClip> _charaTypeReplacableClips = new List<AnimationClip>();
        public bool _enable;
    }

    [Serializable]
    public class TimelineKeyCameraMotionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraMotionData> thisList = new List<TimelineKeyCameraMotionData>();
    }

    [Serializable]
    public class SoundData
    {
        public bool _enable;
        public string _sheetName;
        public string _id;
        public bool _play;
        public bool _isVolume;
        public bool _loop;
        public bool _playRaceOnly;
        public bool _keepBgm;
        public float _volume;
        public int _fadeDurationMilliseconds;
        public int _fadeCurveId;
        public int _stopFadeDurationMilliseconds;
    }

    [Serializable]
    public class SoundCharaLinkSettings
    {
        public bool _enable;
        public int _charaTimelineIndex;
    }

    [Serializable]
    public class MotionSeSettings
    {
        public bool _enable;
        public int _defaultFloorMaterialType;
    }

    [Serializable]
    public class SoundCharaTypeData
    {
        public bool _enabledCharaType;
        public bool _enabledSpecificChara;
        public List<int> _specificCharaIdList = new List<int>();
    }

    [Serializable]
    public class Sound3DPanningSettings
    {
        public bool _enable;
        public float _angleScale;
        public bool _enableManualAngle;
        public float _manualAngle;
        public bool _enableManualVolume;
        public float _manualVolume;
        public float _minDistance;
        public float _maxDistance;
    }

    [Serializable]
    public class VoiceData
    {
        public bool _enable;
        public bool _play;
        public int _charaId;
        public int _type;
        public int _skillId;
    }

    [Serializable]
    public class TimelineKeySoundData : CutInTimelineKey
    {
        public SoundData _bgmData;
        public SoundData _seData;
        public SoundCharaLinkSettings _seCharaLinkSettings;
        public MotionSeSettings _motionSeSettings;
        public SoundCharaTypeData _seCharaTypeData;
        public Sound3DPanningSettings _se3DPanningSettings;
        public VoiceData _voiceData;
        public SoundData _envData;
    }

    [Serializable]
    public class TimelineKeySoundDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeySoundData> thisList = new List<TimelineKeySoundData>();
        public List<string> _labelList = new List<string>();
    }

    [Serializable]
    public class TimelineSoundData
    {
        public TimelineKeySoundDataList _keys;
        public string _name;
    }

    [Serializable]
    public class managedReference
    {
        public long rid;
    }

    [Serializable]
    public class managedRefArrayItem
    {
        public long rid;
    }

    [Serializable]
    public class TimelineKeyEffectOverrideData
    {
        public int _charaTimelineIndex;
        public int _overrideConditionType;
        public managedReference _condition;
        public List<managedRefArrayItem> _propertyDataList = new List<managedRefArrayItem>();
    }

    [Serializable]
    public class TimelineKeyEffectData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool _isEnableOverrideByCharaTimeline;
        public int _overrideCharaTimelineIndex;
        public List<TimelineKeyEffectOverrideData> _overrideDataList = new List<TimelineKeyEffectOverrideData>();
        public bool _play;
        public bool _stop;
        public bool _hide;
        public bool IsPause;
        public string PlayLabel;
        public bool _attach;
        public bool _detach;
        public bool _detachStayTransform;
        public int _attachCharacterIndex;
        public string _attachLocator;
        public string _attachLocatorSearchId;
        public bool _attachUsePos;
        public bool _attachUsePosX;
        public bool _attachUsePosY;
        public bool _attachUsePosZ;
        public bool _attachUseRot;
        public bool _attachUseScale;
        public bool _usePosition;
        public bool _useRotation;
        public bool _useLocalRotation;
        public bool _useScale;
        public bool _useFillColor;
        public bool _useNonPostprocessLayer;
        public bool _useUiLayer;
        public bool _useUi3DLayer;
        public bool _useColorCorrectionLayer;
        public bool _useEmissive;
        public bool IsUseMaskLayer;
        public Vector3 _localRot;
        public bool IsApplyGameObjectLayerToEffect;
        public int EffectRendererOrderInLayerOffset;
        public bool IsOrderInLayerOverride;
        public bool IsPlaySimulateTime;
        public bool IsUseFixedTime;
        public bool IsEnableWaitingTime;
        public bool IsUseFixedTimeForShort;
        public bool IsUseFixedTimeForShortLoop;
        public bool IsUseFixedTimeForShortApptime;
        public bool UIIsScaleByAspectRatio;
        public bool _useWorldSpace;
        public int ScreenAlignmentValue;
        public Color _fillColor;
        public Color _emissiveColor;
        public bool _useEnv;
        public bool _useEnvShadowColor;
        public Color _envShadowColor;
        public bool IsUpdateOutline;
        public float OutlineWidth;
        public Color OutlineColor;
        public bool IsUpdateStencil;
        public int StencilValue;
        public int StencilCompare;
        public int StencilOperation;
        public bool _isSkillCutInOption;
        public bool _isOrtho;
        public AnimationClip _clip;
        public KeyFloat _motionHeadTime;
        public KeyFloat _playLength;
        public KeyFloat _playSpeed;
        public bool _isValidTimeScaleCurve;
        public bool _isUseTimeScaleToTotalTime;
        public bool IsUpdateCulling;
        public int CullingMode;
        public bool IsUpdateZIgnore;
        public int ZIgnoreParam;
    }

    [Serializable]
    public class TimelineKeyEffectDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyEffectData> thisList = new List<TimelineKeyEffectData>();
        public int _delayFrame;
        public bool _isValidTimeScaleCurve;
        public bool _isCheckCharacterId;
        public int _playConditionType;
        public int _targetCharacterId;
        public bool _isEnableCharaColor;
        public bool IsEnableCharaSubColor;
        public bool IsEnableUiMainColor;
        public bool IsEnableUiSubColor;
        public bool IsEnableOverrideFillColor;
        public int SelectCharaIndex;
        public int GachaConditionCorridorDoor;
        public int GachaConditionGate;
        public int GachaConditionDoor;
        public int GachaConditionDoorIndex;
        public int GachaConditionChara;
        public int GachaConditionCharaIndex;
        public int GachaConditionAlbumPageIndex;
        public bool HidePanEnd;
        public bool WithOffsetOnZoom;
        public string _searchId;
        public bool IsFlash;
        public string FlashName;
        public bool IsSharedMaterial;
        public bool IsDestroyCuttOutside;
        public bool IsDontStopCuttEnd;
        public KeyBool IsOverrideSubEmitter;
        public bool _isPerfectInversion;
        public int _mirrorInverseType;
        public GameObject _prefab;
        public TimeData _timeData;
    }

    [Serializable]
    public class TimelineEffectData
    {
        public TimelineKeyEffectDataList _keys;
        public string _name;
        public bool IsUseRefCharaPersonality;
        public int TargetRefCharaPersonality;
        public int TargetCharacterIndex;
        public bool IsUseRefBgId;
        public int TargetBgId;
        public int TargetBgSubId;
        public bool UseVariantRaceGroundType;
        public int VariantRaceGroundType;
    }

    [Serializable]
    public class ObjectVisibilityConfig
    {
        public string GameObjectName;
        public bool IsVisible;
    }

    [Serializable]
    public class KeyVector4
    {
        public bool _isValid;
        public Vector4 _value;
    }

    [Serializable]
    public class GrassData
    {
        public Material TargetMaterial;
        public Texture WindDirTexture;
        public Vector2 WindParam;
        public float BaseTimeScale;
        public float WindScale;
    }

    [Serializable]
    public class TimelineKeyBackGroundData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool _visible;
        public List<ObjectVisibilityConfig> _childVisibilityArray = new List<ObjectVisibilityConfig>();
        public bool _isPlay;
        public bool _isValidClip;
        public AnimationClip _clip;
        public bool IsUnbindTime;
        public bool IsTimeAnimationLoop;
        public KeyFloat _motionHeadTime;
        public KeyFloat _playLength;
        public KeyFloat _playSpeed;
        public bool _usePosition;
        public bool _useRotation;
        public bool _useScale;
        public bool _useFillColor;
        public Color _fillColor;
        public bool _useAddColor;
        public Color _addColor;
        public KeyFloat MirrorReflectionRate;
        public KeyFloat MirrorClipPlaneOffset;
        public KeyVector4 MirrorDistortionTileOffset;
        public KeyVector4 MirrorDistortionPower;
        // October TimelineKeyBackGroundData ctor 0x500E4A0; missing serialized options keep native defaults.
        public bool IsEnableMirrorBlur = true;
        public int MirrorBlurDownSample;
        public bool IsToonMirror = true;
        public bool IsEnableMirrorMsaa;
        public KeyFloat PoolWaterClipPlaneOffset;
        public KeyFloat PoolWaterPlaneOffsetY;
        public KeyFloat PoolWaterWaveScale;
        public KeyFloat PoolWaterDistanceFadeByNear;
        public KeyFloat PoolWaterDistanceFadeByFar;
        public KeyFloat PoolWaterDistanceFadeByAlpha;
        public int MonitorCameraIndex;
        public bool IsUpdateProjectionMatrixPreRender;
        public bool IsEnabledMonoBehaviourUpdate;
        public bool IsOrtho;
        public KeyEnum LayerChange;
        public bool UseMaskingFade;
        public float MaskingFadeRate;
        public List<GrassData> GrassList = new List<GrassData>();
        public int GrassBaseFrame;
        public bool IsLoadExternalTexture;
        public string ExternalTextureMateralName;
    }

    [Serializable]
    public class TimelineKeyBackGroundDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyBackGroundData> thisList = new List<TimelineKeyBackGroundData>();
        public int _loadedType;
        public int _positionIndex;
        public GameObject _prefab;
        public int _mirrorType;
    }

    [Serializable]
    public class TimelineBackGroundData
    {
        public TimelineKeyBackGroundDataList _keys;
        public string _name;
        public string SearchId;
    }

    [Serializable]
    public class PostFilmParam
    {
        public int _blendMode;
        public List<Color> _color = new List<Color>();
        public float _depthPower;
        public float DepthClip;
        public float _postFilmPower;
        public Vector2 _postFilmOffsetParam;
        public Vector4 _postFilmOptionParam;
        public float RollAngle;
        public Vector2 FilmScale;
        public bool _inverseVignette;
    }

    [Serializable]
    public class FluctuationParamData
    {
        public bool IsEnable;
        public Vector2 MoveDirection;
        public float MovePower;
        public float Power;
        public float DepthClip;
    }

    [Serializable]
    public class ChromaticAberrationParamData
    {
        public bool IsEnable;
        public Vector2 RedOffset;
        public Vector2 GreenOffset;
        public Vector2 BlueOffset;
        public float Power;
        public float Clip;
        public int Type;
    }

    [Serializable]
    public class ToneCurveParamData
    {
        public bool IsEnable;
        public AnimationCurve ToneAnimationCurve;
        public AnimationCurve MaskToneCurve;
        public Color MinCorrectionLevel;
        public Color MaxCorrectionLevel;
        public Color MaskMinCorrectionLevel;
        public Color MaskMaxCorrectionLevel;
        public float DepthMask;
    }

    [Serializable]
    public class ExposureParamData
    {
        public bool IsEnable;
        public Vector4 ExposureParameter;
        public float DepthMask;
    }

    [Serializable]
    public class TiltShiftParamData
    {
        public int Mode;
        public int Quality;
        public float BlurArea;
        public float MaxBlurSize;
        public int Downsample;
        public Vector2 Offset;
        public float Roll;
    }

    [Serializable]
    public class HatchingParamData
    {
        public int BlendMode;
        public float BlendAlpha;
        public Texture2D NoiseTexture;
        public float StrokeTiling;
        public float StrokeHeight;
        public float StrokeAngle;
        public float StrokeLength;
        public Vector2 CircleMaskOffset;
        public float CircleMaskSize;
        public Vector2 CircleMaskStretchRatio;
        public float CircleMaskAngle;
        public float CircleMaskInnerRatio;
        public float CircleMaskInnerEffect;
    }

    [Serializable]
    public class TransmittedLightParamData
    {
        public bool IsEnable;
        public int Iterations;
        public float Intensity;
        public float Threshold;
        public float BlurSpread;
        public int BloomBlendMode;
    }

    [Serializable]
    public class VortexParamData
    {
        public bool IsEnable;
        public Vector4 Area;
        public float RotVolume;
        public float DepthClip;
    }

    [Serializable]
    public class FilmRollParamData
    {
        public bool IsEnable;
        public Vector2 RollPosition;
        public Vector2 RollMaskSize;
        public Vector2 RollMaskFadeSize;
        public Color RollMaskColor;
        public float NoisePower;
        public bool IsNoiseRandom;
        public Color NoiseColor;
        public Vector2 NoiseRange;
        public float ScanLineSpeed;
        public float ScanLineSize;
        public Vector2 ScanlineBlurSize;
        public float ScanLinePower;
        public int EnqueueTimiing;
    }

    [Serializable]
    public class LetterBoxParamData
    {
        public bool IsEnable;
        public float HeightRatio;
        public Color Color;
    }

    [Serializable]
    public class LensDistortionParamData
    {
        public float Intensity;
        public float IntensityX;
        public float IntensityY;
        public float CenterX;
        public float CenterY;
        public float Scale;
    }

    [Serializable]
    public class TimelineKeyPostEffectData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int MoveBlurType;
        public Vector2 RadialBlurOffset;
        public int RadialBlurDownsample;
        public float RadialBlurStartArea;
        public float RadialBlurEndArea;
        public float RadialBlurPower;
        public int RadialBlurIteration;
        public float DepthPowerFront;
        public float DepthPowerBack;
        public Vector4 DepthCancelRect;
        public float DepthCancelBlendLength;
        public bool IsEnabledDepth;
        public bool IsEnabledDepthCancelRect;
        public bool IsExpandDepthCancelRect;
        public Vector2 RadialBlurEllipseDir;
        public float RadialBlurRollEulerAngles;
        public bool _fadeEnable;
        public Color _fadeColor;
        public bool DistanceFog;
        public bool UseRadialDistance;
        public bool HeightFog;
        public float FogHeight;
        public float FogHeightDensity;
        public float StartDistance;
        public Color FogColor;
        public int SceneFogMode;
        public float SceneFogDensity;
        public float SceneFogStart;
        public float SceneFogEnd;
        public bool _dofEnable;
        public int _dofQuality;
        public int _dofFocalType;
        public float _dofFocalTarget;
        public float _dofFocalSize;
        public Vector3 _dofFocalPosition;
        public int _dofFocalTargetType;
        public float _dofMaxBlurSpread;
        public float _dofSmoothness;
        public float _dofForegroundSize;
        public int DofBlurType;
        public float BallBlurPowerFactor;
        public float BallBlurBrightnessThreshhold;
        public float BallBlurBrightnessIntensity;
        public float BallBlurSpread;
        public bool IsPointBallBlur;
        public bool _colorCorrectionEnable;
        public float _colorCorrectionSaturation;
        public AnimationCurve _colorCorrectionRedChannel;
        public AnimationCurve _colorCorrectionGreenChannel;
        public AnimationCurve _colorCorrectionBlueChannel;
        public uint ColorCorrectionIgnoreCharacterFlags;
        public bool IsColorCorrectionIgnoreDraw;
        public bool DrawDepthForIgnoreCharacterLayer;
        public bool _sunShaftEnable;
        public float _sunShaftsBlurRadius;
        public Color _sunShaftsColor;
        public float _sunShaftsPower;
        public float _sunShaftsCenterBrightness;
        public float _sunShaftsCenterMultiplex;
        public float _sunShaftsKomorebiRate;
        public float _sunShaftsColorLerpRate;
        public float _sunShaftsScreenColorPower;
        public float _sunShaftsEffectColorPower;
        public bool _sunShaftsBoarderClear;
        public Vector3 _sunShaftsPosition;
        public float _sunShaftsBlackLevel;
        public int _sunShaftsScreenBlendMode;
        public int SunShaftsResolution;
        public bool _bloomEnable;
        public float _bloomThreshHold;
        public float _bloomIntensity;
        public float _bloomBlurSize;
        public float _bloomDofWeight;
        public int BloomBlendMode;
        public bool _diffusion;
        public float _diffusionContrast;
        public float _diffusionSaturation;
        public float _diffusionBright;
        public float _diffusionBlurSize;
        public float _diffusionThreshold;
        public bool _oldDof;
        public List<PostFilmParam> _postFilmParam = new List<PostFilmParam>();
        public FluctuationParamData FluctuationParam;
        public ChromaticAberrationParamData ChromaticAberrationParam;
        public ToneCurveParamData ToneCurveParam;
        public ExposureParamData ExposureParam;
        public TiltShiftParamData TiltShiftParam;
        public HatchingParamData HatchingParam;
        public TransmittedLightParamData TransmittedLightParam;
        public VortexParamData VortexParam;
        public FilmRollParamData FilmRollParam;
        public LetterBoxParamData LetterBoxParam;
        public LensDistortionParamData LensDistortionParam;
    }

    [Serializable]
    public class TimelineKeyPostEffectDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyPostEffectData> thisList = new List<TimelineKeyPostEffectData>();
        public int _type;
        public TimeData _timeData;
    }

    [Serializable]
    public class TimelinePostEffectData
    {
        public TimelineKeyPostEffectDataList _keys;
        public string _name;
    }

    [Serializable]
    public class TimelineKeyLightShaftsData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool Enabled;
        public Vector4 Speed;
        public Vector4 Angle;
        public Vector4 Offset;
        public Vector4 Alpha;
        public Vector4 Alpha2;
        public Vector4 MaskAlpha;
        public float MaskAnimeTime;
        public Vector2 MaskAlphaRange;
        public float Scale;
    }

    [Serializable]
    public class TimelineKeyLightShaftsDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyLightShaftsData> thisList = new List<TimelineKeyLightShaftsData>();
    }

    [Serializable]
    public class TimelineLightShaftsData
    {
        public TimelineKeyLightShaftsDataList _keys;
    }

    [Serializable]
    public class BlinkLightData
    {
        public List<Color> Color0Array = new List<Color>();
        public List<Color> Color1Array = new List<Color>();
        public List<float> PowerArray = new List<float>();
        public List<bool> IsReverseHueArray = new List<bool>();
        public int Pattern;
        public int ColorType;
        public float PowerMin;
        public float PowerMax;
        public int LoopCount;
        public float WaitTime;
        public float TurnOnTime;
        public float TurnOffTime;
        public float KeepTime;
        public float IntervalTime;
    }

    [Serializable]
    public class TimelineKeyBlinkLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public BlinkLightData _data;
    }

    [Serializable]
    public class TimelineKeyBlinkLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyBlinkLightData> thisList = new List<TimelineKeyBlinkLightData>();
    }

    [Serializable]
    public class TimelineBlinkLightData
    {
        public TimelineKeyBlinkLightDataList _keys;
        public string Name;
        public int NameHash;
        public bool UsesBackGroundResource;
    }

    [Serializable]
    public class LightProjectionData
    {
        public bool IsEnable;
        public int TextureId;
        public Color Color;
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
        public bool Orthographic;
        public float OrthographicSize;
        public float NearClipPlane;
        public float FarClipPlane;
        public float FieldOfView;
        public float ColorPower;
        public float MirrorBallProjectionIntensity;
        public float MirrorBallProjectionRadius;
        public float MirrorBallStretchPower;
        public float MirrorBallFallOffPower;
        public int LightProjectionType;
    }

    [Serializable]
    public class TimelineKeyLightProjectionData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public LightProjectionData _data;
    }

    [Serializable]
    public class TimelineKeyLightProjectionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyLightProjectionData> thisList = new List<TimelineKeyLightProjectionData>();
    }

    [Serializable]
    public class TimelineLightProjectionData
    {
        public TimelineKeyLightProjectionDataList _keys;
        public string Name;
        public int NameHash;
    }

    [Serializable]
    public class MirrorScanLightData
    {
        public int MotionID;
        public int MaterialKey;
        public float Speed;
        public Color Color1;
        public float Power;
        public Vector3 Position;
        public float Rotate;
        public Vector2 Size;
        public bool IsAnimContinuous;
    }

    [Serializable]
    public class TimelineKeyMirrorScanLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public MirrorScanLightData _data;
    }

    [Serializable]
    public class TimelineKeyMirrorScanLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMirrorScanLightData> thisList = new List<TimelineKeyMirrorScanLightData>();
    }

    [Serializable]
    public class TimelineMirrorScanLightData
    {
        public TimelineKeyMirrorScanLightDataList _keys;
        public string Name;
        public int NameHash;
    }

    [Serializable]
    public class SpotLightData
    {
        public Color Color;
        public float Power;
        public float Scale;
    }

    [Serializable]
    public class TimelineKeySpotLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public SpotLightData _data;
    }

    [Serializable]
    public class TimelineKeySpotLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeySpotLightData> thisList = new List<TimelineKeySpotLightData>();
    }

    [Serializable]
    public class TimelineSpotLightData
    {
        public TimelineKeySpotLightDataList _keys;
        public int CharaNumber;
    }

    [Serializable]
    public class TimelineKeyTimeScaleData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyFloat _timeScaleSetting;
        public KeyFloat _cySpringTimeScaleSetting;
        public KeyFloat CurrentTimeScale;
        public KeyFloat CurrentCySpringTimeScale;
    }

    [Serializable]
    public class TimelineKeyTimeScaleDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyTimeScaleData> thisList = new List<TimelineKeyTimeScaleData>();
    }

    [Serializable]
    public class TimelineKeyLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public string _label;
        public bool _isEnable;
        public bool _isDisable;
        public KeyVector3 _angle;
        public KeyColor _color;
        public KeyColor _probeColor;
        public KeyColor _rimColor;
        public KeyFloat _rimStep;
        public KeyFloat _rimFeather;
        public KeyFloat _rimSpecRate;
        public KeyColor _globalToonColor;
    }

    [Serializable]
    public class TimelineKeyLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyLightData> thisList = new List<TimelineKeyLightData>();
    }

    [Serializable]
    public class TimelineKeyFogData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public string _label;
        public KeyColor _color;
        public KeyVector4 _minDistance;
        public KeyVector4 _maxDistance;
        public KeyFloat _maxDensity;
        public KeyFloat _maxHeight;
    }

    [Serializable]
    public class TimelineKeyFogDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyFogData> thisList = new List<TimelineKeyFogData>();
        public bool IsResetFogParam;
    }

    [Serializable]
    public class TimelineKeyReflectionData : CutInTimelineKey
    {
        public bool _isEnable;
        public int _direction;
    }

    [Serializable]
    public class TimelineKeyReflectionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyReflectionData> thisList = new List<TimelineKeyReflectionData>();
    }

    [Serializable]
    public class TimelineEnvironmentGroupData
    {
        public TimelineKeyLightDataList _lightKeys;
        public TimelineKeyFogDataList _fogKeys;
        public TimelineKeyReflectionDataList _reflectionKeys;
    }

    [Serializable]
    public class TimelineKeyCameraParamData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool _isValidBillBoardMode;
        public int _billBoardRotationType;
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
    }

    [Serializable]
    public class TimelineKeyCameraParamDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraParamData> thisList = new List<TimelineKeyCameraParamData>();
    }

    [Serializable]
    public class TimelineKeyCameraTargetCharaData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool _useTargetCharacter;
        public int _targetCharacterId;
        public bool _isBlendPersonalityMotion;
        public bool _individualScale;
        public List<int> _targetCharacterIndices = new List<int>();
        public bool _isHighestCharacter;
        public bool _isMainAndSubAverage;
    }

    [Serializable]
    public class TimelineKeyCameraTargetCharaDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraTargetCharaData> thisList = new List<TimelineKeyCameraTargetCharaData>();
        public int _targetCharacterId;
    }

    [Serializable]
    public class TimelineKeyMultiCameraEnableData : CutInTimelineKey
    {
        public bool _isEnable;
    }

    [Serializable]
    public class TimelineKeyMultiCameraEnableDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMultiCameraEnableData> thisList = new List<TimelineKeyMultiCameraEnableData>();
    }

    [Serializable]
    public class TimelineMultiCameraGroupData
    {
        public TimelineKeyCameraMotionDataList MotionKeys;
        public TimelineKeyCameraParamDataList CameraParamKeys;
        public TimelineKeyCameraTargetCharaDataList CameraTargetKeys;
        public TimelineKeyMultiCameraEnableDataList MultiCameraEnableKeys;
    }

    [Serializable]
    public class TimelineKeyMonitorCameraEnableData : CutInTimelineKey
    {
        public bool _isEnable;
    }

    [Serializable]
    public class TimelineKeyMonitorCameraEnableDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMonitorCameraEnableData> thisList = new List<TimelineKeyMonitorCameraEnableData>();
    }

    [Serializable]
    public class TimelineMonitorCameraGroupData
    {
        public TimelineKeyCameraMotionDataList MotionKeys;
        public TimelineKeyCameraParamDataList CameraParamKeys;
        public TimelineKeyCameraTargetCharaDataList CameraTargetKeys;
        public TimelineKeyMonitorCameraEnableDataList MonitorCameraEnableKeys;
        public TimelineKeyCameraPositionDataList CameraPositionKeys;
        public TimelineKeyCameraLookAtDataList CameraLookAtKeys;
        public TimelineKeyCameraFovDataList CameraFovKeys;
    }

    [Serializable]
    public class TimelineKeyWordData : CutInTimelineKey
    {
        public int _wordIndex;
    }

    [Serializable]
    public class TimelineKeyWordList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyWordData> thisList = new List<TimelineKeyWordData>();
    }

    [Serializable]
    public class TimelineKeyMultiLightShadowData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsUseParam;
        public Vector3 ShadowCenterPosition;
        public Vector3 ShadowForward;
        public float ShadowFadeStart;
        public float ShadowFadeLength;
        public bool IsUseShadowFront;
        public bool IsShadowNearStart;
        public Color ShadowStartColor;
        public Color ShadowEndColor;
        public float ShadowDistance;
        public Color FillColor;
    }

    [Serializable]
    public class TimelineKeyMultiLightShadowDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMultiLightShadowData> thisList = new List<TimelineKeyMultiLightShadowData>();
    }

    [Serializable]
    public class TimelineKeyAdditionalLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 Position;
        public Vector3 Rotate;
        public bool IsEnable;
        public int Type;
        public float Range;
        public int SpotAngle;
        public int IndirectMultiplier;
        public int ShadowType;
        public float Strength;
        public float Bias;
        public float NormalBias;
        public float NearPlane;
        public bool IsAttach;
        public int AttachCharacterIndex;
    }

    [Serializable]
    public class TimelineKeyAdditionalLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyAdditionalLightData> thisList = new List<TimelineKeyAdditionalLightData>();
    }

    [Serializable]
    public class TimelineAdditionalLightData
    {
        public TimelineKeyAdditionalLightDataList _keys;
        public string _name;
    }

    [Serializable]
    public class TimelineKeyConditionCameraParamData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int _cameraClipApplyMode;
        public KeyFloat _cameraNearClip;
        public KeyFloat _cameraFarClip;
        public KeyFloat _cameraNearClipRelative;
        public KeyFloat _cameraFarClipRelative;
        public KeyInt _jumpFrame;
        public KeyFloat _offsetMoveZ;
        public KeyVector3 _offsetPosition;
        public KeyFloat _offsetFov;
        public KeyVector3 _offsetAngle;
    }

    [Serializable]
    public class TimelineConditionCameraParamDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyConditionCameraParamData> thisList = new List<TimelineKeyConditionCameraParamData>();
        public int _conditionType;
        public int _conditionIndex;
    }

    [Serializable]
    public class TimelineConditionCameraParamData
    {
        public TimelineConditionCameraParamDataList _keys;
        public string _name;
    }

    [Serializable]
    public class TextTextureParam
    {
        public int TextTextureSizeX;
        public int TextTextureSizeY;
        public int FontSize;
        public Color TextColor;
        public int RendererIndex;
        public Vector3 CameraOffset;
        public float OrthographicSize;
    }

    [Serializable]
    public class TimelineKeyCharaPropOverrideData
    {
        public int _charaTimelineIndex;
        public int _overrideConditionType;
        public managedReference _condition;
        public List<managedRefArrayItem> _propertyDataList = new List<managedRefArrayItem>();
    }

    [Serializable]
    public class EnvCollisionInfo
    {
        public bool IsEnable;
        public KeyVector3 Center;
        public KeyVector3 Rotation;
        public int AttachObjectType;
        public string AttachNodeName;
        public int CollisionType;
        public float Radius;
        public KeyVector3 Offset;
        public KeyVector3 Offset2;
        public bool IsInner;
    }

    [Serializable]
    public class EmissiveScrollTimelineData
    {
        public List<int> DataArray = new List<int>();
        public List<AnimationCurve> CurveArray = new List<AnimationCurve>();
        public Vector4 ScrollRange;
    }

    [Serializable]
    public class AuraPropParam
    {
        public bool IsPropAuraEnable;
        public int AuraMode;
        public bool IsAuraEdgeOnly;
        public float AuraFresnel;
        public float AuraWidth;
        public float AuraThreshold;
        public float AuraIntensity;
        public float AuraSpread;
        public float AuraDistortion;
        public float AuraFluctuation;
        public float AuraSpeed;
        public Color AuraColor;
        public Vector3 AuraOffsetViewDirection;
    }

    [Serializable]
    public class TimelineKeyCharaPropData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool IsVisible;
        public bool IsPlay;
        public bool IsStop;
        public bool IsAttach;
        public bool IsDetach;
        public bool IsAttachPreLateUpdate;
        public bool IsDetachStayTransform;
        public string AttachLocator;
        public string AttachLocatorSearchId;
        public int AttachIndex;
        public bool IsUsePosition;
        public bool IsUseRotation;
        public bool IsUseScale;
        public bool IsUseAttachScale;
        public bool IsUseFillColor;
        public bool IsUseWorldSpace;
        public bool IsUseEnvCollision;
        public bool IsUseCollision;
        public bool IsReferenceAttachCharaVisibleState;
        public Color FillColor;
        public bool IsEmissiveColor;
        public Color EmissiveColor;
        public bool IsEmissiveIntensity;
        public float EmissiveIntensity;
        public bool IsEmissiveSoftEdge;
        public float EmissiveRimPower;
        public float EmissiveRimIntensity;
        public bool IsEmissiveCenter;
        public bool IsNormalizeNormal;
        public bool IsTextTextureEnable;
        public List<TextTextureParam> TextTextureList = new List<TextTextureParam>();
        public bool _isEnableOverrideByCharaTimeline;
        public int _overrideCharaTimelineIndex;
        public List<TimelineKeyCharaPropOverrideData> _overrideDataList = new List<TimelineKeyCharaPropOverrideData>();
        public int MonitorCameraIndex;
        public List<EnvCollisionInfo> _envCollisionInfoArray = new List<EnvCollisionInfo>();
        public CollisionInfo_52d3ee26 _collisionInfo;
        public bool IsUseCySpringController;
        public bool IsResetCySpring;
        public bool IsSwapTexture;
        public int SwapTextureKey;
        public bool IsUseExternalTexture;
        public int ExternalTextureIndex;
        public bool IsCustomSwapExternalTextureAction;
        public bool IsUpdateOutline;
        public float OutlineWidth;
        public Color OutlineColor;
        public bool IsToonParam;
        public KeyFloatSlider ToonStep;
        public KeyFloatSlider ToonFeather;
        public bool IsRimColor;
        public KeyColor RimColor;
        public KeyFloatSlider RimStep;
        public KeyFloatSlider RimFeather;
        public KeyFloatSlider RimSpecRate;
        public KeyFloatSlider RimShadow;
        public bool IsCharaColor;
        public KeyColor CharaColor;
        public bool IsToonColor;
        public KeyColor ToonDarkColor;
        public KeyColor ToonBrightColor;
        public bool IsEmissiveScroll;
        public KeyFloat EmissiveScrollTimeScale;
        public KeyFloat EmissiveScrollEnergyScale;
        public List<EmissiveScrollTimelineData> EmissiveScrollTimelineData = new List<EmissiveScrollTimelineData>();
        public KeyVector3 LightDir;
        public int OriginalLightDirectionFixType;
        public bool IsLightDirByAttachChara;
        public KeyBool IsDepthWriteAlphaMesh;
        public bool IsUpdateStencil;
        public int StencilValue;
        public bool IsUpdatePostEffect;
        public bool IsIgnoreColorCorrectionLayer;
        public AuraPropParam AuraPropParamData;
        public bool IsControlChildEffect;
        public bool IsVisibleChildEffectSpecificObject;
        public bool IsUseTargetGender;
        public int TargetGender;
        public bool IsSilhouette;
        public bool IsModelGradient;
        public KeyEnum GradientInputMode;
        public KeyVector3 GradientStartWorldPosition;
        public KeyVector3 GradientEndWorldPosition;
        public KeyColor GradientTopColor;
        public KeyColor GradientBottomColor;
        public KeyString GradientStartNodeName;
        public KeyVector3 GradientStartNodeOffset;
        public KeyString GradientEndNodeName;
        public KeyVector3 GradientEndNodeOffset;
        public KeyFloat GradientScale;
        public KeyFloat GradientOffset;
        public KeyEnum GradientBlendMode;
        public KeyFloatSlider GradientBlendAlpha;
        public KeyBool IsGradientOutline;
        public KeyBool IsGradientScreenMode;
        public AnimationClip _clip;
        public string _baseAnimationClipPath;
        public KeyFloat _motionHeadTime;
        public KeyFloat _playLength;
        public KeyFloat _playSpeed;
        public bool _isValidTimeScaleCurve;
        public bool _isUseTimeScaleToTotalTime;
        public bool _useRandomAnimationClip;
        public List<AnimationClip> _randomAnimationClipArray = new List<AnimationClip>();
    }

    [Serializable]
    public class RandomEntry
    {
        public int _propId;
        public int _propSubId;
        public int _weight;
    }

    [Serializable]
    public class TimelineKeyCharaPropDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharaPropData> thisList = new List<TimelineKeyCharaPropData>();
        public int _charaIndex;
        public GameObject _charaPropPrefab;
        public int AttachCharacterIndex;
        public bool IsUseTemporaryObjectParent;
        public bool IsSwapBySkinType;
        public bool _enableRandomEntry;
        public List<RandomEntry> _randomEntryArray = new List<RandomEntry>();
        public bool IsOverrideModelPrefab;
        public bool IsOverrideAnimationClipWithPropId;
    }

    [Serializable]
    public class TimelineCharaPropData
    {
        public TimelineKeyCharaPropDataList _keys;
        public string _name;
        public string SearchId;
        public bool IsUseRefCharaPersonality;
        public int TargetRefCharaPersonality;
    }

    [Serializable]
    public class TimelineKeyChoreographyCyalumeData : CutInTimelineKey
    {
        public int Bpm;
        public Texture2D CyalumeTexture;
    }

    [Serializable]
    public class TimelineKeyChoreographyCyalumeDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyChoreographyCyalumeData> thisList = new List<TimelineKeyChoreographyCyalumeData>();
    }

    [Serializable]
    public class TimelineChoreographyCyalumeData
    {
        public TimelineKeyChoreographyCyalumeDataList _keys;
    }

    [Serializable]
    public class TimelineKeyAudienceData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 Position;
        public Vector3 Rotate;
        public Vector3 Scale;
        public Color CyalumeColor;
        public Color CyalumeGlowColor;
        public float CyalumeGlowColorPower;
        public float CyalumeMaskRadius;
        public int AnimationSetting;
        public int AnimationRootIndex;
        public int AnimationBodyRegion;
        public int AnimationCategory;
        public int AnimationIndex;
        public int AnimationWrapMode;
        public float AnimationSpeed;
        public float AnimationOffsetTime;
    }

    [Serializable]
    public class TimelineKeyAudienceDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyAudienceData> thisList = new List<TimelineKeyAudienceData>();
        public int _charaIndex;
    }

    [Serializable]
    public class TimelineAudienceData
    {
        public TimelineKeyAudienceDataList _keys;
        public int ObjectIndex;
    }

    [Serializable]
    public class TimelineKeyCyalumeControlData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
    }

    [Serializable]
    public class TimelineKeyCyalumeControlDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCyalumeControlData> thisList = new List<TimelineKeyCyalumeControlData>();
    }

    [Serializable]
    public class TimelineCyalumeControlData
    {
        public TimelineKeyCyalumeControlDataList _keys;
    }

    [Serializable]
    public class TimelineKeyMobControlData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
    }

    [Serializable]
    public class TimelineKeyMobControlDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMobControlData> thisList = new List<TimelineKeyMobControlData>();
    }

    [Serializable]
    public class TimelineMobControlData
    {
        public TimelineKeyMobControlDataList _keys;
    }

    [Serializable]
    public class TimelineKeySupportCardData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsVisible;
        public bool UseMask;
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
    }

    [Serializable]
    public class TimelineKeySupportCardDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeySupportCardData> thisList = new List<TimelineKeySupportCardData>();
    }

    [Serializable]
    public class TimelineSupportCardData
    {
        public TimelineKeySupportCardDataList _keys;
    }

    [Serializable]
    public class CutInTimelineKeyMaskCameraData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsEnable;
        public int RenderQueue;
        public float FieldOfView;
        public Vector3 CameraPosition;
        public Vector3 CameraAngle;
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
        public float Alpha;
        public float Cuttoff;
        public Texture2D MaskTexture;
    }

    [Serializable]
    public class TimelineKeyMaskCameraDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<CutInTimelineKeyMaskCameraData> thisList = new List<CutInTimelineKeyMaskCameraData>();
        public Texture2D MaskTexture;
        public int MaskWidth;
        public int MaskHeight;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool IsUsePosition;
        public bool IsUseRotation;
        public bool IsUseScale;
        public bool IsUseAddPos;
        public Vector3 AddPos;
        public bool IsChangeShader;
        public string ShaderName;
        public bool IsChangeSortOrder;
        public int SortOrder;
        public bool IsUseNeckRotation;
        public Vector3 NeckRotation;
        public bool ResetNeckRotation;
        public bool IsVisible;
        public List<bool> EnableCySpringList = new List<bool>();
        public List<string> TargetCySpringNameList = new List<string>();
        public bool PauseCySpring;
        public List<int> TargetPauseCySpringCharaIdList = new List<int>();
        public bool ResumeCySpring;
        public List<int> TargetResumeCySpringCharaIdList = new List<int>();
        public bool IsAffectOwnerRotation;
        public bool IsValidSkirtEnable;
        public bool IsEnableSkirt;
        public bool IsSkillCutInOption;
        public bool IsOrtho;
        public bool IsMask;
        public bool IsHideMayu;
        public bool IsMayuControl;
        public bool IsEmissiveColor;
        public Color EmissiveColor;
        public int AttachCharacterIndex;
        public string AttachLocator;
        public string AttachCharacterName;
        public bool IsAttach;
        public bool IsDetach;
        public bool IsDetachStayTransform;
        public bool UseAttachPos;
        public bool UseAttachPosX;
        public bool UseAttachPosY;
        public bool UseAttachPosZ;
        public bool UseAttachRot;
        public bool UseAttachScale;
        public bool IsReferenceAttachCharaVisibleState;
        public bool IsChangeLayer;
        public int Layer;
        public bool IsUseUpdateOrder;
        public int UpdateOrder;
        public bool IsUseUpdateStencil;
        public int UpdateStencilValue;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterData> thisList = new List<TimelineKeyMiniCharacterData>();
        public bool _isMiniMob;
        public int _selectCharaId;
        public int _selectClothId;
        public int _selectHeadId;
        public bool _isUseDressDataHeadModelSubId;
        public int _charaIndex;
        public bool _useLoadedModel;
        public int _charaTargetIndex;
        public int _characterType;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterMotionData : CutInTimelineKey
    {
        public float _motionHeadTime;
        public float _playLength;
        public float _playSpeed;
        public bool _loop;
        public AnimationClip _clip;
        public bool _isResetCyspring;
        public List<AnimatorParameter> _animatorParameterList = new List<AnimatorParameter>();
        public bool _interpolate;
        public List<AnimationClip> _bodyClips = new List<AnimationClip>();
        public UnityEngine.Object _facialClip;
        public AnimationClip _positionClip;
        public UnityEngine.Object _earClip;
        public string _bodyClipName;
        public KeyBool _isBodyClipHeadTime;
        public KeyFloat _bodyClipHeadTime;
        public KeyFloat _bodyClipPlaySpeed;
        public string _facialClipName;
        public KeyBool _isFacialClipHeadTime;
        public KeyFloat _facialClipHeadTime;
        public KeyFloat _facialClipPlaySpeed;
        public string _earClipName;
        public KeyBool _isEarClipHeadTime;
        public KeyFloat _earClipHeadTime;
        public KeyFloat _earClipPlaySpeed;
        public string _positionClipName;
        public KeyBool _isPositionClipHeadTime;
        public KeyFloat _positionClipHeadTime;
        public KeyFloat _positionClipPlaySpeed;
        public List<AnimationClip> _bodyReplaceClip1 = new List<AnimationClip>();
        public List<AnimationClip> _bodyReplaceClip2 = new List<AnimationClip>();
        public List<AnimationClip> _bodyReplaceClip3 = new List<AnimationClip>();
        public List<UnityEngine.Object> _facialReplacableClips = new List<UnityEngine.Object>();
        public List<UnityEngine.Object> _earReplacableClips = new List<UnityEngine.Object>();
        public List<AnimationClip> _positionReplacableClips = new List<AnimationClip>();
        public bool _isUseSwapMotion;
        public int _swapType;
        public bool _isUseTypeMotion;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterMotionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterMotionData> thisList = new List<TimelineKeyMiniCharacterMotionData>();
    }

    [Serializable]
    public class TimelineKeyMiniCharacterColorData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public KeyColor CharaColor;
        public KeyFloat ColorPower;
        public KeyFloat OutlineWidthPower;
        public KeyColor OutlineColor;
        public KeyEnum OutlineColorBlendType;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterColorDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterColorData> thisList = new List<TimelineKeyMiniCharacterColorData>();
        public TimeData TimeData;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterWindData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public string _label;
        public CySpringWindParam _windParam;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterWindDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterWindData> thisList = new List<TimelineKeyMiniCharacterWindData>();
    }

    [Serializable]
    public class TimelineKeyMiniCharacterShadowData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public int _shadowType;
        public KeyFloat _angle;
        public KeyVector3 _angles;
        public KeyColor _color;
        public KeyFloat _loopTime;
        public KeyVector3 _offset;
        public KeyVector3 _scale;
        public KeyInt _renderQueue;
        public bool _hipLink;
        public bool _heightLink;
        public KeyFloat _shadowPower;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterShadowDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterShadowData> thisList = new List<TimelineKeyMiniCharacterShadowData>();
    }

    [Serializable]
    public class TimelineKeyMiniCharacterCollisionData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public CollisionInfo _collisionInfo;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterCollisionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterCollisionData> thisList = new List<TimelineKeyMiniCharacterCollisionData>();
    }

    [Serializable]
    public class TimelineKeyMiniCharacterSpringCollisionData : CutInTimelineKey
    {
        public CollisionInfo_52d3ee26 _collisionInfo;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterSpringCollisionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterSpringCollisionData> thisList = new List<TimelineKeyMiniCharacterSpringCollisionData>();
    }

    [Serializable]
    public class TimelineKeyMiniCharacterPartsData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsVisible;
        public bool IsApplyToSpecificCharaId;
        public int SpecificCharaId;
    }

    [Serializable]
    public class TimelineKeyMiniCharacterPartsDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyMiniCharacterPartsData> thisList = new List<TimelineKeyMiniCharacterPartsData>();
        public string RendererName;
        public int RendererHash;
    }

    [Serializable]
    public class TimelineMiniCharacterGroupData
    {
        public TimelineKeyMiniCharacterDataList CharacterKeys;
        public TimelineKeyMiniCharacterMotionDataList CharacterMotionKeys;
        public List<TimelineKeyMiniCharacterColorDataList> CharacterColorKeys = new List<TimelineKeyMiniCharacterColorDataList>();
        public List<TimelineKeyMiniCharacterWindDataList> CharacterWindKeysArray = new List<TimelineKeyMiniCharacterWindDataList>();
        public List<TimelineKeyMiniCharacterShadowDataList> CharacterShadowKeys = new List<TimelineKeyMiniCharacterShadowDataList>();
        public List<TimelineKeyMiniCharacterCollisionDataList> CharacterCollisionKeys = new List<TimelineKeyMiniCharacterCollisionDataList>();
        public List<TimelineKeyMiniCharacterSpringCollisionDataList> CharacterSpringCollisionKeysArray = new List<TimelineKeyMiniCharacterSpringCollisionDataList>();
        public List<TimelineKeyMiniCharacterPartsDataList> CharacterPartsKeyArray = new List<TimelineKeyMiniCharacterPartsDataList>();
        public int CharacterColorNum;
        public int CharacterWindNum;
        public int CharacterShadowNum;
        public int CharacterCollisionNum;
        public int CharacterSpringCollisionNum;
        public int CharacterPartsNum;
        public string CharacterName;
        public string CharacterMotionName;
        public string CharacterColorName;
    }

    [Serializable]
    public class TimelineKeyCameraLayerData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 OffsetMaxPosition;
        public Vector3 OffsetMinPosition;
        public List<int> TargetCharaIds = new List<int>();
        public float OffsetMaxFov;
        public float OffsetMinFov;
    }

    [Serializable]
    public class TimelineKeyCameraLayerDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraLayerData> thisList = new List<TimelineKeyCameraLayerData>();
    }

    [Serializable]
    public class TimelineKeyCameraBackGroundData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Color BackGroundColor;
        public bool IsOrthoSize;
        public float OrthoSize;
    }

    [Serializable]
    public class TimelineKeyCameraBackGroundDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCameraBackGroundData> thisList = new List<TimelineKeyCameraBackGroundData>();
    }

    [Serializable]
    public class TimelineKeyBackGround2D : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool IsVisible;
        public bool UsePosition;
        public bool UseRotation;
        public bool UseScale;
        public bool ApplyImageEffect;
        public bool OverrideEnvParam;
        public bool ApplyCharaLightProbeColorToProp;
        public TimelineKeyCharacterColorData CharacterColorData;
        public bool IsValidBgNode;
        public Vector3 _bgBasePos;
        public Vector3 _bgBaseRot;
        public Vector3 _bgBaseScale;
    }

    [Serializable]
    public class TimelineKeyBackGround2DList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyBackGround2D> thisList = new List<TimelineKeyBackGround2D>();
        public GameObject Prefab;
    }

    [Serializable]
    public class TimelineBackGround2D
    {
        public TimelineKeyBackGround2DList DataList;
    }

    [Serializable]
    public class TimelineKeyStencilMaskData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsEnable;
        public int RenderQueue;
        public Texture2D MaskTexture;
        public Vector3 Position;
        public Vector3 Angle;
        public Vector3 Scale;
        public float Cutoff;
        public int StencilMask;
    }

    [Serializable]
    public class TimelineKeyStencilMaskDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyStencilMaskData> thisList = new List<TimelineKeyStencilMaskData>();
    }

    [Serializable]
    public class TimelineStencilMask
    {
        public TimelineKeyStencilMaskDataList DataList;
    }

    [Serializable]
    public class TimelineKeyUVScrollLightData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Color MulColor0;
        public Color MulColor1;
        public float ColorPower;
        public float ScrollOffsetX;
        public float ScrollOffsetY;
        public float ScrollSpeedX;
        public float ScrollSpeedY;
        public Texture2D Texture;
    }

    [Serializable]
    public class TimelineKeyUVScrollLightDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyUVScrollLightData> thisList = new List<TimelineKeyUVScrollLightData>();
        public GameObject _prefab;
    }

    [Serializable]
    public class TimelineUVScrollLightGroupData
    {
        public TimelineKeyUVScrollLightDataList _keys;
    }

    [Serializable]
    public class TimelineKeyFovOffsetData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool IsFixedOrthoSizeByFovOffset;
    }

    [Serializable]
    public class TimelineKeyFovOffsetDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyFovOffsetData> thisList = new List<TimelineKeyFovOffsetData>();
    }

    [Serializable]
    public class TimelineFovOffset
    {
        public TimelineKeyFovOffsetDataList DataList;
    }

    [Serializable]
    public class TimelineKeyAudienceModelData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool IsUsePosition;
        public bool IsUseRotation;
        public bool IsUseScale;
        public bool IsUseAddPos;
        public Vector3 AddPos;
        public bool IsVisible;
        public bool IsEnableHeightScale;
        public float HeightScale;
        public bool IsChangeLayer;
        public int Layer;
        public List<bool> IsEnableCySpringList = new List<bool>();
        public List<string> TargetCySpringNameList = new List<string>();
        public bool IsAffectOwnerRotation;
        public float CySpringRate;
    }

    [Serializable]
    public class TimelineKeyAudienceModelDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyAudienceModelData> thisList = new List<TimelineKeyAudienceModelData>();
        public int _selectCharaId;
        public int _charaIndex;
        public int _audienceId;
        public int _faceKindId;
        public int _hairKindId;
        public int _bustType;
        public int _skinType;
        public int _dressId;
        public int _bodySize;
        public bool _isUseDressDataHeadModelSubId;
    }

    [Serializable]
    public class TimelineKeyAudienceCharacterMotionData : CutInTimelineKey
    {
        public float _motionHeadTime;
        public float _playLength;
        public float _playSpeed;
        public bool _loop;
        public AnimationClip _clip;
        public bool _isUseTypeMotion;
        public int _typeMotionFlags;
        public bool _isResetCyspring;
        public List<AnimatorParameter> _animatorParameterList = new List<AnimatorParameter>();
        public bool _interpolate;
        public List<AnimationClip> _bodyClips = new List<AnimationClip>();
        public UnityEngine.Object _facialClip;
        public AnimationClip _positionClip;
        public string _bodyClipName;
        public KeyBool _isBodyClipHeadTime;
        public KeyFloat _bodyClipHeadTime;
        public KeyFloat _bodyClipPlaySpeed;
        public string _facialClipName;
        public KeyBool _isFacialClipHeadTime;
        public KeyFloat _facialClipHeadTime;
        public KeyFloat _facialClipPlaySpeed;
        public string _positionClipName;
        public KeyBool _isPositionClipHeadTime;
        public KeyFloat _positionClipHeadTime;
        public KeyFloat _positionClipPlaySpeed;
    }

    [Serializable]
    public class TimelineKeyAudienceCharacterMotionDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyAudienceCharacterMotionData> thisList = new List<TimelineKeyAudienceCharacterMotionData>();
    }

    [Serializable]
    public class TimelineaKeyAudienceModelColorData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public bool OverwriteBodyColor;
        public bool OverwriteHairColor;
        public KeyColor _bodyDiffColorR1;
        public KeyColor _bodyDiffColorR2;
        public KeyColor _bodyDiffColorG1;
        public KeyColor _bodyDiffColorG2;
        public KeyColor _bodyDiffColorB1;
        public KeyColor _bodyDiffColorB2;
        public KeyColor _bodyShadColorR1;
        public KeyColor _bodyShadColorR2;
        public KeyColor _bodyShadColorG1;
        public KeyColor _bodyShadColorG2;
        public KeyColor _bodyShadColorB1;
        public KeyColor _bodyShadColorB2;
        public KeyColor _hairDiffColorR1;
        public KeyColor _hairDiffColorR2;
        public KeyColor _hairDiffColorG1;
        public KeyColor _hairDiffColorG2;
        public KeyColor _hairDiffColorB1;
        public KeyColor _hairDiffColorB2;
        public KeyColor _hairShadColorR1;
        public KeyColor _hairShadColorR2;
        public KeyColor _hairShadColorG1;
        public KeyColor _hairShadColorG2;
        public KeyColor _hairShadColorB1;
        public KeyColor _hairShadColorB2;
        public KeyColor _faceColorR1;
        public KeyColor _faceColorR2;
        public KeyColor _faceColorG1;
        public KeyColor _faceColorG2;
        public KeyColor _faceColorB1;
        public KeyColor _faceColorB2;
        public KeyColor _faceToonColorR1;
        public KeyColor _faceToonColorR2;
        public KeyColor _faceToonColorG1;
        public KeyColor _faceToonColorG2;
        public KeyColor _faceToonColorB1;
        public KeyColor _faceToonColorB2;
        public KeyColor _eyeDiffColorR1;
        public KeyColor _eyeDiffColorR2;
        public KeyColor _eyeDiffColorG1;
        public KeyColor _eyeDiffColorG2;
        public KeyColor _eyeDiffColorB1;
        public KeyColor _eyeDiffColorB2;
        public int DressColorId;
        public int HairColorId;
        public bool OverrideLightingParam;
        public TimelineKeyCharacterColorData CharacterColorData;
    }

    [Serializable]
    public class TimelineKeyAudienceModelColorDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineaKeyAudienceModelColorData> thisList = new List<TimelineaKeyAudienceModelColorData>();
    }

    [Serializable]
    public class TimelineKeyCharacterBoardPolygonData : CutInTimelineKey
    {
        public List<InterpolateParameter> _params = new List<InterpolateParameter>();
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public List<Vector3> _bezierPoints = new List<Vector3>();
        public CutInTimelineAttachData AttachData;
        public bool _isVisible;
        public bool _isBillboardEnabled;
        public bool _isBillboardForwardInverse;
        public int _rotationType;
        public int _shadowType;
        public KeyVector3 _shadowAngles;
        public KeyColor _shadowColor;
        public KeyVector3 _shadowOffset;
        public KeyVector3 _shadowScale;
        public KeyInt _renderQueue;
    }

    [Serializable]
    public class TimelineKeyCharacterBoardPolygonDataList
    {
        public int _attribute;
        public string _description;
        public Color _baseColor;
        public int _groupId;
        public List<TimelineKeyCharacterBoardPolygonData> thisList = new List<TimelineKeyCharacterBoardPolygonData>();
        public GameObject _prefab;
        public bool _isSrcModelNoLoad;
    }

    [Serializable]
    public class TimelineAudienceCharacterGroupData
    {
        public TimelineKeyAudienceModelDataList CharacterKeys;
        public TimelineKeyAudienceCharacterMotionDataList CharacterMotionKeys;
        public TimelineKeyAudienceModelColorDataList CharacterColorKeys;
        public string CharacterShadowName;
        public int CharacterShadowNum;
        public List<TimelineKeyCharacterShadowDataList> CharacterShadowKeys = new List<TimelineKeyCharacterShadowDataList>();
        public int CharacterPartsNum;
        public List<TimelineKeyCharacterPartsDataList> CharacterPartsKeyArray = new List<TimelineKeyCharacterPartsDataList>();
        public int CharacterBoardPolygonNum;
        public List<TimelineKeyCharacterBoardPolygonDataList> CharacterBoardPolygonKeyArray = new List<TimelineKeyCharacterBoardPolygonDataList>();
        public string CharacterName;
        public string CharacterMotionName;
        public string CharacterColorName;
    }

    [Serializable]
    public class A2USettings
    {
        public int flickRandomSeed;
        public uint flickCount;
        public float flickStepSec;
        public uint flickMin;
        public uint flickMax;
    }

    [Serializable]
    public class LiveTimelineIndirectLightShaftsSettings
    {
        public int id;
        public int shaftType;
        public int shaftTextureNameLength;
        public List<string> shaftTextureNames = new List<string>();
    }

    [Serializable]
    public class TextureSettings
    {
        public int Key;
        public Texture2D Texture;
    }

    [Serializable]
    public class LightProjectionSettings
    {
        public GameObject RootPrefab;
        public List<TextureSettings> TextureArray = new List<TextureSettings>();
    }

    [Serializable]
    public class MaterialSettings
    {
        public int Key;
        public Material Material;
    }

    [Serializable]
    public class MirrorScanLightSettings
    {
        public List<MaterialSettings> MaterialArray = new List<MaterialSettings>();
        public List<GameObject> PrefabArray = new List<GameObject>();
    }

    [Serializable]
    public class EffectCameraSettings
    {
        public bool UseMSAA_EffectCamera;
    }

    [Serializable]
    public class int2_storage
    {
        public int x;
        public int y;
    }

    [Serializable]
    public class MonitorCameraSettings
    {
        public bool IsUseCustomResolution;
        public int2_storage TextureCustomResolution;
        public bool UseMSAA_MonitorCamera;
    }

    [Serializable]
    public class CommonCutSettings
    {
        public int EffectCameraUpdate;
    }

    [Serializable]
    public class SkillCutSettings
    {
        public int CharaTypeRule;
        public int CutId;
    }

    [Serializable]
    public class SingleModeTrainingCutSettings
    {
        public int CutId;
        public float _cameraFovOffsetForSingleModePioneer;
    }

    [Serializable]
    public class ResultCutSettings
    {
        public float SeeResultNearClipPlane;
        public float SeeResultFarClipPlane;
        public float SeeResultCameraMoveZ;
        public int SeeResultSkipFrameWin;
        public int SeeResultSkipFrameLose;
        public UnityEngine.Object CourseOffsetData;
        public bool IsUseRivalResultPlayerFlashMotionAnchorTop;
        public bool IsEnableLinearDepth;
    }

    [Serializable]
    public class CutInCharaTypeIdentifier
    {
        public int _targetScene;
        public int _targetCut;
    }

    [Serializable]
    public class SetCuttSetting
    {
        public int VariantPrefabId;
        public CutInCharaTypeIdentifier _cutInCharaTypeIdentifier;
    }

}
