using System;
using System.Collections.Generic;
using Gallop.Live;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Per-camera source re-composition, matching ExcludeColorCorrection0x5581660/0x558C5D0.
    // NOT a silhouette blend: selected real meshes are drawn over a corrected proxy background.
    // Install only on the live session's cloned renderer, before ordinary opaque event250 draws.
    public sealed class LivePostExclusionRenderFeature : ScriptableRendererFeature
    {
        private LiveCameraPostRegistry _registry;
        private ILivePostExclusionActors _actors;
        private LiveNativeModelLayerMap _layers;
        private readonly Dictionary<Camera, Owner> _owners = new Dictionary<Camera, Owner>();
        public LiveCameraPostRegistry Registry => _registry;
        public Func<Camera,bool> IsPreColorCorrectionCamera;
        public void Bind(LiveCameraPostRegistry registry, ILivePostExclusionActors actors, LiveNativeModelLayerMap layers)
        {
            ReleaseOwners(); _registry=registry ?? throw new ArgumentNullException(nameof(registry));
            _actors=actors ?? throw new ArgumentNullException(nameof(actors)); _layers=layers ?? throw new ArgumentNullException(nameof(layers));
            // Fail at setup, not after moving objects in a render callback.
            layers.ResolveGraphicLayer(5); layers.ResolveGraphicLayer(10);
        }
        public bool TryGet(Camera camera,out LivePostExclusionState state)
        { state=null; if (camera==null || !_owners.TryGetValue(camera,out var owner)) return false; state=owner.State; return !state.Released; }
        public override void Create() { ReleaseOwners(); }
        protected override void Dispose(bool disposing) { ReleaseOwners(); }
        private void ReleaseOwners() { foreach(var value in _owners.Values) value.Dispose(); _owners.Clear(); }
        private Owner Get(Camera camera)
        {
            if (_registry==null || !_registry.TryGet(camera,out var post) || !post.IsEffectCamera) return null;
            if (IsPreColorCorrectionCamera!=null && !IsPreColorCorrectionCamera(camera)) return null;
            if (_owners.TryGetValue(camera,out var found) && !found.State.Released && ReferenceEquals(found.State.Post,post)) return found;
            found?.Dispose(); found=new Owner(camera,post,_actors,_layers); _owners[camera]=found; return found;
        }
        public override void AddRenderPasses(ScriptableRenderer renderer,ref RenderingData data)
        {
            if (data.cameraData.cameraType!=CameraType.Game) return;
            var owner=Get(data.cameraData.camera); if(owner==null) return;
            owner.State.Enabled=owner.State.Post.Quality.ColorCorrection && owner.State.Post.PreColorCorrection.Enabled;
            owner.State.Invalidate();
            if(!owner.State.Enabled) return;
            // Uses the actual bound depth attachment, then makes its own proxy-depth copy.
            // Requesting URP sampled Depth at250 would force an empty prepass on the dedicated
            // native renderer and violate its verified depth499 graph.
            renderer.EnqueuePass(owner.Compose); renderer.EnqueuePass(owner.Restore);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer,in RenderingData data)
        {
            var owner=Get(data.cameraData.camera); if(owner==null) return;
            owner.Color=renderer.cameraColorTargetHandle; owner.Depth=renderer.cameraDepthTargetHandle;
        }
        private sealed class Owner : IDisposable
        {
            public readonly LivePostExclusionState State;
            public readonly ComposePass Compose;
            public readonly RestorePass Restore;
            public RTHandle Color,Depth;
            private RTHandle _resolved,_corrected,_proxyDepth;
            private readonly LiveNativePostExtensionDepth _depthTransport=new LiveNativePostExtensionDepth();
            private readonly MaterialPropertyBlock _copyProperties=new MaterialPropertyBlock();
            private Material _copyMaterial;
            private readonly ILivePostExclusionActors _actors;
            private readonly LiveNativeModelLayerMap _layers;
            private readonly LiveNativePostRenderer _renderer;
            private CullingResults _originalCull;
            private int _originalMainLight;
            private bool _replacedCull;
            private LivePostExclusionLayerLease _foregroundLayers;
            private int _originalCameraMask;
            public Owner(Camera camera,LiveCameraPostState post,ILivePostExclusionActors actors,LiveNativeModelLayerMap layers)
            {
                State=new LivePostExclusionState(camera,post); _actors=actors; _layers=layers;
                _renderer=new LiveNativePostRenderer(post); Compose=new ComposePass(this); Restore=new RestorePass(this);
                post.Releasing+=Dispose;
            }
            private static Vector2Int Size(RTHandle target) => target.useScaling
                ? target.GetScaledSize(target.rtHandleProperties.currentViewportSize) : new Vector2Int(target.rt.width,target.rt.height);
            private bool Cull(ScriptableRenderContext context,Camera camera,int cullingMask,out CullingResults result)
            {
                if(!camera.TryGetCullingParameters(out var parameters)) { result=default;return false; }
                parameters.cullingMask=unchecked((uint)cullingMask); result=context.Cull(ref parameters);return true;
            }
            private void SetLayers(LivePostExclusionLayerLease lease,bool foreground)
            {
                var value=State.Post.PreColorCorrection;
                int count=Math.Min(LivePostExclusionPlan.NativeActorSlots,_actors.Count);
                for(int i=0;i<count;i++)
                {
                    if(foreground)
                    {
                        if(LivePostExclusionPlan.ForegroundModel(value.ExcludeCharacters,i)) lease.Set(_actors.Models(i),_layers.ResolveGraphicLayer(5));
                        if(LivePostExclusionPlan.ForegroundShadow(value.ExcludeShadows,i)) lease.Set(_actors.Shadows(i),_layers.ResolveGraphicLayer(5));
                    }
                    else
                    {
                        if(LivePostExclusionPlan.HideModel(value.ExcludeCharacters,value.ExcludeShadows,i)) lease.Set(_actors.Models(i),_layers.ResolveGraphicLayer(10));
                        if(LivePostExclusionPlan.HideShadow(value.ExcludeShadows,i)) lease.Set(_actors.Shadows(i),_layers.ResolveGraphicLayer(10));
                    }
                }
            }
            private static void DrawProxy(ScriptableRenderContext context,ref RenderingData data,CullingResults cull,Camera camera,int mask,bool opaque)
            {
                // CustomRenderSupport.DrawRenderer0x512A570 does DEFAULT and FORWARD tag arrays
                // in separate draws with native opaque0x3B/transparent0x17 sorting, layerMask and
                // renderingLayerMask1. Source material pass states (alpha/depth/stencil) survive.
                var sort=new SortingSettings(camera) { criteria=opaque ? (SortingCriteria)0x3B : (SortingCriteria)0x17 };
                var filter=new FilteringSettings(opaque ? RenderQueueRange.opaque : RenderQueueRange.transparent,mask,1u);
                var draw=new DrawingSettings(new ShaderTagId("SRPDefaultUnlit"),sort) {
                    perObjectData=data.perObjectData,enableDynamicBatching=data.supportsDynamicBatching,enableInstancing=true,
                    mainLightIndex=data.lightData.mainLightIndex
                };
                context.DrawRenderers(cull,ref draw,ref filter);
                draw.SetShaderPassName(0,new ShaderTagId("PreUniversalForward"));
                draw.SetShaderPassName(1,new ShaderTagId("UniversalForward"));
                draw.SetShaderPassName(2,new ShaderTagId("AfterUniversalForward"));
                draw.SetShaderPassName(3,new ShaderTagId("UniversalForwardOnly"));
                draw.SetShaderPassName(4,new ShaderTagId("Outline"));
                context.DrawRenderers(cull,ref draw,ref filter);
            }
            private static int MatchLightIndices(CullingResults original,CullingResults recull,int originalMain)
            {
                var sourceMap=original.GetLightIndexMap(Allocator.Temp);var targetMap=recull.GetLightIndexMap(Allocator.Temp);
                try
                {
                    var a=original.visibleLights;var b=recull.visibleLights;int main=-1;
                    for(int i=0;i<targetMap.Length;i++)
                    {
                        int match=-1;for(int j=0;j<a.Length;j++)if(b[i].light!=null && b[i].light==a[j].light){match=j;break;}
                        if(match<0)throw new InvalidOperationException("Native pre-color recull found a light absent from the uploaded camera light set.");
                        targetMap[i]=sourceMap[match];if(match==originalMain)main=i;
                    }
                    recull.SetLightIndexMap(targetMap);return main;
                }
                finally{targetMap.Dispose();sourceMap.Dispose();}
            }
            private void Record(ScriptableRenderContext context,ref RenderingData data)
            {
                if(State.Released || !State.Enabled || Color?.rt==null || Depth==null) return;
                var camera=State.Camera; int mask=camera.cullingMask; var size=Size(Color);
                var descriptor=LiveNativePostParameters.Target(size.x,size.y);
                RenderingUtils.ReAllocateIfNeeded(ref _resolved,descriptor,FilterMode.Bilinear,TextureWrapMode.Clamp,name:"_LivePreColorSource");
                RenderingUtils.ReAllocateIfNeeded(ref _corrected,descriptor,FilterMode.Bilinear,TextureWrapMode.Clamp,name:"_LivePreColorCorrected");
                _originalCull=data.cullResults;_originalMainLight=data.lightData.mainLightIndex;_replacedCull=false;
                var cmd=CommandBufferPool.Get("Live.NativePreColorComposition250");
                try
                {
                    // Unity already bound/cleared the camera attachments at this event. Proxy writes
                    // to those SAME color/depth buffers; no second camera render/no stale clear image.
                    cmd.SetRenderTarget(Color.nameID,Depth.nameID);cmd.SetViewport(new Rect(0,0,size.x,size.y));
                    context.ExecuteCommandBuffer(cmd);cmd.Clear();
                    using(var hidden=new LivePostExclusionLayerLease())
                    {
                        SetLayers(hidden,false);
                        if(!Cull(context,camera,mask,out var background)) throw new InvalidOperationException("Native pre-color proxy cannot obtain culling parameters.");
                        var proxyData=data;proxyData.lightData.mainLightIndex=MatchLightIndices(_originalCull,background,_originalMainLight);
                        DrawProxy(context,ref proxyData,background,camera,mask,true);
                        DrawProxy(context,ref proxyData,background,camera,mask,false);
                    }
                    if(Color.rt.antiAliasing>1 && Color.rt.bindTextureMS) cmd.ResolveAntiAliasedSurface(Color.rt,_resolved.rt);
                    else Blitter.BlitCameraTexture(cmd,Color,_resolved);
                    LivePostTarget? sampledDepth=null;
                    if(State.Post.PreColorCorrection.Mode!=0)
                    {
                        if(Depth.rt==null)throw new InvalidOperationException("Depth-aware native pre-color correction requires the actual proxy scene depth attachment.");
                        var depthDescriptor=descriptor;depthDescriptor.graphicsFormat=GraphicsFormat.R32_SFloat;
                        RenderingUtils.ReAllocateIfNeeded(ref _proxyDepth,depthDescriptor,FilterMode.Point,TextureWrapMode.Clamp,name:"_LivePreColorProxyDepth");
                        var depthSize=Size(Depth);
                        _depthTransport.Record(cmd,new LivePostTarget(Depth.rt,new RectInt(0,0,depthSize.x,depthSize.y)),_proxyDepth.nameID,new Rect(0,0,size.x,size.y),false);
                        sampledDepth=new LivePostTarget(_proxyDepth.rt);
                    }
                    var source=new LivePostTarget(_resolved.rt);
                    //0x558CAB8 executes correction on background before selected actual foreground.
                    // The native pass runs without an exclusion texture; the later geometry is the mask.
                    _renderer.RenderPreColorCorrection(cmd,camera,source,new LivePostTarget(_corrected.rt),sampledDepth);
                    if(_copyMaterial==null)_copyMaterial=CoreUtils.CreateEngineMaterial(LiveNativePostRenderer.LoadShader("PostBlit_Rich"));
                    _copyProperties.Clear();LiveNativePostParameters.Texture(_copyProperties,"_MainTex",new LivePostTarget(_corrected.rt));
                    LiveNativePostParameters.Vector(_copyProperties,"_DimmerColor",UnityEngine.Color.white);
                    cmd.SetRenderTarget(Color.nameID,RenderBufferLoadAction.Load,RenderBufferStoreAction.Store,
                        Depth.nameID,RenderBufferLoadAction.Load,RenderBufferStoreAction.Store);
                    cmd.SetViewport(new Rect(0,0,size.x,size.y));
                    CoreUtils.DrawFullScreen(cmd,_copyMaterial,_copyProperties,0);
                    context.ExecuteCommandBuffer(cmd);cmd.Clear();
                    _foregroundLayers=new LivePostExclusionLayerLease();SetLayers(_foregroundLayers,true);
                    _originalCameraMask=mask;camera.cullingMask=_layers.GraphicMask(5);
                    if(!Cull(context,camera,camera.cullingMask,out var foreground)) throw new InvalidOperationException("Native pre-color foreground cannot obtain culling parameters.");
                    // Native0x558CBA1 publishes foreground cull to the ordinary250 opaque/450
                    // transparent passes. Keep that ordering (skybox/projectors/alpha included),
                    // not an early all-at-once foreground redraw. Restore full cull before depth499.
                    data.lightData.mainLightIndex=MatchLightIndices(_originalCull,foreground,_originalMainLight);
                    data.cullResults=foreground;_replacedCull=true;State.MarkRecorded(Time.frameCount);
                }
                catch { data.cullResults=_originalCull;data.lightData.mainLightIndex=_originalMainLight;RestoreObjects();_replacedCull=false;State.Invalidate();throw; }
                finally { CommandBufferPool.Release(cmd); }
            }
            private void RestoreObjects()
            {
                if(_foregroundLayers==null)return;
                _foregroundLayers.Dispose();_foregroundLayers=null;
                if(State.Camera!=null && State.Camera.cullingMask==_layers.GraphicMask(5))State.Camera.cullingMask=_originalCameraMask;
            }
            public sealed class ComposePass : ScriptableRenderPass
            {
                private readonly Owner _owner;
                internal ComposePass(Owner owner) { _owner=owner;renderPassEvent=(RenderPassEvent)LivePostExclusionPlan.ComposeEvent; }
                public override void Execute(ScriptableRenderContext context,ref RenderingData data) => _owner.Record(context,ref data);
            }
            public sealed class RestorePass : ScriptableRenderPass
            {
                private readonly Owner _owner;
                internal RestorePass(Owner owner) { _owner=owner;renderPassEvent=(RenderPassEvent)LivePostExclusionPlan.RestoreEvent; }
                public override void Execute(ScriptableRenderContext context,ref RenderingData data)
                { if(_owner._replacedCull) {data.cullResults=_owner._originalCull;data.lightData.mainLightIndex=_owner._originalMainLight;_owner.RestoreObjects();_owner._replacedCull=false;} }
                public override void OnCameraCleanup(CommandBuffer cmd) { _owner.RestoreObjects();_owner._replacedCull=false; }
            }
            public void Dispose()
            {
                if(State.Released)return; State.Released=true;State.Invalidate();State.Post.Releasing-=Dispose;
                RestoreObjects();_renderer.Dispose();_depthTransport.Dispose();CoreUtils.Destroy(_copyMaterial);_copyMaterial=null;
                _resolved?.Release();_corrected?.Release();_proxyDepth?.Release();_resolved=_corrected=_proxyDepth=null;Color=Depth=null;
            }
        }
    }
}
