using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public sealed class LivePostExclusionGpuTests
{
    [Test]
    public void TransmittedLightMaskUsesNativeSourceSpecialPassAlphaAndRealDepth()
    {
        Assert.That(SystemInfo.graphicsDeviceType,Is.Not.EqualTo(GraphicsDeviceType.Null));
        string path=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_POST_SHADER_BUNDLE") ?? "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        using(var file=File.OpenRead(path))using(var sha=SHA256.Create())Assert.That(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant(),Is.EqualTo("7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3"));
        var bundle=AssetBundle.LoadFromFile(path);var owned=new List<Object>();
        T Own<T>(T value)where T:Object{owned.Add(value);return value;}
        var originalActive=RenderTexture.active;
        try
        {
            var camera=Own(new GameObject("Native mask camera",typeof(Camera))).GetComponent<Camera>();camera.enabled=false;camera.nearClipPlane=1;camera.farClipPlane=101;camera.cullingMask=-1;
            var color=Own(new RenderTexture(37,53,0,RenderTextureFormat.ARGBFloat));var depth=Own(new RenderTexture(37,53,24,RenderTextureFormat.Depth));
            var expected=Own(new RenderTexture(37,53,0,RenderTextureFormat.ARGBFloat));var actual=Own(new RenderTexture(37,53,0,RenderTextureFormat.ARGBFloat));
            color.Create();depth.Create();expected.Create();actual.Create();
            var fill=Own(new Material(Shader.Find("Hidden/Gallop/Tests/LivePostAsymmetricDepth")));
            using(var cmd=new CommandBuffer()){cmd.SetRenderTarget(color,depth);cmd.ClearRenderTarget(true,true,Color.magenta);var block=new MaterialPropertyBlock();block.SetVector("_ZBufferParams",LiveNativePostParameters.ZBuffer(camera));CoreUtils.DrawFullScreen(cmd,fill,block,0);Graphics.ExecuteCommandBuffer(cmd);}
            string asset="assets/_gallop/resources/shader/3d/live/stage/stagetransmittedlightmask.shader";
            var reference=Own(new Material(bundle.LoadAsset<Shader>(asset)));
            var port=Own(new Material(Resources.Load<Shader>("LiveStageShaders/Gallop__3D__Live__Stage__StageTransmittedLightMask")));
            var texture=Own(new Texture2D(2,2,TextureFormat.RGBAFloat,false,true));texture.SetPixels(new[]{new Color(.2f,.5f,.7f,.3f),new Color(.8f,.1f,.3f,.7f),new Color(.6f,.8f,.2f,.5f),new Color(.1f,.2f,.9f,.9f)});texture.Apply();
            foreach(var m in new[]{reference,port}){m.SetTexture("_MainTex",texture);m.SetFloat("_TransmittedLightMaskScale",.73f);}
            var go=Own(new GameObject("Authored transmitted mask",typeof(MeshFilter),typeof(MeshRenderer)));var mesh=Own(new Mesh());
            mesh.vertices=new[]{new Vector3(-.9f,-.7f,.3f),new Vector3(.8f,-.5f,.3f),new Vector3(-.2f,.9f,.3f)};mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.up};mesh.triangles=new[]{0,2,1};mesh.RecalculateBounds();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=port;
            using(var cmd=new CommandBuffer())
            {
                cmd.SetViewProjectionMatrices(Matrix4x4.identity,Matrix4x4.identity);
                cmd.SetRenderTarget(expected,depth);cmd.ClearRenderTarget(false,true,Color.black);cmd.DrawRenderer(renderer,reference,0,reference.FindPass("TransmittedLightMask"));
                // Production dispatch selects actual source port pass; no replacement silhouettes.
                camera.projectionMatrix=Matrix4x4.identity;camera.worldToCameraMatrix=Matrix4x4.identity;
                LiveNativePostExtensionMask.Record(cmd,camera,new LivePostTarget(actual),depth,new[]{renderer},(_,__)=>reference);
                Graphics.ExecuteCommandBuffer(cmd);
            }
            Color[] Read(RenderTexture target){RenderTexture.active=target;var t=Own(new Texture2D(37,53,TextureFormat.RGBAFloat,false,true));t.ReadPixels(new Rect(0,0,37,53),0,0);t.Apply();return t.GetPixels();}
            var a=Read(actual);var b=Read(expected);float error=0;for(int i=0;i<a.Length;i++)for(int c=0;c<4;c++)error=Mathf.Max(error,Mathf.Abs(a[i][c]-b[i][c]));
            Assert.That(error,Is.LessThan(.003f),"native special pass RGBA/depth equivalence");
        }
        finally{RenderTexture.active=originalActive;for(int i=owned.Count-1;i>=0;i--){if(owned[i]is RenderTexture rt)rt.Release();Object.DestroyImmediate(owned[i]);}bundle.Unload(false);}
    }
    [Test]
    public void PreCorrectionCannotBeFakedByAnExclusionTextureAndRequiresCurrentNativeReceipt()
    {
        var go=new GameObject("Pre correction GPU",typeof(Camera));var source=new RenderTexture(13,19,0);var destination=new RenderTexture(13,19,0);source.Create();destination.Create();
        try
        {
            var quality=new LivePostQuality(LiveGraphics3DQuality.Normal,false,false,false,false,false,false,false,false,true);
            var state=new LiveCameraPostState(LivePostCameraRole.Main,-1,quality);state.PreColorCorrection.Enabled=true;state.PreColorCorrection.ExcludeCharacters=1;state.PreColorCorrection.ExclusionMask=Texture2D.whiteTexture;
            using(var renderer=new LiveNativePostRenderer(state))using(var cmd=new CommandBuffer())
                Assert.Throws<InvalidOperationException>(()=>renderer.Render(cmd,go.GetComponent<Camera>(),new LivePostTarget(source),new LivePostTarget(destination)));
        }
        finally{source.Release();destination.Release();Object.DestroyImmediate(source);Object.DestroyImmediate(destination);Object.DestroyImmediate(go);}
    }
}
