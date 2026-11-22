using System;
using System.Collections.Generic;
using Gallop.Live;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Attach ONLY to a session-owned cloned renderer, between GlobalFog and LiveBloom.
    // All three stay at native event550; ordering is list order, not invented event offsets.
    public sealed class LiveMonitorCaptureRenderFeature : ScriptableRendererFeature
    {
        public bool CapturePreScreenMakeup = true;
        public bool CaptureSavedMain = true;
        public bool CaptureStill = true;
        private CapturePass pass;
        private SavedMainPass saved;
        private StillCapturePass still;
        public override void Create()
        {
            pass=new CapturePass {renderPassEvent=RenderPassEvent.BeforeRenderingPostProcessing};
            // Native saved-main publication follows final composition's AfterRendering callback.
            saved=new SavedMainPass {renderPassEvent=MultiCameraCompositeRenderFeature.NativeCompositeEvent};
            // CapturePipeline.SetupCapture0x4B1067E uses native event600, not AfterRendering1000.
            still=new StillCapturePass {renderPassEvent=RenderPassEvent.AfterRenderingPostProcessing};
        }
        public override void AddRenderPasses(ScriptableRenderer renderer,ref RenderingData data)
        {
            if(LiveMonitorCaptureHooks.NeedsMainCapture(data.cameraData.camera))
            {if(CapturePreScreenMakeup)renderer.EnqueuePass(pass);if(CaptureSavedMain)renderer.EnqueuePass(saved);}
            if(CaptureStill&&LiveMonitorScreenCapture.NeedsCapture(data.cameraData.camera))renderer.EnqueuePass(still);
        }
        private sealed class CapturePass:ScriptableRenderPass
        {
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                var camera=data.cameraData.camera;
                if(!LiveMonitorCaptureHooks.NeedsMainCapture(camera))return;
                var source=data.cameraData.renderer.cameraColorTargetHandle;
                var descriptor=data.cameraData.cameraTargetDescriptor;
                var cmd=CommandBufferPool.Get("Monitor pre-screen-makeup");
                try
                {
                    var view=MultiCameraCompositeRenderFeature.CurrentImage(ref data,source,out _);
                    LiveMonitorCaptureHooks.BeforeBloom(cmd,camera,view);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally {CommandBufferPool.Release(cmd);}
            }
        }
        private sealed class SavedMainPass:ScriptableRenderPass
        {
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                var camera=data.cameraData.camera;
                if(!LiveMonitorCaptureHooks.NeedsMainCapture(camera))return;
                var source=data.cameraData.renderer.cameraColorTargetHandle;
                var cmd=CommandBufferPool.Get("Monitor saved main");
                try
                {
                    var view=MultiCameraCompositeRenderFeature.CurrentImage(ref data,source,out _);
                    LiveMonitorCaptureHooks.AfterMainRender(cmd,camera,view);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally{CommandBufferPool.Release(cmd);}
            }
        }
        private sealed class StillCapturePass:ScriptableRenderPass
        {
            public override void Execute(ScriptableRenderContext context,ref RenderingData data)
            {
                var camera=data.cameraData.camera;
                if(!LiveMonitorScreenCapture.NeedsCapture(camera))return;
                var target=data.cameraData.renderer.cameraColorTargetHandle;
                var view=MultiCameraCompositeRenderFeature.CurrentImage(ref data,target,out _);
                var command=CommandBufferPool.Get("Live one-shot still capture");
                try
                {
                    LiveMonitorScreenCapture.Record(camera,command,view,data.cameraData.cameraTargetDescriptor,Time.frameCount);
                    context.ExecuteCommandBuffer(command);
                }
                finally{CommandBufferPool.Release(command);}
            }
        }
        // Pure ordering function: caller must pass a CLONE'S list, never an asset/shared renderer feature list.
        public static List<ScriptableRendererFeature> OrderedCloneFeatures(IReadOnlyList<ScriptableRendererFeature> features,LiveMonitorCaptureRenderFeature capture)
        {
            if(capture==null)throw new ArgumentNullException(nameof(capture));
            var result=new List<ScriptableRendererFeature>();
            ScriptableRendererFeature fog=null,bloom=null;
            foreach(var feature in features)
            {
                if(feature is GlobalFogRenderFeature){if(fog!=null)throw new InvalidOperationException("Multiple fog owners");fog=feature;}
                if(feature is LiveBloomRenderFeature){if(bloom!=null)throw new InvalidOperationException("Multiple bloom owners");bloom=feature;}
                result.Add(feature);
            }
            if(bloom==null)throw new InvalidOperationException("Explicit native pre-bloom boundary unavailable.");
            result.Remove(capture);
            if(fog!=null)result.Remove(fog);
            int index=result.IndexOf(bloom);
            if(fog!=null)result.Insert(index++,fog);
            result.Insert(index,capture);
            return result;
        }
    }
}
