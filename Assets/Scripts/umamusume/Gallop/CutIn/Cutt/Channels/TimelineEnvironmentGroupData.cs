using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // ===================================================================
    // _environment cluster — supporting channel types for the
    // TimelineEnvironmentGroupData (the group shell itself already lives in
    // Shared/TimelineEnvironmentGroupData.cs; NOT redefined here to avoid a
    // duplicate class in the Gallop.CutIn.Cutt namespace).
    //
    // Field names + types copied VERBATIM from the CutIn section of
    // dump_windows.cs (NOT the Live names). Phase-1 scope = deserialize/compile;
    // non-trivial methods are stubbed with their RVA for Phase-2.
    // ===================================================================

    // dump_windows.cs TypeDefIndex: 25430
    [System.Serializable]
    public class TimelineKeyLightData : TimelineKeyWithInterpolate
    {
        public UnityEngine.Vector3 DefaultAngle; // 0x0
        public string _label;                    // 0x20
        public bool _isEnable;                   // 0x28
        public bool _isDisable;                  // 0x29
        public KeyVector3 _angle;                // 0x30
        public KeyColor _color;                  // 0x38
        public KeyColor _probeColor;             // 0x40
        public KeyColor _rimColor;               // 0x48
        public KeyFloat _rimStep;                // 0x50
        public KeyFloat _rimFeather;             // 0x58
        public KeyFloat _rimSpecRate;            // 0x60
        public KeyColor _globalToonColor;        // 0x68

        // RVA: 0x1DD4D10 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Light;

        public bool get_IsEnable() { return _isEnable; }            // RVA: 0x4B4530
        public bool get_IsDisable() { return _isDisable; }          // RVA: 0x6889F0
        public KeyVector3 get_Angle() { return _angle; }            // RVA: 0x4841A0
        public KeyColor get_Color() { return _color; }              // RVA: 0x484160
        public KeyColor get_ProbeColor() { return _probeColor; }    // RVA: 0x48A1E0
        public KeyColor get_RimColor() { return _rimColor; }        // RVA: 0x48A1D0
        public KeyFloat get_RimStep() { return _rimStep; }          // RVA: 0x4924F0
        public KeyFloat get_RimFeather() { return _rimFeather; }    // RVA: 0x4924D0
        public KeyFloat get_RimSpecRate() { return _rimSpecRate; }  // RVA: 0x4924B0
        public KeyColor get_GlobalToonColor() { return _globalToonColor; } // RVA: 0x4924E0

        public TimelineKeyLightData Interpolate(TimelineKeyLightData prevKey, float t)
        {
            // TODO Phase2 RVA 0x48B0D60
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25431
    [System.Serializable]
    public class TimelineKeyLightDataList : TimelineKeyDataListTemplate<TimelineKeyLightData>
    {
        // void AlterUpdate(CutInTimelineController, int) — TODO Phase2 RVA 0x48B0B10
    }

    // dump_windows.cs TypeDefIndex: 25423
    [System.Serializable]
    public class TimelineKeyFogData : TimelineKeyWithInterpolate
    {
        public string _label;          // 0x20
        public KeyColor _color;        // 0x28
        public KeyVector4 _minDistance; // 0x30
        public KeyVector4 _maxDistance; // 0x38
        public KeyFloat _maxDensity;   // 0x40
        public KeyFloat _maxHeight;    // 0x48

        // RVA: 0x1E50F00 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Fog;

        public KeyColor get_Color() { return _color; }             // RVA: 0x484190
        public KeyVector4 get_MinDistance() { return _minDistance; } // RVA: 0x4841A0
        public KeyVector4 get_MaxDistance() { return _maxDistance; } // RVA: 0x484160
        public KeyFloat get_MaxDensity() { return _maxDensity; }    // RVA: 0x48A1E0
        public KeyFloat get_MaxHeight() { return _maxHeight; }      // RVA: 0x48A1D0

        public TimelineKeyFogData Interpolate(TimelineKeyFogData prevKey, float t)
        {
            // TODO Phase2 RVA 0x48B06B0
            return default;
        }
    }

    // dump_windows.cs TypeDefIndex: 25424
    [System.Serializable]
    public class TimelineKeyFogDataList : TimelineKeyDataListTemplate<TimelineKeyFogData>
    {
        public bool IsResetFogParam; // 0x48

        // void AlterUpdate(CutInTimelineController, int) — TODO Phase2 RVA 0x48B02F0
    }

    // dump_windows.cs TypeDefIndex: 25497
    [System.Serializable]
    public class TimelineKeyReflectionData : CutInTimelineKey
    {
        public bool _isEnable;        // 0x18
        public Direction _direction;  // 0x1C

        // RVA: 0xB1B670 (get_dataType)
        public override CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Reflection;

        public bool get_IsEnable() { return _isEnable; }        // RVA: 0x601330
        public Direction get_Direction() { return _direction; } // RVA: 0x602A60
    }

    // dump_windows.cs TypeDefIndex: 25498
    [System.Serializable]
    public class TimelineKeyReflectionDataList : TimelineKeyDataListTemplate<TimelineKeyReflectionData>
    {
        // void AlterUpdate(CutInTimelineController, int) — TODO Phase2 RVA 0x48D2690
    }

    // Channel-specific enum referenced by TimelineKeyReflectionData._direction.
    // dump_windows.cs has a global (namespace-less) `Direction` enum with these
    // members; integer ordinals are 0x0 in the dump.
    // TODO verify values via IDA.
    public enum Direction
    {
        X_Axis = 0,
        Y_Axis = 1,
        Z_Axis = 2,
    }

    // dump_windows.cs TypeDefIndex: 25422 — the _environment group shell (re-added; the prior copy was
    // removed during duplicate cleanup). Fields verbatim from dump.cs @495030.
    [System.Serializable]
    public class TimelineEnvironmentGroupData
    {
        public CutInTimelineKeyDataType[] _types;
        public TimelineKeyLightDataList _lightKeys;
        public TimelineKeyFogDataList _fogKeys;
        public TimelineKeyReflectionDataList _reflectionKeys;
    }
}
