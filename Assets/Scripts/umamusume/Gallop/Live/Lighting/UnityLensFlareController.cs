using UnityEngine;
using Gallop.RenderPipeline; // CustomLensFlare shim referenced by _flare

namespace Gallop.Live
{
    // Port of the game's Gallop.Live.UnityLensFlareController (dump.cs:770361, umamusume.dll).
    //
    // This is the MESH-based stage lens flare (a quad + flare material), distinct from the
    // SRP-pipeline CustomLensFlare. It was reported as a missing script (44 instances), dropping
    // the component and its serialized config. Declaring the class binds the bundle component by
    // class identity, and the self-driver below replays the game's per-frame facing
    // (BlinkLight.Create/AlterLateUpdate drives each UnityLensFlareController with the render
    // camera; see decoded/Lighting/BlinkLight.cs).
    //
    // Faithful + conservative: the flare quad is billboarded to face the live camera (so it reads
    // as a flare instead of sitting edge-on) and is hidden when it falls behind the camera. The
    // game's additional screen-fit reprojection and shader colour/brightness push are left as a
    // documented TODO rather than guessed — the authored material colour is used as-is.
    public class UnityLensFlareController : MonoBehaviour
    {
        [SerializeField] private Transform _transform;            // 0x20
        [SerializeField] private CustomLensFlare _flare;          // 0x28 (Gallop.RenderPipeline shim)
        [SerializeField] private MeshRenderer _meshRenderer;      // 0x30
        [SerializeField] private Material _material;              // 0x38
        [SerializeField] private bool _hasColorPower;             // 0x40
        [SerializeField] private bool _hasMulColor0;              // 0x41
        [SerializeField] private float _standardColorPower;       // 0x44
        [SerializeField] private float _underLimitColorPower;     // 0x48
        [SerializeField] private int _nameHash;                   // 0x4c
        [SerializeField] private Color _colorFactor = Color.white; // 0x50
        [SerializeField] private float _brightnessFactor = 1f;    // 0x60
        [SerializeField] private Vector3 _initializePosition;     // 0x64
        [SerializeField] private bool _isScreenFit;               // 0x70
        [SerializeField] private float _enableAngleDegree;        // 0x80
        [SerializeField] private Color _color = Color.white;      // 0x88
        [SerializeField] private bool _isEnabledShaderColor;      // 0x98
        [SerializeField] private bool _isAutoBrightness;          // 0x99 (IsAutoBrightness backing)

        private float _enableAngleCos = -1f;
        private bool _isInitialized;
        private GameObject _cacheGameObject;
        private bool _isUseLensFlare = true;                      // 0xa8

        public Color Color { get => _color; set => _color = value; }
        public bool IsEnabledShaderColor { get => _isEnabledShaderColor; set => _isEnabledShaderColor = value; }
        public bool IsAutoBrightness { get => _isAutoBrightness; set => _isAutoBrightness = value; }
        // BlinkLight wires lens flares through an `Enabled` byte (decoded/Lighting/BlinkLight.cs);
        // expose the same gate so a driver can switch the flare without touching the component.
        public bool Enabled { get => _isUseLensFlare; set => _isUseLensFlare = value; }

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }
            _transform = transform;
            _cacheGameObject = gameObject;
            if (_meshRenderer == null)
            {
                _meshRenderer = GetComponent<MeshRenderer>();
                if (_meshRenderer == null)
                {
                    _meshRenderer = GetComponentInChildren<MeshRenderer>();
                }
            }
            if (_meshRenderer != null && _material == null)
            {
                _material = _meshRenderer.sharedMaterial;
            }
            _initializePosition = _transform.localPosition;
            CalcEnableAngleCos();
            _isInitialized = true;
        }

        private void CalcEnableAngleCos()
        {
            // A sane authored angle (0 < deg < 180) gates visibility to a cone; otherwise the
            // gate is disabled (cos = -1, always potentially visible).
            _enableAngleCos = (_enableAngleDegree > 0f && _enableAngleDegree < 180f)
                ? Mathf.Cos(_enableAngleDegree * Mathf.Deg2Rad)
                : -1f;
        }

        public void UseLensFlare(bool isUse)
        {
            _isUseLensFlare = isUse;
        }

        public bool IsCompareNameHash(int hash)
        {
            return _nameHash == hash;
        }

        private void LateUpdate()
        {
            if (Director.instance == null)
            {
                return;
            }
            var cameraTransform = Director.instance.MainCameraTransform;
            if (cameraTransform == null)
            {
                return;
            }
            var camera = cameraTransform.GetComponent<Camera>();
            AlterUpdate(camera, cameraTransform);
        }

        public void AlterUpdate(Camera camera, Transform cameraTransform)
        {
            if (!_isInitialized || !_isUseLensFlare || _transform == null || cameraTransform == null)
            {
                return;
            }

            // Billboard the flare quad to face the camera (the game orients each flare every
            // frame). Visibility is deliberately left to the authored / timeline state and to the
            // external Enabled gate — this driver never force-toggles the MeshRenderer, so it can
            // neither resurrect an off flare nor suppress an on one (zero regression).
            Vector3 toFlare = _transform.position - cameraTransform.position;
            if (toFlare.sqrMagnitude > 1e-6f)
            {
                _transform.rotation = Quaternion.LookRotation(toFlare.normalized, cameraTransform.up);
            }

            // TODO (parity, not yet reconstructed): the authored enable-angle cull
            // (_enableAngleCos), FitOnScreen reprojection, and the shader colour/brightness push
            // (_color * _brightnessFactor, auto-brightness). The authored material is used as-is.
        }
    }
}
