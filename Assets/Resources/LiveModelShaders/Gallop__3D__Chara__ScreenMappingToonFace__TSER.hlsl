// Native source: Gallop/3D/Chara/ScreenMappingToonFace/TSER
// Asset path: assets/_gallop/resources/shader/3d/character/characterscreenmappingtoonfacetser.shader
// Native pathID: 5293640325525172643
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 176, 240
float4 _CharaColor;
// Native byte offsets: 368
float _CheekPretenseThreshold;
// Native byte offsets: 380
float _CylinderBlend;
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
// Native byte offsets: 320
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 336, 608
float4 _MaskColorB1;
// Native byte offsets: 352, 624
float4 _MaskColorB2;
// Native byte offsets: 304, 576
float4 _MaskColorG1;
// Native byte offsets: 320, 592
float4 _MaskColorG2;
// Native byte offsets: 272, 544
float4 _MaskColorR1;
// Native byte offsets: 288, 560
float4 _MaskColorR2;
// Native byte offsets: 704
float4 _MaskToonColorB1;
// Native byte offsets: 720
float4 _MaskToonColorB2;
// Native byte offsets: 672
float4 _MaskToonColorG1;
// Native byte offsets: 688
float4 _MaskToonColorG2;
// Native byte offsets: 640
float4 _MaskToonColorR1;
// Native byte offsets: 656
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 372
float _NosePretenseThreshold;
// Native byte offsets: 376
float _NoseVisibility;
// Native byte offsets: 432
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 752
float4 _OutlineColor;
// Native byte offsets: 736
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
// Native byte offsets: 828
float _ScreenMappingAppliesMouthShadow;
// Native byte offsets: 824
float _ScreenMappingAppliesNoseShadow;
// Native byte offsets: 804
float _ScreenMappingBlendMode;
// Native byte offsets: 784
float4 _ScreenMappingColor;
// Native byte offsets: 800
float _ScreenMappingColorPower;
// Native byte offsets: 816
float _ScreenMappingPatternInterval;
// Native byte offsets: 820
float _ScreenMappingPatternLength;
// Native byte offsets: 812
float _ScreenMappingPatternReverse;
// Native byte offsets: 808
float _ScreenMappingPatternType;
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
// Native byte offsets: 448
float _faceShadowAlpha;
// Native byte offsets: 464
float4 _faceShadowColor;
// Native byte offsets: 452
float _faceShadowEndY;
// Native byte offsets: 480
float4x4 _faceShadowHeadMat;
// Native byte offsets: 456
float _faceShadowLength;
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
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ProjectorTex;
Texture2D<float4> _ToonMap;
Texture2D<float4> _TripleMaskMap;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_ToonMap;
SamplerState sampler_TripleMaskMap;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 4d9bf2aa60ec74591fcb90b6fd6231ec0fa86068270f1644a3c61a1ca3a800e3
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
    // DXBC 36: add r2.xyz, r1.xyzx, -cb2[26].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 37: dp3 r0.w, cb2[24].yzwy, r2.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 38: mad r2.xyz, r0.wwww, cb2[24].yzwy, cb2[26].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 39: add r2.xyz, r1.xyzx, -r2.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 40: dp3 r0.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 41: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 42: mad r0.xyz, -r2.xyzx, r0.wwww, r0.xyzx
    arithmetic = mad(asfloat((r2.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 44: add r0.w, -cb2[23].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 45: mul r0.w, r0.w, v3.z
    arithmetic = asfloat(r0.wwww) * asfloat(v3.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 46: mad r0.xyz, r0.wwww, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 47: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 48: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 49: mul r2.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 50: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r2.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r2.xyxz));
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
    // DXBC 55: mul r0.xyzw, r1.yyyy, cb2[31].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_faceShadowHeadMat[0][1]), asuint(_faceShadowHeadMat[1][1]), asuint(_faceShadowHeadMat[2][1]), asuint(_faceShadowHeadMat[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 56: mad r0.xyzw, cb2[30].xyzw, r1.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(_faceShadowHeadMat[0][0]), asuint(_faceShadowHeadMat[1][0]), asuint(_faceShadowHeadMat[2][0]), asuint(_faceShadowHeadMat[3][0]))), asfloat(r1.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 57: mad r0.xyzw, cb2[32].xyzw, r1.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(_faceShadowHeadMat[0][2]), asuint(_faceShadowHeadMat[1][2]), asuint(_faceShadowHeadMat[2][2]), asuint(_faceShadowHeadMat[3][2]))), asfloat(r1.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 58: add o8.xyzw, r0.xyzw, cb2[33].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(_faceShadowHeadMat[0][3]), asuint(_faceShadowHeadMat[1][3]), asuint(_faceShadowHeadMat[2][3]), asuint(_faceShadowHeadMat[3][3])));
    o8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 59: ret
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
    result.texcoord9.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 7, parameter blob 5, DXBC SHA256 d030938db5b9cd337a2f7b592f62a24b1a3616799ccbe069ede5a6616f0b5327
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
    v8.xyzw = asuint(input.texcoord9.xyzw);
    // DXBC 0: mad r0.xy, -cb0[22].xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), v0.xyxx
    arithmetic = mad(asfloat((uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)) ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(v0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: div r0.z, cb0[22].x, cb0[22].y
    arithmetic = asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x))) / asfloat(uint4(asuint(_ScreenParams.y), asuint(_ScreenParams.y), asuint(_ScreenParams.y), asuint(_ScreenParams.y)));
    r0.z = asuint(arithmetic).z;
    // DXBC 2: mul r0.z, r0.z, l(0x3fe38e39)
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(0x3fe38e39u, 0x3fe38e39u, 0x3fe38e39u, 0x3fe38e39u));
    r0.z = asuint(arithmetic).z;
    // DXBC 3: mul r0.w, cb0[22].x, l(0x3a83126f)
    arithmetic = asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x))) * asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu));
    r0.w = asuint(arithmetic).w;
    // DXBC 4: div r0.z, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) / asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 5: mul r0.zw, r0.zzzz, cb1[51].xxxy
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternLength)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 6: div r0.xy, r0.xyxx, r0.zzzz
    arithmetic = asfloat(r0.xyxx) / asfloat(r0.zzzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 7: round_ni r0.xy, r0.xyxx
    arithmetic = floor(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 8: mul r1.xy, r0.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.zwzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad r1.xz, r0.xxyx, r0.zzzz, r1.xxxx
    arithmetic = mad(asfloat(r0.xxyx), asfloat(r0.zzzz), asfloat(r1.xxxx));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 10: ftoi r0.xy, r0.xyxx
    r0.xy = (asuint(int4(asfloat(r0.xyxx)))).xy;
    // DXBC 11: imax r0.xy, -r0.xyxx, r0.xyxx
    r0.xy = (asuint(max(asint((r0.xyxx ^ 0x80000000u)), asint(r0.xyxx)))).xy;
    // DXBC 12: iadd r0.x, r0.y, r0.x
    r0.x = ((r0.yyyy + r0.xxxx)).x;
    // DXBC 13: itof r0.x, r0.x
    arithmetic = float4(asint(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 14: mul r0.x, r0.x, l(0x3f000000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 15: mad r0.yz, cb0[22].xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000), r1.xxzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x))), asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)), asfloat(r1.xxzx));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 16: mad r1.xz, -r0.wwww, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), r0.yyzy
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat(r0.yyzy));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 17: mad r2.xy, r0.wwww, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), r0.yzyy
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(r0.yzyy));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 18: add r0.yz, -r0.yyzy, v0.xxyx
    arithmetic = asfloat((r0.yyzy ^ 0x80000000u)) + asfloat(v0.xxyx);
    r0.yz = asuint(arithmetic).yz;
    // DXBC 19: dp2 r0.y, r0.yzyy, r0.yzyy
    arithmetic = (dot((asfloat(r0.yzyy)).xy, (asfloat(r0.yzyy)).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 20: sqrt r0.y, r0.y
    arithmetic = sqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 21: ge r0.zw, r2.xxxy, v0.xxxy
    r0.zw = ((uint4(asfloat(r2.xxxy) >= asfloat(v0.xxxy)) * 0xffffffffu)).zw;
    // DXBC 22: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 23: ge r1.xz, v0.xxyx, r1.xxzx
    r1.xz = ((uint4(asfloat(v0.xxyx) >= asfloat(r1.xxzx)) * 0xffffffffu)).xz;
    // DXBC 24: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 25: mad r2.xy, -r1.xzxx, r0.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat((r1.xzxx ^ 0x80000000u)), asfloat(r0.zwzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 26: mul r2.zw, r0.zzzw, r1.xxxz
    arithmetic = asfloat(r0.zzzw) * asfloat(r1.xxxz);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 27: mul r1.w, r2.w, r2.z
    arithmetic = asfloat(r2.wwww) * asfloat(r2.zzzz);
    r1.w = asuint(arithmetic).w;
    // DXBC 28: mad r1.w, r2.x, r2.y, r1.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.w, r1.z, r0.w, -r1.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.wwww), asfloat((r1.wwww ^ 0x80000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: ge r3.xyzw, l(0x40d00000, 0x40b00000, 0x40900000, 0x40600000), cb1[50].zzzz
    r3.xyzw = ((uint4(asfloat(uint4(0x40d00000u, 0x40b00000u, 0x40900000u, 0x40600000u)) >= asfloat(uint4(asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType)))) * 0xffffffffu)).xyzw;
    // DXBC 31: and r3.xyzw, r3.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    r3.xyzw = ((r3.xyzw & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).xyzw;
    // DXBC 32: mad r0.w, r3.x, r0.w, r1.w
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.wwww), asfloat(r1.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 33: mad r0.z, r1.x, r0.z, -r0.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat((r0.wwww ^ 0x80000000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 34: mad r0.z, r3.y, r0.z, r0.w
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.zzzz), asfloat(r0.wwww));
    r0.z = asuint(arithmetic).z;
    // DXBC 35: mad r0.w, r2.z, r2.w, -r0.z
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.wwww), asfloat((r0.zzzz ^ 0x80000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 36: mad r0.z, r3.z, r0.w, r0.z
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 37: ge r0.w, r0.x, -r0.x
    r0.w = ((uint4(asfloat(r0.xxxx) >= asfloat((r0.xxxx ^ 0x80000000u))) * 0xffffffffu)).w;
    // DXBC 38: frc r0.x, |r0.x|
    arithmetic = frac(asfloat((r0.xxxx & 0x7fffffffu)));
    r0.x = asuint(arithmetic).x;
    // DXBC 39: movc r0.x, r0.w, r0.x, -r0.x
    r0.x = (LiveModelSelect(r0.wwww, r0.xxxx, (r0.xxxx ^ 0x80000000u))).x;
    // DXBC 40: add r0.w, r0.x, r0.x
    arithmetic = asfloat(r0.xxxx) + asfloat(r0.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 41: mul r0.x, r0.x, l(0xc0000000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 42: div_sat r1.x, r0.y, r1.y
    arithmetic = saturate(asfloat(r0.yyyy) / asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 43: ge r0.y, r1.y, r0.y
    r0.y = ((uint4(asfloat(r1.yyyy) >= asfloat(r0.yyyy)) * 0xffffffffu)).y;
    // DXBC 44: add r1.x, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mad r0.w, r0.w, -r1.x, r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r0.w = asuint(arithmetic).w;
    // DXBC 46: add r0.w, -r0.z, r0.w
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r0.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 47: mad r0.z, r3.w, r0.w, r0.z
    arithmetic = mad(asfloat(r3.wwww), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 48: add r0.w, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 49: ge r1.xyzw, l(0x40200000, 0x3fc00000, 0x3f000000, 0x3f000000), cb1[50].zzzw
    r1.xyzw = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternReverse)))) * 0xffffffffu)).xyzw;
    // DXBC 50: and r1.xyzw, r1.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    r1.xyzw = ((r1.xyzw & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).xyzw;
    // DXBC 51: mad r0.z, r1.x, r0.w, r0.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 52: and r0.x, r0.x, r0.y
    r0.x = ((r0.xxxx & r0.yyyy)).x;
    // DXBC 53: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 54: add r0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) + asfloat(r0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 55: add r0.x, -r0.z, r0.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 56: mad r0.x, r1.y, r0.x, r0.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 57: add r0.y, -r0.x, r0.y
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 58: mad r0.x, r1.z, r0.y, r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 59: add r0.y, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 60: add r0.x, -r0.y, r0.x
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 61: mad r0.x, r1.w, r0.x, r0.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 62: sample_b r1.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: mul r0.yzw, r1.xxyz, cb0[7].xxyz
    arithmetic = asfloat(r1.xxyz) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 64: mul r0.yzw, r0.yyzw, cb0[146].xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 65: add r1.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 66: add r1.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 67: mul r1.w, r1.w, cb1[27].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r1.w = asuint(arithmetic).w;
    // DXBC 68: itof r2.x, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.x = asuint(arithmetic).x;
    // DXBC 69: ge r2.x, r2.x, l(0x3f800000)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
    // DXBC 70: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 71: dp3 r2.y, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 72: rsq r2.y, r2.y
    arithmetic = rsqrt(asfloat(r2.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 73: dp3 r2.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 74: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 75: mul r3.xyz, r2.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mad r2.yzw, cb1[27].xxyz, r2.yyyy, -r3.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z))), asfloat(r2.yyyy), asfloat((r3.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 77: mad r2.xyz, r2.xxxx, r2.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzwy), asfloat(r3.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: dp3 r2.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 79: mul r3.x, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 80: min r3.x, r3.x, l(0x00000000)
    arithmetic = min(asfloat(r3.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 81: add r3.x, r3.x, l(0x3f000000)
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 82: dp2 r1.w, r1.wwww, r3.xxxx
    arithmetic = (dot((asfloat(r1.wwww)).xy, (asfloat(r3.xxxx)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 83: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 84: ge r3.x, l(0x3f000000), cb1[7].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 85: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 86: movc r3.xzw, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xxyz
    r3.xzw = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z)))).xzw;
    // DXBC 87: mul r3.xyzw, r1.wwww, r3.xyzw
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzw);
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 88: mad r1.xyz, r3.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mad r0.yzw, r0.yyzw, r1.xxyz, r3.xxzw
    arithmetic = mad(asfloat(r0.yyzw), asfloat(r1.xxyz), asfloat(r3.xxzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 90: add r1.xyz, -r0.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r3.xyz, -cb1[49].xyzx, cb1[50].xxxx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x)) ^ 0x80000000u)), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r1.xyz, -r1.xyzx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 93: mul r3.xyz, cb1[49].xyzx, cb1[50].xxxx
    arithmetic = asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))) * asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mad r3.xyz, r0.yzwy, r3.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.yzwy), asfloat(r3.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 95: ge r4.xyz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000), cb1[50].yyyy
    r4.xyz = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode)))) * 0xffffffffu)).xyz;
    // DXBC 96: and r4.xyz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r4.xyz = ((r4.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 97: mad r1.xyz, r4.xxxx, r3.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r4.xxxx), asfloat(r3.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mad r3.xyz, cb1[49].xyzx, cb1[50].xxxx, r0.yzwy
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(r0.yzwy));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 99: add r3.xyz, -r1.xyzx, r3.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r1.xyz, r4.yyyy, r3.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r3.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r3.xyz, cb1[49].xyzx, cb1[50].xxxx, -r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat((r1.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r1.xyz, r4.zzzz, r3.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r4.zzzz), asfloat(r3.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 103: add r1.xyz, -r0.yzwy, r1.xyzx
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mul r1.xyz, r1.xyzx, cb1[49].wwww
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad r1.xyz, r0.xxxx, r1.xyzx, r0.yzwy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(r0.yzwy));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 106: add r0.xyz, r0.yzwy, -r1.xyzx
    arithmetic = asfloat(r0.yzwy) + asfloat((r1.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 107: ge r0.w, l(0x3f000000), v3.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(v3.wwww)) * 0xffffffffu)).w;
    // DXBC 108: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 109: ge r3.xy, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), cb1[51].zwzz
    r3.xy = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingAppliesNoseShadow), asuint(_ScreenMappingAppliesMouthShadow), asuint(_ScreenMappingAppliesNoseShadow), asuint(_ScreenMappingAppliesNoseShadow)))) * 0xffffffffu)).xy;
    // DXBC 110: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 111: mul r0.w, r0.w, r3.y
    arithmetic = asfloat(r0.wwww) * asfloat(r3.yyyy);
    r0.w = asuint(arithmetic).w;
    // DXBC 112: sample_b r4.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 113: ge r3.y, l(0x3efae148), r4.y
    r3.y = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r4.yyyy)) * 0xffffffffu)).y;
    // DXBC 114: and r3.y, r3.y, l(0x3f800000)
    r3.y = ((r3.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 115: mad r0.w, r3.x, r3.y, r0.w
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r3.yyyy), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 116: min r0.w, r0.w, l(0x3f800000)
    arithmetic = min(asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 117: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 118: ge r0.w, l(0x3f000000), cb1[6].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 119: and r1.x, r0.w, l(0x3f800000)
    r1.x = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 120: movc r3.xzw, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xxyz
    r3.xzw = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z)))).xzw;
    // DXBC 121: mul r3.xzw, r1.wwww, r3.xxzw
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxzw);
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 122: mul r0.w, r1.w, r1.x
    arithmetic = asfloat(r1.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 123: add r1.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 124: mad r1.xyz, r0.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 125: sample_b r5.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 126: mul r5.xyz, r5.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 127: mov o0.w, r5.w
    o0.w = (r5.wwww).w;
    // DXBC 128: mad r1.xyz, r5.xyzx, r1.xyzx, r3.xzwx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r1.xyzx), asfloat(r3.xzwx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 129: add r3.xzw, r0.xxyz, -r1.xxyz
    arithmetic = asfloat(r0.xxyz) + asfloat((r1.xxyz ^ 0x80000000u));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 130: ge r0.w, l(0x00000000), cb1[4].x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 131: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 132: add r1.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 133: mad r4.w, r2.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 134: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 135: mad r1.w, -r4.x, r4.w, r1.w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r4.wwww), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 136: mad r4.x, -r4.x, r4.w, cb1[3].w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r4.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r4.x = asuint(arithmetic).x;
    // DXBC 137: add r4.x, r4.x, l(0xbd4ccccd)
    arithmetic = asfloat(r4.xxxx) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r4.x = asuint(arithmetic).x;
    // DXBC 138: mad_sat r4.x, r4.x, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r4.xxxx), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r4.x = asuint(arithmetic).x;
    // DXBC 139: div r1.w, r1.w, cb1[4].x
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.w = asuint(arithmetic).w;
    // DXBC 140: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 141: mad r0.w, r0.w, -r1.w, r1.w
    arithmetic = mad(asfloat(r0.wwww), asfloat((r1.wwww ^ 0x80000000u)), asfloat(r1.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 142: mad r5.xyz, r0.wwww, r3.xzwx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xzwx), asfloat(r1.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 143: mad r1.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 144: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 145: ge r4.w, l(0x80000000), cb1[11].x
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 146: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 147: ge r5.w, l(0x80000000), cb1[10].w
    r5.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 148: movc r5.w, r5.w, l(0x3f800000), l(0xbf800000)
    r5.w = (LiveModelSelect(r5.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 149: add r6.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 150: dp3 r6.w, r6.xyzx, r6.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(r6.xyzx)).xyz)).xxxx;
    r6.w = asuint(arithmetic).w;
    // DXBC 151: rsq r6.w, r6.w
    arithmetic = rsqrt(asfloat(r6.wwww));
    r6.w = asuint(arithmetic).w;
    // DXBC 152: mul r6.xyz, r6.wwww, r6.xyzx
    arithmetic = asfloat(r6.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 153: mov r7.x, cb0[64].x
    r7.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 154: mov r7.y, cb0[65].x
    r7.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 155: mov r7.z, cb0[66].x
    r7.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 156: mad r8.xyz, r7.xyzx, r5.wwww, -r6.xyzx
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r5.wwww), asfloat((r6.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 157: mad r8.xyz, |cb1[10].wwww|, r8.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r6.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 158: mov r9.x, cb0[64].y
    r9.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 159: mov r9.y, cb0[65].y
    r9.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 160: mov r9.z, cb0[66].y
    r9.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 161: mad r10.xyz, r9.xyzx, r4.wwww, -r8.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.wwww), asfloat((r8.xyzx ^ 0x80000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 162: mad r8.xyz, |cb1[11].xxxx|, r10.xyzx, r8.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r10.xyzx), asfloat(r8.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 163: dp3 r4.w, r8.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r8.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 164: max r5.w, r4.w, l(0x00000000)
    arithmetic = max(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 165: log r5.w, r5.w
    arithmetic = log2(asfloat(r5.wwww));
    r5.w = asuint(arithmetic).w;
    // DXBC 166: mul r1.w, r1.w, r5.w
    arithmetic = asfloat(r1.wwww) * asfloat(r5.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 167: exp r1.w, r1.w
    arithmetic = exp2(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 168: min r1.w, r1.w, l(0x3f800000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 169: sample_b r8.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 170: add r8.xyz, r8.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 171: itof r5.w, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r5.w = asuint(arithmetic).w;
    // DXBC 172: mad r8.xyz, r5.wwww, r8.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r5.wwww), asfloat(r8.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 173: mul r1.w, r1.w, r8.x
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 174: mul r10.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 175: mul r10.xyz, r1.wwww, r10.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 176: max r10.xyz, r10.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r10.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 177: add r5.xyz, r5.xyzx, r10.xyzx
    arithmetic = asfloat(r5.xyzx) + asfloat(r10.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 178: add r10.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 179: mad r10.xyz, r0.wwww, r10.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 180: add r10.xyz, -r5.xyzx, r10.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 181: sample_b r11.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r11.xyzw = asuint(arithmetic).xyzw;
    // DXBC 182: mul r11.xyz, r11.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r11.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 183: dp3 r0.w, r11.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 184: mad r5.xyz, r0.wwww, r10.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r10.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 185: add r8.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r8.xw = asuint(arithmetic).xw;
    // DXBC 186: mul r8.xw, r8.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r8.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r8.xw = asuint(arithmetic).xw;
    // DXBC 187: sample_b r10.xyzw, r8.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r8.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r10.xyzw = asuint(arithmetic).xyzw;
    // DXBC 188: mul r10.xyz, r5.xyzx, r10.xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(r10.xyzx);
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 189: mad r10.xyz, r10.xyzx, cb1[3].zzzz, -r5.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r5.xyzx ^ 0x80000000u)));
    r10.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mul r1.w, r8.y, cb1[3].y
    arithmetic = asfloat(r8.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.w = asuint(arithmetic).w;
    // DXBC 191: mad r5.xyz, r1.wwww, r10.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r10.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 192: add r1.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 193: add r1.w, -r4.w, r1.w
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 194: div r1.w, r1.w, cb1[8].y
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r1.w = asuint(arithmetic).w;
    // DXBC 195: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 196: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 197: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 198: mul r1.w, r1.w, cb1[9].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.w = asuint(arithmetic).w;
    // DXBC 199: mul r1.w, r8.z, r1.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 200: add r8.xyw, -cb1[2].xyxz, cb1[9].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.x), asuint(_RimColor.z)));
    r8.xyw = asuint(arithmetic).xyw;
    // DXBC 201: mad r8.xyw, cb1[10].yyyy, r8.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r8.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r8.xyw = asuint(arithmetic).xyw;
    // DXBC 202: mul r8.xyw, r1.wwww, r8.xyxw
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyxw);
    r8.xyw = asuint(arithmetic).xyw;
    // DXBC 203: add r1.w, r2.w, cb1[10].x
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.w = asuint(arithmetic).w;
    // DXBC 204: add r2.w, r2.w, cb1[13].w
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r2.w = asuint(arithmetic).w;
    // DXBC 205: add r1.w, r1.w, cb1[10].z
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.w = asuint(arithmetic).w;
    // DXBC 206: mul r8.xyw, r1.wwww, r8.xyxw
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyxw);
    r8.xyw = asuint(arithmetic).xyw;
    // DXBC 207: mad r5.xyz, r8.xywx, cb0[149].xyzx, r5.xyzx
    arithmetic = mad(asfloat(r8.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 208: ge r10.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r10.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 209: movc r10.xy, r10.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r10.xy = (LiveModelSelect(r10.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 210: mad r7.xyz, r7.xyzx, r10.xxxx, -r6.xyzx
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r10.xxxx), asfloat((r6.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 211: mad r6.xyz, |cb1[13].yyyy|, r7.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 212: mad r7.xyz, r9.xyzx, r10.yyyy, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r10.yyyy), asfloat((r6.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 213: mad r6.xyz, |cb1[13].zzzz|, r7.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 214: dp3 r1.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 215: add r4.w, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r4.w = asuint(arithmetic).w;
    // DXBC 216: add r1.w, -r1.w, r4.w
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(r4.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 217: div r1.w, r1.w, cb1[11].z
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r1.w = asuint(arithmetic).w;
    // DXBC 218: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 219: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 220: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 221: mul r1.w, r1.w, cb1[9].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.w = asuint(arithmetic).w;
    // DXBC 222: mul r1.w, r8.z, r1.w
    arithmetic = asfloat(r8.zzzz) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 223: add r6.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 224: mad r6.xyz, cb1[13].xxxx, r6.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r6.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 225: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 226: mul r6.xyz, r2.wwww, r6.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 227: mad r5.xyz, r6.xyzx, cb0[149].xyzx, r5.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 228: mul r6.xy, r8.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r6.xy = asuint(arithmetic).xy;
    // DXBC 229: add r1.w, r6.y, r6.x
    arithmetic = asfloat(r6.yyyy) + asfloat(r6.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 230: mad r1.w, r8.w, cb0[149].z, r1.w
    arithmetic = mad(asfloat(r8.wwww), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 231: ge r1.w, l(0x3727c5ac), r1.w
    r1.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).w;
    // DXBC 232: movc r6.xyz, r1.wwww, cb0[151].xyzx, cb0[152].xyzx
    r6.xyz = (LiveModelSelect(r1.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 233: add r6.xyz, -r5.xyzx, r6.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 234: mad r5.xyz, r0.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 235: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 236: mul r6.xyz, r2.yzxy, cb1[25].zxyz
    arithmetic = asfloat(r2.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 237: mad r6.xyz, cb1[25].yzxy, r2.zxyz, -r6.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r2.zxyz), asfloat((r6.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 238: dp3 r1.w, r6.xyzx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 239: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 240: movc r1.w, r1.w, l(0x3f800000), l(0xbf800000)
    r1.w = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 241: add r6.xyz, v5.yzxy, -cb1[26].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 242: mul r7.xyz, r6.xyzx, cb1[25].zxyz
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 243: mad r6.xyz, cb1[25].yzxy, r6.yzxy, -r7.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r6.yzxy), asfloat((r7.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 244: dp3 r2.w, r6.xyzx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 245: ge r2.w, r2.w, l(0x00000000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 246: movc r2.w, r2.w, l(0x3f800000), l(0xbf800000)
    r2.w = (LiveModelSelect(r2.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 247: mad r1.w, r2.w, r1.w, l(0x3f800000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 248: mul r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 249: mad r3.xzw, r1.wwww, r3.xxzw, r1.xxyz
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xxzw), asfloat(r1.xxyz));
    r3.xzw = asuint(arithmetic).xzw;
    // DXBC 250: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 251: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 252: add r1.xyz, -r5.xyzx, r3.xzwx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r3.xzwx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 253: dp3 r1.w, cb1[25].xyzx, -r2.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r2.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 254: add r1.w, r1.w, l(0x3dcccccd)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r1.w = asuint(arithmetic).w;
    // DXBC 255: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 256: add r1.w, -r1.w, l(0x3f000000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 257: mad r1.w, -|r1.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r1.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 258: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 259: dp3 r2.w, cb1[24].yzwy, r2.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 260: dp3 r2.x, cb1[25].xyzx, r2.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 261: add r2.x, -|r2.x|, l(0x3f800000)
    arithmetic = asfloat(((r2.xxxx & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 262: add_sat r2.x, r2.x, r2.x
    arithmetic = saturate(asfloat(r2.xxxx) + asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 263: min r2.y, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 264: add r2.y, r2.y, l(0x3f800000)
    arithmetic = asfloat(r2.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.y = asuint(arithmetic).y;
    // DXBC 265: mul r2.y, r2.y, r2.y
    arithmetic = asfloat(r2.yyyy) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 266: mul r1.w, r1.w, r2.y
    arithmetic = asfloat(r1.wwww) * asfloat(r2.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 267: add r2.y, r4.y, l(0xbf028f5c)
    arithmetic = asfloat(r4.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r2.y = asuint(arithmetic).y;
    // DXBC 268: max r2.y, r2.y, l(0x00000000)
    arithmetic = max(asfloat(r2.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 269: add r2.y, r2.y, r2.y
    arithmetic = asfloat(r2.yyyy) + asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 270: mul r2.y, r4.x, r2.y
    arithmetic = asfloat(r4.xxxx) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 271: mul r1.w, r1.w, r2.y
    arithmetic = asfloat(r1.wwww) * asfloat(r2.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 272: add r2.yz, -cb1[23].xxyx, l(0x00000000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 273: ge r1.w, r1.w, r2.y
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r2.yyyy)) * 0xffffffffu)).w;
    // DXBC 274: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 275: ge r2.y, r4.y, l(0x3f028f5c)
    r2.y = ((uint4(asfloat(r4.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).y;
    // DXBC 276: and r2.y, r2.y, l(0x3f800000)
    r2.y = ((r2.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 277: mul r1.w, r1.w, r2.y
    arithmetic = asfloat(r1.wwww) * asfloat(r2.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 278: mad r1.xyz, r1.wwww, r1.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r5.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 279: add r0.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 280: min r1.w, r4.y, l(0x3efae148)
    arithmetic = min(asfloat(r4.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 281: mad r1.w, r1.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 282: mul r1.w, r2.x, r1.w
    arithmetic = asfloat(r2.xxxx) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 283: ge r1.w, r1.w, r2.z
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r2.zzzz)) * 0xffffffffu)).w;
    // DXBC 284: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 285: mul r1.w, r3.y, r1.w
    arithmetic = asfloat(r3.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 286: mul r1.w, r1.w, cb1[23].z
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.w = asuint(arithmetic).w;
    // DXBC 287: mad r0.xyz, r1.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 288: sample_b r1.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 289: mul r1.xyz, r1.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 290: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 291: mul r2.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 292: mad r0.xyz, r0.xyzx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 293: add r0.w, v8.y, -cb1[28].y
    arithmetic = asfloat(v8.yyyy) + asfloat((uint4(asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 294: div_sat r0.w, r0.w, cb1[28].z
    arithmetic = saturate(asfloat(r0.wwww) / asfloat(uint4(asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength))));
    r0.w = asuint(arithmetic).w;
    // DXBC 295: mad r1.x, -r0.w, cb1[28].x, l(0x3f800000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 296: mul r0.w, r0.w, cb1[28].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha)));
    r0.w = asuint(arithmetic).w;
    // DXBC 297: mul r0.w, r0.w, r4.z
    arithmetic = asfloat(r0.wwww) * asfloat(r4.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 298: mul r1.yzw, r0.xxyz, r0.wwww
    arithmetic = asfloat(r0.xxyz) * asfloat(r0.wwww);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 299: mul r0.w, r1.x, r4.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r4.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 300: add r1.x, -r4.z, l(0x3f800000)
    arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 301: mul r2.xyz, r0.xyzx, r0.wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(r0.wwww);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 302: mad r0.xyz, r1.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 303: mad r0.xyz, r1.yzwy, cb1[29].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.yzwy), asfloat(uint4(asuint(_faceShadowColor.x), asuint(_faceShadowColor.y), asuint(_faceShadowColor.z), asuint(_faceShadowColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 304: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 305: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 306: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 307: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 308: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 309: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 310: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 311: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 312: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 11, parameter blob 6, DXBC SHA256 dd78a70079fb8ce45de6eb5ad5f8f642f8b3f0968c2376d040ae3c36966bc5f0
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
    v8.xyzw = asuint(input.texcoord9.xyzw);
    // DXBC 0: mad r0.xy, -cb0[22].xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), v0.xyxx
    arithmetic = mad(asfloat((uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)) ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(v0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: div r0.z, cb0[22].x, cb0[22].y
    arithmetic = asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x))) / asfloat(uint4(asuint(_ScreenParams.y), asuint(_ScreenParams.y), asuint(_ScreenParams.y), asuint(_ScreenParams.y)));
    r0.z = asuint(arithmetic).z;
    // DXBC 2: mul r0.z, r0.z, l(0x3fe38e39)
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(0x3fe38e39u, 0x3fe38e39u, 0x3fe38e39u, 0x3fe38e39u));
    r0.z = asuint(arithmetic).z;
    // DXBC 3: mul r0.w, cb0[22].x, l(0x3a83126f)
    arithmetic = asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.x))) * asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu));
    r0.w = asuint(arithmetic).w;
    // DXBC 4: div r0.z, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) / asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 5: mul r0.zw, r0.zzzz, cb1[51].xxxy
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternInterval), asuint(_ScreenMappingPatternLength)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 6: div r0.xy, r0.xyxx, r0.zzzz
    arithmetic = asfloat(r0.xyxx) / asfloat(r0.zzzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 7: round_ni r0.xy, r0.xyxx
    arithmetic = floor(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 8: mul r1.xy, r0.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.zwzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad r1.xz, r0.xxyx, r0.zzzz, r1.xxxx
    arithmetic = mad(asfloat(r0.xxyx), asfloat(r0.zzzz), asfloat(r1.xxxx));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 10: ftoi r0.xy, r0.xyxx
    r0.xy = (asuint(int4(asfloat(r0.xyxx)))).xy;
    // DXBC 11: imax r0.xy, -r0.xyxx, r0.xyxx
    r0.xy = (asuint(max(asint((r0.xyxx ^ 0x80000000u)), asint(r0.xyxx)))).xy;
    // DXBC 12: iadd r0.x, r0.y, r0.x
    r0.x = ((r0.yyyy + r0.xxxx)).x;
    // DXBC 13: itof r0.x, r0.x
    arithmetic = float4(asint(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 14: mul r0.x, r0.x, l(0x3f000000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 15: mad r0.yz, cb0[22].xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000), r1.xxzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x))), asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)), asfloat(r1.xxzx));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 16: mad r1.xz, -r0.wwww, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), r0.yyzy
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat(r0.yyzy));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 17: mad r2.xy, r0.wwww, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), r0.yzyy
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(r0.yzyy));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 18: add r0.yz, -r0.yyzy, v0.xxyx
    arithmetic = asfloat((r0.yyzy ^ 0x80000000u)) + asfloat(v0.xxyx);
    r0.yz = asuint(arithmetic).yz;
    // DXBC 19: dp2 r0.y, r0.yzyy, r0.yzyy
    arithmetic = (dot((asfloat(r0.yzyy)).xy, (asfloat(r0.yzyy)).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 20: sqrt r0.y, r0.y
    arithmetic = sqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 21: ge r0.zw, r2.xxxy, v0.xxxy
    r0.zw = ((uint4(asfloat(r2.xxxy) >= asfloat(v0.xxxy)) * 0xffffffffu)).zw;
    // DXBC 22: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 23: ge r1.xz, v0.xxyx, r1.xxzx
    r1.xz = ((uint4(asfloat(v0.xxyx) >= asfloat(r1.xxzx)) * 0xffffffffu)).xz;
    // DXBC 24: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 25: mad r2.xy, -r1.xzxx, r0.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat((r1.xzxx ^ 0x80000000u)), asfloat(r0.zwzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 26: mul r2.zw, r0.zzzw, r1.xxxz
    arithmetic = asfloat(r0.zzzw) * asfloat(r1.xxxz);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 27: mul r1.w, r2.w, r2.z
    arithmetic = asfloat(r2.wwww) * asfloat(r2.zzzz);
    r1.w = asuint(arithmetic).w;
    // DXBC 28: mad r1.w, r2.x, r2.y, r1.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.w, r1.z, r0.w, -r1.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.wwww), asfloat((r1.wwww ^ 0x80000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: ge r3.xyzw, l(0x40d00000, 0x40b00000, 0x40900000, 0x40600000), cb1[50].zzzz
    r3.xyzw = ((uint4(asfloat(uint4(0x40d00000u, 0x40b00000u, 0x40900000u, 0x40600000u)) >= asfloat(uint4(asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType)))) * 0xffffffffu)).xyzw;
    // DXBC 31: and r3.xyzw, r3.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    r3.xyzw = ((r3.xyzw & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).xyzw;
    // DXBC 32: mad r0.w, r3.x, r0.w, r1.w
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.wwww), asfloat(r1.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 33: mad r0.z, r1.x, r0.z, -r0.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat((r0.wwww ^ 0x80000000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 34: mad r0.z, r3.y, r0.z, r0.w
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.zzzz), asfloat(r0.wwww));
    r0.z = asuint(arithmetic).z;
    // DXBC 35: mad r0.w, r2.z, r2.w, -r0.z
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.wwww), asfloat((r0.zzzz ^ 0x80000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 36: mad r0.z, r3.z, r0.w, r0.z
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 37: ge r0.w, r0.x, -r0.x
    r0.w = ((uint4(asfloat(r0.xxxx) >= asfloat((r0.xxxx ^ 0x80000000u))) * 0xffffffffu)).w;
    // DXBC 38: frc r0.x, |r0.x|
    arithmetic = frac(asfloat((r0.xxxx & 0x7fffffffu)));
    r0.x = asuint(arithmetic).x;
    // DXBC 39: movc r0.x, r0.w, r0.x, -r0.x
    r0.x = (LiveModelSelect(r0.wwww, r0.xxxx, (r0.xxxx ^ 0x80000000u))).x;
    // DXBC 40: add r0.w, r0.x, r0.x
    arithmetic = asfloat(r0.xxxx) + asfloat(r0.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 41: mul r0.x, r0.x, l(0xc0000000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 42: div_sat r1.x, r0.y, r1.y
    arithmetic = saturate(asfloat(r0.yyyy) / asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 43: ge r0.y, r1.y, r0.y
    r0.y = ((uint4(asfloat(r1.yyyy) >= asfloat(r0.yyyy)) * 0xffffffffu)).y;
    // DXBC 44: add r1.x, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mad r0.w, r0.w, -r1.x, r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r0.w = asuint(arithmetic).w;
    // DXBC 46: add r0.w, -r0.z, r0.w
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r0.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 47: mad r0.z, r3.w, r0.w, r0.z
    arithmetic = mad(asfloat(r3.wwww), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 48: add r0.w, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 49: ge r1.xyzw, l(0x40200000, 0x3fc00000, 0x3f000000, 0x3f000000), cb1[50].zzzw
    r1.xyzw = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternType), asuint(_ScreenMappingPatternReverse)))) * 0xffffffffu)).xyzw;
    // DXBC 50: and r1.xyzw, r1.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    r1.xyzw = ((r1.xyzw & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).xyzw;
    // DXBC 51: mad r0.z, r1.x, r0.w, r0.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.wwww), asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 52: and r0.x, r0.x, r0.y
    r0.x = ((r0.xxxx & r0.yyyy)).x;
    // DXBC 53: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 54: add r0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) + asfloat(r0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 55: add r0.x, -r0.z, r0.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 56: mad r0.x, r1.y, r0.x, r0.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 57: add r0.y, -r0.x, r0.y
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 58: mad r0.x, r1.z, r0.y, r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 59: add r0.y, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 60: add r0.x, -r0.y, r0.x
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 61: mad r0.x, r1.w, r0.x, r0.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 62: sample_b r1.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: add r0.yzw, cb1[40].xxyz, l(0x00000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z))) + asfloat(uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 64: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 65: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 66: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 67: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 69: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad r0.yzw, r3.xxxx, r0.yyzw, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.yyzw), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 72: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 73: add r1.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r1.xyz, r2.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 76: add r1.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r1.xyz, r3.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 79: add r1.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r1.xyz, r2.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 82: add r1.xyz, cb1[44].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 83: mad r1.xyz, r3.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 84: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 85: add r1.xyz, cb1[45].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 86: mad r1.xyz, r2.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mul r0.yzw, r0.yyzw, r1.xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 88: mul r0.yzw, r0.yyzw, cb0[7].xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 89: mul r0.yzw, r0.yyzw, cb0[146].xxyz
    arithmetic = asfloat(r0.yyzw) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 90: add r1.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 91: add r1.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 92: mul r1.w, r1.w, cb1[27].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r1.w = asuint(arithmetic).w;
    // DXBC 93: itof r2.w, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.w = asuint(arithmetic).w;
    // DXBC 94: ge r2.w, r2.w, l(0x3f800000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 95: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 96: dp3 r3.w, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 97: rsq r3.w, r3.w
    arithmetic = rsqrt(asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 98: dp3 r4.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 99: rsq r4.x, r4.x
    arithmetic = rsqrt(asfloat(r4.xxxx));
    r4.x = asuint(arithmetic).x;
    // DXBC 100: mul r4.xyz, r4.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r5.xyz, cb1[27].xyzx, r3.wwww, -r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r3.wwww), asfloat((r4.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r4.xyz, r2.wwww, r5.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r5.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 103: dp3 r2.w, v4.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 104: mul r3.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 105: min r3.w, r3.w, l(0x00000000)
    arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 106: add r3.w, r3.w, l(0x3f000000)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 107: dp2 r1.w, r1.wwww, r3.wwww
    arithmetic = (dot((asfloat(r1.wwww)).xy, (asfloat(r3.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 108: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 109: ge r3.w, l(0x3f000000), cb1[7].w
    r3.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 110: and r4.w, r3.w, l(0x3f800000)
    r4.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 111: movc r5.xyz, r3.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r5.xyz = (LiveModelSelect(r3.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 112: mul r5.xyz, r1.wwww, r5.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 113: mul r3.w, r1.w, r4.w
    arithmetic = asfloat(r1.wwww) * asfloat(r4.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 114: mad r1.xyz, r3.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 115: mad r0.yzw, r0.yyzw, r1.xxyz, r5.xxyz
    arithmetic = mad(asfloat(r0.yyzw), asfloat(r1.xxyz), asfloat(r5.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 116: add r1.xyz, -r0.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 117: mad r5.xyz, -cb1[49].xyzx, cb1[50].xxxx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x)) ^ 0x80000000u)), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 118: mad r1.xyz, -r1.xyzx, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 119: mul r5.xyz, cb1[49].xyzx, cb1[50].xxxx
    arithmetic = asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))) * asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 120: mad r5.xyz, r0.yzwy, r5.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.yzwy), asfloat(r5.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 121: ge r6.xyz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000), cb1[50].yyyy
    r6.xyz = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode)))) * 0xffffffffu)).xyz;
    // DXBC 122: and r6.xyz, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r6.xyz = ((r6.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 123: mad r1.xyz, r6.xxxx, r5.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r6.xxxx), asfloat(r5.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 124: mad r5.xyz, cb1[49].xyzx, cb1[50].xxxx, r0.yzwy
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(r0.yzwy));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 125: add r5.xyz, -r1.xyzx, r5.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 126: mad r1.xyz, r6.yyyy, r5.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r6.yyyy), asfloat(r5.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 127: mad r5.xyz, cb1[49].xyzx, cb1[50].xxxx, -r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat((r1.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 128: mad r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r6.zzzz), asfloat(r5.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 129: add r1.xyz, -r0.yzwy, r1.xyzx
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mul r1.xyz, r1.xyzx, cb1[49].wwww
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r1.xyz, r0.xxxx, r1.xyzx, r0.yzwy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(r0.yzwy));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 132: add r0.xyz, r0.yzwy, -r1.xyzx
    arithmetic = asfloat(r0.yzwy) + asfloat((r1.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 133: ge r0.w, l(0x3f000000), v3.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(v3.wwww)) * 0xffffffffu)).w;
    // DXBC 134: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 135: ge r5.xy, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), cb1[51].zwzz
    r5.xy = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingAppliesNoseShadow), asuint(_ScreenMappingAppliesMouthShadow), asuint(_ScreenMappingAppliesNoseShadow), asuint(_ScreenMappingAppliesNoseShadow)))) * 0xffffffffu)).xy;
    // DXBC 136: and r5.xy, r5.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r5.xy = ((r5.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 137: mul r0.w, r0.w, r5.y
    arithmetic = asfloat(r0.wwww) * asfloat(r5.yyyy);
    r0.w = asuint(arithmetic).w;
    // DXBC 138: sample_b r6.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r6.xyzw = asuint(arithmetic).xyzw;
    // DXBC 139: ge r3.w, l(0x3efae148), r6.y
    r3.w = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r6.yyyy)) * 0xffffffffu)).w;
    // DXBC 140: and r3.w, r3.w, l(0x3f800000)
    r3.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 141: mad r0.w, r5.x, r3.w, r0.w
    arithmetic = mad(asfloat(r5.xxxx), asfloat(r3.wwww), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 142: min r0.w, r0.w, l(0x3f800000)
    arithmetic = min(asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 143: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 144: add r1.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 145: mad r1.xyz, r2.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 146: add r5.xyz, cb1[34].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 147: mad r5.xyz, r3.xxxx, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 148: sample_b r7.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r7.xyzw = asuint(arithmetic).xyzw;
    // DXBC 149: mul r5.xyz, r5.xyzx, r7.xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(r7.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 150: mov o0.w, r7.w
    o0.w = (r7.wwww).w;
    // DXBC 151: mul r1.xyz, r1.xyzx, r5.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 152: add r5.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 153: mad r5.xyz, r3.yyyy, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 154: mul r1.xyz, r1.xyzx, r5.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 155: add r5.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 156: mad r5.xyz, r2.yyyy, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 157: mul r1.xyz, r1.xyzx, r5.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r5.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 159: mad r3.xyz, r3.zzzz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 160: mul r1.xyz, r1.xyzx, r3.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r3.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 161: add r3.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 162: mad r2.xyz, r2.zzzz, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 163: mul r1.xyz, r1.xyzx, r2.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 164: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 165: ge r0.w, l(0x3f000000), cb1[6].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 166: and r2.x, r0.w, l(0x3f800000)
    r2.x = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 167: movc r3.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r3.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 168: mul r3.xyz, r1.wwww, r3.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mul r0.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 170: add r2.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 171: mad r2.xyz, r0.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 172: mad r1.xyz, r1.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 173: add r2.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 174: ge r0.w, l(0x00000000), cb1[4].x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 175: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 176: add r1.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 177: mad r3.x, r2.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 178: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 179: mad r1.w, -r6.x, r3.x, r1.w
    arithmetic = mad(asfloat((r6.xxxx ^ 0x80000000u)), asfloat(r3.xxxx), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 180: mad r3.x, -r6.x, r3.x, cb1[3].w
    arithmetic = mad(asfloat((r6.xxxx ^ 0x80000000u)), asfloat(r3.xxxx), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r3.x = asuint(arithmetic).x;
    // DXBC 181: add r3.x, r3.x, l(0xbd4ccccd)
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r3.x = asuint(arithmetic).x;
    // DXBC 182: mad_sat r3.x, r3.x, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r3.xxxx), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r3.x = asuint(arithmetic).x;
    // DXBC 183: div r1.w, r1.w, cb1[4].x
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.w = asuint(arithmetic).w;
    // DXBC 184: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 185: mad r0.w, r0.w, -r1.w, r1.w
    arithmetic = mad(asfloat(r0.wwww), asfloat((r1.wwww ^ 0x80000000u)), asfloat(r1.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 186: mad r5.xyz, r0.wwww, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 187: mad r1.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 188: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 189: ge r3.y, l(0x80000000), cb1[11].x
    r3.y = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).y;
    // DXBC 190: ge r3.z, l(0x80000000), cb1[10].w
    r3.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).z;
    // DXBC 191: movc r3.yz, r3.yyzy, l(0x00000000,0x3f800000,0x3f800000,0x00000000), l(0x00000000,0xbf800000,0xbf800000,0x00000000)
    r3.yz = (LiveModelSelect(r3.yyzy, uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u), uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u))).yz;
    // DXBC 192: add r7.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 193: dp3 r4.w, r7.xyzx, r7.xyzx
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 194: rsq r4.w, r4.w
    arithmetic = rsqrt(asfloat(r4.wwww));
    r4.w = asuint(arithmetic).w;
    // DXBC 195: mul r7.xyz, r4.wwww, r7.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 196: mov r8.x, cb0[64].x
    r8.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 197: mov r8.y, cb0[65].x
    r8.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 198: mov r8.z, cb0[66].x
    r8.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 199: mad r9.xyz, r8.xyzx, r3.zzzz, -r7.xyzx
    arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.zzzz), asfloat((r7.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 200: mad r9.xyz, |cb1[10].wwww|, r9.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r7.xyzx));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 201: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 202: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 203: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 204: mad r11.xyz, r10.xyzx, r3.yyyy, -r9.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r3.yyyy), asfloat((r9.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 205: mad r9.xyz, |cb1[11].xxxx|, r11.xyzx, r9.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r9.xyzx));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 206: dp3 r3.y, r9.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r9.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r3.y = asuint(arithmetic).y;
    // DXBC 207: max r3.z, r3.y, l(0x00000000)
    arithmetic = max(asfloat(r3.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 208: log r3.z, r3.z
    arithmetic = log2(asfloat(r3.zzzz));
    r3.z = asuint(arithmetic).z;
    // DXBC 209: mul r1.w, r1.w, r3.z
    arithmetic = asfloat(r1.wwww) * asfloat(r3.zzzz);
    r1.w = asuint(arithmetic).w;
    // DXBC 210: exp r1.w, r1.w
    arithmetic = exp2(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 211: min r1.w, r1.w, l(0x3f800000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 212: sample_b r9.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r9.xyzw = asuint(arithmetic).xyzw;
    // DXBC 213: add r9.xyz, r9.xyzx, l(0x80000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0x80000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 214: itof r3.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r3.z = asuint(arithmetic).z;
    // DXBC 215: mad r9.xyz, r3.zzzz, r9.xyzx, l(0x00000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r9.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 216: mul r1.w, r1.w, r9.x
    arithmetic = asfloat(r1.wwww) * asfloat(r9.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 217: mul r11.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 218: mul r11.xyz, r1.wwww, r11.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r11.xyzx);
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 219: max r11.xyz, r11.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r11.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 220: add r5.xyz, r5.xyzx, r11.xyzx
    arithmetic = asfloat(r5.xyzx) + asfloat(r11.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 221: add r11.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 222: mad r11.xyz, r0.wwww, r11.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r11.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 223: add r11.xyz, -r5.xyzx, r11.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r11.xyzx);
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 224: sample_b r12.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r12.xyzw = asuint(arithmetic).xyzw;
    // DXBC 225: mul r12.xyz, r12.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r12.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 226: dp3 r0.w, r12.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r12.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 227: mad r5.xyz, r0.wwww, r11.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r11.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 228: add r6.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r6.xw = asuint(arithmetic).xw;
    // DXBC 229: mul r6.xw, r6.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r6.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r6.xw = asuint(arithmetic).xw;
    // DXBC 230: sample_b r11.xyzw, r6.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r6.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r11.xyzw = asuint(arithmetic).xyzw;
    // DXBC 231: mul r11.xyz, r5.xyzx, r11.xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(r11.xyzx);
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 232: mad r11.xyz, r11.xyzx, cb1[3].zzzz, -r5.xyzx
    arithmetic = mad(asfloat(r11.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r5.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 233: mul r1.w, r9.y, cb1[3].y
    arithmetic = asfloat(r9.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.w = asuint(arithmetic).w;
    // DXBC 234: mad r5.xyz, r1.wwww, r11.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r11.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 235: add r1.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 236: add r1.w, -r3.y, r1.w
    arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 237: div r1.w, r1.w, cb1[8].y
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r1.w = asuint(arithmetic).w;
    // DXBC 238: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 239: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 240: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 241: mul r1.w, r1.w, cb1[9].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.w = asuint(arithmetic).w;
    // DXBC 242: mul r1.w, r9.z, r1.w
    arithmetic = asfloat(r9.zzzz) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 243: add r9.xyw, -cb1[2].xyxz, cb1[9].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.x), asuint(_RimColor.z)));
    r9.xyw = asuint(arithmetic).xyw;
    // DXBC 244: mad r9.xyw, cb1[10].yyyy, r9.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r9.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r9.xyw = asuint(arithmetic).xyw;
    // DXBC 245: mul r9.xyw, r1.wwww, r9.xyxw
    arithmetic = asfloat(r1.wwww) * asfloat(r9.xyxw);
    r9.xyw = asuint(arithmetic).xyw;
    // DXBC 246: add r1.w, r2.w, cb1[10].x
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.w = asuint(arithmetic).w;
    // DXBC 247: add r2.w, r2.w, cb1[13].w
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r2.w = asuint(arithmetic).w;
    // DXBC 248: add r1.w, r1.w, cb1[10].z
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.w = asuint(arithmetic).w;
    // DXBC 249: mul r9.xyw, r1.wwww, r9.xyxw
    arithmetic = asfloat(r1.wwww) * asfloat(r9.xyxw);
    r9.xyw = asuint(arithmetic).xyw;
    // DXBC 250: mad r5.xyz, r9.xywx, cb0[149].xyzx, r5.xyzx
    arithmetic = mad(asfloat(r9.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 251: ge r3.yz, l(0x00000000, 0x80000000, 0x80000000, 0x00000000), cb1[13].yyzy
    r3.yz = ((uint4(asfloat(uint4(0x00000000u, 0x80000000u, 0x80000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).yz;
    // DXBC 252: movc r3.yz, r3.yyzy, l(0x00000000,0x3f800000,0x3f800000,0x00000000), l(0x00000000,0xbf800000,0xbf800000,0x00000000)
    r3.yz = (LiveModelSelect(r3.yyzy, uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u), uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u))).yz;
    // DXBC 253: mad r8.xyz, r8.xyzx, r3.yyyy, -r7.xyzx
    arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.yyyy), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 254: mad r7.xyz, |cb1[13].yyyy|, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 255: mad r8.xyz, r10.xyzx, r3.zzzz, -r7.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r3.zzzz), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 256: mad r7.xyz, |cb1[13].zzzz|, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 257: dp3 r1.w, r7.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 258: add r3.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r3.y = asuint(arithmetic).y;
    // DXBC 259: add r1.w, -r1.w, r3.y
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(r3.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 260: div r1.w, r1.w, cb1[11].z
    arithmetic = asfloat(r1.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r1.w = asuint(arithmetic).w;
    // DXBC 261: add_sat r1.w, r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 262: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 263: mul r1.w, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 264: mul r1.w, r1.w, cb1[9].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r1.w = asuint(arithmetic).w;
    // DXBC 265: mul r1.w, r9.z, r1.w
    arithmetic = asfloat(r9.zzzz) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 266: add r7.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 267: mad r7.xyz, cb1[13].xxxx, r7.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r7.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 268: mul r7.xyz, r1.wwww, r7.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 269: mul r7.xyz, r2.wwww, r7.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 270: mad r5.xyz, r7.xyzx, cb0[149].xyzx, r5.xyzx
    arithmetic = mad(asfloat(r7.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 271: mul r3.yz, r9.xxyx, cb0[149].xxyx
    arithmetic = asfloat(r9.xxyx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x)));
    r3.yz = asuint(arithmetic).yz;
    // DXBC 272: add r1.w, r3.z, r3.y
    arithmetic = asfloat(r3.zzzz) + asfloat(r3.yyyy);
    r1.w = asuint(arithmetic).w;
    // DXBC 273: mad r1.w, r9.w, cb0[149].z, r1.w
    arithmetic = mad(asfloat(r9.wwww), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 274: ge r1.w, l(0x3727c5ac), r1.w
    r1.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).w;
    // DXBC 275: movc r7.xyz, r1.wwww, cb0[151].xyzx, cb0[152].xyzx
    r7.xyz = (LiveModelSelect(r1.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 276: add r7.xyz, -r5.xyzx, r7.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 277: mad r5.xyz, r0.wwww, r7.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r7.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 278: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 279: mul r7.xyz, r4.yzxy, cb1[25].zxyz
    arithmetic = asfloat(r4.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 280: mad r7.xyz, cb1[25].yzxy, r4.zxyz, -r7.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r4.zxyz), asfloat((r7.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 281: dp3 r1.w, r7.xyzx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 282: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 283: movc r1.w, r1.w, l(0x3f800000), l(0xbf800000)
    r1.w = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 284: add r7.xyz, v5.yzxy, -cb1[26].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 285: mul r8.xyz, r7.xyzx, cb1[25].zxyz
    arithmetic = asfloat(r7.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 286: mad r7.xyz, cb1[25].yzxy, r7.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r7.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 287: dp3 r2.w, r7.xyzx, cb1[24].yzwy
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 288: ge r2.w, r2.w, l(0x00000000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 289: movc r2.w, r2.w, l(0x3f800000), l(0xbf800000)
    r2.w = (LiveModelSelect(r2.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 290: mad r1.w, r2.w, r1.w, l(0x3f800000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r1.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 291: mul r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 292: mad r2.xyz, r1.wwww, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 293: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 294: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 295: add r1.xyz, -r5.xyzx, r2.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 296: dp3 r1.w, cb1[25].xyzx, -r4.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r4.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 297: add r1.w, r1.w, l(0x3dcccccd)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r1.w = asuint(arithmetic).w;
    // DXBC 298: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 299: add r1.w, -r1.w, l(0x3f000000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 300: mad r1.w, -|r1.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r1.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 301: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 302: dp3 r2.x, cb1[24].yzwy, r4.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 303: dp3 r2.y, cb1[25].xyzx, r4.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 304: add r2.y, -|r2.y|, l(0x3f800000)
    arithmetic = asfloat(((r2.yyyy & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.y = asuint(arithmetic).y;
    // DXBC 305: add_sat r2.y, r2.y, r2.y
    arithmetic = saturate(asfloat(r2.yyyy) + asfloat(r2.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 306: min r2.x, r2.x, l(0x00000000)
    arithmetic = min(asfloat(r2.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 307: add r2.x, r2.x, l(0x3f800000)
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 308: mul r2.x, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 309: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 310: add r2.x, r6.y, l(0xbf028f5c)
    arithmetic = asfloat(r6.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r2.x = asuint(arithmetic).x;
    // DXBC 311: max r2.x, r2.x, l(0x00000000)
    arithmetic = max(asfloat(r2.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 312: add r2.x, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 313: mul r2.x, r3.x, r2.x
    arithmetic = asfloat(r3.xxxx) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 314: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 315: add r2.xz, -cb1[23].xxyx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 316: ge r1.w, r1.w, r2.x
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r2.xxxx)) * 0xffffffffu)).w;
    // DXBC 317: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 318: ge r2.x, r6.y, l(0x3f028f5c)
    r2.x = ((uint4(asfloat(r6.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).x;
    // DXBC 319: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 320: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 321: mad r1.xyz, r1.wwww, r1.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r5.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 322: add r0.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 323: min r1.w, r6.y, l(0x3efae148)
    arithmetic = min(asfloat(r6.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 324: mad r1.w, r1.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 325: mul r1.w, r2.y, r1.w
    arithmetic = asfloat(r2.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 326: ge r1.w, r1.w, r2.z
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(r2.zzzz)) * 0xffffffffu)).w;
    // DXBC 327: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 328: mul r1.w, r3.w, r1.w
    arithmetic = asfloat(r3.wwww) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 329: mul r1.w, r1.w, cb1[23].z
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.w = asuint(arithmetic).w;
    // DXBC 330: mad r0.xyz, r1.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 331: sample_b r1.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 332: mul r1.xyz, r1.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 333: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 334: mul r2.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 335: mad r0.xyz, r0.xyzx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 336: add r0.w, v8.y, -cb1[28].y
    arithmetic = asfloat(v8.yyyy) + asfloat((uint4(asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 337: div_sat r0.w, r0.w, cb1[28].z
    arithmetic = saturate(asfloat(r0.wwww) / asfloat(uint4(asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength))));
    r0.w = asuint(arithmetic).w;
    // DXBC 338: mad r1.x, -r0.w, cb1[28].x, l(0x3f800000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 339: mul r0.w, r0.w, cb1[28].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha)));
    r0.w = asuint(arithmetic).w;
    // DXBC 340: mul r0.w, r0.w, r6.z
    arithmetic = asfloat(r0.wwww) * asfloat(r6.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 341: mul r1.yzw, r0.xxyz, r0.wwww
    arithmetic = asfloat(r0.xxyz) * asfloat(r0.wwww);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 342: mul r0.w, r1.x, r6.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r6.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 343: add r1.x, -r6.z, l(0x3f800000)
    arithmetic = asfloat((r6.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 344: mul r2.xyz, r0.xyzx, r0.wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(r0.wwww);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 345: mad r0.xyz, r1.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 346: mad r0.xyz, r1.yzwy, cb1[29].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.yzwy), asfloat(uint4(asuint(_faceShadowColor.x), asuint(_faceShadowColor.y), asuint(_faceShadowColor.z), asuint(_faceShadowColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 347: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 348: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 349: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 350: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 351: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 352: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 353: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 354: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 355: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 3
// Native vertex blob 20, parameter blob 19, DXBC SHA256 add5b04c857269d0d15a1d8415828249af4ac3d02027c056eaaee0f3105dd4e5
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
    // DXBC 28: mul r0.z, r0.z, cb2[46].x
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
    // DXBC 35: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: add r2.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: mad o0.xy, r0.xyxx, r0.zzzz, r2.xyxx
    arithmetic = mad(asfloat(r0.xyxx), asfloat(r0.zzzz), asfloat(r2.xyxx));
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
    // DXBC 41: mad o0.z, -r0.x, l(0x3c99999a), r2.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3c99999au, 0x3c99999au, 0x3c99999au, 0x3c99999au)), asfloat(r2.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 42: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 43: mul r0.x, r1.y, cb0[65].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 44: mad r0.x, cb0[64].z, r1.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r1.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 45: mad r0.x, cb0[66].z, r1.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r1.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: div o1.w, r1.y, cb0[142].y
    arithmetic = asfloat(r1.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o1.w = asuint(arithmetic).w;
    // DXBC 47: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 49: div_sat o1.z, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o1.z = asuint(arithmetic).z;
    // DXBC 50: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 51: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 52: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 53: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 54: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 55: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 56: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 57: mov o8.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o8.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 58: ret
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
    result.texcoord9.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 23, parameter blob 21, DXBC SHA256 e42edf6ecf1542d4d993b4b20cf12ec830956b382dfbd3f7eecaad1755c1505e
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
    v8.xyzw = asuint(input.texcoord9.xyzw);
    // DXBC 0: ge r0.x, cb1[47].w, l(0x3f000000)
    r0.x = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).x;
    // DXBC 1: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 2: add r1.xyzw, cb1[47].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.y, r1.x, r1.x
    arithmetic = asfloat(r1.xxxx) + asfloat(r1.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 4: mad r0.yzw, r0.yyyy, r1.yyzw, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r1.yyzw), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 5: add r1.x, cb1[47].w, cb1[47].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r1.x = asuint(arithmetic).x;
    // DXBC 6: sample_b r2.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add r1.yzw, r2.xxyz, -cb1[47].xxyz
    arithmetic = asfloat(r2.xxyz) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 8: mad r1.xyz, r1.xxxx, r1.yzwy, cb1[47].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r0.yzw, r2.xxyz, r0.yyzw, -r1.xxyz
    arithmetic = mad(asfloat(r2.xxyz), asfloat(r0.yyzw), asfloat((r1.xxyz ^ 0x80000000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 10: mad r0.xyz, r0.xxxx, r0.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yzwy), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 12: mul r1.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r1.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 15: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 16: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 17: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 18: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 20: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 5
// Native fragment blob 24, parameter blob 22, DXBC SHA256 f3529af2b75b09b6b95e4517bff52715038f38a8acf10a2e95594b911a2c093b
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
    v8.xyzw = asuint(input.texcoord9.xyzw);
    // DXBC 0: ge r0.x, cb1[47].w, l(0x3f000000)
    r0.x = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).x;
    // DXBC 1: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 2: add r1.xyzw, cb1[47].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.y, r1.x, r1.x
    arithmetic = asfloat(r1.xxxx) + asfloat(r1.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 4: mad r0.yzw, r0.yyyy, r1.yyzw, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r1.yyzw), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 5: add r1.x, cb1[47].w, cb1[47].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r1.x = asuint(arithmetic).x;
    // DXBC 6: sample_b r2.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add r1.yzw, r2.xxyz, -cb1[47].xxyz
    arithmetic = asfloat(r2.xxyz) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 8: mad r1.xyz, r1.xxxx, r1.yzwy, cb1[47].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r0.yzw, r2.xxyz, r0.yyzw, -r1.xxyz
    arithmetic = mad(asfloat(r2.xxyz), asfloat(r0.yyzw), asfloat((r1.xxyz ^ 0x80000000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 10: mad r0.xyz, r0.xxxx, r0.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yzwy), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 12: add r1.xyz, cb1[34].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: sample_b r2.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 15: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mad r1.xyz, r3.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 22: add r1.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mad r1.xyz, r2.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: add r1.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mad r1.xyz, r3.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 28: add r1.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mad r1.xyz, r2.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 30: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 31: add r1.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mad r1.xyz, r3.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 34: add r1.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad r1.xyz, r2.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 36: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r1.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: add r1.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 40: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 41: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 42: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 43: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 46: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 6
// Native vertex blob 25, parameter blob 19, DXBC SHA256 7378434bc8919bd17de64f769938c03e5c8c03d325c8010e63356bddbb1e02a2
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
    // DXBC 28: mul r0.z, r0.z, cb2[46].x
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
    // DXBC 51: mov o8.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o8.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 52: ret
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
    result.texcoord9.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 27, parameter blob 26, DXBC SHA256 2b845e2bdb904f7a7dca1441cfcf64d2f4cb4448dc1cc4e715bb3afb2fb8e9bf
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
    v8.xyzw = asuint(input.texcoord9.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 8
// Native vertex blob 29, parameter blob 28, DXBC SHA256 0b6174544fc45a23a8903d0651b05fc429809adfae9e75a6b1e49e74d4092fc3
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
// Native fragment blob 32, parameter blob 30, DXBC SHA256 c9c71c818febfa375067a180af4660112202575ed241dcfde0bb4a5115446c16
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
// Native fragment blob 33, parameter blob 31, DXBC SHA256 2273953c33221f1e8910bbb4ad7e059ca46782004cd0e17a2a29b7c8d34b6a84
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
// Native vertex blob 34, parameter blob 26, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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
// Native fragment blob 35, parameter blob 26, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 13
// Native vertex blob 37, parameter blob 36, DXBC SHA256 3595c2b838349de87768966b102628fcf6d3b81ebb02dee4b5c75bd6e68c2c0b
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
    // DXBC 28: mul r0.z, r0.z, cb2[46].x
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 14
// Native fragment blob 39, parameter blob 38, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 15
// Native fragment blob 40, parameter blob 38, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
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
