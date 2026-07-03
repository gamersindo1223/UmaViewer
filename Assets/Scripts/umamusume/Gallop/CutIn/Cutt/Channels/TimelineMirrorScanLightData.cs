using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // dump_windows.cs TypeDefIndex: 25463
    [System.Serializable]
    public class TimelineMirrorScanLightData
    {
        public TimelineKeyMirrorScanLightDataList _keys; // 0x10
        public string Name; // 0x18
        public int NameHash; // 0x20

        public ITimelineKeyDataList get_Keys()
        {
            // TODO Phase2 RVA 0x4841B0
            return _keys;
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48B9FC0
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25464
    [System.Serializable]
    public class TimelineKeyMirrorScanLightDataList : TimelineKeyDataListTemplate<TimelineKeyMirrorScanLightData>
    {
    }

    // dump_windows.cs TypeDefIndex: 25465
    [System.Serializable]
    public class MirrorScanLightData
    {
        public int MotionID; // 0x10
        public int MaterialKey; // 0x14
        public float Speed; // 0x18
        public UnityEngine.Color Color1; // 0x1C
        public float Power; // 0x2C
        public UnityEngine.Vector3 Position; // 0x30
        public float Rotate; // 0x3C
        public UnityEngine.Vector2 Size; // 0x40
        public bool IsAnimContinuous; // 0x48

        public void Copy(MirrorScanLightData src)
        {
            // TODO Phase2 RVA 0x48A8B40
        }

        public void Interpolate(MirrorScanLightData prevData, MirrorScanLightData nextData, float t)
        {
            // TODO Phase2 RVA 0x48A8BB0
        }
    }

    // dump_windows.cs TypeDefIndex: 25466
    [System.Serializable]
    public class TimelineKeyMirrorScanLightData : TimelineKeyWithInterpolate
    {
        public MirrorScanLightData _data; // 0x20

        // RVA: 0x22FD820 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.MirrorScanLight;

        public MirrorScanLightData get_Data()
        {
            // TODO Phase2 RVA 0x484170
            return _data;
        }
    }
}
