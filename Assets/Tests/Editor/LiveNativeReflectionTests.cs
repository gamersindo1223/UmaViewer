using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Test SOURCES only. Native RVAs in each assertion are independent expected contracts;
    // no execution/engine verification is claimed by their author.
    public sealed class LiveNativeReflectionTests
    {
        readonly List<Object> owned = new List<Object>();
        readonly List<IDisposable> leases = new List<IDisposable>();
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        T Lease<T>(T value) where T : IDisposable { leases.Add(value); return value; }
        [TearDown] public void Cleanup()
        {
            for(int i=leases.Count-1;i>=0;i--)leases[i].Dispose();leases.Clear();
            for(int i=owned.Count-1;i>=0;i--)if(owned[i]!=null)Object.DestroyImmediate(owned[i]);owned.Clear();
        }
        static LiveNativeModelLayerMap Layers()
            => new LiveNativeModelLayerMap(Enumerable.Range(0,25).Select(i=>(i+5)%32).ToArray(),new[]{1,15,16});
        LiveNativeQualityContext Quality(LiveNativeGameQuality quality=LiveNativeGameQuality.Normal)
            => LiveNativeQualityContext.Create(quality,LiveGraphics3DQuality.None,new Vector2Int(91,73),false,false,false);
        Camera Camera(string name)
        {
            var camera=Own(new GameObject(name)).AddComponent<Camera>();camera.enabled=false;
            camera.transform.position=new Vector3(0,3,-5);camera.transform.LookAt(Vector3.zero);return camera;
        }
        Material Material(string identity=LiveNativeReflectionShaderLibrary.ReceiveMirror)
        {
            Assert.That(LiveNativeReflectionShaderLibrary.TryResolve(identity,out var shader),Is.True);
            return Own(new Material(shader));
        }
        LiveNativeReflectionSession Session(Camera main,Camera inset=null,Action<LiveNativeReflectionCamera> registered=null,Action disposed=null)
        {
            var session=Lease(new LiveNativeReflectionSession(Own(new GameObject("reflection owner")),Quality(),Layers(),()=>main,
                i=>i==7?inset:null,c=>1f,d=>{registered?.Invoke(d);return new Token(disposed);}));
            session.Actors=()=>Array.Empty<LiveActiveOutfitOwner>();session.IsPaused=()=>false;session.DeltaTime=()=>.016f;return session;
        }
        static LiveResourceLocation Source(string id)
            => new LiveResourceIndex(new[]{id},new[]{new LiveResourceBinding(id,id,"assets/"+id+".prefab")}).Resolve(id).Location;
        MirrorReflection Mirror(string name)
        {
            var go=Own(GameObject.CreatePrimitive(PrimitiveType.Quad));go.name=name;
            var receiver=go.GetComponent<Renderer>();receiver.sharedMaterial=Material();
            var component=go.AddComponent<MirrorReflection>();component.Dir=MirrorReflection.Direction.Up;return component;
        }
        static void Set(object target,string name,object value)
            => target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        sealed class Token:IDisposable
        {
            Action release;internal Token(Action release=null){this.release=release;}
            public void Dispose(){var action=release;release=null;action?.Invoke();}
        }

        [Test]
        public void NativeMirrorAndWaterTargetArithmeticRemainDistinctOnOddPortraitSizes()
        {
            // Mirror0x3DDF430: fixed720/1280 reference, integer products, extra row.
            Assert.That(LiveNativeReflectionCamera.MirrorTextureSize(new Vector2Int(1001,777),333,false,false,default,1,false),Is.EqualTo(new Vector2Int(240,188)));
            Assert.That(LiveNativeReflectionCamera.MirrorTextureSize(new Vector2Int(777,1001),333,true,false,default,1,false),Is.EqualTo(new Vector2Int(258,334)));
            Assert.That(LiveNativeReflectionCamera.MirrorTextureSize(new Vector2Int(777,1001),333,true,true,new Vector2Int(91,73),.5f,false),Is.EqualTo(new Vector2Int(45,37)));
            Assert.That(LiveNativeReflectionCamera.WaterTextureSize(new Vector2Int(777,1001),333),Is.EqualTo(new Vector2Int(333,429)));
            Assert.That(LiveNativeReflectionRenderFeature.BlurDimensions(new Vector2Int(91,73),2),Is.EqualTo(new Vector2Int(22,18)));
            Assert.Throws<InvalidOperationException>(()=>LiveNativeReflectionRenderFeature.BlurDimensions(Vector2Int.one,2));
        }
        [Test]
        public void StageFovUsesWorldCameraXZAndHoldsWhenNativeRatioFallsBelowOne()
        {
            Assert.That(StageFovShift.TryCalculatePosition(40,3,false,20,new Vector3(7,11,13),new Vector3(.2f,.6f,.8f),out var position),Is.True);
            Assert.That((position-new Vector3(7.6f,0,15.4f)).sqrMagnitude,Is.LessThan(.0000001f));
            var source=Camera("FOV");source.fieldOfView=20;source.transform.position=new Vector3(7,11,13);
            var shift=Own(new GameObject("shift")).AddComponent<StageFovShift>();shift.BaseFov=40;shift.ShiftPower=3;
            shift.AlterLateUpdate(source);var held=shift.transform.position;source.fieldOfView=60;shift.AlterLateUpdate(source);
            Assert.That(shift.transform.position,Is.EqualTo(held));
            Assert.That(shift.BaseFov,Is.EqualTo(40));
        }
        [Test]
        public void HeadBoundsSelectOnlySmallerHeadYAndRestoreOnlyOwnedSizeWithoutRevertingCenter()
        {
            var body=Own(new GameObject("body")).AddComponent<MeshRenderer>();body.localBounds=new Bounds(new Vector3(9,8,7),new Vector3(4,8,6));
            var small=Own(new GameObject("small head")).AddComponent<MeshRenderer>();small.localBounds=new Bounds(new Vector3(1,2,3),new Vector3(2,3,2));
            var tall=Own(new GameObject("tall head")).AddComponent<MeshRenderer>();tall.localBounds=new Bounds(Vector3.one,new Vector3(2,9,2));
            using(var bounds=new LiveNativeReflectionHeadBounds(body,new Renderer[]{small,tall,small}))
            {
                bounds.Apply(true);Assert.That(bounds.TargetCount,Is.EqualTo(1));Assert.That(small.localBounds.size,Is.EqualTo(body.localBounds.size));
                Assert.That(small.localBounds.center,Is.EqualTo(new Vector3(1,2,3)));Assert.That(tall.localBounds.size.y,Is.EqualTo(9));
                small.localBounds=new Bounds(new Vector3(5,6,7),small.localBounds.size);bounds.Apply(false);
                Assert.That(small.localBounds.size,Is.EqualTo(new Vector3(2,3,2)));Assert.That(small.localBounds.center,Is.EqualTo(new Vector3(5,6,7)));
                bounds.Apply(true);small.localBounds=new Bounds(Vector3.zero,new Vector3(21,22,23));
            }
            Assert.That(small.localBounds.size,Is.EqualTo(new Vector3(21,22,23)),"A foreign bounds write survives owner disposal.");
        }
        [Test]
        public void WaterNativeGeometryAndFootStampKeepDecodedWorldCoordinatesAndOpenBoundary()
        {
            var center=Own(LiveNativeReflectionWater.CreateCenterMesh());var ring=Own(LiveNativeReflectionWater.CreatePerimeterMesh());
            CollectionAssert.AreEqual(new[]{0,3,2,0,1,3},center.triangles);
            Assert.That(ring.vertexCount,Is.EqualTo(16));Assert.That(ring.triangles.Length,Is.EqualTo(48));
            Assert.That(ring.vertices[0],Is.EqualTo(new Vector3(-1000,0,-1000)));Assert.That(ring.uv[15],Is.EqualTo(new Vector2(49.5f,49.5f)));
            Assert.That(LiveNativeReflectionWater.TryFootStamp(new Vector3(0,8,0),new Vector3(0,7.975f,0),out var uv,out float power),Is.True);
            Assert.That(uv,Is.EqualTo(new Vector2(.5f,.5f)));Assert.That(power,Is.EqualTo(.5f).Within(.00002f));
            Assert.That(LiveNativeReflectionWater.TryFootStamp(new Vector3(10,0,0),Vector3.zero,out _,out _),Is.False);
        }
        [Test]
        public void SourceRootRegistrationKeepsFirstDuplicateHashAndNeverRunsLegacyInitializer()
        {
            var main=Camera("main");int released=0;var session=Session(main,disposed:()=>released++);
            var a=Mirror("same name");var b=Mirror("same name");var original=a.GetComponent<Renderer>().sharedMaterial;
            var firstLease=Lease(RendererMaterialLease.Acquire(a.GetComponent<Renderer>(),0));
            session.AddRoot(a.gameObject,Source("a"));session.AddRoot(b.gameObject,Source("b"));
            Assert.That(a.IsInitialized,Is.False);Assert.That(a.GetComponent<Renderer>().sharedMaterial,Is.SameAs(firstLease.Material));
            Assert.That(session.TryGetMirror(LiveBgColor2Evaluator.NameHash("same name"),out var first),Is.True);Assert.That(first.Root,Is.SameAs(a.gameObject));
            session.RemoveRoot(a.gameObject);Assert.That(released,Is.EqualTo(1));
            Assert.That(session.TryGetMirror(first.TimelineNameHash,out var next),Is.True);Assert.That(next.Root,Is.SameAs(b.gameObject));
            Assert.That(a.GetComponent<Renderer>().sharedMaterial,Is.SameAs(firstLease.Material));firstLease.Dispose();
            Assert.That(a.GetComponent<Renderer>().sharedMaterial,Is.SameAs(original));
        }
        [Test]
        public void NativeC5MasksReceiverHierarchyOnlyOffItsExplicitBaseAndRestoresForeignLayersConditionally()
        {
            var main=Camera("main");var inset=Camera("inset");var session=Session(main,inset);session.RenderMirrorObjectOnlyOnBaseCamera=true;
            var component=Mirror("mirror");component.gameObject.layer=3;
            var child=Own(new GameObject("child"));child.transform.SetParent(component.transform,false);child.layer=4;
            session.AddRoot(component.gameObject,Source("c5"));
            var info=new EnvironmentMirrorUpdateInfo{isValid=true,mirror=true,bgMirror=true,IsMirrorBg3d=true,mirrorReflectionRate=.7f};session.ApplyEnvironmentMirror(ref info);
            session.BeforeFrame(1);
            bool prior=GL.invertCulling;GL.invertCulling=true;
            try
            {
                session.BeforeCamera(inset);Assert.That(component.gameObject.layer,Is.EqualTo(Layers().ResolveGraphicLayer(10)));Assert.That(child.layer,Is.EqualTo(Layers().ResolveGraphicLayer(10)));
                child.layer=23;session.AfterCamera(inset);
                Assert.That(component.gameObject.layer,Is.EqualTo(3));Assert.That(child.layer,Is.EqualTo(23));Assert.That(GL.invertCulling,Is.True);
                session.BeforeCamera(main);Assert.That(component.gameObject.layer,Is.EqualTo(3));session.AfterCamera(main);
                session.RenderMirrorObjectOnlyOnBaseCamera=false;session.BeforeCamera(inset);Assert.That(component.gameObject.layer,Is.EqualTo(3));session.AfterCamera(inset);
            }
            finally{GL.invertCulling=prior;}
        }
        [Test]
        public void MissingInsetRetainsPreviousSourceAndNoQualityOrInvalidKeyCanForceMirrorOn()
        {
            var main=Camera("main");var inset=Camera("inset");var session=Session(main,inset);var component=Mirror("routing");session.AddRoot(component.gameObject,Source("routing"));
            var info=new LiveTimelineControl.MirrorReflectionUpdateInfo{TimelineNameHash=LiveBgColor2Evaluator.NameHash(component.name),BaseCameraType=LiveTimelineDefine.MirrorReflectionBaseCameraType.MultiCamera,BaseCameraIndex=7,EnableMirror=true,EnableBgLayer=true,Enable3dLayer=true,IsToonMirror=true,MirrorReflectionRate=.3f};
            session.ApplyMirror(info);session.TryGetMirror(info.TimelineNameHash,out var descriptor);Assert.That(descriptor.SourceCamera,Is.SameAs(inset));Assert.That(descriptor.IsSimpleMirror,Is.False);
            info.BaseCameraIndex=93;session.ApplyMirror(info);Assert.That(descriptor.SourceCamera,Is.SameAs(inset));
            var invalid=new EnvironmentMirrorUpdateInfo{isValid=false,mirror=false};session.ApplyEnvironmentMirror(ref invalid);Assert.That(descriptor.Active,Is.True);
            session.SetQuality(Quality(LiveNativeGameQuality.Light));session.ApplyMirror(info);Assert.That(descriptor.Active,Is.False);
        }
        [Test]
        public void SharedMaterialPropertyStateRestoresOwnedValuesButPreservesForeignChannelAndSlotWrites()
        {
            var renderer=Own(new GameObject("receiver")).AddComponent<MeshRenderer>();renderer.sharedMaterial=Material();
            using(var lease=RendererMaterialLease.Acquire(renderer,0))
            {
                var m=lease.Material;m.SetFloat("_ReflectionRate",.2f);m.SetColor("_Color",Color.red);
                using(var state=new LiveNativeReflectionMaterialState(lease))
                {state.SetFloat("_ReflectionRate",.8f);state.SetColor("_Color",Color.green);m.SetFloat("_ReflectionRate",.6f);}
                Assert.That(m.GetFloat("_ReflectionRate"),Is.EqualTo(.6f));Assert.That(m.GetColor("_Color"),Is.EqualTo(Color.red));
                using(var state=new LiveNativeReflectionMaterialState(lease))
                {state.SetFloat("_ReflectionRate",.4f);renderer.sharedMaterial=Material();}
                Assert.That(m.GetFloat("_ReflectionRate"),Is.EqualTo(.4f),"Detached foreign material is not mutated by disposal.");
            }
        }
        sealed class ThrowingResize : ILiveRenderResizeTransaction
        {
            internal bool Disposed, RollbackCalled;
            internal RenderTexture Next;
            public bool HasChanges => true;
            public void Validate() { }
            public void Commit() => throw new InvalidOperationException("injected commit");
            public void Rollback() { RollbackCalled = true; throw new InvalidOperationException("injected rollback"); }
            public void Complete() { }
            public void Dispose() { Disposed = true; }
        }
        [Test]
        public void ChildRollbackExceptionStillRestoresReflectionTargetAndDisposesChild()
        {
            var main=Camera("main");var session=Session(main);var component=Mirror("resize");
            session.AddRoot(component.gameObject,Source("resize"));session.TryGetMirror(LiveBgColor2Evaluator.NameHash(component.name),out var descriptor);
            var old=descriptor.TargetTexture;var child=new ThrowingResize();
            session.PrepareTargetReplacement=(d,a,b)=>{Assert.That(d,Is.SameAs(descriptor));Assert.That(a,Is.SameAs(old));child.Next=b;return child;};
            Set(component,"_mirrorTextureSize",517);
            Assert.Catch(()=>session.BeforeFrame(1));
            Assert.That(descriptor.TargetTexture,Is.SameAs(old));Assert.That(descriptor.Camera.targetTexture,Is.SameAs(old));
            Assert.That(old.IsCreated(),Is.True);Assert.That(child.RollbackCalled,Is.True);Assert.That(child.Disposed,Is.True);
            Assert.That(child.Next==null,Is.True,"Failed replacement must be retired only after the parent target is restored.");
        }
        [Test]
        public void LowQualityHidesMirrorWithoutMaterialsCameraOrRegistrarAndRestoresOnRemoval()
        {
            var main=Camera("main");int calls=0;
            var session=Lease(new LiveNativeReflectionSession(Own(new GameObject("low owner")),Quality(LiveNativeGameQuality.Light),Layers(),()=>main,_=>null,_=>1f,_=>{calls++;return new Token();}));
            // Native FALSE initialization branch never reads a Renderer; this is intentionally absent.
            var component=Own(new GameObject("low mirror")).AddComponent<MirrorReflection>();
            session.AddRoot(component.gameObject,Source("low"));Assert.That(component.gameObject.activeSelf,Is.False);
            Assert.That(session.Cameras.Count,Is.Zero);Assert.That(calls,Is.Zero);Assert.That(component.IsInitialized,Is.False);
            session.RemoveRoot(component.gameObject);Assert.That(component.gameObject.activeSelf,Is.True);
        }
        [Test]
        public void FailedRootRegistrarRollsBackMaterialCameraAndActiveState()
        {
            var main=Camera("main");var component=Mirror("failed");var before=component.GetComponent<Renderer>().sharedMaterial;
            var session=Lease(new LiveNativeReflectionSession(Own(new GameObject("owner")),Quality(),Layers(),()=>main,_=>null,_=>1f,_=>throw new InvalidOperationException("injected")));
            Assert.Throws<InvalidOperationException>(()=>session.AddRoot(component.gameObject,Source("failure")));
            Assert.That(component.gameObject.activeSelf,Is.True);Assert.That(component.GetComponent<Renderer>().sharedMaterial,Is.SameAs(before));Assert.That(session.Cameras.Count,Is.Zero);
        }
    }
}
