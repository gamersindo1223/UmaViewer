using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    // October TDI31294. All authored frustum/material fields retain exact serialized names.
    public class CustomProjector : MonoBehaviour, ILiveProjector
    {
        public float NearClipPlane, FarClipPlane, FieldOfView, AspectRatio;
        public bool OrthoGraphic;
        public float OrthoGraphicSize;
        [SerializeField] private LayerMask IgnoreLayer;
        [SerializeField] private Material Material;
        protected Transform _cacheTransform;
        private Material _originalMaterial, _ownedMaterial;
        public Component Component => this;
        public Transform CacheTransform => _cacheTransform != null ? _cacheTransform : (_cacheTransform = transform);
        public GameObject CacheGameObject => gameObject;
        public bool IsActiveAndEnabled { get => isActiveAndEnabled; set => enabled = value; }
        public LayerMask IgnoreLayerProperty { get => IgnoreLayer; set => IgnoreLayer = value; }
        public bool OverrideIgnoreLayer { get; set; }
        public LayerMask OverrideLayerMask { get; set; }
        public bool BacksideOff { get; set; }
        public bool CharacterOnly { get; set; }
        public virtual bool SupportsCutoff => false;
        public Material MaterialProperty { get => Material; set => Material = value; }
        public ProjectedContentType ContentType => ProjectedContentType.Normal;
        public Action OnPreRender { get; set; }
        public Action OnPostRender { get; set; }
        private void Awake() { _cacheTransform = transform; }
        protected virtual void OnDestroy() { ReleaseRuntimeMaterial(); }
        public NativeProjectorMatrices Matrices() => new NativeProjectorMatrices(OrthoGraphic, OrthoGraphicSize,
            NearClipPlane, FarClipPlane, FieldOfView, AspectRatio, CacheTransform.position, CacheTransform.rotation);
        public virtual void PublishProperties(float time) { }
        public Material AcquireRuntimeMaterial()
        {
            if (_ownedMaterial != null) return _ownedMaterial;
            if (Material == null) return null;
            _originalMaterial = Material;
            _ownedMaterial = new Material(Material) { name = Material.name, hideFlags = HideFlags.HideAndDontSave };
            NativeProjectedShaderLibrary.Translate(_ownedMaterial);
            Material = _ownedMaterial; return _ownedMaterial;
        }
        public void ReleaseRuntimeMaterial()
        {
            if (_ownedMaterial == null) return;
            if (Material == _ownedMaterial) Material = _originalMaterial;
            CoreUtils.Destroy(_ownedMaterial); _ownedMaterial = null; _originalMaterial = null;
        }
        public virtual void ChangeShader(Shader shader)
        {
            var material = AcquireRuntimeMaterial(); if (material != null && shader != null) material.shader = shader;
        }
    }
}
