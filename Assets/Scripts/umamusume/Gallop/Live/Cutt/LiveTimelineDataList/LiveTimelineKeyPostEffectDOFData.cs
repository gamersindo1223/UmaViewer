using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Depth-of-field key (LiveTimelineKeyDataType.PostEffectDOF = 13). Ported from the decoded
    // LiveTimelineKeyPostEffectDOFData (TypeDefIndex 26664). Drives the intro/close-up DOF blur. 1083
    // keys it ~50x. UmaViewer maps it onto a URP DepthOfField override (the game's DofDiffusionBloomOverlay
    // pass is compiled/unportable; URP's DOF is the practical equivalent for the focus/blur).
    [Serializable]
    public class LiveTimelineKeyPostEffectDOFData : LiveTimelineKeyWithInterpolate
    {
        // attribute high-word flags (packed into base `attribute`)
        public const int ATTR_USE_LOOKAT        = 0x10000;
        public const int ATTR_USE_FOCAL_POINT   = 0x20000;
        public const int ATTR_ENABLE_DOF        = 0x40000;
        public const int ATTR_IS_POINT_BALL_BLUR= 0x80000;

        public float forcalSize;                  // 0x30 — focal range size
        public float blurSpread;                  // 0x34 — blur amount
        public LiveCharaPositionFlag charactor;   // 0x38 — focus target character(s)
        public int dofBlurType;                   // 0x3C — DofBlur enum (int-compatible)
        public int dofQuality;                    // 0x40 — DofQuality enum
        public float dofForegroundSize;           // 0x44
        public float dofFocalPoint;               // 0x48 — focal distance / point
        public float dofSmoothness;               // 0x4C
        public float BallBlurPowerFactor;         // 0x50 — point-bokeh (unused in URP path)
        public float BallBlurBrightnessThreshhold;// 0x54
        public float BallBlurBrightnessIntensity; // 0x58
        public float BallBlurSpread;              // 0x5C

        public bool IsEnabledDOF    => ((int)attribute & ATTR_ENABLE_DOF) != 0;
        public bool IsUseFocalPoint => ((int)attribute & ATTR_USE_FOCAL_POINT) != 0;
        public bool IsPointBallBlur => ((int)attribute & ATTR_IS_POINT_BALL_BLUR) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyPostEffectDOFDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPostEffectDOFData>
    {
    }

    public struct PostEffectDOFUpdateInfo
    {
        public bool enabled;
        public bool useFocalPoint;
        public float focalPoint;
        public float focalSize;
        public float foregroundSize;
        public float blurSpread;
        public float smoothness;
        public LiveCharaPositionFlag charactor;
    }

    public delegate void PostEffectDOFUpdateInfoDelegate(ref PostEffectDOFUpdateInfo info);
}
