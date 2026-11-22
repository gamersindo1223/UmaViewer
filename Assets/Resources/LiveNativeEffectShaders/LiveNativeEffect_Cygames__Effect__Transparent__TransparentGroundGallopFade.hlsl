// Native EFFECT source: Cygames/Effect/Transparent/TransparentGroundGallopFade
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentgroundfadegallopfog.shader
// Native shader pathID 2721211053134729446
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord4 : TEXCOORD4;
    float4 texcoord8 : TEXCOORD8;
    nointerpolation uint instanceID : TEXCOORD15;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float4 _FillColor;
float _GroundFade;
float _Height;
float4 _LightProbeColor;
float4 _MainTex_ST;
CBUFFER_END
float2 _GlobalMipBias;
float4 _Global_FogColor;
float4 _Global_FogLength;
float4 _Global_FogMinDistance;
float4 _Global_FogWorld_Origin;
float _Global_MaxDensity;
float _Global_MaxHeight;
float unity_ParticleUseMeshColors;
#if defined(INSTANCING_ON)
CBUFFER_START(UnityInstancing_PerDraw0)
struct LiveNativeEffect_unity_Builtins0Array
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
} unity_Builtins0Array[2];
CBUFFER_END
uint4 LiveNativeEffectRead_unity_Builtins0Array(uint row)
{
    uint element = (row - 0u) / 8u;
    uint fieldRow = (row - 0u) % 8u;
    switch (fieldRow)
    {
        case 0u: return uint4(asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[0][0]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[1][0]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[2][0]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[3][0]));
        case 1u: return uint4(asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[0][1]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[1][1]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[2][1]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[3][1]));
        case 2u: return uint4(asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[0][2]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[1][2]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[2][2]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[3][2]));
        case 3u: return uint4(asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[0][3]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[1][3]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[2][3]), asuint(unity_Builtins0Array[element].unity_ObjectToWorldArray[3][3]));
        case 4u: return uint4(asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[0][0]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[1][0]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[2][0]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[3][0]));
        case 5u: return uint4(asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[0][1]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[1][1]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[2][1]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[3][1]));
        case 6u: return uint4(asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[0][2]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[1][2]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[2][2]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[3][2]));
        case 7u: return uint4(asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[0][3]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[1][3]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[2][3]), asuint(unity_Builtins0Array[element].unity_WorldToObjectArray[3][3]));
    }
    return 0u;
}
#endif
#if defined(INSTANCING_ON)
CBUFFER_START(UnityInstancing_Props)
struct LiveNativeEffect_PropsArray
{
    float4 _Color;
} PropsArray[2];
CBUFFER_END
uint4 LiveNativeEffectRead_PropsArray(uint row)
{
    uint element = (row - 0u) / 1u;
    uint fieldRow = (row - 0u) % 1u;
    switch (fieldRow)
    {
        case 0u: return uint4(asuint(PropsArray[element]._Color.x), asuint(PropsArray[element]._Color.y), asuint(PropsArray[element]._Color.z), asuint(PropsArray[element]._Color.w));
    }
    return 0u;
}
#endif
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 9eec3199609aa263a08aaaf355f9ebdfff0c3652a1b41b95afdd8dade0c97762; native blob 3; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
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
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: add o1.z, r0.y, -cb2[3].y
    arithmetic = asfloat(r0.yyyy) + asfloat((uint4(asuint(_Height), asuint(_Height), asuint(_Height), asuint(_Height)) ^ 0x80000000u));
    o1.z = asuint(arithmetic).z;
    // DXBC 10: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 11: mul r0.w, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.w = asuint(arithmetic).w;
    // DXBC 12: mad r0.w, cb0[64].z, r0.x, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 13: mad r0.w, cb0[66].z, r0.z, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 14: add r0.w, r0.w, cb0[67].z
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.w = asuint(arithmetic).w;
    // DXBC 15: add r0.w, -r0.w, -cb0[140].w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 16: add r1.xyz, r0.xyzx, -cb0[143].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogWorld_Origin.x), asuint(_Global_FogWorld_Origin.y), asuint(_Global_FogWorld_Origin.z), asuint(_Global_FogWorld_Origin.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 17: div o3.y, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 18: add r0.xyz, r1.xyzx, -cb0[140].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_Global_FogMinDistance.x), asuint(_Global_FogMinDistance.y), asuint(_Global_FogMinDistance.z), asuint(_Global_FogMinDistance.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: div r0.xyzw, r0.xyzw, cb0[141].xyzw
    arithmetic = asfloat(r0.xyzw) / asfloat(uint4(asuint(_Global_FogLength.x), asuint(_Global_FogLength.y), asuint(_Global_FogLength.z), asuint(_Global_FogLength.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: dp3 r0.x, |r0.xyzx|, |r0.xyzx|
    arithmetic = (dot((asfloat((r0.xyzx & 0x7fffffffu))).xyz, (asfloat((r0.xyzx & 0x7fffffffu))).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 21: add_sat o3.x, r0.w, r0.x
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(r0.xxxx));
    o3.x = asuint(arithmetic).x;
    // DXBC 22: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord4.x = asfloat(o1).z;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord8.xy = asfloat(o3).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 1
// DXBC SHA256 d69d5a5a49d56cc656e67c3e0a59627e7e42a03c4becb646f3ad267b7919b1f0; native blob 4; parameter blob 1
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
    uint instanceID : SV_INSTANCEID0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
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
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    v3.x = input.instanceID;
    // DXBC 0: iadd r0.x, v3.x, cb1[0].x
    r0.x = ((v3.xxxx + uint4(asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID)))).x;
    // DXBC 1: ishl r0.x, r0.x, l(0x00000003)
    r0.x = ((r0.xxxx << (uint4(0x00000003u, 0x00000003u, 0x00000003u, 0x00000003u) & 31u))).x;
    // DXBC 2: mul r1.xyzw, v0.yyyy, cb2[r0.x + 1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 1).xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r1.xyzw, cb2[r0.x + 0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 0).xyzw), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r1.xyzw, cb2[r0.x + 2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 2).xyzw), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r0.xyzw, r1.xyzw, cb2[r0.x + 3].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 3).xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mad o1.xy, v1.xyxx, cb3[0].xyxx, cb3[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 11: add o1.z, r0.y, -cb3[2].y
    arithmetic = asfloat(r0.yyyy) + asfloat((uint4(asuint(_Height), asuint(_Height), asuint(_Height), asuint(_Height)) ^ 0x80000000u));
    o1.z = asuint(arithmetic).z;
    // DXBC 12: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 13: mul r0.w, r0.y, cb0[65].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.w = asuint(arithmetic).w;
    // DXBC 14: mad r0.w, cb0[64].z, r0.x, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r0.xxxx), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 15: mad r0.w, cb0[66].z, r0.z, r0.w
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r0.zzzz), asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 16: add r0.w, r0.w, cb0[67].z
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: add r0.w, -r0.w, -cb0[140].w
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 18: add r1.xyz, r0.xyzx, -cb0[143].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat((uint4(asuint(_Global_FogWorld_Origin.x), asuint(_Global_FogWorld_Origin.y), asuint(_Global_FogWorld_Origin.z), asuint(_Global_FogWorld_Origin.x)) ^ 0x80000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 19: div o3.y, r0.y, cb0[142].y
    arithmetic = asfloat(r0.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 20: add r0.xyz, r1.xyzx, -cb0[140].xyzx
    arithmetic = asfloat(r1.xyzx) + asfloat((uint4(asuint(_Global_FogMinDistance.x), asuint(_Global_FogMinDistance.y), asuint(_Global_FogMinDistance.z), asuint(_Global_FogMinDistance.x)) ^ 0x80000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: div r0.xyzw, r0.xyzw, cb0[141].xyzw
    arithmetic = asfloat(r0.xyzw) / asfloat(uint4(asuint(_Global_FogLength.x), asuint(_Global_FogLength.y), asuint(_Global_FogLength.z), asuint(_Global_FogLength.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: dp3 r0.x, |r0.xyzx|, |r0.xyzx|
    arithmetic = (dot((asfloat((r0.xyzx & 0x7fffffffu))).xyz, (asfloat((r0.xyzx & 0x7fffffffu))).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 23: add_sat o3.x, r0.w, r0.x
    arithmetic = saturate(asfloat(r0.wwww) + asfloat(r0.xxxx));
    o3.x = asuint(arithmetic).x;
    // DXBC 24: mov o4.x, v3.x
    o4.x = (v3.xxxx).x;
    // DXBC 25: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord4.x = asfloat(o1).z;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord8.xy = asfloat(o3).xy;
    result.instanceID.x = o4.x;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 2
// DXBC SHA256 3079cdc4c74536ce3eea0be55c2cb8b0a40ac0aca3ee655ce0b1110e89901319; native blob 5; parameter blob 2
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 color0 : COLOR0;
    uint instanceID : SV_INSTANCEID0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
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
    v0.xyz = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
    v2.xyzw = asuint(input.color0);
    v3.x = input.instanceID;
    // DXBC 0: iadd r0.x, v3.x, cb1[0].x
    r0.x = ((v3.xxxx + uint4(asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID)))).x;
    // DXBC 1: ld_structured r1.xyz, r0.x, l(0x00000000), t0.yxzx
    r1.xyz = (LiveNativeEffectLoadParticle((r0.xxxx).x, (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).x).yxzx).xyz;
    // DXBC 2: mov r2.x, r1.y
    r2.x = (r1.yyyy).x;
    // DXBC 3: ld_structured r3.xyz, r0.x, l(0x0000000c), t0.xzyx
    r3.xyz = (LiveNativeEffectLoadParticle((r0.xxxx).x, (uint4(0x0000000cu, 0x0000000cu, 0x0000000cu, 0x0000000cu)).x).xzyx).xyz;
    // DXBC 4: mov r2.y, r3.x
    r2.y = (r3.xxxx).y;
    // DXBC 5: ld_structured r0.yzw, r0.x, l(0x00000018), t0.xxyz
    r0.yzw = (LiveNativeEffectLoadParticle((r0.xxxx).x, (uint4(0x00000018u, 0x00000018u, 0x00000018u, 0x00000018u)).x).xxyz).yzw;
    // DXBC 6: ld_structured r4.xyzw, r0.x, l(0x00000024), t0.xyzw
    r4.xyzw = (LiveNativeEffectLoadParticle((r0.xxxx).x, (uint4(0x00000024u, 0x00000024u, 0x00000024u, 0x00000024u)).x).xyzw).xyzw;
    // DXBC 7: mov r2.z, r0.y
    r2.z = (r0.yyyy).z;
    // DXBC 8: mov r5.xyz, v0.xyzx
    r5.xyz = (v0.xyzx).xyz;
    // DXBC 9: mov r5.w, l(0x3f800000)
    r5.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 10: mov r2.w, r4.x
    r2.w = (r4.xxxx).w;
    // DXBC 11: dp4 r2.x, r2.xyzw, r5.xyzw
    arithmetic = (dot((asfloat(r2.xyzw)).xyzw, (asfloat(r5.xyzw)).xyzw)).xxxx;
    r2.x = asuint(arithmetic).x;
    // DXBC 12: mov r3.x, r1.z
    r3.x = (r1.zzzz).x;
    // DXBC 13: mov r1.y, r3.z
    r1.y = (r3.zzzz).y;
    // DXBC 14: mov r1.z, r0.z
    r1.z = (r0.zzzz).z;
    // DXBC 15: mov r3.z, r0.w
    r3.z = (r0.wwww).z;
    // DXBC 16: mov r1.w, r4.y
    r1.w = (r4.yyyy).w;
    // DXBC 17: dp4 r2.y, r1.xyzw, r5.xyzw
    arithmetic = (dot((asfloat(r1.xyzw)).xyzw, (asfloat(r5.xyzw)).xyzw)).xxxx;
    r2.y = asuint(arithmetic).y;
    // DXBC 18: mul r0.xyzw, r2.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r0.xyzw, cb0[76].xyzw, r2.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r2.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mov r3.w, r4.z
    r3.w = (r4.zzzz).w;
    // DXBC 21: dp4 r2.z, r3.xyzw, r5.xyzw
    arithmetic = (dot((asfloat(r3.xyzw)).xyzw, (asfloat(r5.xyzw)).xyzw)).xxxx;
    r2.z = asuint(arithmetic).z;
    // DXBC 22: mad r0.xyzw, cb0[78].xyzw, r2.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r2.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add o0.xyzw, r0.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: add o1.z, r2.y, -cb2[3].y
    arithmetic = asfloat(r2.yyyy) + asfloat((uint4(asuint(_Height), asuint(_Height), asuint(_Height), asuint(_Height)) ^ 0x80000000u));
    o1.z = asuint(arithmetic).z;
    // DXBC 25: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 26: and r0.x, r4.w, l(0x000000ff)
    r0.x = ((r4.wwww & uint4(0x000000ffu, 0x000000ffu, 0x000000ffu, 0x000000ffu))).x;
    // DXBC 27: utof r0.x, r0.x
    arithmetic = float4(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 28: ubfe r1.xy, l(0x00000008, 0x00000008, 0x00000000, 0x00000000), l(0x00000008, 0x00000010, 0x00000000, 0x00000000), r4.wwww
    r1.xy = (LiveNativeEffectUbfe(uint4(0x00000008u, 0x00000008u, 0x00000000u, 0x00000000u), uint4(0x00000008u, 0x00000010u, 0x00000000u, 0x00000000u), r4.wwww)).xy;
    // DXBC 29: ushr r1.z, r4.w, l(0x00000018)
    r1.z = ((r4.wwww >> (uint4(0x00000018u, 0x00000018u, 0x00000018u, 0x00000018u) & 31u))).z;
    // DXBC 30: utof r0.yzw, r1.xxyz
    arithmetic = float4(r1.xxyz);
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 31: mul r0.xyzw, r0.xyzw, l(0x3b808081, 0x3b808081, 0x3b808081, 0x3b808081)
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(0x3b808081u, 0x3b808081u, 0x3b808081u, 0x3b808081u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: add r1.xyzw, v2.xyzw, l(0xbf800000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(v2.xyzw) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: mad r1.xyzw, cb0[145].xxxx, r1.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(unity_ParticleUseMeshColors), asuint(unity_ParticleUseMeshColors), asuint(unity_ParticleUseMeshColors), asuint(unity_ParticleUseMeshColors))), asfloat(r1.xyzw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mul o2.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(r1.xyzw);
    o2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mul r0.x, r2.y, cb0[65].z
    arithmetic = asfloat(r2.yyyy) * asfloat(uint4(asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1]), asuint(unity_MatrixV[2][1])));
    r0.x = asuint(arithmetic).x;
    // DXBC 36: mad r0.x, cb0[64].z, r2.x, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]), asuint(unity_MatrixV[2][0]))), asfloat(r2.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 37: add r0.yzw, r2.xxyz, -cb0[143].xxyz
    arithmetic = asfloat(r2.xxyz) + asfloat((uint4(asuint(_Global_FogWorld_Origin.x), asuint(_Global_FogWorld_Origin.x), asuint(_Global_FogWorld_Origin.y), asuint(_Global_FogWorld_Origin.z)) ^ 0x80000000u));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 38: div o3.y, r2.y, cb0[142].y
    arithmetic = asfloat(r2.yyyy) / asfloat(uint4(asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight), asuint(_Global_MaxHeight)));
    o3.y = asuint(arithmetic).y;
    // DXBC 39: mad r0.x, cb0[66].z, r2.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]), asuint(unity_MatrixV[2][2]))), asfloat(r2.zzzz), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 40: add r0.x, r0.x, cb0[67].z
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3]), asuint(unity_MatrixV[2][3])));
    r0.x = asuint(arithmetic).x;
    // DXBC 41: add r0.x, -r0.x, -cb0[140].w
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat((uint4(asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w), asuint(_Global_FogMinDistance.w)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 42: add r0.yzw, r0.yyzw, -cb0[140].xxyz
    arithmetic = asfloat(r0.yyzw) + asfloat((uint4(asuint(_Global_FogMinDistance.x), asuint(_Global_FogMinDistance.x), asuint(_Global_FogMinDistance.y), asuint(_Global_FogMinDistance.z)) ^ 0x80000000u));
    r0.yzw = asuint(arithmetic).yzw;
    // DXBC 43: div r0.xyzw, r0.xyzw, cb0[141].wxyz
    arithmetic = asfloat(r0.xyzw) / asfloat(uint4(asuint(_Global_FogLength.w), asuint(_Global_FogLength.x), asuint(_Global_FogLength.y), asuint(_Global_FogLength.z)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 44: dp3 r0.y, |r0.yzwy|, |r0.yzwy|
    arithmetic = (dot((asfloat((r0.yzwy & 0x7fffffffu))).xyz, (asfloat((r0.yzwy & 0x7fffffffu))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 45: add_sat o3.x, r0.x, r0.y
    arithmetic = saturate(asfloat(r0.xxxx) + asfloat(r0.yyyy));
    o3.x = asuint(arithmetic).x;
    // DXBC 46: mov o4.x, v3.x
    o4.x = (v3.xxxx).x;
    // DXBC 47: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord4.x = asfloat(o1).z;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord8.xy = asfloat(o3).xy;
    result.instanceID.x = o4.x;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 3
// DXBC SHA256 8ddd6cbf264f6c0afda8b8d077a1fa55b76d2c80631219aa000713f51d895883; native blob 9; parameter blob 6
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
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
    v1.z = asuint(input.texcoord4.x);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xy = asuint(input.texcoord8.xy);
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.xyzw, r0.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: div_sat r1.x, v1.z, cb1[3].x
    arithmetic = saturate(asfloat(v1.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyz, r0.xyzx, cb1[4].xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x))), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 8: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mad o0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 4
// DXBC SHA256 31e03f4f8702eaa8644e1b49c2b9752aaa08bd519a7aa119496fbddbdab1db6d; native blob 10; parameter blob 7
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.z = asuint(input.texcoord4.x);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xy = asuint(input.texcoord8.xy);
    v4.x = input.instanceID.x;
    // DXBC 0: iadd r0.x, v4.x, cb1[0].x
    r0.x = ((v4.xxxx + uint4(asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID)))).x;
    // DXBC 1: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.xyzw, r1.xyzw, cb3[r0.x + 0].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(LiveNativeEffectRead_PropsArray(asuint(r0.x) + 0).xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r0.xyzw, r0.xyzw, cb2[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: div_sat r1.x, v1.z, cb2[2].x
    arithmetic = saturate(asfloat(v1.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 5: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r0.xyz, r0.xyzx, cb2[3].xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x))), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 9: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 10: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 11: mad o0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 12: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 5
// DXBC SHA256 94bec635d663418d77ca45d0e553535537dc425f2c3c50a6873898d80b4e6a6d; native blob 11; parameter blob 8
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    uint4 v4 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.z = asuint(input.texcoord4.x);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xy = asuint(input.texcoord8.xy);
    v4.x = input.instanceID.x;
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, cb1[1].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r0.xyzw, r0.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(_FillColor.x), asuint(_FillColor.y), asuint(_FillColor.z), asuint(_FillColor.w)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: div_sat r1.x, v1.z, cb1[3].x
    arithmetic = saturate(asfloat(v1.zzzz) / asfloat(uint4(asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade), asuint(_GroundFade))));
    r1.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) * asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyzw, r0.xyzw, v2.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyz, r0.xyzx, cb1[4].xyzx, -cb0[139].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x))), asfloat((uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x)) ^ 0x80000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 7: mov o0.w, r0.w
    o0.w = (r0.wwww).w;
    // DXBC 8: add r1.xy, -v3.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat((v3.xyxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad_sat r0.w, r1.x, r1.y, cb0[142].x
    arithmetic = saturate(mad(asfloat(r1.xxxx), asfloat(r1.yyyy), asfloat(uint4(asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity), asuint(_Global_MaxDensity)))));
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mad o0.xyz, r0.wwww, r0.xyzx, cb0[139].xyzx
    arithmetic = mad(asfloat(r0.wwww), asfloat(r0.xyzx), asfloat(uint4(asuint(_Global_FogColor.x), asuint(_Global_FogColor.y), asuint(_Global_FogColor.z), asuint(_Global_FogColor.x))));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: ret
    return asfloat(o0);
}
#endif
