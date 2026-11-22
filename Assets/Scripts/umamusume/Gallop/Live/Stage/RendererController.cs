using UnityEngine;

namespace Gallop.Live
{
    // Port of the game's Gallop.Live.RendererController (dump.cs:769192, umamusume.dll).
    //
    // Baked onto ~379 stage renderers in the live env prefab. It re-applies the renderer's
    // authored lightmap binding + sorting order after the prefab is instantiated at runtime
    // (Unity clears lightmapIndex on instantiated renderers, so the game restores it here).
    //
    // Previously this showed as "The referenced script (Gallop.Live.RendererController) on this
    // Behaviour is missing!" — the component was DROPPED on load and its serialized
    // lightmap/sorting data lost. Declaring the class in the `umamusume` assembly with matching
    // namespace + class name + field names makes Unity bind the bundle component by class
    // identity (the Props.cs / AssetHolder precedent) and run its Start() automatically.
    //
    // Faithful where safe: sortingOrder is always applied (fixes transparent-object draw order);
    // the lightmap fields are applied ONLY when a matching baked lightmap actually exists in the
    // scene — UmaViewer doesn't load the stage's baked lightmaps, so pointing a renderer at a
    // non-existent lightmap index would render it black. The guard keeps it 1:1 when lightmaps
    // are present and inert when they aren't.
    public class RendererController : MonoBehaviour
    {
        [SerializeField] private int _lightmapIndex = 0;                    // 0x20
        [SerializeField] private Vector4 _lightmapScaleOffset = default;          // 0x24
        [SerializeField] private Vector4 _realtimeLightmapScaleOffset = default;  // 0x34
        [SerializeField] private int _sortingOrder = 0;                     // 0x44

        private void Start()
        {
            var renderer = GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }
            UpdateRenderer(renderer);
        }

        private void UpdateRenderer(Renderer renderer)
        {
            // Sorting order: always safe and meaningful (stage transparency draw order).
            renderer.sortingOrder = _sortingOrder;

            // Lightmap binding: only restore it when a baked lightmap at this index is actually
            // loaded, otherwise the renderer would sample a missing lightmap and go black.
            if (_lightmapIndex >= 0 && _lightmapIndex < LightmapSettings.lightmaps.Length)
            {
                renderer.lightmapIndex = _lightmapIndex;
                renderer.lightmapScaleOffset = _lightmapScaleOffset;
                renderer.realtimeLightmapScaleOffset = _realtimeLightmapScaleOffset;
            }
        }
    }
}
