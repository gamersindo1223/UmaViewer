// Native source: Gallop/3D/Live/Stage/StageDefaultShadowPanel
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultshadowpanel.shader
// Native pathID: 9065594460752996370
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 16, 92
float _AdditionalLightShadowRenderType;
// Native byte offsets: 0
float4 _MainTex_ST;
// Native byte offsets: 80
float3 _ShadowEndColor;
// Native byte offsets: 16
float3 _ShadowFadeCenter;
// Native byte offsets: 32
float3 _ShadowFadeFront;
// Native byte offsets: 48
float4 _ShadowFadeParam;
// Native byte offsets: 64
float3 _ShadowStartColor;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 176
float4 _AdditionalLightsCount;
// Native AdditionalLights byte offsets: 0
float4 _AdditionalLightsPosition[256];
// Native AdditionalLightShadows byte offsets: 24576
float4x4 _AdditionalLightsWorldToLight[256];
// Native AdditionalLightShadows byte offsets: 8192
float4x4 _AdditionalLightsWorldToShadow[256];
// Native AdditionalLightShadows byte offsets: 0
float4 _AdditionalShadowParams[256];
// Native AdditionalLightShadows byte offsets: 4096
float4 _AdditionalShadowSliceUvRanges[256];
// Native AdditionalLightShadows byte offsets: 41024
float4 _AdditionalShadowmapSize;
// Native AdditionalLightShadows byte offsets: 41040
float _CustomLightIndices[8];
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
// Native MainLightShadows byte offsets: 464
float4 _MainLightShadowParams;
// Native MainLightShadows byte offsets: 480
float4 _MainLightShadowmapSize;
// Native MainLightShadows byte offsets: 0
float4x4 _MainLightWorldToShadow[5];
Texture2D<float4> _AdditionalLightsShadowmapTexture;
Texture2D<float4> _LightTexture0;
Texture2D<float4> _MainLightShadowmapTexture;
Texture2D<float4> _MainTex;
SamplerComparisonState sampler_AdditionalLightsShadowmapTexture;
SamplerState sampler_LightTexture0;
SamplerComparisonState sampler_MainLightShadowmapTexture;
SamplerState sampler_MainTex;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 d268df78d85eef0761a3df1f023f16b86d73734b5478f140858a0bdd3b98f3d0
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 7: add o0.xyzw, r1.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 9: mul r1.xyz, r0.yyyy, cb2[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][1]), asuint(_MainLightWorldToShadow[0][1][1]), asuint(_MainLightWorldToShadow[0][2][1]), asuint(_MainLightWorldToShadow[0][0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r1.xyz, cb2[0].xyzx, r0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][0]), asuint(_MainLightWorldToShadow[0][1][0]), asuint(_MainLightWorldToShadow[0][2][0]), asuint(_MainLightWorldToShadow[0][0][0]))), asfloat(r0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mad r1.xyz, cb2[2].xyzx, r0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][2]), asuint(_MainLightWorldToShadow[0][1][2]), asuint(_MainLightWorldToShadow[0][2][2]), asuint(_MainLightWorldToShadow[0][0][2]))), asfloat(r0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 12: mov o3.xyz, r0.xyzx
    o3.xyz = (r0.xyzx).xyz;
    // DXBC 13: add o2.xyz, r1.xyzx, cb2[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][3]), asuint(_MainLightWorldToShadow[0][1][3]), asuint(_MainLightWorldToShadow[0][2][3]), asuint(_MainLightWorldToShadow[0][0][3])));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mov o2.w, l(0x00000000)
    o2.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 15: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord5.xyzw = asfloat(o2).xyzw;
    result.texcoord6.xyz = asfloat(o3).xyz;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 12, parameter blob 5, DXBC SHA256 c1c81933df4029958067b636e4a231426930e41d1d6a007b6ded6f211755d526
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b o0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 2
// Native fragment blob 14, parameter blob 6, DXBC SHA256 f20edab81c62fef9a7283b8f77152bb3f85e5a04bf3aede06217014678a94f82
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ne r1.x, cb1[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 2: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 3: mad r1.xy, v2.xyxx, cb1[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 4: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: mad r1.zw, v2.xxxy, cb1[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v2.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 6: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 7: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 9: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 10: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 11: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 12: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 14: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 16: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 17: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 18: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 22: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 23: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 24: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 25: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 26: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 27: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 28: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 29: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 30: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 31: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 32: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 33: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 35: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: mul r3.xyz, r3.yxzy, cb1[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r4.xyz, r4.xyzx, cb1[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 39: mad r5.xyzw, r1.xyxy, cb1[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 40: mad r1.zw, r1.xxxy, cb1[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 41: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 42: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 43: mad r6.xyzw, r1.xyxy, cb1[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 44: mad r4.xyzw, r1.xyxy, cb1[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r3.xyzw, r1.xyxy, cb1[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 49: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 50: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 51: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 53: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 54: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 55: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 56: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 57: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 58: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 59: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 60: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 61: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 62: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 63: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 64: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 65: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 66: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 67: else
    } else {
        // DXBC 68: sample_c_lz r1.x, v2.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v2.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 69: endif
    }
    // DXBC 70: add r1.y, -cb1[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 71: mad r1.x, r1.x, cb1[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: ge r1.y, l(0x00000000), v2.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v2.zzzz)) * 0xffffffffu)).y;
    // DXBC 73: ge r1.z, v2.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v2.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 74: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 75: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 76: mul o0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 78: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 18, parameter blob 7, DXBC SHA256 8403fa230a06f7b3fbe18b11b1c6591cfcf9e860b14f200c8cbc8567d3204d90
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ne r1.x, cb1[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 2: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 3: mad r1.xy, v2.xyxx, cb1[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 4: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: mad r1.zw, v2.xxxy, cb1[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v2.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 6: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 7: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 9: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 10: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 11: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 12: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 14: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 16: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 17: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 18: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 22: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 23: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 24: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 25: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 26: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 27: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 28: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 29: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 30: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 31: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 32: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 33: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 35: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: mul r3.xyz, r3.yxzy, cb1[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r4.xyz, r4.xyzx, cb1[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 39: mad r5.xyzw, r1.xyxy, cb1[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 40: mad r1.zw, r1.xxxy, cb1[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 41: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 42: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 43: mad r6.xyzw, r1.xyxy, cb1[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 44: mad r4.xyzw, r1.xyxy, cb1[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r3.xyzw, r1.xyxy, cb1[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 49: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 50: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 51: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 53: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 54: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 55: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 56: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 57: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 58: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 59: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 60: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 61: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 62: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 63: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 64: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 65: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 66: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 67: else
    } else {
        // DXBC 68: sample_c_lz r1.x, v2.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v2.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 69: endif
    }
    // DXBC 70: add r1.y, -cb1[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 71: mad r1.x, r1.x, cb1[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: ge r1.y, l(0x00000000), v2.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v2.zzzz)) * 0xffffffffu)).y;
    // DXBC 73: ge r1.z, v2.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v2.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 74: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 75: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 76: add r1.yzw, v3.xxyz, -cb2[1].xxyz
    arithmetic = asfloat(v3.xxyz) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 77: dp3 r2.x, r1.yzwy, cb2[2].xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 78: mad r2.xyz, r2.xxxx, cb2[2].xyzx, -r1.yzwy
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r1.yzw, cb2[3].zzzz, r2.xxyz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xxyz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 80: dp3 r1.y, r1.yzwy, r1.yzwy
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 81: sqrt r1.y, r1.y
    arithmetic = sqrt(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 82: add r1.y, r1.y, -cb2[3].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 83: max r1.z, cb2[3].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.z = asuint(arithmetic).z;
    // DXBC 84: div_sat r1.y, r1.y, r1.z
    arithmetic = saturate(asfloat(r1.yyyy) / asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 85: add r1.z, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 86: add r1.y, -r1.z, r1.y
    arithmetic = asfloat((r1.zzzz ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 87: mad r1.y, cb2[3].w, r1.y, r1.z
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.yyyy), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 88: add r2.xyz, -cb2[4].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mad r2.xyz, r1.xxxx, r2.xyzx, cb2[4].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 90: add r3.xyz, -cb2[5].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r1.xzw, r1.xxxx, r3.xxyz, cb2[5].xxyz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxyz), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z))));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 92: add r1.xzw, -r2.xxyz, r1.xxzw
    arithmetic = asfloat((r2.xxyz ^ 0x80000000u)) + asfloat(r1.xxzw);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 93: mad r1.xzw, r1.yyyy, r1.xxzw, r2.xxyz
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.xxzw), asfloat(r2.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 94: add r2.xyz, -r1.xzwx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r1.xyz, r1.yyyy, r2.xyzx, r1.xzwx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(r1.xzwx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mul o0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 97: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 98: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 4
// Native fragment blob 20, parameter blob 8, DXBC SHA256 a325a31866f8019730c34ddc7559cc4c323cecf66ab14090afbffeed426f328c
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
    uint4 r12 = 0u;
    uint4 r13 = 0u;
    uint4 r14 = 0u;
    uint4 r15 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ne r1.x, cb3[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 2: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 3: mad r1.xy, v2.xyxx, cb3[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 4: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: mad r1.zw, v2.xxxy, cb3[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v2.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 6: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 7: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 9: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 10: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 11: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 12: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 14: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 16: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 17: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 18: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 22: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 23: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 24: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 25: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 26: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 27: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 28: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 29: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 30: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 31: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 32: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 33: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 35: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: mul r3.xyz, r3.yxzy, cb3[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r4.xyz, r4.xyzx, cb3[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 39: mad r5.xyzw, r1.xyxy, cb3[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 40: mad r1.zw, r1.xxxy, cb3[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 41: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 42: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 43: mad r6.xyzw, r1.xyxy, cb3[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 44: mad r4.xyzw, r1.xyxy, cb3[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r3.xyzw, r1.xyxy, cb3[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 49: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 50: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 51: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 53: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 54: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 55: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 56: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 57: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 58: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 59: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 60: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 61: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 62: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 63: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 64: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 65: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 66: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 67: else
    } else {
        // DXBC 68: sample_c_lz r1.x, v2.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v2.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 69: endif
    }
    // DXBC 70: add r1.y, -cb3[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 71: mad r1.x, r1.x, cb3[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: ge r1.y, l(0x00000000), v2.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v2.zzzz)) * 0xffffffffu)).y;
    // DXBC 73: ge r1.z, v2.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v2.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 74: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 75: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 76: add r1.yzw, v3.xxyz, -cb5[1].xxyz
    arithmetic = asfloat(v3.xxyz) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 77: dp3 r2.x, r1.yzwy, cb5[2].xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 78: mad r2.xyz, r2.xxxx, cb5[2].xyzx, -r1.yzwy
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 79: mad r1.yzw, cb5[3].zzzz, r2.xxyz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xxyz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 80: dp3 r1.y, r1.yzwy, r1.yzwy
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 81: sqrt r1.y, r1.y
    arithmetic = sqrt(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 82: add r1.y, r1.y, -cb5[3].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 83: max r1.z, cb5[3].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.z = asuint(arithmetic).z;
    // DXBC 84: div_sat r1.y, r1.y, r1.z
    arithmetic = saturate(asfloat(r1.yyyy) / asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 85: add r1.z, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 86: add r1.y, -r1.z, r1.y
    arithmetic = asfloat((r1.zzzz ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 87: mad r1.y, cb5[3].w, r1.y, r1.z
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.yyyy), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 88: add r2.xyz, -cb5[4].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 89: mad r3.xyz, r1.xxxx, r2.xyzx, cb5[4].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 90: add r4.xyz, -cb5[5].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 91: mad r1.xzw, r1.xxxx, r4.xxyz, cb5[5].xxyz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r4.xxyz), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z))));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 92: add r1.xzw, -r3.xxyz, r1.xxzw
    arithmetic = asfloat((r3.xxyz ^ 0x80000000u)) + asfloat(r1.xxzw);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 93: mad r1.xzw, r1.yyyy, r1.xxzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.xxzw), asfloat(r3.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 94: add r3.xyz, -r1.xzwx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 95: mad r1.xzw, r1.yyyy, r3.xxyz, r1.xxzw
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxyz), asfloat(r1.xxzw));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 96: mul r0.xyz, r0.xyzx, r1.xzwx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 97: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 98: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 99: add r3.xyz, -v3.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v3.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 100: mov r5.x, cb0[64].z
    r5.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 101: mov r5.y, cb0[65].z
    r5.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 102: mov r5.z, cb0[66].z
    r5.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 103: dp3 r1.z, r3.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 104: mad_sat r1.z, r1.z, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.z = asuint(arithmetic).z;
    // DXBC 105: lt r1.w, l(0x3f000000), cb5[5].w
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).w;
    // DXBC 106: mov r3.xyz, r0.xyzx
    r3.xyz = (r0.xyzx).xyz;
    // DXBC 107: mov r5.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r5.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 108: mov r2.w, l(0x00000000)
    r2.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 109: loop
    [loop] while (true) {
        // DXBC 110: ige r3.w, r2.w, r1.x
        r3.w = ((uint4(asint(r2.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 111: breakc_nz r3.w
        if ((r3.wwww).x != 0u) break;
        // DXBC 112: ftoi r3.w, cb4[r2.w + 0].w
        r3.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).w;
        // DXBC 113: ilt r3.w, r3.w, l(0x00000000)
        r3.w = ((uint4(asint(r3.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 114: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 115: iadd r3.w, r2.w, l(0x00000001)
            r3.w = ((r2.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 116: mov r2.w, r3.w
            r2.w = (r3.wwww).w;
            // DXBC 117: continue
            continue;
            // DXBC 118: endif
        }
        // DXBC 119: ftoi r3.w, cb4[r2.w + 2565].x
        r3.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)])))))).w;
        // DXBC 120: ftoi r4.w, cb4[r3.w + 0].w
        r4.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w)))))).w;
        // DXBC 121: ilt r6.x, r4.w, l(0x00000000)
        r6.x = ((uint4(asint(r4.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
        // DXBC 122: if_nz r6.x
        if ((r6.xxxx).x != 0u) {
            // DXBC 123: mov r6.y, l(0x3f800000)
            r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
            // DXBC 124: endif
        }
        // DXBC 125: if_z r6.x
        if ((r6.xxxx).x == 0u) {
            // DXBC 126: ne r6.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.w + 0].z
            r6.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z)))) * 0xffffffffu)).x;
            // DXBC 127: if_nz r6.x
            if ((r6.xxxx).x != 0u) {
                // DXBC 128: mad r6.xzw, -v3.zzxy, cb1[r3.w + 0].wwww, cb1[r3.w + 0].zzxy
                arithmetic = mad(asfloat((v3.zzxy ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].y))));
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 129: dp3 r7.x, r6.xzwx, r6.xzwx
                arithmetic = (dot((asfloat(r6.xzwx)).xyz, (asfloat(r6.xzwx)).xyz)).xxxx;
                r7.x = asuint(arithmetic).x;
                // DXBC 130: max r7.x, r7.x, l(0x38800000)
                arithmetic = max(asfloat(r7.xxxx), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r7.x = asuint(arithmetic).x;
                // DXBC 131: rsq r7.x, r7.x
                arithmetic = rsqrt(asfloat(r7.xxxx));
                r7.x = asuint(arithmetic).x;
                // DXBC 132: mul r6.xzw, r6.xxzw, r7.xxxx
                arithmetic = asfloat(r6.xxzw) * asfloat(r7.xxxx);
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 133: ge r7.xyz, |r6.xxwx|, |r6.zwzz|
                r7.xyz = ((uint4(asfloat((r6.xxwx & 0x7fffffffu)) >= asfloat((r6.zwzz & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 134: and r7.x, r7.y, r7.x
                r7.x = ((r7.yyyy & r7.xxxx)).x;
                // DXBC 135: lt r6.xzw, -r6.xxwz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r6.xzw = ((uint4(asfloat((r6.xxwz ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xzw;
                // DXBC 136: movc r6.xz, r6.xxzx, l(0x40a00000,0x00000000,0x40400000,0x00000000), l(0x40800000,0x00000000,0x40000000,0x00000000)
                r6.xz = (LiveStageSelect(r6.xxzx, uint4(0x40a00000u, 0x00000000u, 0x40400000u, 0x00000000u), uint4(0x40800000u, 0x00000000u, 0x40000000u, 0x00000000u))).xz;
                // DXBC 137: and r6.w, r6.w, l(0x3f800000)
                r6.w = ((r6.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 138: movc r6.z, r7.z, r6.z, r6.w
                r6.z = (LiveStageSelect(r7.zzzz, r6.zzzz, r6.wwww)).z;
                // DXBC 139: movc r6.x, r7.x, r6.x, r6.z
                r6.x = (LiveStageSelect(r7.xxxx, r6.xxxx, r6.zzzz)).x;
                // DXBC 140: round_z r6.z, cb4[r3.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w))));
                r6.z = asuint(arithmetic).z;
                // DXBC 141: add r6.x, r6.x, r6.z
                arithmetic = asfloat(r6.xxxx) + asfloat(r6.zzzz);
                r6.x = asuint(arithmetic).x;
                // DXBC 142: ftoi r4.w, r6.x
                r4.w = (asuint(int4(asfloat(r6.xxxx)))).w;
                // DXBC 143: endif
            }
            // DXBC 144: ishl r6.x, r4.w, l(0x00000002)
            r6.x = ((r4.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
            // DXBC 145: mul r7.xyzw, v3.yyyy, cb4[r6.x + 513].xyzw
            arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][0][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][1][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][2][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][3][(asint(r6.x) + 1) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 146: mad r7.xyzw, cb4[r6.x + 512].xyzw, v3.xxxx, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][0][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][1][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][2][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][3][(asint(r6.x) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 147: mad r7.xyzw, cb4[r6.x + 514].xyzw, v3.zzzz, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][0][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][1][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][2][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][3][(asint(r6.x) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 148: add r7.xyzw, r7.xyzw, cb4[r6.x + 515].xyzw
            arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][0][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][1][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][2][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][3][(asint(r6.x) + 3) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 149: div r6.xzw, r7.xxyz, r7.wwww
            arithmetic = asfloat(r7.xxyz) / asfloat(r7.wwww);
            r6.xzw = asuint(arithmetic).xzw;
            // DXBC 150: ge r7.xy, cb4[r4.w + 256].xzxx, r6.xzxx
            r7.xy = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].z), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x))) >= asfloat(r6.xzxx)) * 0xffffffffu)).xy;
            // DXBC 151: ge r7.zw, r6.xxxz, cb4[r4.w + 256].yyyw
            r7.zw = ((uint4(asfloat(r6.xxxz) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].w)))) * 0xffffffffu)).zw;
            // DXBC 152: or r4.w, r7.z, r7.x
            r4.w = ((r7.zzzz | r7.xxxx)).w;
            // DXBC 153: or r4.w, r7.y, r4.w
            r4.w = ((r7.yyyy | r4.wwww)).w;
            // DXBC 154: or r4.w, r7.w, r4.w
            r4.w = ((r7.wwww | r4.wwww)).w;
            // DXBC 155: if_z r4.w
            if ((r4.wwww).x == 0u) {
                // DXBC 156: ne r4.w, l(0x00000000), cb4[r3.w + 0].y
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y)))) * 0xffffffffu)).w;
                // DXBC 157: if_nz r4.w
                if ((r4.wwww).x != 0u) {
                    // DXBC 158: mad r7.xy, r6.xzxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r6.xzxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 159: round_ni r7.xy, r7.xyxx
                    arithmetic = floor(asfloat(r7.xyxx));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 160: mad r7.zw, r6.xxxz, cb4[2564].zzzw, -r7.xxxy
                    arithmetic = mad(asfloat(r6.xxxz), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w))), asfloat((r7.xxxy ^ 0x80000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 161: add r8.xyzw, r7.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r7.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 162: mul r9.xyzw, r8.xxzz, r8.xxzz
                    arithmetic = asfloat(r8.xxzz) * asfloat(r8.xxzz);
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 163: mul r8.xz, r9.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
                    arithmetic = asfloat(r9.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
                    r8.xz = asuint(arithmetic).xz;
                    // DXBC 164: mad r9.xy, r9.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r7.zwzz
                    arithmetic = mad(asfloat(r9.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r7.zwzz ^ 0x80000000u)));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 165: add r9.zw, -r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat((r7.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r9.zw = asuint(arithmetic).zw;
                    // DXBC 166: min r10.xy, r7.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r7.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 167: mad r10.xy, -r10.xyxx, r10.xyxx, r9.zwzz
                    arithmetic = mad(asfloat((r10.xyxx ^ 0x80000000u)), asfloat(r10.xyxx), asfloat(r9.zwzz));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 168: max r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r7.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 169: mad r7.zw, -r7.zzzw, r7.zzzw, r8.yyyw
                    arithmetic = mad(asfloat((r7.zzzw ^ 0x80000000u)), asfloat(r7.zzzw), asfloat(r8.yyyw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 170: add r10.xy, r10.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 171: add r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r7.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 172: mul r11.xy, r9.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 173: mul r9.xy, r9.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 174: mul r10.xy, r10.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 175: mul r12.xy, r7.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r12.xy = asuint(arithmetic).xy;
                    // DXBC 176: mul r7.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 177: mov r11.z, r10.x
                    r11.z = (r10.xxxx).z;
                    // DXBC 178: mov r11.w, r7.z
                    r11.w = (r7.zzzz).w;
                    // DXBC 179: mov r9.z, r12.x
                    r9.z = (r12.xxxx).z;
                    // DXBC 180: mov r9.w, r8.x
                    r9.w = (r8.xxxx).w;
                    // DXBC 181: add r13.xyzw, r9.zwxz, r11.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r11.zwxz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 182: mov r10.z, r11.y
                    r10.z = (r11.yyyy).z;
                    // DXBC 183: mov r10.w, r7.w
                    r10.w = (r7.wwww).w;
                    // DXBC 184: mov r12.z, r9.y
                    r12.z = (r9.yyyy).z;
                    // DXBC 185: mov r12.w, r8.z
                    r12.w = (r8.zzzz).w;
                    // DXBC 186: add r8.xyz, r10.zywz, r12.zywz
                    arithmetic = asfloat(r10.zywz) + asfloat(r12.zywz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 187: div r9.xyz, r9.xzwx, r13.zwyz
                    arithmetic = asfloat(r9.xzwx) / asfloat(r13.zwyz);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 188: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 189: div r10.xyz, r12.zywz, r8.xyzx
                    arithmetic = asfloat(r12.zywz) / asfloat(r8.xyzx);
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 190: add r10.xyz, r10.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r10.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 191: mul r9.xyz, r9.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r9.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 192: mul r10.xyz, r10.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r10.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 193: mov r9.w, r10.x
                    r9.w = (r10.xxxx).w;
                    // DXBC 194: mad r11.xyzw, r7.xyxy, cb4[2564].xyxy, r9.ywxw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.ywxw));
                    r11.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 195: mad r7.zw, r7.xxxy, cb4[2564].xxxy, r9.zzzw
                    arithmetic = mad(asfloat(r7.xxxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.zzzw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 196: mov r10.w, r9.y
                    r10.w = (r9.yyyy).w;
                    // DXBC 197: mov r9.yw, r10.yyyz
                    r9.yw = (r10.yyyz).yw;
                    // DXBC 198: mad r12.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xyzy
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 199: mad r10.xyzw, r7.xyxy, cb4[2564].xyxy, r10.wywz
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r10.wywz));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 200: mad r9.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xwzw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xwzw));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 201: mul r14.xyzw, r8.xxxy, r13.zwyz
                    arithmetic = asfloat(r8.xxxy) * asfloat(r13.zwyz);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 202: mul r15.xyzw, r8.yyzz, r13.xyzw
                    arithmetic = asfloat(r8.yyzz) * asfloat(r13.xyzw);
                    r15.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 203: mul r4.w, r8.z, r13.y
                    arithmetic = asfloat(r8.zzzz) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 204: sample_c_lz r7.x, r11.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.x = asuint(arithmetic).x;
                    // DXBC 205: sample_c_lz r7.y, r11.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 206: mul r7.y, r7.y, r14.y
                    arithmetic = asfloat(r7.yyyy) * asfloat(r14.yyyy);
                    r7.y = asuint(arithmetic).y;
                    // DXBC 207: mad r7.x, r14.x, r7.x, r7.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r7.xxxx), asfloat(r7.yyyy));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 208: sample_c_lz r7.y, r7.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r7.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 209: mad r7.x, r14.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 210: sample_c_lz r7.y, r10.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 211: mad r7.x, r14.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 212: sample_c_lz r7.y, r12.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 213: mad r7.x, r15.x, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.xxxx), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 214: sample_c_lz r7.y, r12.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 215: mad r7.x, r15.y, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.yyyy), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 216: sample_c_lz r7.y, r10.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 217: mad r7.x, r15.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 218: sample_c_lz r7.y, r9.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 219: mad r7.x, r15.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 220: sample_c_lz r7.y, r9.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 221: mad r4.w, r4.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r4.w = asuint(arithmetic).w;
                    // DXBC 222: else
                } else {
                    // DXBC 223: sample_c_lz r4.w, r6.xzxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r6.xzxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 224: endif
                }
                // DXBC 225: add r6.x, l(0x3f800000), -cb4[r3.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x)) ^ 0x80000000u));
                r6.x = asuint(arithmetic).x;
                // DXBC 226: mad r3.w, r4.w, cb4[r3.w + 0].x, r6.x
                arithmetic = mad(asfloat(r4.wwww), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x))), asfloat(r6.xxxx));
                r3.w = asuint(arithmetic).w;
                // DXBC 227: ge r4.w, l(0x00000000), r6.w
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r6.wwww)) * 0xffffffffu)).w;
                // DXBC 228: ge r6.x, r6.w, l(0x3f800000)
                r6.x = ((uint4(asfloat(r6.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
                // DXBC 229: or r4.w, r4.w, r6.x
                r4.w = ((r4.wwww | r6.xxxx)).w;
                // DXBC 230: movc r6.y, r4.w, l(0x3f800000), r3.w
                r6.y = (LiveStageSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r3.wwww)).y;
                // DXBC 231: else
            } else {
                // DXBC 232: mov r6.y, l(0x3f800000)
                r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
                // DXBC 233: endif
            }
            // DXBC 234: endif
        }
        // DXBC 235: add r3.w, -r6.y, l(0x3f800000)
        arithmetic = asfloat((r6.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.w = asuint(arithmetic).w;
        // DXBC 236: mad r3.w, r1.z, r3.w, r6.y
        arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.wwww), asfloat(r6.yyyy));
        r3.w = asuint(arithmetic).w;
        // DXBC 237: mad r6.xyz, r3.wwww, r2.xyzx, cb5[4].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 238: mad r7.xyz, r3.wwww, r4.xyzx, cb5[5].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r4.xyzx), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x))));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 239: add r7.xyz, -r6.xyzx, r7.xyzx
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r7.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 240: mad r6.xyz, r1.yyyy, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 241: add r7.xyz, -r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 242: mad r6.xyz, r1.yyyy, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 243: ishl r3.w, r2.w, l(0x00000002)
        r3.w = ((r2.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).w;
        // DXBC 244: mul r7.xyzw, v3.yyyy, cb4[r3.w + 1537].xyzw
        arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][0][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][1][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][2][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][3][(asint(r3.w) + 1) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 245: mad r7.xyzw, cb4[r3.w + 1536].xyzw, v3.xxxx, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][0][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][1][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][2][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][3][(asint(r3.w) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 246: mad r7.xyzw, cb4[r3.w + 1538].xyzw, v3.zzzz, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][0][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][1][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][2][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][3][(asint(r3.w) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 247: add r7.xyzw, r7.xyzw, cb4[r3.w + 1539].xyzw
        arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][0][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][1][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][2][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][3][(asint(r3.w) + 3) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 248: ne r3.w, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
        r3.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).w;
        // DXBC 249: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 250: dp3 r3.w, r7.xyzx, r7.xyzx
            arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
            r3.w = asuint(arithmetic).w;
            // DXBC 251: sqrt r3.w, r3.w
            arithmetic = sqrt(asfloat(r3.wwww));
            r3.w = asuint(arithmetic).w;
            // DXBC 252: min r3.w, r3.w, l(0x3f800000)
            arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r3.w = asuint(arithmetic).w;
            // DXBC 253: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 254: else
        } else {
            // DXBC 255: div r7.xy, r7.xyxx, r7.wwww
            arithmetic = asfloat(r7.xyxx) / asfloat(r7.wwww);
            r7.xy = asuint(arithmetic).xy;
            // DXBC 256: add r7.xy, r7.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r7.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r7.xy = asuint(arithmetic).xy;
            // DXBC 257: sample_b r7.xyzw, r7.xyxx, t3.xyzw, s3, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 258: add r3.w, -r7.w, l(0x3f800000)
            arithmetic = asfloat((r7.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.w = asuint(arithmetic).w;
            // DXBC 259: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 260: endif
        }
        // DXBC 261: add r3.w, r8.y, r8.x
        arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
        r3.w = asuint(arithmetic).w;
        // DXBC 262: add r8.w, r8.z, r3.w
        arithmetic = asfloat(r8.zzzz) + asfloat(r3.wwww);
        r8.w = asuint(arithmetic).w;
        // DXBC 263: lt r3.w, r8.w, r5.w
        r3.w = ((uint4(asfloat(r8.wwww) < asfloat(r5.wwww)) * 0xffffffffu)).w;
        // DXBC 264: movc r6.xyzw, r3.wwww, r8.xyzw, r5.xyzw
        r6.xyzw = (LiveStageSelect(r3.wwww, r8.xyzw, r5.xyzw)).xyzw;
        // DXBC 265: mul r7.xyz, r3.xyzx, r8.xyzx
        arithmetic = asfloat(r3.xyzx) * asfloat(r8.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 266: movc r3.xyz, r1.wwww, r3.xyzx, r7.xyzx
        r3.xyz = (LiveStageSelect(r1.wwww, r3.xyzx, r7.xyzx)).xyz;
        // DXBC 267: movc r5.xyzw, r1.wwww, r6.xyzw, r5.xyzw
        r5.xyzw = (LiveStageSelect(r1.wwww, r6.xyzw, r5.xyzw)).xyzw;
        // DXBC 268: iadd r2.w, r2.w, l(0x00000001)
        r2.w = ((r2.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 269: endloop
    }
    // DXBC 270: mul o0.xyz, r3.xyzx, r5.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r5.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 271: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 272: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 5
// Native fragment blob 21, parameter blob 9, DXBC SHA256 cc24f49e17601ea1853146615b242bb10222dacc1083ee1ac2561472064c4881
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
    uint4 r12 = 0u;
    uint4 r13 = 0u;
    uint4 r14 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 3: add r1.yzw, -v3.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v3.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 4: mov r2.x, cb0[64].z
    r2.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 5: mov r2.y, cb0[65].z
    r2.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 6: mov r2.z, cb0[66].z
    r2.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 7: dp3 r1.y, r1.yzwy, r2.xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 8: mad_sat r1.y, r1.y, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.y = asuint(arithmetic).y;
    // DXBC 9: lt r1.z, l(0x3f000000), cb5[1].x
    r1.z = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).z;
    // DXBC 10: mov r2.xyz, r0.xyzx
    r2.xyz = (r0.xyzx).xyz;
    // DXBC 11: mov r3.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r3.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 12: mov r1.w, l(0x00000000)
    r1.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 13: loop
    [loop] while (true) {
        // DXBC 14: ige r2.w, r1.w, r1.x
        r2.w = ((uint4(asint(r1.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 15: breakc_nz r2.w
        if ((r2.wwww).x != 0u) break;
        // DXBC 16: ftoi r2.w, cb4[r1.w + 0].w
        r2.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w)))))).w;
        // DXBC 17: ilt r2.w, r2.w, l(0x00000000)
        r2.w = ((uint4(asint(r2.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 18: if_nz r2.w
        if ((r2.wwww).x != 0u) {
            // DXBC 19: iadd r2.w, r1.w, l(0x00000001)
            r2.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 20: mov r1.w, r2.w
            r1.w = (r2.wwww).w;
            // DXBC 21: continue
            continue;
            // DXBC 22: endif
        }
        // DXBC 23: ftoi r2.w, cb4[r1.w + 2565].x
        r2.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)])))))).w;
        // DXBC 24: ftoi r4.x, cb4[r2.w + 0].w
        r4.x = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).x;
        // DXBC 25: ilt r4.y, r4.x, l(0x00000000)
        r4.y = ((uint4(asint(r4.xxxx) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
        // DXBC 26: if_nz r4.y
        if ((r4.yyyy).x != 0u) {
            // DXBC 27: mov r4.z, l(0x3f800000)
            r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
            // DXBC 28: endif
        }
        // DXBC 29: if_z r4.y
        if ((r4.yyyy).x == 0u) {
            // DXBC 30: ne r4.y, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
            r4.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).y;
            // DXBC 31: if_nz r4.y
            if ((r4.yyyy).x != 0u) {
                // DXBC 32: mad r5.xyz, -v3.zxyz, cb1[r2.w + 0].wwww, cb1[r2.w + 0].zxyz
                arithmetic = mad(asfloat((v3.zxyz ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].y), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z))));
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 33: dp3 r4.y, r5.xyzx, r5.xyzx
                arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
                r4.y = asuint(arithmetic).y;
                // DXBC 34: max r4.y, r4.y, l(0x38800000)
                arithmetic = max(asfloat(r4.yyyy), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r4.y = asuint(arithmetic).y;
                // DXBC 35: rsq r4.y, r4.y
                arithmetic = rsqrt(asfloat(r4.yyyy));
                r4.y = asuint(arithmetic).y;
                // DXBC 36: mul r5.xyz, r4.yyyy, r5.xyzx
                arithmetic = asfloat(r4.yyyy) * asfloat(r5.xyzx);
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 37: ge r6.xyz, |r5.xxzx|, |r5.yzyy|
                r6.xyz = ((uint4(asfloat((r5.xxzx & 0x7fffffffu)) >= asfloat((r5.yzyy & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 38: and r4.y, r6.y, r6.x
                r4.y = ((r6.yyyy & r6.xxxx)).y;
                // DXBC 39: lt r5.xyz, -r5.xzyx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r5.xyz = ((uint4(asfloat((r5.xzyx ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xyz;
                // DXBC 40: movc r5.xy, r5.xyxx, l(0x40a00000,0x40400000,0x00000000,0x00000000), l(0x40800000,0x40000000,0x00000000,0x00000000)
                r5.xy = (LiveStageSelect(r5.xyxx, uint4(0x40a00000u, 0x40400000u, 0x00000000u, 0x00000000u), uint4(0x40800000u, 0x40000000u, 0x00000000u, 0x00000000u))).xy;
                // DXBC 41: and r4.w, r5.z, l(0x3f800000)
                r4.w = ((r5.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 42: movc r4.w, r6.z, r5.y, r4.w
                r4.w = (LiveStageSelect(r6.zzzz, r5.yyyy, r4.wwww)).w;
                // DXBC 43: movc r4.y, r4.y, r5.x, r4.w
                r4.y = (LiveStageSelect(r4.yyyy, r5.xxxx, r4.wwww)).y;
                // DXBC 44: round_z r4.w, cb4[r2.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w))));
                r4.w = asuint(arithmetic).w;
                // DXBC 45: add r4.y, r4.y, r4.w
                arithmetic = asfloat(r4.yyyy) + asfloat(r4.wwww);
                r4.y = asuint(arithmetic).y;
                // DXBC 46: ftoi r4.x, r4.y
                r4.x = (asuint(int4(asfloat(r4.yyyy)))).x;
                // DXBC 47: endif
            }
            // DXBC 48: ishl r4.y, r4.x, l(0x00000002)
            r4.y = ((r4.xxxx << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).y;
            // DXBC 49: mul r5.xyzw, v3.yyyy, cb4[r4.y + 513].xyzw
            arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][0][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][1][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][2][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][3][(asint(r4.y) + 1) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 50: mad r5.xyzw, cb4[r4.y + 512].xyzw, v3.xxxx, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][0][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][1][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][2][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][3][(asint(r4.y) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 51: mad r5.xyzw, cb4[r4.y + 514].xyzw, v3.zzzz, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][0][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][1][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][2][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][3][(asint(r4.y) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 52: add r5.xyzw, r5.xyzw, cb4[r4.y + 515].xyzw
            arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][0][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][1][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][2][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][3][(asint(r4.y) + 3) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 53: div r5.xyz, r5.xyzx, r5.wwww
            arithmetic = asfloat(r5.xyzx) / asfloat(r5.wwww);
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 54: ge r4.yw, cb4[r4.x + 256].xxxz, r5.xxxy
            r4.yw = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].z))) >= asfloat(r5.xxxy)) * 0xffffffffu)).yw;
            // DXBC 55: ge r6.xy, r5.xyxx, cb4[r4.x + 256].ywyy
            r6.xy = ((uint4(asfloat(r5.xyxx) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].w), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y)))) * 0xffffffffu)).xy;
            // DXBC 56: or r4.x, r4.y, r6.x
            r4.x = ((r4.yyyy | r6.xxxx)).x;
            // DXBC 57: or r4.x, r4.w, r4.x
            r4.x = ((r4.wwww | r4.xxxx)).x;
            // DXBC 58: or r4.x, r6.y, r4.x
            r4.x = ((r6.yyyy | r4.xxxx)).x;
            // DXBC 59: if_z r4.x
            if ((r4.xxxx).x == 0u) {
                // DXBC 60: ne r4.x, l(0x00000000), cb4[r2.w + 0].y
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y)))) * 0xffffffffu)).x;
                // DXBC 61: if_nz r4.x
                if ((r4.xxxx).x != 0u) {
                    // DXBC 62: mad r4.xy, r5.xyxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 63: round_ni r4.xy, r4.xyxx
                    arithmetic = floor(asfloat(r4.xyxx));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 64: mad r6.xy, r5.xyxx, cb4[2564].zwzz, -r4.xyxx
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat((r4.xyxx ^ 0x80000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 65: add r7.xyzw, r6.xxyy, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r6.xxyy) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 66: mul r8.xyzw, r7.xxzz, r7.xxzz
                    arithmetic = asfloat(r7.xxzz) * asfloat(r7.xxzz);
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 67: mul r6.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3da3d70a, 0x3da3d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3da3d70au, 0x3da3d70au));
                    r6.zw = asuint(arithmetic).zw;
                    // DXBC 68: mad r7.xz, r8.xxzx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), -r6.xxyx
                    arithmetic = mad(asfloat(r8.xxzx), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat((r6.xxyx ^ 0x80000000u)));
                    r7.xz = asuint(arithmetic).xz;
                    // DXBC 69: add r8.xy, -r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat((r6.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 70: min r8.zw, r6.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r6.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 71: mad r8.zw, -r8.zzzw, r8.zzzw, r8.xxxy
                    arithmetic = mad(asfloat((r8.zzzw ^ 0x80000000u)), asfloat(r8.zzzw), asfloat(r8.xxxy));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 72: max r6.xy, r6.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r6.xyxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 73: mad r6.xy, -r6.xyxx, r6.xyxx, r7.ywyy
                    arithmetic = mad(asfloat((r6.xyxx ^ 0x80000000u)), asfloat(r6.xyxx), asfloat(r7.ywyy));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 74: add r8.zw, r8.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r8.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 75: add r6.xy, r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 76: mul r9.xy, r7.xzxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.xzxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 77: mul r10.xy, r8.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 78: mul r8.xy, r8.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 79: mul r11.xy, r6.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 80: mul r6.xy, r7.ywyy, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.ywyy) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 81: mov r9.z, r8.x
                    r9.z = (r8.xxxx).z;
                    // DXBC 82: mov r9.w, r6.x
                    r9.w = (r6.xxxx).w;
                    // DXBC 83: mov r10.z, r11.x
                    r10.z = (r11.xxxx).z;
                    // DXBC 84: mov r10.w, r6.z
                    r10.w = (r6.zzzz).w;
                    // DXBC 85: add r7.xyzw, r9.zwxz, r10.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r10.zwxz);
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 86: mov r8.z, r9.y
                    r8.z = (r9.yyyy).z;
                    // DXBC 87: mov r8.w, r6.y
                    r8.w = (r6.yyyy).w;
                    // DXBC 88: mov r11.z, r10.y
                    r11.z = (r10.yyyy).z;
                    // DXBC 89: mov r11.w, r6.w
                    r11.w = (r6.wwww).w;
                    // DXBC 90: add r6.xyz, r8.zywz, r11.zywz
                    arithmetic = asfloat(r8.zywz) + asfloat(r11.zywz);
                    r6.xyz = asuint(arithmetic).xyz;
                    // DXBC 91: div r8.xyz, r10.xzwx, r7.zwyz
                    arithmetic = asfloat(r10.xzwx) / asfloat(r7.zwyz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 92: add r8.xyz, r8.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 93: div r9.xyz, r11.zywz, r6.xyzx
                    arithmetic = asfloat(r11.zywz) / asfloat(r6.xyzx);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 94: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 95: mul r8.xyz, r8.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r8.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 96: mul r9.xyz, r9.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 97: mov r8.w, r9.x
                    r8.w = (r9.xxxx).w;
                    // DXBC 98: mad r10.xyzw, r4.xyxy, cb4[2564].xyxy, r8.ywxw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.ywxw));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 99: mad r11.xy, r4.xyxx, cb4[2564].xyxx, r8.zwzz
                    arithmetic = mad(asfloat(r4.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x))), asfloat(r8.zwzz));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 100: mov r9.w, r8.y
                    r9.w = (r8.yyyy).w;
                    // DXBC 101: mov r8.yw, r9.yyyz
                    r8.yw = (r9.yyyz).yw;
                    // DXBC 102: mad r12.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xyzy
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 103: mad r9.xyzw, r4.xyxy, cb4[2564].xyxy, r9.wywz
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.wywz));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 104: mad r8.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xwzw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xwzw));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 105: mul r13.xyzw, r6.xxxy, r7.zwyz
                    arithmetic = asfloat(r6.xxxy) * asfloat(r7.zwyz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 106: mul r14.xyzw, r6.yyzz, r7.xyzw
                    arithmetic = asfloat(r6.yyzz) * asfloat(r7.xyzw);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 107: mul r4.x, r6.z, r7.y
                    arithmetic = asfloat(r6.zzzz) * asfloat(r7.yyyy);
                    r4.x = asuint(arithmetic).x;
                    // DXBC 108: sample_c_lz r4.y, r10.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.y = asuint(arithmetic).y;
                    // DXBC 109: sample_c_lz r4.w, r10.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 110: mul r4.w, r4.w, r13.y
                    arithmetic = asfloat(r4.wwww) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 111: mad r4.y, r13.x, r4.y, r4.w
                    arithmetic = mad(asfloat(r13.xxxx), asfloat(r4.yyyy), asfloat(r4.wwww));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 112: sample_c_lz r4.w, r11.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 113: mad r4.y, r13.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 114: sample_c_lz r4.w, r9.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 115: mad r4.y, r13.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 116: sample_c_lz r4.w, r12.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 117: mad r4.y, r14.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 118: sample_c_lz r4.w, r12.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 119: mad r4.y, r14.y, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.yyyy), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 120: sample_c_lz r4.w, r9.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 121: mad r4.y, r14.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 122: sample_c_lz r4.w, r8.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 123: mad r4.y, r14.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 124: sample_c_lz r4.w, r8.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 125: mad r4.x, r4.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r4.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.x = asuint(arithmetic).x;
                    // DXBC 126: else
                } else {
                    // DXBC 127: sample_c_lz r4.x, r5.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.x = asuint(arithmetic).x;
                    // DXBC 128: endif
                }
                // DXBC 129: add r4.y, l(0x3f800000), -cb4[r2.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x)) ^ 0x80000000u));
                r4.y = asuint(arithmetic).y;
                // DXBC 130: mad r2.w, r4.x, cb4[r2.w + 0].x, r4.y
                arithmetic = mad(asfloat(r4.xxxx), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x))), asfloat(r4.yyyy));
                r2.w = asuint(arithmetic).w;
                // DXBC 131: ge r4.x, l(0x00000000), r5.z
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r5.zzzz)) * 0xffffffffu)).x;
                // DXBC 132: ge r4.y, r5.z, l(0x3f800000)
                r4.y = ((uint4(asfloat(r5.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).y;
                // DXBC 133: or r4.x, r4.y, r4.x
                r4.x = ((r4.yyyy | r4.xxxx)).x;
                // DXBC 134: movc r4.z, r4.x, l(0x3f800000), r2.w
                r4.z = (LiveStageSelect(r4.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r2.wwww)).z;
                // DXBC 135: else
            } else {
                // DXBC 136: mov r4.z, l(0x3f800000)
                r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
                // DXBC 137: endif
            }
            // DXBC 138: endif
        }
        // DXBC 139: add r2.w, -r4.z, l(0x3f800000)
        arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r2.w = asuint(arithmetic).w;
        // DXBC 140: mad r2.w, r1.y, r2.w, r4.z
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.wwww), asfloat(r4.zzzz));
        r2.w = asuint(arithmetic).w;
        // DXBC 141: ishl r4.x, r1.w, l(0x00000002)
        r4.x = ((r1.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
        // DXBC 142: mul r5.xyzw, v3.yyyy, cb4[r4.x + 1537].xyzw
        arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][0][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][1][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][2][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][3][(asint(r4.x) + 1) % 4])));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 143: mad r5.xyzw, cb4[r4.x + 1536].xyzw, v3.xxxx, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][0][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][1][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][2][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][3][(asint(r4.x) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 144: mad r5.xyzw, cb4[r4.x + 1538].xyzw, v3.zzzz, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][0][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][1][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][2][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][3][(asint(r4.x) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 145: add r4.xyzw, r5.xyzw, cb4[r4.x + 1539].xyzw
        arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][0][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][1][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][2][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][3][(asint(r4.x) + 3) % 4])));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 146: ne r5.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r1.w + 0].z
        r5.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z)))) * 0xffffffffu)).x;
        // DXBC 147: if_nz r5.x
        if ((r5.xxxx).x != 0u) {
            // DXBC 148: dp3 r4.z, r4.xyzx, r4.xyzx
            arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
            r4.z = asuint(arithmetic).z;
            // DXBC 149: sqrt r4.z, r4.z
            arithmetic = sqrt(asfloat(r4.zzzz));
            r4.z = asuint(arithmetic).z;
            // DXBC 150: min r4.z, r4.z, l(0x3f800000)
            arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r4.z = asuint(arithmetic).z;
            // DXBC 151: max r5.xyz, r2.wwww, r4.zzzz
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.zzzz));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 152: else
        } else {
            // DXBC 153: div r4.xy, r4.xyxx, r4.wwww
            arithmetic = asfloat(r4.xyxx) / asfloat(r4.wwww);
            r4.xy = asuint(arithmetic).xy;
            // DXBC 154: add r4.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r4.xy = asuint(arithmetic).xy;
            // DXBC 155: sample_b r4.xyzw, r4.xyxx, t2.xyzw, s2, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r4.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r4.xyzw = asuint(arithmetic).xyzw;
            // DXBC 156: add r4.x, -r4.w, l(0x3f800000)
            arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r4.x = asuint(arithmetic).x;
            // DXBC 157: max r5.xyz, r2.wwww, r4.xxxx
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.xxxx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 158: endif
        }
        // DXBC 159: add r2.w, r5.y, r5.x
        arithmetic = asfloat(r5.yyyy) + asfloat(r5.xxxx);
        r2.w = asuint(arithmetic).w;
        // DXBC 160: add r5.w, r5.z, r2.w
        arithmetic = asfloat(r5.zzzz) + asfloat(r2.wwww);
        r5.w = asuint(arithmetic).w;
        // DXBC 161: lt r2.w, r5.w, r3.w
        r2.w = ((uint4(asfloat(r5.wwww) < asfloat(r3.wwww)) * 0xffffffffu)).w;
        // DXBC 162: movc r4.xyzw, r2.wwww, r5.xyzw, r3.xyzw
        r4.xyzw = (LiveStageSelect(r2.wwww, r5.xyzw, r3.xyzw)).xyzw;
        // DXBC 163: mul r5.xyz, r2.xyzx, r5.xyzx
        arithmetic = asfloat(r2.xyzx) * asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 164: movc r2.xyz, r1.zzzz, r2.xyzx, r5.xyzx
        r2.xyz = (LiveStageSelect(r1.zzzz, r2.xyzx, r5.xyzx)).xyz;
        // DXBC 165: movc r3.xyzw, r1.zzzz, r4.xyzw, r3.xyzw
        r3.xyzw = (LiveStageSelect(r1.zzzz, r4.xyzw, r3.xyzw)).xyzw;
        // DXBC 166: iadd r1.w, r1.w, l(0x00000001)
        r1.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 167: endloop
    }
    // DXBC 168: mul o0.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 169: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 170: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 6
// Native fragment blob 22, parameter blob 10, DXBC SHA256 d4e955231d148d3c6d787445f5eaade0fa9bdbe89639a5478e2b7d9f5b2ddf26
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
    uint4 r12 = 0u;
    uint4 r13 = 0u;
    uint4 r14 = 0u;
    uint4 r15 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.xyz, v3.xyzx, -cb5[1].xyzx
    arithmetic = asfloat(v3.xyzx) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z), asuint(_ShadowFadeCenter.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 2: dp3 r1.w, r1.xyzx, cb5[2].xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 3: mad r2.xyz, r1.wwww, cb5[2].xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.xyzx ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mad r1.xyz, cb5[3].zzzz, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 5: dp3 r1.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 6: sqrt r1.x, r1.x
    arithmetic = sqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 7: add r1.x, r1.x, -cb5[3].x
    arithmetic = asfloat(r1.xxxx) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 8: max r1.y, cb5[3].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.y = asuint(arithmetic).y;
    // DXBC 9: div_sat r1.x, r1.x, r1.y
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 10: add r1.y, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 11: add r1.x, -r1.y, r1.x
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 12: mad r1.x, cb5[3].w, r1.x, r1.y
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.xxxx), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 13: add r1.yzw, -cb5[4].xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 14: add r2.xyz, -cb5[5].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 15: min r2.w, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r2.w = asuint(arithmetic).w;
    // DXBC 16: ftoi r2.w, r2.w
    r2.w = (asuint(int4(asfloat(r2.wwww)))).w;
    // DXBC 17: add r3.xyz, -v3.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v3.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mov r4.x, cb0[64].z
    r4.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 19: mov r4.y, cb0[65].z
    r4.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 20: mov r4.z, cb0[66].z
    r4.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 21: dp3 r3.x, r3.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 22: mad_sat r3.x, r3.x, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r3.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r3.x = asuint(arithmetic).x;
    // DXBC 23: lt r3.y, l(0x3f000000), cb5[5].w
    r3.y = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).y;
    // DXBC 24: mov r4.xyz, r0.xyzx
    r4.xyz = (r0.xyzx).xyz;
    // DXBC 25: mov r5.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r5.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 26: mov r3.z, l(0x00000000)
    r3.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
    // DXBC 27: loop
    [loop] while (true) {
        // DXBC 28: ige r3.w, r3.z, r2.w
        r3.w = ((uint4(asint(r3.zzzz) >= asint(r2.wwww)) * 0xffffffffu)).w;
        // DXBC 29: breakc_nz r3.w
        if ((r3.wwww).x != 0u) break;
        // DXBC 30: ftoi r3.w, cb4[r3.z + 0].w
        r3.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w)))))).w;
        // DXBC 31: ilt r3.w, r3.w, l(0x00000000)
        r3.w = ((uint4(asint(r3.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 32: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 33: iadd r3.w, r3.z, l(0x00000001)
            r3.w = ((r3.zzzz + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 34: mov r3.z, r3.w
            r3.z = (r3.wwww).z;
            // DXBC 35: continue
            continue;
            // DXBC 36: endif
        }
        // DXBC 37: ftoi r3.w, cb4[r3.z + 2565].x
        r3.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)])))))).w;
        // DXBC 38: ftoi r4.w, cb4[r3.w + 0].w
        r4.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w)))))).w;
        // DXBC 39: ilt r6.x, r4.w, l(0x00000000)
        r6.x = ((uint4(asint(r4.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
        // DXBC 40: if_nz r6.x
        if ((r6.xxxx).x != 0u) {
            // DXBC 41: mov r6.y, l(0x3f800000)
            r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
            // DXBC 42: endif
        }
        // DXBC 43: if_z r6.x
        if ((r6.xxxx).x == 0u) {
            // DXBC 44: ne r6.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.w + 0].z
            r6.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z)))) * 0xffffffffu)).x;
            // DXBC 45: if_nz r6.x
            if ((r6.xxxx).x != 0u) {
                // DXBC 46: mad r6.xzw, -v3.zzxy, cb1[r3.w + 0].wwww, cb1[r3.w + 0].zzxy
                arithmetic = mad(asfloat((v3.zzxy ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].y))));
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 47: dp3 r7.x, r6.xzwx, r6.xzwx
                arithmetic = (dot((asfloat(r6.xzwx)).xyz, (asfloat(r6.xzwx)).xyz)).xxxx;
                r7.x = asuint(arithmetic).x;
                // DXBC 48: max r7.x, r7.x, l(0x38800000)
                arithmetic = max(asfloat(r7.xxxx), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r7.x = asuint(arithmetic).x;
                // DXBC 49: rsq r7.x, r7.x
                arithmetic = rsqrt(asfloat(r7.xxxx));
                r7.x = asuint(arithmetic).x;
                // DXBC 50: mul r6.xzw, r6.xxzw, r7.xxxx
                arithmetic = asfloat(r6.xxzw) * asfloat(r7.xxxx);
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 51: ge r7.xyz, |r6.xxwx|, |r6.zwzz|
                r7.xyz = ((uint4(asfloat((r6.xxwx & 0x7fffffffu)) >= asfloat((r6.zwzz & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 52: and r7.x, r7.y, r7.x
                r7.x = ((r7.yyyy & r7.xxxx)).x;
                // DXBC 53: lt r6.xzw, -r6.xxwz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r6.xzw = ((uint4(asfloat((r6.xxwz ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xzw;
                // DXBC 54: movc r6.xz, r6.xxzx, l(0x40a00000,0x00000000,0x40400000,0x00000000), l(0x40800000,0x00000000,0x40000000,0x00000000)
                r6.xz = (LiveStageSelect(r6.xxzx, uint4(0x40a00000u, 0x00000000u, 0x40400000u, 0x00000000u), uint4(0x40800000u, 0x00000000u, 0x40000000u, 0x00000000u))).xz;
                // DXBC 55: and r6.w, r6.w, l(0x3f800000)
                r6.w = ((r6.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 56: movc r6.z, r7.z, r6.z, r6.w
                r6.z = (LiveStageSelect(r7.zzzz, r6.zzzz, r6.wwww)).z;
                // DXBC 57: movc r6.x, r7.x, r6.x, r6.z
                r6.x = (LiveStageSelect(r7.xxxx, r6.xxxx, r6.zzzz)).x;
                // DXBC 58: round_z r6.z, cb4[r3.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w))));
                r6.z = asuint(arithmetic).z;
                // DXBC 59: add r6.x, r6.x, r6.z
                arithmetic = asfloat(r6.xxxx) + asfloat(r6.zzzz);
                r6.x = asuint(arithmetic).x;
                // DXBC 60: ftoi r4.w, r6.x
                r4.w = (asuint(int4(asfloat(r6.xxxx)))).w;
                // DXBC 61: endif
            }
            // DXBC 62: ishl r6.x, r4.w, l(0x00000002)
            r6.x = ((r4.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
            // DXBC 63: mul r7.xyzw, v3.yyyy, cb4[r6.x + 513].xyzw
            arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][0][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][1][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][2][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][3][(asint(r6.x) + 1) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 64: mad r7.xyzw, cb4[r6.x + 512].xyzw, v3.xxxx, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][0][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][1][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][2][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][3][(asint(r6.x) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 65: mad r7.xyzw, cb4[r6.x + 514].xyzw, v3.zzzz, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][0][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][1][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][2][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][3][(asint(r6.x) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 66: add r7.xyzw, r7.xyzw, cb4[r6.x + 515].xyzw
            arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][0][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][1][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][2][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][3][(asint(r6.x) + 3) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 67: div r6.xzw, r7.xxyz, r7.wwww
            arithmetic = asfloat(r7.xxyz) / asfloat(r7.wwww);
            r6.xzw = asuint(arithmetic).xzw;
            // DXBC 68: ge r7.xy, cb4[r4.w + 256].xzxx, r6.xzxx
            r7.xy = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].z), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x))) >= asfloat(r6.xzxx)) * 0xffffffffu)).xy;
            // DXBC 69: ge r7.zw, r6.xxxz, cb4[r4.w + 256].yyyw
            r7.zw = ((uint4(asfloat(r6.xxxz) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].w)))) * 0xffffffffu)).zw;
            // DXBC 70: or r4.w, r7.z, r7.x
            r4.w = ((r7.zzzz | r7.xxxx)).w;
            // DXBC 71: or r4.w, r7.y, r4.w
            r4.w = ((r7.yyyy | r4.wwww)).w;
            // DXBC 72: or r4.w, r7.w, r4.w
            r4.w = ((r7.wwww | r4.wwww)).w;
            // DXBC 73: if_z r4.w
            if ((r4.wwww).x == 0u) {
                // DXBC 74: ne r4.w, l(0x00000000), cb4[r3.w + 0].y
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y)))) * 0xffffffffu)).w;
                // DXBC 75: if_nz r4.w
                if ((r4.wwww).x != 0u) {
                    // DXBC 76: mad r7.xy, r6.xzxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r6.xzxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 77: round_ni r7.xy, r7.xyxx
                    arithmetic = floor(asfloat(r7.xyxx));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 78: mad r7.zw, r6.xxxz, cb4[2564].zzzw, -r7.xxxy
                    arithmetic = mad(asfloat(r6.xxxz), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w))), asfloat((r7.xxxy ^ 0x80000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 79: add r8.xyzw, r7.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r7.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 80: mul r9.xyzw, r8.xxzz, r8.xxzz
                    arithmetic = asfloat(r8.xxzz) * asfloat(r8.xxzz);
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 81: mul r8.xz, r9.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
                    arithmetic = asfloat(r9.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
                    r8.xz = asuint(arithmetic).xz;
                    // DXBC 82: mad r9.xy, r9.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r7.zwzz
                    arithmetic = mad(asfloat(r9.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r7.zwzz ^ 0x80000000u)));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 83: add r9.zw, -r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat((r7.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r9.zw = asuint(arithmetic).zw;
                    // DXBC 84: min r10.xy, r7.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r7.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 85: mad r10.xy, -r10.xyxx, r10.xyxx, r9.zwzz
                    arithmetic = mad(asfloat((r10.xyxx ^ 0x80000000u)), asfloat(r10.xyxx), asfloat(r9.zwzz));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 86: max r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r7.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 87: mad r7.zw, -r7.zzzw, r7.zzzw, r8.yyyw
                    arithmetic = mad(asfloat((r7.zzzw ^ 0x80000000u)), asfloat(r7.zzzw), asfloat(r8.yyyw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 88: add r10.xy, r10.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 89: add r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r7.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 90: mul r11.xy, r9.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 91: mul r9.xy, r9.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 92: mul r10.xy, r10.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 93: mul r12.xy, r7.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r12.xy = asuint(arithmetic).xy;
                    // DXBC 94: mul r7.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 95: mov r11.z, r10.x
                    r11.z = (r10.xxxx).z;
                    // DXBC 96: mov r11.w, r7.z
                    r11.w = (r7.zzzz).w;
                    // DXBC 97: mov r9.z, r12.x
                    r9.z = (r12.xxxx).z;
                    // DXBC 98: mov r9.w, r8.x
                    r9.w = (r8.xxxx).w;
                    // DXBC 99: add r13.xyzw, r9.zwxz, r11.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r11.zwxz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 100: mov r10.z, r11.y
                    r10.z = (r11.yyyy).z;
                    // DXBC 101: mov r10.w, r7.w
                    r10.w = (r7.wwww).w;
                    // DXBC 102: mov r12.z, r9.y
                    r12.z = (r9.yyyy).z;
                    // DXBC 103: mov r12.w, r8.z
                    r12.w = (r8.zzzz).w;
                    // DXBC 104: add r8.xyz, r10.zywz, r12.zywz
                    arithmetic = asfloat(r10.zywz) + asfloat(r12.zywz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 105: div r9.xyz, r9.xzwx, r13.zwyz
                    arithmetic = asfloat(r9.xzwx) / asfloat(r13.zwyz);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 106: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 107: div r10.xyz, r12.zywz, r8.xyzx
                    arithmetic = asfloat(r12.zywz) / asfloat(r8.xyzx);
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 108: add r10.xyz, r10.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r10.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 109: mul r9.xyz, r9.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r9.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 110: mul r10.xyz, r10.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r10.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 111: mov r9.w, r10.x
                    r9.w = (r10.xxxx).w;
                    // DXBC 112: mad r11.xyzw, r7.xyxy, cb4[2564].xyxy, r9.ywxw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.ywxw));
                    r11.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 113: mad r7.zw, r7.xxxy, cb4[2564].xxxy, r9.zzzw
                    arithmetic = mad(asfloat(r7.xxxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.zzzw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 114: mov r10.w, r9.y
                    r10.w = (r9.yyyy).w;
                    // DXBC 115: mov r9.yw, r10.yyyz
                    r9.yw = (r10.yyyz).yw;
                    // DXBC 116: mad r12.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xyzy
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 117: mad r10.xyzw, r7.xyxy, cb4[2564].xyxy, r10.wywz
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r10.wywz));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 118: mad r9.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xwzw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xwzw));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 119: mul r14.xyzw, r8.xxxy, r13.zwyz
                    arithmetic = asfloat(r8.xxxy) * asfloat(r13.zwyz);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 120: mul r15.xyzw, r8.yyzz, r13.xyzw
                    arithmetic = asfloat(r8.yyzz) * asfloat(r13.xyzw);
                    r15.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 121: mul r4.w, r8.z, r13.y
                    arithmetic = asfloat(r8.zzzz) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 122: sample_c_lz r7.x, r11.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.x = asuint(arithmetic).x;
                    // DXBC 123: sample_c_lz r7.y, r11.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 124: mul r7.y, r7.y, r14.y
                    arithmetic = asfloat(r7.yyyy) * asfloat(r14.yyyy);
                    r7.y = asuint(arithmetic).y;
                    // DXBC 125: mad r7.x, r14.x, r7.x, r7.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r7.xxxx), asfloat(r7.yyyy));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 126: sample_c_lz r7.y, r7.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r7.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 127: mad r7.x, r14.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 128: sample_c_lz r7.y, r10.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 129: mad r7.x, r14.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 130: sample_c_lz r7.y, r12.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 131: mad r7.x, r15.x, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.xxxx), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 132: sample_c_lz r7.y, r12.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 133: mad r7.x, r15.y, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.yyyy), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 134: sample_c_lz r7.y, r10.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 135: mad r7.x, r15.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 136: sample_c_lz r7.y, r9.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 137: mad r7.x, r15.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 138: sample_c_lz r7.y, r9.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 139: mad r4.w, r4.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r4.w = asuint(arithmetic).w;
                    // DXBC 140: else
                } else {
                    // DXBC 141: sample_c_lz r4.w, r6.xzxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r6.xzxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 142: endif
                }
                // DXBC 143: add r6.x, l(0x3f800000), -cb4[r3.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x)) ^ 0x80000000u));
                r6.x = asuint(arithmetic).x;
                // DXBC 144: mad r3.w, r4.w, cb4[r3.w + 0].x, r6.x
                arithmetic = mad(asfloat(r4.wwww), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x))), asfloat(r6.xxxx));
                r3.w = asuint(arithmetic).w;
                // DXBC 145: ge r4.w, l(0x00000000), r6.w
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r6.wwww)) * 0xffffffffu)).w;
                // DXBC 146: ge r6.x, r6.w, l(0x3f800000)
                r6.x = ((uint4(asfloat(r6.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
                // DXBC 147: or r4.w, r4.w, r6.x
                r4.w = ((r4.wwww | r6.xxxx)).w;
                // DXBC 148: movc r6.y, r4.w, l(0x3f800000), r3.w
                r6.y = (LiveStageSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r3.wwww)).y;
                // DXBC 149: else
            } else {
                // DXBC 150: mov r6.y, l(0x3f800000)
                r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
                // DXBC 151: endif
            }
            // DXBC 152: endif
        }
        // DXBC 153: add r3.w, -r6.y, l(0x3f800000)
        arithmetic = asfloat((r6.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.w = asuint(arithmetic).w;
        // DXBC 154: mad r3.w, r3.x, r3.w, r6.y
        arithmetic = mad(asfloat(r3.xxxx), asfloat(r3.wwww), asfloat(r6.yyyy));
        r3.w = asuint(arithmetic).w;
        // DXBC 155: mad r6.xyz, r3.wwww, r1.yzwy, cb5[4].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r1.yzwy), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 156: mad r7.xyz, r3.wwww, r2.xyzx, cb5[5].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x))));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 157: add r7.xyz, -r6.xyzx, r7.xyzx
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r7.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 158: mad r6.xyz, r1.xxxx, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 159: add r7.xyz, -r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 160: mad r6.xyz, r1.xxxx, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 161: ishl r3.w, r3.z, l(0x00000002)
        r3.w = ((r3.zzzz << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).w;
        // DXBC 162: mul r7.xyzw, v3.yyyy, cb4[r3.w + 1537].xyzw
        arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][0][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][1][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][2][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][3][(asint(r3.w) + 1) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 163: mad r7.xyzw, cb4[r3.w + 1536].xyzw, v3.xxxx, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][0][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][1][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][2][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][3][(asint(r3.w) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 164: mad r7.xyzw, cb4[r3.w + 1538].xyzw, v3.zzzz, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][0][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][1][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][2][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][3][(asint(r3.w) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 165: add r7.xyzw, r7.xyzw, cb4[r3.w + 1539].xyzw
        arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][0][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][1][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][2][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][3][(asint(r3.w) + 3) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 166: ne r3.w, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.z + 0].z
        r3.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z)))) * 0xffffffffu)).w;
        // DXBC 167: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 168: dp3 r3.w, r7.xyzx, r7.xyzx
            arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
            r3.w = asuint(arithmetic).w;
            // DXBC 169: sqrt r3.w, r3.w
            arithmetic = sqrt(asfloat(r3.wwww));
            r3.w = asuint(arithmetic).w;
            // DXBC 170: min r3.w, r3.w, l(0x3f800000)
            arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r3.w = asuint(arithmetic).w;
            // DXBC 171: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 172: else
        } else {
            // DXBC 173: div r7.xy, r7.xyxx, r7.wwww
            arithmetic = asfloat(r7.xyxx) / asfloat(r7.wwww);
            r7.xy = asuint(arithmetic).xy;
            // DXBC 174: add r7.xy, r7.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r7.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r7.xy = asuint(arithmetic).xy;
            // DXBC 175: sample_b r7.xyzw, r7.xyxx, t2.xyzw, s2, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 176: add r3.w, -r7.w, l(0x3f800000)
            arithmetic = asfloat((r7.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.w = asuint(arithmetic).w;
            // DXBC 177: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 178: endif
        }
        // DXBC 179: add r3.w, r8.y, r8.x
        arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
        r3.w = asuint(arithmetic).w;
        // DXBC 180: add r8.w, r8.z, r3.w
        arithmetic = asfloat(r8.zzzz) + asfloat(r3.wwww);
        r8.w = asuint(arithmetic).w;
        // DXBC 181: lt r3.w, r8.w, r5.w
        r3.w = ((uint4(asfloat(r8.wwww) < asfloat(r5.wwww)) * 0xffffffffu)).w;
        // DXBC 182: movc r6.xyzw, r3.wwww, r8.xyzw, r5.xyzw
        r6.xyzw = (LiveStageSelect(r3.wwww, r8.xyzw, r5.xyzw)).xyzw;
        // DXBC 183: mul r7.xyz, r4.xyzx, r8.xyzx
        arithmetic = asfloat(r4.xyzx) * asfloat(r8.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 184: movc r4.xyz, r3.yyyy, r4.xyzx, r7.xyzx
        r4.xyz = (LiveStageSelect(r3.yyyy, r4.xyzx, r7.xyzx)).xyz;
        // DXBC 185: movc r5.xyzw, r3.yyyy, r6.xyzw, r5.xyzw
        r5.xyzw = (LiveStageSelect(r3.yyyy, r6.xyzw, r5.xyzw)).xyzw;
        // DXBC 186: iadd r3.z, r3.z, l(0x00000001)
        r3.z = ((r3.zzzz + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).z;
        // DXBC 187: endloop
    }
    // DXBC 188: mul o0.xyz, r4.xyzx, r5.xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(r5.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 189: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 190: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 7
// Native fragment blob 23, parameter blob 11, DXBC SHA256 07d73224cc0fcbe66f688afba2f51a279c935d8e9975037cd3cacc1033e1ba0e
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    uint4 r9 = 0u;
    uint4 r10 = 0u;
    uint4 r11 = 0u;
    uint4 r12 = 0u;
    uint4 r13 = 0u;
    uint4 r14 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord5.xyzw);
    v3.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ne r1.x, cb3[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 2: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 3: mad r1.xy, v2.xyxx, cb3[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 4: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: mad r1.zw, v2.xxxy, cb3[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v2.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 6: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 7: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 9: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 10: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 11: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 12: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 14: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 16: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 17: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 18: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 22: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 23: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 24: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 25: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 26: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 27: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 28: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 29: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 30: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 31: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 32: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 33: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 35: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: mul r3.xyz, r3.yxzy, cb3[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r4.xyz, r4.xyzx, cb3[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 39: mad r5.xyzw, r1.xyxy, cb3[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 40: mad r1.zw, r1.xxxy, cb3[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 41: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 42: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 43: mad r6.xyzw, r1.xyxy, cb3[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 44: mad r4.xyzw, r1.xyxy, cb3[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r3.xyzw, r1.xyxy, cb3[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 49: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 50: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 51: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 53: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 54: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 55: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 56: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 57: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 58: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 59: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 60: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 61: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 62: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 63: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 64: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 65: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 66: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 67: else
    } else {
        // DXBC 68: sample_c_lz r1.x, v2.xyxx, t0.xxxx, s0, v2.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v2.xyxx)).xy, (asfloat(v2.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 69: endif
    }
    // DXBC 70: add r1.y, -cb3[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 71: mad r1.x, r1.x, cb3[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 72: ge r1.y, l(0x00000000), v2.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v2.zzzz)) * 0xffffffffu)).y;
    // DXBC 73: ge r1.z, v2.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v2.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 74: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 75: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 76: mul r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 77: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 78: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 79: add r1.yzw, -v3.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v3.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 80: mov r2.x, cb0[64].z
    r2.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 81: mov r2.y, cb0[65].z
    r2.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 82: mov r2.z, cb0[66].z
    r2.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 83: dp3 r1.y, r1.yzwy, r2.xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 84: mad_sat r1.y, r1.y, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.y = asuint(arithmetic).y;
    // DXBC 85: lt r1.z, l(0x3f000000), cb5[1].x
    r1.z = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).z;
    // DXBC 86: mov r2.xyz, r0.xyzx
    r2.xyz = (r0.xyzx).xyz;
    // DXBC 87: mov r3.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r3.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 88: mov r1.w, l(0x00000000)
    r1.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 89: loop
    [loop] while (true) {
        // DXBC 90: ige r2.w, r1.w, r1.x
        r2.w = ((uint4(asint(r1.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 91: breakc_nz r2.w
        if ((r2.wwww).x != 0u) break;
        // DXBC 92: ftoi r2.w, cb4[r1.w + 0].w
        r2.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w)))))).w;
        // DXBC 93: ilt r2.w, r2.w, l(0x00000000)
        r2.w = ((uint4(asint(r2.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 94: if_nz r2.w
        if ((r2.wwww).x != 0u) {
            // DXBC 95: iadd r2.w, r1.w, l(0x00000001)
            r2.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 96: mov r1.w, r2.w
            r1.w = (r2.wwww).w;
            // DXBC 97: continue
            continue;
            // DXBC 98: endif
        }
        // DXBC 99: ftoi r2.w, cb4[r1.w + 2565].x
        r2.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)])))))).w;
        // DXBC 100: ftoi r4.x, cb4[r2.w + 0].w
        r4.x = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).x;
        // DXBC 101: ilt r4.y, r4.x, l(0x00000000)
        r4.y = ((uint4(asint(r4.xxxx) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
        // DXBC 102: if_nz r4.y
        if ((r4.yyyy).x != 0u) {
            // DXBC 103: mov r4.z, l(0x3f800000)
            r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
            // DXBC 104: endif
        }
        // DXBC 105: if_z r4.y
        if ((r4.yyyy).x == 0u) {
            // DXBC 106: ne r4.y, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
            r4.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).y;
            // DXBC 107: if_nz r4.y
            if ((r4.yyyy).x != 0u) {
                // DXBC 108: mad r5.xyz, -v3.zxyz, cb1[r2.w + 0].wwww, cb1[r2.w + 0].zxyz
                arithmetic = mad(asfloat((v3.zxyz ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].y), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z))));
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 109: dp3 r4.y, r5.xyzx, r5.xyzx
                arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
                r4.y = asuint(arithmetic).y;
                // DXBC 110: max r4.y, r4.y, l(0x38800000)
                arithmetic = max(asfloat(r4.yyyy), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r4.y = asuint(arithmetic).y;
                // DXBC 111: rsq r4.y, r4.y
                arithmetic = rsqrt(asfloat(r4.yyyy));
                r4.y = asuint(arithmetic).y;
                // DXBC 112: mul r5.xyz, r4.yyyy, r5.xyzx
                arithmetic = asfloat(r4.yyyy) * asfloat(r5.xyzx);
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 113: ge r6.xyz, |r5.xxzx|, |r5.yzyy|
                r6.xyz = ((uint4(asfloat((r5.xxzx & 0x7fffffffu)) >= asfloat((r5.yzyy & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 114: and r4.y, r6.y, r6.x
                r4.y = ((r6.yyyy & r6.xxxx)).y;
                // DXBC 115: lt r5.xyz, -r5.xzyx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r5.xyz = ((uint4(asfloat((r5.xzyx ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xyz;
                // DXBC 116: movc r5.xy, r5.xyxx, l(0x40a00000,0x40400000,0x00000000,0x00000000), l(0x40800000,0x40000000,0x00000000,0x00000000)
                r5.xy = (LiveStageSelect(r5.xyxx, uint4(0x40a00000u, 0x40400000u, 0x00000000u, 0x00000000u), uint4(0x40800000u, 0x40000000u, 0x00000000u, 0x00000000u))).xy;
                // DXBC 117: and r4.w, r5.z, l(0x3f800000)
                r4.w = ((r5.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 118: movc r4.w, r6.z, r5.y, r4.w
                r4.w = (LiveStageSelect(r6.zzzz, r5.yyyy, r4.wwww)).w;
                // DXBC 119: movc r4.y, r4.y, r5.x, r4.w
                r4.y = (LiveStageSelect(r4.yyyy, r5.xxxx, r4.wwww)).y;
                // DXBC 120: round_z r4.w, cb4[r2.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w))));
                r4.w = asuint(arithmetic).w;
                // DXBC 121: add r4.y, r4.y, r4.w
                arithmetic = asfloat(r4.yyyy) + asfloat(r4.wwww);
                r4.y = asuint(arithmetic).y;
                // DXBC 122: ftoi r4.x, r4.y
                r4.x = (asuint(int4(asfloat(r4.yyyy)))).x;
                // DXBC 123: endif
            }
            // DXBC 124: ishl r4.y, r4.x, l(0x00000002)
            r4.y = ((r4.xxxx << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).y;
            // DXBC 125: mul r5.xyzw, v3.yyyy, cb4[r4.y + 513].xyzw
            arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][0][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][1][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][2][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][3][(asint(r4.y) + 1) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 126: mad r5.xyzw, cb4[r4.y + 512].xyzw, v3.xxxx, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][0][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][1][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][2][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][3][(asint(r4.y) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 127: mad r5.xyzw, cb4[r4.y + 514].xyzw, v3.zzzz, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][0][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][1][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][2][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][3][(asint(r4.y) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 128: add r5.xyzw, r5.xyzw, cb4[r4.y + 515].xyzw
            arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][0][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][1][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][2][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][3][(asint(r4.y) + 3) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 129: div r5.xyz, r5.xyzx, r5.wwww
            arithmetic = asfloat(r5.xyzx) / asfloat(r5.wwww);
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 130: ge r4.yw, cb4[r4.x + 256].xxxz, r5.xxxy
            r4.yw = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].z))) >= asfloat(r5.xxxy)) * 0xffffffffu)).yw;
            // DXBC 131: ge r6.xy, r5.xyxx, cb4[r4.x + 256].ywyy
            r6.xy = ((uint4(asfloat(r5.xyxx) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].w), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y)))) * 0xffffffffu)).xy;
            // DXBC 132: or r4.x, r4.y, r6.x
            r4.x = ((r4.yyyy | r6.xxxx)).x;
            // DXBC 133: or r4.x, r4.w, r4.x
            r4.x = ((r4.wwww | r4.xxxx)).x;
            // DXBC 134: or r4.x, r6.y, r4.x
            r4.x = ((r6.yyyy | r4.xxxx)).x;
            // DXBC 135: if_z r4.x
            if ((r4.xxxx).x == 0u) {
                // DXBC 136: ne r4.x, l(0x00000000), cb4[r2.w + 0].y
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y)))) * 0xffffffffu)).x;
                // DXBC 137: if_nz r4.x
                if ((r4.xxxx).x != 0u) {
                    // DXBC 138: mad r4.xy, r5.xyxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 139: round_ni r4.xy, r4.xyxx
                    arithmetic = floor(asfloat(r4.xyxx));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 140: mad r6.xy, r5.xyxx, cb4[2564].zwzz, -r4.xyxx
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat((r4.xyxx ^ 0x80000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 141: add r7.xyzw, r6.xxyy, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r6.xxyy) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 142: mul r8.xyzw, r7.xxzz, r7.xxzz
                    arithmetic = asfloat(r7.xxzz) * asfloat(r7.xxzz);
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 143: mul r6.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3da3d70a, 0x3da3d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3da3d70au, 0x3da3d70au));
                    r6.zw = asuint(arithmetic).zw;
                    // DXBC 144: mad r7.xz, r8.xxzx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), -r6.xxyx
                    arithmetic = mad(asfloat(r8.xxzx), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat((r6.xxyx ^ 0x80000000u)));
                    r7.xz = asuint(arithmetic).xz;
                    // DXBC 145: add r8.xy, -r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat((r6.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 146: min r8.zw, r6.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r6.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 147: mad r8.zw, -r8.zzzw, r8.zzzw, r8.xxxy
                    arithmetic = mad(asfloat((r8.zzzw ^ 0x80000000u)), asfloat(r8.zzzw), asfloat(r8.xxxy));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 148: max r6.xy, r6.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r6.xyxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 149: mad r6.xy, -r6.xyxx, r6.xyxx, r7.ywyy
                    arithmetic = mad(asfloat((r6.xyxx ^ 0x80000000u)), asfloat(r6.xyxx), asfloat(r7.ywyy));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 150: add r8.zw, r8.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r8.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 151: add r6.xy, r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 152: mul r9.xy, r7.xzxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.xzxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 153: mul r10.xy, r8.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 154: mul r8.xy, r8.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 155: mul r11.xy, r6.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 156: mul r6.xy, r7.ywyy, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.ywyy) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 157: mov r9.z, r8.x
                    r9.z = (r8.xxxx).z;
                    // DXBC 158: mov r9.w, r6.x
                    r9.w = (r6.xxxx).w;
                    // DXBC 159: mov r10.z, r11.x
                    r10.z = (r11.xxxx).z;
                    // DXBC 160: mov r10.w, r6.z
                    r10.w = (r6.zzzz).w;
                    // DXBC 161: add r7.xyzw, r9.zwxz, r10.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r10.zwxz);
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 162: mov r8.z, r9.y
                    r8.z = (r9.yyyy).z;
                    // DXBC 163: mov r8.w, r6.y
                    r8.w = (r6.yyyy).w;
                    // DXBC 164: mov r11.z, r10.y
                    r11.z = (r10.yyyy).z;
                    // DXBC 165: mov r11.w, r6.w
                    r11.w = (r6.wwww).w;
                    // DXBC 166: add r6.xyz, r8.zywz, r11.zywz
                    arithmetic = asfloat(r8.zywz) + asfloat(r11.zywz);
                    r6.xyz = asuint(arithmetic).xyz;
                    // DXBC 167: div r8.xyz, r10.xzwx, r7.zwyz
                    arithmetic = asfloat(r10.xzwx) / asfloat(r7.zwyz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 168: add r8.xyz, r8.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 169: div r9.xyz, r11.zywz, r6.xyzx
                    arithmetic = asfloat(r11.zywz) / asfloat(r6.xyzx);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 170: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 171: mul r8.xyz, r8.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r8.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 172: mul r9.xyz, r9.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 173: mov r8.w, r9.x
                    r8.w = (r9.xxxx).w;
                    // DXBC 174: mad r10.xyzw, r4.xyxy, cb4[2564].xyxy, r8.ywxw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.ywxw));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 175: mad r11.xy, r4.xyxx, cb4[2564].xyxx, r8.zwzz
                    arithmetic = mad(asfloat(r4.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x))), asfloat(r8.zwzz));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 176: mov r9.w, r8.y
                    r9.w = (r8.yyyy).w;
                    // DXBC 177: mov r8.yw, r9.yyyz
                    r8.yw = (r9.yyyz).yw;
                    // DXBC 178: mad r12.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xyzy
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 179: mad r9.xyzw, r4.xyxy, cb4[2564].xyxy, r9.wywz
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.wywz));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 180: mad r8.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xwzw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xwzw));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 181: mul r13.xyzw, r6.xxxy, r7.zwyz
                    arithmetic = asfloat(r6.xxxy) * asfloat(r7.zwyz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 182: mul r14.xyzw, r6.yyzz, r7.xyzw
                    arithmetic = asfloat(r6.yyzz) * asfloat(r7.xyzw);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 183: mul r4.x, r6.z, r7.y
                    arithmetic = asfloat(r6.zzzz) * asfloat(r7.yyyy);
                    r4.x = asuint(arithmetic).x;
                    // DXBC 184: sample_c_lz r4.y, r10.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.y = asuint(arithmetic).y;
                    // DXBC 185: sample_c_lz r4.w, r10.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 186: mul r4.w, r4.w, r13.y
                    arithmetic = asfloat(r4.wwww) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 187: mad r4.y, r13.x, r4.y, r4.w
                    arithmetic = mad(asfloat(r13.xxxx), asfloat(r4.yyyy), asfloat(r4.wwww));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 188: sample_c_lz r4.w, r11.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 189: mad r4.y, r13.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 190: sample_c_lz r4.w, r9.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 191: mad r4.y, r13.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 192: sample_c_lz r4.w, r12.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 193: mad r4.y, r14.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 194: sample_c_lz r4.w, r12.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 195: mad r4.y, r14.y, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.yyyy), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 196: sample_c_lz r4.w, r9.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 197: mad r4.y, r14.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 198: sample_c_lz r4.w, r8.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 199: mad r4.y, r14.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 200: sample_c_lz r4.w, r8.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 201: mad r4.x, r4.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r4.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.x = asuint(arithmetic).x;
                    // DXBC 202: else
                } else {
                    // DXBC 203: sample_c_lz r4.x, r5.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.x = asuint(arithmetic).x;
                    // DXBC 204: endif
                }
                // DXBC 205: add r4.y, l(0x3f800000), -cb4[r2.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x)) ^ 0x80000000u));
                r4.y = asuint(arithmetic).y;
                // DXBC 206: mad r2.w, r4.x, cb4[r2.w + 0].x, r4.y
                arithmetic = mad(asfloat(r4.xxxx), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x))), asfloat(r4.yyyy));
                r2.w = asuint(arithmetic).w;
                // DXBC 207: ge r4.x, l(0x00000000), r5.z
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r5.zzzz)) * 0xffffffffu)).x;
                // DXBC 208: ge r4.y, r5.z, l(0x3f800000)
                r4.y = ((uint4(asfloat(r5.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).y;
                // DXBC 209: or r4.x, r4.y, r4.x
                r4.x = ((r4.yyyy | r4.xxxx)).x;
                // DXBC 210: movc r4.z, r4.x, l(0x3f800000), r2.w
                r4.z = (LiveStageSelect(r4.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r2.wwww)).z;
                // DXBC 211: else
            } else {
                // DXBC 212: mov r4.z, l(0x3f800000)
                r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
                // DXBC 213: endif
            }
            // DXBC 214: endif
        }
        // DXBC 215: add r2.w, -r4.z, l(0x3f800000)
        arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r2.w = asuint(arithmetic).w;
        // DXBC 216: mad r2.w, r1.y, r2.w, r4.z
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.wwww), asfloat(r4.zzzz));
        r2.w = asuint(arithmetic).w;
        // DXBC 217: ishl r4.x, r1.w, l(0x00000002)
        r4.x = ((r1.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
        // DXBC 218: mul r5.xyzw, v3.yyyy, cb4[r4.x + 1537].xyzw
        arithmetic = asfloat(v3.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][0][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][1][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][2][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][3][(asint(r4.x) + 1) % 4])));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 219: mad r5.xyzw, cb4[r4.x + 1536].xyzw, v3.xxxx, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][0][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][1][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][2][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][3][(asint(r4.x) + 0) % 4]))), asfloat(v3.xxxx), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 220: mad r5.xyzw, cb4[r4.x + 1538].xyzw, v3.zzzz, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][0][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][1][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][2][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][3][(asint(r4.x) + 2) % 4]))), asfloat(v3.zzzz), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 221: add r4.xyzw, r5.xyzw, cb4[r4.x + 1539].xyzw
        arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][0][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][1][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][2][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][3][(asint(r4.x) + 3) % 4])));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 222: ne r5.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r1.w + 0].z
        r5.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z)))) * 0xffffffffu)).x;
        // DXBC 223: if_nz r5.x
        if ((r5.xxxx).x != 0u) {
            // DXBC 224: dp3 r4.z, r4.xyzx, r4.xyzx
            arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
            r4.z = asuint(arithmetic).z;
            // DXBC 225: sqrt r4.z, r4.z
            arithmetic = sqrt(asfloat(r4.zzzz));
            r4.z = asuint(arithmetic).z;
            // DXBC 226: min r4.z, r4.z, l(0x3f800000)
            arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r4.z = asuint(arithmetic).z;
            // DXBC 227: max r5.xyz, r2.wwww, r4.zzzz
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.zzzz));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 228: else
        } else {
            // DXBC 229: div r4.xy, r4.xyxx, r4.wwww
            arithmetic = asfloat(r4.xyxx) / asfloat(r4.wwww);
            r4.xy = asuint(arithmetic).xy;
            // DXBC 230: add r4.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r4.xy = asuint(arithmetic).xy;
            // DXBC 231: sample_b r4.xyzw, r4.xyxx, t3.xyzw, s3, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r4.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r4.xyzw = asuint(arithmetic).xyzw;
            // DXBC 232: add r4.x, -r4.w, l(0x3f800000)
            arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r4.x = asuint(arithmetic).x;
            // DXBC 233: max r5.xyz, r2.wwww, r4.xxxx
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.xxxx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 234: endif
        }
        // DXBC 235: add r2.w, r5.y, r5.x
        arithmetic = asfloat(r5.yyyy) + asfloat(r5.xxxx);
        r2.w = asuint(arithmetic).w;
        // DXBC 236: add r5.w, r5.z, r2.w
        arithmetic = asfloat(r5.zzzz) + asfloat(r2.wwww);
        r5.w = asuint(arithmetic).w;
        // DXBC 237: lt r2.w, r5.w, r3.w
        r2.w = ((uint4(asfloat(r5.wwww) < asfloat(r3.wwww)) * 0xffffffffu)).w;
        // DXBC 238: movc r4.xyzw, r2.wwww, r5.xyzw, r3.xyzw
        r4.xyzw = (LiveStageSelect(r2.wwww, r5.xyzw, r3.xyzw)).xyzw;
        // DXBC 239: mul r5.xyz, r2.xyzx, r5.xyzx
        arithmetic = asfloat(r2.xyzx) * asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 240: movc r2.xyz, r1.zzzz, r2.xyzx, r5.xyzx
        r2.xyz = (LiveStageSelect(r1.zzzz, r2.xyzx, r5.xyzx)).xyz;
        // DXBC 241: movc r3.xyzw, r1.zzzz, r4.xyzw, r3.xyzw
        r3.xyzw = (LiveStageSelect(r1.zzzz, r4.xyzw, r3.xyzw)).xyzw;
        // DXBC 242: iadd r1.w, r1.w, l(0x00000001)
        r1.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 243: endloop
    }
    // DXBC 244: mul o0.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 245: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 246: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 8
// Native vertex blob 25, parameter blob 24, DXBC SHA256 d4e16cfd4baf3e4f2280318acdab465b98f4660ef970e8a29d68658893ea6d4e
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 9: mov o2.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 10: mov o3.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 11: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord5.xyzw = asfloat(o2).xyzw;
    result.texcoord6.xyz = asfloat(o3).xyz;
    return result;
}
#endif
