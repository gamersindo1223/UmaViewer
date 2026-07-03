using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Ported from dump_windows.cs class TimelineCharacterGroupData (TypeDefIndex: 25310).
    // Field names + types copied VERBATIM from the CutIn dump. Phase-1: data deserialize/compile only.
    // Methods that need CutInTimelineController internals / interpolation are stubbed (TODO Phase2).
    [System.Serializable]
    public class TimelineCharacterGroupData
    {
        // Fields
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType[] _types; // 0x10
        public float DEFAULT_SCALE_FACTOR; // 0x0
        public Gallop.CutIn.Cutt.TimelineCharacter _chara; // 0x18
        public int _characterColorNum; // 0x20
        public int SuperviseHeaderNum; // 0x24
        public int SuperviseEyeMotionNum; // 0x28
        public int SuperviseEyebrowMotionNum; // 0x2C
        public int SuperviseMouthMotionNum; // 0x30
        public int SuperviseEyeTargetNum; // 0x34
        public int CharacterAlphaNum; // 0x38
        public int CharacterWindNum; // 0x3C
        public int _characterShadowNum; // 0x40
        public int _characterFootSmokeNum; // 0x44
        public int _characterSweatNum; // 0x48
        public int _characterCollisionNum; // 0x4C
        public int CharacterSpringCollisionNum; // 0x50
        public int _characterIKNum; // 0x54
        public int CharacterPartsNum; // 0x58
        public int CharacterDirtNum; // 0x5C
        public int CharacterNodeNum; // 0x60
        public int CharacterAuraNum; // 0x64
        public int CharacterHologramNum; // 0x68
        public int CharacterMotionBlendNum; // 0x6C
        public int CharacterScreenMappingNum; // 0x70
        public int CharacterScaleFactorNum; // 0x74
        public Gallop.CutIn.Cutt.TimelineKeyCharacterDataList _characterKeys; // 0x78
        public Gallop.CutIn.Cutt.TimelineKeyCharacterMotionDataList _characterMotionKeys; // 0x80
        public Gallop.CutIn.Cutt.TimelineKeyCharacterEyeDataList CharacterEyeKeys; // 0x88
        public Gallop.CutIn.Cutt.TimelineKeyCharacterColorDataList[] _characterColorKeys; // 0x90
        public Gallop.CutIn.Cutt.TimelineKeyCharacterAlphaData _tempTimelineKeyCharacterAlphaData; // 0x98
        public Gallop.CutIn.Cutt.TimelineKeyGroupHeaderDataList SuperviseHeaderDataList; // 0xA0
        public Gallop.CutIn.Cutt.TimelineKeySuperviseEyeMotionDataList[] SuperviseEyeMotionDataKeys; // 0xA8
        public Gallop.CutIn.Cutt.TimelineKeySuperviseEyebrowMotionDataList[] SuperviseEyebrowMotionDataKeys; // 0xB0
        public Gallop.CutIn.Cutt.TimelineKeySuperviseMouthMotionDataList[] SuperviseMouthMotionDataKeys; // 0xB8
        public Gallop.CutIn.Cutt.TimelineKeySuperviseCharacterEyeDataList SuperviseEyeTargetDataKey; // 0xC0
        public Gallop.CutIn.Cutt.TimelineKeyWindDataList[] CharacterWindKeysArray; // 0xC8
        public Gallop.CutIn.Cutt.TimelineKeyCharacterShadowDataList[] _characterShadowKeys; // 0xD0
        public Gallop.CutIn.Cutt.TimelineKeyCharacterFootSmokeDataList[] _characterFootSmokeKeys; // 0xD8
        public Gallop.CutIn.Cutt.TimelineKeyCharacterSweatDataList[] _characterSweatKeys; // 0xE0
        public Gallop.CutIn.Cutt.TimelineKeyCharacterCollisionDataList[] _characterCollisionKeys; // 0xE8
        public Gallop.CutIn.Cutt.TimelineKeyCharacterSpringCollisionDataList[] CharacterSpringCollisionKeysArray; // 0xF0
        public Gallop.CutIn.Cutt.TimelineKeyCharacterIKDataList[] _characterIKKeys; // 0xF8
        public Gallop.CutIn.Cutt.TimelineKeyCharacterPartsDataList[] CharacterPartsKeyArray; // 0x100
        public Gallop.CutIn.Cutt.TimelineKeyCharacterDirtDataList[] CharacterDirtKeyArray; // 0x108
        public Gallop.CutIn.Cutt.TimelineKeyCharacterNodeDataList[] CharacterNodeKeyArray; // 0x110
        public Gallop.CutIn.Cutt.TimelineKeyCharacterAuraDataList[] CharacterAuraKeyArray; // 0x118
        public Gallop.CutIn.Cutt.TimelineKeyCharacterHologramDataList[] CharacterHologramKeyArray; // 0x120
        public Gallop.CutIn.Cutt.TimelineKeyCharacterMotionBlendDataList[] CharacterMotionBlendKeyArray; // 0x128
        public Gallop.CutIn.Cutt.TimelineKeyCharacterScreenMappingDataList[] CharacterScreenMappingKeyArray; // 0x130
        public Gallop.CutIn.Cutt.TimelineKeyCharacterAlphaDataList[] _characterAlphaKeyArray; // 0x138
        public Gallop.CutIn.Cutt.TimelineKeyCharacterScaleFactorDataList[] CharacterScaleFactorKeyArray; // 0x140
        public Gallop.CutIn.Cutt.TimelineKeyCharacterScaleFactorData _tempTimelineKeyCharacterScaleFactorData; // 0x148
        public Gallop.CutIn.Cutt.TimelineKeyCharacterDirtData _tempTimelineKeyCharacterDirtData; // 0x150
        public Gallop.CutIn.Cutt.TimelineKeyCharacterAuraData _tempTimelineKeyCharacterAuraData; // 0x158
        public Gallop.CutIn.Cutt.TimelineKeyCharacterHologramData _tempTimelineKeyCharacterHologramData; // 0x160
        public Gallop.CutIn.Cutt.TimelineKeyCharacterScreenMappingData _tempTimelineKeyCharacterScreenMappingData; // 0x168
        public Gallop.CutIn.Cutt.CutInTimelineAttachModule _attachModule; // 0x170
        public Gallop.CutIn.Cutt.TimelineKeyCharacterMotionBlendData _tempOutData; // 0x178
        public string _characterName; // 0x180
        public string _characterMotionName; // 0x188
        public string _characterColorName; // 0x190
        public string _characterAlphaName; // 0x198
        public string _characterShadowName; // 0x1A0
        public string _characterFootSmokeName; // 0x1A8
        public string _characterSweatName; // 0x1B0
        public string _characterCollisionName; // 0x1B8
        public string CHARACTER_SPRING_COLLISION_NAME; // 0x0
        public string CHARACTER_IK_NAME; // 0x0
        public string CHARACTER_WIND_NAME; // 0x0
        public string CHARACTER_PARTS_NAME; // 0x0
        public string CHARACTER_DIRT_NAME; // 0x0
        public string CHARACTER_NODE_NAME; // 0x0
        public string CHARACTER_AURA_NAME; // 0x0
        public string CHARACTER_HOLOGRAM_NAME; // 0x0
        public string SUPERVISE_EYE_MOTION; // 0x0
        public string SUPERVISE_EYEBROW_MOTION; // 0x0
        public string SUPERVISE_MOUTH_MOTION; // 0x0
        public string CHARACYER_MOTION_BLEND_NAME; // 0x0
        public string CHARACTER_SCREEN_MAPPING_NAME; // 0x0
        public bool _isLateUpdateNeckRotation; // 0x1C0
        public UnityEngine.Quaternion _setNeckRotation; // 0x1C4
        public int CACHE_NODE_DATA_CAPACITY; // 0x0
        public System.Collections.Generic.List<Gallop.CutIn.Cutt.TimelineKeyCharacterNodeData> _cachedNodeDataList; // 0x1D8
        public bool _isUpdateCySpringControl; // 0x1E0
        public int _prevCySpringKeyIndex; // 0x1E4
        public bool _isDoneLateUpdate; // 0x1E8
        public string[] SkirtTransformNames; // 0x0
        public Gallop.CutIn.Cutt.TimelineKeyCharacterColorData _tempTimelineKeyCharacterColorData; // 0x1F0
        public UnityEngine.GameObject[] _envCollisionObjectArray; // 0x1F8
        public int[] _collisionEnabledIndexArray; // 0x200
        public int _collisionEnabledIndexArrayIdx; // 0x208
        public string[] _collisionOldParentCheckStr; // 0x210
        public int _collisionOldEnableBit; // 0x218
        public Gallop.CySpringCollisionComponent[] _collisionComponentPool; // 0x220
        public System.Text.StringBuilder _stringBuilderKey; // 0x228
        public int _collisionEnebleBit; // 0x230
        public bool _collisionFilterDirty; // 0x234
        public Gallop.CySpringCollisionComponent[] _collisionComponentEmptyArray; // 0x238
        public int _bodyCollisionOldEnableBit; // 0x240
        public int _bodyCollisionEnableBit; // 0x244
        public bool _bodyCollisionFilterDirty; // 0x248
        public int _bodyCollisionEnabledIndexArrayIdx; // 0x24C
        public int[] _bodyCollisionEnabledIndexArray; // 0x250
        public int _tailCollisionOldEnableBit; // 0x258
        public int _tailCollisionEnebleBit; // 0x25C
        public bool _tailCollisionFilterDirty; // 0x260
        public int _tailCollisionEnabledIndexArrayIdx; // 0x264
        public int[] _tailCollisionEnabledIndexArray; // 0x268
        public IKTargetInfo[] _ikTargetInfoArray; // 0x270

        // Methods
        // Trivial getter — ported. (the Chara property already emits get_Chara; explicit method removed to avoid CS0082)
        public Gallop.CutIn.Cutt.TimelineCharacter Chara { get { return _chara; } }

        // RVA: 0x4884610 — trivial count getter.
        public int GetKeyTypeNum() { return _types != null ? _types.Length : 0; }

        // RVA: 0x4884670 — trivial indexer over _types.
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType GetKeyType(int index)
        {
            return _types[index];
        }

        // TODO Phase2 RVA 0x4884DF0 — needs key-list traversal.
        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target) { return default; }

        // TODO Phase2 RVA 0x48836C0 — builds list from all key arrays.
        public System.Collections.Generic.List<Gallop.CutIn.Cutt.ITimelineKeyDataList> GetKeyLists() { return default; }

        // TODO Phase2 RVA 0x48833E0
        public Gallop.CutIn.Cutt.ITimelineKeyDataList GetKeyList(int index) { return default; }

        // TODO Phase2 RVA 0x4883160
        public object GetArgumentValue(int index) { return default; }

        // TODO Phase2 RVA 0x4882500 — main AlterUpdate, needs CutInTimelineController.
        public void AlterUpdate(int timelineIndex, Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame, float waitingTime) { }

        // TODO Phase2 RVA 0x4882A60
        public void OnDelete() { }

        // TODO Phase2 RVA 0x4882A60
        public void Cleanup() { }
    }
}
