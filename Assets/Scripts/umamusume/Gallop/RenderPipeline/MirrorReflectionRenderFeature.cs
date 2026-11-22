using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Camera-scoped URP14 adapter for October MirrorReflection. Direct recull/draw, not a
    /// recursive camera render. Install mutates only the runtime renderer's feature list.
    /// </summary>
    public sealed class MirrorReflectionRenderFeature : ScriptableRendererFeature
    {
        public const string SimpleCasterLightMode = "SimpleMirrorCaster";
        public const string NormalCasterLightMode = "UniversalForward";
        public const string NativeBlurShaderName = "Hidden/FastBlurCustom";
        private static readonly PropertyInfo FeaturesProperty = typeof(ScriptableRenderer).GetProperty(
            "rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);
        private readonly List<MirrorReflection> _mirrors = new List<MirrorReflection>();
        private readonly List<Renderer> _casters = new List<Renderer>();
        private readonly Dictionary<MirrorReflection, string> _warnings = new Dictionary<MirrorReflection, string>();
        private List<ScriptableRendererFeature> _installedFeatures;
        private Camera _source;
        private bool _hasCasterInventory;
        private Material _blurMaterial;
        private Action<string> _warn;
        private MirrorPass _pass;
        public Camera TargetCamera => _source;
        public bool IsInstalled => _source != null && _pass != null && _installedFeatures != null && _installedFeatures.Contains(this);
        public bool IsInstalledOn(ScriptableRenderer renderer) => IsInstalled && renderer != null
            && ReferenceEquals(_installedFeatures, FeaturesProperty?.GetValue(renderer));
        public bool AppliesTo(Camera camera) => _source != null && camera == _source;

        public static MirrorReflectionRenderFeature Install(Camera camera, IEnumerable<MirrorReflection> mirrors,
            Action<string> warn, Shader nativeBlurShader = null)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (mirrors == null) throw new ArgumentNullException(nameof(mirrors));
            var renderer = camera.GetUniversalAdditionalCameraData().scriptableRenderer;
            var features = renderer != null ? FeaturesProperty?.GetValue(renderer) as List<ScriptableRendererFeature> : null;
            if (features == null)
            {
                warn?.Invoke("MirrorReflection requires the URP14 runtime feature list; no reflection substitute installed.");
                return null;
            }
            foreach (var feature in features)
                if (feature is MirrorReflectionRenderFeature mirrorFeature && mirrorFeature.TargetCamera == camera)
                    throw new InvalidOperationException("This camera already owns a mirror reflection feature.");
            var result = CreateInstance<MirrorReflectionRenderFeature>();
            result.name = "Native mirror reflections (" + camera.name + ")";
            result.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                result._source = camera;
                result._warn = warn;
                result.SetMirrors(mirrors);
                result.SetBlurShader(nativeBlurShader);
                result.Create();
                features.Add(result);
                result._installedFeatures = features;
                return result;
            }
            catch { result.Uninstall(); throw; }
        }
        public void SetMirrors(IEnumerable<MirrorReflection> mirrors)
        {
            if (mirrors == null) throw new ArgumentNullException(nameof(mirrors));
            _mirrors.Clear();
            foreach (var mirror in mirrors) if (mirror != null && !_mirrors.Contains(mirror)) _mirrors.Add(mirror);
            _warnings.Clear();
        }
        /// <summary>Explicit complete stage/character candidate inventory from the session, not a scene-wide search.</summary>
        public void SetCasterRenderers(IEnumerable<Renderer> renderers)
        {
            if (renderers == null) throw new ArgumentNullException(nameof(renderers));
            _casters.Clear();
            foreach (var renderer in renderers) if (renderer != null && !_casters.Contains(renderer)) _casters.Add(renderer);
            _hasCasterInventory = true;
            _warnings.Clear();
        }
        public void SetBlurShader(Shader shader)
        {
            if (shader != null && (shader.name != NativeBlurShaderName || !shader.isSupported || shader.passCount < 3))
                throw new ArgumentException("Mirror blur requires the supported native MobileBlurCustom (Hidden/FastBlurCustom) shader, passes 0/1/2.", nameof(shader));
            CoreUtils.Destroy(_blurMaterial);
            _blurMaterial = shader != null ? CoreUtils.CreateEngineMaterial(shader) : null;
            _warnings.Clear(); // Borrowed Shader itself is never destroyed.
        }
        public static bool HasLightMode(Material material, string lightMode)
        {
            if (material == null || material.shader == null || !material.shader.isSupported
                || !material.GetShaderPassEnabled(lightMode)) return false;
            var tag = new ShaderTagId("LightMode");
            var requested = new ShaderTagId(lightMode);
            for (int i = 0; i < material.passCount; i++)
                if (material.shader.FindPassTagValue(i, tag) == requested) return true;
            return false;
        }
        public static Vector2Int CalculateBlurSize(Vector2Int size, int downsample)
        {
            // BlurOptimizePass 0x50FFD80: arithmetic shift, not a linear resolution divisor.
            if (downsample < 0 || downsample > 30) throw new ArgumentOutOfRangeException(nameof(downsample));
            var result = new Vector2Int(size.x >> downsample, size.y >> downsample);
            if (result.x <= 0 || result.y <= 0) throw new InvalidOperationException("Mirror blur downsample produces a zero-size native target.");
            return result;
        }
        public override void Create() { _pass = _source != null ? new MirrorPass(this) : null; }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_pass == null || !AppliesTo(renderingData.cameraData.camera) || _mirrors.Count == 0) return;
            renderer.EnqueuePass(_pass);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            if (_pass != null && AppliesTo(renderingData.cameraData.camera))
                _pass.SetSource(renderer.cameraColorTargetHandle, renderer.cameraDepthTargetHandle);
        }
        public void Uninstall()
        {
            _installedFeatures?.Remove(this);
            _installedFeatures = null;
            Dispose();
            CoreUtils.Destroy(this);
        }
        protected override void Dispose(bool disposing)
        {
            // URP disposes while iterating features: don't remove from its list here.
            foreach (var mirror in _mirrors) if (mirror != null) mirror.RemakeMirrorTexture();
            _mirrors.Clear(); _casters.Clear(); _warnings.Clear();
            CoreUtils.Destroy(_blurMaterial); _blurMaterial = null;
            _source = null; _pass = null; _warn = null;
        }
        private void OnDestroy() => Dispose(true);
        private void Fail(MirrorReflection mirror, string message)
        {
            mirror.Fail(message);
            if (_warnings.TryGetValue(mirror, out var previous) && previous == message) return;
            _warnings[mirror] = message;
            _warn?.Invoke("Mirror '" + mirror.name + "': " + message);
        }
        private bool ValidateCasters(MirrorReflection mirror, Plane[] planes)
        {
            if (!_hasCasterInventory) throw new InvalidOperationException("Caster inventory was not bound; call SetCasterRenderers with the complete stage/character renderers (empty is valid).");
            string mode = mirror.IsSimpleMirror ? SimpleCasterLightMode : NormalCasterLightMode;
            bool hasPass = false;
            foreach (var renderer in _casters)
            {
                if (renderer == null || !renderer.enabled || renderer.forceRenderingOff || !renderer.gameObject.activeInHierarchy
                    || renderer.gameObject == mirror.gameObject || (mirror.CullingMask & (1 << renderer.gameObject.layer)) == 0
                    || !GeometryUtility.TestPlanesAABB(planes, renderer.bounds)) continue;
                foreach (var material in renderer.sharedMaterials)
                {
                    if (material == null || material.shader == null || !material.shader.isSupported)
                        throw new NotSupportedException("Visible caster has a null/unsupported material or shader; native bindings are incomplete.");
                    hasPass |= HasLightMode(material, mode);
                }
            }
            // Native DrawRenderers skips supported materials without this LightMode. A complete
            // inventory with no matches is a valid cleared reflection, not an unsupported option.
            return hasPass;
        }

        private sealed class MirrorPass : ScriptableRenderPass
        {
            private readonly MirrorReflectionRenderFeature _owner;
            private RTHandle _sourceColor, _sourceDepth;
            private readonly Plane[] _planes = new Plane[6];
            private static readonly int InvertId = Shader.PropertyToID("_GlobalInvertCulling");
            private static readonly int BlurParameterId = Shader.PropertyToID("_Parameter");
            private static readonly int BlurA = Shader.PropertyToID("_UmaMirrorBlurA");
            private static readonly int BlurB = Shader.PropertyToID("_UmaMirrorBlurB");
            public MirrorPass(MirrorReflectionRenderFeature owner)
            {
                _owner = owner;
                renderPassEvent = RenderPassEvent.BeforeRenderingOpaques; // Native custom reflection setup event 250.
            }
            public void SetSource(RTHandle color, RTHandle depth) { _sourceColor = color; _sourceDepth = depth; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_sourceColor == null || _sourceDepth == null) return;
                foreach (var mirror in _owner._mirrors)
                {
                    if (mirror == null || !mirror.CanRender(renderingData.cameraData.camera)) continue;
                    try
                    {
                        if (renderingData.cameraData.camera.stereoEnabled || renderingData.cameraData.camera.allowDynamicResolution
                            || renderingData.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                            throw new NotSupportedException("Mirror XR/dynamic-resolution/array targets are not implemented by this camera-scoped adapter.");
                        if (renderingData.cameraData.antialiasing == AntialiasingMode.TemporalAntiAliasing)
                            throw new NotSupportedException("Mirror temporal-AA jitter/history is not implemented by this adapter.");
                        if (!mirror.Prepare(renderingData.cameraData.cameraTargetDescriptor)) continue;
                        if (mirror.IsEnableBlur && _owner._blurMaterial == null)
                            throw new NotSupportedException("Native mirror blur is enabled but the borrowed MobileBlurCustom shader is missing; no substitute blur applied.");
                        if (mirror.IsEnableBlur) CalculateBlurSize(new Vector2Int(mirror.ReflectionTexture.width, mirror.ReflectionTexture.height), mirror.BlurDownSample);
                        GeometryUtility.CalculateFrustumPlanes(mirror.MirrorCamera.cullingMatrix, _planes);
                        bool hasCasters = _owner.ValidateCasters(mirror, _planes);
                        if (hasCasters && !mirror.IsSimpleMirror && (renderingData.shadowData.supportsMainLightShadows || renderingData.shadowData.supportsAdditionalLightShadows))
                            throw new NotSupportedException("Normal mirror requires independent reflected shadow rendering; source-camera shadow maps are not a faithful substitute.");
                        DrawMirror(context, ref renderingData, mirror, hasCasters);
                        mirror.CompleteRender(hasCasters);
                        _owner._warnings.Remove(mirror);
                    }
                    catch (Exception error) { _owner.Fail(mirror, error.Message); }
                }
            }
            private void DrawMirror(ScriptableRenderContext context, ref RenderingData source, MirrorReflection mirror, bool hasCasters)
            {
                var camera = mirror.MirrorCamera;
                if (!camera.TryGetCullingParameters(false, out var parameters))
                    throw new InvalidOperationException("The reflected camera could not supply culling parameters.");
                parameters.cullingMatrix = camera.cullingMatrix;
                parameters.origin = camera.transform.position;
                parameters.cullingOptions &= ~(CullingOptions.OcclusionCull | CullingOptions.NeedsReflectionProbes);
                var cull = context.Cull(ref parameters); // 0x3DDFEC0: reflected cull, never reuse source results.
                var reflected = source;
                reflected.cullResults = cull;
                reflected.cameraData.camera = camera;
                if (hasCasters) RemapLightIndices(ref source, ref reflected, mirror.IsSimpleMirror);
                var cmd = CommandBufferPool.Get("MirrorReflection.Native");
                bool scratch = false;
                try
                {
                    context.SetupCameraProperties(camera);
                    cmd.SetRenderTarget(new RenderTargetIdentifier(mirror.ReflectionTexture), new RenderTargetIdentifier(mirror.DepthTexture));
                    cmd.SetViewport(new Rect(0, 0, mirror.ReflectionTexture.width, mirror.ReflectionTexture.height));
                    cmd.ClearRenderTarget(true, true, mirror.ClearColor);
                    cmd.SetInvertCulling(true);
                    cmd.SetGlobalFloat(InvertId, 1); // Gallop SetInvertCullingPass 0x5139F40.
                    SetCameraGlobals(cmd, camera, camera.worldToCameraMatrix, camera.projectionMatrix,
                        GL.GetGPUProjectionMatrix(camera.projectionMatrix, true), mirror.ReflectionTexture.width,
                        mirror.ReflectionTexture.height, mirror.ReflectionTexture.width, mirror.ReflectionTexture.height,
                        SystemInfo.graphicsUVStartsAtTop);
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    if (hasCasters)
                    {
                        var tag = new ShaderTagId(mirror.IsSimpleMirror ? SimpleCasterLightMode : NormalCasterLightMode);
                        var opaque = CreateDrawingSettings(tag, ref reflected, SortingCriteria.CommonOpaque);
                        var transparent = CreateDrawingSettings(tag, ref reflected, SortingCriteria.CommonTransparent);
                        var opaqueFilter = new FilteringSettings(RenderQueueRange.opaque, mirror.CullingMask);
                        var transparentFilter = new FilteringSettings(RenderQueueRange.transparent, mirror.CullingMask);
                        context.DrawRenderers(cull, ref opaque, ref opaqueFilter);
                        context.DrawRenderers(cull, ref transparent, ref transparentFilter);
                    }
                    cmd.SetInvertCulling(false); cmd.SetGlobalFloat(InvertId, 0);
                    if (mirror.IsEnableBlur)
                    {
                        var size = CalculateBlurSize(new Vector2Int(mirror.ReflectionTexture.width, mirror.ReflectionTexture.height), mirror.BlurDownSample);
                        var desc = mirror.ReflectionTexture.descriptor;
                        desc.width = size.x; desc.height = size.y;
                        cmd.GetTemporaryRT(BlurA, desc, FilterMode.Bilinear);
                        cmd.GetTemporaryRT(BlurB, desc, FilterMode.Bilinear);
                        scratch = true;
                        // Native BlurOptimizePass 0x50FFD80, default BlurType=0, size=1, iterations=1.
                        float scale = 1f / (1 << mirror.BlurDownSample);
                        _owner._blurMaterial.SetVector(BlurParameterId, new Vector4(scale, -scale, 0, 0));
                        cmd.Blit(mirror.ReflectionTexture, BlurA, _owner._blurMaterial, 0);
                        cmd.Blit(BlurA, BlurB, _owner._blurMaterial, 1);
                        cmd.Blit(BlurB, BlurA, _owner._blurMaterial, 2);
                        cmd.Blit(BlurA, mirror.ReflectionTexture);
                    }
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                }
                finally
                {
                    // Even a failed draw must not invert or redirect the source camera's subsequent passes.
                    cmd.Clear();
                    try
                    {
                        if (scratch) { cmd.ReleaseTemporaryRT(BlurA); cmd.ReleaseTemporaryRT(BlurB); }
                        context.SetupCameraProperties(source.cameraData.camera);
                        cmd.SetInvertCulling(false); cmd.SetGlobalFloat(InvertId, 0);
                        CoreUtils.SetRenderTarget(cmd, _sourceColor, _sourceDepth);
                        var sourceCamera = source.cameraData.camera;
                        var desc = source.cameraData.cameraTargetDescriptor;
                        SetCameraGlobals(cmd, sourceCamera, source.cameraData.GetViewMatrix(), source.cameraData.GetProjectionMatrix(),
                            source.cameraData.GetGPUProjectionMatrix(), sourceCamera.pixelWidth, sourceCamera.pixelHeight,
                            desc.width, desc.height, source.cameraData.IsCameraProjectionMatrixFlipped());
                        if (!_sourceColor.useScaling && _sourceColor.rt == null) cmd.SetViewport(sourceCamera.pixelRect);
                        context.ExecuteCommandBuffer(cmd);
                    }
                    finally { CommandBufferPool.Release(cmd); }
                }
            }
            private static void RemapLightIndices(ref RenderingData source, ref RenderingData reflected, bool simple)
            {
                // URP's uploaded light arrays belong to the source camera. Preserve their index mapping
                // after reculling; never reinterpret reflected visible-light indices as GPU array indices.
                var sourceMap = source.cullResults.GetLightIndexMap(Allocator.Temp);
                var mirrorMap = reflected.cullResults.GetLightIndexMap(Allocator.Temp);
                try
                {
                    var sourceLights = source.cullResults.visibleLights;
                    var mirrorLights = reflected.cullResults.visibleLights;
                    int main = -1;
                    for (int i = 0; i < mirrorMap.Length; i++)
                    {
                        int sourceIndex = -1;
                        for (int j = 0; j < sourceLights.Length; j++)
                            if (mirrorLights[i].light != null && mirrorLights[i].light == sourceLights[j].light)
                            { sourceIndex = j; break; }
                        if (sourceIndex < 0 && !simple)
                            throw new NotSupportedException("Normal mirror sees a light absent from source URP lighting; independent light/shadow upload is required.");
                        mirrorMap[i] = sourceIndex >= 0 ? sourceMap[sourceIndex] : -1;
                        if (sourceIndex >= 0 && sourceIndex == source.lightData.mainLightIndex) main = i;
                    }
                    reflected.cullResults.SetLightIndexMap(mirrorMap);
                    reflected.lightData.mainLightIndex = main;
                }
                finally { mirrorMap.Dispose(); sourceMap.Dispose(); }
            }
            private static void SetCameraGlobals(CommandBuffer cmd, Camera camera, Matrix4x4 view, Matrix4x4 projection,
                Matrix4x4 gpuProjection, int width, int height, int scaledWidth, int scaledHeight, bool flipped)
            {
                // URP14 ScriptableRenderer.SetCameraMatrices/SetPerCameraShaderVariables. CameraSetup
                // alone does not restore these command-buffer globals after a custom camera draw.
                cmd.SetViewProjectionMatrices(view, projection);
                var inverseView = view.inverse;
                var inverseProjection = gpuProjection.inverse;
                var worldToCamera = Matrix4x4.Scale(new Vector3(1, 1, -1)) * view;
                cmd.SetGlobalMatrix("unity_WorldToCamera", worldToCamera);
                cmd.SetGlobalMatrix("unity_CameraToWorld", worldToCamera.inverse);
                cmd.SetGlobalMatrix("unity_MatrixInvV", inverseView);
                cmd.SetGlobalMatrix("unity_MatrixInvP", inverseProjection);
                cmd.SetGlobalMatrix("unity_MatrixInvVP", inverseView * inverseProjection);
                cmd.SetGlobalVector("_WorldSpaceCameraPos", camera.transform.position);
                cmd.SetGlobalVector("_ProjectionParams", new Vector4(flipped ? -1 : 1, camera.nearClipPlane, camera.farClipPlane, 1 / camera.farClipPlane));
                cmd.SetGlobalVector("_ScreenParams", new Vector4(width, height, 1 + 1f / width, 1 + 1f / height));
                cmd.SetGlobalVector("_ScaledScreenParams", new Vector4(scaledWidth, scaledHeight, 1 + 1f / scaledWidth, 1 + 1f / scaledHeight));
                cmd.SetGlobalVector("_ScreenSize", new Vector4(scaledWidth, scaledHeight, 1f / scaledWidth, 1f / scaledHeight));
                cmd.SetGlobalVector("unity_OrthoParams", new Vector4(camera.orthographicSize * camera.aspect, camera.orthographicSize, 0, camera.orthographic ? 1 : 0));
            }
        }
    }
}
