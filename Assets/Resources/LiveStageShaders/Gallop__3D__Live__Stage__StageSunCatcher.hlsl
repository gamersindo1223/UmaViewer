// Native source: Gallop/3D/Live/Stage/StageSunCatcher
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagesuncatcher.shader
// Native pathID: 5651388980965359883
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 88
float _AppTime;
// Native byte offsets: 16
float _Bias;
// Native byte offsets: 64
float _Fresnel;
// Native byte offsets: 68
float _FresnelThreshold;
// Native byte offsets: 48
float4 _LightColor;
// Native byte offsets: 84
float _LightRate;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 32
float4 _MulColor0;
// Native byte offsets: 80
float _PrismRate;
// Native byte offsets: 76
float _PrismThresholdMax;
// Native byte offsets: 72
float _PrismThresholdMin;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _DiscoTex;
Texture2D<float4> _MainTex;
SamplerState sampler_DiscoTex;
SamplerState sampler_MainTex;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 1600417043927d8996e136ec0a680731fd6f6e59e505090701d34f8dfbd8f89f
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float4 color0 : COLOR0;
    float2 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 o4 = 0u;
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xyzw = asuint(input.color0);
    v3.xy = asuint(input.texcoord0);
    // DXBC 0: mad o0.xy, v3.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xyzw, cb0[65].xyzw, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb0[64].xyzw, cb1[1].xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.xyzw, cb0[66].xyzw, cb1[1].zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r0.xyzw, cb0[67].xyzw, cb1[1].wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r0.xyzw, r0.xyzw, v1.yyyy
    arithmetic = asfloat(r0.xyzw) * asfloat(v1.yyyy);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyzw, cb0[65].xyzw, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb0[64].xyzw, cb1[0].xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r1.xyzw, cb0[66].xyzw, cb1[0].zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r1.xyzw, cb0[67].xyzw, cb1[0].wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mad r0.xyzw, r1.xyzw, v1.xxxx, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(v1.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mul r1.xyzw, cb0[65].xyzw, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[3][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad r1.xyzw, cb0[64].xyzw, cb1[2].xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[3][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r1.xyzw, cb0[66].xyzw, cb1[2].zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[3][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: mad r1.xyzw, cb0[67].xyzw, cb1[2].wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[3][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mad r0.xyzw, r1.xyzw, v1.zzzz, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(v1.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: dp4 r0.w, r0.xyzw, r0.xyzw
    arithmetic = (dot((asfloat(r0.xyzw)).xyzw, (asfloat(r0.xyzw)).xyzw)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 17: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 18: mul o1.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    o1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul o2.xyzw, v2.xyzw, cb2[2].xyzw
    arithmetic = asfloat(v2.xyzw) * asfloat(uint4(asuint(_MulColor0.x), asuint(_MulColor0.y), asuint(_MulColor0.z), asuint(_MulColor0.w)));
    o2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add r1.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.xyz, cb1[3].xyzx, v0.wwww, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(v0.wwww), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: add r0.xyz, -r0.xyzx, cb0[20].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: mad r2.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad o3.xyzw, cb0[79].xyzw, r1.wwww, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r2.xyzw));
    o3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 31: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 32: mul r1.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mul r2.xyz, v1.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v1.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r2.xyz, cb1[0].xyzx, v1.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v1.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mad r2.xyz, cb1[2].xyzx, v1.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v1.zzzz), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 36: dp3 r0.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 37: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 38: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 39: dp3 r0.w, r1.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 40: add r0.w, -r0.w, l(0x3f800000)
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 41: mul r1.x, r0.w, r0.w
    arithmetic = asfloat(r0.wwww) * asfloat(r0.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 42: mul r1.x, r1.x, r1.x
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 43: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 44: add r1.x, -cb2[4].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Fresnel), asuint(_Fresnel), asuint(_Fresnel), asuint(_Fresnel)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mad o4.w, r1.x, r0.w, cb2[4].x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.wwww), asfloat(uint4(asuint(_Fresnel), asuint(_Fresnel), asuint(_Fresnel), asuint(_Fresnel))));
    o4.w = asuint(arithmetic).w;
    // DXBC 46: dp2 r0.w, r0.yzyy, l(0x414fd639, 0x429c774c, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yzyy)).xy, (asfloat(uint4(0x414fd639u, 0x429c774cu, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 47: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 48: mul r0.w, r0.w, l(0x472aee8c)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x472aee8cu, 0x472aee8cu, 0x472aee8cu, 0x472aee8cu));
    r0.w = asuint(arithmetic).w;
    // DXBC 49: dp2 r0.z, r0.xzxx, l(0x414fd639, 0x429c774c, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.xzxx)).xy, (asfloat(uint4(0x414fd639u, 0x429c774cu, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 50: dp2 r0.x, r0.xyxx, l(0x414fd639, 0x429c774c, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyxx)).xy, (asfloat(uint4(0x414fd639u, 0x429c774cu, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 51: sincos r0.x, null, r0.x
    sincos(asfloat(r0.xxxx), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    // DXBC 52: mul r0.x, r0.x, l(0x472aee8c)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x472aee8cu, 0x472aee8cu, 0x472aee8cu, 0x472aee8cu));
    r0.x = asuint(arithmetic).x;
    // DXBC 53: frc r1.yz, r0.xxwx
    arithmetic = frac(asfloat(r0.xxwx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 54: sincos r0.x, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    // DXBC 55: mul r0.x, r0.x, l(0x472aee8c)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x472aee8cu, 0x472aee8cu, 0x472aee8cu, 0x472aee8cu));
    r0.x = asuint(arithmetic).x;
    // DXBC 56: frc r1.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 57: dp3 r0.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 58: rsq r0.x, r0.x
    arithmetic = rsqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 59: mul r0.xyz, r0.xxxx, r1.xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 60: mul r1.xyzw, r0.zzzx, r0.zxyx
    arithmetic = asfloat(r0.zzzx) * asfloat(r0.zxyx);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: mul r0.w, cb2[5].z, l(0x40490fdb)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x40490fdbu, 0x40490fdbu, 0x40490fdbu, 0x40490fdbu));
    r0.w = asuint(arithmetic).w;
    // DXBC 62: sincos r3.x, r4.x, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 63: add r0.w, -r4.x, l(0x3f800000)
    arithmetic = asfloat((r4.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 64: mad r5.xy, r1.xwxx, r0.wwww, r4.xxxx
    arithmetic = mad(asfloat(r1.xwxx), asfloat(r0.wwww), asfloat(r4.xxxx));
    r5.xy = asuint(arithmetic).xy;
    // DXBC 65: mul r3.xyz, r0.xyzx, r3.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xxxx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mul r0.xy, r0.xyxx, r0.yyyy
    arithmetic = asfloat(r0.xyxx) * asfloat(r0.yyyy);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 67: mad r4.w, r0.y, r0.w, r4.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.wwww), asfloat(r4.xxxx));
    r4.w = asuint(arithmetic).w;
    // DXBC 68: mad r4.xy, r1.yzyy, r0.wwww, r3.yxyy
    arithmetic = mad(asfloat(r1.yzyy), asfloat(r0.wwww), asfloat(r3.yxyy));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 69: mad r1.xy, r1.zyzz, r0.wwww, -r3.xyxx
    arithmetic = mad(asfloat(r1.zyzz), asfloat(r0.wwww), asfloat((r3.xyxx ^ 0x80000000u)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 70: mov r5.z, r4.x
    r5.z = (r4.xxxx).z;
    // DXBC 71: mov r5.w, r1.x
    r5.w = (r1.xxxx).w;
    // DXBC 72: dp3 o4.x, r5.xzwx, r2.xyzx
    arithmetic = (dot((asfloat(r5.xzwx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    o4.x = asuint(arithmetic).x;
    // DXBC 73: mov r1.w, r5.y
    r1.w = (r5.yyyy).w;
    // DXBC 74: mad r4.z, r0.x, r0.w, -r3.z
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.wwww), asfloat((r3.zzzz ^ 0x80000000u)));
    r4.z = asuint(arithmetic).z;
    // DXBC 75: mad r1.z, r0.x, r0.w, r3.z
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.wwww), asfloat(r3.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 76: dp3 o4.y, r1.ywzy, r2.xyzx
    arithmetic = (dot((asfloat(r1.ywzy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    o4.y = asuint(arithmetic).y;
    // DXBC 77: dp3 o4.z, r4.yzwy, r2.xyzx
    arithmetic = (dot((asfloat(r4.yzwy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    o4.z = asuint(arithmetic).z;
    // DXBC 78: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.texcoord1.xyz = asfloat(o1).xyz;
    result.texcoord2.xyzw = asfloat(o2).xyzw;
    result.positionCS.xyzw = asfloat(o3).xyzw;
    result.texcoord3.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 878ed4e5a142c71f983f0d7ddd5cad2ad74a376ab981238230b38266c8878e3a
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v1.xyz = asuint(input.texcoord1.xyz);
    v2.xyzw = asuint(input.texcoord2.xyzw);
    v3.xyzw = asuint(input.positionCS.xyzw);
    v4.xyzw = asuint(input.texcoord3.xyzw);
    // DXBC 0: add r0.xy, v4.wwww, -cb1[4].zwzz
    arithmetic = asfloat(v4.wwww) + asfloat((uint4(asuint(_PrismThresholdMin), asuint(_PrismThresholdMax), asuint(_PrismThresholdMin), asuint(_PrismThresholdMin)) ^ 0x80000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: add r0.zw, -cb1[4].zzzw, cb1[4].wwwy
    arithmetic = asfloat((uint4(asuint(_PrismThresholdMin), asuint(_PrismThresholdMin), asuint(_PrismThresholdMin), asuint(_PrismThresholdMax)) ^ 0x80000000u)) + asfloat(uint4(asuint(_PrismThresholdMax), asuint(_PrismThresholdMax), asuint(_PrismThresholdMax), asuint(_FresnelThreshold)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 2: div r0.xy, r0.xyxx, r0.zwzz
    arithmetic = asfloat(r0.xyxx) / asfloat(r0.zwzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: mul r1.xyz, cb1[3].xyzx, cb1[5].yyyy
    arithmetic = asfloat(uint4(asuint(_LightColor.x), asuint(_LightColor.y), asuint(_LightColor.z), asuint(_LightColor.x))) * asfloat(uint4(asuint(_LightRate), asuint(_LightRate), asuint(_LightRate), asuint(_LightRate)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r0.zw, v1.xxxy, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat(v1.xxxy) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 5: mul r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r0.zzzw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 6: sample_b r2.xyzw, r0.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = _DiscoTex.SampleBias(sampler_DiscoTex, (asfloat(r0.zwzz)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: sample_b r3.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul r2.xyzw, r2.xyzw, r3.xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(r3.xyzw);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mul r2.xyzw, r2.xyzw, cb1[1].xxxx
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(asuint(_Bias), asuint(_Bias), asuint(_Bias), asuint(_Bias)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mul r3.xyzw, r2.xyzw, v2.xyzw
    arithmetic = asfloat(r2.xyzw) * asfloat(v2.xyzw);
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: add r0.zw, -cb1[5].xxxy, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((uint4(asuint(_PrismRate), asuint(_PrismRate), asuint(_PrismRate), asuint(_LightRate)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 12: mad r1.xyz, r3.xyzx, r0.wwww, r1.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r0.wwww), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r4.xyz, v4.xyzx, cb1[5].xxxx
    arithmetic = asfloat(v4.xyzx) * asfloat(uint4(asuint(_PrismRate), asuint(_PrismRate), asuint(_PrismRate), asuint(_PrismRate)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mad r4.xyz, r3.xyzx, r0.zzzz, r4.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r0.zzzz), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 15: add r5.xyz, r1.xyzx, -r4.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((r4.xyzx ^ 0x80000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mad r0.yzw, r0.yyyy, r5.xxyz, r4.xxyz
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r5.xxyz), asfloat(r4.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 17: mad r4.xyz, -r2.xyzx, v2.xyzx, r4.xyzx
    arithmetic = mad(asfloat((r2.xyzx ^ 0x80000000u)), asfloat(v2.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r4.xyz, r0.xxxx, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: add r1.xyz, -r0.yzwy, r1.xyzx
    arithmetic = asfloat((r0.yzwy ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: ge r5.xyz, v4.wwww, cb1[4].ywzy
    r5.xyz = ((uint4(asfloat(v4.wwww) >= asfloat(uint4(asuint(_FresnelThreshold), asuint(_PrismThresholdMax), asuint(_PrismThresholdMin), asuint(_FresnelThreshold)))) * 0xffffffffu)).xyz;
    // DXBC 21: and r5.xyz, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r5.xyz = ((r5.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 22: mad r0.xyz, r5.xxxx, r1.xyzx, r0.yzwy
    arithmetic = mad(asfloat(r5.xxxx), asfloat(r1.xyzx), asfloat(r0.yzwy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r0.xyz, -r4.xyzx, r0.xyzx
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r0.xyz, r5.yyyy, r0.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r5.yyyy), asfloat(r0.xyzx), asfloat(r4.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad r0.xyz, -r2.xyzx, v2.xyzx, r0.xyzx
    arithmetic = mad(asfloat((r2.xyzx ^ 0x80000000u)), asfloat(v2.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: mad o0.xyz, r5.zzzz, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r5.zzzz), asfloat(r0.xyzx), asfloat(r3.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mov o0.w, r3.w
    o0.w = (r3.wwww).w;
    // DXBC 28: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 4575d80e3078fafdbc014a21745896b3caaa98fdcc19892a80fc1879da332b0c
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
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
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 7, parameter blob 6, DXBC SHA256 8dc2c81abf29c14b28acdb4fab3069096787238c56c4ba8ae028dfb6f6632798
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 4
// Native vertex blob 8, parameter blob 6, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 5
// Native fragment blob 9, parameter blob 6, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
