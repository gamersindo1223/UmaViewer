using System;

namespace Gallop.Live.Cutt
{
    public sealed class LiveStageEnvironmentEvaluator
    {
        public delegate void ShadowUpdate(ref EnvironmentCharacterShadowUpdateInfo info);
        public delegate void MirrorUpdate(ref EnvironmentMirrorUpdateInfo info);
        public delegate void WaterUpdate(ref EnvironmentWaterReflectionUpdateInfo info);
        public delegate void FovUpdate(ref EnvironmentStageFovShiftUpdateInfo info);

        private int previousCharacterShadow = -1; // Control .ctor0x4DF793E, not native All.
        private bool previousSoftShadow;
        public event ShadowUpdate OnShadow;
        public event MirrorUpdate OnMirror;
        public event WaterUpdate OnWater;
        public event FovUpdate OnFov;

        public void Evaluate(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            if (sheet?.environmentDataLists == null) return;
            // AlterUpdate_Environment0x4DCAA70: held current keys in authored group order.
            // Shadow cache is control-owned across groups/worksheets, not a per-camera latch.
            foreach (var group in sheet.environmentDataLists)
            {
                var keys = group?.keys;
                if (keys?.thisList == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(mode)) continue;
                LiveTimelineControl.FindTimelineKey(out var current, out _, keys, frame);
                if (!(current is LiveTimelineKeyStageEnvironmentData key)) continue;
                var shadow = OnShadow;
                if (shadow != null && (previousCharacterShadow != (int)key.characterShadow || previousSoftShadow != key.isSoftShadow))
                {
                    //0x4DCAC41..ACB1: validity is neither part of the comparison nor a
                    // cache-write gate. Subscribers reject invalid payloads without resetting.
                    previousCharacterShadow = (int)key.characterShadow;
                    previousSoftShadow = key.isSoftShadow;
                    var info = new EnvironmentCharacterShadowUpdateInfo
                    {
                        isValid = key.isValidShadow, positionFlag = key.characterShadow, softShadow = key.isSoftShadow
                    };
                    shadow(ref info);
                }
                if (OnMirror != null)
                {
                    var info = new EnvironmentMirrorUpdateInfo
                    {
                        isValid = key.isValidMirror, mirror = key.isMirror, mirrorReflectionRate = key.mirrorReflectionRate,
                        bgMirror = key.isBgMirror, IsMirrorBg3d = key.IsMirrorBg3d,
                        charaPositionFlag = key.characterMirror, VisibleHeadFlag = key.CharacterMirrorHead,
                        IsToonMirror = key.IsToonMirror, IsEnabledCharacterMirrorHead = key.IsEnabledMirrorCharacterHead,
                        EnableCharacterMirrorExpandFaceBounds = key.EnableCharacterMirrorExpandFaceBounds,
                        CharacterMirrorExpandFaceBounds = key.CharacterMirrorExpandFaceBounds
                    };
                    OnMirror(ref info);
                }
                if (OnWater != null)
                {
                    var info = new EnvironmentWaterReflectionUpdateInfo
                    {
                        isValid = key.isValidWaterReflection, waterReflection = key.waterReflection,
                        waveScale = key.waveScale, waterDistortion = key.waterDistortion,
                        waterUCross = key.waterUCross, waterVCross = key.waterVCross,
                        waterUSpeed = key.waterUSpeed, waterVSpeed = key.waterVSpeed,
                        waterNormalPower = key.waterNormalPower, waveDistortionPower = key.waveDistortionPower,
                        waveClearly = key.waveClearly, waveDiffusion = key.waveDiffusion,
                        waveDecline = key.waveDecline, waterColor = key.waterColor, waterVOffset = key.waterVOffset
                    };
                    OnWater(ref info);
                }
                if (OnFov != null)
                {
                    var info = new EnvironmentStageFovShiftUpdateInfo
                    {
                        IsValid = key.IsValidStageFovShift, BaseFov = key.BaseFov,
                        ShiftPower = key.ShiftPower, IsShiftY = key.IsShiftY
                    };
                    OnFov(ref info);
                }
            }
        }
    }
}
