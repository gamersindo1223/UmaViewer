using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

public sealed class LiveMonitorCaptureTests
{
    [Test]
    public void NativeMonitorTextureSizingUsesWidthRateThenIntegerAspectThenLowQuality()
    {
        Assert.That(LiveMonitorSession.TextureSize(1920,.25f,true),Is.EqualTo(new Vector2Int(480,270)));
        Assert.That(LiveMonitorSession.TextureSize(1920,.5f,true),Is.EqualTo(new Vector2Int(960,540)));
        Assert.That(LiveMonitorSession.TextureSize(1920,.25f,false),Is.EqualTo(new Vector2Int(288,162)));
    }
    [Test]
    public void SourceAspectCropIsNotStretchAndEqualAspectIsIdentity()
    {
        Assert.That(LiveMonitorSession.MainCopyUV(new Vector2Int(1920,1080),new Vector2Int(480,270)),Is.EqualTo(new Vector4(1,1,0,0)));
        var uv=LiveMonitorSession.MainCopyUV(new Vector2Int(1920,1080),new Vector2Int(256,256));
        Assert.That(uv.x,Is.EqualTo(.5625f).Within(1e-6));Assert.That(uv.z,Is.EqualTo(.21875f).Within(1e-6));
    }
    [Test]
    public void NativePassOrderingAppliesOnlyToSuppliedCloneAndLeavesOriginalListUntouched()
    {
        var bloom=ScriptableObject.CreateInstance<LiveBloomRenderFeature>();
        var fog=ScriptableObject.CreateInstance<GlobalFogRenderFeature>();
        var capture=ScriptableObject.CreateInstance<LiveMonitorCaptureRenderFeature>();
        try
        {
            var original=new List<ScriptableRendererFeature>{bloom,fog};
            var ordered=LiveMonitorCaptureRenderFeature.OrderedCloneFeatures(original,capture);
            Assert.That(original,Is.EqualTo(new ScriptableRendererFeature[]{bloom,fog}));
            Assert.That(ordered,Is.EqualTo(new ScriptableRendererFeature[]{fog,capture,bloom}));
        }
        finally {Object.DestroyImmediate(capture);Object.DestroyImmediate(fog);Object.DestroyImmediate(bloom);}
    }

    [Test]
    public void NoDedicatedCameraStillAcceptsBaseRtZeroDemandAndPreservesReplacementOwnership()
    {
        var root=new GameObject("baseRT");var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        var data=ScriptableObject.CreateInstance<LiveTimelineData>();var previous=new RenderTexture(4,4,0);var replacement=new RenderTexture(8,8,0);
        LiveMonitorSession session=null;
        try
        {
            data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};var control=root.AddComponent<LiveTimelineControl>();control.data=data;
            var context=new LiveMonitorSourceContext{MonitorTextures=new[]{previous}};
            session=new LiveMonitorSession(control,context,new Vector2Int(128,72),true,true,"");
            Assert.That(session.Cameras.Count,Is.Zero);Assert.That(session.Usage.SourceCount,Is.EqualTo(1));
            Assert.DoesNotThrow(()=>session.Usage.RecordConsumerResult(0,0));
            Assert.That(session.Usage.IsUseRenderTextureForMonitor(0),Is.True);
            var changed=new[]{replacement};context.MonitorTextures=changed;
            session.Dispose();session.Dispose();
            Assert.That(context.MonitorTextures,Is.SameAs(changed));Assert.That(replacement!=null,Is.True);Assert.That(previous!=null,Is.True);
        }
        finally{session?.Dispose();Object.DestroyImmediate(root);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);Object.DestroyImmediate(previous);Object.DestroyImmediate(replacement);}
    }
    [Test]
    public void ConstructorFailureLeavesContextAndHierarchyUntouched()
    {
        var root=new GameObject("failure");var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        try
        {
            data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};var control=root.AddComponent<LiveTimelineControl>();control.data=data;
            var context=new LiveMonitorSourceContext();var original=context.MonitorTextures;
            Assert.Throws<ArgumentOutOfRangeException>(()=>new LiveMonitorSession(control,context,Vector2Int.zero,true,true,""));
            Assert.That(context.MonitorTextures,Is.SameAs(original));Assert.That(root.transform.childCount,Is.Zero);
        }
        finally{Object.DestroyImmediate(root);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);}
    }

    [Test]
    public void SavedMainRetainsNormalFramebufferAgeDuringRedirectCapture()
    {
        var root=new GameObject("saved native main");
        var cameraObject=new GameObject("saved native output",typeof(Camera));
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        var normal=new RenderTexture(32,18,0);normal.Create();
        LiveMonitorSession session=null;
        try
        {
            data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};
            var control=root.AddComponent<LiveTimelineControl>();control.data=data;
            var sources=new LiveMonitorSourceContext();
            session=new LiveMonitorSession(control,sources,new Vector2Int(128,72),false,true,"");
            var camera=cameraObject.GetComponent<Camera>();camera.enabled=false;session.SetOutputCamera(camera);
            var retained=new LiveNativeFrameBuffer.CaptureStamp(1,17,8,4);
            using(var command=new CommandBuffer())
            {
                command.SetRenderTarget(normal);command.ClearRenderTarget(false,true,Color.cyan);
                session.RecordSavedMain(command,camera,LiveMonitorImageView.Full(normal),retained);
                Graphics.ExecuteCommandBuffer(command);
            }
            Assert.That(session.SavedMainStamp.RenderFrame,Is.EqualTo(17));
            Assert.That(session.SavedMainStamp.TimelineFrame,Is.EqualTo(8));
            Assert.That(session.SavedMainStamp.Sequence,Is.EqualTo(4));
            Assert.That(session.SavedMainStamp.AgeAt(20),Is.EqualTo(3));
            Assert.That(ReadPixel(sources.SavedMainCameraTexture).g,Is.GreaterThan(.99f));
            using(var command=new CommandBuffer())
                session.RecordSavedMain(command,camera,LiveMonitorImageView.Full(normal),default(LiveNativeFrameBuffer.CaptureStamp));
            Assert.That(session.SavedMainStamp.HasImage,Is.False,"Uninitialized normal pixels cannot be reported as a fresh capture.");
        }
        finally
        {
            session?.Dispose();normal.Release();Object.DestroyImmediate(normal);
            Object.DestroyImmediate(root);Object.DestroyImmediate(cameraObject);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);
        }
    }

    private static Color ReadPixel(RenderTexture target)
    {
        var old=RenderTexture.active;var read=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
        try{RenderTexture.active=target;read.ReadPixels(new Rect(target.width/2,target.height/2,1,1),0,0);read.Apply();return read.GetPixel(0,0);}
        finally{RenderTexture.active=old;Object.DestroyImmediate(read);}
    }

    [Test]
    public void PreBloomCaptureKeepsUnpoisonedSourceAndDoesNotReadFinalMainFrame()
    {
        var root=new GameObject("monitor test");var cameraObject=new GameObject("output");
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        var source=new RenderTexture(32,18,0);source.Create();
        LiveMonitorSession session=null;
        try
        {
            sheet.monitorCameraPosKeys=new List<LiveTimelineMonitorCameraPositionData>{new LiveTimelineMonitorCameraPositionData()};
            data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};
            var control=root.AddComponent<LiveTimelineControl>();control.data=data;
            var sources=new LiveMonitorSourceContext();
            // Test fixture only; production reads this data from installed native resources.
            var settings=new LiveMonitorCameraSettings {Near=1,Far=100,Fov=20,Rect=new Rect(0,0,1,1),
                LocalScale=Vector3.one,LocalRotation=Quaternion.identity,Background=Color.black,ClearFlags=CameraClearFlags.SolidColor};
            session=new LiveMonitorSession(control,sources,new Vector2Int(128,72),true,true,"",settings);
            var output=cameraObject.AddComponent<Camera>();session.SetOutputCamera(output);
            session.Usage.RecordConsumerResult(0,0);
            LiveMonitorCaptureHooks.Bind(output,session);
            var cmd=new CommandBuffer();
            try
            {
                cmd.SetRenderTarget(source);cmd.ClearRenderTarget(false,true,Color.red);
                // Invoke actual hook; destination must retain red when later post poisons source green.
                LiveMonitorCaptureHooks.BeforeBloom(cmd,output,source,new Vector2Int(32,18));
                cmd.SetRenderTarget(source);cmd.ClearRenderTarget(false,true,Color.green);
                Graphics.ExecuteCommandBuffer(cmd);
            }
            finally{cmd.Release();}
            Assert.That(ReadPixel(sources.MonitorTextures[0]).r,Is.GreaterThan(.99f));
            Assert.That(ReadPixel(source).g,Is.GreaterThan(.99f));
            Assert.That(session.IsSourceCameraActive(0),Is.False);
        }
        finally
        {
            session?.Dispose();source.Release();Object.DestroyImmediate(source);Object.DestroyImmediate(root);
            Object.DestroyImmediate(cameraObject);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);
        }
    }
}
