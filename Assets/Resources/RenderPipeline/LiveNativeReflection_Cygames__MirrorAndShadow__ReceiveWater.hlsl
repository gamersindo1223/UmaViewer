// Native source: Cygames/MirrorAndShadow/ReceiveWater
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/receivewater.shader
// Native pathID: -7952092574202975727
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveNativeReflectionSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 16
float4 _Color;
// Native byte offsets: 36
float _Distortion;
// Native byte offsets: 64
float _NormalPower;
// Native byte offsets: 32
float _ReflectionRate;
// Native byte offsets: 0
float4 _ReflectionTex_ST;
// Native byte offsets: 60
float _Speed;
// Native byte offsets: 48
float _U;
// Native byte offsets: 40
float _UCross;
// Native byte offsets: 52
float _V;
// Native byte offsets: 44
float _VCross;
// Native byte offsets: 56
float _VOffset;
// Native byte offsets: 72
float _WaveClearly;
// Native byte offsets: 68
float _WaveDistortionPower;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _FootTex;
Texture2D<float4> _NormalTex;
Texture2D<float4> _ReflectionTex;
SamplerState sampler_FootTex;
SamplerState sampler_NormalTex;
SamplerState sampler_ReflectionTex;

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 4887a6fe75054bc7f4bc1373586640dafe8e41a3789194df9fbeebe8ef3e332f
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float4 normal0 : NORMAL0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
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
    v0.xyzw = asuint(input.position0);
    v1.xyzw = asuint(input.normal0);
    v2.xy = asuint(input.texcoord0);
    v3.xyzw = asuint(input.color0);
    // DXBC 0: mad o0.xy, v2.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_ReflectionTex_ST.x), asuint(_ReflectionTex_ST.y), asuint(_ReflectionTex_ST.x), asuint(_ReflectionTex_ST.x))), asfloat(uint4(asuint(_ReflectionTex_ST.z), asuint(_ReflectionTex_ST.w), asuint(_ReflectionTex_ST.z), asuint(_ReflectionTex_ST.z))));
    o0.xy = asuint(arithmetic).xy;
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
    // DXBC 8: mad r0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mul r1.x, r0.y, cb0[21].x
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: mul r1.w, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 11: mul r1.xz, r0.xxwx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r0.xxwx) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 12: add o1.xy, r1.zzzz, r1.xwxx
    arithmetic = asfloat(r1.zzzz) + asfloat(r1.xwxx);
    o1.xy = asuint(arithmetic).xy;
    // DXBC 13: mov o1.zw, r0.zzzw
    o1.zw = (r0.zzzw).zw;
    // DXBC 14: mov o3.xyzw, r0.xyzw
    o3.xyzw = (r0.xyzw).xyzw;
    // DXBC 15: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 16: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.texcoord1.xyzw = asfloat(o1).xyzw;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.positionCS.xyzw = asfloat(o3).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 2c28dc36f2ea8d4549f94ae59c513ff18672ab21effa559be277322206a96066
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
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
    v0.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: mul r0.xy, v0.xyxx, l(0x3ca3d70a, 0x3ca3d70a, 0x00000000, 0x00000000)
    arithmetic = asfloat(v0.xyxx) * asfloat(uint4(0x3ca3d70au, 0x3ca3d70au, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xy, r0.xyxx, r0.xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(r0.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: add r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 3: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: min r0.x, r0.x, l(0x3f800000)
    arithmetic = min(asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 6: log r0.x, r0.x
    arithmetic = log2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 7: mul r0.x, r0.x, l(0x42800000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x42800000u, 0x42800000u, 0x42800000u, 0x42800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 8: exp r0.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.yz, cb1[3].wwww, cb1[3].xxyx
    arithmetic = asfloat(uint4(asuint(_Speed), asuint(_Speed), asuint(_Speed), asuint(_Speed))) * asfloat(uint4(asuint(_U), asuint(_U), asuint(_V), asuint(_U)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 10: mad r0.yz, v0.xxyx, cb1[2].zzwz, r0.yyzy
    arithmetic = mad(asfloat(v0.xxyx), asfloat(uint4(asuint(_UCross), asuint(_UCross), asuint(_VCross), asuint(_UCross))), asfloat(r0.yyzy));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 11: sample_b r1.xyzw, r0.yzyy, t0.xyzw, s0, cb0[5].x
    arithmetic = _NormalTex.SampleBias(sampler_NormalTex, (asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mul r1.x, r1.x, r1.w
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 13: mad r0.yz, r1.xxyx, l(0x00000000, 0x40000000, 0x40000000, 0x00000000), l(0x00000000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxyx), asfloat(uint4(0x00000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 14: mul r0.zw, r0.yyyz, cb1[2].yyyy
    arithmetic = asfloat(r0.yyyz) * asfloat(uint4(asuint(_Distortion), asuint(_Distortion), asuint(_Distortion), asuint(_Distortion)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 15: div r1.xy, v1.xyxx, v1.wwww
    arithmetic = asfloat(v1.xyxx) / asfloat(v1.wwww);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 16: add r1.z, r1.y, -cb1[3].z
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_VOffset), asuint(_VOffset), asuint(_VOffset), asuint(_VOffset)) ^ 0x80000000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 17: mad r0.xz, r0.zzwz, r0.xxxx, r1.xxzx
    arithmetic = mad(asfloat(r0.zzwz), asfloat(r0.xxxx), asfloat(r1.xxzx));
    r0.xz = asuint(arithmetic).xz;
    // DXBC 18: sample_b r1.xyzw, v0.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _FootTex.SampleBias(sampler_FootTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: add r0.w, r1.x, l(0xbf000000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 20: mad r0.xz, r0.wwww, cb1[4].yyyy, r0.xxzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_WaveDistortionPower), asuint(_WaveDistortionPower), asuint(_WaveDistortionPower), asuint(_WaveDistortionPower))), asfloat(r0.xxzx));
    r0.xz = asuint(arithmetic).xz;
    // DXBC 21: mul r0.yw, r0.yyyw, cb1[4].xxxy
    arithmetic = asfloat(r0.yyyw) * asfloat(uint4(asuint(_NormalPower), asuint(_NormalPower), asuint(_NormalPower), asuint(_WaveDistortionPower)));
    r0.yw = asuint(arithmetic).yw;
    // DXBC 22: mad r0.y, r0.w, cb1[4].z, r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_WaveClearly), asuint(_WaveClearly), asuint(_WaveClearly), asuint(_WaveClearly))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 23: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 24: mul r1.xyz, r0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: sample_b r0.xyzw, r0.xzxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _ReflectionTex.SampleBias(sampler_ReflectionTex, (asfloat(r0.xzxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mul o0.xyz, r1.xyzx, r0.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r0.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mul o0.w, v2.w, cb1[2].x
    arithmetic = asfloat(v2.wwww) * asfloat(uint4(asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 28: ret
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
