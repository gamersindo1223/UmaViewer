using UnityEngine;

namespace Gallop.Live
{
    // Component lifetime is separate from the immutable resource plan. Explicit disposal and
    // Container/GameObject destruction are both idempotent and restore all still-owned slots.
    // Only the resource-lifetime shim participates in EditMode destruction; the character's
    // animation/physics callbacks remain PlayMode-only. Explicit Dispose remains authoritative
    // for never-active roots, for which Unity does not promise an OnDestroy callback.
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class LiveNativeModelLifetime : MonoBehaviour
    {
        LiveLoadedModelParts parts;
        public LiveLoadedModelParts Parts => parts;
        public void Bind(LiveLoadedModelParts value)
        {
            if (parts != null && !ReferenceEquals(parts, value))
                throw new System.InvalidOperationException("Native model lifetime already owns another model.");
            parts = value;
        }
        void OnDestroy()
        {
            var owned = parts; parts = null;
            owned?.DisposeFromRootDestruction();
        }
    }
}
