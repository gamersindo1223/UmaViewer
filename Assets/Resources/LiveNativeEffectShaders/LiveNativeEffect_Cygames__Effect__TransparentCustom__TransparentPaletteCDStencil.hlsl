// Native EFFECT source: Cygames/Effect/TransparentCustom/TransparentPaletteCDStencil
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentpalettecdstencil.shader
// Native shader pathID -7874823005277287759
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
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float4 _MainTex_ST;
float4 _MaskTex_ST;
CBUFFER_END
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 7011f37c9bb655e393657b911fed0273820b871d51b907387c03869ba30e03b6; native blob 1; parameter blob 0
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
    // DXBC 10: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 11: mov o3.xyzw, v1.xyzw
    o3.xyzw = (v1.xyzw).xyzw;
    // DXBC 12: mov o4.xyzw, v2.xyzw
    o4.xyzw = (v2.xyzw).xyzw;
    // DXBC 13: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord11.xyzw = asfloat(o3).xyzw;
    result.texcoord12.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 282f37e090463fd4aaf7904468cefc3818b44dc9bf44cb3183140ea0616ee4a3; native blob 3; parameter blob 2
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xyzw = asuint(input.texcoord11.xyzw);
    v4.xyzw = asuint(input.texcoord12.xyzw);
    // DXBC 0: mul r0.x, v4.x, l(0x3c8efa36)
    arithmetic = asfloat(v4.xxxx) * asfloat(uint4(0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u, 0x3c8efa36u));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: sincos r0.x, r1.x, r0.x
    sincos(asfloat(r0.xxxx), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 2: mul r0.y, v4.y, v4.z
    arithmetic = asfloat(v4.yyyy) * asfloat(v4.zzzz);
    r0.y = asuint(arithmetic).y;
    // DXBC 3: mul r0.z, r1.x, r0.y
    arithmetic = asfloat(r1.xxxx) * asfloat(r0.yyyy);
    r0.z = asuint(arithmetic).z;
    // DXBC 4: mul r0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: mul r1.xyzw, r0.zzzz, l(0x3ed374bc, 0x3e99999a, 0x3f16872b, 0x3f62d0e5)
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(0x3ed374bcu, 0x3e99999au, 0x3f16872bu, 0x3f62d0e5u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r2.xyzw, r0.zzzz, l(0x3f3374bc, 0x3f1645a2, 0x3de978d5, 0x3e991687)
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(0x3f3374bcu, 0x3f1645a2u, 0x3de978d5u, 0x3e991687u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r0.yz, v4.zzzz, l(0x00000000, 0x3e991687, 0x3f1645a2, 0x00000000), -r1.yyzy
    arithmetic = mad(asfloat(v4.zzzz), asfloat(uint4(0x00000000u, 0x3e991687u, 0x3f1645a2u, 0x00000000u)), asfloat((r1.yyzy ^ 0x80000000u)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 8: mad r1.xy, v4.zzzz, l(0x3f1645a2, 0x3de978d5, 0x00000000, 0x00000000), r1.xwxx
    arithmetic = mad(asfloat(v4.zzzz), asfloat(uint4(0x3f1645a2u, 0x3de978d5u, 0x00000000u, 0x00000000u)), asfloat(r1.xwxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad r0.y, r0.x, l(0x3fa00000), r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3fa00000u, 0x3fa00000u, 0x3fa00000u, 0x3fa00000u)), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: mad r0.z, -r0.x, l(0x3f866666), r0.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3f866666u, 0x3f866666u, 0x3f866666u, 0x3f866666u)), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 11: sample_b r3.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: add r3.x, r3.x, v3.z
    arithmetic = asfloat(r3.xxxx) + asfloat(v3.zzzz);
    r3.x = asuint(arithmetic).x;
    // DXBC 13: add r3.y, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.y = asuint(arithmetic).y;
    // DXBC 14: sample_b r3.xyzw, r3.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(r3.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mul r3.xyzw, r3.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r3.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mul r3.xyzw, r3.xyzw, v2.xyzw
    arithmetic = asfloat(r3.xyzw) * asfloat(v2.xyzw);
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mul r0.z, r0.z, r3.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r3.yyyy);
    r0.z = asuint(arithmetic).z;
    // DXBC 18: mad r0.y, r0.y, r3.x, r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat(r0.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 19: mad r0.z, -r0.x, l(0x3e4fdf3b), r1.y
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu, 0x3e4fdf3bu)), asfloat(r1.yyyy));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: mad r0.w, r0.x, l(0x3d0f5c29), r1.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u, 0x3d0f5c29u)), asfloat(r1.xxxx));
    r0.w = asuint(arithmetic).w;
    // DXBC 21: mad r1.z, r0.z, r3.z, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r3.zzzz), asfloat(r0.yyyy));
    r1.z = asuint(arithmetic).z;
    // DXBC 22: mad r0.y, v4.z, l(0x3e991687), r2.x
    arithmetic = mad(asfloat(v4.zzzz), asfloat(uint4(0x3e991687u, 0x3e991687u, 0x3e991687u, 0x3e991687u)), asfloat(r2.xxxx));
    r0.y = asuint(arithmetic).y;
    // DXBC 23: mad r2.xyz, v4.zzzz, l(0x3f1645a2, 0x3de978d5, 0x3e991687, 0x00000000), -r2.yzwy
    arithmetic = mad(asfloat(v4.zzzz), asfloat(uint4(0x3f1645a2u, 0x3de978d5u, 0x3e991687u, 0x00000000u)), asfloat((r2.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r0.y, r0.x, l(0x3e2c0831), r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u, 0x3e2c0831u)), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 25: mad r0.z, r0.x, l(0x3ea8f5c3), r2.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u, 0x3ea8f5c3u)), asfloat(r2.xxxx));
    r0.z = asuint(arithmetic).z;
    // DXBC 26: mul r0.z, r3.y, r0.z
    arithmetic = asfloat(r3.yyyy) * asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 27: mad r0.y, r0.y, r3.x, r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat(r0.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 28: mad r2.xz, -r0.xxxx, l(0x3efe76c9, 0x00000000, 0x3ea7ef9e, 0x00000000), r2.yyzy
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3efe76c9u, 0x00000000u, 0x3ea7ef9eu, 0x00000000u)), asfloat(r2.yyzy));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 29: mad r0.x, r0.x, l(0x3e958106), r2.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3e958106u, 0x3e958106u, 0x3e958106u, 0x3e958106u)), asfloat(r2.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 30: mad r1.x, r2.x, r3.z, r0.y
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.zzzz), asfloat(r0.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 31: mul r0.y, r3.x, r2.z
    arithmetic = asfloat(r3.xxxx) * asfloat(r2.zzzz);
    r0.y = asuint(arithmetic).y;
    // DXBC 32: mad r0.y, r0.w, r3.y, r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.yyyy), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 33: mad r1.y, r0.x, r3.z, r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.zzzz), asfloat(r0.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 34: mov r1.w, r3.w
    r1.w = (r3.wwww).w;
    // DXBC 35: mul o0.xyzw, r1.xyzw, v2.xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(v2.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif
