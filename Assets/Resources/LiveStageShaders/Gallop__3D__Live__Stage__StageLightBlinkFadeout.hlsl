// Native source: Gallop/3D/Live/Stage/StageLightBlinkFadeout
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagelightblinkfadeout.shader
// Native pathID: 317643387544000594
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 16
float4 _BlinkLightColor;
// Native byte offsets: 0
float _ColorPower;
// Native byte offsets: 36
float _FadeoutHeightEnd;
// Native byte offsets: 40
float _FadeoutHeightLength;
// Native byte offsets: 32
float _FadeoutHeightStart;
// Native byte offsets: 4
float _UseNormalCorrection;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 e9e5f93c5c9ab92700230b08ecdc729b40ca598a7b9c6874afb9b58ceee3ee9c
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xy = asuint(input.texcoord0);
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
    // DXBC 8: mov o1.xy, v2.xyxx
    o1.xy = (v2.xyxx).xy;
    // DXBC 9: add r1.xyz, -r0.xyzx, cb0[20].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mov o3.xyz, r0.xyzx
    o3.xyz = (r0.xyzx).xyz;
    // DXBC 11: dp3 r0.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 12: rsq r0.x, r0.x
    arithmetic = rsqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 13: mul r0.xyz, r0.xxxx, r1.xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r0.x, r0.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 15: ge r0.x, |r0.x|, l(0x3a83126f)
    r0.x = ((uint4(asfloat((r0.xxxx & 0x7fffffffu)) >= asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu))) * 0xffffffffu)).x;
    // DXBC 16: ge r0.y, l(0x3f000000), cb2[0].y
    r0.y = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_UseNormalCorrection), asuint(_UseNormalCorrection), asuint(_UseNormalCorrection), asuint(_UseNormalCorrection)))) * 0xffffffffu)).y;
    // DXBC 17: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 18: movc r0.y, r0.x, l(0x00000000), r0.y
    r0.y = (LiveStageSelect(r0.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), r0.yyyy)).y;
    // DXBC 19: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 20: add r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 21: mul r0.yzw, cb2[0].xxxx, cb2[1].xxyz
    arithmetic = asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower))) * asfloat(uint4(asuint(_BlinkLightColor.x), asuint(_BlinkLightColor.x), asuint(_BlinkLightColor.y), asuint(_BlinkLightColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 22: mul r0.yzw, r0.yyzw, v3.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(v3.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 23: mul o2.xyz, r0.xxxx, r0.yzwy
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yzwy);
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mov o2.w, v3.w
    o2.w = (v3.wwww).w;
    // DXBC 25: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord2.xyz = asfloat(o3).xyz;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 a9531fa645041edff54e368c751b7d313b51a1ccec40d310a19d26bb922ed5d8
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyz = asuint(input.texcoord2.xyz);
    // DXBC 0: add r0.x, v3.y, -cb1[2].y
    arithmetic = asfloat(v3.yyyy) + asfloat((uint4(asuint(_FadeoutHeightEnd), asuint(_FadeoutHeightEnd), asuint(_FadeoutHeightEnd), asuint(_FadeoutHeightEnd)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: div r0.x, r0.x, cb1[2].z
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_FadeoutHeightLength), asuint(_FadeoutHeightLength), asuint(_FadeoutHeightLength), asuint(_FadeoutHeightLength)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: add r0.x, r0.x, l(0xbf800000)
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: ge r0.yz, cb1[2].xxyx, v3.yyyy
    r0.yz = ((uint4(asfloat(uint4(asuint(_FadeoutHeightStart), asuint(_FadeoutHeightStart), asuint(_FadeoutHeightEnd), asuint(_FadeoutHeightStart))) >= asfloat(v3.yyyy)) * 0xffffffffu)).yz;
    // DXBC 4: and r0.yz, r0.yyzy, l(0x00000000, 0x3f800000, 0x3f800000, 0x00000000)
    r0.yz = ((r0.yyzy & uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).yz;
    // DXBC 5: mad r0.x, r0.y, r0.x, l(0x3f800000)
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 6: mad r0.x, r0.z, -r0.x, r0.x
    arithmetic = mad(asfloat(r0.zzzz), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 7: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul r1.xyzw, r1.xyzw, v2.xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(v2.xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mul o0.xyz, r0.xxxx, r1.xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 11: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 6, parameter blob 4, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
