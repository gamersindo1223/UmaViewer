using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [System.Serializable]
    public class ILiveTimelineGroupData
    {

    }

    // October dump.cs TDI28368. Keep native serialized names even for override
    // routes whose runtime owner is not yet installed; never silently lose their data.
    [System.Serializable]
    public class LiveTimelineKeyCharaMotionData : LiveTimelineKeyWithInterpolate
    {
        [System.Serializable]
        public class SwapMotionData
        {
            public enum TargetMotionType { None = 0, AnimationClip1 = 1, AnimationClip2 = 2, AnimationClip3 = 3 }
            public enum DressConditionType { None = 0, Moesode = 1 }
            [System.Serializable]
            public class AndConditionData
            {
                public int TargetOrder;
                public bool ActiveCharaId;
                public int CharaId;
                public bool ActiveDressId;
                public int DressId;
                public DressConditionType DressCondition;
            }
            public TargetMotionType TargetMotion;
            public int TargetOrder;
            public bool ActiveCharaId;
            public int CharaId;
            public bool ActiveDressId;
            public int DressId;
            public DressConditionType DressCondition;
            public string SwapMotionName = string.Empty;
            public AndConditionData[] AndConditionDataArray = System.Array.Empty<AndConditionData>();
            public AnimationClip SwapAnimationClip { get; set; }
            public string SwapAnimationClipName { get; set; }
            public bool IsEnabledSwapAnimationClip { get; set; }
        }

        public string motionName;
        public string motionName2;
        public string motionName3;
        public AnimationClip clip;
        public AnimationClip clip2;
        public AnimationClip clip3;
        public SwapMotionData[] SwapMotionDataArray = System.Array.Empty<SwapMotionData>();
        public int overrideMotionSysTextId;
        [SerializeField] public bool _useRandomMotionSystemText;
        [SerializeField] public int _randomMotionGroupIndex;
        public int RandomMotionSystemTextId { get; set; }
        public bool useOverrideMotionFacial;
        public bool UseSecondMotion = true;
        public bool EyeTraceSmoothness = true;
        public int motionHeadFrame;
        // Explicit stores in .ctor0x4E06100: length1, speed1, all-head-frame=true,
        // twenty zero head offsets; existing serialized values always override these.
        public int playFrameLength = 1;
        public float playSpeed = 1f;
        public bool loop;
        [SerializeField] private bool _isTimescaleDisabled = false;
        public bool isMotionHeadFrameAll = true;
        public int[] motionHeadFrameSeparetes = new int[LiveCharaSlots.Count];
        public string StateName;
        public string StateName2;
        public string StateName3;
        [SerializeField] private bool _isUseRunMode = false;
        [SerializeField] private float _runModeMotionSpeed = 1f;
        [SerializeField] private float _runModeBlendRate = 0f;
        [SerializeField] private bool _isUsePrevAnimationTime = false;
        [SerializeField] private bool _isCancelX = false;
        [SerializeField] private bool _isCancelY = false;
        [SerializeField] private bool _isCancelZ = false;
        [SerializeField] private float _cancelRate = 1f;
        [SerializeField] private bool _isCancelScaleAveragePos = false;
        [SerializeField] private int _cancelOffsetCheckTarget = 0;
        [SerializeField] private Vector3 _cancelFixPos = default;
        public bool IsTimescaleDisabled => _isTimescaleDisabled;
        public bool IsUseRunMode => _isUseRunMode;
        public bool IsUsePrevAnimationTime => _isUsePrevAnimationTime;
        public bool UseRandomMotionSystemText => _useRandomMotionSystemText;
        public int RandomMotionGroupIndex => _randomMotionGroupIndex;
        public float RunModeMotionSpeed => _runModeMotionSpeed;
        public float RunModeBlendRate => _runModeBlendRate;
        public bool IsCancelX => _isCancelX;
        public bool IsCancelY => _isCancelY;
        public bool IsCancelZ => _isCancelZ;
        public float CancelRate => _cancelRate;
        public bool IsCancelScaleAveragePos => _isCancelScaleAveragePos;
        public int CancelOffsetCheckTarget => _cancelOffsetCheckTarget;
        public Vector3 CancelFixPos => _cancelFixPos;
    }

    [System.Serializable]
    public class LiveTimelineKeyCharaMotionSeqDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCharaMotionData>
    {

    }

    [System.Serializable]
    public class LiveTimelineCharaMotSeqData : ILiveTimelineGroupData
    {
        [System.Serializable]
        public sealed class RandomEntrySystemTextGroup
        {
            [SerializeField] private int[] _systemTextIdArray = System.Array.Empty<int>();
            public int[] SystemTextIdArray { get => _systemTextIdArray; set => _systemTextIdArray = value; }
        }
        public LiveTimelineKeyCharaMotionSeqDataList keys;
        [SerializeField] private bool _existsOverrideMotionSet = false; // compatibility with older worksheet versions.
        [SerializeField] private bool _existsOverrideSystemTextMotion = false;
        [SerializeField] private bool _existsRunModeKey = false;
        [SerializeField] private RandomEntrySystemTextGroup[] _randomEntrySystemTextGroupArray = System.Array.Empty<RandomEntrySystemTextGroup>();
        public int OverrideSystemTextMotionCharaId;
        public bool ExistsOverrideSystemTextMotion => _existsOverrideSystemTextMotion || _existsOverrideMotionSet;
        public bool ExistsRunModeKey => _existsRunModeKey;
        public RandomEntrySystemTextGroup[] RandomEntrySystemTextGroupArray { get => _randomEntrySystemTextGroupArray; set => _randomEntrySystemTextGroupArray = value; }
    }
}
