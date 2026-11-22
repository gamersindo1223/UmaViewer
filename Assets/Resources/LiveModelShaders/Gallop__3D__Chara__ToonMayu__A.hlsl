// Native source: Gallop/3D/Chara/ToonMayu/A
// Asset path: assets/_gallop/resources/shader/3d/character/charactertoonmayua.shader
// Native pathID: -8404312007756893107
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 224
float4 _BottomColor;
// Native byte offsets: 176
float4 _CharaColor;
// Native byte offsets: 172
float _Cutoff;
// Native byte offsets: 252
float _GradientBlendAlpha;
// Native byte offsets: 248
int _GradientBlendMode;
// Native byte offsets: 288
float4 _GradientEndPos;
// Native byte offsets: 244
float _GradientOffset;
// Native byte offsets: 240
float _GradientScale;
// Native byte offsets: 272
float4 _GradientStartPos;
// Native byte offsets: 304
int _IsGradientScreenMode;
// Native byte offsets: 320
float4 _LightProbeColor;
// Native byte offsets: 0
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
// Native byte offsets: 200
float _NormalizeNormal;
// Native byte offsets: 196
float _Saturation;
// Native byte offsets: 192
float _Silhouette;
// Native byte offsets: 48
float _SpecularPower;
// Native byte offsets: 112
float4 _ToonDarkColor;
// Native byte offsets: 208
float4 _TopColor;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
float2 _GlobalMipBias;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float _Global_MaxDensity;
float _Global_MaxHeight;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _TripleMaskMap;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_TripleMaskMap;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 4f97773f5fd061802b9a67ad080d47b06374f9199d021648674c7286778b6fa3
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
    // DXBC 12: ret
    LiveModelVaryings result = (LiveModelVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord5.xy = asfloat(o1).zw;
    result.texcoord7.xyz = asfloat(o2).xyz;
    result.texcoord8.xyzw = asfloat(o3).xyzw;
    return result;
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 36e8a512663df0d63129b02562c177fa2da1b72030c60260b0616600da85a794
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
    v1.zw = asuint(input.texcoord5.xy);
    v2.xyz = asuint(input.texcoord7.xyz);
    v3.xyzw = asuint(input.texcoord8.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[10].w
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
// Native vertex blob 5, parameter blob 4, DXBC SHA256 308db06b4cee7075eab463063876a5673110a4c481cc720cdd2f084f9322cacf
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
    // DXBC 16: mov o5.xyz, r1.xyzx
    o5.xyz = (r1.xyzx).xyz;
    // DXBC 17: add r0.xy, -r0.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((r0.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 18: mad r0.x, r0.x, r0.y, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
    r0.x = asuint(arithmetic).x;
    // DXBC 19: mov_sat o1.zw, r0.xxxx
    arithmetic = saturate(asfloat(r0.xxxx));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 20: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 21: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 22: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 23: dp3 r0.x, v2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 24: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 25: ge r0.y, l(0x3727c5ac), r0.x
    r0.y = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.xxxx)) * 0xffffffffu)).y;
    // DXBC 26: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 27: add r0.z, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 28: mad r0.x, r0.y, r0.z, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 29: div r0.xyz, v2.xyzx, r0.xxxx
    arithmetic = asfloat(v2.xyzx) / asfloat(r0.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 30: add r1.xyz, -r0.xyzx, v2.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 31: ge r0.w, l(0x3f000000), cb2[12].z
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 32: and r0.w, r0.w, l(0x3f800000)
    r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 33: mad r0.xyz, r0.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mul r1.xyz, r0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad r1.xyz, cb1[0].xyzx, r0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 36: mad o4.xyz, cb1[2].xyzx, r0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r0.zzzz), asfloat(r1.xyzx));
    o4.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mul r1.xyz, cb0[65].xyzx, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 38: mad r1.xyz, cb0[64].xyzx, cb1[1].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 39: mad r1.xyz, cb0[66].xyzx, cb1[1].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 40: mad r1.xyz, cb0[67].xyzx, cb1[1].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 41: mul r1.xyz, r0.yyyy, r1.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 42: mul r2.xyz, cb0[65].xyzx, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad r2.xyz, cb0[64].xyzx, cb1[0].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mad r2.xyz, cb0[66].xyzx, cb1[0].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 45: mad r2.xyz, cb0[67].xyzx, cb1[0].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 46: mad r0.xyw, r2.xyxz, r0.xxxx, r1.xyxz
    arithmetic = mad(asfloat(r2.xyxz), asfloat(r0.xxxx), asfloat(r1.xyxz));
    r0.xyw = asuint(arithmetic).xyw;
    // DXBC 47: mul r1.xyz, cb0[65].xyzx, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 48: mad r1.xyz, cb0[64].xyzx, cb1[2].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r1.xyz, cb0[66].xyzx, cb1[2].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 50: mad r1.xyz, cb0[67].xyzx, cb1[2].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 51: mad o6.xyz, r1.xyzx, r0.zzzz, r0.xywx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r0.zzzz), asfloat(r0.xywx));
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
// Native fragment blob 8, parameter blob 6, DXBC SHA256 6fb4c8f8d0489ceac42fc25793204d87124c06eb27dcbe94e1c2494e31156cba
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
    // DXBC 1: ge r1.x, l(0x3f000000), cb1[7].w
    r1.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 2: and r1.y, r1.x, l(0x3f800000)
    r1.y = ((r1.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 3: add r2.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mad r1.yzw, r1.yyyy, r2.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 5: movc r2.xyz, r1.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r2.xyz = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 6: mad r0.xyz, r0.xyzx, r1.yzwy, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.yzwy), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mul r1.xyz, cb1[11].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul o0.w, r0.w, cb1[11].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 11: add r1.xyz, -r0.xyzx, cb1[11].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r0.xyz, cb1[12].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 13: ieq r0.w, cb1[15].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 14: ge r1.x, l(0x00000000), cb1[15].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 15: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 16: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 17: div r1.xy, cb1[17].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 18: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 19: movc r1.xyz, cb1[19].xxxx, r1.xyzx, cb1[17].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 20: div r2.xy, cb1[18].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 21: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 22: movc r2.xyz, cb1[19].xxxx, r2.xyzx, cb1[18].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 23: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 24: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 25: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 26: movc r3.xyz, cb1[19].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 27: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 28: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 29: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 30: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 31: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 32: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 33: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 34: mad r0.w, r0.w, cb1[15].x, l(0x3f000000)
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 35: add_sat r0.w, r0.w, cb1[15].y
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 36: add r1.xyzw, cb1[13].xyzw, -cb1[14].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 37: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[14].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 38: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 39: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 40: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 41: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 42: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 43: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 44: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 45: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 46: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 47: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 48: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 49: ieq r6.xyzw, cb1[15].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 50: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 51: ieq r0.w, cb1[15].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 52: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 53: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 54: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 55: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 56: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 57: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 58: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 59: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 60: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 61: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 62: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 63: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 64: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 65: mad r0.xyz, cb1[15].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 66: endif
    }
    // DXBC 67: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 68: add r1.x, -cb1[12].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 69: mul r0.xyz, r0.xyzx, cb1[12].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 71: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 9, parameter blob 7, DXBC SHA256 e30483b1c50144aa08a8ae995992562284e54c9a33b901378dfae82acf11ce1e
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
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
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
    // DXBC 8: add r3.xyz, cb1[24].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mad r3.xyz, r2.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r3.xyz, cb1[25].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r3.xyz, r1.xxxx, r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r3.xyz, cb1[26].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r2.xyw, r2.yyyy, r3.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r3.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 16: mul r0.xyz, r0.xyzx, r2.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r2.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 17: add r2.xyw, cb1[27].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.x), asuint(_MaskColorG2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r2.xyw = asuint(arithmetic).xyw;
    // DXBC 18: mad r1.xyw, r1.yyyy, r2.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 19: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 20: add r1.xyw, cb1[28].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.x), asuint(_MaskColorB1.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 21: mad r1.xyw, r2.zzzz, r1.xyxw, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r1.xyxw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 22: mul r0.xyz, r0.xyzx, r1.xywx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xywx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r1.xyw, cb1[29].xyxz, l(0xbf800000, 0xbf800000, 0x00000000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.x), asuint(_MaskColorB2.z))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0xbf800000u));
    r1.xyw = asuint(arithmetic).xyw;
    // DXBC 24: mad r1.xyz, r1.zzzz, r1.xywx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xywx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: ge r1.x, l(0x3f000000), cb1[7].w
    r1.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).x;
    // DXBC 27: and r1.y, r1.x, l(0x3f800000)
    r1.y = ((r1.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 28: add r2.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mad r1.yzw, r1.yyyy, r2.xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xxyz), asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 30: movc r2.xyz, r1.xxxx, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r2.xyz = (LiveModelSelect(r1.xxxx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 31: mad r0.xyz, r0.xyzx, r1.yzwy, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.yzwy), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul r1.xyz, cb1[11].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad r0.xyz, r0.xyzx, r1.xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mul o0.w, r0.w, cb1[11].w
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w), asuint(_CharaColor.w)));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: add r1.xyz, -r0.xyzx, cb1[11].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 37: mad r0.xyz, cb1[12].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: ieq r0.w, cb1[15].z, l(0x00000000)
    r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 39: ge r1.x, l(0x00000000), cb1[15].w
    r1.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha)))) * 0xffffffffu)).x;
    // DXBC 40: or r0.w, r0.w, r1.x
    r0.w = ((r0.wwww | r1.xxxx)).w;
    // DXBC 41: if_z r0.w
    if ((r0.wwww).x == 0u) {
        // DXBC 42: div r1.xy, cb1[17].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.x), asuint(_GradientStartPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 43: mov r1.z, l(0x00000000)
        r1.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 44: movc r1.xyz, cb1[19].xxxx, r1.xyzx, cb1[17].xyzx
        r1.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r1.xyzx, uint4(asuint(_GradientStartPos.x), asuint(_GradientStartPos.y), asuint(_GradientStartPos.z), asuint(_GradientStartPos.x)))).xyz;
        // DXBC 45: div r2.xy, cb1[18].xyxx, cb0[22].xyxx
        arithmetic = asfloat(uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.x), asuint(_GradientEndPos.x))) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r2.xy = asuint(arithmetic).xy;
        // DXBC 46: mov r2.z, l(0x00000000)
        r2.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
        // DXBC 47: movc r2.xyz, cb1[19].xxxx, r2.xyzx, cb1[18].xyzx
        r2.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r2.xyzx, uint4(asuint(_GradientEndPos.x), asuint(_GradientEndPos.y), asuint(_GradientEndPos.z), asuint(_GradientEndPos.x)))).xyz;
        // DXBC 48: div r3.xy, v0.xyxx, cb0[22].xyxx
        arithmetic = asfloat(v0.xyxx) / asfloat(uint4(asuint(_ScreenParams.x), asuint(_ScreenParams.y), asuint(_ScreenParams.x), asuint(_ScreenParams.x)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 49: add r3.z, -r3.y, l(0x3f800000)
        arithmetic = asfloat((r3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.z = asuint(arithmetic).z;
        // DXBC 50: mov r3.w, l(0x00000000)
        r3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
        // DXBC 51: movc r3.xyz, cb1[19].xxxx, r3.xzwx, v5.xyzx
        r3.xyz = (LiveModelSelect(uint4(asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode), asuint(_IsGradientScreenMode)), r3.xzwx, v5.xyzx)).xyz;
        // DXBC 52: add r2.xyz, -r1.xyzx, r2.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 53: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 54: max r0.w, r0.w, l(0x38d1b717)
        arithmetic = max(asfloat(r0.wwww), asfloat(uint4(0x38d1b717u, 0x38d1b717u, 0x38d1b717u, 0x38d1b717u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 55: add r1.xyz, -r1.xyzx, r3.xyzx
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 56: dp3 r1.x, r1.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 57: div r0.w, r1.x, r0.w
        arithmetic = asfloat(r1.xxxx) / asfloat(r0.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 58: add r0.w, r0.w, l(0xbf000000)
        arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
        r0.w = asuint(arithmetic).w;
        // DXBC 59: mad r0.w, r0.w, cb1[15].x, l(0x3f000000)
        arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale), asuint(_GradientScale))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 60: add_sat r0.w, r0.w, cb1[15].y
        arithmetic = saturate(asfloat(r0.wwww) + asfloat(uint4(asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset), asuint(_GradientOffset))));
        r0.w = asuint(arithmetic).w;
        // DXBC 61: add r1.xyzw, cb1[13].xyzw, -cb1[14].xyzw
        arithmetic = asfloat(uint4(asuint(_TopColor.x), asuint(_TopColor.y), asuint(_TopColor.z), asuint(_TopColor.w))) + asfloat((uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w)) ^ 0x80000000u));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 62: mad r1.xyzw, r0.wwww, r1.xyzw, cb1[14].xyzw
        arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xyzw), asfloat(uint4(asuint(_BottomColor.x), asuint(_BottomColor.y), asuint(_BottomColor.z), asuint(_BottomColor.w))));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 63: add r2.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 64: mad r2.xyz, r1.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 65: mul r3.xyz, r0.xyzx, r1.xyzx
        arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 66: mad r4.xyz, r0.xyzx, r1.xyzx, -r0.xyzx
        arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 67: mad r4.xyz, r1.wwww, r4.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 68: add r5.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 69: add r6.xyz, -r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 70: mul r7.xyz, r5.xyzx, r6.xyzx
        arithmetic = asfloat(r5.xyzx) * asfloat(r6.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 71: mad r5.xyz, -r5.xyzx, r6.xyzx, -r0.xyzx
        arithmetic = mad(asfloat((r5.xyzx ^ 0x80000000u)), asfloat(r6.xyzx), asfloat((r0.xyzx ^ 0x80000000u)));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 72: add r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat(r5.xyzx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 73: mad r5.xyz, r1.wwww, r5.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r5.xyzx), asfloat(r0.xyzx));
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 74: ieq r6.xyzw, cb1[15].zzzz, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
        r6.xyzw = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
        // DXBC 75: mad r1.xyz, r1.wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 76: ieq r0.w, cb1[15].z, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode), asuint(_GradientBlendMode))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 77: mad r7.xyz, -r7.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = mad(asfloat((r7.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 78: ge r8.xyz, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), r0.xyzx
        r8.xyz = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)) >= asfloat(r0.xyzx)) * 0xffffffffu)).xyz;
        // DXBC 79: and r8.xyz, r8.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        r8.xyz = ((r8.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
        // DXBC 80: mad r3.xyz, r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r7.xyzx
        arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r7.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 81: mad r3.xyz, r8.xyzx, r3.xyzx, r7.xyzx
        arithmetic = mad(asfloat(r8.xyzx), asfloat(r3.xyzx), asfloat(r7.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 82: add r3.xyz, -r0.xyzx, r3.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r3.xyzx);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 83: mad r3.xyz, r1.wwww, r3.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r1.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 84: movc r3.xyz, r0.wwww, r3.xyzx, r0.xyzx
        r3.xyz = (LiveModelSelect(r0.wwww, r3.xyzx, r0.xyzx)).xyz;
        // DXBC 85: movc r1.xyz, r6.wwww, r1.xyzx, r3.xyzx
        r1.xyz = (LiveModelSelect(r6.wwww, r1.xyzx, r3.xyzx)).xyz;
        // DXBC 86: movc r1.xyz, r6.zzzz, r5.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.zzzz, r5.xyzx, r1.xyzx)).xyz;
        // DXBC 87: movc r1.xyz, r6.yyyy, r4.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.yyyy, r4.xyzx, r1.xyzx)).xyz;
        // DXBC 88: movc r1.xyz, r6.xxxx, r2.xyzx, r1.xyzx
        r1.xyz = (LiveModelSelect(r6.xxxx, r2.xyzx, r1.xyzx)).xyz;
        // DXBC 89: add r1.xyz, -r0.xyzx, r1.xyzx
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 90: mad r0.xyz, cb1[15].wwww, r1.xyzx, r0.xyzx
        arithmetic = mad(asfloat(uint4(asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha), asuint(_GradientBlendAlpha))), asfloat(r1.xyzx), asfloat(r0.xyzx));
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 91: endif
    }
    // DXBC 92: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 93: add r1.x, -cb1[12].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 94: mul r0.xyz, r0.xyzx, cb1[12].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad o0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 96: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 11, parameter blob 10, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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
// Native fragment blob 12, parameter blob 10, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
