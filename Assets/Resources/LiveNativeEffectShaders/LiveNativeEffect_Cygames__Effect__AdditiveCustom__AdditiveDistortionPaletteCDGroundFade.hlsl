// Native EFFECT source: Cygames/Effect/AdditiveCustom/AdditiveDistortionPaletteCDGroundFade
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/additivedistortionpalettecdgroundfade.shader
// Native shader pathID -8033655082458882721
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 texcoord4 : TEXCOORD4;
    float4 texcoord11 : TEXCOORD11;
    float4 texcoord12 : TEXCOORD12;
    float4 texcoord13 : TEXCOORD13;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float _AppTime;
float4 _Color;
float _ColorSelect;
float _DistortionScrollU;
float _DistortionScrollV;
float4 _DistortionTex_ST;
float _GroundFade;
float _Height;
float4 _MainTex_ST;
float4 _MaskTex_ST;
CBUFFER_END
float _EnableScrollAppTime;
float2 _GlobalMipBias;
float _GlobalTimeScale;
Texture2D<float4> _DistortionTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskTex;
SamplerState sampler_DistortionTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 2eb630957a4ed358f015d8c23dd0eacdd0afd53f4064b376dde6a6d7276dfd4b; native blob 1; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 color0 : COLOR0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 o4 = 0u;
    uint4 o5 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
    v2.xyzw = asuint(input.texcoord1);
    v3.xyzw = asuint(input.color0);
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
    // DXBC 8: add o2.z, r0.y, -cb2[6].y
    arithmetic = asfloat(r0.yyyy) + asfloat((uint4(asuint(_Height), asuint(_Height), asuint(_Height), asuint(_Height)) ^ 0x80000000u));
    o2.z = asuint(arithmetic).z;
    // DXBC 9: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 10: mad o1.zw, v1.xxxy, cb2[1].xxxy, cb2[1].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y))), asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w))));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 11: mul r0.x, cb0[136].x, cb2[6].w
    arithmetic = asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: mul r0.x, r0.x, l(0x3d4ccccd)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.x = asuint(arithmetic).x;
    // DXBC 13: ge r0.y, l(0x00000000), cb0[139].x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime)))) * 0xffffffffu)).y;
    // DXBC 14: mul r0.z, cb0[15].x, cb0[136].x
    arithmetic = asfloat(uint4(asuint(_Time.x), asuint(_Time.x), asuint(_Time.x), asuint(_Time.x))) * asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale)));
    r0.z = asuint(arithmetic).z;
    // DXBC 15: movc r0.x, r0.y, r0.z, r0.x
    r0.x = (LiveNativeEffectSelect(r0.yyyy, r0.zzzz, r0.xxxx)).x;
    // DXBC 16: mul r0.xy, r0.xxxx, cb2[5].xyxx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_DistortionScrollU), asuint(_DistortionScrollV), asuint(_DistortionScrollU), asuint(_DistortionScrollU)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 17: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 18: mad r0.zw, v1.xxxy, cb2[4].xxxy, cb2[4].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.y))), asfloat(uint4(asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.w))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 19: add o2.xy, r0.xyxx, r0.zwzz
    arithmetic = asfloat(r0.xyxx) + asfloat(r0.zwzz);
    o2.xy = asuint(arithmetic).xy;
    // DXBC 20: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 21: mov o4.xyzw, v1.xyzw
    o4.xyzw = (v1.xyzw).xyzw;
    // DXBC 22: mov o5.xyzw, v2.xyzw
    o5.xyzw = (v2.xyzw).xyzw;
    // DXBC 23: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord13.xy = asfloat(o2).xy;
    result.texcoord4.x = asfloat(o2).z;
    result.color0.xyzw = asfloat(o3).xyzw;
    result.texcoord11.xyzw = asfloat(o4).xyzw;
    result.texcoord12.xyzw = asfloat(o5).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 d4a9801ff047a1b05f13c008cc5bf9c5eb753de72ace092fc08ffebc1119d6bb; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    uint4 v5 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord13.xy);
    v2.z = asuint(input.texcoord4.x);
    v3.xyzw = asuint(input.color0.xyzw);
    v4.xyzw = asuint(input.texcoord11.xyzw);
    v5.xyzw = asuint(input.texcoord12.xyzw);
    // DXBC 0: sample_b r0.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _DistortionTex.SampleBias(sampler_DistortionTex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.xy, r0.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: mad r0.xy, r0.xyxx, v4.zwzz, v1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(v4.zwzz), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.x, r0.x, v5.w
    arithmetic = asfloat(r0.xxxx) + asfloat(v5.wwww);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: add r0.y, -cb1[6].z, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_ColorSelect), asuint(_ColorSelect), asuint(_ColorSelect), asuint(_ColorSelect)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: sample_b r0.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mul r0.xyzw, r0.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul r0.xyzw, r0.xyzw, v3.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v3.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: div_sat r1.x, v2.z, cb1[6].x
    arithmetic = saturate(asfloat(v2.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: mul r1.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r1.w, v5.x, l(0x3c8efa36)
    arithmetic = asfloat(v5.xxxx) * asfloat(uint4(0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u));
    r1.w = asuint(arithmetic).w;
    // DXBC 12: sincos r2.x, r3.x, r1.w
    sincos(asfloat(r1.wwww), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 13: mul r1.w, v5.y, v5.z
    arithmetic = asfloat(v5.yyyy) * asfloat(v5.zzzz);
    r1.w = asuint(arithmetic).w;
    // DXBC 14: mul r2.y, r3.x, r1.w
    arithmetic = asfloat(r3.xxxx) * asfloat(r1.wwww);
    r2.y = asuint(arithmetic).y;
    // DXBC 15: mul r1.w, r2.x, r1.w
    arithmetic = asfloat(r2.xxxx) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 16: mul r3.xyzw, r2.yyyy, l(0x3ed374bc, 0x3e99999a, 0x3f16872b, 0x3f62d0e5)
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(0x3ed374bcu, 0x3e99999au, 0x3f16872bu, 0x3f62d0e5u));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mul r2.xyzw, r2.yyyy, l(0x3f3374bc, 0x3f1645a2, 0x3de978d5, 0x3e991687)
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(0x3f3374bcu, 0x3f1645a2u, 0x3de978d5u, 0x3e991687u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mad r3.yz, v5.zzzz, l(0x00000000, 0x3e991687, 0x3f1645a2, 0x00000000), -r3.yyzy
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x00000000u, 0x3e991687u, 0x3f1645a2u, 0x00000000u)), asfloat((r3.yyzy ^ 0x80000000u)));
    r3.yz = asuint(arithmetic).yz;
    // DXBC 19: mad r3.xw, v5.zzzz, l(0x3f1645a2, 0x00000000, 0x00000000, 0x3de978d5), r3.xxxw
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3f1645a2u, 0x00000000u, 0x00000000u, 0x3de978d5u)), asfloat(r3.xxxw));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 20: mad r3.z, -r1.w, l(0x3f866666), r3.z
    arithmetic = mad(asfloat((r1.wwww ^ 0x80000000u)), asfloat(uint4(0x3f866666u, 0x3f866666u, 0x3f866666u, 0x3f866666u)), asfloat(r3.zzzz));
    r3.z = asuint(arithmetic).z;
    // DXBC 21: mad r3.y, r1.w, l(0x3fa00000), r3.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3fa00000u, 0x3fa00000u, 0x3fa00000u, 0x3fa00000u)), asfloat(r3.yyyy));
    r3.y = asuint(arithmetic).y;
    // DXBC 22: mul r3.z, r1.y, r3.z
    arithmetic = asfloat(r1.yyyy) * asfloat(r3.zzzz);
    r3.z = asuint(arithmetic).z;
    // DXBC 23: mad r3.y, r3.y, r1.x, r3.z
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xxxx), asfloat(r3.zzzz));
    r3.y = asuint(arithmetic).y;
    // DXBC 24: mad r3.z, -r1.w, l(0x3e4fdf3b), r3.w
    arithmetic = mad(asfloat((r1.wwww ^ 0x80000000u)), asfloat(uint4(0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu)), asfloat(r3.wwww));
    r3.z = asuint(arithmetic).z;
    // DXBC 25: mad r3.x, r1.w, l(0x3d0f5c29), r3.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u)), asfloat(r3.xxxx));
    r3.x = asuint(arithmetic).x;
    // DXBC 26: mad r0.z, r3.z, r1.z, r3.y
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r1.zzzz), asfloat(r3.yyyy));
    r0.z = asuint(arithmetic).z;
    // DXBC 27: mad r2.x, v5.z, l(0x3e991687), r2.x
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3e991687u, 0x3e991687u, 0x3e991687u, 0x3e991687u)), asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 28: mad r2.yzw, v5.zzzz, l(0x00000000, 0x3f1645a2, 0x3de978d5, 0x3e991687), -r2.yyzw
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x00000000u, 0x3f1645a2u, 0x3de978d5u, 0x3e991687u)), asfloat((r2.yyzw ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 29: mad r2.x, r1.w, l(0x3e2c0831), r2.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u)), asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 30: mad r2.y, r1.w, l(0x3ea8f5c3), r2.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u)), asfloat(r2.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 31: mul r2.y, r1.y, r2.y
    arithmetic = asfloat(r1.yyyy) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 32: mad r2.x, r2.x, r1.x, r2.y
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xxxx), asfloat(r2.yyyy));
    r2.x = asuint(arithmetic).x;
    // DXBC 33: mad r2.yw, -r1.wwww, l(0x00000000, 0x3efe76c9, 0x00000000, 0x3ea7ef9e), r2.zzzw
    arithmetic = mad(asfloat((r1.wwww ^ 0x80000000u)), asfloat(uint4(0x00000000u, 0x3efe76c9u, 0x00000000u, 0x3ea7ef9eu)), asfloat(r2.zzzw));
    r2.yw = asuint(arithmetic).yw;
    // DXBC 34: mad r1.w, r1.w, l(0x3e958106), r2.z
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3e958106u, 0x3e958106u, 0x3e958106u, 0x3e958106u)), asfloat(r2.zzzz));
    r1.w = asuint(arithmetic).w;
    // DXBC 35: mad r0.x, r2.y, r1.z, r2.x
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.zzzz), asfloat(r2.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 36: mul r1.x, r1.x, r2.w
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 37: mad r1.x, r3.x, r1.y, r1.x
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 38: mad r0.y, r1.w, r1.z, r1.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.zzzz), asfloat(r1.xxxx));
    r0.y = asuint(arithmetic).y;
    // DXBC 39: mul o0.xyzw, r0.xyzw, v3.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v3.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 40: ret
    return asfloat(o0);
}
#endif
