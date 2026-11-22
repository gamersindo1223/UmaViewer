using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public sealed class ProjectedNativeShaderGpuTests
{
    [TestCase("NativeStageProjectorBlend","Gallop/3D/Live/Stage/StageProjectorBlend")]
    [TestCase("NativeStageProjectorBlendVertexAlpha","Gallop/3D/Live/Stage/StageProjectorBlendVertexAlpha")]
    [TestCase("NativeStageProjectorBlendAnimVertexAlpha","Gallop/3D/Live/Stage/StageProjectorBlendAnimVertexAlpha")]
    [TestCase("NativeProjector","Hidden/Gallop/3D/Live/Stage/Projector")]
    [TestCase("NativeProjectorVertexAlpha","Hidden/Gallop/3D/Live/Stage/ProjectorVertexAlpha")]
    [TestCase("NativeProjectorAnimVertexAlpha","Hidden/Gallop/3D/Live/Stage/ProjectorAnimVertexAlpha")]
    [TestCase("NativeAddProjector","Gallop/3D/MirrorAndShadow/AddProjector")]
    [TestCase("NativeMulProjector","Gallop/3D/MirrorAndShadow/MulProjector")]
    [TestCase("NativeBlendProjector","Gallop/3D/MirrorAndShadow/BlendProjector")]
    [TestCase("NativeCutoffAddProjector","Gallop/3D/MirrorAndShadow/CutoffAddProjector")]
    [TestCase("NativeCutoffMulProjector","Gallop/3D/MirrorAndShadow/CutoffMulProjector")]
    [TestCase("NativeCutoffBlendProjector","Gallop/3D/MirrorAndShadow/CutoffBlendProjector")]
    [TestCase("NativeMirrorBallProjector","Gallop/3D/MirrorAndShadow/MirrorBallProjector")]
    [TestCase("NativeLaser","Gallop/3D/Live/Stage/Laser")]
    [TestCase("NativeStageBeamLight","Gallop/3D/Live/Stage/StageBeamLight")]
    [TestCase("NativeStageBeamLightFadeout","Gallop/3D/Live/Stage/StageBeamLightFadeout")]
    [TestCase("NativeStageBeamLightCutoff","Gallop/3D/Live/Stage/StageBeamLightCutoff")]
    public void ProductionPassesMatchNativeReferenceOnRealNonuniformGeometry(string file,string nativeName)
    {
        if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Direct3D11)Assert.Ignore("Native shader DXBC references require D3D11.");
        using(var f=new Fixture(nativeName,file))
        {
            Assert.That(f.Source.passCount,Is.EqualTo(f.Native.passCount));
            for(int pass=0;pass<f.Source.passCount;pass++)
            {
                var expected=f.Render(f.Native,pass);var actual=f.Render(f.Source,pass);
                float max=0;for(int i=0;i<actual.Length;i++)for(int c=0;c<4;c++)max=Mathf.Max(max,Mathf.Abs(actual[i][c]-expected[i][c]));
                Assert.That(max,Is.LessThan(.003f),nativeName+" pass"+pass+" native/source maximum RGBA error");
                if(pass==0)Assert.That(expected.Count(p=>Mathf.Abs(p.r-.13f)>.001f||Mathf.Abs(p.g-.27f)>.001f||Mathf.Abs(p.b-.38f)>.001f),Is.GreaterThan(8),"Reference draw must not be blank.");
            }
        }
    }
    private sealed class Fixture:IDisposable
    {
        private readonly List<Object> objects=new List<Object>();
        private readonly AssetBundle bundle;
        private readonly bool ownsBundle;
        private readonly Mesh mesh;
        private readonly Texture2D read;
        private readonly RenderTexture target;
        public readonly Material Native,Source;
        public Fixture(string nativeName,string file)
        {
            try
            {
            string path=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE");if(string.IsNullOrEmpty(path))path="D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
            if(!File.Exists(path))Assert.Ignore("Missing native shader bundle; source parity remains unverified.");
            bundle=AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b=>b.GetAllAssetNames().Any(n=>n.IndexOf("bglensflare",StringComparison.OrdinalIgnoreCase)>=0));
            if(bundle==null){bundle=AssetBundle.LoadFromFile(path);ownsBundle=true;}
            Assert.That(bundle,Is.Not.Null);
            Native=Keep(new Material(bundle.LoadAllAssets<Shader>().Single(s=>s.name==nativeName)));
            var shader=Resources.Load<Shader>("RenderPipeline/"+file);Assert.That(shader,Is.Not.Null);Source=Keep(new Material(shader));
            Assert.That(Native.shader.isSupported,Is.True);Assert.That(Source.shader.isSupported,Is.True);
            var tex=Keep(new Texture2D(7,5,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp});
            var pixels=new Color[35];for(int y=0;y<5;y++)for(int x=0;x<7;x++)pixels[y*7+x]=new Color(.1f+x*.11f,.13f+y*.16f,.2f+(x*y%5)*.12f,.3f+(x%3)*.2f);tex.SetPixels(pixels);tex.Apply();
            foreach(var m in new[]{Native,Source})
            {
                foreach(string p in new[]{"_MainTex","_LightTex","_AnimationTex","_NoiseTex","_CutoffTex"})if(m.HasProperty(p))m.SetTexture(p,tex);
                Color(m,"_Color",new Color(.3f,.4f,.5f,.7f));Color(m,"_SecondColor",new Color(.1f,.2f,.3f,.4f));
                Color(m,"_ProjectorMulColor0",new Color(.4f,.6f,.3f,.7f));Color(m,"_MulColor0",new Color(.4f,.6f,.3f,.7f));Color(m,"_MulColor1",new Color(.3f,.2f,.7f,.6f));
                Float(m,"_ColorPower",.4f);Float(m,"_ProjectorColorPower",.6f);Float(m,"_RandomValue",.7f);Float(m,"_AppTime",.37f);
                Float(m,"_FadeoutHeightStart",.9f);Float(m,"_FadeoutHeightEnd",-.9f);Float(m,"_FadeoutHeightLength",1.8f);Float(m,"_CutoffHeight",-.9f);
                Float(m,"_Cutoff",.12f);if(m.HasProperty("_CutoffType"))m.SetInt("_CutoffType",2);
                m.SetVector("_MirrorBallScale",Vector3.one);m.SetVector("_MirrorBallPosWS",new Vector3(1,2,1));m.SetVector("_MirrorBallRotateAxis",new Vector3(.1f,1,.3f));
                Float(m,"_MirrorBallRotateValue",.35f);Float(m,"_MirrorBallFallOffPower",2);Float(m,"_MirrorBallProjectionRadius",20);
                m.SetVector("_MirrorBallUVScale",new Vector4(1,1,0,0));m.SetVector("_MirrorBallUVOffset",new Vector4(.1f,.2f,0,0));
                m.SetVector("_UVAdjust",new Vector4(.4f,.3f,.1f,.2f));
            }
            // Asymmetric trapezoid with genuine varying depth and vertex alpha, not uniform clears.
            mesh=Keep(new Mesh());mesh.vertices=new[]{new Vector3(-.75f,-.8f,2),new Vector3(-.6f,.8f,3),new Vector3(.85f,.7f,4),new Vector3(.65f,-.65f,2.5f)};
            mesh.uv=new[]{new Vector2(.05f,.1f),new Vector2(.1f,.95f),new Vector2(.9f,.85f),new Vector2(.8f,.05f)};
            mesh.uv3=mesh.uv;mesh.colors=new[]{new Color(.2f,.3f,.4f,.15f),new Color(.8f,.4f,.2f,.6f),new Color(.3f,.9f,.5f,.85f),new Color(.7f,.2f,.8f,.35f)};
            mesh.normals=Enumerable.Repeat(Vector3.back,4).ToArray();mesh.tangents=Enumerable.Repeat(new Vector4(0,1,0,1),4).ToArray();mesh.SetTriangles(new[]{0,1,2,0,2,3},0);
            target=Keep(new RenderTexture(83,61,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear));target.Create();read=Keep(new Texture2D(83,61,TextureFormat.RGBAFloat,false,true));
            }
            catch { Dispose(); throw; }
        }
        private T Keep<T>(T value)where T:Object{objects.Add(value);return value;}
        static void Float(Material m,string n,float v){if(m.HasProperty(n))m.SetFloat(n,v);}static void Color(Material m,string n,Color v){if(m.HasProperty(n))m.SetColor(n,v);}
        public Color[] Render(Material material,int pass)
        {
            var previous=RenderTexture.active;
            try
            {
                using(var cmd=new CommandBuffer())
                {
                    cmd.SetRenderTarget(target);cmd.ClearRenderTarget(true,true,new Color(.13f,.27f,.38f,.61f));cmd.SetViewport(new Rect(5,7,71,47));
                    cmd.SetViewProjectionMatrices(Matrix4x4.Scale(new Vector3(1,1,-1)),Matrix4x4.Ortho(-1,1,-1,1,.1f,10));
                    cmd.SetGlobalVector("_WorldSpaceCameraPos",Vector4.zero);cmd.SetGlobalVector("_GlobalMipBias",Vector4.zero);
                    var p=new NativeProjectorMatrices(true,1,.1f,10,60,1,Vector3.zero,Quaternion.identity);
                    cmd.SetGlobalMatrix("unity_Projector",p.Projection);cmd.SetGlobalMatrix("unity_ProjectorClip",p.Clipping);
                    cmd.DrawMesh(mesh,Matrix4x4.identity,material,0,pass);Graphics.ExecuteCommandBuffer(cmd);
                }
                RenderTexture.active=target;read.ReadPixels(new Rect(0,0,83,61),0,0);read.Apply();return read.GetPixels();
            }
            finally{RenderTexture.active=previous;}
        }
        public void Dispose(){foreach(var obj in objects){if(obj is RenderTexture rt)rt.Release();Object.DestroyImmediate(obj);}if(ownsBundle&&bundle!=null)bundle.Unload(true);}
    }
}
