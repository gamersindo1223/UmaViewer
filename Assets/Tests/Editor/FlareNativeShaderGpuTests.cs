using System;
using System.IO;
using System.Linq;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Native reference shaders are loaded directly from the installed captured shader bundle,
// never used as production source. A missing external reference is a real acceptance gap.
public sealed class FlareNativeShaderGpuTests
{
    [TestCase(false,73,51)]
    [TestCase(true,73,51)]
    [TestCase(false,45,79)]
    [TestCase(true,45,79)]
    public void SourceFlareMatchesNativeBytecodeWithAsymmetricAtlasAndNonOriginViewport(bool instanced,int width,int height)
    {
        if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Direct3D11)Assert.Ignore("Native DXBC reference requires D3D11.");
        if(instanced&&!SystemInfo.supportsInstancing)Assert.Ignore("Native instancing reference requires instancing support.");
        string path=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_SHADER_BUNDLE");
        if(string.IsNullOrEmpty(path))path="D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        if(!File.Exists(path))Assert.Ignore("Native shader bundle is unavailable; pixel parity NOT verified.");
        AssetBundle bundle=null;bool ownsBundle=false;Material native=null,source=null;Mesh mesh=null;Texture2D atlas=null,readback=null;RenderTexture a=null,b=null;
        var previous=RenderTexture.active;
        try
        {
            bundle=AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(bd=>bd.GetAllAssetNames().Any(n=>n.IndexOf("bglensflare",StringComparison.OrdinalIgnoreCase)>=0));
            if(bundle==null){bundle=AssetBundle.LoadFromFile(path);ownsBundle=true;}Assert.That(bundle,Is.Not.Null);
            var nativeShader=bundle.LoadAllAssets<Shader>().Single(x=>x.name=="Gallop/3D/Bg/LensFlare");
            var sourceShader=Resources.Load<Shader>("RenderPipeline/NativeLensFlare");Assert.That(sourceShader,Is.Not.Null);
            Assert.That(sourceShader.isSupported,Is.True);Assert.That(nativeShader.isSupported,Is.True);
            native=new Material(nativeShader){enableInstancing=instanced};source=new Material(sourceShader){enableInstancing=instanced};
            atlas=new Texture2D(13,9,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[117];for(int y=0;y<9;y++)for(int x=0;x<13;x++)pixels[y*13+x]=new Color(x/12f,y/8f,((x+3*y)%7)/7f,.2f+x/20f);
            atlas.SetPixels(pixels);atlas.Apply();
            mesh=new Mesh();mesh.vertices=new Vector3[4];mesh.SetTriangles(NativeFlareGeometry.Topology,0,false);
            a=Target(width,height);b=Target(width,height);readback=new Texture2D(width,height,TextureFormat.RGBAFloat,false,true);
            Rect viewport=new Rect(3,5,width-11,height-13);
            using(var cmd=new CommandBuffer())
            {
                cmd.SetGlobalVector("_GlobalMipBias",Vector4.zero);
                Draw(cmd,a,native,mesh,atlas,viewport,instanced);
                Draw(cmd,b,source,mesh,atlas,viewport,instanced);
                Graphics.ExecuteCommandBuffer(cmd);
            }
            var expected=Read(a,readback);var actual=Read(b,readback);
            float max=0;int changed=0;
            for(int i=0;i<actual.Length;i++)
            {
                for(int c=0;c<4;c++)max=Mathf.Max(max,Mathf.Abs(actual[i][c]-expected[i][c]));
                if(expected[i].r>.1251f||expected[i].g>.2501f||expected[i].b>.3751f)changed++;
            }
            Assert.That(changed,Is.GreaterThan(30),"A zero-area draw cannot establish parity.");
            Assert.That(max,Is.LessThan(.0005f),"Source vs native maximum RGBA error");
            Assert.That(actual[0].a,Is.EqualTo(.6f).Within(.0001),"ColorMask RGB preserves alpha and outside viewport.");
        }
        finally
        {
            RenderTexture.active=previous;
            if(a!=null){a.Release();Object.DestroyImmediate(a);}if(b!=null){b.Release();Object.DestroyImmediate(b);}
            Object.DestroyImmediate(native);Object.DestroyImmediate(source);Object.DestroyImmediate(mesh);Object.DestroyImmediate(atlas);Object.DestroyImmediate(readback);
            if(ownsBundle&&bundle!=null)bundle.Unload(true);
        }
    }
    private static RenderTexture Target(int w,int h){var r=new RenderTexture(w,h,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);r.Create();return r;}
    private static Color[] Read(RenderTexture r,Texture2D read){RenderTexture.active=r;read.ReadPixels(new Rect(0,0,r.width,r.height),0,0);read.Apply();return read.GetPixels();}
    private static void Draw(CommandBuffer cmd,RenderTexture target,Material material,Mesh mesh,Texture atlas,Rect viewport,bool instanced)
    {
        cmd.SetRenderTarget(target);cmd.ClearRenderTarget(true,true,new Color(.125f,.25f,.375f,.6f));cmd.SetViewport(viewport);
        cmd.SetViewProjectionMatrices(Matrix4x4.identity,Matrix4x4.Ortho(-1,1,-1,1,.1f,20));
        var props=new MaterialPropertyBlock();props.SetTexture("_MainTex",atlas);props.SetVector("_MainTex_ST",new Vector4(1,1,0,0));
        var colors=new[]{new Vector4(.3f,.6f,.9f,.2f),new Vector4(.8f,.2f,.4f,.9f)};
        var sizes=new[]{new Vector4(-.3f,-.5f,0,0),new Vector4(.25f,-.17f,0,0)};
        var uv=new[]{new Vector4(.03f,.97f,.91f,.07f),new Vector4(.2f,.8f,.7f,.1f)};
        var matrices=new[]{Matrix4x4.Translate(new Vector3(-.23f,.1f,-3)),Matrix4x4.Translate(new Vector3(.4f,-.25f,-7))};
        if(instanced){props.SetVectorArray("_Color",colors);props.SetVectorArray("_UV",uv);props.SetVectorArray("_Size",sizes);cmd.DrawMeshInstanced(mesh,0,material,0,matrices,2,props);}
        else for(int i=0;i<2;i++){props.SetVector("_Color",colors[i]);props.SetVector("_UV",uv[i]);props.SetVector("_Size",sizes[i]);cmd.DrawMesh(mesh,matrices[i],material,0,0,props);}
    }
}
