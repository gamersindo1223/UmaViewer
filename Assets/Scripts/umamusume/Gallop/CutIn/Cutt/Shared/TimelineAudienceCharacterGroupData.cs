using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Ported from dump_windows.cs class TimelineAudienceCharacterGroupData (TypeDefIndex: 25266)
    // Field names + types copied verbatim from the CutIn dump. Phase-1: data deserialize/compile only.
    [System.Serializable]
    public class TimelineAudienceCharacterGroupData
    {
        // Fields (offsets from dump)
        public TimelineAudienceModel Chara; // 0x10 (<Chara>k__BackingField; auto-property backing)
        public TimelineKeyAudienceModelDataList CharacterKeys; // 0x18
        public TimelineKeyAudienceCharacterMotionDataList CharacterMotionKeys; // 0x20
        public TimelineKeyAudienceModelColorDataList CharacterColorKeys; // 0x28
        public string CharacterShadowName; // 0x30
        public int CharacterShadowNum; // 0x38
        public TimelineKeyCharacterShadowDataList[] CharacterShadowKeys; // 0x40
        public int CharacterPartsNum; // 0x48
        public TimelineKeyCharacterPartsDataList[] CharacterPartsKeyArray; // 0x50
        public CutInTimelineAttachModule _attachModule; // 0x58
        public TimelineaKeyAudienceModelColorData _tempColorData; // 0x60
        public string CharacterName; // 0x68
        public string CharacterMotionName; // 0x70
        public string CharacterColorName; // 0x78
        public CutInTimelineKeyDataType[] _types; // 0x80

        // Methods
        public TimelineAudienceModel get_Chara() { return Chara; }
        public void set_Chara(TimelineAudienceModel value) { Chara = value; }

        // TODO Phase2 RVA 0x486A6F0
        public void OnDelete() { }
        // TODO Phase2 RVA 0x486A6F0
        public void Cleanup() { }
        // TODO Phase2 RVA 0x486ABA0
        public bool IsExistKey(CutInTimelineKey target) { return default; }
        // TODO Phase2 RVA 0x486A7F0
        public List<ITimelineKeyDataList> GetKeyLists() { return default; }
        // TODO Phase2 RVA 0x486A750
        public ITimelineKeyDataList GetKeyList(int index) { return default; }
        // TODO Phase2 RVA 0x486AB50
        public CutInTimelineKeyDataType GetKeyType(int index) { return default; }
        // TODO Phase2 RVA 0x486AB20
        public int GetKeyTypeNum() { return default; }
        // TODO Phase2 RVA 0x4A5300
        public object GetArgumentValue(int index) { return default; }
        // TODO Phase2 RVA 0x486A400
        public void AlterUpdate(int timelineIndex, CutInTimelineController controller, int currentFrame) { }
        // TODO Phase2 RVA 0x4868600
        public void AlterUpdateCharacterAttach(CutInTimelineController controller, TimelineKeyAudienceModelData curData) { }
        // TODO Phase2 RVA 0x48689B0
        public void AlterUpdate_Character(CutInTimelineController controller, int currentFrame) { }
        // TODO Phase2 RVA 0x4869DE0
        public void AlterUpdate_Motion(int timelineIndex, CutInTimelineController timelineController, int currentFrame) { }
        // TODO Phase2 RVA 0x486A130
        public void AlterUpdate_Shadow(CutInTimelineController timelineController, int currentFrame) { }
        // TODO Phase2 RVA 0x486AD40
        public void UpdateFootShadow(CutInTimelineController timelineController, TimelineKeyCharacterShadowData data) { }
        // TODO Phase2 RVA 0x4869F50
        public void AlterUpdate_Parts(CutInTimelineController timelineController, int currentFrame) { }
        // TODO Phase2 RVA 0x4869B00
        public void AlterUpdate_Color(CutInTimelineController timelineController, int currentFrame) { }
        // TODO Phase2 RVA 0x486A730
        public Gallop.ModelController GetAudienceModelController() { return default; }
        // TODO Phase2 RVA 0x4868630
        public void AlterUpdateCharacterModel(TimelineKeyAudienceModelData curData) { }
        // TODO Phase2 RVA 0x4868790
        public void AlterUpdate_CharacterCySpring(TimelineKeyAudienceModelData curData) { }
        // TODO Phase2 RVA 0x4868590
        public void AlterLateUpdate(CutInTimelineController controller) { }
    }
}
