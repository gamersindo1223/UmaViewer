// Native source: Gallop/3D/Chara/ToonEye/HighlightOnly
// Asset path: assets/_gallop/resources/shader/3d/character/eyehighlightonly.shader
// Native pathID: -4518136842864596026
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 80
float4 _High0Tex_ST;
// Native byte offsets: 128
float4 _HighParam1[3];
// Native byte offsets: 176
float4 _HighParam2[2];
// Native byte offsets: 208
float _Limit;
// Native byte offsets: 96
float4 _MainParam[2];
// Native byte offsets: 32
float4 _MainTex_ST;
// Native byte offsets: 224
float4 _Offset;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float2 _GlobalMipBias;
Texture2D<float4> _High0Tex;
Texture2D<float4> _High1Tex;
Texture2D<float4> _High2Tex;
SamplerState sampler_High0Tex;
SamplerState sampler_High1Tex;
SamplerState sampler_High2Tex;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 a822a347e608a69bea75161110bad1cba24b4056febbc05287bb0a4033b165fd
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
    uint4 r2 = 0u;
    uint4 r3 = 0u;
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
    // DXBC 8: add r0.xy, v2.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v2.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: add r0.zw, r0.xxxy, cb2[6].yyyx
    arithmetic = asfloat(r0.xxxy) + asfloat(uint4(asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].y), asuint(_MainParam[0].x)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 10: add r0.xy, r0.xyxx, cb2[7].yxyy
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_MainParam[1].y), asuint(_MainParam[1].x), asuint(_MainParam[1].y), asuint(_MainParam[1].y)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 11: sincos r1.x, r2.x, cb2[6].z
    sincos(asfloat(uint4(asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z), asuint(_MainParam[0].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 12: mul r1.xy, r0.zwzz, r1.xxxx
    arithmetic = asfloat(r0.zwzz) * asfloat(r1.xxxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 13: mad r3.x, r0.w, r2.x, -r1.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xxxx), asfloat((r1.xxxx ^ 0x80000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 14: mad r3.y, r0.z, r2.x, r1.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r2.xxxx), asfloat(r1.yyyy));
    r3.y = asuint(arithmetic).y;
    // DXBC 15: add r0.zw, r3.xxxy, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r3.xxxy) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 16: mad r0.zw, r0.zzzw, cb2[2].xxxy, cb2[2].zzzw
    arithmetic = mad(asfloat(r0.zzzw), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x), asuint(_MainTex_ST.y))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z), asuint(_MainTex_ST.w))));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 17: sincos r1.x, r2.x, cb2[7].z
    sincos(asfloat(uint4(asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z), asuint(_MainParam[1].z))), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 18: mul r1.xy, r0.xyxx, r1.xxxx
    arithmetic = asfloat(r0.xyxx) * asfloat(r1.xxxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 19: mad r3.x, r0.y, r2.x, -r1.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r2.xxxx), asfloat((r1.xxxx ^ 0x80000000u)));
    r3.x = asuint(arithmetic).x;
    // DXBC 20: mad r3.y, r0.x, r2.x, r1.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xxxx), asfloat(r1.yyyy));
    r3.y = asuint(arithmetic).y;
    // DXBC 21: add r0.xy, r3.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r3.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 22: mad r0.xy, r0.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 23: ge r1.x, v2.y, l(0x3f000000)
    r1.x = ((uint4(asfloat(v2.yyyy) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).x;
    // DXBC 24: movc o1.xy, r1.xxxx, r0.zwzz, r0.xyxx
    o1.xy = (LiveModelSelect(r1.xxxx, r0.zwzz, r0.xyxx)).xy;
    // DXBC 25: sincos r0.x, r2.x, cb2[8].z
    sincos(asfloat(uint4(asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z), asuint(_HighParam1[0].z))), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 26: add r0.yz, v3.yyxy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(v3.yyxy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 27: add r1.yz, r0.yyzy, cb2[8].yyxy
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_HighParam1[0].y), asuint(_HighParam1[0].y), asuint(_HighParam1[0].x), asuint(_HighParam1[0].y)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 28: mul r0.xw, r0.xxxx, r1.yyyz
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.yyyz);
    r0.xw = asuint(arithmetic).xw;
    // DXBC 29: mad r1.z, r1.z, r2.x, -r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r2.xxxx), asfloat((r0.xxxx ^ 0x80000000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 30: mad r1.w, r1.y, r2.x, r0.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xxxx), asfloat(r0.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 31: add r0.xw, r1.zzzw, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 32: add r0.xw, r0.xxxw, cb2[14].xxxy
    arithmetic = asfloat(r0.xxxw) + asfloat(uint4(asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.x), asuint(_Offset.y)));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 33: mad r0.xw, r0.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 34: add r1.yz, r0.yyzy, cb2[11].yyxy
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_HighParam2[0].y), asuint(_HighParam2[0].y), asuint(_HighParam2[0].x), asuint(_HighParam2[0].y)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 35: sincos r2.x, r3.x, cb2[11].z
    sincos(asfloat(uint4(asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z), asuint(_HighParam2[0].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 36: mul r2.xy, r1.yzyy, r2.xxxx
    arithmetic = asfloat(r1.yzyy) * asfloat(r2.xxxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 37: mad r1.z, r1.z, r3.x, -r2.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 38: mad r1.w, r1.y, r3.x, r2.y
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxxx), asfloat(r2.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 39: add r1.yz, r1.zzwz, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r1.zzwz) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 40: add r1.yz, r1.yyzy, cb2[14].zzwz
    arithmetic = asfloat(r1.yyzy) + asfloat(uint4(asuint(_Offset.z), asuint(_Offset.z), asuint(_Offset.w), asuint(_Offset.z)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 41: mad r1.yz, r1.yyzy, cb2[5].xxyx, cb2[5].zzwz
    arithmetic = mad(asfloat(r1.yyzy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z))));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 42: movc o1.zw, r1.xxxx, r0.xxxw, r1.yyyz
    o1.zw = (LiveModelSelect(r1.xxxx, r0.xxxw, r1.yyyz)).zw;
    // DXBC 43: add r0.xw, r0.yyyz, cb2[9].yyyx
    arithmetic = asfloat(r0.yyyz) + asfloat(uint4(asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].y), asuint(_HighParam1[1].x)));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 44: add r0.yz, r0.yyzy, cb2[12].yyxy
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_HighParam2[1].y), asuint(_HighParam2[1].y), asuint(_HighParam2[1].x), asuint(_HighParam2[1].y)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 45: sincos r2.x, r3.x, cb2[9].z
    sincos(asfloat(uint4(asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z), asuint(_HighParam1[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 46: mul r1.yz, r0.xxwx, r2.xxxx
    arithmetic = asfloat(r0.xxwx) * asfloat(r2.xxxx);
    r1.yz = asuint(arithmetic).yz;
    // DXBC 47: mad r2.x, r0.w, r3.x, -r1.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r3.xxxx), asfloat((r1.yyyy ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 48: mad r2.y, r0.x, r3.x, r1.z
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xxxx), asfloat(r1.zzzz));
    r2.y = asuint(arithmetic).y;
    // DXBC 49: add r0.xw, r2.xxxy, l(0x3f000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = asfloat(r2.xxxy) + asfloat(uint4(0x3f000000u, 0x00000000u, 0x00000000u, 0x3f000000u));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 50: mad r0.xw, r0.xxxw, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxw), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    r0.xw = asuint(arithmetic).xw;
    // DXBC 51: sincos r2.x, r3.x, cb2[12].z
    sincos(asfloat(uint4(asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z), asuint(_HighParam2[1].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 52: mul r1.yz, r0.yyzy, r2.xxxx
    arithmetic = asfloat(r0.yyzy) * asfloat(r2.xxxx);
    r1.yz = asuint(arithmetic).yz;
    // DXBC 53: mad r2.x, r0.z, r3.x, -r1.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r3.xxxx), asfloat((r1.yyyy ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 54: mad r2.y, r0.y, r3.x, r1.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat(r1.zzzz));
    r2.y = asuint(arithmetic).y;
    // DXBC 55: add r0.yz, r2.xxyx, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r2.xxyx) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 56: mad r0.yz, r0.yyzy, cb2[5].xxyx, cb2[5].zzwz
    arithmetic = mad(asfloat(r0.yyzy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y), asuint(_High0Tex_ST.x))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w), asuint(_High0Tex_ST.z))));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 57: movc o2.xy, r1.xxxx, r0.xwxx, r0.yzyy
    o2.xy = (LiveModelSelect(r1.xxxx, r0.xwxx, r0.yzyy)).xy;
    // DXBC 58: add r0.xy, v4.yxyy, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v4.yxyy) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 59: add r0.xy, r0.xyxx, cb2[10].yxyy
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_HighParam1[2].y), asuint(_HighParam1[2].x), asuint(_HighParam1[2].y), asuint(_HighParam1[2].y)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 60: sincos r2.x, r3.x, cb2[10].z
    sincos(asfloat(uint4(asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z), asuint(_HighParam1[2].z))), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 61: mul r0.zw, r0.xxxy, r2.xxxx
    arithmetic = asfloat(r0.xxxy) * asfloat(r2.xxxx);
    r0.zw = asuint(arithmetic).zw;
    // DXBC 62: mad r1.z, r0.y, r3.x, -r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r3.xxxx), asfloat((r0.zzzz ^ 0x80000000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 63: mad r1.w, r0.x, r3.x, r0.w
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r3.xxxx), asfloat(r0.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 64: add r0.xy, r1.zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.zwzz) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 65: mad o2.zw, r0.xxxy, cb2[5].xxxy, cb2[5].zzzw
    arithmetic = mad(asfloat(r0.xxxy), asfloat(uint4(asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.x), asuint(_High0Tex_ST.y))), asfloat(uint4(asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.z), asuint(_High0Tex_ST.w))));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 66: movc o3.x, r1.x, cb2[8].w, cb2[11].w
    o3.x = (LiveModelSelect(r1.xxxx, uint4(asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w), asuint(_HighParam1[0].w)), uint4(asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w), asuint(_HighParam2[0].w)))).x;
    // DXBC 67: movc o3.y, r1.x, cb2[9].w, cb2[12].w
    o3.y = (LiveModelSelect(r1.xxxx, uint4(asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w), asuint(_HighParam1[1].w)), uint4(asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w), asuint(_HighParam2[1].w)))).y;
    // DXBC 68: ret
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 4, parameter blob 2, DXBC SHA256 0fe80cdfd9f50b0b7c68bfd344a7ea1439171430c629571c72fd81c79e58ddcc
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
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
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = _High0Tex.SampleBias(sampler_High0Tex, (asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.x, r0.x, v3.x, -cb1[13].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(v3.xxxx), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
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
    // DXBC 8: sample_b r1.xyzw, v2.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _High1Tex.SampleBias(sampler_High1Tex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r1.x, r1.x, v3.y, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v3.yyyy), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: lt r0.y, l(0x00000000), r1.x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 11: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 12: movc r0.yz, r0.yyyy, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r0.yz = (LiveModelSelect(r0.yyyy, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 13: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 14: movc r0.yz, r0.wwww, l(0x00000000,0x00000000,0xbf800000,0x00000000), r0.yyzy
    r0.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0x00000000u), r0.yyzy)).yz;
    // DXBC 15: add r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 16: max r0.xy, r0.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r0.xyxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 17: add r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 18: sample_b r1.xyzw, v2.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = _High2Tex.SampleBias(sampler_High2Tex, (asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r1.x, r1.x, cb1[10].w, -cb1[13].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w), asuint(_HighParam1[2].w))), asfloat((uint4(asuint(_Limit), asuint(_Limit), asuint(_Limit), asuint(_Limit)) ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 20: lt r0.y, l(0x00000000), r1.x
    r0.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 21: mov r1.y, -r1.x
    r1.y = ((r1.xxxx ^ 0x80000000u)).y;
    // DXBC 22: movc r0.yz, r0.yyyy, l(0x00000000,0x3f800000,0x00000000,0x00000000), r1.xxyx
    r0.yz = (LiveModelSelect(r0.yyyy, uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u), r1.xxyx)).yz;
    // DXBC 23: lt r0.w, r1.x, l(0x00000000)
    r0.w = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 24: movc r0.yz, r0.wwww, l(0x00000000,0x00000000,0xbf800000,0x00000000), r0.yyzy
    r0.yz = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0x00000000u), r0.yyzy)).yz;
    // DXBC 25: add r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 26: max r0.y, r0.y, l(0x00000000)
    arithmetic = max(asfloat(r0.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 27: add r0.xyz, r0.yyyy, r0.xxxx
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 28: ge r0.w, l(0x00000000), r0.z
    r0.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r0.zzzz)) * 0xffffffffu)).w;
    // DXBC 29: mov o0.xyz, r0.xyzx
    o0.xyz = (r0.xyzx).xyz;
    // DXBC 30: movc o0.w, r0.w, l(0x00000000), l(0x3f800000)
    o0.w = (LiveModelSelect(r0.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 31: ret
    return asfloat(o0);
}
#endif
