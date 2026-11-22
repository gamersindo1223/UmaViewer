// Native source: Gallop/MirrorAndShadow/SimplePaint
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/simplepaint.shader
// Native pathID: -7140594502145170266
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveNativeReflectionSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 16
float _BrushScale;
// Native byte offsets: 0
float4 _PaintUV;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
Texture2D<float4> _Brush;
Texture2D<float4> _MainTex;
SamplerState sampler_Brush;
SamplerState sampler_MainTex;

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 83fb6f8064e9f8e2246c8ab371a90bcaf07ec125cf17db972717cdcaadf953e7
struct LiveNativeReflectionAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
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
    // DXBC 8: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 9: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 fd6938559ab4f859a468e89ea2790ea1f97aa79e6ea3e055280ed5e8fc03315f
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.xy, cb1[0].xyxx, -cb1[1].xxxx
    arithmetic = asfloat(uint4(asuint(_PaintUV.x), asuint(_PaintUV.y), asuint(_PaintUV.x), asuint(_PaintUV.x))) + asfloat((uint4(asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale)) ^ 0x80000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 2: lt r1.xy, r1.xyxx, v1.xyxx
    r1.xy = ((uint4(asfloat(r1.xyxx) < asfloat(v1.xyxx)) * 0xffffffffu)).xy;
    // DXBC 3: add r1.zw, cb1[0].xxxy, cb1[1].xxxx
    arithmetic = asfloat(uint4(asuint(_PaintUV.x), asuint(_PaintUV.x), asuint(_PaintUV.x), asuint(_PaintUV.y))) + asfloat(uint4(asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale)));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 4: lt r1.zw, v1.xxxy, r1.zzzw
    r1.zw = ((uint4(asfloat(v1.xxxy) < asfloat(r1.zzzw)) * 0xffffffffu)).zw;
    // DXBC 5: and r1.x, r1.z, r1.x
    r1.x = ((r1.zzzz & r1.xxxx)).x;
    // DXBC 6: and r1.x, r1.y, r1.x
    r1.x = ((r1.yyyy & r1.xxxx)).x;
    // DXBC 7: and r1.x, r1.w, r1.x
    r1.x = ((r1.wwww & r1.xxxx)).x;
    // DXBC 8: if_nz r1.x
    if ((r1.xxxx).x != 0u) {
        // DXBC 9: add r1.xy, v1.xyxx, -cb1[0].xyxx
        arithmetic = asfloat(v1.xyxx) + asfloat((uint4(asuint(_PaintUV.x), asuint(_PaintUV.y), asuint(_PaintUV.x), asuint(_PaintUV.x)) ^ 0x80000000u));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 10: div r1.xy, r1.xyxx, cb1[1].xxxx
        arithmetic = asfloat(r1.xyxx) / asfloat(uint4(asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale), asuint(_BrushScale)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 11: mad r1.xy, r1.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000), l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
        arithmetic = mad(asfloat(r1.xyxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
        r1.xy = asuint(arithmetic).xy;
        // DXBC 12: sample_b r1.xyzw, r1.xyxx, t1.xyzw, s1, cb0[5].x
        arithmetic = _Brush.SampleBias(sampler_Brush, (asfloat(r1.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 13: add r1.x, -r1.w, l(0x3f800000)
        arithmetic = asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
        r1.x = asuint(arithmetic).x;
        // DXBC 14: mad o0.xyzw, r0.xyzw, r1.xxxx, r1.wwww
        arithmetic = mad(asfloat(r0.xyzw), asfloat(r1.xxxx), asfloat(r1.wwww));
        o0.xyzw = asuint(arithmetic).xyzw;
        // DXBC 15: ret
        return asfloat(o0);
        // DXBC 16: endif
    }
    // DXBC 17: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 18: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveNativeReflectionAttributes
{
    float4 position0 : POSITION0;
};
LiveNativeReflectionVaryings LiveNativeReflectionVertex(LiveNativeReflectionAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveNativeReflectionVaryings result = (LiveNativeReflectionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM == 3
// Native fragment blob 6, parameter blob 4, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveNativeReflectionFragment(LiveNativeReflectionVaryings input) : SV_Target0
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
