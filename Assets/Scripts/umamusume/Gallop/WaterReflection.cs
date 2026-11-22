using System;
using Gallop.Live;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop
{
    /// <summary>
    /// Exact October native serialized identity, TDI595. This is ordinary live water,
    /// not PoolWater. LiveNativeReflectionSession owns initialization, cameras, meshes,
    /// materials, wave history and rendering; no automatic global/legacy initialization.
    /// </summary>
    public sealed class WaterReflection : MonoBehaviour
    {
        public enum Direction { Up = 0, Forward = 1, Right = 2 }
        // dump.cs16694..16780; .ctor0x4989890 stores these exact defaults. Do not
        // substitute the DIFFERENT defaults authored by LiveTimelineKeyStageEnvironmentData.
        [SerializeField] private LayerMask _renderLayers = -1;
        [SerializeField] private int _mirrorTextureSize = 512;
        [SerializeField] private float _mirrorCliipPlaneOffset = .07f;
        [SerializeField] private Camera _baseCamera;
        [SerializeField] private float _mirrorReflectionRate = .5f;
        [SerializeField] private Direction _direction;
        [SerializeField] private Material _waveMeshMaterialOriginal;
        [SerializeField] private Material _waveTextureMaterialOriginal;
        [SerializeField] private Material _waveTextureMaterial;
        [SerializeField] private float _waveScale = .01f;
        [SerializeField] private float _Distortion = .01f;
        [SerializeField] private float _UCross = 4f;
        [SerializeField] private float _VCross = 4f;
        [SerializeField] private float _U;
        [SerializeField] private float _V = 10f;
        [SerializeField] private float _NormalPower;
        [SerializeField] private float _WaveDistortionPower = .2f;
        [SerializeField] private float _WaveClearly = 10f;
        [SerializeField] private float _WaveDiffusion = .1f;
        [SerializeField] private float _WaveDecline = .96f;
        [SerializeField] private Color _Color = Color.white;
        [SerializeField] private float _VOffset = .005f;

        internal LiveNativeReflectionWater Runtime { get; set; }
        public Camera BaseCamera => _baseCamera;
        public int RenderLayers => _renderLayers.value;
        public int MirrorTextureSize => _mirrorTextureSize;
        public float MirrorClipPlaneOffset => _mirrorCliipPlaneOffset;
        public float MirrorReflectionRate => _mirrorReflectionRate;
        public Direction Dir => _direction;
        public Material WaveMeshTemplate => _waveMeshMaterialOriginal;
        public Material WaveTextureTemplate => _waveTextureMaterialOriginal;
        public Material SerializedWaveTextureMaterial => _waveTextureMaterial;
        public RenderTexture ReflectionTexture => Runtime?.Camera.TargetTexture;
        public RenderTexture FootTexture => Runtime?.FootTexture;
        public bool IsInitialized => Runtime != null && !Runtime.IsDisposed;
        public void SetBaseCamera(Camera camera) => _baseCamera = camera;
        public void SetMirrorReflectionRate(float rate) => _mirrorReflectionRate = rate;

        public EnvironmentWaterReflectionUpdateInfo Parameters => new EnvironmentWaterReflectionUpdateInfo
        {
            isValid = true, waterReflection = _mirrorReflectionRate, waveScale = _waveScale,
            waterDistortion = _Distortion, waterUCross = _UCross, waterVCross = _VCross,
            waterUSpeed = _U, waterVSpeed = _V, waterNormalPower = _NormalPower,
            waveDistortionPower = _WaveDistortionPower, waveClearly = _WaveClearly,
            waveDiffusion = _WaveDiffusion, waveDecline = _WaveDecline, waterColor = _Color, waterVOffset = _VOffset
        };

        // Native0x4987DF0 does NOT inspect isValid; Stage0x4DB5E20 owns that gate.
        public void SetParameter(ref EnvironmentWaterReflectionUpdateInfo info)
        {
            _mirrorReflectionRate = info.waterReflection; _waveScale = info.waveScale;
            _Distortion = info.waterDistortion; _UCross = info.waterUCross; _VCross = info.waterVCross;
            _U = info.waterUSpeed; _V = info.waterVSpeed; _NormalPower = info.waterNormalPower;
            _WaveDistortionPower = info.waveDistortionPower; _WaveClearly = info.waveClearly;
            _WaveDiffusion = info.waveDiffusion; _WaveDecline = info.waveDecline;
            _Color = info.waterColor; _VOffset = info.waterVOffset;
            Runtime?.ParametersChanged();
        }
        internal void RestoreParameters(in EnvironmentWaterReflectionUpdateInfo expected, in EnvironmentWaterReflectionUpdateInfo previous)
        {
            if (_mirrorReflectionRate.Equals(expected.waterReflection)) _mirrorReflectionRate = previous.waterReflection;
            if (_waveScale.Equals(expected.waveScale)) _waveScale = previous.waveScale;
            if (_Distortion.Equals(expected.waterDistortion)) _Distortion = previous.waterDistortion;
            if (_UCross.Equals(expected.waterUCross)) _UCross = previous.waterUCross;
            if (_VCross.Equals(expected.waterVCross)) _VCross = previous.waterVCross;
            if (_U.Equals(expected.waterUSpeed)) _U = previous.waterUSpeed;
            if (_V.Equals(expected.waterVSpeed)) _V = previous.waterVSpeed;
            if (_NormalPower.Equals(expected.waterNormalPower)) _NormalPower = previous.waterNormalPower;
            if (_WaveDistortionPower.Equals(expected.waveDistortionPower)) _WaveDistortionPower = previous.waveDistortionPower;
            if (_WaveClearly.Equals(expected.waveClearly)) _WaveClearly = previous.waveClearly;
            if (_WaveDiffusion.Equals(expected.waveDiffusion)) _WaveDiffusion = previous.waveDiffusion;
            if (_WaveDecline.Equals(expected.waveDecline)) _WaveDecline = previous.waveDecline;
            if (_Color.Equals(expected.waterColor)) _Color = previous.waterColor;
            if (_VOffset.Equals(expected.waterVOffset)) _VOffset = previous.waterVOffset;
        }
        private void OnDisable() => Runtime?.Suspend();
        private void OnDestroy() => Runtime?.Dispose();
    }
}
