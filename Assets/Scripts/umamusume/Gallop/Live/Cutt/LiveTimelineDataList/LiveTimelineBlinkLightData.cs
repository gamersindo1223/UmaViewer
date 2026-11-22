using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Per-key blink-light data (dump.cs:960321). Faithful field set from
    // LIGHTING_PORT_BODIES.md §A1. The chara-colour-source arrays
    // (CmnColorType*/CharacterIndex*/IsColorBlend*/ColorBlendRate*/AltCharaColor*) are
    // declared for deserialization fidelity; song 1083 drives the lanterns from the
    // authored color0Array/color1Array (warm orange), so the chara-sourced path is a
    // later refinement.
    [Serializable]
    public class LiveTimelineKeyBlinkLightData : LiveTimelineKeyWithInterpolate
    {
        public LightBlendMode LightBlendMode;        // 0x2C
        public Color[] color0Array;                  // 0x30
        public Color[] color1Array;                  // 0x38
        public float[] powerArray;                   // 0x40
        public bool[] isReverseHueArray;             // 0x48
        public ColorType[] CmnColorType0Array;       // 0x50
        public ColorType[] CmnColorType1Array;       // 0x58
        public int[] CharacterIndex0Array;           // 0x60
        public int[] CharacterIndex1Array;           // 0x68
        public bool[] IsColorBlend0Array;            // 0x70
        public bool[] IsColorBlend1Array;            // 0x78
        public float[] ColorBlendRate0Array;         // 0x80
        public float[] ColorBlendRate1Array;         // 0x88
        public Color[] AltCharaColor0Array;          // 0x90
        public Color[] AltCharaColor1Array;          // 0x98
        public BlinkLightPattern pattern;            // 0xA0
        public BlinkLightColorType colorType;        // 0xA4
        public float powerMin;                       // 0xA8
        public float powerMax;                       // 0xAC
        public int loopCount;                        // 0xB0
        public float waitTime;                       // 0xB4
        public float turnOnTime;                     // 0xB8
        public float turnOffTime;                    // 0xBC
        public float keepTime;                       // 0xC0
        public float intervalTime;                   // 0xC4
    }

    [Serializable]
    public class LiveTimelineKeyBlinkLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyBlinkLightData>
    {
    }

    [Serializable]
    public class LiveTimelineBlinkLightData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "BlinkLight";
        public LiveTimelineKeyBlinkLightDataList keys;
        // October TypeDefIndex28873, group+0x28; not a per-key blend override.
        [SerializeField] private bool _useWashLightBlendMode;
        public bool UseWashLightBlendMode { get => _useWashLightBlendMode; set => _useWashLightBlendMode = value; }
    }
}
