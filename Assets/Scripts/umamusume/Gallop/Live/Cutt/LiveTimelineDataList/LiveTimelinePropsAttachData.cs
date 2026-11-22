using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-keyframe prop attach change. Field names/order mirror the game
    // (dump.cs:777393 LiveTimelineKeyPropsAttachData). Consumed by
    // PropsManager.ChangeAttach -> Props.ChangeAttach.
    [Serializable]
    public class LiveTimelineKeyPropsAttachData : LiveTimelineKeyWithInterpolate
    {
        public enum AttachType { Chara = 0, Prop = 1 }

        public string _attachJointName = string.Empty;
        public int _attachJointHash;
        public string _copyPositionJointName = string.Empty;
        public int _copyPositionJointHash;
        public int _settingFlags;
        public int _propsId = -1; // native ctor0x4E1DFE0
        public Vector3 _offsetPosition;
        public Vector3 OffsetRotate;
        public Vector3 OffsetScale = Vector3.one;
        public bool IsLinkAttachBone;
        public AttachType _attachType;
        public int _attachPropId = -1;
        public string _attachTargetPropNodeName;

        public Quaternion OffsetRotation => Quaternion.Euler(OffsetRotate);

        // Native OnLoad0x4E1DF70 uses UTF8 FNV-1. Animator.StringToHash is not
        // interchangeable. Empty string deliberately produces zero in the native helper.
        public void RefreshDerivedValues()
        {
            _attachJointHash = LiveBgColor2Evaluator.NameHash(_attachJointName);
            _copyPositionJointHash = LiveBgColor2Evaluator.NameHash(_copyPositionJointName);
        }
    }

    [Serializable]
    public class LiveTimelineKeyPropsAttachDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPropsAttachData>
    {
    }

    // Group wrapper (one per "PropsFlags"/center/other bucket). dump.cs:785157.
    [Serializable]
    public class LiveTimelinePropsAttachData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyPropsAttachDataList keys;
        [SerializeField] private bool _applyVariation;
        [SerializeField] private int _variationId;
        public bool ApplyVariation { get => _applyVariation; set => _applyVariation = value; }
        public int VariationId { get => _variationId; set => _variationId = value; }
        public bool IsEnableVariation(Func<int, bool> isEnabled)
            => !_applyVariation || (isEnabled ?? throw new InvalidOperationException("PropsAttach variation admission is not bound."))(_variationId);

        public LiveTimelinePropsAttachData() { name = "PropsAttach"; } //0x4E2E660
    }
}
