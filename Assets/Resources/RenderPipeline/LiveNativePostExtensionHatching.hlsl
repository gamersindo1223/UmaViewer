// Native Gallop/ImageEffect/Hatching; pathID 1387842324115471214
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_BlendAlpha;
int4 N_BlendMode;
float4 N_CircleMaskInnerEffect;
float4 N_CircleMaskInnerRatio;
float4 N_CircleMaskMatrix;
float4 N_CircleMaskOffset;
float4 N_CircleMaskSize;
float4 N_CircleMaskStretchRatio;
float4 N_NoiseMatrix;
float4 N_StrokeOffset;
float4 N_StrokeTiling;
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 LiveExtensionSampleN_MainTex(float2 uv, float bias, int sampleMode)
{
    if (N_MainTex_LiveTexel.z > 0.0) uv = clamp(uv, N_MainTex_LiveTexel.xy * 0.5, 1.0 - N_MainTex_LiveTexel.xy * 0.5);
    if (N_MainTex_LiveST.x != 0.0 || N_MainTex_LiveST.y != 0.0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    if (sampleMode == 2) return N_MainTex.SampleLevel(samplerN_MainTex, uv, bias);
    if (sampleMode == 1) return N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
    return N_MainTex.Sample(samplerN_MainTex, uv);
}
Texture2D<float4> N_SecondTex;
SamplerState samplerN_SecondTex;
float4 N_SecondTex_LiveST, N_SecondTex_LiveTexel;
float4 LiveExtensionSampleN_SecondTex(float2 uv, float bias, int sampleMode)
{
    if (N_SecondTex_LiveTexel.z > 0.0) uv = clamp(uv, N_SecondTex_LiveTexel.xy * 0.5, 1.0 - N_SecondTex_LiveTexel.xy * 0.5);
    if (N_SecondTex_LiveST.x != 0.0 || N_SecondTex_LiveST.y != 0.0) uv = uv * N_SecondTex_LiveST.xy + N_SecondTex_LiveST.zw;
    if (sampleMode == 2) return N_SecondTex.SampleLevel(samplerN_SecondTex, uv, bias);
    if (sampleMode == 1) return N_SecondTex.SampleBias(samplerN_SecondTex, uv, bias);
    return N_SecondTex.Sample(samplerN_SecondTex, uv);
}

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 0
// Native blob 1 SHA256 9bb741f3151e3af57e828ee93f319c663a22909c146533001ef6edd751a877c8
struct LiveNativePostExtensionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(uint vertexID : SV_VertexID)
{
    LiveNativePostExtensionAttributes input = (LiveNativePostExtensionAttributes)0;
    input.position0 = (GetFullScreenTriangleVertexPosition(vertexID)).xyzw;
    input.texcoord0 = (float4(GetFullScreenTriangleTexCoord(vertexID), 0.0, 0.0)).xy;
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad r0.xy, v1.xyxx, cb0[141].xxxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_StrokeTiling.x), asuint(N_StrokeTiling.x), asuint(N_StrokeTiling.x), asuint(N_StrokeTiling.x))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: dp2 r0.z, cb0[140].zwzz, r0.xyxx
    arithmetic = (dot((asfloat(uint4(asuint(N_NoiseMatrix.z), asuint(N_NoiseMatrix.w), asuint(N_NoiseMatrix.z), asuint(N_NoiseMatrix.z)))).xy, (asfloat(r0.xyxx)).xy)).xxxx;
    r0.z = asuint(arithmetic).z;
    // DXBC 10: dp2 o1.z, cb0[140].xyxx, r0.xyxx
    arithmetic = (dot((asfloat(uint4(asuint(N_NoiseMatrix.x), asuint(N_NoiseMatrix.y), asuint(N_NoiseMatrix.x), asuint(N_NoiseMatrix.x)))).xy, (asfloat(r0.xyxx)).xy)).xxxx;
    o1.z = asuint(arithmetic).z;
    // DXBC 11: mul o1.w, r0.z, cb0[141].y
    arithmetic = asfloat(r0.zzzz) * asfloat(uint4(asuint(N_StrokeTiling.y), asuint(N_StrokeTiling.y), asuint(N_StrokeTiling.y), asuint(N_StrokeTiling.y)));
    o1.w = asuint(arithmetic).w;
    // DXBC 12: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 13: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 b4358ef708c667d49b3ad5a06410b8ef3ac3c48cb87d147faa4e91af1367c2c7
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: sample r0.xyzw, v1.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r1.x, v1.x, cb0[142].w
    arithmetic = asfloat(v1.xxxx) * asfloat(uint4(asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y)));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: mov r1.y, v1.y
    r1.y = (v1.yyyy).y;
    // DXBC 3: add r1.xy, r1.xyxx, -cb0[142].xyxx
    arithmetic = asfloat(r1.xyxx) + asfloat((uint4(asuint(N_CircleMaskOffset.x), asuint(N_CircleMaskOffset.y), asuint(N_CircleMaskOffset.x), asuint(N_CircleMaskOffset.x)) ^ 0x80000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 4: add r0.w, cb0[142].w, l(0xbf800000)
    arithmetic = asfloat(uint4(asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y), asuint(N_CircleMaskSize.y))) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: mad r0.w, -r0.w, l(0x3f000000), r1.x
    arithmetic = mad(asfloat((r0.wwww ^ 0x80000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(r1.xxxx));
    r0.w = asuint(arithmetic).w;
    // DXBC 6: mul r1.xy, r1.yyyy, cb0[144].ywyy
    arithmetic = asfloat(r1.yyyy) * asfloat(uint4(asuint(N_CircleMaskMatrix.y), asuint(N_CircleMaskMatrix.w), asuint(N_CircleMaskMatrix.y), asuint(N_CircleMaskMatrix.y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 7: mad r1.xy, cb0[144].xzxx, r0.wwww, r1.xyxx
    arithmetic = mad(asfloat(uint4(asuint(N_CircleMaskMatrix.x), asuint(N_CircleMaskMatrix.z), asuint(N_CircleMaskMatrix.x), asuint(N_CircleMaskMatrix.x))), asfloat(r0.wwww), asfloat(r1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 8: div r1.xy, r1.xyxx, cb0[143].xyxx
    arithmetic = asfloat(r1.xyxx) / asfloat(uint4(asuint(N_CircleMaskStretchRatio.x), asuint(N_CircleMaskStretchRatio.y), asuint(N_CircleMaskStretchRatio.x), asuint(N_CircleMaskStretchRatio.x)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 9: mul r1.xy, r1.xyxx, r1.xyxx
    arithmetic = asfloat(r1.xyxx) * asfloat(r1.xyxx);
    r1.xy = asuint(arithmetic).xy;
    // DXBC 10: add r0.w, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 11: mul r1.x, cb0[142].z, cb0[142].z
    arithmetic = asfloat(uint4(asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x))) * asfloat(uint4(asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x), asuint(N_CircleMaskSize.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 12: div r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) / asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 13: add r0.w, r0.w, -cb0[143].z
    arithmetic = asfloat(r0.wwww) + asfloat((uint4(asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x)) ^ 0x80000000u));
    r0.w = asuint(arithmetic).w;
    // DXBC 14: add r1.x, -cb0[143].z, l(0x3f800000)
    arithmetic = asfloat((uint4(asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x), asuint(N_CircleMaskInnerRatio.x)) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 15: div r0.w, r0.w, r1.x
    arithmetic = asfloat(r0.wwww) / asfloat(r1.xxxx);
    r0.w = asuint(arithmetic).w;
    // DXBC 16: max r0.w, r0.w, cb0[143].w
    arithmetic = max(asfloat(r0.wwww), asfloat(uint4(asuint(N_CircleMaskInnerEffect.x), asuint(N_CircleMaskInnerEffect.x), asuint(N_CircleMaskInnerEffect.x), asuint(N_CircleMaskInnerEffect.x))));
    r0.w = asuint(arithmetic).w;
    // DXBC 17: min r0.w, r0.w, l(0x3f800000)
    arithmetic = min(asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.w = asuint(arithmetic).w;
    // DXBC 18: sample r1.xyzw, v1.zwzz, t1.xyzw, s1
    arithmetic = LiveExtensionSampleN_SecondTex((asfloat(v1.zwzz)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r1.x, r1.x, l(0x40000000), l(0xbf800000)
    arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u)));
    r1.x = asuint(arithmetic).x;
    // DXBC 20: mul r1.xy, r1.xxxx, cb0[141].zwzz
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(N_StrokeOffset.x), asuint(N_StrokeOffset.y), asuint(N_StrokeOffset.x), asuint(N_StrokeOffset.x)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 21: mad r1.xy, r1.xyxx, r0.wwww, v1.xyxx
    arithmetic = mad(asfloat(r1.xyxx), asfloat(r0.wwww), asfloat(v1.xyxx));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 22: sample r1.xyzw, r1.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.xyxx)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: add r1.x, r1.y, r1.x
    arithmetic = asfloat(r1.yyyy) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 24: add r1.x, r1.z, r1.x
    arithmetic = asfloat(r1.zzzz) + asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 25: mul r1.y, r1.x, l(0x3eaaaaab)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu));
    r1.y = asuint(arithmetic).y;
    // DXBC 26: ieq r1.z, cb0[139].x, l(0xffffffff)
    r1.z = ((uint4(asint(uint4(asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x))) == asint(uint4(0xffffffffu, 0xffffffffu, 0xffffffffu, 0xffffffffu))) * 0xffffffffu)).z;
    // DXBC 27: if_nz r1.z
    if ((r1.zzzz).x != 0u) {
        // DXBC 28: add r2.xyz, -r0.xyzx, l(0x3f666666, 0x3e99999a, 0x3f19999a, 0x00000000)
        arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f666666u, 0x3e99999au, 0x3f19999au, 0x00000000u));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 29: mad r2.xyz, r0.wwww, r2.xyzx, r0.xyzx
        arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(r0.xyzx));
        r2.xyz = asuint(arithmetic).xyz;
        // DXBC 30: mad r3.xyz, r1.xxxx, l(0x3eaaaaab, 0x3eaaaaab, 0x3eaaaaab, 0x00000000), -r2.xyzx
        arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu, 0x00000000u)), asfloat((r2.xyzx ^ 0x80000000u)));
        r3.xyz = asuint(arithmetic).xyz;
        // DXBC 31: mad o0.xyz, cb0[139].yyyy, r3.xyzx, r2.xyzx
        arithmetic = mad(asfloat(uint4(asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x))), asfloat(r3.xyzx), asfloat(r2.xyzx));
        o0.xyz = asuint(arithmetic).xyz;
        // DXBC 32: else
    } else {
        // DXBC 33: ieq r0.w, cb0[139].x, l(0x00000005)
        r0.w = ((uint4(asint(uint4(asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x))) == asint(uint4(0x00000005u, 0x00000005u, 0x00000005u, 0x00000005u))) * 0xffffffffu)).w;
        // DXBC 34: if_nz r0.w
        if ((r0.wwww).x != 0u) {
            // DXBC 35: mul r2.xyz, r0.xyzx, r1.yyyy
            arithmetic = asfloat(r0.xyzx) * asfloat(r1.yyyy);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 36: add r3.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 37: mad r0.w, -r1.x, l(0x3eaaaaab), l(0x3f800000)
            arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
            r0.w = asuint(arithmetic).w;
            // DXBC 38: mul r3.xyz, r0.wwww, r3.xyzx
            arithmetic = asfloat(r0.wwww) * asfloat(r3.xyzx);
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 39: mad r3.xyz, -r3.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
            arithmetic = mad(asfloat((r3.xyzx ^ 0x80000000u)), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
            r3.xyz = asuint(arithmetic).xyz;
            // DXBC 40: ge r0.w, l(0x3fc00000), r1.x
            r0.w = ((uint4(asfloat(uint4(0x3fc00000u, 0x3fc00000u, 0x3fc00000u, 0x3fc00000u)) >= asfloat(r1.xxxx)) * 0xffffffffu)).w;
            // DXBC 41: and r0.w, r0.w, l(0x3f800000)
            r0.w = ((r0.wwww & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).w;
            // DXBC 42: mad r2.xyz, r2.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), -r3.xyzx
            arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat((r3.xyzx ^ 0x80000000u)));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 43: mad r2.xyz, r0.wwww, r2.xyzx, r3.xyzx
            arithmetic = mad(asfloat(r0.wwww), asfloat(r2.xyzx), asfloat(r3.xyzx));
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 44: add r2.xyz, -r0.xyzx, r2.xyzx
            arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r2.xyzx);
            r2.xyz = asuint(arithmetic).xyz;
            // DXBC 45: mad o0.xyz, cb0[139].yyyy, r2.xyzx, r0.xyzx
            arithmetic = mad(asfloat(uint4(asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x))), asfloat(r2.xyzx), asfloat(r0.xyzx));
            o0.xyz = asuint(arithmetic).xyz;
            // DXBC 46: else
        } else {
            // DXBC 47: ieq r0.w, cb0[139].x, l(0x00000000)
            r0.w = ((uint4(asint(uint4(asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x))) == asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).w;
            // DXBC 48: ge r1.z, l(0x00000000), cb0[139].y
            r1.z = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) >= asfloat(uint4(asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x)))) * 0xffffffffu)).z;
            // DXBC 49: or r0.w, r0.w, r1.z
            r0.w = ((r0.wwww | r1.zzzz)).w;
            // DXBC 50: if_z r0.w
            if ((r0.wwww).x == 0u) {
                // DXBC 51: mul r2.xyz, r0.xyzx, r1.yyyy
                arithmetic = asfloat(r0.xyzx) * asfloat(r1.yyyy);
                r2.xyz = asuint(arithmetic).xyz;
                // DXBC 52: add r3.xyz, -r0.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
                arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
                r3.xyz = asuint(arithmetic).xyz;
                // DXBC 53: mad r0.w, -r1.x, l(0x3eaaaaab), l(0x3f800000)
                arithmetic = mad(asfloat((r1.xxxx ^ 0x80000000u)), asfloat(uint4(0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu, 0x3eaaaaabu)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
                r0.w = asuint(arithmetic).w;
                // DXBC 54: mad r3.xyz, -r3.xyzx, r0.wwww, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
                arithmetic = mad(asfloat((r3.xyzx ^ 0x80000000u)), asfloat(r0.wwww), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u)));
                r3.xyz = asuint(arithmetic).xyz;
                // DXBC 55: ieq r4.xyzw, cb0[139].xxxx, l(0x00000001, 0x00000002, 0x00000003, 0x00000004)
                r4.xyzw = ((uint4(asint(uint4(asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x), asuint(N_BlendMode.x))) == asint(uint4(0x00000001u, 0x00000002u, 0x00000003u, 0x00000004u))) * 0xffffffffu)).xyzw;
                // DXBC 56: mad r1.xzw, r1.xxxx, l(0x3eaaaaab, 0x00000000, 0x3eaaaaab, 0x3eaaaaab), r0.xxyz
                arithmetic = mad(asfloat(r1.xxxx), asfloat(uint4(0x3eaaaaabu, 0x00000000u, 0x3eaaaaabu, 0x3eaaaaabu)), asfloat(r0.xxyz));
                r1.xzw = asuint(arithmetic).xzw;
                // DXBC 57: movc r1.xzw, r4.wwww, r1.xxzw, r0.xxyz
                r1.xzw = (LiveNativePostExtensionSelect(r4.wwww, r1.xxzw, r0.xxyz)).xzw;
                // DXBC 58: movc r1.xzw, r4.zzzz, r3.xxyz, r1.xxzw
                r1.xzw = (LiveNativePostExtensionSelect(r4.zzzz, r3.xxyz, r1.xxzw)).xzw;
                // DXBC 59: movc r1.xzw, r4.yyyy, r2.xxyz, r1.xxzw
                r1.xzw = (LiveNativePostExtensionSelect(r4.yyyy, r2.xxyz, r1.xxzw)).xzw;
                // DXBC 60: movc r1.xyz, r4.xxxx, r1.yyyy, r1.xzwx
                r1.xyz = (LiveNativePostExtensionSelect(r4.xxxx, r1.yyyy, r1.xzwx)).xyz;
                // DXBC 61: add r1.xyz, -r0.xyzx, r1.xyzx
                arithmetic = asfloat((r0.xyzx ^ 0x80000000u)) + asfloat(r1.xyzx);
                r1.xyz = asuint(arithmetic).xyz;
                // DXBC 62: mad o0.xyz, cb0[139].yyyy, r1.xyzx, r0.xyzx
                arithmetic = mad(asfloat(uint4(asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x), asuint(N_BlendAlpha.x))), asfloat(r1.xyzx), asfloat(r0.xyzx));
                o0.xyz = asuint(arithmetic).xyz;
                // DXBC 63: else
            } else {
                // DXBC 64: mov o0.xyz, r0.xyzx
                o0.xyz = (r0.xyzx).xyz;
                // DXBC 65: endif
            }
            // DXBC 66: endif
        }
        // DXBC 67: endif
    }
    // DXBC 68: ret
    return asfloat(o0);
}
#endif
