using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Gallop
{
    /// <summary>
    /// October TypeDef 581 (artifacts/dump.cs:15969). Rendering is performed only by the
    /// explicitly camera-bound MirrorReflectionRenderFeature, never Camera.Render/Camera.main.
    /// </summary>
    public sealed class MirrorReflection : MonoBehaviour
    {
        public enum Direction { Up = 0, Forward = 1, Right = 2 }
        // October .cctor 0x3DE1CB0, float4 at RVA 0x63BDC50.
        public static readonly Vector4 DEFAULT_DIST_POWER_VALUE = new Vector4(1, 1, 0, 0);
        public static readonly Vector4 DEFAULT_DIST_MAP_TILE_OFFSET_VALUE = new Vector4(1, 1, 0, 0);
        public const float TEXTURE_SCALE_BASE_RATE = 1000;
        public const float MIRROR_TEXTURE_SIZE_RATE_MIN = 0.01f;

        // Serialized spelling/layout from October dump.cs:15983-16022; defaults 0x3DE1D00.
        [SerializeField] private LayerMask _renderLayers = -1;
        [SerializeField] private int _mirrorTextureSize = 256;
        [SerializeField] private float _mirrorCliipPlaneOffset = 0.07f;
        [SerializeField] private Camera _baseCamera;
        [SerializeField] private float _mirrorReflectionRate = 1;
        [SerializeField] private Vector4 _mirrorDistortionTileOffset = DEFAULT_DIST_MAP_TILE_OFFSET_VALUE;
        [SerializeField] private Vector4 _mirrorDistortionPower = DEFAULT_DIST_POWER_VALUE;
        [SerializeField] private Direction _direction;
        [SerializeField] private Color _mirrorReflectionColor = Color.white;
        [SerializeField] private Color _backgroundColor = Color.clear;
        [SerializeField] private bool _useBackgroundColor = false;
        [SerializeField] private bool _useMirrorTextureScale = false;
        [SerializeField, HideInInspector] private float _mirrorTextureScaleForBaseCamera = 1;

        private Camera _mirrorCamera;
        private RenderTexture _mirrorTexture, _depthTexture;
        private Renderer _receiver;
        private Material[] _originalMaterials, _materials;
        private Vector4 _initMirrorDistortionPower = DEFAULT_DIST_POWER_VALUE;
        private Vector4 _initMirrorDistortionTileOffset = DEFAULT_DIST_MAP_TILE_OFFSET_VALUE;
        private int _finalRenderLayers, _objectLayer;
        private bool _isInitialized, _isUseBaseCameraTextureSize, _layerChanged;
        private int _mirrorIndex = -1;
        // CreateMirrorCamera 0x3DDEF30: Simple, blur enabled, downsample 0, MSAA disabled.
        private bool _simpleMirror = true, _enableBlur = true, _enableMsaa;
        private int _blurDownSample;
        private Action<MirrorReflection> _preDraw, _postDraw;
        private static readonly int ReflectionTexId = Shader.PropertyToID("_ReflectionTex");
        private static readonly int ReflectionRateId = Shader.PropertyToID("_ReflectionRate");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int DistMapId = Shader.PropertyToID("_DistMap_ST");
        private static readonly int DistPowerId = Shader.PropertyToID("_DistPower");

        public float MirrorClipPlaneOffset { get => _mirrorCliipPlaneOffset; set => _mirrorCliipPlaneOffset = value; }
        public Camera BaseCamera => _baseCamera;
        public float MirrorReflectionRate { get => _mirrorReflectionRate; set => _mirrorReflectionRate = value; }
        public Vector4 MirrorDistortionTileOffset { get => _mirrorDistortionTileOffset; set => _mirrorDistortionTileOffset = value; }
        public Vector4 MirrorDistortionPower { get => _mirrorDistortionPower; set => _mirrorDistortionPower = value; }
        public Direction Dir { get => _direction; set => _direction = value; }
        public Color MirrorReflectionColor { get => _mirrorReflectionColor; set => _mirrorReflectionColor = value; }
        public Camera MirrorCamera => _mirrorCamera;
        public bool IsInitialized => _isInitialized;
        public bool IsUseBaseCameraTextureSize => _isUseBaseCameraTextureSize;
        public Func<float> GetBaseCameraFovFactor { get; private set; }
        public RenderTexture ReflectionTexture => _mirrorTexture;
        public int CullingMask => _finalRenderLayers;
        public int MirrorIndex => _mirrorIndex;
        public bool IsSimpleMirror => _simpleMirror;
        public bool IsEnableBlur => _enableBlur;
        public bool IsEnableMsaa => _enableMsaa;
        public int BlurDownSample => _blurDownSample;
        public string LastError { get; private set; }
        public bool LastRenderHadCasters { get; private set; }
        public string LastRenderDiagnostic { get; private set; }
        public int RenderCount { get; private set; }
        internal RenderTexture DepthTexture => _depthTexture;
        internal Color ClearColor => _useBackgroundColor ? _backgroundColor : _baseCamera.backgroundColor;

        public void Initialize(Camera baseCamera, int mirrorIndex = -1, bool isUseBaseCameraTextureSize = false)
        {
            if (baseCamera == null) throw new ArgumentNullException(nameof(baseCamera), "Mirror source camera must be explicit.");
            if (_isInitialized)
            {
                if (_baseCamera != baseCamera || _mirrorIndex != mirrorIndex || _isUseBaseCameraTextureSize != isUseBaseCameraTextureSize)
                    throw new InvalidOperationException("Release this mirror before initializing it for a different owner.");
                return;
            }
            _receiver = GetComponent<Renderer>();
            if (_receiver == null || _receiver.sharedMaterial == null)
                throw new InvalidOperationException("MirrorReflection requires its receiving Renderer/material on the same GameObject.");
            _baseCamera = baseCamera;
            _mirrorIndex = mirrorIndex;
            _isUseBaseCameraTextureSize = isUseBaseCameraTextureSize;
            _objectLayer = gameObject.layer;
            _finalRenderLayers = _renderLayers.value;
            try
            {
                _originalMaterials = _receiver.sharedMaterials;
                _materials = new Material[_originalMaterials.Length];
                _initMirrorDistortionPower = DEFAULT_DIST_POWER_VALUE;
                _initMirrorDistortionTileOffset = DEFAULT_DIST_MAP_TILE_OFFSET_VALUE;
                for (int i = 0; i < _materials.Length; i++)
                {
                    var original = _originalMaterials[i];
                    if (original == null) continue;
                    var material = new Material(original) { name = original.name, hideFlags = HideFlags.DontSave };
                    _materials[i] = material;
                    // InitMaterials 0x3DDF7E0: last matching material wins, separately for each property.
                    if (material.HasProperty(DistPowerId)) _initMirrorDistortionPower = material.GetVector(DistPowerId);
                    if (material.HasProperty(DistMapId)) _initMirrorDistortionTileOffset = material.GetVector(DistMapId);
                }
                _receiver.sharedMaterials = _materials;
                _mirrorDistortionPower = _initMirrorDistortionPower;
                _mirrorDistortionTileOffset = _initMirrorDistortionTileOffset;
                var cameraObject = new GameObject("Mirror Camera") { hideFlags = HideFlags.DontSave };
                cameraObject.transform.SetParent(transform, false);
                _mirrorCamera = cameraObject.AddComponent<Camera>();
                _mirrorCamera.enabled = false; // Viewer adaptation: explicit pass owns drawing, not camera scheduling.
                _mirrorCamera.depth = -100;
                _mirrorCamera.allowHDR = _mirrorCamera.allowMSAA = false;
                _isInitialized = true;
                LastError = null;
                SetOutputEnabled(false); // Never show an unrendered allocation/white texture as a reflection.
                // Initialize 0x3DDFAE0; CutInBgModel.Setup activates it after successful initialization.
                gameObject.SetActive(false);
            }
            catch { ReleaseResources(); throw; }
        }

        public Vector4 GetDefaultMirrorDistortionPower() => _initMirrorDistortionPower;
        public Vector4 GetDefaultMirrorDistortionMapTileOffset() => _initMirrorDistortionTileOffset;
        public void ResetCullingMask() => _finalRenderLayers = _renderLayers.value;
        public void AddCullingMask(int cullingMask) => _finalRenderLayers |= cullingMask;
        public void RemoveCullingMask(int cullingMask) => _finalRenderLayers &= ~cullingMask;
        public void SetLightMirrorShader(bool isEnable) => _simpleMirror = isEnable;
        public void SetEnableBlur(bool isEnable) => _enableBlur = isEnable;
        public void SetBlurDownSample(int downSample) => _blurDownSample = downSample;
        public void SetEnableMsaa(bool isEnable) => _enableMsaa = isEnable;
        public void SetupBaseCamera(Camera baseCamera, Func<float> getFovFactorFunc)
        {
            if (!_isInitialized) return;
            if (baseCamera != null) _baseCamera = baseCamera;
            GetBaseCameraFovFactor = getFovFactorFunc;
        }
        public void SetActive(bool active) { if (_isInitialized) gameObject.SetActive(active); }
        public void AddDrawCallback(Action<MirrorReflection> preDraw, Action<MirrorReflection> postDraw)
        { _preDraw += preDraw; _postDraw += postDraw; }
        public void RemoveDrawCallback(Action<MirrorReflection> preDraw, Action<MirrorReflection> postDraw)
        { _preDraw -= preDraw; _postDraw -= postDraw; }
        public void SetMirrorObjectLayer(int layer)
        {
            if (!_isInitialized) return;
            _objectLayer = gameObject.layer;
            SetLayer(transform, layer);
            _layerChanged = true;
        }
        public void ResetMirrorObjectLayer()
        {
            if (!_isInitialized || !_layerChanged) return;
            SetLayer(transform, _objectLayer);
            _layerChanged = false;
        }
        private static void SetLayer(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++) SetLayer(root.GetChild(i), layer);
        }
        public void RemakeMirrorTexture() => ReleaseTextures(); // Recreated lazily with the source descriptor.
        public Vector3 PlaneNormal => GetPlaneNormal(transform, _direction);
        public static Vector3 GetPlaneNormal(Transform owner, Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return owner.up;
                case Direction.Forward: return owner.forward;
                case Direction.Right: return owner.right;
                default: throw new InvalidOperationException("Unknown native mirror direction: " + direction);
            }
        }
        public bool CanRender(Camera source) => _isInitialized && source != null && source == _baseCamera
            && isActiveAndEnabled && _receiver != null && _receiver.enabled && _receiver.gameObject.activeInHierarchy;
        public static bool IsPointAbovePlane(Vector3 point, Vector3 planePoint, Vector3 normal)
            => Vector3.Dot((point - planePoint).normalized, normal) > 0; // 0x3DDFDA0 / 0x3DDFEC0.

        /// <summary>0x3DDF430. Viewer mapping: URP source target descriptor replaces GraphicSettings virtual resolution.</summary>
        public static Vector2Int CalculateTextureSize(Vector2Int virtualSize, int size, bool useScale,
            bool useBaseTarget, Vector2Int baseTargetSize, float baseScale, bool msaa = false)
        {
            if (virtualSize.x <= 0 || virtualSize.y <= 0) throw new ArgumentOutOfRangeException(nameof(virtualSize));
            if (msaa) { useScale = true; size = 1000; baseScale = 1; }
            int width, height;
            if (useBaseTarget && baseTargetSize.x > 0 && baseTargetSize.y > 0)
            {
                float scale = baseScale < MIRROR_TEXTURE_SIZE_RATE_MIN ? 1 : baseScale;
                if (float.IsNaN(scale) || float.IsInfinity(scale)) throw new ArgumentOutOfRangeException(nameof(baseScale));
                width = Mathf.FloorToInt(baseTargetSize.x * scale);
                height = Mathf.FloorToInt(baseTargetSize.y * scale);
            }
            else if (useScale)
            {
                width = Mathf.FloorToInt((float)virtualSize.x * size / TEXTURE_SCALE_BASE_RATE);
                height = Mathf.FloorToInt((float)virtualSize.y * size / TEXTURE_SCALE_BASE_RATE);
            }
            else
            {
                height = Mathf.FloorToInt(size * 720f / 1280f); // Authored native reference-aspect constants.
                width = Mathf.FloorToInt((float)height * virtualSize.x / virtualSize.y);
            }
            if (width <= 0 || height < 0 || height == int.MaxValue)
                throw new InvalidOperationException("Authored mirror resolution produces an invalid render target.");
            return new Vector2Int(width, height + 1); // Native adds this row in all three branches.
        }

        public static Matrix4x4 CalculateReflectionMatrix(Vector3 normal, Vector3 point, float offset)
        {
            float d = -Vector3.Dot(normal, point) - offset;
            var result = Matrix4x4.identity;
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++) result[row, col] -= 2 * normal[row] * normal[col];
                result[row, 3] = -2 * d * normal[row];
            }
            return result; // 0x3DDEC40, inlined by 0x3DE1260.
        }
        public static Vector4 CameraSpacePlane(Matrix4x4 view, Vector3 point, Vector3 normal, float offset)
        {
            Vector3 p = view.MultiplyPoint(point + normal * offset);
            Vector3 n = view.MultiplyVector(normal).normalized;
            return new Vector4(n.x, n.y, n.z, -Vector3.Dot(p, n));
        }
        public static Matrix4x4 CalculateObliqueMatrix(Matrix4x4 projection, Vector4 plane)
        {
            var q = projection.inverse * new Vector4(Sign(plane.x), Sign(plane.y), 1, 1);
            float dot = Vector4.Dot(plane, q);
            if (dot == 0 || float.IsNaN(dot) || float.IsInfinity(dot))
                throw new InvalidOperationException("Degenerate mirror clip plane/projection; no approximate clipping fallback.");
            var c = plane * (2 / dot);
            projection.SetRow(2, c - projection.GetRow(3));
            return projection; // 0x3DDE9F0; deliberately no epsilon or Mathf.Sign(0)=1.
        }
        private static float Sign(float x) => x > 0 ? 1 : x < 0 ? -1 : 0;

        internal bool Prepare(RenderTextureDescriptor sourceDescriptor)
        {
            if (!IsPointAbovePlane(_baseCamera.transform.position, transform.position, PlaneNormal)) return false;
            if (_enableMsaa) throw new NotSupportedException("Mirror MSAA requires the native GraphicSettings quality/sample policy; no fixed sample substitute is enabled.");
            var target = _baseCamera.targetTexture;
            var size = CalculateTextureSize(new Vector2Int(sourceDescriptor.width, sourceDescriptor.height),
                _mirrorTextureSize, _useMirrorTextureScale, _isUseBaseCameraTextureSize,
                target != null ? new Vector2Int(target.width, target.height) : Vector2Int.zero, _mirrorTextureScaleForBaseCamera);
            EnsureTextures(size);
            // Copy projection/lens state onto the disabled owned camera, then change its FOV/aspect.
            // This reproduces native temporary base-camera projection calculation without mutating the source.
            _mirrorCamera.CopyFrom(_baseCamera);
            _mirrorCamera.enabled = false;
            _mirrorCamera.depth = -100;
            _mirrorCamera.allowHDR = _mirrorCamera.allowMSAA = _mirrorCamera.useOcclusionCulling = false;
            _mirrorCamera.targetTexture = _mirrorTexture;
            _mirrorCamera.rect = new Rect(0, 0, 1, 1);
            _mirrorCamera.clearFlags = CameraClearFlags.SolidColor;
            _mirrorCamera.backgroundColor = ClearColor;
            _mirrorCamera.cullingMask = _finalRenderLayers;
            _mirrorCamera.aspect = (float)size.x / size.y;
            float fov = _baseCamera.fieldOfView * (GetBaseCameraFovFactor?.Invoke() ?? 1);
            if (float.IsNaN(fov) || float.IsInfinity(fov)) throw new InvalidOperationException("Mirror FOV factor is not finite.");
            _mirrorCamera.fieldOfView = Mathf.Clamp(fov, 1, 179);
            var projection = _mirrorCamera.projectionMatrix;
            var reflection = CalculateReflectionMatrix(PlaneNormal, transform.position, _mirrorCliipPlaneOffset);
            var view = _baseCamera.worldToCameraMatrix * reflection;
            projection = CalculateObliqueMatrix(projection, CameraSpacePlane(view, transform.position, PlaneNormal, _mirrorCliipPlaneOffset));
            _mirrorCamera.transform.position = reflection.MultiplyPoint(_baseCamera.transform.position);
            var angles = _baseCamera.transform.eulerAngles;
            _mirrorCamera.transform.eulerAngles = new Vector3(0, angles.y, angles.z);
            _mirrorCamera.worldToCameraMatrix = view;
            _mirrorCamera.projectionMatrix = projection;
            _mirrorCamera.cullingMatrix = projection * view;
            return true;
        }
        private void EnsureTextures(Vector2Int size)
        {
            if (_mirrorTexture != null && _depthTexture != null && _mirrorTexture.width == size.x && _mirrorTexture.height == size.y
                && _mirrorTexture.IsCreated() && _depthTexture.IsCreated()) return;
            ReleaseTextures();
            if (size.x > SystemInfo.maxTextureSize || size.y > SystemInfo.maxTextureSize)
                throw new NotSupportedException("Authored mirror size exceeds the device texture limit.");
            if (!SystemInfo.IsFormatSupported(GraphicsFormat.D32_SFloat_S8_UInt, FormatUsage.Render))
                throw new NotSupportedException("Native mirror D32_SFloat_S8_UInt depth attachment is unsupported.");
            _mirrorTexture = new RenderTexture(size.x, size.y, 0)
                { name = "MirrorReflection Texture", hideFlags = HideFlags.DontSave };
            // Color texture is depth0 (0x3DE1AF0). GallopRenderer supplies a separate 32-bit
            // depth/stencil attachment (TypeDef31447, k_DepthStencilFormat=94), as this pass must.
            var descriptor = new RenderTextureDescriptor(size.x, size.y)
            {
                graphicsFormat = GraphicsFormat.None, depthStencilFormat = GraphicsFormat.D32_SFloat_S8_UInt,
                msaaSamples = 1, dimension = TextureDimension.Tex2D, volumeDepth = 1
            };
            _depthTexture = new RenderTexture(descriptor) { name = "MirrorReflection Depth", hideFlags = HideFlags.DontSave };
            if (!_mirrorTexture.Create() || !_depthTexture.Create())
            { ReleaseTextures(); throw new InvalidOperationException("Mirror render target allocation failed."); }
        }
        internal void CompleteRender(bool hadCasters)
        {
            LastError = null;
            LastRenderHadCasters = hadCasters;
            LastRenderDiagnostic = hadCasters ? null : "Empty native reflection: no visible material with the requested LightMode; target was cleared, no shader substituted.";
            RenderCount++;
            SetOutputEnabled(true);
            // October OnBeginRender does NOT invoke OnPreDraw; only OnEndRender invokes OnPostDraw.
            _postDraw?.Invoke(this);
        }
        internal void Fail(string message)
        {
            LastError = message;
            SetOutputEnabled(false);
        }
        private void SetOutputEnabled(bool rendered)
        {
            if (_materials == null) return;
            foreach (var material in _materials)
            {
                if (material == null) continue;
                if (material.HasProperty(ReflectionTexId)) material.SetTexture(ReflectionTexId, rendered ? _mirrorTexture : null);
                if (material.HasProperty(ReflectionRateId)) material.SetFloat(ReflectionRateId, rendered ? _mirrorReflectionRate : 0);
                if (material.HasProperty(ColorId)) material.SetColor(ColorId, _mirrorReflectionColor);
                if (material.HasProperty(DistMapId)) material.SetVector(DistMapId, _mirrorDistortionTileOffset);
                if (material.HasProperty(DistPowerId)) material.SetVector(DistPowerId, _mirrorDistortionPower);
            }
        }
        private void ReleaseTextures()
        {
            SetOutputEnabled(false);
            if (_mirrorCamera != null) _mirrorCamera.targetTexture = null;
            if (_mirrorTexture != null) { _mirrorTexture.Release(); CoreUtils.Destroy(_mirrorTexture); _mirrorTexture = null; }
            if (_depthTexture != null) { _depthTexture.Release(); CoreUtils.Destroy(_depthTexture); _depthTexture = null; }
        }
        public void ReleaseResources()
        {
            ResetMirrorObjectLayer();
            ReleaseTextures();
            if (_receiver != null && _materials != null && _originalMaterials != null)
            {
                var current = _receiver.sharedMaterials;
                for (int i = 0; i < current.Length && i < _materials.Length; i++)
                    if (current[i] == _materials[i]) current[i] = _originalMaterials[i];
                _receiver.sharedMaterials = current; // Preserve slots replaced by another owner meanwhile.
            }
            if (_materials != null) foreach (var material in _materials) CoreUtils.Destroy(material);
            _materials = _originalMaterials = null;
            if (_mirrorCamera != null) CoreUtils.Destroy(_mirrorCamera.gameObject);
            _mirrorCamera = null;
            _receiver = null;
            _baseCamera = null;
            _isInitialized = false;
            _preDraw = _postDraw = null;
            GetBaseCameraFovFactor = null;
        }
        private void OnDestroy() => ReleaseResources();
    }
}
