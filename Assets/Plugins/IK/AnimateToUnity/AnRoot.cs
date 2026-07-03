// AnimateToUnity (An2U) AnRoot — the MonoBehaviour a flash prefab (pf_fl_*) carries. Faithful port of the
// SERIALIZED surface (dump_windows.cs TypeDefIndex 42756 + base AnMonoBehaviour 42667). Per the decode, the only
// persisted fields are the base visibility flags + _parameter (AnRootParameter asset) [+ _meshParameterGroup];
// every other AnRoot field is runtime state rebuilt in _Initialize/_BootManager/_CreateHierarchy.
//
// SCOPE: this is the DATA-BINDING layer of the An2U port. The runtime build/render engine (_CreateHierarchy ->
// AnPlane mesh construction, AnText TextMesh, the 27-mode AnShaderTypes material system, AnMotion keyframe
// interpolation) is documented as a recipe in scratchpad/an2u_port_guide.md and is intentionally NOT run here:
// Awake is a no-op so instantiating a flash prefab deserializes _parameter without executing unported code.
using UnityEngine;

namespace AnimateToUnity
{
    public class AnMonoBehaviour : MonoBehaviour
    {
        public bool _visible;
        public bool _visibleInHierarchy;
    }

    public class AnRoot : AnMonoBehaviour
    {
        public AnRootParameter _parameter;          // the bound authored data (motion groups -> plane/text params)
        public AnMeshParameterGroup _meshParameterGroup;

        // True once the (future) runtime engine has built the mesh/text hierarchy from _parameter.
        [System.NonSerialized] public bool _engineInitialized;

        void Awake()
        {
            // No-op: the An2U runtime build engine is not ported (see an2u_port_guide.md). Leaving this empty keeps
            // _parameter deserialized + inspectable, and prevents NREs from the unported build path on instantiate.
            _engineInitialized = false;
        }
    }
}
