// Native source: Gallop/3D/Chara/DitherToonEye/T
// Asset path: assets/_gallop/resources/shader/3d/character/characterdithertooneyet.shader
// Native pathID: 8551422430522353888
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 0
float4 _CharaColor;
// Native byte offsets: 320
float _CylinderBlend;
// Native byte offsets: 248
float _DitherCutt;
// Native byte offsets: 380
float _EyePupliScale;
// Native byte offsets: 352
float3 _FaceCenterPos;
// Native byte offsets: 324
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
// Native byte offsets: 448
float4 _MaskColorB1;
// Native byte offsets: 464
float4 _MaskColorB2;
// Native byte offsets: 416
float4 _MaskColorG1;
// Native byte offsets: 432
float4 _MaskColorG2;
// Native byte offsets: 384
float4 _MaskColorR1;
// Native byte offsets: 400
float4 _MaskColorR2;
// Native byte offsets: 64
float _NormalizeNormal;
// Native byte offsets: 224
float4 _Offset;
// Native byte offsets: 368
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 60
float _Saturation;
// Native byte offsets: 56
float _Silhouette;
// Native byte offsets: 288
float4 _ToonBrightColor;
// Native byte offsets: 304
float4 _ToonDarkColor;
// Native byte offsets: 256
float _ToonFeather;
// Native byte offsets: 252
float _ToonStep;
// Native byte offsets: 364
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
Texture2D<float4> _DitherTex;
Texture2D<float4> _High0Tex;
Texture2D<float4> _High1Tex;
Texture2D<float4> _High2Tex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
SamplerState sampler_DitherTex;
SamplerState sampler_High0Tex;
SamplerState sampler_High1Tex;
SamplerState sampler_High2Tex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 438b17a803f80f3dd8d4228afb6f124947b40c5e097b01be55a558fb4a09e0c6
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
    uint4 r5 = 0u;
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
    // DXBC 8: mul r1.xyzw, r1.xyzw, cb2[23].wwww
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mov o0.xyzw, r1.xyzw
    o0.xyzw = (r1.xyzw).xyzw;
    // DXBC 10: add r2.xy, v2.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v2.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 11: add r2.zw, r2.xxxy, cb2[6].yyyx
    arithmetic = asfloat(r2.xxxy) + asfloat(uint4(asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].x)));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 12: add r2.xy, r2.xyxx, cb2[7].yxyy
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(_MainParam[1].y), asuint(_MainParam[1].x), asuint(_MainParam[1].y), asuint(_MainParam[1].y)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 13: sincos r3.x, r4.x, cb2[6].z
    sincos(asfloat(uint4(asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 14: mul r3.xy, r2.zwzz, r3.xxxx
    arithmetic = asfloat(r2.zwzz) * asfloat(r3.xxxx);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 15: mad r5.x, r2.w, r4.x, -r3.x
    arithmetic = mad(asfloat(r2.wwww), asfloat(r4.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r5.x = asuint(arithmetic).x;
    // DXBC 16: mad r5.y, r2.z, r4.x, r3.y
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xxxx), asfloat(r3.yyyy));
    r5.y = asuint(arithmetic).y;
    // DXBC 17: add r2.zw, r5.xxxy, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r5.xxxy) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 18: mad r2.zw, r2.zzzw, cb2[2].xxxy, cb2[2].zzzw
    arithmetic = mad(asfloat(r2.zzzw), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.y))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.w))));
    r2.zw = asuint(arithmetic).zw;
    // DXBC 19: sincos r3.x, r4.x, cb2[7].z
    sincos(asfloat(uint4(asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 20: mul r3.xy, r2.xyxx, r3.xxxx
    arithmetic = asfloat(r2.xyxx) * asfloat(r3.xxxx);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 21: mad r5.x, r2.y, r4.x, -r3.x
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r5.x = asuint(arithmetic).x;
    // DXBC 22: mad r5.y, r2.x, r4.x, r3.y
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r3.yyyy));
    r5.y = asuint(arithmetic).y;
    // DXBC 23: add r2.xy, r5.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r5.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 24: mad r2.xy, r2.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 25: ge r0.w, v2.y, l(0x3f000000)
    r0.w = ((uint4(asfloat(v2.yyyy) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 26: movc o1.xy, r0.wwww, r2.zwzz, r2.xyxx
    o1.xy = (LiveModelSelect(r0.wwww, r2.zwzz, r2.xyxx)).xy;
    // DXBC 27: sincos r2.x, r3.x, cb2[8].z
    sincos(asfloat(uint4(asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 28: add r2.yz, v3.yyxy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(v3.yyxy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 29: add r3.yz, r2.yyzy, cb2[8].yyxy
    arithmetic = asfloat(r2.yyzy) + asfloat(uint4(asuint(_HighParam1[0].y), asuint(_HighParam1[0].y), asuint(_HighParam1[0].x), asuint(_HighParam1[0].y)));
    r3.yz = asuint(arithmetic).yz;
    // DXBC 30: mul r2.xw, r2.xxxx, r3.yyyz
    arithmetic = asfloat(r2.xxxx) * asfloat(r3.yyyz);
    r2.xw = asuint(arithmetic).xw;
    // DXBC 31: mad r3.z, r3.z, r3.x, -r2.x
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 32: mad r3.w, r3.y, r3.x, r2.w
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r3.xxxx), asfloat(r2.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 33: add r2.xw, r3.zzzw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r3.zzzw) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 34: add r2.xw, r2.xxxw, cb2[14].xxxy
    arithmetic = asfloat(r2.xxxw) + asfloat(uint4(asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.y)));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 35: mad r2.xw, r2.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r2.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 36: add r3.xy, r2.yzyy, cb2[11].yxyy
    arithmetic = asfloat(r2.yzyy) + asfloat(uint4(asuint(_HighParam2[0].y), asuint(_HighParam2[0].x), asuint(_HighParam2[0].y), asuint(_HighParam2[0].y)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 37: sincos r4.x, r5.x, cb2[11].z
    sincos(asfloat(uint4(asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z))), sineValue, cosineValue);
    r4.x = asuint(sineValue).x;
    r5.x = asuint(cosineValue).x;
    // DXBC 38: mul r3.zw, r3.xxxy, r4.xxxx
    arithmetic = asfloat(r3.xxxy) * asfloat(r4.xxxx);
    r3.zw = asuint(arithmetic).zw;
    // DXBC 39: mad r4.z, r3.y, r5.x, -r3.z
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r5.xxxx), asfloat((r3.zzzz ^ 0x80000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 40: mad r4.w, r3.x, r5.x, r3.w
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r5.xxxx), asfloat(r3.wwww));
    r4.w = asuint(arithmetic).w;
    // DXBC 41: add r3.xy, r4.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 42: add r3.xy, r3.xyxx, cb2[14].zwzz
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(asuint(_Offset.z), asuint(_Offset.w), asuint(_Offset.z), asuint(_Offset.z)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 43: mad r3.xy, r3.xyxx, cb2[5].xyxx, cb2[5].zwzz
    arithmetic = mad(asfloat(r3.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 44: movc o1.zw, r0.wwww, r2.xxxw, r3.xxxy
    o1.zw = (LiveModelSelect(r0.wwww, r2.xxxw, r3.xxxy)).zw;
    // DXBC 45: add r2.xw, r2.yyyz, cb2[9].yyyx
    arithmetic = asfloat(r2.yyyz) + asfloat(uint4(asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].x)));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 46: add r2.yz, r2.yyzy, cb2[12].yyxy
    arithmetic = asfloat(r2.yyzy) + asfloat(uint4(asuint(_HighParam2[1].y), asuint(_HighParam2[1].y), asuint(_HighParam2[1].x), asuint(_HighParam2[1].y)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 47: sincos r3.x, r4.x, cb2[9].z
    sincos(asfloat(uint4(asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 48: mul r3.xy, r2.xwxx, r3.xxxx
    arithmetic = asfloat(r2.xwxx) * asfloat(r3.xxxx);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 49: mad r5.x, r2.w, r4.x, -r3.x
    arithmetic = mad(asfloat(r2.wwww), asfloat(r4.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r5.x = asuint(arithmetic).x;
    // DXBC 50: mad r5.y, r2.x, r4.x, r3.y
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r3.yyyy));
    r5.y = asuint(arithmetic).y;
    // DXBC 51: add r2.xw, r5.xxxy, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r5.xxxy) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 52: mad r2.xw, r2.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r2.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r2.xw = asuint(arithmetic).xw;
    // DXBC 53: sincos r3.x, r4.x, cb2[12].z
    sincos(asfloat(uint4(asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 54: mul r3.xy, r2.yzyy, r3.xxxx
    arithmetic = asfloat(r2.yzyy) * asfloat(r3.xxxx);
    r3.xy = asuint(arithmetic).xy;
    // DXBC 55: mad r5.x, r2.z, r4.x, -r3.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xxxx), asfloat((r3.xxxx ^ 0x80000000u)));
    r5.x = asuint(arithmetic).x;
    // DXBC 56: mad r5.y, r2.y, r4.x, r3.y
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat(r3.yyyy));
    r5.y = asuint(arithmetic).y;
    // DXBC 57: add r2.yz, r5.xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r5.xxyx) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 58: mad r2.yz, r2.yyzy, cb2[5].xxyx, cb2[5].zzwz
    arithmetic = mad(asfloat(r2.yyzy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z))));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 59: movc o2.xy, r0.wwww, r2.xwxx, r2.yzyy
    o2.xy = (LiveModelSelect(r0.wwww, r2.xwxx, r2.yzyy)).xy;
    // DXBC 60: add r2.xy, v4.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v4.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 61: add r2.xy, r2.xyxx, cb2[10].yxyy
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(_HighParam1[2].y), asuint(_HighParam1[2].x), asuint(_HighParam1[2].y), asuint(_HighParam1[2].y)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 62: sincos r3.x, r4.x, cb2[10].z
    sincos(asfloat(uint4(asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 63: mul r2.zw, r2.xxxy, r3.xxxx
    arithmetic = asfloat(r2.xxxy) * asfloat(r3.xxxx);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 64: mad r3.z, r2.y, r4.x, -r2.z
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat((r2.zzzz ^ 0x80000000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 65: mad r3.w, r2.x, r4.x, r2.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r2.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 66: add r2.xy, r3.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 67: mad o2.zw, r2.xxxy, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r2.xxxy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 68: mul r1.z, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r1.z = asuint(arithmetic).z;
    // DXBC 69: mad r1.z, cb0[64].z, r0.x, r1.z
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 70: mad r1.z, cb0[66].z, r0.z, r1.z
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 71: add r1.z, r1.z, cb0[67].z
    arithmetic = asfloat(r1.zzzz) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r1.z = asuint(arithmetic).z;
    // DXBC 72: add r1.z, -r1.z, -cb0[140].w
    arithmetic = asfloat((r1.zzzz ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 73: div_sat o3.x, r1.z, cb0[141].w
    arithmetic = saturate(asfloat(r1.zzzz) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o3.x = asuint(arithmetic).x;
    // DXBC 74: movc o3.z, r0.w, cb2[8].w, cb2[11].w
    o3.z = (LiveModelSelect(r0.wwww, uint4(asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w)), uint4(asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w)))).z;
    // DXBC 75: movc o3.w, r0.w, cb2[9].w, cb2[12].w
    o3.w = (LiveModelSelect(r0.wwww, uint4(asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w)), uint4(asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w)))).w;
    // DXBC 76: div o3.y, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 77: mul r0.w, r1.y, cb0[21].x
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x), asuint(_ProjectionParams.x)));
    r0.w = asuint(arithmetic).w;
    // DXBC 78: mul r2.w, r0.w, l(0x3f000000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 79: mul r2.xz, r1.xxwx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r1.xxwx) * asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 80: mov o4.w, r1.w
    o4.w = (r1.wwww).w;
    // DXBC 81: add r1.xy, r2.zzzz, r2.xwxx
    arithmetic = asfloat(r2.zzzz) + asfloat(r2.xwxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 82: mul r1.xy, r1.xyxx, cb0[22].xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 83: mul o4.xy, r1.xyxx, l(0x3e800000, 0x3e800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3e800000u, 0x3e800000u, 0x00000000u, 0x00000000u));
    o4.xy = asuint(arithmetic).xy;
    // DXBC 84: mov o4.z, l(0x00000000)
    o4.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
    // DXBC 85: add r1.xyz, r0.xyzx, -cb2[22].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 86: dp3 r0.w, cb2[20].yzwy, r1.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 87: mad r1.xyz, r0.wwww, cb2[20].yzwy, cb2[22].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 88: add r1.xyz, r0.xyzx, -r1.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((r1.xyzx ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mov o6.xyz, r0.xyzx
    o6.xyz = (r0.xyzx).xyz;
    // DXBC 90: dp3 r0.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 91: rsq r0.x, r0.x
    arithmetic = rsqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 92: dp3 r0.y, v1.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 93: sqrt r0.y, r0.y
    arithmetic = sqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 94: ge r0.z, l(0x3727c5ac), r0.y
    r0.z = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.yyyy)) * 0xffffffffu)).z;
    // DXBC 95: and r0.z, r0.z, l(0x3f800000)
    r0.z = ((r0.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 96: add r0.w, -r0.y, l(0x3f800000)
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 97: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 98: div r0.yzw, v1.xxyz, r0.yyyy
    arithmetic = asfloat(v1.xxyz) / asfloat(r0.yyyy);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 99: add r2.xyz, -r0.yzwy, v1.xyzx
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(v1.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 100: ge r1.w, l(0x3f000000), cb2[4].x
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 101: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 102: mad r0.yzw, r1.wwww, r2.xxyz, r0.yyzw
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xxyz), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 103: mul r2.xyz, r0.zzzz, cb1[1].xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mad r2.xyz, cb1[0].xyzx, r0.yyyy, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyyy), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mad r0.yzw, cb1[2].xxyz, r0.wwww, r2.xxyz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r0.wwww), asfloat(r2.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 106: mad r1.xyz, r1.xyzx, r0.xxxx, -r0.yzwy
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r0.xxxx), asfloat((r0.yzwy ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 107: mad r0.xyz, cb2[20].xxxx, r1.xyzx, r0.yzwy
    arithmetic = mad(asfloat(uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend))), asfloat(r1.xyzx), asfloat(r0.yzwy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 108: mov o5.xyz, r0.xyzx
    o5.xyz = (r0.xyzx).xyz;
    // DXBC 109: mul r1.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 110: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 111: mad o7.xyz, cb0[66].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    o7.xyz = asuint(arithmetic).xyz;
    // DXBC 112: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    result.texcoord4.xy = asfloat(o3).xy;
    result.texcoord6.xy = asfloat(o3).zw;
    result.texcoord5.xyzw = asfloat(o4).xyzw;
    result.texcoord7.xyz = asfloat(o5).xyz;
    result.texcoord8.xyz = asfloat(o6).xyz;
    result.texcoord9.xyz = asfloat(o7).xyz;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 4, parameter blob 2, DXBC SHA256 724a598557294b899f0d2b448efa4a197c838b77a96a71e2f5a60758d5cc4cc1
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
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    v3.zw = asuint(input.texcoord6.xy);
    v5.xyz = asuint(input.texcoord7.xyz);
    v6.xyz = asuint(input.texcoord8.xyz);
    v7.xyz = asuint(input.texcoord9.xyz);
    // DXBC 0: div r0.xy, v4.xyxx, v4.wwww
    arithmetic = asfloat(v4.xyxx) / asfloat(v4.wwww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _DitherTex.SampleBias(sampler_DitherTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: ge r0.x, cb1[15].z, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 3: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 4: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.x, r1.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 7: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 8: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 9: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 10: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 11: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 12: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 13: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 14: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 17: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 18: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 19: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 20: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 21: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 22: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 23: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 24: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 27: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 28: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 29: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 30: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 31: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 32: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 33: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 34: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 35: dp3 r1.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 36: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 37: mul r1.xyz, r1.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 38: dp3 r1.w, cb1[23].xyzx, cb1[23].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 39: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 40: itof r2.x, cb1[22].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.x = asuint(arithmetic).x;
    // DXBC 41: ge r2.x, r2.x, l(0x3f800000)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
    // DXBC 42: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 43: mad r2.yzw, cb1[23].xxyz, r1.wwww, -r1.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z))), asfloat(r1.wwww), asfloat((r1.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 44: mad r1.xyz, r2.xxxx, r2.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzwy), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 45: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 46: mad r1.x, r1.x, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 47: add r1.y, cb1[15].w, -cb1[16].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 48: add r1.x, -r1.x, r1.y
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 49: div r1.x, r1.x, cb1[16].x
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.x = asuint(arithmetic).x;
    // DXBC 50: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 51: ge r1.y, l(0x00000000), cb1[16].x
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).y;
    // DXBC 52: and r1.y, r1.y, l(0x3f800000)
    r1.y = ((r1.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 53: mad r1.x, r1.y, -r1.x, r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 54: mul r1.yzw, r0.xxyz, cb0[145].xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 55: mul r1.yzw, r1.yyzw, l(0x00000000, 0x3f333333, 0x3f333333, 0x3f333333)
    arithmetic = asfloat(r1.yyzw) * asfloat(uint4(0x00000000u, 0x3f333333u, 0x3f333333u, 0x3f333333u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 56: ge r2.x, l(0x3f000000), cb1[18].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 57: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 58: add r3.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 59: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 60: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 61: mad r0.xyz, r0.xyzx, r2.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.yzwy), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 62: ge r2.x, l(0x3f000000), cb1[19].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 63: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 64: add r3.xyz, cb1[19].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 65: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 66: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[19].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 67: mad r1.yzw, r1.yyzw, r2.yyzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyzw), asfloat(r2.yyzw), asfloat(r3.xxyz));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 68: add r1.yzw, -r0.xxyz, r1.yyzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r1.yyzw);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 69: mad r0.xyz, r1.xxxx, r1.yzwy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 71: add r2.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 72: mad_sat r1.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r1.w = asuint(arithmetic).w;
    // DXBC 73: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r0.xyz, r1.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: dp3 r1.x, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 78: add r1.y, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 79: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad o0.xyz, r1.xxxx, r1.yyyy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 81: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 82: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 5, parameter blob 3, DXBC SHA256 7f5e0ef00559199feec3a7f13920055dc30fbdaec54fa0d9fb773af107e0bcee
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
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    v3.zw = asuint(input.texcoord6.xy);
    v5.xyz = asuint(input.texcoord7.xyz);
    v6.xyz = asuint(input.texcoord8.xyz);
    v7.xyz = asuint(input.texcoord9.xyz);
    // DXBC 0: div r0.xy, v4.xyxx, v4.wwww
    arithmetic = asfloat(v4.xyxx) / asfloat(v4.wwww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample_b r0.xyzw, r0.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _DitherTex.SampleBias(sampler_DitherTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: ge r0.x, cb1[15].z, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt), asuint(_DitherCutt))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 3: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 4: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample_b r1.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: min r2.xyz, r1.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r1.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r2.xyz, -r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 8: max r1.xyz, r1.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r1.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add r1.xyz, r1.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mul r1.xyz, r1.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: add r3.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r3.xyz, r2.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r3.xyz, cb1[25].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r3.xyz, r1.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 18: add r3.xyz, cb1[26].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r2.xyw, r2.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 20: mul r0.xyz, r0.xyzx, r2.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r2.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add r2.xyw, cb1[27].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 22: mad r1.xyw, r1.yyyy, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 23: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r1.xyw, cb1[28].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 25: mad r1.xyw, r2.zzzz, r1.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 26: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: add r1.xyw, cb1[29].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 28: mad r1.xyz, r1.zzzz, r1.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 29: sample_b r2.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r2.x, r2.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r2.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 31: lt r1.w, r2.x, l(0x00000000)
    r1.w = ((uint4(asfloat(r2.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 32: lt r2.z, l(0x00000000), r2.x
    r2.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r2.xxxx)) * 0xffffffffu)).z;
    // DXBC 33: mov r2.y, -r2.x
    r2.y = ((r2.xxxx ^ 0x80000000u)).y;
    // DXBC 34: movc r2.xy, r2.zzzz, l(0x3f800000,0x00000000,0x00000000,0x00000000), r2.xyxx
    r2.xy = (LiveModelSelect(r2.zzzz, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r2.xyxx)).xy;
    // DXBC 35: movc r2.xy, r1.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r2.xyxx
    r2.xy = (LiveModelSelect(r1.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r2.xyxx)).xy;
    // DXBC 36: add r1.w, r2.y, r2.x
    arithmetic = asfloat(r2.yyyy) + asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 37: max r1.w, r1.w, l(0x00000000)
    arithmetic = max(asfloat(r1.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 38: mad r0.xyz, r0.xyzx, r1.xyzx, r1.wwww
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r1.wwww));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 40: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 41: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 42: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 43: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 44: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 45: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 46: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 47: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 48: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 49: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 50: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 51: lt r1.z, r1.x, l(0x00000000)
    r1.z = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 52: lt r1.w, l(0x00000000), r1.x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 53: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 54: movc r1.xy, r1.wwww, l(0x3f800000,0x00000000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 55: movc r1.xy, r1.zzzz, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.xyxx
    r1.xy = (LiveModelSelect(r1.zzzz, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.xyxx)).xy;
    // DXBC 56: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 57: max r1.x, r1.x, l(0x00000000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 58: add r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) + asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 59: dp3 r1.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 60: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 61: mul r1.xyz, r1.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 62: dp3 r1.w, cb1[23].xyzx, cb1[23].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 63: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 64: itof r2.x, cb1[22].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.x = asuint(arithmetic).x;
    // DXBC 65: ge r2.x, r2.x, l(0x3f800000)
    r2.x = ((uint4(asfloat(r2.xxxx) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
    // DXBC 66: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 67: mad r2.yzw, cb1[23].xxyz, r1.wwww, -r1.xxyz
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z))), asfloat(r1.wwww), asfloat((r1.xxyz ^ 0x80000000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 68: mad r1.xyz, r2.xxxx, r2.yzwy, r1.xyzx
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yzwy), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 69: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 70: mad r1.x, r1.x, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 71: add r1.y, cb1[15].w, -cb1[16].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 72: add r1.x, -r1.x, r1.y
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.x = asuint(arithmetic).x;
    // DXBC 73: div r1.x, r1.x, cb1[16].x
    arithmetic = asfloat(r1.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r1.x = asuint(arithmetic).x;
    // DXBC 74: add_sat r1.x, r1.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 75: ge r1.y, l(0x00000000), cb1[16].x
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).y;
    // DXBC 76: and r1.y, r1.y, l(0x3f800000)
    r1.y = ((r1.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 77: mad r1.x, r1.y, -r1.x, r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat((r1.xxxx ^ 0x80000000u)), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 78: mul r1.yzw, r0.xxyz, cb0[145].xxyz
    arithmetic = asfloat(r0.xxyz) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 79: mul r1.yzw, r1.yyzw, l(0x00000000, 0x3f333333, 0x3f333333, 0x3f333333)
    arithmetic = asfloat(r1.yyzw) * asfloat(uint4(0x00000000u, 0x3f333333u, 0x3f333333u, 0x3f333333u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 80: ge r2.x, l(0x3f000000), cb1[18].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).x;
    // DXBC 81: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 82: add r3.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 83: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 84: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 85: mad r0.xyz, r0.xyzx, r2.yzwy, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.yzwy), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 86: ge r2.x, l(0x3f000000), cb1[19].w
    r2.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 87: and r2.y, r2.x, l(0x3f800000)
    r2.y = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 88: add r3.xyz, cb1[19].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mad r2.yzw, r2.yyyy, r3.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.yzw = asuint(arithmetic).yzw;
    // DXBC 90: movc r3.xyz, r2.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[19].xyzx
    r3.xyz = (LiveModelSelect(r2.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 91: mad r1.yzw, r1.yyzw, r2.yyzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyzw), asfloat(r2.yyzw), asfloat(r3.xxyz));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 92: add r1.yzw, -r0.xxyz, r1.yyzw
    arithmetic = asfloat((r0.xxyz ^ 0x80000000u)) + asfloat(r1.yyzw);
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 93: mad r0.xyz, r1.xxxx, r1.yzwy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yzwy), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 95: add r2.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 96: mad_sat r1.w, r2.x, r2.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r1.w = asuint(arithmetic).w;
    // DXBC 97: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mad r0.xyz, r1.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 99: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 101: dp3 r1.x, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 102: add r1.y, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 103: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mad o0.xyz, r1.xxxx, r1.yyyy, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 106: ret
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
