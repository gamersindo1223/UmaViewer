// Native source: Gallop/3D/Live/Stage/StageSubTexDistortionWave
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagesubtexdistortionwave.shader
// Native pathID: 2128235625139010519
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 0
float3 _AmbientColor;
// Native byte offsets: 144
float _AppTime;
// Native byte offsets: 96
float _ColorPower;
// Native byte offsets: 64
float _DistortionPower;
// Native byte offsets: 72
float _DistortionSubTexOffset;
// Native byte offsets: 68
float _DistortionSubTexPower;
// Native byte offsets: 48
float4 _DistortionTex_ST;
// Native byte offsets: 132
float _IsResetWaveVertexAlpha;
// Native byte offsets: 136
float _IsWaveDirNormal;
// Native byte offsets: 140
float _IsWaveHorizontal;
// Native byte offsets: 128
float _IsWaveVertexPower;
// Native byte offsets: 124
float _IsWorldWave;
// Native byte offsets: 160
float4 _MainTex_ST;
// Native byte offsets: 80
float4 _MulColor0;
// Native byte offsets: 32
float _SubTextureAlpha;
// Native byte offsets: 16
float4 _SubTexture_ST;
// Native byte offsets: 100
float3 _WaveDir;
// Native byte offsets: 112
float _WaveFreq;
// Native byte offsets: 120
float _WaveSize;
// Native byte offsets: 116
float _WaveSpeed;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _DistortionTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _SubTexture;
SamplerState sampler_DistortionTex;
SamplerState sampler_MainTex;
SamplerState sampler_SubTexture;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 e030b8fdd27f3788b2ba2b8c78d4113da49c4c7e84007a2563c1196f290465e7
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
    float3 normal0 : NORMAL0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    v3.xyz = asuint(input.normal0);
    // DXBC 0: mul r0.x, cb2[7].y, cb2[9].x
    arithmetic = asfloat(uint4(asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: mad r0.xyz, v0.xyzx, cb2[7].xxxx, -r0.xxxx
    arithmetic = mad(asfloat(v0.xyzx), asfloat(uint4(asuint(_WaveFreq), asuint(_WaveFreq), asuint(_WaveFreq), asuint(_WaveFreq))), asfloat((r0.xxxx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: sincos r0.xyz, null, r0.xyzx
    sincos(asfloat(r0.xyzx), sineValue, cosineValue);
    r0.xyz = asuint(sineValue).xyz;
    // DXBC 3: mul r0.xzw, r0.xxyz, cb2[7].zzzz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_WaveSize), asuint(_WaveSize), asuint(_WaveSize), asuint(_WaveSize)));
    r0.xzw = asuint(arithmetic).xzw;
    // DXBC 4: add r0.x, r0.w, r0.x
    arithmetic = asfloat(r0.wwww) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: mad r0.x, -r0.y, cb2[7].z, r0.x
    arithmetic = mad(asfloat((r0.yyyy ^ 0x80000000u)), asfloat(uint4(asuint(_WaveSize), asuint(_WaveSize), asuint(_WaveSize), asuint(_WaveSize))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 6: ge r1.xyzw, l(0x3f000000, 0x3f000000, 0x3f000000, 0x3f000000), cb2[8].wxzy
    r1.xyzw = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_IsWaveHorizontal), asuint(_IsWaveVertexPower), asuint(_IsWaveDirNormal), asuint(_IsResetWaveVertexAlpha)))) * 0xffffffffu)).xyzw;
    // DXBC 7: and r1.xyzw, r1.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    r1.xyzw = ((r1.xyzw & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).xyzw;
    // DXBC 8: mad r0.x, r1.x, r0.x, r0.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xxxx), asfloat(r0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: add r0.y, -v2.w, l(0x3f800000)
    arithmetic = asfloat((v2.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: mad r0.y, r1.y, r0.y, v2.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat(v2.wwww));
    r0.y = asuint(arithmetic).y;
    // DXBC 11: mul r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 12: add r0.yzw, -v3.xxyz, cb2[6].yyzw
    arithmetic = asfloat((v3.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WaveDir.x), asuint(_WaveDir.x), asuint(_WaveDir.y), asuint(_WaveDir.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 13: mad r0.yzw, r1.zzzz, r0.yyzw, v3.xxyz
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyzw), asfloat(v3.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 14: mul r1.xyz, r0.xxxx, r0.yzwy
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yzwy);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mul r2.xyz, r1.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r2.xyz, cb1[0].xyzx, r1.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r1.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r1.xyz, cb1[2].xyzx, r1.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.zzzz), asfloat(r2.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r1.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r0.xyz, r0.yzwy, r0.xxxx, -r1.xyzx
    arithmetic = mad(asfloat(r0.yzwy), asfloat(r0.xxxx), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 20: ge r0.w, l(0x3f000000), cb2[7].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_IsWorldWave), asuint(_IsWorldWave), asuint(_IsWorldWave), asuint(_IsWorldWave)))) * 0xffffffffu)).w;
    // DXBC 21: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 22: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r0.xyz, r0.xyzx, v0.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mul r1.xyz, r0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r0.xyw, cb1[0].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 26: mad r0.xyz, cb1[2].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r0.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r2.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad r2.xyzw, cb0[76].xyzw, r0.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r0.xyzw, cb0[78].xyzw, r0.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r2.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: add o0.xyzw, r0.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: mad o1.xy, v1.xyxx, cb2[10].xyxx, cb2[10].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 33: mad o1.zw, v1.xxxy, cb2[1].xxxy, cb2[1].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_SubTexture_ST.x), asuint(_SubTexture_ST.x), asuint(_SubTexture_ST.x), asuint(_SubTexture_ST.y))), asfloat(uint4(asuint(_SubTexture_ST.z), asuint(_SubTexture_ST.z), asuint(_SubTexture_ST.z), asuint(_SubTexture_ST.w))));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 34: add r0.x, v2.w, l(0xbf800000)
    arithmetic = asfloat(v2.wwww) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 35: mad o2.w, r1.w, r0.x, l(0x3f800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    o2.w = asuint(arithmetic).w;
    // DXBC 36: mul r0.xyz, v2.xyzx, cb2[0].xyzx
    arithmetic = asfloat(v2.xyzx) * asfloat(uint4(asuint(_AmbientColor.x), asuint(_AmbientColor.y), asuint(_AmbientColor.z), asuint(_AmbientColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r0.xyz, r0.xyzx, cb2[5].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MulColor0.x), asuint(_MulColor0.y), asuint(_MulColor0.z), asuint(_MulColor0.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mul o2.xyz, r0.xyzx, cb2[6].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower)));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mad o3.xy, v1.xyxx, cb2[3].xyxx, cb2[3].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.y), asuint(_DistortionTex_ST.x), asuint(_DistortionTex_ST.x))), asfloat(uint4(asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.w), asuint(_DistortionTex_ST.z), asuint(_DistortionTex_ST.z))));
    o3.xy = asuint(arithmetic).xy;
    // DXBC 40: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord2.xy = asfloat(o1).zw;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord4.xy = asfloat(o3).xy;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 e78129ac9b9951bbc3f2abba9da45a18a3c12e88f602552e623ebf1a65f42e50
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
    v1.zw = asuint(input.texcoord2.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xy = asuint(input.texcoord4.xy);
    // DXBC 0: sample_b r0.xyzw, v3.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _DistortionTex.SampleBias(sampler_DistortionTex, (asfloat(v3.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.zw, r0.xxxy, cb1[4].xxxx, cb1[4].zzzz
    arithmetic = mad(asfloat(r0.xxxy), asfloat(uint4(asuint(_DistortionPower), asuint(_DistortionPower), asuint(_DistortionPower), asuint(_DistortionPower))), asfloat(uint4(asuint(_DistortionSubTexOffset), asuint(_DistortionSubTexOffset), asuint(_DistortionSubTexOffset), asuint(_DistortionSubTexOffset))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 2: mad r0.xy, r0.xyxx, cb1[4].xxxx, v1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_DistortionPower), asuint(_DistortionPower), asuint(_DistortionPower), asuint(_DistortionPower))), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: sample_b r1.xyzw, r0.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r0.xy, r0.zwzz, cb1[4].yyyy, v1.zwzz
    arithmetic = mad(asfloat(r0.zwzz), asfloat(uint4(asuint(_DistortionSubTexPower), asuint(_DistortionSubTexPower), asuint(_DistortionSubTexPower), asuint(_DistortionSubTexPower))), asfloat(v1.zwzz));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 5: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _SubTexture.SampleBias(sampler_SubTexture, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r0.xyz, r0.xyzx, cb1[2].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_SubTextureAlpha), asuint(_SubTextureAlpha), asuint(_SubTextureAlpha), asuint(_SubTextureAlpha)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r0.w, -cb1[2].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_SubTextureAlpha), asuint(_SubTextureAlpha), asuint(_SubTextureAlpha), asuint(_SubTextureAlpha)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: mad r0.xyz, r1.xyzx, r0.wwww, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 10: mul o0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 4575d80e3078fafdbc014a21745896b3caaa98fdcc19892a80fc1879da332b0c
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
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
    // DXBC 8: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 7, parameter blob 6, DXBC SHA256 8dc2c81abf29c14b28acdb4fab3069096787238c56c4ba8ae028dfb6f6632798
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 4
// Native vertex blob 8, parameter blob 6, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_STAGE_FRAGMENT_PROGRAM == 5
// Native fragment blob 9, parameter blob 6, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
