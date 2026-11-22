// Native source: Gallop/3D/Chara/HologramToonMayu/A
// Asset path: assets/_gallop/resources/shader/3d/character/characterhologramtoonmayua.shader
// Native pathID: -1066604134439006099
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 624
float _AppTime;
// Native byte offsets: 176
float4 _CharaColor;
// Native byte offsets: 512
float _ColorFlickerSpeed;
// Native byte offsets: 516
float3 _Direction;
// Native byte offsets: 560
float _GlitchIntensity;
// Native byte offsets: 556
float _GlitchSpeed;
// Native byte offsets: 552
float _GlowSpeed;
// Native byte offsets: 548
float _GlowTiling;
// Native byte offsets: 544
float _Grain;
// Native byte offsets: 572
float _HologramAlpha;
// Native byte offsets: 576
float4 _HologramBaseColor;
// Native byte offsets: 568
float _HologramEmission;
// Native byte offsets: 608
float _HologramGlowIntensity;
// Native byte offsets: 592
float4 _HologramRimColor;
// Native byte offsets: 612
float _HologramVoxelEnable;
// Native byte offsets: 620
float _HologramVoxelIntensity;
// Native byte offsets: 616
float _HologramVoxelSmoothness;
// Native byte offsets: 208
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 336
float4 _MaskColorB1;
// Native byte offsets: 352
float4 _MaskColorB2;
// Native byte offsets: 304
float4 _MaskColorG1;
// Native byte offsets: 320
float4 _MaskColorG2;
// Native byte offsets: 272
float4 _MaskColorR1;
// Native byte offsets: 288
float4 _MaskColorR2;
// Native byte offsets: 540
float _RimHoloIntensity;
// Native byte offsets: 536
float _RimHoloPower;
// Native byte offsets: 196
float _Saturation;
// Native byte offsets: 532
float _ScanSpeed;
// Native byte offsets: 528
float _ScanTiling;
// Native byte offsets: 192
float _Silhouette;
// Native byte offsets: 112
float4 _ToonDarkColor;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float2 _GlobalMipBias;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float _Global_MaxDensity;
float _Global_MaxHeight;
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 b2670791ccbac58990692de59bb60a421f6248a64cad54c0fb29b535789d77da
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float3 normal0 : NORMAL0;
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
    v2.xyz = asuint(input.normal0);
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
    // DXBC 11: mul r0.y, cb2[34].w, cb2[39].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: mul r0.y, r0.y, l(0x3ccccccd)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r0.y = asuint(arithmetic).y;
    // DXBC 13: sincos r0.y, null, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.y = asuint(sineValue).y;
    // DXBC 14: ge r0.z, r0.y, l(0x3f7d70a4)
    r0.z = ((uint4(asfloat(r0.yyyy) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).z;
    // DXBC 15: and r0.z, r0.z, l(0x3f800000)
    r0.z = ((r0.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 16: mad r0.w, cb2[39].x, cb2[34].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: dp2 r0.w, r0.wwww, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.wwww)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 18: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 19: mul r0.w, r0.w, l(0x4925bf99)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.w = asuint(arithmetic).w;
    // DXBC 20: frc r0.w, r0.w
    arithmetic = frac(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 21: mul r1.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r1.xyz, cb1[0].xyzx, v0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mad r1.xyz, cb1[2].xyzx, v0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r2.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r1.xyz, cb1[3].xyzx, v0.wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(v0.wwww), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r3.xyzw, r2.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r3.xyzw, cb0[76].xyzw, r2.xxxx, r3.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r2.xxxx), asfloat(r3.xyzw));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: mad r3.xyzw, cb0[78].xyzw, r2.zzzz, r3.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r2.zzzz), asfloat(r3.xyzw));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: div_sat r1.w, r2.y, cb0[142].y
    arithmetic = saturate(asfloat(r2.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 30: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 31: add r2.xyzw, r3.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r3.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: mad r3.x, cb2[39].x, l(0x3dcccccd), r2.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r2.yyyy));
    r3.x = asuint(arithmetic).x;
    // DXBC 33: sincos r3.x, null, r3.x
    sincos(asfloat(r3.xxxx), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    // DXBC 34: mul r0.w, r0.w, r3.x
    arithmetic = asfloat(r0.wwww) * asfloat(r3.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 35: ge r3.x, r3.x, l(0x3f000000)
    r3.x = ((uint4(asfloat(r3.xxxx) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).x;
    // DXBC 36: and r3.x, r3.x, l(0x3f800000)
    r3.x = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 37: mul r0.y, r0.y, r0.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 38: mad r0.y, r3.x, r0.z, r0.y
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 39: mad r2.x, r0.x, r0.y, r2.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 40: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 41: mul r0.xyz, r2.xyzx, cb2[38].zzzz
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 42: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: div r0.xyz, r0.xyzx, cb2[38].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 45: mul r0.w, cb2[38].y, cb2[38].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 46: mad o0.xyz, r0.wwww, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r2.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 47: mul r0.x, r1.y, cb0[65].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: mad r0.x, cb0[64].z, r1.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r1.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 49: mad r0.x, cb0[66].z, r1.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r1.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 50: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 51: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 52: div_sat r0.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    r0.x = asuint(arithmetic).x;
    // DXBC 53: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 54: mad r0.x, r0.x, r1.w, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.wwww), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
    r0.x = asuint(arithmetic).x;
    // DXBC 55: mov_sat o1.zw, r0.xxxx
    arithmetic = saturate(asfloat(r0.xxxx));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 56: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 57: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 58: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 59: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 60: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 61: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 62: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 63: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord5.xy = asfloat(o1).zw;
    result.texcoord7.xyz = asfloat(o2).xyz;
    result.texcoord8.xyzw = asfloat(o3).xyzw;
    result.texcoord1.xyz = asfloat(o4).xyz;
    result.texcoord2.xyz = asfloat(o5).xyz;
    result.texcoord3.xyz = asfloat(o6).xyz;
    result.texcoord4.xyzw = asfloat(o7).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 4, parameter blob 2, DXBC SHA256 99ec785910762afbdc54745ed992f13e116916cce627a100b8c5c8f66f3d61a3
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
    uint4 v4 = 0u;
    uint4 v5 = 0u;
    uint4 v6 = 0u;
    uint4 v7 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord5.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    v4.xyz = asuint(input.texcoord1.xyz);
    v5.xyz = asuint(input.texcoord2.xyz);
    v6.xyz = asuint(input.texcoord3.xyz);
    v7.xyzw = asuint(input.texcoord4.xyzw);
    // DXBC 0: add r0.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: ge r0.w, l(0x3f000000), cb1[7].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 2: and r1.x, r0.w, l(0x3f800000)
    r1.x = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 3: movc r1.yzw, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xxyz
    r1.yzw = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z)))).yzw;
    // DXBC 4: mad r0.xyz, r1.xxxx, r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 5: sample_b r2.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyz, r2.xyzx, r0.xyzx, r1.yzwy
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r0.xyzx), asfloat(r1.yzwy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mul r1.xyz, cb1[11].xyzx, cb1[13].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: add r1.xyz, -r0.xyzx, cb1[11].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mad r0.xyz, cb1[12].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 12: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 13: mul r0.xyz, r0.xyzx, cb1[12].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r1.x, -cb1[12].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 15: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 18: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 19: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: dp3_sat r0.w, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 21: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 22: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 23: mul r0.w, r0.w, cb1[33].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 24: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mul r0.w, r0.w, cb1[33].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 26: mul r1.xyz, r0.wwww, cb1[37].xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mad r1.xyz, cb1[36].xyzx, cb1[35].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 29: dp3 r1.x, cb1[32].yzwy, cb1[32].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 30: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 31: mul r1.xyz, r1.xxxx, cb1[32].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 33: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 34: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 35: mul r1.y, cb1[39].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.y = asuint(arithmetic).y;
    // DXBC 36: mul r1.y, r1.y, cb1[34].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.y = asuint(arithmetic).y;
    // DXBC 37: mad r1.y, r1.x, cb1[34].y, -r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.yyyy ^ 0x80000000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 38: frc r1.y, r1.y
    arithmetic = frac(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 39: mad r0.xyz, r1.yyyy, cb1[38].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 40: mad r1.zw, cb1[39].xxxx, l(0x00000000, 0x00000000, 0x3d4ccccd, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x00000000u, 0x3d4ccccdu, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 41: sample_b r2.xyzw, r1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 42: mad r0.xyz, r2.xyzx, cb1[34].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mul o0.xyz, r0.xyzx, cb1[32].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mul r0.x, cb1[33].y, cb1[39].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 45: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: mad r0.x, r1.x, cb1[33].x, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 47: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 49: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 50: add r0.y, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 51: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 52: mad o0.w, cb1[35].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 53: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 5, parameter blob 3, DXBC SHA256 9dc21c6cac10e89ba3586fed9f2728cefc5387ca50d490196d1df67c7f9728c8
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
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
    v1.zw = asuint(input.texcoord5.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    v4.xyz = asuint(input.texcoord1.xyz);
    v5.xyz = asuint(input.texcoord2.xyz);
    v6.xyz = asuint(input.texcoord3.xyz);
    v7.xyzw = asuint(input.texcoord4.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 2: sample_b r2.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 4: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 5: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r1.xyz, r3.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r1.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r1.xyz, r2.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r1.xyz, cb1[19].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r1.xyz, r3.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 17: add r1.xyz, cb1[20].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, r2.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 20: add r1.xyz, cb1[21].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r1.xyz, r3.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r1.xyz, cb1[22].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r1.xyz, r2.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: add r1.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 27: ge r0.w, l(0x3f000000), cb1[7].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 28: and r1.w, r0.w, l(0x3f800000)
    r1.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 29: movc r2.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r2.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 30: mad r1.xyz, r1.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul r1.xyz, cb1[11].xyzx, cb1[13].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 35: add r1.xyz, -r0.xyzx, cb1[11].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 36: mad r0.xyz, cb1[12].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 37: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 38: mul r0.xyz, r0.xyzx, cb1[12].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: add r1.x, -cb1[12].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 40: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 41: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 42: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 43: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 44: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 45: dp3_sat r0.w, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 46: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 47: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 48: mul r0.w, r0.w, cb1[33].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 49: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 50: mul r0.w, r0.w, cb1[33].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 51: mul r1.xyz, r0.wwww, cb1[37].xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 52: mad r1.xyz, cb1[36].xyzx, cb1[35].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 53: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 54: dp3 r1.x, cb1[32].yzwy, cb1[32].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 55: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 56: mul r1.xyz, r1.xxxx, cb1[32].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 57: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 58: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 59: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 60: mul r1.y, cb1[39].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.y = asuint(arithmetic).y;
    // DXBC 61: mul r1.y, r1.y, cb1[34].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.y = asuint(arithmetic).y;
    // DXBC 62: mad r1.y, r1.x, cb1[34].y, -r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.yyyy ^ 0x80000000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 63: frc r1.y, r1.y
    arithmetic = frac(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 64: mad r0.xyz, r1.yyyy, cb1[38].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r1.zw, cb1[39].xxxx, l(0x00000000, 0x00000000, 0x3d4ccccd, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x00000000u, 0x3d4ccccdu, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 66: sample_b r2.xyzw, r1.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 67: mad r0.xyz, r2.xyzx, cb1[34].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mul o0.xyz, r0.xyzx, cb1[32].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r0.x, cb1[33].y, cb1[39].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 70: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 71: mad r0.x, r1.x, cb1[33].x, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 72: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 73: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 74: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 75: add r0.y, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 76: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 77: mad o0.w, cb1[35].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 78: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 3
// Native vertex blob 7, parameter blob 6, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 8, parameter blob 6, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
