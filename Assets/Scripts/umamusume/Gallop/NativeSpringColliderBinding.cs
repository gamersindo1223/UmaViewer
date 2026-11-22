using System;
using UnityEngine;

namespace Gallop
{
    // Runtime-only bridge on collider holders; never a second simulation component.
    public sealed class NativeSpringColliderBinding : MonoBehaviour
    {
        [NonSerialized] public NativeSpringCollisionSource Source;
    }
}
