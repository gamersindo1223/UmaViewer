// Native source: Gallop/3D/Prop/Text
// Asset path: assets/_gallop/resources/shader/3d/character/proptext.shader
// Native pathID: -3595145289726411299
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 2240
float4 _Color;
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 1a4eb87fd89eab3ef284cd8a65a1b2ce474c084cc8ade143d1428a6fea9f8864
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mov o0.xy, v1.xyxx
    o0.xy = (v1.xyxx).xy;
    // DXBC 1: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o1.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.positionCS.xyzw = asfloat(o1).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 9f9542d194076b11938bfb16bb0e873e2d6d43e04c0f27e38a8f4ba4baab6d75
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v1.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: sample_b r0.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.xyz, -r0.xyzx, cb0[140].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mul r0.w, r0.w, cb0[140].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_Color.w), asuint(_Color.w), asuint(_Color.w), asuint(_Color.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 4: lt r1.xyz, l(0x3f7d70a4, 0x3f7d70a4, 0x3f7d70a4, 0x00000000), r0.xyzx
    r1.xyz = ((uint4(asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x00000000u)) < asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
    // DXBC 5: mov o0.xyz, r0.xyzx
    o0.xyz = (r0.xyzx).xyz;
    // DXBC 6: and r0.x, r1.y, r1.x
    r0.x = ((r1.yyyy & r1.xxxx)).x;
    // DXBC 7: and r0.x, r1.z, r0.x
    r0.x = ((r1.zzzz & r0.xxxx)).x;
    // DXBC 8: movc o0.w, r0.x, l(0x00000000), r0.w
    o0.w = (LiveStageSelect(r0.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), r0.wwww)).w;
    // DXBC 9: ret
    return asfloat(o0);
}
#endif
