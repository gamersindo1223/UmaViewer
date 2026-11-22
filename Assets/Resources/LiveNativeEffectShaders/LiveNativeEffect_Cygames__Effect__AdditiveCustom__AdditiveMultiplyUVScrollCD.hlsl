// Native EFFECT source: Cygames/Effect/AdditiveCustom/AdditiveMultiplyUVScrollCD
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/additivemultiplyuvscrollcd.shader
// Native shader pathID 8935169701945806100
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
float4 _Color;
float4 _FillColor;
float4 _MainTex_ST;
CBUFFER_END
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
Texture2D<float4> _MultiplyTex;
SamplerState sampler_MainTex;
SamplerState sampler_MultiplyTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 06db994b3a41fd861e549b246bb88169e349c74f9c4d89dd9b82e571efdc1eb2; native blob 1; parameter blob 0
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
    // DXBC 8: mad r0.xy, v1.xyxx, v1.zwzz, v2.xyxx
    arithmetic = mad(asfloat(v1.xyxx), asfloat(v1.zwzz), asfloat(v2.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: mad o1.xy, r0.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 10: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 11: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 28e70f1354cf5a0df776c57a637a2057128532c560c696a6917651873fd0ee36; native blob 3; parameter blob 2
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
    // DXBC 1: mul r0.xyz, r0.xyzx, cb1[1].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mul r0.xyz, r0.xyzx, cb1[2].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add_sat r0.xyz, r0.xyzx, r0.xyzx
    arithmetic = saturate(asfloat(r0.xyzx) + asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 5: dp3 r0.w, r0.xyzx, l(0x3e99999a, 0x3f170a3d, 0x3de147ae, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e99999au, 0x3f170a3du, 0x3de147aeu, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mov o0.xyz, r0.xyzx
    o0.xyz = (r0.xyzx).xyz;
    // DXBC 7: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MultiplyTex.SampleBias(sampler_MultiplyTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul o0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    o0.w = asuint(arithmetic).w;
    // DXBC 9: ret
    return asfloat(o0);
}
#endif
