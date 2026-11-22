using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    /// <summary>Resolved native camera/pipeline policy. No current-project URP defaults are read.</summary>
    public sealed class LiveNativeShadowCameraParameters
    {
        public bool Enabled { get; }
        public bool SupportsMain { get; }
        public bool SupportsAdditional { get; }
        public bool SupportsSoft { get; }
        public bool SupportsBoxFilter { get; }
        public int MainAtlasWidth { get; }
        public int MainAtlasHeight { get; }
        public int AdditionalAtlasWidth { get; }
        public int AdditionalAtlasHeight { get; }
        public int CascadeCount { get; }
        public Vector3 CascadeSplit { get; }
        public float MaxShadowDistance { get; }
        public ShadowResolution NativeDefaultShadowResolution { get; }
        public int NativeMaxVisibleAdditionalLights { get; }
        public int NativeMaxPerObjectAdditionalLights { get; }
        public Texture2D SoftTexture { get; }
        public Func<Light, Vector2> Bias { get; }
        public LiveNativeShadowCascadeOffset CascadeOffset { get; }
        public string Provenance { get; }

        public LiveNativeShadowCameraParameters(bool enabled, bool supportsMain, bool supportsAdditional,
            bool supportsSoft, bool supportsBoxFilter, int mainAtlasWidth, int mainAtlasHeight,
            int additionalAtlasWidth, int additionalAtlasHeight, int cascadeCount, Vector3 cascadeSplit,
            float maxShadowDistance, ShadowResolution nativeDefaultShadowResolution, int nativeMaxVisibleAdditionalLights,
            int nativeMaxPerObjectAdditionalLights, Texture2D softTexture, Func<Light, Vector2> bias,
            string provenance, LiveNativeShadowCascadeOffset cascadeOffset = null)
        {
            if (string.IsNullOrWhiteSpace(provenance)) throw new ArgumentException("Native shadow source provenance is required.", nameof(provenance));
            if (cascadeCount < 1 || cascadeCount > LiveNativeShadowMath.MainCascadeCapacity) throw new ArgumentOutOfRangeException(nameof(cascadeCount));
            if (!LiveNativeShadowMath.Finite(maxShadowDistance) || maxShadowDistance <= 0) throw new ArgumentOutOfRangeException(nameof(maxShadowDistance));
            foreach (int size in new[] { mainAtlasWidth, mainAtlasHeight, additionalAtlasWidth, additionalAtlasHeight })
                if (size <= 0 || (size & (size - 1)) != 0) throw new ArgumentException("Native shadow atlas dimensions must be positive powers of two.");
            if (nativeMaxVisibleAdditionalLights < 1 || nativeMaxVisibleAdditionalLights > 256
                || nativeMaxPerObjectAdditionalLights < 1 || nativeMaxPerObjectAdditionalLights > 8)
                throw new NotSupportedException("Native shadow shader capacities exceed the decoded desktop/mobile protocol.");
            if (supportsAdditional && softTexture == null) throw new ArgumentNullException(nameof(softTexture), "Resolve the native RendererPipeline/Soft resource; no generated/white cookie substitute.");
            Enabled = enabled; SupportsMain = supportsMain; SupportsAdditional = supportsAdditional;
            SupportsSoft = supportsSoft; SupportsBoxFilter = supportsBoxFilter;
            MainAtlasWidth = mainAtlasWidth; MainAtlasHeight = mainAtlasHeight;
            AdditionalAtlasWidth = additionalAtlasWidth; AdditionalAtlasHeight = additionalAtlasHeight;
            CascadeCount = cascadeCount; CascadeSplit = cascadeSplit; MaxShadowDistance = maxShadowDistance;
            NativeDefaultShadowResolution = nativeDefaultShadowResolution;
            NativeMaxVisibleAdditionalLights = nativeMaxVisibleAdditionalLights;
            NativeMaxPerObjectAdditionalLights = nativeMaxPerObjectAdditionalLights;
            SoftTexture = softTexture; Bias = bias ?? throw new ArgumentNullException(nameof(bias));
            Provenance = provenance; CascadeOffset = cascadeOffset;
        }
    }

    public sealed class LiveNativeShadowCascadeOffset
    {
        readonly float[] scale;
        readonly Vector3[] offset;
        public float Right { get; }
        public float Up { get; }
        public int Count => scale.Length;
        public LiveNativeShadowCascadeOffset(IReadOnlyList<float> scales, IReadOnlyList<Vector3> worldOffsets, float right, float up)
        {
            if (scales == null || worldOffsets == null || scales.Count != worldOffsets.Count || scales.Count < 1 || scales.Count > 4)
                throw new ArgumentException("Supply matching native CameraData cascade scale/offset arrays.");
            scale = new float[scales.Count]; offset = new Vector3[scales.Count];
            for (int i = 0; i < scale.Length; i++) { scale[i] = scales[i]; offset[i] = worldOffsets[i]; }
            Right = right; Up = up;
        }
        internal float Scale(int i) => scale[i];
        internal Vector3 Offset(int i) => offset[i];
    }

    /// <summary>October Gallop shadow arithmetic and packing; no session/global mutable state.</summary>
    public static class LiveNativeShadowMath
    {
        // dump.cs TDI31415; native ctor0x511BFE0 allocates matrices MAX_CASCADES+1.
        public const int MainCascadeCapacity = 4;
        public const int MainMatrixCapacity = 5;
        public const int ShaderAdditionalCapacity = 256;
        public const int ShaderCustomLightCapacity = 8;
        public const int ShadowDepthBits = 16;
        public const string ShadowLightMode = "SHADOWCASTER";
        public const string NativeSoftTextureResource = "RendererPipeline/Soft";
        public static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        // Math.IsFloatEqual0x6D9B10 = abs(a-b) < max(1e-6*max(abs(a),abs(b)),8*Mathf.Epsilon).
        public static bool NativeEqual(float a, float b) => Mathf.Abs(a - b) < Mathf.Max(0.000001f * Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)), 8f * Mathf.Epsilon);
        public static int SliceCapacity(int maxVisibleAdditional) => maxVisibleAdditional == 256 ? 545 : maxVisibleAdditional; //0x50FCDB3 literal0x221
        public static int SliceCount(LightType type) => type == LightType.Point ? 6 : type == LightType.Spot ? 1 : 0; //0x50F88D0
        public static int MinimumResolution(bool soft) => soft ? 16 : 8; //TDI31345 /0x50F95F0

        public static bool IsCaster(Light light, LightType type, bool main)
            => !main && light != null && type != LightType.Directional && light.shadows != LightShadows.None && !NativeEqual(light.shadowStrength, 0);

        public static int RequestedResolution(Light light, LightType type, ShadowResolution nativeDefault, int graphicsMemoryMiB)
        {
            if (light == null) throw new ArgumentNullException(nameof(light));
            return RequestedResolution(type, light.shadowResolution, nativeDefault, graphicsMemoryMiB);
        }
        public static int RequestedResolution(LightType type, LightShadowResolution resolution, ShadowResolution nativeDefault, int graphicsMemoryMiB)
        {
            // Exact0x50F88F0/0x50F8AA0, not URP14 tier values or shadowCustomResolution.
            int nominal = type == LightType.Spot ? Mathf.NextPowerOfTwo(4096)
                : type == LightType.Point ? Mathf.NextPowerOfTwo(2048)
                : type == LightType.Directional ? Mathf.NextPowerOfTwo(7782) : 0;
            int quality = resolution == LightShadowResolution.FromQualitySettings ? (int)nativeDefault : (int)resolution;
            if (quality == 0) nominal /= 4;
            else if (quality == 1) nominal /= 2;
            else if (resolution != LightShadowResolution.FromQualitySettings && quality != 2) return 0;
            int cap = type == LightType.Spot ? 1024 : type == LightType.Point ? 512 : type == LightType.Directional ? 2048 : int.MaxValue;
            if (graphicsMemoryMiB >= 512 && cap != int.MaxValue) cap *= 2;
            return Math.Min(nominal, cap);
        }

        public static Vector4 DistanceFade(float strength, bool soft, float maxDistance, float cameraFar)
        {
            // Main0x511B8F8 and Additional0x50FA7C6 use LINEAR view depth, 80% start;
            // current URP squared-distance/cascade-border fade is NOT this protocol.
            float far = Mathf.Min(maxDistance, cameraFar);
            float start = far * 0.8f;
            float scale = 1f / (far - start);
            return new Vector4(strength, soft ? 1 : 0, scale, -start * scale);
        }
        public static Vector4 AdditionalBias(LightType type, float range, float spotAngle, Matrix4x4 projection,
            int resolution, Vector2 authoredBias, bool soft)
        {
            // Gallop0x50F8B70 point FOV helper0x6F3E80 is EXACT0, unlike URP's empirical table.
            float size = type == LightType.Directional ? 2f / projection.m00
                : type == LightType.Spot ? Mathf.Tan(spotAngle * .5f * Mathf.Deg2Rad) * range
                : type == LightType.Point ? Mathf.Tan(0.7853981852531433f) * range : 0;
            float texel = size / resolution;
            float depth = -authoredBias.x * texel;
            float normal = type == LightType.Point ? 0 : -authoredBias.y * texel;
            if (soft) { depth *= 2.5f; normal *= 2.5f; } //0x50F8D55, independent of URP soft quality tier.
            return new Vector4(depth, normal, 0, 0);
        }
        public static Matrix4x4 ShadowTransform(Matrix4x4 projection, Matrix4x4 view, bool reversedZ)
        {
            // Gallop0x50F8E20, also called for main0x5119DC0.
            if (reversedZ) { projection.m20 = -projection.m20; projection.m21 = -projection.m21; projection.m22 = -projection.m22; projection.m23 = -projection.m23; }
            var scaleBias = Matrix4x4.identity;
            scaleBias.m00 = scaleBias.m11 = scaleBias.m22 = .5f;
            scaleBias.m03 = scaleBias.m13 = scaleBias.m23 = .5f;
            return scaleBias * (projection * view);
        }
        public static Matrix4x4 AtlasTransform(Matrix4x4 worldToShadow, RectInt tile, int width, int height)
        {
            var transform = Matrix4x4.identity;
            transform.m00 = (float)tile.width / width; transform.m11 = (float)tile.height / height;
            transform.m03 = (float)tile.x / width; transform.m13 = (float)tile.y / height;
            return transform * worldToShadow;
        }
        public static Vector4 SliceUv(RectInt tile, int width, int height)
        {
            // Retain native0x50FC3AD's asymmetric yMin/width (NOT /height) arithmetic.
            return new Vector4((float)tile.x / width, (float)tile.xMax / width, (float)tile.y / width, (float)tile.yMax / height);
        }
        public static Matrix4x4 SpotWorldToLight(Matrix4x4 worldToLocal, float spotAngle, float range)
        {
            // Exact Gallop0x50FBB03..0x50FBDD3. The seemingly inverted zero-range branch
            // exists in October bytes (0x50FBC96 je skip); do not 'fix' source behavior.
            float angle = spotAngle * Mathf.Deg2Rad * .5f;
            float sine = Mathf.Sin(angle), cosine = Mathf.Cos(angle);
            var cone = Matrix4x4.identity;
            if (!NativeEqual(sine, 0) && !NativeEqual(cosine, 0)) { cone.m32 = 2f / (sine / cosine); cone.m33 = 0; }
            var scale = Matrix4x4.identity;
            if (NativeEqual(range, 0)) scale.m00 = scale.m11 = scale.m22 = 1f / range;
            return (cone * scale) * worldToLocal;
        }
        public static void OffsetCascade(ref Matrix4x4 view, ref Matrix4x4 projection, LiveNativeShadowCascadeOffset data, int index)
        {
            // Main0x5119DC0: move inverse view in normalized right/up+world offset;
            // multiply projection m00,m11,m03,m13, preserving depth projection exactly.
            var inverse = view.inverse;
            Vector3 right = ((Vector3)inverse.GetColumn(0)).normalized;
            Vector3 up = ((Vector3)inverse.GetColumn(1)).normalized;
            Vector3 translation = (Vector3)inverse.GetColumn(3) + right * data.Right + up * data.Up + data.Offset(index);
            inverse.SetColumn(3, new Vector4(translation.x, translation.y, translation.z, inverse.m33));
            view = inverse.inverse;
            float scale = Mathf.Max(.000001f, data.Scale(index));
            projection.m00 *= scale; projection.m11 *= scale; projection.m03 *= scale; projection.m13 *= scale;
        }
    }
}
