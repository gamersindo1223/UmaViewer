using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // ProjectionContentType enum (dump_windows.cs TypeDefIndex 28322; global namespace).
    // Members 'Normal'/'MirrorBall' present in the dump (values 0x0 → ordinal unknown).
    public enum ProjectionContentType
    {
        Normal = 0,    // TODO verify values via IDA
        MirrorBall = 1, // TODO verify values via IDA
    }

    // LightProjectionData (dump_windows.cs TypeDefIndex 25434)
    [System.Serializable]
    public class LightProjectionData
    {
        public Vector3 DEFAULT_ANGLE;             // 0x0
        public bool IsEnable;                      // 0x10
        public int TextureId;                      // 0x14
        public Color Color;                        // 0x18
        public Vector3 Position;                   // 0x28
        public Vector3 Angle;                      // 0x34
        public Vector3 Scale;                      // 0x40
        public bool Orthographic;                  // 0x4C
        public float OrthographicSize;             // 0x50
        public float NearClipPlane;                // 0x54
        public float FarClipPlane;                 // 0x58
        public float FieldOfView;                  // 0x5C
        public float ColorPower;                   // 0x60
        public float MirrorBallProjectionIntensity; // 0x64
        public float MirrorBallProjectionRadius;   // 0x68
        public float MirrorBallStretchPower;       // 0x6C
        public float MirrorBallFallOffPower;       // 0x70
        public ProjectionContentType LightProjectionType; // 0x74
        public Quaternion Rotation;                // 0x78

        public void Initialize() { /* TODO Phase2 RVA 0x48A84A0 */ }

        public void Copy(LightProjectionData src) { /* TODO Phase2 RVA 0x48A83F0 */ }

        public void Interpolate(LightProjectionData prevData, LightProjectionData nextData, float t)
        {
            // TODO Phase2 RVA 0x48A8510
        }
    }

    // TimelineKeyLightProjectionData (dump_windows.cs TypeDefIndex 25435)
    // : Gallop.CutIn.Cutt.TimelineKeyWithInterpolate
    [System.Serializable]
    public class TimelineKeyLightProjectionData : TimelineKeyWithInterpolate
    {
        public LightProjectionData _data; // 0x20

        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.LightProjection;

        public LightProjectionData Data => _data;

        public void OnLoad(CutInTimelineController timelineController) { /* TODO Phase2 RVA 0x48B1400 */ }
    }

    // TimelineKeyLightProjectionDataList (dump_windows.cs TypeDefIndex 25433)
    // : Gallop.CutIn.Cutt.TimelineKeyDataListTemplate`1<TimelineKeyLightProjectionData>
    [System.Serializable]
    public class TimelineKeyLightProjectionDataList : TimelineKeyDataListTemplate<TimelineKeyLightProjectionData>
    {
    }

    // TimelineLightProjectionData (dump_windows.cs TypeDefIndex 25432)
    [System.Serializable]
    public class TimelineLightProjectionData
    {
        public TimelineKeyLightProjectionDataList _keys; // 0x10
        public string Name;                              // 0x18
        public int NameHash;                             // 0x20

        public ITimelineKeyDataList get_Keys() { return _keys; }

        public bool IsExistKey(CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x48B4260
            return default;
        }
    }
}
