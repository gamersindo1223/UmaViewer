using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Test-only native compiled reference. Production always binds distinct editable source shaders.
public sealed class LiveNativePostExtensionGpuTests
{
    private const string BundleHash="7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3";
    [Test]
    public void EveryExtensionPassMatchesPinnedNativeOnAsymmetricColorAndNonuniformRealDepth()
    {
        Assert.That(SystemInfo.graphicsDeviceType,Is.Not.EqualTo(GraphicsDeviceType.Null));
        string path=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_POST_SHADER_BUNDLE") ?? "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        Assert.That(File.Exists(path),Is.True,"Native reference is required, not a skipped acceptance gate.");
        using(var stream=File.OpenRead(path))using(var sha=SHA256.Create())Assert.That(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant(),Is.EqualTo(BundleHash));
        var bundle=AssetBundle.LoadFromFile(path);Assert.That(bundle,Is.Not.Null);
        var previousZ = Shader.GetGlobalVector("_ZBufferParams");
        try
        {
            using(var f=new Fixture())
            {
                // Native depth passes read the camera global, not a material property.
                Shader.SetGlobalVector("_ZBufferParams", LiveNativePostParameters.ZBuffer(f.Camera));
                foreach(string family in new[]{"ChromaticAberration","Exposure","Fluctuation","Hatching","IndirectLightShafts","LensDistortion","ToneCurve","Vortex","SunShaftsComposite","RainSplash"})
                {
                    string asset=NativePath(family);var native=bundle.LoadAsset<Shader>(asset);var source=Resources.Load<Shader>("RenderPipeline/LiveNativePostExtension"+family);
                    Assert.That(native,Is.Not.Null,asset);Assert.That(source,Is.Not.Null,family);
                    var a=new Material(native);var b=new Material(source);
                    try
                    {
                        Assert.That(a.passCount,Is.EqualTo(b.passCount),family);
                        for(int pass=0;pass<a.passCount;pass++)
                        {
                            if(family=="RainSplash" && pass==5){f.Geometry(a,b,pass);continue;}
                            foreach(int branch in family=="Hatching"?new[]{0,1,2,3,4,5}:new[]{0,1})
                            {
                                Bind(a,false,f,branch);Bind(b,true,f,branch);
                                f.Draw(a,false,pass,f.Reference);f.Draw(b,true,pass,f.Source);
                                Compare(f.Read(f.Source),f.Read(f.Reference),.006f,family+"/"+pass+"/"+branch);
                            }
                        }
                    }
                    finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
                }
            }
        }
        finally{Shader.SetGlobalVector("_ZBufferParams", previousZ);bundle.Unload(false);}
    }
    [Test]
    public void OrdinaryRendererMaintainsNativeOrderAndCameraIsolationInPaddedPortraitTargets()
    {
        using(var f=new Fixture())
        {
            var q=new LivePostQuality(LiveGraphics3DQuality.Normal,false,false,false,false,false,false,false,false,false);
            var a=new LiveCameraPostState(LivePostCameraRole.Main,-1,q);var b=new LiveCameraPostState(LivePostCameraRole.Inset,2,q);
            var gates=new LiveNativePostExtensionQuality(true,true,true,true,true,true,true,true,true);
            using(var ea=new LiveNativePostExtensionState(a,gates))using(var eb=new LiveNativePostExtensionState(b,gates))
            using(var ra=new LiveNativePostRenderer(a))using(var rb=new LiveNativePostRenderer(b))
            {
                ea.LogicalScreenSize=eb.LogicalScreenSize=new Vector2Int(1080,1920);
                ea.Chromatic.Enabled=eb.Chromatic.Enabled=true;ea.Chromatic.Power=eb.Chromatic.Power=1;
                ea.Chromatic.Red=new Vector2(.015f,.009f);eb.Chromatic.Blue=new Vector2(-.025f,.013f);
                ea.Exposure.Enabled=true;ea.Exposure.Parameter=new Vector4(.1f,-.02f,.2f,.04f);
                ra.BindExtensions(ea);rb.BindExtensions(eb);
                using(var cmd=new CommandBuffer())
                {
                    ra.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Source),new LivePostTarget(f.Depth,f.Viewport));
                    rb.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Second),new LivePostTarget(f.Depth,f.Viewport));Graphics.ExecuteCommandBuffer(cmd);
                }
                var expectedA=f.Read(f.Source);var expectedB=f.Read(f.Second);
                using(var cmd=new CommandBuffer())
                {
                    rb.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Second),new LivePostTarget(f.Depth,f.Viewport));
                    ra.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Source),new LivePostTarget(f.Depth,f.Viewport));Graphics.ExecuteCommandBuffer(cmd);
                }
                Compare(f.Read(f.Source),expectedA,.0001f,"main reversed");Compare(f.Read(f.Second),expectedB,.0001f,"inset reversed");
                Assert.That(ra.LastDraws.FindIndex(x=>x.StartsWith("ExtensionExposure")),Is.GreaterThan(ra.LastDraws.FindIndex(x=>x.StartsWith("ExtensionChromatic"))));
                ra.Dispose();rb.Dispose();Assert.That(ra.AllocatedTargetCount,Is.Zero);Assert.That(rb.MaterialCount,Is.Zero);
            }
        }
    }
    [Test]
    public void RainSplashCompositePreservesSceneColorAndBindsMaskToColorBuffer()
    {
        using(var f=new Fixture())
        {
            var q=new LivePostQuality(LiveGraphics3DQuality.Normal,false,false,false,false,false,false,false,false,false);
            var a=new LiveCameraPostState(LivePostCameraRole.Main,-1,q);
            var gates=new LiveNativePostExtensionQuality(false,false,false,false,false,false,false,false,true);
            using(var ea=new LiveNativePostExtensionState(a,gates))
            using(var ra=new LiveNativePostRenderer(a))
            {
                ea.LogicalScreenSize=new Vector2Int(1080,1920);
                ea.Edge=new LiveNativePostExtensionEdge{
                    Enabled=true,CharacterListMode=false,DownscaleFactor=2,RenderEvent=550,
                    OffsetScaleBase=1f,OffsetScaleExpand=1.01f,OffsetDirectionExpand=new Vector2(0,-.005f),
                    MinDepth=.9999f,MaxDepth=1f,MistColor=new Color(.68f,.80f,1f,1f),
                    MistDensity=1f,MistIntensity=.73f,MistPower=1f,MistBlur=1f,
                    SplashColor=Color.white,SplashThreshold=.5f,SplashBaseRatio=.5f,SplashDensity=1f,SplashIntensity=0f,SplashPower=0f
                };
                ra.BindExtensions(ea);
                using(var cmd=new CommandBuffer())
                {
                    // Render baseline with RainSplash off, then with RainSplash on (empty mask).
                    ea.Edge.Enabled=false;
                    ra.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Reference),new LivePostTarget(f.Depth,f.Viewport));
                    ea.Edge.Enabled=true;
                    ra.Render(cmd,f.Camera,new LivePostTarget(f.Color,f.Viewport),new LivePostTarget(f.Source),new LivePostTarget(f.Depth,f.Viewport));
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                Assert.That(ra.LastDraws,Does.Contain("ExtensionRainSplash/4"));
                // Empty edge mask must leave full-color scene untouched (guards against _MainTex/_ColorBuffer swap).
                Compare(f.Read(f.Source),f.Read(f.Reference),.01f,"RainSplash composite preserves scene color");
            }
        }
    }
    private static string NativePath(string family)
    {
        string root="assets/_gallop/resources/shader/3d/imageeffect/";
        return root+((family=="IndirectLightShafts" || family=="SunShaftsComposite" || family=="RainSplash")?"rich/":"")+family.ToLowerInvariant()+".shader";
    }
    private static void Bind(Material m,bool source,Fixture f,int branch)
    {
        var values=new Dictionary<string,Vector4>{
            ["_MainTex_ST"]=new Vector4(1,1,0,0),["_MainTex_TexelSize"]=new Vector4(1f/37,1f/53,37,53),["_ZBufferParams"]=LiveNativePostParameters.ZBuffer(f.Camera),["_GlobalMipBias"]=Vector4.zero,
            ["_OffsetColorX"]=new Vector4(.012f,-.019f,.031f,0),["_OffsetColorY"]=new Vector4(.023f,.017f,-.011f,0),["_Parameter"]=new Vector4(.7f,.15f,1.2f,-.03f),
            ["_DepthMask"]=new Vector4(.35f,0,0,0),["_UVScrollX"]=new Vector4(.07f,0,0,0),["_UVScrollY"]=new Vector4(-.13f,0,0,0),["_Power"]=new Vector4(.21f,0,0,0),["_DepthClip"]=new Vector4(.3f,0,0,0),
            ["_NoiseMatrix"]=new Vector4(.8f,-.6f,.6f,.8f),["_StrokeTiling"]=new Vector4(3,.17f,0,0),["_BlendAlpha"]=new Vector4(.4f,0,0,0),["_StrokeOffset"]=new Vector4(.021f,.016f,0,0),
            ["_CircleMaskOffset"]=new Vector4(.4f,.6f,0,0),["_CircleMaskSize"]=new Vector4(.7f,37f/53,0,0),["_CircleMaskStretchRatio"]=new Vector4(.8f,1.1f,0,0),["_CircleMaskInnerRatio"]=new Vector4(.4f,0,0,0),["_CircleMaskInnerEffect"]=new Vector4(.2f,0,0,0),["_CircleMaskMatrix"]=new Vector4(.6f,-.8f,.8f,.6f),
            ["_Angle"]=new Vector4(.1f,.3f,.6f,.8f),["_Offset"]=new Vector4(.05f,-.03f,.02f,.01f),["_Scale"]=new Vector4(.8f,1.1f,1.1f,1.1f),["_Alpha"]=new Vector4(.2f,.3f,.4f,.5f),["_Alpha2"]=new Vector4(.1f,.3f,.2f,.4f),["_MaskAlpha"]=new Vector4(.5f,.7f,.3f,.8f),
            ["_LensDistortion_Amount"]=new Vector4(branch==0?.7f:1.4f,1.1f,.95f,branch==0?40:-40),["_LensDistortion_CenterScale"]=new Vector4(.06f,-.04f,.9f,1.1f),["_DistortionArea"]=new Vector4(.4f,.6f,.7f,.9f),["_RotVolume"]=new Vector4(.4f,0,0,0),
            ["_MinLevel"]=new Vector4(.05f,.02f,.08f,0),["_MaxLevel"]=new Vector4(.91f,.88f,.94f,1),["_MaskMinLevel"]=new Vector4(.03f,.07f,.04f,0),["_MaskMaxLevel"]=new Vector4(.8f,.9f,.85f,1),
            ["_SunPosition"]=new Vector4(.43f,.61f,20,0),["_BlurRadius4"]=new Vector4(.003f,.003f,0,0),["_SunColor"]=new Vector4(.4f,.6f,.3f,.7f),["_CenterBrightness"]=new Vector4(1.3f,0,0,0),["_CenterMultiplex"]=new Vector4(.9f,0,0,0),["_BlackLevel"]=new Vector4(.12f,0,0,0),["_KomorebiRate"]=new Vector4(.2f,0,0,0),["_ColorLerpRate"]=new Vector4(.3f,0,0,0),["_ScreenColorPower"]=Vector4.one,["_EffectColorPower"]=Vector4.one,
            ["_MinDepthValue"]=new Vector4(.05f,0,0,0),["_MaxDepthValue"]=new Vector4(.6f,0,0,0),["_MistDensity"]=Vector4.one,["_MistScrollSpeed"]=new Vector4(.03f,.04f,0,0),["_MistPower"]=Vector4.one,["_OffsetDirectionBase"]=new Vector4(.01f,.02f,0,0),["_OffsetScaleBase"]=Vector4.one,["_OffsetDirectionExpand"]=new Vector4(.02f,-.01f,0,0),["_OffsetScaleExpand"]=Vector4.one,["_AppTime"]=new Vector4(.37f,0,0,0),["_AspectComp"]=new Vector4(1,.8f,0,0),["_MistBlurSize"]=Vector4.one,["_MistColor"]=new Vector4(.3f,.5f,.7f,.4f),["_MistIntensity"]=new Vector4(.3f,0,0,0),["_SplashColor"]=new Vector4(.7f,.3f,.5f,.6f),["_SplashScrollSpeed"]=new Vector4(.02f,.05f,0,0),["_SplashIntensity"]=new Vector4(.3f,0,0,0),["_SplashPower"]=new Vector4(.3f,0,0,0),["_SplashDensity"]=new Vector4(2,0,0,0),["_SplashThreshold"]=new Vector4(.1f,0,0,0),["_SplashBaseRatio"]=new Vector4(.4f,0,0,0)
        };
        var vectors=new HashSet<string>{"_MainTex_ST","_MainTex_TexelSize","_ZBufferParams","_GlobalMipBias","_OffsetColorX","_OffsetColorY","_Parameter","_NoiseMatrix","_StrokeTiling","_StrokeOffset","_CircleMaskOffset","_CircleMaskSize","_CircleMaskStretchRatio","_CircleMaskMatrix","_Angle","_Offset","_Scale","_Alpha","_Alpha2","_MaskAlpha","_LensDistortion_Amount","_LensDistortion_CenterScale","_DistortionArea","_MinLevel","_MaxLevel","_MaskMinLevel","_MaskMaxLevel","_SunPosition","_BlurRadius4","_SunColor","_MistScrollSpeed","_OffsetDirectionBase","_OffsetDirectionExpand","_AspectComp","_MistColor","_SplashColor","_SplashScrollSpeed"};
        foreach(var v in values){string n=source?LiveNativePostParameters.Uniform(v.Key):v.Key;if(source||vectors.Contains(v.Key))m.SetVector(n,v.Value);else m.SetFloat(n,v.Value.x);}
        m.SetInteger(source ? "N_BlendMode" : "_BlendMode", branch);
        foreach (string n in new[] { "_IsSplashOuter", "_IsSplashInner" })
        {
            if (source) m.SetInteger(LiveNativePostParameters.Uniform(n), branch % 2);
            else m.SetFloat(n, branch % 2);
        }
        foreach(string n in new[]{"_MainTex","_SecondTex","_MaskTex","_ShaftsTex1","_ShaftsTex2","_ShaftsTex3","_ShaftsTex4","_ShaftsTex5","_CurveTex","_ColorBuffer","_MistNoiseTex","_SplashNoiseTex"})
        {string name=source?LiveNativePostParameters.Uniform(n):n;m.SetTexture(name,f.Pattern);if(source){m.SetVector(name+"_LiveST",new Vector4(1,1,0,0));m.SetVector(name+"_LiveTexel",Vector4.zero);}}
        m.SetTexture(source?"N_CameraDepthTexture":"_CameraDepthTexture",f.Depth);
        if(source){m.SetVector("N_CameraDepthTexture_LiveST",new Vector4(1,1,0,0));m.SetVector("N_CameraDepthTexture_LiveTexel",Vector4.zero);}
    }
    private static void Compare(Color[] actual,Color[] expected,float tolerance,string label)
    {
        float maximum=0;for(int i=0;i<actual.Length;i++)for(int c=0;c<4;c++){Assert.That(float.IsNaN(actual[i][c])||float.IsInfinity(actual[i][c]),Is.False,label);maximum=Mathf.Max(maximum,Mathf.Abs(actual[i][c]-expected[i][c]));}
        Assert.That(maximum,Is.LessThanOrEqualTo(tolerance),label+" maximum RGBA error");
    }
    private sealed class Fixture:IDisposable
    {
        private readonly List<Object> _objects=new List<Object>();
        public readonly RectInt Viewport=new RectInt(5,7,37,53);
        public readonly Camera Camera;
        public readonly RenderTexture Color,Depth,Reference,Source,Second;
        public readonly Texture2D Pattern;
        public Fixture()
        {
            Camera=Own(new GameObject("Extension GPU camera",typeof(Camera))).GetComponent<Camera>();Camera.enabled=false;Camera.nearClipPlane=1;Camera.farClipPlane=101;Camera.aspect=37f/53;
            Color=Target(47,67);Depth=Own(new RenderTexture(47,67,24,RenderTextureFormat.Depth));Depth.Create();Reference=Target(37,53);Source=Target(37,53);Second=Target(37,53);
            Pattern=Own(new Texture2D(47,67,TextureFormat.RGBAFloat,false,true));var pixels=new Color[47*67];for(int y=0;y<67;y++)for(int x=0;x<47;x++)pixels[y*47+x]=new Color(.03f+.7f*x/47,.07f+.6f*y/67,((x+y*2)%7)*.11f,.31f+.4f*y/67);Pattern.SetPixels(pixels);Pattern.Apply();Pattern.filterMode=FilterMode.Bilinear;Pattern.wrapMode=TextureWrapMode.Clamp;
            var shader=Shader.Find("Hidden/Gallop/Tests/LivePostAsymmetricDepth");Assert.That(shader,Is.Not.Null);var material=Own(new Material(shader));
            using(var cmd=new CommandBuffer()){cmd.SetRenderTarget(Color,Depth);cmd.ClearRenderTarget(true,true,UnityEngine.Color.magenta);cmd.SetViewport(new Rect(Viewport.x,Viewport.y,Viewport.width,Viewport.height));var p=new MaterialPropertyBlock();p.SetVector("_ZBufferParams",LiveNativePostParameters.ZBuffer(Camera));CoreUtils.DrawFullScreen(cmd,material,p,0);Graphics.ExecuteCommandBuffer(cmd);}
        }
        private T Own<T>(T v)where T:Object{_objects.Add(v);v.hideFlags=HideFlags.HideAndDontSave;return v;}
        private RenderTexture Target(int w,int h){var t=Own(new RenderTexture(w,h,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear));t.Create();t.filterMode=FilterMode.Bilinear;return t;}
        public void Draw(Material m,bool source,int pass,RenderTexture target)
        {
            // RGB-only native passes retain destination alpha. Seed BOTH destinations equally;
            // otherwise undefined temporary alpha, not shader parity, dominates the comparison.
            using(var clear=new CommandBuffer()){clear.SetRenderTarget(target);clear.ClearRenderTarget(false,true,new Color(.11f,.19f,.31f,.43f));Graphics.ExecuteCommandBuffer(clear);}
            if(!source){Graphics.Blit(Pattern,target,m,pass);return;}
            using(var cmd=new CommandBuffer()){cmd.SetRenderTarget(target);CoreUtils.DrawFullScreen(cmd,m,null,pass);Graphics.ExecuteCommandBuffer(cmd);}
        }
        public void Geometry(Material a,Material b,int pass)
        {
            var mesh=Own(new Mesh());mesh.vertices=new[]{new Vector3(-.7f,-.4f,0),new Vector3(.6f,-.2f,0),new Vector3(-.1f,.8f,0)};mesh.triangles=new[]{0,1,2};
            foreach(var pair in new[]{Tuple.Create(a,Reference),Tuple.Create(b,Source)})using(var cmd=new CommandBuffer()){cmd.SetRenderTarget(pair.Item2);cmd.ClearRenderTarget(false,true,UnityEngine.Color.black);cmd.SetViewProjectionMatrices(Matrix4x4.identity,Matrix4x4.identity);cmd.DrawMesh(mesh,Matrix4x4.identity,pair.Item1,0,pass);Graphics.ExecuteCommandBuffer(cmd);}
            Compare(Read(Source),Read(Reference),.0001f,"RainSplash native geometry pass5");
        }
        public Color[] Read(RenderTexture target){var old=RenderTexture.active;var t=new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true);try{RenderTexture.active=target;t.ReadPixels(new Rect(0,0,target.width,target.height),0,0);t.Apply();return t.GetPixels();}finally{RenderTexture.active=old;Object.DestroyImmediate(t);}}
        public void Dispose(){for(int i=_objects.Count-1;i>=0;i--){if(_objects[i]is RenderTexture t)t.Release();Object.DestroyImmediate(_objects[i]);}}
    }
}
