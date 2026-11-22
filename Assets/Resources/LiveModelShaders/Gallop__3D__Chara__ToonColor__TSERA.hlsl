// Native source: Gallop/3D/Chara/ToonColor/TSERA
// Asset path: assets/_gallop/resources/shader/3d/character/charactertooncolortsera.shader
// Native pathID: 782293323394470224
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
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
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
// Native byte offsets: 544
float4 _HightLightColor;
// Native byte offsets: 528
float4 _HightLightParam;
// Native byte offsets: 320
int _IsGradientOutline;
// Native byte offsets: 368
int _IsGradientScreenMode;
// Native byte offsets: 432
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 500
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 768
float4 _OutlineColor;
// Native byte offsets: 640, 752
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
// Native byte offsets: 80
float4 _ToonColor;
// Native byte offsets: 112
float4 _ToonDarkColor;
// Native byte offsets: 64
float _ToonFeather;
// Native byte offsets: 60
float _ToonStep;
// Native byte offsets: 272
float4 _TopColor;
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 496
int _UseOriginalDirectionalLight;
// Native byte offsets: 512
float _VertexColorToonPower;
// Native byte offsets: 480
float4 _ZekkenFontColor;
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
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ProjectorTex;
Texture2D<float4> _TripleMaskMap;
Texture2D<float4> _ZekkenNameTex;
Texture2D<float4> _ZekkenNumberTex;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_MainTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_TripleMaskMap;
SamplerState sampler_ZekkenNameTex;
SamplerState sampler_ZekkenNumberTex;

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
// Native vertex blob 5, parameter blob 4, DXBC SHA256 1cf42e6167cbce1a04efadc68c3e6fc15acbb58821eccb4b1ac85b18f5e00e05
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
    // DXBC 34: mad r2.xyz, cb1[0].xyzx, r0.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad o4.xyz, cb1[2].xyzx, r0.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.zzzz), asfloat(r2.xyzx));
    o4.xyz = asuint(arithmetic).xyz;
    // DXBC 36: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 37: add r0.w, r1.y, -cb2[33].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 38: div_sat r0.w, r0.w, cb2[33].y
    arithmetic = saturate(asfloat(r0.wwww) / asfloat(uint4(asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y))));
    r0.w = asuint(arithmetic).w;
    // DXBC 39: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 40: mul r1.xyz, cb0[65].xyzx, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 41: mad r1.xyz, cb0[64].xyzx, cb1[1].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 42: mad r1.xyz, cb0[66].xyzx, cb1[1].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad r1.xyz, cb0[67].xyzx, cb1[1].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mul r1.xyz, r0.yyyy, r1.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 45: mul r2.xyz, cb0[65].xyzx, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 46: mad r2.xyz, cb0[64].xyzx, cb1[0].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 47: mad r2.xyz, cb0[66].xyzx, cb1[0].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 48: mad r2.xyz, cb0[67].xyzx, cb1[0].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r1.xyz, r2.xyzx, r0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 50: mul r2.xyz, cb0[65].xyzx, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad r2.xyz, cb0[64].xyzx, cb1[2].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 52: mad r2.xyz, cb0[66].xyzx, cb1[2].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 53: mad r2.xyz, cb0[67].xyzx, cb1[2].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad o6.xyz, r2.xyzx, r0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r0.zzzz), asfloat(r1.xyzx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 55: mad r0.x, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 56: exp o7.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    o7.x = asuint(arithmetic).x;
    // DXBC 57: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 58: add r0.x, -r0.w, l(0x40000000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 59: mad r0.y, -r0.w, l(0x40000000), l(0x40400000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 60: mul r0.xz, r0.xxwx, r0.wwww
    arithmetic = asfloat(r0.xxwx) * asfloat(r0.wwww);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 61: mad r0.y, r0.z, r0.y, -r0.x
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.yyyy), asfloat((r0.xxxx ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 62: ge r1.xyz, cb2[33].zzzz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000)
    r1.xyz = ((uint4(asfloat(uint4(asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z))) >= asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u))) * 0xffffffffu)).xyz;
    // DXBC 63: and r1.xyz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r1.xyz = ((r1.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 64: mad r0.x, r1.x, r0.y, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 65: mad r0.x, -r0.w, r0.w, r0.x
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 66: mad r0.x, r1.y, r0.x, r0.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.xxxx), asfloat(r0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 67: add r0.x, -r0.w, r0.x
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 68: mad r0.x, r1.z, r0.x, r0.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.xxxx), asfloat(r0.wwww));
    r0.x = asuint(arithmetic).x;
    // DXBC 69: mul o8.xyz, r0.xxxx, cb2[34].xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_HightLightColor.x), asuint(_HightLightColor.y), asuint(_HightLightColor.z), asuint(_HightLightColor.x)));
    o8.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mov o8.w, r0.x
    o8.w = (r0.xxxx).w;
    // DXBC 71: ret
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
// Native fragment blob 10, parameter blob 9, DXBC SHA256 778871673bcc3c51e63af505656ce15c9fe31a4c589c678acff9bc0442b02ba8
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t2.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r1.xyzw, v1.xyxy, l(0x40586f81, 0x40856390, 0x406d4cfc, 0x4084c7b4), l(0xbfdeb0c9, 0xc0316bad, 0xbff9611b, 0xbf4afe84)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(0x40586f81u, 0x40856390u, 0x406d4cfcu, 0x4084c7b4u)), asfloat(uint4(0xbfdeb0c9u, 0xc0316badu, 0xbff9611bu, 0xbf4afe84u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: sample r2.xyzw, r1.xyxx, t0.xyzw, s6
    arithmetic = _ZekkenNumberTex.Sample(sampler_ZekkenNumberTex, (asfloat(r1.xyxx)).xy).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r2.xyzw, r2.xyzw, cb1[30].xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample r1.xyzw, r1.zwzz, t0.xyzw, s6
    arithmetic = _ZekkenNumberTex.Sample(sampler_ZekkenNumberTex, (asfloat(r1.zwzz)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r1.xyzw, r1.xyzw, cb1[30].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r3.x, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r3.x = asuint(arithmetic).x;
    // DXBC 7: mul r3.x, r2.w, r3.x
    arithmetic = asfloat(r2.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 8: mul r3.y, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r3.y = asuint(arithmetic).y;
    // DXBC 9: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 10: mul r3.z, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.z = asuint(arithmetic).z;
    // DXBC 11: mad r3.z, r3.x, r2.w, r3.z
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.wwww), asfloat(r3.zzzz));
    r3.z = asuint(arithmetic).z;
    // DXBC 12: min r3.z, r3.z, l(0x3f800000)
    arithmetic = min(asfloat(r3.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 13: mad r0.xyzw, r3.zzzz, -r0.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.zzzz), asfloat((r0.xyzw ^ 0x80000000u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: mad r0.xyzw, r3.xxxx, r2.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mad r0.xyzw, r3.yyyy, r1.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mad r1.xyzw, v1.xyxy, l(0x400b7e8d, 0x417f974f, 0x400c1ae6, 0x416cafb8), l(0xbf68d80c, 0xc10905b9, 0xbf6c0c8d, 0xbf800000)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(0x400b7e8du, 0x417f974fu, 0x400c1ae6u, 0x416cafb8u)), asfloat(uint4(0xbf68d80cu, 0xc10905b9u, 0xbf6c0c8du, 0xbf800000u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: sample r2.xyzw, r1.xyxx, t1.xyzw, s7
    arithmetic = _ZekkenNameTex.Sample(sampler_ZekkenNameTex, (asfloat(r1.xyxx)).xy).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mul r2.xyzw, r2.xyzw, cb1[30].xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: sample r1.xyzw, r1.zwzz, t1.xyzw, s7
    arithmetic = _ZekkenNameTex.Sample(sampler_ZekkenNameTex, (asfloat(r1.zwzz)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r1.xyzw, r1.xyzw, cb1[30].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_ZekkenFontColor.x), asuint(_ZekkenFontColor.y), asuint(_ZekkenFontColor.z), asuint(_ZekkenFontColor.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mul r3.x, r2.w, r2.w
    arithmetic = asfloat(r2.wwww) * asfloat(r2.wwww);
    r3.x = asuint(arithmetic).x;
    // DXBC 22: mul r3.x, r2.w, r3.x
    arithmetic = asfloat(r2.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 23: mul r3.y, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r3.y = asuint(arithmetic).y;
    // DXBC 24: mul r3.y, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.y = asuint(arithmetic).y;
    // DXBC 25: mul r3.z, r1.w, r3.y
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yyyy);
    r3.z = asuint(arithmetic).z;
    // DXBC 26: mad r3.z, r3.x, r2.w, r3.z
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.wwww), asfloat(r3.zzzz));
    r3.z = asuint(arithmetic).z;
    // DXBC 27: min r3.z, r3.z, l(0x3f800000)
    arithmetic = min(asfloat(r3.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 28: mad r0.xyzw, r3.zzzz, -r0.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.zzzz), asfloat((r0.xyzw ^ 0x80000000u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad r0.xyzw, r3.xxxx, r2.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r0.xyzw, r3.yyyy, r1.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: sample_b r1.xyzw, v1.xyxx, t3.xyzw, s1, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: mul r0.xyz, r0.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: sample_b r2.xyzw, v1.xyxx, t4.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: itof r1.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r1.z = asuint(arithmetic).z;
    // DXBC 35: add r2.xy, r2.yzyy, l(0x80000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.yzyy) + asfloat(uint4(0x80000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 36: mad r1.zw, r1.zzzz, r2.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r2.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f000000u)));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 37: add r2.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 38: dp3 r2.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 39: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 40: mul r2.xyz, r2.wwww, r2.xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 41: dp3 r2.w, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 42: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 43: mul r3.xyz, r2.wwww, cb0[6].xyzx
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 44: dp3 r2.w, cb1[31].yzwy, cb1[31].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 45: rsq r2.w, r2.w
    arithmetic = rsqrt(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 46: itof r3.w, cb1[31].x
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r3.w = asuint(arithmetic).w;
    // DXBC 47: ge r3.w, r3.w, l(0x3f800000)
    r3.w = ((uint4(asfloat(r3.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 48: and r3.w, r3.w, l(0x3f800000)
    r3.w = ((r3.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 49: mad r4.xyz, cb1[31].yzwy, r2.wwww, -r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r2.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 50: mad r3.xyz, r3.wwww, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r3.wwww), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 51: dp3 r2.w, v4.xyzx, r3.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 52: mul r3.x, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 53: mad r3.y, r2.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r3.y = asuint(arithmetic).y;
    // DXBC 54: add r3.z, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.z = asuint(arithmetic).z;
    // DXBC 55: mad r1.x, -r1.x, r3.y, r3.z
    arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r3.yyyy), asfloat(r3.zzzz));
    r1.x = asuint(arithmetic).x;
    // DXBC 56: div r1.x, r1.x, cb1[4].x
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.x = asuint(arithmetic).x;
    // DXBC 57: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 58: ge r3.y, l(0x00000000), cb1[4].x
    r3.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).y;
    // DXBC 59: and r3.y, r3.y, l(0x3f800000)
    r3.y = ((r3.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 60: mad r1.x, r3.y, -r1.x, r1.x
    arithmetic = mad(asfloat(r3.yyyy), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 61: mul r3.yzw, r0.xxyz, cb1[5].xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_ToonColor.x), asuint(_ToonColor.x), asuint(_ToonColor.y), asuint(_ToonColor.z)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 62: mul r3.yzw, r3.yyzw, cb0[7].xxyz
    arithmetic = asfloat(r3.yyzw) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 63: mul r3.yzw, r3.yyzw, cb0[146].xxyz
    arithmetic = asfloat(r3.yyzw) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 64: add r4.x, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r4.x = asuint(arithmetic).x;
    // DXBC 65: mul r4.x, r4.x, cb1[32].x
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r4.x = asuint(arithmetic).x;
    // DXBC 66: min r3.x, r3.x, l(0x00000000)
    arithmetic = min(asfloat(r3.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 67: add r3.x, r3.x, l(0x3f000000)
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 68: dp2 r3.x, r4.xxxx, r3.xxxx
    arithmetic = (dot((asfloat(r4.xxxx)).xy, (asfloat(r3.xxxx)).xy)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 69: add r3.x, -r3.x, l(0x3f800000)
    arithmetic = asfloat((r3.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r3.x = asuint(arithmetic).x;
    // DXBC 70: ge r4.x, l(0x3f000000), cb1[6].w
    r4.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 71: and r4.y, r4.x, l(0x3f800000)
    r4.y = ((r4.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 72: mul r4.y, r3.x, r4.y
    arithmetic = asfloat(r3.xxxx) * asfloat(r4.yyyy);
    r4.y = asuint(arithmetic).y;
    // DXBC 73: add r5.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r4.yzw, r4.yyyy, r5.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r5.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.yzw = asuint(arithmetic).yzw;
    // DXBC 75: movc r5.xyz, r4.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r5.xyz = (LiveModelSelect(r4.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 76: mul r5.xyz, r3.xxxx, r5.xyzx
    arithmetic = asfloat(r3.xxxx) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r0.xyz, r0.xyzx, r4.yzwy, r5.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r4.yzwy), asfloat(r5.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 78: ge r4.x, l(0x3f000000), cb1[7].w
    r4.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 79: and r4.y, r4.x, l(0x3f800000)
    r4.y = ((r4.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 80: mul r4.y, r3.x, r4.y
    arithmetic = asfloat(r3.xxxx) * asfloat(r4.yyyy);
    r4.y = asuint(arithmetic).y;
    // DXBC 81: add r5.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 82: mad r4.yzw, r4.yyyy, r5.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r5.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.yzw = asuint(arithmetic).yzw;
    // DXBC 83: movc r5.xyz, r4.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r5.xyz = (LiveModelSelect(r4.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 84: mul r5.xyz, r3.xxxx, r5.xyzx
    arithmetic = asfloat(r3.xxxx) * asfloat(r5.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 85: mad r3.xyz, r3.yzwy, r4.yzwy, r5.xyzx
    arithmetic = mad(asfloat(r3.yzwy), asfloat(r4.yzwy), asfloat(r5.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 86: add r3.xyz, -r0.xyzx, r3.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mad r0.xyz, r1.xxxx, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 88: sample_b r3.xyzw, v1.xyxx, t6.xyzw, s4, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 89: mul r3.xyz, r3.xyzx, cb1[26].xxxx
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 90: dp3 r3.x, r3.xyzx, cb1[25].xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 91: ge r3.y, l(0x80000000), cb1[10].w
    r3.y = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).y;
    // DXBC 92: mov r4.x, cb0[64].x
    r4.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 93: mov r4.y, cb0[65].x
    r4.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 94: mov r4.z, cb0[66].x
    r4.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 95: ge r3.z, l(0x80000000), cb1[11].x
    r3.z = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).z;
    // DXBC 96: movc r3.yz, r3.yyzy, l(0x00000000,0x3f800000,0x3f800000,0x00000000), l(0x00000000,0xbf800000,0xbf800000,0x00000000)
    r3.yz = (LiveModelSelect(r3.yyzy, uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u), uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0x00000000u))).yz;
    // DXBC 97: mov r5.x, cb0[64].y
    r5.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 98: mov r5.y, cb0[65].y
    r5.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 99: mov r5.z, cb0[66].y
    r5.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 100: mad r6.xyz, r4.xyzx, r3.yyyy, -r2.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(r3.yyyy), asfloat((r2.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r6.xyz, |cb1[10].wwww|, r6.xyzx, r2.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r2.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r3.yzw, r5.xxyz, r3.zzzz, -r6.xxyz
    arithmetic = mad(asfloat(r5.xxyz), asfloat(r3.zzzz), asfloat((r6.xxyz ^ 0x80000000u)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 103: mad r3.yzw, |cb1[11].xxxx|, r3.yyzw, r6.xxyz
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r3.yyzw), asfloat(r6.xxyz));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 104: dp3 r3.y, r3.yzwy, v4.xyzx
    arithmetic = (dot((asfloat(r3.yzwy)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r3.y = asuint(arithmetic).y;
    // DXBC 105: add r3.z, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r3.z = asuint(arithmetic).z;
    // DXBC 106: add r3.z, -r3.y, r3.z
    arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(r3.zzzz);
    r3.z = asuint(arithmetic).z;
    // DXBC 107: div r3.z, r3.z, cb1[8].y
    arithmetic = asfloat(r3.zzzz) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r3.z = asuint(arithmetic).z;
    // DXBC 108: add_sat r3.z, r3.z, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.zzzz) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 109: mul r3.z, r3.z, r3.z
    arithmetic = asfloat(r3.zzzz) * asfloat(r3.zzzz);
    r3.z = asuint(arithmetic).z;
    // DXBC 110: mul r3.z, r3.z, r3.z
    arithmetic = asfloat(r3.zzzz) * asfloat(r3.zzzz);
    r3.z = asuint(arithmetic).z;
    // DXBC 111: mul r3.z, r3.z, cb1[9].w
    arithmetic = asfloat(r3.zzzz) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r3.z = asuint(arithmetic).z;
    // DXBC 112: mul r3.z, r1.w, r3.z
    arithmetic = asfloat(r1.wwww) * asfloat(r3.zzzz);
    r3.z = asuint(arithmetic).z;
    // DXBC 113: ge r6.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r6.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 114: movc r6.xy, r6.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r6.xy = (LiveModelSelect(r6.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 115: mad r4.xyz, r4.xyzx, r6.xxxx, -r2.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(r6.xxxx), asfloat((r2.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 116: mad r2.xyz, |cb1[13].yyyy|, r4.xyzx, r2.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r4.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 117: mad r4.xyz, r5.xyzx, r6.yyyy, -r2.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r6.yyyy), asfloat((r2.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 118: mad r2.xyz, |cb1[13].zzzz|, r4.xyzx, r2.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r4.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 119: dp3 r2.x, r2.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 120: add r2.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r2.y = asuint(arithmetic).y;
    // DXBC 121: add r2.x, -r2.x, r2.y
    arithmetic = asfloat((r2.xxxx ^ 0x80000000u)) + asfloat(r2.yyyy);
    r2.x = asuint(arithmetic).x;
    // DXBC 122: div r2.x, r2.x, cb1[11].z
    arithmetic = asfloat(r2.xxxx) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r2.x = asuint(arithmetic).x;
    // DXBC 123: add_sat r2.x, r2.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 124: mul r2.x, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 125: mul r2.x, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.xxxx);
    r2.x = asuint(arithmetic).x;
    // DXBC 126: mul r2.x, r2.x, cb1[9].w
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.x = asuint(arithmetic).x;
    // DXBC 127: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 128: max r2.x, r3.y, l(0x00000000)
    arithmetic = max(asfloat(r3.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 129: mad r2.y, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 130: max r2.y, r2.y, l(0x00000000)
    arithmetic = max(asfloat(r2.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 131: log r2.x, r2.x
    arithmetic = log2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 132: mul r2.x, r2.x, r2.y
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.yyyy);
    r2.x = asuint(arithmetic).x;
    // DXBC 133: exp r2.x, r2.x
    arithmetic = exp2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 134: min r2.x, r2.x, l(0x3f800000)
    arithmetic = min(asfloat(r2.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 135: mul r1.y, r1.y, r2.x
    arithmetic = asfloat(r1.yyyy) * asfloat(r2.xxxx);
    r1.y = asuint(arithmetic).y;
    // DXBC 136: mul r2.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 137: mul r2.xyz, r1.yyyy, r2.xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 138: max r2.xyz, r2.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 139: add r0.xyz, r0.xyzx, r2.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(r2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 140: add r2.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 141: mad r2.xyz, r1.xxxx, r2.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 142: add r2.xyz, -r0.xyzx, r2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 143: mad r0.xyz, r3.xxxx, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 144: add r1.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 145: mul r1.xy, r1.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 146: sample_b r4.xyzw, r1.xyxx, t5.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 147: mul r2.xyz, r0.xyzx, r4.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r4.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 148: mul r1.x, r1.z, cb1[3].y
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 149: mad r2.xyz, r2.xyzx, cb1[3].zzzz, -r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r0.xyzx ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 150: mad r0.xyz, r1.xxxx, r2.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 151: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 152: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 153: max r2.x, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 154: mul r1.xyz, r3.zzzz, r1.xyzx
    arithmetic = asfloat(r3.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 155: add r2.y, r2.x, cb1[10].x
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.y = asuint(arithmetic).y;
    // DXBC 156: add r2.y, r2.y, cb1[10].z
    arithmetic = asfloat(r2.yyyy) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.y = asuint(arithmetic).y;
    // DXBC 157: mul r1.xyz, r1.xyzx, r2.yyyy
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.yyyy);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 158: mul r2.yz, r1.xxyx, cb0[149].xxyx
    arithmetic = asfloat(r1.xxyx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 159: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 160: add r3.yzw, -cb1[2].xxyz, cb1[12].xxyz
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z)));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 161: mad r3.yzw, cb1[13].xxxx, r3.yyzw, cb1[2].xxyz
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r3.yyzw), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z))));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 162: mul r1.xyw, r1.wwww, r3.yzyw
    arithmetic = asfloat(r1.wwww) * asfloat(r3.yzyw);
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 163: add r2.x, r2.x, cb1[13].w
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r2.x = asuint(arithmetic).x;
    // DXBC 164: mul r1.xyw, r1.xyxw, r2.xxxx
    arithmetic = asfloat(r1.xyxw) * asfloat(r2.xxxx);
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 165: mad r0.xyz, r1.xywx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xywx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 166: add r1.x, r2.z, r2.y
    arithmetic = asfloat(r2.zzzz) + asfloat(r2.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 167: mad r1.x, r1.z, cb0[149].z, r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 168: ge r1.x, l(0x3727c5ac), r1.x
    r1.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).x;
    // DXBC 169: movc r1.xyz, r1.xxxx, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r1.xxxx, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 170: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 171: mad r0.xyz, r3.xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 172: mul r1.xyz, cb1[15].xyzx, cb1[27].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 173: add r1.w, -r3.x, l(0x3f800000)
    arithmetic = asfloat((r3.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 174: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s5, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 175: mul r2.xyz, r2.xyzx, cb1[29].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 176: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 177: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 178: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 179: mad r2.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 180: add r3.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 181: mad r0.xyz, v8.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 182: ge r3.xy, cb1[33].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 183: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 184: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 185: mad r0.xyz, r3.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 186: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 187: mad r0.xyz, r3.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 188: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 189: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mul o0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 191: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 192: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 193: ieq r0.w, cb1[19].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 194: ge r1.x, l(0x00000000), cb1[19].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 195: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 196: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 197: div r1.xy, cb1[21].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 198: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 199: movc r1.xyz, cb1[23].xxxx, r1.xyzx, cb1[21].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 200: div r2.xy, cb1[22].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 201: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 202: movc r2.xyz, cb1[23].xxxx, r2.xyzx, cb1[22].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 203: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 204: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 205: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 206: movc r3.xyz, cb1[23].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 207: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 208: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 209: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 210: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 211: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 212: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 213: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 214: mad r0.w, r0.w, cb1[19].x, cb1[19].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 215: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 216: add r1.xyzw, cb1[17].xyzw, -cb1[18].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 217: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[18].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 218: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 219: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 220: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 221: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 222: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 223: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 224: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 225: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 226: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 227: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 228: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 229: ieq r6.xyzw, cb1[19].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 230: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 231: ieq r0.w, cb1[19].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 232: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 233: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 234: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 235: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 236: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 237: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 238: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 239: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 240: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 241: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 242: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 243: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 244: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 245: mad r0.xyz, cb1[19].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 246: endif
    }
    // DXBC 247: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 248: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 249: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 250: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 251: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 4
// Native vertex blob 16, parameter blob 4, DXBC SHA256 166d58bd15bfe332b0ed6eb1b57f4c74dbc6e121f81ec41b56394259e1ccd81f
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
    // DXBC 28: mul r0.z, r0.z, cb2[47].x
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 5
// Native fragment blob 17, parameter blob 9, DXBC SHA256 5f38d45e1d3d248e84d93ea7f79b351f5f016b746855b914fa0944b6ec2c7b7a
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.w, cb1[48].w, cb1[48].w
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w))) + asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w), asuint(_OutlineColor.w)));
    r0.w = asuint(arithmetic).w;
    // DXBC 2: add r1.xyz, r0.xyzx, -cb1[48].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 3: mad r1.xyz, r0.wwww, r1.xyzx, cb1[48].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(uint4(asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z), asuint(_OutlineColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r2.xyzw, cb1[48].wxyz, l(0xbf000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_OutlineColor.w), asuint(_OutlineColor.x), asuint(_OutlineColor.y), asuint(_OutlineColor.z))) + asfloat(uint4(0xbf000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r0.w, r2.x, r2.x
    arithmetic = asfloat(r2.xxxx) + asfloat(r2.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mad r2.xyz, r0.wwww, r2.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: ge r0.w, cb1[48].w, l(0x3f000000)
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

#if LIVE_MODEL_VERTEX_PROGRAM == 6
// Native vertex blob 18, parameter blob 0, DXBC SHA256 b2b39682c1b74ca84fecd8f7e3dfa433678bcce9fddcf4396016edfa7cd2f7e2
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
    // DXBC 28: mul r0.z, r0.z, cb2[40].x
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 7
// Native fragment blob 20, parameter blob 19, DXBC SHA256 25141ee7f9392ce59bbf98c1a0edcb06f305e02027794aa47a3dffe462873834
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
    v8.xyzw = asuint(input.texcoord10.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 8
// Native vertex blob 22, parameter blob 21, DXBC SHA256 0b6174544fc45a23a8903d0651b05fc429809adfae9e75a6b1e49e74d4092fc3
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
// Native fragment blob 24, parameter blob 23, DXBC SHA256 c9c71c818febfa375067a180af4660112202575ed241dcfde0bb4a5115446c16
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

#if LIVE_MODEL_VERTEX_PROGRAM == 10
// Native vertex blob 25, parameter blob 19, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 11
// Native fragment blob 26, parameter blob 19, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 12
// Native vertex blob 28, parameter blob 27, DXBC SHA256 4964913b716972e55fe1bc698140c8fc3447e695d4cda11edb89f1f21066e4c6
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 13
// Native fragment blob 30, parameter blob 29, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 14
// Native fragment blob 31, parameter blob 29, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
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
