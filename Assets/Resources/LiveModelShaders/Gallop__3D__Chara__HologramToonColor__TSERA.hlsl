// Native source: Gallop/3D/Chara/HologramToonColor/TSERA
// Asset path: assets/_gallop/resources/shader/3d/character/characterhologramtooncolortsera.shader
// Native pathID: -8880159355432307820
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 752, 784
float _AppTime;
// Native byte offsets: 240
float4 _CharaColor;
// Native byte offsets: 640, 672
float _ColorFlickerSpeed;
// Native byte offsets: 224
float _Cutoff;
// Native byte offsets: 644, 676
float3 _Direction;
// Native byte offsets: 304
float4 _EmissiveColor;
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
// Native byte offsets: 688, 720
float _GlitchIntensity;
// Native byte offsets: 684, 716
float _GlitchSpeed;
// Native byte offsets: 680, 712
float _GlowSpeed;
// Native byte offsets: 676, 708
float _GlowTiling;
// Native byte offsets: 672, 704
float _Grain;
// Native byte offsets: 384
float4 _HightLightColor;
// Native byte offsets: 368
float4 _HightLightParam;
// Native byte offsets: 700, 732
float _HologramAlpha;
// Native byte offsets: 704
float4 _HologramBaseColor;
// Native byte offsets: 696
float _HologramEmission;
// Native byte offsets: 736, 768
float _HologramGlowIntensity;
// Native byte offsets: 720
float4 _HologramRimColor;
// Native byte offsets: 740, 772
float _HologramVoxelEnable;
// Native byte offsets: 748, 780
float _HologramVoxelIntensity;
// Native byte offsets: 744, 776
float _HologramVoxelSmoothness;
// Native byte offsets: 272
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 340
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 592, 624
float _OutlineWidth;
// Native byte offsets: 144
float4 _RimColor;
// Native byte offsets: 192
float4 _RimColor2;
// Native byte offsets: 132
float _RimFeather;
// Native byte offsets: 184
float _RimFeather2;
// Native byte offsets: 668, 700
float _RimHoloIntensity;
// Native byte offsets: 664, 696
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
// Native byte offsets: 660, 692
float _ScanSpeed;
// Native byte offsets: 656, 688
float _ScanTiling;
// Native byte offsets: 256
float _Silhouette;
// Native byte offsets: 32
float4 _SpecularColor;
// Native byte offsets: 48
float _SpecularPower;
// Native byte offsets: 96
float4 _ToonBrightColor;
// Native byte offsets: 80
float4 _ToonColor;
// Native byte offsets: 112
float4 _ToonDarkColor;
// Native byte offsets: 64
float _ToonFeather;
// Native byte offsets: 60
float _ToonStep;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 336
int _UseOriginalDirectionalLight;
// Native byte offsets: 352
float _VertexColorToonPower;
// Native byte offsets: 320
float4 _ZekkenFontColor;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float _GlobalCameraFov;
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
Texture2D<float4> _EmissiveTex;
Texture2D<float4> _EnvMap;
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ProjectorTex;
Texture2D<float4> _TripleMaskMap;
Texture2D<float4> _ZekkenNameTex;
Texture2D<float4> _ZekkenNumberTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_TripleMaskMap;
SamplerState sampler_ZekkenNameTex;
SamplerState sampler_ZekkenNumberTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 cae36459768b643001d7f5a127f14b911f2aebe05b406b47b7def76f57d84f4a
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
    uint4 o8 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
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
    // DXBC 5: mul r0.yzw, cb0[65].xxyz, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 6: mad r0.yzw, cb0[64].xxyz, cb1[0].xxxx, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: mad r0.yzw, cb0[66].xxyz, cb1[0].zzzz, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 8: mad r0.yzw, cb0[67].xxyz, cb1[0].wwww, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 9: div r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mul r0.x, r0.x, cb2[43].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mul r1.x, cb2[42].w, cb2[47].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r1.x = asuint(arithmetic).x;
    // DXBC 12: mul r1.x, r1.x, l(0x3ccccccd)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 13: sincos r1.x, null, r1.x
    sincos(asfloat(r1.xxxx), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    // DXBC 14: ge r1.y, r1.x, l(0x3f7d70a4)
    r1.y = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).y;
    // DXBC 15: mad r1.z, cb2[47].x, cb2[42].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 16: dp2 r1.z, r1.zzzz, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r1.zzzz)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 17: sincos r1.z, null, r1.z
    sincos(asfloat(r1.zzzz), sineValue, cosineValue);
    r1.z = asuint(sineValue).z;
    // DXBC 18: mul r1.z, r1.z, l(0x4925bf99)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r1.z = asuint(arithmetic).z;
    // DXBC 19: frc r1.z, r1.z
    arithmetic = frac(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 20: mul r2.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r2.xyz, cb1[0].xyzx, v0.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r2.xyz, cb1[2].xyzx, v0.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r3.xyz, r2.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, cb1[3].xyzx, v0.wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(v0.wwww), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r4.xyzw, r3.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r3.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r4.xyzw, cb0[76].xyzw, r3.xxxx, r4.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r3.xxxx), asfloat(r4.xyzw));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r4.xyzw, cb0[78].xyzw, r3.zzzz, r4.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r3.zzzz), asfloat(r4.xyzw));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: add r4.xyzw, r4.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r4.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad r1.w, cb2[47].x, l(0x3dcccccd), r4.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r4.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 30: sincos r1.w, null, r1.w
    sincos(asfloat(r1.wwww), sineValue, cosineValue);
    r1.w = asuint(sineValue).w;
    // DXBC 31: mul r1.z, r1.w, r1.z
    arithmetic = asfloat(r1.wwww) * asfloat(r1.zzzz);
    r1.z = asuint(arithmetic).z;
    // DXBC 32: ge r1.w, r1.w, l(0x3f000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 33: and r1.yw, r1.yyyw, l(0x00000000, 0x3f800000, 0x00000000, 0x3f800000)
    r1.yw = ((r1.yyyw & uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x3f800000u))).yw;
    // DXBC 34: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 35: mad r1.x, r1.w, r1.y, r1.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mad r4.x, r0.x, r1.x, r4.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xxxx), asfloat(r4.xxxx));
    r4.x = asuint(arithmetic).x;
    // DXBC 37: mov o0.w, r4.w
    o0.w = (r4.wwww).w;
    // DXBC 38: mul r1.xyz, r4.xyzx, cb2[46].zzzz
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 39: round_ne r1.xyz, r1.xyzx
    arithmetic = round(asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 40: div r1.xyz, r1.xyzx, cb2[46].zzzz
    arithmetic = asfloat(r1.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 41: add r1.xyz, -r4.xyzx, r1.xyzx
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 42: mul r0.x, cb2[46].y, cb2[46].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 43: mad o0.xyz, r0.xxxx, r1.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(r4.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mul r0.x, r2.y, cb0[65].z
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 45: mad r0.x, cb0[64].z, r2.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r2.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: mad r0.x, cb0[66].z, r2.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r2.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 47: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 49: div_sat r0.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    r0.x = asuint(arithmetic).x;
    // DXBC 50: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 51: div_sat r1.x, r3.y, cb0[142].y
    arithmetic = saturate(asfloat(r3.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight))));
    r1.x = asuint(arithmetic).x;
    // DXBC 52: add r1.x, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 53: mad r0.x, r0.x, r1.x, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xxxx), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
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
    // DXBC 60: ge r1.x, l(0x3727c5ac), r0.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 61: and r1.x, r1.x, l(0x3f800000)
    r1.x = ((r1.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 62: add r1.y, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 63: mad r0.x, r1.x, r1.y, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 64: div r1.xyz, v2.xyzx, r0.xxxx
    arithmetic = asfloat(v2.xyzx) / asfloat(r0.xxxx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 65: add r2.xyz, -r1.xyzx, v2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 66: ge r0.x, l(0x3f000000), cb2[16].z
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).x;
    // DXBC 67: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 68: mad r1.xyz, r0.xxxx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r2.xyz, r1.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mad r2.xyz, cb1[0].xyzx, r1.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r1.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad o4.xyz, cb1[2].xyzx, r1.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.zzzz), asfloat(r2.xyzx));
    o4.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mov o5.xyz, r3.xyzx
    o5.xyz = (r3.xyzx).xyz;
    // DXBC 73: add r0.x, r3.y, -cb2[23].x
    arithmetic = asfloat(r3.yyyy) + asfloat((uint4(asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 74: div_sat r0.x, r0.x, cb2[23].y
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y))));
    r0.x = asuint(arithmetic).x;
    // DXBC 75: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 76: mul r2.xyz, cb0[65].xyzx, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r2.xyz, cb0[64].xyzx, cb1[1].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mad r2.xyz, cb0[66].xyzx, cb1[1].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r2.xyz, cb0[67].xyzx, cb1[1].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul r2.xyz, r1.yyyy, r2.xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mad r0.yzw, r0.yyzw, r1.xxxx, r2.xxyz
    arithmetic = mad(asfloat(r0.yyzw), asfloat(r1.xxxx), asfloat(r2.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 82: mul r1.xyw, cb0[65].xyxz, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[2][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 83: mad r1.xyw, cb0[64].xyxz, cb1[2].xxxx, r1.xyxw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyxw));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 84: mad r1.xyw, cb0[66].xyxz, cb1[2].zzzz, r1.xyxw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[2][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyxw));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 85: mad r1.xyw, cb0[67].xyxz, cb1[2].wwww, r1.xyxw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[2][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyxw));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 86: mad o6.xyz, r1.xywx, r1.zzzz, r0.yzwy
    arithmetic = mad(asfloat(r1.xywx), asfloat(r1.zzzz), asfloat(r0.yzwy));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mad r0.y, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 88: exp o7.x, r0.y
    arithmetic = exp2(asfloat(r0.yyyy));
    o7.x = asuint(arithmetic).x;
    // DXBC 89: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 90: add r0.y, -r0.x, l(0x40000000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 91: mad r0.z, -r0.x, l(0x40000000), l(0x40400000)
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 92: mul r0.yw, r0.yyyx, r0.xxxx
    arithmetic = asfloat(r0.yyyx) * asfloat(r0.xxxx);
    r0.yw = asuint(arithmetic).yw;
    // DXBC 93: mad r0.z, r0.w, r0.z, -r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.zzzz), asfloat((r0.yyyy ^ 0x80000000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 94: ge r1.xyz, cb2[23].zzzz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000)
    r1.xyz = ((uint4(asfloat(uint4(asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z))) >= asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u))) * 0xffffffffu)).xyz;
    // DXBC 95: and r1.xyz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r1.xyz = ((r1.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 96: mad r0.y, r1.x, r0.z, r0.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 97: mad r0.y, -r0.x, r0.x, r0.y
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 98: mad r0.y, r1.y, r0.y, r0.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat(r0.wwww));
    r0.y = asuint(arithmetic).y;
    // DXBC 99: add r0.y, -r0.x, r0.y
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 100: mad r0.x, r1.z, r0.y, r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 101: mul o8.xyz, r0.xxxx, cb2[24].xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_HightLightColor.x), asuint(_HightLightColor.y), asuint(_HightLightColor.z), asuint(_HightLightColor.x)));
    o8.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mov o8.w, r0.x
    o8.w = (r0.xxxx).w;
    // DXBC 103: ret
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
    result.texcoord10.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 6, parameter blob 5, DXBC SHA256 2596ab47c5a09d7c1d595bce8a07416e3a6d10209fb01731a8c3e1867a1fe02a
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
    uint4 r5 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    uint4 v5 = 0u;
    uint4 v6 = 0u;
    uint4 v7 = 0u;
    uint4 v8 = 0u;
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: mad r0.xyzw, v1.xyxy, l(0x40586f81, 0x40856390, 0x406d4cfc, 0x4084c7b4), l(0xbfdeb0c9, 0xc0316bad, 0xbff9611b, 0xbf4afe84)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(0x40586f81u, 0x40856390u, 0x406d4cfcu, 0x4084c7b4u)), asfloat(uint4(0xbfdeb0c9u, 0xc0316badu, 0xbff9611bu, 0xbf4afe84u)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample r1.xyzw, r0.zwzz, t0.xyzw, s5
    arithmetic = _ZekkenNumberTex.Sample(sampler_ZekkenNumberTex, (asfloat(r0.zwzz)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: sample r0.xyzw, r0.xyxx, t0.xyzw, s5
    arithmetic = _ZekkenNumberTex.Sample(sampler_ZekkenNumberTex, (asfloat(r0.xyxx)).xy).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r0.xyzw, r0.xyzw, cb1[20].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r1.xyzw, cb1[20].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r2.x, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r2.x = asuint(arithmetic).x;
    // DXBC 6: mul r2.x, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 7: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 8: mul r2.y, r0.w, r0.w
    arithmetic = asfloat(r0.wwww) * asfloat(r0.wwww);
    r2.y = asuint(arithmetic).y;
    // DXBC 9: mul r2.y, r0.w, r2.y
    arithmetic = asfloat(r0.wwww) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 10: mad r0.w, r2.y, r0.w, r1.w
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r0.wwww), asfloat(r1.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 11: min r0.w, r0.w, l(0x3f800000)
    arithmetic = min(asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 12: sample_b r3.xyzw, v1.xyxx, t2.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r3.xyz, r0.wwww, -r3.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat((r3.xyzx ^ 0x80000000u)), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mad r0.xyz, r2.yyyy, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r0.xyz, r2.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r1.xyzw, v1.xyxy, l(0x400b7e8d, 0x417f974f, 0x400c1ae6, 0x416cafb8), l(0xbf68d80c, 0xc10905b9, 0xbf6c0c8d, 0xbf800000)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(0x400b7e8du, 0x417f974fu, 0x400c1ae6u, 0x416cafb8u)), asfloat(uint4(0xbf68d80cu, 0xc10905b9u, 0xbf6c0c8du, 0xbf800000u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: sample r2.xyzw, r1.zwzz, t1.xyzw, s6
    arithmetic = _ZekkenNameTex.Sample(sampler_ZekkenNameTex, (asfloat(r1.zwzz)).xy).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: sample r1.xyzw, r1.xyxx, t1.xyzw, s6
    arithmetic = _ZekkenNameTex.Sample(sampler_ZekkenNameTex, (asfloat(r1.xyxx)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mul r1.xyzw, r1.xyzw, cb1[20].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r2.xyzw, r2.xyzw, cb1[20].xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mul r0.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 22: mul r0.w, r2.w, r0.w
    arithmetic = asfloat(r2.wwww) * asfloat(r0.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 23: mul r2.w, r2.w, r0.w
    arithmetic = asfloat(r2.wwww) * asfloat(r0.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 24: mul r3.x, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r3.x = asuint(arithmetic).x;
    // DXBC 25: mul r3.x, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 26: mad r1.w, r3.x, r1.w, r2.w
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.wwww), asfloat(r2.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 27: min r1.w, r1.w, l(0x3f800000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 28: mad r0.xyz, r1.wwww, -r0.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.xyzx ^ 0x80000000u)), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mad r0.xyz, r3.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: mad r0.xyz, r0.wwww, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mul r0.xyz, r0.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul r1.xyz, r0.xyzx, cb1[5].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ToonColor.x), asuint(_ToonColor.y), asuint(_ToonColor.z), asuint(_ToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mul r1.xyz, r1.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 35: itof r0.w, cb1[21].x
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r0.w = asuint(arithmetic).w;
    // DXBC 36: ge r0.w, r0.w, l(0x3f800000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 37: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 38: dp3 r1.w, cb1[21].yzwy, cb1[21].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 39: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 40: dp3 r2.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 41: rsq r2.x, r2.x
    arithmetic = rsqrt(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 42: mul r2.xyz, r2.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad r3.xyz, cb1[21].yzwy, r1.wwww, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mad r2.xyz, r0.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 45: dp3 r0.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 46: mul r1.w, r0.w, l(0x3f000000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 47: min r1.w, r1.w, l(0x00000000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 48: add r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 49: add r2.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 50: mul r2.x, r2.x, cb1[22].x
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r2.x = asuint(arithmetic).x;
    // DXBC 51: dp2 r1.w, r2.xxxx, r1.wwww
    arithmetic = (dot((asfloat(r2.xxxx)).xy, (asfloat(r1.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 52: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 53: ge r2.x, l(0x3f000000), cb1[7].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 54: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 55: movc r2.xzw, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xxyz
    r2.xzw = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z)))).xzw;
    // DXBC 56: mul r2.xyzw, r1.wwww, r2.xyzw
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzw);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 57: add r3.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 58: mad r3.xyz, r2.yyyy, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 59: mad r1.xyz, r1.xyzx, r3.xyzx, r2.xzwx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r3.xyzx), asfloat(r2.xzwx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 60: ge r2.x, l(0x3f000000), cb1[6].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 61: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 62: movc r2.xzw, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xxyz
    r2.xzw = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z)))).xzw;
    // DXBC 63: mul r2.xzw, r1.wwww, r2.xxzw
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxzw);
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 64: mul r1.w, r1.w, r2.y
    arithmetic = asfloat(r1.wwww) * asfloat(r2.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 65: add r3.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mad r3.xyz, r1.wwww, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 67: mad r0.xyz, r0.xyzx, r3.xyzx, r2.xzwx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r3.xyzx), asfloat(r2.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 68: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mad r1.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 70: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 71: add r2.x, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 72: sample_b r3.xyzw, v1.xyxx, t3.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 73: mad r1.w, -r3.x, r1.w, r2.x
    arithmetic = mad(asfloat((r3.xxxx ^ 0x80000000u)), asfloat(r1.wwww), asfloat(r2.xxxx));
    r1.w = asuint(arithmetic).w;
    // DXBC 74: div r1.w, r1.w, cb1[4].x
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.w = asuint(arithmetic).w;
    // DXBC 75: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 76: ge r2.x, l(0x00000000), cb1[4].x
    r2.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).x;
    // DXBC 77: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 78: mad r1.w, r2.x, -r1.w, r1.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat((r1.wwww ^ 0x80000000u)), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 79: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r1.x, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 81: ge r1.y, l(0x80000000), cb1[11].x
    r1.y = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).y;
    // DXBC 82: ge r1.z, l(0x80000000), cb1[10].w
    r1.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).z;
    // DXBC 83: movc r1.yz, r1.yyzy, l(0x00000000,0x3f800000,0x3f800000,0x00000000), l(0x00000000,0xbf800000,0xbf800000,0x00000000)
    r1.yz = (LiveModelSelect(r1.yyzy, uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u), uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u))).yz;
    // DXBC 84: add r2.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 85: dp3 r1.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 86: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 87: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 88: mov r4.x, cb0[64].x
    r4.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 89: mov r4.y, cb0[65].x
    r4.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 90: mov r4.z, cb0[66].x
    r4.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 91: mad r3.xzw, r4.xxyz, r1.zzzz, -r2.xxyz
    arithmetic = mad(asfloat(r4.xxyz), asfloat(r1.zzzz), asfloat((r2.xxyz ^ 0x80000000u)));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 92: mad r3.xzw, |cb1[10].wwww|, r3.xxzw, r2.xxyz
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r3.xxzw), asfloat(r2.xxyz));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 93: mov r5.x, cb0[64].y
    r5.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 94: mov r5.y, cb0[65].y
    r5.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 95: mov r5.z, cb0[66].y
    r5.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 96: mad r1.yzw, r5.xxyz, r1.yyyy, -r3.xxzw
    arithmetic = mad(asfloat(r5.xxyz), asfloat(r1.yyyy), asfloat((r3.xxzw ^ 0x80000000u)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 97: mad r1.yzw, |cb1[11].xxxx|, r1.yyzw, r3.xxzw
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r1.yyzw), asfloat(r3.xxzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 98: dp3 r1.y, r1.yzwy, v4.xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 99: max r1.xz, r1.xxyx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r1.xxyx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 100: log r1.z, r1.z
    arithmetic = log2(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 101: mul r1.x, r1.z, r1.x
    arithmetic = asfloat(r1.zzzz) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 102: exp r1.x, r1.x
    arithmetic = exp2(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 103: min r1.x, r1.x, l(0x3f800000)
    arithmetic = min(asfloat(r1.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 104: mul r1.x, r1.x, r3.y
    arithmetic = asfloat(r1.xxxx) * asfloat(r3.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 105: mul r3.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 106: mul r1.xzw, r1.xxxx, r3.xxyz
    arithmetic = asfloat(r1.xxxx) * asfloat(r3.xxyz);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 107: max r1.xzw, r1.xxzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r1.xxzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 108: add r0.xyz, r0.xyzx, r1.xzwx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 109: add r1.xz, v6.xxyx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat(v6.xxyx) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 110: mul r1.xz, r1.xxzx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r1.xxzx) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 111: sample_b r3.xyzw, r1.xzxx, t5.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r1.xzxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 112: mul r1.xzw, r0.xxyz, r3.xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(r3.xxyz);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 113: mad r1.xzw, r1.xxzw, cb1[3].zzzz, -r0.xxyz
    arithmetic = mad(asfloat(r1.xxzw), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r0.xxyz ^ 0x80000000u)));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 114: sample_b r3.xyzw, v1.xyxx, t4.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 115: add r3.xy, r3.yzyy, l(0x80000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.yzyy) + asfloat(uint4(0x80000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 116: itof r2.w, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r2.w = asuint(arithmetic).w;
    // DXBC 117: mad r3.xy, r2.wwww, r3.xyxx, l(0x00000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r3.xyxx), asfloat(uint4(0x00000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 118: mul r2.w, r3.x, cb1[3].y
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 119: mad r0.xyz, r2.wwww, r1.xzwx, r0.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r1.xzwx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 120: add r1.x, r0.w, cb1[10].x
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.x = asuint(arithmetic).x;
    // DXBC 121: add r0.w, r0.w, cb1[13].w
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r0.w = asuint(arithmetic).w;
    // DXBC 122: add r1.x, r1.x, cb1[10].z
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 123: add r1.z, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r1.z = asuint(arithmetic).z;
    // DXBC 124: add r1.y, -r1.y, r1.z
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(r1.zzzz);
    r1.y = asuint(arithmetic).y;
    // DXBC 125: div r1.y, r1.y, cb1[8].y
    arithmetic = asfloat(r1.yyyy) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r1.y = asuint(arithmetic).y;
    // DXBC 126: add_sat r1.y, r1.y, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 127: mul r1.y, r1.y, r1.y
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 128: mul r1.y, r1.y, r1.y
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 129: mul r1.y, r1.y, cb1[9].w
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.y = asuint(arithmetic).y;
    // DXBC 130: mul r1.y, r3.y, r1.y
    arithmetic = asfloat(r3.yyyy) * asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 131: add r3.xzw, -cb1[2].xxyz, cb1[9].xxyz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z)));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 132: mad r3.xzw, cb1[10].yyyy, r3.xxzw, cb1[2].xxyz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r3.xxzw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z))));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 133: mul r1.yzw, r1.yyyy, r3.xxzw
    arithmetic = asfloat(r1.yyyy) * asfloat(r3.xxzw);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 134: mul r1.xyz, r1.xxxx, r1.yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.yzwy);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 136: ge r1.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r1.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 137: movc r1.xy, r1.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r1.xy = (LiveModelSelect(r1.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 138: mad r1.xzw, r4.xxyz, r1.xxxx, -r2.xxyz
    arithmetic = mad(asfloat(r4.xxyz), asfloat(r1.xxxx), asfloat((r2.xxyz ^ 0x80000000u)));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 139: mad r1.xzw, |cb1[13].yyyy|, r1.xxzw, r2.xxyz
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r1.xxzw), asfloat(r2.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 140: dp3_sat r2.x, r2.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r2.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 141: add r2.x, -r2.x, l(0x3f800000)
    arithmetic = asfloat((r2.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 142: log r2.x, r2.x
    arithmetic = log2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 143: mul r2.x, r2.x, cb1[41].z
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r2.x = asuint(arithmetic).x;
    // DXBC 144: exp r2.x, r2.x
    arithmetic = exp2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 145: mul r2.x, r2.x, cb1[41].w
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r2.x = asuint(arithmetic).x;
    // DXBC 146: mad r2.yzw, r5.xxyz, r1.yyyy, -r1.xxzw
    arithmetic = mad(asfloat(r5.xxyz), asfloat(r1.yyyy), asfloat((r1.xxzw ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 147: mad r1.xyz, |cb1[13].zzzz|, r2.yzwy, r1.xzwx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r2.yzwy), asfloat(r1.xzwx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 148: dp3 r1.x, r1.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 149: add r1.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r1.y = asuint(arithmetic).y;
    // DXBC 150: add r1.x, -r1.x, r1.y
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 151: div r1.x, r1.x, cb1[11].z
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 152: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 153: mul r1.x, r1.x, r1.x
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 154: mul r1.x, r1.x, r1.x
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 155: mul r1.x, r1.x, cb1[9].w
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.x = asuint(arithmetic).x;
    // DXBC 156: mul r1.x, r3.y, r1.x
    arithmetic = asfloat(r3.yyyy) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 157: add r1.yzw, -cb1[2].xxyz, cb1[12].xxyz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 158: mad r1.yzw, cb1[13].xxxx, r1.yyzw, cb1[2].xxyz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r1.yyzw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z))));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 159: mul r1.xyz, r1.xxxx, r1.yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.yzwy);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 160: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 161: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 162: sample_b r1.xyzw, v1.xyxx, t6.xyzw, s4, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 163: mul r1.xyz, r1.xyzx, cb1[19].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 164: mul r2.yzw, cb1[15].xxyz, cb1[17].xxyz
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 165: mad r0.xyz, r0.xyzx, r2.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.yzwy), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 166: add r1.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 167: mad r1.xyz, v8.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 168: mad r2.yzw, r0.xxyz, v8.xxyz, r0.xxyz
    arithmetic = mad(asfloat(r0.xxyz), asfloat(v8.xxyz), asfloat(r0.xxyz));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 169: add r0.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 170: add r1.xyz, r1.xyzx, -r2.yzwy
    arithmetic = asfloat(r1.xyzx) + asfloat((r2.yzwy ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 171: ge r3.xy, cb1[23].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 172: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 173: mad r1.xyz, r3.xxxx, r1.xyzx, r2.yzwy
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(r2.yzwy));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 174: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 175: mad r0.xyz, r3.yyyy, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 176: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 177: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 178: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 179: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 180: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 181: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 182: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 183: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 184: mul r1.xyz, r2.xxxx, cb1[45].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 185: mad r1.xyz, cb1[44].xyzx, cb1[43].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 186: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 187: dp3 r0.w, cb1[40].yzwy, cb1[40].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 188: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 189: mul r1.xyz, r0.wwww, cb1[40].yzwy
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 190: dp3 r0.w, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 191: add r0.w, r0.w, l(0x3f800000)
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 192: mul r0.w, r0.w, l(0x3f000000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 193: mul r1.x, cb1[47].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 194: mul r1.x, r1.x, cb1[42].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.x = asuint(arithmetic).x;
    // DXBC 195: mad r1.x, r0.w, cb1[42].y, -r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.xxxx ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 196: frc r1.x, r1.x
    arithmetic = frac(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 197: mad r0.xyz, r1.xxxx, cb1[46].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 198: mad r1.yz, cb1[47].xxxx, l(0x00000000, 0x3d4ccccd, 0x3f800000, 0x00000000), v1.xxyx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x3d4ccccdu, 0x3f800000u, 0x00000000u)), asfloat(v1.xxyx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 199: sample_b r3.xyzw, r1.yzyy, t7.xyzw, s7, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 200: mad r0.xyz, r3.xyzx, cb1[42].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 201: mul o0.xyz, r0.xyzx, cb1[40].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 202: mul r0.x, cb1[41].y, cb1[47].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 203: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 204: mad r0.x, r0.w, cb1[41].x, r0.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 205: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 206: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 207: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 208: add r0.y, r1.x, r0.x
    arithmetic = asfloat(r1.xxxx) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 209: mul r0.y, r2.x, r0.y
    arithmetic = asfloat(r2.xxxx) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 210: mad o0.w, cb1[43].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 211: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 13, parameter blob 12, DXBC SHA256 d29df009e27b04e1b7824b7ebb3f6d0dc7203ca5c87ca1424e144fa04ee090f3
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
    uint4 o8 = 0u;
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
    // DXBC 10: mul r0.x, r0.x, cb2[45].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[49].x, cb2[44].w, l(0x3f800000)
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
    // DXBC 44: mul r1.x, r1.x, cb2[39].x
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
    // DXBC 54: mad r0.z, cb2[49].x, l(0x3dcccccd), r1.z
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
    // DXBC 58: mul r0.w, cb2[44].w, cb2[49].x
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
    // DXBC 71: mul r0.xyz, r1.xzwx, cb2[48].zzzz
    arithmetic = asfloat(r1.xzwx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 72: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: div r0.xyz, r0.xyzx, cb2[48].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r0.xyz, -r1.xzwx, r0.xyzx
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r0.w, cb2[48].y, cb2[48].w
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
    // DXBC 85: mov o8.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o8.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 86: ret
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
    result.texcoord10.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 15, parameter blob 14, DXBC SHA256 f5beeb2206f0d4eace5b6789c0460621d71175b8eb8a70961ded7042db68d349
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
    uint4 v8 = 0u;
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: mul r0.x, cb1[43].y, cb1[49].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: dp3 r0.y, cb1[42].yzwy, cb1[42].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mul r0.yzw, r0.yyyy, cb1[42].yyzw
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
    // DXBC 10: mad r0.x, r0.y, cb1[43].x, r0.x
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
    // DXBC 21: mul r0.z, r0.z, cb1[43].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 22: exp r0.z, r0.z
    arithmetic = exp2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 23: mul r0.z, r0.z, cb1[43].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 24: mul r0.w, cb1[49].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.xy, cb1[49].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul r1.xyz, r1.xyzx, cb1[44].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.w, r0.w, cb1[44].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.y, r0.y, cb1[44].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 30: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.xyz, r0.yyyy, cb1[48].xxxx, r1.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r1.xyzx, cb1[42].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r0.y, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad o0.w, cb1[45].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 4
// Native vertex blob 17, parameter blob 16, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 5
// Native fragment blob 18, parameter blob 16, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 6
// Native vertex blob 20, parameter blob 19, DXBC SHA256 2c279c39d90d727186cd6f15cb96d63aca636c44ccc3e406769e4f9ac1aed837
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
    // DXBC 28: mul r0.z, r0.z, cb2[37].x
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 22, parameter blob 21, DXBC SHA256 ff05cc4ce9ebd66d2a3320694c3c07a4d328115d14dc2d4a2b32b0e79521c821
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
    // DXBC 2: mul r0.x, r0.x, cb0[151].w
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
    // DXBC 9: mov o0.xyz, cb0[151].xyzx
    o0.xyz = (uint4(asuint(_ProjectorColor.x), asuint(_ProjectorColor.y), asuint(_ProjectorColor.z), asuint(_ProjectorColor.x))).xyz;
    // DXBC 10: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 8
// Native fragment blob 23, parameter blob 21, DXBC SHA256 3aa59236256fafc19250d06d1a01be7b0826ece6ee0655a3fad06fde4b7b0bab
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
    // DXBC 2: mul r0.x, r0.x, cb0[151].w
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
    // DXBC 9: mul r0.yzw, cb0[151].xxyz, cb0[151].xxyz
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
