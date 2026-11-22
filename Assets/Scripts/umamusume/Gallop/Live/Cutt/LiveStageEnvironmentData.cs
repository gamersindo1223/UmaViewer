using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October dump.cs TDI28491/28791/28879 and worksheet+0x280. Stage/reflection
    // owners consume the exact authored fields; these are not camera-post settings.
    [Serializable]
    public class LiveTimelineKeyStageEnvironmentData : LiveTimelineKey, ISerializationCallbackReceiver
    {
        public bool isValidMirror, isMirror, isBgMirror, IsMirrorBg3d;
        public bool EnableCharacterMirrorExpandFaceBounds;
        public LiveCharaPositionFlag characterMirror, CharacterMirrorHead, CharacterMirrorExpandFaceBounds;
        public float mirrorReflectionRate;
        public bool isValidShadow;
        public LiveCharaPositionFlag characterShadow;
        public bool isSoftShadow, IsToonMirror, isValidWaterReflection;
        public float waterReflection, waveScale, waterDistortion, waterUCross, waterVCross;
        public float waterUSpeed, waterVSpeed, waterNormalPower, waveDistortionPower;
        public float waveClearly, waveDiffusion, waveDecline;
        public Color waterColor;
        public float waterVOffset;
        public bool IsValidStageFovShift;
        public float BaseFov, ShiftPower;
        public bool IsShiftY;
        // Native [LiveTimelineDontCopy] does not exclude these legacy serialized fields.
        public bool _isValidMirror, _mirror, _bgMirror;
        public LiveCharaPositionFlag _characterMirror;
        public float _mirrorReflectionRate;
        public bool IsEnabledMirrorCharacterHead => ((int)attribute & 65536) != 0;
        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize()
        {
            // OnLoad0x4E1E7E0 migrates exactly five fields once; NaN/negative sentinel
            // leaves modern fields untouched. No head/toon/3D/expand field participates.
            if (!(_mirrorReflectionRate >= 0f)) return;
            isValidMirror = _isValidMirror;
            isMirror = _mirror;
            isBgMirror = _bgMirror;
            characterMirror = _characterMirror;
            mirrorReflectionRate = _mirrorReflectionRate;
            _mirrorReflectionRate = -1f;
        }
        public LiveTimelineKeyStageEnvironmentData()
        {
            // Exact .ctor0x4E1E850 stores (including native water colour at0x63C2FD0).
            isValidMirror = isBgMirror = true;
            characterMirror = CharacterMirrorHead = characterShadow = LiveCharaPositionFlag.All;
            mirrorReflectionRate = waterReflection = waterUSpeed = 1f;
            waveScale = .01f; waterDistortion = .02f; waterUCross = waterVCross = .3f;
            waterVSpeed = 2f; waveDistortionPower = .04f; waveClearly = 10f;
            waveDiffusion = .15f; waveDecline = .98f; waterVOffset = .005f;
            waterColor = new Color(.8899999856948853f, .8980000019073486f, .9290000200271606f, 1f);
            BaseFov = 35f;
            _isValidMirror = _bgMirror = true; _characterMirror = LiveCharaPositionFlag.All; _mirrorReflectionRate = -1f;
        }
    }
    [Serializable]
    public class LiveTimelineKeyStageEnvironmentDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyStageEnvironmentData> { }
    [Serializable]
    public class LiveTimelineEnvironmentData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyStageEnvironmentDataList keys;
    }
    public struct EnvironmentMirrorUpdateInfo
    {
        public bool isValid, mirror;
        public float mirrorReflectionRate;
        public bool bgMirror, IsMirrorBg3d;
        public LiveCharaPositionFlag charaPositionFlag, VisibleHeadFlag;
        public bool IsToonMirror, IsEnabledCharacterMirrorHead, EnableCharacterMirrorExpandFaceBounds;
        public LiveCharaPositionFlag CharacterMirrorExpandFaceBounds;
    }
    public struct EnvironmentCharacterShadowUpdateInfo
    {
        public bool isValid;
        public LiveCharaPositionFlag positionFlag;
        public bool softShadow;
    }
    public struct EnvironmentWaterReflectionUpdateInfo
    {
        public bool isValid;
        public float waterReflection, waveScale, waterDistortion, waterUCross, waterVCross;
        public float waterUSpeed, waterVSpeed, waterNormalPower, waveDistortionPower;
        public float waveClearly, waveDiffusion, waveDecline;
        public Color waterColor;
        public float waterVOffset;
    }
    public struct EnvironmentStageFovShiftUpdateInfo
    {
        public bool IsValid;
        public float BaseFov, ShiftPower;
        public bool IsShiftY;
    }
}
