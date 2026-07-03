using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Namespace (dump): global. Ported into Gallop.CutIn.Cutt for self-containment.
    public enum AnimationSetting
    {
        Default = 0,    // TODO verify values via IDA
        SyncCyalume = 1,
        Direct = 2,
        Max = 3,
    }

    // Namespace (dump): global. Ported into Gallop.CutIn.Cutt for self-containment.
    public enum AnimationBodyRegion
    {
        None = 0,       // TODO verify values via IDA
        RightHand = 1,
        LeftHand = 2,
        BothHands = 3,
        Max = 4,
    }

    // Namespace (dump): global. Ported into Gallop.CutIn.Cutt for self-containment.
    public enum AnimationCategory
    {
        None = 0,       // TODO verify values via IDA
        Common = 1,
        Unique = 2,
        Max = 3,
    }

    // Namespace: Gallop.CutIn.Cutt
    [System.Serializable]
    public class TimelineAudienceData
    {
        // Fields
        public TimelineKeyAudienceDataList _keys; // 0x10
        public int ObjectIndex; // 0x18

        // Methods
        public ITimelineKeyDataList get_Keys() { return _keys; }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x486B040
            return default;
        }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Cyalume.AudienceUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x486B010
        }
    }

    // Namespace: Gallop.CutIn.Cutt
    [System.Serializable]
    public class TimelineKeyAudienceDataList : TimelineKeyDataListTemplate<TimelineKeyAudienceData>
    {
        // Fields
        public int _charaIndex; // 0x48

        // Methods
        public int get_CharaIndex() { return _charaIndex; }
        public void set_CharaIndex(int value) { _charaIndex = value; }

        public void AlterUpdate(CutInTimelineController controller, int currentFrame, Gallop.Cyalume.AudienceUpdateInfo updateInfo)
        {
            // TODO Phase2 RVA 0x486B3F0
        }
    }

    // Namespace: Gallop.CutIn.Cutt
    [System.Serializable]
    public class TimelineKeyAudienceData : TimelineKeyWithInterpolate
    {
        // Fields
        public Vector3 Position; // 0x20
        public Vector3 Rotate; // 0x2C
        public Vector3 Scale; // 0x38
        public Color CyalumeColor; // 0x44
        public Color CyalumeGlowColor; // 0x54
        public float CyalumeGlowColorPower; // 0x64
        public float CyalumeMaskRadius; // 0x68
        public AnimationSetting AnimationSetting; // 0x6C
        public int AnimationRootIndex; // 0x70
        public AnimationBodyRegion AnimationBodyRegion; // 0x74
        public AnimationCategory AnimationCategory; // 0x78
        public int AnimationIndex; // 0x7C
        public WrapMode AnimationWrapMode; // 0x80
        public float AnimationSpeed; // 0x84
        public float AnimationOffsetTime; // 0x88
        public int ATTR_ENABLE_RENDER; // 0x0

        // Methods
        public CutInTimelineKeyDataType get_dataType()
        {
            // TODO Phase2 RVA 0xB1CF20
            return default;
        }

        public bool get_IsEnabledRender()
        {
            // TODO Phase2 RVA 0x486BA80
            return default;
        }

        public void set_IsEnabledRender(bool value)
        {
            // TODO Phase2 RVA 0x486BA90
        }
    }
}
