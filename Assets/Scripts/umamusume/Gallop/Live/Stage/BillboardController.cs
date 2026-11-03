using UnityEngine;

namespace Gallop.Live
{
    // Port of the game's Gallop.Live.BillboardController (dump.cs:764241, umamusume.dll).
    //
    // Baked onto ~155 stage objects (glow sprites, spotlight cones, flare cards). It orients the
    // transform toward the live camera every late-update. Previously dropped as a missing script,
    // so those cards sat at their authored (often edge-on) rotation. Declaring the class binds the
    // bundle component by class identity (Props.cs precedent) and the self-driver below replays
    // the game's per-frame facing.
    //
    // The game drives this via StageController/Director calling Initialize(cameraTransform) then
    // AlterLateUpdate() each frame. UmaViewer has no such registration, so the component
    // self-drives from Director.instance.MainCameraTransform (the active live camera) — no extra
    // wiring needed, and it no-ops cleanly when no live is running.
    public class BillboardController : MonoBehaviour
    {
        // dump.cs RotationType (764226): how the card is allowed to rotate toward the camera.
        public enum RotationType
        {
            Default = 0,      // face the camera projected onto the object's current up plane
            FixHorizon = 1,   // retain only the resulting yaw
            AlwaysCamera = 2, // match the camera's orientation (screen-aligned)
        }

        [SerializeField] private Transform _targetCameraTransform; // 0x20 (runtime; bound if baked)
        [SerializeField] private RotationType _rotationType;       // 0x28 (serialized config)
        [SerializeField] private Transform _transform;             // 0x30 (self cache)
        [SerializeField] private bool _isEnabled = true;           // 0x38
        private bool _isInitialized;                               // 0x39

        public Transform TargetCameraTransform
        {
            get => _targetCameraTransform;
            set => _targetCameraTransform = value;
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
            if (_transform == null)
            {
                _transform = transform;
            }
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

            // Old Windows BillboardController.AlterLateUpdate, RVA 0x4979DC0:
            // camera - object, projected onto the object's own up plane (not camera.up).
            // Reversing this vector hides the front of the single-sided lantern cards.
            Vector3 delta = cameraTransform.position - _transform.position;
            if (delta.sqrMagnitude < 1f) return;
            if (_rotationType == RotationType.AlwaysCamera)
            {
                _transform.rotation = cameraTransform.rotation;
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
