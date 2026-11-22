using System;
using System.Collections.Generic;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveMonitorLifecycleTests
{
    private readonly List<Object> objects=new List<Object>();
    private T Own<T>(T value) where T:Object {objects.Add(value);return value;}
    [TearDown] public void TearDown(){foreach(var value in objects)if(value!=null)Object.DestroyImmediate(value);objects.Clear();}
    private LiveTimelineControl Control()
    {
        var control=Own(new GameObject("monitor owner")).AddComponent<LiveTimelineControl>();
        control.data=Own(ScriptableObject.CreateInstance<LiveTimelineData>());
        var sheet=Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
        sheet.monitorCameraPosKeys.Add(new LiveTimelineMonitorCameraPositionData());
        control.data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};return control;
    }
    private LiveMonitorCameraSettings Settings()=>new LiveMonitorCameraSettings {Near=.1f,Far=20,Fov=30,LocalScale=Vector3.one,LocalRotation=Quaternion.identity,Rect=new Rect(0,0,1,1)};
    private Camera Camera()=>Own(new GameObject("explicit camera")).AddComponent<Camera>();
    [Test]
    public void ImageViewsComposeViewportPaddingCropAndFlipExactlyOnce()
    {
        var view=LiveMonitorImageView.Viewport(new RenderTargetIdentifier(123),new Vector2Int(29,37),new RectInt(3,5,17,23),true);
        Assert.That(view.Size,Is.EqualTo(new Vector2Int(17,23)));
        Assert.That(view.ScaleBias,Is.EqualTo(new Vector4(17f/29,-23f/37,3f/29,28f/37)));
        var crop=view.Crop(new Vector4(.5f,.25f,.2f,.3f));
        Assert.That(crop.ScaleBias.x,Is.EqualTo(8.5f/29));
        Assert.That(crop.ScaleBias.w,Is.EqualTo(28f/37-23f/37*.3f));
        Assert.Throws<ArgumentOutOfRangeException>(()=>LiveMonitorImageView.Viewport(123,new Vector2Int(20,20),new RectInt(19,0,3,2)));
    }
    [Test]
    public void ResizeRollbackKeepsPublishedCameraAndConsumerReferencesAndRebindsOnSuccess()
    {
        LiveMonitorGpuFixture.RequireGpu();var control=Control();var output=Camera();bool fail=false;
        var context=new LiveMonitorSourceContext();
        Func<int,int,string,RenderTexture> allocator=(w,h,n)=>
        {if(fail&&n=="MonitorCameraSource0")throw new InvalidOperationException("allocation witness");var rt=new RenderTexture(w,h,0){name=n};rt.Create();return rt;};
        using(var session=new LiveMonitorSession(control,context,new Vector2Int(128,72),false,true,"",Settings(),allocator))
        {
            LiveMonitorCaptureHooks.Bind(output,session);var original=context.MonitorTextures[0];var source=session.Cameras[0].targetTexture;var saved=context.SavedMainCameraTexture;
            var go=Own(new GameObject("display"));var renderer=go.AddComponent<MeshRenderer>();
            var material=Own(new Material(Shader.Find("UmaViewer/Live/Monitor")));material.name="movie";renderer.sharedMaterial=material;
            using(var binding=new LiveMonitorBinding(new[]{new MovieMaterialController.MovieMaterialInfo {MovieMaterial=material}},context,null))
            {
                binding.Capture(go,null);binding.Bind();var runtime=binding.BorrowOwnedMaterial(renderer);runtime.mainTexture=original;
                fail=true;Assert.Throws<InvalidOperationException>(()=>session.Resize(new Vector2Int(257,143),false,false));
                Assert.That(context.MonitorTextures[0],Is.SameAs(original));Assert.That(session.Cameras[0].targetTexture,Is.SameAs(source));
                Assert.That(context.SavedMainCameraTexture,Is.SameAs(saved));Assert.That(runtime.mainTexture,Is.SameAs(original));
                fail=false;Assert.That(session.Resize(new Vector2Int(257,143),false,false),Is.True);
                Assert.That(runtime.mainTexture,Is.SameAs(context.MonitorTextures[0]));Assert.That(original==null,Is.True);
                Assert.That(session.ResourceGeneration,Is.EqualTo(2));Assert.That(session.CaptureStamp(0).HasImage,Is.False);
            }
            var next=Camera();LiveMonitorCaptureHooks.Bind(next,session);
            Assert.That(LiveMonitorCaptureHooks.NeedsMainCapture(output),Is.False);Assert.That(LiveMonitorCaptureHooks.NeedsMainCapture(next),Is.True);
        }
        Assert.That(LiveMonitorSession.IsMonitorCamera(output),Is.False);
    }
    [Test]
    public void LateMovieNativeTemplateWinsSameNameDifferentSourceWithoutResettingAtRuntimeBorrow()
    {
        var shader=Shader.Find("UmaViewer/Live/Monitor");Assert.That(shader,Is.Not.Null);
        var go=Own(new GameObject("ordered overlap"));var renderer=go.AddComponent<MeshRenderer>();
        var original=Own(new Material(shader){name="coupled"});var wash=Own(new Material(shader){name="coupled"});
        var movie=Own(new Material(shader){name="coupled"});wash.SetColor("_ColorFade",Color.red);movie.SetColor("_ColorFade",Color.blue);
        movie.SetTextureScale("_FilterTex",new Vector2(2,3));renderer.sharedMaterial=original;
        using(var coordinated=RendererMaterialLease.Acquire(renderer,0,wash))
        using(var binding=new LiveMonitorBinding(new[]{new MovieMaterialController.MovieMaterialInfo {MovieMaterial=movie}},new LiveMonitorSourceContext(),null))
        {
            binding.Capture(go,null);
            Assert.Throws<InvalidOperationException>(()=>RendererMaterialLease.Acquire(renderer,0,movie),"Generic acquisition cannot waive source identity.");
            binding.Bind(r=>coordinated.Material,(r,i,source)=>{coordinated.ApplyNativeTemplate(source);LiveMonitorShaders.Translate(coordinated.Material);return coordinated.Material;});
            Assert.That(binding.BoundTargetCount,Is.EqualTo(1));Assert.That(renderer.sharedMaterial,Is.SameAs(coordinated.Material));
            Assert.That(renderer.sharedMaterial.GetColor("_ColorFade"),Is.EqualTo(Color.blue));
            Assert.That(renderer.sharedMaterial.GetTextureScale("_FilterTex"),Is.EqualTo(new Vector2(2,3)));
            renderer.sharedMaterial.SetColor("_ColorFade",Color.green);
            using(var uv=RendererMaterialLease.Acquire(renderer,0,coordinated.Material))
                Assert.That(uv.Material.GetColor("_ColorFade"),Is.EqualTo(Color.green));
            Assert.That(movie.GetColor("_ColorFade"),Is.EqualTo(Color.blue));Assert.That(wash.GetColor("_ColorFade"),Is.EqualTo(Color.red));
        }
        Assert.That(renderer.sharedMaterial,Is.SameAs(original));
    }
    [Test]
    public void ScreenCaptureSelectionRefiresOnlyWhenSelectedFrameChanges()
    {
        var keys=new LiveTimelineKeyScreenCaptureDataList();keys.Add(new LiveTimelineKeyScreenCaptureData{frame=10,CaptureId=1});keys.Add(new LiveTimelineKeyScreenCaptureData{frame=20,CaptureId=2});
        var evaluator=new LiveMonitorScreenCaptureEvaluator();var ids=new List<int>();
        Assert.That(evaluator.Evaluate(keys,9,(id,scale)=>ids.Add(id)),Is.False);
        Assert.That(evaluator.Evaluate(keys,10,(id,scale)=>ids.Add(id)),Is.True);
        Assert.That(evaluator.Evaluate(keys,19,(id,scale)=>ids.Add(id)),Is.False);
        evaluator.Evaluate(keys,20,(id,scale)=>ids.Add(id));evaluator.Evaluate(keys,10,(id,scale)=>ids.Add(id));
        Assert.That(ids,Is.EqualTo(new[]{1,2,1}));
        Assert.That(new LiveTimelineKeyScreenCaptureData().CaptureScale,Is.EqualTo(.5f));
        Assert.That(LiveMonitorScreenCapture.NativeCropRect(101,57),Is.EqualTo(new RectInt(10,0,81,57)));
    }
}
