using System;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// October Gallop.Live.StageFovShift, TDI28270. The live reflection session supplies
    /// the exact main camera; the component never discovers Camera.main or Director.
    /// </summary>
    [AddComponentMenu("")]
    public sealed class StageFovShift : MonoBehaviour
    {
        // Serialized names/types: dump.cs1093893..1093901. Constructor0x4E092F0
        // writes only35f to+0x20; the other serialized fields retain zero initialization.
        [SerializeField] private float _baseFov = 35f;
        [SerializeField] private float _shiftPower;
        [SerializeField] private bool _isShiftY;

        public float BaseFov { get => _baseFov; set => _baseFov = value; }
        public float ShiftPower { get => _shiftPower; set => _shiftPower = value; }
        public bool IsShiftY { get => _isShiftY; set => _isShiftY = value; }

        /// <summary>
        /// AlterLateUpdate0x4E090E0: ratio below one HOLDS the previous world position.
        /// Otherwise the camera's XZ translation is added, never its Y translation.
        /// </summary>
        public void AlterLateUpdate(Camera source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (TryCalculatePosition(_baseFov, _shiftPower, _isShiftY, source.fieldOfView,
                source.transform.position, source.transform.forward, out var position))
                transform.position = position;
        }

        public static bool TryCalculatePosition(float baseFov, float shiftPower, bool shiftY,
            float fieldOfView, Vector3 cameraPosition, Vector3 cameraForward, out Vector3 position)
        {
            if (!Finite(baseFov) || !Finite(shiftPower) || !Finite(fieldOfView) || fieldOfView <= 0)
                throw new ArgumentOutOfRangeException(nameof(fieldOfView), "Native FOV inputs must be finite with a positive camera FOV.");
            float ratio = baseFov / fieldOfView;
            position = default;
            if (ratio < 1f) return false;
            ratio -= 1f;
            // Preserve native arithmetic order, including the unnormalized horizontal
            // direction when IsShiftY=false. This is not a camera-distance approximation.
            position = new Vector3((cameraForward.x * ratio) * shiftPower,
                ((shiftY ? cameraForward.y : 0f) * ratio) * shiftPower,
                (cameraForward.z * ratio) * shiftPower);
            position.x += cameraPosition.x;
            position.z += cameraPosition.z;
            return true;
        }

        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
