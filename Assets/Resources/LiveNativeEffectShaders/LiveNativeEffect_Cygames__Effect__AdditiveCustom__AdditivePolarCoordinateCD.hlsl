// Native EFFECT source: Cygames/Effect/AdditiveCustom/AdditivePolarCoordinateCD
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/additivepolarcoordinatecd.shader
// Native shader pathID -1371354327955113807
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 texcoord11 : TEXCOORD11;
    float4 texcoord12 : TEXCOORD12;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float _AppTime;
float4 _Color;
float4 _MainTex_ST;
float _MainTileX;
float _MainTileY;
float4 _MaskTex_ST;
float _MaskTileX;
float _MaskTileY;
float _RotMsk;
float _RotSpd;
float _SclMsk;
float _SclSpd;
float _XOffs;
float _YOffs;
CBUFFER_END
float _EnableScrollAppTime;
float2 _GlobalMipBias;
float _GlobalTimeScale;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 2f8d4890f53f54661d1534236af85ce10d3f3e1921af6305bc125d2a26ff9527; native blob 1; parameter blob 0
struct LiveNativeEffectAttributes
{
    float3 position0 : POSITION0;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 color0 : COLOR0;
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
    v2.xyzw = asuint(input.texcoord1);
    v3.xyzw = asuint(input.color0);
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
    // DXBC 8: mad r0.xy, v1.xyxx, cb2[1].xyxx, cb2[1].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x))), asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z))));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: add o1.zw, r0.xxxy, cb2[4].xxxy
    arithmetic = asfloat(r0.xxxy) + asfloat(uint4(asuint(_XOffs), asuint(_XOffs), asuint(_XOffs), asuint(_YOffs)));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: mad r0.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(_MainTex_ST.x), asuint(_MainTex_ST.y), asuint(_MainTex_ST.x), asuint(_MainTex_ST.x))), asfloat(uint4(asuint(_MainTex_ST.z), asuint(_MainTex_ST.w), asuint(_MainTex_ST.z), asuint(_MainTex_ST.z))));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 11: add o1.xy, r0.xyxx, cb2[4].xyxx
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_XOffs), asuint(_YOffs), asuint(_XOffs), asuint(_XOffs)));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 12: mov o2.xyzw, v3.xyzw
    o2.xyzw = (v3.xyzw).xyzw;
    // DXBC 13: mov o3.xyzw, v1.xyzw
    o3.xyzw = (v1.xyzw).xyzw;
    // DXBC 14: mov o4.xyzw, v2.xyzw
    o4.xyzw = (v2.xyzw).xyzw;
    // DXBC 15: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.color0.xyzw = asfloat(o2).xyzw;
    result.texcoord11.xyzw = asfloat(o3).xyzw;
    result.texcoord12.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 8ab37640d6d8f70f0180c7d69774f2cdc82aa4827b493db18812473da243ad2b; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    v3.xyzw = asuint(input.texcoord11.xyzw);
    v4.xyzw = asuint(input.texcoord12.xyzw);
    // DXBC 0: mad r0.xyzw, v1.yxwz, l(0x40000000, 0x40000000, 0x40000000, 0x40000000), l(0xbf800000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = mad(asfloat(v1.yxwz), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: max r1.xy, |r0.ywyy|, |r0.xzxx|
    arithmetic = max(asfloat((r0.ywyy & 0x7fffffffu)), asfloat((r0.xzxx & 0x7fffffffu)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 2: div r1.xy, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r1.xyxx
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r1.xyxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 3: min r1.zw, |r0.yyyw|, |r0.xxxz|
    arithmetic = min(asfloat((r0.yyyw & 0x7fffffffu)), asfloat((r0.xxxz & 0x7fffffffu)));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 4: mul r1.xy, r1.xyxx, r1.zwzz
    arithmetic = asfloat(r1.xyxx) * asfloat(r1.zwzz);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 5: mul r1.zw, r1.xxxy, r1.xxxy
    arithmetic = asfloat(r1.xxxy) * asfloat(r1.xxxy);
    r1.zw = asuint(arithmetic).zw;
    // DXBC 6: mad r2.xy, r1.zwzz, l(0x3caaae5f, 0x3caaae5f, 0x00000000, 0x00000000), l(0xbdae5a36, 0xbdae5a36, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zwzz), asfloat(uint4(0x3caaae5fu, 0x3caaae5fu, 0x00000000u, 0x00000000u)), asfloat(uint4(0xbdae5a36u, 0xbdae5a36u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 7: mad r2.xy, r1.zwzz, r2.xyxx, l(0x3e3876e2, 0x3e3876e2, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zwzz), asfloat(r2.xyxx), asfloat(uint4(0x3e3876e2u, 0x3e3876e2u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 8: mad r2.xy, r1.zwzz, r2.xyxx, l(0xbea91d04, 0xbea91d04, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r1.zwzz), asfloat(r2.xyxx), asfloat(uint4(0xbea91d04u, 0xbea91d04u, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 9: mad r1.zw, r1.zzzw, r2.xxxy, l(0x00000000, 0x00000000, 0x3f7ff738, 0x3f7ff738)
    arithmetic = mad(asfloat(r1.zzzw), asfloat(r2.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f7ff738u, 0x3f7ff738u)));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 10: mul r2.xy, r1.zwzz, r1.xyxx
    arithmetic = asfloat(r1.zwzz) * asfloat(r1.xyxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 11: mad r2.xy, r2.xyxx, l(0xc0000000, 0xc0000000, 0x00000000, 0x00000000), l(0x3fc90fdb, 0x3fc90fdb, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r2.xyxx), asfloat(uint4(0xc0000000u, 0xc0000000u, 0x00000000u, 0x00000000u)), asfloat(uint4(0x3fc90fdbu, 0x3fc90fdbu, 0x00000000u, 0x00000000u)));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 12: lt r2.zw, |r0.yyyw|, |r0.xxxz|
    r2.zw = ((uint4(asfloat((r0.yyyw & 0x7fffffffu)) < asfloat((r0.xxxz & 0x7fffffffu))) * 0xffffffffu)).zw;
    // DXBC 13: and r2.xy, r2.zwzz, r2.xyxx
    r2.xy = ((r2.zwzz & r2.xyxx)).xy;
    // DXBC 14: mad r1.xy, r1.xyxx, r1.zwzz, r2.xyxx
    arithmetic = mad(asfloat(r1.xyxx), asfloat(r1.zwzz), asfloat(r2.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 15: lt r1.zw, r0.yyyw, -r0.yyyw
    r1.zw = ((uint4(asfloat(r0.yyyw) < asfloat((r0.yyyw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 16: and r1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0xc0490fdb, 0xc0490fdb)
    r1.zw = ((r1.zzzw & uint4(0x00000000u, 0x00000000u, 0xc0490fdbu, 0xc0490fdbu))).zw;
    // DXBC 17: add r1.xy, r1.zwzz, r1.xyxx
    arithmetic = asfloat(r1.zwzz) + asfloat(r1.xyxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 18: min r1.zw, r0.yyyw, r0.xxxz
    arithmetic = min(asfloat(r0.yyyw), asfloat(r0.xxxz));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 19: lt r1.zw, r1.zzzw, -r1.zzzw
    r1.zw = ((uint4(asfloat(r1.zzzw) < asfloat((r1.zzzw ^ 0x80000000u))) * 0xffffffffu)).zw;
    // DXBC 20: max r2.xy, r0.ywyy, r0.xzxx
    arithmetic = max(asfloat(r0.ywyy), asfloat(r0.xzxx));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 21: ge r2.xy, r2.xyxx, -r2.xyxx
    r2.xy = ((uint4(asfloat(r2.xyxx) >= asfloat((r2.xyxx ^ 0x80000000u))) * 0xffffffffu)).xy;
    // DXBC 22: and r1.zw, r1.zzzw, r2.xxxy
    r1.zw = ((r1.zzzw & r2.xxxy)).zw;
    // DXBC 23: movc r1.xy, r1.zwzz, -r1.xyxx, r1.xyxx
    r1.xy = (LiveNativeEffectSelect(r1.zwzz, (r1.xyxx ^ 0x80000000u), r1.xyxx)).xy;
    // DXBC 24: mul r1.xy, r1.xyxx, l(0x3e22f983, 0x3e22f983, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) * asfloat(uint4(0x3e22f983u, 0x3e22f983u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 25: mad r1.x, r1.x, cb1[4].w, l(0x3f400000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(asuint(_MainTileY), asuint(_MainTileY), asuint(_MainTileY), asuint(_MainTileY))), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 26: mad r1.y, r1.y, cb1[5].w, l(0x3f400000)
    arithmetic = mad(asfloat(r1.yyyy), asfloat(uint4(asuint(_MaskTileY), asuint(_MaskTileY), asuint(_MaskTileY), asuint(_MaskTileY))), asfloat(uint4(0x3f400000u, 0x3f400000u, 0x3f400000u, 0x3f400000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 27: add r1.y, r1.y, v4.y
    arithmetic = asfloat(r1.yyyy) + asfloat(v4.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 28: add r1.x, r1.x, v3.w
    arithmetic = asfloat(r1.xxxx) + asfloat(v3.wwww);
    r1.x = asuint(arithmetic).x;
    // DXBC 29: mul r1.z, cb0[136].x, cb1[8].x
    arithmetic = asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale))) * asfloat(uint4(asuint(_AppTime), asuint(_AppTime), asuint(_AppTime), asuint(_AppTime)));
    r1.z = asuint(arithmetic).z;
    // DXBC 30: mul r1.z, r1.z, l(0x3d4ccccd)
    arithmetic = asfloat(r1.zzzz) * asfloat(uint4(0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu, 0x3d4ccccdu));
    r1.z = asuint(arithmetic).z;
    // DXBC 31: ge r1.w, l(0x00000000), cb0[139].x
    r1.w = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime), asuint(_EnableScrollAppTime)))) * 0xffffffffu)).w;
    // DXBC 32: mul r2.x, cb0[15].x, cb0[136].x
    arithmetic = asfloat(uint4(asuint(_Time.x), asuint(_Time.x), asuint(_Time.x), asuint(_Time.x))) * asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale)));
    r2.x = asuint(arithmetic).x;
    // DXBC 33: movc r1.z, r1.w, r2.x, r1.z
    r1.z = (LiveNativeEffectSelect(r1.wwww, r2.xxxx, r1.zzzz)).z;
    // DXBC 34: mad r2.x, cb1[3].y, r1.z, r1.x
    arithmetic = mad(asfloat(uint4(asuint(_RotSpd), asuint(_RotSpd), asuint(_RotSpd), asuint(_RotSpd))), asfloat(r1.zzzz), asfloat(r1.xxxx));
    r2.x = asuint(arithmetic).x;
    // DXBC 35: mul r0.xy, r0.yxyy, cb1[4].zzzz
    arithmetic = asfloat(r0.yxyy) * asfloat(uint4(asuint(_MainTileX), asuint(_MainTileX), asuint(_MainTileX), asuint(_MainTileX)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 36: mul r0.zw, r0.wwwz, cb1[5].zzzz
    arithmetic = asfloat(r0.wwwz) * asfloat(uint4(asuint(_MaskTileX), asuint(_MaskTileX), asuint(_MaskTileX), asuint(_MaskTileX)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 37: mul r0.xyzw, r0.xyzw, r0.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(r0.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 38: add r0.xz, r0.yywy, r0.xxzx
    arithmetic = asfloat(r0.yywy) + asfloat(r0.xxzx);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 39: sqrt r0.xz, r0.xxzx
    arithmetic = sqrt(asfloat(r0.xxzx));
    r0.xz = asuint(arithmetic).xz;
    // DXBC 40: add r0.xz, -r0.xxzx, l(0x3f800000, 0x00000000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r0.xxzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x00000000u, 0x3f800000u, 0x00000000u));
    r0.xz = asuint(arithmetic).xz;
    // DXBC 41: add r0.z, r0.z, v4.x
    arithmetic = asfloat(r0.zzzz) + asfloat(v4.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 42: mad r3.y, cb1[3].z, r1.z, r0.z
    arithmetic = mad(asfloat(uint4(asuint(_SclMsk), asuint(_SclMsk), asuint(_SclMsk), asuint(_SclMsk))), asfloat(r1.zzzz), asfloat(r0.zzzz));
    r3.y = asuint(arithmetic).y;
    // DXBC 43: add r0.x, r0.x, v3.z
    arithmetic = asfloat(r0.xxxx) + asfloat(v3.zzzz);
    r0.x = asuint(arithmetic).x;
    // DXBC 44: mad r2.y, cb1[3].x, r1.z, r0.x
    arithmetic = mad(asfloat(uint4(asuint(_SclSpd), asuint(_SclSpd), asuint(_SclSpd), asuint(_SclSpd))), asfloat(r1.zzzz), asfloat(r0.xxxx));
    r2.y = asuint(arithmetic).y;
    // DXBC 45: mad r3.x, cb1[3].w, r1.z, r1.y
    arithmetic = mad(asfloat(uint4(asuint(_RotMsk), asuint(_RotMsk), asuint(_RotMsk), asuint(_RotMsk))), asfloat(r1.zzzz), asfloat(r1.yyyy));
    r3.x = asuint(arithmetic).x;
    // DXBC 46: sample_b r0.xyzw, r3.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(r3.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 47: sample_b r1.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 48: mul r0.xyzw, r0.xxxx, r1.xyzw
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 49: mul r1.xyzw, v2.xyzw, cb1[2].xyzw
    arithmetic = asfloat(v2.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 50: mul o0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(r1.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 51: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 2
// DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29; native blob 5; parameter blob 4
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

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 3
// DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b; native blob 6; parameter blob 4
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
