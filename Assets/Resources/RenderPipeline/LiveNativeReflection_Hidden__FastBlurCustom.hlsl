// Native source: Hidden/FastBlurCustom
// Asset path: assets/_gallop/resources/shader/2d/mobileblurcustom.shader
// Native pathID: -8485953749844585191
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveNativeReflectionSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 0
float4 _MainTex_TexelSize;
// Native byte offsets: 16
float4 _Parameter;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 9c708108b19cecd173a8c97e4131ddb81b41100cd614c7ad7ef4a828d929e78a
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 8: add o1.xy, v1.xyxx, cb2[0].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x)));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: mad o1.zw, cb2[0].xxxy, l(0x00000000, 0x00000000, 0xbf000000, 0xbf000000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y))), asfloat(uint4(0x00000000u, 0x00000000u, 0xbf000000u, 0xbf000000u)), asfloat(v1.xxxy));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: mad o2.xy, cb2[0].xyxx, l(0x3f000000, 0xbf000000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x))), asfloat(uint4(0x3f000000u, 0xbf000000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    o2.xy = asuint(arithmetic).xy;
    // DXBC 11: mad o2.zw, cb2[0].xxxy, l(0x00000000, 0x00000000, 0xbf000000, 0x3f000000), v1.xxxy
    arithmetic = mad(asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y))), asfloat(uint4(0x00000000u, 0x00000000u, 0xbf000000u, 0x3f000000u)), asfloat(v1.xxxy));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 12: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 569789c1df9c574536914e76e03c6751798d6651541c663b3ff51483291270b3
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    // DXBC 0: sample r0.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.xyxx)).xy).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample r1.xyzw, v1.zwzz, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.zwzz)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: sample r1.xyzw, v2.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v2.xyxx)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample r1.xyzw, v2.zwzz, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v2.zwzz)).xy).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mul o0.xyzw, r0.xyzw, l(0x3e800000, 0x3e800000, 0x3e800000, 0x3e800000)
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(0x3e800000u, 0x3e800000u, 0x3e800000u, 0x3e800000u));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 2
// Native vertex blob 4, parameter blob 0, DXBC SHA256 e44c9b72e61d40409c795c0a065aecbc07db1a22b0d498294b1f3aef5bc7d9ca
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 9: mov o1.zw, l(0x00000000,0x00000000,0x3f800000,0x3f800000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u)).zw;
    // DXBC 10: mov r0.xw, cb2[1].xxxx
    r0.xw = (uint4(asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x))).xw;
    // DXBC 11: mov r0.yz, l(0x00000000,0x3f800000,0x00000000,0x00000000)
    r0.yz = (uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u)).yz;
    // DXBC 12: mul r0.xy, r0.xyxx, cb2[0].xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 13: mul o2.xy, r0.zwzz, r0.xyxx
    arithmetic = asfloat(r0.zwzz) * asfloat(r0.xyxx);
    o2.xy = asuint(arithmetic).xy;
    // DXBC 14: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xyzw = asfloat(o1).xyzw;
    result.texcoord1.xy = asfloat(o2).xy;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 3
// Native fragment blob 5, parameter blob 2, DXBC SHA256 22c411ecb857a76939c6db3eb9bd59fc8d5ef8269b92950f547590a49b585538
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xyzw = asuint(input.texcoord0.xyzw);
    v2.xy = asuint(input.texcoord1.xy);
    static const uint4 LiveReflectionImmediate[7] = {
        uint4(0x3ca7ef9eu, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3daf1aa0u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3e6d9168u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3ea5e354u, 0x00000000u, 0x00000000u, 0x3f800000u),
        uint4(0x3e6d9168u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3daf1aa0u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3ca7ef9eu, 0x00000000u, 0x00000000u, 0x00000000u),
    };
    // DXBC 0: mad r0.xy, -v2.xyxx, l(0x40400000, 0x40400000, 0x00000000, 0x00000000), v1.xyxx
    arithmetic = mad(asfloat((v2.xyxx ^ 0x80000000u)), asfloat(uint4(0x40400000u, 0x40400000u, 0x00000000u, 0x00000000u)), asfloat(v1.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mov r1.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    r1.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 2: mov r0.zw, r0.xxxy
    r0.zw = (r0.xxxy).zw;
    // DXBC 3: mov r2.x, l(0x00000000)
    r2.x = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).x;
    // DXBC 4: loop
    [loop] while (true) {
        // DXBC 5: ige r2.y, r2.x, l(0x00000007)
        r2.y = ((uint4(asint(r2.xxxx) >= asint(uint4(0x00000007u, 0x00000007u, 0x00000007u, 0x00000007u))) * 0xffffffffu)).y;
        // DXBC 6: breakc_nz r2.y
        if ((r2.yyyy).x != 0u) break;
        // DXBC 7: sample r3.xyzw, r0.zwzz, t0.xyzw, s0
        arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(r0.zwzz)).xy).xyzw;
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: mad r1.xyzw, r3.xyzw, icb[r2.x + 0].xxxw, r1.xyzw
        arithmetic = mad(asfloat(r3.xyzw), asfloat(LiveReflectionImmediate[asint(r2.x) + 0].xxxw), asfloat(r1.xyzw));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: add r0.zw, r0.zzzw, v2.xxxy
        arithmetic = asfloat(r0.zzzw) + asfloat(v2.xxxy);
        r0.zw = asuint(arithmetic).zw;
        // DXBC 10: iadd r2.x, r2.x, l(0x00000001)
        r2.x = ((r2.xxxx + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).x;
        // DXBC 11: endloop
    }
    // DXBC 12: mov o0.xyzw, r1.xyzw
    o0.xyzw = (r1.xyzw).xyzw;
    // DXBC 13: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 4
// Native vertex blob 6, parameter blob 0, DXBC SHA256 a13c287cf75d635820dd4d4975b6259ba1cb1168fa37282a11e0fb66028be77b
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 9: mov o1.zw, l(0x00000000,0x00000000,0x3f800000,0x3f800000)
    o1.zw = (uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x3f800000u)).zw;
    // DXBC 10: mov r0.xw, l(0x3f800000,0x00000000,0x00000000,0x00000000)
    r0.xw = (uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u)).xw;
    // DXBC 11: mov r0.yz, cb2[1].xxxx
    r0.yz = (uint4(asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x))).yz;
    // DXBC 12: mul r0.xy, r0.xyxx, cb2[0].xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 13: mul o2.xy, r0.zwzz, r0.xyxx
    arithmetic = asfloat(r0.zwzz) * asfloat(r0.xyxx);
    o2.xy = asuint(arithmetic).xy;
    // DXBC 14: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xyzw = asfloat(o1).xyzw;
    result.texcoord1.xy = asfloat(o2).xy;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 5
// Native vertex blob 7, parameter blob 0, DXBC SHA256 9d73a0b946f5c4eed350ceeb9dfb754359a9bc5e245c9d427143bfa87aa02172
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 9: mul r0.x, cb2[0].y, cb2[1].x
    arithmetic = asfloat(uint4(asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.y), asuint(_MainTex_TexelSize.y))) * asfloat(uint4(asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mad o2.xyzw, r0.xxxx, l(0x00000000, 0xc0400000, 0x00000000, 0x40400000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0xc0400000u, 0x00000000u, 0x40400000u)), asfloat(v1.xyxy));
    o2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mad o3.xyzw, r0.xxxx, l(0x00000000, 0xc0000000, 0x00000000, 0x40000000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0xc0000000u, 0x00000000u, 0x40000000u)), asfloat(v1.xyxy));
    o3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad o4.xyzw, r0.xxxx, l(0x00000000, 0xbf800000, 0x00000000, 0x3f800000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0xbf800000u, 0x00000000u, 0x3f800000u)), asfloat(v1.xyxy));
    o4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord2.xyzw = asfloat(o3).xyzw;
    result.texcoord3.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 6
// Native fragment blob 8, parameter blob 2, DXBC SHA256 3140b15c3043868c2a84a884f2579b8b14ed98242be9734ae3e5a50af7b706fa
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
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
    v3.xyzw = asuint(input.texcoord2.xyzw);
    v4.xyzw = asuint(input.texcoord3.xyzw);
    static const uint4 LiveReflectionImmediate[7] = {
        uint4(0x3ca7ef9eu, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3daf1aa0u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3e6d9168u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3ea5e354u, 0x00000000u, 0x00000000u, 0x3f800000u),
        uint4(0x3e6d9168u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3daf1aa0u, 0x00000000u, 0x00000000u, 0x00000000u),
        uint4(0x3ca7ef9eu, 0x00000000u, 0x00000000u, 0x00000000u),
    };
    uint4 LiveReflectionInputs[3];
    LiveReflectionInputs[0] = v2;
    LiveReflectionInputs[1] = v3;
    LiveReflectionInputs[2] = v4;
    // DXBC 0: sample r0.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(v1.xyxx)).xy).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyzw, r0.xyzw, l(0x3ea5e354, 0x3ea5e354, 0x3ea5e354, 0x3f800000)
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(0x3ea5e354u, 0x3ea5e354u, 0x3ea5e354u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mov r1.xyzw, r0.xyzw
    r1.xyzw = (r0.xyzw).xyzw;
    // DXBC 3: mov r2.x, l(0x00000000)
    r2.x = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).x;
    // DXBC 4: loop
    [loop] while (true) {
        // DXBC 5: ige r2.y, r2.x, l(0x00000003)
        r2.y = ((uint4(asint(r2.xxxx) >= asint(uint4(0x00000003u, 0x00000003u, 0x00000003u, 0x00000003u))) * 0xffffffffu)).y;
        // DXBC 6: breakc_nz r2.y
        if ((r2.yyyy).x != 0u) break;
        // DXBC 7: sample r3.xyzw, v[r2.x + 2].xyxx, t0.xyzw, s0
        arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(LiveReflectionInputs[asint(r2.x)].xyxx)).xy).xyzw;
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 8: sample r4.xyzw, v[r2.x + 2].zwzz, t0.xyzw, s0
        arithmetic = _MainTex.Sample(sampler_MainTex, (asfloat(LiveReflectionInputs[asint(r2.x)].zwzz)).xy).xyzw;
        r4.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: add r3.xyzw, r3.xyzw, r4.xyzw
        arithmetic = asfloat(r3.xyzw) + asfloat(r4.xyzw);
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 10: mad r1.xyzw, r3.xyzw, icb[r2.x + 0].xxxw, r1.xyzw
        arithmetic = mad(asfloat(r3.xyzw), asfloat(LiveReflectionImmediate[asint(r2.x) + 0].xxxw), asfloat(r1.xyzw));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 11: iadd r2.x, r2.x, l(0x00000001)
        r2.x = ((r2.xxxx + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).x;
        // DXBC 12: endloop
    }
    // DXBC 13: mov o0.xyzw, r1.xyzw
    o0.xyzw = (r1.xyzw).xyzw;
    // DXBC 14: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 7
// Native vertex blob 9, parameter blob 0, DXBC SHA256 a9b05b909a32f7d8aec3c641d8795db14686c97847793a3bc1f29826156af21d
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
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
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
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
    // DXBC 9: mul r0.x, cb2[0].x, cb2[1].x
    arithmetic = asfloat(uint4(asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x), asuint(_MainTex_TexelSize.x))) * asfloat(uint4(asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x), asuint(_Parameter.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 10: mad o2.xyzw, r0.xxxx, l(0xc0400000, 0x00000000, 0x40400000, 0x00000000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0xc0400000u, 0x00000000u, 0x40400000u, 0x00000000u)), asfloat(v1.xyxy));
    o2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mad o3.xyzw, r0.xxxx, l(0xc0000000, 0x00000000, 0x40000000, 0x00000000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0xc0000000u, 0x00000000u, 0x40000000u, 0x00000000u)), asfloat(v1.xyxy));
    o3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad o4.xyzw, r0.xxxx, l(0xbf800000, 0x00000000, 0x3f800000, 0x00000000), v1.xyxy
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0xbf800000u, 0x00000000u, 0x3f800000u, 0x00000000u)), asfloat(v1.xyxy));
    o4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xyzw = asfloat(o2).xyzw;
    result.texcoord2.xyzw = asfloat(o3).xyzw;
    result.texcoord3.xyzw = asfloat(o4).xyzw;
    return result;
}
#endif
