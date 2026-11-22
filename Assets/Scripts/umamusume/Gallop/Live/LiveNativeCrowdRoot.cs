using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Non-autonomous ownership marker on an exact native CyalumeController3D subtree.</summary>
    [DisallowMultipleComponent]
    public sealed class LiveNativeCrowdRoot : MonoBehaviour
    {
        internal object Owner;
        // Deliberately no Awake/Update/OnDestroy renderer work. The scene session owns all leases.
    }
}
