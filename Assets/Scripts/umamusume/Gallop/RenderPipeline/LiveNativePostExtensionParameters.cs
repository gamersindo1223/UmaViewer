using System;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    public static class LiveNativePostExtensionParameters
    {
        private static readonly string[] ShaftsTexNames = { "_ShaftsTex1", "_ShaftsTex2", "_ShaftsTex3", "_ShaftsTex4", "_ShaftsTex5" };
        private static int _idBlendMode;
        private static bool _blendModeReady;
        private static void V(MaterialPropertyBlock p,string n,Vector4 v) => LiveNativePostParameters.Vector(p,n,v);
        private static void F(MaterialPropertyBlock p,string n,float v) => LiveNativePostParameters.Scalar(p,n,v);
        public static void Chromatic(MaterialPropertyBlock p,LiveNativePostExtensionChromatic v)
        {
            // ChromaticAberrationPass.SetOffset0x5112C60 +Execute0x51006C0.
            V(p,"_OffsetColorX",new Vector4(v.Red.x,v.Green.x,v.Blue.x,0)*.01f);
            V(p,"_OffsetColorY",new Vector4(v.Red.y,v.Green.y,v.Blue.y,0)*.01f);
            V(p,"_Parameter",new Vector4(v.Power,v.Clip,0,0));
        }
        public static void Exposure(MaterialPropertyBlock p,LiveNativePostExtensionExposure v)
        {
            // Execute0x511384E/66 adds1 to the gain lanes; key0 is neutral, not black.
            V(p,"_Parameter",v.Parameter+new Vector4(1,0,1,0));F(p,"_DepthMask",v.DepthMask);
        }
        public static Vector4 LensAmount(LiveNativePostExtensionLensDistortion v)
        {
            // Execute0x5118D9F..8E4F. Native axis min is1e-4; signed radius branch uses1/theta.
            float theta=Mathf.Min(160,Mathf.Max(1,Mathf.Abs(v.Intensity))*1.6f)*Mathf.Deg2Rad;
            return new Vector4(v.Intensity<0?1/theta:theta,2*Mathf.Tan(theta*.5f),1/v.Scale,v.Intensity);
        }
        public static void Lens(MaterialPropertyBlock p,LiveNativePostExtensionLensDistortion v)
        {
            V(p,"_LensDistortion_CenterScale",new Vector4(v.CenterX,v.CenterY,Mathf.Max(.0001f,v.IntensityX),Mathf.Max(.0001f,v.IntensityY)));
            V(p,"_LensDistortion_Amount",LensAmount(v));
        }
        public static Vector4 VortexArea(Vector4 area)
        {
            // SetMinVortexArea0x5126F10 clamps BOTH size lanes to+.001, not abs/signed epsilon.
            area.z=Mathf.Max(.001f,area.z);area.w=Mathf.Max(.001f,area.w);return area;
        }
        public static void Vortex(MaterialPropertyBlock p,LiveNativePostExtensionVortex v)
        {V(p,"_DistortionArea",VortexArea(v.Area));F(p,"_RotVolume",v.Rotation);F(p,"_DepthClip",v.DepthClip);}
        public static void Fluctuation(MaterialPropertyBlock p,LiveNativePostExtensionFluctuation v)
        {
            // Execute0x5114CD7 reads MovePosition directly. Native does NOT advance it here;
            // never invent a render-FPS-dependent noise clock from MoveDirection/MovePower.
            F(p,"_UVScrollX",v.MovePosition.x);F(p,"_UVScrollY",v.MovePosition.y);F(p,"_Power",v.Power);F(p,"_DepthClip",v.DepthClip);
            if(v.Noise==null)throw new InvalidOperationException("Native fluctuation noise texture was not resolved.");
            LiveNativePostParameters.Texture(p,"_SecondTex",new LivePostTarget(v.Noise),false);
        }
        public static void Hatching(MaterialPropertyBlock p,LiveNativePostExtensionHatching v,Vector2Int logicalScreen)
        {
            if(logicalScreen.x<=0 || logicalScreen.y<=0)throw new ArgumentOutOfRangeException(nameof(logicalScreen));
            // Execute0x51169C0 sets an INTEGER blend mode, not float bitcasts.
            if (!_blendModeReady) { _idBlendMode = Shader.PropertyToID("N_BlendMode"); _blendModeReady = true; }
            p.SetInteger(_idBlendMode,(int)v.BlendMode);F(p,"_BlendAlpha",v.BlendAlpha);
            float s=Mathf.Sin(v.StrokeAngle*Mathf.Deg2Rad),c=Mathf.Cos(v.StrokeAngle*Mathf.Deg2Rad);
            V(p,"_NoiseMatrix",new Vector4(c,-s,s,c));V(p,"_StrokeTiling",new Vector4(v.StrokeTiling,v.StrokeHeight,0,0));
            V(p,"_StrokeOffset",new Vector4(v.StrokeLength*.1f*s,v.StrokeLength*.1f*c,0,0));
            V(p,"_CircleMaskOffset",v.CircleOffset+new Vector2(.5f,.5f));
            V(p,"_CircleMaskSize",new Vector4(v.CircleSize,(float)logicalScreen.x/logicalScreen.y,0,0));
            V(p,"_CircleMaskStretchRatio",v.CircleStretch);
            s=Mathf.Sin(v.CircleAngle*Mathf.Deg2Rad);c=Mathf.Cos(v.CircleAngle*Mathf.Deg2Rad);
            V(p,"_CircleMaskMatrix",new Vector4(c,-s,s,c));F(p,"_CircleMaskInnerRatio",v.CircleInnerRatio);F(p,"_CircleMaskInnerEffect",v.CircleInnerEffect);
            // Native material explicitly receives the key's texture; ShaderLab default is white when absent.
            LiveNativePostParameters.Texture(p,"_SecondTex",new LivePostTarget(v.Noise!=null?v.Noise:Texture2D.whiteTexture),false);
        }
        public static void LightShafts(MaterialPropertyBlock p,LiveNativePostExtensionLightShafts v,Vector2Int logicalScreen)
        {
            if(logicalScreen.x<=0 || logicalScreen.y<=0)throw new ArgumentOutOfRangeException(nameof(logicalScreen));
            V(p,"_Angle",v.Angle);V(p,"_Offset",v.Offset);V(p,"_Speed",v.Speed);
            V(p,"_Scale",new Vector4(v.Scale/((float)logicalScreen.x/logicalScreen.y),v.Scale,v.Scale,v.Scale));
            V(p,"_Alpha",v.Alpha);V(p,"_Alpha2",v.Alpha2);V(p,"_MaskAlpha",v.MaskAlpha);
            var textures=v.Textures ?? Array.Empty<Texture>();
            int expected=v.Type==1?6:2;
            if(textures.Length<expected)throw new InvalidOperationException("Native indirect-light shaft texture array lacks required slots.");
            if(v.Type==1)
            {
                for(int i=0;i<5;i++)LiveNativePostParameters.Texture(p,ShaftsTexNames[i],new LivePostTarget(textures[i] ?? Texture2D.blackTexture),false);
                LiveNativePostParameters.Texture(p,"_MaskTex",new LivePostTarget(textures[5] ?? Texture2D.blackTexture),false);
            }
            else
            {
                LiveNativePostParameters.Texture(p,"_ShaftsTex1",new LivePostTarget(textures[0] ?? Texture2D.blackTexture),false);
                LiveNativePostParameters.Texture(p,"_ShaftsTex2",new LivePostTarget(textures[1] ?? Texture2D.blackTexture),false);
                LiveNativePostParameters.Texture(p,"_MaskTex",new LivePostTarget(v.Mask!=null?v.Mask:Texture2D.blackTexture),false);
            }
        }
        public static Vector4 TransmittedBlur(float spread,int width,int height,float threshold,float intensity)
            => new Vector4(spread/((float)width/height)*.001953125f,spread*.001953125f,threshold,intensity); //0x50DA626/641/650.
        public static Color32[] TonePixels(AnimationCurve curve,AnimationCurve mask)
        {
            if(curve==null || mask==null)throw new ArgumentNullException(curve==null?nameof(curve):nameof(mask));
            var colors=new Color32[512];
            for(int i=0;i<256;i++)
            {
                float x=i/255f;
                //0x512619B/6203: clamp*255 followed by CVTTSS2SI truncation (not Color32 rounding).
                byte a=(byte)(Mathf.Clamp01(curve.Evaluate(x))*255f),b=(byte)(Mathf.Clamp01(mask.Evaluate(x))*255f);
                colors[i]=new Color32(a,a,a,255);colors[i+256]=new Color32(b,b,b,255);
            }
            return colors;
        }
    }
}
