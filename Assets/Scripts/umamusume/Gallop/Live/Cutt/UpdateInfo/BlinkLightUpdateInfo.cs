using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Per-frame blink-light state pushed from the LiveTimeline to a BlinkLightController.
    // Faithful to struct BlinkLightUpdateInfo (dump.cs:966184, v31) — see
    // LIGHTING_PORT_BODIES.md §A1. The colour/power arrays are per-light (indexed by the
    // light container index); the scalar fields drive the pulse envelope.
    public struct BlinkLightUpdateInfo
    {
        public float progressTime;            // seconds elapsed within the active key
        public int keyIndex;
        public LightBlendMode LightBlendMode;
        public Color[] color0Array;
        public Color[] color1Array;
        public float[] powerArray;
        public bool[] isReverseHueArray;
        public BlinkLightPattern pattern;
        public BlinkLightColorType colorType;
        public float powerMin;
        public float powerMax;
        public int loopCount;
        public float waitTime;
        public float turnOnTime;
        public float turnOffTime;
        public float keepTime;
        public float intervalTime;
        public bool UseWashLightBlendMode;
    }

    // Mirrors the GlobalLightUpdateInfoDelegate pattern; the second arg is the blink
    // group's name hash (Animator.StringToHash(group.name)) so StageController can route
    // it to the matching BlinkLightController in _blinkLightControllerDictionary.
    public delegate void BlinkLightUpdateInfoDelegate(ref BlinkLightUpdateInfo updateInfo, int nameHash);
}
