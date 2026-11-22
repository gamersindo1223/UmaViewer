using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // October dump.cs TDI11973/28467..28469/28926. This is not a variation-aware
    // props track: AlterUpdate_ParentConstraint0x4DDB9F0 only gates its key list.
    public enum LiveParentConstraintObjectType { Props = 0, MiniChara = 1, StageObject = 2 }

    [Serializable]
    public sealed class LiveTimelineKeyParentConstraintData : LiveTimelineKeyWithInterpolate
    {
        public enum SourceType { CharacterBone = 0, Props = 1 }
        [Serializable]
        public sealed class SourceData
        {
            [SerializeField] private SourceType _sourceType;
            [SerializeField] private int _targetIndex;
            [SerializeField] private string _nodeName = string.Empty;
            [SerializeField] private float _weight = 1f;
            [SerializeField] private int _propId;
            // .ctor0x4E239A0: type0,target0,empty node,weight1,prop0.
            public SourceType Type { get => _sourceType; set => _sourceType = value; }
            public int TargetIndex { get => _targetIndex; set => _targetIndex = value; }
            public string NodeName { get => _nodeName; set => _nodeName = value; }
            public float Weight { get => _weight; set => _weight = value; }
            public int PropId { get => _propId; set => _propId = value; }
        }
        [SerializeField] private bool _enable;
        [SerializeField] public float _weight;
        [SerializeField] private SourceData[] _sourceDataArray = Array.Empty<SourceData>();
        [SerializeField] private bool _influenceOfSourceScale;
        public bool Enable { get => _enable; set => _enable = value; }
        public float Weight { get => _weight; set => _weight = value; }
        public SourceData[] SourceDataArray { get => _sourceDataArray; set => _sourceDataArray = value; }
        public bool InfluenceOfSourceScale { get => _influenceOfSourceScale; set => _influenceOfSourceScale = value; }
        // .ctor0x4E1DC10 only allocates an empty source array; enable/weight/scale
        // keep their actual zero initialization, not a guessed weight1 default.
        public LiveTimelineKeyParentConstraintData() { dataType = LiveTimelineKeyDataType.ParentConstraint; }
    }
    [Serializable]
    public sealed class LiveTimelineKeyParentConstraintDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyParentConstraintData> { }

    [Serializable]
    public sealed class LiveTimelineParentConstraintData : ILiveTimelineGroupData
    {
        public LiveTimelineKeyParentConstraintDataList keys = new LiveTimelineKeyParentConstraintDataList();
        [SerializeField] private LiveParentConstraintObjectType _objectType;
        [SerializeField] private int _charaIndex;
        [SerializeField] private int _dressIndex;
        [SerializeField] private int _propsIndex;
        [SerializeField] private string _stageObjectName = string.Empty;
        [SerializeField] private int _stageObjectNameHash;
        public LiveParentConstraintObjectType ObjectType { get => _objectType; set => _objectType = value; }
        public int CharaIndex { get => _charaIndex; set => _charaIndex = value; }
        public int DressIndex { get => _dressIndex; set => _dressIndex = value; }
        public int PropsIndex { get => _propsIndex; set => _propsIndex = value; }
        public string StageObjectName
        {
            get => _stageObjectName;
            set
            {
                _stageObjectName = value;
                // SetUpStageObjectNameHash0x4E2E1B0 holds old hash for empty names.
                if (!string.IsNullOrEmpty(value)) _stageObjectNameHash = LiveBgColor2Evaluator.NameHash(value);
            }
        }
        public int StageObjectNameHash { get => _stageObjectNameHash; set => _stageObjectNameHash = value; }
    }
}
