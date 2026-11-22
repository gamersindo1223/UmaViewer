// Native source: Gallop/3D/Chara/ToonEye/TRefCf
// Asset path: assets/_gallop/resources/shader/3d/character/charactertooneyetrefcf.shader
// Native pathID: 5961921640928477900
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 96
float4 _BottomColor;
// Native byte offsets: 0
float4 _CharaColor;
// Native byte offsets: 400
float _CylinderBlend;
// Native byte offsets: 460
float _EyePupliScale;
// Native byte offsets: 432
float3 _FaceCenterPos;
// Native byte offsets: 404
float3 _FaceUp;
// Native byte offsets: 496, 592
float4 _FadeColor;
// Native byte offsets: 512, 608
float _FadeRate;
// Native byte offsets: 124
float _GradientBlendAlpha;
// Native byte offsets: 120
int _GradientBlendMode;
// Native byte offsets: 144
float4 _GradientEndPos;
// Native byte offsets: 116
float _GradientOffset;
// Native byte offsets: 112
float _GradientScale;
// Native byte offsets: 128
float4 _GradientStartPos;
// Native byte offsets: 176
float4 _High0Tex_ST;
// Native byte offsets: 224
float4 _HighParam1[3];
// Native byte offsets: 272
float4 _HighParam2[2];
// Native byte offsets: 160
int _IsGradientScreenMode;
// Native byte offsets: 16
float4 _LightProbeColor;
// Native byte offsets: 304
float _Limit;
// Native byte offsets: 192
float4 _MainParam[2];
// Native byte offsets: 32
float4 _MainTex_ST;
// Native byte offsets: 528
float4 _MaskColorB1;
// Native byte offsets: 544
float4 _MaskColorB2;
// Native byte offsets: 496
float4 _MaskColorG1;
// Native byte offsets: 512
float4 _MaskColorG2;
// Native byte offsets: 464
float4 _MaskColorR1;
// Native byte offsets: 480
float4 _MaskColorR2;
// Native byte offsets: 64
float _NormalizeNormal;
// Native byte offsets: 320
float4 _Offset;
// Native byte offsets: 448
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 480, 576
float4 _ReflectionOffsetScaleUV;
// Native byte offsets: 464, 560
float _ReflectionRate;
// Native byte offsets: 60
float _Saturation;
// Native byte offsets: 56
float _Silhouette;
// Native byte offsets: 368
float4 _ToonBrightColor;
// Native byte offsets: 384
float4 _ToonDarkColor;
// Native byte offsets: 348
float _ToonFeather;
// Native byte offsets: 344
float _ToonStep;
// Native byte offsets: 80
float4 _TopColor;
// Native byte offsets: 444
int _UseOriginalDirectionalLight;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float2 _GlobalMipBias;
float4 _GlobalToonColor;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float _Global_MaxDensity;
float _Global_MaxHeight;
float4 _MainLightPosition;
Texture2D<float4> _High0Tex;
Texture2D<float4> _High1Tex;
Texture2D<float4> _High2Tex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _ReflectionMask;
Texture2D<float4> _ReflectionTex;
SamplerState sampler_High0Tex;
SamplerState sampler_High1Tex;
SamplerState sampler_High2Tex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_ReflectionMask;
SamplerState sampler_ReflectionTex;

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
// Native vertex blob 5, parameter blob 4, DXBC SHA256 0c86ea82fde9d17ca908988cfe8eb4a147f1669b726e5c6d184d43d23c4b769b
struct LiveModelAttributes
{
    float3 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float2 texcoord0 : TEXCOORD0;
    float2 texcoord1 : TEXCOORD1;
    float2 texcoord2 : TEXCOORD2;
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
    uint4 r4 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xy = asuint(input.texcoord0);
    v3.xy = asuint(input.texcoord1);
    v4.xy = asuint(input.texcoord2);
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
    // DXBC 6: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add r1.xyzw, r1.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul o0.xyzw, r1.xyzw, cb2[28].wwww
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale)));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: sincos r1.x, r2.x, cb2[12].z
    sincos(asfloat(uint4(asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 10: add r1.yzw, v2.yyxy, l(0x00000000, 0xbf000000, 0xbf000000, 0xbf000000)
    arithmetic = asfloat(v2.yyxy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 11: add r2.yz, r1.wwzw, cb2[12].yyxy
    arithmetic = asfloat(r1.wwzw) + asfloat(uint4(asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].x), asuint(_MainParam[0].y)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 12: mul r3.xy, r1.xxxx, r2.yzyy
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.yzyy);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 13: mad r4.x, r2.z, r2.x, -r3.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 14: mad r4.y, r2.y, r2.x, r3.y
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r2.xxxx), asfloat(r3.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 15: add r2.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 16: mad r2.xy, r2.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 17: add r1.xz, r1.wwzw, cb2[13].yyxy
    arithmetic = asfloat(r1.wwzw) + asfloat(uint4(asuint(_MainParam[1].y), asuint(_MainParam[1].y), asuint(_MainParam[1].x), asuint(_MainParam[1].y)));
    r1.xz = asuint(arithmetic).xz;
    // DXBC 18: add r0.w, r1.y, r1.y
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.yyyy);
    r0.w = asuint(arithmetic).w;
    // DXBC 19: sincos r3.x, r4.x, cb2[13].z
    sincos(asfloat(uint4(asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 20: mul r1.yw, r1.xxxz, r3.xxxx
    arithmetic = asfloat(r1.xxxz) * asfloat(r3.xxxx);
    r1.yw = asuint(arithmetic).yw;
    // DXBC 21: mad r3.x, r1.z, r4.x, -r1.y
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r4.xxxx), asfloat((r1.yyyy ^ 0x80000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 22: mad r3.y, r1.x, r4.x, r1.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r4.xxxx), asfloat(r1.wwww));
    r3.y = asuint(arithmetic).y;
    // DXBC 23: add r1.xy, r3.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 24: mad r1.xy, r1.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 25: ge r1.z, v2.y, l(0x3f000000)
    r1.z = ((uint4(asfloat(v2.yyyy) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 26: movc o1.xy, r1.zzzz, r2.xyxx, r1.xyxx
    o1.xy = (LiveModelSelect(r1.zzzz, r2.xyxx, r1.xyxx)).xy;
    // DXBC 27: sincos r1.x, r2.x, cb2[14].z
    sincos(asfloat(uint4(asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 28: add r1.yw, v3.yyyx, l(0x00000000, 0xbf000000, 0x00000000, 0xbf000000)
    arithmetic = asfloat(v3.yyyx) + asfloat(uint4(0x00000000u, 0xbf000000u, 0x00000000u, 0xbf000000u));
    r1.yw = asuint(arithmetic).yw;
    // DXBC 29: add r2.yz, r1.yywy, cb2[14].yyxy
    arithmetic = asfloat(r1.yywy) + asfloat(uint4(asuint(_HighParam1[0].y), asuint(_HighParam1[0].y), asuint(_HighParam1[0].x), asuint(_HighParam1[0].y)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 30: mul r3.xy, r1.xxxx, r2.yzyy
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.yzyy);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 31: mad r2.z, r2.z, r2.x, -r3.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 32: mad r2.w, r2.y, r2.x, r3.y
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r2.xxxx), asfloat(r3.yyyy));
    r2.w = asuint(arithmetic).w;
    // DXBC 33: add r2.xy, r2.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 34: add r2.xy, r2.xyxx, cb2[20].xyxx
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(_Offset.x), asuint(_Offset.y), asuint(_Offset.x), asuint(_Offset.x)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 35: mad r2.xy, r2.xyxx, cb2[11].xyxx, cb2[11].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 36: add r2.zw, r1.yyyw, cb2[17].yyyx
    arithmetic = asfloat(r1.yyyw) + asfloat(uint4(asuint(_HighParam2[0].y), asuint(_HighParam2[0].y), asuint(_HighParam2[0].y), asuint(_HighParam2[0].x)));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 37: sincos r1.x, r3.x, cb2[17].z
    sincos(asfloat(uint4(asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 38: mul r3.yz, r1.xxxx, r2.zzwz
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.zzwz);
    r3.yz = asuint(arithmetic).yz;
    // DXBC 39: mad r4.z, r2.w, r3.x, -r3.y
    arithmetic = mad(asfloat(r2.wwww), asfloat(r3.xxxx), asfloat((r3.yyyy ^ 0x80000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 40: mad r4.w, r2.z, r3.x, r3.z
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r3.xxxx), asfloat(r3.zzzz));
    r4.w = asuint(arithmetic).w;
    // DXBC 41: add r2.zw, r4.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r4.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 42: add r2.zw, r2.zzzw, cb2[20].zzzw
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(asuint(_Offset.z), asuint(_Offset.z), asuint(_Offset.z), asuint(_Offset.w)));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 43: mad r2.zw, r2.zzzw, cb2[11].xxxy, cb2[11].zzzw
    arithmetic = mad(asfloat(r2.zzzw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 44: movc o1.zw, r1.zzzz, r2.xxxy, r2.zzzw
    o1.zw = (LiveModelSelect(r1.zzzz, r2.xxxy, r2.zzzw)).zw;
    // DXBC 45: add r2.xy, r1.ywyy, cb2[15].yxyy
    arithmetic = asfloat(r1.ywyy) + asfloat(uint4(asuint(_HighParam1[1].y), asuint(_HighParam1[1].x), asuint(_HighParam1[1].y), asuint(_HighParam1[1].y)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 46: add r1.xy, r1.ywyy, cb2[18].yxyy
    arithmetic = asfloat(r1.ywyy) + asfloat(uint4(asuint(_HighParam2[1].y), asuint(_HighParam2[1].x), asuint(_HighParam2[1].y), asuint(_HighParam2[1].y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 47: sincos r3.x, r4.x, cb2[15].z
    sincos(asfloat(uint4(asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 48: mul r2.zw, r2.xxxy, r3.xxxx
    arithmetic = asfloat(r2.xxxy) * asfloat(r3.xxxx);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 49: mad r3.x, r2.y, r4.x, -r2.z
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat((r2.zzzz ^ 0x80000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 50: mad r3.y, r2.x, r4.x, r2.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r2.wwww));
    r3.y = asuint(arithmetic).y;
    // DXBC 51: add r2.xy, r3.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 52: mad r2.xy, r2.xyxx, cb2[11].xyxx, cb2[11].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 53: sincos r3.x, r4.x, cb2[18].z
    sincos(asfloat(uint4(asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 54: mul r2.zw, r1.xxxy, r3.xxxx
    arithmetic = asfloat(r1.xxxy) * asfloat(r3.xxxx);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 55: mad r3.x, r1.y, r4.x, -r2.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r4.xxxx), asfloat((r2.zzzz ^ 0x80000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 56: mad r3.y, r1.x, r4.x, r2.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r4.xxxx), asfloat(r2.wwww));
    r3.y = asuint(arithmetic).y;
    // DXBC 57: add r1.xy, r3.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 58: mad r1.xy, r1.xyxx, cb2[11].xyxx, cb2[11].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 59: movc o2.xy, r1.zzzz, r2.xyxx, r1.xyxx
    o2.xy = (LiveModelSelect(r1.zzzz, r2.xyxx, r1.xyxx)).xy;
    // DXBC 60: add r1.xy, v4.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v4.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 61: add r1.xy, r1.xyxx, cb2[16].yxyy
    arithmetic = asfloat(r1.xyxx) + asfloat(uint4(asuint(_HighParam1[2].y), asuint(_HighParam1[2].x), asuint(_HighParam1[2].y), asuint(_HighParam1[2].y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 62: sincos r2.x, r3.x, cb2[16].z
    sincos(asfloat(uint4(asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 63: mul r2.xy, r1.xyxx, r2.xxxx
    arithmetic = asfloat(r1.xyxx) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 64: mad r2.z, r1.y, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 65: mad r2.w, r1.x, r3.x, r2.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r2.w = asuint(arithmetic).w;
    // DXBC 66: add r1.xy, r2.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 67: mad o2.zw, r1.xxxy, cb2[11].xxxy, cb2[11].zzzw
    arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 68: mul r1.x, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r1.x = asuint(arithmetic).x;
    // DXBC 69: mad r1.x, cb0[64].z, r0.x, r1.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 70: mad r1.x, cb0[66].z, r0.z, r1.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 71: add r1.x, r1.x, cb0[67].z
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: add r1.x, -r1.x, -cb0[140].w
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 73: div_sat o3.x, r1.x, cb0[141].w
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o3.x = asuint(arithmetic).x;
    // DXBC 74: movc o3.z, r1.z, cb2[14].w, cb2[17].w
    o3.z = (LiveModelSelect(r1.zzzz, uint4(asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w)), uint4(asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w)))).z;
    // DXBC 75: movc o3.w, r1.z, cb2[15].w, cb2[18].w
    o3.w = (LiveModelSelect(r1.zzzz, uint4(asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w)), uint4(asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w)))).w;
    // DXBC 76: div o3.y, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 77: add r1.xyw, r0.xyxz, -cb2[27].xyxz
    arithmetic = asfloat(r0.xyxz) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.z)) ^ 0x80000000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 78: dp3 r1.x, cb2[25].yzwy, r1.xywx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r1.xywx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 79: mad r1.xyw, r1.xxxx, cb2[25].yzyw, cb2[27].xyxz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.x), asuint(_FaceUp.z))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.z))));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 80: add r1.xyw, r0.xyxz, -r1.xyxw
    arithmetic = asfloat(r0.xyxz) + asfloat((r1.xyxw ^ 0x80000000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 81: mov o5.xyz, r0.xyzx
    o5.xyz = (r0.xyzx).xyz;
    // DXBC 82: dp3 r0.x, r1.xywx, r1.xywx
    arithmetic = (dot((asfloat(r1.xywx)).xyz, (asfloat(r1.xywx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 83: rsq r0.x, r0.x
    arithmetic = rsqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 84: dp3 r0.y, v1.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 85: sqrt r0.y, r0.y
    arithmetic = sqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 86: ge r0.z, l(0x3727c5ac), r0.y
    r0.z = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.yyyy)) * 0xffffffffu)).z;
    // DXBC 87: and r0.z, r0.z, l(0x3f800000)
    r0.z = ((r0.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 88: add r2.x, -r0.y, l(0x3f800000)
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.x = asuint(arithmetic).x;
    // DXBC 89: mad r0.y, r0.z, r2.x, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r2.xxxx), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 90: div r2.xyz, v1.xyzx, r0.yyyy
    arithmetic = asfloat(v1.xyzx) / asfloat(r0.yyyy);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 91: add r3.xyz, -r2.xyzx, v1.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(v1.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 92: ge r0.y, l(0x3f000000), cb2[4].x
    r0.y = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).y;
    // DXBC 93: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 94: mad r2.xyz, r0.yyyy, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mul r3.xyz, r2.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r2.xyw, cb1[0].xyxz, r2.xxxx, r3.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r2.xxxx), asfloat(r3.xyxz));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 97: mad r2.xyz, cb1[2].xyzx, r2.zzzz, r2.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r2.zzzz), asfloat(r2.xywx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mad r0.xyz, r1.xywx, r0.xxxx, -r2.xyzx
    arithmetic = mad(asfloat(r1.xywx), asfloat(r0.xxxx), asfloat((r2.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 99: mad r0.xyz, cb2[25].xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend))), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 101: mul r1.xyw, r0.yyyy, cb0[65].xyxz
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[2][1])));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 102: mad r1.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxw));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 103: mad o6.xyz, cb0[66].xyzx, r0.zzzz, r1.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r1.xywx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 104: add r0.x, v2.y, v2.y
    arithmetic = asfloat(v2.yyyy) + asfloat(v2.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 105: movc o7.y, r1.z, r0.w, r0.x
    o7.y = (LiveModelSelect(r1.zzzz, r0.wwww, r0.xxxx)).y;
    // DXBC 106: mov o7.x, v2.x
    o7.x = (v2.xxxx).x;
    // DXBC 107: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    result.texcoord4.xy = asfloat(o3).xy;
    result.texcoord6.xy = asfloat(o3).zw;
    result.texcoord7.xyz = asfloat(o4).xyz;
    result.texcoord8.xyz = asfloat(o5).xyz;
    result.texcoord9.xyz = asfloat(o6).xyz;
    result.texcoord10.xy = asfloat(o7).xy;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 3
// Native fragment blob 8, parameter blob 6, DXBC SHA256 8bab14405151325eb990c0cc085e90f046b88a427755997b1ab9b5ce97d5e12b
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    v3.zw = asuint(input.texcoord6.xy);
    v4.xyz = asuint(input.texcoord7.xyz);
    v5.xyz = asuint(input.texcoord8.xyz);
    v6.xyz = asuint(input.texcoord9.xyz);
    v7.xy = asuint(input.texcoord10.xy);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample_b r1.xyzw, v7.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _ReflectionMask.SampleBias(sampler_ReflectionMask, (asfloat(v7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r1.yz, v7.xxyx, cb1[30].zzwz, cb1[30].xxyx
    arithmetic = mad(asfloat(v7.xxyx), asfloat(uint4(asuint(_ReflectionOffsetScaleUV.z), asuint(_ReflectionOffsetScaleUV.z), asuint(_ReflectionOffsetScaleUV.w), asuint(_ReflectionOffsetScaleUV.z))), asfloat(uint4(asuint(_ReflectionOffsetScaleUV.x), asuint(_ReflectionOffsetScaleUV.x), asuint(_ReflectionOffsetScaleUV.y), asuint(_ReflectionOffsetScaleUV.x))));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 3: sample_b r2.xyzw, r1.yzyy, t4.xyzw, s4, cb0[5].x
    arithmetic = _ReflectionTex.SampleBias(sampler_ReflectionTex, (asfloat(r1.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.x, r1.x, cb1[29].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 5: mul r1.x, r2.w, r1.x
    arithmetic = asfloat(r2.wwww) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 6: add r2.xyzw, -r0.xyzw, r2.xyzw
    arithmetic = asfloat((r0.xyzw ^ 0x80000000u)) + asfloat(r2.xyzw);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r0.xyzw, r1.xxxx, r2.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r1.x, r1.x, v3.z, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 11: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 12: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 13: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 14: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 15: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 16: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 17: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r1.x, r1.x, v3.w, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 20: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 21: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 22: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 23: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 24: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 25: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 26: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 27: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 28: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad r1.x, r1.x, cb1[16].w, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 30: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 31: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 32: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 33: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 34: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 35: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 36: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 37: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: dp3 r1.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 39: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 40: mul r1.xyz, r1.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 41: dp3 r1.w, cb1[28].xyzx, cb1[28].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 42: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 43: itof r2.x, cb1[27].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.x = asuint(arithmetic).x;
    // DXBC 44: ge r2.x, r2.x, l(0x3f800000)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
    // DXBC 45: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 46: mad r2.yzw, cb1[28].xxyz, r1.wwww, -r1.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z))), asfloat(r1.wwww), asfloat((r1.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 47: mad r1.xyz, r2.xxxx, r2.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzwy), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 48: dp3 r1.x, v4.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 49: mad r1.x, r1.x, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 50: add r1.y, -cb1[21].w, cb1[21].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.y = asuint(arithmetic).y;
    // DXBC 51: add r1.x, -r1.x, r1.y
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 52: div r1.x, r1.x, cb1[21].w
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.x = asuint(arithmetic).x;
    // DXBC 53: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 54: ge r1.y, l(0x00000000), cb1[21].w
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).y;
    // DXBC 55: and r1.y, r1.y, l(0x3f800000)
    r1.y = ((r1.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 56: mad r1.x, r1.y, -r1.x, r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 57: mul r1.yzw, r0.xxyz, cb0[145].xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 58: mul r1.yzw, r1.yyzw, l(0x00000000, 0x3f333333, 0x3f333333, 0x3f333333)
    arithmetic = asfloat(r1.yyzw) * asfloat(uint4(0x00000000u, 0x3f333333u, 0x3f333333u, 0x3f333333u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 59: ge r2.x, l(0x3f000000), cb1[23].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 60: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 61: add r3.xyz, cb1[23].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 63: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[23].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 64: mad r0.xyz, r0.xyzx, r2.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.yzwy), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 65: ge r2.x, l(0x3f000000), cb1[24].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 66: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 67: add r3.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 69: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[24].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 70: mad r1.yzw, r1.yyzw, r2.yyzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyzw), asfloat(r2.yyzw), asfloat(r3.xxyz));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 71: add r1.yzw, -r0.xxyz, r1.yyzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r1.yyzw);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 72: mad r0.xyz, r1.xxxx, r1.yzwy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r2.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 75: mad_sat r1.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r1.w = asuint(arithmetic).w;
    // DXBC 76: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mad r0.xyz, r1.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 78: add r1.xyz, -r0.xyzx, cb1[31].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_FadeColor.x), asuint(_FadeColor.y), asuint(_FadeColor.z), asuint(_FadeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r0.xyz, cb1[31].wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mul o0.w, r0.w, cb1[32].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 81: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 82: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 83: ieq r0.w, cb1[7].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 84: ge r1.x, l(0x00000000), cb1[7].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 85: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 86: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 87: div r1.xy, cb1[8].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 88: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 89: movc r1.xyz, cb1[10].xxxx, r1.xyzx, cb1[8].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 90: div r2.xy, cb1[9].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 91: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 92: movc r2.xyz, cb1[10].xxxx, r2.xyzx, cb1[9].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 93: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 94: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 95: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 96: movc r3.xyz, cb1[10].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 97: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 98: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 99: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 100: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 101: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 102: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 103: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 104: mad r0.w, r0.w, cb1[7].x, cb1[7].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 105: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 106: add r1.xyzw, cb1[5].xyzw, -cb1[6].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 107: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[6].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 108: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 109: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 110: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 111: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 112: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 113: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 114: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 115: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 116: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 117: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 118: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 119: ieq r6.xyzw, cb1[7].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 120: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 121: ieq r0.w, cb1[7].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 122: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 123: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 124: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 125: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 126: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 127: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 128: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 129: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 130: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 131: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 132: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 133: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 134: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 135: mad r0.xyz, cb1[7].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 136: endif
    }
    // DXBC 137: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 138: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 139: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 140: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 141: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 9, parameter blob 7, DXBC SHA256 fad1bdc2f5517150ce657564133cb1c9cbb1d00132a385c9f8e7b3c99fe51187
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    v3.zw = asuint(input.texcoord6.xy);
    v4.xyz = asuint(input.texcoord7.xyz);
    v5.xyz = asuint(input.texcoord8.xyz);
    v6.xyz = asuint(input.texcoord9.xyz);
    v7.xy = asuint(input.texcoord10.xy);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: min r2.xyz, r1.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r1.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r2.xyz, -r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 4: max r1.xyz, r1.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r1.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: add r1.xyz, r1.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mul r1.xyz, r1.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: add r3.xyz, cb1[29].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r3.xyz, r2.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r3.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r4.xyz, cb1[30].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r4.xyz, r1.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r3.xyz, r3.xyzx, r4.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r4.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r4.xyz, cb1[31].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r2.xyw, r2.yyyy, r4.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 16: mul r2.xyw, r2.xyxw, r3.xyxz
    arithmetic = asfloat(r2.xyxw) * asfloat(r3.xyxz);
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 17: add r3.xyz, cb1[32].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyw, r1.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 19: mul r1.xyw, r1.xyxw, r2.xyxw
    arithmetic = asfloat(r1.xyxw) * asfloat(r2.xyxw);
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 20: add r2.xyw, cb1[33].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 21: mad r2.xyz, r2.zzzz, r2.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul r1.xyw, r1.xyxw, r2.xyxz
    arithmetic = asfloat(r1.xyxw) * asfloat(r2.xyxz);
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 23: add r2.xyz, cb1[34].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, r1.zzzz, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r0.xyz, r1.xywx, r2.xyzx
    arithmetic = asfloat(r1.xywx) * asfloat(r2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: sample_b r1.xyzw, v7.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _ReflectionMask.SampleBias(sampler_ReflectionMask, (asfloat(v7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r1.yz, v7.xxyx, cb1[36].zzwz, cb1[36].xxyx
    arithmetic = mad(asfloat(v7.xxyx), asfloat(uint4(asuint(_ReflectionOffsetScaleUV.z), asuint(_ReflectionOffsetScaleUV.z), asuint(_ReflectionOffsetScaleUV.w), asuint(_ReflectionOffsetScaleUV.z))), asfloat(uint4(asuint(_ReflectionOffsetScaleUV.x), asuint(_ReflectionOffsetScaleUV.x), asuint(_ReflectionOffsetScaleUV.y), asuint(_ReflectionOffsetScaleUV.x))));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 28: sample_b r2.xyzw, r1.yzyy, t5.xyzw, s5, cb0[5].x
    arithmetic = _ReflectionTex.SampleBias(sampler_ReflectionTex, (asfloat(r1.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mul r1.x, r1.x, cb1[35].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate), asuint(_ReflectionRate)));
    r1.x = asuint(arithmetic).x;
    // DXBC 30: mul r1.x, r2.w, r1.x
    arithmetic = asfloat(r2.wwww) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 31: add r2.xyzw, -r0.xyzw, r2.xyzw
    arithmetic = asfloat((r0.xyzw ^ 0x80000000u)) + asfloat(r2.xyzw);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: mad r0.xyzw, r1.xxxx, r2.xyzw, r0.xyzw
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzw), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mad r1.x, r1.x, v3.z, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 35: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 36: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 37: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 38: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 39: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 40: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 41: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 42: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 44: mad r1.x, r1.x, v3.w, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 46: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 47: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 48: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 49: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 50: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 51: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 52: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 53: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 54: mad r1.x, r1.x, cb1[16].w, -cb1[19].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 55: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 56: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 57: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 58: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 59: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 60: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 61: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 62: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 63: dp3 r1.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 64: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 65: mul r1.xyz, r1.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 66: dp3 r1.w, cb1[28].xyzx, cb1[28].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 67: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 68: itof r2.x, cb1[27].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.x = asuint(arithmetic).x;
    // DXBC 69: ge r2.x, r2.x, l(0x3f800000)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
    // DXBC 70: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 71: mad r2.yzw, cb1[28].xxyz, r1.wwww, -r1.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z))), asfloat(r1.wwww), asfloat((r1.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 72: mad r1.xyz, r2.xxxx, r2.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzwy), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 73: dp3 r1.x, v4.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 74: mad r1.x, r1.x, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 75: add r1.y, -cb1[21].w, cb1[21].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.y = asuint(arithmetic).y;
    // DXBC 76: add r1.x, -r1.x, r1.y
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 77: div r1.x, r1.x, cb1[21].w
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.x = asuint(arithmetic).x;
    // DXBC 78: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 79: ge r1.y, l(0x00000000), cb1[21].w
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).y;
    // DXBC 80: and r1.y, r1.y, l(0x3f800000)
    r1.y = ((r1.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 81: mad r1.x, r1.y, -r1.x, r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 82: mul r1.yzw, r0.xxyz, cb0[145].xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 83: mul r1.yzw, r1.yyzw, l(0x00000000, 0x3f333333, 0x3f333333, 0x3f333333)
    arithmetic = asfloat(r1.yyzw) * asfloat(uint4(0x00000000u, 0x3f333333u, 0x3f333333u, 0x3f333333u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 84: ge r2.x, l(0x3f000000), cb1[23].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 85: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 86: add r3.xyz, cb1[23].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 88: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[23].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 89: mad r0.xyz, r0.xyzx, r2.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.yzwy), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 90: ge r2.x, l(0x3f000000), cb1[24].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 91: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 92: add r3.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 93: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 94: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[24].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 95: mad r1.yzw, r1.yyzw, r2.yyzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyzw), asfloat(r2.yyzw), asfloat(r3.xxyz));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 96: add r1.yzw, -r0.xxyz, r1.yyzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r1.yyzw);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 97: mad r0.xyz, r1.xxxx, r1.yzwy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 99: add r2.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 100: mad_sat r1.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r1.w = asuint(arithmetic).w;
    // DXBC 101: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r0.xyz, r1.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 103: add r1.xyz, -r0.xyzx, cb1[37].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_FadeColor.x), asuint(_FadeColor.y), asuint(_FadeColor.z), asuint(_FadeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mad r0.xyz, cb1[37].wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w), asuint(_FadeColor.w))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mul o0.w, r0.w, cb1[38].x
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate), asuint(_FadeRate)));
    o0.w = asuint(arithmetic).w;
    // DXBC 106: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 107: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 108: ieq r0.w, cb1[7].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 109: ge r1.x, l(0x00000000), cb1[7].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 110: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 111: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 112: div r1.xy, cb1[8].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 113: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 114: movc r1.xyz, cb1[10].xxxx, r1.xyzx, cb1[8].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 115: div r2.xy, cb1[9].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 116: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 117: movc r2.xyz, cb1[10].xxxx, r2.xyzx, cb1[9].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 118: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 119: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 120: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 121: movc r3.xyz, cb1[10].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 122: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 123: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 124: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 125: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 126: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 127: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 128: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 129: mad r0.w, r0.w, cb1[7].x, cb1[7].y
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 130: add_sat r0.w, r0.w, l(0x3f000000)
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 131: add r1.xyzw, cb1[5].xyzw, -cb1[6].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 132: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[6].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 133: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 134: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 135: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 136: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 137: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 138: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 139: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 140: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 141: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 142: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 143: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 144: ieq r6.xyzw, cb1[7].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 145: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 146: ieq r0.w, cb1[7].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 147: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 148: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 149: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 150: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 151: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 152: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 153: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 154: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 155: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 156: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 157: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 158: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 159: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 160: mad r0.xyz, cb1[7].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 161: endif
    }
    // DXBC 162: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 163: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 164: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 166: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 11, parameter blob 10, DXBC SHA256 cf9c53d3bd94c0edd5ced6b9b5c745fa27fe67e88fbac4ebabd19cfe4bae110d
struct LiveModelAttributes
{
    float3 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float2 texcoord0 : TEXCOORD0;
    float2 texcoord1 : TEXCOORD1;
    float2 texcoord2 : TEXCOORD2;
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xy = asuint(input.texcoord0);
    v3.xy = asuint(input.texcoord1);
    v4.xy = asuint(input.texcoord2);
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
    // DXBC 8: mad o1.xy, v2.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mov o1.zw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).zw;
    // DXBC 10: mov o2.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 11: mov o3.xy, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xy = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xy;
    // DXBC 12: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    result.texcoord6.xy = asfloat(o3).xy;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 6
// Native fragment blob 14, parameter blob 12, DXBC SHA256 59e18bfd3fab88aae758f41cc52b812d6b04351741a9c3970215184c19baede4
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
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord6.xy);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul o0.xyz, r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 3: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 7
// Native vertex blob 16, parameter blob 2, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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
// Native fragment blob 17, parameter blob 2, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
