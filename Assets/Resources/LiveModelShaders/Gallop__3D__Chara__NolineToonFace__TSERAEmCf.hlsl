// Native source: Gallop/3D/Chara/NolineToonFace/TSERAEmCf
// Asset path: assets/_gallop/resources/shader/3d/character/characternolinetoonfacetseraemcf.shader
// Native pathID: -5515914552652487270
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 288
float4 _BottomColor;
// Native byte offsets: 176, 240
float4 _CharaColor;
// Native byte offsets: 480
float _CheekPretenseThreshold;
// Native byte offsets: 492
float _CylinderBlend;
// Native byte offsets: 400
float4 _DirtRate;
// Native byte offsets: 416
float _DirtScale;
// Native byte offsets: 464
float4 _EmissiveColor;
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
// Native byte offsets: 528
float3 _FaceCenterPos;
// Native byte offsets: 512
float3 _FaceForward;
// Native byte offsets: 500
float3 _FaceUp;
// Native byte offsets: 800
float4 _FadeColor;
// Native byte offsets: 816
float _FadeRate;
// Native byte offsets: 316
float _GradientBlendAlpha;
// Native byte offsets: 312
int _GradientBlendMode;
// Native byte offsets: 352
float4 _GradientEndPos;
// Native byte offsets: 308
float _GradientOffset;
// Native byte offsets: 304
float _GradientScale;
// Native byte offsets: 336
float4 _GradientStartPos;
// Native byte offsets: 368
int _IsGradientScreenMode;
// Native byte offsets: 432
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 336, 624
float4 _MaskColorB1;
// Native byte offsets: 352, 640
float4 _MaskColorB2;
// Native byte offsets: 304, 592
float4 _MaskColorG1;
// Native byte offsets: 320, 608
float4 _MaskColorG2;
// Native byte offsets: 272, 560
float4 _MaskColorR1;
// Native byte offsets: 288, 576
float4 _MaskColorR2;
// Native byte offsets: 720
float4 _MaskToonColorB1;
// Native byte offsets: 736
float4 _MaskToonColorB2;
// Native byte offsets: 688
float4 _MaskToonColorG1;
// Native byte offsets: 704
float4 _MaskToonColorG2;
// Native byte offsets: 656
float4 _MaskToonColorR1;
// Native byte offsets: 672
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 484
float _NosePretenseThreshold;
// Native byte offsets: 488
float _NoseVisibility;
// Native byte offsets: 544
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 708
float _OutlineWidth;
// Native byte offsets: 144
float4 _RimColor;
// Native byte offsets: 192
float4 _RimColor2;
// Native byte offsets: 132
float _RimFeather;
// Native byte offsets: 184
float _RimFeather2;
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
// Native byte offsets: 272
float4 _TopColor;
// Native byte offsets: 784
float _UVEmissivePower;
// Native byte offsets: 768
float4 _UVEmissiveRange;
// Native byte offsets: 752
float4 _UVEmissiveScroll;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 540
int _UseOriginalDirectionalLight;
// Native byte offsets: 556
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
Texture2D<float4> _DirtTex;
Texture2D<float4> _EmissiveTex;
Texture2D<float4> _EnvMap;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ToonMap;
Texture2D<float4> _TripleMaskMap;
Texture2D<float4> _UVEmissiveMaskTex;
Texture2D<float4> _UVEmissiveTex;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ToonMap;
SamplerState sampler_TripleMaskMap;
SamplerState sampler_UVEmissiveMaskTex;
SamplerState sampler_UVEmissiveTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 fdd54502feea2533f257c06063e79292b12e6cf66c63a177ca05f0bef0c9d671
struct LiveModelAttributes
{
    float3 position0 : POSITION0;
};
LiveModelVaryings LiveModelVertex(LiveModelAttributes input)
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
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
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 172c797ccabbaf1ac8e963b92356137bf8ceed396be689694b234787f4a76d37
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x3f800000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f800000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 c74dd7ac15804bd6218877a81625fab9ecff93183d2623251f4b4f6950cb07a0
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
    // DXBC 0: mul r0.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[0].xyzx, v0.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[2].xyzx, v0.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r1.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mad r0.xyz, cb1[3].xyzx, v0.wwww, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(v0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 5: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: add o0.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mul r0.y, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: mad r0.x, cb0[64].z, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.x, cb0[66].z, r0.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 13: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 14: div_sat r0.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    r0.x = asuint(arithmetic).x;
    // DXBC 15: div_sat r0.y, r1.y, cb0[142].y
    arithmetic = saturate(asfloat(r1.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight))));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: add r0.xy, -r0.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((r0.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 17: mad r0.x, r0.x, r0.y, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
    r0.x = asuint(arithmetic).x;
    // DXBC 18: mov_sat o1.zw, r0.xxxx
    arithmetic = saturate(asfloat(r0.xxxx));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 19: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 20: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 21: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 22: dp3 r0.x, v2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 23: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 24: ge r0.y, l(0x3727c5ac), r0.x
    r0.y = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.xxxx)) * 0xffffffffu)).y;
    // DXBC 25: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 26: add r0.z, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 27: mad r0.x, r0.y, r0.z, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 28: div r0.xyz, v2.xyzx, r0.xxxx
    arithmetic = asfloat(v2.xyzx) / asfloat(r0.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 29: add r2.xyz, -r0.xyzx, v2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 30: ge r0.w, l(0x3f000000), cb2[16].z
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 31: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 32: mad r0.xyz, r0.wwww, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r2.xyz, r0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r0.xyw, cb1[0].xyxz, r0.xxxx, r2.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.xxxx), asfloat(r2.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 35: mad r0.xyz, cb1[2].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 36: add r2.xyz, r1.xyzx, -cb2[33].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 37: dp3 r0.w, cb2[31].yzwy, r2.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 38: mad r2.xyz, r0.wwww, cb2[31].yzwy, cb2[33].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 39: add r2.xyz, r1.xyzx, -r2.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 40: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 41: dp3 r0.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 42: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 43: mad r0.xyz, -r2.xyzx, r0.wwww, r0.xyzx
    arithmetic = mad(asfloat((r2.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mul r1.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 45: add r0.w, -cb2[30].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 46: mul r0.w, r0.w, v3.z
    arithmetic = asfloat(r0.wwww) * asfloat(v3.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 47: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 48: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 49: mul r1.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 50: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 51: mad o6.xyz, cb0[66].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 52: mad r0.x, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 53: exp o7.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    o7.x = asuint(arithmetic).x;
    // DXBC 54: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 55: ret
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 11, parameter blob 9, DXBC SHA256 7325e658e04cf3fcbf5f11aa948771ad4b3a44d996f29b208caa2b6769cfab2a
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
    uint4 r12 = 0u;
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
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.x, r1.x, cb1[49].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r1.x = asuint(arithmetic).x;
    // DXBC 3: mov_sat r1.y, r1.x
    arithmetic = saturate(asfloat(r1.xxxx));
    r1.y = asuint(arithmetic).y;
    // DXBC 4: add r1.y, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 5: sample_b r2.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r0.xyz, r0.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: sample_b r3.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: itof r1.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r1.z = asuint(arithmetic).z;
    // DXBC 9: add r3.xyz, r3.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r3.xyz, r1.zzzz, r3.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r4.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 12: dp3 r1.z, r4.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 13: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 14: mul r4.xyz, r1.zzzz, r4.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 15: dp3 r1.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 16: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 17: mul r5.xyz, r1.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 18: dp3 r1.z, cb1[34].xyzx, cb1[34].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 19: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 20: itof r1.w, cb1[33].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 21: ge r1.w, r1.w, l(0x3f800000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 22: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 23: mad r6.xyz, cb1[34].xyzx, r1.zzzz, -r5.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.zzzz), asfloat((r5.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r5.xyz, r1.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 25: dp3 r1.z, v4.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 26: mul r1.w, r1.z, l(0x3f000000)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 27: mad r2.z, r1.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 28: add r2.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 29: mad r2.w, -r2.x, r2.z, r2.w
    arithmetic = mad(asfloat((r2.xxxx ^ 0x80000000u)), asfloat(r2.zzzz), asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 30: div r2.w, r2.w, cb1[4].x
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r2.w = asuint(arithmetic).w;
    // DXBC 31: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 32: ge r3.w, l(0x00000000), cb1[4].x
    r3.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 33: and r3.w, r3.w, l(0x3f800000)
    r3.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 34: mad r2.w, r3.w, -r2.w, r2.w
    arithmetic = mad(asfloat(r3.wwww), asfloat((r2.wwww ^ 0x80000000u)), asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 35: sample_b r6.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r6.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mul r6.xyz, r6.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r6.xyz, r6.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 38: add r3.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 39: mul r3.w, r3.w, cb1[34].w
    arithmetic = asfloat(r3.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r3.w = asuint(arithmetic).w;
    // DXBC 40: min r1.w, r1.w, l(0x00000000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 41: add r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 42: dp2 r1.w, r3.wwww, r1.wwww
    arithmetic = (dot((asfloat(r3.wwww)).xy, (asfloat(r1.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 43: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 44: mul r1.w, r1.y, r1.w
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 45: ge r3.w, l(0x3f000000), cb1[6].w
    r3.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 46: and r4.w, r3.w, l(0x3f800000)
    r4.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 47: mul r4.w, r1.w, r4.w
    arithmetic = asfloat(r1.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 48: add r7.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r7.xyz, r4.wwww, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 50: movc r8.xyz, r3.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r8.xyz = (LiveModelSelect(r3.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 51: mul r8.xyz, r1.wwww, r8.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 52: mad r0.xyz, r0.xyzx, r7.xyzx, r8.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r7.xyzx), asfloat(r8.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 53: ge r3.w, l(0x3f000000), cb1[7].w
    r3.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 54: and r4.w, r3.w, l(0x3f800000)
    r4.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 55: mul r4.w, r1.w, r4.w
    arithmetic = asfloat(r1.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 56: add r7.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 57: mad r7.xyz, r4.wwww, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 58: movc r8.xyz, r3.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r8.xyz = (LiveModelSelect(r3.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 59: mul r8.xyz, r1.wwww, r8.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 60: mad r6.xyz, r6.xyzx, r7.xyzx, r8.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r7.xyzx), asfloat(r8.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 61: add r7.xyz, -r0.xyzx, r6.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r8.xyz, r2.wwww, r7.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r7.xyzx), asfloat(r0.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 63: sample_b r9.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r9.xyzw = asuint(arithmetic).xyzw;
    // DXBC 64: mul r9.xyz, r9.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 65: dp3 r1.w, r9.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r9.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 66: ge r3.w, l(0x80000000), cb1[10].w
    r3.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 67: movc r3.w, r3.w, l(0x3f800000), l(0xbf800000)
    r3.w = (LiveModelSelect(r3.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 68: mov r9.x, cb0[64].x
    r9.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 69: mov r9.y, cb0[65].x
    r9.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 70: mov r9.z, cb0[66].x
    r9.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 71: ge r4.w, l(0x80000000), cb1[11].x
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 72: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 73: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 74: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 75: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 76: mad r11.xyz, r9.xyzx, r3.wwww, -r4.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r3.wwww), asfloat((r4.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r11.xyz, |cb1[10].wwww|, r11.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r4.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mad r12.xyz, r10.xyzx, r4.wwww, -r11.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r4.wwww), asfloat((r11.xyzx ^ 0x80000000u)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r11.xyz, |cb1[11].xxxx|, r12.xyzx, r11.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r12.xyzx), asfloat(r11.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 80: dp3 r3.w, r11.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 81: add r4.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r4.w = asuint(arithmetic).w;
    // DXBC 82: add r4.w, -r3.w, r4.w
    arithmetic = asfloat((r3.wwww ^ 0x80000000u)) + asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 83: div r4.w, r4.w, cb1[8].y
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r4.w = asuint(arithmetic).w;
    // DXBC 84: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 85: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 86: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 87: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 88: mul r4.w, r3.z, r4.w
    arithmetic = asfloat(r3.zzzz) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 89: ge r11.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r11.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 90: movc r11.xy, r11.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r11.xy = (LiveModelSelect(r11.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 91: mad r9.xyz, r9.xyzx, r11.xxxx, -r4.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r11.xxxx), asfloat((r4.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r4.xyz, |cb1[13].yyyy|, r9.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 93: mad r9.xyz, r10.xyzx, r11.yyyy, -r4.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r11.yyyy), asfloat((r4.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mad r4.xyz, |cb1[13].zzzz|, r9.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 95: dp3 r4.x, r4.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 96: add r4.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r4.y = asuint(arithmetic).y;
    // DXBC 97: add r4.x, -r4.x, r4.y
    arithmetic = asfloat((r4.xxxx ^ 0x80000000u)) + asfloat(r4.yyyy);
    r4.x = asuint(arithmetic).x;
    // DXBC 98: div r4.x, r4.x, cb1[11].z
    arithmetic = asfloat(r4.xxxx) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r4.x = asuint(arithmetic).x;
    // DXBC 99: add_sat r4.x, r4.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 100: mul r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 101: mul r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 102: mul r4.x, r4.x, cb1[9].w
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.x = asuint(arithmetic).x;
    // DXBC 103: mul r3.z, r3.z, r4.x
    arithmetic = asfloat(r3.zzzz) * asfloat(r4.xxxx);
    r3.z = asuint(arithmetic).z;
    // DXBC 104: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 105: mad r4.x, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 106: max r4.x, r4.x, l(0x00000000)
    arithmetic = max(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 107: log r3.w, r3.w
    arithmetic = log2(asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 108: mul r3.w, r3.w, r4.x
    arithmetic = asfloat(r3.wwww) * asfloat(r4.xxxx);
    r3.w = asuint(arithmetic).w;
    // DXBC 109: exp r3.w, r3.w
    arithmetic = exp2(asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 110: min r3.w, r3.w, l(0x3f800000)
    arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 111: mul r3.x, r3.w, r3.x
    arithmetic = asfloat(r3.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 112: mul r4.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 113: mul r4.xyz, r3.xxxx, r4.xyzx
    arithmetic = asfloat(r3.xxxx) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 114: max r4.xyz, r4.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r4.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 115: add r4.xyz, r4.xyzx, r8.xyzx
    arithmetic = asfloat(r4.xyzx) + asfloat(r8.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 116: add r3.xw, v1.xxxy, -cb1[48].xxxy
    arithmetic = asfloat(v1.xxxy) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y)) ^ 0x80000000u));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 117: add r3.xw, r3.xxxw, cb1[47].xxxy
    arithmetic = asfloat(r3.xxxw) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y)));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 118: mul r8.xy, r3.xwxx, cb1[48].zwzz
    arithmetic = asfloat(r3.xwxx) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 119: ge r8.xy, r8.xyxx, -r8.xyxx
    r8.xy = ((uint4(asfloat(r8.xyxx) >= asfloat((r8.xyxx ^ 0x80000000u))) * 0xffffffffu)).xy;
    // DXBC 120: movc r8.xy, r8.xyxx, cb1[48].zwzz, -cb1[48].zwzz
    r8.xy = (LiveModelSelect(r8.xyxx, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)) ^ 0x80000000u))).xy;
    // DXBC 121: div r8.zw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r8.xxxy
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r8.xxxy);
    r8.zw = asuint(arithmetic).zw;
    // DXBC 122: mul r3.xw, r3.xxxw, r8.zzzw
    arithmetic = asfloat(r3.xxxw) * asfloat(r8.zzzw);
    r3.xw = asuint(arithmetic).xw;
    // DXBC 123: frc r3.xw, r3.xxxw
    arithmetic = frac(asfloat(r3.xxxw));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 124: mad r3.xw, r8.xxxy, r3.xxxw, cb1[48].xxxy
    arithmetic = mad(asfloat(r8.xxxy), asfloat(r3.xxxw), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y))));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 125: sample_b r8.xyzw, r3.xwxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r3.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 126: mul r8.xyz, r8.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 127: mad_sat r4.xyz, r8.xyzx, r1.xxxx, r4.xyzx
    arithmetic = saturate(mad(asfloat(r8.xyzx), asfloat(r1.xxxx), asfloat(r4.xyzx)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 128: add r8.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mad r8.xyz, r2.wwww, r8.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r8.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 130: add r8.xyz, -r4.xyzx, r8.xyzx
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r4.xyz, r1.wwww, r8.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 132: add r3.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 133: mul r3.xw, r3.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r3.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 134: sample_b r8.xyzw, r3.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r3.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 135: mul r8.xyz, r4.xyzx, r8.xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mul r1.x, r3.y, cb1[3].y
    arithmetic = asfloat(r3.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 137: mad r3.xyw, r8.xyxz, cb1[3].zzzz, -r4.xyxz
    arithmetic = mad(asfloat(r8.xyxz), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r4.xyxz ^ 0x80000000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 138: mad r3.xyw, r1.xxxx, r3.xyxw, r4.xyxz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyxw), asfloat(r4.xyxz));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 139: add r4.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 140: mad r4.xyz, cb1[10].yyyy, r4.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r4.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 141: max r1.x, r1.z, l(0x00000000)
    arithmetic = max(asfloat(r1.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 142: mul r4.xyz, r4.wwww, r4.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 143: add r1.z, r1.x, cb1[10].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.z = asuint(arithmetic).z;
    // DXBC 144: add r1.z, r1.z, cb1[10].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.z = asuint(arithmetic).z;
    // DXBC 145: mul r4.xyz, r1.zzzz, r4.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 146: mul r8.xy, r4.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r4.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 147: mad r3.xyw, r4.xyxz, cb0[149].xyxz, r3.xyxw
    arithmetic = mad(asfloat(r4.xyxz), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.z))), asfloat(r3.xyxw));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 148: add r4.xyw, -cb1[2].xyxz, cb1[12].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.x), asuint(_RimColor2.z)));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 149: mad r4.xyw, cb1[13].xxxx, r4.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r4.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 150: mul r4.xyw, r3.zzzz, r4.xyxw
    arithmetic = asfloat(r3.zzzz) * asfloat(r4.xyxw);
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 151: add r1.x, r1.x, cb1[13].w
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 152: mul r4.xyw, r1.xxxx, r4.xyxw
    arithmetic = asfloat(r1.xxxx) * asfloat(r4.xyxw);
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 153: mad r3.xyz, r4.xywx, cb0[149].xyzx, r3.xywx
    arithmetic = mad(asfloat(r4.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r3.xywx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 154: add r1.x, r8.y, r8.x
    arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 155: mad r1.x, r4.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r4.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 156: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 157: movc r4.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r4.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 158: add r4.xyz, -r3.xyzx, r4.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 159: mad r3.xyz, r1.wwww, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 160: add r4.xyz, v5.yzxy, -cb1[33].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 161: mul r8.xyz, r4.xyzx, cb1[32].zxyz
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 162: mad r4.xyz, cb1[32].yzxy, r4.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r4.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 163: dp3 r1.x, r4.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 164: ge r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 165: mul r4.xyz, r5.yzxy, cb1[32].zxyz
    arithmetic = asfloat(r5.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 166: mad r4.xyz, cb1[32].yzxy, r5.zxyz, -r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r5.zxyz), asfloat((r4.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 167: dp3 r1.z, r4.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 168: ge r1.z, r1.z, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 169: movc r1.xz, r1.xxzx, l(0x3f800000,0x00000000,0x3f800000,0x00000000), l(0xbf800000,0x00000000,0xbf800000,0x00000000)
    r1.xz = (LiveModelSelect(r1.xxzx, uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0xbf800000u, 0x00000000u))).xz;
    // DXBC 170: dp3 r2.w, cb1[32].xyzx, -r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r5.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 171: add r2.w, r2.w, l(0x3dcccccd)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r2.w = asuint(arithmetic).w;
    // DXBC 172: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 173: add r2.w, -r2.w, l(0x3f000000)
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 174: mad r2.w, -|r2.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r2.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 175: dp3 r3.w, cb1[31].yzwy, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 176: min r3.w, r3.w, l(0x00000000)
    arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 177: add r3.w, r3.w, l(0x3f800000)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 178: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 179: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 180: mul r2.w, r3.w, r2.w
    arithmetic = asfloat(r3.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 181: mad r2.x, -r2.x, r2.z, cb1[3].w
    arithmetic = mad(asfloat((r2.xxxx ^ 0x80000000u)), asfloat(r2.zzzz), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r2.x = asuint(arithmetic).x;
    // DXBC 182: add r2.xz, r2.xxyx, l(0xbd4ccccd, 0x00000000, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xxyx) + asfloat(uint4(0xbd4ccccdu, 0x00000000u, 0xbf028f5cu, 0x00000000u));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 183: mad_sat r2.x, r2.x, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r2.x = asuint(arithmetic).x;
    // DXBC 184: max r2.z, r2.z, l(0x00000000)
    arithmetic = max(asfloat(r2.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 185: add r2.z, r2.z, r2.z
    arithmetic = asfloat(r2.zzzz) + asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 186: mul r2.x, r2.x, r2.z
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.zzzz);
    r2.x = asuint(arithmetic).x;
    // DXBC 187: mul r2.x, r2.w, r2.x
    arithmetic = asfloat(r2.wwww) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 188: mad r1.x, r1.x, r1.z, l(0x3f800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 189: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 190: mad r4.xyz, r1.xxxx, r7.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r0.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 191: ge r1.z, r2.y, l(0x3f028f5c)
    r1.z = ((uint4(asfloat(r2.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).z;
    // DXBC 192: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 193: add r2.zw, -cb1[30].xxxy, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 194: ge r2.x, r2.x, r2.z
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(r2.zzzz)) * 0xffffffffu)).x;
    // DXBC 195: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 196: mul r1.z, r1.z, r2.x
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.xxxx);
    r1.z = asuint(arithmetic).z;
    // DXBC 197: add r4.xyz, -r3.xyzx, r4.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 198: mad r3.xyz, r1.zzzz, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 199: dp3 r1.z, cb1[32].xyzx, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 200: add r1.z, -|r1.z|, l(0x3f800000)
    arithmetic = asfloat(((r1.zzzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 201: add_sat r1.z, r1.z, r1.z
    arithmetic = saturate(asfloat(r1.zzzz) + asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 202: min r2.x, r2.y, l(0x3efae148)
    arithmetic = min(asfloat(r2.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 203: mad r2.x, r2.x, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 204: mul r1.z, r1.z, r2.x
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.xxxx);
    r1.z = asuint(arithmetic).z;
    // DXBC 205: add r0.xyz, r0.xyzx, -r6.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r6.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 206: mad r0.xyz, r1.xxxx, r0.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r6.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 207: ge r1.x, l(0x3efae148), r2.y
    r1.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r2.yyyy)) * 0xffffffffu)).x;
    // DXBC 208: ge r1.z, r1.z, r2.w
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(r2.wwww)) * 0xffffffffu)).z;
    // DXBC 209: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 210: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 211: mul r1.x, r1.x, cb1[30].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.x = asuint(arithmetic).x;
    // DXBC 212: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 213: mad r0.xyz, r1.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 214: add r2.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 215: mad r1.xyz, r1.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 216: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 217: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 218: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 219: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 220: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 221: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 222: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 223: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 224: mul r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 225: add r1.xyz, -r0.xyzx, cb1[50].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_FadeColor.x), asuint(_FadeColor.y), asuint(_FadeColor.z), asuint(_FadeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 226: mad r0.xyz, cb1[50].wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 227: mul o0.w, r0.w, cb1[51].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 228: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 229: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 230: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 231: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 232: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 233: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 234: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 235: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 236: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 237: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 238: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 239: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 240: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 241: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 242: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 243: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 244: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 245: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 246: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 247: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 248: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 249: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 250: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 251: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 252: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 253: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 254: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 255: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 256: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 257: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 258: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 259: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 260: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 261: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 262: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 263: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 264: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 265: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 266: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 267: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 268: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 269: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 270: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 271: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 272: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 273: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 274: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 275: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 276: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 277: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 278: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 279: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 280: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 281: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 282: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 283: endif
    }
    // DXBC 284: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 285: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 286: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 287: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 288: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 15, parameter blob 10, DXBC SHA256 4617a8bdef3d457f7772d6f6dcf5f7afd3163df1a1d0f8763a368c46f06e0828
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
    uint4 r12 = 0u;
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
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t9.xyzw, s9, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.x, r1.x, cb1[49].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r1.x = asuint(arithmetic).x;
    // DXBC 3: mov_sat r1.y, r1.x
    arithmetic = saturate(asfloat(r1.xxxx));
    r1.y = asuint(arithmetic).y;
    // DXBC 4: add r1.y, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 5: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 8: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r4.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r4.xyz, r3.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r4.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r4.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r4.xyz, r3.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r4.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r4.xyz, r2.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r4.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r4.xyz, r3.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r4.xyz, cb1[40].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mad r4.xyz, r2.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: sample_b r4.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: mul r0.xyz, r0.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: sample_b r5.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: itof r1.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r1.z = asuint(arithmetic).z;
    // DXBC 34: add r5.xyz, r5.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad r5.xyz, r1.zzzz, r5.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r5.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 36: add r6.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 37: dp3 r1.z, r6.xyzx, r6.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(r6.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 38: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 39: mul r6.xyz, r1.zzzz, r6.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 40: dp3 r1.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 41: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 42: mul r7.xyz, r1.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 43: dp3 r1.z, cb1[34].xyzx, cb1[34].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 44: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 45: itof r1.w, cb1[33].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 46: ge r1.w, r1.w, l(0x3f800000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 47: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 48: mad r8.xyz, cb1[34].xyzx, r1.zzzz, -r7.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.zzzz), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r7.xyz, r1.wwww, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 50: dp3 r1.z, v4.xyzx, r7.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 51: mul r1.w, r1.z, l(0x3f000000)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 52: mad r2.w, r1.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 53: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 54: mad r3.w, -r4.x, r2.w, r3.w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 55: div r3.w, r3.w, cb1[4].x
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 56: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 57: ge r4.z, l(0x00000000), cb1[4].x
    r4.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).z;
    // DXBC 58: and r4.z, r4.z, l(0x3f800000)
    r4.z = ((r4.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 59: mad r3.w, r4.z, -r3.w, r3.w
    arithmetic = mad(asfloat(r4.zzzz), asfloat((r3.wwww ^ 0x80000000u)), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 60: sample_b r8.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: add r9.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r9.xyz, r3.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 64: add r9.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r9.xyz, r2.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 67: add r9.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r9.xyz, r3.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 70: add r9.xyz, cb1[44].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad r9.xyz, r2.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 73: add r9.xyz, cb1[45].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r3.xyz, r3.zzzz, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r3.xyz, r3.xyzx, r8.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 76: add r8.xyz, cb1[46].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r2.xyz, r2.zzzz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mul r2.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul r2.xyz, r2.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 81: add r3.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 82: mul r3.x, r3.x, cb1[34].w
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r3.x = asuint(arithmetic).x;
    // DXBC 83: min r1.w, r1.w, l(0x00000000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 84: add r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 85: dp2 r1.w, r3.xxxx, r1.wwww
    arithmetic = (dot((asfloat(r3.xxxx)).xy, (asfloat(r1.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 86: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 87: mul r1.w, r1.y, r1.w
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 88: ge r3.x, l(0x3f000000), cb1[6].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 89: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 90: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 91: add r8.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r8.xyz, r3.yyyy, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 93: movc r3.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r3.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 94: mul r3.xyz, r1.wwww, r3.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r0.xyz, r0.xyzx, r8.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r8.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 96: ge r3.x, l(0x3f000000), cb1[7].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 97: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 98: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 99: add r8.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r8.xyz, r3.yyyy, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 101: movc r3.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r3.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 102: mul r3.xyz, r1.wwww, r3.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 103: mad r2.xyz, r2.xyzx, r8.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r8.xyzx), asfloat(r3.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 104: add r3.xyz, -r0.xyzx, r2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad r8.xyz, r3.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 106: sample_b r9.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r9.xyzw = asuint(arithmetic).xyzw;
    // DXBC 107: mul r9.xyz, r9.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 108: dp3 r1.w, r9.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r9.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 109: ge r4.z, l(0x80000000), cb1[10].w
    r4.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).z;
    // DXBC 110: mov r9.x, cb0[64].x
    r9.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 111: mov r9.y, cb0[65].x
    r9.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 112: mov r9.z, cb0[66].x
    r9.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 113: ge r4.w, l(0x80000000), cb1[11].x
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 114: movc r4.zw, r4.zzzw, l(0x00000000,0x00000000,0x3f800000,0x3f800000), l(0x00000000,0x00000000,0xbf800000,0xbf800000)
    r4.zw = (LiveModelSelect(r4.zzzw, uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u), uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0xbf800000u))).zw;
    // DXBC 115: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 116: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 117: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 118: mad r11.xyz, r9.xyzx, r4.zzzz, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.zzzz), asfloat((r6.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 119: mad r11.xyz, |cb1[10].wwww|, r11.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r6.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 120: mad r12.xyz, r10.xyzx, r4.wwww, -r11.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r4.wwww), asfloat((r11.xyzx ^ 0x80000000u)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 121: mad r11.xyz, |cb1[11].xxxx|, r12.xyzx, r11.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r12.xyzx), asfloat(r11.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 122: dp3 r4.z, r11.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.z = asuint(arithmetic).z;
    // DXBC 123: add r4.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r4.w = asuint(arithmetic).w;
    // DXBC 124: add r4.w, -r4.z, r4.w
    arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 125: div r4.w, r4.w, cb1[8].y
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r4.w = asuint(arithmetic).w;
    // DXBC 126: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 127: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 128: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 129: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 130: mul r4.w, r5.z, r4.w
    arithmetic = asfloat(r5.zzzz) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 131: ge r11.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r11.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 132: movc r11.xy, r11.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r11.xy = (LiveModelSelect(r11.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 133: mad r9.xyz, r9.xyzx, r11.xxxx, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r11.xxxx), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 134: mad r6.xyz, |cb1[13].yyyy|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r9.xyz, r10.xyzx, r11.yyyy, -r6.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r11.yyyy), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r6.xyz, |cb1[13].zzzz|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 137: dp3 r5.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r5.w = asuint(arithmetic).w;
    // DXBC 138: add r6.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r6.x = asuint(arithmetic).x;
    // DXBC 139: add r5.w, -r5.w, r6.x
    arithmetic = asfloat((r5.wwww ^ 0x80000000u)) + asfloat(r6.xxxx);
    r5.w = asuint(arithmetic).w;
    // DXBC 140: div r5.w, r5.w, cb1[11].z
    arithmetic = asfloat(r5.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r5.w = asuint(arithmetic).w;
    // DXBC 141: add_sat r5.w, r5.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r5.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 142: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 143: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 144: mul r5.w, r5.w, cb1[9].w
    arithmetic = asfloat(r5.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r5.w = asuint(arithmetic).w;
    // DXBC 145: mul r5.z, r5.z, r5.w
    arithmetic = asfloat(r5.zzzz) * asfloat(r5.wwww);
    r5.z = asuint(arithmetic).z;
    // DXBC 146: max r4.z, r4.z, l(0x00000000)
    arithmetic = max(asfloat(r4.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 147: mad r5.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 148: max r5.w, r5.w, l(0x00000000)
    arithmetic = max(asfloat(r5.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 149: log r4.z, r4.z
    arithmetic = log2(asfloat(r4.zzzz));
    r4.z = asuint(arithmetic).z;
    // DXBC 150: mul r4.z, r4.z, r5.w
    arithmetic = asfloat(r4.zzzz) * asfloat(r5.wwww);
    r4.z = asuint(arithmetic).z;
    // DXBC 151: exp r4.z, r4.z
    arithmetic = exp2(asfloat(r4.zzzz));
    r4.z = asuint(arithmetic).z;
    // DXBC 152: min r4.z, r4.z, l(0x3f800000)
    arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 153: mul r4.z, r4.z, r5.x
    arithmetic = asfloat(r4.zzzz) * asfloat(r5.xxxx);
    r4.z = asuint(arithmetic).z;
    // DXBC 154: mul r6.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 155: mul r6.xyz, r4.zzzz, r6.xyzx
    arithmetic = asfloat(r4.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 156: max r6.xyz, r6.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r6.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 157: add r6.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) + asfloat(r8.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r5.xw, v1.xxxy, -cb1[48].xxxy
    arithmetic = asfloat(v1.xxxy) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y)) ^ 0x80000000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 159: add r5.xw, r5.xxxw, cb1[47].xxxy
    arithmetic = asfloat(r5.xxxw) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y)));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 160: mul r8.xy, r5.xwxx, cb1[48].zwzz
    arithmetic = asfloat(r5.xwxx) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 161: ge r8.xy, r8.xyxx, -r8.xyxx
    r8.xy = ((uint4(asfloat(r8.xyxx) >= asfloat((r8.xyxx ^ 0x80000000u))) * 0xffffffffu)).xy;
    // DXBC 162: movc r8.xy, r8.xyxx, cb1[48].zwzz, -cb1[48].zwzz
    r8.xy = (LiveModelSelect(r8.xyxx, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)) ^ 0x80000000u))).xy;
    // DXBC 163: div r8.zw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r8.xxxy
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r8.xxxy);
    r8.zw = asuint(arithmetic).zw;
    // DXBC 164: mul r5.xw, r5.xxxw, r8.zzzw
    arithmetic = asfloat(r5.xxxw) * asfloat(r8.zzzw);
    r5.xw = asuint(arithmetic).xw;
    // DXBC 165: frc r5.xw, r5.xxxw
    arithmetic = frac(asfloat(r5.xxxw));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 166: mad r5.xw, r8.xxxy, r5.xxxw, cb1[48].xxxy
    arithmetic = mad(asfloat(r8.xxxy), asfloat(r5.xxxw), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y))));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 167: sample_b r8.xyzw, r5.xwxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r5.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 168: mul r8.xyz, r8.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mad_sat r6.xyz, r8.xyzx, r1.xxxx, r6.xyzx
    arithmetic = saturate(mad(asfloat(r8.xyzx), asfloat(r1.xxxx), asfloat(r6.xyzx)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 170: add r8.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 171: mad r8.xyz, r3.wwww, r8.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r8.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 172: add r8.xyz, -r6.xyzx, r8.xyzx
    arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 173: mad r6.xyz, r1.wwww, r8.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 174: add r5.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 175: mul r5.xw, r5.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r5.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 176: sample_b r8.xyzw, r5.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r5.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 177: mul r8.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 178: mul r1.x, r5.y, cb1[3].y
    arithmetic = asfloat(r5.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 179: mad r5.xyw, r8.xyxz, cb1[3].zzzz, -r6.xyxz
    arithmetic = mad(asfloat(r8.xyxz), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r6.xyxz ^ 0x80000000u)));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 180: mad r5.xyw, r1.xxxx, r5.xyxw, r6.xyxz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r5.xyxw), asfloat(r6.xyxz));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 181: add r6.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 182: mad r6.xyz, cb1[10].yyyy, r6.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r6.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 183: max r1.x, r1.z, l(0x00000000)
    arithmetic = max(asfloat(r1.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 184: mul r6.xyz, r4.wwww, r6.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 185: add r1.z, r1.x, cb1[10].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.z = asuint(arithmetic).z;
    // DXBC 186: add r1.z, r1.z, cb1[10].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.z = asuint(arithmetic).z;
    // DXBC 187: mul r6.xyz, r1.zzzz, r6.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 188: mul r4.zw, r6.xxxy, cb0[149].xxxy
    arithmetic = asfloat(r6.xxxy) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y)));
    r4.zw = asuint(arithmetic).zw;
    // DXBC 189: mad r5.xyw, r6.xyxz, cb0[149].xyxz, r5.xyxw
    arithmetic = mad(asfloat(r6.xyxz), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.z))), asfloat(r5.xyxw));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 190: add r6.xyw, -cb1[2].xyxz, cb1[12].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.x), asuint(_RimColor2.z)));
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 191: mad r6.xyw, cb1[13].xxxx, r6.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r6.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 192: mul r6.xyw, r5.zzzz, r6.xyxw
    arithmetic = asfloat(r5.zzzz) * asfloat(r6.xyxw);
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 193: add r1.x, r1.x, cb1[13].w
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 194: mul r6.xyw, r1.xxxx, r6.xyxw
    arithmetic = asfloat(r1.xxxx) * asfloat(r6.xyxw);
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 195: mad r5.xyz, r6.xywx, cb0[149].xyzx, r5.xywx
    arithmetic = mad(asfloat(r6.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xywx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 196: add r1.x, r4.w, r4.z
    arithmetic = asfloat(r4.wwww) + asfloat(r4.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 197: mad r1.x, r6.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r6.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 198: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 199: movc r6.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r6.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 200: add r6.xyz, -r5.xyzx, r6.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 201: mad r5.xyz, r1.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 202: add r6.xyz, v5.yzxy, -cb1[33].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 203: mul r8.xyz, r6.xyzx, cb1[32].zxyz
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 204: mad r6.xyz, cb1[32].yzxy, r6.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r6.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 205: dp3 r1.x, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 206: ge r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 207: mul r6.xyz, r7.yzxy, cb1[32].zxyz
    arithmetic = asfloat(r7.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 208: mad r6.xyz, cb1[32].yzxy, r7.zxyz, -r6.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r7.zxyz), asfloat((r6.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 209: dp3 r1.z, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 210: ge r1.z, r1.z, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 211: movc r1.xz, r1.xxzx, l(0x3f800000,0x00000000,0x3f800000,0x00000000), l(0xbf800000,0x00000000,0xbf800000,0x00000000)
    r1.xz = (LiveModelSelect(r1.xxzx, uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0xbf800000u, 0x00000000u))).xz;
    // DXBC 212: dp3 r3.w, cb1[32].xyzx, -r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r7.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 213: add r3.w, r3.w, l(0x3dcccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 214: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 215: add r3.w, -r3.w, l(0x3f000000)
    arithmetic = asfloat((r3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 216: mad r3.w, -|r3.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r3.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 217: dp3 r4.z, cb1[31].yzwy, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r4.z = asuint(arithmetic).z;
    // DXBC 218: min r4.z, r4.z, l(0x00000000)
    arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 219: add r4.z, r4.z, l(0x3f800000)
    arithmetic = asfloat(r4.zzzz) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.z = asuint(arithmetic).z;
    // DXBC 220: mul r4.z, r4.z, r4.z
    arithmetic = asfloat(r4.zzzz) * asfloat(r4.zzzz);
    r4.z = asuint(arithmetic).z;
    // DXBC 221: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 222: mul r3.w, r4.z, r3.w
    arithmetic = asfloat(r4.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 223: mad r2.w, -r4.x, r2.w, cb1[3].w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r2.w = asuint(arithmetic).w;
    // DXBC 224: add r2.w, r2.w, l(0xbd4ccccd)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r2.w = asuint(arithmetic).w;
    // DXBC 225: mad_sat r2.w, r2.w, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r2.wwww), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r2.w = asuint(arithmetic).w;
    // DXBC 226: add r4.x, r4.y, l(0xbf028f5c)
    arithmetic = asfloat(r4.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r4.x = asuint(arithmetic).x;
    // DXBC 227: max r4.x, r4.x, l(0x00000000)
    arithmetic = max(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 228: add r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) + asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 229: mul r2.w, r2.w, r4.x
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 230: mul r2.w, r3.w, r2.w
    arithmetic = asfloat(r3.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 231: mad r1.x, r1.x, r1.z, l(0x3f800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 232: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 233: mad r3.xyz, r1.xxxx, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 234: ge r1.z, r4.y, l(0x3f028f5c)
    r1.z = ((uint4(asfloat(r4.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).z;
    // DXBC 235: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 236: add r4.xz, -cb1[30].xxyx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r4.xz = asuint(arithmetic).xz;
    // DXBC 237: ge r2.w, r2.w, r4.x
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(r4.xxxx)) * 0xffffffffu)).w;
    // DXBC 238: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 239: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 240: add r3.xyz, -r5.xyzx, r3.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 241: mad r3.xyz, r1.zzzz, r3.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xyzx), asfloat(r5.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 242: dp3 r1.z, cb1[32].xyzx, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 243: add r1.z, -|r1.z|, l(0x3f800000)
    arithmetic = asfloat(((r1.zzzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 244: add_sat r1.z, r1.z, r1.z
    arithmetic = saturate(asfloat(r1.zzzz) + asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 245: min r2.w, r4.y, l(0x3efae148)
    arithmetic = min(asfloat(r4.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 246: mad r2.w, r2.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 247: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 248: add r0.xyz, r0.xyzx, -r2.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 249: mad r0.xyz, r1.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 250: ge r1.x, l(0x3efae148), r4.y
    r1.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r4.yyyy)) * 0xffffffffu)).x;
    // DXBC 251: ge r1.z, r1.z, r4.z
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(r4.zzzz)) * 0xffffffffu)).z;
    // DXBC 252: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 253: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 254: mul r1.x, r1.x, cb1[30].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.x = asuint(arithmetic).x;
    // DXBC 255: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 256: mad r0.xyz, r1.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 257: add r2.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 258: mad r1.xyz, r1.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 259: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 260: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 261: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 262: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 263: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 264: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 265: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 266: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 267: mul r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 268: add r1.xyz, -r0.xyzx, cb1[50].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_FadeColor.x), asuint(_FadeColor.y), asuint(_FadeColor.z), asuint(_FadeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 269: mad r0.xyz, cb1[50].wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 270: mul o0.w, r0.w, cb1[51].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 271: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 272: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 273: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 274: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 275: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 276: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 277: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 278: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 279: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 280: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 281: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 282: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 283: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 284: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 285: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 286: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 287: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 288: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 289: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 290: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 291: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 292: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 293: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 294: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 295: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 296: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 297: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 298: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 299: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 300: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 301: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 302: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 303: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 304: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 305: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 306: mad r5.xyz, -r5.xyzx, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 307: add r5.xyz, -r0.xyzx, r5.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 308: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 309: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 310: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 311: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 312: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 313: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 314: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 315: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 316: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 317: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 318: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 319: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 320: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 321: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 322: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 323: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 324: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 325: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 326: endif
    }
    // DXBC 327: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 328: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 329: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 330: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 331: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 5
// Native fragment blob 19, parameter blob 10, DXBC SHA256 bdc3b298f206153845e409e574085d83f9038fbc95010db615b83427fc924b5d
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
    uint4 r12 = 0u;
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
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t9.xyzw, s9, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.x, r1.x, cb1[49].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r1.x = asuint(arithmetic).x;
    // DXBC 3: mov_sat r1.y, r1.x
    arithmetic = saturate(asfloat(r1.xxxx));
    r1.y = asuint(arithmetic).y;
    // DXBC 4: add r1.y, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 5: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 8: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r4.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r4.xyz, r3.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r4.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r4.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r4.xyz, r3.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r4.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r4.xyz, r2.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r4.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r4.xyz, r3.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r4.xyz, cb1[40].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mad r4.xyz, r2.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: sample_b r4.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: mul r0.xyz, r0.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: sample_b r5.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: itof r1.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r1.z = asuint(arithmetic).z;
    // DXBC 34: add r5.xyz, r5.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad r5.xyz, r1.zzzz, r5.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r5.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 36: add r6.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 37: dp3 r1.z, r6.xyzx, r6.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(r6.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 38: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 39: mul r6.xyz, r1.zzzz, r6.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 40: dp3 r1.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 41: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 42: mul r7.xyz, r1.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 43: dp3 r1.z, cb1[34].xyzx, cb1[34].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 44: rsq r1.z, r1.z
    arithmetic = rsqrt(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 45: itof r1.w, cb1[33].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r1.w = asuint(arithmetic).w;
    // DXBC 46: ge r1.w, r1.w, l(0x3f800000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 47: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 48: mad r8.xyz, cb1[34].xyzx, r1.zzzz, -r7.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.zzzz), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r7.xyz, r1.wwww, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 50: dp3 r1.z, v4.xyzx, r7.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 51: mul r1.w, r1.z, l(0x3f000000)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 52: mad r2.w, r1.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 53: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 54: mad r3.w, -r4.x, r2.w, r3.w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 55: div r3.w, r3.w, cb1[4].x
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 56: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 57: ge r4.z, l(0x00000000), cb1[4].x
    r4.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).z;
    // DXBC 58: and r4.z, r4.z, l(0x3f800000)
    r4.z = ((r4.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 59: mad r3.w, r4.z, -r3.w, r3.w
    arithmetic = mad(asfloat(r4.zzzz), asfloat((r3.wwww ^ 0x80000000u)), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 60: sample_b r8.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: add r9.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r9.xyz, r3.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 64: add r9.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r9.xyz, r2.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 67: add r9.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r9.xyz, r3.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 70: add r9.xyz, cb1[44].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad r9.xyz, r2.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 73: add r9.xyz, cb1[45].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r3.xyz, r3.zzzz, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r3.xyz, r3.xyzx, r8.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 76: add r8.xyz, cb1[46].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r2.xyz, r2.zzzz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mul r2.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul r2.xyz, r2.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 81: add r3.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 82: mul r3.x, r3.x, cb1[34].w
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r3.x = asuint(arithmetic).x;
    // DXBC 83: min r1.w, r1.w, l(0x00000000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 84: add r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 85: dp2 r1.w, r3.xxxx, r1.wwww
    arithmetic = (dot((asfloat(r3.xxxx)).xy, (asfloat(r1.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 86: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 87: mul r1.w, r1.y, r1.w
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 88: ge r3.x, l(0x3f000000), cb1[6].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 89: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 90: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 91: add r8.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r8.xyz, r3.yyyy, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 93: movc r3.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r3.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 94: mul r3.xyz, r1.wwww, r3.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r0.xyz, r0.xyzx, r8.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r8.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 96: ge r3.x, l(0x3f000000), cb1[7].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 97: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 98: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 99: add r8.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r8.xyz, r3.yyyy, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 101: movc r3.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r3.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 102: mul r3.xyz, r1.wwww, r3.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 103: mad r2.xyz, r2.xyzx, r8.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r8.xyzx), asfloat(r3.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 104: add r3.xyz, -r0.xyzx, r2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad r8.xyz, r3.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 106: sample_b r9.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r9.xyzw = asuint(arithmetic).xyzw;
    // DXBC 107: mul r9.xyz, r9.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 108: dp3 r1.w, r9.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r9.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 109: ge r4.z, l(0x80000000), cb1[10].w
    r4.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).z;
    // DXBC 110: mov r9.x, cb0[64].x
    r9.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 111: mov r9.y, cb0[65].x
    r9.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 112: mov r9.z, cb0[66].x
    r9.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 113: ge r4.w, l(0x80000000), cb1[11].x
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 114: movc r4.zw, r4.zzzw, l(0x00000000,0x00000000,0x3f800000,0x3f800000), l(0x00000000,0x00000000,0xbf800000,0xbf800000)
    r4.zw = (LiveModelSelect(r4.zzzw, uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u), uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0xbf800000u))).zw;
    // DXBC 115: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 116: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 117: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 118: mad r11.xyz, r9.xyzx, r4.zzzz, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.zzzz), asfloat((r6.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 119: mad r11.xyz, |cb1[10].wwww|, r11.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r6.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 120: mad r12.xyz, r10.xyzx, r4.wwww, -r11.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r4.wwww), asfloat((r11.xyzx ^ 0x80000000u)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 121: mad r11.xyz, |cb1[11].xxxx|, r12.xyzx, r11.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r12.xyzx), asfloat(r11.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 122: dp3 r4.z, r11.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.z = asuint(arithmetic).z;
    // DXBC 123: add r4.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r4.w = asuint(arithmetic).w;
    // DXBC 124: add r4.w, -r4.z, r4.w
    arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 125: div r4.w, r4.w, cb1[8].y
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r4.w = asuint(arithmetic).w;
    // DXBC 126: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 127: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 128: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 129: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 130: mul r4.w, r5.z, r4.w
    arithmetic = asfloat(r5.zzzz) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 131: ge r11.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r11.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 132: movc r11.xy, r11.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r11.xy = (LiveModelSelect(r11.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 133: mad r9.xyz, r9.xyzx, r11.xxxx, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r11.xxxx), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 134: mad r6.xyz, |cb1[13].yyyy|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r9.xyz, r10.xyzx, r11.yyyy, -r6.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r11.yyyy), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r6.xyz, |cb1[13].zzzz|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 137: dp3 r5.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r5.w = asuint(arithmetic).w;
    // DXBC 138: add r6.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r6.x = asuint(arithmetic).x;
    // DXBC 139: add r5.w, -r5.w, r6.x
    arithmetic = asfloat((r5.wwww ^ 0x80000000u)) + asfloat(r6.xxxx);
    r5.w = asuint(arithmetic).w;
    // DXBC 140: div r5.w, r5.w, cb1[11].z
    arithmetic = asfloat(r5.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r5.w = asuint(arithmetic).w;
    // DXBC 141: add_sat r5.w, r5.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r5.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 142: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 143: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 144: mul r5.w, r5.w, cb1[9].w
    arithmetic = asfloat(r5.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r5.w = asuint(arithmetic).w;
    // DXBC 145: mul r5.z, r5.z, r5.w
    arithmetic = asfloat(r5.zzzz) * asfloat(r5.wwww);
    r5.z = asuint(arithmetic).z;
    // DXBC 146: max r4.z, r4.z, l(0x00000000)
    arithmetic = max(asfloat(r4.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 147: mad r5.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 148: max r5.w, r5.w, l(0x00000000)
    arithmetic = max(asfloat(r5.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 149: log r4.z, r4.z
    arithmetic = log2(asfloat(r4.zzzz));
    r4.z = asuint(arithmetic).z;
    // DXBC 150: mul r4.z, r4.z, r5.w
    arithmetic = asfloat(r4.zzzz) * asfloat(r5.wwww);
    r4.z = asuint(arithmetic).z;
    // DXBC 151: exp r4.z, r4.z
    arithmetic = exp2(asfloat(r4.zzzz));
    r4.z = asuint(arithmetic).z;
    // DXBC 152: min r4.z, r4.z, l(0x3f800000)
    arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 153: mul r4.z, r4.z, r5.x
    arithmetic = asfloat(r4.zzzz) * asfloat(r5.xxxx);
    r4.z = asuint(arithmetic).z;
    // DXBC 154: mul r6.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 155: mul r6.xyz, r4.zzzz, r6.xyzx
    arithmetic = asfloat(r4.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 156: max r6.xyz, r6.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r6.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 157: add r6.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) + asfloat(r8.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r5.xw, v1.xxxy, -cb1[48].xxxy
    arithmetic = asfloat(v1.xxxy) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y)) ^ 0x80000000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 159: add r5.xw, r5.xxxw, cb1[47].xxxy
    arithmetic = asfloat(r5.xxxw) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y)));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 160: mul r8.xy, r5.xwxx, cb1[48].zwzz
    arithmetic = asfloat(r5.xwxx) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 161: ge r8.xy, r8.xyxx, -r8.xyxx
    r8.xy = ((uint4(asfloat(r8.xyxx) >= asfloat((r8.xyxx ^ 0x80000000u))) * 0xffffffffu)).xy;
    // DXBC 162: movc r8.xy, r8.xyxx, cb1[48].zwzz, -cb1[48].zwzz
    r8.xy = (LiveModelSelect(r8.xyxx, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z)) ^ 0x80000000u))).xy;
    // DXBC 163: div r8.zw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r8.xxxy
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r8.xxxy);
    r8.zw = asuint(arithmetic).zw;
    // DXBC 164: mul r5.xw, r5.xxxw, r8.zzzw
    arithmetic = asfloat(r5.xxxw) * asfloat(r8.zzzw);
    r5.xw = asuint(arithmetic).xw;
    // DXBC 165: frc r5.xw, r5.xxxw
    arithmetic = frac(asfloat(r5.xxxw));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 166: mad r5.xw, r8.xxxy, r5.xxxw, cb1[48].xxxy
    arithmetic = mad(asfloat(r8.xxxy), asfloat(r5.xxxw), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y))));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 167: sample_b r8.xyzw, r5.xwxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r5.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 168: mul r8.xyz, r8.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mad_sat r6.xyz, r8.xyzx, r1.xxxx, r6.xyzx
    arithmetic = saturate(mad(asfloat(r8.xyzx), asfloat(r1.xxxx), asfloat(r6.xyzx)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 170: add r8.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 171: mad r8.xyz, r3.wwww, r8.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r8.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 172: add r8.xyz, -r6.xyzx, r8.xyzx
    arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 173: mad r6.xyz, r1.wwww, r8.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 174: add r5.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 175: mul r5.xw, r5.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r5.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r5.xw = asuint(arithmetic).xw;
    // DXBC 176: sample_b r8.xyzw, r5.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r5.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 177: mul r8.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 178: mul r1.x, r5.y, cb1[3].y
    arithmetic = asfloat(r5.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 179: mad r5.xyw, r8.xyxz, cb1[3].zzzz, -r6.xyxz
    arithmetic = mad(asfloat(r8.xyxz), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r6.xyxz ^ 0x80000000u)));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 180: mad r5.xyw, r1.xxxx, r5.xyxw, r6.xyxz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r5.xyxw), asfloat(r6.xyxz));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 181: add r6.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 182: mad r6.xyz, cb1[10].yyyy, r6.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r6.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 183: max r1.x, r1.z, l(0x00000000)
    arithmetic = max(asfloat(r1.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 184: mul r6.xyz, r4.wwww, r6.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 185: add r1.z, r1.x, cb1[10].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.z = asuint(arithmetic).z;
    // DXBC 186: add r1.z, r1.z, cb1[10].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.z = asuint(arithmetic).z;
    // DXBC 187: mul r6.xyz, r1.zzzz, r6.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 188: mul r4.zw, r6.xxxy, cb0[149].xxxy
    arithmetic = asfloat(r6.xxxy) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y)));
    r4.zw = asuint(arithmetic).zw;
    // DXBC 189: mad r5.xyw, r6.xyxz, cb0[149].xyxz, r5.xyxw
    arithmetic = mad(asfloat(r6.xyxz), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.z))), asfloat(r5.xyxw));
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 190: add r6.xyw, -cb1[2].xyxz, cb1[12].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.x), asuint(_RimColor2.z)));
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 191: mad r6.xyw, cb1[13].xxxx, r6.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r6.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 192: mul r6.xyw, r5.zzzz, r6.xyxw
    arithmetic = asfloat(r5.zzzz) * asfloat(r6.xyxw);
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 193: add r1.x, r1.x, cb1[13].w
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 194: mul r6.xyw, r1.xxxx, r6.xyxw
    arithmetic = asfloat(r1.xxxx) * asfloat(r6.xyxw);
    r6.xyw = asuint(arithmetic).xyw;
    // DXBC 195: mad r5.xyz, r6.xywx, cb0[149].xyzx, r5.xywx
    arithmetic = mad(asfloat(r6.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xywx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 196: add r1.x, r4.w, r4.z
    arithmetic = asfloat(r4.wwww) + asfloat(r4.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 197: mad r1.x, r6.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r6.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 198: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 199: movc r6.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r6.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 200: add r6.xyz, -r5.xyzx, r6.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 201: mad r5.xyz, r1.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 202: add r6.xyz, v5.yzxy, -cb1[33].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 203: mul r8.xyz, r6.xyzx, cb1[32].zxyz
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 204: mad r6.xyz, cb1[32].yzxy, r6.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r6.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 205: dp3 r1.x, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 206: ge r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 207: mul r6.xyz, r7.yzxy, cb1[32].zxyz
    arithmetic = asfloat(r7.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 208: mad r6.xyz, cb1[32].yzxy, r7.zxyz, -r6.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r7.zxyz), asfloat((r6.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 209: dp3 r1.z, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 210: ge r1.z, r1.z, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 211: movc r1.xz, r1.xxzx, l(0x3f800000,0x00000000,0x3f800000,0x00000000), l(0xbf800000,0x00000000,0xbf800000,0x00000000)
    r1.xz = (LiveModelSelect(r1.xxzx, uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0xbf800000u, 0x00000000u))).xz;
    // DXBC 212: dp3 r3.w, cb1[32].xyzx, -r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r7.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 213: add r3.w, r3.w, l(0x3dcccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 214: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 215: add r3.w, -r3.w, l(0x3f000000)
    arithmetic = asfloat((r3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 216: mad r3.w, -|r3.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r3.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 217: dp3 r4.z, cb1[31].yzwy, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r4.z = asuint(arithmetic).z;
    // DXBC 218: min r4.z, r4.z, l(0x00000000)
    arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 219: add r4.z, r4.z, l(0x3f800000)
    arithmetic = asfloat(r4.zzzz) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.z = asuint(arithmetic).z;
    // DXBC 220: mul r4.z, r4.z, r4.z
    arithmetic = asfloat(r4.zzzz) * asfloat(r4.zzzz);
    r4.z = asuint(arithmetic).z;
    // DXBC 221: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 222: mul r3.w, r4.z, r3.w
    arithmetic = asfloat(r4.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 223: mad r2.w, -r4.x, r2.w, cb1[3].w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r2.w = asuint(arithmetic).w;
    // DXBC 224: add r2.w, r2.w, l(0xbd4ccccd)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r2.w = asuint(arithmetic).w;
    // DXBC 225: mad_sat r2.w, r2.w, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r2.wwww), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r2.w = asuint(arithmetic).w;
    // DXBC 226: add r4.x, r4.y, l(0xbf028f5c)
    arithmetic = asfloat(r4.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r4.x = asuint(arithmetic).x;
    // DXBC 227: max r4.x, r4.x, l(0x00000000)
    arithmetic = max(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 228: add r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) + asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 229: mul r2.w, r2.w, r4.x
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 230: mul r2.w, r3.w, r2.w
    arithmetic = asfloat(r3.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 231: mad r1.x, r1.x, r1.z, l(0x3f800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 232: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 233: mad r3.xyz, r1.xxxx, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 234: ge r1.z, r4.y, l(0x3f028f5c)
    r1.z = ((uint4(asfloat(r4.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).z;
    // DXBC 235: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 236: add r4.xz, -cb1[30].xxyx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r4.xz = asuint(arithmetic).xz;
    // DXBC 237: ge r2.w, r2.w, r4.x
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(r4.xxxx)) * 0xffffffffu)).w;
    // DXBC 238: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 239: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 240: add r3.xyz, -r5.xyzx, r3.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 241: mad r3.xyz, r1.zzzz, r3.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xyzx), asfloat(r5.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 242: dp3 r1.z, cb1[32].xyzx, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 243: add r1.z, -|r1.z|, l(0x3f800000)
    arithmetic = asfloat(((r1.zzzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 244: add_sat r1.z, r1.z, r1.z
    arithmetic = saturate(asfloat(r1.zzzz) + asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 245: min r2.w, r4.y, l(0x3efae148)
    arithmetic = min(asfloat(r4.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 246: mad r2.w, r2.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 247: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 248: add r0.xyz, r0.xyzx, -r2.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 249: mad r0.xyz, r1.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 250: ge r1.x, l(0x3efae148), r4.y
    r1.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r4.yyyy)) * 0xffffffffu)).x;
    // DXBC 251: ge r1.z, r1.z, r4.z
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(r4.zzzz)) * 0xffffffffu)).z;
    // DXBC 252: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 253: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 254: mul r1.x, r1.x, cb1[30].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.x = asuint(arithmetic).x;
    // DXBC 255: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 256: mad r0.xyz, r1.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 257: add r2.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 258: mad r1.xyz, r1.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 259: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 260: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 261: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 262: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 263: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 264: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 265: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 266: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 267: mul r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 268: add r1.xyz, -r0.xyzx, cb1[50].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_FadeColor.x), asuint(_FadeColor.y), asuint(_FadeColor.z), asuint(_FadeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 269: mad r0.xyz, cb1[50].wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 270: mul o0.w, r0.w, cb1[51].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 271: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 272: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 273: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 274: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 275: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 276: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 277: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 278: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 279: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 280: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 281: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 282: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 283: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 284: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 285: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 286: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 287: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 288: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 289: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 290: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 291: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 292: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 293: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 294: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 295: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 296: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 297: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 298: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 299: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 300: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 301: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 302: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 303: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 304: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 305: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 306: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 307: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 308: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 309: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 310: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 311: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 312: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 313: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 314: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 315: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 316: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 317: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 318: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 319: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 320: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 321: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 322: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 323: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 324: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 325: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 326: endif
    }
    // DXBC 327: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 328: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 329: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 330: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 331: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 6
// Native vertex blob 24, parameter blob 23, DXBC SHA256 71f60979b81e0cc3e4c67b5d4398f41d559497ca1cf6d2efec46d00625b92ad1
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
    // DXBC 4: dp3 r0.y, r0.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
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
    // DXBC 9: dp3 r0.z, r1.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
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
    // DXBC 19: dp3 r0.x, r2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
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
    // DXBC 27: mul r0.z, r0.z, v3.x
    arithmetic = asfloat(r0.zzzz) * asfloat(v3.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 28: mul r0.z, r0.z, cb2[44].y
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth)));
    r0.z = asuint(arithmetic).z;
    // DXBC 29: mul r1.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 30: mad r1.xyz, cb1[0].xyzx, v0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mad r1.xyz, cb1[2].xyzx, v0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: add r1.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mad r1.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: add r1.xyzw, r1.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: mad o0.xy, r0.xyxx, r0.zzzz, r1.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(r0.zzzz), asfloat(r1.xyxx));
    o0.xy = asuint(arithmetic).xy;
    // DXBC 38: add r0.x, -v3.y, l(0x3f800000)
    arithmetic = asfloat((v3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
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
    // DXBC 43: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 25, parameter blob 2, DXBC SHA256 9e8bc0f3a8390da0726340d544bf8e20316f92cd0f2ac5dc36525d11fcd250df
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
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
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 8
// Native vertex blob 27, parameter blob 26, DXBC SHA256 0b6174544fc45a23a8903d0651b05fc429809adfae9e75a6b1e49e74d4092fc3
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
    v2.xyz = asuint(input.normal0);
    v3.xyzw = asuint(input.color0);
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
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 10: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 11: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord7.xyz = asfloat(o2).xyz;
    result.texcoord8.xyzw = asfloat(o3).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 9
// Native fragment blob 30, parameter blob 28, DXBC SHA256 c9c71c818febfa375067a180af4660112202575ed241dcfde0bb4a5115446c16
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul o0.xyz, r0.xyzx, cb1[11].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 3: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 10
// Native fragment blob 31, parameter blob 29, DXBC SHA256 2273953c33221f1e8910bbb4ad7e059ca46782004cd0e17a2a29b7c8d34b6a84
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    // DXBC 0: add r0.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: min r2.xyz, r1.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r1.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 3: max r1.xyz, r1.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r1.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r1.xyz, r1.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: mul r1.xyz, r1.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: add r2.xyz, -r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mad r0.xyz, r2.xxxx, r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r0.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 9: sample_b r3.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mul r3.xyz, r3.xyzx, cb1[11].xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o0.w, r3.w
    o0.w = (r3.wwww).w;
    // DXBC 12: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: add r3.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mad r3.xyz, r1.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: add r3.xyz, cb1[19].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r2.xyw, r2.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 18: mul r0.xyz, r0.xyzx, r2.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r2.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: add r2.xyw, cb1[20].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 20: mad r1.xyw, r1.yyyy, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 21: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 22: add r1.xyw, cb1[21].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 23: mad r1.xyw, r2.zzzz, r1.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 24: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: add r1.xyw, cb1[22].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 26: mad r1.xyz, r1.zzzz, r1.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mul o0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 28: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 11
// Native vertex blob 32, parameter blob 2, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 12
// Native fragment blob 33, parameter blob 2, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
