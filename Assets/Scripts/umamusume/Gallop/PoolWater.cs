using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop
{
    /// <summary>
    /// October TypeDef1090. Material/plane behaviour is native; an explicitly bound
    /// PoolWaterRenderFeature replaces the game's global RenderingManager. No Camera.main,
    /// recursive Camera.Render, shader replacement, or wall-clock wave integration.
    /// </summary>
    [ExecuteInEditMode]
    public sealed class PoolWater : MonoBehaviour
    {
        public enum WaterMode { Simple = 0, Reflective = 1, Refractive = 2 }
        public struct RenderingParameter
        {
            public PoolWaterRenderPass RenderPass;
            public CommandBuffer CommandBuffer;
            public RenderTexture TargetRenderTexture;
        }

        public const float CLIP_PLANE_OFFSET_DEFAULT = 0.07f;
        public const float WATER_PLANE_OFFSET_Y_DEFAULT = -0.3f;
        public const float DISTANCE_FADE_BY_NEAR = 1;
        public const float DISTANCE_FADE_BY_FAR = 40;
        public const float DISTANCE_FADE_BY_ALPHA = 1;
        public const float WAVE_SCALE_DEFAULT = 0.02f;
        // Serialized spellings: dump.cs:40119-40141. Defaults: .ctor 0x3527760.
        public bool disablePixelLights = true;
        public int textureSize = 256;
        public FilterMode renderTextureFilterMode = FilterMode.Bilinear;
        [Range(1, 8)] public int renderTextureantiAliasing = 8;
        [Range(0, 16)] public int renderTextureAnisoLevel = 16;
        public float clipPlaneOffset = CLIP_PLANE_OFFSET_DEFAULT;
        public LayerMask reflectLayers = -1;
        public LayerMask refractLayers = -1;
        public float waterPlaneOffsetY = WATER_PLANE_OFFSET_Y_DEFAULT;
        public float outsideWaterRefractBias;
        public float insideWaterRefractBias;
        public float outsideBumpSpecular = 1;
        public float insideBumpSpecular = 1;
        public Color _ClearColor;
        public Color _outsideFarColor;
        public Color _insideFarColor;
        // Native float4 at RVA0x63C1F80, not a per-background substituted wave speed.
        public Vector4 waveSpeed = new Vector4(-7.46f, 4.06f, 3.24f, 3.72f);
        public float waveScale = WAVE_SCALE_DEFAULT;
        public float distanceFadeByNear = DISTANCE_FADE_BY_NEAR;
        public float distanceFadeByFar = DISTANCE_FADE_BY_FAR;
        public float distanceFadeByAlpha = DISTANCE_FADE_BY_ALPHA;

        public const string WaterModeTag = "WATERMODE";
        public const string RefractiveTag = "Refractive";
        public const string InsideKeyword = "WATER_INSIDE";
        public const string WaterLayerName = "Water";
        public const string CharacterLayerName = "CHAR";
        // October metadata literals25663/25664/15693 and InitializeLayerMask0x49EE460.
        static readonly int ReflectionBias = Shader.PropertyToID("_ReflectionBias");
        static readonly int BumpSpecular = Shader.PropertyToID("_BumpSpecular");
        static readonly int FarColor = Shader.PropertyToID("_WaterFarColor");
        static readonly int ReflectionTex = Shader.PropertyToID("_ReflectionTex");
        static readonly int RefractionTex = Shader.PropertyToID("_RefractionTex");
        static readonly int WaveOffset = Shader.PropertyToID("_WaveOffset");
        static readonly int WaveScale4 = Shader.PropertyToID("_WaveScale4");
        static readonly int AppTime = Shader.PropertyToID("_AppTime");
        // ShaderManager.PropertyId119/120/121, not names inferred from the C# fields.
        static readonly int FadeNear = Shader.PropertyToID("_DistanceAlphaFadeNear");
        static readonly int FadeFar = Shader.PropertyToID("_DistanceAlphaFadeFar");
        static readonly int FadeAlpha = Shader.PropertyToID("_DistanceAlphaFadeAlpha");

        PoolWaterMaterialLease materialLease;
        Renderer receiver;
        Camera baseCamera;
        PoolBgBase[] backgrounds = Array.Empty<PoolBgBase>();
        BgBeachSeaCompMat[] seaMaterials = Array.Empty<BgBeachSeaCompMat>();
        readonly HashSet<PoolBgBase> boundBackgrounds = new HashSet<PoolBgBase>();
        readonly HashSet<BgBeachSeaCompMat> boundSeaMaterials = new HashSet<BgBeachSeaCompMat>();
        RenderTexture reflectionTexture, refractionTexture;
        WaterMode hardwareWaterSupport = WaterMode.Refractive;
        readonly WaterMode waterMode = WaterMode.Refractive; // Native private, not serialized.
        string materialWaterMode = string.Empty;
        bool underWater, willRender, initialized;
        Vector3 calcPosition, calcNormal;

        public RenderTexture ReflectionTexture => reflectionTexture;
        public RenderTexture RefractionTexture => refractionTexture;
        public bool EnableRefractionCharLayer { get; set; } = true;
        public bool IsWillRender => willRender;
        public Camera BaseCamera => baseCamera;
        public Renderer Receiver => receiver;
        public Material ReceiverMaterial => materialLease?.Material;
        public bool IsInitialized => initialized;
        public bool IsUnderWater => underWater;
        public WaterMode EffectiveWaterMode => (WaterMode)Math.Min((int)waterMode, (int)hardwareWaterSupport);
        public Vector3 WaterPosition => calcPosition;
        public Vector3 WaterNormal => calcNormal;
        public string LastError { get; private set; }
        public int RenderCount { get; private set; }
        public bool LastRenderUsedReflection { get; private set; }
        public int LastRenderAntiAliasing { get; private set; }
        public int GetAntiAlias() => renderTextureantiAliasing;

        public void Initialize(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera), "PoolWater needs an explicit source camera.");
            if (initialized)
            {
                if (baseCamera != camera) throw new InvalidOperationException("Release this PoolWater before binding another source camera.");
                return;
            }
            try
            {
                EnsureMaterial();
                baseCamera = camera;
                initialized = true;
                CacheCompanions();
                UpdateMaterial(camera);
                LastError = null;
            }
            catch { ReleaseResources(); ReleaseCompanionResources(); throw; }
        }

        void Start()
        {
            // AssetBundle prefab assets themselves are borrowed data, never material owners.
            if (gameObject.scene.IsValid() && GetComponent<Renderer>()?.sharedMaterial != null)
                EnsureMaterial();
        }
        void OnEnable() { willRender = false; CacheCompanions(); }
        void CacheCompanions()
        {
            // OnEnable0x3525150: parent descendants for PoolBgBase; own descendants
            // for BgBeachSeaCompMat. Native GetComponentsInChildren excludes inactive.
            backgrounds = transform.parent != null
                ? transform.parent.GetComponentsInChildren<PoolBgBase>() : Array.Empty<PoolBgBase>();
            seaMaterials = GetComponentsInChildren<BgBeachSeaCompMat>();
            if (initialized) BindCompanions();
        }
        void BindCompanions()
        {
            foreach (var background in new List<PoolBgBase>(boundBackgrounds))
                if (background == null || Array.IndexOf(backgrounds, background) < 0)
                {
                    if (background != null) background.UnbindWater(this);
                    boundBackgrounds.Remove(background);
                }
            foreach (var sea in new List<BgBeachSeaCompMat>(boundSeaMaterials))
                if (sea == null || Array.IndexOf(seaMaterials, sea) < 0)
                {
                    if (sea != null) sea.UnbindWater(this);
                    boundSeaMaterials.Remove(sea);
                }
            foreach (var background in backgrounds) if (background != null && !boundBackgrounds.Contains(background))
            { background.BindWater(this); boundBackgrounds.Add(background); }
            foreach (var sea in seaMaterials) if (sea != null && !boundSeaMaterials.Contains(sea))
            { sea.BindWater(this); boundSeaMaterials.Add(sea); }
        }
        void EnsureMaterial()
        {
            if (materialLease != null)
            {
                materialLease.AssertCurrent();
                return;
            }
            receiver = GetComponent<Renderer>();
            materialLease = PoolWaterMaterialLease.Acquire(receiver);
            UpdateWaterMode();
            UpdateWaves();
        }
        void UpdateWaterMode() => materialWaterMode = ReceiverMaterial.GetTag(WaterModeTag, false);

        public void UpdateMaterial(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (initialized && camera != baseCamera)
                throw new InvalidOperationException("An unrelated camera cannot update this PoolWater.");
            EnsureMaterial();
            // 0x3527110 preserves this order: support uses the cached tag, then sea
            // selection, then side change refreshes the tag, then own material upload.
            hardwareWaterSupport = receiver != null && materialWaterMode == RefractiveTag
                ? WaterMode.Refractive : WaterMode.Simple;
            foreach (var sea in seaMaterials) if (sea != null) sea.UpdateMaterial(camera);
            CalculateWaterPlane(transform.position, transform.up, waterPlaneOffsetY,
                camera.transform.position, out calcPosition, out calcNormal, out bool nextUnderWater);
            if (underWater != nextUnderWater)
            {
                UpdateWaterMode();
                foreach (var background in backgrounds) if (background != null) background.SetUnderWater(nextUnderWater);
            }
            underWater = nextUnderWater;
            ApplyMaterial(ReceiverMaterial);
            UpdateWaves();
        }

        // 0x3524310: these are material writes (not global shader values). No
        // HasProperty gate: some authored uniforms are absent from Shader.Properties.
        public void ApplyMaterial(Material material)
        {
            if (material == null) throw new ArgumentNullException(nameof(material));
            material.SetTexture(ReflectionTex, reflectionTexture);
            material.SetTexture(RefractionTex, refractionTexture);
            material.SetFloat(FadeNear, distanceFadeByNear);
            material.SetFloat(FadeFar, distanceFadeByFar);
            material.SetFloat(FadeAlpha, distanceFadeByAlpha);
            if (underWater) material.EnableKeyword(InsideKeyword); else material.DisableKeyword(InsideKeyword);
            material.SetFloat(ReflectionBias, underWater ? insideWaterRefractBias : outsideWaterRefractBias);
            material.SetFloat(BumpSpecular, underWater ? insideBumpSpecular : outsideBumpSpecular);
            material.SetColor(FarColor, underWater ? _insideFarColor : _outsideFarColor);
        }
        void Update() { if (materialLease != null && materialLease.IsCurrent) UpdateWaves(); }
        void UpdateWaves()
        {
            CalculateWaves(waveScale, waveSpeed, out var scale, out var offset);
            ReceiverMaterial.SetVector(WaveOffset, offset);
            ReceiverMaterial.SetVector(WaveScale4, scale);
        }
        public static void CalculateWaves(float scale, Vector4 speed, out Vector4 scale4, out Vector4 offset)
        {
            // 0x35275F0. No Time.time, modulo or integration despite the offset field name.
            scale4 = new Vector4(scale, scale, scale * 0.4f, scale * 0.45f);
            offset = new Vector4(scale4.x * speed.x, scale4.y * speed.y, scale4.z * speed.z, scale4.w * speed.w);
        }
        public void SetCurrentTime(float time)
        {
            if (float.IsNaN(time) || float.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(time));
            EnsureMaterial();
            ReceiverMaterial.SetFloat(AppTime, time); // 0x3526D20, ShaderManager property68.
        }
        public static void CalculateWaterPlane(Vector3 position, Vector3 up, float offsetY, Vector3 cameraPosition,
            out Vector3 point, out Vector3 normal, out bool isUnderWater)
        {
            point = position;
            point.y += offsetY; // World Y, not transform.up * offsetY (0x3524BD0).
            isUnderWater = Vector3.Dot(point - cameraPosition, up) > 0;
            normal = isUnderWater ? -up : up;
        }
        public static int ResolveWaterMask()
        {
            int layer = LayerMask.NameToLayer(WaterLayerName);
            if (layer < 0) throw new InvalidOperationException("The native Water layer is not mapped in this project.");
            return 1 << layer;
        }
        public static bool CheckCullingCamera(ref RenderingData renderingData)
            => renderingData.cameraData.camera != null && (renderingData.cameraData.camera.cullingMask & ResolveWaterMask()) != 0;
        public bool IsEnableRenderReflection(ref RenderingData renderingData)
            => EffectiveWaterMode >= WaterMode.Reflective && underWater && CheckCullingCamera(ref renderingData);
        public bool IsEnableRenderRefraction(ref RenderingData renderingData)
            => EffectiveWaterMode >= WaterMode.Refractive && CheckCullingCamera(ref renderingData);
        public bool CanRender(Camera camera) => initialized && camera != null && camera == baseCamera
            && isActiveAndEnabled && receiver != null && receiver.enabled && !receiver.forceRenderingOff
            && receiver.gameObject.activeInHierarchy && (camera.cullingMask & (1 << receiver.gameObject.layer)) != 0;
        public void ResetWillRenderObject() => willRender = false;
        public void OnWillRenderObject()
        {
            // The native singleton uses its main camera. Do not let an editor/overlay
            // camera change the bound replay's material state or allocate its outputs.
            if (Camera.current == baseCamera && CanRender(baseCamera)) willRender = true;
        }
        internal bool PrepareForCamera(Camera camera, Vector2Int screenSize, Plane[] sourcePlanes)
        {
            willRender = false;
            if (!CanRender(camera) || (camera.cullingMask & ResolveWaterMask()) == 0
                || !GeometryUtility.TestPlanesAABB(sourcePlanes, receiver.bounds)) return false;
            // Viewer nomination is explicitly source-camera-scoped rather than depending
            // on a previous frame's global OnWillRenderObject/RenderingManager state.
            UpdateMaterial(camera);
            if (EffectiveWaterMode == WaterMode.Simple) return false;
            EnsureRenderTextures(screenSize);
            willRender = true;
            ApplyMaterial(ReceiverMaterial);
            return reflectionTexture != null && refractionTexture != null;
        }
        public static int CalculateCullingMask(int sourceMask, int authoredMask, int waterMask,
            bool includeCharacters, int? characterMask = null)
        {
            if (!includeCharacters && !characterMask.HasValue)
                throw new InvalidOperationException("Far-sea refraction needs an explicitly mapped native CHAR layer; no guessed layer exclusion.");
            int excluded = waterMask | (includeCharacters ? 0 : characterMask.Value);
            return sourceMask & authoredMask & ~excluded;
        }
        internal int GetCullingMask(Camera camera, bool reflection, int? characterMask)
            => CalculateCullingMask(camera.cullingMask, reflection ? reflectLayers.value : refractLayers.value,
                ResolveWaterMask(), reflection || EnableRefractionCharLayer, characterMask);

        public static Vector2Int CalculateTextureSize(Vector2Int screen, int size)
        {
            if (screen.x <= 0 || screen.y <= 0 || size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            float height = (float)screen.y * ((float)size / screen.x);
            if (height < 1 || height >= int.MaxValue || float.IsInfinity(height))
                throw new InvalidOperationException("Authored PoolWater size produces an invalid target height.");
            return new Vector2Int(size, (int)height); // 0x3524850: truncate; unlike mirrors, no extra row.
        }
        public void EnsureRenderTextures(Vector2Int screenSize)
        {
            if (textureSize <= 0) return; // 0x3524CE0 explicitly refuses a rebuild in this case.
            var size = CalculateTextureSize(screenSize, textureSize);
            if (size.x > SystemInfo.maxTextureSize || size.y > SystemInfo.maxTextureSize)
                throw new NotSupportedException("Authored PoolWater resolution exceeds the device limit.");
            if (EffectiveWaterMode >= WaterMode.Reflective && NeedsTexture(reflectionTexture))
                CreateTexture(ref reflectionTexture, size, "__WaterReflection");
            if (EffectiveWaterMode >= WaterMode.Refractive && NeedsTexture(refractionTexture))
                CreateTexture(ref refractionTexture, size, "__WaterRefraction");
        }
        bool NeedsTexture(RenderTexture texture) => texture == null || !texture.IsCreated()
            || texture.width != textureSize || texture.filterMode != renderTextureFilterMode || texture.anisoLevel != renderTextureAnisoLevel;
        // Native rebuild predicate only compares width/filter/aniso, not height or AA.
        // IsCreated adds device-loss recovery; MSAA belongs to the temporary draw target.
        void CreateTexture(ref RenderTexture texture, Vector2Int size, string name)
        {
            ReleaseTexture(ref texture);
            texture = new RenderTexture(size.x, size.y, 0)
            {
                name = name, hideFlags = HideFlags.DontSave, autoGenerateMips = false,
                useMipMap = false, filterMode = renderTextureFilterMode, anisoLevel = renderTextureAnisoLevel
            };
            if (!texture.Create()) { ReleaseTexture(ref texture); throw new InvalidOperationException("PoolWater render texture allocation failed."); }
        }
        public static Matrix4x4 CalculateReflectionMatrix(Vector3 normal, Vector3 point, float offset)
        {
            float d = -Vector3.Dot(normal, point) - offset;
            var m = Matrix4x4.identity;
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++) m[row, col] = (row == col ? 1f : 0f) - 2f * normal[row] * normal[col];
                m[row, 3] = -2f * d * normal[row];
            }
            return m; // 0x3524530 / inlined into 0x35252A0.
        }
        public static Vector4 CameraSpacePlane(Matrix4x4 view, Vector3 point, Vector3 normal, float offset, float sideSign)
        {
            Vector3 p = view.MultiplyPoint(point + normal * offset);
            Vector3 n = view.MultiplyVector(normal).normalized * sideSign;
            return new Vector4(n.x, n.y, n.z, -Vector3.Dot(p, n)); // 0x3524650.
        }
        public static void CalculateCameraMatrices(Camera source, Vector3 point, Vector3 normal, float offset,
            bool reflection, out Matrix4x4 view, out Matrix4x4 projection)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            view = source.worldToCameraMatrix;
            if (reflection) view *= CalculateReflectionMatrix(normal, point, offset);
            projection = source.CalculateObliqueMatrix(CameraSpacePlane(view, point, normal, offset, reflection ? 1 : -1));
            if (reflection)
            {
                // 0x35252A0 recalculates only [0]/[5] after CalculateObliqueMatrix,
                // using SOURCE FOV/aspect, including the native arithmetic order.
                float cotangent = 1f / Mathf.Tan(source.fieldOfView * Mathf.PI / 180f * 0.5f);
                projection[0] = cotangent / source.aspect;
                projection[5] = cotangent;
            }
        }
        public void OnRenderReflection(ref RenderingParameter parameter, ScriptableRenderContext context, ref RenderingData data)
        {
            if (IsEnableRenderReflection(ref data)) RequirePass(parameter).DrawWater(this, true, ref parameter, context, ref data);
        }
        public void OnRenderRefraction(ref RenderingParameter parameter, ScriptableRenderContext context, ref RenderingData data)
        {
            if (IsEnableRenderRefraction(ref data)) RequirePass(parameter).DrawWater(this, false, ref parameter, context, ref data);
        }
        static PoolWaterRenderPass RequirePass(RenderingParameter parameter)
            => parameter.RenderPass ?? throw new ArgumentException("PoolWater needs its camera-bound render pass.");
        internal void CompleteRender(bool reflected, int antiAliasing)
        {
            LastError = null; LastRenderUsedReflection = reflected; LastRenderAntiAliasing = antiAliasing; RenderCount++;
        }
        internal void Fail(string error) { LastError = error; ReleaseRenderTextures(); }
        public void ReleaseRenderTextures()
        {
            ReleaseTexture(ref reflectionTexture);
            ReleaseTexture(ref refractionTexture);
            willRender = false;
            if (materialLease != null && materialLease.IsCurrent)
            {
                ReceiverMaterial.SetTexture(ReflectionTex, null);
                ReceiverMaterial.SetTexture(RefractionTex, null);
            }
        }
        static void ReleaseTexture(ref RenderTexture texture)
        {
            if (texture != null) { texture.Release(); CoreUtils.Destroy(texture); }
            texture = null;
        }
        public void ReleaseResources()
        {
            ReleaseRenderTextures();
            materialLease?.Dispose(); materialLease = null;
            ReleaseCompanionResources();
            receiver = null; baseCamera = null; initialized = false; underWater = false;
            hardwareWaterSupport = WaterMode.Refractive; materialWaterMode = string.Empty;
        }
        internal void ReleaseCompanionResources()
        {
            // Parent-scoped PoolBgBase can be shared by multiple water surfaces.
            // Detach THIS binding only; the companion owns its last-user release.
            foreach (var sea in boundSeaMaterials) if (sea != null) sea.UnbindWater(this);
            foreach (var background in boundBackgrounds) if (background != null) background.UnbindWater(this);
            boundSeaMaterials.Clear(); boundBackgrounds.Clear();
        }
        void OnDisable() => ReleaseRenderTextures(); // Native 0x3524E60 retains the material until destroy.
        void OnDestroy() => ReleaseResources();
    }

    // RenderUtils.GetMaterial0x50D7150 returns the SAME renderer.material to multiple
    // native components. Viewer reference counting reproduces sharing while restoring
    // the borrowed first slot only when the last owner leaves. Other slots are untouched.
    internal sealed class PoolWaterMaterialLease : IDisposable
    {
        sealed class Entry { internal Renderer Renderer; internal Material Original, Owned; internal int Users; }
        static readonly Dictionary<Renderer, Entry> entries = new Dictionary<Renderer, Entry>();
        Entry entry;
        public Material Material => entry?.Owned;
        public bool IsCurrent => entry != null && entry.Renderer != null && entry.Owned != null && entry.Renderer.sharedMaterial == entry.Owned;
        PoolWaterMaterialLease(Entry state) { entry = state; state.Users++; }
        public static PoolWaterMaterialLease Acquire(Renderer renderer)
        {
            if (renderer == null || renderer.sharedMaterial == null)
                throw new InvalidOperationException("Native water behaviour requires a Renderer with an authored first material.");
            if (!entries.TryGetValue(renderer, out var state))
            {
                state = new Entry { Renderer = renderer, Original = renderer.sharedMaterial };
                state.Owned = new Material(state.Original) { name = state.Original.name, hideFlags = HideFlags.DontSave };
                renderer.sharedMaterial = state.Owned;
                entries.Add(renderer, state);
            }
            if (renderer.sharedMaterial != state.Owned)
                throw new InvalidOperationException("Another owner replaced the native water material; release its existing leases before rebinding.");
            return new PoolWaterMaterialLease(state);
        }
        public void AssertCurrent()
        {
            if (!IsCurrent) throw new InvalidOperationException("The native water material lease is no longer current.");
        }
        public static void CopyMaterial(Material source, Material destination)
        {
            if (source == null || destination == null) throw new InvalidOperationException("An authored water material template is missing.");
            destination.name = source.name;
            if (destination.shader != source.shader) destination.shader = source.shader;
            destination.CopyPropertiesFromMaterial(source); // RenderUtils.CopyMaterial0x50D5220.
        }
        public void Dispose()
        {
            var state = entry;
            if (state == null) return;
            entry = null;
            if (--state.Users != 0) return;
            entries.Remove(state.Renderer);
            if (state.Renderer != null && state.Renderer.sharedMaterial == state.Owned)
                state.Renderer.sharedMaterial = state.Original;
            CoreUtils.Destroy(state.Owned);
            state.Owned = null;
        }
    }
}
