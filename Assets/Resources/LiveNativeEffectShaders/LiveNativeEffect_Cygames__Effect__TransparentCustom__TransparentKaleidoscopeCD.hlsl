// Native EFFECT source: Cygames/Effect/TransparentCustom/TransparentKaleidoscopeCD
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentkaleidoscopecd.shader
// Native shader pathID 606271892595078354
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord11 : TEXCOORD11;
    float4 texcoord12 : TEXCOORD12;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float4 _MainTex_ST;
CBUFFER_END
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 4bed4cd8b3c01af3239e0b83f0a390f2553049c91a454cb1d0bdeea5484592c1; native blob 1; parameter blob 0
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
    // DXBC 9: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 10: mov o3.xyzw, v1.xyzw
    o3.xyzw = (v1.xyzw).xyzw;
    // DXBC 11: mov o4.xyzw, v2.xyzw
    o4.xyzw = (v2.xyzw).xyzw;
    // DXBC 12: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord11.xyzw = asfloat(o3).xyzw;
    result.texcoord12.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 f00bb98394794e1b6d2e65a5085dceda0b8e97d6dd3ff4137db8ee578e1051dc; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xyzw = asuint(input.texcoord11.xyzw);
    v4.xyzw = asuint(input.texcoord12.xyzw);
    // DXBC 0: add r0.xy, v1.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v1.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xy, r0.xyxx, v4.zzzz
    arithmetic = asfloat(r0.xyxx) * asfloat(v4.zzzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: max r0.z, |r0.y|, |r0.x|
    arithmetic = max(asfloat((r0.yyyy & 0x7fffffffu)), asfloat((r0.xxxx & 0x7fffffffu)));
    r0.z = asuint(arithmetic).z;
    // DXBC 3: div r0.z, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.z
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 4: min r0.w, |r0.y|, |r0.x|
    arithmetic = min(asfloat((r0.yyyy & 0x7fffffffu)), asfloat((r0.xxxx & 0x7fffffffu)));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.z, r0.z, r0.w
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.wwww);
    r0.z = asuint(arithmetic).z;
    // DXBC 6: mul r0.w, r0.z, r0.z
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 7: mad r1.x, r0.w, l(0x3caaae5f), l(0xbdae5a36)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3caaae5fu, 0x3caaae5fu, 0x3caaae5fu, 0x3caaae5fu)), asfloat(uint4(0xbdae5a36u, 0xbdae5a36u, 0xbdae5a36u, 0xbdae5a36u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 8: mad r1.x, r0.w, r1.x, l(0x3e3876e2)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(uint4(0x3e3876e2u, 0x3e3876e2u, 0x3e3876e2u, 0x3e3876e2u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 9: mad r1.x, r0.w, r1.x, l(0xbea91d04)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(uint4(0xbea91d04u, 0xbea91d04u, 0xbea91d04u, 0xbea91d04u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: mad r0.w, r0.w, r1.x, l(0x3f7ff738)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(uint4(0x3f7ff738u, 0x3f7ff738u, 0x3f7ff738u, 0x3f7ff738u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 11: mul r1.x, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) * asfloat(r0.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 12: mad r1.x, r1.x, l(0xc0000000), l(0x3fc90fdb)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3fc90fdbu, 0x3fc90fdbu, 0x3fc90fdbu, 0x3fc90fdbu)));
    r1.x = asuint(arithmetic).x;
    // DXBC 13: lt r1.y, |r0.y|, |r0.x|
    r1.y = ((uint4(asfloat((r0.yyyy & 0x7fffffffu)) < asfloat((r0.xxxx & 0x7fffffffu))) * 0xffffffffu)).y;
    // DXBC 14: and r1.x, r1.y, r1.x
    r1.x = ((r1.yyyy & r1.xxxx)).x;
    // DXBC 15: mad r0.z, r0.z, r0.w, r1.x
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r1.xxxx));
    r0.z = asuint(arithmetic).z;
    // DXBC 16: lt r0.w, -r0.y, r0.y
    r0.w = ((uint4(asfloat((r0.yyyy ^ 0x80000000u)) < asfloat(r0.yyyy)) * 0xffffffffu)).w;
    // DXBC 17: and r0.w, r0.w, l(0xc0490fdb)
    r0.w = ((r0.wwww & uint4(0xc0490fdbu, 0xc0490fdbu, 0xc0490fdbu, 0xc0490fdbu))).w;
    // DXBC 18: add r0.z, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) + asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 19: min r0.w, -r0.y, r0.x
    arithmetic = min(asfloat((r0.yyyy ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.w = asuint(arithmetic).w;
    // DXBC 20: lt r0.w, r0.w, -r0.w
    r0.w = ((uint4(asfloat(r0.wwww) < asfloat((r0.wwww ^ 0x80000000u))) * 0xffffffffu)).w;
    // DXBC 21: max r1.x, -r0.y, r0.x
    arithmetic = max(asfloat((r0.yyyy ^ 0x80000000u)), asfloat(r0.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 22: dp2 r0.x, r0.xyxx, r0.xyxx
    arithmetic = (dot((asfloat(r0.xyxx)).xy, (asfloat(r0.xyxx)).xy)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 23: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 24: ge r0.y, r1.x, -r1.x
    r0.y = ((uint4(asfloat(r1.xxxx) >= asfloat((r1.xxxx ^ 0x80000000u))) * 0xffffffffu)).y;
    // DXBC 25: and r0.y, r0.y, r0.w
    r0.y = ((r0.yyyy & r0.wwww)).y;
    // DXBC 26: movc r0.y, r0.y, -r0.z, r0.z
    r0.y = (LiveNativeEffectSelect(r0.yyyy, (r0.zzzz ^ 0x80000000u), r0.zzzz)).y;
    // DXBC 27: div r0.z, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), v4.x
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(v4.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 28: mul r0.zw, r0.zzzz, l(0x00000000, 0x00000000, 0x40c90ff9, 0x40490ff9)
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(0x00000000u, 0x00000000u, 0x40c90ff9u, 0x40490ff9u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 29: div r0.y, |r0.y|, r0.z
    arithmetic = asfloat((r0.yyyy & 0x7fffffffu)) / asfloat(r0.zzzz);
    r0.y = asuint(arithmetic).y;
    // DXBC 30: ge r1.x, r0.y, -r0.y
    r1.x = ((uint4(asfloat(r0.yyyy) >= asfloat((r0.yyyy ^ 0x80000000u))) * 0xffffffffu)).x;
    // DXBC 31: frc r0.y, |r0.y|
    arithmetic = frac(asfloat((r0.yyyy & 0x7fffffffu)));
    r0.y = asuint(arithmetic).y;
    // DXBC 32: movc r0.y, r1.x, r0.y, -r0.y
    r0.y = (LiveNativeEffectSelect(r1.xxxx, r0.yyyy, (r0.yyyy ^ 0x80000000u))).y;
    // DXBC 33: mad r0.y, r0.y, r0.z, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.zzzz), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 34: add r0.y, |r0.y|, v4.y
    arithmetic = asfloat((r0.yyyy & 0x7fffffffu)) + asfloat(v4.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: sincos r1.x, r2.x, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 36: mov r2.y, r1.x
    r2.y = (r1.xxxx).y;
    // DXBC 37: mad r0.xy, r0.xxxx, r2.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 38: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 39: mul r0.xyzw, r0.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 40: mul o0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 41: ret
    return asfloat(o0);
}
#endif
