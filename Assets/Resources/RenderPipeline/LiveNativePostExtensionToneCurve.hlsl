// Native Gallop/ImageEffects/ToneCurve; pathID 325591941340397260
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_DepthMask;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_ST;
float4 N_MaskMaxLevel;
float4 N_MaskMinLevel;
float4 N_MaxLevel;
float4 N_MinLevel;
float4 N_ZBufferParams;
Texture2D<float4> N_CameraDepthTexture;
SamplerState samplerN_CameraDepthTexture;
float4 N_CameraDepthTexture_LiveST, N_CameraDepthTexture_LiveTexel;
float4 LiveExtensionSampleN_CameraDepthTexture(float2 uv, float bias, int sampleMode)
{
    if (N_CameraDepthTexture_LiveTexel.z > 0.0) uv = clamp(uv, N_CameraDepthTexture_LiveTexel.xy * 0.5, 1.0 - N_CameraDepthTexture_LiveTexel.xy * 0.5);
    if (N_CameraDepthTexture_LiveST.x != 0.0 || N_CameraDepthTexture_LiveST.y != 0.0) uv = uv * N_CameraDepthTexture_LiveST.xy + N_CameraDepthTexture_LiveST.zw;
    if (sampleMode == 2) return N_CameraDepthTexture.SampleLevel(samplerN_CameraDepthTexture, uv, bias);
    if (sampleMode == 1) return N_CameraDepthTexture.SampleBias(samplerN_CameraDepthTexture, uv, bias);
    return N_CameraDepthTexture.Sample(samplerN_CameraDepthTexture, uv);
}
Texture2D<float4> N_CurveTex;
SamplerState samplerN_CurveTex;
float4 N_CurveTex_LiveST, N_CurveTex_LiveTexel;
float4 LiveExtensionSampleN_CurveTex(float2 uv, float bias, int sampleMode)
{
    if (N_CurveTex_LiveTexel.z > 0.0) uv = clamp(uv, N_CurveTex_LiveTexel.xy * 0.5, 1.0 - N_CurveTex_LiveTexel.xy * 0.5);
    if (N_CurveTex_LiveST.x != 0.0 || N_CurveTex_LiveST.y != 0.0) uv = uv * N_CurveTex_LiveST.xy + N_CurveTex_LiveST.zw;
    if (sampleMode == 2) return N_CurveTex.SampleLevel(samplerN_CurveTex, uv, bias);
    if (sampleMode == 1) return N_CurveTex.SampleBias(samplerN_CurveTex, uv, bias);
    return N_CurveTex.Sample(samplerN_CurveTex, uv);
}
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

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 0
// Native blob 1 SHA256 aee77745f98e7580384023e3e4f05f97dd911b05df4a49b16e86e01abad1f754
struct LiveNativePostExtensionAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(uint vertexID : SV_VertexID)
{
    LiveNativePostExtensionAttributes input = (LiveNativePostExtensionAttributes)0;
    input.position0 = (GetFullScreenTriangleVertexPosition(vertexID)).xyz;
    input.texcoord0 = (float4(GetFullScreenTriangleTexCoord(vertexID), 0.0, 0.0)).xy;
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
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.y), asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.x))), asfloat(uint4(asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.w), asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 0cb44336d39cfdfa312ad6194df4daa8d6280d0572a62b03f65079f74d992502
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    // DXBC 0: add r0.xy, v1.xyxx, cb0[138].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.x, cb0[23].x, r0.x, cb0[23].y
    arithmetic = mad(asfloat(uint4(asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x))), asfloat(r0.xxxx), asfloat(uint4(asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y))));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: div r0.x, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.x
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: ge r0.x, cb0[144].x, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(N_DepthMask.x), asuint(N_DepthMask.x), asuint(N_DepthMask.x), asuint(N_DepthMask.x))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 6: and r0.xw, r0.xxxx, l(0x3f800000, 0x00000000, 0x00000000, 0x3f000000)
    r0.xw = ((r0.xxxx & uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f000000u))).xw;
    // DXBC 7: add r1.xyz, -cb0[140].xyzx, cb0[142].xyzx
    arithmetic = asfloat((uint4(asuint(N_MaxLevel.x), asuint(N_MaxLevel.y), asuint(N_MaxLevel.z), asuint(N_MaxLevel.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(N_MaskMaxLevel.x), asuint(N_MaskMaxLevel.y), asuint(N_MaskMaxLevel.z), asuint(N_MaskMaxLevel.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 8: mad r1.xyz, r0.xxxx, r1.xyzx, cb0[140].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r1.xyzx), asfloat(uint4(asuint(N_MaxLevel.x), asuint(N_MaxLevel.y), asuint(N_MaxLevel.z), asuint(N_MaxLevel.x))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 9: add r2.xyz, -cb0[141].xyzx, cb0[143].xyzx
    arithmetic = asfloat((uint4(asuint(N_MinLevel.x), asuint(N_MinLevel.y), asuint(N_MinLevel.z), asuint(N_MinLevel.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(N_MaskMinLevel.x), asuint(N_MaskMinLevel.y), asuint(N_MaskMinLevel.z), asuint(N_MaskMinLevel.x)));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 10: mad r2.xyz, r0.xxxx, r2.xyzx, cb0[141].xyzx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r2.xyzx), asfloat(uint4(asuint(N_MinLevel.x), asuint(N_MinLevel.y), asuint(N_MinLevel.z), asuint(N_MinLevel.x))));
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 11: sample_b r3.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: ge r2.xyz, r2.xyzx, r3.xyzx
    r2.xyz = ((uint4(asfloat(r2.xyzx) >= asfloat(r3.xyzx)) * 0xffffffffu)).xyz;
    // DXBC 13: movc r2.xyz, r2.xyzx, l(0x00000000,0x00000000,0x00000000,0x00000000), l(0x3f800000,0x3f800000,0x3f800000,0x00000000)
    r2.xyz = (LiveNativePostExtensionSelect(r2.xyzx, uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 14: mul r2.xyz, r2.xyzx, r3.xyzx
    arithmetic = asfloat(r2.xyzx) * asfloat(r3.xyzx);
    r2.xyz = asuint(arithmetic).xyz;
    // DXBC 15: ge r1.xyz, r2.xyzx, r1.xyzx
    r1.xyz = ((uint4(asfloat(r2.xyzx) >= asfloat(r1.xyzx)) * 0xffffffffu)).xyz;
    // DXBC 16: and r1.xyz, r1.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    r1.xyz = ((r1.xyzx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u))).xyz;
    // DXBC 17: add r3.xyz, -r3.xyzx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x00000000)
    arithmetic = asfloat((r3.xyzx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x00000000u));
    r3.xyz = asuint(arithmetic).xyz;
    // DXBC 18: mov o0.w, r3.w
    o0.w = (r3.wwww).w;
    // DXBC 19: mad r0.xyz, r3.xyzx, r1.xyzx, r2.xyzx
    arithmetic = mad(asfloat(r3.xyzx), asfloat(r1.xyzx), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 20: sample_b r1.xyzw, r0.ywyy, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_CurveTex((asfloat(r0.ywyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mul r1.xyz, r1.xyzx, l(0x00000000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r1.xyzx) * asfloat(uint4(0x00000000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 22: sample_b r2.xyzw, r0.xwxx, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_CurveTex((asfloat(r0.xwxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: sample_b r0.xyzw, r0.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_CurveTex((asfloat(r0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r1.xyz, r2.xyzx, l(0x3f800000, 0x00000000, 0x00000000, 0x00000000), r1.xyzx
    arithmetic = mad(asfloat(r2.xyzx), asfloat(uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u)), asfloat(r1.xyzx));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 25: mad o0.xyz, r0.xyzx, l(0x00000000, 0x00000000, 0x3f800000, 0x00000000), r1.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x00000000u)), asfloat(r1.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 26: ret
    return asfloat(o0);
}
#endif
