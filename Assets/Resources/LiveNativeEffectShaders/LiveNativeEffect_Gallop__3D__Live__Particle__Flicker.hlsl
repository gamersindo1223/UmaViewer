// Native EFFECT source: Gallop/3D/Live/Particle/Flicker
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/3d/live/particle/particleflicker.shader
// Native shader pathID -5696071313614318610
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float _FlickerDarkRate;
float _FlickerLightRate;
float4 _MainTex_ST;
float _Timer;
float _WaveRate;
CBUFFER_END
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 890069bf4c9512920f883566d7d1002ea90742b2594ec17298e0ed543cb24203; native blob 1; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float3 normal0 : NORMAL0;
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
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyz = asuint(input.normal0);
    v3.xyzw = asuint(input.color0);
    // DXBC 0: mul r0.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[0].xyzx, v0.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[2].xyzx, v0.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r0.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r0.w, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: add r0.w, r0.z, r0.w
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mad r0.w, cb2[4].z, l(0x40a00000), r0.w
    arithmetic = mad(asfloat(uint4(asuint(_Timer), asuint(_Timer), asuint(_Timer), asuint(_Timer))), asfloat(uint4(0x40a00000u, 0x40a00000u, 0x40a00000u, 0x40a00000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: sincos null, r0.w, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(cosineValue).w;
    // DXBC 8: add r1.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mul r1.xyz, r0.wwww, v2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(v2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mad r0.xyz, r1.xyzx, cb2[4].wwww, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_WaveRate), asuint(_WaveRate), asuint(_WaveRate), asuint(_WaveRate))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mul r1.xyz, r0.yyyy, cb1[5].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyw, cb1[4].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 14: mad r0.xyz, cb1[6].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r0.xyz, r0.xyzx, cb1[7].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r1.xyzw, r0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mad r1.xyzw, cb1[0].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mad r0.xyzw, cb1[2].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 25: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 26: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 d2c36eeda281ab2a2c89525d1bd1d98085e30541ac8a2e096e41a936128aaa50; native blob 3; parameter blob 2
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
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r1.xyz, -r0.xyzx, v2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(v2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r1.xyz, r1.xyzx, cb1[2].wwww, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_FlickerLightRate), asuint(_FlickerLightRate), asuint(_FlickerLightRate), asuint(_FlickerLightRate))), asfloat(r0.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mad r1.xyz, -r0.xyzx, cb1[3].xxxx, r1.xyzx
    arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(uint4(asuint(_FlickerDarkRate), asuint(_FlickerDarkRate), asuint(_FlickerDarkRate), asuint(_FlickerDarkRate))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: mul r0.xyz, r0.xyzx, cb1[3].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_FlickerDarkRate), asuint(_FlickerDarkRate), asuint(_FlickerDarkRate), asuint(_FlickerDarkRate)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r0.w, v2.w, l(0x41b80000)
    arithmetic = asfloat(v2.wwww) * asfloat(uint4(0x41b80000u, 0x41b80000u, 0x41b80000u, 0x41b80000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: mad r0.w, cb1[4].z, l(0x41000000), r0.w
    arithmetic = mad(asfloat(uint4(asuint(_Timer), asuint(_Timer), asuint(_Timer), asuint(_Timer))), asfloat(uint4(0x41000000u, 0x41000000u, 0x41000000u, 0x41000000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 9: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mad o0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mad o0.w, -r0.w, l(0x3e800000), l(0x3e800000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(0x3e800000u, 0x3e800000u, 0x3e800000u, 0x3e800000u)), asfloat(uint4(0x3e800000u, 0x3e800000u, 0x3e800000u, 0x3e800000u)));
    o0.w = asuint(arithmetic).w;
    // DXBC 12: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 2
// DXBC SHA256 bcec9316ce96ca089f54ed68c98443ee7c334f97eac94de6abc2cb8973b0947a; native blob 4; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float3 normal0 : NORMAL0;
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
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyz = asuint(input.normal0);
    v3.xyzw = asuint(input.color0);
    // DXBC 0: mul r0.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[0].xyzx, v0.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[2].xyzx, v0.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r0.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r0.w, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: add r0.w, r0.z, r0.w
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mad r0.w, cb2[4].z, l(0x40a00000), r0.w
    arithmetic = mad(asfloat(uint4(asuint(_Timer), asuint(_Timer), asuint(_Timer), asuint(_Timer))), asfloat(uint4(0x40a00000u, 0x40a00000u, 0x40a00000u, 0x40a00000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: sincos null, r0.w, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(cosineValue).w;
    // DXBC 8: add r1.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mul r1.xyz, r0.wwww, v2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(v2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mad r0.xyz, r1.xyzx, cb2[4].wwww, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_WaveRate), asuint(_WaveRate), asuint(_WaveRate), asuint(_WaveRate))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mul r1.xyz, r0.yyyy, cb1[5].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyw, cb1[4].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 14: mad r0.xyz, cb1[6].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r0.xyz, r0.xyzx, cb1[7].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r1.xyzw, r0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mad r1.xyzw, cb1[0].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mad r0.xyzw, cb1[2].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mov o1.xy, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.xy = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xy;
    // DXBC 25: mov o2.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 26: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 3
// DXBC SHA256 91d43c1b9e82f0c1a2a05f6f3043e88a537a1c5ddaf63ee01f7636f3864d3247; native blob 6; parameter blob 5
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif
