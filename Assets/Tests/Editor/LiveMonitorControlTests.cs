using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveMonitorControlTests
{
    private static LiveTimelineMonitorControlData Group(string name, params LiveTimelineKeyMonitorControlData[] keys)
    {
        var group = new LiveTimelineMonitorControlData { name = name };
        foreach (var key in keys) group.keys.Add(key);
        return group;
    }

    [Test]
    public void NextInterpolationUnclampedAndCurrentOnlySelectors()
    {
        var a = new LiveTimelineKeyMonitorControlData { frame=10, position=Vector2.one, speed=1, blendFactor=2,
            colorFade=Color.black, BaseColor=Color.black, CrossFadeRate=0, FilterTexScale=1, dispID=2, DispID2=3,
            attribute=(LiveTimelineKeyAttribute)0x1f0000, LightImageNo=4, LightImageNo2=5, playStartOffsetFrame=7,
            outputTextureLabel="_Named", SrcBlendMode=BlendMode.SrcAlpha, DstBlendMode=BlendMode.OneMinusSrcAlpha };
        var b = new LiveTimelineKeyMonitorControlData { frame=30, position=Vector2.one*3, speed=3, blendFactor=4,
            colorFade=Color.white, BaseColor=Color.white, CrossFadeRate=1, FilterTexScale=3, dispID=9, DispID2=10,
            interpolateType=LiveCameraInterpolateType.Curve, curve=AnimationCurve.Linear(0,0,1,3) };
        var group = Group("MonitorB",a,b); group.AspectRatio=new Vector2Int(4,3);
        Assert.That(LiveMonitorControlEvaluator.TryEvaluate(group,20,TimelinePlayerMode.Default,out var info),Is.True);
        Assert.That(info.pos,Is.EqualTo(Vector2.one*4));
        Assert.That(info.speed,Is.EqualTo(4)); Assert.That(info.blendFactor,Is.EqualTo(5));
        Assert.That(info.colorFade.r,Is.EqualTo(1.5f)); Assert.That(info.BaseColor.r,Is.EqualTo(1.5f));
        Assert.That(info.CrossFadeRate,Is.EqualTo(1.5f)); Assert.That(info.FilterTexScale,Is.EqualTo(4));
        Assert.That(info.dispID,Is.EqualTo(2)); Assert.That(info.DispID2,Is.EqualTo(3));
        Assert.That(info.LightImageNo,Is.EqualTo(4)); Assert.That(info.LightImageNo2,Is.EqualTo(5));
        Assert.That(info.IsUseMonitorCamera && info.IsForcedUseMonitorCamera && info.IsEnabledBlendMode,Is.True);
        Assert.That(info.multiFlag && info.reversePlayFlag,Is.True);
        Assert.That(info.UseMonitorCameraIndex,Is.EqualTo(-1));
        Assert.That(info.AspectRatio,Is.EqualTo(4f/3)); Assert.That(info.progressTime,Is.EqualTo(10f/60));
        Assert.That(info.textureLabel,Is.EqualTo("_Named"));
        b.interpolateType=LiveCameraInterpolateType.None;
        LiveMonitorControlEvaluator.TryEvaluate(group,20,TimelinePlayerMode.Default,out info);
        Assert.That(info.pos,Is.EqualTo(a.position));
    }

    [Test]
    public void DisabledPlayModeAndBeforeFirstDoNotDispatch()
    {
        var group=Group("MonitorA",new LiveTimelineKeyMonitorControlData { frame=10 });
        Assert.That(LiveMonitorControlEvaluator.TryEvaluate(group,9,TimelinePlayerMode.Default,out _),Is.False);
        group.keys.attribute=LiveTimelineKeyDataListAttr.Disable;
        Assert.That(LiveMonitorControlEvaluator.TryEvaluate(group,10,TimelinePlayerMode.Default,out _),Is.False);
        group.keys.attribute=0; group.keys.playMode=TimelineKeyPlayMode.LightOnly;
        Assert.That(LiveMonitorControlEvaluator.TryEvaluate(group,10,TimelinePlayerMode.Default,out _),Is.False);
        Assert.That(LiveMonitorControlEvaluator.TryEvaluate(group,10,TimelinePlayerMode.Light,out _),Is.True);
    }

    [Test]
    public void ConsumerOutputNotKeyCountOwnsUsedSlotsAndControlOrdinalAttribution()
    {
        var state=new LiveMonitorUsageState(3);
        var groups=new[] { Group("MonitorC",new LiveTimelineKeyMonitorControlData { dispID=2 }),
            Group("MonitorA",new LiveTimelineKeyMonitorControlData { dispID=0 }) };
        state.Dispatch(groups,0,TimelinePlayerMode.Default,(ref MonitorControlUpdateInfo info)=>
        { if(info.dispID==2) info.UseMonitorCameraIndex=2; });
        Assert.That(state.IsUsedSource(2),Is.True); Assert.That(state.IsUsedSource(0),Is.False);
        Assert.That(state.IsUseRenderTextureForMonitor(0),Is.True);
        Assert.That(state.IsUseRenderTextureForMonitor(2),Is.False);
        Assert.That(state.CameraEnabled(2,false,false),Is.True);
        Assert.That(state.CameraEnabled(2,false,true),Is.False);
        Assert.That(state.CameraEnabled(0,true,true),Is.True);
        state.Reset(); Assert.That(state.IsUsedSource(2),Is.False);
        Assert.Throws<ArgumentOutOfRangeException>(()=>state.RecordConsumerResult(0,3));
    }

    [Test]
    public void UVUsesSignedRemainderAndBankersRoundingNotAbsoluteSize()
    {
        var center=new Vector2(2,-2); var scale=new Vector2(-.5f,.5f);
        LiveMonitorMaterialMath.NormalizeUV(ref center,ref scale,false,out var offset);
        Assert.That(center,Is.EqualTo(new Vector2(1.5f,-.5f)));
        Assert.That(offset,Is.EqualTo(new Vector2(1.5f,0)));
        center=new Vector2(.4f,.4f); scale=new Vector2(0,-1);
        LiveMonitorMaterialMath.NormalizeUV(ref center,ref scale,false,out offset);
        Assert.That(center,Is.EqualTo(Vector2.zero)); Assert.That(scale,Is.EqualTo(new Vector2(0,-1)));
        center=Vector2.zero; scale=new Vector2(2.5f,-.5f);
        LiveMonitorMaterialMath.NormalizeUV(ref center,ref scale,true,out offset);
        Assert.That(scale,Is.EqualTo(new Vector2(2,1)));
    }

    private sealed class Movie : ILiveMonitorMovie
    {
        public bool IsLightMode { get; set; }
        public Texture Texture { get; set; }
        public Vector2 Offset => new Vector2(.25f,.5f);
        public Vector2 Scale => new Vector2(.5f,.25f);
        public float Time; public int StartFrame,ImageNo=-1; public bool Reverse;
        public void SetPlayStartFrame(int frame) { StartFrame=frame; }
        public void SetTime(float time,bool reverse) { Time=time; Reverse=reverse; }
        public void SetImageNo(int imageNo) { ImageNo=imageNo; }
    }

    private static Material CreateMaterial()
    {
        var shader=Shader.Find("Hidden/UmaViewerTests/MonitorProperties");
        Assert.That(shader,Is.Not.Null,"Import external MonitorProperties.shader alongside this test; never substitute a live shader.");
        return new Material(shader);
    }

    [Test]
    public void CaptureVsSavedMainHaveDifferentFeedbackAndExactNativeProperties()
    {
        var material=CreateMaterial(); var rt=new RenderTexture(16,9,0); var saved=new RenderTexture(32,18,0);
        try
        {
            bool compositor=false;
            var context=new LiveMonitorSourceContext { IsMonitor=true,MonitorTextures=new[]{rt},SavedMainCameraTexture=saved,
                SetFinalCompositeToMonitorZero=v=>compositor=v };
            var consumer=new LiveMonitorControlConsumer(context);
            consumer.AddResolvedSlot(0,new LiveMonitorMaterialTarget(material,2001,true,true,new Vector2(2,3)));
            var group=Group("MonitorA",new LiveTimelineKeyMonitorControlData { attribute=(LiveTimelineKeyAttribute)0x140000,
                dispID=0, FilterTexScale=2, blendFactor=.5f, colorFade=Color.white,
                SrcBlendMode=BlendMode.SrcAlpha,DstBlendMode=BlendMode.One });
            LiveMonitorControlEvaluator.TryEvaluate(group,0,TimelinePlayerMode.Default,out var info);
            consumer.Apply(ref info);
            Assert.That(material.mainTexture,Is.SameAs(rt)); Assert.That(info.UseMonitorCameraIndex,Is.Zero);
            Assert.That(compositor,Is.True); Assert.That(material.GetColor("_BaseColor"),Is.EqualTo(Color.clear));
            Assert.That(material.GetFloat("_BlendFactor"),Is.EqualTo(.5f));
            Assert.That(material.GetTextureScale("_FilterTex"),Is.EqualTo(new Vector2(4,6)));
            Assert.That(material.GetFloat("_SrcBlend"),Is.EqualTo((float)BlendMode.SrcAlpha));
            Assert.That(material.renderQueue,Is.EqualTo(2001));
            context.IsMonitor=false; info.UseMonitorCameraIndex=-1; consumer.Apply(ref info);
            Assert.That(material.mainTexture,Is.SameAs(saved)); Assert.That(info.UseMonitorCameraIndex,Is.EqualTo(-1));
            info.IsForcedUseMonitorCamera=true; consumer.Apply(ref info);
            Assert.That(material.mainTexture,Is.SameAs(rt)); Assert.That(info.UseMonitorCameraIndex,Is.Zero);
            info.dispID=-1; material.SetFloat("_BlendFactor",9); consumer.Apply(ref info);
            Assert.That(material.GetFloat("_BlendFactor"),Is.EqualTo(9));
        }
        finally { Object.DestroyImmediate(material); Object.DestroyImmediate(rt); Object.DestroyImmediate(saved); }
    }

    [Test]
    public void EmptyMovieSlotsPreserveTexturesAndApplyFadeButUnboundOwnerStillFails()
    {
        var material = CreateMaterial();
        try
        {
            material.mainTexture = Texture2D.whiteTexture;
            material.SetTexture("_FadeTex", Texture2D.blackTexture);
            var context = new LiveMonitorSourceContext {
                Movies = Array.Empty<ILiveMonitorMovie>(), ReportUnresolved = message => throw new InvalidOperationException(message)
            };
            var consumer = new LiveMonitorControlConsumer(context);
            consumer.AddResolvedSlot(0, new LiveMonitorMaterialTarget(material, 2001, false, false, Vector2.one));
            var group = Group("MonitorA", new LiveTimelineKeyMonitorControlData {
                dispID = 1, DispID2 = 2, colorFade = Color.red, CrossFadeRate = .75f
            });
            Assert.IsTrue(LiveMonitorControlEvaluator.TryEvaluate(group, 0, TimelinePlayerMode.Default, out var info));
            consumer.Apply(ref info);
            Assert.That(material.mainTexture, Is.SameAs(Texture2D.whiteTexture));
            Assert.That(material.GetTexture("_FadeTex"), Is.SameAs(Texture2D.blackTexture));
            Assert.That(material.GetColor("_ColorFade"), Is.EqualTo(Color.red));
            Assert.That(material.GetFloat("_Alpha"), Is.EqualTo(.75f));
            Assert.That(material.renderQueue, Is.EqualTo(2001));
            context.Movies = null;
            Assert.Throws<InvalidOperationException>(() => consumer.Apply(ref info));
        }
        finally { Object.DestroyImmediate(material); }
    }

    [Test]
    public void MovieSourcesRemainIndependentAndNonemptyLabelsChooseLightImageNo2()
    {
        var material=CreateMaterial(); var a=new Texture2D(2,2); var b=new Texture2D(2,2);
        try
        {
            var first=new Movie { Texture=a }; var second=new Movie { Texture=b,IsLightMode=true };
            var context=new LiveMonitorSourceContext { Movies=new ILiveMonitorMovie[]{first,second} };
            var consumer=new LiveMonitorControlConsumer(context);
            consumer.AddResolvedSlot(0,new LiveMonitorMaterialTarget(material,2001,false,false,Vector2.one));
            var group=Group("MonitorA",new LiveTimelineKeyMonitorControlData { dispID=1,DispID2=2,frame=0,speed=2,
                CrossFadeRate=.75f, playStartOffsetFrame=7,LightImageNo=3,LightImageNo2=5,
                attribute=(LiveTimelineKeyAttribute)0x20000 });
            LiveMonitorControlEvaluator.TryEvaluate(group,60,TimelinePlayerMode.Default,out var info); consumer.Apply(ref info);
            Assert.That(material.mainTexture,Is.SameAs(a)); Assert.That(material.GetTexture("_FadeTex"),Is.SameAs(b));
            Assert.That(first.Time,Is.EqualTo(2)); Assert.That(first.StartFrame,Is.EqualTo(7)); Assert.That(first.Reverse,Is.True);
            Assert.That(second.ImageNo,Is.EqualTo(5)); Assert.That(material.GetFloat("_Alpha"),Is.EqualTo(.75f));
            Assert.That(info.UseMonitorCameraIndex,Is.EqualTo(-1));
        }
        finally { Object.DestroyImmediate(material); Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
    }

    [Test]
    public void AuthoredSon1001Frame1195RequiresMainCaptureNotDisabledMonitorPose()
    {
        // Exact record162670 (a64143a7...): MonitorA f1195 attr262144 disp0, position f1195 enable0.
        var control=Group("MonitorA",new LiveTimelineKeyMonitorControlData { frame=1195,dispID=0,attribute=(LiveTimelineKeyAttribute)262144 });
        var state=new LiveMonitorUsageState(1);
        state.Dispatch(new[]{control},1195,TimelinePlayerMode.Default,(ref MonitorControlUpdateInfo i)=>i.UseMonitorCameraIndex=0);
        Assert.That(state.CameraEnabled(0,false,true),Is.False);
        Assert.That(state.IsUseRenderTextureForMonitor(0),Is.True);
        Assert.That(state.CameraEnabled(0,false,false),Is.True,"forced-use branch is demand-driven when IsMonitor is off");
    }
}
