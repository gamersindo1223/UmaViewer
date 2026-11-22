// Native EFFECT source: Cygames/Effect/_Other/AlphaTestCutOff
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/alphatestcutoff.shader
// Native shader pathID -6540269703278660842
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float4 _Color;
float _CutOff;
float4 _MainTex_ST;
CBUFFER_END
float4 _WorldSpaceLightPos0;
float4 unity_LightShadowBias;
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
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 58a104b6e2e18c35d084aab364b6109262274ea36d2af212f1fe6b7be4222033; native blob 1; parameter blob 0
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord0);
    // DXBC 0: mul r0.xyzw, v0.yyyy, cb0[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.xyzw, cb0[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb0[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, r0.xyzw, cb0[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb1[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb1[17].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb1[19].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb1[20].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 9: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 798ae8ad85e661e8872c1adc62ae7dc6919227a0ce159d458eb6b00bf66d10a7; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    // DXBC 0: sample r0.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.xyxx)).xy).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.x, r0.w, -cb0[1].x
    arithmetic = asfloat(r0.wwww) + asfloat((uint4(asuint(_CutOff), asuint(_CutOff), asuint(_CutOff), asuint(_CutOff)) ^ 0x80000000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 3: lt r0.x, r1.x, l(0x00000000)
    r0.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 4: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 5: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 2
// DXBC SHA256 b7ec191a3113b797e56f62ed701dfa5cedbdd957125d3e1bfa9f27bb4f28826e; native blob 6; parameter blob 4
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float4 texcoord0 : TEXCOORD0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xyzw = asuint(input.texcoord0);
    // DXBC 0: dp3 r0.x, v1.xyzx, cb2[4].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0])))).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 1: dp3 r0.y, v1.xyzx, cb2[5].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 2: dp3 r0.z, v1.xyzx, cb2[6].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2])))).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 3: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 4: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r1.xyzw, v0.yyyy, cb2[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb2[0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r1.xyzw, cb2[2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r1.xyzw, cb2[3].xyzw, v0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3]))), asfloat(v0.wwww), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mad r2.xyz, -r1.xyzx, cb0[0].wwww, cb0[0].xyzx
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(uint4(asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w))), asfloat(uint4(asuint(_WorldSpaceLightPos0.x), asuint(_WorldSpaceLightPos0.y), asuint(_WorldSpaceLightPos0.z), asuint(_WorldSpaceLightPos0.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: dp3 r0.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 12: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 13: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r0.w, r0.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 15: mad r0.w, -r0.w, r0.w, l(0x3f800000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 16: sqrt r0.w, r0.w
    arithmetic = sqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: mul r0.w, r0.w, cb1[5].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z)));
    r0.w = asuint(arithmetic).w;
    // DXBC 18: mad r0.xyz, -r0.xyzx, r0.wwww, r1.xyzx
    arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: ne r0.w, cb1[5].z, l(0x00000000)
    r0.w = ((uint4(asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 20: movc r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    r0.xyz = (LiveNativeEffectSelect(r0.wwww, r0.xyzx, r1.xyzx)).xyz;
    // DXBC 21: mul r2.xyzw, r0.yyyy, cb3[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r2.xyzw, cb3[17].xyzw, r0.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: mad r0.xyzw, cb3[19].xyzw, r0.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r2.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.xyzw, cb3[20].xyzw, r1.wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: div r1.x, cb1[5].x, r0.w
    arithmetic = asfloat(uint4(asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x))) / asfloat(r0.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 26: min r1.x, r1.x, l(0x00000000)
    arithmetic = min(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 27: max r1.x, r1.x, l(0xbf800000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 28: add r0.z, r0.z, r1.x
    arithmetic = asfloat(r0.zzzz) + asfloat(r1.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 29: min r1.x, r0.w, r0.z
    arithmetic = min(asfloat(r0.wwww), asfloat(r0.zzzz));
    r1.x = asuint(arithmetic).x;
    // DXBC 30: mov o0.xyw, r0.xyxw
    o0.xyw = (r0.xyxw).xyw;
    // DXBC 31: add r0.x, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 32: mad o0.z, cb1[5].y, r0.x, r0.z
    arithmetic = mad(asfloat(uint4(asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y))), asfloat(r0.xxxx), asfloat(r0.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 33: mad o1.xy, v2.xyxx, cb4[0].xyxx, cb4[0].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 34: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord1.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 3
// DXBC SHA256 6295b52ec428b03c0a8fd0bcd92069964d2c1b5401c164a081123a95a5562ced; native blob 7; parameter blob 4
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float4 texcoord0 : TEXCOORD0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyz = asuint(input.normal0);
    v2.xyzw = asuint(input.texcoord0);
    // DXBC 0: dp3 r0.x, v1.xyzx, cb2[4].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][0]), asuint(unity_WorldToObject[1][0]), asuint(unity_WorldToObject[2][0]), asuint(unity_WorldToObject[0][0])))).xyz)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 1: dp3 r0.y, v1.xyzx, cb2[5].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][1]), asuint(unity_WorldToObject[1][1]), asuint(unity_WorldToObject[2][1]), asuint(unity_WorldToObject[0][1])))).xyz)).xxxx;
    r0.y = asuint(arithmetic).y;
    // DXBC 2: dp3 r0.z, v1.xyzx, cb2[6].xyzx
    arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(uint4(asuint(unity_WorldToObject[0][2]), asuint(unity_WorldToObject[1][2]), asuint(unity_WorldToObject[2][2]), asuint(unity_WorldToObject[0][2])))).xyz)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 3: dp3 r0.w, r0.xyzx, r0.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r0.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 4: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mul r0.xyz, r0.wwww, r0.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r0.xyzx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 6: mul r1.xyzw, v0.yyyy, cb2[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb2[0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r1.xyzw, cb2[2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: mad r1.xyzw, cb2[3].xyzw, v0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3]))), asfloat(v0.wwww), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mad r2.xyz, -r1.xyzx, cb0[0].wwww, cb0[0].xyzx
    arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(uint4(asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w))), asfloat(uint4(asuint(_WorldSpaceLightPos0.x), asuint(_WorldSpaceLightPos0.y), asuint(_WorldSpaceLightPos0.z), asuint(_WorldSpaceLightPos0.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: dp3 r0.w, r2.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 12: rsq r0.w, r0.w
    arithmetic = rsqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 13: mul r2.xyz, r0.wwww, r2.xyzx
    arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 14: dp3 r0.w, r0.xyzx, r2.xyzx
    arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
    r0.w = asuint(arithmetic).w;
    // DXBC 15: mad r0.w, -r0.w, r0.w, l(0x3f800000)
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 16: sqrt r0.w, r0.w
    arithmetic = sqrt(asfloat(r0.wwww));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: mul r0.w, r0.w, cb1[5].z
    arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z)));
    r0.w = asuint(arithmetic).w;
    // DXBC 18: mad r0.xyz, -r0.xyzx, r0.wwww, r1.xyzx
    arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r1.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 19: ne r0.w, cb1[5].z, l(0x00000000)
    r0.w = ((uint4(asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
    // DXBC 20: movc r0.xyz, r0.wwww, r0.xyzx, r1.xyzx
    r0.xyz = (LiveNativeEffectSelect(r0.wwww, r0.xyzx, r1.xyzx)).xyz;
    // DXBC 21: mul r2.xyzw, r0.yyyy, cb3[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r2.xyzw, cb3[17].xyzw, r0.xxxx, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r2.xyzw));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: mad r0.xyzw, cb3[19].xyzw, r0.zzzz, r2.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r2.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.xyzw, cb3[20].xyzw, r1.wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: min r1.x, r0.w, r0.z
    arithmetic = min(asfloat(r0.wwww), asfloat(r0.zzzz));
    r1.x = asuint(arithmetic).x;
    // DXBC 26: add r1.x, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 27: mad o0.z, cb1[5].y, r1.x, r0.z
    arithmetic = mad(asfloat(uint4(asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y))), asfloat(r1.xxxx), asfloat(r0.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 28: mov o0.xyw, r0.xyxw
    o0.xyw = (r0.xyxw).xyw;
    // DXBC 29: mad o1.xy, v2.xyxx, cb4[0].xyxx, cb4[0].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 30: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord1.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 4
// DXBC SHA256 92b870e1571a9664ca2f7b9a4a46bf091c6600f9987db751cce08718fad470bb; native blob 8; parameter blob 5
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float4 texcoord0 : TEXCOORD0;
    uint instanceID : SV_INSTANCEID0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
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
    v1.xyz = asuint(input.normal0);
    v2.xyzw = asuint(input.texcoord0);
    v3.x = input.instanceID;
    // DXBC 0: iadd r0.x, v3.x, cb3[0].x
    r0.x = ((v3.xxxx + uint4(asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID)))).x;
    // DXBC 1: ishl r0.x, r0.x, l(0x00000003)
    r0.x = ((r0.xxxx << (uint4(0x00000003u, 0x00000003u, 0x00000003u, 0x00000003u) & 31u))).x;
    // DXBC 2: mul r1.xyzw, v0.yyyy, cb4[r0.x + 1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 1).xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r1.xyzw, cb4[r0.x + 0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 0).xyzw), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r1.xyzw, cb4[r0.x + 2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 2).xyzw), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb4[r0.x + 3].xyzw, v0.wwww, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 3).xyzw), asfloat(v0.wwww), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: ne r0.y, cb1[5].z, l(0x00000000)
    r0.y = ((uint4(asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
    // DXBC 7: if_nz r0.y
    if ((r0.yyyy).x != 0u) {
        // DXBC 8: dp3 r2.x, v1.xyzx, cb4[r0.x + 4].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 4).xyzx)).xyz)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 9: dp3 r2.y, v1.xyzx, cb4[r0.x + 5].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 5).xyzx)).xyz)).xxxx;
        r2.y = asuint(arithmetic).y;
        // DXBC 10: dp3 r2.z, v1.xyzx, cb4[r0.x + 6].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 6).xyzx)).xyz)).xxxx;
        r2.z = asuint(arithmetic).z;
        // DXBC 11: dp3 r0.x, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.x = asuint(arithmetic).x;
        // DXBC 12: rsq r0.x, r0.x
        arithmetic = rsqrt(asfloat(r0.xxxx));
        r0.x = asuint(arithmetic).x;
        // DXBC 13: mul r0.xyz, r0.xxxx, r2.xyzx
        arithmetic = asfloat(r0.xxxx) * asfloat(r2.xyzx);
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 14: mad r2.xyz, -r1.xyzx, cb0[0].wwww, cb0[0].xyzx
        arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(uint4(asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w))), asfloat(uint4(asuint(_WorldSpaceLightPos0.x), asuint(_WorldSpaceLightPos0.y), asuint(_WorldSpaceLightPos0.z), asuint(_WorldSpaceLightPos0.x))));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 15: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 16: rsq r0.w, r0.w
        arithmetic = rsqrt(asfloat(r0.wwww));
        r0.w = asuint(arithmetic).w;
        // DXBC 17: mul r2.xyz, r0.wwww, r2.xyzx
        arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 18: dp3 r0.w, r0.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 19: mad r0.w, -r0.w, r0.w, l(0x3f800000)
        arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 20: sqrt r0.w, r0.w
        arithmetic = sqrt(asfloat(r0.wwww));
        r0.w = asuint(arithmetic).w;
        // DXBC 21: mul r0.w, r0.w, cb1[5].z
        arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z)));
        r0.w = asuint(arithmetic).w;
        // DXBC 22: mad r1.xyz, -r0.xyzx, r0.wwww, r1.xyzx
        arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r1.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 23: endif
    }
    // DXBC 24: mul r0.xyzw, r1.yyyy, cb2[18].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r0.xyzw, cb2[17].xyzw, r1.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r0.xyzw, cb2[19].xyzw, r1.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r0.xyzw, cb2[20].xyzw, r1.wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: div r1.x, cb1[5].x, r0.w
    arithmetic = asfloat(uint4(asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x), asuint(unity_LightShadowBias.x))) / asfloat(r0.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 29: min r1.x, r1.x, l(0x00000000)
    arithmetic = min(asfloat(r1.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 30: max r1.x, r1.x, l(0xbf800000)
    arithmetic = max(asfloat(r1.xxxx), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 31: add r0.z, r0.z, r1.x
    arithmetic = asfloat(r0.zzzz) + asfloat(r1.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 32: min r1.x, r0.w, r0.z
    arithmetic = min(asfloat(r0.wwww), asfloat(r0.zzzz));
    r1.x = asuint(arithmetic).x;
    // DXBC 33: add r1.x, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 34: mad o0.z, cb1[5].y, r1.x, r0.z
    arithmetic = mad(asfloat(uint4(asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y))), asfloat(r1.xxxx), asfloat(r0.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 35: mad o1.xy, v2.xyxx, cb5[0].xyxx, cb5[0].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 36: mov o0.xyw, r0.xyxw
    o0.xyw = (r0.xyxw).xyw;
    // DXBC 37: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord1.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 5
// DXBC SHA256 612d67ebd36bd0f618522dcd330a4bb4925759810216958d49db3cd0c217ed9e; native blob 9; parameter blob 5
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
    float3 normal0 : NORMAL0;
    float4 texcoord0 : TEXCOORD0;
    uint instanceID : SV_INSTANCEID0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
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
    v1.xyz = asuint(input.normal0);
    v2.xyzw = asuint(input.texcoord0);
    v3.x = input.instanceID;
    // DXBC 0: iadd r0.x, v3.x, cb3[0].x
    r0.x = ((v3.xxxx + uint4(asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID), asuint(unity_BaseInstanceID)))).x;
    // DXBC 1: ishl r0.x, r0.x, l(0x00000003)
    r0.x = ((r0.xxxx << (uint4(0x00000003u, 0x00000003u, 0x00000003u, 0x00000003u) & 31u))).x;
    // DXBC 2: mul r1.xyzw, v0.yyyy, cb4[r0.x + 1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 1).xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r1.xyzw, cb4[r0.x + 0].xyzw, v0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 0).xyzw), asfloat(v0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mad r1.xyzw, cb4[r0.x + 2].xyzw, v0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 2).xyzw), asfloat(v0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb4[r0.x + 3].xyzw, v0.wwww, r1.xyzw
    arithmetic = mad(asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 3).xyzw), asfloat(v0.wwww), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: ne r0.y, cb1[5].z, l(0x00000000)
    r0.y = ((uint4(asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z))) != asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
    // DXBC 7: if_nz r0.y
    if ((r0.yyyy).x != 0u) {
        // DXBC 8: dp3 r2.x, v1.xyzx, cb4[r0.x + 4].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 4).xyzx)).xyz)).xxxx;
        r2.x = asuint(arithmetic).x;
        // DXBC 9: dp3 r2.y, v1.xyzx, cb4[r0.x + 5].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 5).xyzx)).xyz)).xxxx;
        r2.y = asuint(arithmetic).y;
        // DXBC 10: dp3 r2.z, v1.xyzx, cb4[r0.x + 6].xyzx
        arithmetic = (dot((asfloat(v1.xyzx)).xyz, (asfloat(LiveNativeEffectRead_unity_Builtins0Array(asuint(r0.x) + 6).xyzx)).xyz)).xxxx;
        r2.z = asuint(arithmetic).z;
        // DXBC 11: dp3 r0.x, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.x = asuint(arithmetic).x;
        // DXBC 12: rsq r0.x, r0.x
        arithmetic = rsqrt(asfloat(r0.xxxx));
        r0.x = asuint(arithmetic).x;
        // DXBC 13: mul r0.xyz, r0.xxxx, r2.xyzx
        arithmetic = asfloat(r0.xxxx) * asfloat(r2.xyzx);
        r0.xyz = asuint(arithmetic).xyz;
        // DXBC 14: mad r2.xyz, -r1.xyzx, cb0[0].wwww, cb0[0].xyzx
        arithmetic = mad(asfloat((r1.xyzx ^ 0x80000000u)), asfloat(uint4(asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w), asuint(_WorldSpaceLightPos0.w))), asfloat(uint4(asuint(_WorldSpaceLightPos0.x), asuint(_WorldSpaceLightPos0.y), asuint(_WorldSpaceLightPos0.z), asuint(_WorldSpaceLightPos0.x))));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 15: dp3 r0.w, r2.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r2.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 16: rsq r0.w, r0.w
        arithmetic = rsqrt(asfloat(r0.wwww));
        r0.w = asuint(arithmetic).w;
        // DXBC 17: mul r2.xyz, r0.wwww, r2.xyzx
        arithmetic = asfloat(r0.wwww) * asfloat(r2.xyzx);
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 18: dp3 r0.w, r0.xyzx, r2.xyzx
        arithmetic = (dot((asfloat(r0.xyzx)).xyz, (asfloat(r2.xyzx)).xyz)).xxxx;
        r0.w = asuint(arithmetic).w;
        // DXBC 19: mad r0.w, -r0.w, r0.w, l(0x3f800000)
        arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
        r0.w = asuint(arithmetic).w;
        // DXBC 20: sqrt r0.w, r0.w
        arithmetic = sqrt(asfloat(r0.wwww));
        r0.w = asuint(arithmetic).w;
        // DXBC 21: mul r0.w, r0.w, cb1[5].z
        arithmetic = asfloat(r0.wwww) * asfloat(uint4(asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z), asuint(unity_LightShadowBias.z)));
        r0.w = asuint(arithmetic).w;
        // DXBC 22: mad r1.xyz, -r0.xyzx, r0.wwww, r1.xyzx
        arithmetic = mad(asfloat((r0.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(r1.xyzx));
        r1.xyz = asuint(arithmetic).xyz;
        // DXBC 23: endif
    }
    // DXBC 24: mul r0.xyzw, r1.yyyy, cb2[18].xyzw
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r0.xyzw, cb2[17].xyzw, r1.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r1.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r0.xyzw, cb2[19].xyzw, r1.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r1.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mad r0.xyzw, cb2[20].xyzw, r1.wwww, r0.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r1.wwww), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: min r1.x, r0.w, r0.z
    arithmetic = min(asfloat(r0.wwww), asfloat(r0.zzzz));
    r1.x = asuint(arithmetic).x;
    // DXBC 29: add r1.x, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 30: mad o0.z, cb1[5].y, r1.x, r0.z
    arithmetic = mad(asfloat(uint4(asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y), asuint(unity_LightShadowBias.y))), asfloat(r1.xxxx), asfloat(r0.zzzz));
    o0.z = asuint(arithmetic).z;
    // DXBC 31: mad o1.xy, v2.xyxx, cb5[0].xyxx, cb5[0].zwzz
    arithmetic = mad(asfloat(v2.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 32: mov o0.xyw, r0.xyxw
    o0.xyw = (r0.xyxw).xyw;
    // DXBC 33: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord1.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 6
// DXBC SHA256 98b0b014a8314cba9c7d788046f3b7d0a04e42f42d79b6a2c6e494a650756efd; native blob 10; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord1.xy);
    // DXBC 0: sample r0.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.xyxx)).xy).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.x, r0.w, cb0[2].w, -cb0[1].x
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(asuint(_Color.w), asuint(_Color.w), asuint(_Color.w), asuint(_Color.w))), asfloat((uint4(asuint(_CutOff), asuint(_CutOff), asuint(_CutOff), asuint(_CutOff)) ^ 0x80000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: lt r0.x, r0.x, l(0x00000000)
    r0.x = ((uint4(asfloat(r0.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 3: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 4: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 5: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 7
// DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29; native blob 15; parameter blob 14
struct LiveNativeEffectAttributes
{
    float4 position0 : POSITION0;
};
LiveNativeEffectVaryings LiveNativeEffectVertex(LiveNativeEffectAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 8
// DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b; native blob 16; parameter blob 14
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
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
