// Native EFFECT source: Cygames/Effect/Transparent/TransparentGallopFog
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentgallopfog.shader
// Native shader pathID -5342070478988650857
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord8 : TEXCOORD8;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float4 _LightProbeColor;
float4 _MainTex_ST;
CBUFFER_END
float2 _GlobalMipBias;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float4 _Global_FogWorld_Origin;
float _Global_MaxDensity;
float _Global_MaxHeight;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 bbe80e155d0f0a1b87f21a0441b96df928844a63bc12a169b1d7b0b1860112ac; native blob 1; parameter blob 0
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
    // DXBC 8: mul r0.w, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.w = asuint(arithmetic).w;
    // DXBC 9: mad r0.w, cb0[64].z, r0.x, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mad r0.w, cb0[66].z, r0.z, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 11: add r0.w, r0.w, cb0[67].z
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.w = asuint(arithmetic).w;
    // DXBC 12: add r0.w, -r0.w, -cb0[140].w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 13: add r1.xyz, r0.xyzx, -cb0[143].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogWorld_Origin.x), asuint(_Global_FogWorld_Origin.y), asuint(_Global_FogWorld_Origin.z), asuint(_Global_FogWorld_Origin.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 14: div o1.w, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o1.w = asuint(arithmetic).w;
    // DXBC 15: add r0.xyz, r1.xyzx, -cb0[140].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_Global_FogMinDistance.x), asuint(_Global_FogMinDistance.y), asuint(_Global_FogMinDistance.z), asuint(_Global_FogMinDistance.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: div r0.xyzw, r0.xyzw, cb0[141].xyzw
    arithmetic = asfloat(r0.xyzw) / asfloat(uint4(asuint(_Global_FogLength.x), asuint(_Global_FogLength.y), asuint(_Global_FogLength.z), asuint(_Global_FogLength.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: dp3 r0.x, |r0.xyzx|, |r0.xyzx|
    arithmetic = (dot((asfloat((r0.xyzx & 0x7fffffffu))).xyz, (asfloat((r0.xyzx & 0x7fffffffu))).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 18: add_sat o1.z, r0.w, r0.x
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(r0.xxxx));
    o1.z = asuint(arithmetic).z;
    // DXBC 19: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 20: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 21: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord8.xy = asfloat(o1).zw;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 943ae36a51b41d2550a973b839ede571642fb02d0d1ef69416c2f25befdf56e9; native blob 3; parameter blob 2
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
    v1.zw = asuint(input.texcoord8.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: add r0.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mad_sat r0.x, r0.x, r0.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r1.xyzw, r1.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r1.xyzw, v2.xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(v2.xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r0.yzw, r1.xxyz, cb1[2].xxyz, -cb0[139].xxyz
    arithmetic = mad(asfloat(r1.xxyz), asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z))), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z)) ^ 0x80000000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 6: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 7: mad o0.xyz, r0.xxxx, r0.yzwy, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yzwy), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 8: ret
    return asfloat(o0);
}
#endif
