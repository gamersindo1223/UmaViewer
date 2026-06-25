using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Global-fog key (LiveTimelineKeyDataType.GlobalFog = 50 in the game; UmaViewer enum uses the older
    // numbering). Drives Unity's fog state per frame: fogMode (Linear/Exp/Exp2), linear start/end OR exp
    // density, a fog colour, plus an extra height band and a camera-distance band. Ported from the decoded
    // LiveTimelineKeyGlobalFogData (TypeDefIndex 26607). 1083 keys this 74× (animated night atmosphere).
    [Serializable]
    public class LiveTimelineKeyGlobalFogData : LiveTimelineKeyWithInterpolate
    {
        public const int ATTR_SYNC_BLINKLIGHT = 0x10000;

        public bool isDistance;                 // 0x30
        public float startDistance;             // 0x34
        public bool isHeight;                   // 0x38
        public float height = 2f;               // 0x3C
        public float heightDensity = 1f;        // 0x40
        public Color color;                     // 0x44
        public FogMode fogMode = FogMode.Exponential; // 0x54
        public float expDensity = 0.0110770408f;// 0x58
        public float start;                     // 0x5C
        public float end = 300f;                // 0x60
        public bool useRadialDistance;          // 0x64
        public string BlinkLightName = string.Empty; // 0x68
        public int BlinkLightNameHash;          // 0x70
        public int BlinkLightContainerIndex;    // 0x74
        public float BlinkLightBrightnessPower = 1f; // 0x78
        public bool IsAdjustedBlinkLightColor = true; // 0x7C
    }

    [Serializable]
    public class LiveTimelineKeyGlobalFogDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyGlobalFogData>
    {
    }

    // Named group container (mirrors LiveTimelineGlobalLightData). Worksheet holds
    // List<LiveTimelineGlobalFogData> globalFogDataLists (1083: 1 group, 74 keys).
    [Serializable]
    public class LiveTimelineGlobalFogData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "GlobalFog";
        public LiveTimelineKeyGlobalFogDataList keys;
    }

    public struct GlobalFogUpdateInfo
    {
        public bool enabled;
        public FogMode fogMode;
        public Color color;
        public float start;
        public float end;
        public float expDensity;
        // Half-space HEIGHT + distance fog (decoded from GlobalFog DXBC program 3 — the game fogs by world-Y,
        // blanketing the low/horizon band and leaving the high sky unfogged). 1083 keys are height-only.
        public bool isHeight;
        public float height;
        public float heightDensity;
        public bool isDistance;
        public float startDistance;
    }

    public delegate void GlobalFogUpdateInfoDelegate(ref GlobalFogUpdateInfo info);
}
