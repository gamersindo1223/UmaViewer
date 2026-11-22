using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    internal static class LiveNativePostExtensionSunRenderer
    {
        internal static LivePostTarget Record(CommandBuffer cmd,Camera camera,LivePostTarget source,LivePostTarget? depth,
            LiveNativePostExtensionState state,Func<string,int,int,FilterMode,LivePostTarget> target,
            Func<string,string,Material> material,MaterialPropertyBlock p,List<string> draws)
        {
            var value=state.SunShafts;int divider=value.Resolution==1?2:value.Resolution==2?1:4;
            int width=Math.Max(1,source.Width/divider),height=Math.Max(1,source.Height/divider);
            var a=target("SunA",width,height,FilterMode.Point);var b=target("SunB",width,height,FilterMode.Point);
            var destination=target("SunOutput",source.Width,source.Height,FilterMode.Bilinear);
            var shader=material("ExtensionSunShaftsComposite","");
            Vector3 sun=camera.WorldToViewportPoint(value.SunTransform!=null?value.SunTransform.position:value.SunPosition);
            void Bind(LivePostTarget current,float radius)
            {
                p.Clear();LiveNativePostParameters.Texture(p,"_MainTex",current);LiveNativePostParameters.Vector(p,"_MainTex_TexelSize",current.Texel);
                LiveNativePostParameters.Vector(p,"_GlobalMipBias",Vector4.zero);LiveNativePostParameters.Vector(p,"_GlobalScreenUVScrollParam",state.CameraState.ScreenUvScroll);
                LiveNativePostParameters.Vector(p,"_ZBufferParams",LiveNativePostParameters.ZBuffer(camera));
                if(depth.HasValue)LiveNativePostParameters.Texture(p,"_CameraDepthTexture",depth.Value);
                else{cmd.SetGlobalTexture("N_CameraDepthTexture",new RenderTargetIdentifier("_CameraDepthTexture"));p.SetVector("N_CameraDepthTexture_LiveST",new Vector4(1,1,0,0));p.SetVector("N_CameraDepthTexture_LiveTexel",source.Texel);}
                LiveNativePostParameters.Vector(p,"_SunPosition",new Vector4(sun.x,sun.y,sun.z,0));
                LiveNativePostParameters.Vector(p,"_BlurRadius4",new Vector4(radius,radius,0,0));
                LiveNativePostParameters.Scalar(p,"_Power",value.Power);LiveNativePostParameters.Scalar(p,"_CenterMultiplex",value.CenterMultiplex);
                LiveNativePostParameters.Scalar(p,"_CenterBrightness",value.CenterBrightness);LiveNativePostParameters.Scalar(p,"_BlackLevel",value.BlackLevel);
                LiveNativePostParameters.Scalar(p,"_KomorebiRate",value.Komorebi);LiveNativePostParameters.Scalar(p,"_ColorLerpRate",value.ColorLerpRate);
                LiveNativePostParameters.Scalar(p,"_ScreenColorPower",value.ScreenColorPower);LiveNativePostParameters.Scalar(p,"_EffectColorPower",value.EffectColorPower);
            }
            void Draw(LivePostTarget to,int pass)
            {
                cmd.SetRenderTarget((RenderTexture)to.Texture);cmd.SetViewport(new Rect(0,0,to.Width,to.Height));
                CoreUtils.DrawFullScreen(cmd,shader,p,pass);draws.Add("ExtensionSunShaftsComposite/"+pass);
            }
            Bind(source,value.BlurRadius);Draw(a,0);
            if(value.ClearBorder)LiveNativePostExtensionSunBorder.Record(cmd,a,material("ExtensionSunBorder",""));
            int iterations=Mathf.Clamp(value.Iterations,1,4),blurPass=value.BlurAlpha?4:1;
            //0x51248AD initializes radius/768; each TWO-draw iteration publishes the next pair.
            float radius=value.BlurRadius*.0013020833721384406f;
            for(int i=0;i<iterations;i++)
            {
                Bind(a,radius);Draw(b,blurPass);
                radius=((i*2+1)*6f*value.BlurRadius)/768f;Bind(b,radius);Draw(a,blurPass);
                radius=((i*2+2)*6f*value.BlurRadius)/768f;
            }
            Bind(source,0);LiveNativePostParameters.Vector(p,"_SunColor",value.Color*value.Intensity);
            LiveNativePostParameters.Texture(p,"_ColorBuffer",a);Draw(destination,value.BlendMode==0?2:3);return destination;
        }
    }
    // Border transport uses the native BorderClear shader's color write only. Caller selects exact
    // one-pixel rectangles; shader never shades scene content or approximates a sun mask.
    internal static class LiveNativePostExtensionSunBorder
    {
        internal static void Record(CommandBuffer cmd,LivePostTarget target,Material material)
        {
            cmd.SetRenderTarget((RenderTexture)target.Texture);
            var viewport=target.Viewport;
            var properties=new MaterialPropertyBlock();
            LiveNativePostParameters.Vector(properties,"_Color",Color.clear);
            LiveNativePostParameters.Scalar(properties,"_InvWidth",1f/target.Width);
            LiveNativePostParameters.Scalar(properties,"_InvHeight",1f/target.Height);
            cmd.SetViewport(new Rect(viewport.x,viewport.y,target.Width,target.Height));
            cmd.DrawProcedural(Matrix4x4.identity,material,0,MeshTopology.Triangles,24,1,properties);
        }
    }
}
