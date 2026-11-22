using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-key timeline EFFECT data (dump.cs:774702, LiveTimelineKeyEffectData :
    // LiveTimelineKeyWithInterpolate). Drives spawning/animating an effect prefab (e.g. the
    // fireworks eff_live_firework_gray_02 / _kiku_02) at a stage spot. Field set + names match
    // the game's serialized layout so the .cutt worksheet deserializes into it (Unity name-based
    // typetree mapping, same approach as LiveTimelineBlinkLightData). ColorProperty /
    // occurrenceSpot are left as int (their enums aren't ported) — values still deserialize.
    // The Play/Clear/Loop state lives in the inherited `attribute` bitfield (see the FLAG_* consts
    // in dump.cs); the bit positions are resolved in the effect dispatch, not here.
    [Serializable]
    public class LiveTimelineKeyEffectData : LiveTimelineKeyWithInterpolate
    {
        public Color color;                       // 0x2c
        public float colorPower;                  // 0x3c
        public int ColorProperty;                 // 0x40 (ShaderColorProperty enum, kept as int)
        public LiveCharaPosition owner;           // 0x44 (18 = World)
        public int occurrenceSpot;                // 0x48 (EffectOccurrenceSpot enum, kept as int)
        public string ParentStageObjectName;      // 0x50
        public bool IsAttachProps;                // 0x58
        public int PropsIndex;                    // 0x5c
        public Vector3 offset;                    // 0x60
        public Vector3 offsetAngle;               // 0x6c
        public Vector3 offsetScale;               // 0x78
        public ParticleParam[] ParticleParamArray; // 0x88
        public string BlinkLightName;             // 0x90
        public int BlinkLightNameHash;            // 0x98
        public int BlinkLightContainerIndex;      // 0x9c
        public float BlinkLightBrightnessPower;   // 0xa0
        public bool IsAdjustedBlinkLightColor;    // 0xa4
        public bool IsSyncBlinkLight;             // 0xa5
        public bool IsLinkOwnerPositionX;
        public bool IsLinkOwnerPositionY;
        public bool IsLinkOwnerPositionZ;
        public bool IsLinkOwnerRotate;
    }

    // October dump.cs TDI28384, fields+0x10..0x60. Keep every authored override,
    // including flags that distinguish one named particle from all particle systems.
    [Serializable]
    public class ParticleParam
    {
        public enum SimulationSpace { Local = 0, World = 1 }
        public string ObjectName;
        public int ObjectNameHash;
        public bool IsEnabled;
        public float MainDuration;
        public bool MainLooping;
        public bool IsUpdateMainSimulationSpace;
        public bool IsSetAllMainSimulationSpace;
        public SimulationSpace MainSimulationSpace;
        public Color MainStartColorMin;
        public Color MainStartColorMax;
        public float EmissionRateOverTimeMultiplier;
        public Vector3 ShapeScale;
        public bool IsUpdateRandomSeed;
        public bool IsSetAllRandomSeed;
        public int RandomSeed;
    }

    [Serializable]
    public class LiveTimelineKeyEffectDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyEffectData>
    {
    }

    // Effect group: `name` (inherited from ILiveTimelineGroupDataWithName) is the effect PREFAB
    // name (e.g. "eff_live_firework_gray_02"); `keys` are its spawn/animate keyframes.
    [Serializable]
    public class LiveTimelineEffectData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "Effect";
        public LiveTimelineKeyEffectDataList keys;
        public bool _applyVariation;
        public int _variationId;
        public string _folder;
    }
}
