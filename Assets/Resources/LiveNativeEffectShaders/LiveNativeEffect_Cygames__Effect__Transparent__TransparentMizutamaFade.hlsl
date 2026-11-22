// Native EFFECT source: Cygames/Effect/Transparent/TransparentMizutamaFade
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentmizutamafade.shader
// Native shader pathID -50091824092619592
// All native pass states/program variants; no compiled-native production fallback.

#include "LiveNativeEffectCommon.hlsl"
// BEGIN per-shader varyings (live_native_effect_varyings.py)
// Exactly this shader's native transport; see live_native_effect_varyings.py.
struct LiveNativeEffectVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 color0 : COLOR0;
};
// END per-shader varyings
CBUFFER_START(UnityPerMaterial)
float _AA;
float4 _Color;
float _Divide;
float4 _LightProbeColor;
float4 _MainTex_ST;
float4 _MaskTex_ST;
float _Scale;
float _Size;
CBUFFER_END
float2 _GlobalMipBias;
Texture2D<float4> _MainTex;
Texture2D<float4> _MaskTex;
SamplerState sampler_MainTex;
SamplerState sampler_MaskTex;

#if LIVE_NATIVE_EFFECT_VERTEX_PROGRAM == 0
// DXBC SHA256 a744b6063b7aa2e8fdac208365621e75be93c3c3a62d9bebdf0de0ed9f0b26c6; native blob 1; parameter blob 0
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
    // DXBC 9: mad o1.zw, v1.xxxy, cb2[1].xxxy, cb2[1].zzzw
    arithmetic = mad(asfloat(v1.xxxy), asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y))), asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w))));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: mov o2.xyzw, v2.xyzw
    o2.xyzw = (v2.xyzw).xyzw;
    // DXBC 11: ret
    LiveNativeEffectVaryings result = (LiveNativeEffectVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.color0.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM == 1
// DXBC SHA256 b675938f04d5de12034ef8a6569500e01481ddc8ae164710cc808caf66f16ce1; native blob 3; parameter blob 2
float4 LiveNativeEffectFragment(LiveNativeEffectVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xyzw = asuint(input.color0.xyzw);
    // DXBC 0: mul r0.xyzw, v1.xyxy, cb1[3].yyyy
    arithmetic = asfloat(v1.xyxy) * asfloat(uint4(asuint(_Divide), asuint(_Divide), asuint(_Divide), asuint(_Divide)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: round_ni r0.xy, r0.xyxx
    arithmetic = floor(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: frc r0.zw, r0.zzzw
    arithmetic = frac(asfloat(r0.zzzw));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 3: add r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0xbf000000, 0xbf000000)
    arithmetic = asfloat(r0.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0xbf000000u, 0xbf000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 4: dp2 r0.z, r0.zwzz, r0.zwzz
    arithmetic = (dot((asfloat(r0.zwzz)).xy, (asfloat(r0.zwzz)).xy)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 5: sqrt r0.z, r0.z
    arithmetic = sqrt(asfloat(r0.zzzz));
    r0.z = asuint(arithmetic).z;
    // DXBC 6: div r0.xy, r0.xyxx, cb1[3].yyyy
    arithmetic = asfloat(r0.xyxx) / asfloat(uint4(asuint(_Divide), asuint(_Divide), asuint(_Divide), asuint(_Divide)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 7: mul r0.xy, r0.xyxx, cb1[1].xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 8: div r0.xy, r0.xyxx, cb1[3].zzzz
    arithmetic = asfloat(r0.xyxx) / asfloat(uint4(asuint(_Scale), asuint(_Scale), asuint(_Scale), asuint(_Scale)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: div r0.w, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), cb1[3].z
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(uint4(asuint(_Scale), asuint(_Scale), asuint(_Scale), asuint(_Scale)));
    r0.w = asuint(arithmetic).w;
    // DXBC 10: mad r0.w, r0.w, l(0x3f000000), l(0x3f000000)
    arithmetic = mad(asfloat(r0.wwww), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 11: add r0.xy, -r0.wwww, r0.xyxx
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r0.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 12: add r0.xy, r0.xyxx, cb1[1].zwzz
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 13: sample_b r1.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: add r0.x, r1.x, cb1[3].x
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(asuint(_Size), asuint(_Size), asuint(_Size), asuint(_Size)));
    r0.x = asuint(arithmetic).x;
    // DXBC 15: min r0.x, r0.x, l(0x3efef9db)
    arithmetic = min(asfloat(r0.xxxx), asfloat(uint4(0x3efef9dbu, 0x3efef9dbu, 0x3efef9dbu, 0x3efef9dbu)));
    r0.x = asuint(arithmetic).x;
    // DXBC 16: mad r0.y, -cb1[3].w, l(0x3dcccccd), r0.z
    arithmetic = mad(asfloat((uint4(asuint(_AA), asuint(_AA), asuint(_AA), asuint(_AA)) ^ 0x80000000u)), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r0.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 17: add r0.xz, -r0.yyyy, r0.xxzx
    arithmetic = asfloat((r0.yyyy ^ 0x80000000u)) + asfloat(r0.xxzx);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 18: div r0.y, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.z
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.zzzz);
    r0.y = asuint(arithmetic).y;
    // DXBC 19: mul_sat r0.x, r0.y, r0.x
    arithmetic = saturate(asfloat(r0.yyyy) * asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 20: mad r0.y, r0.x, l(0xc0000000), l(0x40400000)
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 21: mul r0.x, r0.x, r0.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 22: mul r0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 23: mad r1.xyzw, v1.xyxy, cb1[3].yyyy, l(0x3f000000, 0x3f000000, 0x3f000000, 0x3f000000)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(asuint(_Divide), asuint(_Divide), asuint(_Divide), asuint(_Divide))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: round_ni r0.yz, r1.xxyx
    arithmetic = floor(asfloat(r1.xxyx));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 25: frc r1.xy, r1.zwzz
    arithmetic = frac(asfloat(r1.zwzz));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 26: add r1.xy, r1.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 27: dp2 r1.x, r1.xyxx, r1.xyxx
    arithmetic = (dot((asfloat(r1.xyxx)).xy, (asfloat(r1.xyxx)).xy)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 28: sqrt r1.x, r1.x
    arithmetic = sqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 29: div r0.yz, r0.yyzy, cb1[3].yyyy
    arithmetic = asfloat(r0.yyzy) / asfloat(uint4(asuint(_Divide), asuint(_Divide), asuint(_Divide), asuint(_Divide)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 30: mul r0.yz, r0.yyzy, cb1[1].xxyx
    arithmetic = asfloat(r0.yyzy) * asfloat(uint4(asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.x), asuint(_MaskTex_ST.y), asuint(_MaskTex_ST.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 31: div r0.yz, r0.yyzy, cb1[3].zzzz
    arithmetic = asfloat(r0.yyzy) / asfloat(uint4(asuint(_Scale), asuint(_Scale), asuint(_Scale), asuint(_Scale)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 32: add r0.yz, -r0.wwww, r0.yyzy
    arithmetic = asfloat((r0.wwww ^ 0x80000000u)) + asfloat(r0.yyzy);
    r0.yz = asuint(arithmetic).yz;
    // DXBC 33: add r0.yz, r0.yyzy, cb1[1].zzwz
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.z), asuint(_MaskTex_ST.w), asuint(_MaskTex_ST.z)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 34: sample_b r2.xyzw, r0.yzyy, t1.xyzw, s1, cb0[5].x
    arithmetic = _MaskTex.SampleBias(sampler_MaskTex, (asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: add r0.y, r2.x, cb1[3].x
    arithmetic = asfloat(r2.xxxx) + asfloat(uint4(asuint(_Size), asuint(_Size), asuint(_Size), asuint(_Size)));
    r0.y = asuint(arithmetic).y;
    // DXBC 36: min r0.y, r0.y, l(0x3efef9db)
    arithmetic = min(asfloat(r0.yyyy), asfloat(uint4(0x3efef9dbu, 0x3efef9dbu, 0x3efef9dbu, 0x3efef9dbu)));
    r0.y = asuint(arithmetic).y;
    // DXBC 37: mad r0.z, -cb1[3].w, l(0x3dcccccd), r1.x
    arithmetic = mad(asfloat((uint4(asuint(_AA), asuint(_AA), asuint(_AA), asuint(_AA)) ^ 0x80000000u)), asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu)), asfloat(r1.xxxx));
    r0.z = asuint(arithmetic).z;
    // DXBC 38: add r0.w, -r0.z, r1.x
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 39: add r0.y, -r0.z, r0.y
    arithmetic = asfloat((r0.zzzz ^ 0x80000000u)) + asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 40: div r0.z, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.w
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.wwww);
    r0.z = asuint(arithmetic).z;
    // DXBC 41: mul_sat r0.y, r0.z, r0.y
    arithmetic = saturate(asfloat(r0.zzzz) * asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 42: mad r0.z, r0.y, l(0xc0000000), l(0x40400000)
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x40400000u, 0x40400000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 43: mul r0.y, r0.y, r0.y
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.yyyy);
    r0.y = asuint(arithmetic).y;
    // DXBC 44: mul r0.y, r0.y, r0.z
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.zzzz);
    r0.y = asuint(arithmetic).y;
    // DXBC 45: max r0.x, r0.y, r0.x
    arithmetic = max(asfloat(r0.yyyy), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 46: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 47: mul r1.xyzw, r1.xyzw, cb1[2].xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(_Color.x), asuint(_Color.y), asuint(_Color.z), asuint(_Color.w)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 48: mul r1.xyzw, r1.xyzw, v2.xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(v2.xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 49: mul o0.w, r0.x, r1.w
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.wwww);
    o0.w = asuint(arithmetic).w;
    // DXBC 50: mul o0.xyz, r1.xyzx, cb1[4].xyzx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(_LightProbeColor.x), asuint(_LightProbeColor.y), asuint(_LightProbeColor.z), asuint(_LightProbeColor.x)));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 51: ret
    return asfloat(o0);
}
#endif
