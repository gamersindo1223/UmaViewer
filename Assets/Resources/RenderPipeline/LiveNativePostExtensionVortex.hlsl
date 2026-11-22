// Native Gallop/ImageEffect/Vortex; pathID 6025035935020525605
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_DepthClip;
float4 N_DistortionArea;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_ST;
float4 N_RotVolume;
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

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 0
// Native blob 1 SHA256 b75b1004828fb87c605730e0675357d4b62a92ace1ce834a604b6a98c96ffa8c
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
    // DXBC 9: add o1.zw, v1.xxxy, -cb0[139].xxxy
    arithmetic = asfloat(v1.xxxy) + asfloat((uint4(asuint(N_DistortionArea.x), asuint(N_DistortionArea.x), asuint(N_DistortionArea.x), asuint(N_DistortionArea.y)) ^ 0x80000000u));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xyzw = asfloat(o1).xyzw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 7f6fd27aa4e1e96ec192a35c8782ae47327623c3e7d3eeaaebb92bf293100fee
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xyzw = asuint(input.texcoord0.xyzw);
    // DXBC 0: div r0.xy, v1.zwzz, cb0[139].zwzz
    arithmetic = asfloat(v1.zwzz) / asfloat(uint4(asuint(N_DistortionArea.z), asuint(N_DistortionArea.w), asuint(N_DistortionArea.z), asuint(N_DistortionArea.z)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: dp2 r0.x, r0.xyxx, r0.xyxx
    arithmetic = (dot((asfloat(r0.xyxx)).xy, (asfloat(r0.xyxx)).xy)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 2: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: add r0.x, -r0.x, l(0x3f800000)
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: max r0.x, r0.x, l(0x00000000)
    arithmetic = max(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: mul r0.x, r0.x, r0.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 6: mul r0.x, r0.x, cb0[140].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_RotVolume.x), asuint(N_RotVolume.x), asuint(N_RotVolume.x), asuint(N_RotVolume.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 7: add r0.yz, v1.xxyx, cb0[138].xxyx
    arithmetic = asfloat(v1.xxyx) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y), asuint(N_GlobalScreenUVScrollParam.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 8: frc r0.yz, r0.yyzy
    arithmetic = frac(asfloat(r0.yyzy));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 9: sample_b r1.xyzw, r0.yzyy, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: ge r0.y, cb0[140].y, r1.x
    r0.y = ((uint4(asfloat(uint4(asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x), asuint(N_DepthClip.x))) >= asfloat(r1.xxxx)) * 0xffffffffu)).y;
    // DXBC 11: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 12: mul r0.x, r0.y, r0.x
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 13: sincos r0.x, r1.x, r0.x
    sincos(asfloat(r0.xxxx), sineValue, cosineValue);
    r0.x = asuint(sineValue).x;
    r1.x = asuint(cosineValue).x;
    // DXBC 14: mul r0.xy, r0.xxxx, v1.wzww
    arithmetic = asfloat(r0.xxxx) * asfloat(v1.wzww);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 15: mad r2.x, r1.x, v1.z, -r0.x
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v1.zzzz), asfloat((r0.xxxx ^ 0x80000000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 16: mad r2.y, r1.x, v1.w, r0.y
    arithmetic = mad(asfloat(r1.xxxx), asfloat(v1.wwww), asfloat(r0.yyyy));
    r2.y = asuint(arithmetic).y;
    // DXBC 17: add r0.xy, r2.xyxx, cb0[139].xyxx
    arithmetic = asfloat(r2.xyxx) + asfloat(uint4(asuint(N_DistortionArea.x), asuint(N_DistortionArea.y), asuint(N_DistortionArea.x), asuint(N_DistortionArea.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 18: sample_b o0.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: ret
    return asfloat(o0);
}
#endif
