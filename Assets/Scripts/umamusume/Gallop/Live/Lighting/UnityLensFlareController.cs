using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live
{
    // October UnityLensFlareController: Initialize0x4E0E400, UpdateInfo0x4E0E7A0,
    // AlterUpdate0x4E0DAD0. Publishes the native CustomLensFlare parameters consumed by
    // LensFlareManager. Session-owned publication runs after material drivers for EACH camera.
    public class UnityLensFlareController : MonoBehaviour
    {
        public const float STANDDARD_COLOR_POWER_DEFAULT = 3f;
        public const float UNDER_LIMIT_COLOR_POWER_DEFAULT = 0f;
        private const float PowerCorrection = 2f;
        private const float VisibleColorThreshold = 0.000001f;
        private const float ScreenFitOffset = 0.01f;

        private static readonly int ColorPowerId = Shader.PropertyToID("_ColorPower");
        private static readonly int MulColor0Id = Shader.PropertyToID("_MulColor0");

        [SerializeField] private Transform _transform;              // 0x20
        [SerializeField] private CustomLensFlare _flare;             // 0x28
        [SerializeField] private MeshRenderer _meshRenderer;         // 0x30
        [SerializeField] private Material _material;                 // 0x38
        [SerializeField] private bool _hasColorPower;                // 0x40
        [SerializeField] private bool _hasMulColor0;                  // 0x41
        [SerializeField] private float _standardColorPower = STANDDARD_COLOR_POWER_DEFAULT;
        [SerializeField] private float _underLimitColorPower;        // 0x48
        [SerializeField] private int _nameHash = 0;                  // 0x4c: initial zero until serialized/registered
        [SerializeField] private Color _colorFactor = Color.white;  // 0x50
        [SerializeField] private float _brightnessFactor = 1f;       // 0x60
        [SerializeField] private Vector3 _initializePosition;        // 0x64
        [SerializeField] private bool _isScreenFit;                  // 0x70
        [SerializeField] private float _enableAngleDegree = 0f;      // 0x80: native ctor leaves zero; serialized override
        [SerializeField] private Color _color = Color.white;        // 0x88
        [SerializeField] private bool _isEnabledShaderColor = true;  // 0x98
        [SerializeField] private bool _isAutoBrightness = true;      // 0x99

        private readonly Plane[] _frustumPlaneArray = new Plane[6]; // ctor0x4E0E8D0
        private float _enableAngleCos;
        private bool _isInitialized;
        private Material _hasPropertyMaterial; // last slot the shader lookups were resolved for
        private GameObject _cacheGameObject;
        private bool _isUseLensFlare = true;
        public bool SessionOwned { get; set; }
        public int NameHash => _nameHash;
        public bool IsInitialized => _isInitialized;
        public CustomLensFlare Flare => _flare;

        public Color Color { get => _color; set => _color = value; }
        public bool IsEnabledShaderColor { get => _isEnabledShaderColor; set => _isEnabledShaderColor = value; }
        public bool IsAutoBrightness { get => _isAutoBrightness; set => _isAutoBrightness = value; }
        public bool Enabled { get => _isUseLensFlare; set => _isUseLensFlare = value; }

        internal struct SessionState
        {
            public bool Initialized, SessionOwned, Use, ScreenFit, ShaderColor, AutoBrightness;
            public float Standard, Under, Brightness;
            public int NameHash;
            public Color Color, ColorFactor;
            public Vector3 InitializePosition;
        }
        internal SessionState CaptureSessionState() => new SessionState
        {
            Initialized = _isInitialized, SessionOwned = SessionOwned, Use = _isUseLensFlare,
            ScreenFit = _isScreenFit, ShaderColor = _isEnabledShaderColor, AutoBrightness = _isAutoBrightness,
            Standard = _standardColorPower, Under = _underLimitColorPower, Brightness = _brightnessFactor,
            NameHash = _nameHash, Color = _color, ColorFactor = _colorFactor, InitializePosition = _initializePosition
        };
        internal void RestoreSessionState(SessionState state)
        {
            _standardColorPower = state.Standard; _underLimitColorPower = state.Under;
            _brightnessFactor = state.Brightness; _nameHash = state.NameHash;
            _color = state.Color; _colorFactor = state.ColorFactor; _initializePosition = state.InitializePosition;
            _isScreenFit = state.ScreenFit; _isEnabledShaderColor = state.ShaderColor;
            _isAutoBrightness = state.AutoBrightness; _isUseLensFlare = state.Use;
            _isInitialized = state.Initialized; SessionOwned = state.SessionOwned;
            if (_isInitialized) { _cacheGameObject = gameObject; _transform = transform; RefreshMaterial(); }
            else _material = null;
        }

        private void Awake()
        {
            // Port scheduling: explicit initialization may precede activation.
            if (!_isInitialized) Initialize();
        }

        public void Initialize(string nameSuffixToken = "")
        {
            Initialize(STANDDARD_COLOR_POWER_DEFAULT, UNDER_LIMIT_COLOR_POWER_DEFAULT, nameSuffixToken);
        }

        public void Initialize(float standard, float under, string nameSuffixToken = "")
        {
            _isInitialized = false;
            _initializePosition = transform.localPosition;
            _standardColorPower = standard;
            _underLimitColorPower = under;
            _cacheGameObject = gameObject;
            if (!TryGetComponent(out _flare))
            {
                enabled = false;
                return;
            }
            _transform = transform;
            // 0x4E0E54F formats object name+suffix then FNVHash.Generate0x4E129A0.
            _nameHash = LiveBgColor2Evaluator.NameHash(name + (nameSuffixToken ?? string.Empty));
            _meshRenderer = GetComponent<MeshRenderer>();
            RefreshMaterial();
            CalcEnableAngleCos();
            _isInitialized = true;
        }

        private void RefreshMaterial()
        {
            // Port ownership bridge: BlinkLightController owns runtime materials
            // and can replace the first slot after Awake. We only READ that slot;
            // making another clone here would disconnect the blink color driver.
            _material = _meshRenderer != null ? _meshRenderer.sharedMaterial : null;
            // AlterUpdate runs for every flare every frame. The slot only changes when the blink
            // driver swaps it, so re-run the shader lookups only on an actual material change.
            if (ReferenceEquals(_material, _hasPropertyMaterial)) return;
            _hasPropertyMaterial = _material;
            _hasColorPower = _material != null && _material.HasProperty(ColorPowerId);
            _hasMulColor0 = _material != null && _material.HasProperty(MulColor0Id);
        }

        private void CalcEnableAngleCos()
        {
            // October0x4E0DEE0: cos(clamp01(degrees/180)*PI), including endpoints.
            _enableAngleCos = Mathf.Cos(Mathf.Clamp01(_enableAngleDegree / 180f) * Mathf.PI);
        }

        public void UseLensFlare(bool isUse) => _isUseLensFlare = isUse;
        public bool IsCompareNameHash(int hash) => _nameHash == hash;

        public void UpdateInfo(ref LensFlareUpdateInfo info)
        {
            if (!_isInitialized) return;
            // October0x4E0E7A0: enableParameter=false HOLDS all parameter fields;
            // the auto-brightness flag and GameObject activation always update.
            if (info.enableParameter)
            {
                _transform.localPosition = info.IsOverridePosition
                    ? info.offset : _initializePosition + info.offset;
                _flare.FadeSpeed = info.fadeSpeed;
                _colorFactor = info.color;
                _brightnessFactor = info.brightness;
                _isScreenFit = info.IsScreenFit;
            }
            _isAutoBrightness = info.IsAutoBrightness;
            if (_cacheGameObject.activeSelf != info.enable) _cacheGameObject.SetActive(info.enable);
        }

        private void LateUpdate()
        {
            if (SessionOwned || Director.instance == null) return;
            var cameraTransform = Director.instance.MainCameraTransform;
            AlterUpdate(cameraTransform != null ? cameraTransform.GetComponent<Camera>() : null, cameraTransform);
        }

        public void AlterUpdate(Camera camera, Transform cameraTransform)
        {
            if (!_isInitialized) return;
            RefreshMaterial();
            Color outputColor = _colorFactor;
            if (_material != null)
            {
                // October0x4E0DBA0/0x4E0DBF6: ShaderManager IDs151/148.
                float power = _hasColorPower ? _material.GetFloat(ColorPowerId) : 1f;
                if (_isEnabledShaderColor && _hasMulColor0) _color = _material.GetColor(MulColor0Id);
                outputColor = (_color * _colorFactor) * (power * PowerCorrection);
            }
            _flare.Color = outputColor;

            bool wantEnabled = false;
            if ((outputColor.r > VisibleColorThreshold || outputColor.g > VisibleColorThreshold
                || outputColor.b > VisibleColorThreshold) && _isUseLensFlare)
            {
                // Native missing-camera path enables a nonblack, allowed flare but
                // HOLDS its last Brightness. Black/UseLensFlare(false) also hold it.
                wantEnabled = true;
                if (cameraTransform != null)
                {
                    float brightness = _brightnessFactor;
                    if (_isAutoBrightness)
                    {
                        // Transform.forward0x5D64A40; flare Transform.up0x5D651A0.
                        float rawFacing = -Vector3.Dot(cameraTransform.forward, _transform.up);
                        float facing = Mathf.Clamp01(rawFacing);
                        if (_standardColorPower > brightness && _standardColorPower > _underLimitColorPower)
                        {
                            float range = Mathf.Max(brightness - _underLimitColorPower, 0f)
                                / (_standardColorPower - _underLimitColorPower);
                            brightness = _standardColorPower * Mathf.Clamp01(range);
                        }
                        brightness *= facing;
                        // 0x4E0DE9F compares cosine with RAW negative dot, not clamp01.
                        if (_enableAngleDegree > 0f && brightness > 0f && _enableAngleCos > rawFacing)
                            brightness = 0f;
                    }
                    else if (_isScreenFit)
                    {
                        FitOnScreen(camera);
                    }
                    _flare.Brightness = brightness;
                    wantEnabled = _flare.Brightness > 0f;
                }
            }
            if (_flare.enabled != wantEnabled) _flare.enabled = wantEnabled;
        }

        public void Release()
        {
            // Native0x4E0E740 releases its material reference. The port only borrows the
            // Blink/shared slot, so never destroy it or restore over another material owner.
            _material = null; _isInitialized = false; SessionOwned = false;
        }

        private void FitOnScreen(Camera camera)
        {
            if (camera == null) return;
            // October0x4E0DF40 uses LOCAL position against the camera planes.
            // Plane4 (near) gates the operation; side planes0..3 each sample the
            // ORIGINAL position, and their corrections are accumulated. Far is unused.
            Vector3 position = _transform.localPosition;
            GeometryUtility.CalculateFrustumPlanes(camera, _frustumPlaneArray);
            if (_frustumPlaneArray[4].GetDistanceToPoint(position) < 0f) return;
            Vector3 correction = Vector3.zero;
            for (int i = 0; i < 4; i++)
            {
                Plane plane = _frustumPlaneArray[i];
                float distance = plane.GetDistanceToPoint(position);
                if (distance < 0f) correction -= plane.normal * (distance - ScreenFitOffset);
            }
            _transform.localPosition = position + correction;
        }
    }
}
