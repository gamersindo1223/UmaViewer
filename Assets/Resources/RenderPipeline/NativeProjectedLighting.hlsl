#ifndef UMAVIEWER_NATIVE_PROJECTED_INCLUDED
#define UMAVIEWER_NATIVE_PROJECTED_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
// Source kernels: October shader_dec.bundle Add/Mul/BlendProjector PS3 (and Cutoff PS3),
// StageProjectorBlend[/VertexAlpha/AnimVertexAlpha] VS1/PS3, MirrorBallProjector VS1/PS3.
// This source is used in production; tests compare against the original compiled programs.
float4x4 unity_Projector;
float4x4 unity_ProjectorClip;
TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_LightTex); SAMPLER(sampler_LightTex);
TEXTURE2D(_AnimationTex); SAMPLER(sampler_AnimationTex);
TEXTURE2D(_CutoffTex); SAMPLER(sampler_CutoffTex);
CBUFFER_START(UnityPerMaterial)
float4 _Color, _SecondColor;
float4 _ProjectorMulColor0;
float4 _UVAdjust;
float4 _LightTex_ST;
float _ProjectorColorPower;
float _Cutoff;
int _CutoffType;
float _ProjectorBacksideOff;
float4 _MirrorBallPosWS;
float3 _MirrorBallRotateAxis;
float _MirrorBallRotateValue;
float4 _MirrorBallScale;
float _MirrorBallProjectionRadius, _MirrorBallFallOffPower, _MirrorBallIsLoopRotation, _MirrorBallLoopRotationSpeed;
float _AppTime, _MirrorBallUseCubeMap, _MirrorBallBacksideFeather;
float4 _MirrorBallUVOffset, _MirrorBallUVScale;
CBUFFER_END
struct ProjectedInput { float4 positionOS:POSITION; float3 normalOS:NORMAL; float4 color:COLOR; float2 uv:TEXCOORD0; };
struct ProjectedVaryings
{
    float4 positionCS:SV_POSITION;
    float4 projected:TEXCOORD0;
    float clipDistance:TEXCOORD1;
    float2 uv:TEXCOORD2;
    float4 color:TEXCOORD3;
    float3 positionWS:TEXCOORD4;
    float3 normalWS:TEXCOORD5;
};
ProjectedVaryings ProjectedVert(ProjectedInput input)
{
    ProjectedVaryings o;
    float4 world=mul(unity_ObjectToWorld,float4(input.positionOS.xyz,1));
    o.positionCS=mul(UNITY_MATRIX_VP,world);
    o.projected=mul(unity_Projector,mul(unity_ObjectToWorld,input.positionOS));
    o.clipDistance=mul(unity_ProjectorClip,mul(unity_ObjectToWorld,input.positionOS)).x;
    o.uv=input.uv;
    o.positionWS=world.xyz;
    o.normalWS=normalize(mul(input.normalOS,(float3x3)unity_WorldToObject));
    o.color=float4(_ProjectorMulColor0.rgb*_ProjectorColorPower,input.color.a);
    return o;
}
float4 ProjectedCutoff(float2 uv)
{
    float4 value=SAMPLE_TEXTURE2D(_CutoffTex,sampler_CutoffTex,uv);
    if(_CutoffType==2) clip(value.a-0.0001-_Cutoff);
    else if(_CutoffType==3) clip(value.b-_Cutoff);
    return value;
}
float3 ProjectedAlpha(float3 rgb,float4 cutoff)
{
    if(_CutoffType==4) return 1+cutoff.a*(rgb-1);
    if(_CutoffType==5) return 1+cutoff.r*(rgb-1);
    return rgb;
}
float4 ProjectedSimple(ProjectedVaryings input):SV_Target
{
    float4 cutoff=ProjectedCutoff(input.uv);
    float mask=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.projected.xy/input.projected.w).r*_Color.a;
    mask*=input.clipDistance>=0 && input.clipDistance<=1;
    #if defined(PROJECTED_BLEND)
        return float4(ProjectedAlpha(_Color.rgb,cutoff),mask);
    #else
        #if defined(PROJECTED_MUL)
            float3 second=_SecondColor.rgb*_SecondColor.a+(1-_SecondColor.a);
        #else
            float3 second=_SecondColor.rgb*_SecondColor.a;
        #endif
        float3 rgb=_Color.rgb*mask+second*(1-mask);
        return float4(ProjectedAlpha(rgb,cutoff),1);
    #endif
}
float4 ProjectedStage(ProjectedVaryings input):SV_Target
{
    if(input.projected.w<=0) return 0;
    float2 uv=input.projected.xy/input.projected.w;
    float3 rgb=SAMPLE_TEXTURE2D(_LightTex,sampler_LightTex,uv).rgb*input.color.rgb;
    #if defined(PROJECTED_ANIMATION)
        float inside=all(uv>=0)&&all(uv<1);
        rgb*=inside*SAMPLE_TEXTURE2D(_AnimationTex,sampler_AnimationTex,uv*_UVAdjust.xy+_UVAdjust.zw).rgb;
    #endif
    #if defined(PROJECTED_VERTEX_ALPHA)
        rgb*=input.color.a;
    #endif
    return float4(rgb,1);
}
// DXBC's exact polynomial lowering for atan2/asin. Keeping these avoids swapping a compiler's
// transcendental approximation in a source-reference pixel test (MirrorBall PS3 instructions97..131).
float NativeAtan2(float y,float x)
{
    float a=min(abs(x),abs(y))/max(abs(x),abs(y));
    float a2=a*a;
    float p=((((0.0208351*a2-0.085133)*a2+0.180141)*a2-0.3302995)*a2+0.999866);
    float r=a*p;
    if(abs(x)<abs(y)) r=1.57079637-r;
    if(x<0) r-=3.14159274;
    if(min(x,y)<0 && max(x,y)>=0) r=-r;
    return r;
}
float NativeAsin(float x)
{
    float ax=abs(x);
    float r=sqrt(1-ax)*(((-0.0187293*ax+0.074261)*ax-0.2121144)*ax+1.5707288);
    if(x<0) r=3.14159274-r;
    return 1.57079637-r;
}
float4 ProjectedMirrorBall(ProjectedVaryings input):SV_Target
{
    float4 cutoff=ProjectedCutoff(input.uv);
    float3 delta=_MirrorBallPosWS.xyz-input.positionWS;
    float squared=dot(delta,delta);
    float inverseDistance=rsqrt(max(squared,0.0001));
    float distance=squared*inverseDistance;
    float3 direction=delta*inverseDistance;
    float feather=max(_MirrorBallBacksideFeather,0.0001);
    float side=saturate((dot(input.normalWS,direction)+feather)/(feather+feather));
    side=side*side*(3-2*side);
    if(!_ProjectorBacksideOff) side=1;
    float radius=pow(saturate(distance/_MirrorBallProjectionRadius),_MirrorBallFallOffPower);
    clip(0.999-radius);
    float3 v=direction*_MirrorBallScale.xyz;
    float angle=lerp(_MirrorBallRotateValue,_AppTime*_MirrorBallLoopRotationSpeed,_MirrorBallIsLoopRotation);
    float3 axis=normalize(_MirrorBallRotateAxis);
    float s,c; sincos(angle,s,c);
    // Native PS3 r5 is cross(axis,v), reordered z,y,x,z for its projection math.
    v=v*c+cross(axis,v)*s+axis*dot(axis,v)*(1-c);
    float2 cube;
    if(abs(v.x)>=abs(v.z) && abs(v.x)>=abs(v.y)) cube=v.zy/abs(v.x);
    else if(abs(v.y)>=abs(v.x) && abs(v.y)>=abs(v.z)) cube=v.xz/abs(v.y);
    else cube=v.xy/abs(v.z);
    cube=cube*0.5+0.5;
    float2 sphere=float2(NativeAtan2(v.z,v.x)*0.159154937+0.5,NativeAsin(v.y)*0.318309873+0.5);
    float2 uv=lerp(sphere,cube,_MirrorBallUseCubeMap)*_MirrorBallUVScale.xy+_MirrorBallUVOffset.xy;
    float3 rgb=SAMPLE_TEXTURE2D(_LightTex,sampler_LightTex,uv).rgb*input.color.rgb*(1-radius)*side*input.color.a;
    return float4(ProjectedAlpha(rgb,cutoff),1);
}
#endif
