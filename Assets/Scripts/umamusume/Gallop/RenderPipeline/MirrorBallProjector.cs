using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    // October TDI31342. .ctor0x5111DC0, SetMirroBallParameter0x5111990.
    public sealed class MirrorBallProjector : MonoBehaviour, ILiveProjector
    {
        [SerializeField] public Material _material;
        [SerializeField] public LayerMask _ignoreLayer;
        public float MirrorBallProjectionRadius = 20f;
        public float MirrorBallFallOffPower = 1f;
        public bool MirrorBallIsLoopRotation;
        public float MirrorBallLoopRotationSpeed, MirrorBallLoopRotationValue;
        public Vector3 MirrorBallRotationAxis = Vector3.up;
        public Vector2 MirrorBallUVOffset;
        public Vector2 MirrorBallUVScale = Vector2.one;
        public bool MirrorBallUseCubeMap;
        public float MirrorBallBacksideFeather;
        public float AppTime;
        private Material _originalMaterial, _ownedMaterial;
        public Component Component => this;
        public Transform CacheTransform => transform;
        public GameObject CacheGameObject => gameObject;
        public Material MaterialProperty { get => _material; set => _material = value; }
        public bool IsActiveAndEnabled { get => isActiveAndEnabled; set => enabled = value; }
        public LayerMask IgnoreLayerProperty { get => _ignoreLayer; set => _ignoreLayer = value; }
        public bool OverrideIgnoreLayer { get; set; }
        public LayerMask OverrideLayerMask { get; set; }
        public bool BacksideOff { get; set; }
        public bool CharacterOnly { get; set; }
        public bool SupportsCutoff => true;
        public ProjectedContentType ContentType => ProjectedContentType.MirrorBall;
        public Action OnPreRender { get; set; }
        public Action OnPostRender { get; set; }
        public NativeProjectorMatrices Matrices() => default; // native IsNeedCalcProjectorMatrix=false.
        public Material AcquireRuntimeMaterial()
        {
            if (_ownedMaterial != null) return _ownedMaterial;
            if (_material == null) return null;
            _originalMaterial = _material;
            _ownedMaterial = new Material(_material) { name = _material.name, hideFlags = HideFlags.HideAndDontSave };
            NativeProjectedShaderLibrary.Translate(_ownedMaterial); _material = _ownedMaterial; return _ownedMaterial;
        }
        public void PublishProperties(float time)
        {
            var material = AcquireRuntimeMaterial(); if (material == null) return;
            AppTime = time;
            material.SetVector("_MirrorBallPosWS", transform.position);
            material.SetVector("_MirrorBallRotateAxis", MirrorBallRotationAxis);
            material.SetFloat("_MirrorBallRotateValue", MirrorBallLoopRotationValue); // native0x5111AE3 writes raw float; no degree conversion.
            material.SetVector("_MirrorBallScale", transform.localScale);
            material.SetFloat("_MirrorBallProjectionRadius", MirrorBallProjectionRadius);
            material.SetFloat("_MirrorBallFallOffPower", MirrorBallFallOffPower);
            material.SetFloat("_MirrorBallIsLoopRotation", MirrorBallIsLoopRotation ? 1f : 0f);
            material.SetFloat("_MirrorBallLoopRotationSpeed", MirrorBallLoopRotationSpeed);
            material.SetVector("_MirrorBallUVOffset", MirrorBallUVOffset);
            material.SetVector("_MirrorBallUVScale", MirrorBallUVScale);
            material.SetFloat("_MirrorBallUseCubeMap", MirrorBallUseCubeMap ? 1f : 0f);
            material.SetFloat("_MirrorBallBacksideFeather", MirrorBallBacksideFeather);
            material.SetFloat("_ProjectorBacksideOff", BacksideOff ? 1f : 0f);
            material.SetFloat("_AppTime", AppTime);
        }
        public void ReleaseRuntimeMaterial()
        {
            if (_ownedMaterial == null) return;
            if (_material == _ownedMaterial) _material = _originalMaterial;
            CoreUtils.Destroy(_ownedMaterial); _ownedMaterial = null; _originalMaterial = null;
        }
        private void OnDestroy() { ReleaseRuntimeMaterial(); }
    }
}
