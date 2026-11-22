using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public class FlareNativeGeometryTests
{
    [TestCase(LensFlareData.Layout.Texture,0,0,0,1,1)]
    [TestCase(LensFlareData.Layout.Grid2x2,3,0.5f,0.5f,1,1)]
    [TestCase(LensFlareData.Layout.Grid3x3,5,2f/3f,1f/3f,1,2f/3f)]
    [TestCase(LensFlareData.Layout.Grid4x4,9,0.25f,0.5f,0.5f,0.75f)]
    [TestCase(LensFlareData.Layout.Large4Small,0,0,0,1,0.5f)]
    [TestCase(LensFlareData.Layout.Large4Small,4,0.5f,0.75f,1,1)]
    [TestCase(LensFlareData.Layout.Large2MedialSmall,6,0.75f,0.625f,1,0.75f)]
    public void NativeAtlasCells(LensFlareData.Layout layout,int index,float x0,float y0,float x1,float y1)
    {
        NativeFlareGeometry.Atlas(layout,index,Vector2.zero,out var a,out var b);
        Assert.That(a.x,Is.EqualTo(x0).Within(0.000001));Assert.That(a.y,Is.EqualTo(y0).Within(0.000001));
        Assert.That(b.x,Is.EqualTo(x1).Within(0.000001));Assert.That(b.y,Is.EqualTo(y1).Within(0.000001));
    }
    [Test]
    public void MixedLayoutFirstThreeLowerCornersAreNotInset()
    {
        var pixel=new Vector2(.01f,.02f);
        NativeFlareGeometry.Atlas(LensFlareData.Layout.Large2MedialSmall,0,pixel,out var a,out var b);
        Assert.That(a,Is.EqualTo(Vector2.zero));Assert.That(b,Is.EqualTo(new Vector2(.99f,.48f)));
        NativeFlareGeometry.Atlas(LensFlareData.Layout.Large2MedialSmall,1,pixel,out a,out b);
        Assert.That(a,Is.EqualTo(new Vector2(0,.5f)));
        NativeFlareGeometry.Atlas(LensFlareData.Layout.Large4Small,0,pixel,out a,out b);Assert.That(a,Is.EqualTo(pixel));
    }
    [Test]
    public void GeometryUsesSignedDepthRawZoomGammaColorAndAllElementFlags()
    {
        foreach(bool light in new[]{false,true})foreach(bool fade in new[]{false,true})foreach(bool zoom in new[]{false,true})foreach(bool rotate in new[]{false,true})
        {
            var source=new LensFlareData.Element{ImageIndex=0,Position=1.5f,Size=4,Color=new Color(.2f,.3f,.4f,.5f),UseLightColor=light,Fade=fade,Zoom=zoom,Rotate=rotate};
            var e=NativeFlareGeometry.Build(source,LensFlareData.Layout.Texture,100,50,Matrix4x4.identity,new Vector3(3,4,-10),false,.3f,.25f,new Color(.5f,.7f,.9f,1),false,0);
            Assert.That(e.Position,Is.EqualTo(new Vector3(-1.5f,-2,-10)));
            float size=-10*4*.01f*(zoom?.25f:1);Vector2 extent=rotate?new Vector2(.6f,.8f)*size*1.4f:Vector2.one*size;
            Assert.That(Vector2.Distance(extent,e.Size),Is.LessThan(.000001));
            Color color=light?source.Color*new Color(.5f,.7f,.9f,1):source.Color;
            if(!light||fade)color*=Mathf.LinearToGammaSpace(.25f);
            Assert.That(e.Color.r,Is.EqualTo(color.r).Within(.000001));Assert.That(e.Color.a,Is.EqualTo(color.a).Within(.000001));
            Assert.That(e.UV,Is.EqualTo(new Vector4(.005f,.99f,.995f,.01f)));
        }
    }
    [Test]
    public void FogAndOffAxisRotationHaveNativeMath()
    {
        Assert.That(NativeFlareGeometry.FogFactor(.1f,10),Is.EqualTo(1-Mathf.Exp(-1)).Within(.000001));
        var source=new LensFlareData.Element{Size=1,Color=Color.white,UseLightColor=true,Rotate=true};
        var e=NativeFlareGeometry.Build(source,LensFlareData.Layout.Texture,4,4,Matrix4x4.identity,new Vector3(0,0,-10),false,.3f,2,Color.white,false,0);
        Assert.That(e.Size,Is.EqualTo(Vector2.zero));Assert.That(e.Color,Is.EqualTo(Color.white));
    }
    [Test]
    public void NativeTopologyCoversCyclicShaderCornersOnceAndHasConsistentWinding()
    {
        CollectionAssert.AreEqual(new[]{0,1,2,0,2,3},NativeFlareGeometry.Topology);
        foreach(var extent in new[]{new Vector2(1,1),new Vector2(-2,3),new Vector2(.3f,-4)})
        {
            var corners=new Vector2[4];for(uint i=0;i<4;i++)corners[i]=NativeFlareGeometry.Corner(i,extent);
            float sum=0,sign=0;
            for(int i=0;i<6;i+=3)
            {
                var a=corners[NativeFlareGeometry.Topology[i]];var b=corners[NativeFlareGeometry.Topology[i+1]];var c=corners[NativeFlareGeometry.Topology[i+2]];
                float area=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);
                if(i==0)sign=Mathf.Sign(area);Assert.That(Mathf.Sign(area),Is.EqualTo(sign));sum+=Mathf.Abs(area)*.5f;
            }
            Assert.That(sum,Is.EqualTo(2*extent.sqrMagnitude).Within(.00001));
        }
    }
    [Test]
    public void RaysKeepStrictViewportFarAndDirectionalRules()
    {
        Assert.That(NativeFlareGeometry.Ray(Vector3.zero,10,new Vector3(0,0,5),new Vector3(.5f,.5f,5),false,out var d,out var n),Is.True);
        Assert.That(d,Is.EqualTo(Vector3.forward));Assert.That(n,Is.EqualTo(5));
        Assert.That(NativeFlareGeometry.Ray(Vector3.zero,10,Vector3.forward,new Vector3(0,.5f,5),false,out _,out _),Is.False);
        Assert.That(NativeFlareGeometry.Ray(Vector3.zero,10,Vector3.forward,new Vector3(.5f,.5f,10),false,out _,out _),Is.False);
        Assert.That(NativeFlareGeometry.Ray(Vector3.zero,10,Vector3.back,new Vector3(.5f,.5f,100),true,out d,out n),Is.True);
        Assert.That(d,Is.EqualTo(Vector3.forward));Assert.That(n,Is.EqualTo(10000));
        Assert.That(NativeFlareGeometry.Ray(Vector3.zero,10,Vector3.back,new Vector3(.5f,.5f,-2),false,out _,out _),Is.True,"Native has no positive-Z gate");
    }
    [Test]
    public void FadeOutIsHalfNativeFadeInAndClampsOnlyAtEndpoints()
    {
        Assert.That(NativeFlareGeometry.AdvanceVisibility(.2f,.1f,2,true),Is.EqualTo(.4f).Within(.000001));
        Assert.That(NativeFlareGeometry.AdvanceVisibility(.4f,.1f,2,false),Is.EqualTo(.3f).Within(.000001));
        Assert.That(NativeFlareGeometry.AdvanceVisibility(.9f,1,2,true),Is.EqualTo(1));
        Assert.That(NativeFlareGeometry.AdvanceVisibility(.1f,1,2,false),Is.EqualTo(0));
    }
}

public class FlareSessionTests
{
    [Test]
    public void LastKeyDisabledGroupPlayModeAndSuffixParentRouteAreSafe()
    {
        var root=new GameObject("Group");root.SetActive(false);var child=new GameObject("Flare");child.transform.SetParent(root.transform,false);
        var flare=child.AddComponent<CustomLensFlare>();var controller=child.AddComponent<UnityLensFlareController>();
        var atlas=new Texture2D(2,2);var data=ScriptableObject.CreateInstance<LensFlareData>();data.Texture=atlas;data.ElementArray=Array.Empty<LensFlareData.Element>();flare.Flare=data;
        var settings=new LiveTimelineLensFlareSetting{lightStandard=7,underLimit=2};
        using(var session=new LiveFlareSession(settings,true,true,0))
        {
            try
            {
                session.AddRoot(root,"_variant");
                Assert.That(controller.NameHash,Is.EqualTo(LiveBgColor2Evaluator.NameHash("Flare_variant")));
                var group=new LiveTimelineLensFlareData{name="Group_variant",keys=new LiveTimelineKeyLensFlareDataList()};
                group.keys.thisList.Add(new LiveTimelineKeyLensFlareData{frame=0,enableFlare=true,enableParameter=true,color=Color.cyan,brightness=2,offset=Vector3.one});
                session.Evaluate(new[]{group},500,TimelinePlayerMode.Default);Assert.That(child.transform.localPosition,Is.EqualTo(Vector3.one));
                group.keys.thisList[0].offset=Vector3.one*2;group.keys.attribute=LiveTimelineKeyDataListAttr.Disable;
                session.Evaluate(new[]{group},500);Assert.That(child.transform.localPosition,Is.EqualTo(Vector3.one));
                group.keys.attribute=0;group.keys.playMode=TimelineKeyPlayMode.LightOnly;session.Evaluate(new[]{group},500,TimelinePlayerMode.Default);
                Assert.That(child.transform.localPosition,Is.EqualTo(Vector3.one));session.Evaluate(new[]{group},500,TimelinePlayerMode.Light);
                Assert.That(child.transform.localPosition,Is.EqualTo(Vector3.one*2));
            }
            finally{session.RemoveRoot(root);Object.DestroyImmediate(root);Object.DestroyImmediate(data);Object.DestroyImmediate(atlas);}
        }
    }
    [Test]
    public void CameraAdmissionVisibilityHistoryTicksReusedSlotsAndDisposal()
    {
        var go=new GameObject("flare");var flare=go.AddComponent<CustomLensFlare>();go.transform.position=new Vector3(0,0,5);flare.FadeSpeed=2;flare.IgnoreLayers=-1;
        var a=new GameObject("A").AddComponent<Camera>();var b=new GameObject("B").AddComponent<Camera>();
        a.enabled=b.enabled=false;
        using(var manager=new LensFlareManager(0))
        {
            try
            {
                flare.Bind(manager);Assert.That(manager.AddCamera(a),Is.False);
                var layerA=a.gameObject.AddComponent<FlareLayer>();b.gameObject.AddComponent<FlareLayer>();
                Assert.That(manager.AddCamera(a),Is.True);Assert.That(manager.AddCamera(b,true),Is.True);Assert.That(manager.IsMirror(b),Is.True);
                var tick=new LensFlareManager.Tick(7,.1f);manager.StartUpdateFlare(a,tick);manager.EndUpdateFlare(a);
                Assert.That(manager.Visibility(a,flare),Is.EqualTo(.2f).Within(.000001));Assert.That(manager.Visibility(b,flare),Is.Zero);
                manager.StartUpdateFlare(a,tick);manager.EndUpdateFlare(a);Assert.That(manager.Visibility(a,flare),Is.EqualTo(.2f).Within(.000001));
                manager.StartUpdateFlare(b,tick);manager.EndUpdateFlare(b);Assert.That(manager.Visibility(b,flare),Is.EqualTo(.2f).Within(.000001));
                manager.TryObserve(a,out var obs);Assert.That(obs.Advances,Is.EqualTo(1));Assert.That(obs.Pending,Is.False);
                layerA.enabled=false;Assert.That(manager.CanRender(a),Is.False);layerA.enabled=true;
                int slot=flare.HandleID;flare.Bind(null);flare.Bind(manager);Assert.That(flare.HandleID,Is.EqualTo(slot));Assert.That(manager.Visibility(a,flare),Is.Zero);
                flare.enabled=false;manager.StartUpdateFlare(a,new LensFlareManager.Tick(8,.1f));manager.EndUpdateFlare(a);Assert.That(manager.Visibility(a,flare),Is.Zero);
                manager.Dispose();Assert.That(flare.HandleID,Is.EqualTo(-1));Assert.That(manager.CameraCount,Is.Zero);
            }
            finally{Object.DestroyImmediate(go);Object.DestroyImmediate(a.gameObject);Object.DestroyImmediate(b.gameObject);}
        }
    }
}
