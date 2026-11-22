using System;
using System.Collections;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public sealed class LiveMultiCameraPostCompositionGpuTests
{
    [UnityTest]
    public IEnumerator TwoActualDepthCamerasCompositeOnlyAfterTheirOwnPostAndSurviveRendererRebuild()
    {
        Assert.That(SystemInfo.graphicsDeviceType, Is.Not.EqualTo(GraphicsDeviceType.Null));
        var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        Assert.That(template, Is.Not.Null);
        var scene = EditorSceneManager.NewPreviewScene(); var objects = new List<Object>();
        var root = new GameObject("post composition owner"); objects.Add(root);
        LiveRenderPipelineLease pipeline = null; LiveCameraPostRegistry registry = null;
        try
        {
            Camera Camera(string name)
            {
                var go = new GameObject(name); objects.Add(go); SceneManager.MoveGameObjectToScene(go,scene);
                var c=go.AddComponent<Camera>(); c.enabled=false;c.scene=scene;c.overrideSceneCullingMask=EditorSceneManager.GetSceneCullingMask(scene);
                c.nearClipPlane=1;c.farClipPlane=101;c.fieldOfView=35;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=Color.black;c.allowMSAA=false;
                c.GetUniversalAdditionalCameraData().requiresDepthTexture=true;return c;
            }
            RenderTexture Target(int width,int height)
            {var rt=new RenderTexture(width,height,24,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear);objects.Add(rt);Assert.That(rt.Create(),Is.True);return rt;}
            Color[] Render(Camera c,RenderTexture rt)
            {RenderPipeline.SubmitRenderRequest(c,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});return Read(rt);}
            var a=Camera("source A");var b=Camera("source B");var output=Camera("final");output.cullingMask=0;b.transform.position=new Vector3(.3f,0,0);
            var targetA=Target(43,57);var targetB=Target(43,57);var final=Target(43,57);
            var pattern=new Texture2D(11,13,TextureFormat.RGBAFloat,false,true);objects.Add(pattern);var pixels=new Color[143];
            for(int y=0;y<13;y++)for(int x=0;x<11;x++)pixels[y*11+x]=new Color((x+1f)/12,(y+1f)/14,((x*3+y*5)%7)/8f,1);
            pattern.SetPixels(pixels);pattern.Apply();pattern.filterMode=FilterMode.Point;
            var surface=new Material(Shader.Find("Universal Render Pipeline/Unlit"));objects.Add(surface);surface.SetTexture("_BaseMap",pattern);
            void Plane(Vector3 position,Vector3 scale)
            {var go=GameObject.CreatePrimitive(PrimitiveType.Quad);objects.Add(go);SceneManager.MoveGameObjectToScene(go,scene);go.transform.position=position;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=surface;}
            Plane(new Vector3(0,0,8),new Vector3(7,7,1));Plane(new Vector3(.25f,.13f,3),new Vector3(.6f,.9f,1));
            var q=new LivePostQuality(LiveGraphics3DQuality.Normal,false,true,true,true,true,true,true,true,true);
            registry=new LiveCameraPostRegistry(root,q);registry.Bind(a,LivePostCameraRole.Inset,0);registry.Bind(b,LivePostCameraRole.Inset,1);registry.Bind(output,LivePostCameraRole.FinalOutput);
            var sa=registry.State(a);var sb=registry.State(b);
            sa.Films[0]=Film(.6f,Color.red);sb.Films[0]=Film(.3f,Color.blue);
            sa.Dof.Enabled=true;sa.Dof.FocalType=LiveDofFocalType.Point;sa.Dof.FocalPoint=4;sa.Dof.FocalSize=1;sa.Dof.BlurType=LiveDofBlurType.Mixed;
            pipeline=new LiveRenderPipelineLease(root,template);
            var post=pipeline.OwnFeature(ScriptableObject.CreateInstance<LiveCameraPostRenderFeature>());post.Bind(registry);
            var composite=pipeline.OwnFeature(ScriptableObject.CreateInstance<MultiCameraCompositeRenderFeature>());
            int index=pipeline.RendererIndex(a);pipeline.SetFeatures(index,new ScriptableRendererFeature[]{post,composite});
            pipeline.BindCamera(a,index);pipeline.BindCamera(b,index);pipeline.BindCamera(output,index);pipeline.Install();
            using(var session=new LiveMultiCameraCompositeSession(output,2,new Vector2Int(43,57)))
            using(composite.Bind(session))
            using(session.BindSource(0,a,targetA))
            using(session.BindSource(1,b,targetB))
            {
                session.Insets[0]=Inset(.7f);session.Insets[1]=Inset(.6f);
                yield return null;
                Render(a,targetA);Render(b,targetB);var forward=Render(output,final);
                Assert.That(session.RenderOrder,Is.EqualTo(new[]{0,1}));Assert.That(session.SourceStamp(0).HasImage,Is.True);
                Assert.That(post.TryGetLastDraws(a,out var draws),Is.True);Assert.That(draws,Has.Some.StartsWith("PostDofBloom_Rich"));
                yield return null;
                Render(b,targetB);Render(a,targetA);var reverse=Render(output,final);
                Assert.That(session.RenderOrder,Is.EqualTo(new[]{1,0}));
                float difference=0;for(int i=0;i<forward.Length;i++)difference=Mathf.Max(difference,Mathf.Abs(forward[i].r-reverse[i].r));
                Assert.That(difference,Is.GreaterThan(.003f),"Real asymmetry and overlapping source films expose composition ordering.");
                post.Dispose();post.Create();Assert.That(post.Registry,Is.SameAs(registry));
                yield return null;
                Render(a,targetA);Render(b,targetB);var rebuilt=Render(output,final);
                AssertPixels(rebuilt,forward,.004f);
                registry.Dispose();Assert.That(LiveCameraBloomOwner.OwnsPostIdentity(a),Is.True);
                Assert.That(a.GetComponent<LiveCameraBloomOwner>().TryGetPostState(out _),Is.False);
            }
            Assert.That(a.targetTexture,Is.Null);Assert.That(targetA!=null,Is.True,"Borrowed source survives post/compositor teardown.");
        }
        finally
        {
            registry?.Dispose();pipeline?.Dispose();
            for(int i=objects.Count-1;i>=0;i--){if(objects[i] is RenderTexture rt)rt.Release();if(objects[i]!=null)Object.DestroyImmediate(objects[i]);}
            if(scene.IsValid())EditorSceneManager.ClosePreviewScene(scene);
        }
    }
    private static LivePostFilm Film(float strength,Color color)=>new LivePostFilm{Value=new PostFilmUpdateInfo{filmMode=PostFilmMode.Add,filmPower=strength,color0=color,color1=color,color2=color,color3=color,FilmScale=Vector2.one}};
    private static MultiCameraCompositeRenderFeature.InsetState Inset(float fade)=>new MultiCameraCompositeRenderFeature.InsetState{active=true,fullFrame=true,fadeValue=fade,lineThickness=.015f,lineAntialiasing=.1f};
    private static Color[] Read(RenderTexture rt)
    {var old=RenderTexture.active;var t=new Texture2D(rt.width,rt.height,TextureFormat.RGBAFloat,false,true);try{RenderTexture.active=rt;t.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);t.Apply();return t.GetPixels();}finally{RenderTexture.active=old;Object.DestroyImmediate(t);}}
    private static void AssertPixels(Color[] a,Color[] b,float tolerance)
    {Assert.That(a.Length,Is.EqualTo(b.Length));float worst=0;for(int i=0;i<a.Length;i++)for(int c=0;c<3;c++)worst=Mathf.Max(worst,Mathf.Abs(a[i][c]-b[i][c]));Assert.That(worst,Is.LessThanOrEqualTo(tolerance));}
}
