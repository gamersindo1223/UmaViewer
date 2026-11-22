using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // Serialized data carrier; playback is owned by GachaReplaySession.
    public sealed class CutInTimelineData : ScriptableObject
    {
        public string _version;
        public float _timeLength;
        public List<CutInTimelineWorkSheet> _worksheetList = new List<CutInTimelineWorkSheet>();
        public int _footSmokeType;
        public Vector3 _backgroundPosOffset;
        public Vector3 _backgroundRotationOffset;
        public GameObject _a2uRoot;
        public float maxForcalSize;
        public A2USettings _a2uSettings;
        public UnityEngine.Object _cyspringControlSettings;
        public LiveTimelineIndirectLightShaftsSettings _indirectLightShaftsSettings;
        public List<GameObject> _blinkLightPrefabArray = new List<GameObject>();
        public string _spotLightParentNodeName;
        public List<GameObject> _spotLightPrefabArray = new List<GameObject>();
        public LightProjectionSettings _lightProjectionSettings;
        public MirrorScanLightSettings _mirrorScanLightSettings;
        public EffectCameraSettings _effectCameraSettings;
        public MonitorCameraSettings _monitorCameraSettings;
        public bool _isDisableDepthOutline;
        public bool IsHighSpeedModeOptimize;
        public bool _isNewCutEndFormat;
        public CommonCutSettings CommonSettings;
        public SkillCutSettings SkillSettings;
        public SingleModeTrainingCutSettings SingleModeTrainingSettings;
        public ResultCutSettings ResultSettings;
        public SetCuttSetting SetCuttSettings;
    }
}
