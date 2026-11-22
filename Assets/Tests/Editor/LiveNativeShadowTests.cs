using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public sealed class LiveNativeShadowTests
{
    [Test]
    public void NativeResolutionUsesAuthoredLightQualityNotUrpTierFallback()
    {
        // Matching October0x50F88F0/50F8AA0 immediate constants, GPU RAM boundary512MiB.
        Assert.That(LiveNativeShadowMath.RequestedResolution(LightType.Spot, LightShadowResolution.Low, UnityEngine.ShadowResolution.VeryHigh, 4096), Is.EqualTo(1024));
        Assert.That(LiveNativeShadowMath.RequestedResolution(LightType.Spot, LightShadowResolution.High, UnityEngine.ShadowResolution.Low, 511), Is.EqualTo(1024));
        Assert.That(LiveNativeShadowMath.RequestedResolution(LightType.Spot, LightShadowResolution.High, UnityEngine.ShadowResolution.Low, 512), Is.EqualTo(2048));
        Assert.That(LiveNativeShadowMath.RequestedResolution(LightType.Point, LightShadowResolution.FromQualitySettings, UnityEngine.ShadowResolution.Low, 4096), Is.EqualTo(512));
        Assert.That(LiveNativeShadowMath.RequestedResolution(LightType.Point, LightShadowResolution.High, UnityEngine.ShadowResolution.Low, 4096), Is.EqualTo(1024));
        Assert.That(LiveNativeShadowMath.SliceCount(LightType.Point), Is.EqualTo(6));
        Assert.That(LiveNativeShadowMath.SliceCapacity(256), Is.EqualTo(545));
        Assert.That(LiveNativeShadowMath.MinimumResolution(true), Is.EqualTo(16));
    }
    [Test]
    public void NativeFadePointBiasAndCookieTransformsRetainDecodedArithmetic()
    {
        var fade = LiveNativeShadowMath.DistanceFade(.71f, true, 15, 100);
        Assert.That(fade, Is.EqualTo(new Vector4(.71f, 1, 1f / 3, -4)));
        var bias = LiveNativeShadowMath.AdditionalBias(LightType.Point, 8, 90, Matrix4x4.identity, 512, new Vector2(.5f, .73f), true);
        Assert.That(bias.x, Is.EqualTo(-.5f * Mathf.Tan(.7853981852531433f) * 8 / 512 * 2.5f).Within(.0000001f));
        Assert.That(bias.y, Is.Zero, "Native point normal bias0; no URP empirical FOV guard.");
        Matrix4x4 projected = LiveNativeShadowMath.ShadowTransform(Matrix4x4.identity, Matrix4x4.identity, true);
        Assert.That(projected.MultiplyPoint3x4(new Vector3(-1, 1, 1)), Is.EqualTo(new Vector3(0, 1, 0)));
        var uv = LiveNativeShadowMath.SliceUv(new RectInt(64, 32, 32, 32), 128, 64);
        Assert.That(uv, Is.EqualTo(new Vector4(.5f, .75f, .25f, 1)), "Retain native yMin/width for asymmetric occupied atlas.");
        Matrix4x4 cookie = LiveNativeShadowMath.SpotWorldToLight(Matrix4x4.identity, 90, 8);
        Assert.That(cookie.m32, Is.EqualTo(2f).Within(.00001f)); Assert.That(cookie.m33, Is.Zero);
        Assert.That(cookie.m00, Is.EqualTo(1), "Native nonzero range branch does not scale cookie by inverse range.");
    }
    [Test]
    public void NativeAtlasSortAndPointCubeAdmissionAreDeterministicAndDoNotOverlap()
    {
        var requests = new[]
        {
            new LiveNativeShadowAtlas.LightRequest(8,128,true,false,1),
            new LiveNativeShadowAtlas.LightRequest(3,128,false,true,1),
            new LiveNativeShadowAtlas.LightRequest(5,128,false,false,4),
            new LiveNativeShadowAtlas.LightRequest(2,128,false,false,1),
        };
        var atlas = LiveNativeShadowAtlas.Build(requests,512,256);
        Assert.That(atlas.Fits,Is.True); Assert.That(atlas.Slices[0].VisibleIndex,Is.EqualTo(2));
        Assert.That(atlas.Slices[1].VisibleIndex,Is.EqualTo(5));
        for(int face=0;face<6;face++){Assert.That(atlas.TryGet(3,face,out var slice),Is.True);Assert.That(slice.Face,Is.EqualTo(face));}
        Assert.That(atlas.Slices.Last().VisibleIndex,Is.EqualTo(8));
        for(int i=0;i<atlas.Slices.Count;i++)for(int j=i+1;j<atlas.Slices.Count;j++)Assert.That(atlas.Slices[i].Rect.Overlaps(atlas.Slices[j].Rect),Is.False);
        var reduced = LiveNativeShadowAtlas.Build(Enumerable.Range(0,30).Select(i=>new LiveNativeShadowAtlas.LightRequest(i,64,true,false,i)).ToArray(),64,256);
        Assert.That(reduced.Fits,Is.True);Assert.That(reduced.RemovedSlices,Is.GreaterThan(0));
        Assert.That(reduced.Slices.All(s=>s.Rect.width>=16),Is.True);
    }
    [Test]
    public void ShadowSessionRequiresExplicitCameraIdentityAndLeaseDoesNotOwnBorrowedObjects()
    {
        var a=new GameObject("registered shadow camera");var b=new GameObject("unrelated shadow camera");
        var light=new GameObject("borrowed authored light");
        try
        {
            var camera=a.AddComponent<Camera>();b.AddComponent<Camera>();light.AddComponent<Light>();
            using(var session=new LiveNativeShadowSession())
            {
                using(var lease=session.Register(camera,_=>Parameters(false)))
                    Assert.Throws<InvalidOperationException>(()=>session.Register(camera,_=>Parameters(false)));
                using(var second=session.Register(camera,_=>Parameters(false)))Assert.That(camera,Is.Not.Null);
            }
            Assert.That(camera,Is.Not.Null);Assert.That(b,Is.Not.Null);Assert.That(light,Is.Not.Null);
        }
        finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);Object.DestroyImmediate(light);}
    }
    [Test]
    public void ShadowTargetResizeAndDisposeReleaseTheOwningHandles()
    {
        if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Shadowmap))
            Assert.Ignore("Comparison shadow targets unavailable; skip is not GPU acceptance.");
        var feature = ScriptableObject.CreateInstance<LiveNativeShadowRenderFeature>();
        var workType = typeof(LiveNativeShadowRenderFeature).GetNestedType("Work", BindingFlags.NonPublic);
        object work = null;
        try
        {
            work = Activator.CreateInstance(workType, BindingFlags.Instance | BindingFlags.NonPublic,
                null, new object[] { feature, null }, null);
            var ensure = workType.GetMethod("EnsureTarget", BindingFlags.Static | BindingFlags.NonPublic);
            RTHandle Target(string field) => (RTHandle)workType.GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(work);
            void Allocate(string field, int width, int height, string name)
            {
                var slot = workType.GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
                object[] args = { slot.GetValue(work), width, height, name };
                ensure.Invoke(null, args);
                slot.SetValue(work, args[0]);
            }
            // Small synthetic targets exercise ownership, not installed atlas dimensions.
            // Neither name matches production strings: the ref handle, not a name, chooses the slot.
            Allocate("MainTargetHandle", 37, 53, "TEST shadow main");
            Allocate("AdditionalTargetHandle", 53, 37, "TEST shadow additional");
            var firstMain = Target("MainTargetHandle");
            var firstTexture = firstMain.rt;
            var additional = Target("AdditionalTargetHandle");
            var additionalTexture = additional.rt;
            Assert.That(workType.GetProperty("MainTarget", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(work), Is.SameAs(firstTexture));
            Allocate("MainTargetHandle", 37, 53, "TEST shadow main");
            Assert.That(Target("MainTargetHandle"), Is.SameAs(firstMain));
            Allocate("MainTargetHandle", 61, 47, "TEST shadow main resized");
            Assert.That(Target("MainTargetHandle"), Is.Not.SameAs(firstMain));
            Assert.That(firstMain.rt, Is.Null, "Resize must release the old handle, not merely destroy its texture.");
            Assert.That(firstTexture == null, Is.True, "Core14 handle release owns texture destruction in edit mode.");
            Assert.That(Target("AdditionalTargetHandle"), Is.SameAs(additional));
            Assert.That(additional.rt, Is.SameAs(additionalTexture));

            var resizedMain = Target("MainTargetHandle");
            resizedMain.rt.Release(); // Simulate a lost GPU surface without changing its dimensions.
            Allocate("MainTargetHandle", 61, 47, "TEST shadow main recreated");
            Assert.That(resizedMain.rt, Is.Null);
            var finalMain = Target("MainTargetHandle");
            var finalTexture = finalMain.rt;
            Assert.That(finalTexture.IsCreated(), Is.True);
            ((IDisposable)work).Dispose();
            Assert.That(Target("MainTargetHandle"), Is.Null);
            Assert.That(Target("AdditionalTargetHandle"), Is.Null);
            Assert.That(finalMain.rt, Is.Null);
            Assert.That(additional.rt, Is.Null);
            Assert.That(finalTexture == null, Is.True);
            Assert.That(additionalTexture == null, Is.True);
            Assert.DoesNotThrow(() => ((IDisposable)work).Dispose());
        }
        finally
        {
            (work as IDisposable)?.Dispose();
            Object.DestroyImmediate(feature);
        }
    }
    [Test]
    public void NativeShadowQueueReplacesOnlyStockShadowPassesAndKeepsUnrelatedCameraUntouched()
    {
        var go=new GameObject("native queue camera");var other=new GameObject("foreign queue camera");
        var rendererData=ScriptableObject.CreateInstance<UniversalRendererData>();var feature=ScriptableObject.CreateInstance<LiveNativeShadowRenderFeature>();
        ScriptableRenderer renderer=null;
        using(var session=new LiveNativeShadowSession())
        try
        {
            var camera=go.AddComponent<Camera>();var foreign=other.AddComponent<Camera>();
            renderer=(ScriptableRenderer)typeof(UniversalRendererData).GetMethod("Create",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(rendererData,null);
            feature.Bind(session);using(var lease=session.Register(camera,_=>Parameters(false)))
            {
                var queue=(List<ScriptableRenderPass>)typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(renderer);
                var unrelated=new MarkerPass();queue.Add(unrelated);
                var assembly=typeof(UniversalRenderer).Assembly;
                foreach(string name in new[]{"UnityEngine.Rendering.Universal.Internal.MainLightShadowCasterPass","UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass"})
                {
                    var pass=(ScriptableRenderPass)Activator.CreateInstance(assembly.GetType(name),new object[]{RenderPassEvent.BeforeRenderingShadows});queue.Add(pass);
                }
                var data=new RenderingData();data.cameraData.camera=camera;data.cameraData.cameraType=CameraType.Game;data.cameraData.cameraTargetDescriptor=new RenderTextureDescriptor(37,53){dimension=TextureDimension.Tex2D};
                feature.AddRenderPasses(renderer,ref data);feature.SetupRenderPasses(renderer,in data);
                Assert.That(queue.Count,Is.EqualTo(3));Assert.That(queue[0].GetType().Name,Is.EqualTo("MainPass"));Assert.That(queue[1].GetType().Name,Is.EqualTo("AdditionalPass"));
                Assert.That((int)queue[0].renderPassEvent,Is.EqualTo(50));Assert.That((int)queue[1].renderPassEvent,Is.EqualTo(50));Assert.That(queue[2],Is.SameAs(unrelated));
                var before=queue.ToArray();data.cameraData.camera=foreign;feature.SetupRenderPasses(renderer,in data);CollectionAssert.AreEqual(before,queue);
                // URP14 renderer invalidation calls Dispose/Create on features it does not destroy.
                // Scratch must clear, but the same live session and registration must still work.
                var sessionField=typeof(LiveNativeShadowRenderFeature).GetField("session",BindingFlags.Instance|BindingFlags.NonPublic);
                var releasedEvent=typeof(LiveNativeShadowSession).GetField("CameraReleased",BindingFlags.Instance|BindingFlags.NonPublic);
                Assert.That(((Delegate)releasedEvent.GetValue(session)).GetInvocationList().Length,Is.EqualTo(1));
                feature.Dispose();feature.Create();
                Assert.That(sessionField.GetValue(feature),Is.SameAs(session));
                Assert.That(((Delegate)releasedEvent.GetValue(session)).GetInvocationList().Length,Is.EqualTo(1));
                data.cameraData.camera=camera;queue.Clear();
                feature.AddRenderPasses(renderer,ref data);feature.SetupRenderPasses(renderer,in data);
                Assert.That(queue.Count,Is.EqualTo(2));
                Assert.That(queue[0],Is.Not.SameAs(before[0]),"Recreation must replace disposed per-camera scratch.");
                Assert.That(feature.TryGetReport(camera,out _),Is.True);
                feature.Unbind();
                Assert.That(sessionField.GetValue(feature),Is.Null);
                Assert.That(releasedEvent.GetValue(session),Is.Null,"Explicit teardown must detach CameraReleased.");
                Assert.That(session.IsDisposed,Is.False,"The feature borrows its session.");
                Assert.That(feature.TryGetReport(camera,out _),Is.False);
                queue.Clear();feature.AddRenderPasses(renderer,ref data);Assert.That(queue,Is.Empty);
            }
        }
        finally{feature.Unbind();renderer?.Dispose();Object.DestroyImmediate(feature);Object.DestroyImmediate(rendererData);Object.DestroyImmediate(go);Object.DestroyImmediate(other);}
    }
    sealed class MarkerPass:ScriptableRenderPass
    {
        internal MarkerPass(){renderPassEvent=RenderPassEvent.BeforeRenderingOpaques;}
        public override void Execute(ScriptableRenderContext context,ref RenderingData data){}
    }
    static LiveNativeShadowCameraParameters Parameters(bool enabled)=>new LiveNativeShadowCameraParameters(enabled,false,false,false,false,
        64,64,64,64,1,Vector3.zero,15,UnityEngine.ShadowResolution.Low,256,8,null,l=>new Vector2(l.shadowBias,l.shadowNormalBias),"TEST: explicit native protocol inputs");

    [Test]
    public void InstalledNativeSettingsAndSoftPayloadMatchIndependentFixtureSchema()
    {
        string persistent=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_PERSISTENT_PATH");
        if(string.IsNullOrEmpty(persistent))Assert.Ignore("Supply installed native Persistent path; a skip is not source/GPU acceptance.");
        var settings=LiveNativeShadowSettingsReader.ReadInstalled(persistent);
        Assert.That(settings.MainAtlas,Is.GreaterThan(0));Assert.That(settings.AdditionalAtlas,Is.GreaterThan(0));Assert.That(settings.PipelineSha256,Has.Length.EqualTo(64));
        using(var soft=LiveNativeShadowSoftTexture.ReadInstalled(persistent))
        {
            Assert.That(soft.Texture,Is.Not.Null);Assert.That(soft.PayloadBytes,Is.GreaterThan(0));Assert.That(soft.PayloadSha256,Has.Length.EqualTo(64));
            Assert.That(soft.Texture.mipmapCount,Is.GreaterThan(1));Assert.That(soft.SourcePath,Does.EndWith(".resS"));
        }
    }
}
