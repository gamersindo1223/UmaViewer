// Native source: Gallop/3D/Chara/ScreenMappingToonEye/T
// Asset path: assets/_gallop/resources/shader/3d/character/characterscreenmappingtooneyet.shader
// Native pathID: -188442199376588202
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 0
float4 _CharaColor;
// Native byte offsets: 304
float _CylinderBlend;
// Native byte offsets: 364
float _EyePupliScale;
// Native byte offsets: 336
float3 _FaceCenterPos;
// Native byte offsets: 308
float3 _FaceUp;
// Native byte offsets: 80
float4 _High0Tex_ST;
// Native byte offsets: 128
float4 _HighParam1[3];
// Native byte offsets: 176
float4 _HighParam2[2];
// Native byte offsets: 16
float4 _LightProbeColor;
// Native byte offsets: 208
float _Limit;
// Native byte offsets: 96
float4 _MainParam[2];
// Native byte offsets: 32
float4 _MainTex_ST;
// Native byte offsets: 432
float4 _MaskColorB1;
// Native byte offsets: 448
float4 _MaskColorB2;
// Native byte offsets: 400
float4 _MaskColorG1;
// Native byte offsets: 416
float4 _MaskColorG2;
// Native byte offsets: 368
float4 _MaskColorR1;
// Native byte offsets: 384
float4 _MaskColorR2;
// Native byte offsets: 64
float _NormalizeNormal;
// Native byte offsets: 224
float4 _Offset;
// Native byte offsets: 352
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 60
float _Saturation;
// Native byte offsets: 388, 484
float _ScreenMappingBlendMode;
// Native byte offsets: 368, 464
float4 _ScreenMappingColor;
// Native byte offsets: 384, 480
float _ScreenMappingColorPower;
// Native byte offsets: 400, 496
float _ScreenMappingPatternInterval;
// Native byte offsets: 404, 500
float _ScreenMappingPatternLength;
// Native byte offsets: 396, 492
float _ScreenMappingPatternReverse;
// Native byte offsets: 392, 488
float _ScreenMappingPatternType;
// Native byte offsets: 56
float _Silhouette;
// Native byte offsets: 272
float4 _ToonBrightColor;
// Native byte offsets: 288
float4 _ToonDarkColor;
// Native byte offsets: 252
float _ToonFeather;
// Native byte offsets: 248
float _ToonStep;
// Native byte offsets: 348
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
SamplerState sampler_High0Tex;
SamplerState sampler_High1Tex;
SamplerState sampler_High2Tex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 516c7dc82f1890f12d2b31f81e1c28e6df0998e642efd527c6bfd940f522e48b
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
    // DXBC 8: mul o0.xyzw, r1.xyzw, cb2[22].wwww
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale)));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: add r1.xy, v2.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v2.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 10: add r1.zw, r1.xxxy, cb2[6].yyyx
    arithmetic = asfloat(r1.xxxy) + asfloat(uint4(asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].x)));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 11: add r1.xy, r1.xyxx, cb2[7].yxyy
    arithmetic = asfloat(r1.xyxx) + asfloat(uint4(asuint(_MainParam[1].y), asuint(_MainParam[1].x), asuint(_MainParam[1].y), asuint(_MainParam[1].y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 12: sincos r2.x, r3.x, cb2[6].z
    sincos(asfloat(uint4(asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 13: mul r2.xy, r1.zwzz, r2.xxxx
    arithmetic = asfloat(r1.zwzz) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 14: mad r4.x, r1.w, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 15: mad r4.y, r1.z, r3.x, r2.y
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 16: add r1.zw, r4.xxxy, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r4.xxxy) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 17: mad r1.zw, r1.zzzw, cb2[2].xxxy, cb2[2].zzzw
    arithmetic = mad(asfloat(r1.zzzw), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.y))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.w))));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 18: sincos r2.x, r3.x, cb2[7].z
    sincos(asfloat(uint4(asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 19: mul r2.xy, r1.xyxx, r2.xxxx
    arithmetic = asfloat(r1.xyxx) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 20: mad r4.x, r1.y, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 21: mad r4.y, r1.x, r3.x, r2.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 22: add r1.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 23: mad r1.xy, r1.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 24: ge r0.w, v2.y, l(0x3f000000)
    r0.w = ((uint4(asfloat(v2.yyyy) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 25: movc o1.xy, r0.wwww, r1.zwzz, r1.xyxx
    o1.xy = (LiveModelSelect(r0.wwww, r1.zwzz, r1.xyxx)).xy;
    // DXBC 26: sincos r1.x, r2.x, cb2[8].z
    sincos(asfloat(uint4(asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 27: add r1.yz, v3.yyxy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(v3.yyxy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 28: add r2.yz, r1.yyzy, cb2[8].yyxy
    arithmetic = asfloat(r1.yyzy) + asfloat(uint4(asuint(_HighParam1[0].y), asuint(_HighParam1[0].y), asuint(_HighParam1[0].x), asuint(_HighParam1[0].y)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 29: mul r1.xw, r1.xxxx, r2.yyyz
    arithmetic = asfloat(r1.xxxx) * asfloat(r2.yyyz);
    r1.xw = asuint(arithmetic).xw;
    // DXBC 30: mad r2.z, r2.z, r2.x, -r1.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xxxx), asfloat((r1.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 31: mad r2.w, r2.y, r2.x, r1.w
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r2.xxxx), asfloat(r1.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 32: add r1.xw, r2.zzzw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 33: add r1.xw, r1.xxxw, cb2[14].xxxy
    arithmetic = asfloat(r1.xxxw) + asfloat(uint4(asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.y)));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 34: mad r1.xw, r1.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r1.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 35: add r2.xy, r1.yzyy, cb2[11].yxyy
    arithmetic = asfloat(r1.yzyy) + asfloat(uint4(asuint(_HighParam2[0].y), asuint(_HighParam2[0].x), asuint(_HighParam2[0].y), asuint(_HighParam2[0].y)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 36: sincos r3.x, r4.x, cb2[11].z
    sincos(asfloat(uint4(asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 37: mul r2.zw, r2.xxxy, r3.xxxx
    arithmetic = asfloat(r2.xxxy) * asfloat(r3.xxxx);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 38: mad r3.z, r2.y, r4.x, -r2.z
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat((r2.zzzz ^ 0x80000000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 39: mad r3.w, r2.x, r4.x, r2.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r2.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 40: add r2.xy, r3.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 41: add r2.xy, r2.xyxx, cb2[14].zwzz
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(_Offset.z), asuint(_Offset.w), asuint(_Offset.z), asuint(_Offset.z)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 42: mad r2.xy, r2.xyxx, cb2[5].xyxx, cb2[5].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 43: movc o1.zw, r0.wwww, r1.xxxw, r2.xxxy
    o1.zw = (LiveModelSelect(r0.wwww, r1.xxxw, r2.xxxy)).zw;
    // DXBC 44: add r1.xw, r1.yyyz, cb2[9].yyyx
    arithmetic = asfloat(r1.yyyz) + asfloat(uint4(asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].x)));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 45: add r1.yz, r1.yyzy, cb2[12].yyxy
    arithmetic = asfloat(r1.yyzy) + asfloat(uint4(asuint(_HighParam2[1].y), asuint(_HighParam2[1].y), asuint(_HighParam2[1].x), asuint(_HighParam2[1].y)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 46: sincos r2.x, r3.x, cb2[9].z
    sincos(asfloat(uint4(asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 47: mul r2.xy, r1.xwxx, r2.xxxx
    arithmetic = asfloat(r1.xwxx) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 48: mad r4.x, r1.w, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 49: mad r4.y, r1.x, r3.x, r2.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 50: add r1.xw, r4.xxxy, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r4.xxxy) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 51: mad r1.xw, r1.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r1.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r1.xw = asuint(arithmetic).xw;
    // DXBC 52: sincos r2.x, r3.x, cb2[12].z
    sincos(asfloat(uint4(asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 53: mul r2.xy, r1.yzyy, r2.xxxx
    arithmetic = asfloat(r1.yzyy) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 54: mad r4.x, r1.z, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 55: mad r4.y, r1.y, r3.x, r2.y
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 56: add r1.yz, r4.xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r4.xxyx) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 57: mad r1.yz, r1.yyzy, cb2[5].xxyx, cb2[5].zzwz
    arithmetic = mad(asfloat(r1.yyzy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z))));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 58: movc o2.xy, r0.wwww, r1.xwxx, r1.yzyy
    o2.xy = (LiveModelSelect(r0.wwww, r1.xwxx, r1.yzyy)).xy;
    // DXBC 59: add r1.xy, v4.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v4.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 60: add r1.xy, r1.xyxx, cb2[10].yxyy
    arithmetic = asfloat(r1.xyxx) + asfloat(uint4(asuint(_HighParam1[2].y), asuint(_HighParam1[2].x), asuint(_HighParam1[2].y), asuint(_HighParam1[2].y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 61: sincos r2.x, r3.x, cb2[10].z
    sincos(asfloat(uint4(asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 62: mul r1.zw, r1.xxxy, r2.xxxx
    arithmetic = asfloat(r1.xxxy) * asfloat(r2.xxxx);
    r1.zw = asuint(arithmetic).zw;
    // DXBC 63: mad r2.z, r1.y, r3.x, -r1.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxxx), asfloat((r1.zzzz ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 64: mad r2.w, r1.x, r3.x, r1.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxxx), asfloat(r1.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 65: add r1.xy, r2.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 66: mad o2.zw, r1.xxxy, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 67: mul r1.x, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r1.x = asuint(arithmetic).x;
    // DXBC 68: mad r1.x, cb0[64].z, r0.x, r1.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 69: mad r1.x, cb0[66].z, r0.z, r1.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 70: add r1.x, r1.x, cb0[67].z
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r1.x = asuint(arithmetic).x;
    // DXBC 71: add r1.x, -r1.x, -cb0[140].w
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: div_sat o3.x, r1.x, cb0[141].w
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o3.x = asuint(arithmetic).x;
    // DXBC 73: movc o3.z, r0.w, cb2[8].w, cb2[11].w
    o3.z = (LiveModelSelect(r0.wwww, uint4(asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w)), uint4(asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w)))).z;
    // DXBC 74: movc o3.w, r0.w, cb2[9].w, cb2[12].w
    o3.w = (LiveModelSelect(r0.wwww, uint4(asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w)), uint4(asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w)))).w;
    // DXBC 75: div o3.y, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 76: add r1.xyz, r0.xyzx, -cb2[21].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 77: dp3 r0.w, cb2[19].yzwy, r1.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 78: mad r1.xyz, r0.wwww, cb2[19].yzwy, cb2[21].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 79: add r1.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mov o5.xyz, r0.xyzx
    o5.xyz = (r0.xyzx).xyz;
    // DXBC 81: dp3 r0.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 82: rsq r0.x, r0.x
    arithmetic = rsqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 83: dp3 r0.y, v1.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 84: sqrt r0.y, r0.y
    arithmetic = sqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 85: ge r0.z, l(0x3727c5ac), r0.y
    r0.z = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.yyyy)) * 0xffffffffu)).z;
    // DXBC 86: and r0.z, r0.z, l(0x3f800000)
    r0.z = ((r0.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 87: add r0.w, -r0.y, l(0x3f800000)
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 88: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 89: div r0.yzw, v1.xxyz, r0.yyyy
    arithmetic = asfloat(v1.xxyz) / asfloat(r0.yyyy);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 90: add r2.xyz, -r0.yzwy, v1.xyzx
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(v1.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 91: ge r1.w, l(0x3f000000), cb2[4].x
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 92: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 93: mad r0.yzw, r1.wwww, r2.xxyz, r0.yyzw
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xxyz), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 94: mul r2.xyz, r0.zzzz, cb1[1].xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r2.xyz, cb1[0].xyzx, r0.yyyy, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyyy), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r0.yzw, cb1[2].xxyz, r0.wwww, r2.xxyz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r0.wwww), asfloat(r2.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 97: mad r1.xyz, r1.xyzx, r0.xxxx, -r0.yzwy
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r0.xxxx), asfloat((r0.yzwy ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mad r0.xyz, cb2[19].xxxx, r1.xyzx, r0.yzwy
    arithmetic = mad(asfloat(uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend))), asfloat(r1.xyzx), asfloat(r0.yzwy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 99: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 100: mul r1.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 102: mad o6.xyz, cb0[66].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 103: ret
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
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 4, parameter blob 2, DXBC SHA256 dba5bc0583b18b2ad03f2916b7ff71edf77117759dd6d9517472aa3c08a55cc7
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
    // DXBC 5: mul r0.zw, r0.zzzz, cb1[25].xxxy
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
    // DXBC 30: ge r3.xyzw, l(0x40d00000, 0x40b00000, 0x40900000, 0x40600000), cb1[24].zzzz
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
    // DXBC 49: ge r1.xyzw, l(0x40200000, 0x3fc00000, 0x3f000000, 0x3f000000), cb1[24].zzzw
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
    // DXBC 62: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 64: lt r0.y, l(0x00000000), r1.x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 65: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 66: movc r0.yz, r0.yyyy, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r0.yz = (LiveModelSelect(r0.yyyy, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 67: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 68: movc r0.yz, r0.wwww, l(0x00000000,0x00000000,0xbf800000,0x00000000), r0.yyzy
    r0.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0x00000000u), r0.yyzy)).yz;
    // DXBC 69: add r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 70: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 71: mad r1.x, r1.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: lt r0.z, l(0x00000000), r1.x
    r0.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).z;
    // DXBC 73: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 74: movc r0.zw, r0.zzzz, l(0x00000000,0x00000000,0x3f800000,0x00000000), r1.xxxy
    r0.zw = (LiveModelSelect(r0.zzzz, uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x00000000u), r1.xxxy)).zw;
    // DXBC 75: lt r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 76: movc r0.zw, r1.xxxx, l(0x00000000,0x00000000,0x00000000,0xbf800000), r0.zzzw
    r0.zw = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0xbf800000u), r0.zzzw)).zw;
    // DXBC 77: add r0.z, r0.w, r0.z
    arithmetic = asfloat(r0.wwww) + asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 78: max r0.yz, r0.yyzy, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r0.yyzy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 79: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 80: add r1.xyz, r0.zzzz, r1.xyzx
    arithmetic = asfloat(r0.zzzz) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 82: add r0.yzw, r0.yyyy, r1.xxyz
    arithmetic = asfloat(r0.yyyy) + asfloat(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 83: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 84: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 85: lt r1.z, l(0x00000000), r1.x
    r1.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).z;
    // DXBC 86: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 87: movc r1.yz, r1.zzzz, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 88: lt r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 89: movc r1.xy, r1.xxxx, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 90: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 91: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 92: add r0.yzw, r0.yyzw, r1.xxxx
    arithmetic = asfloat(r0.yyzw) + asfloat(r1.xxxx);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 93: mul r1.xyz, r0.yzwy, cb0[145].xyzx
    arithmetic = asfloat(r0.yzwy) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mul r1.xyz, r1.xyzx, l(0x3f333333, 0x3f333333, 0x3f333333, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x3f333333u, 0x3f333333u, 0x3f333333u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 95: add r2.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 96: ge r1.w, l(0x3f000000), cb1[18].w
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 97: and r2.w, r1.w, l(0x3f800000)
    r2.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 98: movc r3.xyz, r1.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r1.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 99: mad r2.xyz, r2.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r1.xyz, r1.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r2.xyz, cb1[23].xyzx, cb1[24].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(r1.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 102: add r3.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 103: mad r4.xyz, -cb1[23].xyzx, cb1[24].xxxx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x)) ^ 0x80000000u)), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mad r3.xyz, -r3.xyzx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((r3.xyzx ^ 0x80000000u)), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mul r4.xyz, cb1[23].xyzx, cb1[24].xxxx
    arithmetic = asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))) * asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 106: mad r4.xyz, r1.xyzx, r4.xyzx, -r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r4.xyzx), asfloat((r3.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 107: ge r5.xyz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000), cb1[24].yyyy
    r5.xyz = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode)))) * 0xffffffffu)).xyz;
    // DXBC 108: and r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r5.xyz = ((r5.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 109: mad r3.xyz, r5.xxxx, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r5.xxxx), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 110: add r2.xyz, r2.xyzx, -r3.xyzx
    arithmetic = asfloat(r2.xyzx) + asfloat((r3.xyzx ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 111: mad r2.xyz, r5.yyyy, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r5.yyyy), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 112: mad r3.xyz, cb1[23].xyzx, cb1[24].xxxx, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 113: mad r2.xyz, r5.zzzz, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r5.zzzz), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 114: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 115: mul r2.xyz, r2.xyzx, cb1[23].wwww
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 116: mad r1.xyz, r0.xxxx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 117: add r2.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 118: ge r0.x, l(0x3f000000), cb1[17].w
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 119: and r1.w, r0.x, l(0x3f800000)
    r1.w = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 120: movc r3.xyz, r0.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[17].xyzx
    r3.xyz = (LiveModelSelect(r0.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 121: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 122: mad r0.xyz, r0.yzwy, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.yzwy), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 123: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 124: itof r0.w, cb1[21].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r0.w = asuint(arithmetic).w;
    // DXBC 125: ge r0.w, r0.w, l(0x3f800000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 126: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 127: dp3 r1.w, cb1[22].xyzx, cb1[22].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 128: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 129: dp3 r2.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 130: rsq r2.x, r2.x
    arithmetic = rsqrt(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 131: mul r2.xyz, r2.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 132: mad r3.xyz, cb1[22].xyzx, r1.wwww, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 133: mad r2.xyz, r0.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 134: dp3 r0.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 135: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 136: add r1.w, -cb1[15].w, cb1[15].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 137: add r0.w, -r0.w, r1.w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r1.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 138: div r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.w = asuint(arithmetic).w;
    // DXBC 139: add_sat r0.w, r0.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 140: ge r1.w, l(0x00000000), cb1[15].w
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 141: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 142: mad r0.w, r1.w, -r0.w, r0.w
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 143: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 144: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 145: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 146: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 147: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 148: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 149: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 150: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 151: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 152: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 153: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 154: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 155: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 5, parameter blob 3, DXBC SHA256 8bd90daeaefe7ba7710d8030673ed8b1248fdac1cf309342db1782ef6e638de6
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
    // DXBC 5: mul r0.zw, r0.zzzz, cb1[31].xxxy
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
    // DXBC 30: ge r3.xyzw, l(0x40d00000, 0x40b00000, 0x40900000, 0x40600000), cb1[30].zzzz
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
    // DXBC 49: ge r1.xyzw, l(0x40200000, 0x3fc00000, 0x3f000000, 0x3f000000), cb1[30].zzzw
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
    // DXBC 62: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 63: mad r1.x, r1.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 64: lt r0.y, l(0x00000000), r1.x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 65: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 66: movc r0.yz, r0.yyyy, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r0.yz = (LiveModelSelect(r0.yyyy, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 67: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 68: movc r0.yz, r0.wwww, l(0x00000000,0x00000000,0xbf800000,0x00000000), r0.yyzy
    r0.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0x00000000u), r0.yyzy)).yz;
    // DXBC 69: add r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 70: max r0.y, r0.y, l(0x00000000)
    arithmetic = max(asfloat(r0.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 71: add r1.xyz, cb1[23].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 72: sample_b r2.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 73: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 74: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 75: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 77: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r1.xyz, r3.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 80: sample_b r4.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 81: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 82: mov o0.w, r4.w
    o0.w = (r4.wwww).w;
    // DXBC 83: add r4.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 84: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 85: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 86: add r4.xyz, cb1[25].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 87: mad r3.xyw, r3.yyyy, r4.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 88: mul r1.xyz, r1.xyzx, r3.xywx
    arithmetic = asfloat(r1.xyzx) * asfloat(r3.xywx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 89: add r3.xyw, cb1[26].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 90: mad r2.xyw, r2.yyyy, r3.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 91: mul r1.xyz, r1.xyzx, r2.xywx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xywx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 92: add r2.xyw, cb1[27].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 93: mad r2.xyw, r3.zzzz, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 94: mul r1.xyz, r1.xyzx, r2.xywx
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.xywx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 95: add r2.xyw, cb1[28].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 96: mad r2.xyz, r2.zzzz, r2.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 97: mad r0.yzw, r1.xxyz, r2.xxyz, r0.yyyy
    arithmetic = mad(asfloat(r1.xxyz), asfloat(r2.xxyz), asfloat(r0.yyyy));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 98: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 99: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 100: lt r1.z, l(0x00000000), r1.x
    r1.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).z;
    // DXBC 101: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 102: movc r1.yz, r1.zzzz, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 103: lt r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 104: movc r1.xy, r1.xxxx, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 105: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 106: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 107: add r0.yzw, r0.yyzw, r1.xxxx
    arithmetic = asfloat(r0.yyzw) + asfloat(r1.xxxx);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 108: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 109: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 110: lt r1.z, l(0x00000000), r1.x
    r1.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).z;
    // DXBC 111: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 112: movc r1.yz, r1.zzzz, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 113: lt r1.x, r1.x, l(0x00000000)
    r1.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 114: movc r1.xy, r1.xxxx, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 115: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 116: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 117: add r0.yzw, r0.yyzw, r1.xxxx
    arithmetic = asfloat(r0.yyzw) + asfloat(r1.xxxx);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 118: mul r1.xyz, r0.yzwy, cb0[145].xyzx
    arithmetic = asfloat(r0.yzwy) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 119: mul r1.xyz, r1.xyzx, l(0x3f333333, 0x3f333333, 0x3f333333, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x3f333333u, 0x3f333333u, 0x3f333333u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 120: add r2.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 121: ge r1.w, l(0x3f000000), cb1[18].w
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 122: and r2.w, r1.w, l(0x3f800000)
    r2.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 123: movc r3.xyz, r1.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r1.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 124: mad r2.xyz, r2.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 125: mad r1.xyz, r1.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 126: mad r2.xyz, cb1[29].xyzx, cb1[30].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(r1.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 127: add r3.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 128: mad r4.xyz, -cb1[29].xyzx, cb1[30].xxxx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x)) ^ 0x80000000u)), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mad r3.xyz, -r3.xyzx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat((r3.xyzx ^ 0x80000000u)), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mul r4.xyz, cb1[29].xyzx, cb1[30].xxxx
    arithmetic = asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))) * asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r4.xyz, r1.xyzx, r4.xyzx, -r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r4.xyzx), asfloat((r3.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 132: ge r5.xyz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000), cb1[30].yyyy
    r5.xyz = ((uint4(asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode), asuint(_ScreenMappingBlendMode)))) * 0xffffffffu)).xyz;
    // DXBC 133: and r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r5.xyz = ((r5.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 134: mad r3.xyz, r5.xxxx, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r5.xxxx), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 135: add r2.xyz, r2.xyzx, -r3.xyzx
    arithmetic = asfloat(r2.xyzx) + asfloat((r3.xyzx ^ 0x80000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mad r2.xyz, r5.yyyy, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r5.yyyy), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 137: mad r3.xyz, cb1[29].xyzx, cb1[30].xxxx, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ScreenMappingColor.x), asuint(_ScreenMappingColor.y), asuint(_ScreenMappingColor.z), asuint(_ScreenMappingColor.x))), asfloat(uint4(asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower), asuint(_ScreenMappingColorPower))), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 138: mad r2.xyz, r5.zzzz, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r5.zzzz), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 139: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 140: mul r2.xyz, r2.xyzx, cb1[29].wwww
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w), asuint(_ScreenMappingColor.w)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 141: mad r1.xyz, r0.xxxx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 142: add r2.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 143: ge r0.x, l(0x3f000000), cb1[17].w
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 144: and r1.w, r0.x, l(0x3f800000)
    r1.w = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 145: movc r3.xyz, r0.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[17].xyzx
    r3.xyz = (LiveModelSelect(r0.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 146: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 147: mad r0.xyz, r0.yzwy, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.yzwy), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 148: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 149: itof r0.w, cb1[21].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r0.w = asuint(arithmetic).w;
    // DXBC 150: ge r0.w, r0.w, l(0x3f800000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 151: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 152: dp3 r1.w, cb1[22].xyzx, cb1[22].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 153: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 154: dp3 r2.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 155: rsq r2.x, r2.x
    arithmetic = rsqrt(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 156: mul r2.xyz, r2.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 157: mad r3.xyz, cb1[22].xyzx, r1.wwww, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 158: mad r2.xyz, r0.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 159: dp3 r0.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 160: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 161: add r1.w, -cb1[15].w, cb1[15].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 162: add r0.w, -r0.w, r1.w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r1.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 163: div r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.w = asuint(arithmetic).w;
    // DXBC 164: add_sat r0.w, r0.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 165: ge r1.w, l(0x00000000), cb1[15].w
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 166: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 167: mad r0.w, r1.w, -r0.w, r0.w
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 168: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 170: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 171: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 172: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 173: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 174: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 175: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 176: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 177: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 178: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 179: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 180: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 3
// Native vertex blob 7, parameter blob 6, DXBC SHA256 cf9c53d3bd94c0edd5ced6b9b5c745fa27fe67e88fbac4ebabd19cfe4bae110d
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 10, parameter blob 8, DXBC SHA256 59e18bfd3fab88aae758f41cc52b812d6b04351741a9c3970215184c19baede4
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

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 13, parameter blob 12, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 6
// Native fragment blob 14, parameter blob 12, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
