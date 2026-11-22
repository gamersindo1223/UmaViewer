using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Full-screen transport for the native Blit-style reflection kernels. Pixel arithmetic
    // remains the pinned source shader. The property block snapshots each queued foot stamp.
    // Owned mesh lifetime is explicit; no static hidden engine objects survive the session.
    public sealed class LiveNativeReflectionBlit : IDisposable
    {
        Mesh mesh;
        public LiveNativeReflectionBlit()
        {
            mesh = new Mesh { name = "Native reflection full-screen quad", hideFlags = HideFlags.HideAndDontSave };
            mesh.vertices = new[] { new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0) };
            mesh.uv = new[] { new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0) };
            mesh.triangles = new[] {0,1,2,0,2,3}; mesh.UploadMeshData(true);
        }
        public void Draw(CommandBuffer command, Texture source, RenderTargetIdentifier target,
            int width,int height,Material material,int pass,MaterialPropertyBlock properties,
            Matrix4x4 restoreView,Matrix4x4 restoreProjection)
        {
            if(mesh==null)throw new ObjectDisposedException(nameof(LiveNativeReflectionBlit));
            if(command==null || material==null || properties==null)throw new ArgumentNullException("Native blit inputs");
            if(width<=0 || height<=0)throw new ArgumentOutOfRangeException(nameof(width));
            properties.SetTexture("_MainTex",source);
            if(source!=null)properties.SetVector("_MainTex_TexelSize",new Vector4(1f/source.width,1f/source.height,source.width,source.height));
            command.SetRenderTarget(target);command.SetViewport(new Rect(0,0,width,height));
            command.SetViewProjectionMatrices(Matrix4x4.identity,Matrix4x4.identity);
            command.DrawMesh(mesh,Matrix4x4.identity,material,0,pass,properties);
            command.SetViewProjectionMatrices(restoreView,restoreProjection);
        }
        public void Dispose(){if(mesh!=null)CoreUtils.Destroy(mesh);mesh=null;}
    }
}
