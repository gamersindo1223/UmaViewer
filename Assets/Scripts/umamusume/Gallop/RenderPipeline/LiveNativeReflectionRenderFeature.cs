using System;
using System.Collections.Generic;
using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Camera-owned October reflection passes. The real registered mirror camera is
    /// independently culled/lit by URP and the existing native shadow owner. This feature
    /// selects only SimpleMirrorCaster when native quality requests it, otherwise the
    /// existing ordinary native scheduler draws its exact default/forward groups.
    /// </summary>
    public sealed class LiveNativeReflectionRenderFeature : ScriptableRendererFeature
    {
        public const int NativeInvertBeginEvent = 0;
        public const int NativeOpaqueEvent = 250;
        public const int NativeTransparentEvent = 450;
        public const int NativeBlurEvent = 550;
        public const int NativeInvertEndEvent = 1000;
        public const string SimpleCasterLightMode = "SimpleMirrorCaster";
        // CreateInstance can first touch this type inside Unity's serialization constructor.
        // Resolve native shader IDs only when a render method needs them, after OnEnable.
        static class ShaderBindings
        {
            internal static readonly List<ShaderTagId> SimpleTags = new List<ShaderTagId> { new ShaderTagId(SimpleCasterLightMode) };
            internal static readonly int InvertId = Shader.PropertyToID("_GlobalInvertCulling");
            static ShaderBindings() { } // Prevent beforefieldinit from moving Unity calls into feature construction.
        }
        readonly Dictionary<Camera, CameraWork> cameras = new Dictionary<Camera, CameraWork>();
        readonly Dictionary<Camera, WaterWork> waters = new Dictionary<Camera, WaterWork>();
        LiveNativeReflectionSession session;
        public LiveNativeReflectionSession Session => session;
        public void Bind(LiveNativeReflectionSession owner)
        {
            if (owner == null || owner.IsDisposed) throw new ArgumentException("A live reflection session is required.", nameof(owner));
            ReleasePasses(); session = owner;
        }
        public void Unbind() { ReleasePasses(); session = null; }
        public override void Create() => ReleasePasses();
        protected override void Dispose(bool disposing) => ReleasePasses();
        void OnDestroy() => Unbind();
        public void ForgetCamera(Camera camera)
        {
            if (ReferenceEquals(camera, null)) return;
            if (cameras.TryGetValue(camera, out var work)) { cameras.Remove(camera); work.Dispose(); }
            waters.Remove(camera);
        }
        void ReleasePasses()
        {
            foreach (var work in cameras.Values) work.Dispose(); cameras.Clear(); waters.Clear();
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            if (session == null || session.IsDisposed || data.cameraData.camera == null || data.cameraData.cameraType != CameraType.Game) return;
            var camera = data.cameraData.camera;
            if (session.TryGetCamera(camera, out var descriptor))
            {
                if (!descriptor.IsPrepared) return;
                LiveNativeCharacterRenderFeature.ValidateRenderer(renderer);
                if (camera.stereoEnabled || data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                    throw new NotSupportedException("Native reflection source shaders have no decoded XR/array transport.");
                if (!cameras.TryGetValue(camera, out var work) || !ReferenceEquals(work.Descriptor, descriptor))
                {
                    work?.Dispose(); work = new CameraWork(this, descriptor); cameras[camera] = work;
                }
                work.Color = work.Depth = null; work.Submissions.Clear();
                renderer.EnqueuePass(work.Begin);
                if (descriptor.IsSimpleMirror) { renderer.EnqueuePass(work.Opaque); renderer.EnqueuePass(work.Transparent); }
                if (descriptor.EnableBlur) renderer.EnqueuePass(work.Blur);
                renderer.EnqueuePass(work.End);
            }
            else if (session.HasWaterSource(camera))
            {
                if (!waters.TryGetValue(camera, out var work)) { work = new WaterWork(this, camera); waters.Add(camera, work); }
                work.Color = work.Depth = null; renderer.EnqueuePass(work.Pass);
            }
            else ForgetCamera(camera);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            var camera = data.cameraData.camera;
            if (camera == null) return;
            if (cameras.TryGetValue(camera, out var work) && Alive(work))
            { work.Color = renderer.cameraColorTargetHandle; work.Depth = renderer.cameraDepthTargetHandle; }
            if (waters.TryGetValue(camera, out var water) && session != null && session.HasWaterSource(camera))
            { water.Color = renderer.cameraColorTargetHandle; water.Depth = renderer.cameraDepthTargetHandle; }
        }
        // The native framebuffer establishes/rebinds the actual colour/depth attachments.
        // These references are borrowed and must never outlive their source camera.
        public void RebindTargets(Camera camera, RTHandle color, RTHandle depth)
        {
            if (cameras.TryGetValue(camera, out var work)) { work.Color = color; work.Depth = depth; }
            if (waters.TryGetValue(camera, out var water)) { water.Color = color; water.Depth = depth; }
        }
        bool Alive(CameraWork work) => session != null && !session.IsDisposed && !work.Descriptor.IsDisposed
            && session.TryGetCamera(work.Descriptor.Camera, out var value) && ReferenceEquals(value, work.Descriptor);
        public bool TryGetSubmittedEvents(Camera camera, out IReadOnlyList<int> events)
        {
            events = null;
            if (!cameras.TryGetValue(camera, out var work) || !Alive(work)) return false;
            events = work.Submissions.AsReadOnly(); return true;
        }
        public static Vector2Int BlurDimensions(Vector2Int input, int downSample)
        {
            if (downSample < 0 || downSample > 30) throw new ArgumentOutOfRangeException(nameof(downSample));
            var size = new Vector2Int(input.x >> downSample, input.y >> downSample);
            if (size.x <= 0 || size.y <= 0) throw new InvalidOperationException("Native blur downsample produces a zero-sized target.");
            return size;
        }
        public static DrawingSettings SimpleDrawingSettings(ref RenderingData data, bool opaque)
            => RenderingUtils.CreateDrawingSettings(ShaderBindings.SimpleTags, ref data, opaque ? SortingCriteria.CommonOpaque : SortingCriteria.CommonTransparent);
        public static FilteringSettings SimpleFilteringSettings(bool opaque, uint renderLayerMask)
            => new FilteringSettings(opaque ? RenderQueueRange.opaque : RenderQueueRange.transparent, -1, renderLayerMask);
        static void RestoreTarget(CommandBuffer command, RTHandle color, RTHandle depth, in UnityEngine.Rendering.Universal.CameraData data)
        {
            if (color == null || depth == null) throw new InvalidOperationException("Native reflection camera attachments were not bound.");
            CoreUtils.SetRenderTarget(command, color, depth);
            if (color.rt == null || color.rt == data.camera.targetTexture) command.SetViewport(data.camera.pixelRect);
            else
            {
                var size = new Vector2Int(data.cameraTargetDescriptor.width, data.cameraTargetDescriptor.height);
                if (color.useScaling) size = color.GetScaledSize(size);
                command.SetViewport(new Rect(0, 0, size.x, size.y));
            }
        }
        sealed class CameraWork : IDisposable
        {
            internal readonly LiveNativeReflectionRenderFeature Owner;
            internal readonly LiveNativeReflectionCamera Descriptor;
            internal readonly BeginPass Begin;
            internal readonly DrawPass Opaque, Transparent;
            internal readonly BlurPass Blur;
            internal readonly EndPass End;
            internal readonly List<int> Submissions = new List<int>();
            internal RTHandle Color, Depth;
            internal Material BlurMaterial;
            internal LiveNativeReflectionRenderState RenderState;
            internal CameraWork(LiveNativeReflectionRenderFeature owner, LiveNativeReflectionCamera descriptor)
            {
                Owner = owner; Descriptor = descriptor; descriptor.Releasing += OnRelease;
                Begin = new BeginPass(this); Opaque = new DrawPass(this,true); Transparent = new DrawPass(this,false);
                Blur = new BlurPass(this); End = new EndPass(this);
            }
            void OnRelease(Camera camera) => Owner.ForgetCamera(camera);
            public void Dispose()
            {
                Descriptor.Releasing -= OnRelease;
                CoreUtils.Destroy(BlurMaterial); BlurMaterial = null; Color = Depth = null; Submissions.Clear(); RenderState = null;
            }
        }
        sealed class BeginPass : ScriptableRenderPass
        {
            readonly CameraWork work;
            internal BeginPass(CameraWork work) { this.work = work; renderPassEvent = (RenderPassEvent)NativeInvertBeginEvent; }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Alive(work)) return;
                var command = CommandBufferPool.Get("Native reflection begin culling inversion");
                try
                {
                    work.RenderState = new LiveNativeReflectionRenderState(); work.RenderState.Begin(command);
                    context.ExecuteCommandBuffer(command); work.Submissions.Add(NativeInvertBeginEvent);
                }
                finally { CommandBufferPool.Release(command); }
            }
        }
        sealed class DrawPass : ScriptableRenderPass
        {
            readonly CameraWork work; readonly bool opaque;
            internal DrawPass(CameraWork work,bool opaque)
            {this.work=work;this.opaque=opaque;renderPassEvent=(RenderPassEvent)(opaque?NativeOpaqueEvent:NativeTransparentEvent);}
            public override void OnCameraSetup(CommandBuffer command, ref RenderingData data)
            { if(work.Color!=null && work.Depth!=null)ConfigureTarget(work.Color,work.Depth); }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if(!work.Owner.Alive(work) || !work.Descriptor.IsSimpleMirror || data.cameraData.camera!=work.Descriptor.Camera)return;
                var command=CommandBufferPool.Get("Native SimpleMirrorCaster");
                try
                {
                    RestoreTarget(command,work.Color,work.Depth,data.cameraData);
                    if(work.RenderState==null)throw new InvalidOperationException("Native reflection begin pass did not execute.");
                    work.RenderState.SetDraw(command,opaque,data.cameraData.IsCameraProjectionMatrixFlipped());
                    context.ExecuteCommandBuffer(command);command.Clear();
                    var drawing=SimpleDrawingSettings(ref data,opaque);
                    var filtering=SimpleFilteringSettings(opaque,work.Descriptor.RenderingLayerMask);
                    // Native MirrorCasterPass0x5121C90/0x5121CC0 requests one LightMode;
                    // a supported material without that tag is legitimately absent, never
                    // rendered with an override shader or a nearest fallback material.
                    context.DrawRenderers(data.cullResults,ref drawing,ref filtering);
                    work.Submissions.Add(opaque?NativeOpaqueEvent:NativeTransparentEvent);
                }
                catch
                {
                    command.Clear();work.RenderState?.Restore(command);context.ExecuteCommandBuffer(command);throw;
                }
                finally{CommandBufferPool.Release(command);}
            }
        }
        sealed class BlurPass : ScriptableRenderPass
        {
            readonly CameraWork work;
            readonly int a,b;
            internal BlurPass(CameraWork work)
            {
                this.work=work;renderPassEvent=(RenderPassEvent)NativeBlurEvent;
                a=Shader.PropertyToID("_LiveNativeReflectionBlurA"+work.Descriptor.Camera.GetInstanceID());
                b=Shader.PropertyToID("_LiveNativeReflectionBlurB"+work.Descriptor.Camera.GetInstanceID());
            }
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                if(!work.Owner.Alive(work) || !work.Descriptor.EnableBlur)return;
                if(work.Color==null || work.Depth==null)throw new InvalidOperationException("Reflection blur source attachments missing.");
                if(work.BlurMaterial==null)work.BlurMaterial=work.Owner.session.Shaders.CreateHelper(LiveNativeReflectionShaderLibrary.FastBlur);
                var native=work.Descriptor;
                var size=BlurDimensions(new Vector2Int(data.cameraData.cameraTargetDescriptor.width,data.cameraData.cameraTargetDescriptor.height),native.BlurDownSample);
                var command=CommandBufferPool.Get("Native reflection BlurOptimizePass");bool allocated=false, succeeded=false;
                try
                {
                    // Native temp target helper uses Default format/depth0; MSAA resolves at
                    // framebuffer549, before flare549/this550. Never sample unresolved MSAA.
                    command.GetTemporaryRT(a,size.x,size.y,0,FilterMode.Bilinear);
                    command.GetTemporaryRT(b,size.x,size.y,0,FilterMode.Bilinear);allocated=true;
                    float scale=1f/(1<<native.BlurDownSample);
                    work.BlurMaterial.SetVector("_Parameter",new Vector4(scale*native.BlurSize,-native.BlurSize*scale,0,0));
                    command.SetInvertCulling(false);
                    command.Blit(work.Color.nameID,a,work.BlurMaterial,0);
                    // Native0x510008A executes the downsample before changing parameter
                    // values. Deferred commands must not see the final iteration's material.
                    context.ExecuteCommandBuffer(command);command.Clear();
                    int vertical=native.BlurSgx?3:1,horizontal=native.BlurSgx?4:2;
                    for(int i=0;i<native.BlurIterations;i++)
                    {
                        work.BlurMaterial.SetVector("_Parameter",new Vector4(scale*native.BlurSize+i,-native.BlurSize*scale-i,0,0));
                        command.Blit(a,b,work.BlurMaterial,vertical);command.Blit(b,a,work.BlurMaterial,horizontal);
                        context.ExecuteCommandBuffer(command);command.Clear();
                    }
                    command.Blit(a,work.Color.nameID);
                    RestoreTarget(command,work.Color,work.Depth,data.cameraData);
                    command.SetInvertCulling(true);command.SetGlobalFloat(ShaderBindings.InvertId,1f);
                    context.ExecuteCommandBuffer(command);command.Clear();work.Submissions.Add(NativeBlurEvent);succeeded=true;
                }
                finally
                {
                    command.Clear();if(allocated){command.ReleaseTemporaryRT(a);command.ReleaseTemporaryRT(b);}
                    try
                    {
                        RestoreTarget(command,work.Color,work.Depth,data.cameraData);
                        if(!succeeded)work.RenderState?.Restore(command);
                        context.ExecuteCommandBuffer(command);
                    }
                    finally{CommandBufferPool.Release(command);}
                }
            }
        }
        sealed class EndPass : ScriptableRenderPass
        {
            readonly CameraWork work;
            internal EndPass(CameraWork work){this.work=work;renderPassEvent=(RenderPassEvent)NativeInvertEndEvent;}
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                if(!work.Owner.Alive(work))return;
                var command=CommandBufferPool.Get("Native reflection end culling inversion");
                try{work.RenderState?.Restore(command);context.ExecuteCommandBuffer(command);work.Submissions.Add(NativeInvertEndEvent);work.Owner.session.Rendered(work.Descriptor);}
                finally{CommandBufferPool.Release(command);}
            }
            public override void OnCameraCleanup(CommandBuffer command)
            {
                work.RenderState?.Restore(command);work.RenderState=null;
            }
        }
        sealed class WaterWork
        {
            internal readonly LiveNativeReflectionRenderFeature Owner;internal readonly Camera Camera;
            internal readonly WaterPass Pass;internal RTHandle Color,Depth;
            internal WaterWork(LiveNativeReflectionRenderFeature owner,Camera camera){Owner=owner;Camera=camera;Pass=new WaterPass(this);}
        }
        sealed class WaterPass : ScriptableRenderPass
        {
            readonly WaterWork work;
            internal WaterPass(WaterWork work)
            {this.work=work;renderPassEvent=RenderPassEvent.BeforeRenderingTransparents;}
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                if(work.Owner.session==null || work.Owner.session.IsDisposed || data.cameraData.camera!=work.Camera)return;
                var command=CommandBufferPool.Get("Native water footprint history");
                try
                {
                    work.Owner.session.RecordWaterWaves(work.Camera,command,data.cameraData.GetViewMatrix(),data.cameraData.GetProjectionMatrix());
                    RestoreTarget(command,work.Color,work.Depth,data.cameraData);
                    context.ExecuteCommandBuffer(command);
                }
                finally{CommandBufferPool.Release(command);}
            }
        }
    }
}
