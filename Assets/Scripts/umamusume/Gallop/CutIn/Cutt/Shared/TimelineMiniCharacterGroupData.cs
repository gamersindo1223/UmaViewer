using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineMiniCharacterGroupData
    {
        public string CHARACTER_SHADOW_NAME;
        public string CHARACTER_COLLISION_NAME;
        public string CHARACTER_SPRING_COLLISION_NAME;
        public string CHARACTER_WIND_NAME;
        public string CHARACTER_PARTS_NAME;
        public string[] SKIRT_TRANSFORM_NAMES;
        public Gallop.CutIn.Cutt.TimelineMiniCharacter Chara;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterDataList CharacterKeys;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterMotionDataList CharacterMotionKeys;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterColorDataList[] CharacterColorKeys;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterWindDataList[] CharacterWindKeysArray;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterShadowDataList[] CharacterShadowKeys;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterCollisionDataList[] CharacterCollisionKeys;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterSpringCollisionDataList[] CharacterSpringCollisionKeysArray;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterPartsDataList[] CharacterPartsKeyArray;
        public int CharacterColorNum;
        public int CharacterWindNum;
        public int CharacterShadowNum;
        public int CharacterCollisionNum;
        public int CharacterSpringCollisionNum;
        public int CharacterPartsNum;
        public string CharacterName;
        public string CharacterMotionName;
        public string CharacterColorName;
        public bool _isLateUpdateNeckRotation;
        public UnityEngine.Quaternion _setNeckRotation;
        public bool _isUpdateCySpringControl;
        public int _prevCySpringKeyIndex;
        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType[] _types;
        public UnityEngine.GameObject[] _envCollisionObjectArray;
        public int[] _collisionEnabledIndexArray;
        public int _collisionEnabledIndexArrayIdx;
        public string[] _collisionOldParentCheckStr;
        public int _collisionOldEnableBit;
        // public Gallop.CySpringCollisionComponent[] _collisionComponentPool; // skipped: non-foundation runtime type
        public System.Text.StringBuilder _stringBuilderKey;
        public int _collisionEnebleBit;
        public bool _collisionFilterDirty;
        // public Gallop.CySpringCollisionComponent[] _collisionComponentEmptyArray; // skipped: non-foundation runtime type
        public int _tailCollisionOldEnableBit;
        public int _tailCollisionEnebleBit;
        public bool _tailCollisionFilterDirty;
        public int _tailCollisionEnabledIndexArrayIdx;
        public int[] _tailCollisionEnabledIndexArray;
        public Gallop.CutIn.Cutt.TimelineKeyMiniCharacterColorData _tempColorData;

        // Methods
        public Gallop.CutIn.Cutt.TimelineMiniCharacter get_Chara() { return Chara; } // RVA 0x4841B0
        public void set_Chara(Gallop.CutIn.Cutt.TimelineMiniCharacter value) { Chara = value; } // RVA 0x48A210

        public void OnDelete() { /* TODO Phase2 RVA 0x48B7C10 */ }
        public void Cleanup() { /* TODO Phase2 RVA 0x48B7C10 */ }

        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48B8CA0
            return default;
        }

        public System.Collections.Generic.List<Gallop.CutIn.Cutt.ITimelineKeyDataList> GetKeyLists()
        {
            // TODO Phase2 RVA 0x48B8350
            return default;
        }

        public Gallop.CutIn.Cutt.ITimelineKeyDataList GetKeyList(int index)
        {
            // TODO Phase2 RVA 0x48B8260
            return default;
        }

        public Gallop.CutIn.Cutt.CutInTimelineKeyDataType GetKeyType(int index)
        {
            // TODO Phase2 RVA 0x48B8900
            return default;
        }

        public int GetKeyTypeNum()
        {
            // TODO Phase2 RVA 0x48B88D0
            return default;
        }

        public object GetArgumentValue(int index)
        {
            // TODO Phase2 RVA 0x4A5300
            return default;
        }

        public void AlterUpdate(int timelineIndex, Gallop.CutIn.Cutt.CutInTimelineController controller, int currentFrame)
        {
            // TODO Phase2 RVA 0x48B78F0
        }
    }
}
