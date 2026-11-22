// Native source: Gallop/3D/Chara/HologramToonHair/TSERA
// Asset path: assets/_gallop/resources/shader/3d/character/characterhologramtoonhairtsera.shader
// Native pathID: 4203256111066275412
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveModelSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 784, 800, 832
float _AppTime;
// Native byte offsets: 240
float4 _CharaColor;
// Native byte offsets: 672, 688, 720
float _ColorFlickerSpeed;
// Native byte offsets: 224
float _Cutoff;
// Native byte offsets: 676, 692, 724
float3 _Direction;
// Native byte offsets: 288
float4 _DirtRate;
// Native byte offsets: 304
float _DirtScale;
// Native byte offsets: 352
float4 _EmissiveColor;
// Native byte offsets: 56
float _EnvBias;
// Native byte offsets: 52
float _EnvRate;
// Native byte offsets: 416
float3 _FaceCenterPos;
// Native byte offsets: 720, 736, 768
float _GlitchIntensity;
// Native byte offsets: 716, 732, 764
float _GlitchSpeed;
// Native byte offsets: 712, 728, 760
float _GlowSpeed;
// Native byte offsets: 708, 724, 756
float _GlowTiling;
// Native byte offsets: 704, 720, 752
float _Grain;
// Native byte offsets: 384
float _HairNormalBlend;
// Native byte offsets: 464
float4 _HightLightColor;
// Native byte offsets: 448
float4 _HightLightParam;
// Native byte offsets: 732, 748, 780
float _HologramAlpha;
// Native byte offsets: 784
float4 _HologramBaseColor;
// Native byte offsets: 776
float _HologramEmission;
// Native byte offsets: 768, 784, 816
float _HologramGlowIntensity;
// Native byte offsets: 800
float4 _HologramRimColor;
// Native byte offsets: 772, 788, 820
float _HologramVoxelEnable;
// Native byte offsets: 780, 796, 828
float _HologramVoxelIntensity;
// Native byte offsets: 776, 792, 824
float _HologramVoxelSmoothness;
// Native byte offsets: 320
float4 _LightProbeColor;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 544
float4 _MaskColorB1;
// Native byte offsets: 560
float4 _MaskColorB2;
// Native byte offsets: 512
float4 _MaskColorG1;
// Native byte offsets: 528
float4 _MaskColorG2;
// Native byte offsets: 480
float4 _MaskColorR1;
// Native byte offsets: 496
float4 _MaskColorR2;
// Native byte offsets: 640
float4 _MaskToonColorB1;
// Native byte offsets: 656
float4 _MaskToonColorB2;
// Native byte offsets: 608
float4 _MaskToonColorG1;
// Native byte offsets: 624
float4 _MaskToonColorG2;
// Native byte offsets: 576
float4 _MaskToonColorR1;
// Native byte offsets: 592
float4 _MaskToonColorR2;
// Native byte offsets: 264
float _NormalizeNormal;
// Native byte offsets: 432
float3 _OriginalDirectionalLightDir;
// Native byte offsets: 624, 672
float _OutlineWidth;
// Native byte offsets: 144
float4 _RimColor;
// Native byte offsets: 192
float4 _RimColor2;
// Native byte offsets: 132
float _RimFeather;
// Native byte offsets: 184
float _RimFeather2;
// Native byte offsets: 700, 716, 748
float _RimHoloIntensity;
// Native byte offsets: 696, 712, 744
float _RimHoloPower;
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
// Native byte offsets: 692, 708, 740
float _ScanSpeed;
// Native byte offsets: 688, 704, 736
float _ScanTiling;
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
// Native byte offsets: 16
int _UseOptionMaskMap;
// Native byte offsets: 428
int _UseOriginalDirectionalLight;
// Native byte offsets: 444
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
Texture2D<float4> _HologramNoiseTex;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskColorTex;
Texture2D<float4> _OptionMaskMap;
Texture2D<float4> _ProjectorTex;
Texture2D<float4> _ToonMap;
Texture2D<float4> _TripleMaskMap;
SamplerState sampler_DirtTex;
SamplerState sampler_EmissiveTex;
SamplerState sampler_EnvMap;
SamplerState sampler_HologramNoiseTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskColorTex;
SamplerState sampler_OptionMaskMap;
SamplerState sampler_ProjectorTex;
SamplerState sampler_ToonMap;
SamplerState sampler_TripleMaskMap;

#if LIVE_MODEL_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 eca824c70969f1c8c8755f4a82959a8a94e6c289d048c998a7a57b4e5771606a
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
    // DXBC 10: mul r0.x, r0.x, cb2[46].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[50].x, cb2[45].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: dp2 r0.y, r0.yyyy, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yyyy)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 13: sincos r0.y, null, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.y = asuint(sineValue).y;
    // DXBC 14: mul r0.y, r0.y, l(0x4925bf99)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: mul r1.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r1.xyz, cb1[0].xyzx, v0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, cb1[2].xyzx, v0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: add r1.xyz, r1.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: mul r2.xyzw, r1.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r2.xyzw, cb0[76].xyzw, r1.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r1.xyzw, cb0[78].xyzw, r1.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r2.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add r1.xyzw, r1.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.z, cb2[50].x, l(0x3dcccccd), r1.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r1.yyyy));
    r0.z = asuint(arithmetic).z;
    // DXBC 25: sincos r0.z, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.z = asuint(sineValue).z;
    // DXBC 26: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 27: ge r0.z, r0.z, l(0x3f000000)
    r0.z = ((uint4(asfloat(r0.zzzz) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 28: mul r0.w, cb2[45].w, cb2[50].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mul r0.w, r0.w, l(0x3ccccccd)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 30: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 31: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 32: ge r0.w, r0.w, l(0x3f7d70a4)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).w;
    // DXBC 33: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 34: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad r1.x, r0.x, r0.y, r1.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 37: mul r0.xyz, r1.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 38: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 39: div r0.xyz, r0.xyzx, cb2[49].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 40: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 41: mul r0.w, cb2[49].y, cb2[49].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 42: mad o0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 43: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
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
    // DXBC 51: ret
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 e42c43a96b11382e4279c32fb26a7a9988f31114d8026a342d7bce34301c81f8
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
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
    arithmetic = _TripleMaskMap.SampleBias(sampler_TripleMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: lt r0.x, r0.z, cb1[14].x
    r0.x = ((uint4(asfloat(r0.zzzz) < asfloat(uint4(asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff), asuint(_Cutoff)))) * 0xffffffffu)).x;
    // DXBC 2: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 3: mul r0.x, cb1[44].y, cb1[50].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: dp3 r0.y, cb1[43].yzwy, cb1[43].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mul r0.yzw, r0.yyyy, cb1[43].yyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: dp3 r0.y, v5.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 8: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mul r0.xy, r0.xyxx, l(0x40400000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x40400000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 10: mad r0.x, r0.y, cb1[44].x, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 13: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 14: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: dp3 r0.z, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 16: rsq r0.z, r0.z
    arithmetic = rsqrt(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: mul r1.xyz, r0.zzzz, r1.xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: dp3_sat r0.z, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 19: add r0.z, -r0.z, l(0x3f800000)
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: log r0.z, r0.z
    arithmetic = log2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 21: mul r0.z, r0.z, cb1[44].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 22: exp r0.z, r0.z
    arithmetic = exp2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 23: mul r0.z, r0.z, cb1[44].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 24: mul r0.w, cb1[50].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.xy, cb1[50].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul r1.xyz, r1.xyzx, cb1[45].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.w, r0.w, cb1[45].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.y, r0.y, cb1[45].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 30: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.xyz, r0.yyyy, cb1[49].xxxx, r1.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r1.xyzx, cb1[43].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r0.y, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad o0.w, cb1[46].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 feea856b3d5daceb03cd5a8d0e10254d98d80342d5abaee614d1ba575ad62fe3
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
    uint4 r5 = 0u;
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
    // DXBC 5: mul r0.yzw, cb0[65].xxyz, cb1[0].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[1][0])));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 6: mad r0.yzw, cb0[64].xxyz, cb1[0].xxxx, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: mad r0.yzw, cb0[66].xxyz, cb1[0].zzzz, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 8: mad r0.yzw, cb0[67].xxyz, cb1[0].wwww, r0.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyzw));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 9: div r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mul r0.x, r0.x, cb2[48].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mul r1.x, cb2[47].w, cb2[52].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r1.x = asuint(arithmetic).x;
    // DXBC 12: mul r1.x, r1.x, l(0x3ccccccd)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 13: sincos r1.x, null, r1.x
    sincos(asfloat(r1.xxxx), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    // DXBC 14: ge r1.y, r1.x, l(0x3f7d70a4)
    r1.y = ((uint4(asfloat(r1.xxxx) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).y;
    // DXBC 15: mad r1.z, cb2[52].x, cb2[47].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 16: dp2 r1.z, r1.zzzz, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r1.zzzz)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 17: sincos r1.z, null, r1.z
    sincos(asfloat(r1.zzzz), sineValue, cosineValue);
    r1.z = asuint(sineValue).z;
    // DXBC 18: mul r1.z, r1.z, l(0x4925bf99)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r1.z = asuint(arithmetic).z;
    // DXBC 19: frc r1.z, r1.z
    arithmetic = frac(asfloat(r1.zzzz));
    r1.z = asuint(arithmetic).z;
    // DXBC 20: mul r2.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r2.xyz, cb1[0].xyzx, v0.xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r2.xyz, cb1[2].xyzx, v0.zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r3.xyz, r2.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, cb1[3].xyzx, v0.wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3]))), asfloat(v0.wwww), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r4.xyzw, r3.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r3.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r4.xyzw, cb0[76].xyzw, r3.xxxx, r4.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r3.xxxx), asfloat(r4.xyzw));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r4.xyzw, cb0[78].xyzw, r3.zzzz, r4.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r3.zzzz), asfloat(r4.xyzw));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: add r4.xyzw, r4.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r4.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 29: mad r1.w, cb2[52].x, l(0x3dcccccd), r4.y
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r4.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 30: sincos r1.w, null, r1.w
    sincos(asfloat(r1.wwww), sineValue, cosineValue);
    r1.w = asuint(sineValue).w;
    // DXBC 31: mul r1.z, r1.w, r1.z
    arithmetic = asfloat(r1.wwww) * asfloat(r1.zzzz);
    r1.z = asuint(arithmetic).z;
    // DXBC 32: ge r1.w, r1.w, l(0x3f000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).w;
    // DXBC 33: and r1.yw, r1.yyyw, l(0x00000000, 0x3f800000, 0x00000000, 0x3f800000)
    r1.yw = ((r1.yyyw & uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x3f800000u))).yw;
    // DXBC 34: mul r1.x, r1.x, r1.z
    arithmetic = asfloat(r1.xxxx) * asfloat(r1.zzzz);
    r1.x = asuint(arithmetic).x;
    // DXBC 35: mad r1.x, r1.w, r1.y, r1.x
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mad r4.x, r0.x, r1.x, r4.x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xxxx), asfloat(r4.xxxx));
    r4.x = asuint(arithmetic).x;
    // DXBC 37: mov o0.w, r4.w
    o0.w = (r4.wwww).w;
    // DXBC 38: mul r1.xyz, r4.xyzx, cb2[51].zzzz
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 39: round_ne r1.xyz, r1.xyzx
    arithmetic = round(asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 40: div r1.xyz, r1.xyzx, cb2[51].zzzz
    arithmetic = asfloat(r1.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 41: add r1.xyz, -r4.xyzx, r1.xyzx
    arithmetic = asfloat((r4.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 42: mul r0.x, cb2[51].y, cb2[51].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 43: mad o0.xyz, r0.xxxx, r1.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(r4.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 44: mul r0.x, r2.y, cb0[65].z
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 45: mad r0.x, cb0[64].z, r2.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r2.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: mad r0.x, cb0[66].z, r2.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r2.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 47: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 48: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 49: div_sat r0.x, r0.x, cb0[141].w
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w), asuint(_Global_FogLength.w))));
    r0.x = asuint(arithmetic).x;
    // DXBC 50: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 51: div_sat r1.x, r3.y, cb0[142].y
    arithmetic = saturate(asfloat(r3.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight))));
    r1.x = asuint(arithmetic).x;
    // DXBC 52: add r1.x, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 53: mad r0.x, r0.x, r1.x, cb0[142].x
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xxxx), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity))));
    r0.x = asuint(arithmetic).x;
    // DXBC 54: mov_sat o1.zw, r0.xxxx
    arithmetic = saturate(asfloat(r0.xxxx));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 55: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 56: add r0.x, v3.z, l(0xbf800000)
    arithmetic = asfloat(v3.zzzz) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 57: mad r0.x, cb2[24].x, r0.x, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_HairNormalBlend), asuint(_HairNormalBlend), asuint(_HairNormalBlend), asuint(_HairNormalBlend))), asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 58: add r1.xyz, r3.xyzx, -cb2[26].xyzx
    arithmetic = asfloat(r3.xyzx) + asfloat((uint4(asuint(_FaceCenterPos.x), asuint(_FaceCenterPos.y), asuint(_FaceCenterPos.z), asuint(_FaceCenterPos.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 59: dp3 r1.w, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 60: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 61: mul r1.xyz, r1.wwww, r1.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 62: dp3 r1.w, v2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 63: sqrt r1.w, r1.w
    arithmetic = sqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 64: ge r2.x, l(0x3727c5ac), r1.w
    r2.x = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r1.wwww)) * 0xffffffffu)).x;
    // DXBC 65: and r2.x, r2.x, l(0x3f800000)
    r2.x = ((r2.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 66: add r2.y, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r2.y = asuint(arithmetic).y;
    // DXBC 67: mad r1.w, r2.x, r2.y, r1.w
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 68: div r2.xyz, v2.xyzx, r1.wwww
    arithmetic = asfloat(v2.xyzx) / asfloat(r1.wwww);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 69: add r4.xyz, -r2.xyzx, v2.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(v2.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 70: ge r1.w, l(0x3f000000), cb2[16].z
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal), asuint(_NormalizeNormal)))) * 0xffffffffu)).w;
    // DXBC 71: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 72: mad r2.xyz, r1.wwww, r4.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 73: mul r4.xyz, r2.yyyy, cb1[1].xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r4.xyz, cb1[0].xyzx, r2.xxxx, r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(r2.xxxx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mad r4.xyz, cb1[2].xyzx, r2.zzzz, r4.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r2.zzzz), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 76: dp3 r1.w, r4.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 77: ge r1.w, r1.w, l(0x00000000)
    r1.w = ((uint4(asfloat(r1.wwww) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 78: movc r1.w, r1.w, l(0x3f800000), l(0xbf800000)
    r1.w = (LiveModelSelect(r1.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 79: mul r5.xyz, r1.wwww, r1.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r1.xyzx);
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r1.xyz, r1.xyzx, r1.wwww, -r4.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r1.wwww), asfloat((r4.xyzx ^ 0x80000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 81: dp3 r1.w, r4.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 82: mul r0.x, r0.x, |r1.w|
    arithmetic = asfloat(r0.xxxx) * asfloat((r1.wwww & 0x7fffffffu));
    r0.x = asuint(arithmetic).x;
    // DXBC 83: mad o2.xyz, r0.xxxx, r1.xyzx, r4.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(r4.xyzx));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 84: mov o4.xyz, r4.xyzx
    o4.xyz = (r4.xyzx).xyz;
    // DXBC 85: mov o3.xyzw, v3.xyzw
    o3.xyzw = (v3.xyzw).xyzw;
    // DXBC 86: mov o5.xyz, r3.xyzx
    o5.xyz = (r3.xyzx).xyz;
    // DXBC 87: add r0.x, r3.y, -cb2[28].x
    arithmetic = asfloat(r3.yyyy) + asfloat((uint4(asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x), asuint(_HightLightParam.x)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 88: div_sat r0.x, r0.x, cb2[28].y
    arithmetic = saturate(asfloat(r0.xxxx) / asfloat(uint4(asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y), asuint(_HightLightParam.y))));
    r0.x = asuint(arithmetic).x;
    // DXBC 89: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 90: mul r1.xyz, cb0[65].xyzx, cb1[1].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[1][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r1.xyz, cb0[64].xyzx, cb1[1].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r1.xyz, cb0[66].xyzx, cb1[1].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[2][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 93: mad r1.xyz, cb0[67].xyzx, cb1[1].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]), asuint(unity_ObjectToWorld[3][1]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 94: mul r1.xyz, r2.yyyy, r1.xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r0.yzw, r0.yyzw, r2.xxxx, r1.xxyz
    arithmetic = mad(asfloat(r0.yyzw), asfloat(r2.xxxx), asfloat(r1.xxyz));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 96: mul r1.xyz, cb0[65].xyzx, cb1[2].yyyy
    arithmetic = asfloat(uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[0][1]))) * asfloat(uint4(asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[1][2])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 97: mad r1.xyz, cb0[64].xyzx, cb1[2].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[0][0]))), asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mad r1.xyz, cb0[66].xyzx, cb1[2].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[0][2]))), asfloat(uint4(asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 99: mad r1.xyz, cb0[67].xyzx, cb1[2].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[0][3]), asuint(unity_MatrixV[1][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[0][3]))), asfloat(uint4(asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad o6.xyz, r1.xyzx, r2.zzzz, r0.yzwy
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r2.zzzz), asfloat(r0.yzwy));
    o6.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mad r0.y, cb2[3].x, l(0xc1200000), l(0x41300000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0xc1200000u, 0xc1200000u, 0xc1200000u, 0xc1200000u)), asfloat(uint4(0x41300000u, 0x41300000u, 0x41300000u, 0x41300000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 102: exp o7.x, r0.y
    arithmetic = exp2(asfloat(r0.yyyy));
    o7.x = asuint(arithmetic).x;
    // DXBC 103: mov o7.yzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).yzw;
    // DXBC 104: add r0.y, -r0.x, l(0x40000000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 105: mad r0.z, -r0.x, l(0x40000000), l(0x40400000)
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 106: mul r0.yw, r0.yyyx, r0.xxxx
    arithmetic = asfloat(r0.yyyx) * asfloat(r0.xxxx);
    r0.yw = asuint(arithmetic).yw;
    // DXBC 107: mad r0.z, r0.w, r0.z, -r0.y
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.zzzz), asfloat((r0.yyyy ^ 0x80000000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 108: ge r1.xyz, cb2[28].zzzz, l(0x40200000, 0x3fc00000, 0x3f000000, 0x00000000)
    r1.xyz = ((uint4(asfloat(uint4(asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z), asuint(_HightLightParam.z))) >= asfloat(uint4(0x40200000u, 0x3fc00000u, 0x3f000000u, 0x00000000u))) * 0xffffffffu)).xyz;
    // DXBC 109: and r1.xyz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r1.xyz = ((r1.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 110: mad r0.y, r1.x, r0.z, r0.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 111: mad r0.y, -r0.x, r0.x, r0.y
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 112: mad r0.y, r1.y, r0.y, r0.w
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat(r0.wwww));
    r0.y = asuint(arithmetic).y;
    // DXBC 113: add r0.y, -r0.x, r0.y
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 114: mad r0.x, r1.z, r0.y, r0.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 115: mul o8.xyz, r0.xxxx, cb2[29].xyzx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_HightLightColor.x), asuint(_HightLightColor.y), asuint(_HightLightColor.z), asuint(_HightLightColor.x)));
    o8.xyz = asuint(arithmetic).xyz;
    // DXBC 116: mov o8.w, r0.x
    o8.w = (r0.xxxx).w;
    // DXBC 117: ret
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
// Native fragment blob 11, parameter blob 9, DXBC SHA256 fab8f0049bcc85232c843640c2c13549add50a9d9723dc5d3008664c77ca228f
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
    // DXBC 4: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: sample_b r2.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: itof r0.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r0.z = asuint(arithmetic).z;
    // DXBC 7: add r2.xy, r2.yzyy, l(0x80000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.yzyy) + asfloat(uint4(0x80000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 8: mad r0.zw, r0.zzzz, r2.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r2.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f000000u)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 9: add r2.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: dp3 r1.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 11: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 12: mul r2.xyz, r1.wwww, r2.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 13: dp3 r1.w, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 14: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 15: mul r3.xyz, r1.wwww, cb0[6].xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 16: dp3 r1.w, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 17: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 18: itof r2.w, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.w = asuint(arithmetic).w;
    // DXBC 19: ge r2.w, r2.w, l(0x3f800000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 20: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 21: mad r4.xyz, cb1[27].xyzx, r1.wwww, -r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r3.xyz, r2.wwww, r4.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r4.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 23: dp3 r1.w, v2.xyzx, r3.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(r3.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 24: mul r2.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.w, r1.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 26: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 27: mad r0.x, -r0.x, r1.w, r3.w
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r1.wwww), asfloat(r3.wwww));
    r0.x = asuint(arithmetic).x;
    // DXBC 28: div r0.x, r0.x, cb1[4].x
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.x = asuint(arithmetic).x;
    // DXBC 29: add_sat r0.x, r0.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 30: ge r1.w, l(0x00000000), cb1[4].x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 31: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 32: mad r0.x, r1.w, -r0.x, r0.x
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 33: sample_b r4.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mul r4.xyz, r4.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 35: mul r4.xyz, r4.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 36: add r1.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 37: mul r1.w, r1.w, cb1[27].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r1.w = asuint(arithmetic).w;
    // DXBC 38: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 39: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 40: dp2 r1.w, r1.wwww, r2.wwww
    arithmetic = (dot((asfloat(r1.wwww)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 41: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 42: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 43: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 44: mul r3.w, r1.w, r3.w
    arithmetic = asfloat(r1.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 45: add r5.xyz, cb1[6].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 46: mad r5.xyz, r3.wwww, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 47: movc r6.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r6.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 48: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 49: mad r1.xyz, r1.xyzx, r5.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r5.xyzx), asfloat(r6.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 50: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 51: and r3.w, r2.w, l(0x3f800000)
    r3.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 52: mul r3.w, r1.w, r3.w
    arithmetic = asfloat(r1.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 53: add r5.xyz, cb1[7].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 54: mad r5.xyz, r3.wwww, r5.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.wwww), asfloat(r5.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 55: movc r6.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r6.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 56: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 57: mad r4.xyz, r4.xyzx, r5.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(r5.xyzx), asfloat(r6.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 58: add r4.xyz, -r1.xyzx, r4.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 59: mad r1.xyz, r0.xxxx, r4.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r4.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 60: sample_b r4.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 61: mul r4.xyz, r4.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 62: dp3 r1.w, r4.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 63: ge r2.w, l(0x80000000), cb1[10].w
    r2.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).w;
    // DXBC 64: movc r2.w, r2.w, l(0x3f800000), l(0xbf800000)
    r2.w = (LiveModelSelect(r2.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 65: mov r4.x, cb0[64].x
    r4.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 66: mov r4.y, cb0[65].x
    r4.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 67: mov r4.z, cb0[66].x
    r4.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 68: ge r3.w, l(0x80000000), cb1[11].x
    r3.w = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).w;
    // DXBC 69: movc r3.w, r3.w, l(0x3f800000), l(0xbf800000)
    r3.w = (LiveModelSelect(r3.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u))).w;
    // DXBC 70: mov r5.x, cb0[64].y
    r5.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 71: mov r5.y, cb0[65].y
    r5.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 72: mov r5.z, cb0[66].y
    r5.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 73: mad r6.xyz, r4.xyzx, r2.wwww, -r2.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(r2.wwww), asfloat((r2.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 74: mad r6.xyz, |cb1[10].wwww|, r6.xyzx, r2.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r2.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mad r7.xyz, r5.xyzx, r3.wwww, -r6.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r3.wwww), asfloat((r6.xyzx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mad r6.xyz, |cb1[11].xxxx|, r7.xyzx, r6.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r6.xyzx));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 77: dp3 r2.w, r6.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r6.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 78: add r3.w, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r3.w = asuint(arithmetic).w;
    // DXBC 79: add r3.w, -r2.w, r3.w
    arithmetic = asfloat((r2.wwww ^ 0x80000000u)) + asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 80: div r3.w, r3.w, cb1[8].y
    arithmetic = asfloat(r3.wwww) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r3.w = asuint(arithmetic).w;
    // DXBC 81: add_sat r3.w, r3.w, l(0x3f800000)
    arithmetic = saturate(asfloat(r3.wwww) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.w = asuint(arithmetic).w;
    // DXBC 82: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 83: mul r3.w, r3.w, r3.w
    arithmetic = asfloat(r3.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 84: mul r3.w, r3.w, cb1[9].w
    arithmetic = asfloat(r3.wwww) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r3.w = asuint(arithmetic).w;
    // DXBC 85: mul r3.w, r0.w, r3.w
    arithmetic = asfloat(r0.wwww) * asfloat(r3.wwww);
    r3.w = asuint(arithmetic).w;
    // DXBC 86: ge r6.xy, l(0x80000000, 0x80000000, 0x00000000, 0x00000000), cb1[13].yzyy
    r6.xy = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)))) * 0xffffffffu)).xy;
    // DXBC 87: movc r6.xy, r6.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r6.xy = (LiveModelSelect(r6.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 88: mad r4.xyz, r4.xyzx, r6.xxxx, -r2.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(r6.xxxx), asfloat((r2.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mad r4.xyz, |cb1[13].yyyy|, r4.xyzx, r2.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r4.xyzx), asfloat(r2.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 90: mad r5.xyz, r5.xyzx, r6.yyyy, -r4.xyzx
    arithmetic = mad(asfloat(r5.xyzx), asfloat(r6.yyyy), asfloat((r4.xyzx ^ 0x80000000u)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r4.xyz, |cb1[13].zzzz|, r5.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r5.xyzx), asfloat(r4.xyzx));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 92: dp3 r4.x, r4.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r4.x = asuint(arithmetic).x;
    // DXBC 93: add r4.y, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r4.y = asuint(arithmetic).y;
    // DXBC 94: add r4.x, -r4.x, r4.y
    arithmetic = asfloat((r4.xxxx ^ 0x80000000u)) + asfloat(r4.yyyy);
    r4.x = asuint(arithmetic).x;
    // DXBC 95: div r4.x, r4.x, cb1[11].z
    arithmetic = asfloat(r4.xxxx) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r4.x = asuint(arithmetic).x;
    // DXBC 96: add_sat r4.x, r4.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r4.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 97: mul r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 98: mul r4.x, r4.x, r4.x
    arithmetic = asfloat(r4.xxxx) * asfloat(r4.xxxx);
    r4.x = asuint(arithmetic).x;
    // DXBC 99: mul r4.x, r4.x, cb1[9].w
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r4.x = asuint(arithmetic).x;
    // DXBC 100: mul r0.w, r0.w, r4.x
    arithmetic = asfloat(r0.wwww) * asfloat(r4.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 101: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 102: mad r4.x, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 103: max r4.x, r4.x, l(0x00000000)
    arithmetic = max(asfloat(r4.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.x = asuint(arithmetic).x;
    // DXBC 104: log r2.w, r2.w
    arithmetic = log2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 105: mul r2.w, r2.w, r4.x
    arithmetic = asfloat(r2.wwww) * asfloat(r4.xxxx);
    r2.w = asuint(arithmetic).w;
    // DXBC 106: exp r2.w, r2.w
    arithmetic = exp2(asfloat(r2.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 107: min r2.w, r2.w, l(0x3f800000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 108: mul r0.y, r0.y, r2.w
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.wwww);
    r0.y = asuint(arithmetic).y;
    // DXBC 109: mul r4.xyz, cb0[7].xyzx, cb1[2].xyzx
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 110: mul r4.xyz, r0.yyyy, r4.xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 111: max r4.xyz, r4.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r4.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 112: add r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 113: add r4.xyz, -cb0[151].xyzx, cb0[153].xyzx
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z), asuint(_GlobalDirtToonColor.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 114: mad r4.xyz, r0.xxxx, r4.xyzx, cb0[151].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r4.xyzx), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x))));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 115: add r4.xyz, -r1.xyzx, r4.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 116: mad r1.xyz, r1.wwww, r4.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r4.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 117: add r0.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 118: mul r0.xy, r0.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 119: sample_b r4.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 120: mul r4.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 121: mul r0.x, r0.z, cb1[3].y
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r0.x = asuint(arithmetic).x;
    // DXBC 122: mad r4.xyz, r4.xyzx, cb1[3].zzzz, -r1.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r1.xyzx ^ 0x80000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 123: mad r0.xyz, r0.xxxx, r4.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r4.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 124: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 125: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 126: dp3 r2.w, r3.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.w = asuint(arithmetic).w;
    // DXBC 127: max r2.w, r2.w, l(0x00000000)
    arithmetic = max(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 128: mul r1.xyz, r3.wwww, r1.xyzx
    arithmetic = asfloat(r3.wwww) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 129: add r3.x, r2.w, cb1[10].x
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r3.x = asuint(arithmetic).x;
    // DXBC 130: add r3.x, r3.x, cb1[10].z
    arithmetic = asfloat(r3.xxxx) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r3.x = asuint(arithmetic).x;
    // DXBC 131: mul r1.xyz, r1.xyzx, r3.xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(r3.xxxx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 132: mul r3.xy, r1.xyxx, cb0[149].xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x)));
    r3.xy = asuint(arithmetic).xy;
    // DXBC 133: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 134: add r4.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 135: mad r4.xyz, cb1[13].xxxx, r4.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r4.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 136: mul r4.xyz, r0.wwww, r4.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 137: add r0.w, r2.w, cb1[13].w
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r0.w = asuint(arithmetic).w;
    // DXBC 138: mul r4.xyz, r0.wwww, r4.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 139: mad r0.xyz, r4.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r4.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 140: add r0.w, r3.y, r3.x
    arithmetic = asfloat(r3.yyyy) + asfloat(r3.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 141: mad r0.w, r1.z, cb0[149].z, r0.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 142: ge r0.w, l(0x3727c5ac), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 143: movc r1.xyz, r0.wwww, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r0.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 144: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 145: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 146: mul r1.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 147: add r0.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 148: sample_b r3.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 149: mul r3.xyz, r3.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 150: mul r3.xyz, r0.wwww, r3.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 151: mad r0.xyz, r0.xyzx, r1.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 152: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 153: mad r3.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 154: add r4.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 155: mad r0.xyz, v8.wwww, r4.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r4.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 156: ge r4.xy, cb1[28].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r4.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 157: and r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r4.xy = ((r4.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 158: add r0.xyz, -r3.xyzx, r0.xyzx
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 159: mad r0.xyz, r4.xxxx, r0.xyzx, r3.xyzx
    arithmetic = mad(asfloat(r4.xxxx), asfloat(r0.xyzx), asfloat(r3.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 160: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 161: mad r0.xyz, r4.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r4.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 162: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 163: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 164: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 165: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 166: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 167: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 168: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 170: mul r0.w, cb1[46].y, cb1[52].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 171: dp3 r1.x, cb1[45].yzwy, cb1[45].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 172: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 173: mul r1.xyz, r1.xxxx, cb1[45].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 174: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 175: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 176: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 177: mul r0.w, r0.w, l(0x40400000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 178: mad r0.w, r1.x, cb1[46].x, r0.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 179: frc r0.w, r0.w
    arithmetic = frac(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 180: ge r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 181: and r0.w, r0.w, l(0x3f266666)
    r0.w = ((r0.wwww & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).w;
    // DXBC 182: dp3_sat r1.y, r2.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r2.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r1.y = asuint(arithmetic).y;
    // DXBC 183: add r1.y, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 184: log r1.y, r1.y
    arithmetic = log2(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 185: mul r1.y, r1.y, cb1[46].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r1.y = asuint(arithmetic).y;
    // DXBC 186: exp r1.y, r1.y
    arithmetic = exp2(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 187: mul r1.y, r1.y, cb1[46].w
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r1.y = asuint(arithmetic).y;
    // DXBC 188: mul r1.z, cb1[52].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.z = asuint(arithmetic).z;
    // DXBC 189: mad r2.xy, cb1[52].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 190: sample_b r2.xyzw, r2.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 191: mul r1.z, r1.z, cb1[47].z
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.z = asuint(arithmetic).z;
    // DXBC 192: mad r1.x, r1.x, cb1[47].y, -r1.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.zzzz ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 193: frc r1.x, r1.x
    arithmetic = frac(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 194: mul r3.xyz, r1.yyyy, cb1[50].xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 195: mad r3.xyz, cb1[49].xyzx, cb1[48].zzzz, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 196: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 197: mad r0.xyz, r1.xxxx, cb1[51].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 198: mad r0.xyz, r2.xyzx, cb1[47].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 199: mul o0.xyz, r0.xyzx, cb1[45].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 200: add r0.x, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) + asfloat(r1.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 201: mul r0.x, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 202: mad o0.w, cb1[48].w, r0.w, r0.x
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.wwww), asfloat(r0.xxxx));
    o0.w = asuint(arithmetic).w;
    // DXBC 203: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_FRAGMENT_PROGRAM == 4
// Native fragment blob 15, parameter blob 10, DXBC SHA256 db43f471b0dc77682655c826d7f10b3675f1d3b2db80d0e8ddfada9c21880c1f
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
    // DXBC 4: sample_b r2.xyzw, v1.xyxx, t7.xyzw, s7, cb0[5].x
    arithmetic = _MaskColorTex.SampleBias(sampler_MaskColorTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: min r3.xyz, r2.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = min(asfloat(r2.xyzx), asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 6: add r3.xyz, -r3.xyzx, l(0x3efae148, 0x3efae148, 0x3efae148, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3efae148u, 0x3efae148u, 0x3efae148u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 7: max r2.xyz, r2.xyzx, l(0x3f028f5c, 0x3f028f5c, 0x3f028f5c, 0x00000000)
    arithmetic = max(asfloat(r2.xyzx), asfloat(uint4(0x3f028f5cu, 0x3f028f5cu, 0x3f028f5cu, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 8: add r2.xyz, r2.xyzx, l(0xbf028f5c, 0xbf028f5c, 0xbf028f5c, 0x00000000)
    arithmetic = asfloat(r2.xyzx) + asfloat(uint4(0xbf028f5cu, 0xbf028f5cu, 0xbf028f5cu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 9: mul r3.xyz, r3.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r3.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul r2.xyz, r2.xyzx, l(0x40029cbc, 0x40029cbc, 0x40029cbc, 0x00000000)
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(0x40029cbcu, 0x40029cbcu, 0x40029cbcu, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: add r4.xyz, cb1[30].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR1.x), asuint(_MaskColorR1.y), asuint(_MaskColorR1.z), asuint(_MaskColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mad r4.xyz, r3.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 14: add r4.xyz, cb1[31].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorR2.x), asuint(_MaskColorR2.y), asuint(_MaskColorR2.z), asuint(_MaskColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mad r4.xyz, r2.xxxx, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 16: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: add r4.xyz, cb1[32].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG1.x), asuint(_MaskColorG1.y), asuint(_MaskColorG1.z), asuint(_MaskColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r4.xyz, r3.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: add r4.xyz, cb1[33].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorG2.x), asuint(_MaskColorG2.y), asuint(_MaskColorG2.z), asuint(_MaskColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 21: mad r4.xyz, r2.yyyy, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 23: add r4.xyz, cb1[34].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB1.x), asuint(_MaskColorB1.y), asuint(_MaskColorB1.z), asuint(_MaskColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r4.xyz, r3.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 26: add r4.xyz, cb1[35].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskColorB2.x), asuint(_MaskColorB2.y), asuint(_MaskColorB2.z), asuint(_MaskColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 27: mad r4.xyz, r2.zzzz, r4.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r4.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r1.xyz, r1.xyzx, r4.xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(r4.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 29: mul r1.xyz, r1.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 30: sample_b r4.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _OptionMaskMap.SampleBias(sampler_OptionMaskMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: itof r0.z, cb1[1].x
    arithmetic = float4(asint(uint4(asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap), asuint(_UseOptionMaskMap))));
    r0.z = asuint(arithmetic).z;
    // DXBC 32: add r4.xy, r4.yzyy, l(0x80000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r4.yzyy) + asfloat(uint4(0x80000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r4.xy = asuint(arithmetic).xy;
    // DXBC 33: mad r0.zw, r0.zzzz, r4.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x3f000000)
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r4.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f000000u)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 34: add r4.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 35: dp3 r1.w, r4.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 36: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 37: mul r4.xyz, r1.wwww, r4.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r4.xyzx);
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 38: dp3 r1.w, cb0[6].xyzx, cb0[6].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz, (asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 39: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 40: mul r5.xyz, r1.wwww, cb0[6].xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_MainLightPosition.x), asuint(_MainLightPosition.y), asuint(_MainLightPosition.z), asuint(_MainLightPosition.x)));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 41: dp3 r1.w, cb1[27].xyzx, cb1[27].xyzx
    arithmetic = (dot((asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz, (asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 42: rsq r1.w, r1.w
    arithmetic = rsqrt(asfloat(r1.wwww));
    r1.w = asuint(arithmetic).w;
    // DXBC 43: itof r2.w, cb1[26].w
    arithmetic = float4(asint(uint4(asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight), asuint(_UseOriginalDirectionalLight))));
    r2.w = asuint(arithmetic).w;
    // DXBC 44: ge r2.w, r2.w, l(0x3f800000)
    r2.w = ((uint4(asfloat(r2.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).w;
    // DXBC 45: and r2.w, r2.w, l(0x3f800000)
    r2.w = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 46: mad r6.xyz, cb1[27].xyzx, r1.wwww, -r5.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_OriginalDirectionalLightDir.x), asuint(_OriginalDirectionalLightDir.y), asuint(_OriginalDirectionalLightDir.z), asuint(_OriginalDirectionalLightDir.x))), asfloat(r1.wwww), asfloat((r5.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 47: mad r5.xyz, r2.wwww, r6.xyzx, r5.xyzx
    arithmetic = mad(asfloat(r2.wwww), asfloat(r6.xyzx), asfloat(r5.xyzx));
    r5.xyz = asuint(arithmetic).xyz;
    // DXBC 48: dp3 r1.w, v2.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(v2.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 49: mul r2.w, r1.w, l(0x3f000000)
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 50: mad r1.w, r1.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 51: add r3.w, cb1[3].w, -cb1[4].x
    arithmetic = asfloat(uint4(asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep), asuint(_ToonStep))) + asfloat((uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)) ^ 0x80000000u));
    r3.w = asuint(arithmetic).w;
    // DXBC 52: mad r0.x, -r0.x, r1.w, r3.w
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r1.wwww), asfloat(r3.wwww));
    r0.x = asuint(arithmetic).x;
    // DXBC 53: div r0.x, r0.x, cb1[4].x
    arithmetic = asfloat(r0.xxxx) / asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)));
    r0.x = asuint(arithmetic).x;
    // DXBC 54: add_sat r0.x, r0.x, l(0x3f800000)
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 55: ge r1.w, l(0x00000000), cb1[4].x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather), asuint(_ToonFeather)))) * 0xffffffffu)).w;
    // DXBC 56: and r1.w, r1.w, l(0x3f800000)
    r1.w = ((r1.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
    // DXBC 57: mad r0.x, r1.w, -r0.x, r0.x
    arithmetic = mad(asfloat(r1.wwww), asfloat((r0.xxxx ^ 0x80000000u)), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 58: sample_b r6.xyzw, v1.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = _ToonMap.SampleBias(sampler_ToonMap, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r6.xyzw = asuint(arithmetic).xyzw;
    // DXBC 59: add r7.xyz, cb1[36].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR1.x), asuint(_MaskToonColorR1.y), asuint(_MaskToonColorR1.z), asuint(_MaskToonColorR1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 60: mad r7.xyz, r3.xxxx, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 61: mul r6.xyz, r6.xyzx, r7.xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(r7.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 62: add r7.xyz, cb1[37].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorR2.x), asuint(_MaskToonColorR2.y), asuint(_MaskToonColorR2.z), asuint(_MaskToonColorR2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 63: mad r7.xyz, r2.xxxx, r7.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r7.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 64: mul r6.xyz, r6.xyzx, r7.xyzx
    arithmetic = asfloat(r6.xyzx) * asfloat(r7.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 65: add r7.xyz, cb1[38].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG1.x), asuint(_MaskToonColorG1.y), asuint(_MaskToonColorG1.z), asuint(_MaskToonColorG1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 66: mad r3.xyw, r3.yyyy, r7.xyxz, l(0x3f800000, 0x3f800000, 0x00000000, 0x3f800000)
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r7.xyxz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x3f800000u)));
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 67: mul r3.xyw, r3.xyxw, r6.xyxz
    arithmetic = asfloat(r3.xyxw) * asfloat(r6.xyxz);
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 68: add r6.xyz, cb1[39].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorG2.x), asuint(_MaskToonColorG2.y), asuint(_MaskToonColorG2.z), asuint(_MaskToonColorG2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 69: mad r6.xyz, r2.yyyy, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 70: mul r3.xyw, r3.xyxw, r6.xyxz
    arithmetic = asfloat(r3.xyxw) * asfloat(r6.xyxz);
    r3.xyw = asuint(arithmetic).xyw;
    // DXBC 71: add r6.xyz, cb1[40].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB1.x), asuint(_MaskToonColorB1.y), asuint(_MaskToonColorB1.z), asuint(_MaskToonColorB1.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 72: mad r6.xyz, r3.zzzz, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.zzzz), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 73: mul r3.xyz, r3.xywx, r6.xyzx
    arithmetic = asfloat(r3.xywx) * asfloat(r6.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r6.xyz, cb1[41].xyzx, l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = asfloat(uint4(asuint(_MaskToonColorB2.x), asuint(_MaskToonColorB2.y), asuint(_MaskToonColorB2.z), asuint(_MaskToonColorB2.x))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mad r2.xyz, r2.zzzz, r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r2.zzzz), asfloat(r6.xyzx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 76: mul r2.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mul r2.xyz, r2.xyzx, cb0[7].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z), asuint(_MainLightColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mul r2.xyz, r2.xyzx, cb0[146].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_GlobalToonColor.x), asuint(_GlobalToonColor.y), asuint(_GlobalToonColor.z), asuint(_GlobalToonColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: add r1.w, -v3.w, l(0x3f800000)
    arithmetic = asfloat((v3.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 80: mul r1.w, r1.w, cb1[27].w
    arithmetic = asfloat(r1.wwww) * asfloat(uint4(asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower), asuint(_VertexColorToonPower)));
    r1.w = asuint(arithmetic).w;
    // DXBC 81: min r2.w, r2.w, l(0x00000000)
    arithmetic = min(asfloat(r2.wwww), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.w = asuint(arithmetic).w;
    // DXBC 82: add r2.w, r2.w, l(0x3f000000)
    arithmetic = asfloat(r2.wwww) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r2.w = asuint(arithmetic).w;
    // DXBC 83: dp2 r1.w, r1.wwww, r2.wwww
    arithmetic = (dot((asfloat(r1.wwww)).xy, (asfloat(r2.wwww)).xy)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 84: add r1.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.w = asuint(arithmetic).w;
    // DXBC 85: ge r2.w, l(0x3f000000), cb1[6].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w), asuint(_ToonBrightColor.w)))) * 0xffffffffu)).w;
    // DXBC 86: and r3.x, r2.w, l(0x3f800000)
    r3.x = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 87: mul r3.x, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 88: add r3.yzw, cb1[6].xxyz, l(0x00000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z))) + asfloat(uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 89: mad r3.xyz, r3.xxxx, r3.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r3.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 90: movc r6.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[6].xyzx
    r6.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonBrightColor.x), asuint(_ToonBrightColor.y), asuint(_ToonBrightColor.z), asuint(_ToonBrightColor.x)))).xyz;
    // DXBC 91: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r1.xyz, r1.xyzx, r3.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r3.xyzx), asfloat(r6.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 93: ge r2.w, l(0x3f000000), cb1[7].w
    r2.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(uint4(asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w), asuint(_ToonDarkColor.w)))) * 0xffffffffu)).w;
    // DXBC 94: and r3.x, r2.w, l(0x3f800000)
    r3.x = ((r2.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 95: mul r3.x, r1.w, r3.x
    arithmetic = asfloat(r1.wwww) * asfloat(r3.xxxx);
    r3.x = asuint(arithmetic).x;
    // DXBC 96: add r3.yzw, cb1[7].xxyz, l(0x00000000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z))) + asfloat(uint4(0x00000000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r3.yzw = asuint(arithmetic).yzw;
    // DXBC 97: mad r3.xyz, r3.xxxx, r3.yzwy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r3.yzwy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 98: movc r6.xyz, r2.wwww, l(0x00000000,0x00000000,0x00000000,0x00000000), cb1[7].xyzx
    r6.xyz = (LiveModelSelect(r2.wwww, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(asuint(_ToonDarkColor.x), asuint(_ToonDarkColor.y), asuint(_ToonDarkColor.z), asuint(_ToonDarkColor.x)))).xyz;
    // DXBC 99: mul r6.xyz, r1.wwww, r6.xyzx
    arithmetic = asfloat(r1.wwww) * asfloat(r6.xyzx);
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mad r2.xyz, r2.xyzx, r3.xyzx, r6.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(r3.xyzx), asfloat(r6.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 101: add r2.xyz, -r1.xyzx, r2.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 102: mad r1.xyz, r0.xxxx, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 103: sample_b r2.xyzw, v1.xyxx, t5.xyzw, s5, cb0[5].x
    arithmetic = _DirtTex.SampleBias(sampler_DirtTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 104: mul r2.xyz, r2.xyzx, cb1[19].xxxx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale), asuint(_DirtScale)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 105: dp3 r1.w, r2.xyzx, cb1[18].xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(uint4(asuint(_DirtRate.x), asuint(_DirtRate.y), asuint(_DirtRate.z), asuint(_DirtRate.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 106: ge r2.x, l(0x80000000), cb1[10].w
    r2.x = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)))) * 0xffffffffu)).x;
    // DXBC 107: mov r3.x, cb0[64].x
    r3.x = (uint4(asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]), asuint(unity_MatrixV[0][0]))).x;
    // DXBC 108: mov r3.y, cb0[65].x
    r3.y = (uint4(asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]), asuint(unity_MatrixV[0][1]))).y;
    // DXBC 109: mov r3.z, cb0[66].x
    r3.z = (uint4(asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]), asuint(unity_MatrixV[0][2]))).z;
    // DXBC 110: ge r2.y, l(0x80000000), cb1[11].x
    r2.y = ((uint4(asfloat(uint4(0x80000000u, 0x80000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)))) * 0xffffffffu)).y;
    // DXBC 111: movc r2.xy, r2.xyxx, l(0x3f800000,0x3f800000,0x00000000,0x00000000), l(0xbf800000,0xbf800000,0x00000000,0x00000000)
    r2.xy = (LiveModelSelect(r2.xyxx, uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0xbf800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 112: mov r6.x, cb0[64].y
    r6.x = (uint4(asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]), asuint(unity_MatrixV[1][0]))).x;
    // DXBC 113: mov r6.y, cb0[65].y
    r6.y = (uint4(asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]), asuint(unity_MatrixV[1][1]))).y;
    // DXBC 114: mov r6.z, cb0[66].y
    r6.z = (uint4(asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]), asuint(unity_MatrixV[1][2]))).z;
    // DXBC 115: mad r2.xzw, r3.xxyz, r2.xxxx, -r4.xxyz
    arithmetic = mad(asfloat(r3.xxyz), asfloat(r2.xxxx), asfloat((r4.xxyz ^ 0x80000000u)));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 116: mad r2.xzw, |cb1[10].wwww|, r2.xxzw, r4.xxyz
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset), asuint(_RimHorizonOffset)) & 0x7fffffffu)), asfloat(r2.xxzw), asfloat(r4.xxyz));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 117: mad r7.xyz, r6.xyzx, r2.yyyy, -r2.xzwx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r2.yyyy), asfloat((r2.xzwx ^ 0x80000000u)));
    r7.xyz = asuint(arithmetic).xyz;
    // DXBC 118: mad r2.xyz, |cb1[11].xxxx|, r7.xyzx, r2.xzwx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset), asuint(_RimVerticalOffset)) & 0x7fffffffu)), asfloat(r7.xyzx), asfloat(r2.xzwx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 119: dp3 r2.x, r2.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 120: add r2.y, -cb1[8].y, cb1[8].x
    arithmetic = asfloat((uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep), asuint(_RimStep), asuint(_RimStep), asuint(_RimStep)));
    r2.y = asuint(arithmetic).y;
    // DXBC 121: add r2.y, -r2.x, r2.y
    arithmetic = asfloat((r2.xxxx ^ 0x80000000u)) + asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 122: div r2.y, r2.y, cb1[8].y
    arithmetic = asfloat(r2.yyyy) / asfloat(uint4(asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather), asuint(_RimFeather)));
    r2.y = asuint(arithmetic).y;
    // DXBC 123: add_sat r2.y, r2.y, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 124: mul r2.y, r2.y, r2.y
    arithmetic = asfloat(r2.yyyy) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 125: mul r2.y, r2.y, r2.y
    arithmetic = asfloat(r2.yyyy) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 126: mul r2.y, r2.y, cb1[9].w
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.y = asuint(arithmetic).y;
    // DXBC 127: mul r2.y, r0.w, r2.y
    arithmetic = asfloat(r0.wwww) * asfloat(r2.yyyy);
    r2.y = asuint(arithmetic).y;
    // DXBC 128: ge r2.zw, l(0x00000000, 0x00000000, 0x80000000, 0x80000000), cb1[13].yyyz
    r2.zw = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x80000000u, 0x80000000u)) >= asfloat(uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimVerticalOffset2)))) * 0xffffffffu)).zw;
    // DXBC 129: movc r2.zw, r2.zzzw, l(0x00000000,0x00000000,0x3f800000,0x3f800000), l(0x00000000,0x00000000,0xbf800000,0xbf800000)
    r2.zw = (LiveModelSelect(r2.zzzw, uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u), uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0xbf800000u))).zw;
    // DXBC 130: mad r3.xyz, r3.xyzx, r2.zzzz, -r4.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r2.zzzz), asfloat((r4.xyzx ^ 0x80000000u)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 131: mad r3.xyz, |cb1[13].yyyy|, r3.xyzx, r4.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2), asuint(_RimHorizonOffset2)) & 0x7fffffffu)), asfloat(r3.xyzx), asfloat(r4.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 132: mad r6.xyz, r6.xyzx, r2.wwww, -r3.xyzx
    arithmetic = mad(asfloat(r6.xyzx), asfloat(r2.wwww), asfloat((r3.xyzx ^ 0x80000000u)));
    r6.xyz = asuint(arithmetic).xyz;
    // DXBC 133: mad r3.xyz, |cb1[13].zzzz|, r6.xyzx, r3.xyzx
    arithmetic = mad(asfloat((uint4(asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2), asuint(_RimVerticalOffset2)) & 0x7fffffffu)), asfloat(r6.xyzx), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 134: dp3 r2.z, r3.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 135: add r2.w, -cb1[11].z, cb1[11].y
    arithmetic = asfloat((uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2), asuint(_RimStep2)));
    r2.w = asuint(arithmetic).w;
    // DXBC 136: add r2.z, -r2.z, r2.w
    arithmetic = asfloat((r2.zzzz ^ 0x80000000u)) + asfloat(r2.wwww);
    r2.z = asuint(arithmetic).z;
    // DXBC 137: div r2.z, r2.z, cb1[11].z
    arithmetic = asfloat(r2.zzzz) / asfloat(uint4(asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2), asuint(_RimFeather2)));
    r2.z = asuint(arithmetic).z;
    // DXBC 138: add_sat r2.z, r2.z, l(0x3f800000)
    arithmetic = saturate(asfloat(r2.zzzz) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 139: mul r2.z, r2.z, r2.z
    arithmetic = asfloat(r2.zzzz) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 140: mul r2.z, r2.z, r2.z
    arithmetic = asfloat(r2.zzzz) * asfloat(r2.zzzz);
    r2.z = asuint(arithmetic).z;
    // DXBC 141: mul r2.z, r2.z, cb1[9].w
    arithmetic = asfloat(r2.zzzz) * asfloat(uint4(asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w), asuint(_RimColor.w)));
    r2.z = asuint(arithmetic).z;
    // DXBC 142: mul r0.w, r0.w, r2.z
    arithmetic = asfloat(r0.wwww) * asfloat(r2.zzzz);
    r0.w = asuint(arithmetic).w;
    // DXBC 143: mad r2.z, cb1[3].x, l(0x41200000), l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower), asuint(_SpecularPower))), asfloat(uint4(0x41200000u, 0x41200000u, 0x41200000u, 0x41200000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 144: max r2.xz, r2.xxzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r2.xxzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.xz = asuint(arithmetic).xz;
    // DXBC 145: log r2.x, r2.x
    arithmetic = log2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 146: mul r2.x, r2.x, r2.z
    arithmetic = asfloat(r2.xxxx) * asfloat(r2.zzzz);
    r2.x = asuint(arithmetic).x;
    // DXBC 147: exp r2.x, r2.x
    arithmetic = exp2(asfloat(r2.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 148: min r2.x, r2.x, l(0x3f800000)
    arithmetic = min(asfloat(r2.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 149: mul r0.y, r0.y, r2.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 150: mul r2.xzw, cb0[7].xxyz, cb1[2].xxyz
    arithmetic = asfloat(uint4(asuint(_MainLightColor.x), asuint(_MainLightColor.x), asuint(_MainLightColor.y), asuint(_MainLightColor.z))) * asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z)));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 151: mul r2.xzw, r0.yyyy, r2.xxzw
    arithmetic = asfloat(r0.yyyy) * asfloat(r2.xxzw);
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 152: max r2.xzw, r2.xxzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r2.xxzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 153: add r1.xyz, r1.xyzx, r2.xzwx
    arithmetic = asfloat(r1.xyzx) + asfloat(r2.xzwx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 154: add r2.xzw, -cb0[151].xxyz, cb0[153].xxyz
    arithmetic = asfloat((uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z)) ^ 0x80000000u)) + asfloat(uint4(asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.x), asuint(_GlobalDirtToonColor.y), asuint(_GlobalDirtToonColor.z)));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 155: mad r2.xzw, r0.xxxx, r2.xxzw, cb0[151].xxyz
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xxzw), asfloat(uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z))));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 156: add r2.xzw, -r1.xxyz, r2.xxzw
    arithmetic = asfloat((r1.xxyz ^ 0x80000000u)) + asfloat(r2.xxzw);
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 157: mad r1.xyz, r1.wwww, r2.xzwx, r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xzwx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 158: add r0.xy, v6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 159: mul r0.xy, r0.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 160: sample_b r3.xyzw, r0.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = _EnvMap.SampleBias(sampler_EnvMap, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 161: mul r2.xzw, r1.xxyz, r3.xxyz
    arithmetic = asfloat(r1.xxyz) * asfloat(r3.xxyz);
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 162: mul r0.x, r0.z, cb1[3].y
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate), asuint(_EnvRate)));
    r0.x = asuint(arithmetic).x;
    // DXBC 163: mad r2.xzw, r2.xxzw, cb1[3].zzzz, -r1.xxyz
    arithmetic = mad(asfloat(r2.xxzw), asfloat(uint4(asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias), asuint(_EnvBias))), asfloat((r1.xxyz ^ 0x80000000u)));
    r2.xzw = asuint(arithmetic).xzw;
    // DXBC 164: mad r0.xyz, r0.xxxx, r2.xzwx, r1.xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xzwx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 165: add r1.xyz, -cb1[2].xyzx, cb1[9].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor.x), asuint(_RimColor.y), asuint(_RimColor.z), asuint(_RimColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 166: mad r1.xyz, cb1[10].yyyy, r1.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate), asuint(_RimSpecRate))), asfloat(r1.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 167: dp3 r2.x, r5.xyzx, v4.xyzx
    arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 168: max r2.x, r2.x, l(0x00000000)
    arithmetic = max(asfloat(r2.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 169: mul r1.xyz, r2.yyyy, r1.xyzx
    arithmetic = asfloat(r2.yyyy) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 170: add r2.y, r2.x, cb1[10].x
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow), asuint(_RimShadow)));
    r2.y = asuint(arithmetic).y;
    // DXBC 171: add r2.y, r2.y, cb1[10].z
    arithmetic = asfloat(r2.yyyy) + asfloat(uint4(asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate), asuint(_RimShadowRate)));
    r2.y = asuint(arithmetic).y;
    // DXBC 172: mul r1.xyz, r1.xyzx, r2.yyyy
    arithmetic = asfloat(r1.xyzx) * asfloat(r2.yyyy);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 173: mul r2.yz, r1.xxyx, cb0[149].xxyx
    arithmetic = asfloat(r1.xxyx) * asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.x)));
    r2.yz = asuint(arithmetic).yz;
    // DXBC 174: mad r0.xyz, r1.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 175: add r3.xyz, -cb1[2].xyzx, cb1[12].xyzx
    arithmetic = asfloat((uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(_RimColor2.x), asuint(_RimColor2.y), asuint(_RimColor2.z), asuint(_RimColor2.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 176: mad r3.xyz, cb1[13].xxxx, r3.xyzx, cb1[2].xyzx
    arithmetic = mad(asfloat(uint4(asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2), asuint(_RimSpecRate2))), asfloat(r3.xyzx), asfloat(uint4(asuint(_SpecularColor.x), asuint(_SpecularColor.y), asuint(_SpecularColor.z), asuint(_SpecularColor.x))));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 177: mul r3.xyz, r0.wwww, r3.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 178: add r0.w, r2.x, cb1[13].w
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2), asuint(_RimShadowRate2)));
    r0.w = asuint(arithmetic).w;
    // DXBC 179: mul r3.xyz, r0.wwww, r3.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r3.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 180: mad r0.xyz, r3.xyzx, cb0[149].xyzx, r0.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(uint4(asuint(_GlobalRimColor.x), asuint(_GlobalRimColor.y), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.x))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 181: add r0.w, r2.z, r2.y
    arithmetic = asfloat(r2.zzzz) + asfloat(r2.yyyy);
    r0.w = asuint(arithmetic).w;
    // DXBC 182: mad r0.w, r1.z, cb0[149].z, r0.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z), asuint(_GlobalRimColor.z))), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 183: ge r0.w, l(0x3727c5ac), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu)) >= asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 184: movc r1.xyz, r0.wwww, cb0[151].xyzx, cb0[152].xyzx
    r1.xyz = (LiveModelSelect(r0.wwww, uint4(asuint(_GlobalDirtColor.x), asuint(_GlobalDirtColor.y), asuint(_GlobalDirtColor.z), asuint(_GlobalDirtColor.x)), uint4(asuint(_GlobalDirtRimSpecularColor.x), asuint(_GlobalDirtRimSpecularColor.y), asuint(_GlobalDirtRimSpecularColor.z), asuint(_GlobalDirtRimSpecularColor.x)))).xyz;
    // DXBC 185: add r1.xyz, -r0.xyzx, r1.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 186: mad r0.xyz, r1.wwww, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 187: mul r1.xyz, cb1[15].xyzx, cb1[20].xyzx
    arithmetic = asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x))) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 188: add r0.w, -r1.w, l(0x3f800000)
    arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 189: sample_b r2.xyzw, v1.xyxx, t6.xyzw, s6, cb0[5].x
    arithmetic = _EmissiveTex.SampleBias(sampler_EmissiveTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 190: mul r2.xyz, r2.xyzx, cb1[22].xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(_EmissiveColor.x), asuint(_EmissiveColor.y), asuint(_EmissiveColor.z), asuint(_EmissiveColor.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 191: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 192: mad r0.xyz, r0.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 193: add r1.xyz, r0.xyzx, v8.xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(v8.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 194: mad r2.xyz, r0.xyzx, v8.xyzx, r0.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(v8.xyzx), asfloat(r0.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 195: add r3.xyz, -r0.xyzx, v8.xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(v8.xyzx);
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 196: mad r0.xyz, v8.wwww, r3.xyzx, r0.xyzx
    arithmetic = mad(asfloat(v8.wwww), asfloat(r3.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 197: ge r3.xy, cb1[28].wwww, l(0x3fc00000, 0x3f000000, 0x00000000, 0x00000000)
    r3.xy = ((uint4(asfloat(uint4(asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w), asuint(_HightLightParam.w))) >= asfloat(uint4(0x3fc00000u, 0x3f000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 198: and r3.xy, r3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r3.xy = ((r3.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 199: add r0.xyz, -r2.xyzx, r0.xyzx
    arithmetic = asfloat((r2.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 200: mad r0.xyz, r3.xxxx, r0.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xxxx), asfloat(r0.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 201: add r0.xyz, -r1.xyzx, r0.xyzx
    arithmetic = asfloat((r1.xyzx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 202: mad r0.xyz, r3.yyyy, r0.xyzx, r1.xyzx
    arithmetic = mad(asfloat(r3.yyyy), asfloat(r0.xyzx), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 203: add r0.xyz, r0.xyzx, -cb0[139].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 204: mad r0.xyz, v1.zzzz, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(v1.zzzz), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 205: add r1.xyz, -r0.xyzx, cb1[15].xyzx
    arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_CharaColor.x), asuint(_CharaColor.y), asuint(_CharaColor.z), asuint(_CharaColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 206: mad r0.xyz, cb1[16].xxxx, r1.xyzx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette), asuint(_Silhouette))), asfloat(r1.xyzx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 207: dp3 r0.w, r0.xyzx, l(0x3e59999a, 0x3f372474, 0x3d93a92a, 0x00000000)
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(uint4(0x3e59999au, 0x3f372474u, 0x3d93a92au, 0x00000000u))).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 208: add r1.x, -cb1[16].y, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 209: mul r0.xyz, r0.xyzx, cb1[16].yyyy
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_Saturation), asuint(_Saturation), asuint(_Saturation), asuint(_Saturation)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 210: mad r0.xyz, r0.wwww, r1.xxxx, r0.xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 211: mul r0.w, cb1[46].y, cb1[52].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 212: dp3 r1.x, cb1[45].yzwy, cb1[45].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 213: rsq r1.x, r1.x
    arithmetic = rsqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 214: mul r1.xyz, r1.xxxx, cb1[45].yzwy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 215: dp3 r1.x, v5.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 216: add r1.x, r1.x, l(0x3f800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 217: mul r1.x, r1.x, l(0x3f000000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 218: mul r0.w, r0.w, l(0x40400000)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 219: mad r0.w, r1.x, cb1[46].x, r0.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 220: frc r0.w, r0.w
    arithmetic = frac(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 221: ge r0.w, l(0x3f000000), r0.w
    r0.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.wwww)) * 0xffffffffu)).w;
    // DXBC 222: and r0.w, r0.w, l(0x3f266666)
    r0.w = ((r0.wwww & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).w;
    // DXBC 223: dp3_sat r1.y, r4.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r4.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r1.y = asuint(arithmetic).y;
    // DXBC 224: add r1.y, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 225: log r1.y, r1.y
    arithmetic = log2(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 226: mul r1.y, r1.y, cb1[46].z
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r1.y = asuint(arithmetic).y;
    // DXBC 227: exp r1.y, r1.y
    arithmetic = exp2(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 228: mul r1.y, r1.y, cb1[46].w
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r1.y = asuint(arithmetic).y;
    // DXBC 229: mul r1.z, cb1[52].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.z = asuint(arithmetic).z;
    // DXBC 230: mad r2.xy, cb1[52].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 231: sample_b r2.xyzw, r2.xyxx, t8.xyzw, s8, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 232: mul r1.z, r1.z, cb1[47].z
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r1.z = asuint(arithmetic).z;
    // DXBC 233: mad r1.x, r1.x, cb1[47].y, -r1.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r1.zzzz ^ 0x80000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 234: frc r1.x, r1.x
    arithmetic = frac(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 235: mul r3.xyz, r1.yyyy, cb1[50].xyzx
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(_HologramRimColor.x), asuint(_HologramRimColor.y), asuint(_HologramRimColor.z), asuint(_HologramRimColor.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 236: mad r3.xyz, cb1[49].xyzx, cb1[48].zzzz, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_HologramBaseColor.x), asuint(_HologramBaseColor.y), asuint(_HologramBaseColor.z), asuint(_HologramBaseColor.x))), asfloat(uint4(asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission), asuint(_HologramEmission))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 237: mul r0.xyz, r0.xyzx, r3.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r3.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 238: mad r0.xyz, r1.xxxx, cb1[51].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 239: mad r0.xyz, r2.xyzx, cb1[47].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain))), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 240: mul o0.xyz, r0.xyzx, cb1[45].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 241: add r0.x, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) + asfloat(r1.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 242: mul r0.x, r1.y, r0.x
    arithmetic = asfloat(r1.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 243: mad o0.w, cb1[48].w, r0.w, r0.x
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.wwww), asfloat(r0.xxxx));
    o0.w = asuint(arithmetic).w;
    // DXBC 244: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 5
// Native vertex blob 24, parameter blob 23, DXBC SHA256 d29df009e27b04e1b7824b7ebb3f6d0dc7203ca5c87ca1424e144fa04ee090f3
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
    uint4 r3 = 0u;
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
    // DXBC 10: mul r0.x, r0.x, cb2[45].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity), asuint(_GlitchIntensity)));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: mad r0.y, cb2[49].x, cb2[44].w, l(0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 12: dp2 r0.y, r0.yyyy, l(0x414fd639, 0x425cee98, 0x00000000, 0x00000000)
    arithmetic = (dot((asfloat(r0.yyyy)).xy, (asfloat(uint4(0x414fd639u, 0x425cee98u, 0x00000000u, 0x00000000u))).xy)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 13: sincos r0.y, null, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.y = asuint(sineValue).y;
    // DXBC 14: mul r0.y, r0.y, l(0x4925bf99)
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0x4925bf99u, 0x4925bf99u, 0x4925bf99u, 0x4925bf99u));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: mul r1.xyz, cb0[68].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]), asuint(unity_MatrixInvV[1][0]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mad r1.xyz, cb1[4].xyzx, cb0[68].xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]), asuint(unity_MatrixInvV[0][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mad r1.xyz, cb1[6].xyzx, cb0[68].zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]), asuint(unity_MatrixInvV[2][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mad r1.xyz, cb1[7].xyzx, cb0[68].wwww, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]), asuint(unity_MatrixInvV[3][0]))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 20: dp3 r1.y, r1.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 21: mul r2.xyz, cb0[70].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]), asuint(unity_MatrixInvV[1][2]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 22: mad r2.xyz, cb1[4].xyzx, cb0[70].xxxx, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]), asuint(unity_MatrixInvV[0][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mad r2.xyz, cb1[6].xyzx, cb0[70].zzzz, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]), asuint(unity_MatrixInvV[2][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 24: mad r2.xyz, cb1[7].xyzx, cb0[70].wwww, r2.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]), asuint(unity_MatrixInvV[3][2]))), asfloat(r2.xyzx));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 25: dp3 r1.z, r2.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 26: mov r2.x, cb0[60].x
    r2.x = (uint4(asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]), asuint(glstate_matrix_projection[0][0]))).x;
    // DXBC 27: mov r2.y, cb0[62].x
    r2.y = (uint4(asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]), asuint(glstate_matrix_projection[0][2]))).y;
    // DXBC 28: mov r2.z, cb0[63].x
    r2.z = (uint4(asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]), asuint(glstate_matrix_projection[0][3]))).z;
    // DXBC 29: mov r1.w, l(0x3f800000)
    r1.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 30: dp3 r2.y, r2.xyzx, r1.yzwy
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 31: mul r3.xyz, cb0[69].yyyy, cb1[5].xyzx
    arithmetic = asfloat(uint4(asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]), asuint(unity_MatrixInvV[1][1]))) * asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mad r3.xyz, cb1[4].xyzx, cb0[69].xxxx, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0]))), asfloat(uint4(asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]), asuint(unity_MatrixInvV[0][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 33: mad r3.xyz, cb1[6].xyzx, cb0[69].zzzz, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2]))), asfloat(uint4(asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]), asuint(unity_MatrixInvV[2][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 34: mad r3.xyz, cb1[7].xyzx, cb0[69].wwww, r3.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_WorldToObject[0][3]), asuint(unity_WorldToObject[1][3]), asuint(unity_WorldToObject[2][3]), asuint(unity_WorldToObject[0][3]))), asfloat(uint4(asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]), asuint(unity_MatrixInvV[3][1]))), asfloat(r3.xyzx));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 35: dp3 r1.x, r3.xyzx, v2.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(v2.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 36: mov r3.x, cb0[61].y
    r3.x = (uint4(asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]), asuint(glstate_matrix_projection[1][1]))).x;
    // DXBC 37: mov r3.y, cb0[62].y
    r3.y = (uint4(asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]), asuint(glstate_matrix_projection[1][2]))).y;
    // DXBC 38: mov r3.z, cb0[63].y
    r3.z = (uint4(asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]), asuint(glstate_matrix_projection[1][3]))).z;
    // DXBC 39: dp3 r2.z, r3.xyzx, r1.xzwx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r1.xzwx)).xyz)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 40: mad r0.z, cb0[144].w, l(0x3f000000), l(0x3f400000)
    arithmetic = mad(asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 41: mul r0.zw, r0.zzzz, r2.yyyz
    arithmetic = asfloat(r0.zzzz) * asfloat(r2.yyyz);
    r0.zw = asuint(arithmetic).zw;
    // DXBC 42: mul r1.x, cb0[144].y, l(0x3b378034)
    arithmetic = asfloat(uint4(asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth), asuint(_GlobalOutlineWidth))) * asfloat(uint4(0x3b378034u, 0x3b378034u, 0x3b378034u, 0x3b378034u));
    r1.x = asuint(arithmetic).x;
    // DXBC 43: mul r1.x, r1.x, v3.x
    arithmetic = asfloat(r1.xxxx) * asfloat(v3.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 44: mul r1.x, r1.x, cb2[39].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth), asuint(_OutlineWidth)));
    r1.x = asuint(arithmetic).x;
    // DXBC 45: mul r1.yzw, v0.yyyy, cb1[1].xxyz
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1])));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 46: mad r1.yzw, cb1[0].xxyz, v0.xxxx, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]))), asfloat(v0.xxxx), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 47: mad r1.yzw, cb1[2].xxyz, v0.zzzz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]))), asfloat(v0.zzzz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 48: add r1.yzw, r1.yyzw, cb1[3].xxyz
    arithmetic = asfloat(r1.yyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3])));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 49: mul r2.xyzw, r1.zzzz, cb0[77].xyzw
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 50: mad r2.xyzw, cb0[76].xyzw, r1.yyyy, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.yyyy), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 51: mad r2.xyzw, cb0[78].xyzw, r1.wwww, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.wwww), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 52: add r2.xyzw, r2.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 53: mad r1.yz, r0.zzwz, r1.xxxx, r2.xxyx
    arithmetic = mad(asfloat(r0.zzwz), asfloat(r1.xxxx), asfloat(r2.xxyx));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 54: mad r0.z, cb2[49].x, l(0x3dcccccd), r1.z
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r1.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 55: sincos r0.z, null, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.z = asuint(sineValue).z;
    // DXBC 56: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 57: ge r0.z, r0.z, l(0x3f000000)
    r0.z = ((uint4(asfloat(r0.zzzz) >= asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u))) * 0xffffffffu)).z;
    // DXBC 58: mul r0.w, cb2[44].w, cb2[49].x
    arithmetic = asfloat(uint4(asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed), asuint(_GlitchSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.w = asuint(arithmetic).w;
    // DXBC 59: mul r0.w, r0.w, l(0x3ccccccd)
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu, 0x3ccccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 60: sincos r0.w, null, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r0.w = asuint(sineValue).w;
    // DXBC 61: mul r0.y, r0.w, r0.y
    arithmetic = asfloat(r0.wwww) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 62: ge r0.w, r0.w, l(0x3f7d70a4)
    r0.w = ((uint4(asfloat(r0.wwww) >= asfloat(uint4(0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u, 0x3f7d70a4u))) * 0xffffffffu)).w;
    // DXBC 63: and r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
    r0.zw = ((r0.zzzw & uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u))).zw;
    // DXBC 64: mad r0.y, r0.z, r0.w, r0.y
    arithmetic = mad(asfloat(r0.zzzz), asfloat(r0.wwww), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 65: mad r1.x, r0.x, r0.y, r1.y
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yyyy), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 66: add r0.x, -v3.y, l(0x3f800000)
    arithmetic = asfloat((v3.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 67: mul r0.x, r0.x, cb0[144].w
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov), asuint(_GlobalCameraFov)));
    r0.x = asuint(arithmetic).x;
    // DXBC 68: mul r0.x, r0.x, cb0[144].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset), asuint(_GlobalOutlineOffset)));
    r0.x = asuint(arithmetic).x;
    // DXBC 69: mad r1.w, -r0.x, l(0x3c99999a), r2.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(0x3c99999au, 0x3c99999au, 0x3c99999au, 0x3c99999au)), asfloat(r2.zzzz));
    r1.w = asuint(arithmetic).w;
    // DXBC 70: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 71: mul r0.xyz, r1.xzwx, cb2[48].zzzz
    arithmetic = asfloat(r1.xzwx) * asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 72: round_ne r0.xyz, r0.xyzx
    arithmetic = round(asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 73: div r0.xyz, r0.xyzx, cb2[48].zzzz
    arithmetic = asfloat(r0.xyzx) / asfloat(uint4(asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness), asuint(_HologramVoxelSmoothness)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 74: add r0.xyz, -r1.xzwx, r0.xyzx
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 75: mul r0.w, cb2[48].y, cb2[48].w
    arithmetic = asfloat(uint4(asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable), asuint(_HologramVoxelEnable))) * asfloat(uint4(asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity), asuint(_HologramVoxelIntensity)));
    r0.w = asuint(arithmetic).w;
    // DXBC 76: mad o0.xyz, r0.wwww, r0.xyzx, r1.xzwx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(r1.xzwx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 78: mov o1.zw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).zw;
    // DXBC 79: mov o2.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 80: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 81: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 82: mov o5.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o5.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 83: mov o6.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o6.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 84: mov o7.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o7.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 85: mov o8.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o8.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 6
// Native fragment blob 26, parameter blob 25, DXBC SHA256 f5beeb2206f0d4eace5b6789c0460621d71175b8eb8a70961ded7042db68d349
float4 LiveModelFragment(LiveModelVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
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
    // DXBC 3: mul r0.x, cb1[43].y, cb1[49].x
    arithmetic = asfloat(uint4(asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed), asuint(_ScanSpeed))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: dp3 r0.y, cb1[42].yzwy, cb1[42].yzwy
    arithmetic = (dot((asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz, (asfloat(uint4(asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z), asuint(_Direction.x)))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 5: rsq r0.y, r0.y
    arithmetic = rsqrt(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 6: mul r0.yzw, r0.yyyy, cb1[42].yyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_Direction.x), asuint(_Direction.x), asuint(_Direction.y), asuint(_Direction.z)));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 7: dp3 r0.y, v5.xyzx, r0.yzwy
    arithmetic = (dot((asfloat(v5.xyzx)).xyz, (asfloat(r0.yzwy)).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 8: add r0.y, r0.y, l(0x3f800000)
    arithmetic = asfloat(r0.yyyy) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mul r0.xy, r0.xyxx, l(0x40400000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(0x40400000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 10: mad r0.x, r0.y, cb1[43].x, r0.x
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling), asuint(_ScanTiling))), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 11: frc r0.x, r0.x
    arithmetic = frac(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 12: ge r0.x, l(0x3f000000), r0.x
    r0.x = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 13: and r0.x, r0.x, l(0x3f266666)
    r0.x = ((r0.xxxx & uint4(0x3f266666u, 0x3f266666u, 0x3f266666u, 0x3f266666u))).x;
    // DXBC 14: add r1.xyz, -v5.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v5.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: dp3 r0.z, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 16: rsq r0.z, r0.z
    arithmetic = rsqrt(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: mul r1.xyz, r0.zzzz, r1.xyzx
    arithmetic = asfloat(r0.zzzz) * asfloat(r1.xyzx);
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: dp3_sat r0.z, r1.xyzx, v4.xyzx
    arithmetic = saturate((dot((asfloat(r1.xyzx)).xyz, (asfloat(v4.xyzx)).xyz)).xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 19: add r0.z, -r0.z, l(0x3f800000)
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: log r0.z, r0.z
    arithmetic = log2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 21: mul r0.z, r0.z, cb1[43].z
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower), asuint(_RimHoloPower)));
    r0.z = asuint(arithmetic).z;
    // DXBC 22: exp r0.z, r0.z
    arithmetic = exp2(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 23: mul r0.z, r0.z, cb1[43].w
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity), asuint(_RimHoloIntensity)));
    r0.z = asuint(arithmetic).z;
    // DXBC 24: mul r0.w, cb1[49].x, l(0x3d4ccccd)
    arithmetic = asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r0.w = asuint(arithmetic).w;
    // DXBC 25: mad r1.xy, cb1[49].xxxx, l(0x3d4ccccd, 0x3f800000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime))), asfloat(uint4(0x3d4ccccdu, 0x3f800000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _HologramNoiseTex.SampleBias(sampler_HologramNoiseTex, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul r1.xyz, r1.xyzx, cb1[44].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_Grain), asuint(_Grain), asuint(_Grain), asuint(_Grain)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 28: mul r0.w, r0.w, cb1[44].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed), asuint(_GlowSpeed)));
    r0.w = asuint(arithmetic).w;
    // DXBC 29: mad r0.y, r0.y, cb1[44].y, -r0.w
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling), asuint(_GlowTiling))), asfloat((r0.wwww ^ 0x80000000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 30: frc r0.y, r0.y
    arithmetic = frac(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 31: mad r1.xyz, r0.yyyy, cb1[48].xxxx, r1.xyzx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity), asuint(_HologramGlowIntensity))), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 32: mul o0.xyz, r1.xyzx, cb1[42].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed), asuint(_ColorFlickerSpeed)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 33: add r0.y, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) + asfloat(r0.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 34: mul r0.y, r0.z, r0.y
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 35: mad o0.w, cb1[45].w, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha), asuint(_HologramAlpha))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    o0.w = asuint(arithmetic).w;
    // DXBC 36: ret
    return asfloat(o0);
}
#endif

#if LIVE_MODEL_VERTEX_PROGRAM == 7
// Native vertex blob 28, parameter blob 27, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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
// Native fragment blob 29, parameter blob 27, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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

#if LIVE_MODEL_VERTEX_PROGRAM == 9
// Native vertex blob 31, parameter blob 30, DXBC SHA256 946129ab8fedad31707b929ce376d594ffaceb5dad32ff9f3f73ae5d2e63b1c8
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
    // DXBC 28: mul r0.z, r0.z, cb2[42].x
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 10
// Native fragment blob 33, parameter blob 32, DXBC SHA256 2e71823b1da449e9cf2460f0a5f3c4111c63b381b0128e196dd8bdf79827387e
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

#if LIVE_MODEL_FRAGMENT_PROGRAM == 11
// Native fragment blob 34, parameter blob 32, DXBC SHA256 2cb14d21815b9e3563258d10fe36666840a686521751a30c2135df0f242c99b7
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
