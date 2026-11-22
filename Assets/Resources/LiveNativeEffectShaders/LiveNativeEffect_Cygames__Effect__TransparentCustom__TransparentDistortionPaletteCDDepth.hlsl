// Native EFFECT source: Cygames/Effect/TransparentCustom/TransparentDistortionPaletteCDDepth
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentdistortionpalettecddepth.shader
// Native shader pathID 1546678696731537783
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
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
float4 _MainTex_ST;
float4 _MaskTex_ST;
CBUFFER_END
float _DepthCutOff;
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
// DXBC SHA256 d9d15041bcea9c92028eff095680b365e192be08f24ccea68737b17ad21c7fa5; native blob 1; parameter blob 0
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
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad o1.zw, v1.xxxy, cb2[1].xxxy, cb2[1].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y))), asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w))));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: mul r0.x, cb0[136].x, cb2[6].y
    arithmetic = asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mul r0.x, r0.x, l(0x3d4ccccd)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: ge r0.y, l(0x00000000), cb0[139].x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime)))) * 0xffffffffu)).y;
    // DXBC 13: mul r0.z, cb0[15].x, cb0[136].x
    arithmetic = asfloat(uint4(asuint(_Time.x), asuint(_Time.x), asuint(_Time.x), asuint(_Time.x))) * asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale)));
    r0.z = asuint(arithmetic).z;
    // DXBC 14: movc r0.x, r0.y, r0.z, r0.x
    r0.x = (LiveNativeEffectSelect(r0.yyyy, r0.zzzz, r0.xxxx)).x;
    // DXBC 15: mul r0.xy, r0.xxxx, cb2[5].xyxx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_DistortionScrollU), asuint(_DistortionScrollV), asuint(_DistortionScrollU), asuint(_DistortionScrollU)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 16: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 17: mad r0.zw, v1.xxxy, cb2[4].xxxy, cb2[4].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.y))), asfloat(uint4(asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.w))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 18: add o2.xy, r0.xyxx, r0.zwzz
    arithmetic = asfloat(r0.xyxx) + asfloat(r0.zwzz);
    o2.xy = asuint(arithmetic).xy;
    // DXBC 19: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 20: mov o4.xyzw, v1.xyzw
    o4.xyzw = (v1.xyzw).xyzw;
    // DXBC 21: mov o5.xyzw, v2.xyzw
    o5.xyzw = (v2.xyzw).xyzw;
    // DXBC 22: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord13.xy = asfloat(o2).xy;
    result.color0.xyzw = asfloat(o3).xyzw;
    result.texcoord11.xyzw = asfloat(o4).xyzw;
    result.texcoord12.xyzw = asfloat(o5).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 667341d56eb5ee2daf98703a0854577d7e1319e77e87dd05e25f8baae4ceaa4c; native blob 3; parameter blob 2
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
    // DXBC 5: add r0.y, -cb1[6].x, l(0x3f800000)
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
    // DXBC 9: mul r1.x, v5.x, l(0x3c8efa36)
    arithmetic = asfloat(v5.xxxx) * asfloat(uint4(0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: sincos r1.x, r2.x, r1.x
    sincos(asfloat(r1.xxxx), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 11: mul r1.y, v5.y, v5.z
    arithmetic = asfloat(v5.yyyy) * asfloat(v5.zzzz);
    r1.y = asuint(arithmetic).y;
    // DXBC 12: mul r1.z, r2.x, r1.y
    arithmetic = asfloat(r2.xxxx) * asfloat(r1.yyyy);
    r1.z = asuint(arithmetic).z;
    // DXBC 13: mul r1.x, r1.x, r1.y
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 14: mul r2.xyzw, r1.zzzz, l(0x3ed374bc, 0x3e99999a, 0x3f16872b, 0x3f62d0e5)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3ed374bcu, 0x3e99999au, 0x3f16872bu, 0x3f62d0e5u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mul r3.xyzw, r1.zzzz, l(0x3f3374bc, 0x3f1645a2, 0x3de978d5, 0x3e991687)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3f3374bcu, 0x3f1645a2u, 0x3de978d5u, 0x3e991687u));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mad r1.yz, v5.zzzz, l(0x00000000, 0x3e991687, 0x3f1645a2, 0x00000000), -r2.yyzy
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x00000000u, 0x3e991687u, 0x3f1645a2u, 0x00000000u)), asfloat((r2.yyzy ^ 0x80000000u)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 17: mad r2.xy, v5.zzzz, l(0x3f1645a2, 0x3de978d5, 0x00000000, 0x00000000), r2.xwxx
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3f1645a2u, 0x3de978d5u, 0x00000000u, 0x00000000u)), asfloat(r2.xwxx));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 18: mad r1.z, -r1.x, l(0x3f866666), r1.z
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3f866666u, 0x3f866666u, 0x3f866666u, 0x3f866666u)), asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 19: mad r1.y, r1.x, l(0x3fa00000), r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3fa00000u, 0x3fa00000u, 0x3fa00000u, 0x3fa00000u)), asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 20: mul r1.z, r0.y, r1.z
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.zzzz);
    r1.z = asuint(arithmetic).z;
    // DXBC 21: mad r1.y, r1.y, r0.x, r1.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 22: mad r1.z, -r1.x, l(0x3e4fdf3b), r2.y
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu)), asfloat(r2.yyyy));
    r1.z = asuint(arithmetic).z;
    // DXBC 23: mad r1.w, r1.x, l(0x3d0f5c29), r2.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u)), asfloat(r2.xxxx));
    r1.w = asuint(arithmetic).w;
    // DXBC 24: mad r2.z, r1.z, r0.z, r1.y
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.zzzz), asfloat(r1.yyyy));
    r2.z = asuint(arithmetic).z;
    // DXBC 25: mad r1.y, v5.z, l(0x3e991687), r3.x
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3e991687u, 0x3e991687u, 0x3e991687u, 0x3e991687u)), asfloat(r3.xxxx));
    r1.y = asuint(arithmetic).y;
    // DXBC 26: mad r3.xyz, v5.zzzz, l(0x3f1645a2, 0x3de978d5, 0x3e991687, 0x00000000), -r3.yzwy
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3f1645a2u, 0x3de978d5u, 0x3e991687u, 0x00000000u)), asfloat((r3.yzwy ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mad r1.y, r1.x, l(0x3e2c0831), r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u)), asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 28: mad r1.z, r1.x, l(0x3ea8f5c3), r3.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u)), asfloat(r3.xxxx));
    r1.z = asuint(arithmetic).z;
    // DXBC 29: mul r1.z, r0.y, r1.z
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.zzzz);
    r1.z = asuint(arithmetic).z;
    // DXBC 30: mad r1.y, r1.y, r0.x, r1.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 31: mad r3.xz, -r1.xxxx, l(0x3efe76c9, 0x00000000, 0x3ea7ef9e, 0x00000000), r3.yyzy
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3efe76c9u, 0x00000000u, 0x3ea7ef9eu, 0x00000000u)), asfloat(r3.yyzy));
    r3.xz = asuint(arithmetic).xz;
    // DXBC 32: mad r1.x, r1.x, l(0x3e958106), r3.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3e958106u, 0x3e958106u, 0x3e958106u, 0x3e958106u)), asfloat(r3.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 33: mad r2.x, r3.x, r0.z, r1.y
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.zzzz), asfloat(r1.yyyy));
    r2.x = asuint(arithmetic).x;
    // DXBC 34: mul r0.x, r0.x, r3.z
    arithmetic = asfloat(r0.xxxx) * asfloat(r3.zzzz);
    r0.x = asuint(arithmetic).x;
    // DXBC 35: mad r0.x, r1.w, r0.y, r0.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 36: mad r2.y, r1.x, r0.z, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r2.y = asuint(arithmetic).y;
    // DXBC 37: mov r2.w, r0.w
    r2.w = (r0.wwww).w;
    // DXBC 38: mul o0.xyzw, r2.xyzw, v3.xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(v3.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 39: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 2
// DXBC SHA256 d0cd8ef0b0de65f4d7f66e64f4e7733dfa84da026323a6bf43231369eb774455; native blob 4; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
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
    // DXBC 5: add r0.y, -cb1[6].x, l(0x3f800000)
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
    // DXBC 9: mul r1.x, v5.y, v5.z
    arithmetic = asfloat(v5.yyyy) * asfloat(v5.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 10: mul r1.y, v5.x, l(0x3c8efa36)
    arithmetic = asfloat(v5.xxxx) * asfloat(uint4(0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u));
    r1.y = asuint(arithmetic).y;
    // DXBC 11: sincos r2.x, r3.x, r1.y
    sincos(asfloat(r1.yyyy), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 12: mul r1.y, r1.x, r3.x
    arithmetic = asfloat(r1.xxxx) * asfloat(r3.xxxx);
    r1.y = asuint(arithmetic).y;
    // DXBC 13: mul r1.x, r1.x, r2.x
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 14: mul r2.xyzw, r1.yyyy, l(0x3f3374bc, 0x3f1645a2, 0x3de978d5, 0x3e991687)
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(0x3f3374bcu, 0x3f1645a2u, 0x3de978d5u, 0x3e991687u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mad r1.z, v5.z, l(0x3e991687), r2.x
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3e991687u, 0x3e991687u, 0x3e991687u, 0x3e991687u)), asfloat(r2.xxxx));
    r1.z = asuint(arithmetic).z;
    // DXBC 16: mad r1.z, r1.x, l(0x3e2c0831), r1.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u)), asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 17: mad r2.xyz, v5.zzzz, l(0x3f1645a2, 0x3de978d5, 0x3e991687, 0x00000000), -r2.yzwy
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x3f1645a2u, 0x3de978d5u, 0x3e991687u, 0x00000000u)), asfloat((r2.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.w, r1.x, l(0x3ea8f5c3), r2.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u)), asfloat(r2.xxxx));
    r1.w = asuint(arithmetic).w;
    // DXBC 19: mul r1.w, r0.y, r1.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 20: mad r1.z, r1.z, r0.x, r1.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.xxxx), asfloat(r1.wwww));
    r1.z = asuint(arithmetic).z;
    // DXBC 21: mad r2.xz, -r1.xxxx, l(0x3efe76c9, 0x00000000, 0x3ea7ef9e, 0x00000000), r2.yyzy
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3efe76c9u, 0x00000000u, 0x3ea7ef9eu, 0x00000000u)), asfloat(r2.yyzy));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 22: mul r1.w, r0.x, r2.z
    arithmetic = asfloat(r0.xxxx) * asfloat(r2.zzzz);
    r1.w = asuint(arithmetic).w;
    // DXBC 23: mad r3.x, r2.x, r0.z, r1.z
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r0.zzzz), asfloat(r1.zzzz));
    r3.x = asuint(arithmetic).x;
    // DXBC 24: mul r4.xyzw, r1.yyyy, l(0x3ed374bc, 0x3e99999a, 0x3f16872b, 0x3f62d0e5)
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(0x3ed374bcu, 0x3e99999au, 0x3f16872bu, 0x3f62d0e5u));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r1.yz, v5.zzzz, l(0x00000000, 0x3f1645a2, 0x3de978d5, 0x00000000), r4.xxwx
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x00000000u, 0x3f1645a2u, 0x3de978d5u, 0x00000000u)), asfloat(r4.xxwx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 26: mad r1.y, r1.x, l(0x3d0f5c29), r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u)), asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 27: mad r1.y, r1.y, r0.y, r1.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat(r1.wwww));
    r1.y = asuint(arithmetic).y;
    // DXBC 28: mad r1.w, r1.x, l(0x3e958106), r2.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3e958106u, 0x3e958106u, 0x3e958106u, 0x3e958106u)), asfloat(r2.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 29: mad r3.y, r1.w, r0.z, r1.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.zzzz), asfloat(r1.yyyy));
    r3.y = asuint(arithmetic).y;
    // DXBC 30: mad r1.yw, v5.zzzz, l(0x00000000, 0x3e991687, 0x00000000, 0x3f1645a2), -r4.yyyz
    arithmetic = mad(asfloat(v5.zzzz), asfloat(uint4(0x00000000u, 0x3e991687u, 0x00000000u, 0x3f1645a2u)), asfloat((r4.yyyz ^ 0x80000000u)));
    r1.yw = asuint(arithmetic).yw;
    // DXBC 31: mad r1.y, r1.x, l(0x3fa00000), r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3fa00000u, 0x3fa00000u, 0x3fa00000u, 0x3fa00000u)), asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 32: mad r1.w, -r1.x, l(0x3f866666), r1.w
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3f866666u, 0x3f866666u, 0x3f866666u, 0x3f866666u)), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 33: mul r0.y, r0.y, r1.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mad r0.x, r1.y, r0.x, r0.y
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 35: mad r0.y, -r1.x, l(0x3e4fdf3b), r1.z
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu)), asfloat(r1.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 36: mad r3.z, r0.y, r0.z, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r3.z = asuint(arithmetic).z;
    // DXBC 37: mov r3.w, r0.w
    r3.w = (r0.wwww).w;
    // DXBC 38: mul r0.xyzw, r3.xyzw, v3.xyzw
    arithmetic = asfloat(r3.xyzw) * asfloat(v3.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 39: lt r1.x, r0.w, cb0[139].y
    r1.x = ((uint4(asfloat(r0.wwww) < asfloat(uint4(asuint(_DepthCutOff), asuint(_DepthCutOff), asuint(_DepthCutOff), asuint(_DepthCutOff)))) * 0xffffffffu)).x;
    // DXBC 40: discard_nz r1.x
    if ((r1.xxxx).x != 0u) discard;
    // DXBC 41: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 42: ret
    return asfloat(o0);
}
#endif
