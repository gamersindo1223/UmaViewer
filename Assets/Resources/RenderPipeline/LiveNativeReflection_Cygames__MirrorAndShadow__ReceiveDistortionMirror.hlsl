// Native source: Cygames/MirrorAndShadow/ReceiveDistortionMirror
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/receivedistortionmirror.shader
// Native pathID: 8225955281679274070
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveNativeReflectionSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 36
float _AppTime;
// Native byte offsets: 16
float4 _Color;
// Native byte offsets: 64
float4 _DistMap_ST;
// Native byte offsets: 96
float4 _DistPower;
// Native byte offsets: 112
float _DistSpeedX;
// Native byte offsets: 116
float _DistSpeedY;
// Native byte offsets: 80
float _IsDistPowerXYOrigin;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 48
float4 _MaskTex_ST;
// Native byte offsets: 32
float _ReflectionRate;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
// Native $Globals byte offsets: 2176
float _GlobalTimeScale;
Texture2D<float4> _DistMap;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskTex;
Texture2D<float4> _ReflectionTex;
SamplerState sampler_DistMap;
SamplerState sampler_MainTex;
SamplerState sampler_MaskTex;
SamplerState sampler_ReflectionTex;

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 e60c92a850ee009c46d23bb4153048509739ac11dc07cec20a7af11c6792fbd1
struct LiveNativeReflectionAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    // DXBC 0: mad o0.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o0.xy = asuint(arithmetic).xy;
    // DXBC 1: mad o0.zw, v1.xxxy, cb2[3].xxxy, cb2[3].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y))), asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w))));
    o0.zw = asuint(arithmetic).zw;
    // DXBC 2: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mul r1.x, r0.y, cb0[21].x
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 11: mul r1.w, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 12: mul r1.xz, r0.xxwx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r0.xxwx) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 13: add o1.xy, r1.zzzz, r1.xwxx
    arithmetic = asfloat(r1.zzzz) + asfloat(r1.xwxx);
    o1.xy = asuint(arithmetic).xy;
    // DXBC 14: mov o1.zw, r0.zzzw
    o1.zw = (r0.zzzw).zw;
    // DXBC 15: mov o3.xyzw, r0.xyzw
    o3.xyzw = (r0.xyzw).xyzw;
    // DXBC 16: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 17: mad o4.xy, v1.xyxx, cb2[4].xyxx, cb2[4].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_DistMap_ST.x), asuint(_DistMap_ST.y), asuint(_DistMap_ST.x), asuint(_DistMap_ST.x))), asfloat(uint4(asuint(_DistMap_ST.z), asuint(_DistMap_ST.w), asuint(_DistMap_ST.z), asuint(_DistMap_ST.z))));
    o4.xy = asuint(arithmetic).xy;
    // DXBC 18: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.texcoord2.xy = asfloat(o0).zw;
    result.texcoord1.xyzw = asfloat(o1).xyzw;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.positionCS.xyzw = asfloat(o3).xyzw;
    result.texcoord3.xy = asfloat(o4).xy;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 8652e83c5c1f1bb72b820801e4fb3b97ffb18e5836ce14c63e70b7b60af64b62
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v0.zw = asuint(input.texcoord2.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xyzw = asuint(input.positionCS.xyzw);
    v4.xy = asuint(input.texcoord3.xy);
    // DXBC 0: mul r0.x, cb0[136].x, cb1[2].y
    arithmetic = asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: mul r0.xy, r0.xxxx, cb1[7].xyxx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_DistSpeedX), asuint(_DistSpeedY), asuint(_DistSpeedX), asuint(_DistSpeedX)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: add r0.xy, r0.xyxx, v4.xyxx
    arithmetic = asfloat(r0.xyxx) + asfloat(v4.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 4: sample_b r0.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _DistMap.SampleBias(sampler_DistMap, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r1.xyz, r0.xywx, l(0xbf000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r0.xywx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mad r0.xyz, -r1.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), r0.xywx
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r1.xyz, r1.xyzx, r1.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: ge r0.w, l(0x3f000000), cb1[5].x
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_IsDistPowerXYOrigin), asuint(_IsDistPowerXYOrigin), asuint(_IsDistPowerXYOrigin), asuint(_IsDistPowerXYOrigin)))) * 0xffffffffu)).w;
    // DXBC 9: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 10: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: div r1.xy, v1.xyxx, v1.wwww
    arithmetic = asfloat(v1.xyxx) / asfloat(v1.wwww);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 12: mad r0.xy, r0.xyxx, cb1[6].xyxx, r1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_DistPower.x), asuint(_DistPower.y), asuint(_DistPower.x), asuint(_DistPower.x))), asfloat(r1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 13: mul r1.z, r0.z, cb1[6].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_DistPower.w), asuint(_DistPower.w), asuint(_DistPower.w), asuint(_DistPower.w)));
    r1.z = asuint(arithmetic).z;
    // DXBC 14: add r1.xy, r0.xyxx, v1.xyxx
    arithmetic = asfloat(r0.xyxx) + asfloat(v1.xyxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 15: mov r0.x, l(0xbf000000)
    r0.x = (uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u)).x;
    // DXBC 16: mov r0.z, v1.w
    r0.z = (v1.wwww).z;
    // DXBC 17: add r0.xyz, r1.xyzx, r0.xxzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r0.xxzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: div r0.xy, r0.xyxx, r0.zzzz
    arithmetic = asfloat(r0.xyxx) / asfloat(r0.zzzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 19: sample_b r0.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _ReflectionTex.SampleBias(sampler_ReflectionTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: sample_b r1.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul o0.xyz, r0.xyzx, cb1[1].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.x)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.x, v2.w, cb1[2].x
    arithmetic = asfloat(v2.wwww) * asfloat(uint4(asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate)));
    r0.x = asuint(arithmetic).x;
    // DXBC 24: sample_b r1.xyzw, v0.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(v0.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mul o0.w, r0.x, r1.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxxx);
    o0.w = asuint(arithmetic).w;
    // DXBC 26: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 3
// Native fragment blob 6, parameter blob 4, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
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
