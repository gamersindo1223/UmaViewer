using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // MoveBlurType (decoded Gallop.ImageEffect.MoveBlurType, TypeDefIndex 28482): the radial/directional
    // blur mode. 1083 uses None/Circle/Horizontal/Vertical (Ellipse + Roll authored elsewhere, not here).
    public enum MoveBlurType { None, Circle, Horizontal, Vertical, Ellipse, Roll }

    // RadialBlur post-effect key (LiveTimelineKeyDataType.RadialBlur = 15). Ported 1:1 from the decoded
    // LiveTimelineKeyRadialBlurData (TypeDefIndex 26675) + ImageEffect/RadialBlurParam. A short zoom/
    // directional blur driven on beats. 1083 keys it 14x: Circle zoom hits (power 3.16 / -5.45 / 7.45 /
    // -5.98), a Vertical accent, and a ~2.8s Horizontal sweep (the only interpolated pair) — each bracketed
    // by a moveBlurType=None "off" key. Field names match the game's so the .cutt deserializes them.
    [Serializable]
    public class LiveTimelineKeyRadialBlurData : LiveTimelineKeyWithInterpolate
    {
        // ---- attribute masks (packed into the base `attribute` @ +0x14) ----
        public const int AttrEnableDepth           = 0x10000;
        public const int AttrEnableDepthCancelRect = 0x20000;
        public const int AttrExpandDepthCancelRect = 0x40000;

        public MoveBlurType moveBlurType;        // 0x30
        public Vector2 radialBlurOffset;         // 0x34 — Circle blur centre (normalised screen)
        public int radialBlurDownsample = 3;     // 0x3C
        public float radialBlurStartArea;        // 0x40 — area-mask near edge
        public float radialBlurEndArea = 1f;     // 0x44 — area-mask far edge
        public float radialBlurPower = 1f;       // 0x48 — blur spread (signed = zoom direction)
        public int radialBlurIteration = 1;      // 0x4C
        public Vector2 radialBlurEllipseDir = Vector2.one; // 0x50 (Ellipse mode; unused by 1083)
        public float radialBlurRollEulerAngles;  // 0x58 (Roll mode; unused by 1083)
        public float depthPowerFront;            // 0x5C
        public float depthPowerBack;             // 0x60
        public Vector4 depthCancelRect;          // 0x64
        public float depthCancelBlendLength;     // 0x74

        public bool IsEnabledDepth => ((int)attribute & AttrEnableDepth) != 0;
        public bool IsEnabledDepthCancelRect => ((int)attribute & AttrEnableDepthCancelRect) != 0;
        public bool IsExpandDepthCancelRect => ((int)attribute & AttrExpandDepthCancelRect) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyRadialBlurDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyRadialBlurData>
    {
    }
}
