using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-character foot-light blend mode + easing (decoded enums referenced by
    // LiveTimelineKeyCharaFootLightData; values reconstructed). Not driven by the current
    // real-light consumer, but kept for deserialization fidelity + a future body-shader path.
    public enum HightLightBlendMode
    {
        Addition = 0,
        Multiply = 1,
        Normal = 2,
    }

    public enum Easing
    {
        Linear = 0,
        EaseIn = 1,
        EaseOut = 2,
        EaseInOut = 3,
    }

    // CharaFootLight key (LiveTimelineKeyDataType.CharaFootLight = 72). Per-character ground/foot
    // light: a positionFlag plus four parallel arrays (one slot per character position, length 20):
    // hightMax (reach/height, default 1.0), lightColor, blend mode, easing. Ported from the decoded
    // LiveTimelineKeyCharaFootLightData (TypeDefIndex 26557) + CharaFootLightUpdateInfo.
    [Serializable]
    public class LiveTimelineKeyCharaFootLightData : LiveTimelineKeyWithInterpolate
    {
        public const int LENGTH = 20; // matches liveCharaPositionMax (Enum count of LiveCharaPosition)

        public LiveCharaPositionFlag positionFlag;
        public float[] hightMax;
        public Color[] lightColor;
        public HightLightBlendMode[] LightBlendModeArray;
        public Easing[] EasingArray;

        public LiveTimelineKeyCharaFootLightData()
        {
            hightMax = new float[LENGTH];
            lightColor = new Color[LENGTH];
            LightBlendModeArray = new HightLightBlendMode[LENGTH];
            EasingArray = new Easing[LENGTH];
            for (int i = 0; i < LENGTH; i++) hightMax[i] = 1.0f;
        }
    }

    [Serializable]
    public class LiveTimelineKeyCharaFootLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCharaFootLightData>
    {
        public bool _isCheckSameFrame;
    }

    // Per-frame state pushed from AlterUpdate_CharaFootLight (decoded CharaFootLightUpdateInfo).
    public struct CharaFootLightUpdateInfo
    {
        public LiveCharaPositionFlag positionFlag;
        public float[] hightMax;
        public Color[] lightColor;
        public HightLightBlendMode[] blendMode;
        public Easing[] easing;
    }

    public delegate void CharaFootLightUpdateInfoDelegate(ref CharaFootLightUpdateInfo updateInfo);
}
