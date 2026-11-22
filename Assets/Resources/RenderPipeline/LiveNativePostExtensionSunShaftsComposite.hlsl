// Native Gallop/ImageEffects/SunShaftsComposite; pathID -2444503341284064332
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_BlackLevel;
float4 N_BlurRadius4;
float4 N_CenterBrightness;
float4 N_CenterMultiplex;
float4 N_ColorLerpRate;
float4 N_EffectColorPower;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_KomorebiRate;
float4 N_MainTex_TexelSize;
float4 N_Power;
float4 N_ScreenColorPower;
float4 N_SunColor;
float4 N_SunPosition;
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
Texture2D<float4> N_ColorBuffer;
SamplerState samplerN_ColorBuffer;
float4 N_ColorBuffer_LiveST, N_ColorBuffer_LiveTexel;
float4 LiveExtensionSampleN_ColorBuffer(float2 uv, float bias, int sampleMode)
{
    if (N_ColorBuffer_LiveTexel.z > 0.0) uv = clamp(uv, N_ColorBuffer_LiveTexel.xy * 0.5, 1.0 - N_ColorBuffer_LiveTexel.xy * 0.5);
    if (N_ColorBuffer_LiveST.x != 0.0 || N_ColorBuffer_LiveST.y != 0.0) uv = uv * N_ColorBuffer_LiveST.xy + N_ColorBuffer_LiveST.zw;
    if (sampleMode == 2) return N_ColorBuffer.SampleLevel(samplerN_ColorBuffer, uv, bias);
    if (sampleMode == 1) return N_ColorBuffer.SampleBias(samplerN_ColorBuffer, uv, bias);
    return N_ColorBuffer.Sample(samplerN_ColorBuffer, uv);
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
// Native blob 1 SHA256 5879d133df8e7c46ff90d82ce1e6a01529b07fe60e9c4c44f6dce87a41d28504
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
    // DXBC 8: lt r0.x, cb2[0].y, l(0x00000000)
    r0.x = ((uint4(asfloat(uint4(asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y))) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 9: add r0.y, -v1.y, l(0x3f800000)
    arithmetic = asfloat((v1.yyyy ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: movc o1.w, r0.x, r0.y, v1.y
    o1.w = (LiveNativePostExtensionSelect(r0.xxxx, r0.yyyy, v1.yyyy)).w;
    // DXBC 11: mov o1.xyz, v1.xyxx
    o1.xyz = (v1.xyxx).xyz;
    // DXBC 12: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 c2242cc60d508485b458b5cb140cbcc837068fd4073435bc2a5785fece2b671d
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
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
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: add r0.xy, -v1.zwzz, cb0[142].xyxx
    arithmetic = asfloat((v1.zwzz ^ 0x80000000u)) + asfloat(uint4(asuint(N_SunPosition.x), asuint(N_SunPosition.y), asuint(N_SunPosition.x), asuint(N_SunPosition.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mul r0.xy, r0.xyxx, cb0[141].xyxx
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(N_BlurRadius4.x), asuint(N_BlurRadius4.y), asuint(N_BlurRadius4.x), asuint(N_BlurRadius4.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: dp2 r0.x, r0.xyxx, r0.xyxx
    arithmetic = (dot((asfloat(r0.xyxx)).xy, (asfloat(r0.xyxx)).xy)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 3: sqrt r0.x, r0.x
    arithmetic = sqrt(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: add r0.x, r0.x, l(0x3727c5ac)
    arithmetic = asfloat(r0.xxxx) + asfloat(uint4(0x3727c5acu, 0x3727c5acu, 0x3727c5acu, 0x3727c5acu));
    r0.x = asuint(arithmetic).x;
    // DXBC 5: div r0.x, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.x
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 6: mul r0.y, r0.x, l(0x3dcccccd)
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu, 0x3dcccccdu));
    r0.y = asuint(arithmetic).y;
    // DXBC 7: mul_sat r0.x, r0.x, cb0[139].y
    arithmetic = saturate(asfloat(r0.xxxx) * asfloat(uint4(asuint(N_CenterMultiplex.x), asuint(N_CenterMultiplex.x), asuint(N_CenterMultiplex.x), asuint(N_CenterMultiplex.x))));
    r0.x = asuint(arithmetic).x;
    // DXBC 8: mul r0.x, r0.x, cb0[139].x
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_CenterBrightness.x), asuint(N_CenterBrightness.x), asuint(N_CenterBrightness.x), asuint(N_CenterBrightness.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 9: min r0.y, r0.y, l(0x3f800000)
    arithmetic = min(asfloat(r0.yyyy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.y = asuint(arithmetic).y;
    // DXBC 10: add r0.zw, v1.zzzw, cb0[138].xxxy
    arithmetic = asfloat(v1.zzzw) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 11: frc r0.zw, r0.zzzw
    arithmetic = frac(asfloat(r0.zzzw));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 12: sample_b r1.xyzw, r0.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r0.z, cb0[23].x, r1.x, cb0[23].y
    arithmetic = mad(asfloat(uint4(asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x))), asfloat(r1.xxxx), asfloat(uint4(asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y))));
    r0.z = asuint(arithmetic).z;
    // DXBC 14: div r0.z, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.z
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.zzzz);
    r0.z = asuint(arithmetic).z;
    // DXBC 15: mul r0.xy, r0.zzzz, r0.xyxx
    arithmetic = asfloat(r0.zzzz) * asfloat(r0.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 16: mad r0.y, r0.y, l(0x3f000000), r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat(r0.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 17: max r0.x, r0.x, r0.y
    arithmetic = max(asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 18: mul r0.y, r0.x, cb0[143].y
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x)));
    r0.y = asuint(arithmetic).y;
    // DXBC 19: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: add_sat r0.z, -r1.w, l(0x3f800000)
    arithmetic = saturate(asfloat((r1.wwww ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.z = asuint(arithmetic).z;
    // DXBC 21: mad r0.x, -r0.x, cb0[143].y, r0.z
    arithmetic = mad(asfloat((r0.xxxx ^ 0x80000000u)), asfloat(uint4(asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x))), asfloat(r0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 22: mad r0.x, cb0[143].x, r0.x, r0.y
    arithmetic = mad(asfloat(uint4(asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x))), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.x = asuint(arithmetic).x;
    // DXBC 23: mov r1.w, l(0x3f800000)
    r1.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 24: add r1.xyzw, r1.xyzw, -cb0[140].xyzw
    arithmetic = asfloat(r1.xyzw) + asfloat((uint4(asuint(N_SunColor.x), asuint(N_SunColor.y), asuint(N_SunColor.z), asuint(N_SunColor.w)) ^ 0x80000000u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r1.xyzw, cb0[143].zzzz, r1.xyzw, cb0[140].xyzw
    arithmetic = mad(asfloat(uint4(asuint(N_ColorLerpRate.x), asuint(N_ColorLerpRate.x), asuint(N_ColorLerpRate.x), asuint(N_ColorLerpRate.x))), asfloat(r1.xyzw), asfloat(uint4(asuint(N_SunColor.x), asuint(N_SunColor.y), asuint(N_SunColor.z), asuint(N_SunColor.w))));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mul o0.xyzw, r0.xxxx, r1.xyzw
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xyzw);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 2
// Native blob 5 SHA256 ffafb36d52c8e3864d0faa2bd29e302b156a3c4fb5f5ff9a09f21ec3f4e26362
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
    // DXBC 8: add r0.xy, -v1.xyxx, cb0[142].xyxx
    arithmetic = asfloat((v1.xyxx ^ 0x80000000u)) + asfloat(uint4(asuint(N_SunPosition.x), asuint(N_SunPosition.y), asuint(N_SunPosition.x), asuint(N_SunPosition.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: mul o1.zw, r0.xxxy, cb0[141].xxxy
    arithmetic = asfloat(r0.xxxy) * asfloat(uint4(asuint(N_BlurRadius4.x), asuint(N_BlurRadius4.x), asuint(N_BlurRadius4.x), asuint(N_BlurRadius4.y)));
    o1.zw = asuint(arithmetic).zw;
    // DXBC 10: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 11: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 3
// Native blob 6 SHA256 7098e42f9e91fd9f62a57c5e745a10780d67f95d63ee164cd25fbdc01598b21a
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
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: mul r0.x, cb0[143].x, cb0[143].y
    arithmetic = asfloat(uint4(asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x))) * asfloat(uint4(asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: max r0.x, r0.x, l(0x3f800000)
    arithmetic = max(asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: mov r1.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    r1.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 3: mov r0.yz, v1.xxyx
    r0.yz = (v1.xxyx).yz;
    // DXBC 4: mov r0.w, l(0x00000000)
    r0.w = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).w;
    // DXBC 5: loop
    [loop] while (true) {
        // DXBC 6: ige r2.x, r0.w, l(0x00000006)
        r2.x = ((uint4(asint(r0.wwww) >= asint(uint4(0x00000006u, 0x00000006u, 0x00000006u, 0x00000006u))) * 0xffffffffu)).x;
        // DXBC 7: breakc_nz r2.x
        if ((r2.xxxx).x != 0u) break;
        // DXBC 8: sample_b r2.xyzw, r0.yzyy, t0.xyzw, s0, cb0[5].x
        arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
        r2.xyzw = asuint(arithmetic).xyzw;
        // DXBC 9: mad r1.xyzw, r2.xyzw, r0.xxxx, r1.xyzw
        arithmetic = mad(asfloat(r2.xyzw), asfloat(r0.xxxx), asfloat(r1.xyzw));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 10: add r0.yz, r0.yyzy, v1.zzwz
        arithmetic = asfloat(r0.yyzy) + asfloat(v1.zzwz);
        r0.yz = asuint(arithmetic).yz;
        // DXBC 11: iadd r0.w, r0.w, l(0x00000001)
        r0.w = ((r0.wwww + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).w;
        // DXBC 12: endloop
    }
    // DXBC 13: mul o0.xyzw, r1.xyzw, l(0x3e2aaaab, 0x3e2aaaab, 0x3e2aaaab, 0x3e2aaaab)
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(0x3e2aaaabu, 0x3e2aaaabu, 0x3e2aaaabu, 0x3e2aaaabu));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 4
// Native blob 7 SHA256 8c73a117bd80730ddaec14d862b4076ff7c55b319a51cf1c9f897a9309565913
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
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
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_ColorBuffer((asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.xyzw, r0.xyzw, -cb0[139].zzzz
    arithmetic = asfloat(r0.xyzw) + asfloat((uint4(asuint(N_BlackLevel.x), asuint(N_BlackLevel.x), asuint(N_BlackLevel.x), asuint(N_BlackLevel.x)) ^ 0x80000000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul_sat r0.xyzw, r0.xyzw, cb0[140].xyzw
    arithmetic = saturate(asfloat(r0.xyzw) * asfloat(uint4(asuint(N_SunColor.x), asuint(N_SunColor.y), asuint(N_SunColor.z), asuint(N_SunColor.w))));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, -r0.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((r0.xyzw ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: add r1.xyzw, -r1.xyzw, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat((r1.xyzw ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mul r1.xyzw, r1.xyzw, cb0[143].wwww
    arithmetic = asfloat(r1.xyzw) * asfloat(uint4(asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mul r0.xyzw, r0.xyzw, r1.xyzw
    arithmetic = asfloat(r0.xyzw) * asfloat(r1.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o0.xyzw, -r0.xyzw, cb0[144].xxxx, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = mad(asfloat((r0.xyzw ^ 0x80000000u)), asfloat(uint4(asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x))), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 5
// Native blob 8 SHA256 76cba5d5860c999dfddec9fda08555e34de2d18ab460ac5694e102b20d896653
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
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
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: sample_b r0.xyzw, v1.zwzz, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_ColorBuffer((asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r0.xyzw, r0.xyzw, -cb0[139].zzzz
    arithmetic = asfloat(r0.xyzw) + asfloat((uint4(asuint(N_BlackLevel.x), asuint(N_BlackLevel.x), asuint(N_BlackLevel.x), asuint(N_BlackLevel.x)) ^ 0x80000000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mul_sat r0.xyzw, r0.xyzw, cb0[140].xyzw
    arithmetic = saturate(asfloat(r0.xyzw) * asfloat(uint4(asuint(N_SunColor.x), asuint(N_SunColor.y), asuint(N_SunColor.z), asuint(N_SunColor.w))));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mul r0.xyzw, r0.xyzw, cb0[144].xxxx
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x), asuint(N_EffectColorPower.x)));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample_b r1.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad o0.xyzw, r1.xyzw, cb0[143].wwww, r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x), asuint(N_ScreenColorPower.x))), asfloat(r0.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 6
// Native blob 9 SHA256 6901d260131c3b5e95bcffe4797cd89f48d5c16b32ef20a79586555526ec6a05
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
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: mul r0.x, cb0[143].x, cb0[143].y
    arithmetic = asfloat(uint4(asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x), asuint(N_KomorebiRate.x))) * asfloat(uint4(asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x), asuint(N_Power.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: max r0.x, r0.x, l(0x3f800000)
    arithmetic = max(asfloat(r0.xxxx), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: mov r1.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    r1.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 3: mov r0.yz, v1.xxyx
    r0.yz = (v1.xxyx).yz;
    // DXBC 4: mov r0.w, l(0x3f800000)
    r0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 5: mov r2.x, l(0x00000000)
    r2.x = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).x;
    // DXBC 6: loop
    [loop] while (true) {
        // DXBC 7: ige r2.y, r2.x, l(0x00000006)
        r2.y = ((uint4(asint(r2.xxxx) >= asint(uint4(0x00000006u, 0x00000006u, 0x00000006u, 0x00000006u))) * 0xffffffffu)).y;
        // DXBC 8: breakc_nz r2.y
        if ((r2.yyyy).x != 0u) break;
        // DXBC 9: sample_b r3.xyzw, r0.yzyy, t0.xyzw, s0, cb0[5].x
        arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
        r3.xyzw = asuint(arithmetic).xyzw;
        // DXBC 10: mad r1.xyzw, r3.xyzw, r0.xxxx, r1.xyzw
        arithmetic = mad(asfloat(r3.xyzw), asfloat(r0.xxxx), asfloat(r1.xyzw));
        r1.xyzw = asuint(arithmetic).xyzw;
        // DXBC 11: add r0.w, r0.w, r3.w
        arithmetic = asfloat(r0.wwww) + asfloat(r3.wwww);
        r0.w = asuint(arithmetic).w;
        // DXBC 12: add r0.yz, r0.yyzy, v1.zzwz
        arithmetic = asfloat(r0.yyzy) + asfloat(v1.zzwz);
        r0.yz = asuint(arithmetic).yz;
        // DXBC 13: iadd r2.x, r2.x, l(0x00000001)
        r2.x = ((r2.xxxx + uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))).x;
        // DXBC 14: endloop
    }
    // DXBC 15: div o0.xyzw, r1.xyzw, r0.wwww
    arithmetic = asfloat(r1.xyzw) / asfloat(r0.wwww);
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: ret
    return asfloat(o0);
}
#endif
