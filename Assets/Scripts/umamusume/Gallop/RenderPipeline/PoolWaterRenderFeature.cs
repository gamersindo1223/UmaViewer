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
    /// Camera-scoped URP14 adapter for October PoolWaterRenderFeature/PoolWaterManager.
    /// Installs only in the runtime renderer list; never edits renderer assets/settings.
    /// The original material passes are drawn, not substitute water/caster shaders.
    /// </summary>
    public sealed class PoolWaterRenderFeature : ScriptableRendererFeature
    {
        static readonly PropertyInfo FeaturesProperty = typeof(ScriptableRenderer).GetProperty(
            "rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);
        readonly List<PoolWater> waters = new List<PoolWater>();
        readonly Dictionary<PoolWater, string> warnings = new Dictionary<PoolWater, string>();
        List<ScriptableRendererFeature> installedFeatures;
        PoolWaterRenderPass pass;
        Camera source;
        Action<string> warn;
        int? characterLayerMask;
        public Camera TargetCamera => source;
        public bool IsInstalled => source != null && pass != null && installedFeatures != null && installedFeatures.Contains(this);
        public bool IsInstalledOn(ScriptableRenderer renderer) => IsInstalled && renderer != null
            && ReferenceEquals(installedFeatures, FeaturesProperty?.GetValue(renderer));
        public bool AppliesTo(Camera camera) => source != null && source == camera;
        internal IReadOnlyList<PoolWater> Waters => waters;
        internal int? CharacterLayerMask => characterLayerMask;

        public static PoolWaterRenderFeature Install(Camera camera, IEnumerable<PoolWater> waters,
            Action<string> warn, int? characterLayerMask = null)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (waters == null) throw new ArgumentNullException(nameof(waters));
            var renderer = camera.GetUniversalAdditionalCameraData().scriptableRenderer;
            var features = renderer != null ? FeaturesProperty?.GetValue(renderer) as List<ScriptableRendererFeature> : null;
            if (features == null)
            {
                warn?.Invoke("PoolWater needs the URP14 runtime renderer feature list; no reflection/refraction substitute installed.");
                return null;
            }
            foreach (var feature in features)
                if (feature is PoolWaterRenderFeature water && water.TargetCamera == camera)
                    throw new InvalidOperationException("This camera already owns a PoolWater render feature.");
            var result = CreateInstance<PoolWaterRenderFeature>();
            result.name = "Native pool water (" + camera.name + ")";
            result.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                result.source = camera; result.warn = warn;
                result.SetCharacterLayerMask(characterLayerMask);
                result.SetWaters(waters);
                result.Create();
                features.Add(result); result.installedFeatures = features;
                return result;
            }
            catch { result.Uninstall(); throw; }
        }
        public void SetWaters(IEnumerable<PoolWater> values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            if (source == null) throw new InvalidOperationException("Install this feature with an explicit camera before binding water.");
            var next = new List<PoolWater>();
            foreach (var water in values) if (water != null && !next.Contains(water)) next.Add(water);
            var acquired = new List<PoolWater>();
            try
            {
                foreach (var water in next)
                {
                    water.Initialize(source);
                    if (!waters.Contains(water)) acquired.Add(water);
                }
            }
            catch
            {
                foreach (var water in acquired) { water.ReleaseResources(); water.ReleaseCompanionResources(); }
                throw;
            }
            foreach (var water in waters) if (water != null && !next.Contains(water))
            { water.ReleaseResources(); water.ReleaseCompanionResources(); }
            waters.Clear(); waters.AddRange(next); warnings.Clear();
        }
        public void SetCharacterLayerMask(int? mask)
        {
            // Native GraphicSettings0x49EE460 resolves CHAR by name, not a fixed
            // ordinal. Viewer projects without that name must bind their verified
            // character mask explicitly for far-sea mode; zero is an explicit empty set.
            int layer = LayerMask.NameToLayer(PoolWater.CharacterLayerName);
            characterLayerMask = mask ?? (layer >= 0 ? (int?)(1 << layer) : null);
            warnings.Clear();
        }
        public override void Create() => pass = source != null ? new PoolWaterRenderPass(this) : null;
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            if (pass != null && waters.Count != 0 && AppliesTo(data.cameraData.camera)) renderer.EnqueuePass(pass);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            if (pass != null && AppliesTo(data.cameraData.camera))
                pass.SetSource(renderer.cameraColorTargetHandle, renderer.cameraDepthTargetHandle);
        }
        internal void Fail(PoolWater water, string message)
        {
            water.Fail(message);
            if (warnings.TryGetValue(water, out var previous) && previous == message) return;
            warnings[water] = message;
            warn?.Invoke("PoolWater '" + water.name + "': " + message);
        }
        internal void Succeed(PoolWater water) => warnings.Remove(water);
        public void Uninstall()
        {
            installedFeatures?.Remove(this); installedFeatures = null;
            Dispose(); CoreUtils.Destroy(this);
        }
        protected override void Dispose(bool disposing)
        {
            // Renderer.Dispose enumerates features; removal belongs only to Uninstall.
            foreach (var water in waters) if (water != null)
            { water.ReleaseResources(); water.ReleaseCompanionResources(); }
            waters.Clear(); warnings.Clear(); source = null; pass = null; warn = null;
        }
        void OnDestroy() => Dispose(true);
    }

    /// <summary>October TypeDef31417 + manager0x51316D0, with exception-safe viewer resource ownership.</summary>
    public sealed class PoolWaterRenderPass : ScriptableRenderPass
    {
        public const string InWaterKeyword = "_IN_WATER"; // GraphicSettings.SetInWater0x49F0C00, literal26886.
        // RenderUtils.cctor0x50D8D30: two DISTINCT draw groups. Each group chooses
        // its first matching LightMode, not all five passes and not a generic URP fallback.
        public static readonly IReadOnlyList<string> DefaultLightModes = Array.AsReadOnly(new[] { "SRPDefaultUnlit" });
        public static readonly IReadOnlyList<string> ForwardLightModes = Array.AsReadOnly(new[]
            { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" });
        static readonly List<ShaderTagId> DefaultTags = new List<ShaderTagId> { new ShaderTagId("SRPDefaultUnlit") };
        static readonly List<ShaderTagId> ForwardTags = new List<ShaderTagId>
        {
            new ShaderTagId("PreUniversalForward"), new ShaderTagId("UniversalForward"), new ShaderTagId("AfterUniversalForward"),
            new ShaderTagId("UniversalForwardOnly"), new ShaderTagId("Outline")
        };
        readonly PoolWaterRenderFeature owner;
        readonly Plane[] sourcePlanes = new Plane[6];
        RTHandle sourceColor, sourceDepth;
        public PoolWaterRenderPass(PoolWaterRenderFeature feature)
        {
            owner = feature;
            renderPassEvent = RenderPassEvent.BeforeRenderingShadows; // Create0x50D1F50 passes event100.
        }
        internal void SetSource(RTHandle color, RTHandle depth) { sourceColor = color; sourceDepth = depth; }
        public static SortingCriteria GetSorting(bool reflection, bool transparent)
            => reflection && transparent ? SortingCriteria.CommonTransparent : SortingCriteria.CommonOpaque;
        public static bool NeedsExplicitResolve(int samples, bool autoResolve, int multisampledTextures)
            => samples > 1 && !autoResolve && multisampledTextures != 0;
        public static RenderTextureDescriptor CreateDrawingDescriptor(RenderTextureDescriptor output, int requestedSamples)
        {
            if (requestedSamples != 1 && requestedSamples != 2 && requestedSamples != 4 && requestedSamples != 8)
                throw new ArgumentOutOfRangeException(nameof(requestedSamples), "PoolWater needs an authored Unity MSAA sample count.");
            // Manager0x51316D0 supplies a depth32 temporary target for depth0 outputs.
            if (output.depthBufferBits == 0) output.depthBufferBits = 32;
            output.msaaSamples = requestedSamples;
            output.memoryless = RenderTextureMemoryless.None;
            // RenderUtils.SetMSAARenderTextureDescriptor0x50D7B50 queries hardware;
            // the serialized AA request is not silently clamped to a viewer quality setting.
            output.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(output);
            output.bindMS = NeedsExplicitResolve(output.msaaSamples, SystemInfo.supportsMultisampleAutoResolve, SystemInfo.supportsMultisampledTextures);
            return output;
        }
        public static bool GetClearColor(CameraClearFlags flags)
        {
            switch (flags)
            {
                case CameraClearFlags.Skybox: case CameraClearFlags.Color: case CameraClearFlags.Depth: return true;
                case CameraClearFlags.Nothing: return false;
                default: throw new ArgumentOutOfRangeException(nameof(flags));
            }
        }
        public override void Execute(ScriptableRenderContext context, ref RenderingData data)
        {
            if (owner == null || !owner.AppliesTo(data.cameraData.camera) || sourceColor == null || sourceDepth == null) return;
            var camera = data.cameraData.camera;
            GeometryUtility.CalculateFrustumPlanes(camera.cullingMatrix, sourcePlanes);
            foreach (var water in owner.Waters)
            {
                if (water == null || !water.CanRender(camera)) continue;
                try
                {
                    if (camera.stereoEnabled || camera.allowDynamicResolution || data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                        throw new NotSupportedException("PoolWater XR/dynamic-resolution/array cameras are not implemented by this adapter.");
                    if (data.cameraData.antialiasing == AntialiasingMode.TemporalAntiAliasing)
                        throw new NotSupportedException("PoolWater temporal-AA history/jitter has not been decoded.");
                    var desc = data.cameraData.cameraTargetDescriptor;
                    // Explicit viewer mapping of Gallop.Screen.Width/Height to this
                    // source's rendered dimensions, never the desktop/editor window size.
                    if (!water.PrepareForCamera(camera, new Vector2Int(desc.width, desc.height), sourcePlanes)) continue;
                    if (water.ReceiverMaterial.shader == null || !water.ReceiverMaterial.shader.isSupported)
                        throw new NotSupportedException("The authored water receiver shader is missing or unsupported.");
                    RenderWater(water, context, ref data);
                    owner.Succeed(water);
                }
                catch (Exception error) { owner.Fail(water, error.Message); }
            }
        }
        void RenderWater(PoolWater water, ScriptableRenderContext context, ref RenderingData data)
        {
            bool reflection = water.IsEnableRenderReflection(ref data);
            bool refraction = water.IsEnableRenderRefraction(ref data);
            if (!reflection && !refraction) return;
            // Validate layer bindings before allocating either temporary surface.
            if (reflection) water.GetCullingMask(data.cameraData.camera, true, owner.CharacterLayerMask);
            if (refraction) water.GetCullingMask(data.cameraData.camera, false, owner.CharacterLayerMask);
            var reflectionDesc = CreateDrawingDescriptor(water.ReflectionTexture.descriptor, water.GetAntiAlias());
            var refractionDesc = CreateDrawingDescriptor(water.RefractionTexture.descriptor, water.GetAntiAlias());
            RenderTexture reflectionTarget = null, refractionTarget = null;
            var cmd = CommandBufferPool.Get("PoolWater.Native");
            bool previousInWater = Shader.IsKeywordEnabled(InWaterKeyword);
            bool previousInvert = GL.invertCulling;
            int previousPixelLights = QualitySettings.pixelLightCount;
            var camera = data.cameraData.camera;
            var shaderTime = new ShaderTimeSnapshot(true);
            try
            {
                if (reflection) reflectionTarget = RenderTexture.GetTemporary(reflectionDesc);
                if (refraction) refractionTarget = RenderTexture.GetTemporary(refractionDesc);
                if ((reflection && reflectionTarget == null) || (refraction && refractionTarget == null))
                    throw new InvalidOperationException("PoolWater temporary depth/MSAA target allocation failed.");
                // Event100 occurs before URP's normal per-camera setup. Establish the
                // SOURCE camera here (not a reflected camera), preserving URP shader time.
                context.SetupCameraProperties(camera);
                ScriptableRenderer.SetCameraMatrices(cmd, ref data.cameraData, true);
                SetSourceGlobals(cmd, ref data);
                shaderTime.Restore(cmd);
                if (water.disablePixelLights) QualitySettings.pixelLightCount = 0;
                var parameter = new PoolWater.RenderingParameter { RenderPass = this, CommandBuffer = cmd };
                if (reflection)
                {
                    parameter.TargetRenderTexture = reflectionTarget;
                    water.OnRenderReflection(ref parameter, context, ref data);
                    Resolve(cmd, reflectionTarget, water.ReflectionTexture, reflectionDesc.bindMS);
                    Flush(cmd, context);
                }
                if (refraction)
                {
                    parameter.TargetRenderTexture = refractionTarget;
                    water.OnRenderRefraction(ref parameter, context, ref data);
                    Resolve(cmd, refractionTarget, water.RefractionTexture, refractionDesc.bindMS);
                    Flush(cmd, context);
                }
                if (!reflection && refraction)
                {
                    // Manager0x5131CB7: above-water output uses the SAME refraction
                    // in both slots. This copy is intentional native behaviour.
                    cmd.Blit(water.RefractionTexture, water.ReflectionTexture);
                    Flush(cmd, context);
                }
                water.CompleteRender(reflection, refraction ? refractionDesc.msaaSamples : reflectionDesc.msaaSamples);
            }
            finally
            {
                // Native reflection leaks pixelLightCount; viewer ownership must not
                // leak into the live renderer. Cleanup also runs after failed cull/draw.
                QualitySettings.pixelLightCount = previousPixelLights;
                water.ResetWillRenderObject();
                cmd.Clear();
                try
                {
                    context.SetupCameraProperties(camera);
                    ScriptableRenderer.SetCameraMatrices(cmd, ref data.cameraData, true);
                    SetSourceGlobals(cmd, ref data);
                    shaderTime.Restore(cmd);
                    cmd.SetInvertCulling(previousInvert);
                    CoreUtils.SetKeyword(cmd, InWaterKeyword, previousInWater);
                    CoreUtils.SetRenderTarget(cmd, sourceColor, sourceDepth);
                    if (!sourceColor.useScaling && sourceColor.rt == null) cmd.SetViewport(camera.pixelRect);
                    Flush(cmd, context);
                }
                finally
                {
                    if (reflectionTarget != null) RenderTexture.ReleaseTemporary(reflectionTarget);
                    if (refractionTarget != null) RenderTexture.ReleaseTemporary(refractionTarget);
                    CommandBufferPool.Release(cmd);
                }
            }
        }
        internal void DrawWater(PoolWater water, bool reflection, ref PoolWater.RenderingParameter parameter,
            ScriptableRenderContext context, ref RenderingData data)
        {
            if (owner == null || !owner.AppliesTo(data.cameraData.camera) || water.BaseCamera != data.cameraData.camera
                || parameter.CommandBuffer == null || parameter.TargetRenderTexture == null || parameter.RenderPass != this)
                throw new InvalidOperationException("PoolWater draw parameters do not belong to the explicitly bound source camera.");
            var camera = data.cameraData.camera;
            PoolWater.CalculateCameraMatrices(camera, water.WaterPosition, water.WaterNormal, water.clipPlaneOffset,
                reflection, out var view, out var projection);
            for (int i = 0; i < 16; i++)
                if (float.IsNaN(view[i]) || float.IsInfinity(view[i]) || float.IsNaN(projection[i]) || float.IsInfinity(projection[i]))
                    throw new InvalidOperationException("PoolWater has a degenerate authored clip plane/camera matrix.");
            if (!camera.TryGetCullingParameters(false, out var parameters))
                throw new InvalidOperationException("The PoolWater source camera could not supply culling parameters.");
            int mask = water.GetCullingMask(camera, reflection, owner.CharacterLayerMask);
            // CameraExtension0x50C70C0 removes bits2/8. The October water bodies only
            // replace the mask: do NOT install the reflected/oblique culling matrix.
            parameters.cullingOptions &= ~(CullingOptions.OcclusionCull | CullingOptions.NeedsReflectionProbes);
            parameters.cullingMask = unchecked((uint)mask);
            var cull = context.Cull(ref parameters);
            var drawData = data;
            drawData.cullResults = cull;
            RemapLightIndices(ref data, ref drawData);
            var cmd = parameter.CommandBuffer;
            cmd.SetRenderTarget(parameter.TargetRenderTexture);
            cmd.SetViewport(new Rect(0, 0, parameter.TargetRenderTexture.width, parameter.TargetRenderTexture.height));
            // UpdateCameraModes0x3526F90: Depth becomes Color, Nothing keeps color;
            // Skybox clears but never calls DrawSkybox. Clear uses the authored _ClearColor.
            if (GetClearColor(camera.clearFlags)) cmd.ClearRenderTarget(true, true, water._ClearColor);
            cmd.SetViewProjectionMatrices(view, projection);
            if (reflection) cmd.SetInvertCulling(true);
            else cmd.EnableShaderKeyword(InWaterKeyword);
            Flush(cmd, context);
            DrawGroup(context, ref drawData, cull, mask, reflection, false, DefaultTags);
            DrawGroup(context, ref drawData, cull, mask, reflection, false, ForwardTags);
            DrawGroup(context, ref drawData, cull, mask, reflection, true, DefaultTags);
            DrawGroup(context, ref drawData, cull, mask, reflection, true, ForwardTags);
            if (reflection) cmd.SetInvertCulling(false);
            else cmd.DisableShaderKeyword(InWaterKeyword);
            cmd.SetViewProjectionMatrices(data.cameraData.GetViewMatrix(), data.cameraData.GetProjectionMatrix());
            Flush(cmd, context);
        }
        void DrawGroup(ScriptableRenderContext context, ref RenderingData data, CullingResults cull, int mask,
            bool reflection, bool transparent, List<ShaderTagId> tags)
        {
            var draw = CreateDrawingSettings(tags, ref data, GetSorting(reflection, transparent));
            var filter = new FilteringSettings(transparent ? RenderQueueRange.transparent : RenderQueueRange.opaque, mask);
            context.DrawRenderers(cull, ref draw, ref filter);
        }
        static void RemapLightIndices(ref RenderingData source, ref RenderingData recull)
        {
            // Source and recull share the source-camera light uploads by native design.
            // URP14 maps engine-visible indices onto those uploads; never reinterpret a
            // new visible-light index as a source GPU-array index. No new lights/shadows.
            var sourceMap = source.cullResults.GetLightIndexMap(Allocator.Temp);
            var nextMap = recull.cullResults.GetLightIndexMap(Allocator.Temp);
            try
            {
                var original = source.cullResults.visibleLights;
                var visible = recull.cullResults.visibleLights;
                int main = -1;
                for (int i = 0; i < nextMap.Length; i++)
                {
                    int originalIndex = -1;
                    for (int j = 0; j < original.Length; j++)
                        if (visible[i].light != null && visible[i].light == original[j].light) { originalIndex = j; break; }
                    nextMap[i] = originalIndex >= 0 ? sourceMap[originalIndex] : -1;
                    if (originalIndex >= 0 && originalIndex == source.lightData.mainLightIndex) main = i;
                }
                recull.cullResults.SetLightIndexMap(nextMap);
                recull.lightData.mainLightIndex = main;
            }
            finally { nextMap.Dispose(); sourceMap.Dispose(); }
        }
        static void Resolve(CommandBuffer cmd, RenderTexture source, RenderTexture target, bool explicitResolve)
        {
            if (explicitResolve) cmd.ResolveAntiAliasedSurface(source, target); else cmd.Blit(source, target);
        }
        static void Flush(CommandBuffer cmd, ScriptableRenderContext context) { context.ExecuteCommandBuffer(cmd); cmd.Clear(); }
        static void SetSourceGlobals(CommandBuffer cmd, ref RenderingData data)
        {
            // URP14 ScriptableRenderer.SetPerCameraShaderVariables. Native water only
            // swaps V/P and sets SOURCE _WorldSpaceCameraPos; inverse-camera/light data
            // remain source-owned, unlike the independent MirrorReflection camera path.
            var camera = data.cameraData.camera;
            var descriptor = data.cameraData.cameraTargetDescriptor;
            float near = camera.nearClipPlane, far = camera.farClipPlane;
            float invNear = Mathf.Approximately(near, 0) ? 0 : 1f / near;
            float invFar = Mathf.Approximately(far, 0) ? 0 : 1f / far;
            float x = 1 - far * invNear, y = far * invNear;
            var z = new Vector4(x, y, x * invFar, y * invFar);
            if (SystemInfo.usesReversedZBuffer) { z.y += z.x; z.x = -z.x; z.w += z.z; z.z = -z.z; }
            cmd.SetGlobalVector("_WorldSpaceCameraPos", data.cameraData.worldSpaceCameraPos);
            cmd.SetGlobalVector("_ProjectionParams", new Vector4(data.cameraData.IsCameraProjectionMatrixFlipped() ? -1 : 1, near, far, invFar));
            cmd.SetGlobalVector("_ScreenParams", new Vector4(camera.pixelWidth, camera.pixelHeight, 1 + 1f / camera.pixelWidth, 1 + 1f / camera.pixelHeight));
            cmd.SetGlobalVector("_ScaledScreenParams", new Vector4(descriptor.width, descriptor.height, 1 + 1f / descriptor.width, 1 + 1f / descriptor.height));
            cmd.SetGlobalVector("_ScreenSize", new Vector4(descriptor.width, descriptor.height, 1f / descriptor.width, 1f / descriptor.height));
            cmd.SetGlobalVector("_ZBufferParams", z);
            cmd.SetGlobalVector("unity_OrthoParams", new Vector4(camera.orthographicSize * camera.aspect, camera.orthographicSize, 0, camera.orthographic ? 1 : 0));
        }
        readonly struct ShaderTimeSnapshot
        {
            static readonly string[] Names = { "_Time", "_SinTime", "_CosTime", "unity_DeltaTime", "_TimeParameters", "_LastTimeParameters" };
            readonly Vector4[] values;
            public ShaderTimeSnapshot(bool capture = true)
            {
                values = new Vector4[Names.Length];
                for (int i = 0; i < Names.Length; i++) values[i] = Shader.GetGlobalVector(Names[i]);
            }
            public void Restore(CommandBuffer cmd)
            {
                if (values == null) return;
                for (int i = 0; i < Names.Length; i++) cmd.SetGlobalVector(Names[i], values[i]);
            }
        }
    }
}
