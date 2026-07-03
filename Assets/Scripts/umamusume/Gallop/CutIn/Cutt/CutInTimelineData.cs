// ============================================================================
//  Gallop.CutIn.Cutt.CutInTimelineData — the top-level CutIn timeline asset.
//  Faithful Phase-1 port of dump_windows.cs `class CutInTimelineData`
//  (TypeDefIndex 25159, @line ~489488). Serialized FIELDS copied verbatim.
//  Phase-3 settings/asset refs (_a2uRoot, _a2uSettings, _cyspringControlSettings,
//  _indirectLightShaftsSettings, _blinkLightPrefabArray, _spotLight*, the various
//  *Settings) are OMITTED until their referenced types are ported.
// ============================================================================
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    public class CutInTimelineData : ScriptableObject
    {
        // ---- serialized fields (verbatim from dump.cs) ----
        public string[] VersionList;
        public string _version;
        public float _timeLength;
        public List<CutInTimelineWorkSheet> _worksheetList;
        public FootSmokeType _footSmokeType;
        public Vector3 _backgroundPosOffset;
        public Vector3 _backgroundRotationOffset;
        public float maxForcalSize;

        // TODO Phase3 settings refs:
        //   GameObject _a2uRoot; A2USettings _a2uSettings;
        //   Gallop.CutInCySpringControlTargetData _cyspringControlSettings;
        //   Gallop.Live.Cutt.LiveTimelineIndirectLightShaftsSettings _indirectLightShaftsSettings;
        //   GameObject[] _blinkLightPrefabArray; string _spotLightParentNodeName;
        //   GameObject[] _spotLightPrefabArray; LightProjectionSettings _lightProjectionSettings;
        //   MirrorScanLightSettings _mirrorScanLightSettings; EffectCameraSettings _effectCameraSettings;
        //   MonitorCameraSettings _monitorCameraSettings; CommonCutSettings/SkillCutSettings/
        //   SingleModeTrainingCutSettings/ResultCutSettings/SetCuttSetting (+ MAX_FORCAL_SIZE_MIN/MAX,
        //   _isDisableDepthOutline, IsHighSpeedModeOptimize)

        public List<CutInTimelineWorkSheet> GetWorkSheetList() => _worksheetList;

        public CutInTimelineWorkSheet GetWorkSheet(int i)
            => (_worksheetList != null && i >= 0 && i < _worksheetList.Count) ? _worksheetList[i] : null;
    }
}
