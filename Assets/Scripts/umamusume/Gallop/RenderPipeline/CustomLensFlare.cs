using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Port of the game's Gallop.RenderPipeline.CustomLensFlare (dump.cs:812402, umamusume.dll).
    //
    // The SRP-pipeline lens flare (44 instances) — reported as a missing script. Declaring the
    // class in the `umamusume` assembly binds the bundle component by class identity so the
    // serialized flare config is preserved and the warning is gone.
    //
    // DELIBERATELY INERT — bind-only, no behaviour. In the game CustomLensFlare.Awake() registers
    // with a custom-render-pipeline LensFlareManager (dump.cs:813933) that pools flare meshes and
    // renders them inside a ScriptableRenderPass. UmaViewer renders with URP and has no such
    // manager, so reproducing Awake()/AddToManager() would only throw. The mesh-based flares are
    // instead handled by UnityLensFlareController (Gallop.Live); this class just carries the data.
    // Do NOT add Awake/Start/Update here.
    public class CustomLensFlare : MonoBehaviour
    {
        public LensFlareData Flare;       // 0x20
        public float Brightness;          // 0x28
        public float FadeSpeed;           // 0x2c
        public Color Color = Color.white; // 0x30
        public LayerMask IgnoreLayers;    // 0x40
        public bool IsDirectional;        // 0x44
    }
}
