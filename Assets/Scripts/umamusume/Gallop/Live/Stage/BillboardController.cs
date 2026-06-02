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
            Default = 0,      // face the camera position (full free rotation)
            FixHorizon = 1,   // yaw only — stay upright, turn around world-up to face the camera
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
            if (_transform == null)
            {
                _transform = transform;
            }

            switch (_rotationType)
            {
                case RotationType.AlwaysCamera:
                    // Screen-aligned: copy the camera's full orientation (incl. roll).
                    _transform.rotation = cameraTransform.rotation;
                    break;

                case RotationType.FixHorizon:
                {
                    // Yaw only: turn around world-up to face the camera, stay upright.
                    Vector3 dir = _transform.position - cameraTransform.position;
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 1e-6f)
                    {
                        _transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
                    }
                    break;
                }

                default: // RotationType.Default
                {
                    // Face the camera position with the camera's up as reference.
                    Vector3 dir = _transform.position - cameraTransform.position;
                    if (dir.sqrMagnitude > 1e-6f)
                    {
                        _transform.rotation = Quaternion.LookRotation(dir.normalized, cameraTransform.up);
                    }
                    break;
                }
            }
        }
    }
}
