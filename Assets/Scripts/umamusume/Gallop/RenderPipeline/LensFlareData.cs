using System;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Port of the game's Gallop.RenderPipeline.LensFlareData (dump.cs:813110, umamusume.dll).
    //
    // The flare-atlas asset referenced by CustomLensFlare.Flare. It was reported as a missing
    // script (3 instances) on the ScriptableObject assets in the stage bundle. Declaring it in the
    // `umamusume` assembly with matching field names lets Unity bind the bundled ScriptableObject
    // so the flare data survives load (instead of being dropped). It is pure data — the actual
    // flare geometry is built by the game's custom SRP LensFlareManager, which UmaViewer's URP
    // pipeline does not run, so this shim only preserves the authored values.
    public class LensFlareData : ScriptableObject
    {
        // dump.cs Layout (atlas slicing scheme for the flare texture).
        public enum Layout
        {
            Large4Small = 0,
            Large2MedialSmall = 1,
            Texture = 2,
            Grid2x2 = 3,
            Grid3x3 = 4,
            Grid4x4 = 5,
        }

        // dump.cs LensFlareData.Element — one sprite in the flare chain.
        [Serializable]
        public struct Element
        {
            public int ImageIndex;     // 0x10
            public float Position;     // 0x14
            public float Size;         // 0x18
            public Color Color;        // 0x1c
            public bool UseLightColor; // 0x2c
            public bool Rotate;        // 0x2d
            public bool Zoom;          // 0x2e
            public bool Fade;          // 0x2f
        }

        public Layout TextureLayout;   // 0x18
        public Texture2D Texture;      // 0x20
        public Element[] ElementArray; // 0x28
        public bool UseFog;            // 0x30
    }
}
