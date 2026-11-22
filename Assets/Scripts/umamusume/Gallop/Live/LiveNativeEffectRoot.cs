using UnityEngine;

namespace Gallop.Live
{
    // Session marker, not a native serialized script. Attached before activation so
    // model/stage discovery cannot adopt native FX materials or simulation clocks.
    [DisallowMultipleComponent]
    public sealed class LiveNativeEffectRoot : MonoBehaviour
    {
        public LiveNativeEffectSession Session { get; internal set; }
        public int GroupOrdinal { get; internal set; }
        public LiveResourceLocation Source { get; internal set; }
    }
}
