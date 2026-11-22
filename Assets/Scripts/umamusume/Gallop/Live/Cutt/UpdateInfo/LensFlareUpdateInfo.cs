using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October artifacts/dump.cs TypeDefIndex28534. Only the controller input
    // contract is restored here; timeline evaluation/stage routing remain separate.
    public struct LensFlareUpdateInfo
    {
        public int TimelineNameHash;       // 0x00
        public Vector3 offset;             // 0x04
        public Color color;                // 0x10
        public float brightness;           // 0x20
        public float fadeSpeed;            // 0x24
        public bool enable;                // 0x28
        public bool enableParameter;       // 0x29
        public bool IsAutoBrightness;      // 0x2a
        public bool IsOverridePosition;    // 0x2b
        public bool IsScreenFit;           // 0x2c
    }
}
