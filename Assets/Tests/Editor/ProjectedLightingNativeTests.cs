using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public class ProjectedLightingNativeTests
{
    [TestCase(true)]
    [TestCase(false)]
    public void BeamUsesPrefabDistanceWithoutEditingTheSharedMesh(bool readable)
    {
        var go = new GameObject("beam", typeof(MeshFilter), typeof(BgBeamLight));
        var source = new Mesh
        {
            vertices = new[] { new Vector3(2, 4, -3), Vector3.right, Vector3.forward },
            triangles = new[] { 0, 1, 2 },
            normals = new[] { Vector3.up, Vector3.up, Vector3.up },
            uv = new[] { Vector2.zero, Vector2.right, Vector2.up },
            uv2 = new[] { Vector2.up, Vector2.zero, Vector2.right },
            uv3 = new[] { Vector2.right, Vector2.up, Vector2.zero }
        };
        Mesh result = null;
        try
        {
            var filter = go.GetComponent<MeshFilter>();
            filter.sharedMesh = source;
            if (!readable) source.UploadMeshData(true);
            var beam = go.GetComponent<BgBeamLight>();
            Assert.AreEqual(15f, beam.cameraDistance);
            beam.cameraDistance = 7.5f;
            beam.Start();
            result = filter.sharedMesh;
            if (!readable) { Assert.AreSame(source, result); return; }
            Assert.AreNotSame(source, result);
            Assert.IsEmpty(source.tangents);
            CollectionAssert.AreEqual(new[] { new Vector4(-2, 7.5f, 3, 1), new Vector4(-1, 7.5f, 0, 1), new Vector4(0, 7.5f, -1, 1) }, result.tangents);
            CollectionAssert.AreEqual(source.vertices, result.vertices);
            CollectionAssert.AreEqual(source.triangles, result.triangles);
            CollectionAssert.AreEqual(source.normals, result.normals);
            CollectionAssert.AreEqual(source.uv, result.uv);
            CollectionAssert.AreEqual(source.uv2, result.uv2);
            CollectionAssert.AreEqual(source.uv3, result.uv3);
            beam.OnDestroy();
            Object.DestroyImmediate(go);
            Assert.IsTrue(result == null && source != null);
        }
        finally
        {
            if (go) Object.DestroyImmediate(go);
            if (result && result != source) Object.DestroyImmediate(result);
            if (source) Object.DestroyImmediate(source);
        }
    }

    [Test]
    public void ProjectorMatricesUseNativePreProjectionHalfScaleAndLinearClip()
    {
        var m=new NativeProjectorMatrices(false,0,1,11,90,2,Vector3.zero,Quaternion.identity);
        var center=m.Projection*new Vector4(0,0,5,1);
        Assert.That(center.x/center.w,Is.EqualTo(.5f).Within(.000001));Assert.That(center.y/center.w,Is.EqualTo(.5f).Within(.000001));
        var x=m.Projection*new Vector4(10,0,5,1);Assert.That(x.x/x.w,Is.EqualTo(1).Within(.000001));
        Assert.That((m.Clipping*new Vector4(0,0,1,1)).x,Is.EqualTo(0).Within(.000001));
        Assert.That((m.Clipping*new Vector4(0,0,11,1)).x,Is.EqualTo(1).Within(.000001));
        Assert.That((m.Distance*new Vector4(0,0,5.5f,1)).x,Is.EqualTo(.5f).Within(.000001));
        var position=new Vector3(3,4,5);var rotation=Quaternion.Euler(12,37,8);
        var translated=new NativeProjectorMatrices(true,2,1,11,60,1.5f,position,rotation);
        var point=position+rotation*new Vector3(0,0,6);
        Assert.That((translated.Clipping*new Vector4(point.x,point.y,point.z,1)).x,Is.EqualTo(.5f).Within(.00001));
    }
    [Test]
    public void ProjectionAnimationUsesCeilStrictEndAndNativeYDivisor()
    {
        var i=new LightProjectionUpdateInfo{AnimationMaxCut=12,AnimationDivX=4,AnimationDivY=3,AnimationTime=2,ProgressTime=.5f};
        var uv=NativeProjectionConsumer.AnimationUV(i);Assert.That(uv.x,Is.EqualTo(.25));Assert.That(uv.y,Is.EqualTo(1f/3));
        Assert.That(uv.z,Is.EqualTo(.75));Assert.That(uv.w,Is.EqualTo(2f/3).Within(.000001));
        i.ProgressTime=2;uv=NativeProjectionConsumer.AnimationUV(i);Assert.That(uv.w,Is.EqualTo(-1f/3).Within(.000001));
        i.ProgressTime=2.001f;uv=NativeProjectionConsumer.AnimationUV(i);Assert.That(uv.z,Is.EqualTo(.25));
        i.AnimationMaxCut=0;i.AnimationScaleUV=new Vector2(2,3);i.AnimationOffsetUV=new Vector2(4,5);
        Assert.That(NativeProjectionConsumer.AnimationUV(i),Is.EqualTo(new Vector4(2,3,4,5)));
    }
    [TestCase(LiveTimelineDefine.LightBlendMode.Addition,BlendMode.One,BlendMode.One)]
    [TestCase(LiveTimelineDefine.LightBlendMode.Multiply,BlendMode.DstColor,BlendMode.One)]
    [TestCase(LiveTimelineDefine.LightBlendMode.Multiply0,BlendMode.DstColor,BlendMode.Zero)]
    [TestCase(LiveTimelineDefine.LightBlendMode.Multiply2x,BlendMode.DstColor,BlendMode.SrcColor)]
    [TestCase(LiveTimelineDefine.LightBlendMode.SoftAddition,BlendMode.OneMinusDstColor,BlendMode.One)]
    [TestCase(LiveTimelineDefine.LightBlendMode.AlphaBlend,BlendMode.SrcAlpha,BlendMode.OneMinusSrcAlpha)]
    public void LightBlendEnumsAreNotConventionalGuess(LiveTimelineDefine.LightBlendMode mode,BlendMode src,BlendMode dst)
    {
        var shader=Resources.Load<Shader>("RenderPipeline/NativeStageProjectorBlend");Assert.That(shader,Is.Not.Null);
        var material=new Material(shader);try{NativeProjectionConsumer.ApplyBlend(material,mode);Assert.That(material.GetInt("_SrcBlend"),Is.EqualTo((int)src));Assert.That(material.GetInt("_DstBlend"),Is.EqualTo((int)dst));}
        finally{Object.DestroyImmediate(material);}
    }
    [Test]
    public void ProjectionFlagsRemainCurrentAndFinalKeyCanBeEvaluatedWithDisabledGroupGate()
    {
        var root=new GameObject("projector_test");root.SetActive(false);
        var p=root.AddComponent<CustomProjector>();p.NearClipPlane=1;p.FarClipPlane=11;p.AspectRatio=1;p.FieldOfView=60;
        var material=new Material(Resources.Load<Shader>("RenderPipeline/NativeStageProjectorBlend"));p.MaterialProperty=material;
        using(var session=new LiveProjectedLightingSession(null,null,null,true))
        {
            try
            {
                session.AddRoot(root);
                var a=new LiveTimelineKeyLightProjectionData{frame=0,IsEnable=true,Position=Vector3.one,Angle=new Vector3(0,30,0),Scale=Vector3.one,Color=Color.cyan,
                    ColorPower=2,NearClipPlane=1,FarClipPlane=11,FieldOfView=60,MirrorBallRotateAxis=Vector3.up,MirrorBallUVScale=Vector2.one};
                var group=new LiveTimelineLightProjectionData{name=root.name,keys=new LiveTimelineKeyLightProjectionDataList()};group.keys.thisList.Add(a);
                session.Evaluate(new[]{group},120);Assert.That(root.transform.localPosition,Is.EqualTo(Vector3.one));
                a.Position=Vector3.one*2;group.keys.attribute=LiveTimelineKeyDataListAttr.Disable;
                session.Evaluate(new[]{group},120);Assert.That(root.transform.localPosition,Is.EqualTo(Vector3.one));
                group.keys.attribute=0;group.keys.playMode=TimelineKeyPlayMode.LightOnly;session.Evaluate(new[]{group},120,TimelinePlayerMode.Default);Assert.That(root.transform.localPosition,Is.EqualTo(Vector3.one));
                session.Evaluate(new[]{group},120,TimelinePlayerMode.Light);Assert.That(root.transform.localPosition,Is.EqualTo(Vector3.one*2));
                Assert.That(material.GetFloat("_ProjectorColorPower"),Is.EqualTo(1),"Imported source is immutable");
            }
            finally{session.Dispose();Object.DestroyImmediate(root);Object.DestroyImmediate(material);}
        }
    }
    [Test]
    public void NativeLaserFormationCountsOrderingAndRadii()
    {
        Assert.That(LaserController.FormationCount(LaserFormation.LightOnly),Is.Zero);Assert.That(LaserController.FormationCount(LaserFormation.Circle_5),Is.EqualTo(5));
        LaserController.Formation(LaserFormation.Linear_4,0,out var p,out float interval,out float rate);Assert.That(p,Is.EqualTo(Vector3.right));Assert.That(interval,Is.EqualTo(.5));Assert.That(rate,Is.EqualTo(1f/3));
        LaserController.Formation(LaserFormation.Linear_4,3,out p,out interval,out rate);Assert.That(p,Is.EqualTo(Vector3.left));Assert.That(interval,Is.EqualTo(1.5));Assert.That(rate,Is.EqualTo(1));
        LaserController.Formation(LaserFormation.Circle_3,1,out p,out interval,out rate);Assert.That(p.x,Is.EqualTo(Mathf.Sin(120*Mathf.Deg2Rad)).Within(.000001));Assert.That(p.z,Is.EqualTo(-.5f).Within(.000001));
    }
    [Test]
    public void LaserUsesAuthoredAssetTableNotSceneOrderAndReplaysBlinkOnSeek()
    {
        var root=new GameObject("laser");var controller=new GameObject("Controller");controller.transform.SetParent(root.transform,false);
        var a=new GameObject("not a ray name");var b=new GameObject("also not ray");
        a.transform.SetParent(controller.transform,false);b.transform.SetParent(controller.transform,false);a.AddComponent<MeshRenderer>();b.AddComponent<MeshRenderer>();
        var holder=root.AddComponent<Gallop.AssetHolder>();holder._assetTable=new AssetTable{list=new List<StringObjectPair>{new StringObjectPair{Key="Controller",Value=controller},new StringObjectPair{Key="Ray02",Value=b},new StringObjectPair{Key="Ray01",Value=a}}};
        using(var laser=new LaserController())
        {
            try
            {
                laser.Initialize(root,0);Assert.That(laser.RayCount,Is.EqualTo(2));
                var info=new LaserUpdateInfo{isEnabledRender=true,formation=LaserFormation.Linear_2,objectScale=Vector3.one,objectRotation=Quaternion.identity,rotation=Quaternion.identity,
                    blink=LaserBlink.All,blinkPeroid=1,ProgressTime=2,posInterval=1};
                laser.UpdateInfo(ref info);info.ProgressTime=1;laser.UpdateInfo(ref info);info.ProgressTime=2;laser.UpdateInfo(ref info);
                Assert.That(root.activeSelf,Is.True);
            }
            finally{laser.Dispose();Object.DestroyImmediate(root);}
        }
    }
    [Test]
    public void ExplicitProjectorDrawingHonorsForceRenderingOffAndCameraAdmission()
    {
        var root=new GameObject("projector root");var projector=root.AddComponent<CustomProjector>();
        projector.NearClipPlane=.1f;projector.FarClipPlane=10;projector.FieldOfView=90;projector.AspectRatio=1;
        var material=new Material(Resources.Load<Shader>("RenderPipeline/NativeStageProjectorBlend"));projector.MaterialProperty=material;
        var receiver=GameObject.CreatePrimitive(PrimitiveType.Quad);receiver.transform.SetParent(root.transform,false);receiver.transform.localPosition=new Vector3(0,0,3);
        var renderer=receiver.GetComponent<Renderer>();var receiverMaterial=new Material(Resources.Load<Shader>("RenderPipeline/NativeLaser"));renderer.sharedMaterial=receiverMaterial;
        var camera=new GameObject("camera").AddComponent<Camera>();camera.enabled=false;
        using(var session=new LiveProjectedLightingSession(null,null,null,true))
        {
            try
            {
                session.AddRoot(root);session.BindCamera(camera);
                using(var command=new CommandBuffer())
                {
                    Assert.That(session.Record(command,camera),Is.EqualTo(1));
                    renderer.forceRenderingOff=true;Assert.That(session.Record(command,camera),Is.Zero);
                    renderer.forceRenderingOff=false;renderer.enabled=false;Assert.That(session.Record(command,camera),Is.Zero);
                    renderer.enabled=true;camera.cullingMask=0;Assert.That(session.Record(command,camera),Is.Zero);
                }
            }
            finally{session.Dispose();Object.DestroyImmediate(root);Object.DestroyImmediate(camera.gameObject);Object.DestroyImmediate(material);Object.DestroyImmediate(receiverMaterial);}
        }
    }
    [Test]
    public void EveryProductionProjectedSourceAndNativePassExists()
    {
        foreach(var file in new[]{"NativeLensFlare","NativeLaser","NativeStageBeamLight","NativeStageBeamLightFadeout","NativeStageBeamLightCutoff","NativeAddProjector","NativeMulProjector","NativeBlendProjector","NativeCutoffAddProjector","NativeCutoffMulProjector","NativeCutoffBlendProjector","NativeMirrorBallProjector","NativeProjector","NativeProjectorVertexAlpha","NativeProjectorAnimVertexAlpha","NativeStageProjectorBlend","NativeStageProjectorBlendVertexAlpha","NativeStageProjectorBlendAnimVertexAlpha"})
        {
            var shader=Resources.Load<Shader>("RenderPipeline/"+file);Assert.That(shader,Is.Not.Null,file);Assert.That(shader.isSupported,Is.True,file);
            var material=new Material(shader);try{Assert.That(material.passCount,Is.EqualTo(file=="NativeLaser"||file.StartsWith("NativeStageBeam")?3:1),file);}finally{Object.DestroyImmediate(material);}
        }
    }
}
