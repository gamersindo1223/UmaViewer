// Native source: Gallop/3D/Live/Stage/DefaultShadowNoAmbient
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultshadownoambient.shader
// Native pathID: 6508249305484500585
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 48, 124
float _AdditionalLightShadowRenderType;
// Native byte offsets: 16
float _ColorPower;
// Native byte offsets: 32
float4 _MainTex_ST;
// Native byte offsets: 0
float4 _MulColor0;
// Native byte offsets: 112
float3 _ShadowEndColor;
// Native byte offsets: 48
float3 _ShadowFadeCenter;
// Native byte offsets: 64
float3 _ShadowFadeFront;
// Native byte offsets: 80
float4 _ShadowFadeParam;
// Native byte offsets: 96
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
// Native vertex blob 1, parameter blob 0, DXBC SHA256 f8263d4bc044364d19d7a70f3f85bed07bb61c04bba84c2290424d160a285519
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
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
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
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
    // DXBC 9: mul r1.xyz, v2.xyzx, cb3[0].xyzx
    arithmetic = asfloat(v2.xyzx) * asfloat(uint4(asuint(_MulColor0.x), asuint(_MulColor0.y), asuint(_MulColor0.z), asuint(_MulColor0.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mul o2.xyz, r1.xyzx, cb3[1].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower), asuint(_ColorPower)));
    o2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o2.w, v2.w
    o2.w = (v2.wwww).w;
    // DXBC 12: mul r1.xyz, r0.yyyy, cb2[1].xyzx
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][1]), asuint(_MainLightWorldToShadow[0][1][1]), asuint(_MainLightWorldToShadow[0][2][1]), asuint(_MainLightWorldToShadow[0][0][1])));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r1.xyz, cb2[0].xyzx, r0.xxxx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][0]), asuint(_MainLightWorldToShadow[0][1][0]), asuint(_MainLightWorldToShadow[0][2][0]), asuint(_MainLightWorldToShadow[0][0][0]))), asfloat(r0.xxxx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mad r1.xyz, cb2[2].xyzx, r0.zzzz, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][2]), asuint(_MainLightWorldToShadow[0][1][2]), asuint(_MainLightWorldToShadow[0][2][2]), asuint(_MainLightWorldToShadow[0][0][2]))), asfloat(r0.zzzz), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 15: mov o4.xyz, r0.xyzx
    o4.xyz = (r0.xyzx).xyz;
    // DXBC 16: add o3.xyz, r1.xyzx, cb2[3].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat(uint4(asuint(_MainLightWorldToShadow[0][0][3]), asuint(_MainLightWorldToShadow[0][1][3]), asuint(_MainLightWorldToShadow[0][2][3]), asuint(_MainLightWorldToShadow[0][0][3])));
    o3.xyz = asuint(arithmetic).xyz;
    // DXBC 17: mov o3.w, l(0x00000000)
    o3.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 18: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord5.xyzw = asfloat(o3).xyzw;
    result.texcoord6.xyz = asfloat(o4).xyz;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 12, parameter blob 5, DXBC SHA256 d50ea9b9a4440b118db8c86c38be6df64580c9c1b4d757fb2fb93e7040369947
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul o0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 3: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 2
// Native fragment blob 14, parameter blob 6, DXBC SHA256 86f95ab4cc05bbc5c53022f31a25314fcf14f96a8fa8b16f13c97c41873e0f94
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: ne r1.x, cb1[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 3: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 4: mad r1.xy, v3.xyxx, cb1[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 6: mad r1.zw, v3.xxxy, cb1[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v3.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 7: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 10: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 11: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 12: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 14: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 16: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 17: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 18: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 22: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 23: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 24: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 25: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 26: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 27: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 28: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 29: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 30: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 31: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 32: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 33: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 35: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r3.xyz, r3.yxzy, cb1[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mul r4.xyz, r4.xyzx, cb1[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 39: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 40: mad r5.xyzw, r1.xyxy, cb1[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 41: mad r1.zw, r1.xxxy, cb1[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 42: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 43: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 44: mad r6.xyzw, r1.xyxy, cb1[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r4.xyzw, r1.xyxy, cb1[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mad r3.xyzw, r1.xyxy, cb1[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 49: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 50: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 51: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 53: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 54: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 55: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 56: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 57: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 58: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 59: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 60: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 61: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 62: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 63: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 64: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 65: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 66: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 67: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 68: else
    } else {
        // DXBC 69: sample_c_lz r1.x, v3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 70: endif
    }
    // DXBC 71: add r1.y, -cb1[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 72: mad r1.x, r1.x, cb1[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 73: ge r1.y, l(0x00000000), v3.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v3.zzzz)) * 0xffffffffu)).y;
    // DXBC 74: ge r1.z, v3.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v3.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 75: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 76: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 77: mul o0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 78: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 79: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 18, parameter blob 7, DXBC SHA256 ac313fd1455a0cb948f38b3457481c208c636750567cc32fb2deb8d3d28d6aae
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: ne r1.x, cb1[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 3: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 4: mad r1.xy, v3.xyxx, cb1[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 6: mad r1.zw, v3.xxxy, cb1[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v3.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 7: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 10: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 11: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 12: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 14: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 16: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 17: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 18: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 22: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 23: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 24: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 25: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 26: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 27: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 28: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 29: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 30: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 31: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 32: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 33: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 35: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r3.xyz, r3.yxzy, cb1[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mul r4.xyz, r4.xyzx, cb1[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 39: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 40: mad r5.xyzw, r1.xyxy, cb1[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 41: mad r1.zw, r1.xxxy, cb1[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 42: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 43: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 44: mad r6.xyzw, r1.xyxy, cb1[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r4.xyzw, r1.xyxy, cb1[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mad r3.xyzw, r1.xyxy, cb1[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 49: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 50: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 51: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 53: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 54: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 55: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 56: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 57: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 58: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 59: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 60: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 61: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 62: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 63: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 64: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 65: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 66: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 67: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 68: else
    } else {
        // DXBC 69: sample_c_lz r1.x, v3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 70: endif
    }
    // DXBC 71: add r1.y, -cb1[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 72: mad r1.x, r1.x, cb1[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 73: ge r1.y, l(0x00000000), v3.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v3.zzzz)) * 0xffffffffu)).y;
    // DXBC 74: ge r1.z, v3.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v3.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 75: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 76: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 77: add r1.yzw, v4.xxyz, -cb2[3].xxyz
    arithmetic = asfloat(v4.xxyz) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 78: dp3 r2.x, r1.yzwy, cb2[4].xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 79: mad r2.xyz, r2.xxxx, cb2[4].xyzx, -r1.yzwy
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r1.yzw, cb2[5].zzzz, r2.xxyz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xxyz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 81: dp3 r1.y, r1.yzwy, r1.yzwy
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 82: sqrt r1.y, r1.y
    arithmetic = sqrt(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 83: add r1.y, r1.y, -cb2[5].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 84: max r1.z, cb2[5].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.z = asuint(arithmetic).z;
    // DXBC 85: div_sat r1.y, r1.y, r1.z
    arithmetic = saturate(asfloat(r1.yyyy) / asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 86: add r1.z, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 87: add r1.y, -r1.z, r1.y
    arithmetic = asfloat((r1.zzzz ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 88: mad r1.y, cb2[5].w, r1.y, r1.z
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.yyyy), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 89: add r2.xyz, -cb2[6].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 90: mad r2.xyz, r1.xxxx, r2.xyzx, cb2[6].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 91: add r3.xyz, -cb2[7].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r1.xzw, r1.xxxx, r3.xxyz, cb2[7].xxyz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r3.xxyz), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z))));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 93: add r1.xzw, -r2.xxyz, r1.xxzw
    arithmetic = asfloat((r2.xxyz ^ 0x80000000u)) + asfloat(r1.xxzw);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 94: mad r1.xzw, r1.yyyy, r1.xxzw, r2.xxyz
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.xxzw), asfloat(r2.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 95: add r2.xyz, -r1.xzwx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r1.xyz, r1.yyyy, r2.xyzx, r1.xzwx
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.xyzx), asfloat(r1.xzwx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 97: mul o0.xyz, r0.xyzx, r1.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 98: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 99: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 4
// Native fragment blob 20, parameter blob 8, DXBC SHA256 6e079e6f063f56c39f6ae5566596fffeace027803f1e7c82ae1d3f0d832cb66b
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: ne r1.x, cb3[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 3: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 4: mad r1.xy, v3.xyxx, cb3[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 6: mad r1.zw, v3.xxxy, cb3[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v3.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 7: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 10: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 11: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 12: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 14: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 16: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 17: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 18: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 22: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 23: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 24: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 25: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 26: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 27: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 28: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 29: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 30: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 31: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 32: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 33: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 35: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r3.xyz, r3.yxzy, cb3[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mul r4.xyz, r4.xyzx, cb3[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 39: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 40: mad r5.xyzw, r1.xyxy, cb3[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 41: mad r1.zw, r1.xxxy, cb3[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 42: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 43: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 44: mad r6.xyzw, r1.xyxy, cb3[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r4.xyzw, r1.xyxy, cb3[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mad r3.xyzw, r1.xyxy, cb3[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 49: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 50: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 51: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 53: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 54: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 55: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 56: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 57: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 58: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 59: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 60: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 61: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 62: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 63: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 64: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 65: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 66: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 67: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 68: else
    } else {
        // DXBC 69: sample_c_lz r1.x, v3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 70: endif
    }
    // DXBC 71: add r1.y, -cb3[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 72: mad r1.x, r1.x, cb3[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 73: ge r1.y, l(0x00000000), v3.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v3.zzzz)) * 0xffffffffu)).y;
    // DXBC 74: ge r1.z, v3.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v3.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 75: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 76: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 77: add r1.yzw, v4.xxyz, -cb5[3].xxyz
    arithmetic = asfloat(v4.xxyz) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z)) ^ 0x80000000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 78: dp3 r2.x, r1.yzwy, cb5[4].xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 79: mad r2.xyz, r2.xxxx, cb5[4].xyzx, -r1.yzwy
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.yzwy ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 80: mad r1.yzw, cb5[5].zzzz, r2.xxyz, r1.yyzw
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xxyz), asfloat(r1.yyzw));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 81: dp3 r1.y, r1.yzwy, r1.yzwy
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r1.yzwy)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 82: sqrt r1.y, r1.y
    arithmetic = sqrt(asfloat(r1.yyyy));
    r1.y = asuint(arithmetic).y;
    // DXBC 83: add r1.y, r1.y, -cb5[5].x
    arithmetic = asfloat(r1.yyyy) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 84: max r1.z, cb5[5].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.z = asuint(arithmetic).z;
    // DXBC 85: div_sat r1.y, r1.y, r1.z
    arithmetic = saturate(asfloat(r1.yyyy) / asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 86: add r1.z, -r1.y, l(0x3f800000)
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 87: add r1.y, -r1.z, r1.y
    arithmetic = asfloat((r1.zzzz ^ 0x80000000u)) + asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 88: mad r1.y, cb5[5].w, r1.y, r1.z
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.yyyy), asfloat(r1.zzzz));
    r1.y = asuint(arithmetic).y;
    // DXBC 89: add r2.xyz, -cb5[6].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 90: mad r3.xyz, r1.xxxx, r2.xyzx, cb5[6].xyzx
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 91: add r4.xyz, -cb5[7].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r4.xyz = asuint(arithmetic).xyz;
    // DXBC 92: mad r1.xzw, r1.xxxx, r4.xxyz, cb5[7].xxyz
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r4.xxyz), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z))));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 93: add r1.xzw, -r3.xxyz, r1.xxzw
    arithmetic = asfloat((r3.xxyz ^ 0x80000000u)) + asfloat(r1.xxzw);
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 94: mad r1.xzw, r1.yyyy, r1.xxzw, r3.xxyz
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.xxzw), asfloat(r3.xxyz));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 95: add r3.xyz, -r1.xzwx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r1.xzwx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 96: mad r1.xzw, r1.yyyy, r3.xxyz, r1.xxzw
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r3.xxyz), asfloat(r1.xxzw));
    r1.xzw = asuint(arithmetic).xzw;
    // DXBC 97: mul r0.xyz, r0.xyzx, r1.xzwx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 98: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 99: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 100: add r3.xyz, -v4.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v4.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 101: mov r5.x, cb0[64].z
    r5.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 102: mov r5.y, cb0[65].z
    r5.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 103: mov r5.z, cb0[66].z
    r5.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 104: dp3 r1.z, r3.xyzx, r5.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
    r1.z = asuint(arithmetic).z;
    // DXBC 105: mad_sat r1.z, r1.z, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.zzzz), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.z = asuint(arithmetic).z;
    // DXBC 106: lt r1.w, l(0x3f000000), cb5[7].w
    r1.w = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).w;
    // DXBC 107: mov r3.xyz, r0.xyzx
    r3.xyz = (r0.xyzx).xyz;
    // DXBC 108: mov r5.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r5.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 109: mov r2.w, l(0x00000000)
    r2.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 110: loop
    [loop] while (true) {
        // DXBC 111: ige r3.w, r2.w, r1.x
        r3.w = ((uint4(asint(r2.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 112: breakc_nz r3.w
        if ((r3.wwww).x != 0u) break;
        // DXBC 113: ftoi r3.w, cb4[r2.w + 0].w
        r3.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).w;
        // DXBC 114: ilt r3.w, r3.w, l(0x00000000)
        r3.w = ((uint4(asint(r3.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 115: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 116: iadd r3.w, r2.w, l(0x00000001)
            r3.w = ((r2.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 117: mov r2.w, r3.w
            r2.w = (r3.wwww).w;
            // DXBC 118: continue
            continue;
            // DXBC 119: endif
        }
        // DXBC 120: ftoi r3.w, cb4[r2.w + 2565].x
        r3.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)]), asuint(_CustomLightIndices[(asint(r2.w) + 0)])))))).w;
        // DXBC 121: ftoi r4.w, cb4[r3.w + 0].w
        r4.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w)))))).w;
        // DXBC 122: ilt r6.x, r4.w, l(0x00000000)
        r6.x = ((uint4(asint(r4.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
        // DXBC 123: if_nz r6.x
        if ((r6.xxxx).x != 0u) {
            // DXBC 124: mov r6.y, l(0x3f800000)
            r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
            // DXBC 125: endif
        }
        // DXBC 126: if_z r6.x
        if ((r6.xxxx).x == 0u) {
            // DXBC 127: ne r6.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.w + 0].z
            r6.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z)))) * 0xffffffffu)).x;
            // DXBC 128: if_nz r6.x
            if ((r6.xxxx).x != 0u) {
                // DXBC 129: mad r6.xzw, -v4.zzxy, cb1[r3.w + 0].wwww, cb1[r3.w + 0].zzxy
                arithmetic = mad(asfloat((v4.zzxy ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].y))));
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 130: dp3 r7.x, r6.xzwx, r6.xzwx
                arithmetic = (dot((asfloat(r6.xzwx)).xyz, (asfloat(r6.xzwx)).xyz)).xxxx;
                r7.x = asuint(arithmetic).x;
                // DXBC 131: max r7.x, r7.x, l(0x38800000)
                arithmetic = max(asfloat(r7.xxxx), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r7.x = asuint(arithmetic).x;
                // DXBC 132: rsq r7.x, r7.x
                arithmetic = rsqrt(asfloat(r7.xxxx));
                r7.x = asuint(arithmetic).x;
                // DXBC 133: mul r6.xzw, r6.xxzw, r7.xxxx
                arithmetic = asfloat(r6.xxzw) * asfloat(r7.xxxx);
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 134: ge r7.xyz, |r6.xxwx|, |r6.zwzz|
                r7.xyz = ((uint4(asfloat((r6.xxwx & 0x7fffffffu)) >= asfloat((r6.zwzz & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 135: and r7.x, r7.y, r7.x
                r7.x = ((r7.yyyy & r7.xxxx)).x;
                // DXBC 136: lt r6.xzw, -r6.xxwz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r6.xzw = ((uint4(asfloat((r6.xxwz ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xzw;
                // DXBC 137: movc r6.xz, r6.xxzx, l(0x40a00000,0x00000000,0x40400000,0x00000000), l(0x40800000,0x00000000,0x40000000,0x00000000)
                r6.xz = (LiveStageSelect(r6.xxzx, uint4(0x40a00000u, 0x00000000u, 0x40400000u, 0x00000000u), uint4(0x40800000u, 0x00000000u, 0x40000000u, 0x00000000u))).xz;
                // DXBC 138: and r6.w, r6.w, l(0x3f800000)
                r6.w = ((r6.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 139: movc r6.z, r7.z, r6.z, r6.w
                r6.z = (LiveStageSelect(r7.zzzz, r6.zzzz, r6.wwww)).z;
                // DXBC 140: movc r6.x, r7.x, r6.x, r6.z
                r6.x = (LiveStageSelect(r7.xxxx, r6.xxxx, r6.zzzz)).x;
                // DXBC 141: round_z r6.z, cb4[r3.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w))));
                r6.z = asuint(arithmetic).z;
                // DXBC 142: add r6.x, r6.x, r6.z
                arithmetic = asfloat(r6.xxxx) + asfloat(r6.zzzz);
                r6.x = asuint(arithmetic).x;
                // DXBC 143: ftoi r4.w, r6.x
                r4.w = (asuint(int4(asfloat(r6.xxxx)))).w;
                // DXBC 144: endif
            }
            // DXBC 145: ishl r6.x, r4.w, l(0x00000002)
            r6.x = ((r4.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
            // DXBC 146: mul r7.xyzw, v4.yyyy, cb4[r6.x + 513].xyzw
            arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][0][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][1][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][2][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][3][(asint(r6.x) + 1) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 147: mad r7.xyzw, cb4[r6.x + 512].xyzw, v4.xxxx, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][0][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][1][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][2][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][3][(asint(r6.x) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 148: mad r7.xyzw, cb4[r6.x + 514].xyzw, v4.zzzz, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][0][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][1][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][2][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][3][(asint(r6.x) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 149: add r7.xyzw, r7.xyzw, cb4[r6.x + 515].xyzw
            arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][0][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][1][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][2][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][3][(asint(r6.x) + 3) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 150: div r6.xzw, r7.xxyz, r7.wwww
            arithmetic = asfloat(r7.xxyz) / asfloat(r7.wwww);
            r6.xzw = asuint(arithmetic).xzw;
            // DXBC 151: ge r7.xy, cb4[r4.w + 256].xzxx, r6.xzxx
            r7.xy = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].z), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x))) >= asfloat(r6.xzxx)) * 0xffffffffu)).xy;
            // DXBC 152: ge r7.zw, r6.xxxz, cb4[r4.w + 256].yyyw
            r7.zw = ((uint4(asfloat(r6.xxxz) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].w)))) * 0xffffffffu)).zw;
            // DXBC 153: or r4.w, r7.z, r7.x
            r4.w = ((r7.zzzz | r7.xxxx)).w;
            // DXBC 154: or r4.w, r7.y, r4.w
            r4.w = ((r7.yyyy | r4.wwww)).w;
            // DXBC 155: or r4.w, r7.w, r4.w
            r4.w = ((r7.wwww | r4.wwww)).w;
            // DXBC 156: if_z r4.w
            if ((r4.wwww).x == 0u) {
                // DXBC 157: ne r4.w, l(0x00000000), cb4[r3.w + 0].y
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y)))) * 0xffffffffu)).w;
                // DXBC 158: if_nz r4.w
                if ((r4.wwww).x != 0u) {
                    // DXBC 159: mad r7.xy, r6.xzxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r6.xzxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 160: round_ni r7.xy, r7.xyxx
                    arithmetic = floor(asfloat(r7.xyxx));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 161: mad r7.zw, r6.xxxz, cb4[2564].zzzw, -r7.xxxy
                    arithmetic = mad(asfloat(r6.xxxz), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w))), asfloat((r7.xxxy ^ 0x80000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 162: add r8.xyzw, r7.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r7.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 163: mul r9.xyzw, r8.xxzz, r8.xxzz
                    arithmetic = asfloat(r8.xxzz) * asfloat(r8.xxzz);
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 164: mul r8.xz, r9.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
                    arithmetic = asfloat(r9.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
                    r8.xz = asuint(arithmetic).xz;
                    // DXBC 165: mad r9.xy, r9.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r7.zwzz
                    arithmetic = mad(asfloat(r9.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r7.zwzz ^ 0x80000000u)));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 166: add r9.zw, -r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat((r7.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r9.zw = asuint(arithmetic).zw;
                    // DXBC 167: min r10.xy, r7.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r7.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 168: mad r10.xy, -r10.xyxx, r10.xyxx, r9.zwzz
                    arithmetic = mad(asfloat((r10.xyxx ^ 0x80000000u)), asfloat(r10.xyxx), asfloat(r9.zwzz));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 169: max r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r7.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 170: mad r7.zw, -r7.zzzw, r7.zzzw, r8.yyyw
                    arithmetic = mad(asfloat((r7.zzzw ^ 0x80000000u)), asfloat(r7.zzzw), asfloat(r8.yyyw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 171: add r10.xy, r10.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 172: add r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r7.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 173: mul r11.xy, r9.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 174: mul r9.xy, r9.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 175: mul r10.xy, r10.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 176: mul r12.xy, r7.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r12.xy = asuint(arithmetic).xy;
                    // DXBC 177: mul r7.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 178: mov r11.z, r10.x
                    r11.z = (r10.xxxx).z;
                    // DXBC 179: mov r11.w, r7.z
                    r11.w = (r7.zzzz).w;
                    // DXBC 180: mov r9.z, r12.x
                    r9.z = (r12.xxxx).z;
                    // DXBC 181: mov r9.w, r8.x
                    r9.w = (r8.xxxx).w;
                    // DXBC 182: add r13.xyzw, r9.zwxz, r11.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r11.zwxz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 183: mov r10.z, r11.y
                    r10.z = (r11.yyyy).z;
                    // DXBC 184: mov r10.w, r7.w
                    r10.w = (r7.wwww).w;
                    // DXBC 185: mov r12.z, r9.y
                    r12.z = (r9.yyyy).z;
                    // DXBC 186: mov r12.w, r8.z
                    r12.w = (r8.zzzz).w;
                    // DXBC 187: add r8.xyz, r10.zywz, r12.zywz
                    arithmetic = asfloat(r10.zywz) + asfloat(r12.zywz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 188: div r9.xyz, r9.xzwx, r13.zwyz
                    arithmetic = asfloat(r9.xzwx) / asfloat(r13.zwyz);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 189: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 190: div r10.xyz, r12.zywz, r8.xyzx
                    arithmetic = asfloat(r12.zywz) / asfloat(r8.xyzx);
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 191: add r10.xyz, r10.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r10.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 192: mul r9.xyz, r9.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r9.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 193: mul r10.xyz, r10.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r10.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 194: mov r9.w, r10.x
                    r9.w = (r10.xxxx).w;
                    // DXBC 195: mad r11.xyzw, r7.xyxy, cb4[2564].xyxy, r9.ywxw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.ywxw));
                    r11.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 196: mad r7.zw, r7.xxxy, cb4[2564].xxxy, r9.zzzw
                    arithmetic = mad(asfloat(r7.xxxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.zzzw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 197: mov r10.w, r9.y
                    r10.w = (r9.yyyy).w;
                    // DXBC 198: mov r9.yw, r10.yyyz
                    r9.yw = (r10.yyyz).yw;
                    // DXBC 199: mad r12.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xyzy
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 200: mad r10.xyzw, r7.xyxy, cb4[2564].xyxy, r10.wywz
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r10.wywz));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 201: mad r9.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xwzw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xwzw));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 202: mul r14.xyzw, r8.xxxy, r13.zwyz
                    arithmetic = asfloat(r8.xxxy) * asfloat(r13.zwyz);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 203: mul r15.xyzw, r8.yyzz, r13.xyzw
                    arithmetic = asfloat(r8.yyzz) * asfloat(r13.xyzw);
                    r15.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 204: mul r4.w, r8.z, r13.y
                    arithmetic = asfloat(r8.zzzz) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 205: sample_c_lz r7.x, r11.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.x = asuint(arithmetic).x;
                    // DXBC 206: sample_c_lz r7.y, r11.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 207: mul r7.y, r7.y, r14.y
                    arithmetic = asfloat(r7.yyyy) * asfloat(r14.yyyy);
                    r7.y = asuint(arithmetic).y;
                    // DXBC 208: mad r7.x, r14.x, r7.x, r7.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r7.xxxx), asfloat(r7.yyyy));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 209: sample_c_lz r7.y, r7.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r7.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 210: mad r7.x, r14.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 211: sample_c_lz r7.y, r10.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 212: mad r7.x, r14.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 213: sample_c_lz r7.y, r12.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 214: mad r7.x, r15.x, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.xxxx), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 215: sample_c_lz r7.y, r12.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 216: mad r7.x, r15.y, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.yyyy), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 217: sample_c_lz r7.y, r10.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 218: mad r7.x, r15.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 219: sample_c_lz r7.y, r9.xyxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 220: mad r7.x, r15.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 221: sample_c_lz r7.y, r9.zwzz, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 222: mad r4.w, r4.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r4.w = asuint(arithmetic).w;
                    // DXBC 223: else
                } else {
                    // DXBC 224: sample_c_lz r4.w, r6.xzxx, t1.xxxx, s1, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r6.xzxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 225: endif
                }
                // DXBC 226: add r6.x, l(0x3f800000), -cb4[r3.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x)) ^ 0x80000000u));
                r6.x = asuint(arithmetic).x;
                // DXBC 227: mad r3.w, r4.w, cb4[r3.w + 0].x, r6.x
                arithmetic = mad(asfloat(r4.wwww), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x))), asfloat(r6.xxxx));
                r3.w = asuint(arithmetic).w;
                // DXBC 228: ge r4.w, l(0x00000000), r6.w
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r6.wwww)) * 0xffffffffu)).w;
                // DXBC 229: ge r6.x, r6.w, l(0x3f800000)
                r6.x = ((uint4(asfloat(r6.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
                // DXBC 230: or r4.w, r4.w, r6.x
                r4.w = ((r4.wwww | r6.xxxx)).w;
                // DXBC 231: movc r6.y, r4.w, l(0x3f800000), r3.w
                r6.y = (LiveStageSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r3.wwww)).y;
                // DXBC 232: else
            } else {
                // DXBC 233: mov r6.y, l(0x3f800000)
                r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
                // DXBC 234: endif
            }
            // DXBC 235: endif
        }
        // DXBC 236: add r3.w, -r6.y, l(0x3f800000)
        arithmetic = asfloat((r6.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.w = asuint(arithmetic).w;
        // DXBC 237: mad r3.w, r1.z, r3.w, r6.y
        arithmetic = mad(asfloat(r1.zzzz), asfloat(r3.wwww), asfloat(r6.yyyy));
        r3.w = asuint(arithmetic).w;
        // DXBC 238: mad r6.xyz, r3.wwww, r2.xyzx, cb5[6].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 239: mad r7.xyz, r3.wwww, r4.xyzx, cb5[7].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r4.xyzx), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x))));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 240: add r7.xyz, -r6.xyzx, r7.xyzx
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r7.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 241: mad r6.xyz, r1.yyyy, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 242: add r7.xyz, -r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 243: mad r6.xyz, r1.yyyy, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 244: ishl r3.w, r2.w, l(0x00000002)
        r3.w = ((r2.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).w;
        // DXBC 245: mul r7.xyzw, v4.yyyy, cb4[r3.w + 1537].xyzw
        arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][0][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][1][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][2][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][3][(asint(r3.w) + 1) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 246: mad r7.xyzw, cb4[r3.w + 1536].xyzw, v4.xxxx, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][0][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][1][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][2][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][3][(asint(r3.w) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 247: mad r7.xyzw, cb4[r3.w + 1538].xyzw, v4.zzzz, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][0][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][1][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][2][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][3][(asint(r3.w) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 248: add r7.xyzw, r7.xyzw, cb4[r3.w + 1539].xyzw
        arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][0][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][1][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][2][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][3][(asint(r3.w) + 3) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 249: ne r3.w, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
        r3.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).w;
        // DXBC 250: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 251: dp3 r3.w, r7.xyzx, r7.xyzx
            arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
            r3.w = asuint(arithmetic).w;
            // DXBC 252: sqrt r3.w, r3.w
            arithmetic = sqrt(asfloat(r3.wwww));
            r3.w = asuint(arithmetic).w;
            // DXBC 253: min r3.w, r3.w, l(0x3f800000)
            arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r3.w = asuint(arithmetic).w;
            // DXBC 254: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 255: else
        } else {
            // DXBC 256: div r7.xy, r7.xyxx, r7.wwww
            arithmetic = asfloat(r7.xyxx) / asfloat(r7.wwww);
            r7.xy = asuint(arithmetic).xy;
            // DXBC 257: add r7.xy, r7.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r7.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r7.xy = asuint(arithmetic).xy;
            // DXBC 258: sample_b r7.xyzw, r7.xyxx, t3.xyzw, s3, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 259: add r3.w, -r7.w, l(0x3f800000)
            arithmetic = asfloat((r7.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.w = asuint(arithmetic).w;
            // DXBC 260: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 261: endif
        }
        // DXBC 262: add r3.w, r8.y, r8.x
        arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
        r3.w = asuint(arithmetic).w;
        // DXBC 263: add r8.w, r8.z, r3.w
        arithmetic = asfloat(r8.zzzz) + asfloat(r3.wwww);
        r8.w = asuint(arithmetic).w;
        // DXBC 264: lt r3.w, r8.w, r5.w
        r3.w = ((uint4(asfloat(r8.wwww) < asfloat(r5.wwww)) * 0xffffffffu)).w;
        // DXBC 265: movc r6.xyzw, r3.wwww, r8.xyzw, r5.xyzw
        r6.xyzw = (LiveStageSelect(r3.wwww, r8.xyzw, r5.xyzw)).xyzw;
        // DXBC 266: mul r7.xyz, r3.xyzx, r8.xyzx
        arithmetic = asfloat(r3.xyzx) * asfloat(r8.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 267: movc r3.xyz, r1.wwww, r3.xyzx, r7.xyzx
        r3.xyz = (LiveStageSelect(r1.wwww, r3.xyzx, r7.xyzx)).xyz;
        // DXBC 268: movc r5.xyzw, r1.wwww, r6.xyzw, r5.xyzw
        r5.xyzw = (LiveStageSelect(r1.wwww, r6.xyzw, r5.xyzw)).xyzw;
        // DXBC 269: iadd r2.w, r2.w, l(0x00000001)
        r2.w = ((r2.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 270: endloop
    }
    // DXBC 271: mul o0.xyz, r3.xyzx, r5.xyzx
    arithmetic = asfloat(r3.xyzx) * asfloat(r5.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 272: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 273: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 5
// Native fragment blob 21, parameter blob 9, DXBC SHA256 76a2f404cf923c5dc7672124fa0dd258a542aa727011a79f27bc312637e1df4b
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 3: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 4: add r1.yzw, -v4.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v4.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 5: mov r2.x, cb0[64].z
    r2.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 6: mov r2.y, cb0[65].z
    r2.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 7: mov r2.z, cb0[66].z
    r2.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 8: dp3 r1.y, r1.yzwy, r2.xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 9: mad_sat r1.y, r1.y, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.y = asuint(arithmetic).y;
    // DXBC 10: lt r1.z, l(0x3f000000), cb5[3].x
    r1.z = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).z;
    // DXBC 11: mov r2.xyz, r0.xyzx
    r2.xyz = (r0.xyzx).xyz;
    // DXBC 12: mov r3.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r3.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 13: mov r1.w, l(0x00000000)
    r1.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 14: loop
    [loop] while (true) {
        // DXBC 15: ige r2.w, r1.w, r1.x
        r2.w = ((uint4(asint(r1.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 16: breakc_nz r2.w
        if ((r2.wwww).x != 0u) break;
        // DXBC 17: ftoi r2.w, cb4[r1.w + 0].w
        r2.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w)))))).w;
        // DXBC 18: ilt r2.w, r2.w, l(0x00000000)
        r2.w = ((uint4(asint(r2.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 19: if_nz r2.w
        if ((r2.wwww).x != 0u) {
            // DXBC 20: iadd r2.w, r1.w, l(0x00000001)
            r2.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 21: mov r1.w, r2.w
            r1.w = (r2.wwww).w;
            // DXBC 22: continue
            continue;
            // DXBC 23: endif
        }
        // DXBC 24: ftoi r2.w, cb4[r1.w + 2565].x
        r2.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)])))))).w;
        // DXBC 25: ftoi r4.x, cb4[r2.w + 0].w
        r4.x = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).x;
        // DXBC 26: ilt r4.y, r4.x, l(0x00000000)
        r4.y = ((uint4(asint(r4.xxxx) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
        // DXBC 27: if_nz r4.y
        if ((r4.yyyy).x != 0u) {
            // DXBC 28: mov r4.z, l(0x3f800000)
            r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
            // DXBC 29: endif
        }
        // DXBC 30: if_z r4.y
        if ((r4.yyyy).x == 0u) {
            // DXBC 31: ne r4.y, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
            r4.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).y;
            // DXBC 32: if_nz r4.y
            if ((r4.yyyy).x != 0u) {
                // DXBC 33: mad r5.xyz, -v4.zxyz, cb1[r2.w + 0].wwww, cb1[r2.w + 0].zxyz
                arithmetic = mad(asfloat((v4.zxyz ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].y), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z))));
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 34: dp3 r4.y, r5.xyzx, r5.xyzx
                arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
                r4.y = asuint(arithmetic).y;
                // DXBC 35: max r4.y, r4.y, l(0x38800000)
                arithmetic = max(asfloat(r4.yyyy), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r4.y = asuint(arithmetic).y;
                // DXBC 36: rsq r4.y, r4.y
                arithmetic = rsqrt(asfloat(r4.yyyy));
                r4.y = asuint(arithmetic).y;
                // DXBC 37: mul r5.xyz, r4.yyyy, r5.xyzx
                arithmetic = asfloat(r4.yyyy) * asfloat(r5.xyzx);
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 38: ge r6.xyz, |r5.xxzx|, |r5.yzyy|
                r6.xyz = ((uint4(asfloat((r5.xxzx & 0x7fffffffu)) >= asfloat((r5.yzyy & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 39: and r4.y, r6.y, r6.x
                r4.y = ((r6.yyyy & r6.xxxx)).y;
                // DXBC 40: lt r5.xyz, -r5.xzyx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r5.xyz = ((uint4(asfloat((r5.xzyx ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xyz;
                // DXBC 41: movc r5.xy, r5.xyxx, l(0x40a00000,0x40400000,0x00000000,0x00000000), l(0x40800000,0x40000000,0x00000000,0x00000000)
                r5.xy = (LiveStageSelect(r5.xyxx, uint4(0x40a00000u, 0x40400000u, 0x00000000u, 0x00000000u), uint4(0x40800000u, 0x40000000u, 0x00000000u, 0x00000000u))).xy;
                // DXBC 42: and r4.w, r5.z, l(0x3f800000)
                r4.w = ((r5.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 43: movc r4.w, r6.z, r5.y, r4.w
                r4.w = (LiveStageSelect(r6.zzzz, r5.yyyy, r4.wwww)).w;
                // DXBC 44: movc r4.y, r4.y, r5.x, r4.w
                r4.y = (LiveStageSelect(r4.yyyy, r5.xxxx, r4.wwww)).y;
                // DXBC 45: round_z r4.w, cb4[r2.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w))));
                r4.w = asuint(arithmetic).w;
                // DXBC 46: add r4.y, r4.y, r4.w
                arithmetic = asfloat(r4.yyyy) + asfloat(r4.wwww);
                r4.y = asuint(arithmetic).y;
                // DXBC 47: ftoi r4.x, r4.y
                r4.x = (asuint(int4(asfloat(r4.yyyy)))).x;
                // DXBC 48: endif
            }
            // DXBC 49: ishl r4.y, r4.x, l(0x00000002)
            r4.y = ((r4.xxxx << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).y;
            // DXBC 50: mul r5.xyzw, v4.yyyy, cb4[r4.y + 513].xyzw
            arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][0][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][1][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][2][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][3][(asint(r4.y) + 1) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 51: mad r5.xyzw, cb4[r4.y + 512].xyzw, v4.xxxx, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][0][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][1][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][2][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][3][(asint(r4.y) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 52: mad r5.xyzw, cb4[r4.y + 514].xyzw, v4.zzzz, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][0][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][1][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][2][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][3][(asint(r4.y) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 53: add r5.xyzw, r5.xyzw, cb4[r4.y + 515].xyzw
            arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][0][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][1][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][2][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][3][(asint(r4.y) + 3) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 54: div r5.xyz, r5.xyzx, r5.wwww
            arithmetic = asfloat(r5.xyzx) / asfloat(r5.wwww);
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 55: ge r4.yw, cb4[r4.x + 256].xxxz, r5.xxxy
            r4.yw = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].z))) >= asfloat(r5.xxxy)) * 0xffffffffu)).yw;
            // DXBC 56: ge r6.xy, r5.xyxx, cb4[r4.x + 256].ywyy
            r6.xy = ((uint4(asfloat(r5.xyxx) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].w), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y)))) * 0xffffffffu)).xy;
            // DXBC 57: or r4.x, r4.y, r6.x
            r4.x = ((r4.yyyy | r6.xxxx)).x;
            // DXBC 58: or r4.x, r4.w, r4.x
            r4.x = ((r4.wwww | r4.xxxx)).x;
            // DXBC 59: or r4.x, r6.y, r4.x
            r4.x = ((r6.yyyy | r4.xxxx)).x;
            // DXBC 60: if_z r4.x
            if ((r4.xxxx).x == 0u) {
                // DXBC 61: ne r4.x, l(0x00000000), cb4[r2.w + 0].y
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y)))) * 0xffffffffu)).x;
                // DXBC 62: if_nz r4.x
                if ((r4.xxxx).x != 0u) {
                    // DXBC 63: mad r4.xy, r5.xyxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 64: round_ni r4.xy, r4.xyxx
                    arithmetic = floor(asfloat(r4.xyxx));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 65: mad r6.xy, r5.xyxx, cb4[2564].zwzz, -r4.xyxx
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat((r4.xyxx ^ 0x80000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 66: add r7.xyzw, r6.xxyy, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r6.xxyy) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 67: mul r8.xyzw, r7.xxzz, r7.xxzz
                    arithmetic = asfloat(r7.xxzz) * asfloat(r7.xxzz);
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 68: mul r6.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3da3d70a, 0x3da3d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3da3d70au, 0x3da3d70au));
                    r6.zw = asuint(arithmetic).zw;
                    // DXBC 69: mad r7.xz, r8.xxzx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), -r6.xxyx
                    arithmetic = mad(asfloat(r8.xxzx), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat((r6.xxyx ^ 0x80000000u)));
                    r7.xz = asuint(arithmetic).xz;
                    // DXBC 70: add r8.xy, -r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat((r6.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 71: min r8.zw, r6.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r6.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 72: mad r8.zw, -r8.zzzw, r8.zzzw, r8.xxxy
                    arithmetic = mad(asfloat((r8.zzzw ^ 0x80000000u)), asfloat(r8.zzzw), asfloat(r8.xxxy));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 73: max r6.xy, r6.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r6.xyxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 74: mad r6.xy, -r6.xyxx, r6.xyxx, r7.ywyy
                    arithmetic = mad(asfloat((r6.xyxx ^ 0x80000000u)), asfloat(r6.xyxx), asfloat(r7.ywyy));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 75: add r8.zw, r8.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r8.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 76: add r6.xy, r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 77: mul r9.xy, r7.xzxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.xzxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 78: mul r10.xy, r8.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 79: mul r8.xy, r8.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 80: mul r11.xy, r6.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 81: mul r6.xy, r7.ywyy, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.ywyy) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 82: mov r9.z, r8.x
                    r9.z = (r8.xxxx).z;
                    // DXBC 83: mov r9.w, r6.x
                    r9.w = (r6.xxxx).w;
                    // DXBC 84: mov r10.z, r11.x
                    r10.z = (r11.xxxx).z;
                    // DXBC 85: mov r10.w, r6.z
                    r10.w = (r6.zzzz).w;
                    // DXBC 86: add r7.xyzw, r9.zwxz, r10.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r10.zwxz);
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 87: mov r8.z, r9.y
                    r8.z = (r9.yyyy).z;
                    // DXBC 88: mov r8.w, r6.y
                    r8.w = (r6.yyyy).w;
                    // DXBC 89: mov r11.z, r10.y
                    r11.z = (r10.yyyy).z;
                    // DXBC 90: mov r11.w, r6.w
                    r11.w = (r6.wwww).w;
                    // DXBC 91: add r6.xyz, r8.zywz, r11.zywz
                    arithmetic = asfloat(r8.zywz) + asfloat(r11.zywz);
                    r6.xyz = asuint(arithmetic).xyz;
                    // DXBC 92: div r8.xyz, r10.xzwx, r7.zwyz
                    arithmetic = asfloat(r10.xzwx) / asfloat(r7.zwyz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 93: add r8.xyz, r8.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 94: div r9.xyz, r11.zywz, r6.xyzx
                    arithmetic = asfloat(r11.zywz) / asfloat(r6.xyzx);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 95: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 96: mul r8.xyz, r8.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r8.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 97: mul r9.xyz, r9.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 98: mov r8.w, r9.x
                    r8.w = (r9.xxxx).w;
                    // DXBC 99: mad r10.xyzw, r4.xyxy, cb4[2564].xyxy, r8.ywxw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.ywxw));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 100: mad r11.xy, r4.xyxx, cb4[2564].xyxx, r8.zwzz
                    arithmetic = mad(asfloat(r4.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x))), asfloat(r8.zwzz));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 101: mov r9.w, r8.y
                    r9.w = (r8.yyyy).w;
                    // DXBC 102: mov r8.yw, r9.yyyz
                    r8.yw = (r9.yyyz).yw;
                    // DXBC 103: mad r12.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xyzy
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 104: mad r9.xyzw, r4.xyxy, cb4[2564].xyxy, r9.wywz
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.wywz));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 105: mad r8.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xwzw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xwzw));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 106: mul r13.xyzw, r6.xxxy, r7.zwyz
                    arithmetic = asfloat(r6.xxxy) * asfloat(r7.zwyz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 107: mul r14.xyzw, r6.yyzz, r7.xyzw
                    arithmetic = asfloat(r6.yyzz) * asfloat(r7.xyzw);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 108: mul r4.x, r6.z, r7.y
                    arithmetic = asfloat(r6.zzzz) * asfloat(r7.yyyy);
                    r4.x = asuint(arithmetic).x;
                    // DXBC 109: sample_c_lz r4.y, r10.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.y = asuint(arithmetic).y;
                    // DXBC 110: sample_c_lz r4.w, r10.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 111: mul r4.w, r4.w, r13.y
                    arithmetic = asfloat(r4.wwww) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 112: mad r4.y, r13.x, r4.y, r4.w
                    arithmetic = mad(asfloat(r13.xxxx), asfloat(r4.yyyy), asfloat(r4.wwww));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 113: sample_c_lz r4.w, r11.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 114: mad r4.y, r13.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 115: sample_c_lz r4.w, r9.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 116: mad r4.y, r13.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 117: sample_c_lz r4.w, r12.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 118: mad r4.y, r14.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 119: sample_c_lz r4.w, r12.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 120: mad r4.y, r14.y, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.yyyy), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 121: sample_c_lz r4.w, r9.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 122: mad r4.y, r14.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 123: sample_c_lz r4.w, r8.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 124: mad r4.y, r14.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 125: sample_c_lz r4.w, r8.zwzz, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 126: mad r4.x, r4.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r4.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.x = asuint(arithmetic).x;
                    // DXBC 127: else
                } else {
                    // DXBC 128: sample_c_lz r4.x, r5.xyxx, t0.xxxx, s0, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.x = asuint(arithmetic).x;
                    // DXBC 129: endif
                }
                // DXBC 130: add r4.y, l(0x3f800000), -cb4[r2.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x)) ^ 0x80000000u));
                r4.y = asuint(arithmetic).y;
                // DXBC 131: mad r2.w, r4.x, cb4[r2.w + 0].x, r4.y
                arithmetic = mad(asfloat(r4.xxxx), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x))), asfloat(r4.yyyy));
                r2.w = asuint(arithmetic).w;
                // DXBC 132: ge r4.x, l(0x00000000), r5.z
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r5.zzzz)) * 0xffffffffu)).x;
                // DXBC 133: ge r4.y, r5.z, l(0x3f800000)
                r4.y = ((uint4(asfloat(r5.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).y;
                // DXBC 134: or r4.x, r4.y, r4.x
                r4.x = ((r4.yyyy | r4.xxxx)).x;
                // DXBC 135: movc r4.z, r4.x, l(0x3f800000), r2.w
                r4.z = (LiveStageSelect(r4.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r2.wwww)).z;
                // DXBC 136: else
            } else {
                // DXBC 137: mov r4.z, l(0x3f800000)
                r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
                // DXBC 138: endif
            }
            // DXBC 139: endif
        }
        // DXBC 140: add r2.w, -r4.z, l(0x3f800000)
        arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r2.w = asuint(arithmetic).w;
        // DXBC 141: mad r2.w, r1.y, r2.w, r4.z
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.wwww), asfloat(r4.zzzz));
        r2.w = asuint(arithmetic).w;
        // DXBC 142: ishl r4.x, r1.w, l(0x00000002)
        r4.x = ((r1.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
        // DXBC 143: mul r5.xyzw, v4.yyyy, cb4[r4.x + 1537].xyzw
        arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][0][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][1][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][2][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][3][(asint(r4.x) + 1) % 4])));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 144: mad r5.xyzw, cb4[r4.x + 1536].xyzw, v4.xxxx, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][0][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][1][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][2][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][3][(asint(r4.x) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 145: mad r5.xyzw, cb4[r4.x + 1538].xyzw, v4.zzzz, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][0][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][1][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][2][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][3][(asint(r4.x) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 146: add r4.xyzw, r5.xyzw, cb4[r4.x + 1539].xyzw
        arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][0][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][1][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][2][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][3][(asint(r4.x) + 3) % 4])));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 147: ne r5.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r1.w + 0].z
        r5.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z)))) * 0xffffffffu)).x;
        // DXBC 148: if_nz r5.x
        if ((r5.xxxx).x != 0u) {
            // DXBC 149: dp3 r4.z, r4.xyzx, r4.xyzx
            arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
            r4.z = asuint(arithmetic).z;
            // DXBC 150: sqrt r4.z, r4.z
            arithmetic = sqrt(asfloat(r4.zzzz));
            r4.z = asuint(arithmetic).z;
            // DXBC 151: min r4.z, r4.z, l(0x3f800000)
            arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r4.z = asuint(arithmetic).z;
            // DXBC 152: max r5.xyz, r2.wwww, r4.zzzz
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.zzzz));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 153: else
        } else {
            // DXBC 154: div r4.xy, r4.xyxx, r4.wwww
            arithmetic = asfloat(r4.xyxx) / asfloat(r4.wwww);
            r4.xy = asuint(arithmetic).xy;
            // DXBC 155: add r4.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r4.xy = asuint(arithmetic).xy;
            // DXBC 156: sample_b r4.xyzw, r4.xyxx, t2.xyzw, s2, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r4.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r4.xyzw = asuint(arithmetic).xyzw;
            // DXBC 157: add r4.x, -r4.w, l(0x3f800000)
            arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r4.x = asuint(arithmetic).x;
            // DXBC 158: max r5.xyz, r2.wwww, r4.xxxx
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.xxxx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 159: endif
        }
        // DXBC 160: add r2.w, r5.y, r5.x
        arithmetic = asfloat(r5.yyyy) + asfloat(r5.xxxx);
        r2.w = asuint(arithmetic).w;
        // DXBC 161: add r5.w, r5.z, r2.w
        arithmetic = asfloat(r5.zzzz) + asfloat(r2.wwww);
        r5.w = asuint(arithmetic).w;
        // DXBC 162: lt r2.w, r5.w, r3.w
        r2.w = ((uint4(asfloat(r5.wwww) < asfloat(r3.wwww)) * 0xffffffffu)).w;
        // DXBC 163: movc r4.xyzw, r2.wwww, r5.xyzw, r3.xyzw
        r4.xyzw = (LiveStageSelect(r2.wwww, r5.xyzw, r3.xyzw)).xyzw;
        // DXBC 164: mul r5.xyz, r2.xyzx, r5.xyzx
        arithmetic = asfloat(r2.xyzx) * asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 165: movc r2.xyz, r1.zzzz, r2.xyzx, r5.xyzx
        r2.xyz = (LiveStageSelect(r1.zzzz, r2.xyzx, r5.xyzx)).xyz;
        // DXBC 166: movc r3.xyzw, r1.zzzz, r4.xyzw, r3.xyzw
        r3.xyzw = (LiveStageSelect(r1.zzzz, r4.xyzw, r3.xyzw)).xyzw;
        // DXBC 167: iadd r1.w, r1.w, l(0x00000001)
        r1.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 168: endloop
    }
    // DXBC 169: mul o0.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 170: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 171: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 6
// Native fragment blob 22, parameter blob 10, DXBC SHA256 d1a84f9ad6c9db8558e8aa79f9e47717d156d43aa474f274b171b62d384a9dc6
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: add r1.xyz, v4.xyzx, -cb5[3].xyzx
    arithmetic = asfloat(v4.xyzx) + asfloat((uint4(asuint(_ShadowFadeCenter.x), asuint(_ShadowFadeCenter.y), asuint(_ShadowFadeCenter.z), asuint(_ShadowFadeCenter.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 3: dp3 r1.w, r1.xyzx, cb5[4].xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x)))).xyz)).xxxx;
    r1.w = asuint(arithmetic).w;
    // DXBC 4: mad r2.xyz, r1.wwww, cb5[4].xyzx, -r1.xyzx
    arithmetic = mad(asfloat(r1.wwww), asfloat(uint4(asuint(_ShadowFadeFront.x), asuint(_ShadowFadeFront.y), asuint(_ShadowFadeFront.z), asuint(_ShadowFadeFront.x))), asfloat((r1.xyzx ^ 0x80000000u)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 5: mad r1.xyz, cb5[5].zzzz, r2.xyzx, r1.xyzx
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z), asuint(_ShadowFadeParam.z))), asfloat(r2.xyzx), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: dp3 r1.x, r1.xyzx, r1.xyzx
    arithmetic = (dot((asfloat(r1.xyzx)).xyz, (asfloat(r1.xyzx)).xyz)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 7: sqrt r1.x, r1.x
    arithmetic = sqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 8: add r1.x, r1.x, -cb5[5].x
    arithmetic = asfloat(r1.xxxx) + asfloat((uint4(asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x), asuint(_ShadowFadeParam.x)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 9: max r1.y, cb5[5].y, l(0x3a83126f)
    arithmetic = max(asfloat(uint4(asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y), asuint(_ShadowFadeParam.y))), asfloat(uint4(0x3a83126fu, 0x3a83126fu, 0x3a83126fu, 0x3a83126fu)));
    r1.y = asuint(arithmetic).y;
    // DXBC 10: div_sat r1.x, r1.x, r1.y
    arithmetic = saturate(asfloat(r1.xxxx) / asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 11: add r1.y, -r1.x, l(0x3f800000)
    arithmetic = asfloat((r1.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 12: add r1.x, -r1.y, r1.x
    arithmetic = asfloat((r1.yyyy ^ 0x80000000u)) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 13: mad r1.x, cb5[5].w, r1.x, r1.y
    arithmetic = mad(asfloat(uint4(asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w), asuint(_ShadowFadeParam.w))), asfloat(r1.xxxx), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 14: add r1.yzw, -cb5[6].xxyz, l(0x00000000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z)) ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 15: add r2.xyz, -cb5[7].xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 16: min r2.w, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r2.w = asuint(arithmetic).w;
    // DXBC 17: ftoi r2.w, r2.w
    r2.w = (asuint(int4(asfloat(r2.wwww)))).w;
    // DXBC 18: add r3.xyz, -v4.xyzx, cb0[20].xyzx
    arithmetic = asfloat((v4.xyzx ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z), asuint(_WorldSpaceCameraPos.x)));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 19: mov r4.x, cb0[64].z
    r4.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 20: mov r4.y, cb0[65].z
    r4.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 21: mov r4.z, cb0[66].z
    r4.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 22: dp3 r3.x, r3.xyzx, r4.xyzx
    arithmetic = (dot((asfloat(r3.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
    r3.x = asuint(arithmetic).x;
    // DXBC 23: mad_sat r3.x, r3.x, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r3.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r3.x = asuint(arithmetic).x;
    // DXBC 24: lt r3.y, l(0x3f000000), cb5[7].w
    r3.y = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).y;
    // DXBC 25: mov r4.xyz, r0.xyzx
    r4.xyz = (r0.xyzx).xyz;
    // DXBC 26: mov r5.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r5.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 27: mov r3.z, l(0x00000000)
    r3.z = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).z;
    // DXBC 28: loop
    [loop] while (true) {
        // DXBC 29: ige r3.w, r3.z, r2.w
        r3.w = ((uint4(asint(r3.zzzz) >= asint(r2.wwww)) * 0xffffffffu)).w;
        // DXBC 30: breakc_nz r3.w
        if ((r3.wwww).x != 0u) break;
        // DXBC 31: ftoi r3.w, cb4[r3.z + 0].w
        r3.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].w)))))).w;
        // DXBC 32: ilt r3.w, r3.w, l(0x00000000)
        r3.w = ((uint4(asint(r3.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 33: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 34: iadd r3.w, r3.z, l(0x00000001)
            r3.w = ((r3.zzzz + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 35: mov r3.z, r3.w
            r3.z = (r3.wwww).z;
            // DXBC 36: continue
            continue;
            // DXBC 37: endif
        }
        // DXBC 38: ftoi r3.w, cb4[r3.z + 2565].x
        r3.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)]), asuint(_CustomLightIndices[(asint(r3.z) + 0)])))))).w;
        // DXBC 39: ftoi r4.w, cb4[r3.w + 0].w
        r4.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w)))))).w;
        // DXBC 40: ilt r6.x, r4.w, l(0x00000000)
        r6.x = ((uint4(asint(r4.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
        // DXBC 41: if_nz r6.x
        if ((r6.xxxx).x != 0u) {
            // DXBC 42: mov r6.y, l(0x3f800000)
            r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
            // DXBC 43: endif
        }
        // DXBC 44: if_z r6.x
        if ((r6.xxxx).x == 0u) {
            // DXBC 45: ne r6.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.w + 0].z
            r6.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].z)))) * 0xffffffffu)).x;
            // DXBC 46: if_nz r6.x
            if ((r6.xxxx).x != 0u) {
                // DXBC 47: mad r6.xzw, -v4.zzxy, cb1[r3.w + 0].wwww, cb1[r3.w + 0].zzxy
                arithmetic = mad(asfloat((v4.zzxy ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r3.w) + 0)].y))));
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 48: dp3 r7.x, r6.xzwx, r6.xzwx
                arithmetic = (dot((asfloat(r6.xzwx)).xyz, (asfloat(r6.xzwx)).xyz)).xxxx;
                r7.x = asuint(arithmetic).x;
                // DXBC 49: max r7.x, r7.x, l(0x38800000)
                arithmetic = max(asfloat(r7.xxxx), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r7.x = asuint(arithmetic).x;
                // DXBC 50: rsq r7.x, r7.x
                arithmetic = rsqrt(asfloat(r7.xxxx));
                r7.x = asuint(arithmetic).x;
                // DXBC 51: mul r6.xzw, r6.xxzw, r7.xxxx
                arithmetic = asfloat(r6.xxzw) * asfloat(r7.xxxx);
                r6.xzw = asuint(arithmetic).xzw;
                // DXBC 52: ge r7.xyz, |r6.xxwx|, |r6.zwzz|
                r7.xyz = ((uint4(asfloat((r6.xxwx & 0x7fffffffu)) >= asfloat((r6.zwzz & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 53: and r7.x, r7.y, r7.x
                r7.x = ((r7.yyyy & r7.xxxx)).x;
                // DXBC 54: lt r6.xzw, -r6.xxwz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r6.xzw = ((uint4(asfloat((r6.xxwz ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xzw;
                // DXBC 55: movc r6.xz, r6.xxzx, l(0x40a00000,0x00000000,0x40400000,0x00000000), l(0x40800000,0x00000000,0x40000000,0x00000000)
                r6.xz = (LiveStageSelect(r6.xxzx, uint4(0x40a00000u, 0x00000000u, 0x40400000u, 0x00000000u), uint4(0x40800000u, 0x00000000u, 0x40000000u, 0x00000000u))).xz;
                // DXBC 56: and r6.w, r6.w, l(0x3f800000)
                r6.w = ((r6.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 57: movc r6.z, r7.z, r6.z, r6.w
                r6.z = (LiveStageSelect(r7.zzzz, r6.zzzz, r6.wwww)).z;
                // DXBC 58: movc r6.x, r7.x, r6.x, r6.z
                r6.x = (LiveStageSelect(r7.xxxx, r6.xxxx, r6.zzzz)).x;
                // DXBC 59: round_z r6.z, cb4[r3.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].w))));
                r6.z = asuint(arithmetic).z;
                // DXBC 60: add r6.x, r6.x, r6.z
                arithmetic = asfloat(r6.xxxx) + asfloat(r6.zzzz);
                r6.x = asuint(arithmetic).x;
                // DXBC 61: ftoi r4.w, r6.x
                r4.w = (asuint(int4(asfloat(r6.xxxx)))).w;
                // DXBC 62: endif
            }
            // DXBC 63: ishl r6.x, r4.w, l(0x00000002)
            r6.x = ((r4.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
            // DXBC 64: mul r7.xyzw, v4.yyyy, cb4[r6.x + 513].xyzw
            arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][0][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][1][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][2][(asint(r6.x) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 1) / 4][3][(asint(r6.x) + 1) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 65: mad r7.xyzw, cb4[r6.x + 512].xyzw, v4.xxxx, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][0][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][1][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][2][(asint(r6.x) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 0) / 4][3][(asint(r6.x) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 66: mad r7.xyzw, cb4[r6.x + 514].xyzw, v4.zzzz, r7.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][0][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][1][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][2][(asint(r6.x) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 2) / 4][3][(asint(r6.x) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r7.xyzw));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 67: add r7.xyzw, r7.xyzw, cb4[r6.x + 515].xyzw
            arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][0][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][1][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][2][(asint(r6.x) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r6.x) + 3) / 4][3][(asint(r6.x) + 3) % 4])));
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 68: div r6.xzw, r7.xxyz, r7.wwww
            arithmetic = asfloat(r7.xxyz) / asfloat(r7.wwww);
            r6.xzw = asuint(arithmetic).xzw;
            // DXBC 69: ge r7.xy, cb4[r4.w + 256].xzxx, r6.xzxx
            r7.xy = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].z), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].x))) >= asfloat(r6.xzxx)) * 0xffffffffu)).xy;
            // DXBC 70: ge r7.zw, r6.xxxz, cb4[r4.w + 256].yyyw
            r7.zw = ((uint4(asfloat(r6.xxxz) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.w) + 0)].w)))) * 0xffffffffu)).zw;
            // DXBC 71: or r4.w, r7.z, r7.x
            r4.w = ((r7.zzzz | r7.xxxx)).w;
            // DXBC 72: or r4.w, r7.y, r4.w
            r4.w = ((r7.yyyy | r4.wwww)).w;
            // DXBC 73: or r4.w, r7.w, r4.w
            r4.w = ((r7.wwww | r4.wwww)).w;
            // DXBC 74: if_z r4.w
            if ((r4.wwww).x == 0u) {
                // DXBC 75: ne r4.w, l(0x00000000), cb4[r3.w + 0].y
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].y)))) * 0xffffffffu)).w;
                // DXBC 76: if_nz r4.w
                if ((r4.wwww).x != 0u) {
                    // DXBC 77: mad r7.xy, r6.xzxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r6.xzxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 78: round_ni r7.xy, r7.xyxx
                    arithmetic = floor(asfloat(r7.xyxx));
                    r7.xy = asuint(arithmetic).xy;
                    // DXBC 79: mad r7.zw, r6.xxxz, cb4[2564].zzzw, -r7.xxxy
                    arithmetic = mad(asfloat(r6.xxxz), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w))), asfloat((r7.xxxy ^ 0x80000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 80: add r8.xyzw, r7.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r7.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 81: mul r9.xyzw, r8.xxzz, r8.xxzz
                    arithmetic = asfloat(r8.xxzz) * asfloat(r8.xxzz);
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 82: mul r8.xz, r9.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
                    arithmetic = asfloat(r9.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
                    r8.xz = asuint(arithmetic).xz;
                    // DXBC 83: mad r9.xy, r9.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r7.zwzz
                    arithmetic = mad(asfloat(r9.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r7.zwzz ^ 0x80000000u)));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 84: add r9.zw, -r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat((r7.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r9.zw = asuint(arithmetic).zw;
                    // DXBC 85: min r10.xy, r7.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r7.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 86: mad r10.xy, -r10.xyxx, r10.xyxx, r9.zwzz
                    arithmetic = mad(asfloat((r10.xyxx ^ 0x80000000u)), asfloat(r10.xyxx), asfloat(r9.zwzz));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 87: max r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r7.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 88: mad r7.zw, -r7.zzzw, r7.zzzw, r8.yyyw
                    arithmetic = mad(asfloat((r7.zzzw ^ 0x80000000u)), asfloat(r7.zzzw), asfloat(r8.yyyw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 89: add r10.xy, r10.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 90: add r7.zw, r7.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r7.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 91: mul r11.xy, r9.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 92: mul r9.xy, r9.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r9.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 93: mul r10.xy, r10.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r10.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 94: mul r12.xy, r7.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r12.xy = asuint(arithmetic).xy;
                    // DXBC 95: mul r7.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 96: mov r11.z, r10.x
                    r11.z = (r10.xxxx).z;
                    // DXBC 97: mov r11.w, r7.z
                    r11.w = (r7.zzzz).w;
                    // DXBC 98: mov r9.z, r12.x
                    r9.z = (r12.xxxx).z;
                    // DXBC 99: mov r9.w, r8.x
                    r9.w = (r8.xxxx).w;
                    // DXBC 100: add r13.xyzw, r9.zwxz, r11.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r11.zwxz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 101: mov r10.z, r11.y
                    r10.z = (r11.yyyy).z;
                    // DXBC 102: mov r10.w, r7.w
                    r10.w = (r7.wwww).w;
                    // DXBC 103: mov r12.z, r9.y
                    r12.z = (r9.yyyy).z;
                    // DXBC 104: mov r12.w, r8.z
                    r12.w = (r8.zzzz).w;
                    // DXBC 105: add r8.xyz, r10.zywz, r12.zywz
                    arithmetic = asfloat(r10.zywz) + asfloat(r12.zywz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 106: div r9.xyz, r9.xzwx, r13.zwyz
                    arithmetic = asfloat(r9.xzwx) / asfloat(r13.zwyz);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 107: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 108: div r10.xyz, r12.zywz, r8.xyzx
                    arithmetic = asfloat(r12.zywz) / asfloat(r8.xyzx);
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 109: add r10.xyz, r10.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r10.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 110: mul r9.xyz, r9.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r9.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 111: mul r10.xyz, r10.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r10.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r10.xyz = asuint(arithmetic).xyz;
                    // DXBC 112: mov r9.w, r10.x
                    r9.w = (r10.xxxx).w;
                    // DXBC 113: mad r11.xyzw, r7.xyxy, cb4[2564].xyxy, r9.ywxw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.ywxw));
                    r11.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 114: mad r7.zw, r7.xxxy, cb4[2564].xxxy, r9.zzzw
                    arithmetic = mad(asfloat(r7.xxxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.zzzw));
                    r7.zw = asuint(arithmetic).zw;
                    // DXBC 115: mov r10.w, r9.y
                    r10.w = (r9.yyyy).w;
                    // DXBC 116: mov r9.yw, r10.yyyz
                    r9.yw = (r10.yyyz).yw;
                    // DXBC 117: mad r12.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xyzy
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 118: mad r10.xyzw, r7.xyxy, cb4[2564].xyxy, r10.wywz
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r10.wywz));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 119: mad r9.xyzw, r7.xyxy, cb4[2564].xyxy, r9.xwzw
                    arithmetic = mad(asfloat(r7.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.xwzw));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 120: mul r14.xyzw, r8.xxxy, r13.zwyz
                    arithmetic = asfloat(r8.xxxy) * asfloat(r13.zwyz);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 121: mul r15.xyzw, r8.yyzz, r13.xyzw
                    arithmetic = asfloat(r8.yyzz) * asfloat(r13.xyzw);
                    r15.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 122: mul r4.w, r8.z, r13.y
                    arithmetic = asfloat(r8.zzzz) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 123: sample_c_lz r7.x, r11.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.x = asuint(arithmetic).x;
                    // DXBC 124: sample_c_lz r7.y, r11.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 125: mul r7.y, r7.y, r14.y
                    arithmetic = asfloat(r7.yyyy) * asfloat(r14.yyyy);
                    r7.y = asuint(arithmetic).y;
                    // DXBC 126: mad r7.x, r14.x, r7.x, r7.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r7.xxxx), asfloat(r7.yyyy));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 127: sample_c_lz r7.y, r7.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r7.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 128: mad r7.x, r14.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 129: sample_c_lz r7.y, r10.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 130: mad r7.x, r14.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 131: sample_c_lz r7.y, r12.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 132: mad r7.x, r15.x, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.xxxx), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 133: sample_c_lz r7.y, r12.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 134: mad r7.x, r15.y, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.yyyy), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 135: sample_c_lz r7.y, r10.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 136: mad r7.x, r15.z, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.zzzz), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 137: sample_c_lz r7.y, r9.xyxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 138: mad r7.x, r15.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r15.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r7.x = asuint(arithmetic).x;
                    // DXBC 139: sample_c_lz r7.y, r9.zwzz, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r7.y = asuint(arithmetic).y;
                    // DXBC 140: mad r4.w, r4.w, r7.y, r7.x
                    arithmetic = mad(asfloat(r4.wwww), asfloat(r7.yyyy), asfloat(r7.xxxx));
                    r4.w = asuint(arithmetic).w;
                    // DXBC 141: else
                } else {
                    // DXBC 142: sample_c_lz r4.w, r6.xzxx, t0.xxxx, s0, r6.w
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r6.xzxx)).xy, (asfloat(r6.wwww)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 143: endif
                }
                // DXBC 144: add r6.x, l(0x3f800000), -cb4[r3.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x)) ^ 0x80000000u));
                r6.x = asuint(arithmetic).x;
                // DXBC 145: mad r3.w, r4.w, cb4[r3.w + 0].x, r6.x
                arithmetic = mad(asfloat(r4.wwww), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r3.w) + 0)].x))), asfloat(r6.xxxx));
                r3.w = asuint(arithmetic).w;
                // DXBC 146: ge r4.w, l(0x00000000), r6.w
                r4.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r6.wwww)) * 0xffffffffu)).w;
                // DXBC 147: ge r6.x, r6.w, l(0x3f800000)
                r6.x = ((uint4(asfloat(r6.wwww) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).x;
                // DXBC 148: or r4.w, r4.w, r6.x
                r4.w = ((r4.wwww | r6.xxxx)).w;
                // DXBC 149: movc r6.y, r4.w, l(0x3f800000), r3.w
                r6.y = (LiveStageSelect(r4.wwww, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r3.wwww)).y;
                // DXBC 150: else
            } else {
                // DXBC 151: mov r6.y, l(0x3f800000)
                r6.y = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).y;
                // DXBC 152: endif
            }
            // DXBC 153: endif
        }
        // DXBC 154: add r3.w, -r6.y, l(0x3f800000)
        arithmetic = asfloat((r6.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r3.w = asuint(arithmetic).w;
        // DXBC 155: mad r3.w, r3.x, r3.w, r6.y
        arithmetic = mad(asfloat(r3.xxxx), asfloat(r3.wwww), asfloat(r6.yyyy));
        r3.w = asuint(arithmetic).w;
        // DXBC 156: mad r6.xyz, r3.wwww, r1.yzwy, cb5[6].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r1.yzwy), asfloat(uint4(asuint(_ShadowStartColor.x), asuint(_ShadowStartColor.y), asuint(_ShadowStartColor.z), asuint(_ShadowStartColor.x))));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 157: mad r7.xyz, r3.wwww, r2.xyzx, cb5[7].xyzx
        arithmetic = mad(asfloat(r3.wwww), asfloat(r2.xyzx), asfloat(uint4(asuint(_ShadowEndColor.x), asuint(_ShadowEndColor.y), asuint(_ShadowEndColor.z), asuint(_ShadowEndColor.x))));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 158: add r7.xyz, -r6.xyzx, r7.xyzx
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(r7.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 159: mad r6.xyz, r1.xxxx, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 160: add r7.xyz, -r6.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
        arithmetic = asfloat((r6.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 161: mad r6.xyz, r1.xxxx, r7.xyzx, r6.xyzx
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r7.xyzx), asfloat(r6.xyzx));
        r6.xyz = asuint(arithmetic).xyz;
        // DXBC 162: ishl r3.w, r3.z, l(0x00000002)
        r3.w = ((r3.zzzz << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).w;
        // DXBC 163: mul r7.xyzw, v4.yyyy, cb4[r3.w + 1537].xyzw
        arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][0][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][1][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][2][(asint(r3.w) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 1) / 4][3][(asint(r3.w) + 1) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 164: mad r7.xyzw, cb4[r3.w + 1536].xyzw, v4.xxxx, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][0][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][1][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][2][(asint(r3.w) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 0) / 4][3][(asint(r3.w) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 165: mad r7.xyzw, cb4[r3.w + 1538].xyzw, v4.zzzz, r7.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][0][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][1][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][2][(asint(r3.w) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 2) / 4][3][(asint(r3.w) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r7.xyzw));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 166: add r7.xyzw, r7.xyzw, cb4[r3.w + 1539].xyzw
        arithmetic = asfloat(r7.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][0][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][1][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][2][(asint(r3.w) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r3.w) + 3) / 4][3][(asint(r3.w) + 3) % 4])));
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 167: ne r3.w, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r3.z + 0].z
        r3.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z), asuint(_AdditionalShadowParams[(asint(r3.z) + 0)].z)))) * 0xffffffffu)).w;
        // DXBC 168: if_nz r3.w
        if ((r3.wwww).x != 0u) {
            // DXBC 169: dp3 r3.w, r7.xyzx, r7.xyzx
            arithmetic = (dot((asfloat(r7.xyzx)).xyz, (asfloat(r7.xyzx)).xyz)).xxxx;
            r3.w = asuint(arithmetic).w;
            // DXBC 170: sqrt r3.w, r3.w
            arithmetic = sqrt(asfloat(r3.wwww));
            r3.w = asuint(arithmetic).w;
            // DXBC 171: min r3.w, r3.w, l(0x3f800000)
            arithmetic = min(asfloat(r3.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r3.w = asuint(arithmetic).w;
            // DXBC 172: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 173: else
        } else {
            // DXBC 174: div r7.xy, r7.xyxx, r7.wwww
            arithmetic = asfloat(r7.xyxx) / asfloat(r7.wwww);
            r7.xy = asuint(arithmetic).xy;
            // DXBC 175: add r7.xy, r7.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r7.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r7.xy = asuint(arithmetic).xy;
            // DXBC 176: sample_b r7.xyzw, r7.xyxx, t2.xyzw, s2, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r7.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r7.xyzw = asuint(arithmetic).xyzw;
            // DXBC 177: add r3.w, -r7.w, l(0x3f800000)
            arithmetic = asfloat((r7.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r3.w = asuint(arithmetic).w;
            // DXBC 178: max r8.xyz, r6.xyzx, r3.wwww
            arithmetic = max(asfloat(r6.xyzx), asfloat(r3.wwww));
            r8.xyz = asuint(arithmetic).xyz;
            // DXBC 179: endif
        }
        // DXBC 180: add r3.w, r8.y, r8.x
        arithmetic = asfloat(r8.yyyy) + asfloat(r8.xxxx);
        r3.w = asuint(arithmetic).w;
        // DXBC 181: add r8.w, r8.z, r3.w
        arithmetic = asfloat(r8.zzzz) + asfloat(r3.wwww);
        r8.w = asuint(arithmetic).w;
        // DXBC 182: lt r3.w, r8.w, r5.w
        r3.w = ((uint4(asfloat(r8.wwww) < asfloat(r5.wwww)) * 0xffffffffu)).w;
        // DXBC 183: movc r6.xyzw, r3.wwww, r8.xyzw, r5.xyzw
        r6.xyzw = (LiveStageSelect(r3.wwww, r8.xyzw, r5.xyzw)).xyzw;
        // DXBC 184: mul r7.xyz, r4.xyzx, r8.xyzx
        arithmetic = asfloat(r4.xyzx) * asfloat(r8.xyzx);
        r7.xyz = asuint(arithmetic).xyz;
        // DXBC 185: movc r4.xyz, r3.yyyy, r4.xyzx, r7.xyzx
        r4.xyz = (LiveStageSelect(r3.yyyy, r4.xyzx, r7.xyzx)).xyz;
        // DXBC 186: movc r5.xyzw, r3.yyyy, r6.xyzw, r5.xyzw
        r5.xyzw = (LiveStageSelect(r3.yyyy, r6.xyzw, r5.xyzw)).xyzw;
        // DXBC 187: iadd r3.z, r3.z, l(0x00000001)
        r3.z = ((r3.zzzz + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).z;
        // DXBC 188: endloop
    }
    // DXBC 189: mul o0.xyz, r4.xyzx, r5.xyzx
    arithmetic = asfloat(r4.xyzx) * asfloat(r5.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 190: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 191: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 7
// Native fragment blob 23, parameter blob 11, DXBC SHA256 d406ebcf9f6587a511a4005734fc24ba2806997839a4c486460184f4f93cc3f6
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
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, v2.xyzx
    arithmetic = asfloat(r0.xyzx) * asfloat(v2.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: ne r1.x, cb3[29].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y), asuint(_MainLightShadowParams.y))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 3: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 4: mad r1.xy, v3.xyxx, cb3[30].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(v3.xyxx), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 5: round_ni r1.xy, r1.xyxx
        arithmetic = floor(asfloat(r1.xyxx));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 6: mad r1.zw, v3.xxxy, cb3[30].zzzw, -r1.xxxy
        arithmetic = mad(asfloat(v3.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.z), asuint(_MainLightShadowmapSize.w))), asfloat((r1.xxxy ^ 0x80000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 7: add r2.xyzw, r1.zzww, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
        arithmetic = asfloat(r1.zzww) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mul r3.xyzw, r2.xxzz, r2.xxzz
        arithmetic = asfloat(r2.xxzz) * asfloat(r2.xxzz);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: mul r2.xz, r3.yywy, l(0x3da3d70a, 0x00000000, 0x3da3d70a, 0x00000000)
        arithmetic = asfloat(r3.yywy) * asfloat(uint4(0x3da3d70au, 0x00000000u, 0x3da3d70au, 0x00000000u));
        r2.xz = asuint(arithmetic).xz;
        // DXBC 10: mad r3.xy, r3.xzxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), -r1.zwzz
        arithmetic = mad(asfloat(r3.xzxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat((r1.zwzz ^ 0x80000000u)));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 11: add r3.zw, -r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat((r1.zzzw ^ 0x80000000u)) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r3.zw = asuint(arithmetic).zw;
        // DXBC 12: min r4.xy, r1.zwzz, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = min(asfloat(r1.zwzz), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 13: mad r4.xy, -r4.xyxx, r4.xyxx, r3.zwzz
        arithmetic = mad(asfloat((r4.xyxx ^ 0x80000000u)), asfloat(r4.xyxx), asfloat(r3.zwzz));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 14: max r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
        arithmetic = max(asfloat(r1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 15: mad r1.zw, -r1.zzzw, r1.zzzw, r2.yyyw
        arithmetic = mad(asfloat((r1.zzzw ^ 0x80000000u)), asfloat(r1.zzzw), asfloat(r2.yyyw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 16: add r4.xy, r4.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 17: add r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
        arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 18: mul r5.xy, r3.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r5.xy = asuint(arithmetic).xy;
        // DXBC 19: mul r3.xy, r3.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r3.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r3.xy = asuint(arithmetic).xy;
        // DXBC 20: mul r4.xy, r4.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r4.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r4.xy = asuint(arithmetic).xy;
        // DXBC 21: mul r6.xy, r1.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
        arithmetic = asfloat(r1.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
        r6.xy = asuint(arithmetic).xy;
        // DXBC 22: mul r1.zw, r2.yyyw, l(0x00000000, 0x00000000, 0x3e23d70a, 0x3e23d70a)
        arithmetic = asfloat(r2.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3e23d70au, 0x3e23d70au));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 23: mov r5.z, r4.x
        r5.z = (r4.xxxx).z;
        // DXBC 24: mov r5.w, r1.z
        r5.w = (r1.zzzz).w;
        // DXBC 25: mov r3.z, r6.x
        r3.z = (r6.xxxx).z;
        // DXBC 26: mov r3.w, r2.x
        r3.w = (r2.xxxx).w;
        // DXBC 27: add r7.xyzw, r3.zwxz, r5.zwxz
        arithmetic = asfloat(r3.zwxz) + asfloat(r5.zwxz);
        r7.xyzw = asuint(arithmetic).xyzw;
        // DXBC 28: mov r4.z, r5.y
        r4.z = (r5.yyyy).z;
        // DXBC 29: mov r4.w, r1.w
        r4.w = (r1.wwww).w;
        // DXBC 30: mov r6.z, r3.y
        r6.z = (r3.yyyy).z;
        // DXBC 31: mov r6.w, r2.z
        r6.w = (r2.zzzz).w;
        // DXBC 32: add r2.xyz, r4.zywz, r6.zywz
        arithmetic = asfloat(r4.zywz) + asfloat(r6.zywz);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 33: div r3.xyz, r3.xzwx, r7.zwyz
        arithmetic = asfloat(r3.xzwx) / asfloat(r7.zwyz);
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 34: add r3.xyz, r3.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r3.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 35: div r4.xyz, r6.zywz, r2.xyzx
        arithmetic = asfloat(r6.zywz) / asfloat(r2.xyzx);
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 36: add r4.xyz, r4.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
        arithmetic = asfloat(r4.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 37: mul r3.xyz, r3.yxzy, cb3[30].xxxx
        arithmetic = asfloat(r3.yxzy) * asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 38: mul r4.xyz, r4.xyzx, cb3[30].yyyy
        arithmetic = asfloat(r4.xyzx) * asfloat(uint4(asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.y)));
        r4.xyz = asuint(arithmetic).xyz;
        // DXBC 39: mov r3.w, r4.x
        r3.w = (r4.xxxx).w;
        // DXBC 40: mad r5.xyzw, r1.xyxy, cb3[30].xyxy, r3.ywxw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.ywxw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 41: mad r1.zw, r1.xxxy, cb3[30].xxxy, r3.zzzw
        arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.zzzw));
        r1.zw = asuint(arithmetic).zw;
        // DXBC 42: mov r4.w, r3.y
        r4.w = (r3.yyyy).w;
        // DXBC 43: mov r3.yw, r4.yyyz
        r3.yw = (r4.yyyz).yw;
        // DXBC 44: mad r6.xyzw, r1.xyxy, cb3[30].xyxy, r3.xyzy
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xyzy));
        r6.xyzw = asuint(arithmetic).xyzw;
        // DXBC 45: mad r4.xyzw, r1.xyxy, cb3[30].xyxy, r4.wywz
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r4.wywz));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 46: mad r3.xyzw, r1.xyxy, cb3[30].xyxy, r3.xwzw
        arithmetic = mad(asfloat(r1.xyxy), asfloat(uint4(asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y), asuint(_MainLightShadowmapSize.x), asuint(_MainLightShadowmapSize.y))), asfloat(r3.xwzw));
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 47: mul r8.xyzw, r2.xxxy, r7.zwyz
        arithmetic = asfloat(r2.xxxy) * asfloat(r7.zwyz);
        r8.xyzw = asuint(arithmetic).xyzw;
        // DXBC 48: mul r9.xyzw, r2.yyzz, r7.xyzw
        arithmetic = asfloat(r2.yyzz) * asfloat(r7.xyzw);
        r9.xyzw = asuint(arithmetic).xyzw;
        // DXBC 49: mul r1.x, r2.z, r7.y
        arithmetic = asfloat(r2.zzzz) * asfloat(r7.yyyy);
        r1.x = asuint(arithmetic).x;
        // DXBC 50: sample_c_lz r1.y, r5.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.y = asuint(arithmetic).y;
        // DXBC 51: sample_c_lz r2.x, r5.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r5.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 52: mul r2.x, r2.x, r8.y
        arithmetic = asfloat(r2.xxxx) * asfloat(r8.yyyy);
        r2.x = asuint(arithmetic).x;
        // DXBC 53: mad r1.y, r8.x, r1.y, r2.x
        arithmetic = mad(asfloat(r8.xxxx), asfloat(r1.yyyy), asfloat(r2.xxxx));
        r1.y = asuint(arithmetic).y;
        // DXBC 54: sample_c_lz r1.z, r1.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r1.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 55: mad r1.y, r8.z, r1.z, r1.y
        arithmetic = mad(asfloat(r8.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 56: sample_c_lz r1.z, r4.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 57: mad r1.y, r8.w, r1.z, r1.y
        arithmetic = mad(asfloat(r8.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 58: sample_c_lz r1.z, r6.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 59: mad r1.y, r9.x, r1.z, r1.y
        arithmetic = mad(asfloat(r9.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 60: sample_c_lz r1.z, r6.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r6.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 61: mad r1.y, r9.y, r1.z, r1.y
        arithmetic = mad(asfloat(r9.yyyy), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 62: sample_c_lz r1.z, r4.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r4.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 63: mad r1.y, r9.z, r1.z, r1.y
        arithmetic = mad(asfloat(r9.zzzz), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 64: sample_c_lz r1.z, r3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 65: mad r1.y, r9.w, r1.z, r1.y
        arithmetic = mad(asfloat(r9.wwww), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.y = asuint(arithmetic).y;
        // DXBC 66: sample_c_lz r1.z, r3.zwzz, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(r3.zwzz)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.z = asuint(arithmetic).z;
        // DXBC 67: mad r1.x, r1.x, r1.z, r1.y
        arithmetic = mad(asfloat(r1.xxxx), asfloat(r1.zzzz), asfloat(r1.yyyy));
        r1.x = asuint(arithmetic).x;
        // DXBC 68: else
    } else {
        // DXBC 69: sample_c_lz r1.x, v3.xyxx, t0.xxxx, s0, v3.z
        arithmetic = (_MainLightShadowmapTexture.SampleCmpLevelZero(sampler_MainLightShadowmapTexture, (asfloat(v3.xyxx)).xy, (asfloat(v3.zzzz)).x)).xxxx;
        r1.x = asuint(arithmetic).x;
        // DXBC 70: endif
    }
    // DXBC 71: add r1.y, -cb3[29].x, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 72: mad r1.x, r1.x, cb3[29].x, r1.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x), asuint(_MainLightShadowParams.x))), asfloat(r1.yyyy));
    r1.x = asuint(arithmetic).x;
    // DXBC 73: ge r1.y, l(0x00000000), v3.z
    r1.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(v3.zzzz)) * 0xffffffffu)).y;
    // DXBC 74: ge r1.z, v3.z, l(0x3f800000)
    r1.z = ((uint4(asfloat(v3.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).z;
    // DXBC 75: or r1.y, r1.z, r1.y
    r1.y = ((r1.zzzz | r1.yyyy)).y;
    // DXBC 76: movc r1.x, r1.y, l(0x3f800000), r1.x
    r1.x = (LiveStageSelect(r1.yyyy, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r1.xxxx)).x;
    // DXBC 77: mul r0.xyz, r0.xyzx, r1.xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(r1.xxxx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 78: min r1.x, cb0[11].x, cb2[11].y
    arithmetic = min(asfloat(uint4(asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x), asuint(_AdditionalLightsCount.x))), asfloat(uint4(asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y), asuint(unity_LightData.y))));
    r1.x = asuint(arithmetic).x;
    // DXBC 79: ftoi r1.x, r1.x
    r1.x = (asuint(int4(asfloat(r1.xxxx)))).x;
    // DXBC 80: add r1.yzw, -v4.xxyz, cb0[20].xxyz
    arithmetic = asfloat((v4.xxyz ^ 0x80000000u)) + asfloat(uint4(asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.x), asuint(_WorldSpaceCameraPos.y), asuint(_WorldSpaceCameraPos.z)));
    r1.yzw = asuint(arithmetic).yzw;
    // DXBC 81: mov r2.x, cb0[64].z
    r2.x = (uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))).x;
    // DXBC 82: mov r2.y, cb0[65].z
    r2.y = (uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]))).y;
    // DXBC 83: mov r2.z, cb0[66].z
    r2.z = (uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))).z;
    // DXBC 84: dp3 r1.y, r1.yzwy, r2.xyzx
    arithmetic = (dot((asfloat(r1.yzwy)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 85: mad_sat r1.y, r1.y, cb3[29].z, cb3[29].w
    arithmetic = saturate(mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z), asuint(_MainLightShadowParams.z))), asfloat(uint4(asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w), asuint(_MainLightShadowParams.w)))));
    r1.y = asuint(arithmetic).y;
    // DXBC 86: lt r1.z, l(0x3f000000), cb5[3].x
    r1.z = ((uint4(asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)) < asfloat(uint4(asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType), asuint(_AdditionalLightShadowRenderType)))) * 0xffffffffu)).z;
    // DXBC 87: mov r2.xyz, r0.xyzx
    r2.xyz = (r0.xyzx).xyz;
    // DXBC 88: mov r3.xyzw, l(0x3f800000,0x3f800000,0x3f800000,0x40400000)
    r3.xyzw = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x40400000u)).xyzw;
    // DXBC 89: mov r1.w, l(0x00000000)
    r1.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 90: loop
    [loop] while (true) {
        // DXBC 91: ige r2.w, r1.w, r1.x
        r2.w = ((uint4(asint(r1.wwww) >= asint(r1.xxxx)) * 0xffffffffu)).w;
        // DXBC 92: breakc_nz r2.w
        if ((r2.wwww).x != 0u) break;
        // DXBC 93: ftoi r2.w, cb4[r1.w + 0].w
        r2.w = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].w)))))).w;
        // DXBC 94: ilt r2.w, r2.w, l(0x00000000)
        r2.w = ((uint4(asint(r2.wwww) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
        // DXBC 95: if_nz r2.w
        if ((r2.wwww).x != 0u) {
            // DXBC 96: iadd r2.w, r1.w, l(0x00000001)
            r2.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
            // DXBC 97: mov r1.w, r2.w
            r1.w = (r2.wwww).w;
            // DXBC 98: continue
            continue;
            // DXBC 99: endif
        }
        // DXBC 100: ftoi r2.w, cb4[r1.w + 2565].x
        r2.w = (asuint(int4(asfloat(uint4(asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)]), asuint(_CustomLightIndices[(asint(r1.w) + 0)])))))).w;
        // DXBC 101: ftoi r4.x, cb4[r2.w + 0].w
        r4.x = (asuint(int4(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w)))))).x;
        // DXBC 102: ilt r4.y, r4.x, l(0x00000000)
        r4.y = ((uint4(asint(r4.xxxx) < asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
        // DXBC 103: if_nz r4.y
        if ((r4.yyyy).x != 0u) {
            // DXBC 104: mov r4.z, l(0x3f800000)
            r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
            // DXBC 105: endif
        }
        // DXBC 106: if_z r4.y
        if ((r4.yyyy).x == 0u) {
            // DXBC 107: ne r4.y, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r2.w + 0].z
            r4.y = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].z)))) * 0xffffffffu)).y;
            // DXBC 108: if_nz r4.y
            if ((r4.yyyy).x != 0u) {
                // DXBC 109: mad r5.xyz, -v4.zxyz, cb1[r2.w + 0].wwww, cb1[r2.w + 0].zxyz
                arithmetic = mad(asfloat((v4.zxyz ^ 0x80000000u)), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].w))), asfloat(uint4(asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].x), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].y), asuint(_AdditionalLightsPosition[(asint(r2.w) + 0)].z))));
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 110: dp3 r4.y, r5.xyzx, r5.xyzx
                arithmetic = (dot((asfloat(r5.xyzx)).xyz, (asfloat(r5.xyzx)).xyz)).xxxx;
                r4.y = asuint(arithmetic).y;
                // DXBC 111: max r4.y, r4.y, l(0x38800000)
                arithmetic = max(asfloat(r4.yyyy), asfloat(uint4(0x38800000u, 0x38800000u, 0x38800000u, 0x38800000u)));
                r4.y = asuint(arithmetic).y;
                // DXBC 112: rsq r4.y, r4.y
                arithmetic = rsqrt(asfloat(r4.yyyy));
                r4.y = asuint(arithmetic).y;
                // DXBC 113: mul r5.xyz, r4.yyyy, r5.xyzx
                arithmetic = asfloat(r4.yyyy) * asfloat(r5.xyzx);
                r5.xyz = asuint(arithmetic).xyz;
                // DXBC 114: ge r6.xyz, |r5.xxzx|, |r5.yzyy|
                r6.xyz = ((uint4(asfloat((r5.xxzx & 0x7fffffffu)) >= asfloat((r5.yzyy & 0x7fffffffu))) * 0xffffffffu)).xyz;
                // DXBC 115: and r4.y, r6.y, r6.x
                r4.y = ((r6.yyyy & r6.xxxx)).y;
                // DXBC 116: lt r5.xyz, -r5.xzyx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                r5.xyz = ((uint4(asfloat((r5.xzyx ^ 0x80000000u)) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xyz;
                // DXBC 117: movc r5.xy, r5.xyxx, l(0x40a00000,0x40400000,0x00000000,0x00000000), l(0x40800000,0x40000000,0x00000000,0x00000000)
                r5.xy = (LiveStageSelect(r5.xyxx, uint4(0x40a00000u, 0x40400000u, 0x00000000u, 0x00000000u), uint4(0x40800000u, 0x40000000u, 0x00000000u, 0x00000000u))).xy;
                // DXBC 118: and r4.w, r5.z, l(0x3f800000)
                r4.w = ((r5.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
                // DXBC 119: movc r4.w, r6.z, r5.y, r4.w
                r4.w = (LiveStageSelect(r6.zzzz, r5.yyyy, r4.wwww)).w;
                // DXBC 120: movc r4.y, r4.y, r5.x, r4.w
                r4.y = (LiveStageSelect(r4.yyyy, r5.xxxx, r4.wwww)).y;
                // DXBC 121: round_z r4.w, cb4[r2.w + 0].w
                arithmetic = trunc(asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].w))));
                r4.w = asuint(arithmetic).w;
                // DXBC 122: add r4.y, r4.y, r4.w
                arithmetic = asfloat(r4.yyyy) + asfloat(r4.wwww);
                r4.y = asuint(arithmetic).y;
                // DXBC 123: ftoi r4.x, r4.y
                r4.x = (asuint(int4(asfloat(r4.yyyy)))).x;
                // DXBC 124: endif
            }
            // DXBC 125: ishl r4.y, r4.x, l(0x00000002)
            r4.y = ((r4.xxxx << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).y;
            // DXBC 126: mul r5.xyzw, v4.yyyy, cb4[r4.y + 513].xyzw
            arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][0][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][1][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][2][(asint(r4.y) + 1) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 1) / 4][3][(asint(r4.y) + 1) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 127: mad r5.xyzw, cb4[r4.y + 512].xyzw, v4.xxxx, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][0][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][1][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][2][(asint(r4.y) + 0) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 0) / 4][3][(asint(r4.y) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 128: mad r5.xyzw, cb4[r4.y + 514].xyzw, v4.zzzz, r5.xyzw
            arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][0][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][1][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][2][(asint(r4.y) + 2) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 2) / 4][3][(asint(r4.y) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r5.xyzw));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 129: add r5.xyzw, r5.xyzw, cb4[r4.y + 515].xyzw
            arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][0][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][1][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][2][(asint(r4.y) + 3) % 4]), asuint(_AdditionalLightsWorldToShadow[(asint(r4.y) + 3) / 4][3][(asint(r4.y) + 3) % 4])));
            r5.xyzw = asuint(arithmetic).xyzw;
            // DXBC 130: div r5.xyz, r5.xyzx, r5.wwww
            arithmetic = asfloat(r5.xyzx) / asfloat(r5.wwww);
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 131: ge r4.yw, cb4[r4.x + 256].xxxz, r5.xxxy
            r4.yw = ((uint4(asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].x), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].z))) >= asfloat(r5.xxxy)) * 0xffffffffu)).yw;
            // DXBC 132: ge r6.xy, r5.xyxx, cb4[r4.x + 256].ywyy
            r6.xy = ((uint4(asfloat(r5.xyxx) >= asfloat(uint4(asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].w), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y), asuint(_AdditionalShadowSliceUvRanges[(asint(r4.x) + 0)].y)))) * 0xffffffffu)).xy;
            // DXBC 133: or r4.x, r4.y, r6.x
            r4.x = ((r4.yyyy | r6.xxxx)).x;
            // DXBC 134: or r4.x, r4.w, r4.x
            r4.x = ((r4.wwww | r4.xxxx)).x;
            // DXBC 135: or r4.x, r6.y, r4.x
            r4.x = ((r6.yyyy | r4.xxxx)).x;
            // DXBC 136: if_z r4.x
            if ((r4.xxxx).x == 0u) {
                // DXBC 137: ne r4.x, l(0x00000000), cb4[r2.w + 0].y
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].y)))) * 0xffffffffu)).x;
                // DXBC 138: if_nz r4.x
                if ((r4.xxxx).x != 0u) {
                    // DXBC 139: mad r4.xy, r5.xyxx, cb4[2564].zwzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 140: round_ni r4.xy, r4.xyxx
                    arithmetic = floor(asfloat(r4.xyxx));
                    r4.xy = asuint(arithmetic).xy;
                    // DXBC 141: mad r6.xy, r5.xyxx, cb4[2564].zwzz, -r4.xyxx
                    arithmetic = mad(asfloat(r5.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.w), asuint(_AdditionalShadowmapSize.z), asuint(_AdditionalShadowmapSize.z))), asfloat((r4.xyxx ^ 0x80000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 142: add r7.xyzw, r6.xxyy, l(0x3f000000, 0x3f800000, 0x3f000000, 0x3f800000)
                    arithmetic = asfloat(r6.xxyy) + asfloat(uint4(0x3f000000u, 0x3f800000u, 0x3f000000u, 0x3f800000u));
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 143: mul r8.xyzw, r7.xxzz, r7.xxzz
                    arithmetic = asfloat(r7.xxzz) * asfloat(r7.xxzz);
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 144: mul r6.zw, r8.yyyw, l(0x00000000, 0x00000000, 0x3da3d70a, 0x3da3d70a)
                    arithmetic = asfloat(r8.yyyw) * asfloat(uint4(0x00000000u, 0x00000000u, 0x3da3d70au, 0x3da3d70au));
                    r6.zw = asuint(arithmetic).zw;
                    // DXBC 145: mad r7.xz, r8.xxzx, l(0x3f000000, 0x00000000, 0x3f000000, 0x00000000), -r6.xxyx
                    arithmetic = mad(asfloat(r8.xxzx), asfloat(uint4(0x3f000000u, 0x00000000u, 0x3f000000u, 0x00000000u)), asfloat((r6.xxyx ^ 0x80000000u)));
                    r7.xz = asuint(arithmetic).xz;
                    // DXBC 146: add r8.xy, -r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat((r6.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 147: min r8.zw, r6.xxxy, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = min(asfloat(r6.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 148: mad r8.zw, -r8.zzzw, r8.zzzw, r8.xxxy
                    arithmetic = mad(asfloat((r8.zzzw ^ 0x80000000u)), asfloat(r8.zzzw), asfloat(r8.xxxy));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 149: max r6.xy, r6.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
                    arithmetic = max(asfloat(r6.xyxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 150: mad r6.xy, -r6.xyxx, r6.xyxx, r7.ywyy
                    arithmetic = mad(asfloat((r6.xyxx ^ 0x80000000u)), asfloat(r6.xyxx), asfloat(r7.ywyy));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 151: add r8.zw, r8.zzzw, l(0x00000000, 0x00000000, 0x3f800000, 0x3f800000)
                    arithmetic = asfloat(r8.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u));
                    r8.zw = asuint(arithmetic).zw;
                    // DXBC 152: add r6.xy, r6.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 153: mul r9.xy, r7.xzxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.xzxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r9.xy = asuint(arithmetic).xy;
                    // DXBC 154: mul r10.xy, r8.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r10.xy = asuint(arithmetic).xy;
                    // DXBC 155: mul r8.xy, r8.zwzz, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r8.zwzz) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r8.xy = asuint(arithmetic).xy;
                    // DXBC 156: mul r11.xy, r6.xyxx, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r6.xyxx) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 157: mul r6.xy, r7.ywyy, l(0x3e23d70a, 0x3e23d70a, 0x00000000, 0x00000000)
                    arithmetic = asfloat(r7.ywyy) * asfloat(uint4(0x3e23d70au, 0x3e23d70au, 0x00000000u, 0x00000000u));
                    r6.xy = asuint(arithmetic).xy;
                    // DXBC 158: mov r9.z, r8.x
                    r9.z = (r8.xxxx).z;
                    // DXBC 159: mov r9.w, r6.x
                    r9.w = (r6.xxxx).w;
                    // DXBC 160: mov r10.z, r11.x
                    r10.z = (r11.xxxx).z;
                    // DXBC 161: mov r10.w, r6.z
                    r10.w = (r6.zzzz).w;
                    // DXBC 162: add r7.xyzw, r9.zwxz, r10.zwxz
                    arithmetic = asfloat(r9.zwxz) + asfloat(r10.zwxz);
                    r7.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 163: mov r8.z, r9.y
                    r8.z = (r9.yyyy).z;
                    // DXBC 164: mov r8.w, r6.y
                    r8.w = (r6.yyyy).w;
                    // DXBC 165: mov r11.z, r10.y
                    r11.z = (r10.yyyy).z;
                    // DXBC 166: mov r11.w, r6.w
                    r11.w = (r6.wwww).w;
                    // DXBC 167: add r6.xyz, r8.zywz, r11.zywz
                    arithmetic = asfloat(r8.zywz) + asfloat(r11.zywz);
                    r6.xyz = asuint(arithmetic).xyz;
                    // DXBC 168: div r8.xyz, r10.xzwx, r7.zwyz
                    arithmetic = asfloat(r10.xzwx) / asfloat(r7.zwyz);
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 169: add r8.xyz, r8.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r8.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 170: div r9.xyz, r11.zywz, r6.xyzx
                    arithmetic = asfloat(r11.zywz) / asfloat(r6.xyzx);
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 171: add r9.xyz, r9.xyzx, l(0xc0200000, 0xbf000000, 0x3fc00000, 0x00000000)
                    arithmetic = asfloat(r9.xyzx) + asfloat(uint4(0xc0200000u, 0xbf000000u, 0x3fc00000u, 0x00000000u));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 172: mul r8.xyz, r8.yxzy, cb4[2564].xxxx
                    arithmetic = asfloat(r8.yxzy) * asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x)));
                    r8.xyz = asuint(arithmetic).xyz;
                    // DXBC 173: mul r9.xyz, r9.xyzx, cb4[2564].yyyy
                    arithmetic = asfloat(r9.xyzx) * asfloat(uint4(asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.y)));
                    r9.xyz = asuint(arithmetic).xyz;
                    // DXBC 174: mov r8.w, r9.x
                    r8.w = (r9.xxxx).w;
                    // DXBC 175: mad r10.xyzw, r4.xyxy, cb4[2564].xyxy, r8.ywxw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.ywxw));
                    r10.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 176: mad r11.xy, r4.xyxx, cb4[2564].xyxx, r8.zwzz
                    arithmetic = mad(asfloat(r4.xyxx), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.x))), asfloat(r8.zwzz));
                    r11.xy = asuint(arithmetic).xy;
                    // DXBC 177: mov r9.w, r8.y
                    r9.w = (r8.yyyy).w;
                    // DXBC 178: mov r8.yw, r9.yyyz
                    r8.yw = (r9.yyyz).yw;
                    // DXBC 179: mad r12.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xyzy
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xyzy));
                    r12.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 180: mad r9.xyzw, r4.xyxy, cb4[2564].xyxy, r9.wywz
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r9.wywz));
                    r9.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 181: mad r8.xyzw, r4.xyxy, cb4[2564].xyxy, r8.xwzw
                    arithmetic = mad(asfloat(r4.xyxy), asfloat(uint4(asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y), asuint(_AdditionalShadowmapSize.x), asuint(_AdditionalShadowmapSize.y))), asfloat(r8.xwzw));
                    r8.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 182: mul r13.xyzw, r6.xxxy, r7.zwyz
                    arithmetic = asfloat(r6.xxxy) * asfloat(r7.zwyz);
                    r13.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 183: mul r14.xyzw, r6.yyzz, r7.xyzw
                    arithmetic = asfloat(r6.yyzz) * asfloat(r7.xyzw);
                    r14.xyzw = asuint(arithmetic).xyzw;
                    // DXBC 184: mul r4.x, r6.z, r7.y
                    arithmetic = asfloat(r6.zzzz) * asfloat(r7.yyyy);
                    r4.x = asuint(arithmetic).x;
                    // DXBC 185: sample_c_lz r4.y, r10.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.y = asuint(arithmetic).y;
                    // DXBC 186: sample_c_lz r4.w, r10.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r10.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 187: mul r4.w, r4.w, r13.y
                    arithmetic = asfloat(r4.wwww) * asfloat(r13.yyyy);
                    r4.w = asuint(arithmetic).w;
                    // DXBC 188: mad r4.y, r13.x, r4.y, r4.w
                    arithmetic = mad(asfloat(r13.xxxx), asfloat(r4.yyyy), asfloat(r4.wwww));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 189: sample_c_lz r4.w, r11.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r11.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 190: mad r4.y, r13.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 191: sample_c_lz r4.w, r9.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 192: mad r4.y, r13.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r13.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 193: sample_c_lz r4.w, r12.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 194: mad r4.y, r14.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 195: sample_c_lz r4.w, r12.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r12.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 196: mad r4.y, r14.y, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.yyyy), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 197: sample_c_lz r4.w, r9.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r9.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 198: mad r4.y, r14.z, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.zzzz), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 199: sample_c_lz r4.w, r8.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 200: mad r4.y, r14.w, r4.w, r4.y
                    arithmetic = mad(asfloat(r14.wwww), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.y = asuint(arithmetic).y;
                    // DXBC 201: sample_c_lz r4.w, r8.zwzz, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r8.zwzz)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.w = asuint(arithmetic).w;
                    // DXBC 202: mad r4.x, r4.x, r4.w, r4.y
                    arithmetic = mad(asfloat(r4.xxxx), asfloat(r4.wwww), asfloat(r4.yyyy));
                    r4.x = asuint(arithmetic).x;
                    // DXBC 203: else
                } else {
                    // DXBC 204: sample_c_lz r4.x, r5.xyxx, t1.xxxx, s1, r5.z
                    arithmetic = (_AdditionalLightsShadowmapTexture.SampleCmpLevelZero(sampler_AdditionalLightsShadowmapTexture, (asfloat(r5.xyxx)).xy, (asfloat(r5.zzzz)).x)).xxxx;
                    r4.x = asuint(arithmetic).x;
                    // DXBC 205: endif
                }
                // DXBC 206: add r4.y, l(0x3f800000), -cb4[r2.w + 0].x
                arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) + asfloat((uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x)) ^ 0x80000000u));
                r4.y = asuint(arithmetic).y;
                // DXBC 207: mad r2.w, r4.x, cb4[r2.w + 0].x, r4.y
                arithmetic = mad(asfloat(r4.xxxx), asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x), asuint(_AdditionalShadowParams[(asint(r2.w) + 0)].x))), asfloat(r4.yyyy));
                r2.w = asuint(arithmetic).w;
                // DXBC 208: ge r4.x, l(0x00000000), r5.z
                r4.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(r5.zzzz)) * 0xffffffffu)).x;
                // DXBC 209: ge r4.y, r5.z, l(0x3f800000)
                r4.y = ((uint4(asfloat(r5.zzzz) >= asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))) * 0xffffffffu)).y;
                // DXBC 210: or r4.x, r4.y, r4.x
                r4.x = ((r4.yyyy | r4.xxxx)).x;
                // DXBC 211: movc r4.z, r4.x, l(0x3f800000), r2.w
                r4.z = (LiveStageSelect(r4.xxxx, uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u), r2.wwww)).z;
                // DXBC 212: else
            } else {
                // DXBC 213: mov r4.z, l(0x3f800000)
                r4.z = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).z;
                // DXBC 214: endif
            }
            // DXBC 215: endif
        }
        // DXBC 216: add r2.w, -r4.z, l(0x3f800000)
        arithmetic = asfloat((r4.zzzz ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r2.w = asuint(arithmetic).w;
        // DXBC 217: mad r2.w, r1.y, r2.w, r4.z
        arithmetic = mad(asfloat(r1.yyyy), asfloat(r2.wwww), asfloat(r4.zzzz));
        r2.w = asuint(arithmetic).w;
        // DXBC 218: ishl r4.x, r1.w, l(0x00000002)
        r4.x = ((r1.wwww << (uint4(0x00000002u, 0x00000002u, 0x00000002u, 0x00000002u) & 31u))).x;
        // DXBC 219: mul r5.xyzw, v4.yyyy, cb4[r4.x + 1537].xyzw
        arithmetic = asfloat(v4.yyyy) * asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][0][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][1][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][2][(asint(r4.x) + 1) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 1) / 4][3][(asint(r4.x) + 1) % 4])));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 220: mad r5.xyzw, cb4[r4.x + 1536].xyzw, v4.xxxx, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][0][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][1][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][2][(asint(r4.x) + 0) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 0) / 4][3][(asint(r4.x) + 0) % 4]))), asfloat(v4.xxxx), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 221: mad r5.xyzw, cb4[r4.x + 1538].xyzw, v4.zzzz, r5.xyzw
        arithmetic = mad(asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][0][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][1][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][2][(asint(r4.x) + 2) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 2) / 4][3][(asint(r4.x) + 2) % 4]))), asfloat(v4.zzzz), asfloat(r5.xyzw));
        r5.xyzw = asuint(arithmetic).xyzw;
        // DXBC 222: add r4.xyzw, r5.xyzw, cb4[r4.x + 1539].xyzw
        arithmetic = asfloat(r5.xyzw) + asfloat(uint4(asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][0][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][1][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][2][(asint(r4.x) + 3) % 4]), asuint(_AdditionalLightsWorldToLight[(asint(r4.x) + 3) / 4][3][(asint(r4.x) + 3) % 4])));
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 223: ne r5.x, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), cb4[r1.w + 0].z
        r5.x = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) != asfloat(uint4(asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z), asuint(_AdditionalShadowParams[(asint(r1.w) + 0)].z)))) * 0xffffffffu)).x;
        // DXBC 224: if_nz r5.x
        if ((r5.xxxx).x != 0u) {
            // DXBC 225: dp3 r4.z, r4.xyzx, r4.xyzx
            arithmetic = (dot((asfloat(r4.xyzx)).xyz, (asfloat(r4.xyzx)).xyz)).xxxx;
            r4.z = asuint(arithmetic).z;
            // DXBC 226: sqrt r4.z, r4.z
            arithmetic = sqrt(asfloat(r4.zzzz));
            r4.z = asuint(arithmetic).z;
            // DXBC 227: min r4.z, r4.z, l(0x3f800000)
            arithmetic = min(asfloat(r4.zzzz), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r4.z = asuint(arithmetic).z;
            // DXBC 228: max r5.xyz, r2.wwww, r4.zzzz
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.zzzz));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 229: else
        } else {
            // DXBC 230: div r4.xy, r4.xyxx, r4.wwww
            arithmetic = asfloat(r4.xyxx) / asfloat(r4.wwww);
            r4.xy = asuint(arithmetic).xy;
            // DXBC 231: add r4.xy, r4.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
            arithmetic = asfloat(r4.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
            r4.xy = asuint(arithmetic).xy;
            // DXBC 232: sample_b r4.xyzw, r4.xyxx, t3.xyzw, s3, cb0[5].x
            arithmetic = _LightTexture0.SampleBias(sampler_LightTexture0, (asfloat(r4.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
            r4.xyzw = asuint(arithmetic).xyzw;
            // DXBC 233: add r4.x, -r4.w, l(0x3f800000)
            arithmetic = asfloat((r4.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
            r4.x = asuint(arithmetic).x;
            // DXBC 234: max r5.xyz, r2.wwww, r4.xxxx
            arithmetic = max(asfloat(r2.wwww), asfloat(r4.xxxx));
            r5.xyz = asuint(arithmetic).xyz;
            // DXBC 235: endif
        }
        // DXBC 236: add r2.w, r5.y, r5.x
        arithmetic = asfloat(r5.yyyy) + asfloat(r5.xxxx);
        r2.w = asuint(arithmetic).w;
        // DXBC 237: add r5.w, r5.z, r2.w
        arithmetic = asfloat(r5.zzzz) + asfloat(r2.wwww);
        r5.w = asuint(arithmetic).w;
        // DXBC 238: lt r2.w, r5.w, r3.w
        r2.w = ((uint4(asfloat(r5.wwww) < asfloat(r3.wwww)) * 0xffffffffu)).w;
        // DXBC 239: movc r4.xyzw, r2.wwww, r5.xyzw, r3.xyzw
        r4.xyzw = (LiveStageSelect(r2.wwww, r5.xyzw, r3.xyzw)).xyzw;
        // DXBC 240: mul r5.xyz, r2.xyzx, r5.xyzx
        arithmetic = asfloat(r2.xyzx) * asfloat(r5.xyzx);
        r5.xyz = asuint(arithmetic).xyz;
        // DXBC 241: movc r2.xyz, r1.zzzz, r2.xyzx, r5.xyzx
        r2.xyz = (LiveStageSelect(r1.zzzz, r2.xyzx, r5.xyzx)).xyz;
        // DXBC 242: movc r3.xyzw, r1.zzzz, r4.xyzw, r3.xyzw
        r3.xyzw = (LiveStageSelect(r1.zzzz, r4.xyzw, r3.xyzw)).xyzw;
        // DXBC 243: iadd r1.w, r1.w, l(0x00000001)
        r1.w = ((r1.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 244: endloop
    }
    // DXBC 245: mul o0.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 246: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 247: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 8
// Native vertex blob 25, parameter blob 24, DXBC SHA256 4575d80e3078fafdbc014a21745896b3caaa98fdcc19892a80fc1879da332b0c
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

#if LIVE_STAGE_FRAGMENT_PROGRAM == 9
// Native fragment blob 27, parameter blob 26, DXBC SHA256 8dc2c81abf29c14b28acdb4fab3069096787238c56c4ba8ae028dfb6f6632798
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

#if LIVE_STAGE_VERTEX_PROGRAM == 10
// Native vertex blob 29, parameter blob 28, DXBC SHA256 ff8b7542ecb9e6f3275a115aa0295c87ab08ce0e258738071144f1d410bdaf77
struct LiveStageAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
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
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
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
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[2].xyxx, cb2[2].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mov o2.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o2.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 10: mov o3.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o3.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 11: mov o4.xyz, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o4.xyz = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyz;
    // DXBC 12: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord5.xyzw = asfloat(o3).xyzw;
    result.texcoord6.xyz = asfloat(o4).xyz;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 11
// Native fragment blob 31, parameter blob 30, DXBC SHA256 efa0086a20a464ca235498af58ae6a7e5892d70e4661f504e107ea5795abd7af
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v2.xyzw = asuint(input.texcoord1.xyzw);
    v3.xyzw = asuint(input.texcoord5.xyzw);
    v4.xyz = asuint(input.texcoord6.xyz);
    // DXBC 0: sample_b o0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 12
// Native vertex blob 32, parameter blob 26, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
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

#if LIVE_STAGE_FRAGMENT_PROGRAM == 13
// Native fragment blob 33, parameter blob 26, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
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
