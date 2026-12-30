using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    internal static class LiveNativePostExtensionEdgeRenderer
    {
        internal static Vector2Int WorkingSize(int width,int height,int divider)
        {
            if(divider<=0)throw new InvalidOperationException("Native EdgeStyle downscale factor must be positive.");
            // RainSplash.Execute0x51207BF: cap width1080 first, otherwise cap height1920,
            // round-to-even the other dimension, THEN integer-divide the authored downscale.
            float ratio=(float)height/width;
            if(width>1080){width=1080;height=Mathf.RoundToInt(ratio*1080);}
            else if(height>1920){height=1920;width=Mathf.RoundToInt(1920/ratio);}
            return new Vector2Int(Math.Max(1,width/divider),Math.Max(1,height/divider));
        }
        internal static LivePostTarget Record(CommandBuffer cmd,Camera camera,LivePostTarget source,LivePostTarget? depth,
            LiveNativePostExtensionState state,Func<string,int,int,FilterMode,LivePostTarget> target,
            Func<string,string,Material> material,MaterialPropertyBlock p,List<string> draws)
        {
            var e=state.Edge;var size=WorkingSize(source.Width,source.Height,e.DownscaleFactor);
            var a=target("EdgeMask",size.x,size.y,FilterMode.Bilinear);var b=target("EdgeWork",size.x,size.y,FilterMode.Bilinear);
            var dest=target("EdgeOutput",source.Width,source.Height,FilterMode.Bilinear);var shader=material("ExtensionRainSplash","");
            void Bind(LivePostTarget current)
            {
                p.Clear();LiveNativePostParameters.Texture(p,"_MainTex",current);LiveNativePostParameters.Vector(p,"_MainTex_TexelSize",current.Texel);
                LiveNativePostParameters.Vector(p,"_GlobalMipBias",Vector4.zero);LiveNativePostParameters.Vector(p,"_GlobalScreenUVScrollParam",state.CameraState.ScreenUvScroll);
                LiveNativePostParameters.Vector(p,"_ZBufferParams",LiveNativePostParameters.ZBuffer(camera));
                if(depth.HasValue)LiveNativePostParameters.Texture(p,"_CameraDepthTexture",depth.Value);
                else{cmd.SetGlobalTexture("N_CameraDepthTexture",new RenderTargetIdentifier("_CameraDepthTexture"));p.SetVector("N_CameraDepthTexture_LiveST",new Vector4(1,1,0,0));p.SetVector("N_CameraDepthTexture_LiveTexel",source.Texel);}
                Parameters(p,e,source.Width,source.Height);
            }
            void Draw(LivePostTarget to,int pass)
            {
                cmd.SetRenderTarget((RenderTexture)to.Texture);cmd.SetViewport(new Rect(0,0,to.Width,to.Height));
                CoreUtils.DrawFullScreen(cmd,shader,p,pass);draws.Add("ExtensionRainSplash/"+pass);
            }
            if(e.CharacterListMode)
            {
                if(state.Actors==null)throw new InvalidOperationException("Native EdgeStyle renderer-list mode requires explicit actor renderers.");
                // RainSplashPass.Execute0x4BAB450 renders the character mask at full resolution
                // into _colorTargetHandle (reused here as dest before Pass 4 overwrites it).
                cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix,camera.projectionMatrix);
                cmd.SetRenderTarget((RenderTexture)dest.Texture);cmd.SetViewport(new Rect(0,0,dest.Width,dest.Height));cmd.ClearRenderTarget(false,true,Color.black);
                var selected=new HashSet<int>(e.VisibleIndices ?? Array.Empty<int>());
                var seen=new HashSet<Renderer>();
                for(int i=0;i<state.Actors.Count;i++)
                {
                    if(!selected.Contains(i))continue;var renderers=state.Actors.Models(i);if(renderers==null)continue;
                    foreach(var renderer in renderers)
                    {
                        if(renderer==null || !renderer.enabled || !renderer.gameObject.activeInHierarchy || renderer.forceRenderingOff || !seen.Add(renderer))continue;
                        // Native pass5 DrawTargetRenderList is exactly constant red (not a guessed
                        // silhouette); ZTestAlways/ZWriteOff and all submeshes are native state.
                        var materials=renderer.sharedMaterials;
                        for(int slot=0;slot<materials.Length;slot++)cmd.DrawRenderer(renderer,shader,slot,5);
                    }
                }
                draws.Add("ExtensionRainSplash/5:RendererList");
            }
            else{Bind(source);Draw(a,0);}
            Bind(e.CharacterListMode?dest:a);Draw(b,1);Bind(b);Draw(a,2);Bind(a);Draw(b,3);
            // RainSplashPass.Execute0x4BAB450 binds _ColorBuffer (#163) to TEMP_RT2 (blurred mist/splash
            // mask b) and blits camera color (source -> _MainTex) into _colorTargetHandle (dest) via pass 4.
            Bind(source);LiveNativePostParameters.Texture(p,"_ColorBuffer",b);Draw(dest,4);return dest;
        }
        internal static void Parameters(MaterialPropertyBlock p,LiveNativePostExtensionEdge e,int width,int height)
        {
            float x=width/1080f,comp=1/x,y=((float)height/width)/.5625f*x;
            void F(string n,float v)=>LiveNativePostParameters.Scalar(p,n,v);
            void V(string n,Vector4 v)=>LiveNativePostParameters.Vector(p,n,v);
            V("_OffsetDirectionBase",e.OffsetDirectionBase);F("_OffsetScaleBase",e.OffsetScaleBase);
            V("_OffsetDirectionExpand",e.OffsetDirectionExpand);F("_OffsetScaleExpand",e.OffsetScaleExpand);
            F("_MinDepthValue",e.MinDepth);F("_MaxDepthValue",e.MaxDepth);
            V("_MistColor",e.MistColor);F("_MistIntensity",e.MistIntensity);F("_MistDensity",e.MistDensity*comp);
            V("_MistScrollSpeed",e.MistScroll);F("_MistBlurSize",e.MistBlur);F("_MistPower",e.MistPower*comp);
            V("_SplashColor",e.SplashColor);V("_SplashScrollSpeed",e.SplashScroll);F("_SplashThreshold",e.SplashThreshold);
            F("_SplashBaseRatio",e.SplashBaseRatio);F("_SplashIntensity",e.SplashIntensity);F("_SplashDensity",e.SplashDensity*comp);F("_SplashPower",e.SplashPower*comp);
            p.SetInteger("N_IsSplashOuter",e.SplashOuter?1:0);p.SetInteger("N_IsSplashInner",e.SplashInner?1:0);
            V("_AspectComp",new Vector4(x,y,0,0));F("_AppTime",e.AppTime);
            LiveNativePostParameters.Texture(p,"_MistNoiseTex",new LivePostTarget(e.MistNoise!=null?e.MistNoise:Texture2D.whiteTexture),false);
            LiveNativePostParameters.Texture(p,"_SplashNoiseTex",new LivePostTarget(e.SplashNoise!=null?e.SplashNoise:Texture2D.whiteTexture),false);
        }
    }
}
