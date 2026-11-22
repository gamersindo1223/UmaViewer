using System;
using System.Collections;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public sealed class MultiCameraCompositeSessionGpuTests
{
    [UnityTest]
    public IEnumerator ActualSourceCamerasAccumulateInCallbackOrderAndBindingSurvivesRendererRecreation()
    {
        var feature=ScriptableObject.CreateInstance<MultiCameraCompositeRenderFeature>();
        using(var fixture=new LiveMonitorGpuFixture(feature))
        {
            yield return null;
            var output=fixture.Camera("final output");output.cullingMask=0;
            var a=fixture.Camera("camera A");var b=fixture.Camera("camera B");b.transform.position=new Vector3(.23f,0,0);
            var aTarget=fixture.Target(43,37);var bTarget=fixture.Target(43,37);var final=fixture.Target(43,37);
            var tex=fixture.Pattern();var surface=fixture.MonitorMaterial(tex);
            fixture.Quad(surface,new Vector3(0,0,5),new Vector2(3,3));
            fixture.Quad(surface,new Vector3(.2f,.1f,2),new Vector2(.7f,.6f));
            using(var session=new LiveMultiCameraCompositeSession(output,6,new Vector2Int(43,37)))
            using(feature.Bind(session))
            using(session.BindSource(0,a,aTarget))
            using(session.BindSource(5,b,bTarget))
            {
                Assert.That(MultiCameraCompositeRenderFeature.SourceCount,Is.EqualTo(6));
                session.Insets[0]=State(.7f);session.Insets[5]=State(.6f);
                fixture.Render(a,aTarget);fixture.Render(b,bTarget);var first=fixture.Render(output,final);
                Assert.That(session.RenderOrder,Is.EqualTo(new[]{0,5}));
                Assert.That(session.CompositeStamp.HasImage,Is.True);
                Assert.That(first[final.width*(final.height/2)+final.width/2].r,Is.GreaterThan(.02f));
                yield return null;
                fixture.Render(b,bTarget);fixture.Render(a,aTarget);var reversed=fixture.Render(output,final);
                Assert.That(session.RenderOrder,Is.EqualTo(new[]{5,0}),"Native uses completed camera callback order, not fixed source ordinal.");
                float difference=0;for(int i=0;i<first.Length;i++)difference=Mathf.Max(difference,Mathf.Abs(first[i].r-reversed[i].r));
                Assert.That(difference,Is.GreaterThan(.002f),"Asymmetric overlapping camera inputs expose wrong ordering.");
                var current=MultiCameraCompositeRenderFeature.CurrentSession;
                fixture.RecreateRenderer();yield return null;
                fixture.Render(a,aTarget);fixture.Render(b,bTarget);fixture.Render(output,final);
                Assert.That(MultiCameraCompositeRenderFeature.CurrentSession,Is.SameAs(current));
                Assert.That(session.SourceStamp(5).HasImage,Is.True);
                var nextOutput=fixture.Camera("switched output");nextOutput.cullingMask=0;session.SetOutputCamera(nextOutput);
                Assert.That(LiveMultiCameraCompositeSession.TryGetOutput(output,out _),Is.False);
                Assert.That(LiveMultiCameraCompositeSession.TryGetOutput(nextOutput,out _),Is.True);
            }
            Assert.That(LiveMultiCameraCompositeSession.TryGetSource(a,out _,out _),Is.False);
            Assert.That(a.targetTexture,Is.Null);Assert.That(aTarget!=null,Is.True,"borrowed RT survives session disposal");
        }
    }
    [Test]
    public void CaptureFrameSingleAndNormalUseDistinctSourcesNoFeedbackAndResizeInvalidatesCapture()
    {
        LiveMonitorGpuFixture.RequireGpu();var output=new GameObject("output").AddComponent<Camera>();
        var source=new RenderTexture(29,37,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);source.Create();
        var destination=new RenderTexture(29,37,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);destination.Create();
        try
        {
            using(var session=new LiveMultiCameraCompositeSession(output,0,new Vector2Int(29,37)))
            {
                session.Mode=LiveMultiCameraCompositeSession.FadeMode.CaptureFrame;
                using(var command=new CommandBuffer())
                {
                    command.SetRenderTarget(source);command.ClearRenderTarget(false,true,new Color(.8f,.1f,.2f,.1f));
                    Assert.That(session.RecordOutput(command,output,LiveMonitorImageView.Full(source),destination,new Rect(0,0,29,37),10),Is.False);
                    Graphics.ExecuteCommandBuffer(command);
                }
                Assert.That(session.CaptureStamp.RenderFrame,Is.EqualTo(10));
                session.Mode=LiveMultiCameraCompositeSession.FadeMode.Single;session.FadeValue=.5f;
                using(var command=new CommandBuffer())
                {
                    command.SetRenderTarget(destination);command.ClearRenderTarget(false,true,new Color(.2f,.3f,.4f,.7f));
                    command.SetRenderTarget(source);command.ClearRenderTarget(false,true,Color.green);
                    Assert.That(session.RecordOutput(command,output,LiveMonitorImageView.Full(source),destination,new Rect(0,0,29,37),11),Is.True);
                    Graphics.ExecuteCommandBuffer(command);
                }
                var pixel=LiveMonitorGpuFixture.Read(destination)[0];
                Assert.That(pixel.r,Is.EqualTo(.5f).Within(.01));Assert.That(pixel.g,Is.EqualTo(.2f).Within(.01));
                Assert.That(pixel.a,Is.EqualTo(.7f).Within(.001),"Native final pass writes RGB only.");
                Assert.That(session.CaptureStamp.AgeAt(11),Is.EqualTo(1));
                var old=session.CapturedMain;session.Resize(new Vector2Int(17,31));
                Assert.That(old==null,Is.True);Assert.That(session.CaptureStamp.HasImage,Is.False);
                using(var command=new CommandBuffer())Assert.That(session.RecordOutput(command,output,LiveMonitorImageView.Full(source),destination,new Rect(0,0,29,37),12),Is.False);
            }
        }
        finally{source.Release();destination.Release();Object.DestroyImmediate(source);Object.DestroyImmediate(destination);Object.DestroyImmediate(output.gameObject);}
    }
    [Test]
    public void OneShotStillUsesRealCopyDeferredJpegFirstIdAndCrop()
    {
        LiveMonitorGpuFixture.RequireGpu();var output=new GameObject("still camera").AddComponent<Camera>();
        var source=new RenderTexture(101,57,0,RenderTextureFormat.ARGB32);source.Create();
        try
        {
            using(var capture=new LiveMonitorScreenCapture(output))
            {
                capture.Request(3,1);
                using(var command=new CommandBuffer())
                {
                    command.SetRenderTarget(source);command.ClearRenderTarget(false,true,new Color(.8f,.2f,.1f,1));
                    capture.RecordPending(output,command,LiveMonitorImageView.Full(source),source.descriptor,5);Graphics.ExecuteCommandBuffer(command);
                }
                capture.PublishReady(5);Assert.That(capture.ImageCount,Is.Zero);
                capture.PublishReady(6);var original=capture.GetImageWithAspectCrop(LiveTimelineKeyObjectData.ScreenCaptureAspectType.Normal,3);
                Assert.That(original,Is.Not.Null);Assert.That(original.format,Is.EqualTo(TextureFormat.RGB24));
                capture.Request(3,.5f);Assert.That(capture.PendingCount,Is.Zero);
                Assert.That(capture.GetImageWithAspectCrop(LiveTimelineKeyObjectData.ScreenCaptureAspectType.Normal,3),Is.SameAs(original));
                var crop=capture.GetImageWithAspectCrop(LiveTimelineKeyObjectData.ScreenCaptureAspectType.LSize,3);
                Assert.That(crop.width,Is.EqualTo(81));Assert.That(crop.height,Is.EqualTo(57));
                Assert.That(crop.GetPixel(30,30).r,Is.GreaterThan(.5));
                capture.Dispose();Assert.That(original==null&&crop==null,Is.True);
            }
        }
        finally{source.Release();Object.DestroyImmediate(source);Object.DestroyImmediate(output.gameObject);}
    }
    private static MultiCameraCompositeRenderFeature.InsetState State(float opacity)
        => new MultiCameraCompositeRenderFeature.InsetState {active=true,fullFrame=true,fadeValue=opacity,lineType=0,lineAntialiasing=.1f,lineThickness=.015f};
}
