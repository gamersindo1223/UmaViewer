using System;
using System.Collections;
using System.IO;
using System.Linq;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public sealed class LiveMonitorNativeGpuTests
{
    private sealed class NativeShaders : IDisposable
    {
        private AssetBundle bundle;
        private bool owns;
        public NativeShaders()
        {
            // Reference-only native bytes; never installed as the production monitor shader.
            string path = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE");
            if (string.IsNullOrEmpty(path)) path = "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
            if (!File.Exists(path)) Assert.Ignore("Native shader bundle unavailable; native parity is UNVERIFIED.");
            bundle = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => b.name == "shader.a");
            if (bundle == null) { bundle = AssetBundle.LoadFromFile(path); owns = true; }
            Assert.That(bundle, Is.Not.Null, "Native DXBC bundle did not import.");
        }
        public Shader Load(string filename)
        {
            var shader = bundle.LoadAsset<Shader>("assets/_gallop/resources/shader/3d/"+filename+".shader");
            Assert.That(shader,Is.Not.Null,"native "+filename); Assert.That(shader.isSupported,Is.True);return shader;
        }
        public void Dispose() {if(owns&&bundle!=null)bundle.Unload(true);bundle=null;}
    }
    [UnityTest]
    public IEnumerator ProductionMonitorVariantsMatchNativeShadersOnAsymmetricMoviesAndRealDepth()
    {
        using(var native = new NativeShaders())
        using(var fixture = new LiveMonitorGpuFixture())
        {
            yield return null;
            var camera=fixture.Camera("monitor native reference");camera.aspect=1;
            var target=fixture.Target(63,79);
            var atlas=fixture.Pattern(32,16);var filter=fixture.Pattern(8,8);var fade=fixture.Pattern(16,32);var overlay=fixture.Pattern(8,16);
            var pairs=new[]{
                ("live/stage/stagemonitor","UmaViewer/Live/Monitor"),
                ("live/stage/stagemonitoradditive","UmaViewer/Live/MonitorAdditive"),
                ("live/stage/stagemonitorblendtransparent","UmaViewer/Live/StageMonitorBlendTransparent"),
                ("live/stage/stagemonitoradditiveprojector","UmaViewer/Live/MonitorAdditiveProjector"),
                ("live/stage/stagemonitorblendprojectortransparent","UmaViewer/Live/StageMonitorBlendProjectorTransparent"),
                ("live/stage/stagemonitoroverlayglayalpha","UmaViewer/Live/MonitorOverlayGlayAlpha")};
            var background=fixture.MonitorMaterial(fade);var plane=fixture.Quad(background,new Vector3(0,0,6),new Vector2(4,4));
            var foreground=fixture.Quad(background,new Vector3(.18f,-.12f,3),new Vector2(1.2f,1.1f));
            foreach(var pair in pairs)
            {
                var original=fixture.Own(new Material(native.Load(pair.Item1)));
                var portShader=Shader.Find(pair.Item2);Assert.That(portShader,Is.Not.Null);Assert.That(portShader.isSupported,Is.True);
                var port=fixture.Own(new Material(portShader));
                foreach(var material in new[]{original,port})
                {
                    material.SetTexture("_MainTex",atlas);material.SetTextureScale("_MainTex",new Vector2(.43f,.82f));material.SetTextureOffset("_MainTex",new Vector2(.17f,.09f));
                    material.SetTexture("_FadeTex",fade);material.SetTextureScale("_FadeTex",new Vector2(.8f,.6f));material.SetTextureOffset("_FadeTex",new Vector2(.1f,.25f));
                    material.SetTexture("_FilterTex",filter);material.SetTextureScale("_FilterTex",new Vector2(1.7f,.7f));
                    material.SetVector("_UVAdjust",new Vector4(.7f,.6f,.12f,.18f));material.SetFloat("_Alpha",.35f);
                    material.SetColor("_BaseColor",new Color(.13f,.31f,.19f,.6f));material.SetColor("_ColorFade",new Color(.23f,.07f,.43f,.7f));
                    if(material.HasProperty("_OverlayTex")){material.SetTexture("_OverlayTex",overlay);material.SetTextureOffset("_OverlayTex",new Vector2(.2f,.1f));}
                    if(material.HasProperty("_SrcBlend")){material.SetFloat("_SrcBlend",5);material.SetFloat("_DstBlend",10);}
                }
                foreground.sharedMaterial=original;var reference=fixture.Render(camera,target);
                foreground.sharedMaterial=port;var actual=fixture.Render(camera,target);
                LiveMonitorGpuFixture.AssertImages(actual,reference,.004f);
                Assert.That(actual.Select(p=>p.r).Max()-actual.Select(p=>p.r).Min(),Is.GreaterThan(.1f),pair.Item1+" must draw nonuniform pixels, not merely compile");
                Assert.That(port.passCount,Is.EqualTo(original.passCount),pair.Item1+" native pass count");
                // Repeat original after the port to establish GPU/render-history noise.
                foreground.sharedMaterial=original;LiveMonitorGpuFixture.AssertImages(fixture.Render(camera,target),reference,.0002f);
            }
            foreground.sharedMaterial=background;
            Assert.That(plane.transform.position.z,Is.Not.EqualTo(foreground.transform.position.z),"Real geometry has distinct depths.");
        }
    }
    [Test]
    public void NativeFinalAndOneShotShaderDrawsMatchProductionPassesIncludingDestinationAlpha()
    {
        LiveMonitorGpuFixture.RequireGpu();
        using(var native=new NativeShaders())
        {
            var source=new Texture2D(17,23,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Point};
            var target=new RenderTexture(17,23,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);target.Create();
            var reference=new RenderTexture(17,23,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);reference.Create();
            var port=new Material(Shader.Find("Hidden/Gallop/MultiCameraFinalComposite"));
            var normal=new Material(native.Load("multicamera/multicamerafinalcomposite"));
            var single=new Material(native.Load("multicamera/multicameraoneshotfade"));
            try
            {
                var colors=new Color[17*23];for(int y=0;y<23;y++)for(int x=0;x<17;x++)colors[y*17+x]=new Color(x/18f,y/24f,.2f+(x+y)%4*.1f,(x+1)/18f);
                source.SetPixels(colors);source.Apply();
                for(int pass=0;pass<2;pass++)
                {
                    var material=pass==0?normal:single;material.SetFloat("_FadeValue",.37f);
                    var active=RenderTexture.active;
                    try
                    {
                        RenderTexture.active=reference;GL.Clear(false,true,new Color(.1f,.2f,.3f,.63f));
                        Graphics.Blit(source,reference,material,0);
                        using(var command=new CommandBuffer())
                        {
                            command.SetRenderTarget(target);command.ClearRenderTarget(false,true,new Color(.1f,.2f,.3f,.63f));
                            var props=new MaterialPropertyBlock();props.SetFloat("_FadeValue",.37f);
                            LiveMonitorImageCopy.Record(command,new LiveMonitorImageView(source,new Vector2Int(17,23),new Vector4(1,1,0,0)),target,new Rect(0,0,17,23),port,pass,props);
                            Graphics.ExecuteCommandBuffer(command);
                        }
                    }
                    finally{RenderTexture.active=active;}
                    LiveMonitorGpuFixture.AssertImages(LiveMonitorGpuFixture.Read(target),LiveMonitorGpuFixture.Read(reference),.001f);
                }
            }
            finally
            {target.Release();reference.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(reference);Object.DestroyImmediate(source);Object.DestroyImmediate(port);Object.DestroyImmediate(normal);Object.DestroyImmediate(single);}
        }
    }
}
