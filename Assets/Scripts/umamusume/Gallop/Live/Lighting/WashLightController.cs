using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // Native0x4E0F730/0x4E0E990/0x4E106B0/0x4E0FE50, data layoutTDI28281.
    public sealed class WashLightController : MonoBehaviour
    {
        [SerializeField] private float _distance;
        [SerializeField] private bool _isEnabledFadeout;
        [SerializeField] private float _fadeoutHeightStart, _fadeoutHeightEnd;
        [SerializeField] private GameObject _projectionObject;
        [SerializeField] private bool _isEnabledProjection;
        [SerializeField] private Texture _projectionTexture;
        [SerializeField] private float _projectionSide = 0.1f, _projectionHeight;
        [SerializeField] private bool _isEnabledProjectionFadeout = false;
        [SerializeField] private float _projectionFadeoutForwardStart = 0f, _projectionFadeoutForwardEnd = 0f;
        [SerializeField] private float _projectionFadeoutBackwardStart = 0f, _projectionFadeoutBackwardEnd = 0f;
        [SerializeField] private float _projectionFadeoutLeftStart = 0f, _projectionFadeoutLeftEnd = 0f;
        [SerializeField] private float _projectionFadeoutRightStart = 0f, _projectionFadeoutRightEnd = 0f;
        [SerializeField] private bool _isEnabledCameraProjection;
        [SerializeField] private Texture _cameraProjectionTexture;
        [SerializeField] private float _cameraProjectionSide = 0.1f;
        [SerializeField] private float _cameraProjectionColorPowerRateBorderAngle = 30f;
        [SerializeField] private float _cameraProjectionColorPowerRateMin = 0.5f;
        [SerializeField] private LightBlendMode _cameraProjectionLightBlendMode = LightBlendMode.SoftAddition;
        private bool _isEnabledRaycastChara, _isInitialized, _initialProjectionEnabled;
        private bool _initialRaycastEnabled;
        private float _initialRaycastDistance, _initialCameraSide, _initialCameraPower;
        private float _raycastDistance, _cameraProjectionColorPower = 0.5f;
        private int _raycastLayerMask;
        private RendererMaterialLease _washLease, _projectionLease;
        private MeshFilter _projectionFilter;
        private MeshRenderer _projectionRenderer;
        private Mesh _originalMesh;
        private Vector3 _initialScale;
        private readonly Dictionary<Camera, Mesh> _cameraMeshes = new Dictionary<Camera, Mesh>();
        private readonly Vector3[] _positions = new Vector3[4];
        private readonly Vector3[] _hitPositions = new Vector3[4];

        // StaticVariableDefine.Live.WashLightController.cctor0x579F1B0. Unlike flare,
        // these are Z-order corners. Index FieldInfo0x33405530 =>ordinal68/24CB1FF6...
        private static readonly Vector3[] FloorCorners = { new Vector3(-0.5f,0,-0.5f), new Vector3(0.5f,0,-0.5f), new Vector3(-0.5f,0,0.5f), new Vector3(0.5f,0,0.5f) };
        private static readonly Vector3[] CameraCorners = { new Vector3(0.5f,0,-0.5f), new Vector3(-0.5f,0,-0.5f), new Vector3(0.5f,0,0.5f), new Vector3(-0.5f,0,0.5f) };
        private static readonly Vector2[] Uvs = { new Vector2(0,1), new Vector2(1,1), new Vector2(0,0), new Vector2(1,0) };
        private static readonly int[] Indices = { 0, 1, 3, 3, 2, 0 };
        private static readonly Plane[] ScratchFrustumPlanes = new Plane[6];
        private static readonly int IdAppTime = Shader.PropertyToID("_AppTime");
        private static readonly int IdFadeoutHeightStart = Shader.PropertyToID("_FadeoutHeightStart");
        private static readonly int IdFadeoutHeightEnd = Shader.PropertyToID("_FadeoutHeightEnd");
        private static readonly int IdFadeoutHeightLength = Shader.PropertyToID("_FadeoutHeightLength");
        private static readonly int IdCutoffHeight = Shader.PropertyToID("_CutoffHeight");
        private static readonly int IdBlinkLightColor = Shader.PropertyToID("_BlinkLightColor");
        private static readonly int IdColorPower = Shader.PropertyToID("_ColorPower");
        public bool IsInitialized => _isInitialized;
        public float Distance { get => _distance; set => _distance = value; }
        public bool IsEnabledProjection { get => _isEnabledProjection; set => _isEnabledProjection = value; }
        public bool IsEnabledCameraProjection { get => _isEnabledCameraProjection; set => _isEnabledCameraProjection = value; }
        public GameObject ProjectionObject { get => _projectionObject; set => _projectionObject = value; }
        public float ProjectionHeight { get => _projectionHeight; set => _projectionHeight = value; }
        public float ProjectionSide { get => _projectionSide; set => _projectionSide = value; }
        public Texture ProjectionTexture { get => _projectionTexture; set => _projectionTexture = value; }
        public Texture CameraProjectionTexture { get => _cameraProjectionTexture; set => _cameraProjectionTexture = value; }
        public bool IsEnabledFadeout { get => _isEnabledFadeout; set => _isEnabledFadeout = value; }
        public float FadeoutHeightStart { get => _fadeoutHeightStart; set => _fadeoutHeightStart = value; }
        public float FadeoutHeightEnd { get => _fadeoutHeightEnd; set => _fadeoutHeightEnd = value; }
        public float CameraProjectionColorPowerAngleLerpFactor { get; private set; }
        public float CameraProjectionColorPowerRateBorder => Mathf.Cos(_cameraProjectionColorPowerRateBorderAngle * Mathf.Deg2Rad);

        public void Initialize(int actorRaycastLayerMask)
        {
            if (_isInitialized) return;
            _raycastLayerMask = actorRaycastLayerMask; _initialScale = transform.localScale;
            _initialRaycastEnabled = _isEnabledRaycastChara; _initialRaycastDistance = _raycastDistance;
            _initialCameraSide = _cameraProjectionSide; _initialCameraPower = _cameraProjectionColorPower;
            var renderer = GetComponent<Renderer>();
            if (renderer != null && renderer.sharedMaterial != null)
            {
                _washLease = RendererMaterialLease.Acquire(renderer, 0);
                if (_washLease.IsFirstLease) Gallop.RenderPipeline.NativeProjectedShaderLibrary.Translate(_washLease.Material);
            }
            if (_projectionObject == null && transform.childCount > 0) _projectionObject = transform.GetChild(0).gameObject;
            if (_projectionObject != null)
            {
                _projectionFilter = _projectionObject.GetComponent<MeshFilter>();
                _projectionRenderer = _projectionObject.GetComponent<MeshRenderer>();
                if (_projectionFilter != null && _projectionRenderer != null && _projectionRenderer.sharedMaterial != null)
                {
                    _originalMesh = _projectionFilter.sharedMesh; _initialProjectionEnabled = _projectionRenderer.enabled;
                    _projectionLease = RendererMaterialLease.Acquire(_projectionRenderer, 0);
                    if (_projectionLease.IsFirstLease) Gallop.RenderPipeline.NativeProjectedShaderLibrary.Translate(_projectionLease.Material);
                    if (_projectionLease.IsFirstLease && _projectionLease.Material.HasProperty(IdBlinkLightColor))
                        _projectionLease.Material.SetColor(IdBlinkLightColor, Color.white);
                }
            }
            _isInitialized = true;
        }
        public void SetUpdateInfo(ref WashLightUpdateInfo info)
        {
            //0x4E0FB40: an all-settings entry only changes camera-projection parameters.
            if (!info.IsAllSettings) { _isEnabledRaycastChara = info.IsEnabledRaycast; _raycastDistance = info.RaycastDistance; }
            _cameraProjectionSide = info.CameraProjectionSide; _cameraProjectionColorPower = info.CameraProjectionColorPower;
        }
        public void Publish(Camera camera, float appTime)
        {
            if (!_isInitialized || camera == null || !isActiveAndEnabled) return;
            if (_isEnabledRaycastChara && _distance >= 0.000001f && _raycastDistance >= 0.000001f)
            {
                // Native restores localScale=one BEFORE raycast, then uniformly shortens by hit/distance.
                transform.localScale = Vector3.one;
                if (Physics.Raycast(transform.position, transform.up, out var hit, Mathf.Min(_distance, _raycastDistance), _raycastLayerMask))
                    transform.localScale *= Mathf.Clamp01(hit.distance / _distance);
            }
            if (_washLease != null && _washLease.IsAlive)
            {
                var m = _washLease.Material;
                SetFloat(m, IdAppTime, appTime);
                if (_isEnabledFadeout)
                {
                    SetFloat(m, IdFadeoutHeightStart, _fadeoutHeightStart); SetFloat(m, IdFadeoutHeightEnd, _fadeoutHeightEnd);
                    SetFloat(m, IdFadeoutHeightLength, Mathf.Max(_fadeoutHeightStart - _fadeoutHeightEnd, 0.001f));
                }
                else if (_isEnabledProjection) SetFloat(m, IdCutoffHeight, _projectionHeight);
            }
            if (_projectionFilter == null || _projectionRenderer == null || _projectionLease == null || !_projectionLease.IsAlive) return;
            var material = _projectionLease.Material;
            bool floor = _isEnabledProjection && Intersect(new Plane(Vector3.up,new Vector3(0,_projectionHeight,0)),FloorCorners,_projectionSide,_distance,0);
            bool visible = floor;
            float power = 1f;
            Texture texture = _projectionTexture;
            if (floor && _isEnabledProjectionFadeout)
            {
                Vector3 center = Vector3.zero; foreach (var p in _hitPositions) center += p; center /= 4;
                power = Mathf.Min(FadeBand(center.z,_projectionFadeoutBackwardEnd,_projectionFadeoutBackwardStart,_projectionFadeoutForwardStart,_projectionFadeoutForwardEnd),
                    FadeBand(center.x,_projectionFadeoutRightEnd,_projectionFadeoutRightStart,_projectionFadeoutLeftStart,_projectionFadeoutLeftEnd));
            }
            if (!floor && _isEnabledCameraProjection && _cameraProjectionColorPower >= 0.000001f)
            {
                GeometryUtility.CalculateFrustumPlanes(camera, ScratchFrustumPlanes);
                visible = Intersect(ScratchFrustumPlanes[4],CameraCorners,_cameraProjectionSide,float.PositiveInfinity,0.01f);
                texture = _cameraProjectionTexture != null ? _cameraProjectionTexture : _projectionTexture;
                float dot = Vector3.Dot((camera.transform.position-transform.position).normalized,transform.up);
                float border = CameraProjectionColorPowerRateBorder;
                CameraProjectionColorPowerAngleLerpFactor = _cameraProjectionColorPowerRateMin;
                if (dot > border) CameraProjectionColorPowerAngleLerpFactor = Mathf.Lerp(_cameraProjectionColorPowerRateMin,1f,Mathf.Clamp01((dot-border)/(1f-border)));
                power = _cameraProjectionColorPower * CameraProjectionColorPowerAngleLerpFactor;
                NativeProjectionConsumer.ApplyBlend(material,_cameraProjectionLightBlendMode);
            }
            _projectionRenderer.enabled = visible;
            if (!visible) return;
            if (!_cameraMeshes.TryGetValue(camera,out var mesh))
            {
                mesh = new Mesh {name="Native wash projection "+camera.name,hideFlags=HideFlags.HideAndDontSave};
                mesh.vertices=(Vector3[])FloorCorners.Clone();mesh.uv=(Vector2[])Uvs.Clone();mesh.SetTriangles(Indices,0);
                _cameraMeshes.Add(camera,mesh);
            }
            mesh.vertices=_positions;mesh.RecalculateBounds();mesh.RecalculateNormals();
            _projectionFilter.sharedMesh=mesh;
            material.mainTexture=texture;SetFloat(material,IdColorPower,power);
        }
        private bool Intersect(Plane plane,Vector3[] corners,float side,float maxDistance,float blank)
        {
            for(int i=0;i<4;i++)
            {
                var direction=(transform.up+transform.rotation*(corners[i]*side)).normalized;
                var ray=new Ray(transform.position,direction);
                if(!plane.Raycast(ray,out float enter) || !(enter>0f) || !(enter<maxDistance)) return false;
                _hitPositions[i]=ray.GetPoint(enter-blank);
                _positions[i]=_projectionObject.transform.InverseTransformPoint(_hitPositions[i]);
            }
            return true;
        }
        public static float FadeBand(float value,float negativeEnd,float negativeStart,float positiveStart,float positiveEnd)
        {
            if(value<negativeEnd) return 0;
            if(value<negativeStart) return (value-negativeEnd)/Mathf.Max(negativeStart-negativeEnd,0.001f);
            if(value<positiveStart) return 1;
            if(value<positiveEnd) return 1-(value-positiveStart)/Mathf.Max(positiveEnd-positiveStart,0.001f);
            return 0;
        }
        private static void SetFloat(Material material,int nameId,float value){if(material.HasProperty(nameId))material.SetFloat(nameId,value);}
        public void RemoveCamera(Camera camera)
        {
            if(!_cameraMeshes.TryGetValue(camera,out var mesh))return;
            if(_projectionFilter!=null && _projectionFilter.sharedMesh==mesh)_projectionFilter.sharedMesh=_originalMesh;
            CoreUtils.Destroy(mesh);_cameraMeshes.Remove(camera);
        }
        public void Release()
        {
            if(!_isInitialized)return;
            foreach(var camera in new List<Camera>(_cameraMeshes.Keys))RemoveCamera(camera);
            if(_projectionRenderer!=null)_projectionRenderer.enabled=_initialProjectionEnabled;
            _washLease?.Dispose();_projectionLease?.Dispose();_washLease=_projectionLease=null;
            _isEnabledRaycastChara=_initialRaycastEnabled;_raycastDistance=_initialRaycastDistance;
            _cameraProjectionSide=_initialCameraSide;_cameraProjectionColorPower=_initialCameraPower;
            transform.localScale=_initialScale;_isInitialized=false;
        }
        private void OnDestroy(){Release();}
        public bool TryGetProjectionMeshRenderer(out MeshRenderer renderer){renderer=_projectionRenderer;return _isInitialized&&renderer!=null;}
    }
}
