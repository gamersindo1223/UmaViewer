// Native Gallop/ImageEffect/Fluctuation; pathID 5104641593105120850
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_DepthClip;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_ST;
float4 N_Power;
float4 N_UVScrollX;
float4 N_UVScrollY;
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
// Native blob 1 SHA256 01e698ebe9e2b003570c0f394116a68380d38ada3f3ed2c1a154b6f58320066c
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
    // DXBC 0: mad o0.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.y), asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.x))), asfloat(uint4(asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.w), asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.z))));
    o0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o1.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.texcoord0.xy = asfloat(o0).xy;
    result.positionCS.xyzw = asfloat(o1).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 9c9d1434d4df9230c50a3d086e895b30d6e55cd49981049467f61248a7a29c35
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xy = asuint(input.texcoord0.xy);
    v1.xyzw = asuint(input.positionCS.xyzw);
    // DXBC 0: add r0.xy, v0.xyxx, cb0[138].xyxx
    arithmetic = asfloat(v0.xyxx) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: ge r0.x, cb0[139].w, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 4: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 5: add r0.yz, v0.xxyx, cb0[139].xxyx
    arithmetic = asfloat(v0.xxyx) + asfloat(uint4(asuint(N_UVScrollX.x), asuint(N_UVScrollX.x), asuint(N_UVScrollY.x), asuint(N_UVScrollX.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 6: sample_b r1.xyzw, r0.yzyy, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_SecondTex((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add r0.y, r1.x, l(0xbf000000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0xbf000000u, 0xbf000000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 8: mul r0.y, r0.y, cb0[139].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x)));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mad r0.zw, r0.yyyy, r0.xxxx, v0.xxxy
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.xxxx), asfloat(v0.xxxy));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 10: add r0.zw, r0.zzzw, cb0[138].xxxy
    arithmetic = asfloat(r0.zzzw) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 11: frc r0.zw, r0.zzzw
    arithmetic = frac(asfloat(r0.zzzw));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 12: sample_b r1.xyzw, r0.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: ge r0.z, cb0[139].w, r1.x
    r0.z = ((uint4(asfloat(uint4(asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x))) >= asfloat(r1.xxxx)) * 0xffffffffu)).z;
    // DXBC 14: and r0.z, r0.z, l(0x3f800000)
    r0.z = ((r0.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 15: mul r0.x, r0.z, r0.x
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 16: mad r0.xy, r0.yyyy, r0.xxxx, v0.xyxx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r0.xxxx), asfloat(v0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 17: sample_b o0.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: ret
    return asfloat(o0);
}
#endif
