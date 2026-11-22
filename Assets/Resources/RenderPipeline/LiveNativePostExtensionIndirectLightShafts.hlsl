// Native Gallop/ImageEffects/IndirectLightShafts; pathID -1511328320361918652
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_Alpha;
float4 N_Alpha2;
float4 N_Angle;
float4 N_GlobalMipBias;
float4 N_MainTex_ST;
float4 N_MainTex_TexelSize;
float4 N_MaskAlpha;
float4 N_Offset;
float4 N_Scale;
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
Texture2D<float4> N_MaskTex;
SamplerState samplerN_MaskTex;
float4 N_MaskTex_LiveST, N_MaskTex_LiveTexel;
float4 LiveExtensionSampleN_MaskTex(float2 uv, float bias, int sampleMode)
{
    if (N_MaskTex_LiveTexel.z > 0.0) uv = clamp(uv, N_MaskTex_LiveTexel.xy * 0.5, 1.0 - N_MaskTex_LiveTexel.xy * 0.5);
    if (N_MaskTex_LiveST.x != 0.0 || N_MaskTex_LiveST.y != 0.0) uv = uv * N_MaskTex_LiveST.xy + N_MaskTex_LiveST.zw;
    if (sampleMode == 2) return N_MaskTex.SampleLevel(samplerN_MaskTex, uv, bias);
    if (sampleMode == 1) return N_MaskTex.SampleBias(samplerN_MaskTex, uv, bias);
    return N_MaskTex.Sample(samplerN_MaskTex, uv);
}
Texture2D<float4> N_ShaftsTex1;
SamplerState samplerN_ShaftsTex1;
float4 N_ShaftsTex1_LiveST, N_ShaftsTex1_LiveTexel;
float4 LiveExtensionSampleN_ShaftsTex1(float2 uv, float bias, int sampleMode)
{
    if (N_ShaftsTex1_LiveTexel.z > 0.0) uv = clamp(uv, N_ShaftsTex1_LiveTexel.xy * 0.5, 1.0 - N_ShaftsTex1_LiveTexel.xy * 0.5);
    if (N_ShaftsTex1_LiveST.x != 0.0 || N_ShaftsTex1_LiveST.y != 0.0) uv = uv * N_ShaftsTex1_LiveST.xy + N_ShaftsTex1_LiveST.zw;
    if (sampleMode == 2) return N_ShaftsTex1.SampleLevel(samplerN_ShaftsTex1, uv, bias);
    if (sampleMode == 1) return N_ShaftsTex1.SampleBias(samplerN_ShaftsTex1, uv, bias);
    return N_ShaftsTex1.Sample(samplerN_ShaftsTex1, uv);
}
Texture2D<float4> N_ShaftsTex2;
SamplerState samplerN_ShaftsTex2;
float4 N_ShaftsTex2_LiveST, N_ShaftsTex2_LiveTexel;
float4 LiveExtensionSampleN_ShaftsTex2(float2 uv, float bias, int sampleMode)
{
    if (N_ShaftsTex2_LiveTexel.z > 0.0) uv = clamp(uv, N_ShaftsTex2_LiveTexel.xy * 0.5, 1.0 - N_ShaftsTex2_LiveTexel.xy * 0.5);
    if (N_ShaftsTex2_LiveST.x != 0.0 || N_ShaftsTex2_LiveST.y != 0.0) uv = uv * N_ShaftsTex2_LiveST.xy + N_ShaftsTex2_LiveST.zw;
    if (sampleMode == 2) return N_ShaftsTex2.SampleLevel(samplerN_ShaftsTex2, uv, bias);
    if (sampleMode == 1) return N_ShaftsTex2.SampleBias(samplerN_ShaftsTex2, uv, bias);
    return N_ShaftsTex2.Sample(samplerN_ShaftsTex2, uv);
}
Texture2D<float4> N_ShaftsTex3;
SamplerState samplerN_ShaftsTex3;
float4 N_ShaftsTex3_LiveST, N_ShaftsTex3_LiveTexel;
float4 LiveExtensionSampleN_ShaftsTex3(float2 uv, float bias, int sampleMode)
{
    if (N_ShaftsTex3_LiveTexel.z > 0.0) uv = clamp(uv, N_ShaftsTex3_LiveTexel.xy * 0.5, 1.0 - N_ShaftsTex3_LiveTexel.xy * 0.5);
    if (N_ShaftsTex3_LiveST.x != 0.0 || N_ShaftsTex3_LiveST.y != 0.0) uv = uv * N_ShaftsTex3_LiveST.xy + N_ShaftsTex3_LiveST.zw;
    if (sampleMode == 2) return N_ShaftsTex3.SampleLevel(samplerN_ShaftsTex3, uv, bias);
    if (sampleMode == 1) return N_ShaftsTex3.SampleBias(samplerN_ShaftsTex3, uv, bias);
    return N_ShaftsTex3.Sample(samplerN_ShaftsTex3, uv);
}
Texture2D<float4> N_ShaftsTex4;
SamplerState samplerN_ShaftsTex4;
float4 N_ShaftsTex4_LiveST, N_ShaftsTex4_LiveTexel;
float4 LiveExtensionSampleN_ShaftsTex4(float2 uv, float bias, int sampleMode)
{
    if (N_ShaftsTex4_LiveTexel.z > 0.0) uv = clamp(uv, N_ShaftsTex4_LiveTexel.xy * 0.5, 1.0 - N_ShaftsTex4_LiveTexel.xy * 0.5);
    if (N_ShaftsTex4_LiveST.x != 0.0 || N_ShaftsTex4_LiveST.y != 0.0) uv = uv * N_ShaftsTex4_LiveST.xy + N_ShaftsTex4_LiveST.zw;
    if (sampleMode == 2) return N_ShaftsTex4.SampleLevel(samplerN_ShaftsTex4, uv, bias);
    if (sampleMode == 1) return N_ShaftsTex4.SampleBias(samplerN_ShaftsTex4, uv, bias);
    return N_ShaftsTex4.Sample(samplerN_ShaftsTex4, uv);
}
Texture2D<float4> N_ShaftsTex5;
SamplerState samplerN_ShaftsTex5;
float4 N_ShaftsTex5_LiveST, N_ShaftsTex5_LiveTexel;
float4 LiveExtensionSampleN_ShaftsTex5(float2 uv, float bias, int sampleMode)
{
    if (N_ShaftsTex5_LiveTexel.z > 0.0) uv = clamp(uv, N_ShaftsTex5_LiveTexel.xy * 0.5, 1.0 - N_ShaftsTex5_LiveTexel.xy * 0.5);
    if (N_ShaftsTex5_LiveST.x != 0.0 || N_ShaftsTex5_LiveST.y != 0.0) uv = uv * N_ShaftsTex5_LiveST.xy + N_ShaftsTex5_LiveST.zw;
    if (sampleMode == 2) return N_ShaftsTex5.SampleLevel(samplerN_ShaftsTex5, uv, bias);
    if (sampleMode == 1) return N_ShaftsTex5.SampleBias(samplerN_ShaftsTex5, uv, bias);
    return N_ShaftsTex5.Sample(samplerN_ShaftsTex5, uv);
}

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 0
// Native blob 1 SHA256 2abcb3316d640df3ded498966b454b2a9f7b83da62b00592b7c7bd4ae6e28cf5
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
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 r4 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mov o0.xy, v1.xyxx
    o0.xy = (v1.xyxx).xy;
    // DXBC 1: mul r0.xyz, cb0[139].xyzx, l(0x40c90fda, 0x40c90fda, 0x40c90fda, 0x00000000)
    arithmetic = asfloat(uint4(asuint(N_Angle.x), asuint(N_Angle.y), asuint(N_Angle.z), asuint(N_Angle.x))) * asfloat(uint4(0x40c90fdau, 0x40c90fdau, 0x40c90fdau, 0x00000000u));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: sincos r0.x, r1.x, r0.x
    sincos(asfloat(r0.xxxx), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 3: mul r0.x, r0.x, l(0x3f3da12f)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.w, r1.x, l(0x3f3da12f)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.w = asuint(arithmetic).w;
    // DXBC 5: lt r1.x, cb2[1].y, l(0x00000000)
    r1.x = ((uint4(asfloat(uint4(asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y))) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 6: mad r2.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.y), asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.x))), asfloat(uint4(asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.w), asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 7: add r1.y, -r2.y, l(0x3f800000)
    arithmetic = asfloat((r2.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.y = asuint(arithmetic).y;
    // DXBC 8: movc r2.z, r1.x, r1.y, r2.y
    r2.z = (LiveNativePostExtensionSelect(r1.xxxx, r1.yyyy, r2.yyyy)).z;
    // DXBC 9: add r1.xy, r2.zxzz, cb0[140].yxyy
    arithmetic = asfloat(r2.zxzz) + asfloat(uint4(asuint(N_Offset.y), asuint(N_Offset.x), asuint(N_Offset.y), asuint(N_Offset.y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 10: add r1.xy, r1.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 11: div r1.xy, r1.xyxx, cb0[144].yxyy
    arithmetic = asfloat(r1.xyxx) / asfloat(uint4(asuint(N_Scale.y), asuint(N_Scale.x), asuint(N_Scale.y), asuint(N_Scale.y)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 12: mul r1.zw, r0.xxxx, r1.xxxy
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxxy);
    r1.zw = asuint(arithmetic).zw;
    // DXBC 13: mad r2.z, r1.y, r0.w, -r1.z
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.wwww), asfloat((r1.zzzz ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 14: mad r2.w, r1.x, r0.w, r1.w
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.wwww), asfloat(r1.wwww));
    r2.w = asuint(arithmetic).w;
    // DXBC 15: add o0.zw, r2.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    o0.zw = asuint(arithmetic).zw;
    // DXBC 16: sincos r0.x, r2.x, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 17: sincos r3.x, r4.x, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r3.x = asuint(sineValue).x;
    r4.x = asuint(cosineValue).x;
    // DXBC 18: mul r0.x, r0.x, l(0x3f3da12f)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 19: mul r0.y, r2.x, l(0x3f3da12f)
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.y = asuint(arithmetic).y;
    // DXBC 20: mul r0.xz, r0.xxxx, r1.xxyx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxyx);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 21: mad r2.x, r1.y, r0.y, -r0.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat((r0.xxxx ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 22: mad r2.y, r1.x, r0.y, r0.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.yyyy), asfloat(r0.zzzz));
    r2.y = asuint(arithmetic).y;
    // DXBC 23: add o1.xy, r2.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 24: mul r0.x, r3.x, l(0x3f3da12f)
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 25: mul r0.y, r4.x, l(0x3f3da12f)
    arithmetic = asfloat(r4.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.y = asuint(arithmetic).y;
    // DXBC 26: mul r0.xz, r0.xxxx, r1.xxyx
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxyx);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 27: mad r1.z, r1.y, r0.y, -r0.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat((r0.xxxx ^ 0x80000000u)));
    r1.z = asuint(arithmetic).z;
    // DXBC 28: mad r1.w, r1.x, r0.y, r0.z
    arithmetic = mad(asfloat(r1.xxxx), asfloat(r0.yyyy), asfloat(r0.zzzz));
    r1.w = asuint(arithmetic).w;
    // DXBC 29: add o1.zw, r1.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r1.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 30: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: mad o2.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 38: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.texcoord1.xy = asfloat(o0).zw;
    result.texcoord2.xy = asfloat(o1).xy;
    result.texcoord3.xy = asfloat(o1).zw;
    result.positionCS.xyzw = asfloat(o2).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 2540fffeb06a16f6ed3ad14fb67b2510e2bb0e70c373b4cf6f3e54fa5ec2a346
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v0.zw = asuint(input.texcoord1.xy);
    v1.xy = asuint(input.texcoord2.xy);
    v1.zw = asuint(input.texcoord3.xy);
    v2.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: sample_b r0.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: sample_b r1.xyzw, v0.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex1((asfloat(v0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul r1.xyz, r1.xyzx, cb0[141].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.x), asuint(N_Alpha.x), asuint(N_Alpha.x), asuint(N_Alpha.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r1.xyzw, v1.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex2((asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r1.xyz, r1.xyzx, cb0[141].yyyy
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.y), asuint(N_Alpha.y), asuint(N_Alpha.y), asuint(N_Alpha.y)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 6: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: sample_b r1.xyzw, v1.xyxx, t3.xyzw, s3, cb0[5].x
    arithmetic = LiveExtensionSampleN_MaskTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul r1.xyz, r1.xyzx, cb0[141].zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.z), asuint(N_Alpha.z), asuint(N_Alpha.z), asuint(N_Alpha.z)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add o0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 2
// Native blob 4 SHA256 65d4ce766697f09651f16a24a4fd34e78e98690d7922cddded414e6e2004393b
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
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mov o0.xy, v1.xyxx
    o0.xy = (v1.xyxx).xy;
    // DXBC 1: mul r0.xyzw, cb0[139].xzyw, l(0x40c90fda, 0x40c90fda, 0x40c90fda, 0x40c90fda)
    arithmetic = asfloat(uint4(asuint(N_Angle.x), asuint(N_Angle.z), asuint(N_Angle.y), asuint(N_Angle.w))) * asfloat(uint4(0x40c90fdau, 0x40c90fdau, 0x40c90fdau, 0x40c90fdau));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: sincos r0.x, r1.x, r0.x
    sincos(asfloat(r0.xxxx), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 3: mul r1.x, r1.x, l(0x3f3da12f)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r1.x = asuint(arithmetic).x;
    // DXBC 4: mul r0.x, r0.x, l(0x3f3da12f)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: lt r1.y, cb2[1].y, l(0x00000000)
    r1.y = ((uint4(asfloat(uint4(asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y))) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).y;
    // DXBC 6: mad r2.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.y), asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.x))), asfloat(uint4(asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.w), asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.z))));
    r2.xy = asuint(arithmetic).xy;
    // DXBC 7: add r1.z, -r2.y, l(0x3f800000)
    arithmetic = asfloat((r2.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.z = asuint(arithmetic).z;
    // DXBC 8: movc r2.z, r1.y, r1.z, r2.y
    r2.z = (LiveNativePostExtensionSelect(r1.yyyy, r1.zzzz, r2.yyyy)).z;
    // DXBC 9: add r1.yz, r2.xxzx, cb0[140].xxyx
    arithmetic = asfloat(r2.xxzx) + asfloat(uint4(asuint(N_Offset.x), asuint(N_Offset.x), asuint(N_Offset.y), asuint(N_Offset.x)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 10: add r1.yz, r1.yyzy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r1.yyzy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 11: div r1.yz, r1.yyzy, cb0[144].xxyx
    arithmetic = asfloat(r1.yyzy) / asfloat(uint4(asuint(N_Scale.x), asuint(N_Scale.x), asuint(N_Scale.y), asuint(N_Scale.x)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 12: mul r2.xy, r0.xxxx, r1.zyzz
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.zyzz);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 13: mad r2.z, r1.y, r1.x, -r2.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r1.xxxx), asfloat((r2.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 14: mad r2.w, r1.z, r1.x, r2.y
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.xxxx), asfloat(r2.yyyy));
    r2.w = asuint(arithmetic).w;
    // DXBC 15: add o0.zw, r2.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    o0.zw = asuint(arithmetic).zw;
    // DXBC 16: sincos r0.x, r1.x, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 17: mul r0.y, r1.x, l(0x3f3da12f)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.y = asuint(arithmetic).y;
    // DXBC 18: mul r0.x, r0.x, l(0x3f3da12f)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 19: mul r1.xw, r0.xxxx, r1.zzzy
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.zzzy);
    r1.xw = asuint(arithmetic).xw;
    // DXBC 20: mad r2.x, r1.y, r0.y, -r1.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat((r1.xxxx ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 21: mad r2.y, r1.z, r0.y, r1.w
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r1.wwww));
    r2.y = asuint(arithmetic).y;
    // DXBC 22: add o1.xy, r2.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 23: sincos r0.x, r1.x, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 24: sincos r2.x, r3.x, r0.w
    sincos(asfloat(r0.wwww), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 25: mul r0.x, r0.x, l(0x3f3da12f)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 26: mul r0.y, r1.x, l(0x3f3da12f)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.y = asuint(arithmetic).y;
    // DXBC 27: mul r0.xz, r0.xxxx, r1.zzyz
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.zzyz);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 28: mad r2.z, r1.y, r0.y, -r0.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat((r0.xxxx ^ 0x80000000u)));
    r2.z = asuint(arithmetic).z;
    // DXBC 29: mad r2.w, r1.z, r0.y, r0.z
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.zzzz));
    r2.w = asuint(arithmetic).w;
    // DXBC 30: add o1.zw, r2.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r2.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 31: mul r0.x, r2.x, l(0x3f3da12f)
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.x = asuint(arithmetic).x;
    // DXBC 32: mul r0.y, r3.x, l(0x3f3da12f)
    arithmetic = asfloat(r3.xxxx) * asfloat(uint4(0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu, 0x3f3da12fu));
    r0.y = asuint(arithmetic).y;
    // DXBC 33: mul r0.xz, r0.xxxx, r1.zzyz
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.zzyz);
    r0.xz = asuint(arithmetic).xz;
    // DXBC 34: mad r2.x, r1.y, r0.y, -r0.x
    arithmetic = mad(asfloat(r1.yyyy), asfloat(r0.yyyy), asfloat((r0.xxxx ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 35: mad r2.y, r1.z, r0.y, r0.z
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.yyyy), asfloat(r0.zzzz));
    r2.y = asuint(arithmetic).y;
    // DXBC 36: mad o2.zw, r1.yyyz, l(0x00000000, 0x00000000, 0x3f3da12f, 0x3f3da12f), l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = mad(asfloat(r1.yyyz), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f3da12fu, 0x3f3da12fu)), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u)));
    o2.zw = asuint(arithmetic).zw;
    // DXBC 37: add o2.xy, r2.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    o2.xy = asuint(arithmetic).xy;
    // DXBC 38: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 39: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 40: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 41: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 42: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 43: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 44: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 45: mad o3.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 46: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.texcoord1.xy = asfloat(o0).zw;
    result.texcoord2.xy = asfloat(o1).xy;
    result.texcoord3.xy = asfloat(o1).zw;
    result.texcoord4.xy = asfloat(o2).xy;
    result.texcoord5.xy = asfloat(o2).zw;
    result.positionCS.xyzw = asfloat(o3).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 3
// Native blob 5 SHA256 10119a179c1c32dc97f363fd186b67b974d5ec06c7b881d4a6f931b382c3653a
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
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
    v0.xy = asuint(input.texcoord0.xy);
    v0.zw = asuint(input.texcoord1.xy);
    v1.xy = asuint(input.texcoord2.xy);
    v1.zw = asuint(input.texcoord3.xy);
    v2.xy = asuint(input.texcoord4.xy);
    v2.zw = asuint(input.texcoord5.xy);
    v3.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t3.xyzw, s3, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex3((asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r0.xyz, r0.xyzx, cb0[142].xxxx
    arithmetic = asfloat(r0.xyzx) * asfloat(uint4(asuint(N_Alpha2.x), asuint(N_Alpha2.x), asuint(N_Alpha2.x), asuint(N_Alpha2.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: sample_b r1.xyzw, v2.xyxx, t4.xyzw, s4, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex4((asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r1.xyz, r1.xyzx, cb0[141].wwww
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.w), asuint(N_Alpha.w), asuint(N_Alpha.w), asuint(N_Alpha.w)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 4: add r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample_b r1.xyzw, v0.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex1((asfloat(v0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyz, r1.xyzx, cb0[141].xxxx
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.x), asuint(N_Alpha.x), asuint(N_Alpha.x), asuint(N_Alpha.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 7: sample_b r2.xyzw, v1.xyxx, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex2((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul r2.xyz, r2.xyzx, cb0[141].yyyy
    arithmetic = asfloat(r2.xyzx) * asfloat(uint4(asuint(N_Alpha.y), asuint(N_Alpha.y), asuint(N_Alpha.y), asuint(N_Alpha.y)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add r1.xyzw, r1.xyzw, r2.xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat(r2.xyzw);
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: sample_b r2.xyzw, v2.zwzz, t5.xyzw, s5, cb0[5].x
    arithmetic = LiveExtensionSampleN_ShaftsTex5((asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: add r2.xyzw, r2.xyzw, l(0xbf800000, 0xbf800000, 0xbf800000, 0xbf800000)
    arithmetic = asfloat(r2.xyzw) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad r3.xyzw, cb0[143].xxxx, r2.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(N_MaskAlpha.x), asuint(N_MaskAlpha.x), asuint(N_MaskAlpha.x), asuint(N_MaskAlpha.x))), asfloat(r2.xyzw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r2.xyzw, cb0[143].yyyy, r2.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat(uint4(asuint(N_MaskAlpha.y), asuint(N_MaskAlpha.y), asuint(N_MaskAlpha.y), asuint(N_MaskAlpha.y))), asfloat(r2.xyzw), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: mul r4.xyzw, r1.xyzw, r3.xyzw
    arithmetic = asfloat(r1.xyzw) * asfloat(r3.xyzw);
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: sample_b r5.xyzw, v0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r5.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: mad r1.xyzw, r1.xyzw, r3.xyzw, r5.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(r3.xyzw), asfloat(r5.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mad r1.xyzw, -r5.xyzw, r4.xyzw, r1.xyzw
    arithmetic = mad(asfloat((r5.xyzw ^ 0x80000000u)), asfloat(r4.xyzw), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mad r0.xyzw, r0.xyzw, r2.xyzw, r1.xyzw
    arithmetic = mad(asfloat(r0.xyzw), asfloat(r2.xyzw), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: sample_b r1.xyzw, v2.zwzz, t6.xyzw, s6, cb0[5].x
    arithmetic = LiveExtensionSampleN_MaskTex((asfloat(v2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mul r1.xyz, r1.xyzx, cb0[141].zzzz
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(asuint(N_Alpha.z), asuint(N_Alpha.z), asuint(N_Alpha.z), asuint(N_Alpha.z)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 21: add o0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(r1.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: ret
    return asfloat(o0);
}
#endif
