using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

// Central runner only: actual source render feature + native material oracle, not pass counters alone.
public sealed class LiveNativeReflectionRenderGpuTests
{
    sealed class Release : IDisposable
    {
        Action action;internal Release(Action action){this.action=action;}
        public void Dispose(){var a=action;action=null;a?.Invoke();}
    }
    [UnityTest]
    public IEnumerator RealMirrorCameraDrawsNativeCastersAndBlurWithoutBorrowingOtherCameraState()
    {
        using(var fixture=new LiveNativeCharacterRenderGpuFixture())
        using(var input=new LiveModelSourceShaderGpuFixture())
        using(var native=new LiveModelSourceShaderNativeReference())
        {
            yield return null;
            var main=fixture.Camera("reflection base",LivePostCameraRole.Main);
            var inset=fixture.Camera("other inset",LivePostCameraRole.Inset);
            fixture.Contexts[main]=new LiveNativeCharacterRenderFeature.CameraContext(1);
            fixture.Contexts[inset]=new LiveNativeCharacterRenderFeature.CameraContext(1);
            fixture.AddLights();fixture.NativeGlobals();
            LiveNativeReflectionSession session=null;
            var feature=fixture.Own(ScriptableObject.CreateInstance<LiveNativeReflectionRenderFeature>());
            var renderer=main.GetUniversalAdditionalCameraData().scriptableRenderer;
            var features=(List<ScriptableRendererFeature>)typeof(ScriptableRenderer).GetProperty("rendererFeatures",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(renderer);
            session=new LiveNativeReflectionSession(main,LiveNativeQualityContext.NativeDefault(new Vector2Int(91,73),false,false,false),
                new LiveNativeModelLayerMap(Enumerable.Range(0,25).ToArray(),new[]{1,15,16}),()=>main,_=>inset,_=>1f,descriptor=>
                {
                    descriptor.Camera.scene=main.scene;descriptor.Camera.overrideSceneCullingMask=main.overrideSceneCullingMask;
                    descriptor.Camera.GetUniversalAdditionalCameraData().SetRenderer(0);
                    descriptor.Camera.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
                    descriptor.Camera.GetUniversalAdditionalCameraData().renderPostProcessing=false;
                    fixture.Registry.Bind(descriptor.Camera,LivePostCameraRole.Mirror);
                    fixture.Contexts[descriptor.Camera]=session.CharacterContext(descriptor.Camera);
                    return new Release(()=>{feature.ForgetCamera(descriptor.Camera);fixture.Contexts.Remove(descriptor.Camera);fixture.Registry.Unbind(descriptor.Camera);});
                });
            session.Actors=()=>Array.Empty<LiveActiveOutfitOwner>();session.IsPaused=()=>false;session.DeltaTime=()=>1f/60f;
            feature.Bind(session);feature.Create();features.Add(feature);
            try
            {
                var plane=fixture.Own(new GameObject("native reflection plane"));SceneManager.MoveGameObjectToScene(plane,main.scene);
                plane.transform.rotation=Quaternion.Euler(0,180,0);
                plane.AddComponent<MeshRenderer>().sharedMaterial=fixture.Own(new Material(Resources.Load<Shader>("RenderPipeline/LiveNativeReflection_Cygames__MirrorAndShadow__ReceiveMirror")));
                var mirror=plane.AddComponent<MirrorReflection>();mirror.Dir=MirrorReflection.Direction.Forward;
                var location=new LiveResourceIndex(new[]{"mirror"},new[]{new LiveResourceBinding("mirror","mirror","assets/mirror.prefab")}).Resolve("mirror").Location;
                session.AddRoot(plane,location);
                var info=new EnvironmentMirrorUpdateInfo{isValid=true,mirror=true,bgMirror=true,IsMirrorBg3d=true,mirrorReflectionRate=.7f};session.ApplyEnvironmentMirror(ref info);
                session.BeforeFrame(1);session.TryGetMirror(LiveBgColor2Evaluator.NameHash(plane.name),out var descriptor);descriptor.SetEnableBlur(false);
                var caster=fixture.Actor();caster.transform.position=new Vector3(.13f,-.09f,-.7f);
                var family=LiveModelSourceShaderCensus.Find("Gallop/3D/Chara/Toon/TSER");
                var source=input.Material(Resources.Load<Shader>(family.Resource));var reference=input.Material(native.Load(family));
                input.Bind(source,0);input.Bind(reference,0);
                Color[] Draw(Material material)
                {
                    caster.sharedMaterial=material;session.BeforeCamera(descriptor.Camera);
                    try{return fixture.Render(descriptor.Camera,descriptor.TargetTexture);}
                    finally{session.AfterCamera(descriptor.Camera);}
                }
                var oracle=Draw(reference);var actual=Draw(source);
                LiveModelSourceShaderGpuFixture.AssertImage(actual,oracle,.006f,"source feature/native SimpleMirrorCaster oracle");
                Assert.That(descriptor.RenderCount,Is.EqualTo(2));Assert.That(descriptor.HasRendered,Is.True);
                Assert.That(feature.TryGetSubmittedEvents(descriptor.Camera,out var events),Is.True);
                CollectionAssert.AreEqual(new[]{0,250,450,1000},events);
                Assert.That(actual.Max(c=>c.r)-actual.Min(c=>c.r),Is.GreaterThan(.002f),"Reflection must contain rendered asymmetric geometry, not equal clears.");
                var reflectedView=descriptor.Camera.worldToCameraMatrix;var reflectedProjection=descriptor.Camera.projectionMatrix;
                session.BeforeCamera(inset);session.AfterCamera(inset);
                Assert.That(descriptor.Camera.worldToCameraMatrix,Is.EqualTo(reflectedView));Assert.That(descriptor.Camera.projectionMatrix,Is.EqualTo(reflectedProjection));
                descriptor.SetEnableBlur(true);oracle=Draw(reference);actual=Draw(source);
                LiveModelSourceShaderGpuFixture.AssertImage(actual,oracle,.006f,"native mirror blur source pipeline");
                Assert.That(feature.TryGetSubmittedEvents(descriptor.Camera,out events),Is.True);CollectionAssert.AreEqual(new[]{0,250,450,550,1000},events);
                var camera=descriptor.Camera;session.RemoveRoot(plane);
                Assert.That(feature.TryGetSubmittedEvents(camera,out _),Is.False,"Released cameras lose render scratch immediately.");
            }
            finally{session.Dispose();features.Remove(feature);feature.Unbind();}
        }
    }
}
