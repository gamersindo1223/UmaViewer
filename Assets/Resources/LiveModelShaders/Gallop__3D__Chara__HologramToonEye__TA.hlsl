// Native source: Gallop/3D/Chara/HologramToonEye/TA
// Asset path: assets/_gallop/resources/shader/3d/character/characterhologramtooneyeta.shader
// Native pathID: -4042338787712224937
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 468, 564
float _AppTime;
// Native byte offsets: 0
float4 _CharaColor;
// Native byte offsets: 368, 464
float _ColorFlickerSpeed;
// Native byte offsets: 304
float _CylinderBlend;
// Native byte offsets: 372, 468
float3 _Direction;
// Native byte offsets: 364
float _EyePupliScale;
// Native byte offsets: 336
float3 _FaceCenterPos;
// Native byte offsets: 308
float3 _FaceUp;
// Native byte offsets: 416
float _GlitchIntensity;
// Native byte offsets: 412
float _GlitchSpeed;
// Native byte offsets: 408, 504
float _GlowSpeed;
// Native byte offsets: 404, 500
float _GlowTiling;
// Native byte offsets: 400, 496
float _Grain;
// Native byte offsets: 80
float4 _High0Tex_ST;
// Native byte offsets: 128
float4 _HighParam1[3];
// Native byte offsets: 176
float4 _HighParam2[2];
// Native byte offsets: 428, 524
float _HologramAlpha;
// Native byte offsets: 432, 528
float4 _HologramBaseColor;
// Native byte offsets: 424, 520
float _HologramEmission;
// Native byte offsets: 464, 560
float _HologramGlowIntensity;
// Native byte offsets: 448, 544
float4 _HologramRimColor;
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
// Native byte offsets: 396, 492
float _RimHoloIntensity;
// Native byte offsets: 392, 488
float _RimHoloPower;
// Native byte offsets: 60
float _Saturation;
// Native byte offsets: 388, 484
float _ScanSpeed;
// Native byte offsets: 384, 480
float _ScanTiling;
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
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
SamplerState sampler_High0Tex;
SamplerState sampler_High1Tex;
SamplerState sampler_High2Tex;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 cf4f734914e29179496605c2b6a88502c407eb17b42b90b20e01b1f1ffdfbae7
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
    // DXBC 10: mul r0.x, r0.x, cb2[26].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mov r1.y, cb2[29].y
    r1.y = (uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))).y;
    // DXBC 12: mov r2.x, l(0x3d4ccccd)
    r2.x = (uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu)).x;
    // DXBC 13: mov r2.y, cb2[25].w
    r2.y = (uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))).y;
    // DXBC 14: mul r1.x, cb2[25].w, cb2[29].y
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r1.x = asuint(arithmetic).x;
    // DXBC 15: mad r0.yz, r1.xxyx, r2.xxyx, l(0x00000000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxyx), asfloat(r2.xxyx), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 16: mul r0.w, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: dp2 r0.y, r0.yzyy, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yzyy)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 18: sincos r0.yw, null, r0.yyyw
    sincos(asfloat(r0.yyyw), sineValue, cosineValue);
    r0.yw = asuint(sineValue).yw;
    // DXBC 19: mul r0.y, r0.y, l(0x4925bf99)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.y = asuint(arithmetic).y;
    // DXBC 20: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 21: mul r1.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r1.xyz, cb1[0].xyzx, v0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mad r1.xyz, cb1[2].xyzx, v0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 24: add r1.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: add r2.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mul r2.xyzw, r2.xyzw, cb2[22].wwww
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale), asuint(_EyePupliScale)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r0.z, cb2[29].y, l(0x40000000), r2.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(r2.yyyy));
    r0.z = asuint(arithmetic).z;
    // DXBC 31: sincos r0.z, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.z = asuint(sineValue).z;
    // DXBC 32: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 33: ge r0.z, r0.z, l(0x3f000000)
    r0.z = ((uint4(asfloat(r0.zzzz) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 34: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: ge r0.w, r0.w, l(0x3f7d70a4)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).w;
    // DXBC 36: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 37: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 38: mad o0.x, r0.x, r0.y, r2.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r2.xxxx));
    o0.x = asuint(arithmetic).x;
    // DXBC 39: mov o0.yzw, r2.yyzw
    o0.yzw = (r2.yyzw).yzw;
    // DXBC 40: add r0.xy, v2.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v2.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 41: add r0.zw, r0.xxxy, cb2[6].yyyx
    arithmetic = asfloat(r0.xxxy) + asfloat(uint4(asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].x)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 42: add r0.xy, r0.xyxx, cb2[7].yxyy
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_MainParam[1].y), asuint(_MainParam[1].x), asuint(_MainParam[1].y), asuint(_MainParam[1].y)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 43: sincos r2.x, r3.x, cb2[6].z
    sincos(asfloat(uint4(asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 44: mul r2.xy, r0.zwzz, r2.xxxx
    arithmetic = asfloat(r0.zwzz) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 45: mad r4.x, r0.w, r3.x, -r2.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 46: mad r4.y, r0.z, r3.x, r2.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 47: add r0.zw, r4.xxxy, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r4.xxxy) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 48: mad r0.zw, r0.zzzw, cb2[2].xxxy, cb2[2].zzzw
    arithmetic = mad(asfloat(r0.zzzw), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.y))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.w))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 49: sincos r2.x, r3.x, cb2[7].z
    sincos(asfloat(uint4(asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 50: mul r2.xy, r0.xyxx, r2.xxxx
    arithmetic = asfloat(r0.xyxx) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 51: mad r4.x, r0.y, r3.x, -r2.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 52: mad r4.y, r0.x, r3.x, r2.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 53: add r0.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 54: mad r0.xy, r0.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 55: ge r1.w, v2.y, l(0x3f000000)
    r1.w = ((uint4(asfloat(v2.yyyy) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 56: movc o1.xy, r1.wwww, r0.zwzz, r0.xyxx
    o1.xy = (LiveModelSelect(r1.wwww, r0.zwzz, r0.xyxx)).xy;
    // DXBC 57: sincos r0.x, r2.x, cb2[8].z
    sincos(asfloat(uint4(asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z))), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 58: add r0.yz, v3.yyxy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(v3.yyxy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 59: add r2.yz, r0.yyzy, cb2[8].yyxy
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_HighParam1[0].y), asuint(_HighParam1[0].y), asuint(_HighParam1[0].x), asuint(_HighParam1[0].y)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 60: mul r0.xw, r0.xxxx, r2.yyyz
    arithmetic = asfloat(r0.xxxx) * asfloat(r2.yyyz);
    r0.xw = asuint(arithmetic).xw;
    // DXBC 61: mad r2.z, r2.z, r2.x, -r0.x
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r2.xxxx), asfloat((r0.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 62: mad r2.w, r2.y, r2.x, r0.w
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r2.xxxx), asfloat(r0.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 63: add r0.xw, r2.zzzw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 64: add r0.xw, r0.xxxw, cb2[14].xxxy
    arithmetic = asfloat(r0.xxxw) + asfloat(uint4(asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.y)));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 65: mad r0.xw, r0.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 66: add r2.xy, r0.yzyy, cb2[11].yxyy
    arithmetic = asfloat(r0.yzyy) + asfloat(uint4(asuint(_HighParam2[0].y), asuint(_HighParam2[0].x), asuint(_HighParam2[0].y), asuint(_HighParam2[0].y)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 67: sincos r3.x, r4.x, cb2[11].z
    sincos(asfloat(uint4(asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z))), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 68: mul r2.zw, r2.xxxy, r3.xxxx
    arithmetic = asfloat(r2.xxxy) * asfloat(r3.xxxx);
    r2.zw = asuint(arithmetic).zw;
    // DXBC 69: mad r3.z, r2.y, r4.x, -r2.z
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xxxx), asfloat((r2.zzzz ^ 0x80000000u)));
    r3.z = asuint(arithmetic).z;
    // DXBC 70: mad r3.w, r2.x, r4.x, r2.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xxxx), asfloat(r2.wwww));
    r3.w = asuint(arithmetic).w;
    // DXBC 71: add r2.xy, r3.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 72: add r2.xy, r2.xyxx, cb2[14].zwzz
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(_Offset.z), asuint(_Offset.w), asuint(_Offset.z), asuint(_Offset.z)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 73: mad r2.xy, r2.xyxx, cb2[5].xyxx, cb2[5].zwzz
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 74: movc o1.zw, r1.wwww, r0.xxxw, r2.xxxy
    o1.zw = (LiveModelSelect(r1.wwww, r0.xxxw, r2.xxxy)).zw;
    // DXBC 75: add r0.xw, r0.yyyz, cb2[9].yyyx
    arithmetic = asfloat(r0.yyyz) + asfloat(uint4(asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].x)));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 76: add r0.yz, r0.yyzy, cb2[12].yyxy
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_HighParam2[1].y), asuint(_HighParam2[1].y), asuint(_HighParam2[1].x), asuint(_HighParam2[1].y)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 77: sincos r2.x, r3.x, cb2[9].z
    sincos(asfloat(uint4(asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 78: mul r2.xy, r0.xwxx, r2.xxxx
    arithmetic = asfloat(r0.xwxx) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 79: mad r4.x, r0.w, r3.x, -r2.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 80: mad r4.y, r0.x, r3.x, r2.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 81: add r0.xw, r4.xxxy, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r4.xxxy) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 82: mad r0.xw, r0.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 83: sincos r2.x, r3.x, cb2[12].z
    sincos(asfloat(uint4(asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 84: mul r2.xy, r0.yzyy, r2.xxxx
    arithmetic = asfloat(r0.yzyy) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 85: mad r4.x, r0.z, r3.x, -r2.x
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 86: mad r4.y, r0.y, r3.x, r2.y
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r4.y = asuint(arithmetic).y;
    // DXBC 87: add r0.yz, r4.xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r4.xxyx) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 88: mad r0.yz, r0.yyzy, cb2[5].xxyx, cb2[5].zzwz
    arithmetic = mad(asfloat(r0.yyzy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z))));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 89: movc o2.xy, r1.wwww, r0.xwxx, r0.yzyy
    o2.xy = (LiveModelSelect(r1.wwww, r0.xwxx, r0.yzyy)).xy;
    // DXBC 90: add r0.xy, v4.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v4.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 91: add r0.xy, r0.xyxx, cb2[10].yxyy
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_HighParam1[2].y), asuint(_HighParam1[2].x), asuint(_HighParam1[2].y), asuint(_HighParam1[2].y)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 92: sincos r2.x, r3.x, cb2[10].z
    sincos(asfloat(uint4(asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 93: mul r0.zw, r0.xxxy, r2.xxxx
    arithmetic = asfloat(r0.xxxy) * asfloat(r2.xxxx);
    r0.zw = asuint(arithmetic).zw;
    // DXBC 94: mad r2.z, r0.y, r3.x, -r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat((r0.zzzz ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 95: mad r2.w, r0.x, r3.x, r0.w
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xxxx), asfloat(r0.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 96: add r0.xy, r2.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 97: mad o2.zw, r0.xxxy, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 98: mul r0.x, r1.y, cb0[65].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 99: mad r0.x, cb0[64].z, r1.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r1.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 100: mad r0.x, cb0[66].z, r1.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r1.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 101: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 102: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 103: div_sat o3.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    o3.x = asuint(arithmetic).x;
    // DXBC 104: movc o3.z, r1.w, cb2[8].w, cb2[11].w
    o3.z = (LiveModelSelect(r1.wwww, uint4(asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w)), uint4(asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w)))).z;
    // DXBC 105: movc o3.w, r1.w, cb2[9].w, cb2[12].w
    o3.w = (LiveModelSelect(r1.wwww, uint4(asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w)), uint4(asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w)))).w;
    // DXBC 106: div o3.y, r1.y, cb0[142].y
    arithmetic = asfloat(r1.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 107: add r0.xyz, r1.xyzx, -cb2[21].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 108: dp3 r0.x, cb2[19].yzwy, r0.xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x)))).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 109: mad r0.xyz, r0.xxxx, cb2[19].yzwy, cb2[21].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_FaceUp.x), asuint(_FaceUp.y), asuint(_FaceUp.z), asuint(_FaceUp.x))), asfloat(uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 110: add r0.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 111: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 112: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 113: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 114: dp3 r1.x, v1.xyzx, v1.xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(v1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 115: sqrt r1.x, r1.x
    arithmetic = sqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 116: ge r1.y, l(0x3727c5ac), r1.x
    r1.y = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 117: and r1.y, r1.y, l(0x3f800000)
    r1.y = ((r1.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 118: add r1.z, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 119: mad r1.x, r1.y, r1.z, r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.zzzz), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 120: div r1.xyz, v1.xyzx, r1.xxxx
    arithmetic = asfloat(v1.xyzx) / asfloat(r1.xxxx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 121: add r2.xyz, -r1.xyzx, v1.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(v1.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 122: ge r1.w, l(0x3f000000), cb2[4].x
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 123: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 124: mad r1.xyz, r1.wwww, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 125: mul r2.xyz, r1.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 126: mad r1.xyw, cb1[0].xyxz, r1.xxxx, r2.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r1.xxxx), asfloat(r2.xyxz));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 127: mad r1.xyz, cb1[2].xyzx, r1.zzzz, r1.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.zzzz), asfloat(r1.xywx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 128: mad r0.xyz, r0.xyzx, r0.wwww, -r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r0.wwww), asfloat((r1.xyzx ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mad r0.xyz, cb2[19].xxxx, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend), asuint(_CylinderBlend))), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 130: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 131: mul r1.xyz, r0.yyyy, cb0[65].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 132: mad r0.xyw, cb0[64].xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 133: mad o6.xyz, cb0[66].xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(r0.zzzz), asfloat(r0.xywx));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 134: ret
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
// Native fragment blob 4, parameter blob 2, DXBC SHA256 14e10fe0c614421f78a414b682b9e8f14538e4ea77a1a994ce420d7895e08a30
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
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.x, r0.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: lt r0.z, l(0x00000000), r0.x
    r0.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r0.xxxx)) * 0xffffffffu)).z;
    // DXBC 3: mov r0.y, -r0.x
    r0.y = ((r0.xxxx ^ 0x80000000u)).y;
    // DXBC 4: movc r0.yz, r0.zzzz, l(0x00000000,0x3f800000,0x00000000,0x00000000), r0.xxyx
    r0.yz = (LiveModelSelect(r0.zzzz, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r0.xxyx)).yz;
    // DXBC 5: lt r0.x, r0.x, l(0x00000000)
    r0.x = ((uint4(asfloat(r0.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 6: movc r0.xy, r0.xxxx, l(0x00000000,0xbf800000,0x00000000,0x00000000), r0.yzyy
    r0.xy = (LiveModelSelect(r0.xxxx, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r0.yzyy)).xy;
    // DXBC 7: add r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 8: max r0.x, r0.x, l(0x00000000)
    arithmetic = max(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: add r0.xyz, r0.xxxx, r1.xyzx
    arithmetic = asfloat(r0.xxxx) + asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 13: lt r0.w, l(0x00000000), r1.x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 14: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 15: movc r1.yz, r0.wwww, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 16: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 17: movc r1.xy, r0.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 18: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 19: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 20: add r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 23: lt r0.w, l(0x00000000), r1.x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 24: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 25: movc r1.yz, r0.wwww, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 26: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 27: movc r1.xy, r0.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 28: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 29: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: add r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 31: mul r1.xyz, r0.xyzx, cb0[145].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul r1.xyz, r1.xyzx, l(0x3f333333, 0x3f333333, 0x3f333333, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x3f333333u, 0x3f333333u, 0x3f333333u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r2.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 34: ge r0.w, l(0x3f000000), cb1[18].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 35: and r1.w, r0.w, l(0x3f800000)
    r1.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 36: movc r3.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 37: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mad r1.xyz, r1.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 39: add r2.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 40: ge r0.w, l(0x3f000000), cb1[17].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 41: and r1.w, r0.w, l(0x3f800000)
    r1.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 42: movc r3.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[17].xyzx
    r3.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 43: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mad r0.xyz, r0.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 45: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 46: itof r0.w, cb1[21].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r0.w = asuint(arithmetic).w;
    // DXBC 47: ge r0.w, r0.w, l(0x3f800000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 48: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 49: dp3 r1.w, cb1[22].xyzx, cb1[22].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 50: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 51: dp3 r2.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 52: rsq r2.x, r2.x
    arithmetic = rsqrt(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 53: mul r2.xyz, r2.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad r3.xyz, cb1[22].xyzx, r1.wwww, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 55: mad r2.xyz, r0.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 56: dp3 r0.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 57: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 58: add r1.w, -cb1[15].w, cb1[15].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 59: add r0.w, -r0.w, r1.w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r1.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 60: div r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.w = asuint(arithmetic).w;
    // DXBC 61: add_sat r0.w, r0.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 62: ge r1.w, l(0x00000000), cb1[15].w
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 63: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 64: mad r0.w, r1.w, -r0.w, r0.w
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 65: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 67: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 68: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 69: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 70: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 71: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 74: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 76: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 78: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 79: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 80: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 81: dp3_sat r0.w, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 82: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 83: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 84: mul r0.w, r0.w, cb1[24].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 85: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 86: mul r0.w, r0.w, cb1[24].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 87: mul r1.xyz, r0.wwww, cb1[28].xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 88: mad r1.xyz, cb1[27].xyzx, cb1[26].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 90: dp3 r1.x, cb1[23].yzwy, cb1[23].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 91: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 92: mul r1.xyz, r1.xxxx, cb1[23].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 93: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 94: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 95: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 96: mul r1.y, cb1[29].y, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.y = asuint(arithmetic).y;
    // DXBC 97: mul r1.y, r1.y, cb1[25].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.y = asuint(arithmetic).y;
    // DXBC 98: mad r1.y, r1.x, cb1[25].y, -r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.yyyy ^ 0x80000000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 99: frc r1.y, r1.y
    arithmetic = frac(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 100: mad r0.xyz, r1.yyyy, cb1[29].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r1.zw, cb1[29].yyyy, l(0x00000000, 0x00000000, 0x3d4ccccd, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x00000000u, 0x3d4ccccdu, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 102: sample_b r2.xyzw, r1.zwzz, t4.xyzw, s4, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 103: mad r0.xyz, r2.xyzx, cb1[25].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 104: mul o0.xyz, r0.xyzx, cb1[23].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 105: mul r0.x, cb1[24].y, cb1[29].y
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 106: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 107: mad r0.x, r1.x, cb1[24].x, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 108: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 109: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 110: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 111: add r0.y, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 112: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 113: mad o0.w, cb1[26].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 114: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 2
// Native fragment blob 5, parameter blob 3, DXBC SHA256 f15af5bca8528f5d0ec16311246479f493008767593abe4560cf045ac2bb6efb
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.xyz, cb1[23].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 2: sample_b r2.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 4: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 5: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 7: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r1.xyz, r3.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r1.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r1.xyz, r2.xxxx, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r1.xyz, cb1[25].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r1.xyz, r3.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 17: add r1.xyz, cb1[26].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, r2.yyyy, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 20: add r1.xyz, cb1[27].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r1.xyz, r3.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: sample_b r1.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r1.x, r1.x, v3.z, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.zzzz), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 25: lt r0.w, l(0x00000000), r1.x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 26: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 27: movc r1.yz, r0.wwww, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 28: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 29: movc r1.xy, r0.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 30: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 31: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 32: add r1.xyz, cb1[28].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad r1.xyz, r2.zzzz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r0.xyz, r0.xyzx, r1.xyzx, r0.wwww
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r0.wwww));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 35: sample_b r1.xyzw, v2.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mad r1.x, r1.x, v3.w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.wwww), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 37: lt r0.w, l(0x00000000), r1.x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 38: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 39: movc r1.yz, r0.wwww, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 40: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 41: movc r1.xy, r0.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 42: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 43: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 44: add r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 45: sample_b r1.xyzw, v2.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 46: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 47: lt r0.w, l(0x00000000), r1.x
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).w;
    // DXBC 48: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 49: movc r1.yz, r0.wwww, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r1.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 50: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 51: movc r1.xy, r0.wwww, l(0x00000000,0xbf800000,0x00000000,0x00000000), r1.yzyy
    r1.xy = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x00000000u), r1.yzyy)).xy;
    // DXBC 52: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 53: max r0.w, r0.w, l(0x00000000)
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 54: add r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 55: mul r1.xyz, r0.xyzx, cb0[145].xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 56: mul r1.xyz, r1.xyzx, l(0x3f333333, 0x3f333333, 0x3f333333, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x3f333333u, 0x3f333333u, 0x3f333333u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 57: add r2.xyz, cb1[18].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 58: ge r0.w, l(0x3f000000), cb1[18].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 59: and r1.w, r0.w, l(0x3f800000)
    r1.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 60: movc r3.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[18].xyzx
    r3.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 61: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 62: mad r1.xyz, r1.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 63: add r2.xyz, cb1[17].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 64: ge r0.w, l(0x3f000000), cb1[17].w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 65: and r1.w, r0.w, l(0x3f800000)
    r1.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 66: movc r3.xyz, r0.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[17].xyzx
    r3.xyz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 67: mad r2.xyz, r1.wwww, r2.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 68: mad r0.xyz, r0.xyzx, r2.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r2.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 69: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 70: itof r0.w, cb1[21].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r0.w = asuint(arithmetic).w;
    // DXBC 71: ge r0.w, r0.w, l(0x3f800000)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 72: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 73: dp3 r1.w, cb1[22].xyzx, cb1[22].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 74: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 75: dp3 r2.x, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 76: rsq r2.x, r2.x
    arithmetic = rsqrt(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 77: mul r2.xyz, r2.xxxx, cb0[6].xyzx
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mad r3.xyz, cb1[22].xyzx, r1.wwww, -r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r2.xyz, r0.wwww, r3.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: dp3 r0.w, v4.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(v4.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 81: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 82: add r1.w, -cb1[15].w, cb1[15].z
    arithmetic = asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep)));
    r1.w = asuint(arithmetic).w;
    // DXBC 83: add r0.w, -r0.w, r1.w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r1.wwww);
    r0.w = asuint(arithmetic).w;
    // DXBC 84: div r0.w, r0.w, cb1[15].w
    arithmetic = asfloat(r0.wwww) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.w = asuint(arithmetic).w;
    // DXBC 85: add_sat r0.w, r0.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 86: ge r1.w, l(0x00000000), cb1[15].w
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 87: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 88: mad r0.w, r1.w, -r0.w, r0.w
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 89: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 90: mul r1.xyz, cb1[0].xyzx, cb1[1].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 92: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 93: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 94: mad r0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 95: add r1.xyz, -r0.xyzx, cb1[0].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r0.xyz, cb1[3].zzzz, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 97: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 98: mul r0.xyz, r0.xyzx, cb1[3].wwww
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 99: add r1.x, -cb1[3].w, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 100: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 101: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 102: dp3 r0.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 103: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 104: mul r1.xyz, r0.wwww, r1.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 105: dp3_sat r0.w, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 106: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 107: log r0.w, r0.w
    arithmetic = log2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 108: mul r0.w, r0.w, cb1[30].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.w = asuint(arithmetic).w;
    // DXBC 109: exp r0.w, r0.w
    arithmetic = exp2(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 110: mul r0.w, r0.w, cb1[30].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 111: mul r1.xyz, r0.wwww, cb1[34].xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 112: mad r1.xyz, cb1[33].xyzx, cb1[32].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 113: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 114: dp3 r1.x, cb1[29].yzwy, cb1[29].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 115: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 116: mul r1.xyz, r1.xxxx, cb1[29].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 117: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 118: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 119: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 120: mul r1.y, cb1[35].y, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.y = asuint(arithmetic).y;
    // DXBC 121: mul r1.y, r1.y, cb1[31].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.y = asuint(arithmetic).y;
    // DXBC 122: mad r1.y, r1.x, cb1[31].y, -r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.yyyy ^ 0x80000000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 123: frc r1.y, r1.y
    arithmetic = frac(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 124: mad r0.xyz, r1.yyyy, cb1[35].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 125: mad r1.zw, cb1[35].yyyy, l(0x00000000, 0x00000000, 0x3d4ccccd, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x00000000u, 0x00000000u, 0x3d4ccccdu, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 126: sample_b r2.xyzw, r1.zwzz, t5.xyzw, s5, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 127: mad r0.xyz, r2.xyzx, cb1[31].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 128: mul o0.xyz, r0.xyzx, cb1[29].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 129: mul r0.x, cb1[30].y, cb1[35].y
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 130: mul r0.x, r0.x, l(0x40400000)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 131: mad r0.x, r1.x, cb1[30].x, r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 132: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 133: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 134: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 135: add r0.y, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 136: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 137: mad o0.w, cb1[32].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 138: ret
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
