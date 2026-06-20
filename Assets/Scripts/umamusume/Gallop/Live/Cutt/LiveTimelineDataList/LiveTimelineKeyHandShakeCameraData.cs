using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Hand-shake camera key (LiveTimelineKeyDataType.HandShakeCamera). A handheld-camera wobble applied on
    // top of the driven camera transform: `power` = amplitude, `frequency` = wobble rate, `Rate` = blend.
    // Ported from the decoded LiveTimelineKeyHandShakeCameraData. 1083 keys it 4× (energy on beats).
    [Serializable]
    public class LiveTimelineKeyHandShakeCameraData : LiveTimelineKeyWithInterpolate
    {
        public float power;     // 0x30
        public float frequency; // 0x34
        public float Rate;      // 0x38
    }

    [Serializable]
    public class LiveTimelineKeyHandShakeCameraDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyHandShakeCameraData>
    {
    }
}
