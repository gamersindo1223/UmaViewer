using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Native shader foot-light blend/easing ordinals; delivered per actor below.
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

    // October TypeDefIndex28572: scalar, 0x20-byte per-actor payload.
    public struct CharaFootLightUpdateInfo
    {
        public int CharacterIndex;
        public float hightMax;
        public Color lightColor;
        public HightLightBlendMode LightBlendMode;
        public Easing Easing;

        public static void Initialize(out CharaFootLightUpdateInfo updateInfo)
        {
            // 0x4E11C90: height=1, GameDefine.COLOR_CLEAR, both enum integers=0.
            updateInfo = new CharaFootLightUpdateInfo
            {
                CharacterIndex = 0,
                hightMax = 1f,
                lightColor = Color.clear,
                LightBlendMode = HightLightBlendMode.Addition,
                Easing = Easing.Linear
            };
        }
    }

    public delegate void CharaFootLightUpdateInfoDelegate(ref CharaFootLightUpdateInfo updateInfo);
}
