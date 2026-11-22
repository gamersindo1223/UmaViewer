using UnityEngine;

namespace Gallop.Live
{
    // Matching October dump.cs TypeDefIndex28108. Stage owns registration/manual
    // timeline overrides; the self-driver keeps automatic facing on the active live camera.
    // Native facing0x4D5F290, initialization0x4D5F7B0, camera setter0x4D5F840.
    public class BillboardController : MonoBehaviour
    {
        // October dump.cs TypeDefIndex28107.
        public enum RotationType
        {
            Default = 0,      // face the camera projected onto the object's current up plane
            FixHorizon = 1,   // retain only the resulting yaw
            AlwaysCamera = 2, // LookAt(camera position), with world up; not camera rotation
        }

        [SerializeField] private Transform _targetCameraTransform; // 0x20
        [SerializeField] private RotationType _rotationType;       // 0x28
        [SerializeField] private bool _isInversedForward;          // 0x2C
        private Transform _transform;                             // 0x30 (runtime cache)
        private bool _isEnabled = true;                            // 0x38 (self-driver until explicit init)
        private bool _isInitialized;                               // 0x39

        public Transform TargetCameraTransform
        {
            get => _targetCameraTransform;
            set
            {
                _targetCameraTransform = value;
                _isEnabled = value != null; // October0x4D5F89D..0x4D5F8A2
            }
        }
        public bool IsInversedForward
        {
            get => _isInversedForward;
            set => _isInversedForward = value;
        }
        public RotationType rotationType
        {
            get => _rotationType;
            set => _rotationType = value;
        }
        public Transform CachedTransform => _transform;

        private void Awake()
        {
            if (_transform == null)
            {
                _transform = transform;
            }
            _isInitialized = true;
        }

        // Game-faithful explicit init (StageController calls this); also usable externally.
        public void Initialize(Transform targetCameraTransform)
        {
            _targetCameraTransform = targetCameraTransform;
            _transform = transform;
            _isEnabled = targetCameraTransform != null; // October0x4D5F824..0x4D5F82C
            _isInitialized = true;
        }

        private void LateUpdate()
        {
            if (!_isEnabled)
            {
                return;
            }
            // Prefer an explicitly-assigned target; otherwise track the active live camera.
            var cameraTransform = _targetCameraTransform;
            if (cameraTransform == null && Director.instance != null)
            {
                cameraTransform = Director.instance.MainCameraTransform;
            }
            if (cameraTransform == null)
            {
                return;
            }
            AlterLateUpdate(cameraTransform);
        }

        public void AlterLateUpdate(Transform cameraTransform)
        {
            if (!_isInitialized || !_isEnabled || !enabled || cameraTransform == null) return;
            if (_transform == null) _transform = transform;

            // October0x4D5F355..0x4D5F396: camera - object, optionally negated.
            // Default/FixHorizon project this onto the object's own up plane.
            Vector3 delta = cameraTransform.position - _transform.position;
            if (_isInversedForward) delta = -delta;
            if (delta.sqrMagnitude < 1f) return;
            if (_rotationType == RotationType.AlwaysCamera)
            {
                // 0x4D5F75F LookAt(Transform) uses world up, not the camera's roll.
                _transform.LookAt(cameraTransform);
                if (_isInversedForward) _transform.Rotate(0f, 180f, 0f, Space.Self); // 0x4D5F792
                return;
            }
            if (_rotationType != RotationType.Default && _rotationType != RotationType.FixHorizon) return;

            Vector3 up = _transform.up;
            Vector3 forward = delta - Vector3.Dot(up, delta) * up;
            if (forward.sqrMagnitude < 9.9999994e-11f) return;
            Quaternion target = Quaternion.LookRotation(forward, up);
            if (_rotationType == RotationType.FixHorizon)
                target = Quaternion.Euler(0f, target.eulerAngles.y, 0f);

            float dot = Mathf.Min(Mathf.Abs(Quaternion.Dot(target, _transform.rotation)), 1f);
            if (dot <= 0.99999899f && 2f * Mathf.Acos(dot) * Mathf.Rad2Deg > 0.1f)
                _transform.rotation = target;
        }
    }
}
