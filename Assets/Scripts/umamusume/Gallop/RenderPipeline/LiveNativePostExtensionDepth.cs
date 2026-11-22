using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    internal sealed class LiveNativePostExtensionDepth : IDisposable
    {
        private readonly Dictionary<int,Material> _materials=new Dictionary<int,Material>();
        public void Record(CommandBuffer cmd,LivePostTarget source,RenderTargetIdentifier target,Rect viewport,bool depthOutput)
        {
            int samples=source.Texture is RenderTexture texture && texture.bindTextureMS?texture.antiAliasing:1;
            if(samples!=1 && samples!=2 && samples!=4 && samples!=8)throw new NotSupportedException("Unsupported native camera depth sample count.");
            if(!_materials.TryGetValue(samples,out var material))
            {
                var shader=Resources.Load<Shader>("RenderPipeline/LiveNativePostExtensionDepthTransport");
                if(shader==null || !shader.isSupported)throw new InvalidOperationException("Camera-local depth transport source shader unavailable.");
                material=CoreUtils.CreateEngineMaterial(shader);if(samples>1)material.EnableKeyword("LIVE_DEPTH_"+samples);_materials.Add(samples,material);
            }
            var p=new MaterialPropertyBlock();p.SetTexture("N_DepthSource",source.Texture);p.SetVector("N_SourceST",source.ScaleBias);
            p.SetVector("N_SourceSize",new Vector4(source.Texture.width,source.Texture.height,0,0));
            cmd.SetRenderTarget(target);cmd.SetViewport(viewport);CoreUtils.DrawFullScreen(cmd,material,p,depthOutput?1:0);
        }
        public void Dispose(){foreach(var material in _materials.Values)CoreUtils.Destroy(material);_materials.Clear();}
    }
}
