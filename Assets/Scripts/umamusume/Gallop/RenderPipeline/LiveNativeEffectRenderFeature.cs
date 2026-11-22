using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    /// <summary>October OpaqueBlitPass ownership for FX sampling. Ordinary FX draw via
    /// LiveNativeCharacterRenderFeature's native first-supported-tag groups, never an emoji
    /// overlay or a blanket post-DOF draw. This feature only owns exact camera color grabs.</summary>
    public sealed class LiveNativeEffectRenderFeature : ScriptableRendererFeature
    {
        // GallopRenderer.ctor0x512F759/764 -> OpaqueBlitPass450, before the ordinary
        // transparent450 draw. OpaqueBlitPass0x511C470 consumes CameraData+14A/+14C.
        public const int NativeOpaqueCopyEvent = 450;
        public sealed class CameraContext
        {
            public bool UseCameraOpaqueTexture { get; }
            public float CameraOpaqueTextureSizeRate { get; }
            public CameraContext(bool useCameraOpaqueTexture, float cameraOpaqueTextureSizeRate)
            {
                if (float.IsNaN(cameraOpaqueTextureSizeRate) || float.IsInfinity(cameraOpaqueTextureSizeRate))
                    throw new ArgumentOutOfRangeException(nameof(cameraOpaqueTextureSizeRate));
                UseCameraOpaqueTexture = useCameraOpaqueTexture; CameraOpaqueTextureSizeRate = cameraOpaqueTextureSizeRate;
            }
            // Native CameraData constructor0x50C6850 initializes size-rate1/4. The
            // enable bit is supplied by main's actual source-camera startup, not FX names.
            public static CameraContext Native(bool enabled) => new CameraContext(enabled, .25f);
        }
        static readonly int OpaqueId = Shader.PropertyToID("_CameraOpaqueTexture");
        static readonly FieldInfo Queue = typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue", BindingFlags.Instance | BindingFlags.NonPublic);
        readonly Dictionary<Camera, CameraWork> work = new Dictionary<Camera, CameraWork>();
        LiveCameraPostRegistry registry;
        LiveNativeFrameBuffer framebuffer;
        Func<Camera, CameraContext> resolve;
        public void Bind(LiveCameraPostRegistry cameras, LiveNativeFrameBuffer frameBuffer, Func<Camera, CameraContext> context)
        {
            if (cameras == null || frameBuffer == null || context == null) throw new ArgumentNullException("Explicit native FX camera/framebuffer/context ownership is required.");
            if (cameras.IsDisposed || frameBuffer.IsDisposed) throw new ObjectDisposedException("Native FX camera/framebuffer");
            Unbind(); registry = cameras; framebuffer = frameBuffer; resolve = context;
            framebuffer.Releasing += Unbind;
        }
        public void Unbind()
        {
            if (framebuffer != null) framebuffer.Releasing -= Unbind;
            DisposeWork(); registry = null; framebuffer = null; resolve = null;
        }
        public override void Create() => DisposeWork();
        protected override void Dispose(bool disposing) => DisposeWork();
        void OnDestroy() => Unbind();
        void DisposeWork() { foreach (var value in work.Values) value.Dispose(); work.Clear(); }
        void Release(CameraWork value)
        { if (work.TryGetValue(value.Camera, out var current) && ReferenceEquals(value, current)) work.Remove(value.Camera); value.Dispose(); }
        bool Alive(CameraWork value) => !value.Released && value.Camera != null && registry != null
            && registry.TryGet(value.Camera, out var state) && ReferenceEquals(state, value.State)
            && framebuffer != null && !framebuffer.IsDisposed && framebuffer.TryGetSource(value.Camera, out var binding)
            && ReferenceEquals(binding, value.Source);
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            Camera camera = data.cameraData.camera;
            if (registry == null || framebuffer == null || resolve == null || data.cameraData.cameraType != CameraType.Game
                || !registry.TryGet(camera, out var state) || state.Role == LivePostCameraRole.FinalOutput
                || !framebuffer.TryGetSource(camera, out var binding))
            {
                if (camera != null && work.TryGetValue(camera, out var stale)) Release(stale);
                return;
            }
            var context = resolve(camera);
            if (context == null || !context.UseCameraOpaqueTexture)
            { if (work.TryGetValue(camera, out var stale)) Release(stale); return; }
            if (data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D || camera.stereoEnabled)
                throw new NotSupportedException("Native EFFECT grab requires an explicit non-XR2D source camera.");
            if (!work.TryGetValue(camera, out var value) || !Alive(value))
            { value?.Dispose(); value = new CameraWork(this, camera, state, binding); work[camera] = value; }
            value.Context = context; value.Color = value.Depth = null;
            value.PublishedFrame = ulong.MaxValue; renderer.EnqueuePass(value.Pass);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            if (!work.TryGetValue(data.cameraData.camera, out var value) || !Alive(value)) return;
            value.Color = renderer.cameraColorTargetHandle; value.Depth = renderer.cameraDepthTargetHandle;
            if (value.Color == null || value.Depth == null) throw new InvalidOperationException("Native FX grab has no source color/depth attachment.");
            if (Queue == null) throw new NotSupportedException("Native FX scheduling requires the verified URP14 pass queue.");
            var queue = (List<ScriptableRenderPass>)Queue.GetValue(renderer);
            if (queue == null || !queue.Remove(value.Pass)) throw new InvalidOperationException("Native FX copy was not uniquely enqueued.");
            // Native forward feature may place itself relative to URP's transparent pass
            // before or after our Setup. Insert at the FIRST450 draw, not after one of them.
            int at = queue.Count;
            for (int i = 0; i < queue.Count; i++)
            {
                string type = queue[i].GetType().FullName;
                if ((int)queue[i].renderPassEvent == NativeOpaqueCopyEvent
                    && (type == "UnityEngine.Rendering.Universal.Internal.DrawObjectsPass"
                        || type == "Gallop.RenderPipeline.LiveNativeCharacterRenderFeature+OrdinaryPass")) { at = i; break; }
            }
            queue.Insert(at, value.Pass);
        }
        public static Vector2Int NativeSize(int sourceWidth, int sourceHeight, float authoredRate)
        {
            //0x511C5BE..C641: clamp, binary32 multiply, truncate toward zero. Do not
            // round-up or max(1) away invalid native dimensions.
            float rate = Mathf.Clamp(authoredRate, .1f, .5f);
            int width = (int)(sourceWidth * rate), height = (int)(sourceHeight * rate);
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(sourceWidth), "Native FX grab dimensions truncate to zero.");
            return new Vector2Int(width, height);
        }
        public bool TryGetOpaqueTexture(Camera camera, out RenderTexture texture, out ulong frame)
        {
            texture = null; frame = 0;
            if (camera == null || !work.TryGetValue(camera, out var value) || !Alive(value) || value.Copy == null
                || value.PublishedFrame == ulong.MaxValue) return false;
            texture = value.Copy; frame = value.PublishedFrame; return true;
        }
        sealed class CameraWork : IDisposable
        {
            public readonly LiveNativeEffectRenderFeature Owner;
            public readonly Camera Camera;
            public readonly LiveCameraPostState State;
            public readonly LiveNativeFrameBuffer.SourceBinding Source;
            public readonly CopyPass Pass;
            public CameraContext Context;
            public RTHandle Color, Depth;
            public RenderTexture Copy;
            public ulong PublishedFrame = ulong.MaxValue;
            public bool Released;
            public CameraWork(LiveNativeEffectRenderFeature owner, Camera camera, LiveCameraPostState state, LiveNativeFrameBuffer.SourceBinding source)
            { Owner = owner; Camera = camera; State = state; Source = source; Pass = new CopyPass(this); state.Releasing += Release; }
            void Release() => Owner.Release(this);
            public void Dispose()
            {
                if (Released) return; Released = true; State.Releasing -= Release;
                if (Shader.GetGlobalTexture(OpaqueId) == Copy) Shader.SetGlobalTexture(OpaqueId, null);
                CoreUtils.Destroy(Copy); Copy = null; Color = Depth = null; Context = null;
            }
        }
        sealed class CopyPass : ScriptableRenderPass
        {
            readonly CameraWork value;
            public CopyPass(CameraWork value) { this.value = value; renderPassEvent = (RenderPassEvent)NativeOpaqueCopyEvent; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!value.Owner.Alive(value) || data.cameraData.camera != value.Camera) return;
                var logical = value.Source.CurrentTarget;
                if (logical == null || value.Camera.targetTexture != logical)
                    throw new InvalidOperationException("Native FX grab source lost its owned logical framebuffer.");
                var size = NativeSize(logical.width, logical.height, value.Context.CameraOpaqueTextureSizeRate);
                if (value.Copy == null || value.Copy.width != size.x || value.Copy.height != size.y)
                {
                    var replacement = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default)
                    { name = "LiveNativeEffect opaque " + value.Camera.GetInstanceID(), hideFlags = HideFlags.HideAndDontSave,
                        filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = 1 };
                    if (!replacement.Create()) { CoreUtils.Destroy(replacement); throw new InvalidOperationException("Native FX grab allocation failed."); }
                    CoreUtils.Destroy(value.Copy); value.Copy = replacement;
                }
                var cmd = CommandBufferPool.Get("Live.NativeEffect.OpaqueBlit450");
                try
                {
                    // The source is the CURRENT source camera color, not framebuffer's
                    // retained previous NormalColor or a final/inset/monitor image.
                    if (value.Color.rt != null && value.Color.rt.antiAliasing > 1 && value.Color.rt.bindTextureMS)
                    {
                        cmd.ResolveAntiAliasedSurface(value.Color.rt, logical);
                        cmd.Blit(logical, value.Copy);
                    }
                    else if (value.Color.rt == logical) cmd.Blit(logical, value.Copy);
                    else
                    {
                        // URP's intermediate is viewport-cropped and can be RTHandle padded.
                        // Explicit UV scale/offset transports this logical source exactly;
                        // no second camera.pixelRect origin is applied to cropped storage.
                        var descriptor = data.cameraData.cameraTargetDescriptor;
                        var backing = value.Color.rt;
                        if (backing == null) throw new InvalidOperationException("Native FX grab requires an owned texture source, not the backbuffer.");
                        Vector2 scale = new Vector2((float)descriptor.width / backing.width, (float)descriptor.height / backing.height);
                        cmd.Blit(backing, value.Copy, scale, Vector2.zero);
                    }
                    cmd.SetGlobalTexture(OpaqueId, value.Copy);
                    // Blit changes targets; real scene depth must still occlude subsequent
                    // FX and hands. Do not clear depth, force ZTestAlways, or use a flat proxy.
                    CoreUtils.SetRenderTarget(cmd, value.Color, value.Depth);
                    bool direct = value.Color.rt == value.Camera.targetTexture;
                    cmd.SetViewport(direct ? value.Camera.pixelRect : new Rect(0, 0, data.cameraData.cameraTargetDescriptor.width, data.cameraData.cameraTargetDescriptor.height));
                    context.ExecuteCommandBuffer(cmd); value.PublishedFrame = value.Owner.framebuffer.CurrentFrame;
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
    }
}
