// Native source: Gallop/3D/Chara/DitherMultiplyCheek
// Asset path: assets/_gallop/resources/shader/3d/character/characterdithermultiplycheek.shader
// Native pathID: -4123453703345093729
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 68
float _CheekRate;
// Native byte offsets: 48
float4 _DirtRate;
// Native byte offsets: 64
float _DirtScale;
// Native byte offsets: 76
float _DitherCutt;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 72
float _Saturation;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float4 _GlobalDirtColor;
float2 _GlobalMipBias;
Texture2D<float4> _DirtTex;
Texture2D<float4> _DitherTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _PreviousCheekTex;
SamplerState sampler_DirtTex;
SamplerState sampler_DitherTex;
SamplerState sampler_MainTex;
SamplerState sampler_PreviousCheekTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 dd1a5f7b1f9c0dcf40c263fc0460ab692354876afe9c15b8a417c10c30efa051
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 7: mad r0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 9: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 10: mul r0.y, r0.y, cb0[21].x
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x)));
    r0.y = asuint(arithmetic).y;
    // DXBC 11: mul r1.xzw, r0.xxwy, l(0x3f000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r0.xxwy) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 12: mov o2.w, r0.w
    o2.w = (r0.wwww).w;
    // DXBC 13: add r0.xy, r1.zzzz, r1.xwxx
    arithmetic = asfloat(r1.zzzz) + asfloat(r1.xwxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 14: mul r0.xy, r0.xyxx, cb0[22].xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 15: mul o2.xy, r0.xyxx, l(0x3e800000, 0x3e800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3e800000u, 0x3e800000u, 0x00000000u, 0x00000000u));
    o2.xy = asuint(arithmetic).xy;
    // DXBC 16: mov o2.z, l(0x00000000)
    o2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
    // DXBC 17: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord2.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 f34456992fdbb0e889483c7f7769c113888071f94bb0cc9a39d222abf6fedbb4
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
    // DXBC 0: div r0.xy, v2.xyxx, v2.wwww
    arithmetic = asfloat(v2.xyxx) / asfloat(v2.wwww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _DitherTex.SampleBias(sampler_DitherTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: ge r0.x, cb1[4].w, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 3: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 4: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample_b r1.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyz, r1.xyzx, cb1[4].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 7: dp3 r1.x, r1.xyzx, cb1[3].xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 8: add r1.y, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 9: mul r0.xyz, r0.xyzx, r1.yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.yyyy);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r0.xyz, cb0[140].xyzx, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _PreviousCheekTex.SampleBias(sampler_PreviousCheekTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: add r0.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyz, cb1[4].yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_CheekRate), asuint(_CheekRate), asuint(_CheekRate), asuint(_CheekRate))), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r1.x, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 15: add r1.y, -cb1[4].z, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 16: mul r0.xyz, r0.xyzx, cb1[4].zzzz
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad o0.xyz, r1.xxxx, r1.yyyy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 19: ret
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
