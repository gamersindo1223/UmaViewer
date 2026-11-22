// Native EFFECT source: Cygames/Effect/Transparent/TransparentGroundFadeDepth
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentgroundfadedepth.shader
// Native shader pathID 477381150993446032
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord4 : TEXCOORD4;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float4 _FillColor;
float _GroundFade;
float _Height;
float4 _LightProbeColor;
float4 _MainTex_ST;
CBUFFER_END
float _DepthCutOff;
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 364188da1223b7eb15b8cefb716fd3d1c2f17db767d21784e59400f2d551e846; native blob 1; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    // DXBC 0: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: add o1.z, r0.y, -cb2[3].y
    arithmetic = asfloat(r0.yyyy) + asfloat((uint4(asuint(_Height), asuint(_Height), asuint(_Height), asuint(_Height)) ^ 0x80000000u));
    o1.z = asuint(arithmetic).z;
    // DXBC 9: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 10: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 11: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord4.x = asfloat(o1).z;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 9a011b012266f1da2e65258af871e9b50987abe46fc1cd2ee3eeb9cfa6caf6f4; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.z = asuint(input.texcoord4.x);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.xyzw, r0.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: div_sat r1.x, v1.z, cb1[3].x
    arithmetic = saturate(asfloat(v1.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul o0.xyz, r0.xyzx, cb1[4].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 8: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 2
// DXBC SHA256 a54e1494225855a855f27204fa23806007e4fc9844d7cd6eab4a67fed9e19bd7; native blob 6; parameter blob 5
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.z = asuint(input.texcoord4.x);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.xyzw, r0.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: div_sat r1.x, v1.z, cb1[3].x
    arithmetic = saturate(asfloat(v1.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r0.xyz, r0.xyzx, cb1[4].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: lt r1.x, r0.x, cb0[139].x
    r1.x = ((uint4(asfloat(r0.xxxx) < asfloat(uint4(asuint(_DepthCutOff), asuint(_DepthCutOff), asuint(_DepthCutOff), asuint(_DepthCutOff)))) * 0xffffffffu)).x;
    // DXBC 8: discard_nz r1.x
    if ((r1.xxxx).x != 0u) discard;
    // DXBC 9: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 10: ret
    return asfloat(o0);
}
#endif
