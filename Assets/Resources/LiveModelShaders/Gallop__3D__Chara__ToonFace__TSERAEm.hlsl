// Native source: Gallop/3D/Chara/ToonFace/TSERAEm
// Asset path: assets/_gallop/resources/shader/3d/character/charactertoonfacetseraem.shader
// Native pathID: -4700954113647597392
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
// Native byte offsets: 320
int _IsGradientOutline;
// Native byte offsets: 368
int _IsGradientScreenMode;
// Native byte offsets: 432
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 336, 720
float4 _MaskColorB1;
// Native byte offsets: 352, 736
float4 _MaskColorB2;
// Native byte offsets: 304, 688
float4 _MaskColorG1;
// Native byte offsets: 320, 704
float4 _MaskColorG2;
// Native byte offsets: 272, 656
float4 _MaskColorR1;
// Native byte offsets: 288, 672
float4 _MaskColorR2;
// Native byte offsets: 816
float4 _MaskToonColorB1;
// Native byte offsets: 832
float4 _MaskToonColorB2;
// Native byte offsets: 784
float4 _MaskToonColorG1;
// Native byte offsets: 800
float4 _MaskToonColorG2;
// Native byte offsets: 752
float4 _MaskToonColorR1;
// Native byte offsets: 768
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 484
float _NosePretenseThreshold;
// Native byte offsets: 488
float _NoseVisibility;
// Native byte offsets: 544
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 896
float4 _OutlineColor;
// Native byte offsets: 772, 884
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
// Native byte offsets: 880
float _UVEmissivePower;
// Native byte offsets: 864
float4 _UVEmissiveRange;
// Native byte offsets: 848
float4 _UVEmissiveScroll;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 540
int _UseOriginalDirectionalLight;
// Native byte offsets: 556
float _VertexColorToonPower;
// Native byte offsets: 560
float _faceShadowAlpha;
// Native byte offsets: 576
float4 _faceShadowColor;
// Native byte offsets: 564
float _faceShadowEndY;
// Native byte offsets: 592
float4x4 _faceShadowHeadMat;
// Native byte offsets: 568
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
Texture2D<float4> _UVEmissiveMaskTex;
Texture2D<float4> _UVEmissiveTex;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_ToonMap;
SamplerState sampler_TripleMaskMap;
SamplerState sampler_UVEmissiveMaskTex;
SamplerState sampler_UVEmissiveTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 93f5f9e9c4bfc6c9908eb052112c4c5d488bd91bbd5a722e730ddbdd403052fd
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
    // DXBC 0: mul r0.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[0].xyzx, v0.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[2].xyzx, v0.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r0.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add o0.xyzw, r0.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mov o1.zw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).zw;
    // DXBC 10: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 11: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 12: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 13: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 14: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 15: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 16: mov o8.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o8.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 17: ret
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
// Native fragment blob 3, parameter blob 2, DXBC SHA256 2b845e2bdb904f7a7dca1441cfcf64d2f4cb4448dc1cc4e715bb3afb2fb8e9bf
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

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 78d839985428c251e08ef682829cbf28eb442583ae9815e50e42383c5f362e95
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
    // DXBC 44: add r0.w, -cb2[30].w, l(0x3f800000)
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
    // DXBC 55: mul r0.xyzw, r1.yyyy, cb2[38].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_faceShadowHeadMat[0][1]), asuint(_faceShadowHeadMat[1][1]), asuint(_faceShadowHeadMat[2][1]), asuint(_faceShadowHeadMat[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 56: mad r0.xyzw, cb2[37].xyzw, r1.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(_faceShadowHeadMat[0][0]), asuint(_faceShadowHeadMat[1][0]), asuint(_faceShadowHeadMat[2][0]), asuint(_faceShadowHeadMat[3][0]))), asfloat(r1.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 57: mad r0.xyzw, cb2[39].xyzw, r1.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(_faceShadowHeadMat[0][2]), asuint(_faceShadowHeadMat[1][2]), asuint(_faceShadowHeadMat[2][2]), asuint(_faceShadowHeadMat[3][2]))), asfloat(r1.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 58: add o8.xyzw, r0.xyzw, cb2[40].xyzw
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 11, parameter blob 9, DXBC SHA256 4dcbe7cf866ff4c60c5f05ae3233e959f922515fc7b57a8b2553ef7b0472e0ea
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.x, r1.x, cb1[55].x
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
    // DXBC 27: mad r2.w, r1.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 28: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 29: mad r3.w, -r2.x, r2.w, r3.w
    arithmetic = mad(asfloat((r2.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 30: div r3.w, r3.w, cb1[4].x
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 31: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 32: ge r4.w, l(0x00000000), cb1[4].x
    r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 33: and r4.w, r4.w, l(0x3f800000)
    r4.w = ((r4.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 34: mad r3.w, r4.w, -r3.w, r3.w
    arithmetic = mad(asfloat(r4.wwww), asfloat((r3.wwww ^ 0x80000000u)), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 35: sample_b r6.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r6.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mul r6.xyz, r6.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r6.xyz, r6.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 38: add r4.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.w = asuint(arithmetic).w;
    // DXBC 39: mul r4.w, r4.w, cb1[34].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r4.w = asuint(arithmetic).w;
    // DXBC 40: min r1.w, r1.w, l(0x00000000)
    arithmetic = min(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 41: add r1.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 42: dp2 r1.w, r4.wwww, r1.wwww
    arithmetic = (dot((asfloat(r4.wwww)).xy, (asfloat(r1.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 43: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 44: mul r1.w, r1.y, r1.w
    arithmetic = asfloat(r1.yyyy) * asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 45: ge r4.w, l(0x3f000000), cb1[6].w
    r4.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 46: and r5.w, r4.w, l(0x3f800000)
    r5.w = ((r4.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 47: mul r5.w, r1.w, r5.w
    arithmetic = asfloat(r1.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 48: add r7.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r7.xyz, r5.wwww, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r5.wwww), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 50: movc r8.xyz, r4.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r8.xyz = (LiveModelSelect(r4.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 51: mul r8.xyz, r1.wwww, r8.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 52: mad r0.xyz, r0.xyzx, r7.xyzx, r8.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r7.xyzx), asfloat(r8.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 53: ge r4.w, l(0x3f000000), cb1[7].w
    r4.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 54: and r5.w, r4.w, l(0x3f800000)
    r5.w = ((r4.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 55: mul r5.w, r1.w, r5.w
    arithmetic = asfloat(r1.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 56: add r7.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 57: mad r7.xyz, r5.wwww, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r5.wwww), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 58: movc r8.xyz, r4.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r8.xyz = (LiveModelSelect(r4.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 59: mul r8.xyz, r1.wwww, r8.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 60: mad r6.xyz, r6.xyzx, r7.xyzx, r8.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r7.xyzx), asfloat(r8.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 61: add r7.xyz, -r0.xyzx, r6.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r8.xyz, r3.wwww, r7.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r7.xyzx), asfloat(r0.xyzx));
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
    // DXBC 66: ge r4.w, l(0x80000000), cb1[10].w
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 67: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 68: mov r9.x, cb0[64].x
    r9.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 69: mov r9.y, cb0[65].x
    r9.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 70: mov r9.z, cb0[66].x
    r9.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 71: ge r5.w, l(0x80000000), cb1[11].x
    r5.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 72: movc r5.w, r5.w, l(0x3f800000), l(0xbf800000)
    r5.w = (LiveModelSelect(r5.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 73: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 74: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 75: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 76: mad r11.xyz, r9.xyzx, r4.wwww, -r4.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.wwww), asfloat((r4.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r11.xyz, |cb1[10].wwww|, r11.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r4.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mad r12.xyz, r10.xyzx, r5.wwww, -r11.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r5.wwww), asfloat((r11.xyzx ^ 0x80000000u)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r11.xyz, |cb1[11].xxxx|, r12.xyzx, r11.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r12.xyzx), asfloat(r11.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 80: dp3 r4.w, r11.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 81: add r5.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r5.w = asuint(arithmetic).w;
    // DXBC 82: add r5.w, -r4.w, r5.w
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 83: div r5.w, r5.w, cb1[8].y
    arithmetic = asfloat(r5.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r5.w = asuint(arithmetic).w;
    // DXBC 84: add_sat r5.w, r5.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r5.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 85: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 86: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 87: mul r5.w, r5.w, cb1[9].w
    arithmetic = asfloat(r5.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r5.w = asuint(arithmetic).w;
    // DXBC 88: mul r5.w, r3.z, r5.w
    arithmetic = asfloat(r3.zzzz) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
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
    // DXBC 104: mad r4.y, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.y = asuint(arithmetic).y;
    // DXBC 105: max r4.xy, r4.wyww, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r4.wyww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 106: log r4.x, r4.x
    arithmetic = log2(asfloat(r4.xxxx));
    r4.x = asuint(arithmetic).x;
    // DXBC 107: mul r4.x, r4.x, r4.y
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.yyyy);
    r4.x = asuint(arithmetic).x;
    // DXBC 108: exp r4.x, r4.x
    arithmetic = exp2(asfloat(r4.xxxx));
    r4.x = asuint(arithmetic).x;
    // DXBC 109: min r4.x, r4.x, l(0x3f800000)
    arithmetic = min(asfloat(r4.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 110: mul r3.x, r3.x, r4.x
    arithmetic = asfloat(r3.xxxx) * asfloat(r4.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 111: mul r4.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 112: mul r4.xyz, r3.xxxx, r4.xyzx
    arithmetic = asfloat(r3.xxxx) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 113: max r4.xyz, r4.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r4.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 114: add r4.xyz, r4.xyzx, r8.xyzx
    arithmetic = asfloat(r4.xyzx) + asfloat(r8.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 115: add r8.xy, v1.xyxx, -cb1[54].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x)) ^ 0x80000000u));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 116: add r8.xy, r8.xyxx, cb1[53].xyxx
    arithmetic = asfloat(r8.xyxx) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 117: mul r8.zw, r8.xxxy, cb1[54].zzzw
    arithmetic = asfloat(r8.xxxy) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)));
    r8.zw = asuint(arithmetic).zw;
    // DXBC 118: ge r8.zw, r8.zzzw, -r8.zzzw
    r8.zw = ((uint4(asfloat(r8.zzzw) >= asfloat((r8.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 119: movc r8.zw, r8.zzzw, cb1[54].zzzw, -cb1[54].zzzw
    r8.zw = (LiveModelSelect(r8.zzzw, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)) ^ 0x80000000u))).zw;
    // DXBC 120: div r9.xy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r8.zwzz
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r8.zwzz);
    r9.xy = asuint(arithmetic).xy;
    // DXBC 121: mul r8.xy, r8.xyxx, r9.xyxx
    arithmetic = asfloat(r8.xyxx) * asfloat(r9.xyxx);
    r8.xy = asuint(arithmetic).xy;
    // DXBC 122: frc r8.xy, r8.xyxx
    arithmetic = frac(asfloat(r8.xyxx));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 123: mad r8.xy, r8.zwzz, r8.xyxx, cb1[54].xyxx
    arithmetic = mad(asfloat(r8.zwzz), asfloat(r8.xyxx), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x))));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 124: sample_b r8.xyzw, r8.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r8.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 125: mul r8.xyz, r8.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 126: mad_sat r4.xyz, r8.xyzx, r1.xxxx, r4.xyzx
    arithmetic = saturate(mad(asfloat(r8.xyzx), asfloat(r1.xxxx), asfloat(r4.xyzx)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 127: add r8.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 128: mad r8.xyz, r3.wwww, r8.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r8.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 129: add r8.xyz, -r4.xyzx, r8.xyzx
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mad r4.xyz, r1.wwww, r8.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 131: add r3.xw, v6.xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat(v6.xxxy) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 132: mul r3.xw, r3.xxxw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r3.xxxw) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r3.xw = asuint(arithmetic).xw;
    // DXBC 133: sample_b r8.xyzw, r3.xwxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r3.xwxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 134: mul r8.xyz, r4.xyzx, r8.xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mul r1.x, r3.y, cb1[3].y
    arithmetic = asfloat(r3.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 136: mad r3.xyw, r8.xyxz, cb1[3].zzzz, -r4.xyxz
    arithmetic = mad(asfloat(r8.xyxz), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r4.xyxz ^ 0x80000000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 137: mad r3.xyw, r1.xxxx, r3.xyxw, r4.xyxz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyxw), asfloat(r4.xyxz));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 138: add r4.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 139: mad r4.xyz, cb1[10].yyyy, r4.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r4.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 140: max r1.x, r1.z, l(0x00000000)
    arithmetic = max(asfloat(r1.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 141: mul r4.xyz, r5.wwww, r4.xyzx
    arithmetic = asfloat(r5.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 142: add r1.z, r1.x, cb1[10].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.z = asuint(arithmetic).z;
    // DXBC 143: add r1.z, r1.z, cb1[10].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.z = asuint(arithmetic).z;
    // DXBC 144: mul r4.xyz, r1.zzzz, r4.xyzx
    arithmetic = asfloat(r1.zzzz) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 145: mul r8.xy, r4.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r4.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 146: mad r3.xyw, r4.xyxz, cb0[149].xyxz, r3.xyxw
    arithmetic = mad(asfloat(r4.xyxz), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.z))), asfloat(r3.xyxw));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 147: add r4.xyw, -cb1[2].xyxz, cb1[12].xyxz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.x), asuint(_RimColor2.z)));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 148: mad r4.xyw, cb1[13].xxxx, r4.xyxw, cb1[2].xyxz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r4.xyxw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.x), asuint(_SpecularColor.z))));
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 149: mul r4.xyw, r3.zzzz, r4.xyxw
    arithmetic = asfloat(r3.zzzz) * asfloat(r4.xyxw);
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 150: add r1.x, r1.x, cb1[13].w
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 151: mul r4.xyw, r1.xxxx, r4.xyxw
    arithmetic = asfloat(r1.xxxx) * asfloat(r4.xyxw);
    r4.xyw = asuint(arithmetic).xyw;
    // DXBC 152: mad r3.xyz, r4.xywx, cb0[149].xyzx, r3.xywx
    arithmetic = mad(asfloat(r4.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r3.xywx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 153: add r1.x, r8.y, r8.x
    arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 154: mad r1.x, r4.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r4.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 155: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 156: movc r4.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r4.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 157: add r4.xyz, -r3.xyzx, r4.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 158: mad r3.xyz, r1.wwww, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 159: add r4.xyz, v5.yzxy, -cb1[33].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 160: mul r8.xyz, r4.xyzx, cb1[32].zxyz
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 161: mad r4.xyz, cb1[32].yzxy, r4.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r4.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 162: dp3 r1.x, r4.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 163: ge r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 164: mul r4.xyz, r5.yzxy, cb1[32].zxyz
    arithmetic = asfloat(r5.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mad r4.xyz, cb1[32].yzxy, r5.zxyz, -r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r5.zxyz), asfloat((r4.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 166: dp3 r1.z, r4.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 167: ge r1.z, r1.z, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 168: movc r1.xz, r1.xxzx, l(0x3f800000,0x00000000,0x3f800000,0x00000000), l(0xbf800000,0x00000000,0xbf800000,0x00000000)
    r1.xz = (LiveModelSelect(r1.xxzx, uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0xbf800000u, 0x00000000u))).xz;
    // DXBC 169: dp3 r3.w, cb1[32].xyzx, -r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r5.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 170: add r3.w, r3.w, l(0x3dcccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 171: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 172: add r3.w, -r3.w, l(0x3f000000)
    arithmetic = asfloat((r3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 173: mad r3.w, -|r3.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r3.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 174: dp3 r4.x, cb1[31].yzwy, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 175: min r4.x, r4.x, l(0x00000000)
    arithmetic = min(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 176: add r4.x, r4.x, l(0x3f800000)
    arithmetic = asfloat(r4.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.x = asuint(arithmetic).x;
    // DXBC 177: mul r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 178: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 179: mul r3.w, r4.x, r3.w
    arithmetic = asfloat(r4.xxxx) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 180: mad r2.x, -r2.x, r2.w, cb1[3].w
    arithmetic = mad(asfloat((r2.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r2.x = asuint(arithmetic).x;
    // DXBC 181: add r2.xw, r2.xxxy, l(0xbd4ccccd, 0x00000000, 0x00000000, 0xbf028f5c)
    arithmetic = asfloat(r2.xxxy) + asfloat(uint4(0xbd4ccccdu, 0x00000000u, 0x00000000u, 0xbf028f5cu));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 182: mad_sat r2.x, r2.x, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r2.x = asuint(arithmetic).x;
    // DXBC 183: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 184: add r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) + asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 185: mul r2.x, r2.x, r2.w
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.wwww);
    r2.x = asuint(arithmetic).x;
    // DXBC 186: mul r2.x, r3.w, r2.x
    arithmetic = asfloat(r3.wwww) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 187: mad r1.x, r1.x, r1.z, l(0x3f800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 188: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 189: mad r4.xyz, r1.xxxx, r7.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r0.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 190: ge r1.z, r2.y, l(0x3f028f5c)
    r1.z = ((uint4(asfloat(r2.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).z;
    // DXBC 191: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 192: add r7.xy, -cb1[30].xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r7.xy = asuint(arithmetic).xy;
    // DXBC 193: ge r2.x, r2.x, r7.x
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(r7.xxxx)) * 0xffffffffu)).x;
    // DXBC 194: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 195: mul r1.z, r1.z, r2.x
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.xxxx);
    r1.z = asuint(arithmetic).z;
    // DXBC 196: add r4.xyz, -r3.xyzx, r4.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 197: mad r3.xyz, r1.zzzz, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 198: dp3 r1.z, cb1[32].xyzx, r5.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 199: add r1.z, -|r1.z|, l(0x3f800000)
    arithmetic = asfloat(((r1.zzzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 200: add_sat r1.z, r1.z, r1.z
    arithmetic = saturate(asfloat(r1.zzzz) + asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 201: min r2.x, r2.y, l(0x3efae148)
    arithmetic = min(asfloat(r2.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 202: mad r2.x, r2.x, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 203: mul r1.z, r1.z, r2.x
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.xxxx);
    r1.z = asuint(arithmetic).z;
    // DXBC 204: add r0.xyz, r0.xyzx, -r6.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r6.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 205: mad r0.xyz, r1.xxxx, r0.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r6.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 206: ge r1.x, l(0x3efae148), r2.y
    r1.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r2.yyyy)) * 0xffffffffu)).x;
    // DXBC 207: ge r1.z, r1.z, r7.y
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(r7.yyyy)) * 0xffffffffu)).z;
    // DXBC 208: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 209: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 210: mul r1.x, r1.x, cb1[30].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.x = asuint(arithmetic).x;
    // DXBC 211: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 212: mad r0.xyz, r1.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 213: add r2.xyw, cb1[15].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.x), asuint(_CharaColor.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 214: mad r1.xyz, r1.yyyy, r2.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 215: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 216: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 217: sample_b r3.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 218: mul r2.xyw, r3.xyxz, cb1[29].xyxz
    arithmetic = asfloat(r3.xyxz) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.x), asuint(_EmissiveColor.z)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 219: mul r2.xyw, r1.wwww, r2.xyxw
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyxw);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 220: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xywx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xywx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 221: add r1.x, v8.y, -cb1[35].y
    arithmetic = asfloat(v8.yyyy) + asfloat((uint4(asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 222: div_sat r1.x, r1.x, cb1[35].z
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(uint4(asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength))));
    r1.x = asuint(arithmetic).x;
    // DXBC 223: mul r1.y, r1.x, cb1[35].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha)));
    r1.y = asuint(arithmetic).y;
    // DXBC 224: add r1.z, -r2.z, l(0x3f800000)
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 225: mad r1.x, -r1.x, cb1[35].x, l(0x3f800000)
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 226: mul r1.xy, r1.xyxx, r2.zzzz
    arithmetic = asfloat(r1.xyxx) * asfloat(r2.zzzz);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 227: mul r2.xyw, r0.xyxz, r1.xxxx
    arithmetic = asfloat(r0.xyxz) * asfloat(r1.xxxx);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 228: mad r1.xzw, r1.zzzz, r0.xxyz, r2.xxyw
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.xxyz), asfloat(r2.xxyw));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 229: mul r0.xyz, r0.xyzx, r1.yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.yyyy);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 230: mad r0.xyz, r0.xyzx, cb1[36].xyzx, r1.xzwx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_faceShadowColor.x), asuint(_faceShadowColor.y), asuint(_faceShadowColor.z), asuint(_faceShadowColor.x))), asfloat(r1.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 231: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 232: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 233: mul o0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 234: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 235: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 236: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 237: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 238: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 239: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 240: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 241: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 242: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 243: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 244: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 245: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 246: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 247: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 248: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 249: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 250: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 251: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 252: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 253: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 254: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 255: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 256: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 257: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 258: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 259: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 260: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 261: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 262: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 263: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 264: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 265: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 266: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 267: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 268: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 269: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 270: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 271: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 272: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 273: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 274: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 275: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 276: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 277: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 278: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 279: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 280: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 281: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 282: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 283: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 284: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 285: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 286: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 287: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 288: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 289: endif
    }
    // DXBC 290: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 291: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 292: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 293: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 294: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 15, parameter blob 10, DXBC SHA256 85aabed7ceccd9ae9d98b963028a64fb4e9a1f561fa9c9c3dfe50f6d8ae150f0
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t9.xyzw, s9, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.x, r1.x, cb1[55].x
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
    // DXBC 12: add r4.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r4.xyz, r3.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r4.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r4.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r4.xyz, r3.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r4.xyz, cb1[44].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r4.xyz, r2.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r4.xyz, cb1[45].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r4.xyz, r3.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r0.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r4.xyz, cb1[46].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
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
    // DXBC 57: ge r4.w, l(0x00000000), cb1[4].x
    r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 58: and r4.w, r4.w, l(0x3f800000)
    r4.w = ((r4.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 59: mad r3.w, r4.w, -r3.w, r3.w
    arithmetic = mad(asfloat(r4.wwww), asfloat((r3.wwww ^ 0x80000000u)), asfloat(r3.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 60: sample_b r8.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: add r9.xyz, cb1[47].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r9.xyz, r3.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 64: add r9.xyz, cb1[48].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r9.xyz, r2.xxxx, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 67: add r9.xyz, cb1[49].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r9.xyz, r3.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 70: add r9.xyz, cb1[50].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mad r9.xyz, r2.yyyy, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mul r8.xyz, r8.xyzx, r9.xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(r9.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 73: add r9.xyz, cb1[51].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r3.xyz, r3.zzzz, r9.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r9.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r3.xyz, r3.xyzx, r8.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 76: add r8.xyz, cb1[52].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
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
    // DXBC 109: ge r4.w, l(0x80000000), cb1[10].w
    r4.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 110: movc r4.w, r4.w, l(0x3f800000), l(0xbf800000)
    r4.w = (LiveModelSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 111: mov r9.x, cb0[64].x
    r9.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 112: mov r9.y, cb0[65].x
    r9.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 113: mov r9.z, cb0[66].x
    r9.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 114: ge r5.w, l(0x80000000), cb1[11].x
    r5.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 115: movc r5.w, r5.w, l(0x3f800000), l(0xbf800000)
    r5.w = (LiveModelSelect(r5.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 116: mov r10.x, cb0[64].y
    r10.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 117: mov r10.y, cb0[65].y
    r10.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 118: mov r10.z, cb0[66].y
    r10.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 119: mad r11.xyz, r9.xyzx, r4.wwww, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r4.wwww), asfloat((r6.xyzx ^ 0x80000000u)));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 120: mad r11.xyz, |cb1[10].wwww|, r11.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r11.xyzx), asfloat(r6.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 121: mad r12.xyz, r10.xyzx, r5.wwww, -r11.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r5.wwww), asfloat((r11.xyzx ^ 0x80000000u)));
    r12.xyz = asuint(arithmetic).xyz;
    // DXBC 122: mad r11.xyz, |cb1[11].xxxx|, r12.xyzx, r11.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r12.xyzx), asfloat(r11.xyzx));
    r11.xyz = asuint(arithmetic).xyz;
    // DXBC 123: dp3 r4.w, r11.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r11.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 124: add r5.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r5.w = asuint(arithmetic).w;
    // DXBC 125: add r5.w, -r4.w, r5.w
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 126: div r5.w, r5.w, cb1[8].y
    arithmetic = asfloat(r5.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r5.w = asuint(arithmetic).w;
    // DXBC 127: add_sat r5.w, r5.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r5.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r5.w = asuint(arithmetic).w;
    // DXBC 128: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 129: mul r5.w, r5.w, r5.w
    arithmetic = asfloat(r5.wwww) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 130: mul r5.w, r5.w, cb1[9].w
    arithmetic = asfloat(r5.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r5.w = asuint(arithmetic).w;
    // DXBC 131: mul r5.w, r5.z, r5.w
    arithmetic = asfloat(r5.zzzz) * asfloat(r5.wwww);
    r5.w = asuint(arithmetic).w;
    // DXBC 132: ge r11.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r11.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 133: movc r11.xy, r11.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r11.xy = (LiveModelSelect(r11.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 134: mad r9.xyz, r9.xyzx, r11.xxxx, -r6.xyzx
    arithmetic = mad(asfloat(r9.xyzx), asfloat(r11.xxxx), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r6.xyz, |cb1[13].yyyy|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r9.xyz, r10.xyzx, r11.yyyy, -r6.xyzx
    arithmetic = mad(asfloat(r10.xyzx), asfloat(r11.yyyy), asfloat((r6.xyzx ^ 0x80000000u)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 137: mad r6.xyz, |cb1[13].zzzz|, r9.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r9.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 138: dp3 r6.x, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r6.x = asuint(arithmetic).x;
    // DXBC 139: add r6.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r6.y = asuint(arithmetic).y;
    // DXBC 140: add r6.x, -r6.x, r6.y
    arithmetic = asfloat((r6.xxxx ^ 0x80000000u)) + asfloat(r6.yyyy);
    r6.x = asuint(arithmetic).x;
    // DXBC 141: div r6.x, r6.x, cb1[11].z
    arithmetic = asfloat(r6.xxxx) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r6.x = asuint(arithmetic).x;
    // DXBC 142: add_sat r6.x, r6.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r6.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r6.x = asuint(arithmetic).x;
    // DXBC 143: mul r6.x, r6.x, r6.x
    arithmetic = asfloat(r6.xxxx) * asfloat(r6.xxxx);
    r6.x = asuint(arithmetic).x;
    // DXBC 144: mul r6.x, r6.x, r6.x
    arithmetic = asfloat(r6.xxxx) * asfloat(r6.xxxx);
    r6.x = asuint(arithmetic).x;
    // DXBC 145: mul r6.x, r6.x, cb1[9].w
    arithmetic = asfloat(r6.xxxx) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r6.x = asuint(arithmetic).x;
    // DXBC 146: mul r5.z, r5.z, r6.x
    arithmetic = asfloat(r5.zzzz) * asfloat(r6.xxxx);
    r5.z = asuint(arithmetic).z;
    // DXBC 147: max r4.w, r4.w, l(0x00000000)
    arithmetic = max(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 148: mad r6.x, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r6.x = asuint(arithmetic).x;
    // DXBC 149: max r6.x, r6.x, l(0x00000000)
    arithmetic = max(asfloat(r6.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.x = asuint(arithmetic).x;
    // DXBC 150: log r4.w, r4.w
    arithmetic = log2(asfloat(r4.wwww));
    r4.w = asuint(arithmetic).w;
    // DXBC 151: mul r4.w, r4.w, r6.x
    arithmetic = asfloat(r4.wwww) * asfloat(r6.xxxx);
    r4.w = asuint(arithmetic).w;
    // DXBC 152: exp r4.w, r4.w
    arithmetic = exp2(asfloat(r4.wwww));
    r4.w = asuint(arithmetic).w;
    // DXBC 153: min r4.w, r4.w, l(0x3f800000)
    arithmetic = min(asfloat(r4.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 154: mul r4.w, r4.w, r5.x
    arithmetic = asfloat(r4.wwww) * asfloat(r5.xxxx);
    r4.w = asuint(arithmetic).w;
    // DXBC 155: mul r6.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 156: mul r6.xyz, r4.wwww, r6.xyzx
    arithmetic = asfloat(r4.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 157: max r6.xyz, r6.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r6.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r6.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) + asfloat(r8.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 159: add r8.xy, v1.xyxx, -cb1[54].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x)) ^ 0x80000000u));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 160: add r8.xy, r8.xyxx, cb1[53].xyxx
    arithmetic = asfloat(r8.xyxx) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 161: mul r8.zw, r8.xxxy, cb1[54].zzzw
    arithmetic = asfloat(r8.xxxy) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)));
    r8.zw = asuint(arithmetic).zw;
    // DXBC 162: ge r8.zw, r8.zzzw, -r8.zzzw
    r8.zw = ((uint4(asfloat(r8.zzzw) >= asfloat((r8.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 163: movc r8.zw, r8.zzzw, cb1[54].zzzw, -cb1[54].zzzw
    r8.zw = (LiveModelSelect(r8.zzzw, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)) ^ 0x80000000u))).zw;
    // DXBC 164: div r9.xy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r8.zwzz
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r8.zwzz);
    r9.xy = asuint(arithmetic).xy;
    // DXBC 165: mul r8.xy, r8.xyxx, r9.xyxx
    arithmetic = asfloat(r8.xyxx) * asfloat(r9.xyxx);
    r8.xy = asuint(arithmetic).xy;
    // DXBC 166: frc r8.xy, r8.xyxx
    arithmetic = frac(asfloat(r8.xyxx));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 167: mad r8.xy, r8.zwzz, r8.xyxx, cb1[54].xyxx
    arithmetic = mad(asfloat(r8.zwzz), asfloat(r8.xyxx), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x))));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 168: sample_b r8.xyzw, r8.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r8.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 169: mul r8.xyz, r8.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r8.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 170: mad_sat r6.xyz, r8.xyzx, r1.xxxx, r6.xyzx
    arithmetic = saturate(mad(asfloat(r8.xyzx), asfloat(r1.xxxx), asfloat(r6.xyzx)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 171: add r8.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 172: mad r8.xyz, r3.wwww, r8.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r8.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 173: add r8.xyz, -r6.xyzx, r8.xyzx
    arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 174: mad r6.xyz, r1.wwww, r8.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r8.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 175: add r8.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 176: mul r8.xy, r8.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 177: sample_b r8.xyzw, r8.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r8.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r8.xyzw = asuint(arithmetic).xyzw;
    // DXBC 178: mul r8.xyz, r6.xyzx, r8.xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(r8.xyzx);
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 179: mul r1.x, r5.y, cb1[3].y
    arithmetic = asfloat(r5.yyyy) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 180: mad r8.xyz, r8.xyzx, cb1[3].zzzz, -r6.xyzx
    arithmetic = mad(asfloat(r8.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r6.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 181: mad r6.xyz, r1.xxxx, r8.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r8.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 182: add r8.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 183: mad r8.xyz, cb1[10].yyyy, r8.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r8.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 184: max r1.x, r1.z, l(0x00000000)
    arithmetic = max(asfloat(r1.zzzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 185: mul r5.xyw, r5.wwww, r8.xyxz
    arithmetic = asfloat(r5.wwww) * asfloat(r8.xyxz);
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 186: add r1.z, r1.x, cb1[10].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r1.z = asuint(arithmetic).z;
    // DXBC 187: add r1.z, r1.z, cb1[10].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r1.z = asuint(arithmetic).z;
    // DXBC 188: mul r5.xyw, r1.zzzz, r5.xyxw
    arithmetic = asfloat(r1.zzzz) * asfloat(r5.xyxw);
    r5.xyw = asuint(arithmetic).xyw;
    // DXBC 189: mul r8.xy, r5.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r5.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r8.xy = asuint(arithmetic).xy;
    // DXBC 190: mad r6.xyz, r5.xywx, cb0[149].xyzx, r6.xyzx
    arithmetic = mad(asfloat(r5.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 191: add r9.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 192: mad r9.xyz, cb1[13].xxxx, r9.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r9.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r9.xyz = asuint(arithmetic).xyz;
    // DXBC 193: mul r5.xyz, r5.zzzz, r9.xyzx
    arithmetic = asfloat(r5.zzzz) * asfloat(r9.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 194: add r1.x, r1.x, cb1[13].w
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 195: mul r5.xyz, r1.xxxx, r5.xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 196: mad r5.xyz, r5.xyzx, cb0[149].xyzx, r6.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r6.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 197: add r1.x, r8.y, r8.x
    arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 198: mad r1.x, r5.w, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r5.wwww), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 199: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 200: movc r6.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r6.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 201: add r6.xyz, -r5.xyzx, r6.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 202: mad r5.xyz, r1.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 203: add r6.xyz, v5.yzxy, -cb1[33].yzxy
    arithmetic = asfloat(v5.yzxy) + asfloat((uint4(asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y)) ^ 0x80000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 204: mul r8.xyz, r6.xyzx, cb1[32].zxyz
    arithmetic = asfloat(r6.xyzx) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 205: mad r6.xyz, cb1[32].yzxy, r6.yzxy, -r8.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r6.yzxy), asfloat((r8.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 206: dp3 r1.x, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 207: ge r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 208: mul r6.xyz, r7.yzxy, cb1[32].zxyz
    arithmetic = asfloat(r7.yzxy) * asfloat(uint4(asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 209: mad r6.xyz, cb1[32].yzxy, r7.zxyz, -r6.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x), asuint(_FaceForward.y))), asfloat(r7.zxyz), asfloat((r6.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 210: dp3 r1.z, r6.xyzx, cb1[31].yzwy
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 211: ge r1.z, r1.z, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 212: movc r1.xz, r1.xxzx, l(0x3f800000,0x00000000,0x3f800000,0x00000000), l(0xbf800000,0x00000000,0xbf800000,0x00000000)
    r1.xz = (LiveModelSelect(r1.xxzx, uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0xbf800000u, 0x00000000u))).xz;
    // DXBC 213: dp3 r3.w, cb1[32].xyzx, -r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat((r7.xyzx ^ 0x80000000u))).xyz)).xxxx;
    r3.w = asuint(arithmetic).w;
    // DXBC 214: add r3.w, r3.w, l(0x3dcccccd)
    arithmetic = asfloat(r3.wwww) + asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r3.w = asuint(arithmetic).w;
    // DXBC 215: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 216: add r3.w, -r3.w, l(0x3f000000)
    arithmetic = asfloat((r3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 217: mad r3.w, -|r3.w|, l(0x40000000), l(0x3f800000)
    arithmetic = mad(asfloat(((r3.wwww & 0x7fffffffu) ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 218: dp3 r4.w, cb1[31].yzwy, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 219: min r4.w, r4.w, l(0x00000000)
    arithmetic = min(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 220: add r4.w, r4.w, l(0x3f800000)
    arithmetic = asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.w = asuint(arithmetic).w;
    // DXBC 221: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 222: max r3.w, r3.w, l(0x00000000)
    arithmetic = max(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 223: mul r3.w, r4.w, r3.w
    arithmetic = asfloat(r4.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 224: mad r2.w, -r4.x, r2.w, cb1[3].w
    arithmetic = mad(asfloat((r4.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))));
    r2.w = asuint(arithmetic).w;
    // DXBC 225: add r2.w, r2.w, l(0xbd4ccccd)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu, 0xbd4ccccdu));
    r2.w = asuint(arithmetic).w;
    // DXBC 226: mad_sat r2.w, r2.w, l(0x41a00000), l(0x3f800000)
    arithmetic = saturate(mad(asfloat(r2.wwww), asfloat(uint4(0x41a00000u, 0x41a00000u, 0x41a00000u, 0x41a00000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))));
    r2.w = asuint(arithmetic).w;
    // DXBC 227: add r4.x, r4.y, l(0xbf028f5c)
    arithmetic = asfloat(r4.yyyy) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu));
    r4.x = asuint(arithmetic).x;
    // DXBC 228: max r4.x, r4.x, l(0x00000000)
    arithmetic = max(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 229: add r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) + asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 230: mul r2.w, r2.w, r4.x
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 231: mul r2.w, r3.w, r2.w
    arithmetic = asfloat(r3.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 232: mad r1.x, r1.x, r1.z, l(0x3f800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 233: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 234: mad r3.xyz, r1.xxxx, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 235: ge r1.z, r4.y, l(0x3f028f5c)
    r1.z = ((uint4(asfloat(r4.yyyy) >= asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu))) * 0xffffffffu)).z;
    // DXBC 236: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 237: add r4.xw, -cb1[30].xxxy, l(0x3f800000, 0x00000000, 0x00000000, 0x3f800000)
    arithmetic = asfloat((uint4(asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_CheekPretenseThreshold), asuint(_NosePretenseThreshold)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u));
    r4.xw = asuint(arithmetic).xw;
    // DXBC 238: ge r2.w, r2.w, r4.x
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(r4.xxxx)) * 0xffffffffu)).w;
    // DXBC 239: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 240: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 241: add r3.xyz, -r5.xyzx, r3.xyzx
    arithmetic = asfloat((r5.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 242: mad r3.xyz, r1.zzzz, r3.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xyzx), asfloat(r5.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 243: dp3 r1.z, cb1[32].xyzx, r7.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceForward.x), asuint(_FaceForward.y), asuint(_FaceForward.z), asuint(_FaceForward.x)))).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 244: add r1.z, -|r1.z|, l(0x3f800000)
    arithmetic = asfloat(((r1.zzzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 245: add_sat r1.z, r1.z, r1.z
    arithmetic = saturate(asfloat(r1.zzzz) + asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 246: min r2.w, r4.y, l(0x3efae148)
    arithmetic = min(asfloat(r4.yyyy), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 247: mad r2.w, r2.w, l(0xc0000000), l(0x3f800000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 248: mul r1.z, r1.z, r2.w
    arithmetic = asfloat(r1.zzzz) * asfloat(r2.wwww);
    r1.z = asuint(arithmetic).z;
    // DXBC 249: add r0.xyz, r0.xyzx, -r2.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r2.xyzx ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 250: mad r0.xyz, r1.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 251: ge r1.x, l(0x3efae148), r4.y
    r1.x = ((uint4(asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x3efae148u)) >= asfloat(r4.yyyy)) * 0xffffffffu)).x;
    // DXBC 252: ge r1.z, r1.z, r4.w
    r1.z = ((uint4(asfloat(r1.zzzz) >= asfloat(r4.wwww)) * 0xffffffffu)).z;
    // DXBC 253: and r1.xz, r1.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    r1.xz = ((r1.xxzx & uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u))).xz;
    // DXBC 254: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 255: mul r1.x, r1.x, cb1[30].z
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility), asuint(_NoseVisibility)));
    r1.x = asuint(arithmetic).x;
    // DXBC 256: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 257: mad r0.xyz, r1.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 258: add r2.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 259: mad r1.xyz, r1.yyyy, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 260: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 261: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 262: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 263: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 264: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 265: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 266: add r1.x, v8.y, -cb1[35].y
    arithmetic = asfloat(v8.yyyy) + asfloat((uint4(asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY), asuint(_faceShadowEndY)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 267: div_sat r1.x, r1.x, cb1[35].z
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(uint4(asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength), asuint(_faceShadowLength))));
    r1.x = asuint(arithmetic).x;
    // DXBC 268: mul r1.y, r1.x, cb1[35].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha)));
    r1.y = asuint(arithmetic).y;
    // DXBC 269: add r1.z, -r4.z, l(0x3f800000)
    arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 270: mad r1.x, -r1.x, cb1[35].x, l(0x3f800000)
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha), asuint(_faceShadowAlpha))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 271: mul r1.xy, r1.xyxx, r4.zzzz
    arithmetic = asfloat(r1.xyxx) * asfloat(r4.zzzz);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 272: mul r2.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 273: mad r1.xzw, r1.zzzz, r0.xxyz, r2.xxyz
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.xxyz), asfloat(r2.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 274: mul r0.xyz, r0.xyzx, r1.yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.yyyy);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 275: mad r0.xyz, r0.xyzx, cb1[36].xyzx, r1.xzwx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_faceShadowColor.x), asuint(_faceShadowColor.y), asuint(_faceShadowColor.z), asuint(_faceShadowColor.x))), asfloat(r1.xzwx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 276: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 277: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 278: mul o0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 279: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 280: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 281: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 282: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 283: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 284: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 285: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 286: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 287: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 288: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 289: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 290: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 291: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 292: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 293: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 294: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 295: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 296: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 297: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 298: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 299: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 300: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 301: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 302: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 303: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 304: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 305: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 306: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 307: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 308: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 309: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 310: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 311: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 312: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 313: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 314: mad r5.xyz, -r5.xyzx, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 315: add r5.xyz, -r0.xyzx, r5.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 316: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 317: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 318: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 319: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 320: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 321: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 322: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 323: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 324: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 325: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 326: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 327: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 328: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 329: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 330: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 331: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 332: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 333: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 334: endif
    }
    // DXBC 335: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 336: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 337: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 338: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 339: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 23, parameter blob 4, DXBC SHA256 9ea6b77b7d770d614899be402dda12a649c5126c5fac522742c54caf58a20d17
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
    // DXBC 28: mul r0.z, r0.z, cb2[55].y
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
    // DXBC 46: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 47: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: div_sat o1.z, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o1.z = asuint(arithmetic).z;
    // DXBC 49: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 50: div o1.w, r1.y, cb0[142].y
    arithmetic = asfloat(r1.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o1.w = asuint(arithmetic).w;
    // DXBC 51: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 52: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 53: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 54: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 6
// Native fragment blob 26, parameter blob 24, DXBC SHA256 07af4a3842cbcec8ebca7c2898d57dfaa5ac2bbb160a33911fee3f826e6e149d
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.w, cb1[56].w, cb1[56].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 2: add r1.xyz, r0.xyzx, -cb1[56].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r1.xyz, r0.wwww, r1.xyzx, cb1[56].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r2.xyzw, cb1[56].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r0.w, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mad r2.xyz, r0.wwww, r2.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: ge r0.w, cb1[56].w, l(0x3f000000)
    r0.w = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 8: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 9: mad r0.xyz, r0.xyzx, r2.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r1.xyz, cb1[15].xyzx, cb1[27].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r2.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 13: mad_sat r0.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 14: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 16: itof r0.w, cb1[20].x
    arithmetic = float4(asint(uint4(asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline))));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: lt r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 18: if_nz r0.w
    if ((r0.wwww).x != 0u) {
        // DXBC 19: ieq r0.w, cb1[19].z, l(0x00000000)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 20: ge r1.x, l(0x00000000), cb1[19].w
        r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
        // DXBC 21: or r0.w, r0.w, r1.x
        r0.w = ((r0.wwww | r1.xxxx)).w;
        // DXBC 22: if_z r0.w
        if ((r0.wwww).x == 0u) {
            // DXBC 23: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r1.xy = asuint(arithmetic).xy;
            // DXBC 24: mov r1.z, l(0x00000000)
            r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 25: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
            r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
            // DXBC 26: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r2.xy = asuint(arithmetic).xy;
            // DXBC 27: mov r2.z, l(0x00000000)
            r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 28: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
            r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
            // DXBC 29: div r3.xy, v0.xyxx, cb0[22].xyxx
            arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r3.xy = asuint(arithmetic).xy;
            // DXBC 30: add r3.z, -r3.y, l(0x3f800000)
            arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.z = asuint(arithmetic).z;
            // DXBC 31: mov r3.w, l(0x00000000)
            r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
            // DXBC 32: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
            r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
            // DXBC 33: add r2.xyz, -r1.xyzx, r2.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 34: dp3 r0.w, r2.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r0.w = asuint(arithmetic).w;
            // DXBC 35: max r0.w, r0.w, l(0x38d1b717)
            arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 36: add r1.xyz, -r1.xyzx, r3.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 37: dp3 r1.x, r1.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r1.x = asuint(arithmetic).x;
            // DXBC 38: div r0.w, r1.x, r0.w
            arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
            r0.w = asuint(arithmetic).w;
            // DXBC 39: add r0.w, r0.w, l(0xbf000000)
            arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
            r0.w = asuint(arithmetic).w;
            // DXBC 40: mad r0.w, r0.w, cb1[19].x, l(0x3f000000)
            arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 41: add_sat r0.w, r0.w, cb1[19].y
            arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
            r0.w = asuint(arithmetic).w;
            // DXBC 42: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
            arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 43: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
            arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 44: add r2.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 45: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 46: mul r3.xyz, r0.xyzx, r1.xyzx
            arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 47: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
            arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 48: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 49: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 50: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r6.xyz = asuint(arithmetic).xyz;
            // DXBC 51: mul r7.xyz, r5.xyzx, r6.xyzx
            arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 52: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
            arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 53: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 54: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 55: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
            r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
            // DXBC 56: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 57: ieq r0.w, cb1[19].z, l(0x00000005)
            r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
            // DXBC 58: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 59: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
            r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
            // DXBC 60: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
            // DXBC 61: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
            arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 62: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
            arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 63: add r3.xyz, -r0.xyzx, r3.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 64: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 65: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
            r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
            // DXBC 66: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
            r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
            // DXBC 67: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
            // DXBC 68: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
            // DXBC 69: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
            // DXBC 70: add r1.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 71: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r0.xyz = asuint(arithmetic).xyz;
            // DXBC 72: endif
        }
        // DXBC 73: endif
    }
    // DXBC 74: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 75: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 76: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mov o0.w, cb1[15].w
    o0.w = (uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w))).w;
    // DXBC 79: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 27, parameter blob 25, DXBC SHA256 01b832d662f0f4d99305818037cfe7dbfedea3017825363203f59f3fa3323891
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.w, cb1[56].w, cb1[56].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 2: add r1.xyz, r0.xyzx, -cb1[56].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r1.xyz, r0.wwww, r1.xyzx, cb1[56].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r2.xyzw, cb1[56].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r0.w, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mad r2.xyz, r0.wwww, r2.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: ge r0.w, cb1[56].w, l(0x3f000000)
    r0.w = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 8: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 9: mad r0.xyz, r0.xyzx, r2.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: min r2.xyz, r1.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r1.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 13: add r2.xyz, -r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 14: max r1.xyz, r1.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r1.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r1.xyz, r1.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r1.xyz, r1.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r3.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r3.xyz, r2.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r3.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r3.xyz, r1.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r3.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r2.xyw, r2.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 26: mul r0.xyz, r0.xyzx, r2.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r2.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r2.xyw, cb1[44].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 28: mad r1.xyw, r1.yyyy, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 29: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: add r1.xyw, cb1[45].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 31: mad r1.xyw, r2.zzzz, r1.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 32: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r1.xyw, cb1[46].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 34: mad r1.xyz, r1.zzzz, r1.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 36: mul r1.xyz, cb1[15].xyzx, cb1[27].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 37: add r2.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 38: mad_sat r0.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 39: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 40: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 41: itof r0.w, cb1[20].x
    arithmetic = float4(asint(uint4(asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline))));
    r0.w = asuint(arithmetic).w;
    // DXBC 42: lt r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 43: if_nz r0.w
    if ((r0.wwww).x != 0u) {
        // DXBC 44: ieq r0.w, cb1[19].z, l(0x00000000)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 45: ge r1.x, l(0x00000000), cb1[19].w
        r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
        // DXBC 46: or r0.w, r0.w, r1.x
        r0.w = ((r0.wwww | r1.xxxx)).w;
        // DXBC 47: if_z r0.w
        if ((r0.wwww).x == 0u) {
            // DXBC 48: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r1.xy = asuint(arithmetic).xy;
            // DXBC 49: mov r1.z, l(0x00000000)
            r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 50: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
            r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
            // DXBC 51: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r2.xy = asuint(arithmetic).xy;
            // DXBC 52: mov r2.z, l(0x00000000)
            r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 53: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
            r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
            // DXBC 54: div r3.xy, v0.xyxx, cb0[22].xyxx
            arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r3.xy = asuint(arithmetic).xy;
            // DXBC 55: add r3.z, -r3.y, l(0x3f800000)
            arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.z = asuint(arithmetic).z;
            // DXBC 56: mov r3.w, l(0x00000000)
            r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
            // DXBC 57: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
            r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
            // DXBC 58: add r2.xyz, -r1.xyzx, r2.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 59: dp3 r0.w, r2.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r0.w = asuint(arithmetic).w;
            // DXBC 60: max r0.w, r0.w, l(0x38d1b717)
            arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 61: add r1.xyz, -r1.xyzx, r3.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 62: dp3 r1.x, r1.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r1.x = asuint(arithmetic).x;
            // DXBC 63: div r0.w, r1.x, r0.w
            arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
            r0.w = asuint(arithmetic).w;
            // DXBC 64: add r0.w, r0.w, l(0xbf000000)
            arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
            r0.w = asuint(arithmetic).w;
            // DXBC 65: mad r0.w, r0.w, cb1[19].x, l(0x3f000000)
            arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 66: add_sat r0.w, r0.w, cb1[19].y
            arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
            r0.w = asuint(arithmetic).w;
            // DXBC 67: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
            arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 68: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
            arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 69: add r2.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 70: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 71: mul r3.xyz, r0.xyzx, r1.xyzx
            arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 72: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
            arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 73: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 74: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 75: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r6.xyz = asuint(arithmetic).xyz;
            // DXBC 76: mul r7.xyz, r5.xyzx, r6.xyzx
            arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 77: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
            arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 78: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 79: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 80: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
            r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
            // DXBC 81: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 82: ieq r0.w, cb1[19].z, l(0x00000005)
            r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
            // DXBC 83: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 84: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
            r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
            // DXBC 85: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
            // DXBC 86: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
            arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 87: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
            arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 88: add r3.xyz, -r0.xyzx, r3.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 89: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 90: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
            r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
            // DXBC 91: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
            r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
            // DXBC 92: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
            // DXBC 93: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
            // DXBC 94: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
            // DXBC 95: add r1.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 96: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r0.xyz = asuint(arithmetic).xyz;
            // DXBC 97: endif
        }
        // DXBC 98: endif
    }
    // DXBC 99: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 100: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 101: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 103: mov o0.w, cb1[15].w
    o0.w = (uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w))).w;
    // DXBC 104: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 8
// Native vertex blob 28, parameter blob 0, DXBC SHA256 3af0d7bfd9809f1b093578a31cd7ab18849402154a3cd17e92039acbe6b7d3b3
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
    // DXBC 28: mul r0.z, r0.z, cb2[48].y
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

#if LIVE_MODEL_VERTEX_PROGRAM == 9
// Native vertex blob 30, parameter blob 29, DXBC SHA256 0b6174544fc45a23a8903d0651b05fc429809adfae9e75a6b1e49e74d4092fc3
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 10
// Native fragment blob 33, parameter blob 31, DXBC SHA256 c9c71c818febfa375067a180af4660112202575ed241dcfde0bb4a5115446c16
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 11
// Native fragment blob 34, parameter blob 32, DXBC SHA256 2273953c33221f1e8910bbb4ad7e059ca46782004cd0e17a2a29b7c8d34b6a84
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

#if LIVE_MODEL_VERTEX_PROGRAM == 12
// Native vertex blob 35, parameter blob 2, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 13
// Native fragment blob 36, parameter blob 2, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 14
// Native vertex blob 38, parameter blob 37, DXBC SHA256 446717f9776e668f7ce3a5051bf53742705c3ab98d52ceab495e257a332b073e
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
    // DXBC 28: mul r0.z, r0.z, cb2[48].y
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 15
// Native fragment blob 40, parameter blob 39, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 16
// Native fragment blob 41, parameter blob 39, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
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
