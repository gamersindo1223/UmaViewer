using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    public struct LiveNativeEyeReflectionState
    {
        public bool Enabled;
        public Vector3 WorldPosition;
        public Quaternion WorldRotation;
        public float LocalScale;
        public float Roll, FieldOfView, NearClipPlane, FarClipPlane, Power;
        public int CullingMask;
        public Texture MaskTexture;
    }

    // EyeReflection0x508EEF0 and EyeReflectionController0x508E490; the owner creates
    // its real capture camera/RT and publishes to the exact native Eye material slot.
    public sealed class LiveNativeEyeReflection : IDisposable
    {
        readonly LiveLoadedModelParts parts;
        readonly LiveModelMaterialSlot eyeSlot;
        readonly Material material;
        readonly Shader originalShader, reflectionShader;
        readonly int originalQueue;
        readonly Texture originalTexture, originalMask;
        readonly Vector4 originalUv;
        readonly float originalRate;
        readonly bool hadReflectionProperties;
        readonly GameObject cameraObject;
        readonly RenderTexture ownedTexture;
        Texture currentTexture, currentMask;
        Vector4 currentUv;
        float currentRate;
        bool disposed, requestedEnabled, highResolution;
        LiveNativeEyeReflectionState state;
        public LiveNativeEyeReflectionState State
        {
            get
            {
                var result = state;
                if (Camera != null)
                {
                    result.WorldPosition = Camera.transform.position; result.WorldRotation = Camera.transform.rotation;
                    result.LocalScale = Camera.transform.localScale.x; result.FieldOfView = Camera.fieldOfView;
                    result.NearClipPlane = Camera.nearClipPlane; result.FarClipPlane = Camera.farClipPlane;
                    result.CullingMask = Camera.cullingMask;
                }
                return result;
            }
        }
        public Camera Camera { get; }
        public RenderTexture OwnedTexture => ownedTexture;
        public bool IsHighResolution => highResolution;
        public bool IsDisposed => disposed;

        public static int TextureSize(int rate) => 64 * Mathf.Clamp(rate, 1, 16); // InitializeEyeReflection0x56564D0.
        public static Vector4 PackedUv(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            // ChangeTexture0x508EC5D..ED1D center-crops the longer axis. Layout is
            // (offsetU,offsetV,scaleU,scaleV), not the common texture-ST ordering.
            if (width > height) { float scale = (float)height / width; return new Vector4((1f - scale) * .5f, 0f, scale, 1f); }
            float verticalScale = (float)width / height;
            return new Vector4(0f, (1f - verticalScale) * .5f, 1f, verticalScale);
        }

        public LiveNativeEyeReflection(LiveLoadedModelParts parts, int textureSizeRate, LiveNativeModelLayerMap layers,
            LiveNativeShaderLibrary shaders = null)
        {
            this.parts = parts ?? throw new ArgumentNullException(nameof(parts));
            if (parts.IsDisposed || !parts.Materials.IsAlive || textureSizeRate <= 0) throw new ArgumentOutOfRangeException(nameof(textureSizeRate));
            if (layers == null) throw new ArgumentNullException(nameof(layers));
            eyeSlot = parts.Materials.Slots.SingleOrDefault(slot => slot.Role == LiveModelMaterialRole.Eye)
                ?? throw new InvalidOperationException("Native eye-reflection requires one identified Eye material slot.");
            material = parts.Materials.MaterialFor(eyeSlot);
            originalShader = material.shader; originalQueue = material.renderQueue;
            hadReflectionProperties = material.HasProperty("_ReflectionTex");
            if (hadReflectionProperties)
            {
                originalTexture = material.GetTexture("_ReflectionTex"); originalMask = material.GetTexture("_ReflectionMask");
                originalUv = material.GetVector("_ReflectionOffsetScaleUV"); originalRate = material.GetFloat("_ReflectionRate");
            }
            reflectionShader = (shaders ?? new LiveNativeShaderLibrary(Array.Empty<Shader>())).Require("Gallop/3D/Chara/ToonEye/TRef");
            try
            {
                int size = TextureSize(textureSizeRate);
                // EyeReflection.Context declares depth24, but OnInitialize0x508EFBD
                // actually invokes RenderTexture(width,height,0); preserve that call.
                ownedTexture = new RenderTexture(size, size, 0) { name = "NativeEyeReflection", autoGenerateMips = false };
                if (!ownedTexture.Create()) throw new InvalidOperationException("Native eye-reflection render texture allocation failed.");
                cameraObject = new GameObject("EyeReflection");
                // Native AddEyeReflectionComponent(null parentName) creates an unparented
                // camera. Explicit lifetime, not an arbitrary head-relative transform.
                Camera = cameraObject.AddComponent<Camera>();
                Camera.enabled = false; Camera.nearClipPlane = .1f; Camera.farClipPlane = 1000f;
                Camera.fieldOfView = 35f; Camera.depth = -200f; Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = Color.black; Camera.cullingMask = layers.GraphicMask(7, 2, 3);
                Camera.targetTexture = ownedTexture; Camera.allowMSAA = true;
                state = new LiveNativeEyeReflectionState { WorldRotation = Quaternion.identity, LocalScale = 1f,
                    FieldOfView = 35f, NearClipPlane = .1f, FarClipPlane = 1000f, CullingMask = Camera.cullingMask };
                currentTexture = ownedTexture; currentUv = new Vector4(0, 0, 1, 1); currentRate = 0f;
                material.shader = reflectionShader; material.renderQueue = originalQueue;
                Publish(true);
            }
            catch { Dispose(); throw; }
        }
        bool Alive()
        {
            if (disposed) return false;
            if (parts.IsDisposed) { Dispose(); return false; }
            if (parts.Materials.MaterialFor(eyeSlot) != material) throw new InvalidOperationException("Native eye material lease changed.");
            return true;
        }
        public void Apply(LiveNativeEyeReflectionState state)
        {
            if (!Alive()) return;
            this.state = state;
            requestedEnabled = state.Enabled && state.Power > 0f;
            currentRate = requestedEnabled ? state.Power : 0f;
            if (requestedEnabled) currentMask = state.MaskTexture; // Native inactive branch retains the previous mask.
            Camera.transform.SetPositionAndRotation(state.WorldPosition, state.WorldRotation);
            Camera.transform.localScale = Vector3.one * state.LocalScale;
            Camera.fieldOfView = state.FieldOfView; Camera.nearClipPlane = state.NearClipPlane;
            Camera.farClipPlane = state.FarClipPlane; Camera.cullingMask = state.CullingMask;
            Camera.enabled = requestedEnabled && !highResolution;
            Publish(true);
        }
        public void ChangeTexture(RenderTexture texture)
        {
            if (texture == null) throw new ArgumentNullException(nameof(texture));
            if (!Alive()) return;
            currentTexture = texture; currentUv = PackedUv(texture.width, texture.height); highResolution = true;
            Camera.enabled = false;
            Publish(true);
        }
        public void ReturnTexture()
        {
            if (!Alive()) return;
            currentTexture = ownedTexture; currentUv = new Vector4(0, 0, 1, 1); highResolution = false;
            Camera.enabled = requestedEnabled;
            Publish(true);
        }
        public void Publish(bool includeTextures = false)
        {
            if (disposed || material == null) return;
            // Source effect selection may change other material properties; never clone or
            // rebuild it. This owner changes only its reflection properties and its shader.
            material.SetFloat("_ReflectionRate", currentRate);
            if (includeTextures)
            {
                material.SetTexture("_ReflectionTex", currentTexture);
                material.SetTexture("_ReflectionMask", currentMask);
                material.SetVector("_ReflectionOffsetScaleUV", currentUv);
            }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (Camera != null) { Camera.enabled = false; Camera.targetTexture = null; }
            if (material != null && material.shader == reflectionShader)
            {
                if (hadReflectionProperties)
                {
                    if (material.GetTexture("_ReflectionTex") == currentTexture) material.SetTexture("_ReflectionTex", originalTexture);
                    if (material.GetTexture("_ReflectionMask") == currentMask) material.SetTexture("_ReflectionMask", originalMask);
                    if (material.GetVector("_ReflectionOffsetScaleUV") == currentUv) material.SetVector("_ReflectionOffsetScaleUV", originalUv);
                    if (material.GetFloat("_ReflectionRate") == currentRate) material.SetFloat("_ReflectionRate", originalRate);
                }
                material.shader = originalShader; material.renderQueue = originalQueue;
            }
            if (ownedTexture != null) { ownedTexture.Release(); DestroyOwned(ownedTexture); }
            DestroyOwned(cameraObject);
        }
        static void DestroyOwned(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }
}
