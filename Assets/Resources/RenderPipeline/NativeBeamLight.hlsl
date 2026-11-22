#ifndef UMA_NATIVE_BEAM_LIGHT_INCLUDED
#define UMA_NATIVE_BEAM_LIGHT_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
// October StageBeamLight{,Fadeout,Cutoff} native forward VS1/PS3, mirror VS4/PS5(or6).
TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);
CBUFFER_START(UnityPerMaterial)
float4 _MulColor0,_MulColor1;
float _ColorPower,_ColorPowerMultiply,_AppTime;
float4 _NoiseTex_ST;
float _NoiseSpeedU,_NoiseSpeedV;
float _CornDecaySharp,_CornDecaySaturate,_CornDecayPow,_CornDecayStartUV0Y,_CornDecayLengthUV0Y,_CornDecayDelta;
float _CenterBrightThreshold,_CenterBrightPow,_CenterBrightLevel,_CenterBrightNoiseOffRate,_CenterBrightNoiseOffPow,_CenterBrightSaturate;
float _CenterRiseThreshold,_CenterRisePow,_CenterRiseVertex;
float _FadeoutHeightStart,_FadeoutHeightEnd,_FadeoutHeightLength,_CutoffHeight;
CBUFFER_END
struct BeamInput {float4 positionOS:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;float3 normalOS:NORMAL;float4 tangentOS:TANGENT;float2 uv2:TEXCOORD2;};
struct BeamOutput {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;float4 color:TEXCOORD1;float3 noise:TEXCOORD3;float3 positionWS:TEXCOORD4;};
BeamOutput BeamVert(BeamInput i)
{
    BeamOutput o;
    float3 tangent=normalize(mul((float3x3)unity_ObjectToWorld,i.tangentOS.xyz));
    float3 world=mul(unity_ObjectToWorld,i.positionOS).xyz;
    float3 view=normalize(_WorldSpaceCameraPos.xyz-world);
    float facing=min(abs(dot(view,tangent)),1);
    float complement=1-facing;
    float noiseOff=pow(facing,_CenterBrightNoiseOffPow);
    float rise=pow(1-saturate(complement/_CenterRiseThreshold),_CenterRisePow);
    float3 normal=mul((float3x3)unity_ObjectToWorld,i.normalOS);
    float along=1-saturate(abs(i.uv.y-_CornDecayStartUV0Y)/_CornDecayLengthUV0Y);
    float fade=min(pow(along,_CornDecayPow),1);
    // Native adds a WORLD-transformed normal to OBJECT position, then transforms again.
    // Preserve the actual arithmetic; replacing it with a 'correct' object normal changes beams.
    float3 pos=i.positionOS.xyz+normal*rise*_CenterRiseVertex*(1-along);
    o.positionCS=TransformObjectToHClip(pos);
    float edge=pow(min(abs(dot(view,normalize(normal))),1),_CornDecaySharp)/max(complement,_CornDecayDelta);
    edge=min(edge,_CornDecaySaturate);
    float center=pow(1-saturate(complement/_CenterBrightThreshold),_CenterBrightPow)*_CenterBrightLevel;
    center=min(center,_CenterBrightSaturate);
    if(_CornDecayPow<=0.0001) fade=1;
    o.color=float4((edge+center)*_MulColor0.rgb*_ColorPower*fade*_ColorPowerMultiply*i.color.rgb,i.color.a);
    o.uv=i.uv;o.positionWS=world;
    o.noise=float3(i.uv2*_NoiseTex_ST.xy+_NoiseTex_ST.zw+_AppTime*float2(_NoiseSpeedU,_NoiseSpeedV),noiseOff);
    return o;
}
BeamOutput BeamMirrorVert(BeamInput i)
{
    BeamOutput o;o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);
    o.uv=i.uv;o.color=float4(_MulColor0.rgb*(_ColorPower*_ColorPowerMultiply)*i.color.rgb,i.color.a);
    o.noise=float3(i.uv2*_NoiseTex_ST.xy+_NoiseTex_ST.zw+_AppTime*float2(_NoiseSpeedU,_NoiseSpeedV),0);return o;
}
float BeamFade(float height)
{
    float v=(height-_FadeoutHeightEnd)/_FadeoutHeightLength;
    if(height>_FadeoutHeightStart) v=1;
    if(height<=_FadeoutHeightEnd) v=0;
    return v;
}
float4 BeamFrag(BeamOutput i):SV_Target
{
    #ifdef BEAM_CUTOFF
    clip(i.positionWS.y-_CutoffHeight);
    #endif
    float4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.color;
    float4 noise=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,i.noise.xy);
    c*=noise+(1-noise)*(i.noise.z*_CenterBrightNoiseOffRate);
    #ifdef BEAM_FADEOUT
    c.rgb*=BeamFade(i.positionWS.y);
    #endif
    return c;
}
float4 BeamMirrorFrag(BeamOutput i):SV_Target
{
    #ifdef BEAM_CUTOFF
    clip(i.positionWS.y-_CutoffHeight);
    #endif
    float4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.color;
    #ifdef BEAM_FADEOUT
    c.rgb*=BeamFade(i.positionWS.y);
    #endif
    return c;
}
float4 BeamNullVert(BeamInput i):SV_POSITION{return 0;}
float4 BeamNullFrag():SV_Target{return 0;}
#endif
