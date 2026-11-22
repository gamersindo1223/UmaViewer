using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    public class DrivenKeyComponent
    {
        public enum InterpolateType
        {
            Linear = 0,
            EaseIn = 1,
            EaseOut = 2,
            EaseInOut = 3,
            // Native dump TypeDefIndex 25424; GetInterpolateRate 0x49C01F0
            // handles this through its linear default, not an AnimationCurve.
            Curve = 4
        }
    }
}
