// Native source: Gallop/3D/Live/Stage/StageLightAdd1_UVAlphaMask_TransmittedLightMask
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagelightadd1_uvalphamask_transmittedlightmask.shader
// Native pathID: -8252389013681229167
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 64
float _AppTime;
// Native byte offsets: 32
float _ColorPower;
// Native byte offsets: 36
float _ColorPowerMultiply;
// Native byte offsets: 48
float4 _MainTex_ST;
// Native byte offsets: 0
float4 _MulColor0;
// Native byte offsets: 84
float _TransmittedLightMaskScale;
// Native byte offsets: 76
float _UVScrollOffsetX;
// Native byte offsets: 80
float _UVScrollOffsetY;
// Native byte offsets: 68
float _UVScrollX;
// Native byte offsets: 72
float _UVScrollY;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 7a693e9d0895f7af9300598fab71839394e4e52f2794a3a28ec5e7c9318750a1
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
    float2 texcoord1 : TEXCOORD1;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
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
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    v3.xy = asuint(input.texcoord1);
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
    // DXBC 8: mad r0.xy, cb2[4].yzyy, cb2[4].xxxx, v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_UVScrollX), asuint(_UVScrollY), asuint(_UVScrollX), asuint(_UVScrollX))), asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: add r1.x, r0.x, cb2[4].w
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: add r1.y, r0.y, cb2[5].x
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY)));
    r1.y = asuint(arithmetic).y;
    // DXBC 11: mad o1.xy, r1.xyxx, cb2[3].xyxx, cb2[3].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 12: mov o1.zw, v3.xxxy
    o1.zw = (v3.xxxy).zw;
    // DXBC 13: mul r0.xyz, cb2[0].xyzx, cb2[2].xxxx
    arithmetic = asfloat(uint4(asuint(_MulColor0.x), asuint(_MulColor0.y), asuint(_MulColor0.z), asuint(_MulColor0.x))) * asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r0.xyz, r0.xyzx, cb2[2].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mul o2.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mov o2.w, v2.w
    o2.w = (v2.wwww).w;
    // DXBC 17: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord2.xy = asfloat(o1).zw;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 4462ce8f0c1896787580515bf4a463a562af24be6b2392ece2a38353b516b9bb
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    v1.zw = asuint(input.texcoord2.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: sample_b r1.xyzw, v1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul o0.xyzw, r0.xyzw, r1.wwww
    arithmetic = asfloat(r0.xyzw) * asfloat(r1.wwww);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 2
// Native vertex blob 4, parameter blob 0, DXBC SHA256 3d1fd88cfe0755d3cdcc07f388f626f3afa82f2ed8dd6a634d6568f2b8ba1eb5
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
    float2 texcoord1 : TEXCOORD1;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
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
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    v3.xy = asuint(input.texcoord1);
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
    // DXBC 8: mad r0.xy, cb2[4].yzyy, cb2[4].xxxx, v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_UVScrollX), asuint(_UVScrollY), asuint(_UVScrollX), asuint(_UVScrollX))), asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: add r1.x, r0.x, cb2[4].w
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: add r1.y, r0.y, cb2[5].x
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY)));
    r1.y = asuint(arithmetic).y;
    // DXBC 11: mad o1.xy, r1.xyxx, cb2[3].xyxx, cb2[3].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 12: mov o1.zw, v3.xxxy
    o1.zw = (v3.xxxy).zw;
    // DXBC 13: mul r0.x, cb2[2].y, cb2[2].x
    arithmetic = asfloat(uint4(asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply), asuint(_ColorPowerMultiply))) * asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower)));
    r0.x = asuint(arithmetic).x;
    // DXBC 14: mul r0.xyz, r0.xxxx, cb2[0].xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_MulColor0.x), asuint(_MulColor0.y), asuint(_MulColor0.z), asuint(_MulColor0.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mul o2.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mov o2.w, v2.w
    o2.w = (v2.wwww).w;
    // DXBC 17: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord2.xy = asfloat(o1).zw;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 3
// Native vertex blob 6, parameter blob 5, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_STAGE_FRAGMENT_PROGRAM == 4
// Native fragment blob 7, parameter blob 5, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_STAGE_VERTEX_PROGRAM == 5
// Native vertex blob 8, parameter blob 0, DXBC SHA256 13eb9b57aebed6d17d4dfaf21f5f852096428a1e7f607266d33d1d156593e348
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float2 texcoord1 : TEXCOORD1;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xy = asuint(input.texcoord1);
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
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add o0.xyzw, r0.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r0.xy, cb2[4].yzyy, cb2[4].xxxx, v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_UVScrollX), asuint(_UVScrollY), asuint(_UVScrollX), asuint(_UVScrollX))), asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: add r1.x, r0.x, cb2[4].w
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX), asuint(_UVScrollOffsetX)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: add r1.y, r0.y, cb2[5].x
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY), asuint(_UVScrollOffsetY)));
    r1.y = asuint(arithmetic).y;
    // DXBC 11: mad o1.xy, r1.xyxx, cb2[3].xyxx, cb2[3].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 12: mov o1.zw, v2.xxxy
    o1.zw = (v2.xxxy).zw;
    // DXBC 13: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 6
// Native fragment blob 10, parameter blob 9, DXBC SHA256 34e24e88d3658e0da68f8cf8bc1920ad237c9972ddbdbe3c9aaa9749e53501c5
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.x, r0.x, cb1[5].y
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_TransmittedLightMaskScale), asuint(_TransmittedLightMaskScale), asuint(_TransmittedLightMaskScale), asuint(_TransmittedLightMaskScale)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: sample_b r1.xyzw, v1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul o0.w, r0.x, r1.w
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.wwww);
    o0.w = asuint(arithmetic).w;
    // DXBC 4: mov o0.xyz, l(0x3f800000,0x00000000,0x00000000,0x00000000)
    o0.xyz = (uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 5: ret
    return asfloat(o0);
}
#endif
