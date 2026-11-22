// Native source: Gallop/3D/Chara/HologramToonFace/TSERA
// Asset path: assets/_gallop/resources/shader/3d/character/characterhologramtoonfacetsera.shader
// Native pathID: 6224815402255411222
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 752, 800
float _AppTime;
// Native byte offsets: 240
float4 _CharaColor;
// Native byte offsets: 368
float _CheekPretenseThreshold;
// Native byte offsets: 640, 688
float _ColorFlickerSpeed;
// Native byte offsets: 224
float _Cutoff;
// Native byte offsets: 380
float _CylinderBlend;
// Native byte offsets: 644, 692
float3 _Direction;
// Native byte offsets: 288
float4 _DirtRate;
// Native byte offsets: 304
float _DirtScale;
// Native byte offsets: 352
float4 _EmissiveColor;
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
// Native byte offsets: 416
float3 _FaceCenterPos;
// Native byte offsets: 400
float3 _FaceForward;
// Native byte offsets: 388
float3 _FaceUp;
// Native byte offsets: 688, 736
float _GlitchIntensity;
// Native byte offsets: 684, 732
float _GlitchSpeed;
// Native byte offsets: 680, 728
float _GlowSpeed;
// Native byte offsets: 676, 724
float _GlowTiling;
// Native byte offsets: 672, 720
float _Grain;
// Native byte offsets: 700, 748
float _HologramAlpha;
// Native byte offsets: 752
float4 _HologramBaseColor;
// Native byte offsets: 744
float _HologramEmission;
// Native byte offsets: 736, 784
float _HologramGlowIntensity;
// Native byte offsets: 768
float4 _HologramRimColor;
// Native byte offsets: 740, 788
float _HologramVoxelEnable;
// Native byte offsets: 748, 796
float _HologramVoxelIntensity;
// Native byte offsets: 744, 792
float _HologramVoxelSmoothness;
// Native byte offsets: 320
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 512
float4 _MaskColorB1;
// Native byte offsets: 528
float4 _MaskColorB2;
// Native byte offsets: 480
float4 _MaskColorG1;
// Native byte offsets: 496
float4 _MaskColorG2;
// Native byte offsets: 448
float4 _MaskColorR1;
// Native byte offsets: 464
float4 _MaskColorR2;
// Native byte offsets: 608
float4 _MaskToonColorB1;
// Native byte offsets: 624
float4 _MaskToonColorB2;
// Native byte offsets: 576
float4 _MaskToonColorG1;
// Native byte offsets: 592
float4 _MaskToonColorG2;
// Native byte offsets: 544
float4 _MaskToonColorR1;
// Native byte offsets: 560
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 372
float _NosePretenseThreshold;
// Native byte offsets: 376
float _NoseVisibility;
// Native byte offsets: 432
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 592, 640
float _OutlineWidth;
// Native byte offsets: 144
float4 _RimColor;
// Native byte offsets: 192
float4 _RimColor2;
// Native byte offsets: 132
float _RimFeather;
// Native byte offsets: 184
float _RimFeather2;
// Native byte offsets: 668, 716
float _RimHoloIntensity;
// Native byte offsets: 664, 712
float _RimHoloPower;
// Native byte offsets: 172
float _RimHorizonOffset;
// Native byte offsets: 212
float _RimHorizonOffset2;
// Native byte offsets: 160
float _RimShadow;
// Native byte offsets: 168
float _RimShadowRate;
// Native byte offsets: 220
float _RimShadowRate2;
// Native byte offsets: 164
float _RimSpecRate;
// Native byte offsets: 208
float _RimSpecRate2;
// Native byte offsets: 128
float _RimStep;
// Native byte offsets: 180
float _RimStep2;
// Native byte offsets: 176
float _RimVerticalOffset;
// Native byte offsets: 216
float _RimVerticalOffset2;
// Native byte offsets: 260
float _Saturation;
// Native byte offsets: 660, 708
float _ScanSpeed;
// Native byte offsets: 656, 704
float _ScanTiling;
// Native byte offsets: 256
float _Silhouette;
// Native byte offsets: 32
float4 _SpecularColor;
// Native byte offsets: 48
float _SpecularPower;
// Native byte offsets: 96
float4 _ToonBrightColor;
// Native byte offsets: 112
float4 _ToonDarkColor;
// Native byte offsets: 64
float _ToonFeather;
// Native byte offsets: 60
float _ToonStep;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 428
int _UseOriginalDirectionalLight;
// Native byte offsets: 444
float _VertexColorToonPower;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float _GlobalCameraFov;
float4 _GlobalDirtColor;
float4 _GlobalDirtRimSpecularColor;
float4 _GlobalDirtToonColor;
float2 _GlobalMipBias;
float _GlobalOutlineOffset;
float _GlobalOutlineWidth;
float4 _GlobalRimColor;
float4 _GlobalToonColor;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float _Global_MaxDensity;
float _Global_MaxHeight;
float4 _MainLightColor;
float4 _MainLightPosition;
float4 _ProjectorColor;
float4x4 unity_Projector;
float4x4 unity_ProjectorClip;
Texture2D<float4> _DirtTex;
Texture2D<float4> _EmissiveTex;
Texture2D<float4> _EnvMap;
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ProjectorTex;
Texture2D<float4> _ToonMap;
Texture2D<float4> _TripleMaskMap;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_ToonMap;
SamplerState sampler_TripleMaskMap;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 a9905ed9a48a547ed1360df7a070366389dc78b67636de54c96f5a38403f45df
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
    // DXBC 10: mul r0.x, r0.x, cb2[46].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mul r0.y, cb2[45].w, cb2[50].x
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
    // DXBC 16: mad r0.w, cb2[50].x, cb2[45].w, l(0x3f800000)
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
    // DXBC 29: add r3.xyzw, r3.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r3.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r1.w, cb2[50].x, l(0x3dcccccd), r3.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r3.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 31: sincos r1.w, null, r1.w
    sincos(asfloat(r1.wwww), sineValue, cosineValue);
    r1.w = asuint(sineValue).w;
    // DXBC 32: mul r0.w, r0.w, r1.w
    arithmetic = asfloat(r0.wwww) * asfloat(r1.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 33: ge r1.w, r1.w, l(0x3f000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 34: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 35: mul r0.y, r0.y, r0.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 36: mad r0.y, r1.w, r0.z, r0.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 37: mad r3.x, r0.x, r0.y, r3.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r3.xxxx));
    r3.x = asuint(arithmetic).x;
    // DXBC 38: mov o0.w, r3.w
    o0.w = (r3.wwww).w;
    // DXBC 39: mul r0.xyz, r3.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 40: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 41: div r0.xyz, r0.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 42: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mul r0.w, cb2[49].y, cb2[49].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 44: mad o0.xyz, r0.wwww, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r3.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 45: mul r0.x, r1.y, cb0[65].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: mad r0.x, cb0[64].z, r1.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r1.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 47: mad r0.x, cb0[66].z, r1.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r1.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 49: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 50: div_sat r0.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    r0.x = asuint(arithmetic).x;
    // DXBC 51: div_sat r0.y, r2.y, cb0[142].y
    arithmetic = saturate(asfloat(r2.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight))));
    r0.y = asuint(arithmetic).y;
    // DXBC 52: add r0.xy, -r0.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((r0.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 53: mad r0.x, r0.x, r0.y, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
    r0.x = asuint(arithmetic).x;
    // DXBC 54: mov_sat o1.zw, r0.xxxx
    arithmetic = saturate(asfloat(r0.xxxx));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 55: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 56: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 57: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 58: dp3 r0.x, v2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 59: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 60: ge r0.y, l(0x3727c5ac), r0.x
    r0.y = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.xxxx)) * 0xffffffffu)).y;
    // DXBC 61: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 62: add r0.z, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 63: mad r0.x, r0.y, r0.z, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 64: div r0.xyz, v2.xyzx, r0.xxxx
    arithmetic = asfloat(v2.xyzx) / asfloat(r0.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 65: add r1.xyz, -r0.xyzx, v2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 66: ge r0.w, l(0x3f000000), cb2[16].z
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 67: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 68: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r1.xyz, r0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mad r0.xyw, cb1[0].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 71: mad r0.xyz, cb1[2].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 72: add r1.xyz, r2.xyzx, -cb2[26].xyzx
    arithmetic = asfloat(r2.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 73: dp3 r0.w, cb2[24].yzwy, r1.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 74: mad r1.xyz, r0.wwww, cb2[24].yzwy, cb2[26].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 75: add r1.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mov o5.xyz, r2.xyzx
    o5.xyz = (r2.xyzx).xyz;
    // DXBC 77: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 78: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 79: mad r0.xyz, -r1.xyzx, r0.wwww, r0.xyzx
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 81: add r0.w, -cb2[23].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 82: mul r0.w, r0.w, v3.z
    arithmetic = asfloat(r0.wwww) * asfloat(v3.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 83: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 84: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 85: mul r1.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 86: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 87: mad o6.xyz, cb0[66].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 88: mad r0.x, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 89: exp o7.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    o7.x = asuint(arithmetic).x;
    // DXBC 90: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 91: ret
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
// Native fragment blob 7, parameter blob 5, DXBC SHA256 72d1be5d9f384efdfc714e852785f243cf6ee3e185677164d270538b9e18c97b
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
    uint4 r5 = 0u;
    uint4 r6 = 0u;
    uint4 r7 = 0u;
    uint4 r8 = 0u;
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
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
    // DXBC 0: add r0.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xy, r0.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: sample_b r0.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: sample_b r1.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: mul r1.xyz, r1.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: add r2.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r0.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: mul r0.w, r0.w, cb1[27].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 9: itof r1.w, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 10: ge r1.w, r1.w, l(0x3f800000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 11: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 12: dp3 r2.w, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 13: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 14: dp3 r3.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 15: rsq r3.x, r3.x
    arithmetic = rsqrt(asfloat(r3.xxxx));
    r3.x = asuint(arithmetic).x;
    // DXBC 16: mul r3.xyz, r3.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r4.xyz, cb1[27].xyzx, r2.wwww, -r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r3.xyz, r1.wwww, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 19: dp3 r1.w, v4.xyzx, r3.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 20: mul r2.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 21: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 22: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 23: dp2 r0.w, r0.wwww, r2.wwww
    arithmetic = (dot((asfloat(r0.wwww)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 24: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 26: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 27: movc r4.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r4.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 28: mul r4.xyz, r0.wwww, r4.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r2.w, r0.w, r3.w
    arithmetic = asfloat(r0.wwww) * asfloat(r3.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 30: mad r2.xyz, r2.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mad r1.xyz, r1.xyzx, r2.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r4.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: sample_b r2.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 34: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 35: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 36: movc r4.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r4.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 37: mul r4.xyz, r0.wwww, r4.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mul r0.w, r0.w, r3.w
    arithmetic = asfloat(r0.wwww) * asfloat(r3.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 39: add r5.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 40: mad r5.xyz, r0.wwww, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 41: mad r2.xyz, r2.xyzx, r5.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r5.xyzx), asfloat(r4.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 42: add r4.xyz, r1.xyzx, -r2.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 43: ge r0.w, l(0x00000000), cb1[4].x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 44: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 45: add r2.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 46: mad r3.w, r1.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 47: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 48: sample_b r5.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 49: mad r2.w, -r5.x, r3.w, r2.w
    arithmetic = mad(asfloat((r5.xxxx ^ 0x80000000u)), asfloat(r3.wwww), asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 50: mad r3.w, -r5.x, r3.w, cb1[3].w
    arithmetic = mad(asfloat((r5.xxxx ^ 0x80000000u)), asfloat(r3.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r3.w = asuint(arithmetic).w;
    // DXBC 51: add r3.w, r3.w, l(0xbd4ccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 52: mad_sat r3.w, r3.w, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r3.wwww), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r3.w = asuint(arithmetic).w;
    // DXBC 53: div r2.w, r2.w, cb1[4].x
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r2.w = asuint(arithmetic).w;
    // DXBC 54: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 55: mad r0.w, r0.w, -r2.w, r2.w
    arithmetic = mad(asfloat(r0.wwww), asfloat((r2.wwww ^ 0x80000000u)), asfloat(r2.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 56: mad r5.xzw, r0.wwww, r4.xxyz, r2.xxyz
    arithmetic = mad(asfloat(r0.wwww), asfloat(r4.xxyz), asfloat(r2.xxyz));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 57: mad r2.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 58: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 59: ge r4.w, l(0x80000000), cb1[11].x
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 60: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 61: ge r6.x, l(0x80000000), cb1[10].w
    r6.x = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).x;
    // DXBC 62: movc r6.x, r6.x, l(0x3f800000), l(0xbf800000)
    r6.x = (LiveModelSelect(r6.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).x;
    // DXBC 63: add r6.yzw, -v5.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v5.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r6.yzw = asuint(arithmetic).yzw;
    // DXBC 64: dp3 r7.x, r6.yzwy, r6.yzwy
    arithmetic = (dot((asfloat(r6.yzwy)).xyz, (asfloat(r6.yzwy)).xyz)).xxxx;
    r7.x = asuint(arithmetic).x;
    // DXBC 65: rsq r7.x, r7.x
    arithmetic = rsqrt(asfloat(r7.xxxx));
    r7.x = asuint(arithmetic).x;
    // DXBC 66: mul r6.yzw, r6.yyzw, r7.xxxx
    arithmetic = asfloat(r6.yyzw) * asfloat(r7.xxxx);
    r6.yzw = asuint(arithmetic).yzw;
    // DXBC 67: mov r7.x, cb0[64].x
    r7.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 68: mov r7.y, cb0[65].x
    r7.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 69: mov r7.z, cb0[66].x
    r7.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 70: mad r8.xyz, r7.xyzx, r6.xxxx, -r6.yzwy
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r6.xxxx), asfloat((r6.yzwy ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad r8.xyz, |cb1[10].wwww|, r8.xyzx, r6.yzwy
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r6.yzwy));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mov r9.x, cb0[64].y
    r9.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 73: mov r9.y, cb0[65].y
    r9.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 74: mov r9.z, cb0[66].y
    r9.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 75: mad r10.xyz, r9.xyzx, r4.wwww, -r8.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.wwww), asfloat((r8.xyzx ^ 0x80000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mad r8.xyz, |cb1[11].xxxx|, r10.xyzx, r8.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r10.xyzx), asfloat(r8.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 77: dp3 r4.w, r8.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r8.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 78: max r6.x, r4.w, l(0x00000000)
    arithmetic = max(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.x = asuint(arithmetic).x;
    // DXBC 79: log r6.x, r6.x
    arithmetic = log2(asfloat(r6.xxxx));
    r6.x = asuint(arithmetic).x;
    // DXBC 80: mul r2.w, r2.w, r6.x
    arithmetic = asfloat(r2.wwww) * asfloat(r6.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 81: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 82: min r2.w, r2.w, l(0x3f800000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 83: sample_b r8.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 84: add r8.xyz, r8.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 85: itof r6.x, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r6.x = asuint(arithmetic).x;
    // DXBC 86: mad r8.xyz, r6.xxxx, r8.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r6.xxxx), asfloat(r8.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mul r2.w, r2.w, r8.x
    arithmetic = asfloat(r2.wwww) * asfloat(r8.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 88: mul r10.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mul r10.xyz, r2.wwww, r10.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 90: max r10.xyz, r10.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r10.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 91: add r5.xzw, r5.xxzw, r10.xxyz
    arithmetic = asfloat(r5.xxzw) + asfloat(r10.xxyz);
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 92: add r10.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 93: mad r10.xyz, r0.wwww, r10.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 94: add r10.xyz, -r5.xzwx, r10.xyzx
    arithmetic = asfloat((r5.xzwx ^ 0x80000000u)) + asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 95: sample_b r11.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r11.xyzw = asuint(arithmetic).xyzw;
    // DXBC 96: mul r11.xyz, r11.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r11.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 97: dp3 r0.w, r11.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 98: mad r5.xzw, r0.wwww, r10.xxyz, r5.xxzw
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xxyz), asfloat(r5.xxzw));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 99: mul r0.xyz, r0.xyzx, r5.xzwx
    arithmetic = asfloat(r0.xyzx) * asfloat(r5.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r0.xyz, r0.xyzx, cb1[3].zzzz, -r5.xzwx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r5.xzwx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mul r2.w, r8.y, cb1[3].y
    arithmetic = asfloat(r8.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 102: mad r0.xyz, r2.wwww, r0.xyzx, r5.xzwx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r0.xyzx), asfloat(r5.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 103: add r2.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r2.w = asuint(arithmetic).w;
    // DXBC 104: add r2.w, -r4.w, r2.w
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 105: div r2.w, r2.w, cb1[8].y
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r2.w = asuint(arithmetic).w;
    // DXBC 106: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 107: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 108: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 109: mul r2.w, r2.w, cb1[9].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.w = asuint(arithmetic).w;
    // DXBC 110: mul r2.w, r8.z, r2.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 111: add r5.xzw, -cb1[2].xxyz, cb1[9].xxyz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z)));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 112: mad r5.xzw, cb1[10].yyyy, r5.xxzw, cb1[2].xxyz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r5.xxzw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z))));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 113: mul r5.xzw, r2.wwww, r5.xxzw
    arithmetic = asfloat(r2.wwww) * asfloat(r5.xxzw);
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 114: add r2.w, r1.w, cb1[10].x
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.w = asuint(arithmetic).w;
    // DXBC 115: add r1.w, r1.w, cb1[13].w
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.w = asuint(arithmetic).w;
    // DXBC 116: add r2.w, r2.w, cb1[10].z
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 117: mul r5.xzw, r2.wwww, r5.xxzw
    arithmetic = asfloat(r2.wwww) * asfloat(r5.xxzw);
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 118: mad r0.xyz, r5.xzwx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r5.xzwx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 119: ge r8.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r8.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 120: movc r8.xy, r8.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r8.xy = (LiveModelSelect(r8.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 121: mad r7.xyz, r7.xyzx, r8.xxxx, -r6.yzwy
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r8.xxxx), asfloat((r6.yzwy ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 122: mad r7.xyz, |cb1[13].yyyy|, r7.xyzx, r6.yzwy
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r6.yzwy));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 123: dp3_sat r2.w, r6.yzwy, v4.xyzx
    arithmetic = saturate((dot((asfloat(r6.yzwy)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 124: add r2.w, -r2.w, l(0x3f800000)
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 125: log r2.w, r2.w
    arithmetic = log2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 126: mul r2.w, r2.w, cb1[44].z
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r2.w = asuint(arithmetic).w;
    // DXBC 127: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 128: mul r2.w, r2.w, cb1[44].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r2.w = asuint(arithmetic).w;
    // DXBC 129: mad r6.xyz, r9.xyzx, r8.yyyy, -r7.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r8.yyyy), asfloat((r7.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mad r6.xyz, |cb1[13].zzzz|, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 131: dp3 r4.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 132: add r6.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r6.x = asuint(arithmetic).x;
    // DXBC 133: add r4.w, -r4.w, r6.x
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r6.xxxx);
    r4.w = asuint(arithmetic).w;
    // DXBC 134: div r4.w, r4.w, cb1[11].z
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r4.w = asuint(arithmetic).w;
    // DXBC 135: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 136: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 137: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 138: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 139: mul r4.w, r8.z, r4.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 140: add r6.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 141: mad r6.xyz, cb1[13].xxxx, r6.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r6.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 142: mul r6.xyz, r4.wwww, r6.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 143: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 144: mad r0.xyz, r6.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 145: mul r5.xz, r5.xxzx, cb0[149].xxyx
    arithmetic = asfloat(r5.xxzx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x)));
    r5.xz = asuint(arithmetic).xz;
    // DXBC 146: add r1.w, r5.z, r5.x
    arithmetic = asfloat(r5.zzzz) + asfloat(r5.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 147: mad r1.w, r5.w, cb0[149].z, r1.w
    arithmetic = mad(asfloat(r5.wwww), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 148: ge r1.w, l(0x3727c5ac), r1.w
    r1.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).w;
    // DXBC 149: movc r5.xzw, r1.wwww, cb0[151].xxyz, cb0[152].xxyz
    r5.xzw = (LiveModelSelect(r1.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z)))).xzw;
    // DXBC 150: add r5.xzw, -r0.xxyz, r5.xxzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r5.xxzw);
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 151: mad r0.xyz, r0.wwww, r5.xzwx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r5.xzwx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 152: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 153: mul r5.xzw, r3.yyzx, cb1[25].zzxy
    arithmetic = asfloat(r3.yyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y)));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 154: mad r5.xzw, cb1[25].yyzx, r3.zzxy, -r5.xxzw
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x))), asfloat(r3.zzxy), asfloat((r5.xxzw ^ 0x80000000u)));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 155: dp3 r1.w, r5.xzwx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r5.xzwx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 156: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 157: movc r1.w, r1.w, l(0x3f800000), l(0xbf800000)
    r1.w = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 158: add r5.xzw, v5.yyzx, -cb1[26].yyzx
    arithmetic = asfloat(v5.yyzx) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 159: mul r6.xyz, r5.xzwx, cb1[25].zxyz
    arithmetic = asfloat(r5.xzwx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 160: mad r5.xzw, cb1[25].yyzx, r5.zzwx, -r6.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x))), asfloat(r5.zzwx), asfloat((r6.xxyz ^ 0x80000000u)));
    r5.xzw = asuint(arithmetic).xzw;
    // DXBC 161: dp3 r4.w, r5.xzwx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r5.xzwx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 162: ge r4.w, r4.w, l(0x00000000)
    r4.w = ((uint4(asfloat(r4.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 163: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 164: mad r1.w, r4.w, r1.w, l(0x3f800000)
    arithmetic = mad(asfloat(r4.wwww), asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 165: mul r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 166: mad r4.xyz, r1.wwww, r4.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r2.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 167: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 168: mad r1.xyz, r1.wwww, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 169: add r2.xyz, -r0.xyzx, r4.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 170: dp3 r1.w, cb1[25].xyzx, -r3.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r3.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 171: add r1.w, r1.w, l(0x3dcccccd)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r1.w = asuint(arithmetic).w;
    // DXBC 172: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 173: add r1.w, -r1.w, l(0x3f000000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 174: mad r1.w, -|r1.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r1.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 175: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 176: dp3 r4.x, cb1[24].yzwy, r3.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 177: dp3 r3.x, cb1[25].xyzx, r3.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 178: add r3.x, -|r3.x|, l(0x3f800000)
    arithmetic = asfloat(((r3.xxxx & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 179: add_sat r3.x, r3.x, r3.x
    arithmetic = saturate(asfloat(r3.xxxx) + asfloat(r3.xxxx));
    r3.x = asuint(arithmetic).x;
    // DXBC 180: min r3.y, r4.x, l(0x00000000)
    arithmetic = min(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.y = asuint(arithmetic).y;
    // DXBC 181: add r3.y, r3.y, l(0x3f800000)
    arithmetic = asfloat(r3.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.y = asuint(arithmetic).y;
    // DXBC 182: mul r3.y, r3.y, r3.y
    arithmetic = asfloat(r3.yyyy) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 183: mul r1.w, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 184: add r3.y, r5.y, l(0xbf028f5c)
    arithmetic = asfloat(r5.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r3.y = asuint(arithmetic).y;
    // DXBC 185: max r3.y, r3.y, l(0x00000000)
    arithmetic = max(asfloat(r3.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.y = asuint(arithmetic).y;
    // DXBC 186: add r3.y, r3.y, r3.y
    arithmetic = asfloat(r3.yyyy) + asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 187: mul r3.y, r3.w, r3.y
    arithmetic = asfloat(r3.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 188: mul r1.w, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 189: add r3.yz, -cb1[23].xxyx, l(0x00000000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.yz = asuint(arithmetic).yz;
    // DXBC 190: ge r1.w, r1.w, r3.y
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r3.yyyy)) * 0xffffffffu)).w;
    // DXBC 191: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 192: ge r3.y, r5.y, l(0x3f028f5c)
    r3.y = ((uint4(asfloat(r5.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).y;
    // DXBC 193: and r3.y, r3.y, l(0x3f800000)
    r3.y = ((r3.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 194: mul r1.w, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 195: mad r0.xyz, r1.wwww, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 196: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 197: min r1.w, r5.y, l(0x3efae148)
    arithmetic = min(asfloat(r5.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 198: ge r2.x, l(0x3efae148), r5.y
    r2.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r5.yyyy)) * 0xffffffffu)).x;
    // DXBC 199: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 200: mad r1.w, r1.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 201: mul r1.w, r3.x, r1.w
    arithmetic = asfloat(r3.xxxx) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 202: ge r1.w, r1.w, r3.z
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r3.zzzz)) * 0xffffffffu)).w;
    // DXBC 203: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 204: mul r1.w, r2.x, r1.w
    arithmetic = asfloat(r2.xxxx) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 205: mul r1.w, r1.w, cb1[23].z
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.w = asuint(arithmetic).w;
    // DXBC 206: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 207: sample_b r1.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 208: mul r1.xyz, r1.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 209: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 210: mul r2.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 211: mad r0.xyz, r0.xyzx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 212: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 213: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 214: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 215: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 216: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 217: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 218: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 219: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 220: mul r1.xyz, r2.wwww, cb1[48].xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 221: mad r1.xyz, cb1[47].xyzx, cb1[46].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 222: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 223: dp3 r0.w, cb1[43].yzwy, cb1[43].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 224: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 225: mul r1.xyz, r0.wwww, cb1[43].yzwy
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 226: dp3 r0.w, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 227: add r0.w, r0.w, l(0x3f800000)
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 228: mul r0.w, r0.w, l(0x3f000000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 229: mul r1.x, cb1[50].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 230: mul r1.x, r1.x, cb1[45].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.x = asuint(arithmetic).x;
    // DXBC 231: mad r1.x, r0.w, cb1[45].y, -r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.xxxx ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 232: frc r1.x, r1.x
    arithmetic = frac(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 233: mad r0.xyz, r1.xxxx, cb1[49].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 234: mad r1.yz, cb1[50].xxxx, l(0x00000000, 0x3d4ccccd, 0x3f800000, 0x00000000), v1.xxyx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x3d4ccccdu, 0x3f800000u, 0x00000000u)), asfloat(v1.xxyx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 235: sample_b r3.xyzw, r1.yzyy, t7.xyzw, s7, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 236: mad r0.xyz, r3.xyzx, cb1[45].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 237: mul o0.xyz, r0.xyzx, cb1[43].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 238: mul r0.x, cb1[44].y, cb1[50].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 239: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 240: mad r0.x, r0.w, cb1[44].x, r0.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 241: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 242: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 243: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 244: add r0.y, r1.x, r0.x
    arithmetic = asfloat(r1.xxxx) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 245: mul r0.y, r2.w, r0.y
    arithmetic = asfloat(r2.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 246: mad o0.w, cb1[46].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 247: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 11, parameter blob 6, DXBC SHA256 76096f6d12d3e98e6299c928625a49426b49afaded396e02c2efa4b2ceb81af7
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
    uint4 r5 = 0u;
    uint4 r6 = 0u;
    uint4 r7 = 0u;
    uint4 r8 = 0u;
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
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
    // DXBC 0: add r0.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xy, r0.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: sample_b r0.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: sample_b r1.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r2.xyz, cb1[34].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 5: sample_b r3.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: min r4.xyz, r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r3.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 7: max r3.xyz, r3.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r3.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 8: add r3.xyz, r3.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: add r4.xyz, -r4.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r4.xyz, r4.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r2.xyz, r4.xxxx, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.xxxx), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r2.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r2.xyz, r3.xxxx, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: add r2.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r2.xyz, r4.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: add r2.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r2.xyz, r3.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r2.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, r4.zzzz, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.zzzz), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 26: add r2.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mad r2.xyz, r3.zzzz, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 30: mul r1.xyz, r1.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 31: add r2.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 32: add r0.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 33: mul r0.w, r0.w, cb1[27].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 34: itof r1.w, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 35: ge r1.w, r1.w, l(0x3f800000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 36: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 37: dp3 r2.w, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 38: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 39: dp3 r3.w, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 40: rsq r3.w, r3.w
    arithmetic = rsqrt(asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 41: mul r5.xyz, r3.wwww, cb0[6].xyzx
    arithmetic = asfloat(r3.wwww) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 42: mad r6.xyz, cb1[27].xyzx, r2.wwww, -r5.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.wwww), asfloat((r5.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad r5.xyz, r1.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 44: dp3 r1.w, v4.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 45: mul r2.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 46: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 47: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 48: dp2 r0.w, r0.wwww, r2.wwww
    arithmetic = (dot((asfloat(r0.wwww)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 49: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 50: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 51: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 52: movc r6.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r6.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 53: mul r6.xyz, r0.wwww, r6.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mul r2.w, r0.w, r3.w
    arithmetic = asfloat(r0.wwww) * asfloat(r3.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 55: mad r2.xyz, r2.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 56: mad r1.xyz, r1.xyzx, r2.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r6.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 57: add r2.xyz, cb1[28].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 58: mad r2.xyz, r4.xxxx, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.xxxx), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 59: sample_b r6.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r6.xyzw = asuint(arithmetic).xyzw;
    // DXBC 60: mul r2.xyz, r2.xyzx, r6.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r6.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 61: add r6.xyz, cb1[29].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r6.xyz, r3.xxxx, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mul r2.xyz, r2.xyzx, r6.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r6.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 64: add r6.xyz, cb1[30].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r4.xyw, r4.yyyy, r6.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r6.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 66: mul r2.xyz, r2.xyzx, r4.xywx
    arithmetic = asfloat(r2.xyzx) * asfloat(r4.xywx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 67: add r4.xyw, cb1[31].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 68: mad r3.xyw, r3.yyyy, r4.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 69: mul r2.xyz, r2.xyzx, r3.xywx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xywx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 70: add r3.xyw, cb1[32].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 71: mad r3.xyw, r4.zzzz, r3.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r4.zzzz), asfloat(r3.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 72: mul r2.xyz, r2.xyzx, r3.xywx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xywx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 73: add r3.xyw, cb1[33].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 74: mad r3.xyz, r3.zzzz, r3.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r3.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r2.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 77: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 78: and r3.x, r2.w, l(0x3f800000)
    r3.x = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 79: movc r3.yzw, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xxyz
    r3.yzw = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z)))).yzw;
    // DXBC 80: mul r3.yzw, r0.wwww, r3.yyzw
    arithmetic = asfloat(r0.wwww) * asfloat(r3.yyzw);
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 81: mul r0.w, r0.w, r3.x
    arithmetic = asfloat(r0.wwww) * asfloat(r3.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 82: add r4.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 83: mad r4.xyz, r0.wwww, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 84: mad r2.xyz, r2.xyzx, r4.xyzx, r3.yzwy
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r4.xyzx), asfloat(r3.yzwy));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 85: add r3.xyz, r1.xyzx, -r2.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 86: ge r0.w, l(0x00000000), cb1[4].x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 87: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 88: add r2.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 89: mad r3.w, r1.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 90: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 91: sample_b r4.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 92: mad r2.w, -r4.x, r3.w, r2.w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r3.wwww), asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 93: mad r3.w, -r4.x, r3.w, cb1[3].w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r3.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r3.w = asuint(arithmetic).w;
    // DXBC 94: add r3.w, r3.w, l(0xbd4ccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 95: mad_sat r3.w, r3.w, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r3.wwww), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r3.w = asuint(arithmetic).w;
    // DXBC 96: div r2.w, r2.w, cb1[4].x
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r2.w = asuint(arithmetic).w;
    // DXBC 97: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 98: mad r0.w, r0.w, -r2.w, r2.w
    arithmetic = mad(asfloat(r0.wwww), asfloat((r2.wwww ^ 0x80000000u)), asfloat(r2.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 99: mad r4.xzw, r0.wwww, r3.xxyz, r2.xxyz
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xxyz), asfloat(r2.xxyz));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 100: mad r2.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 101: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 102: ge r5.w, l(0x80000000), cb1[11].x
    r5.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 103: movc r5.w, r5.w, l(0x3f800000), l(0xbf800000)
    r5.w = (LiveModelSelect(r5.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 104: ge r6.x, l(0x80000000), cb1[10].w
    r6.x = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).x;
    // DXBC 105: movc r6.x, r6.x, l(0x3f800000), l(0xbf800000)
    r6.x = (LiveModelSelect(r6.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).x;
    // DXBC 106: add r6.yzw, -v5.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v5.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r6.yzw = asuint(arithmetic).yzw;
    // DXBC 107: dp3 r7.x, r6.yzwy, r6.yzwy
    arithmetic = (dot((asfloat(r6.yzwy)).xyz, (asfloat(r6.yzwy)).xyz)).xxxx;
    r7.x = asuint(arithmetic).x;
    // DXBC 108: rsq r7.x, r7.x
    arithmetic = rsqrt(asfloat(r7.xxxx));
    r7.x = asuint(arithmetic).x;
    // DXBC 109: mul r6.yzw, r6.yyzw, r7.xxxx
    arithmetic = asfloat(r6.yyzw) * asfloat(r7.xxxx);
    r6.yzw = asuint(arithmetic).yzw;
    // DXBC 110: mov r7.x, cb0[64].x
    r7.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 111: mov r7.y, cb0[65].x
    r7.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 112: mov r7.z, cb0[66].x
    r7.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 113: mad r8.xyz, r7.xyzx, r6.xxxx, -r6.yzwy
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r6.xxxx), asfloat((r6.yzwy ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 114: mad r8.xyz, |cb1[10].wwww|, r8.xyzx, r6.yzwy
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r6.yzwy));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 115: mov r9.x, cb0[64].y
    r9.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 116: mov r9.y, cb0[65].y
    r9.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 117: mov r9.z, cb0[66].y
    r9.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 118: mad r10.xyz, r9.xyzx, r5.wwww, -r8.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r5.wwww), asfloat((r8.xyzx ^ 0x80000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 119: mad r8.xyz, |cb1[11].xxxx|, r10.xyzx, r8.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r10.xyzx), asfloat(r8.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 120: dp3 r5.w, r8.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r8.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r5.w = asuint(arithmetic).w;
    // DXBC 121: max r6.x, r5.w, l(0x00000000)
    arithmetic = max(asfloat(r5.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.x = asuint(arithmetic).x;
    // DXBC 122: log r6.x, r6.x
    arithmetic = log2(asfloat(r6.xxxx));
    r6.x = asuint(arithmetic).x;
    // DXBC 123: mul r2.w, r2.w, r6.x
    arithmetic = asfloat(r2.wwww) * asfloat(r6.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 124: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 125: min r2.w, r2.w, l(0x3f800000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 126: sample_b r8.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 127: add r8.xyz, r8.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 128: itof r6.x, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r6.x = asuint(arithmetic).x;
    // DXBC 129: mad r8.xyz, r6.xxxx, r8.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r6.xxxx), asfloat(r8.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mul r2.w, r2.w, r8.x
    arithmetic = asfloat(r2.wwww) * asfloat(r8.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 131: mul r10.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 132: mul r10.xyz, r2.wwww, r10.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 133: max r10.xyz, r10.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r10.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 134: add r4.xzw, r4.xxzw, r10.xxyz
    arithmetic = asfloat(r4.xxzw) + asfloat(r10.xxyz);
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 135: add r10.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r10.xyz, r0.wwww, r10.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 137: add r10.xyz, -r4.xzwx, r10.xyzx
    arithmetic = asfloat((r4.xzwx ^ 0x80000000u)) + asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 138: sample_b r11.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r11.xyzw = asuint(arithmetic).xyzw;
    // DXBC 139: mul r11.xyz, r11.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r11.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 140: dp3 r0.w, r11.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 141: mad r4.xzw, r0.wwww, r10.xxyz, r4.xxzw
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xxyz), asfloat(r4.xxzw));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 142: mul r0.xyz, r0.xyzx, r4.xzwx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 143: mad r0.xyz, r0.xyzx, cb1[3].zzzz, -r4.xzwx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r4.xzwx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 144: mul r2.w, r8.y, cb1[3].y
    arithmetic = asfloat(r8.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 145: mad r0.xyz, r2.wwww, r0.xyzx, r4.xzwx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r0.xyzx), asfloat(r4.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 146: add r2.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r2.w = asuint(arithmetic).w;
    // DXBC 147: add r2.w, -r5.w, r2.w
    arithmetic = asfloat((r5.wwww ^ 0x80000000u)) + asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 148: div r2.w, r2.w, cb1[8].y
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r2.w = asuint(arithmetic).w;
    // DXBC 149: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 150: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 151: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 152: mul r2.w, r2.w, cb1[9].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.w = asuint(arithmetic).w;
    // DXBC 153: mul r2.w, r8.z, r2.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 154: add r4.xzw, -cb1[2].xxyz, cb1[9].xxyz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z)));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 155: mad r4.xzw, cb1[10].yyyy, r4.xxzw, cb1[2].xxyz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r4.xxzw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z))));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 156: mul r4.xzw, r2.wwww, r4.xxzw
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxzw);
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 157: add r2.w, r1.w, cb1[10].x
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.w = asuint(arithmetic).w;
    // DXBC 158: add r1.w, r1.w, cb1[13].w
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.w = asuint(arithmetic).w;
    // DXBC 159: add r2.w, r2.w, cb1[10].z
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 160: mul r4.xzw, r2.wwww, r4.xxzw
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxzw);
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 161: mad r0.xyz, r4.xzwx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r4.xzwx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 162: ge r8.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r8.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 163: movc r8.xy, r8.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r8.xy = (LiveModelSelect(r8.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 164: mad r7.xyz, r7.xyzx, r8.xxxx, -r6.yzwy
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r8.xxxx), asfloat((r6.yzwy ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mad r7.xyz, |cb1[13].yyyy|, r7.xyzx, r6.yzwy
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r6.yzwy));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 166: dp3_sat r2.w, r6.yzwy, v4.xyzx
    arithmetic = saturate((dot((asfloat(r6.yzwy)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 167: add r2.w, -r2.w, l(0x3f800000)
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 168: log r2.w, r2.w
    arithmetic = log2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 169: mul r2.w, r2.w, cb1[44].z
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r2.w = asuint(arithmetic).w;
    // DXBC 170: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 171: mul r2.w, r2.w, cb1[44].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r2.w = asuint(arithmetic).w;
    // DXBC 172: mad r6.xyz, r9.xyzx, r8.yyyy, -r7.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r8.yyyy), asfloat((r7.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 173: mad r6.xyz, |cb1[13].zzzz|, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 174: dp3 r5.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r5.w = asuint(arithmetic).w;
    // DXBC 175: add r6.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r6.x = asuint(arithmetic).x;
    // DXBC 176: add r5.w, -r5.w, r6.x
    arithmetic = asfloat((r5.wwww ^ 0x80000000u)) + asfloat(r6.xxxx);
    r5.w = asuint(arithmetic).w;
    // DXBC 177: div r5.w, r5.w, cb1[11].z
    arithmetic = asfloat(r5.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r5.w = asuint(arithmetic).w;
    // DXBC 178: add_sat r5.w, r5.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r5.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 179: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 180: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 181: mul r5.w, r5.w, cb1[9].w
    arithmetic = asfloat(r5.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r5.w = asuint(arithmetic).w;
    // DXBC 182: mul r5.w, r8.z, r5.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 183: add r6.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 184: mad r6.xyz, cb1[13].xxxx, r6.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r6.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 185: mul r6.xyz, r5.wwww, r6.xyzx
    arithmetic = asfloat(r5.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 186: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 187: mad r0.xyz, r6.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 188: mul r4.xz, r4.xxzx, cb0[149].xxyx
    arithmetic = asfloat(r4.xxzx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x)));
    r4.xz = asuint(arithmetic).xz;
    // DXBC 189: add r1.w, r4.z, r4.x
    arithmetic = asfloat(r4.zzzz) + asfloat(r4.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 190: mad r1.w, r4.w, cb0[149].z, r1.w
    arithmetic = mad(asfloat(r4.wwww), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 191: ge r1.w, l(0x3727c5ac), r1.w
    r1.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).w;
    // DXBC 192: movc r4.xzw, r1.wwww, cb0[151].xxyz, cb0[152].xxyz
    r4.xzw = (LiveModelSelect(r1.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z)))).xzw;
    // DXBC 193: add r4.xzw, -r0.xxyz, r4.xxzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r4.xxzw);
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 194: mad r0.xyz, r0.wwww, r4.xzwx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r4.xzwx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 195: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 196: mul r4.xzw, r5.yyzx, cb1[25].zzxy
    arithmetic = asfloat(r5.yyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y)));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 197: mad r4.xzw, cb1[25].yyzx, r5.zzxy, -r4.xxzw
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x))), asfloat(r5.zzxy), asfloat((r4.xxzw ^ 0x80000000u)));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 198: dp3 r1.w, r4.xzwx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r4.xzwx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 199: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 200: movc r1.w, r1.w, l(0x3f800000), l(0xbf800000)
    r1.w = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 201: add r4.xzw, v5.yyzx, -cb1[26].yyzx
    arithmetic = asfloat(v5.yyzx) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 202: mul r6.xyz, r4.xzwx, cb1[25].zxyz
    arithmetic = asfloat(r4.xzwx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 203: mad r4.xzw, cb1[25].yyzx, r4.zzwx, -r6.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x))), asfloat(r4.zzwx), asfloat((r6.xxyz ^ 0x80000000u)));
    r4.xzw = asuint(arithmetic).xzw;
    // DXBC 204: dp3 r4.x, r4.xzwx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r4.xzwx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 205: ge r4.x, r4.x, l(0x00000000)
    r4.x = ((uint4(asfloat(r4.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 206: movc r4.x, r4.x, l(0x3f800000), l(0xbf800000)
    r4.x = (LiveModelSelect(r4.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).x;
    // DXBC 207: mad r1.w, r4.x, r1.w, l(0x3f800000)
    arithmetic = mad(asfloat(r4.xxxx), asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 208: mul r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 209: mad r3.xyz, r1.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 210: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 211: mad r1.xyz, r1.wwww, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 212: add r2.xyz, -r0.xyzx, r3.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 213: dp3 r1.w, cb1[25].xyzx, -r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r5.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 214: add r1.w, r1.w, l(0x3dcccccd)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r1.w = asuint(arithmetic).w;
    // DXBC 215: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 216: add r1.w, -r1.w, l(0x3f000000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 217: mad r1.w, -|r1.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r1.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 218: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 219: dp3 r3.x, cb1[24].yzwy, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 220: dp3 r3.y, cb1[25].xyzx, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r3.y = asuint(arithmetic).y;
    // DXBC 221: add r3.y, -|r3.y|, l(0x3f800000)
    arithmetic = asfloat(((r3.yyyy & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.y = asuint(arithmetic).y;
    // DXBC 222: add_sat r3.y, r3.y, r3.y
    arithmetic = saturate(asfloat(r3.yyyy) + asfloat(r3.yyyy));
    r3.y = asuint(arithmetic).y;
    // DXBC 223: min r3.x, r3.x, l(0x00000000)
    arithmetic = min(asfloat(r3.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 224: add r3.x, r3.x, l(0x3f800000)
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 225: mul r3.x, r3.x, r3.x
    arithmetic = asfloat(r3.xxxx) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 226: mul r1.w, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 227: add r3.x, r4.y, l(0xbf028f5c)
    arithmetic = asfloat(r4.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r3.x = asuint(arithmetic).x;
    // DXBC 228: max r3.x, r3.x, l(0x00000000)
    arithmetic = max(asfloat(r3.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 229: add r3.x, r3.x, r3.x
    arithmetic = asfloat(r3.xxxx) + asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 230: mul r3.x, r3.w, r3.x
    arithmetic = asfloat(r3.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 231: mul r1.w, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 232: add r3.xz, -cb1[23].xxyx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r3.xz = asuint(arithmetic).xz;
    // DXBC 233: ge r1.w, r1.w, r3.x
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r3.xxxx)) * 0xffffffffu)).w;
    // DXBC 234: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 235: ge r3.x, r4.y, l(0x3f028f5c)
    r3.x = ((uint4(asfloat(r4.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).x;
    // DXBC 236: and r3.x, r3.x, l(0x3f800000)
    r3.x = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 237: mul r1.w, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 238: mad r0.xyz, r1.wwww, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 239: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 240: min r1.w, r4.y, l(0x3efae148)
    arithmetic = min(asfloat(r4.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 241: ge r2.x, l(0x3efae148), r4.y
    r2.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r4.yyyy)) * 0xffffffffu)).x;
    // DXBC 242: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 243: mad r1.w, r1.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 244: mul r1.w, r3.y, r1.w
    arithmetic = asfloat(r3.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 245: ge r1.w, r1.w, r3.z
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r3.zzzz)) * 0xffffffffu)).w;
    // DXBC 246: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 247: mul r1.w, r2.x, r1.w
    arithmetic = asfloat(r2.xxxx) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 248: mul r1.w, r1.w, cb1[23].z
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.w = asuint(arithmetic).w;
    // DXBC 249: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 250: sample_b r1.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 251: mul r1.xyz, r1.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 252: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 253: mul r2.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 254: mad r0.xyz, r0.xyzx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 255: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 256: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 257: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 258: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 259: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 260: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 261: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 262: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 263: mul r1.xyz, r2.wwww, cb1[48].xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 264: mad r1.xyz, cb1[47].xyzx, cb1[46].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 265: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 266: dp3 r0.w, cb1[43].yzwy, cb1[43].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 267: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 268: mul r1.xyz, r0.wwww, cb1[43].yzwy
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 269: dp3 r0.w, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 270: add r0.w, r0.w, l(0x3f800000)
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 271: mul r0.w, r0.w, l(0x3f000000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 272: mul r1.x, cb1[50].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 273: mul r1.x, r1.x, cb1[45].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.x = asuint(arithmetic).x;
    // DXBC 274: mad r1.x, r0.w, cb1[45].y, -r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.xxxx ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 275: frc r1.x, r1.x
    arithmetic = frac(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 276: mad r0.xyz, r1.xxxx, cb1[49].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 277: mad r1.yz, cb1[50].xxxx, l(0x00000000, 0x3d4ccccd, 0x3f800000, 0x00000000), v1.xxyx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x3d4ccccdu, 0x3f800000u, 0x00000000u)), asfloat(v1.xxyx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 278: sample_b r3.xyzw, r1.yzyy, t8.xyzw, s8, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 279: mad r0.xyz, r3.xyzx, cb1[45].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 280: mul o0.xyz, r0.xyzx, cb1[43].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 281: mul r0.x, cb1[44].y, cb1[50].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 282: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 283: mad r0.x, r0.w, cb1[44].x, r0.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 284: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 285: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 286: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 287: add r0.y, r1.x, r0.x
    arithmetic = asfloat(r1.xxxx) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 288: mul r0.y, r2.w, r0.y
    arithmetic = asfloat(r2.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 289: mad o0.w, cb1[46].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 290: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 3
// Native vertex blob 19, parameter blob 0, DXBC SHA256 eca824c70969f1c8c8755f4a82959a8a94e6c289d048c998a7a57b4e5771606a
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
    // DXBC 10: mul r0.x, r0.x, cb2[46].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[50].x, cb2[45].w, l(0x3f800000)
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
    // DXBC 22: mad r1.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add r1.xyzw, r1.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.z, cb2[50].x, l(0x3dcccccd), r1.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r1.yyyy));
    r0.z = asuint(arithmetic).z;
    // DXBC 25: sincos r0.z, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.z = asuint(sineValue).z;
    // DXBC 26: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 27: ge r0.z, r0.z, l(0x3f000000)
    r0.z = ((uint4(asfloat(r0.zzzz) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 28: mul r0.w, cb2[45].w, cb2[50].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mul r0.w, r0.w, l(0x3ccccccd)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 31: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 32: ge r0.w, r0.w, l(0x3f7d70a4)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).w;
    // DXBC 33: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 34: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad r1.x, r0.x, r0.y, r1.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 37: mul r0.xyz, r1.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: div r0.xyz, r0.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 40: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 41: mul r0.w, cb2[49].y, cb2[49].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 42: mad o0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 44: mov o1.zw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).zw;
    // DXBC 45: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 46: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 47: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 48: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 49: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 50: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 51: ret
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 21, parameter blob 20, DXBC SHA256 e42c43a96b11382e4279c32fb26a7a9988f31114d8026a342d7bce34301c81f8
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
    v1.zw = asuint(input.texcoord5.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    v4.xyz = asuint(input.texcoord1.xyz);
    v5.xyz = asuint(input.texcoord2.xyz);
    v6.xyz = asuint(input.texcoord3.xyz);
    v7.xyzw = asuint(input.texcoord4.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: mul r0.x, cb1[44].y, cb1[50].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: dp3 r0.y, cb1[43].yzwy, cb1[43].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mul r0.yzw, r0.yyyy, cb1[43].yyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: dp3 r0.y, v5.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 8: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mul r0.xy, r0.xyxx, l(0x40400000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x40400000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 10: mad r0.x, r0.y, cb1[44].x, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 13: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 14: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: dp3 r0.z, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 16: rsq r0.z, r0.z
    arithmetic = rsqrt(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: mul r1.xyz, r0.zzzz, r1.xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: dp3_sat r0.z, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 19: add r0.z, -r0.z, l(0x3f800000)
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: log r0.z, r0.z
    arithmetic = log2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 21: mul r0.z, r0.z, cb1[44].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 22: exp r0.z, r0.z
    arithmetic = exp2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 23: mul r0.z, r0.z, cb1[44].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 24: mul r0.w, cb1[50].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.xy, cb1[50].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul r1.xyz, r1.xyzx, cb1[45].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.w, r0.w, cb1[45].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.y, r0.y, cb1[45].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 30: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.xyz, r0.yyyy, cb1[49].xxxx, r1.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r1.xyzx, cb1[43].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r0.y, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad o0.w, cb1[46].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 23, parameter blob 22, DXBC SHA256 7c70d3924409b6f7f22c44a911a7c06cc783ed66ac62e12ab1d7e8055bdcd272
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
    // DXBC 10: mul r0.x, r0.x, cb2[43].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[47].x, cb2[42].w, l(0x3f800000)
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
    // DXBC 40: mad r0.z, cb0[144].w, l(0x3f000000), l(0x3f400000)
    arithmetic = mad(asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 41: mul r0.zw, r0.zzzz, r2.yyyz
    arithmetic = asfloat(r0.zzzz) * asfloat(r2.yyyz);
    r0.zw = asuint(arithmetic).zw;
    // DXBC 42: mul r1.x, cb0[144].y, l(0x3b378034)
    arithmetic = asfloat(uint4(asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth))) * asfloat(uint4(0x3b378034u, 0x3b378034u, 0x3b378034u, 0x3b378034u));
    r1.x = asuint(arithmetic).x;
    // DXBC 43: mul r1.x, r1.x, v3.x
    arithmetic = asfloat(r1.xxxx) * asfloat(v3.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 44: mul r1.x, r1.x, cb2[37].x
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
    // DXBC 54: mad r0.z, cb2[47].x, l(0x3dcccccd), r1.z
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
    // DXBC 58: mul r0.w, cb2[42].w, cb2[47].x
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
    // DXBC 67: mul r0.x, r0.x, cb0[144].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov)));
    r0.x = asuint(arithmetic).x;
    // DXBC 68: mul r0.x, r0.x, cb0[144].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset)));
    r0.x = asuint(arithmetic).x;
    // DXBC 69: mad r1.w, -r0.x, l(0x3c99999a), r2.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3c99999au, 0x3c99999au, 0x3c99999au, 0x3c99999au)), asfloat(r2.zzzz));
    r1.w = asuint(arithmetic).w;
    // DXBC 70: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 71: mul r0.xyz, r1.xzwx, cb2[46].zzzz
    arithmetic = asfloat(r1.xzwx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 72: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: div r0.xyz, r0.xyzx, cb2[46].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r0.xyz, -r1.xzwx, r0.xyzx
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r0.w, cb2[46].y, cb2[46].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 76: mad o0.xyz, r0.wwww, r0.xyzx, r1.xzwx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xzwx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 78: mov o1.zw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).zw;
    // DXBC 79: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 80: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 81: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 82: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 83: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 84: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 85: ret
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 6
// Native fragment blob 25, parameter blob 24, DXBC SHA256 f263f9577721db94bbb9be6b3df2223f8fbf4c245f8f5077567d76921db8e4e8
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
    v1.zw = asuint(input.texcoord5.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    v4.xyz = asuint(input.texcoord1.xyz);
    v5.xyz = asuint(input.texcoord2.xyz);
    v6.xyz = asuint(input.texcoord3.xyz);
    v7.xyzw = asuint(input.texcoord4.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: mul r0.x, cb1[41].y, cb1[47].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: dp3 r0.y, cb1[40].yzwy, cb1[40].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mul r0.yzw, r0.yyyy, cb1[40].yyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: dp3 r0.y, v5.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 8: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mul r0.xy, r0.xyxx, l(0x40400000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x40400000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 10: mad r0.x, r0.y, cb1[41].x, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 13: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 14: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: dp3 r0.z, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 16: rsq r0.z, r0.z
    arithmetic = rsqrt(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: mul r1.xyz, r0.zzzz, r1.xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: dp3_sat r0.z, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 19: add r0.z, -r0.z, l(0x3f800000)
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: log r0.z, r0.z
    arithmetic = log2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 21: mul r0.z, r0.z, cb1[41].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 22: exp r0.z, r0.z
    arithmetic = exp2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 23: mul r0.z, r0.z, cb1[41].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 24: mul r0.w, cb1[47].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.xy, cb1[47].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul r1.xyz, r1.xyzx, cb1[42].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.w, r0.w, cb1[42].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.y, r0.y, cb1[42].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 30: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.xyz, r0.yyyy, cb1[46].xxxx, r1.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r1.xyzx, cb1[40].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r0.y, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad o0.w, cb1[43].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 7
// Native vertex blob 27, parameter blob 26, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 8
// Native fragment blob 28, parameter blob 26, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 9
// Native vertex blob 30, parameter blob 29, DXBC SHA256 4964913b716972e55fe1bc698140c8fc3447e695d4cda11edb89f1f21066e4c6
struct LiveModelAttributes
{
    float4 position0 : POSITION0;
    float3 tangent0 : TANGENT0;
    float4 color0 : COLOR0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyz = asuint(input.tangent0);
    v2.xyzw = asuint(input.color0);
    // DXBC 0: mul r0.xyz, cb0[68].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[4].xyzx, cb0[68].xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[6].xyzx, cb0[68].zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r0.xyz, cb1[7].xyzx, cb0[68].wwww, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: dp3 r0.y, r0.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: mul r1.xyz, cb0[70].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mad r1.xyz, cb1[4].xyzx, cb0[70].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mad r1.xyz, cb1[6].xyzx, cb0[70].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mad r1.xyz, cb1[7].xyzx, cb0[70].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: dp3 r0.z, r1.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 10: mov r1.x, cb0[60].x
    r1.x = (uint4(asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]))).x;
    // DXBC 11: mov r1.y, cb0[62].x
    r1.y = (uint4(asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]))).y;
    // DXBC 12: mov r1.z, cb0[63].x
    r1.z = (uint4(asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]))).z;
    // DXBC 13: mov r0.w, l(0x3f800000)
    r0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 14: dp3 r1.x, r1.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 15: mul r2.xyz, cb0[69].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r2.xyz, cb1[4].xyzx, cb0[69].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r2.xyz, cb1[6].xyzx, cb0[69].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r2.xyz, cb1[7].xyzx, cb0[69].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 19: dp3 r0.x, r2.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 20: mov r2.x, cb0[61].y
    r2.x = (uint4(asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]))).x;
    // DXBC 21: mov r2.y, cb0[62].y
    r2.y = (uint4(asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]))).y;
    // DXBC 22: mov r2.z, cb0[63].y
    r2.z = (uint4(asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]))).z;
    // DXBC 23: dp3 r1.y, r2.xyzx, r0.xzwx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r0.xzwx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 24: mad r0.x, cb0[144].w, l(0x3f000000), l(0x3f400000)
    arithmetic = mad(asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 25: mul r0.xy, r0.xxxx, r1.xyxx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 26: mul r0.z, cb0[144].y, l(0x3b378034)
    arithmetic = asfloat(uint4(asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth))) * asfloat(uint4(0x3b378034u, 0x3b378034u, 0x3b378034u, 0x3b378034u));
    r0.z = asuint(arithmetic).z;
    // DXBC 27: mul r0.z, r0.z, v2.x
    arithmetic = asfloat(r0.zzzz) * asfloat(v2.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 28: mul r0.z, r0.z, cb2[40].x
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth)));
    r0.z = asuint(arithmetic).z;
    // DXBC 29: mul r1.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r1.xyzw, cb1[0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: mad r1.xyzw, cb1[2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: add r1.xyzw, r1.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mad r1.xyzw, cb0[79].xyzw, r1.wwww, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r2.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: mad o0.xy, r0.xyxx, r0.zzzz, r1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(r0.zzzz), asfloat(r1.xyxx));
    o0.xy = asuint(arithmetic).xy;
    // DXBC 38: add r0.x, -v2.y, l(0x3f800000)
    arithmetic = asfloat((v2.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 39: mul r0.x, r0.x, cb0[144].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov)));
    r0.x = asuint(arithmetic).x;
    // DXBC 40: mul r0.x, r0.x, cb0[144].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset)));
    r0.x = asuint(arithmetic).x;
    // DXBC 41: mad o0.z, -r0.x, l(0x3c99999a), r1.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3c99999au, 0x3c99999au, 0x3c99999au, 0x3c99999au)), asfloat(r1.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 42: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 43: mul r0.xyzw, cb0[129].xyzw, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_Projector[0][1]), asuint(unity_Projector[1][1]), asuint(unity_Projector[2][1]), asuint(unity_Projector[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 44: mad r0.xyzw, cb0[128].xyzw, cb1[1].xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][0]), asuint(unity_Projector[1][0]), asuint(unity_Projector[2][0]), asuint(unity_Projector[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 45: mad r0.xyzw, cb0[130].xyzw, cb1[1].zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][2]), asuint(unity_Projector[1][2]), asuint(unity_Projector[2][2]), asuint(unity_Projector[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 46: mad r0.xyzw, cb0[131].xyzw, cb1[1].wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][3]), asuint(unity_Projector[1][3]), asuint(unity_Projector[2][3]), asuint(unity_Projector[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 47: mul r0.xyzw, r0.xyzw, v0.yyyy
    arithmetic = asfloat(r0.xyzw) * asfloat(v0.yyyy);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 48: mul r1.xyzw, cb0[129].xyzw, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_Projector[0][1]), asuint(unity_Projector[1][1]), asuint(unity_Projector[2][1]), asuint(unity_Projector[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 49: mad r1.xyzw, cb0[128].xyzw, cb1[0].xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][0]), asuint(unity_Projector[1][0]), asuint(unity_Projector[2][0]), asuint(unity_Projector[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 50: mad r1.xyzw, cb0[130].xyzw, cb1[0].zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][2]), asuint(unity_Projector[1][2]), asuint(unity_Projector[2][2]), asuint(unity_Projector[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 51: mad r1.xyzw, cb0[131].xyzw, cb1[0].wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][3]), asuint(unity_Projector[1][3]), asuint(unity_Projector[2][3]), asuint(unity_Projector[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 52: mad r0.xyzw, r1.xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 53: mul r1.xyzw, cb0[129].xyzw, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_Projector[0][1]), asuint(unity_Projector[1][1]), asuint(unity_Projector[2][1]), asuint(unity_Projector[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 54: mad r1.xyzw, cb0[128].xyzw, cb1[2].xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][0]), asuint(unity_Projector[1][0]), asuint(unity_Projector[2][0]), asuint(unity_Projector[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 55: mad r1.xyzw, cb0[130].xyzw, cb1[2].zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][2]), asuint(unity_Projector[1][2]), asuint(unity_Projector[2][2]), asuint(unity_Projector[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 56: mad r1.xyzw, cb0[131].xyzw, cb1[2].wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][3]), asuint(unity_Projector[1][3]), asuint(unity_Projector[2][3]), asuint(unity_Projector[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 57: mad r0.xyzw, r1.xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 58: mul r1.xyzw, cb0[129].xyzw, cb1[3].yyyy
    arithmetic = asfloat(uint4(asuint(unity_Projector[0][1]), asuint(unity_Projector[1][1]), asuint(unity_Projector[2][1]), asuint(unity_Projector[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 59: mad r1.xyzw, cb0[128].xyzw, cb1[3].xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][0]), asuint(unity_Projector[1][0]), asuint(unity_Projector[2][0]), asuint(unity_Projector[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 60: mad r1.xyzw, cb0[130].xyzw, cb1[3].zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][2]), asuint(unity_Projector[1][2]), asuint(unity_Projector[2][2]), asuint(unity_Projector[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: mad r1.xyzw, cb0[131].xyzw, cb1[3].wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_Projector[0][3]), asuint(unity_Projector[1][3]), asuint(unity_Projector[2][3]), asuint(unity_Projector[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 62: mad o1.xyzw, r1.xyzw, v0.wwww, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(v0.wwww), asfloat(r0.xyzw));
    o1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: mul r0.x, cb0[133].x, cb1[1].y
    arithmetic = asfloat(uint4(asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 64: mad r0.x, cb0[132].x, cb1[1].x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 65: mad r0.x, cb0[134].x, cb1[1].z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 66: mad r0.x, cb0[135].x, cb1[1].w, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 67: mul r0.x, r0.x, v0.y
    arithmetic = asfloat(r0.xxxx) * asfloat(v0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 68: mul r0.y, cb0[133].x, cb1[0].y
    arithmetic = asfloat(uint4(asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r0.y = asuint(arithmetic).y;
    // DXBC 69: mad r0.y, cb0[132].x, cb1[0].x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 70: mad r0.y, cb0[134].x, cb1[0].z, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 71: mad r0.y, cb0[135].x, cb1[0].w, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 72: mad r0.x, r0.y, v0.x, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(v0.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 73: mul r0.y, cb0[133].x, cb1[2].y
    arithmetic = asfloat(uint4(asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r0.y = asuint(arithmetic).y;
    // DXBC 74: mad r0.y, cb0[132].x, cb1[2].x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 75: mad r0.y, cb0[134].x, cb1[2].z, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 76: mad r0.y, cb0[135].x, cb1[2].w, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 77: mad r0.x, r0.y, v0.z, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(v0.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 78: mul r0.y, cb0[133].x, cb1[3].y
    arithmetic = asfloat(uint4(asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]), asuint(unity_ProjectorClip[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[1][3])));
    r0.y = asuint(arithmetic).y;
    // DXBC 79: mad r0.y, cb0[132].x, cb1[3].x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]), asuint(unity_ProjectorClip[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 80: mad r0.y, cb0[134].x, cb1[3].z, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]), asuint(unity_ProjectorClip[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[2][3]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 81: mad r0.y, cb0[135].x, cb1[3].w, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]), asuint(unity_ProjectorClip[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]), asuint(unity_ObjectToWorld[3][3]))), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 82: mad o2.x, r0.y, v0.w, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(v0.wwww), asfloat(r0.xxxx));
    o2.x = asuint(arithmetic).x;
    // DXBC 83: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xyzw = asfloat(o1).xyzw;
    result.texcoord1.x = asfloat(o2).x;
    result.texcoord2.xy = asfloat(o2).yz;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 10
// Native fragment blob 32, parameter blob 31, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v2.x = asuint(input.texcoord1.x);
    v2.yz = asuint(input.texcoord2.xy);
    // DXBC 0: div r0.xy, v1.xyxx, v1.wwww
    arithmetic = asfloat(v1.xyxx) / asfloat(v1.wwww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _ProjectorTex.SampleBias(sampler_ProjectorTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.x, r0.x, cb0[155].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_ProjectorColor.w), asuint(_ProjectorColor.w), asuint(_ProjectorColor.w), asuint(_ProjectorColor.w)));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: ge r0.y, v2.x, l(0x00000000)
    r0.y = ((uint4(asfloat(v2.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
    // DXBC 4: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 5: mul r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 6: ge r0.y, l(0x3f800000), v2.x
    r0.y = ((uint4(asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) >= asfloat(v2.xxxx)) * 0xffffffffu)).y;
    // DXBC 7: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 8: mul o0.w, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    o0.w = asuint(arithmetic).w;
    // DXBC 9: mov o0.xyz, cb0[155].xyzx
    o0.xyz = (uint4(asuint(_ProjectorColor.x), asuint(_ProjectorColor.y), asuint(_ProjectorColor.z), asuint(_ProjectorColor.x))).xyz;
    // DXBC 10: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 11
// Native fragment blob 33, parameter blob 31, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v2.x = asuint(input.texcoord1.x);
    v2.yz = asuint(input.texcoord2.xy);
    // DXBC 0: div r0.xy, v1.xyxx, v1.wwww
    arithmetic = asfloat(v1.xyxx) / asfloat(v1.wwww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _ProjectorTex.SampleBias(sampler_ProjectorTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.x, r0.x, cb0[155].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_ProjectorColor.w), asuint(_ProjectorColor.w), asuint(_ProjectorColor.w), asuint(_ProjectorColor.w)));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: ge r0.y, v2.x, l(0x00000000)
    r0.y = ((uint4(asfloat(v2.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
    // DXBC 4: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 5: mul r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 6: ge r0.y, l(0x3f800000), v2.x
    r0.y = ((uint4(asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) >= asfloat(v2.xxxx)) * 0xffffffffu)).y;
    // DXBC 7: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 8: mul r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 9: mul r0.yzw, cb0[155].xxyz, cb0[155].xxyz
    arithmetic = asfloat(uint4(asuint(_ProjectorColor.x), asuint(_ProjectorColor.x), asuint(_ProjectorColor.y), asuint(_ProjectorColor.z))) * asfloat(uint4(asuint(_ProjectorColor.x), asuint(_ProjectorColor.x), asuint(_ProjectorColor.y), asuint(_ProjectorColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 10: mul o0.xyz, r0.yzwy, r0.xxxx
    arithmetic = asfloat(r0.yzwy) * asfloat(r0.xxxx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 12: ret
    return asfloat(o0);
}
#endif
