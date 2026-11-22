// Native source: Cygames/MirrorAndShadow/WaterWave
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/waterwave.shader
// Native pathID: 4485274506869871360
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveNativeReflectionSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 0
float4 _PrevTex_TexelSize;
// Native byte offsets: 36
float _WaveDecline;
// Native byte offsets: 32
float _WaveDiffusion;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _InputTex;
Texture2D<float4> _Prev2Tex;
Texture2D<float4> _PrevTex;
SamplerState sampler_InputTex;
SamplerState sampler_Prev2Tex;
SamplerState sampler_PrevTex;

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 4f1c8867a8dae50d1685750507ead98d4bf844a316cae7fad479a06d5b9b3673
struct LiveNativeReflectionAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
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
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.positionCS.xyzw = asfloat(o1).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 a3f1dcab77395772b67471c5346547ecac7c1fd2ff013773ecf1c45ca4c441f6
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v1.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: mad r0.xy, cb1[0].xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), v0.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_PrevTex_TexelSize.x), asuint(_PrevTex_TexelSize.y), asuint(_PrevTex_TexelSize.x), asuint(_PrevTex_TexelSize.x))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(v0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mov r0.zw, v0.yyyx
    r0.zw = (v0.yyyx).zw;
    // DXBC 2: sample_b r1.xyzw, r0.xzxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _PrevTex.SampleBias(sampler_PrevTex, (asfloat(r0.xzxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: sample_b r0.xyzw, r0.wyww, t1.xyzw, s1, cb0[5].x
    arithmetic = _PrevTex.SampleBias(sampler_PrevTex, (asfloat(r0.wyww)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r0.y, r1.x, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 5: mad r1.xy, -cb1[0].xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), v0.xyxx
    arithmetic = mad(asfloat((uint4(asuint(_PrevTex_TexelSize.x), asuint(_PrevTex_TexelSize.y), asuint(_PrevTex_TexelSize.x), asuint(_PrevTex_TexelSize.x)) ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(v0.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 6: mov r1.zw, v0.yyyx
    r1.zw = (v0.yyyx).zw;
    // DXBC 7: sample_b r2.xyzw, r1.xzxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _PrevTex.SampleBias(sampler_PrevTex, (asfloat(r1.xzxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: sample_b r1.xyzw, r1.wyww, t1.xyzw, s1, cb0[5].x
    arithmetic = _PrevTex.SampleBias(sampler_PrevTex, (asfloat(r1.wyww)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r0.y, r2.x, l(0x40000000), r0.y
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: add r0.y, r0.y, l(0xbf800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 11: mad r0.x, r0.x, l(0x40000000), r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: add r0.x, r0.x, l(0xbf800000)
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 13: mad r0.x, r1.x, l(0x40000000), r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 14: add r0.x, r0.x, l(0xbf800000)
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 15: sample_b r1.xyzw, v0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _PrevTex.SampleBias(sampler_PrevTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mad r0.y, r1.x, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 17: mad r0.x, -r0.y, l(0x40800000), r0.x
    arithmetic = mad(asfloat((r0.yyyy ^ 0x80000000u)), asfloat(uint4(0x40800000u, 0x40800000u, 0x40800000u, 0x40800000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 18: sample_b r1.xyzw, v0.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _Prev2Tex.SampleBias(sampler_Prev2Tex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r0.z, r1.x, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: mad r0.y, r0.y, l(0x40000000), -r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat((r0.zzzz ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 21: mad r0.x, r0.x, cb1[2].x, r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_WaveDiffusion), asuint(_WaveDiffusion), asuint(_WaveDiffusion), asuint(_WaveDiffusion))), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 22: sample_b r1.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _InputTex.SampleBias(sampler_InputTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add r0.x, r0.x, r1.x
    arithmetic = asfloat(r0.xxxx) + asfloat(r1.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 24: mad r0.x, r0.x, cb1[2].y, l(0x3f800000)
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_WaveDecline), asuint(_WaveDecline), asuint(_WaveDecline), asuint(_WaveDecline))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 25: mul o0.x, r0.x, l(0x3f000000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    o0.x = asuint(arithmetic).x;
    // DXBC 26: mov o0.yzw, l(0x00000000,0x00000000,0x00000000,0x3f800000)
    o0.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f800000u)).yzw;
    // DXBC 27: ret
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
