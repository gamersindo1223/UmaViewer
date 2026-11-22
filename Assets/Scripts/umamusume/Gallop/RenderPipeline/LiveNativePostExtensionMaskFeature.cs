using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Camera-local render targets for the source stage's real TransmittedLightMask passes. Install
    // before the550 post feature on the cloned renderer; frame-buffer549 rebinds resolved depth.
    public sealed class LiveNativePostExtensionMaskFeature : ScriptableRendererFeature
    {
        private LiveNativePostExtensionSession _session;
        private readonly Dictionary<Camera,MaskPass> _passes=new Dictionary<Camera,MaskPass>();
        public void Bind(LiveNativePostExtensionSession session){Release();_session=session ?? throw new ArgumentNullException(nameof(session));}
        public void RebindTargets(Camera camera,RTHandle color,RTHandle depth)
        {
            if(camera!=null && _passes.TryGetValue(camera,out var pass)){pass.Color=color;pass.Depth=depth;}
        }
        public override void Create(){Release();}
        protected override void Dispose(bool disposing){Release();}
        private void Release(){foreach(var p in _passes.Values)p.Dispose();_passes.Clear();}
        private MaskPass Get(Camera camera)
        {
            if(_session==null || !_session.TryGet(camera,out var state) || !state.Quality.TransmittedLight || !state.TransmittedLight.Enabled)return null;
            if(_passes.TryGetValue(camera,out var p) && !p.Disposed && ReferenceEquals(p.State,state))return p;
            p?.Dispose();p=new MaskPass(camera,state);_passes[camera]=p;return p;
        }
        public override void AddRenderPasses(ScriptableRenderer renderer,ref RenderingData data)
        {
            if(data.cameraData.cameraType!=CameraType.Game)return;var pass=Get(data.cameraData.camera);if(pass==null)return;
            pass.ConfigureInput(ScriptableRenderPassInput.Depth);renderer.EnqueuePass(pass);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer,in RenderingData data)
        {
            var p=Get(data.cameraData.camera);if(p!=null){p.Color=renderer.cameraColorTargetHandle;p.Depth=renderer.cameraDepthTargetHandle;}
        }
        private sealed class MaskPass : ScriptableRenderPass,IDisposable
        {
            internal readonly LiveNativePostExtensionState State;
            internal RTHandle Color,Depth;
            internal bool Disposed;
            private readonly Camera _camera;
            private RTHandle _mask,_depthAttachment;
            private readonly LiveNativePostExtensionDepth _depthTransport=new LiveNativePostExtensionDepth();
            internal MaskPass(Camera camera,LiveNativePostExtensionState state)
            {_camera=camera;State=state;renderPassEvent=(RenderPassEvent)550;state.Releasing+=Dispose;}
            public override void OnCameraSetup(CommandBuffer cmd,ref RenderingData data)
            {
                if(Color?.rt==null || Disposed)return;
                Vector2Int size=Color.useScaling?Color.GetScaledSize(Color.rtHandleProperties.currentViewportSize):new Vector2Int(Color.rt.width,Color.rt.height);
                var descriptor=LiveNativePostParameters.Target(size.x,size.y);
                descriptor.msaaSamples=1;
                RenderingUtils.ReAllocateIfNeeded(ref _mask,descriptor,FilterMode.Bilinear,TextureWrapMode.Clamp,name:"_LiveTransmittedMask");
                descriptor.graphicsFormat=GraphicsFormat.None;descriptor.depthStencilFormat=GraphicsFormat.D32_SFloat;
                RenderingUtils.ReAllocateIfNeeded(ref _depthAttachment,descriptor,FilterMode.Point,TextureWrapMode.Clamp,name:"_LiveTransmittedDepthAttachment");
            }
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                if(Disposed || !State.TransmittedLight.Enabled || _mask?.rt==null || Depth==null)return;
                if(State.StageRenderers==null)throw new InvalidOperationException("Transmitted light requires the live stage's explicit source renderer provider.");
                var cmd=CommandBufferPool.Get("Live.NativeTransmittedLightMask");
                try
                {
                    var mask=new LivePostTarget(_mask.rt);
                    if(Depth.rt==null)throw new InvalidOperationException("Native transmitted mask requires readable current scene depth.");
                    var size=Depth.useScaling?Depth.GetScaledSize(Depth.rtHandleProperties.currentViewportSize):new Vector2Int(Depth.rt.width,Depth.rt.height);
                    _depthTransport.Record(cmd,new LivePostTarget(Depth.rt,new RectInt(0,0,size.x,size.y)),_depthAttachment.nameID,new Rect(0,0,mask.Width,mask.Height),true);
                    LiveNativePostExtensionMask.Record(cmd,_camera,mask,_depthAttachment.nameID,State.StageRenderers,State.NativeSourceMaterial);
                    State.TransmittedLight.Mask=mask;
                    if(Color!=null){cmd.SetRenderTarget(Color.nameID);cmd.SetViewport(new Rect(0,0,mask.Width,mask.Height));}
                    context.ExecuteCommandBuffer(cmd);
                }
                finally{CommandBufferPool.Release(cmd);}
            }
            public void Dispose()
            {
                if(Disposed)return;Disposed=true;State.Releasing-=Dispose;State.TransmittedLight.Mask=null;
                _depthTransport.Dispose();_mask?.Release();_depthAttachment?.Release();_mask=_depthAttachment=null;Color=Depth=null;
            }
        }
    }
}
