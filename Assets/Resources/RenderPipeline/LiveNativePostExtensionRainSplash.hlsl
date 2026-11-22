// Native Gallop/ImageEffects/RainSplash; pathID -5109820451218345283
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_AppTime;
float4 N_AspectComp;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
int4 N_IsSplashInner;
int4 N_IsSplashOuter;
float4 N_MainTex_TexelSize;
float4 N_MaxDepthValue;
float4 N_MinDepthValue;
float4 N_MistBlurSize;
float4 N_MistColor;
float4 N_MistDensity;
float4 N_MistIntensity;
float4 N_MistPower;
float4 N_MistScrollSpeed;
float4 N_OffsetDirectionBase;
float4 N_OffsetDirectionExpand;
float4 N_OffsetScaleBase;
float4 N_OffsetScaleExpand;
float4 N_SplashBaseRatio;
float4 N_SplashColor;
float4 N_SplashDensity;
float4 N_SplashIntensity;
float4 N_SplashPower;
float4 N_SplashScrollSpeed;
float4 N_SplashThreshold;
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
Texture2D<float4> N_MistNoiseTex;
SamplerState samplerN_MistNoiseTex;
float4 N_MistNoiseTex_LiveST, N_MistNoiseTex_LiveTexel;
float4 LiveExtensionSampleN_MistNoiseTex(float2 uv, float bias, int sampleMode)
{
    if (N_MistNoiseTex_LiveTexel.z > 0.0) uv = clamp(uv, N_MistNoiseTex_LiveTexel.xy * 0.5, 1.0 - N_MistNoiseTex_LiveTexel.xy * 0.5);
    if (N_MistNoiseTex_LiveST.x != 0.0 || N_MistNoiseTex_LiveST.y != 0.0) uv = uv * N_MistNoiseTex_LiveST.xy + N_MistNoiseTex_LiveST.zw;
    if (sampleMode == 2) return N_MistNoiseTex.SampleLevel(samplerN_MistNoiseTex, uv, bias);
    if (sampleMode == 1) return N_MistNoiseTex.SampleBias(samplerN_MistNoiseTex, uv, bias);
    return N_MistNoiseTex.Sample(samplerN_MistNoiseTex, uv);
}
Texture2D<float4> N_SplashNoiseTex;
SamplerState samplerN_SplashNoiseTex;
float4 N_SplashNoiseTex_LiveST, N_SplashNoiseTex_LiveTexel;
float4 LiveExtensionSampleN_SplashNoiseTex(float2 uv, float bias, int sampleMode)
{
    if (N_SplashNoiseTex_LiveTexel.z > 0.0) uv = clamp(uv, N_SplashNoiseTex_LiveTexel.xy * 0.5, 1.0 - N_SplashNoiseTex_LiveTexel.xy * 0.5);
    if (N_SplashNoiseTex_LiveST.x != 0.0 || N_SplashNoiseTex_LiveST.y != 0.0) uv = uv * N_SplashNoiseTex_LiveST.xy + N_SplashNoiseTex_LiveST.zw;
    if (sampleMode == 2) return N_SplashNoiseTex.SampleLevel(samplerN_SplashNoiseTex, uv, bias);
    if (sampleMode == 1) return N_SplashNoiseTex.SampleBias(samplerN_SplashNoiseTex, uv, bias);
    return N_SplashNoiseTex.Sample(samplerN_SplashNoiseTex, uv);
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
// Native blob 3 SHA256 675bc10b9367520c78fe2f43f9d1e4ced4c02ac373965e7a7a53f9925a85457a
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: add r0.xy, v1.zwzz, cb0[138].xyxx
    arithmetic = asfloat(v1.zwzz) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x)));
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
    // DXBC 5: ge r0.y, r0.x, cb1[3].z
    r0.y = ((uint4(asfloat(r0.xxxx) >= asfloat(uint4(asuint(N_MinDepthValue.x), asuint(N_MinDepthValue.x), asuint(N_MinDepthValue.x), asuint(N_MinDepthValue.x)))) * 0xffffffffu)).y;
    // DXBC 6: ge r0.x, cb1[3].w, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(N_MaxDepthValue.x), asuint(N_MaxDepthValue.x), asuint(N_MaxDepthValue.x), asuint(N_MaxDepthValue.x))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 7: and r0.xy, r0.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r0.xy = ((r0.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 8: mul o0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yyyy);
    o0.x = asuint(arithmetic).x;
    // DXBC 9: mov o0.yzw, l(0x00000000,0x00000000,0x00000000,0x3f800000)
    o0.yzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x3f800000u)).yzw;
    // DXBC 10: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 2
// Native blob 4 SHA256 0218763a9d0ce26356ab748222be7a14111adf6c62366aeedf6401b0f1c4f730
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
    // DXBC 0: add r0.xyz, -cb1[4].xyzx, cb1[5].xyzx
    arithmetic = asfloat((uint4(asuint(N_OffsetDirectionBase.x), asuint(N_OffsetDirectionBase.y), asuint(N_OffsetScaleBase.x), asuint(N_OffsetDirectionBase.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(N_OffsetDirectionExpand.x), asuint(N_OffsetDirectionExpand.y), asuint(N_OffsetScaleExpand.x), asuint(N_OffsetDirectionExpand.x)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, r0.xyzx, l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000), cb1[4].xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u)), asfloat(uint4(asuint(N_OffsetDirectionBase.x), asuint(N_OffsetDirectionBase.y), asuint(N_OffsetScaleBase.x), asuint(N_OffsetDirectionBase.x))));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: add r0.xy, r0.xyxx, v1.zwzz
    arithmetic = asfloat(r0.xyxx) + asfloat(v1.zwzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: add r0.xy, r0.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 4: div r0.xy, r0.xyxx, r0.zzzz
    arithmetic = asfloat(r0.xyxx) / asfloat(r0.zzzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 5: add r0.xy, r0.xyxx, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(r0.xyxx) + asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 6: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add r0.yz, v1.zzwz, cb1[5].xxyx
    arithmetic = asfloat(v1.zzwz) + asfloat(uint4(asuint(N_OffsetDirectionExpand.x), asuint(N_OffsetDirectionExpand.x), asuint(N_OffsetDirectionExpand.y), asuint(N_OffsetDirectionExpand.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 8: add r0.yz, r0.yyzy, l(0x00000000, 0xbf000000, 0xbf000000, 0x00000000)
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(0x00000000u, 0xbf000000u, 0xbf000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 9: div r0.yz, r0.yyzy, cb1[5].zzzz
    arithmetic = asfloat(r0.yyzy) / asfloat(uint4(asuint(N_OffsetScaleExpand.x), asuint(N_OffsetScaleExpand.x), asuint(N_OffsetScaleExpand.x), asuint(N_OffsetScaleExpand.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 10: add r0.yz, r0.yyzy, l(0x00000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = asfloat(r0.yyzy) + asfloat(uint4(0x00000000u, 0x3f000000u, 0x3f000000u, 0x00000000u));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 11: sample_b r1.xyzw, r0.yzyy, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: add r0.y, -r0.x, r1.x
    arithmetic = asfloat((r0.xxxx ^ 0x80000000u)) + asfloat(r1.xxxx);
    r0.y = asuint(arithmetic).y;
    // DXBC 13: add r0.zw, v1.zzzw, cb1[4].xxxy
    arithmetic = asfloat(v1.zzzw) + asfloat(uint4(asuint(N_OffsetDirectionBase.x), asuint(N_OffsetDirectionBase.x), asuint(N_OffsetDirectionBase.x), asuint(N_OffsetDirectionBase.y)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 14: add r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0xbf000000, 0xbf000000)
    arithmetic = asfloat(r0.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0xbf000000u, 0xbf000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 15: div r0.zw, r0.zzzw, cb1[4].zzzz
    arithmetic = asfloat(r0.zzzw) / asfloat(uint4(asuint(N_OffsetScaleBase.x), asuint(N_OffsetScaleBase.x), asuint(N_OffsetScaleBase.x), asuint(N_OffsetScaleBase.x)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 16: add r0.zw, r0.zzzw, l(0x00000000, 0x00000000, 0x3f000000, 0x3f000000)
    arithmetic = asfloat(r0.zzzw) + asfloat(uint4(0x00000000u, 0x00000000u, 0x3f000000u, 0x3f000000u));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 17: sample_b r2.xyzw, r0.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: add r0.x, r0.x, -r2.x
    arithmetic = asfloat(r0.xxxx) + asfloat((r2.xxxx ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 19: add r0.z, r1.x, -r2.x
    arithmetic = asfloat(r1.xxxx) + asfloat((r2.xxxx ^ 0x80000000u));
    r0.z = asuint(arithmetic).z;
    // DXBC 20: max r0.xyz, r0.xyzx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(r0.xyzx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: ieq r0.w, cb1[9].x, l(0x00000001)
    r0.w = ((uint4(asint(uint4(asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x))) == asint(uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))) * 0xffffffffu)).w;
    // DXBC 22: movc o0.z, r0.w, r0.x, r0.y
    o0.z = (LiveNativePostExtensionSelect(r0.wwww, r0.xxxx, r0.yyyy)).z;
    // DXBC 23: mad r0.xy, cb1[2].zwzz, cb1[9].yyyy, v1.zwzz
    arithmetic = mad(asfloat(uint4(asuint(N_MistScrollSpeed.x), asuint(N_MistScrollSpeed.y), asuint(N_MistScrollSpeed.x), asuint(N_MistScrollSpeed.x))), asfloat(uint4(asuint(N_AppTime.x), asuint(N_AppTime.x), asuint(N_AppTime.x), asuint(N_AppTime.x))), asfloat(v1.zwzz));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 24: mul r0.xy, r0.xyxx, cb1[9].zwzz
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(N_AspectComp.x), asuint(N_AspectComp.y), asuint(N_AspectComp.x), asuint(N_AspectComp.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 25: mul r0.xy, r0.xyxx, cb1[2].yyyy
    arithmetic = asfloat(r0.xyxx) * asfloat(uint4(asuint(N_MistDensity.x), asuint(N_MistDensity.x), asuint(N_MistDensity.x), asuint(N_MistDensity.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 26: sample_b r1.xyzw, r0.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MistNoiseTex((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: log r0.x, |r1.x|
    arithmetic = log2(asfloat((r1.xxxx & 0x7fffffffu)));
    r0.x = asuint(arithmetic).x;
    // DXBC 28: mul r0.x, r0.x, cb1[3].y
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_MistPower.x), asuint(N_MistPower.x), asuint(N_MistPower.x), asuint(N_MistPower.x)));
    r0.x = asuint(arithmetic).x;
    // DXBC 29: exp r0.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 30: mul o0.x, r0.x, r0.z
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.zzzz);
    o0.x = asuint(arithmetic).x;
    // DXBC 31: mov o0.y, r0.z
    o0.y = (r0.zzzz).y;
    // DXBC 32: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 33: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 3
// Native blob 5 SHA256 8a9c8710409967f7c265da56423f5b85a8b7fa557605a1861510754d4608b9c8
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r1.x, cb1[0].x, cb1[3].x
    arithmetic = asfloat(uint4(asuint(N_MainTex_TexelSize.x), asuint(N_MainTex_TexelSize.x), asuint(N_MainTex_TexelSize.x), asuint(N_MainTex_TexelSize.x))) * asfloat(uint4(asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: mov r1.y, l(0x00000000)
    r1.y = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).y;
    // DXBC 3: add r2.xy, r1.xyxx, v1.xyxx
    arithmetic = asfloat(r1.xyxx) + asfloat(v1.xyxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 4: sample_b r2.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r2.xyzw, r2.xyzw, l(0x3e352546, 0x3e352546, 0x3e352546, 0x3e352546)
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(0x3e352546u, 0x3e352546u, 0x3e352546u, 0x3e352546u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyzw, r0.xyzw, l(0x3e6d7732, 0x3e6d7732, 0x3e6d7732, 0x3e6d7732), r2.xyzw
    arithmetic = mad(asfloat(r0.xyzw), asfloat(uint4(0x3e6d7732u, 0x3e6d7732u, 0x3e6d7732u, 0x3e6d7732u)), asfloat(r2.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mul r1.zw, r1.xxxx, l(0x00000000, 0x00000000, 0x40000000, 0x40400000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x00000000u, 0x00000000u, 0x40000000u, 0x40400000u));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 8: add r2.xyzw, r1.zywy, v1.xyxy
    arithmetic = asfloat(r1.zywy) + asfloat(v1.xyxy);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: sample_b r3.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: sample_b r2.xyzw, r2.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mad r0.xyzw, r3.xyzw, l(0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f), r0.xyzw
    arithmetic = mad(asfloat(r3.xyzw), asfloat(uint4(0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad r0.xyzw, r2.xyzw, l(0x3cb020c5, 0x3cb020c5, 0x3cb020c5, 0x3cb020c5), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r1.zw, r1.xxxy, l(0x00000000, 0x00000000, 0x40800000, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat(r1.xxxy), asfloat(uint4(0x00000000u, 0x00000000u, 0x40800000u, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 14: sample_b r2.xyzw, r1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 15: mad r0.xyzw, r2.xyzw, l(0x3b4b295f, 0x3b4b295f, 0x3b4b295f, 0x3b4b295f), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: add r1.zw, -r1.xxxy, v1.xxxy
    arithmetic = asfloat((r1.xxxy ^ 0x80000000u)) + asfloat(v1.xxxy);
    r1.zw = asuint(arithmetic).zw;
    // DXBC 17: sample_b r2.xyzw, r1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: mad r0.xyzw, r2.xyzw, l(0x3e352546, 0x3e352546, 0x3e352546, 0x3e352546), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3e352546u, 0x3e352546u, 0x3e352546u, 0x3e352546u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: mad r1.zw, -r1.xxxy, l(0x00000000, 0x00000000, 0x40000000, 0x3f800000), v1.xxxy
    arithmetic = mad(asfloat((r1.xxxy ^ 0x80000000u)), asfloat(uint4(0x00000000u, 0x00000000u, 0x40000000u, 0x3f800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 20: mad r2.xyzw, -r1.xyxy, l(0x40400000, 0x3f800000, 0x40800000, 0x3f800000), v1.xyxy
    arithmetic = mad(asfloat((r1.xyxy ^ 0x80000000u)), asfloat(uint4(0x40400000u, 0x3f800000u, 0x40800000u, 0x3f800000u)), asfloat(v1.xyxy));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: sample_b r1.xyzw, r1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r0.xyzw, r1.xyzw, l(0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f), r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: sample_b r1.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: sample_b r2.xyzw, r2.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r0.xyzw, r1.xyzw, l(0x3cb020c5, 0x3cb020c5, 0x3cb020c5, 0x3cb020c5), r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mad r0.xyzw, r2.xyzw, l(0x3b4b295f, 0x3b4b295f, 0x3b4b295f, 0x3b4b295f), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: mul o0.xyzw, r0.xyzw, l(0x3fa0d300, 0x3fa0d300, 0x3fa0d300, 0x3fa0d300)
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(0x3fa0d300u, 0x3fa0d300u, 0x3fa0d300u, 0x3fa0d300u));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 28: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 4
// Native blob 6 SHA256 58cd9739c76b4c11879e9399eaf513197b374a7c92c347eb34a3f1d347f41908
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
    // DXBC 0: sample_b r0.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mul r1.x, cb1[0].y, cb1[3].x
    arithmetic = asfloat(uint4(asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y), asuint(N_MainTex_TexelSize.y))) * asfloat(uint4(asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x), asuint(N_MistBlurSize.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: mov r1.y, l(0x00000000)
    r1.y = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).y;
    // DXBC 3: add r2.xy, r1.yxyy, v1.xyxx
    arithmetic = asfloat(r1.yxyy) + asfloat(v1.xyxx);
    r2.xy = asuint(arithmetic).xy;
    // DXBC 4: sample_b r2.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mul r2.xyzw, r2.xyzw, l(0x3e352546, 0x3e352546, 0x3e352546, 0x3e352546)
    arithmetic = asfloat(r2.xyzw) * asfloat(uint4(0x3e352546u, 0x3e352546u, 0x3e352546u, 0x3e352546u));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyzw, r0.xyzw, l(0x3e6d7732, 0x3e6d7732, 0x3e6d7732, 0x3e6d7732), r2.xyzw
    arithmetic = mad(asfloat(r0.xyzw), asfloat(uint4(0x3e6d7732u, 0x3e6d7732u, 0x3e6d7732u, 0x3e6d7732u)), asfloat(r2.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mul r1.zw, r1.xxxx, l(0x00000000, 0x00000000, 0x40000000, 0x40400000)
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(0x00000000u, 0x00000000u, 0x40000000u, 0x40400000u));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 8: add r2.xyzw, r1.yzyw, v1.xyxy
    arithmetic = asfloat(r1.yzyw) + asfloat(v1.xyxy);
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: add r3.xyzw, -r1.yxyz, v1.xyxy
    arithmetic = asfloat((r1.yxyz ^ 0x80000000u)) + asfloat(v1.xyxy);
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: sample_b r4.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r4.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: sample_b r2.xyzw, r2.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: mad r0.xyzw, r4.xyzw, l(0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f), r0.xyzw
    arithmetic = mad(asfloat(r4.xyzw), asfloat(uint4(0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 13: mad r0.xyzw, r2.xyzw, l(0x3cb020c5, 0x3cb020c5, 0x3cb020c5, 0x3cb020c5), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 14: mad r1.zw, r1.yyyx, l(0x00000000, 0x00000000, 0x3f800000, 0x40800000), v1.xxxy
    arithmetic = mad(asfloat(r1.yyyx), asfloat(uint4(0x00000000u, 0x00000000u, 0x3f800000u, 0x40800000u)), asfloat(v1.xxxy));
    r1.zw = asuint(arithmetic).zw;
    // DXBC 15: mad r2.xyzw, -r1.yxyx, l(0x3f800000, 0x40400000, 0x3f800000, 0x40800000), v1.xyxy
    arithmetic = mad(asfloat((r1.yxyx ^ 0x80000000u)), asfloat(uint4(0x3f800000u, 0x40400000u, 0x3f800000u, 0x40800000u)), asfloat(v1.xyxy));
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 16: sample_b r1.xyzw, r1.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 17: mad r0.xyzw, r1.xyzw, l(0x3b4b295f, 0x3b4b295f, 0x3b4b295f, 0x3b4b295f), r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 18: sample_b r1.xyzw, r3.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r3.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 19: sample_b r3.xyzw, r3.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r3.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r3.xyzw = asuint(arithmetic).xyzw;
    // DXBC 20: mad r0.xyzw, r1.xyzw, l(0x3e352546, 0x3e352546, 0x3e352546, 0x3e352546), r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(0x3e352546u, 0x3e352546u, 0x3e352546u, 0x3e352546u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 21: mad r0.xyzw, r3.xyzw, l(0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f, 0x3da4dd2f), r0.xyzw
    arithmetic = mad(asfloat(r3.xyzw), asfloat(uint4(0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu, 0x3da4dd2fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: sample_b r1.xyzw, r2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 23: sample_b r2.xyzw, r2.zwzz, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r2.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 24: mad r0.xyzw, r1.xyzw, l(0x3cb020c5, 0x3cb020c5, 0x3cb020c5, 0x3cb020c5), r0.xyzw
    arithmetic = mad(asfloat(r1.xyzw), asfloat(uint4(0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u, 0x3cb020c5u)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 25: mad r0.xyzw, r2.xyzw, l(0x3b4b295f, 0x3b4b295f, 0x3b4b295f, 0x3b4b295f), r0.xyzw
    arithmetic = mad(asfloat(r2.xyzw), asfloat(uint4(0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu, 0x3b4b295fu)), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 26: mul o0.xyzw, r0.xyzw, l(0x3fa0d300, 0x3fa0d300, 0x3fa0d300, 0x3fa0d300)
    arithmetic = asfloat(r0.xyzw) * asfloat(uint4(0x3fa0d300u, 0x3fa0d300u, 0x3fa0d300u, 0x3fa0d300u));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 27: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 5
// Native blob 7 SHA256 00e37d6878c5058cd8f19dbb891c5ef97c27ec7d8506292d54159cf658f61ad3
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
    // DXBC 0: ine r0.x, cb1[8].w, l(0x00000000)
    r0.x = ((uint4(asint(uint4(asuint(N_IsSplashOuter.x), asuint(N_IsSplashOuter.x), asuint(N_IsSplashOuter.x), asuint(N_IsSplashOuter.x))) != asint(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 1: ieq r0.y, cb1[9].x, l(0x00000001)
    r0.y = ((uint4(asint(uint4(asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x), asuint(N_IsSplashInner.x))) == asint(uint4(0x00000001u, 0x00000001u, 0x00000001u, 0x00000001u))) * 0xffffffffu)).y;
    // DXBC 2: or r0.x, r0.y, r0.x
    r0.x = ((r0.yyyy | r0.xxxx)).x;
    // DXBC 3: mul r0.y, cb1[8].z, cb1[8].y
    arithmetic = asfloat(uint4(asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x))) * asfloat(uint4(asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x)));
    r0.y = asuint(arithmetic).y;
    // DXBC 4: mad r0.z, -cb1[8].y, cb1[8].z, cb1[8].y
    arithmetic = mad(asfloat((uint4(asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x)) ^ 0x80000000u)), asfloat(uint4(asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x), asuint(N_SplashBaseRatio.x))), asfloat(uint4(asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x))));
    r0.z = asuint(arithmetic).z;
    // DXBC 5: sample_b r1.xyzw, v1.zwzz, t2.xyzw, s2, cb0[5].x
    arithmetic = LiveExtensionSampleN_ColorBuffer((asfloat(v1.zwzz)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.y, r1.z, r0.z, r0.y
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r0.zzzz), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 7: movc r0.x, r0.x, r0.y, cb1[8].y
    r0.x = (LiveNativePostExtensionSelect(r0.xxxx, r0.yyyy, uint4(asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x), asuint(N_SplashThreshold.x)))).x;
    // DXBC 8: mad r0.yz, cb1[7].xxyx, cb1[9].yyyy, v1.zzwz
    arithmetic = mad(asfloat(uint4(asuint(N_SplashScrollSpeed.x), asuint(N_SplashScrollSpeed.x), asuint(N_SplashScrollSpeed.y), asuint(N_SplashScrollSpeed.x))), asfloat(uint4(asuint(N_AppTime.x), asuint(N_AppTime.x), asuint(N_AppTime.x), asuint(N_AppTime.x))), asfloat(v1.zzwz));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 9: mul r0.yz, r0.yyzy, cb1[9].zzwz
    arithmetic = asfloat(r0.yyzy) * asfloat(uint4(asuint(N_AspectComp.x), asuint(N_AspectComp.x), asuint(N_AspectComp.y), asuint(N_AspectComp.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 10: mul r0.yz, r0.yyzy, cb1[8].xxxx
    arithmetic = asfloat(r0.yyzy) * asfloat(uint4(asuint(N_SplashDensity.x), asuint(N_SplashDensity.x), asuint(N_SplashDensity.x), asuint(N_SplashDensity.x)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 11: sample_b r2.xyzw, r0.yzyy, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_SplashNoiseTex((asfloat(r0.yzyy)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 12: ge r0.x, r0.x, r2.y
    r0.x = ((uint4(asfloat(r0.xxxx) >= asfloat(r2.yyyy)) * 0xffffffffu)).x;
    // DXBC 13: log r0.y, |r2.x|
    arithmetic = log2(asfloat((r2.xxxx & 0x7fffffffu)));
    r0.y = asuint(arithmetic).y;
    // DXBC 14: mul r0.y, r0.y, cb1[7].w
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(N_SplashPower.x), asuint(N_SplashPower.x), asuint(N_SplashPower.x), asuint(N_SplashPower.x)));
    r0.y = asuint(arithmetic).y;
    // DXBC 15: exp r0.y, r0.y
    arithmetic = exp2(asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 16: min r0.y, r1.y, r0.y
    arithmetic = min(asfloat(r1.yyyy), asfloat(r0.yyyy));
    r0.y = asuint(arithmetic).y;
    // DXBC 17: mul r1.xyz, r1.xxxx, cb1[1].xyzx
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(N_MistColor.x), asuint(N_MistColor.y), asuint(N_MistColor.z), asuint(N_MistColor.x)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 18: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 19: mul r0.xzw, r0.xxxx, cb1[6].xxyz
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_SplashColor.x), asuint(N_SplashColor.x), asuint(N_SplashColor.y), asuint(N_SplashColor.z)));
    r0.xzw = asuint(arithmetic).xzw;
    // DXBC 20: mul r0.xyz, r0.yyyy, r0.xzwx
    arithmetic = asfloat(r0.yyyy) * asfloat(r0.xzwx);
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 21: sample_b r2.xyzw, v1.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r2.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mad r0.xyz, r0.xyzx, cb1[7].zzzz, r2.xyzx
    arithmetic = mad(asfloat(r0.xyzx), asfloat(uint4(asuint(N_SplashIntensity.x), asuint(N_SplashIntensity.x), asuint(N_SplashIntensity.x), asuint(N_SplashIntensity.x))), asfloat(r2.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 23: mov o0.w, r2.w
    o0.w = (r2.wwww).w;
    // DXBC 24: mad o0.xyz, r1.xyzx, cb1[2].xxxx, r0.xyzx
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(asuint(N_MistIntensity.x), asuint(N_MistIntensity.x), asuint(N_MistIntensity.x), asuint(N_MistIntensity.x))), asfloat(r0.xyzx));
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 25: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 6
// Native blob 9 SHA256 9f59fdef0fd123579a9a7ca88fe7f9e2db0d496febf808b8b280a8468b2e9800
struct LiveNativePostExtensionAttributes
{
    float4 position0 : POSITION0;
    float4 texcoord3 : TEXCOORD3;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(LiveNativePostExtensionAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyzw = asuint(input.texcoord3);
    // DXBC 0: mul r0.xyz, v0.yyyy, cb1[1].xyzx
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[0][1])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 1: mad r0.xyz, cb1[0].xyzx, v0.xxxx, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[0][0]))), asfloat(v0.xxxx), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 2: mad r0.xyz, cb1[2].xyzx, v0.zzzz, r0.xyzx
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[0][2]))), asfloat(v0.zzzz), asfloat(r0.xyzx));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 3: add r0.xyz, r0.xyzx, cb1[3].xyzx
    arithmetic = asfloat(r0.xyzx) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[0][3])));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r0.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: add o0.xyzw, r0.xyzw, cb0[79].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3])));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o1.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o1.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 9: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 7
// Native blob 11 SHA256 80eb989da671f69871057826b04fefd77acaab0546879441410eabbfe9c4f4d9
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    // DXBC 0: mov o0.xyzw, l(0x3f800000,0x00000000,0x00000000,0x3f800000)
    o0.xyzw = (uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x3f800000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif
