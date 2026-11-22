// Native source: Gallop/3D/Chara/HologramToonOnly
// Asset path: assets/_gallop/resources/shader/3d/character/hologramtoononly.shader
// Native pathID: 3888509248500646239
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 112, 624
float _AppTime;
// Native byte offsets: 0, 512
float _ColorFlickerSpeed;
// Native byte offsets: 4, 516
float3 _Direction;
// Native byte offsets: 48, 560
float _GlitchIntensity;
// Native byte offsets: 144
float _GlitchNoiseIntensity;
// Native byte offsets: 44, 556
float _GlitchSpeed;
// Native byte offsets: 40, 552
float _GlowSpeed;
// Native byte offsets: 36, 548
float _GlowTiling;
// Native byte offsets: 32, 544
float _Grain;
// Native byte offsets: 60, 572
float _HologramAlpha;
// Native byte offsets: 64
float4 _HologramBaseColor;
// Native byte offsets: 56
float _HologramEmission;
// Native byte offsets: 96, 608
float _HologramGlowIntensity;
// Native byte offsets: 80
float4 _HologramRimColor;
// Native byte offsets: 100, 612
float _HologramVoxelEnable;
// Native byte offsets: 108, 620
float _HologramVoxelIntensity;
// Native byte offsets: 104, 616
float _HologramVoxelSmoothness;
// Native byte offsets: 128
float4 _MainTex_ST;
// Native byte offsets: 464
float _OutlineWidth;
// Native byte offsets: 28, 540
float _RimHoloIntensity;
// Native byte offsets: 24, 536
float _RimHoloPower;
// Native byte offsets: 20, 532
float _ScanSpeed;
// Native byte offsets: 16, 528
float _ScanTiling;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float _GlobalCameraFov;
float2 _GlobalMipBias;
float _GlobalOutlineOffset;
float _GlobalOutlineWidth;
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 d26617ced6316af1d3c293ceb7a16f4fcd8e511bbd55ad1385264109d9829211
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float3 normal0 : NORMAL0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyz = asuint(input.normal0);
    // DXBC 0: mov r0.x, cb1[0].x
    r0.x = (uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))).x;
    // DXBC 1: mov r0.y, cb1[1].x
    r0.y = (uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))).y;
    // DXBC 2: mov r0.z, cb1[2].x
    r0.z = (uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))).z;
    // DXBC 3: dp3 r0.x, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 4: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: mul r0.y, cb0[65].x, cb1[0].y
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mad r0.y, cb0[64].x, cb1[0].x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 7: mad r0.y, cb0[66].x, cb1[0].z, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 8: mad r0.y, cb0[67].x, cb1[0].w, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: div r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mul r0.x, r0.x, cb2[3].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[7].x, cb2[2].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: dp2 r0.y, r0.yyyy, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yyyy)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 13: sincos r0.y, null, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.y = asuint(sineValue).y;
    // DXBC 14: mul r0.y, r0.y, l(0x4925bf99)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: mul r1.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r1.xyz, cb1[0].xyzx, v0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, cb1[2].xyzx, v0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: add r1.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: mov o3.xyz, r1.xyzx
    o3.xyz = (r1.xyzx).xyz;
    // DXBC 24: add r1.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: sample_l r2.xyzw, v0.xyxx, t0.xyzw, s0, l(0x00000000)
    arithmetic = _HologramNoiseTex.SampleLevel(sampler_HologramNoiseTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r0.z, r2.x, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 27: mul r0.z, r0.z, cb2[9].x
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_GlitchNoiseIntensity), asuint(_GlitchNoiseIntensity), asuint(_GlitchNoiseIntensity), asuint(_GlitchNoiseIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 28: mul r0.w, r0.z, r1.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r1.yyyy);
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.w, cb2[7].x, l(0x3dcccccd), r0.w
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 31: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 32: ge r0.w, r0.w, l(0x3f000000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 33: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 34: mul r2.x, cb2[2].w, cb2[7].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r2.x = asuint(arithmetic).x;
    // DXBC 35: mul r2.x, r0.z, r2.x
    arithmetic = asfloat(r0.zzzz) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 36: mul r2.x, r2.x, l(0x3ccccccd)
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r2.x = asuint(arithmetic).x;
    // DXBC 37: sincos r2.x, null, r2.x
    sincos(asfloat(r2.xxxx), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    // DXBC 38: mul r0.y, r0.y, r2.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 39: ge r2.x, r2.x, l(0x3f7d70a4)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).x;
    // DXBC 40: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 41: mul r0.w, r0.w, r2.x
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 42: mad r0.y, r0.w, r0.z, r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 43: mad r1.x, r0.x, r0.y, r1.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 44: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 45: mul r0.xyz, r1.xyzx, cb2[6].zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 46: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 47: div r0.xyz, r0.xyzx, cb2[6].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 48: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mul r0.w, cb2[6].y, cb2[6].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 50: mad o0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad o1.xy, v1.xyxx, cb2[8].xyxx, cb2[8].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 52: mul r0.xyz, v2.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v2.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 53: mad r0.xyz, cb1[0].xyzx, v2.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v2.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad o2.xyz, cb1[2].xyzx, v2.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v2.zzzz), asfloat(r0.xyzx));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 55: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyz = asfloat(o2).xyz;
    result.texcoord2.xyz = asfloat(o3).xyz;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 532a8986ac1dd6cc151b80e08f3fd6a3f31699e6299ab02eef5d13dbee97daf2
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyz = asuint(input.texcoord1.xyz);
    v3.xyz = asuint(input.texcoord2.xyz);
    // DXBC 0: mad r0.xy, cb1[7].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyz, r0.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r0.xyz, cb1[2].xxxx, r0.xyzx, cb1[0].yzwy
    arithmetic = mad(asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx), asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 5: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mul r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: dp3 r0.x, v3.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(v3.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 8: add r0.x, r0.x, l(0x3f800000)
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.y, cb1[1].y, cb1[7].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: mul r0.xy, r0.xyxx, l(0x3f000000, 0x40400000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3f000000u, 0x40400000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 11: mad r0.y, r0.x, cb1[1].x, r0.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 13: ge r0.y, l(0x3f000000), r0.y
    r0.y = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.yyyy)) * 0xffffffffu)).y;
    // DXBC 14: and r0.y, r0.y, l(0x3f266666)
    r0.y = ((r0.yyyy & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).y;
    // DXBC 15: mul r0.z, cb1[7].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.z = asuint(arithmetic).z;
    // DXBC 16: mul r0.z, r0.z, cb1[2].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: mad r0.x, r0.x, cb1[2].y, -r0.z
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.zzzz ^ 0x80000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 18: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 19: add r0.z, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) + asfloat(r0.yyyy);
    r0.z = asuint(arithmetic).z;
    // DXBC 20: add r1.xyz, -v3.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v3.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 22: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 23: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: dp3_sat r0.w, r1.xyzx, v2.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 25: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 26: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 27: mul r0.w, r0.w, cb1[1].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 28: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mul r0.w, r0.w, cb1[1].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: mul r0.z, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) * asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 31: mul r1.xyz, r0.wwww, cb1[5].xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mad r1.xyz, cb1[4].xyzx, cb1[3].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad o0.w, cb1[3].w, r0.y, r0.z
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.yyyy), asfloat(r0.zzzz));
    o0.w = asuint(arithmetic).w;
    // DXBC 34: sample_b r2.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mul r0.yzw, r1.xxyz, r2.xxyz
    arithmetic = asfloat(r1.xxyz) * asfloat(r2.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 36: mad r0.xyz, r0.xxxx, cb1[6].xxxx, r0.yzwy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.yzwy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul o0.xyz, r0.xyzx, cb1[0].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 13a1426fdfa53098a4d3928cda89f4cff20994dd63ebd63ca5361fc2cdec18fe
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float3 tangent0 : TANGENT0;
    float4 color0 : COLOR0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 o4 = 0u;
    uint4 o5 = 0u;
    uint4 o6 = 0u;
    uint4 o7 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyz = asuint(input.tangent0);
    v3.xyzw = asuint(input.color0);
    // DXBC 0: mov r0.x, cb1[0].x
    r0.x = (uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))).x;
    // DXBC 1: mov r0.y, cb1[1].x
    r0.y = (uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))).y;
    // DXBC 2: mov r0.z, cb1[2].x
    r0.z = (uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))).z;
    // DXBC 3: dp3 r0.x, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 4: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: mul r0.y, cb0[65].x, cb1[0].y
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mad r0.y, cb0[64].x, cb1[0].x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 7: mad r0.y, cb0[66].x, cb1[0].z, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 8: mad r0.y, cb0[67].x, cb1[0].w, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: div r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mul r0.x, r0.x, cb2[35].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[39].x, cb2[34].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: dp2 r0.y, r0.yyyy, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yyyy)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 13: sincos r0.y, null, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.y = asuint(sineValue).y;
    // DXBC 14: mul r0.y, r0.y, l(0x4925bf99)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: mul r1.xyz, cb0[68].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r1.xyz, cb1[4].xyzx, cb0[68].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, cb1[6].xyzx, cb0[68].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r1.xyz, cb1[7].xyzx, cb0[68].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: dp3 r1.y, r1.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 21: mul r2.xyz, cb0[70].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r2.xyz, cb1[4].xyzx, cb0[70].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mad r2.xyz, cb1[6].xyzx, cb0[70].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, cb1[7].xyzx, cb0[70].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: dp3 r1.z, r2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 26: mov r2.x, cb0[60].x
    r2.x = (uint4(asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]))).x;
    // DXBC 27: mov r2.y, cb0[62].x
    r2.y = (uint4(asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]))).y;
    // DXBC 28: mov r2.z, cb0[63].x
    r2.z = (uint4(asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]))).z;
    // DXBC 29: mov r1.w, l(0x3f800000)
    r1.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 30: dp3 r2.y, r2.xyzx, r1.yzwy
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 31: mul r3.xyz, cb0[69].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mad r3.xyz, cb1[4].xyzx, cb0[69].xxxx, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad r3.xyz, cb1[6].xyzx, cb0[69].zzzz, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r3.xyz, cb1[7].xyzx, cb0[69].wwww, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 35: dp3 r1.x, r3.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mov r3.x, cb0[61].y
    r3.x = (uint4(asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]))).x;
    // DXBC 37: mov r3.y, cb0[62].y
    r3.y = (uint4(asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]))).y;
    // DXBC 38: mov r3.z, cb0[63].y
    r3.z = (uint4(asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]))).z;
    // DXBC 39: dp3 r2.z, r3.xyzx, r1.xzwx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r1.xzwx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 40: mad r0.z, cb0[139].w, l(0x3f000000), l(0x3f400000)
    arithmetic = mad(asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 41: mul r0.zw, r0.zzzz, r2.yyyz
    arithmetic = asfloat(r0.zzzz) * asfloat(r2.yyyz);
    r0.zw = asuint(arithmetic).zw;
    // DXBC 42: mul r1.x, cb0[139].y, l(0x3b378034)
    arithmetic = asfloat(uint4(asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth))) * asfloat(uint4(0x3b378034u, 0x3b378034u, 0x3b378034u, 0x3b378034u));
    r1.x = asuint(arithmetic).x;
    // DXBC 43: mul r1.x, r1.x, v3.x
    arithmetic = asfloat(r1.xxxx) * asfloat(v3.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 44: mul r1.x, r1.x, cb2[29].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth)));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mul r1.yzw, v0.yyyy, cb1[1].xxyz
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1])));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 46: mad r1.yzw, cb1[0].xxyz, v0.xxxx, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(v0.xxxx), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 47: mad r1.yzw, cb1[2].xxyz, v0.zzzz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(v0.zzzz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 48: add r1.yzw, r1.yyzw, cb1[3].xxyz
    arithmetic = asfloat(r1.yyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3])));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 49: mul r2.xyzw, r1.zzzz, cb0[77].xyzw
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 50: mad r2.xyzw, cb0[76].xyzw, r1.yyyy, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.yyyy), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 51: mad r2.xyzw, cb0[78].xyzw, r1.wwww, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.wwww), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 52: add r2.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 53: mad r1.yz, r0.zzwz, r1.xxxx, r2.xxyx
    arithmetic = mad(asfloat(r0.zzwz), asfloat(r1.xxxx), asfloat(r2.xxyx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 54: mad r0.z, cb2[39].x, l(0x3dcccccd), r1.z
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r1.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 55: sincos r0.z, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.z = asuint(sineValue).z;
    // DXBC 56: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 57: ge r0.z, r0.z, l(0x3f000000)
    r0.z = ((uint4(asfloat(r0.zzzz) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 58: mul r0.w, cb2[34].w, cb2[39].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 59: mul r0.w, r0.w, l(0x3ccccccd)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 60: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 61: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 62: ge r0.w, r0.w, l(0x3f7d70a4)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).w;
    // DXBC 63: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 64: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 65: mad r1.x, r0.x, r0.y, r1.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 66: add r0.x, -v3.y, l(0x3f800000)
    arithmetic = asfloat((v3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 67: mul r0.x, r0.x, cb0[139].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov)));
    r0.x = asuint(arithmetic).x;
    // DXBC 68: mul r0.x, r0.x, cb0[139].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset)));
    r0.x = asuint(arithmetic).x;
    // DXBC 69: mad r1.w, -r0.x, l(0x3c99999a), r2.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3c99999au, 0x3c99999au, 0x3c99999au, 0x3c99999au)), asfloat(r2.zzzz));
    r1.w = asuint(arithmetic).w;
    // DXBC 70: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 71: mul r0.xyz, r1.xzwx, cb2[38].zzzz
    arithmetic = asfloat(r1.xzwx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 72: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: div r0.xyz, r0.xyzx, cb2[38].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r0.xyz, -r1.xzwx, r0.xyzx
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r0.w, cb2[38].y, cb2[38].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 76: mad o0.xyz, r0.wwww, r0.xyzx, r1.xzwx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xzwx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 78: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 79: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 80: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 81: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 82: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 83: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 84: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord7.xyz = asfloat(o2).xyz;
    result.texcoord8.xyzw = asfloat(o3).xyzw;
    result.texcoord1.xyz = asfloat(o4).xyz;
    result.texcoord2.xyz = asfloat(o5).xyz;
    result.texcoord3.xyz = asfloat(o6).xyz;
    result.texcoord4.xyzw = asfloat(o7).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 7, parameter blob 6, DXBC SHA256 3ec38f1e95f50c6cee57c2a76bb12aa87100280a08b5c0c7814d29efdb96a86d
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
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
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    v4.xyz = asuint(input.texcoord1.xyz);
    v5.xyz = asuint(input.texcoord2.xyz);
    v6.xyz = asuint(input.texcoord3.xyz);
    v7.xyzw = asuint(input.texcoord4.xyzw);
    // DXBC 0: add r0.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 2: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 3: mul r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: dp3_sat r0.x, r0.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r0.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 6: log r0.x, r0.x
    arithmetic = log2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 7: mul r0.x, r0.x, cb1[33].z
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.x = asuint(arithmetic).x;
    // DXBC 8: exp r0.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.x, r0.x, cb1[33].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 10: dp3 r0.y, cb1[32].yzwy, cb1[32].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 11: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: mul r0.yzw, r0.yyyy, cb1[32].yyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 13: dp3 r0.y, v5.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 14: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: mul r0.z, cb1[33].y, cb1[39].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.z = asuint(arithmetic).z;
    // DXBC 16: mul r0.yz, r0.yyzy, l(0x00000000, 0x3f000000, 0x40400000, 0x00000000)
    arithmetic = asfloat(r0.yyzy) * asfloat(uint4(0x00000000u, 0x3f000000u, 0x40400000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 17: mad r0.z, r0.y, cb1[33].x, r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 18: frc r0.z, r0.z
    arithmetic = frac(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 19: ge r0.z, l(0x3f000000), r0.z
    r0.z = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.zzzz)) * 0xffffffffu)).z;
    // DXBC 20: and r0.z, r0.z, l(0x3f266666)
    r0.z = ((r0.zzzz & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).z;
    // DXBC 21: mul r0.w, cb1[39].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 22: mul r0.w, r0.w, cb1[34].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 23: mad r0.y, r0.y, cb1[34].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 24: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 25: add r0.w, r0.y, r0.z
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 26: mul r0.x, r0.x, r0.w
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.wwww);
    r0.x = asuint(arithmetic).x;
    // DXBC 27: mad o0.w, cb1[35].w, r0.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.zzzz), asfloat(r0.xxxx));
    o0.w = asuint(arithmetic).w;
    // DXBC 28: mad r0.xz, cb1[39].xxxx, l(0x3d4ccccd, 0x00000000, 0x3f800000, 0x00000000), v1.xxyx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x00000000u, 0x3f800000u, 0x00000000u)), asfloat(v1.xxyx));
    r0.xz = asuint(arithmetic).xz;
    // DXBC 29: sample_b r1.xyzw, r0.xzxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r0.xzxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mul r0.xzw, r1.xxyz, cb1[34].xxxx
    arithmetic = asfloat(r1.xxyz) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r0.xzw = asuint(arithmetic).xzw;
    // DXBC 31: mad r0.xyz, r0.yyyy, cb1[38].xxxx, r0.xzwx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r0.xyzx, cb1[32].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: ret
    return asfloat(o0);
}
#endif
