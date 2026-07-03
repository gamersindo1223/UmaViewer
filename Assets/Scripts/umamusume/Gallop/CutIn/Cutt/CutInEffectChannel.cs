// Gallop.CutIn.Cutt EFFECT channel — faithful port (dump_windows.cs TypeDefIndex 25409/25412/25416 +
// the TimelineKeyTransformData base chain). Fields verbatim from dump.cs; Unity binds by name.
// Supersedes the empty TimelineKeyEffectData/TimelineKeyEffectDataList stubs (removed from CutInClusterStubs.cs).
// The effect PREFAB is a direct GameObject ref on the DataList (group) level: TimelineKeyEffectDataList._prefab.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // ---- channel-specific enums (int-backed; values placeholder where the dump records 0x0 — TODO verify via IDA) ----
    public enum ScreenAlignment { None = 0, TopLeft, TopCenter, TopRight, MiddleLeft, MiddleCenter, MiddleRight, BottomLeft, BottomCenter, BottomRight }
    public enum ZIgonoreType { Off = 0, On = 1 }
    public enum Condition { PlayFoundCharacter = 0, PlayNotFoundCharacter = 1 }
    public enum CutInMirrorInverseType { None = 0, SimpleScaling = 1, Axis = 2, PerfectInversion = 3 }
    public enum SimulationSpace { Local = 0, World = 1, Custom = 2 }
    [Flags] public enum GachaRarityType_CorridorDoorFlag { None = 0 }
    [Flags] public enum GachaRarityType_GateFlag { None = 0 }
    [Flags] public enum GachaRarityType_DoorFlag { None = 0 }
    [Flags] public enum GachaRarityType_CharaFlag { None = 0 }

    // ---- attach config (dump TypeDefIndex 25541) — parents a cut-in object to a chara/bg locator ----
    [Serializable]
    public class CutInTimelineAttachData
    {
        public bool IsAttach;
        public bool IsDetach;
        public bool IsAttachPreLateUpdate;
        public bool IsDetachStayTransform;
        public string AttachLocator = string.Empty;
        public string AttachLocatorSearchId = string.Empty;
        public int AttachIndex = -1;
        public bool IsApplyAttachPos = true;
        public bool IsApplyAttachPosX = true;
        public bool IsApplyAttachPosY = true;
        public bool IsApplyAttachPosZ = true;
        public bool IsApplyAttachRotation = true;
        public bool IsApplyAttachScale = true;
        public bool IsApplyCharaScale = true;
        public string AttachObjectName;
        public GameObject _targetGameObject;
    }

    // ---- transform key base (dump TypeDefIndex 25531) — supplies owner pos/rot/scale + attach ----
    [Serializable]
    public class TimelineKeyTransformData : TimelineKeyWithInterpolates
    {
        public Vector3 _pos;
        public Vector3 _rot;
        public Vector3 _scale;
        public Vector3[] _bezierPoints;
        public CutInTimelineAttachData AttachData;

        public bool HasBezier() => _bezierPoints != null && _bezierPoints.Length != 0;
        public int GetBezierPointCount() => HasBezier() ? _bezierPoints.Length : 0;
    }

    // ---- per-key effect-override (dump 25419) — Phase-3 minimal (overrides not driven yet) ----
    [Serializable] public class TimelineKeyEffectOverrideData { public int _targetCharaIndex; }

    // ---- group timing struct (minimal; shared by several channels) ----
    [Serializable] public class TimeData { public int _startFrame; public int _endFrame; }

    // ---- the effect KEY (dump TypeDefIndex 25416) : TimelineKeyTransformData ----
    // Leading int fields in the dump are consts/props (offset 0x0), intentionally omitted; real serialized
    // fields begin at _isEnableOverrideByCharaTimeline (0x58).
    [Serializable]
    public class TimelineKeyEffectData : TimelineKeyTransformData
    {
        public bool _isEnableOverrideByCharaTimeline;
        public int _overrideCharaTimelineIndex;
        public List<TimelineKeyEffectOverrideData> _overrideDataList;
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
        public bool UIIsScaleByAspectRatio;
        public bool _useWorldSpace;
        public ScreenAlignment ScreenAlignmentValue;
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
        public UnityEngine.Rendering.CompareFunction StencilCompare;
        public UnityEngine.Rendering.StencilOp StencilOperation;
        public float _shadowColorInterpolate;
        public bool _isSkillCutInOption;
        public bool _isOrtho;
        public AnimationClip _clip;
        public KeyFloat _motionHeadTime;
        public KeyFloat _playLength;
        public KeyFloat _playSpeed;
        public bool _isValidTimeScaleCurve;
        public bool _isUseTimeScaleToTotalTime;
        public bool IsUpdateCulling;
        public UnityEngine.Rendering.CullMode CullingMode;
        public bool IsUpdateZIgnore;
        public ZIgonoreType ZIgnoreParam;

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Prefab;
    }

    // ---- the effect DATALIST (dump TypeDefIndex 25412) — holds the PREFAB at group level ----
    [Serializable]
    public class TimelineKeyEffectDataList : TimelineKeyDataListTemplate<TimelineKeyEffectData>
    {
        public int _delayFrame;
        public bool _isValidTimeScaleCurve;
        public bool _isCheckCharacterId;
        public Condition _playConditionType;
        public int _targetCharacterId;
        public bool _isEnableCharaColor;
        public bool IsEnableCharaSubColor;
        public bool IsEnableUiMainColor;
        public bool IsEnableUiSubColor;
        public bool IsEnableOverrideFillColor;
        public int SelectCharaIndex;
        public GachaRarityType_CorridorDoorFlag GachaConditionCorridorDoor;
        public GachaRarityType_GateFlag GachaConditionGate;
        public GachaRarityType_DoorFlag GachaConditionDoor;
        public int GachaConditionDoorIndex;
        public GachaRarityType_CharaFlag GachaConditionChara;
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
        public CutInMirrorInverseType _mirrorInverseType;
        public UnityEngine.GameObject _prefab; // *** the effect prefab to instantiate ***
        public TimeData _timeData;
    }
}
