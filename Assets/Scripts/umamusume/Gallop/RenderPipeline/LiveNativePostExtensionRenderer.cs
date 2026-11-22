using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    // Extension rendering uses the same private targets/material variants as its owning native
    // renderer. Every call binds one source camera's complete MPB; no camera-global active state.
    internal sealed class LiveNativePostExtensionRenderer : IDisposable
    {
        private readonly LiveNativePostExtensionState _state;
        private readonly Func<string,int,int,FilterMode,LivePostTarget> _target;
        private readonly Func<string,string,Material> _material;
        private readonly MaterialPropertyBlock _p=new MaterialPropertyBlock();
        private readonly List<string> _draws;
        private Texture2D _tone;
        private Camera _camera;
        private LivePostTarget _boundSource;
        private LivePostTarget? _depth;
        public LiveNativePostExtensionRenderer(LiveNativePostExtensionState state,
            Func<string,int,int,FilterMode,LivePostTarget> target,Func<string,string,Material> material,List<string> draws)
        { _state=state;_target=target;_material=material;_draws=draws; }
        private LivePostTarget Target(string name,int w,int h,FilterMode filter=FilterMode.Bilinear)=>_target("Extension"+name,w,h,filter);
        private void Bind(CommandBuffer cmd,LivePostTarget source)
        {
            _boundSource=source;_p.Clear();LiveNativePostParameters.Texture(_p,"_MainTex",source);
            LiveNativePostParameters.Vector(_p,"_MainTex_TexelSize",source.Texel);
            LiveNativePostParameters.Vector(_p,"_MainTex_ST",new Vector4(1,1,0,0));
            LiveNativePostParameters.Vector(_p,"_GlobalMipBias",Vector4.zero);
            LiveNativePostParameters.Vector(_p,"_ZBufferParams",LiveNativePostParameters.ZBuffer(_camera));
            LiveNativePostParameters.Vector(_p,"_GlobalScreenUVScrollParam",_state.CameraState.ScreenUvScroll);
            if(_depth.HasValue)LiveNativePostParameters.Texture(_p,"_CameraDepthTexture",_depth.Value);
            else
            {
                cmd.SetGlobalTexture("N_CameraDepthTexture",new RenderTargetIdentifier("_CameraDepthTexture"));
                _p.SetVector("N_CameraDepthTexture_LiveST",new Vector4(1,1,0,0));_p.SetVector("N_CameraDepthTexture_LiveTexel",source.Texel);
            }
        }
        private void Draw(CommandBuffer cmd,LivePostTarget destination,string family,int pass)
        {
            var material=_material("Extension"+family,"");
            if(pass<0 || pass>=material.passCount)throw new InvalidOperationException("Missing native extension pass "+family+"/"+pass);
            cmd.SetRenderTarget((RenderTexture)destination.Texture,RenderBufferLoadAction.Load,RenderBufferStoreAction.Store);
            cmd.SetViewport(new Rect(destination.Viewport.x,destination.Viewport.y,destination.Width,destination.Height));
            if(family=="ChromaticAberration" || family=="Hatching" || family=="IndirectLightShafts")
            {
                // Native ColorMaskRGB must not destroy the source alpha at our intermediate-RT
                // transport boundary. Preserve alpha without changing any native shader lane.
                var copy=new MaterialPropertyBlock();LiveNativePostParameters.Texture(copy,"_MainTex",_boundSource);
                LiveNativePostParameters.Vector(copy,"_DimmerColor",Color.white);
                CoreUtils.DrawFullScreen(cmd,_material("PostBlit_Rich",""),copy,0);
            }
            CoreUtils.DrawFullScreen(cmd,material,_p,pass);_draws.Add("Extension"+family+"/"+pass);
        }
        private void Copy(CommandBuffer cmd,LivePostTarget source,LivePostTarget destination)
        {
            Bind(cmd,source);LiveNativePostParameters.Vector(_p,"_DimmerColor",Color.white);
            cmd.SetRenderTarget((RenderTexture)destination.Texture);cmd.SetViewport(new Rect(destination.Viewport.x,destination.Viewport.y,destination.Width,destination.Height));
            CoreUtils.DrawFullScreen(cmd,_material("PostBlit_Rich",""),_p,0);
        }
        public LivePostTarget Record(CommandBuffer cmd,Camera camera,LivePostTarget source,LivePostTarget? depth,
            int nativeEvent,LiveNativePostExtensionSlot slot)
        {
            if(_state.Released || !_state.CameraState.IsEffectCamera)return source;
            _camera=camera;_depth=depth;var current=source;
            if(slot==LiveNativePostExtensionSlot.BeforeScreenMakeup)
            {
                if(_state.Quality.SunShafts && _state.SunShafts.Enabled && _state.SunShafts.RenderEvent==nativeEvent)current=Sun(cmd,current);
                if(nativeEvent==550 && _state.Quality.TransmittedLight && _state.TransmittedLight.Enabled)current=Transmitted(cmd,current);
                if(_state.Quality.IndirectLightShafts && _state.LightShafts.Enabled && _state.LightShafts.RenderEvent==nativeEvent)
                {
                    Bind(cmd,current);LiveNativePostExtensionParameters.LightShafts(_p,_state.LightShafts,_state.LogicalScreenSize);
                    var dest=Target("Shafts",source.Width,source.Height);Draw(cmd,dest,"IndirectLightShafts",_state.LightShafts.Type==1?1:0);current=dest;
                }
                if(_state.Vortex.Enabled && _state.Vortex.RenderEvent==nativeEvent)current=Vortex(cmd,current);
            }
            if(slot==LiveNativePostExtensionSlot.AfterTilt && _state.Hatching.IsValid && _state.Hatching.RenderEvent==nativeEvent)
            {
                Bind(cmd,current);LiveNativePostExtensionParameters.Hatching(_p,_state.Hatching,_state.LogicalScreenSize);
                var dest=Target("Hatching",source.Width,source.Height);Draw(cmd,dest,"Hatching",0);current=dest;
            }
            if(slot==LiveNativePostExtensionSlot.AfterRadial)
            {
                if(_state.Fluctuation.Enabled && (_state.Quality.Fluctuation || _state.Fluctuation.DisableGraphicSettings) && _state.Fluctuation.RenderEvent==nativeEvent)
                {
                    Bind(cmd,current);LiveNativePostExtensionParameters.Fluctuation(_p,_state.Fluctuation);
                    var dest=Target("Fluctuation",source.Width,source.Height);Draw(cmd,dest,"Fluctuation",0);current=dest;
                }
                if(_state.Quality.LensDistortion && _state.LensDistortion.IsValid && _state.LensDistortion.RenderEvent==nativeEvent)
                {
                    Bind(cmd,current);LiveNativePostExtensionParameters.Lens(_p,_state.LensDistortion);
                    var dest=Target("Lens",source.Width,source.Height);Draw(cmd,dest,"LensDistortion",0);current=dest;
                }
                if(_state.Quality.ChromaticAberration && _state.Chromatic.Enabled && _state.Chromatic.RenderEvent==nativeEvent)
                {
                    Bind(cmd,current);LiveNativePostExtensionParameters.Chromatic(_p,_state.Chromatic);
                    var dest=Target("Chromatic",source.Width,source.Height);Draw(cmd,dest,"ChromaticAberration",(int)_state.Chromatic.Type);current=dest;
                }
                if(_state.Quality.ToneCurve && _state.ToneCurve.Enabled && _state.ToneCurve.RenderEvent==nativeEvent)current=Tone(cmd,current);
                if(_state.Quality.Exposure && _state.Exposure.Enabled && _state.Exposure.RenderEvent==nativeEvent)
                {
                    Bind(cmd,current);LiveNativePostExtensionParameters.Exposure(_p,_state.Exposure);
                    var dest=Target("Exposure",source.Width,source.Height);Draw(cmd,dest,"Exposure",0);current=dest;
                }
            }
            if(slot==LiveNativePostExtensionSlot.AfterColor && _state.Quality.RainSplash && _state.Edge.Enabled && _state.Edge.RenderEvent==nativeEvent)
                current=LiveNativePostExtensionEdgeRenderer.Record(cmd,_camera,current,_depth,_state,Target,_material,_p,_draws);
            return current;
        }
        private LivePostTarget Vortex(CommandBuffer cmd,LivePostTarget source)
        {
            Bind(cmd,source);LiveNativePostExtensionParameters.Vortex(_p,_state.Vortex);
            var dest=Target("Vortex",source.Width,source.Height);Draw(cmd,dest,"Vortex",0);return dest;
        }
        private LivePostTarget Tone(CommandBuffer cmd,LivePostTarget source)
        {
            var value=_state.ToneCurve;
            if(_tone==null)_tone=new Texture2D(256,2,TextureFormat.ARGB32,false,true){name="LiveNativeToneCurve",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
            _tone.SetPixels32(LiveNativePostExtensionParameters.TonePixels(value.Curve,value.MaskCurve));_tone.Apply(false,false);
            Bind(cmd,source);LiveNativePostParameters.Texture(_p,"_CurveTex",new LivePostTarget(_tone),false);
            LiveNativePostParameters.Vector(_p,"_MinLevel",value.Min);LiveNativePostParameters.Vector(_p,"_MaxLevel",value.Max);
            LiveNativePostParameters.Vector(_p,"_MaskMinLevel",value.MaskMin);LiveNativePostParameters.Vector(_p,"_MaskMaxLevel",value.MaskMax);
            LiveNativePostParameters.Scalar(_p,"_DepthMask",value.DepthMask);
            var dest=Target("Tone",source.Width,source.Height);Draw(cmd,dest,"ToneCurve",0);return dest;
        }
        private LivePostTarget Transmitted(CommandBuffer cmd,LivePostTarget source)
        {
            var value=_state.TransmittedLight;
            if(!value.Mask.HasValue)throw new InvalidOperationException("Native TransmittedLightMask camera pass did not produce this camera's mask.");
            int count=Mathf.Clamp(value.Iterations,1,5);var levels=new LivePostTarget[count];var current=source;
            for(int i=0;i<count;i++)
            {
                int divider=1<<(i+2);var dest=Target("TransmitDown"+i,Math.Max(1,source.Width/divider),Math.Max(1,source.Height/divider));
                Bind(cmd,current);LiveNativePostParameters.Vector(_p,"_Parameter",new Vector4(0,0,0,1));
                LiveNativePostParameters.Texture(_p,"_TransmittedMaskTex",value.Mask.Value);
                NativeFastBloom(cmd,dest,4);levels[i]=dest;current=dest;
            }
            var parameters=LiveNativePostExtensionParameters.TransmittedBlur(value.BlurSpread,source.Width,source.Height,value.Threshold,value.Intensity);
            for(int i=0;i<count;i++)
            {
                var v=Target("TransmitV"+i,levels[i].Width,levels[i].Height);
                var h=Target("TransmitH"+i,levels[i].Width,levels[i].Height);
                Bind(cmd,levels[i]);LiveNativePostParameters.Vector(_p,"_Parameter",parameters);NativeFastBloom(cmd,v,2);
                Bind(cmd,v);LiveNativePostParameters.Vector(_p,"_Parameter",parameters);NativeFastBloom(cmd,h,3);levels[i]=h;
            }
            for(int i=count-1;i>0;i--)
            {
                var dest=Target("TransmitMerge"+i,levels[i-1].Width,levels[i-1].Height);Bind(cmd,levels[i-1]);
                LiveNativePostParameters.Scalar(_p,"_BloomIsScreenBlend",1);LiveNativePostParameters.Texture(_p,"_Bloom",levels[i]);NativeFastBloom(cmd,dest,0);levels[i-1]=dest;
            }
            var full=Target("TransmitFull",source.Width,source.Height);Bind(cmd,source);
            // Native0x50DB65E calls SetInt on a float uniform: Unity converts it to numeric0/1/2.
            LiveNativePostParameters.Scalar(_p,"_BloomIsScreenBlend",(int)value.BlendMode);LiveNativePostParameters.Texture(_p,"_Bloom",levels[0]);NativeFastBloom(cmd,full,0);return full;
        }
        private void NativeFastBloom(CommandBuffer cmd,LivePostTarget dest,int pass)
        {
            cmd.SetRenderTarget((RenderTexture)dest.Texture);cmd.SetViewport(new Rect(0,0,dest.Width,dest.Height));
            CoreUtils.DrawFullScreen(cmd,_material("FastBloom",""),_p,pass);_draws.Add("TransmittedLight/FastBloom/"+pass);
        }
        private LivePostTarget Sun(CommandBuffer cmd,LivePostTarget source)
            => LiveNativePostExtensionSunRenderer.Record(cmd,_camera,source,_depth,_state,Target,_material,_p,_draws);
        public void Dispose(){if(_tone!=null)CoreUtils.Destroy(_tone);_tone=null;}
    }
    public enum LiveNativePostExtensionSlot { BeforeScreenMakeup, AfterTilt, AfterRadial, AfterColor }
}
