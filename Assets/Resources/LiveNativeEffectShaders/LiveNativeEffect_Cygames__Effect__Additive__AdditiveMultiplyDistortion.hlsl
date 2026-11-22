// Native EFFECT source: Cygames/Effect/Additive/AdditiveMultiplyDistortion
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/additivemultiplydistortion.shader
// Native shader pathID -1303842878226109533
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord2 : TEXCOORD2;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float _AppTime;
float4 _Color;
float _DistortionScaleU;
float _DistortionScaleV;
float _DistortionScrollU;
float _DistortionScrollV;
float4 _DistortionTex_ST;
float4 _FillColor;
float4 _MainTex_ST;
CBUFFER_END
float _EnableScrollAppTime;
float2 _GlobalMipBias;
float _GlobalTimeScale;
Texture2D<float4> _DistortionTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MultiplyTex;
SamplerState sampler_DistortionTex;
SamplerState sampler_MainTex;
SamplerState sampler_MultiplyTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 51c7febe6feddf61fc7e1ea170ef73343520e2ae8e7fd2c3ca980e10827571f0; native blob 1; parameter blob 0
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
    // DXBC 8: mul r0.x, cb0[136].x, cb2[5].x
    arithmetic = asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.x, r0.x, l(0x3d4ccccd)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.x = asuint(arithmetic).x;
    // DXBC 10: ge r0.y, l(0x00000000), cb0[139].x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime)))) * 0xffffffffu)).y;
    // DXBC 11: mul r0.z, cb0[15].x, cb0[136].x
    arithmetic = asfloat(uint4(asuint(_Time.x), asuint(_Time.x), asuint(_Time.x), asuint(_Time.x))) * asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale)));
    r0.z = asuint(arithmetic).z;
    // DXBC 12: movc r0.x, r0.y, r0.z, r0.x
    r0.x = (LiveNativeEffectSelect(r0.yyyy, r0.zzzz, r0.xxxx)).x;
    // DXBC 13: mul r0.xy, r0.xxxx, cb2[4].xyxx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_DistortionScrollU), asuint(_DistortionScrollV), asuint(_DistortionScrollU), asuint(_DistortionScrollU)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 14: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 15: mad r0.zw, v1.xxxy, cb2[3].xxxy, cb2[3].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.y))), asfloat(uint4(asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.w))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 16: add o1.zw, r0.xxxy, r0.zzzw
    arithmetic = asfloat(r0.xxxy) + asfloat(r0.zzzw);
    o1.zw = asuint(arithmetic).zw;
    // DXBC 17: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 18: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 19: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord2.xy = asfloat(o1).zw;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 281a2ba8df30316696f50204fdcf71342513896b0b6bd3cb716f4a081475559d; native blob 3; parameter blob 2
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
    v1.zw = asuint(input.texcoord2.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = _DistortionTex.SampleBias(sampler_DistortionTex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.xy, r0.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: mad r0.xy, r0.xyxx, cb1[4].zwzz, v1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_DistortionScaleU), asuint(_DistortionScaleV), asuint(_DistortionScaleU), asuint(_DistortionScaleU))), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: sample_b r1.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r0.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MultiplyTex.SampleBias(sampler_MultiplyTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r0.yzw, r1.xxyz, cb1[1].xxyz
    arithmetic = asfloat(r1.xxyz) * asfloat(uint4(asuint(_Color.x), asuint(_Color.x), asuint(_Color.y), asuint(_Color.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 6: mul r0.yzw, r0.yyzw, cb1[2].xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: mul r0.yzw, r0.yyzw, v2.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(v2.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 8: add_sat r0.yzw, r0.yyzw, r0.yyzw
    arithmetic = saturate(asfloat(r0.yyzw) + asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 9: dp3 r1.x, r0.yzwy, l(0x3e99999a, 0x3f170a3d, 0x3de147ae, 0x00000000)
    arithmetic = (dot((asfloat(r0.yzwy)).xyz, (asfloat(uint4(0x3e99999au, 0x3f170a3du, 0x3de147aeu, 0x00000000u))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 10: mov o0.xyz, r0.yzwy
    o0.xyz = (r0.yzwy).xyz;
    // DXBC 11: mul o0.w, r0.x, r1.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxxx);
    o0.w = asuint(arithmetic).w;
    // DXBC 12: ret
    return asfloat(o0);
}
#endif
