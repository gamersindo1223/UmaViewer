using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // TiltShift modes/quality (decoded Global.TiltShiftMode / TiltShiftQuality). Mode: None / TiltShift
    // (horizontal sharp focus band, blurred above+below) / Iris (sharp centre disc, blurred outside).
    public enum TiltShiftMode { None, TiltShift, Iris }
    public enum TiltShiftQuality { Preview, Normal, High }

    // TiltShift post-effect key (LiveTimelineKeyDataType.TiltShift = 63). Ported 1:1 from the decoded
    // LiveTimelineKeyTiltShiftData (TypeDefIndex via dump) + ImageEffect/TiltShiftParam. A masked variable
    // blur. 1083 keys it 8x: a brief TiltShift focus-strip blink (f517-521) and an animated Iris focus-pull
    // (f3279-3357, two Curve-interpolated segments). Field names match the game's so the .cutt deserializes.
    [Serializable]
    public class LiveTimelineKeyTiltShiftData : LiveTimelineKeyWithInterpolate
    {
        public TiltShiftMode mode;        // 0x30
        public TiltShiftQuality quality;  // 0x34
        public float blurArea = 1f;       // 0x38 — sharp-region extent (authored units; mapped in the feature)
        public float maxBlurSize = 5f;    // 0x3C — max blur kernel (authored units)
        public int downsample;            // 0x40
        public Vector2 offset;            // 0x44 — focus centre (authored units; y for the strip)
        public float roll;                // 0x4C — band tilt (deg); 1083 = 0
    }

    [Serializable]
    public class LiveTimelineKeyTiltShiftDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyTiltShiftData>
    {
    }
}
