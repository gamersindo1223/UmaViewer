// Native source: Gallop/3D/Chara/AttachableEffectFresnel
// Asset path: assets/_gallop/resources/shader/3d/character/particleattachableeffectfresnel.shader
// Native pathID: 8897252237628087362
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 32
float4 _Color;
// Native byte offsets: 48
float _ColorPower;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 16
float _Strength;
// Native byte offsets: 20
float _Threshold;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 19b2731b2a31fc6f84d0ffab0f349ff860e4cfdceb41f35fc7d784f0c83b89a2
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float4 tangent0 : TANGENT0;
    float3 normal0 : NORMAL0;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 texcoord2 : TEXCOORD2;
    float4 texcoord3 : TEXCOORD3;
    float4 color0 : COLOR0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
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
    uint4 v4 = 0u;
    uint4 v5 = 0u;
    uint4 v6 = 0u;
    uint4 v7 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyzw = asuint(input.tangent0);
    v2.xyz = asuint(input.normal0);
    v3.xyzw = asuint(input.texcoord0);
    v4.xyzw = asuint(input.texcoord1);
    v5.xyzw = asuint(input.texcoord2);
    v6.xyzw = asuint(input.texcoord3);
    v7.xyzw = asuint(input.color0);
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
    // DXBC 8: mul r0.xyz, cb0[20].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.y))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r0.xyz, cb1[4].xyzx, cb0[20].xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r0.xyz, cb1[6].xyzx, cb0[20].zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.z))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r0.xyz, r0.xyzx, cb1[7].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r0.xyz, r0.xyzx, -v0.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((v0.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 14: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 15: mul r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: dp3 r0.x, r0.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 17: add o1.z, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    o1.z = asuint(arithmetic).z;
    // DXBC 18: mad o1.xy, v3.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 19: add r0.xyzw, v7.xyzw, cb2[2].xyzw
    arithmetic = asfloat(v7.xyzw) + asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r0.xyzw, r0.xyzw, v7.wwww
    arithmetic = asfloat(r0.xyzw) * asfloat(v7.wwww);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mul o2.xyz, r0.xyzx, cb2[3].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower)));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mov o2.w, r0.w
    o2.w = (r0.wwww).w;
    // DXBC 23: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord6.x = asfloat(o1).z;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 3058f985e5e8ae345a9570ec436fb0505dd95c664934331cdf52ef0a9f7ed205
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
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
    v1.z = asuint(input.texcoord6.x);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: add r0.x, v1.z, -cb0[1].y
    arithmetic = asfloat(v1.zzzz) + asfloat((uint4(asuint(_Threshold), asuint(_Threshold), asuint(_Threshold), asuint(_Threshold)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: mul r0.x, r0.x, cb0[1].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_Strength), asuint(_Strength), asuint(_Strength), asuint(_Strength)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: sample r1.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.xyxx)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r0.xyzw, r0.xxxx, r1.xyzw
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul o0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 6, parameter blob 4, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif
