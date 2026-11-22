// Native source: Gallop/3D/Chara/ToonHair/TSERAEm
// Asset path: assets/_gallop/resources/shader/3d/character/charactertoonhairtseraem.shader
// Native pathID: -3718570825706454482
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
// Native byte offsets: 224
float _Cutoff;
// Native byte offsets: 400
float4 _DirtRate;
// Native byte offsets: 416
float _DirtScale;
// Native byte offsets: 464
float4 _EmissiveColor;
// Native byte offsets: 480
float _EmissiveIntensity;
// Native byte offsets: 484
float _EmissiveRimIntensity;
// Native byte offsets: 488
float _EmissiveRimPower;
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
// Native byte offsets: 544
float3 _FaceCenterPos;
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
// Native byte offsets: 512
float _HairNormalBlend;
// Native byte offsets: 592
float4 _HightLightColor;
// Native byte offsets: 576
float4 _HightLightParam;
// Native byte offsets: 492
float _IsEmissiveRimCenter;
// Native byte offsets: 320
int _IsGradientOutline;
// Native byte offsets: 368
int _IsGradientScreenMode;
// Native byte offsets: 432
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 336, 656, 672
float4 _MaskColorB1;
// Native byte offsets: 352, 672, 688
float4 _MaskColorB2;
// Native byte offsets: 304, 624, 640
float4 _MaskColorG1;
// Native byte offsets: 320, 640, 656
float4 _MaskColorG2;
// Native byte offsets: 272, 592, 608
float4 _MaskColorR1;
// Native byte offsets: 288, 608, 624
float4 _MaskColorR2;
// Native byte offsets: 768
float4 _MaskToonColorB1;
// Native byte offsets: 784
float4 _MaskToonColorB2;
// Native byte offsets: 736
float4 _MaskToonColorG1;
// Native byte offsets: 752
float4 _MaskToonColorG2;
// Native byte offsets: 704
float4 _MaskToonColorR1;
// Native byte offsets: 720
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 560
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 832
float4 _OutlineColor;
// Native byte offsets: 708, 820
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
// Native byte offsets: 832
float _UVEmissivePower;
// Native byte offsets: 816
float4 _UVEmissiveRange;
// Native byte offsets: 800
float4 _UVEmissiveScroll;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 556
int _UseOriginalDirectionalLight;
// Native byte offsets: 572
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
// Native vertex blob 1, parameter blob 0, DXBC SHA256 14eb768db1a4a3d8f75d1902a548f0f7482c1cab23bc142a81857f8f591f6a60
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
    result.texcoord10.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 e271722b8849a30b09d726a3a11341063d1e48b47f6f015cbd54417dbe6eb176
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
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
    // DXBC 3: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 4: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 548e912b1eb27c6f8b33f2d698b0fdf2ace0f56d6438fe099f8dd5155609d7a9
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
    // DXBC 20: add r0.x, v3.z, l(0xbf800000)
    arithmetic = asfloat(v3.zzzz) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 21: mad r0.x, cb2[32].x, r0.x, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_HairNormalBlend), asuint(_HairNormalBlend), asuint(_HairNormalBlend), asuint(_HairNormalBlend))), asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 22: add r0.yzw, r1.xxyz, -cb2[34].xxyz
    arithmetic = asfloat(r1.xxyz) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z)) ^ 0x80000000u));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 23: dp3 r1.w, r0.yzwy, r0.yzwy
    arithmetic = (dot((asfloat(r0.yzwy)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 24: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 25: mul r0.yzw, r0.yyzw, r1.wwww
    arithmetic = asfloat(r0.yyzw) * asfloat(r1.wwww);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 26: dp3 r1.w, v2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 27: sqrt r1.w, r1.w
    arithmetic = sqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 28: ge r2.x, l(0x3727c5ac), r1.w
    r2.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).x;
    // DXBC 29: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 30: add r2.y, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.w, r2.x, r2.y, r1.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 32: div r2.xyz, v2.xyzx, r1.wwww
    arithmetic = asfloat(v2.xyzx) / asfloat(r1.wwww);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r3.xyz, -r2.xyzx, v2.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 34: ge r1.w, l(0x3f000000), cb2[16].z
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 35: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 36: mad r2.xyz, r1.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r3.xyz, r2.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mad r3.xyz, cb1[0].xyzx, r2.xxxx, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r2.xxxx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mad r3.xyz, cb1[2].xyzx, r2.zzzz, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r2.zzzz), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 40: dp3 r1.w, r3.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 41: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 42: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 43: mad r1.w, r1.w, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 44: mul r4.xyz, r0.yzwy, r1.wwww
    arithmetic = asfloat(r0.yzwy) * asfloat(r1.wwww);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 45: mad r0.yzw, r0.yyzw, r1.wwww, -r3.xxyz
    arithmetic = mad(asfloat(r0.yyzw), asfloat(r1.wwww), asfloat((r3.xxyz ^ 0x80000000u)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 46: dp3 r1.w, r3.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 47: mul r0.x, r0.x, |r1.w|
    arithmetic = asfloat(r0.xxxx) * asfloat((r1.wwww & 0x7fffffffu));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: mad o2.xyz, r0.xxxx, r0.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yzwy), asfloat(r3.xyzx));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mov o4.xyz, r3.xyzx
    o4.xyz = (r3.xyzx).xyz;
    // DXBC 50: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 51: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 52: add r0.x, r1.y, -cb2[36].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 53: div_sat r0.x, r0.x, cb2[36].y
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y))));
    r0.x = asuint(arithmetic).x;
    // DXBC 54: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 55: mul r0.yzw, cb0[65].xxyz, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 56: mad r0.yzw, cb0[64].xxyz, cb1[1].xxxx, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 57: mad r0.yzw, cb0[66].xxyz, cb1[1].zzzz, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 58: mad r0.yzw, cb0[67].xxyz, cb1[1].wwww, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 59: mul r0.yzw, r2.yyyy, r0.yyzw
    arithmetic = asfloat(r2.yyyy) * asfloat(r0.yyzw);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 60: mul r1.xyz, cb0[65].xyzx, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 61: mad r1.xyz, cb0[64].xyzx, cb1[0].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r1.xyz, cb0[66].xyzx, cb1[0].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mad r1.xyz, cb0[67].xyzx, cb1[0].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 64: mad r0.yzw, r1.xxyz, r2.xxxx, r0.yyzw
    arithmetic = mad(asfloat(r1.xxyz), asfloat(r2.xxxx), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 65: mul r1.xyz, cb0[65].xyzx, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mad r1.xyz, cb0[64].xyzx, cb1[2].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 67: mad r1.xyz, cb0[66].xyzx, cb1[2].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r1.xyz, cb0[67].xyzx, cb1[2].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mad o6.xyz, r1.xyzx, r2.zzzz, r0.yzwy
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.zzzz), asfloat(r0.yzwy));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mad r0.y, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 71: exp o7.x, r0.y
    arithmetic = exp2(asfloat(r0.yyyy));
    o7.x = asuint(arithmetic).x;
    // DXBC 72: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 73: add r0.y, -r0.x, l(0x40000000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 74: mad r0.z, -r0.x, l(0x40000000), l(0x40400000)
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 75: mul r0.yw, r0.yyyx, r0.xxxx
    arithmetic = asfloat(r0.yyyx) * asfloat(r0.xxxx);
    r0.yw = asuint(arithmetic).yw;
    // DXBC 76: mad r0.z, r0.w, r0.z, -r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.zzzz), asfloat((r0.yyyy ^ 0x80000000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 77: ge r1.xyz, cb2[36].zzzz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000)
    r1.xyz = ((uint4(asfloat(uint4(asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z))) >= asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u))) * 0xffffffffu)).xyz;
    // DXBC 78: and r1.xyz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r1.xyz = ((r1.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 79: mad r0.y, r1.x, r0.z, r0.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 80: mad r0.y, -r0.x, r0.x, r0.y
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 81: mad r0.y, r1.y, r0.y, r0.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat(r0.wwww));
    r0.y = asuint(arithmetic).y;
    // DXBC 82: add r0.y, -r0.x, r0.y
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 83: mad r0.x, r1.z, r0.y, r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 84: mul o8.xyz, r0.xxxx, cb2[37].xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_HightLightColor.x), asuint(_HightLightColor.y), asuint(_HightLightColor.z), asuint(_HightLightColor.x)));
    o8.xyz = asuint(arithmetic).xyz;
    // DXBC 85: mov o8.w, r0.x
    o8.w = (r0.xxxx).w;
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
// Native fragment blob 11, parameter blob 9, DXBC SHA256 948a1edd845b55b079b80a855788538099bedc7263e6897a9ffe8ff70a614761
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.z, r0.z, cb1[14].x
    r0.z = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).z;
    // DXBC 2: discard_nz r0.z
    if ((r0.zzzz).x != 0u) discard;
    // DXBC 3: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r2.xyzw, v1.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r0.z, r2.x, cb1[52].x
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 6: mov_sat r0.w, r0.z
    arithmetic = saturate(asfloat(r0.zzzz));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: sample_b r2.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: itof r2.x, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r2.x = asuint(arithmetic).x;
    // DXBC 11: add r2.yz, r2.yyzy, l(0x00000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r2.yyzy) + asfloat(uint4(0x00000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 12: mad r2.xy, r2.xxxx, r2.yzyy, l(0x00000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzyy), asfloat(uint4(0x00000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 13: add r3.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r2.z, r3.xyzx, r3.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 15: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 16: mul r3.xyz, r2.zzzz, r3.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: dp3 r2.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 18: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 19: mul r4.xyz, r2.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: dp3 r2.z, cb1[35].xyzx, cb1[35].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 21: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 22: itof r2.w, cb1[34].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.w = asuint(arithmetic).w;
    // DXBC 23: ge r2.w, r2.w, l(0x3f800000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 24: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 25: mad r5.xyz, cb1[35].xyzx, r2.zzzz, -r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.zzzz), asfloat((r4.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mad r4.xyz, r2.wwww, r5.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r5.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 27: dp3 r2.z, v2.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 28: mul r2.w, r2.z, l(0x3f000000)
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 29: mad r2.z, r2.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 30: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 31: mad r0.x, -r0.x, r2.z, r3.w
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r2.zzzz), asfloat(r3.wwww));
    r0.x = asuint(arithmetic).x;
    // DXBC 32: div r0.x, r0.x, cb1[4].x
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.x = asuint(arithmetic).x;
    // DXBC 33: add_sat r0.x, r0.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 34: ge r2.z, l(0x00000000), cb1[4].x
    r2.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).z;
    // DXBC 35: and r2.z, r2.z, l(0x3f800000)
    r2.z = ((r2.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 36: mad r0.x, r2.z, -r0.x, r0.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 37: sample_b r5.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 38: mul r5.xyz, r5.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mul r5.xyz, r5.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 40: add r2.z, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.z = asuint(arithmetic).z;
    // DXBC 41: mul r2.z, r2.z, cb1[35].w
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r2.z = asuint(arithmetic).z;
    // DXBC 42: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 43: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 44: dp2 r2.z, r2.zzzz, r2.wwww
    arithmetic = (dot((asfloat(r2.zzzz)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 45: add r2.z, -r2.z, l(0x3f800000)
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.z = asuint(arithmetic).z;
    // DXBC 46: mul r2.z, r0.w, r2.z
    arithmetic = asfloat(r0.wwww) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 47: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 48: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 49: mul r3.w, r2.z, r3.w
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 50: add r6.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad r6.xyz, r3.wwww, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 52: movc r7.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r7.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 53: mul r7.xyz, r2.zzzz, r7.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad r1.xyz, r1.xyzx, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 55: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 56: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 57: mul r3.w, r2.z, r3.w
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 58: add r6.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 59: mad r6.xyz, r3.wwww, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 60: movc r7.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r7.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 61: mul r7.xyz, r2.zzzz, r7.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r5.xyz, r5.xyzx, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 63: add r5.xyz, -r1.xyzx, r5.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 64: mad r1.xyz, r0.xxxx, r5.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r5.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 65: sample_b r5.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 66: mul r5.xyz, r5.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 67: dp3 r2.z, r5.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 68: ge r2.w, l(0x80000000), cb1[10].w
    r2.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 69: movc r2.w, r2.w, l(0x3f800000), l(0xbf800000)
    r2.w = (LiveModelSelect(r2.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 70: mov r5.x, cb0[64].x
    r5.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 71: mov r5.y, cb0[65].x
    r5.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 72: mov r5.z, cb0[66].x
    r5.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 73: ge r3.w, l(0x80000000), cb1[11].x
    r3.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 74: movc r3.w, r3.w, l(0x3f800000), l(0xbf800000)
    r3.w = (LiveModelSelect(r3.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 75: mov r6.x, cb0[64].y
    r6.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 76: mov r6.y, cb0[65].y
    r6.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 77: mov r6.z, cb0[66].y
    r6.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 78: mad r7.xyz, r5.xyzx, r2.wwww, -r3.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r2.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r7.xyz, |cb1[10].wwww|, r7.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r3.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r8.xyz, r6.xyzx, r3.wwww, -r7.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r3.wwww), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mad r7.xyz, |cb1[11].xxxx|, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 82: dp3 r2.w, r7.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 83: add r3.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r3.w = asuint(arithmetic).w;
    // DXBC 84: add r3.w, -r2.w, r3.w
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 85: div r3.w, r3.w, cb1[8].y
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 86: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 87: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 88: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 89: mul r3.w, r3.w, cb1[9].w
    arithmetic = asfloat(r3.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r3.w = asuint(arithmetic).w;
    // DXBC 90: mul r3.w, r2.y, r3.w
    arithmetic = asfloat(r2.yyyy) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 91: ge r7.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r7.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 92: movc r7.xy, r7.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r7.xy = (LiveModelSelect(r7.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 93: mad r5.xyz, r5.xyzx, r7.xxxx, -r3.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r7.xxxx), asfloat((r3.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mad r5.xyz, |cb1[13].yyyy|, r5.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r5.xyzx), asfloat(r3.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r6.xyz, r6.xyzx, r7.yyyy, -r5.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r7.yyyy), asfloat((r5.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r5.xyz, |cb1[13].zzzz|, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 97: dp3 r4.w, r5.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 98: add r5.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r5.x = asuint(arithmetic).x;
    // DXBC 99: add r4.w, -r4.w, r5.x
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r5.xxxx);
    r4.w = asuint(arithmetic).w;
    // DXBC 100: div r4.w, r4.w, cb1[11].z
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r4.w = asuint(arithmetic).w;
    // DXBC 101: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 102: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 103: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 104: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 105: mul r2.y, r2.y, r4.w
    arithmetic = asfloat(r2.yyyy) * asfloat(r4.wwww);
    r2.y = asuint(arithmetic).y;
    // DXBC 106: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 107: mad r4.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 108: max r4.w, r4.w, l(0x00000000)
    arithmetic = max(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 109: log r2.w, r2.w
    arithmetic = log2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 110: mul r2.w, r2.w, r4.w
    arithmetic = asfloat(r2.wwww) * asfloat(r4.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 111: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 112: min r2.w, r2.w, l(0x3f800000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 113: mul r0.y, r0.y, r2.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 114: mul r5.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 115: mul r5.xyz, r0.yyyy, r5.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 116: max r5.xyz, r5.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r5.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 117: add r1.xyz, r1.xyzx, r5.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 118: add r5.xy, v1.xyxx, -cb1[51].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x)) ^ 0x80000000u));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 119: add r5.xy, r5.xyxx, cb1[50].xyxx
    arithmetic = asfloat(r5.xyxx) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x)));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 120: mul r5.zw, r5.xxxy, cb1[51].zzzw
    arithmetic = asfloat(r5.xxxy) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)));
    r5.zw = asuint(arithmetic).zw;
    // DXBC 121: ge r5.zw, r5.zzzw, -r5.zzzw
    r5.zw = ((uint4(asfloat(r5.zzzw) >= asfloat((r5.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 122: movc r5.zw, r5.zzzw, cb1[51].zzzw, -cb1[51].zzzw
    r5.zw = (LiveModelSelect(r5.zzzw, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)) ^ 0x80000000u))).zw;
    // DXBC 123: div r6.xy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r5.zwzz
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r5.zwzz);
    r6.xy = asuint(arithmetic).xy;
    // DXBC 124: mul r5.xy, r5.xyxx, r6.xyxx
    arithmetic = asfloat(r5.xyxx) * asfloat(r6.xyxx);
    r5.xy = asuint(arithmetic).xy;
    // DXBC 125: frc r5.xy, r5.xyxx
    arithmetic = frac(asfloat(r5.xyxx));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 126: mad r5.xy, r5.zwzz, r5.xyxx, cb1[51].xyxx
    arithmetic = mad(asfloat(r5.zwzz), asfloat(r5.xyxx), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x))));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 127: sample_b r5.xyzw, r5.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r5.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 128: mul r5.xyz, r5.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mad_sat r1.xyz, r5.xyzx, r0.zzzz, r1.xyzx
    arithmetic = saturate(mad(asfloat(r5.xyzx), asfloat(r0.zzzz), asfloat(r1.xyzx)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 130: add r5.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r0.xyz, r0.xxxx, r5.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r5.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 132: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 133: mad r0.xyz, r2.zzzz, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 134: add r1.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 135: mul r1.xy, r1.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 136: sample_b r5.xyzw, r1.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 137: mul r1.xyz, r0.xyzx, r5.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 138: mul r2.x, r2.x, cb1[3].y
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.x = asuint(arithmetic).x;
    // DXBC 139: mad r1.xyz, r1.xyzx, cb1[3].zzzz, -r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r0.xyzx ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 140: mad r0.xyz, r2.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 141: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 142: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 143: dp3 r2.x, r4.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 144: max r2.x, r2.x, l(0x00000000)
    arithmetic = max(asfloat(r2.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 145: mul r1.xyz, r3.wwww, r1.xyzx
    arithmetic = asfloat(r3.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 146: add r2.w, r2.x, cb1[10].x
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.w = asuint(arithmetic).w;
    // DXBC 147: add r2.w, r2.w, cb1[10].z
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 148: mul r1.xyz, r1.xyzx, r2.wwww
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.wwww);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 149: mul r4.xy, r1.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 150: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 151: add r5.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 152: mad r5.xyz, cb1[13].xxxx, r5.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r5.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 153: mul r5.xyz, r2.yyyy, r5.xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 154: add r1.x, r2.x, cb1[13].w
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 155: mul r2.xyw, r1.xxxx, r5.xyxz
    arithmetic = asfloat(r1.xxxx) * asfloat(r5.xyxz);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 156: mad r0.xyz, r2.xywx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 157: add r1.x, r4.y, r4.x
    arithmetic = asfloat(r4.yyyy) + asfloat(r4.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 158: mad r1.x, r1.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 159: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 160: movc r1.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 161: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 162: mad r0.xyz, r2.zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 163: add r1.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 164: mad r1.xyz, r0.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 166: dp3_sat r0.w, r3.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r3.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 167: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 168: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 169: mul r0.w, r0.w, cb1[30].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 170: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 171: add r2.x, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 172: add r2.x, -r0.w, r2.x
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 173: mad r0.w, cb1[30].w, r2.x, r0.w
    arithmetic = mad(asfloat(uint4(asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter))), asfloat(r2.xxxx), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 174: mul r0.w, r0.w, cb1[30].y
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 175: mul r0.w, r0.w, cb1[30].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 176: max r0.w, r0.w, cb1[30].x
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity))));
    r0.w = asuint(arithmetic).w;
    // DXBC 177: add r2.x, -r2.z, l(0x3f800000)
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 178: mul r0.w, r0.w, r2.x
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 179: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 180: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 181: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 182: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 183: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 184: mad r2.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 185: add r3.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 186: mad r0.xyz, v8.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 187: ge r3.xy, cb1[36].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 188: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 189: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mad r0.xyz, r3.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 191: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 192: mad r0.xyz, r3.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 193: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 194: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 195: mul o0.w, r1.w, cb1[15].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 196: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 197: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 198: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 199: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 200: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 201: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 202: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 203: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 204: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 205: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 206: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 207: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 208: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 209: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 210: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 211: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 212: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 213: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 214: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 215: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 216: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 217: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 218: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 219: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 220: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 221: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 222: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 223: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 224: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 225: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 226: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 227: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 228: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 229: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 230: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 231: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 232: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 233: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 234: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 235: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 236: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 237: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 238: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 239: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 240: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 241: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 242: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 243: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 244: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 245: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 246: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 247: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 248: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 249: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 250: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 251: endif
    }
    // DXBC 252: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 253: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 254: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 255: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 256: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 15, parameter blob 10, DXBC SHA256 d15d1eeec44f7899e37b7feae85cf2eac786546761dd31ba07aedefc915c6367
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.z, r0.z, cb1[14].x
    r0.z = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).z;
    // DXBC 2: discard_nz r0.z
    if ((r0.zzzz).x != 0u) discard;
    // DXBC 3: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r2.xyzw, v1.xyxx, t9.xyzw, s9, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r0.z, r2.x, cb1[52].x
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 6: mov_sat r0.w, r0.z
    arithmetic = saturate(asfloat(r0.zzzz));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r4.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r4.xyz, r3.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r4.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r4.xyz, cb1[40].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r4.xyz, r3.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r4.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r4.xyz, r2.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r4.xyz, cb1[42].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mad r4.xyz, r3.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 30: add r4.xyz, cb1[43].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mad r4.xyz, r2.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 34: sample_b r4.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: itof r2.w, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r2.w = asuint(arithmetic).w;
    // DXBC 36: add r4.xy, r4.yzyy, l(0x80000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.yzyy) + asfloat(uint4(0x80000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 37: mad r4.xy, r2.wwww, r4.xyxx, l(0x00000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r4.xyxx), asfloat(uint4(0x00000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 38: add r5.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 39: dp3 r2.w, r5.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 40: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 41: mul r5.xyz, r2.wwww, r5.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 42: dp3 r2.w, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 43: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 44: mul r6.xyz, r2.wwww, cb0[6].xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 45: dp3 r2.w, cb1[35].xyzx, cb1[35].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 46: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 47: itof r3.w, cb1[34].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r3.w = asuint(arithmetic).w;
    // DXBC 48: ge r3.w, r3.w, l(0x3f800000)
    r3.w = ((uint4(asfloat(r3.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 49: and r3.w, r3.w, l(0x3f800000)
    r3.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 50: mad r7.xyz, cb1[35].xyzx, r2.wwww, -r6.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.wwww), asfloat((r6.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad r6.xyz, r3.wwww, r7.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r7.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 52: dp3 r2.w, v2.xyzx, r6.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(r6.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 53: mul r3.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 54: mad r2.w, r2.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 55: add r4.z, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r4.z = asuint(arithmetic).z;
    // DXBC 56: mad r0.x, -r0.x, r2.w, r4.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r2.wwww), asfloat(r4.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 57: div r0.x, r0.x, cb1[4].x
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.x = asuint(arithmetic).x;
    // DXBC 58: add_sat r0.x, r0.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 59: ge r2.w, l(0x00000000), cb1[4].x
    r2.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 60: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 61: mad r0.x, r2.w, -r0.x, r0.x
    arithmetic = mad(asfloat(r2.wwww), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 62: sample_b r7.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r7.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: add r8.xyz, cb1[44].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 64: mad r8.xyz, r3.xxxx, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mul r7.xyz, r7.xyzx, r8.xyzx
    arithmetic = asfloat(r7.xyzx) * asfloat(r8.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 66: add r8.xyz, cb1[45].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 67: mad r8.xyz, r2.xxxx, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mul r7.xyz, r7.xyzx, r8.xyzx
    arithmetic = asfloat(r7.xyzx) * asfloat(r8.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 69: add r8.xyz, cb1[46].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mad r8.xyz, r3.yyyy, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r8.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 71: mul r7.xyz, r7.xyzx, r8.xyzx
    arithmetic = asfloat(r7.xyzx) * asfloat(r8.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 72: add r8.xyz, cb1[47].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 73: mad r2.xyw, r2.yyyy, r8.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r8.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 74: mul r2.xyw, r2.xyxw, r7.xyxz
    arithmetic = asfloat(r2.xyxw) * asfloat(r7.xyxz);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 75: add r7.xyz, cb1[48].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mad r3.xyz, r3.zzzz, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mul r2.xyw, r2.xyxw, r3.xyxz
    arithmetic = asfloat(r2.xyxw) * asfloat(r3.xyxz);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 78: add r3.xyz, cb1[49].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r3.xyz, r2.zzzz, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul r2.xyz, r2.xywx, r3.xyzx
    arithmetic = asfloat(r2.xywx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 82: mul r2.xyz, r2.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 83: add r2.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 84: mul r2.w, r2.w, cb1[35].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r2.w = asuint(arithmetic).w;
    // DXBC 85: min r3.x, r3.w, l(0x00000000)
    arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 86: add r3.x, r3.x, l(0x3f000000)
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 87: dp2 r2.w, r2.wwww, r3.xxxx
    arithmetic = (dot((asfloat(r2.wwww)).xy, (asfloat(r3.xxxx)).xy)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 88: add r2.w, -r2.w, l(0x3f800000)
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 89: mul r2.w, r0.w, r2.w
    arithmetic = asfloat(r0.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 90: ge r3.x, l(0x3f000000), cb1[6].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 91: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 92: mul r3.y, r2.w, r3.y
    arithmetic = asfloat(r2.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 93: add r7.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mad r3.yzw, r3.yyyy, r7.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r7.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 95: movc r7.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r7.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 96: mul r7.xyz, r2.wwww, r7.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 97: mad r1.xyz, r1.xyzx, r3.yzwy, r7.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r3.yzwy), asfloat(r7.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 98: ge r3.x, l(0x3f000000), cb1[7].w
    r3.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 99: and r3.y, r3.x, l(0x3f800000)
    r3.y = ((r3.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 100: mul r3.y, r2.w, r3.y
    arithmetic = asfloat(r2.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 101: add r7.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r3.yzw, r3.yyyy, r7.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r7.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 103: movc r7.xyz, r3.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r7.xyz = (LiveModelSelect(r3.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 104: mul r7.xyz, r2.wwww, r7.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad r2.xyz, r2.xyzx, r3.yzwy, r7.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r3.yzwy), asfloat(r7.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 106: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 107: mad r1.xyz, r0.xxxx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 108: sample_b r2.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 109: mul r2.xyz, r2.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 110: dp3 r2.x, r2.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 111: ge r2.y, l(0x80000000), cb1[10].w
    r2.y = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).y;
    // DXBC 112: mov r3.x, cb0[64].x
    r3.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 113: mov r3.y, cb0[65].x
    r3.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 114: mov r3.z, cb0[66].x
    r3.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 115: ge r2.z, l(0x80000000), cb1[11].x
    r2.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).z;
    // DXBC 116: movc r2.yz, r2.yyzy, l(0x00000000,0x3f800000,0x3f800000,0x00000000), l(0x00000000,0xbf800000,0xbf800000,0x00000000)
    r2.yz = (LiveModelSelect(r2.yyzy, uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u), uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u))).yz;
    // DXBC 117: mov r7.x, cb0[64].y
    r7.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 118: mov r7.y, cb0[65].y
    r7.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 119: mov r7.z, cb0[66].y
    r7.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 120: mad r8.xyz, r3.xyzx, r2.yyyy, -r5.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r2.yyyy), asfloat((r5.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 121: mad r8.xyz, |cb1[10].wwww|, r8.xyzx, r5.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r5.xyzx));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 122: mad r2.yzw, r7.xxyz, r2.zzzz, -r8.xxyz
    arithmetic = mad(asfloat(r7.xxyz), asfloat(r2.zzzz), asfloat((r8.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 123: mad r2.yzw, |cb1[11].xxxx|, r2.yyzw, r8.xxyz
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r2.yyzw), asfloat(r8.xxyz));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 124: dp3 r2.y, r2.yzwy, v4.xyzx
    arithmetic = (dot((asfloat(r2.yzwy)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 125: add r2.z, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r2.z = asuint(arithmetic).z;
    // DXBC 126: add r2.z, -r2.y, r2.z
    arithmetic = asfloat((r2.yyyy ^ 0x80000000u)) + asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 127: div r2.z, r2.z, cb1[8].y
    arithmetic = asfloat(r2.zzzz) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r2.z = asuint(arithmetic).z;
    // DXBC 128: add_sat r2.z, r2.z, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.zzzz) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 129: mul r2.z, r2.z, r2.z
    arithmetic = asfloat(r2.zzzz) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 130: mul r2.z, r2.z, r2.z
    arithmetic = asfloat(r2.zzzz) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 131: mul r2.z, r2.z, cb1[9].w
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.z = asuint(arithmetic).z;
    // DXBC 132: ge r4.zw, l(0x00000000, 0x00000000, 0x80000000, 0x80000000), cb1[13].yyyz
    r4.zw = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2)))) * 0xffffffffu)).zw;
    // DXBC 133: movc r4.zw, r4.zzzw, l(0x00000000,0x00000000,0x3f800000,0x3f800000), l(0x00000000,0x00000000,0xbf800000,0xbf800000)
    r4.zw = (LiveModelSelect(r4.zzzw, uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u), uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0xbf800000u))).zw;
    // DXBC 134: mad r3.xyz, r3.xyzx, r4.zzzz, -r5.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r4.zzzz), asfloat((r5.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r3.xyz, |cb1[13].yyyy|, r3.xyzx, r5.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r3.xyzx), asfloat(r5.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r7.xyz, r7.xyzx, r4.wwww, -r3.xyzx
    arithmetic = mad(asfloat(r7.xyzx), asfloat(r4.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 137: mad r3.xyz, |cb1[13].zzzz|, r7.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 138: dp3 r2.w, r3.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 139: add r3.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r3.x = asuint(arithmetic).x;
    // DXBC 140: add r2.w, -r2.w, r3.x
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(r3.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 141: div r2.w, r2.w, cb1[11].z
    arithmetic = asfloat(r2.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r2.w = asuint(arithmetic).w;
    // DXBC 142: add_sat r2.w, r2.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 143: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 144: mul r2.w, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 145: mul r2.w, r2.w, cb1[9].w
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.w = asuint(arithmetic).w;
    // DXBC 146: mul r2.zw, r4.yyyy, r2.zzzw
    arithmetic = asfloat(r4.yyyy) * asfloat(r2.zzzw);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 147: max r2.y, r2.y, l(0x00000000)
    arithmetic = max(asfloat(r2.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 148: mad r3.x, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 149: max r3.x, r3.x, l(0x00000000)
    arithmetic = max(asfloat(r3.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 150: log r2.y, r2.y
    arithmetic = log2(asfloat(r2.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 151: mul r2.y, r2.y, r3.x
    arithmetic = asfloat(r2.yyyy) * asfloat(r3.xxxx);
    r2.y = asuint(arithmetic).y;
    // DXBC 152: exp r2.y, r2.y
    arithmetic = exp2(asfloat(r2.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 153: min r2.y, r2.y, l(0x3f800000)
    arithmetic = min(asfloat(r2.yyyy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 154: mul r0.y, r0.y, r2.y
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 155: mul r3.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 156: mul r3.xyz, r0.yyyy, r3.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 157: max r3.xyz, r3.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r3.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r1.xyz, r1.xyzx, r3.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r3.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 159: add r3.xy, v1.xyxx, -cb1[51].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x)) ^ 0x80000000u));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 160: add r3.xy, r3.xyxx, cb1[50].xyxx
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 161: mul r3.zw, r3.xxxy, cb1[51].zzzw
    arithmetic = asfloat(r3.xxxy) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)));
    r3.zw = asuint(arithmetic).zw;
    // DXBC 162: ge r3.zw, r3.zzzw, -r3.zzzw
    r3.zw = ((uint4(asfloat(r3.zzzw) >= asfloat((r3.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 163: movc r3.zw, r3.zzzw, cb1[51].zzzw, -cb1[51].zzzw
    r3.zw = (LiveModelSelect(r3.zzzw, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)) ^ 0x80000000u))).zw;
    // DXBC 164: div r4.yz, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r3.zzwz
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r3.zzwz);
    r4.yz = asuint(arithmetic).yz;
    // DXBC 165: mul r3.xy, r3.xyxx, r4.yzyy
    arithmetic = asfloat(r3.xyxx) * asfloat(r4.yzyy);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 166: frc r3.xy, r3.xyxx
    arithmetic = frac(asfloat(r3.xyxx));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 167: mad r3.xy, r3.zwzz, r3.xyxx, cb1[51].xyxx
    arithmetic = mad(asfloat(r3.zwzz), asfloat(r3.xyxx), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x))));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 168: sample_b r3.xyzw, r3.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r3.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 169: mul r3.xyz, r3.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 170: mad_sat r1.xyz, r3.xyzx, r0.zzzz, r1.xyzx
    arithmetic = saturate(mad(asfloat(r3.xyzx), asfloat(r0.zzzz), asfloat(r1.xyzx)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 171: add r3.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 172: mad r0.xyz, r0.xxxx, r3.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 173: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 174: mad r0.xyz, r2.xxxx, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 175: add r1.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 176: mul r1.xy, r1.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 177: sample_b r3.xyzw, r1.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 178: mul r1.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 179: mul r2.y, r4.x, cb1[3].y
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.y = asuint(arithmetic).y;
    // DXBC 180: mad r1.xyz, r1.xyzx, cb1[3].zzzz, -r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r0.xyzx ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 181: mad r0.xyz, r2.yyyy, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 182: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 183: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 184: dp3 r2.y, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 185: max r2.y, r2.y, l(0x00000000)
    arithmetic = max(asfloat(r2.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 186: mul r1.xyz, r2.zzzz, r1.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 187: add r2.z, r2.y, cb1[10].x
    arithmetic = asfloat(r2.yyyy) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.z = asuint(arithmetic).z;
    // DXBC 188: add r2.z, r2.z, cb1[10].z
    arithmetic = asfloat(r2.zzzz) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.z = asuint(arithmetic).z;
    // DXBC 189: mul r1.xyz, r1.xyzx, r2.zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.zzzz);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mul r3.xy, r1.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 191: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 192: add r4.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 193: mad r4.xyz, cb1[13].xxxx, r4.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r4.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 194: mul r4.xyz, r2.wwww, r4.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 195: add r1.x, r2.y, cb1[13].w
    arithmetic = asfloat(r2.yyyy) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 196: mul r2.yzw, r1.xxxx, r4.xxyz
    arithmetic = asfloat(r1.xxxx) * asfloat(r4.xxyz);
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 197: mad r0.xyz, r2.yzwy, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.yzwy), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 198: add r1.x, r3.y, r3.x
    arithmetic = asfloat(r3.yyyy) + asfloat(r3.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 199: mad r1.x, r1.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 200: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 201: movc r1.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 202: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 203: mad r0.xyz, r2.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 204: add r1.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 205: mad r1.xyz, r0.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 206: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 207: dp3_sat r0.w, r5.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r5.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 208: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 209: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 210: mul r0.w, r0.w, cb1[30].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 211: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 212: add r2.y, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.y = asuint(arithmetic).y;
    // DXBC 213: add r2.y, -r0.w, r2.y
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 214: mad r0.w, cb1[30].w, r2.y, r0.w
    arithmetic = mad(asfloat(uint4(asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter))), asfloat(r2.yyyy), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 215: mul r0.w, r0.w, cb1[30].y
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 216: mul r0.w, r0.w, cb1[30].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 217: max r0.w, r0.w, cb1[30].x
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity))));
    r0.w = asuint(arithmetic).w;
    // DXBC 218: add r2.x, -r2.x, l(0x3f800000)
    arithmetic = asfloat((r2.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 219: mul r0.w, r0.w, r2.x
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 220: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 221: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 222: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 223: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 224: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 225: mad r2.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 226: add r3.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 227: mad r0.xyz, v8.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 228: ge r3.xy, cb1[36].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 229: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 230: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 231: mad r0.xyz, r3.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 232: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 233: mad r0.xyz, r3.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 234: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 235: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 236: mul o0.w, r1.w, cb1[15].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 237: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 238: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 239: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 240: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 241: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 242: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 243: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 244: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 245: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 246: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 247: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 248: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 249: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 250: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 251: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 252: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 253: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 254: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 255: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 256: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 257: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 258: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 259: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 260: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 261: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 262: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 263: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 264: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 265: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 266: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 267: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 268: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 269: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 270: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 271: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 272: mad r5.xyz, -r5.xyzx, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 273: add r5.xyz, -r0.xyzx, r5.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 274: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 275: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 276: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 277: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 278: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 279: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 280: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 281: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 282: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 283: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 284: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 285: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 286: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 287: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 288: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 289: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 290: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 291: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 292: endif
    }
    // DXBC 293: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 294: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 295: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 296: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 297: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 5
// Native fragment blob 18, parameter blob 9, DXBC SHA256 2d76eaf721ccefa26ee934b06deecc6ff505a02d3f5dce8ce1fc028450f81fc8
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.z, r0.z, cb1[14].x
    r0.z = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).z;
    // DXBC 2: discard_nz r0.z
    if ((r0.zzzz).x != 0u) discard;
    // DXBC 3: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r2.xyzw, v1.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _UVEmissiveMaskTex.SampleBias(sampler_UVEmissiveMaskTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r0.z, r2.x, cb1[52].x
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower), asuint(_UVEmissivePower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 6: mov_sat r0.w, r0.z
    arithmetic = saturate(asfloat(r0.zzzz));
    r0.w = asuint(arithmetic).w;
    // DXBC 7: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 8: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: sample_b r2.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: itof r2.x, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r2.x = asuint(arithmetic).x;
    // DXBC 11: add r2.yz, r2.yyzy, l(0x00000000, 0x80000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r2.yyzy) + asfloat(uint4(0x00000000u, 0x80000000u, 0xbf000000u, 0x00000000u));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 12: mad r2.xy, r2.xxxx, r2.yzyy, l(0x00000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzyy), asfloat(uint4(0x00000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 13: add r3.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r2.z, r3.xyzx, r3.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 15: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 16: mul r3.xyz, r2.zzzz, r3.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: dp3 r2.z, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 18: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 19: mul r4.xyz, r2.zzzz, cb0[6].xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 20: dp3 r2.z, cb1[35].xyzx, cb1[35].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 21: rsq r2.z, r2.z
    arithmetic = rsqrt(asfloat(r2.zzzz));
    r2.z = asuint(arithmetic).z;
    // DXBC 22: itof r2.w, cb1[34].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.w = asuint(arithmetic).w;
    // DXBC 23: ge r2.w, r2.w, l(0x3f800000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 24: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 25: mad r5.xyz, cb1[35].xyzx, r2.zzzz, -r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.zzzz), asfloat((r4.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mad r4.xyz, r2.wwww, r5.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r5.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 27: dp3 r2.z, v2.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 28: mul r2.w, r2.z, l(0x3f000000)
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 29: mad r2.z, r2.z, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 30: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 31: mad r0.x, -r0.x, r2.z, r3.w
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r2.zzzz), asfloat(r3.wwww));
    r0.x = asuint(arithmetic).x;
    // DXBC 32: div r0.x, r0.x, cb1[4].x
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.x = asuint(arithmetic).x;
    // DXBC 33: add_sat r0.x, r0.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 34: ge r2.z, l(0x00000000), cb1[4].x
    r2.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).z;
    // DXBC 35: and r2.z, r2.z, l(0x3f800000)
    r2.z = ((r2.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 36: mad r0.x, r2.z, -r0.x, r0.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 37: sample_b r5.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 38: mul r5.xyz, r5.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mul r5.xyz, r5.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 40: add r2.z, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.z = asuint(arithmetic).z;
    // DXBC 41: mul r2.z, r2.z, cb1[35].w
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r2.z = asuint(arithmetic).z;
    // DXBC 42: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 43: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 44: dp2 r2.z, r2.zzzz, r2.wwww
    arithmetic = (dot((asfloat(r2.zzzz)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 45: add r2.z, -r2.z, l(0x3f800000)
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.z = asuint(arithmetic).z;
    // DXBC 46: mul r2.z, r0.w, r2.z
    arithmetic = asfloat(r0.wwww) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 47: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 48: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 49: mul r3.w, r2.z, r3.w
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 50: add r6.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad r6.xyz, r3.wwww, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 52: movc r7.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r7.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 53: mul r7.xyz, r2.zzzz, r7.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad r1.xyz, r1.xyzx, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 55: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 56: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 57: mul r3.w, r2.z, r3.w
    arithmetic = asfloat(r2.zzzz) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 58: add r6.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 59: mad r6.xyz, r3.wwww, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 60: movc r7.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r7.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 61: mul r7.xyz, r2.zzzz, r7.xyzx
    arithmetic = asfloat(r2.zzzz) * asfloat(r7.xyzx);
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r5.xyz, r5.xyzx, r6.xyzx, r7.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r6.xyzx), asfloat(r7.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 63: add r5.xyz, -r1.xyzx, r5.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 64: mad r1.xyz, r0.xxxx, r5.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r5.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 65: sample_b r5.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 66: mul r5.xyz, r5.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 67: dp3 r2.z, r5.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 68: ge r2.w, l(0x80000000), cb1[10].w
    r2.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 69: movc r2.w, r2.w, l(0x3f800000), l(0xbf800000)
    r2.w = (LiveModelSelect(r2.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 70: mov r5.x, cb0[64].x
    r5.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 71: mov r5.y, cb0[65].x
    r5.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 72: mov r5.z, cb0[66].x
    r5.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 73: ge r3.w, l(0x80000000), cb1[11].x
    r3.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 74: movc r3.w, r3.w, l(0x3f800000), l(0xbf800000)
    r3.w = (LiveModelSelect(r3.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 75: mov r6.x, cb0[64].y
    r6.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 76: mov r6.y, cb0[65].y
    r6.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 77: mov r6.z, cb0[66].y
    r6.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 78: mad r7.xyz, r5.xyzx, r2.wwww, -r3.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r2.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r7.xyz, |cb1[10].wwww|, r7.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r3.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r8.xyz, r6.xyzx, r3.wwww, -r7.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r3.wwww), asfloat((r7.xyzx ^ 0x80000000u)));
    r8.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mad r7.xyz, |cb1[11].xxxx|, r8.xyzx, r7.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r8.xyzx), asfloat(r7.xyzx));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 82: dp3 r2.w, r7.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 83: add r3.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r3.w = asuint(arithmetic).w;
    // DXBC 84: add r3.w, -r2.w, r3.w
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 85: div r3.w, r3.w, cb1[8].y
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 86: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 87: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 88: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 89: mul r3.w, r3.w, cb1[9].w
    arithmetic = asfloat(r3.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r3.w = asuint(arithmetic).w;
    // DXBC 90: mul r3.w, r2.y, r3.w
    arithmetic = asfloat(r2.yyyy) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 91: ge r7.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r7.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 92: movc r7.xy, r7.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r7.xy = (LiveModelSelect(r7.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 93: mad r5.xyz, r5.xyzx, r7.xxxx, -r3.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r7.xxxx), asfloat((r3.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mad r5.xyz, |cb1[13].yyyy|, r5.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r5.xyzx), asfloat(r3.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r6.xyz, r6.xyzx, r7.yyyy, -r5.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r7.yyyy), asfloat((r5.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r5.xyz, |cb1[13].zzzz|, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 97: dp3 r4.w, r5.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.w = asuint(arithmetic).w;
    // DXBC 98: add r5.x, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r5.x = asuint(arithmetic).x;
    // DXBC 99: add r4.w, -r4.w, r5.x
    arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(r5.xxxx);
    r4.w = asuint(arithmetic).w;
    // DXBC 100: div r4.w, r4.w, cb1[11].z
    arithmetic = asfloat(r4.wwww) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r4.w = asuint(arithmetic).w;
    // DXBC 101: add_sat r4.w, r4.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 102: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 103: mul r4.w, r4.w, r4.w
    arithmetic = asfloat(r4.wwww) * asfloat(r4.wwww);
    r4.w = asuint(arithmetic).w;
    // DXBC 104: mul r4.w, r4.w, cb1[9].w
    arithmetic = asfloat(r4.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.w = asuint(arithmetic).w;
    // DXBC 105: mul r2.y, r2.y, r4.w
    arithmetic = asfloat(r2.yyyy) * asfloat(r4.wwww);
    r2.y = asuint(arithmetic).y;
    // DXBC 106: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 107: mad r4.w, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 108: max r4.w, r4.w, l(0x00000000)
    arithmetic = max(asfloat(r4.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.w = asuint(arithmetic).w;
    // DXBC 109: log r2.w, r2.w
    arithmetic = log2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 110: mul r2.w, r2.w, r4.w
    arithmetic = asfloat(r2.wwww) * asfloat(r4.wwww);
    r2.w = asuint(arithmetic).w;
    // DXBC 111: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 112: min r2.w, r2.w, l(0x3f800000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 113: mul r0.y, r0.y, r2.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 114: mul r5.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 115: mul r5.xyz, r0.yyyy, r5.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 116: max r5.xyz, r5.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r5.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 117: add r1.xyz, r1.xyzx, r5.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 118: add r5.xy, v1.xyxx, -cb1[51].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x)) ^ 0x80000000u));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 119: add r5.xy, r5.xyxx, cb1[50].xyxx
    arithmetic = asfloat(r5.xyxx) + asfloat(uint4(asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.y), asuint(_UVEmissiveScroll.x), asuint(_UVEmissiveScroll.x)));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 120: mul r5.zw, r5.xxxy, cb1[51].zzzw
    arithmetic = asfloat(r5.xxxy) * asfloat(uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)));
    r5.zw = asuint(arithmetic).zw;
    // DXBC 121: ge r5.zw, r5.zzzw, -r5.zzzw
    r5.zw = ((uint4(asfloat(r5.zzzw) >= asfloat((r5.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 122: movc r5.zw, r5.zzzw, cb1[51].zzzw, -cb1[51].zzzw
    r5.zw = (LiveModelSelect(r5.zzzw, uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)), (uint4(asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.z), asuint(_UVEmissiveRange.w)) ^ 0x80000000u))).zw;
    // DXBC 123: div r6.xy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r5.zwzz
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r5.zwzz);
    r6.xy = asuint(arithmetic).xy;
    // DXBC 124: mul r5.xy, r5.xyxx, r6.xyxx
    arithmetic = asfloat(r5.xyxx) * asfloat(r6.xyxx);
    r5.xy = asuint(arithmetic).xy;
    // DXBC 125: frc r5.xy, r5.xyxx
    arithmetic = frac(asfloat(r5.xyxx));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 126: mad r5.xy, r5.zwzz, r5.xyxx, cb1[51].xyxx
    arithmetic = mad(asfloat(r5.zwzz), asfloat(r5.xyxx), asfloat(uint4(asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.y), asuint(_UVEmissiveRange.x), asuint(_UVEmissiveRange.x))));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 127: sample_b r5.xyzw, r5.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _UVEmissiveTex.SampleBias(sampler_UVEmissiveTex, (asfloat(r5.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 128: mul r5.xyz, r5.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r5.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mad_sat r1.xyz, r5.xyzx, r0.zzzz, r1.xyzx
    arithmetic = saturate(mad(asfloat(r5.xyzx), asfloat(r0.zzzz), asfloat(r1.xyzx)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 130: add r5.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r0.xyz, r0.xxxx, r5.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r5.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 132: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 133: mad r0.xyz, r2.zzzz, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 134: add r1.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 135: mul r1.xy, r1.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 136: sample_b r5.xyzw, r1.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 137: mul r1.xyz, r0.xyzx, r5.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r5.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 138: mul r2.x, r2.x, cb1[3].y
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r2.x = asuint(arithmetic).x;
    // DXBC 139: mad r1.xyz, r1.xyzx, cb1[3].zzzz, -r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r0.xyzx ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 140: mad r0.xyz, r2.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 141: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 142: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 143: dp3 r2.x, r4.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 144: max r2.x, r2.x, l(0x00000000)
    arithmetic = max(asfloat(r2.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 145: mul r1.xyz, r3.wwww, r1.xyzx
    arithmetic = asfloat(r3.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 146: add r2.w, r2.x, cb1[10].x
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.w = asuint(arithmetic).w;
    // DXBC 147: add r2.w, r2.w, cb1[10].z
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.w = asuint(arithmetic).w;
    // DXBC 148: mul r1.xyz, r1.xyzx, r2.wwww
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.wwww);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 149: mul r4.xy, r1.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 150: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 151: add r5.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 152: mad r5.xyz, cb1[13].xxxx, r5.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r5.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 153: mul r5.xyz, r2.yyyy, r5.xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 154: add r1.x, r2.x, cb1[13].w
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r1.x = asuint(arithmetic).x;
    // DXBC 155: mul r2.xyw, r1.xxxx, r5.xyxz
    arithmetic = asfloat(r1.xxxx) * asfloat(r5.xyxz);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 156: mad r0.xyz, r2.xywx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 157: add r1.x, r4.y, r4.x
    arithmetic = asfloat(r4.yyyy) + asfloat(r4.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 158: mad r1.x, r1.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 159: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 160: movc r1.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 161: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 162: mad r0.xyz, r2.zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 163: add r1.xyz, cb1[15].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 164: mad r1.xyz, r0.wwww, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mul r1.xyz, r1.xyzx, cb1[27].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 166: dp3_sat r0.w, r3.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r3.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 167: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 168: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 169: mul r0.w, r0.w, cb1[30].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower), asuint(_EmissiveRimPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 170: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 171: add r2.x, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 172: add r2.x, -r0.w, r2.x
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 173: mad r0.w, cb1[30].w, r2.x, r0.w
    arithmetic = mad(asfloat(uint4(asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter), asuint(_IsEmissiveRimCenter))), asfloat(r2.xxxx), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 174: mul r0.w, r0.w, cb1[30].y
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity), asuint(_EmissiveRimIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 175: mul r0.w, r0.w, cb1[30].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 176: max r0.w, r0.w, cb1[30].x
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity), asuint(_EmissiveIntensity))));
    r0.w = asuint(arithmetic).w;
    // DXBC 177: add r2.x, -r2.z, l(0x3f800000)
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 178: mul r0.w, r0.w, r2.x
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 179: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 180: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 181: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 182: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 183: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 184: mad r2.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 185: add r3.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 186: mad r0.xyz, v8.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 187: ge r3.xy, cb1[36].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 188: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 189: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mad r0.xyz, r3.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 191: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 192: mad r0.xyz, r3.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 193: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 194: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 195: mul o0.w, r1.w, cb1[15].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 196: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 197: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 198: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 199: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 200: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 201: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 202: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 203: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 204: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 205: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 206: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 207: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 208: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 209: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 210: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 211: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 212: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 213: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 214: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 215: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 216: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 217: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 218: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 219: mad r0.w, r0.w, cb1[19].x, l(0x3f000000)
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 220: add_sat r0.w, r0.w, cb1[19].y
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 221: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 222: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 223: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 224: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 225: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 226: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 227: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 228: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 229: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 230: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 231: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 232: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 233: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 234: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 235: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 236: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 237: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 238: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 239: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 240: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 241: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 242: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 243: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 244: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 245: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 246: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 247: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 248: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 249: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 250: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 251: endif
    }
    // DXBC 252: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 253: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 254: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 255: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 256: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 6
// Native vertex blob 24, parameter blob 23, DXBC SHA256 55b286654a4a08ec5fe4cd6a469ead76a1dc278cb5d8f2b5734133e57a7febe4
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
    // DXBC 28: mul r0.z, r0.z, cb2[51].y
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
    result.texcoord10.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 27, parameter blob 25, DXBC SHA256 fc04877bfd75b83681b5c16eac5544bf8461b794a2cf66afbfa4c3688682efaa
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.w, cb1[52].w, cb1[52].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: add r1.xyz, r0.xyzx, -cb1[52].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mad r1.xyz, r0.wwww, r1.xyzx, cb1[52].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r2.xyzw, cb1[52].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: add r0.w, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 9: mad r2.xyz, r0.wwww, r2.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: ge r0.w, cb1[52].w, l(0x3f000000)
    r0.w = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 11: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 12: mad r0.xyz, r0.xyzx, r2.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r1.xyz, cb1[15].xyzx, cb1[27].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r2.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 16: mad_sat r0.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: itof r0.w, cb1[20].x
    arithmetic = float4(asint(uint4(asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline))));
    r0.w = asuint(arithmetic).w;
    // DXBC 20: lt r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 21: if_nz r0.w
    if ((r0.wwww).x != 0u) {
        // DXBC 22: ieq r0.w, cb1[19].z, l(0x00000000)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 23: ge r1.x, l(0x00000000), cb1[19].w
        r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
        // DXBC 24: or r0.w, r0.w, r1.x
        r0.w = ((r0.wwww | r1.xxxx)).w;
        // DXBC 25: if_z r0.w
        if ((r0.wwww).x == 0u) {
            // DXBC 26: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r1.xy = asuint(arithmetic).xy;
            // DXBC 27: mov r1.z, l(0x00000000)
            r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 28: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
            r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
            // DXBC 29: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r2.xy = asuint(arithmetic).xy;
            // DXBC 30: mov r2.z, l(0x00000000)
            r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 31: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
            r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
            // DXBC 32: div r3.xy, v0.xyxx, cb0[22].xyxx
            arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r3.xy = asuint(arithmetic).xy;
            // DXBC 33: add r3.z, -r3.y, l(0x3f800000)
            arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.z = asuint(arithmetic).z;
            // DXBC 34: mov r3.w, l(0x00000000)
            r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
            // DXBC 35: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
            r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
            // DXBC 36: add r2.xyz, -r1.xyzx, r2.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 37: dp3 r0.w, r2.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r0.w = asuint(arithmetic).w;
            // DXBC 38: max r0.w, r0.w, l(0x38d1b717)
            arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 39: add r1.xyz, -r1.xyzx, r3.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 40: dp3 r1.x, r1.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r1.x = asuint(arithmetic).x;
            // DXBC 41: div r0.w, r1.x, r0.w
            arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
            r0.w = asuint(arithmetic).w;
            // DXBC 42: add r0.w, r0.w, l(0xbf000000)
            arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
            r0.w = asuint(arithmetic).w;
            // DXBC 43: mad r0.w, r0.w, cb1[19].x, l(0x3f000000)
            arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 44: add_sat r0.w, r0.w, cb1[19].y
            arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
            r0.w = asuint(arithmetic).w;
            // DXBC 45: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
            arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 46: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
            arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 47: add r2.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 48: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 49: mul r3.xyz, r0.xyzx, r1.xyzx
            arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 50: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
            arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 51: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 52: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 53: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r6.xyz = asuint(arithmetic).xyz;
            // DXBC 54: mul r7.xyz, r5.xyzx, r6.xyzx
            arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 55: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
            arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 56: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 57: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 58: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
            r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
            // DXBC 59: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 60: ieq r0.w, cb1[19].z, l(0x00000005)
            r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
            // DXBC 61: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 62: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
            r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
            // DXBC 63: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
            // DXBC 64: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
            arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 65: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
            arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 66: add r3.xyz, -r0.xyzx, r3.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 67: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 68: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
            r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
            // DXBC 69: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
            r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
            // DXBC 70: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
            // DXBC 71: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
            // DXBC 72: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
            // DXBC 73: add r1.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 74: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r0.xyz = asuint(arithmetic).xyz;
            // DXBC 75: endif
        }
        // DXBC 76: endif
    }
    // DXBC 77: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 78: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 79: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mov o0.w, cb1[15].w
    o0.w = (uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w))).w;
    // DXBC 82: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 8
// Native fragment blob 28, parameter blob 26, DXBC SHA256 5758d8a195de057ad727d2b78805766e6bc1cde5e827774981b857ba09033f00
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.w, cb1[52].w, cb1[52].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: add r1.xyz, r0.xyzx, -cb1[52].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mad r1.xyz, r0.wwww, r1.xyzx, cb1[52].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r2.xyzw, cb1[52].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: add r0.w, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 9: mad r2.xyz, r0.wwww, r2.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: ge r0.w, cb1[52].w, l(0x3f000000)
    r0.w = ((uint4(asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 11: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 12: mad r0.xyz, r0.xyzx, r2.xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: sample_b r1.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: min r2.xyz, r1.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r1.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: add r2.xyz, -r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 17: max r1.xyz, r1.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r1.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r1.xyz, r1.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r1.xyz, r1.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r3.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r3.xyz, r2.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r3.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r3.xyz, r1.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r3.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mad r2.xyw, r2.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 29: mul r0.xyz, r0.xyzx, r2.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r2.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: add r2.xyw, cb1[40].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 31: mad r1.xyw, r1.yyyy, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 32: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r1.xyw, cb1[41].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 34: mad r1.xyw, r2.zzzz, r1.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 35: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 36: add r1.xyw, cb1[42].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 37: mad r1.xyz, r1.zzzz, r1.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mul r1.xyz, cb1[15].xyzx, cb1[27].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 40: add r2.xy, -v1.zwzz, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 41: mad_sat r0.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 42: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: itof r0.w, cb1[20].x
    arithmetic = float4(asint(uint4(asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline), asuint(_IsGradientOutline))));
    r0.w = asuint(arithmetic).w;
    // DXBC 45: lt r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 46: if_nz r0.w
    if ((r0.wwww).x != 0u) {
        // DXBC 47: ieq r0.w, cb1[19].z, l(0x00000000)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 48: ge r1.x, l(0x00000000), cb1[19].w
        r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
        // DXBC 49: or r0.w, r0.w, r1.x
        r0.w = ((r0.wwww | r1.xxxx)).w;
        // DXBC 50: if_z r0.w
        if ((r0.wwww).x == 0u) {
            // DXBC 51: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r1.xy = asuint(arithmetic).xy;
            // DXBC 52: mov r1.z, l(0x00000000)
            r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 53: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
            r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
            // DXBC 54: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
            arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r2.xy = asuint(arithmetic).xy;
            // DXBC 55: mov r2.z, l(0x00000000)
            r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
            // DXBC 56: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
            r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
            // DXBC 57: div r3.xy, v0.xyxx, cb0[22].xyxx
            arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
            r3.xy = asuint(arithmetic).xy;
            // DXBC 58: add r3.z, -r3.y, l(0x3f800000)
            arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.z = asuint(arithmetic).z;
            // DXBC 59: mov r3.w, l(0x00000000)
            r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
            // DXBC 60: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
            r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
            // DXBC 61: add r2.xyz, -r1.xyzx, r2.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 62: dp3 r0.w, r2.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r0.w = asuint(arithmetic).w;
            // DXBC 63: max r0.w, r0.w, l(0x38d1b717)
            arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 64: add r1.xyz, -r1.xyzx, r3.xyzx
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 65: dp3 r1.x, r1.xyzx, r2.xyzx
            arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
            r1.x = asuint(arithmetic).x;
            // DXBC 66: div r0.w, r1.x, r0.w
            arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
            r0.w = asuint(arithmetic).w;
            // DXBC 67: add r0.w, r0.w, l(0xbf000000)
            arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
            r0.w = asuint(arithmetic).w;
            // DXBC 68: mad r0.w, r0.w, cb1[19].x, l(0x3f000000)
            arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 69: add_sat r0.w, r0.w, cb1[19].y
            arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
            r0.w = asuint(arithmetic).w;
            // DXBC 70: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
            arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 71: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
            arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
            r1.xyzw = asuint(arithmetic).xyzw;
            // DXBC 72: add r2.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 73: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 74: mul r3.xyz, r0.xyzx, r1.xyzx
            arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 75: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
            arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 76: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
            r4.xyz = asuint(arithmetic).xyz;
            // DXBC 77: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 78: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r6.xyz = asuint(arithmetic).xyz;
            // DXBC 79: mul r7.xyz, r5.xyzx, r6.xyzx
            arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 80: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
            arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 81: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 82: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 83: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
            r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
            // DXBC 84: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 85: ieq r0.w, cb1[19].z, l(0x00000005)
            r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
            // DXBC 86: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
            r7.xyz = asuint(arithmetic).xyz;
            // DXBC 87: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
            r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
            // DXBC 88: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
            // DXBC 89: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
            arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 90: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
            arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 91: add r3.xyz, -r0.xyzx, r3.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 92: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
            arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 93: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
            r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
            // DXBC 94: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
            r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
            // DXBC 95: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
            // DXBC 96: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
            // DXBC 97: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
            r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
            // DXBC 98: add r1.xyz, -r0.xyzx, r1.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
            r1.xyz = asuint(arithmetic).xyz;
            // DXBC 99: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
            arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
            r0.xyz = asuint(arithmetic).xyz;
            // DXBC 100: endif
        }
        // DXBC 101: endif
    }
    // DXBC 102: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 103: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 104: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 106: mov o0.w, cb1[15].w
    o0.w = (uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w))).w;
    // DXBC 107: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 9
// Native vertex blob 29, parameter blob 0, DXBC SHA256 8e28712a999d22449a7ea822881b1e389c664d9351ccd371e9d170b18c1bc7d9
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
    result.texcoord10.xyzw = asfloat(o8).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 10
// Native vertex blob 31, parameter blob 30, DXBC SHA256 0b6174544fc45a23a8903d0651b05fc429809adfae9e75a6b1e49e74d4092fc3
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 11
// Native fragment blob 34, parameter blob 32, DXBC SHA256 c9c71c818febfa375067a180af4660112202575ed241dcfde0bb4a5115446c16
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 12
// Native fragment blob 35, parameter blob 33, DXBC SHA256 2273953c33221f1e8910bbb4ad7e059ca46782004cd0e17a2a29b7c8d34b6a84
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

#if LIVE_MODEL_VERTEX_PROGRAM == 13
// Native vertex blob 37, parameter blob 36, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 14
// Native fragment blob 38, parameter blob 36, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 15
// Native vertex blob 40, parameter blob 39, DXBC SHA256 e6bc1af4324773a3a5ebabe1e91da09e466eafbbd5b5c8336f60ba55269ddc09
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
    // DXBC 28: mul r0.z, r0.z, cb2[44].y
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 16
// Native fragment blob 42, parameter blob 41, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 17
// Native fragment blob 43, parameter blob 41, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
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
