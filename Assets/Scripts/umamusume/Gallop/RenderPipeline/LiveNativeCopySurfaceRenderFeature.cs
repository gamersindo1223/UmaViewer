using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Native framebuffer resolve549, end-of-source publication1000 and UICamera CopySurface250.
    /// Bind only to the session's source/UI renderer clones, FIRST in each feature list.
    /// No global camera inference, recursive renders, camera target hijacking, native shader
    /// fallback or renderer-data asset writes. Main supplies final1000 ordering and post rebind.
    /// </summary>
    public sealed class LiveNativeCopySurfaceRenderFeature : ScriptableRendererFeature
    {
        public const int NativeCopyEvent = 250; // BeforeOpaqueFeature0x50C4719 -> CopySurfacePass.ctor0x51049B0.
        public const int NativeResolveEvent = 549; // FinalBlitPass.ctor0x510F0A6 stores0x225.
        public const int NativePublishEvent = 1000; // AfterRendering callback/saved-main boundary, no invented event+1.
        public const string SourceResource = "LiveNativeFrameBuffer/LiveNativeFlipScreen";
        public const string SourceShader = "Hidden/UmaViewer/LiveNative/Gallop/ImageEffects/FlipScreen";
        static readonly FieldInfo QueueField = typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo DepthTextureField = typeof(UniversalRenderer).GetField("m_DepthTexture", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo FinalBlitField = typeof(UniversalRenderer).GetField("m_FinalBlitPass", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo CopyDepthField = typeof(UniversalRenderer).GetField("m_CopyDepthPass", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo FeaturesField = typeof(ScriptableRenderer).GetField("m_RendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly int MainTex = Shader.PropertyToID("_MainTex");
        static readonly int MainTexStId = Shader.PropertyToID("_MainTex_ST");
        static readonly int MainTexTexelSizeId = Shader.PropertyToID("_MainTex_TexelSize");
        static readonly int LiveSourceScaleBiasId = Shader.PropertyToID("_LiveSourceScaleBias");
        static readonly int LiveSourceClampId = Shader.PropertyToID("_LiveSourceClamp");
        static readonly int FixScaleId = Shader.PropertyToID("_fixScale");
        static readonly int LowResFixScaleXId = Shader.PropertyToID("_lowResFixScaleX");
        static readonly int LowResFixScaleYId = Shader.PropertyToID("_lowResFixScaleY");
        static readonly int LowResOffsetXId = Shader.PropertyToID("_lowResOffsetX");
        static readonly int LowResOffsetYId = Shader.PropertyToID("_lowResOffsetY");
        static readonly int ScreenScaleId = Shader.PropertyToID("_ScreenScale");
        LiveCameraPostRegistry registry;
        LiveNativeFrameBuffer owner;
        Camera uiCamera;
        Action<Camera, RTHandle, RTHandle> rebindPostTargets;
        readonly Dictionary<Camera, SourceWork> sources = new Dictionary<Camera, SourceWork>();
        MaterialPropertyBlock drawProperties;
        Material material;
        CopyPass copy;
        public LiveNativeFrameBuffer Owner => owner;

        public void Bind(LiveCameraPostRegistry registry, LiveNativeFrameBuffer owner, Camera uiCamera,
            Action<Camera, RTHandle, RTHandle> bindResolvedPostTargets)
        {
            if (registry == null || registry.IsDisposed) throw new ArgumentException("Supply the live session registry.", nameof(registry));
            if (owner == null || owner.IsDisposed) throw new ArgumentException("Supply a live framebuffer owner.", nameof(owner));
            if (uiCamera == null) throw new ArgumentNullException(nameof(uiCamera));
            if (bindResolvedPostTargets == null) throw new ArgumentNullException(nameof(bindResolvedPostTargets));
            Unbind(); this.registry = registry; this.owner = owner; this.uiCamera = uiCamera; rebindPostTargets = bindResolvedPostTargets;
            owner.Releasing += OnOwnerRelease; owner.Resized += DisposeRuntime;
        }
        public void Unbind()
        {
            if (owner != null) { owner.Releasing -= OnOwnerRelease; owner.Resized -= DisposeRuntime; }
            DisposeRuntime(); registry = null; owner = null; uiCamera = null; rebindPostTargets = null;
        }
        void OnOwnerRelease() => Unbind();
        public override void Create() => DisposeRuntime();
        protected override void Dispose(bool disposing) => DisposeRuntime(); // bindings survive renderer rebuild.
        void OnDestroy() => Unbind();
        void DisposeRuntime()
        {
            foreach (var work in sources.Values) work.Dispose(); sources.Clear();
            copy?.Dispose(); copy = null; CoreUtils.Destroy(material); material = null;
        }
        bool Valid(Camera camera) => owner != null && !owner.IsDisposed && registry != null && registry.TryGet(camera, out _);
        Material Material()
        {
            if (material != null) return material;
            var shader = Resources.Load<Shader>(SourceResource);
            if (shader == null || shader.name != SourceShader || !shader.isSupported || shader.passCount != 10)
                throw new InvalidOperationException("Native FlipScreen source resource is missing, unsupported or incomplete; no compiled-native fallback.");
            material = CoreUtils.CreateEngineMaterial(shader); material.EnableKeyword("LIVE_FRAMEBUFFER_PROCEDURAL"); return material;
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            var camera = data.cameraData.camera;
            if (data.cameraData.cameraType != CameraType.Game || !Valid(camera)) return;
            if (owner.HasPendingResize) throw new InvalidOperationException("Native framebuffer must not render during a multi-owner resize transaction.");
            if ((camera == owner.MainCamera || camera == uiCamera) && owner.HasPresentationBinding) owner.RefreshPresentation();
            var features = FeaturesField?.GetValue(renderer) as List<ScriptableRendererFeature>;
            if (features == null || features.Count == 0 || !ReferenceEquals(features[0], this))
                throw new InvalidOperationException("Install native framebuffer FIRST on its runtime renderer before source/post setup.");
            if (camera == uiCamera)
            {
                if (owner.TryGetSource(camera, out _)) throw new InvalidOperationException("UI presentation cannot also be a framebuffer source.");
                if (copy == null) copy = new CopyPass(this); renderer.EnqueuePass(copy); return;
            }
            if (!owner.TryGetSource(camera, out var binding)) return;
            if (camera.targetTexture != binding.CurrentTarget) throw new InvalidOperationException("A foreign owner replaced the native camera target; no framebuffer capture is allowed.");
            ValidateRenderer(renderer);
            if (camera.stereoEnabled || camera.allowDynamicResolution || data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                throw new NotSupportedException("Native framebuffer transport requires an explicit2D non-XR/non-dynamic source.");
            if (data.cameraData.postProcessEnabled)
                throw new NotSupportedException("Native framebuffer owns the post target; disable unrelated URP volume post on this source.");
            if (!sources.TryGetValue(camera, out var work) || !ReferenceEquals(work.Binding, binding))
            {
                work?.Dispose(); work = new SourceWork(this, binding); sources[camera] = work;
            }
            work.Frame = owner.CurrentFrame; work.Target = binding.CurrentTarget; work.Generation = owner.ResourceGeneration;
            work.Resolved = false; work.Published = false;
            var descriptor = data.cameraData.cameraTargetDescriptor;
            int requested = LiveNativeFrameBuffer.NativeAntiAlias(owner.Quality, camera.allowMSAA, binding.AntiAlias);
            descriptor.msaaSamples = LiveNativeFrameBuffer.DescriptorSamples(requested);
            descriptor.depthBufferBits = descriptor.depthBufferBits == 0 ? 32 : descriptor.depthBufferBits;
            int supported = SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor);
            descriptor.msaaSamples = supported;
            // First AddRenderPasses precedes UniversalRenderer.Setup allocation (URP14
            // UniversalRenderPipeline.cs677/687). Logical camera target remains sample1.
            data.cameraData.cameraTargetDescriptor = descriptor;
            renderer.EnqueuePass(work.Resolve); renderer.EnqueuePass(work.Publish);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            var camera = data.cameraData.camera;
            if (!Valid(camera)) return;
            if (camera == uiCamera)
            {
                if (copy != null) { copy.Color = renderer.cameraColorTargetHandle; copy.Depth = renderer.cameraDepthTargetHandle; }
                return;
            }
            if (!sources.TryGetValue(camera, out var work)) return;
            ValidateRenderer(renderer);
            var queue = (List<ScriptableRenderPass>)QueueField.GetValue(renderer);
            if (queue == null) throw new NotSupportedException("URP native framebuffer queue unavailable.");
            foreach (var pass in queue)
                if (pass.GetType().Name == "DepthOnlyPass" || pass.GetType().Name == "DepthNormalOnlyPass")
                    throw new NotSupportedException("Native framebuffer cannot accept an empty masked URP depth/normal prepass.");
            work.Color = renderer.cameraColorTargetHandle; work.DrawDepth = renderer.cameraDepthTargetHandle;
            work.ReadableDepth = (RTHandle)DepthTextureField.GetValue(renderer);
            var copyDepth = (ScriptableRenderPass)CopyDepthField.GetValue(renderer);
            if (work.Color?.rt == null || work.DrawDepth == null || work.ReadableDepth?.rt == null
                || copyDepth == null || !queue.Contains(copyDepth) || copyDepth.renderPassEvent > (RenderPassEvent)NativeResolveEvent)
                throw new InvalidOperationException("Native549 resolve needs the actual scene depth copied to a readable single-sample texture before549.");
            if (work.ReadableDepth.rt.antiAliasing != 1) throw new InvalidOperationException("Post depth cannot remain multisampled.");
            var desc = data.cameraData.cameraTargetDescriptor;
            // Single-sample post work has identical logical viewport dimensions. Its own
            // depth allocation is not exposed as the sampled scene-depth input.
            desc.msaaSamples = 1; desc.bindMS = false; desc.depthBufferBits = 0; desc.useMipMap = false; desc.autoGenerateMips = false;
            RenderingUtils.ReAllocateIfNeeded(ref work.PostColor, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_LiveNativeResolvedColor");
            work.Size = new Vector2Int(desc.width, desc.height); work.Renderer = renderer;
            var finalBlit = (ScriptableRenderPass)FinalBlitField.GetValue(renderer);
            if (finalBlit != null) queue.Remove(finalBlit); // this explicitly owned camera is published by our native1000 boundary.
            if (!queue.Remove(work.Publish)) throw new InvalidOperationException("Framebuffer publication was not queued.");
            queue.Add(work.Publish); // stable sort: after all real native final-composite1000 callbacks, not fabricated1001.
        }
        static void ValidateRenderer(ScriptableRenderer renderer)
        {
            if (!(renderer is UniversalRenderer) || QueueField == null || DepthTextureField == null || FinalBlitField == null || CopyDepthField == null)
                throw new NotSupportedException("Native framebuffer requires the verified URP14 renderer layout.");
            LiveNativeCharacterRenderFeature.ValidateRenderer(renderer);
        }
        bool Current(SourceWork work) => Valid(work.Binding.Camera) && work.Generation == owner.ResourceGeneration
            && owner.TryGetSource(work.Binding.Camera, out var binding) && ReferenceEquals(binding, work.Binding)
            && binding.Camera.targetTexture == work.Target && binding.CurrentTarget == work.Target && work.Frame == owner.CurrentFrame;
        internal void Draw(CommandBuffer cmd, RenderTexture source, RectInt sourceRect, RenderTargetIdentifier destination,
            Rect viewport, int pass, LiveNativeFrameBuffer.PresentationParameters parameters)
        {
            if (source == null || new RenderTargetIdentifier(source) == destination) throw new ArgumentException("A CopySurface source/destination must not alias.");
            if (sourceRect.width <= 0 || sourceRect.height <= 0 || sourceRect.x < 0 || sourceRect.y < 0
                || sourceRect.xMax > source.width || sourceRect.yMax > source.height) throw new ArgumentOutOfRangeException(nameof(sourceRect));
            if ((uint)pass >= 10) throw new ArgumentOutOfRangeException(nameof(pass));
            if (drawProperties == null) drawProperties = new MaterialPropertyBlock();
            else drawProperties.Clear();
            drawProperties.SetTexture(MainTex, source);
            drawProperties.SetVector(MainTexStId, new Vector4(1, 1, 0, 0));
            drawProperties.SetVector(MainTexTexelSizeId, new Vector4(1f / sourceRect.width, 1f / sourceRect.height, sourceRect.width, sourceRect.height));
            drawProperties.SetVector(LiveSourceScaleBiasId, new Vector4((float)sourceRect.width / source.width, (float)sourceRect.height / source.height, (float)sourceRect.x / source.width, (float)sourceRect.y / source.height));
            drawProperties.SetVector(LiveSourceClampId, new Vector4((sourceRect.x + .5f) / source.width, (sourceRect.y + .5f) / source.height, (sourceRect.xMax - .5f) / source.width, (sourceRect.yMax - .5f) / source.height));
            drawProperties.SetFloat(FixScaleId, parameters.FixScale); drawProperties.SetFloat(LowResFixScaleXId, parameters.LowResFixScaleX);
            drawProperties.SetFloat(LowResFixScaleYId, parameters.LowResFixScaleY); drawProperties.SetFloat(LowResOffsetXId, parameters.LowResOffsetX);
            drawProperties.SetFloat(LowResOffsetYId, parameters.LowResOffsetY); drawProperties.SetFloat(ScreenScaleId, parameters.ScreenScale);
            cmd.SetRenderTarget(destination); cmd.SetViewport(viewport);
            cmd.DrawProcedural(Matrix4x4.identity, Material(), pass, MeshTopology.Triangles, pass == 9 ? 6 : 3, 1, drawProperties);
        }
        /// <summary>Production CopySurface transport, also directly callable by GPU contract tests.</summary>
        public void RecordCopy(CommandBuffer cmd, RenderTexture source, RectInt sourceRect,
            RenderTargetIdentifier destination, Rect viewport, LiveNativeFrameBuffer.PresentationParameters parameters)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (!parameters.Enabled) return;
            if (parameters.Direction != LiveNativeFrameBuffer.DrawDirection.PortraitWithBack)
            { Draw(cmd, source, sourceRect, destination, viewport, parameters.Pass, parameters); return; }
            // Native0x5104610..0x5104766: allocate virtual2D target, black pass8,
            // source pass9 scaled in geometry, then plain transfer to destination.
            // A local persistent scratch (never borrowed/aliased) replaces native temp ID389.
            if (copy == null) copy = new CopyPass(this);
            copy.EnsureScratch(parameters.Resolution);
            var scratch = copy.Scratch;
            Draw(cmd, source, sourceRect, scratch, new Rect(0, 0, scratch.width, scratch.height), parameters.Pass, parameters);
            Draw(cmd, source, sourceRect, scratch, new Rect(0, 0, scratch.width, scratch.height), 9, parameters);
            Draw(cmd, scratch, new RectInt(0, 0, scratch.width, scratch.height), destination, viewport, 0, parameters);
        }
        sealed class SourceWork : IDisposable
        {
            internal readonly LiveNativeCopySurfaceRenderFeature Owner;
            internal readonly LiveNativeFrameBuffer.SourceBinding Binding;
            internal readonly ResolvePass Resolve; internal readonly PublishPass Publish;
            internal RTHandle Color, DrawDepth, ReadableDepth, PostColor;
            internal Vector2Int Size; internal ulong Frame; internal int Generation; internal RenderTexture Target;
            internal ScriptableRenderer Renderer; internal bool Resolved, Published;
            internal SourceWork(LiveNativeCopySurfaceRenderFeature owner, LiveNativeFrameBuffer.SourceBinding binding)
            { Owner = owner; Binding = binding; Resolve = new ResolvePass(this); Publish = new PublishPass(this); }
            public void Dispose() { PostColor?.Release(); PostColor = null; Color = DrawDepth = ReadableDepth = null; Renderer = null; }
        }
        sealed class ResolvePass : ScriptableRenderPass
        {
            readonly SourceWork work;
            internal ResolvePass(SourceWork work) { this.work = work; renderPassEvent = (RenderPassEvent)NativeResolveEvent; ConfigureInput(ScriptableRenderPassInput.Depth); }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Current(work)) throw new InvalidOperationException("Native resolve lost its source target/age/owner before execution.");
                var cmd = CommandBufferPool.Get("Live.NativeFrameBuffer.Resolve549");
                try
                {
                    // URP's camera color resolves on store. Blitter preserves its actual
                    // RTHandle scale and performs a sample-to-single-sample copy without gamma inventions.
                    Blitter.BlitCameraTexture(cmd, work.Color, work.PostColor);
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    work.Renderer.ConfigureCameraTarget(work.PostColor, work.PostColor);
                    // Callback depth is READABLE copied scene depth, not post color attachment.
                    work.Owner.rebindPostTargets(work.Binding.Camera, work.PostColor, work.ReadableDepth);
                    work.Resolved = true;
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
        sealed class PublishPass : ScriptableRenderPass
        {
            readonly SourceWork work;
            internal PublishPass(SourceWork work) { this.work = work; renderPassEvent = (RenderPassEvent)NativePublishEvent; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Current(work) || !work.Resolved || work.Published) throw new InvalidOperationException("Stale/incomplete/duplicate native framebuffer publication.");
                var source = work.Renderer.cameraColorTargetHandle;
                if (source?.rt == null || source.rt.antiAliasing != 1) throw new InvalidOperationException("Final native publication requires single-sample post/final-composite output.");
                var cmd = CommandBufferPool.Get("Live.NativeFrameBuffer.Publish1000");
                try
                {
                    var viewport = work.Binding.Camera.pixelRect;
                    work.Owner.Draw(cmd, source.rt, new RectInt(0, 0, work.Size.x, work.Size.y), work.Target, viewport, 0, LiveNativeFrameBuffer.PresentationParameters.NativeInitial);
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    work.Published = true;
                    work.Owner.owner.CompletePublish(cmd, work.Binding.Camera, work.Target);
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
        sealed class CopyPass : ScriptableRenderPass, IDisposable
        {
            readonly LiveNativeCopySurfaceRenderFeature feature;
            internal RTHandle Color, Depth; internal RenderTexture Scratch;
            internal CopyPass(LiveNativeCopySurfaceRenderFeature feature) { this.feature = feature; renderPassEvent = (RenderPassEvent)NativeCopyEvent; }
            internal void EnsureScratch(Vector2Int size)
            {
                if (Scratch != null && Scratch.width == size.x && Scratch.height == size.y) return;
                // CommandBuffer.GetTemporaryRT(name,width,height) native default format ARGB32,
                // depth0, bilinear/point semantics are carried by the actual texture sampler.
                var next = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Default)
                { hideFlags = HideFlags.HideAndDontSave, name = "Native CopySurface portrait scratch", filterMode = FilterMode.Point };
                if (!next.Create()) { CoreUtils.Destroy(next); throw new InvalidOperationException("CopySurface portrait scratch allocation failed."); }
                CoreUtils.Destroy(Scratch); Scratch = next;
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!feature.Valid(data.cameraData.camera) || data.cameraData.camera != feature.uiCamera || !feature.owner.Presentation.Enabled) return;
                if (Color == null || Depth == null) throw new InvalidOperationException("Explicit UI presentation attachments missing.");
                var normal = feature.owner.NormalColor;
                if (normal == null || !feature.owner.NormalStamp.Valid) return; // not a fabricated fresh clear/capture.
                if (Color.rt == normal) throw new InvalidOperationException("Recursive framebuffer/UI feedback is forbidden.");
                var size = data.cameraData.cameraTargetDescriptor;
                Rect viewport = Color.rt == null || Color.rt == data.cameraData.camera.targetTexture ? data.cameraData.camera.pixelRect : new Rect(0, 0, size.width, size.height);
                var cmd = CommandBufferPool.Get("Live.NativeCopySurface250");
                try
                {
                    using (feature.owner.BeginGlobalBinding(data.cameraData.camera, feature.registry))
                    {
                        feature.RecordCopy(cmd, normal, new RectInt(0, 0, normal.width, normal.height), Color.nameID, viewport, feature.owner.Presentation);
                        CoreUtils.SetRenderTarget(cmd, Color, Depth); cmd.SetViewport(viewport);
                        context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    }
                    feature.owner.CompletePresentation(data.cameraData.camera, feature.owner.NormalStamp);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
            public void Dispose() { CoreUtils.Destroy(Scratch); Scratch = null; Color = Depth = null; }
        }
    }
}
