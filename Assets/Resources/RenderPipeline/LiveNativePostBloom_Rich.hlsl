// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_BloomIsScreenBlend;
float4 N_DepthClip;
float4 N_DepthPower;
float4 N_DimmerColor;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_TexelSize;
float4 N_PostFilmColor0;
float4 N_PostFilmColor1;
float4 N_PostFilmColor2;
float4 N_PostFilmColor3;
float4 N_PostFilmIsAlphaMasking;
float4 N_PostFilmIsInverseVignette;
float4 N_PostFilmIsUVMovieNoScale;
float4 N_PostFilmIsWithoutDepth;
float4 N_PostFilmOffsetParam;
float4 N_PostFilmOptionParam;
float4 N_PostFilmPower;
float4 N_PostFilmRollParameter;
float4 N_PostFilmScaleParameter;
float4 N_bloomDofWeight;
float4 N_colorBlendFactor;
float4 N_movieOffset;
float4 N_movieScale;
Texture2D<float4> N_Bloom;
SamplerState samplerN_Bloom;
float4 N_Bloom_LiveST, N_Bloom_LiveTexel;
float4 NativeSample_N_Bloom(float2 uv, float bias, int explicitLod) {
    if (N_Bloom_LiveTexel.z > 0) uv = clamp(uv, N_Bloom_LiveTexel.xy * .5, 1 - N_Bloom_LiveTexel.xy * .5);
    if (N_Bloom_LiveST.x != 0 || N_Bloom_LiveST.y != 0) uv = uv * N_Bloom_LiveST.xy + N_Bloom_LiveST.zw;
    return explicitLod != 0 ? N_Bloom.SampleLevel(samplerN_Bloom, uv, bias) : N_Bloom.SampleBias(samplerN_Bloom, uv, bias);
}
Texture2D<float4> N_CameraDepthTexture;
SamplerState samplerN_CameraDepthTexture;
float4 N_CameraDepthTexture_LiveST, N_CameraDepthTexture_LiveTexel;
float4 NativeSample_N_CameraDepthTexture(float2 uv, float bias, int explicitLod) {
    if (N_CameraDepthTexture_LiveTexel.z > 0) uv = clamp(uv, N_CameraDepthTexture_LiveTexel.xy * .5, 1 - N_CameraDepthTexture_LiveTexel.xy * .5);
    if (N_CameraDepthTexture_LiveST.x != 0 || N_CameraDepthTexture_LiveST.y != 0) uv = uv * N_CameraDepthTexture_LiveST.xy + N_CameraDepthTexture_LiveST.zw;
    return explicitLod != 0 ? N_CameraDepthTexture.SampleLevel(samplerN_CameraDepthTexture, uv, bias) : N_CameraDepthTexture.SampleBias(samplerN_CameraDepthTexture, uv, bias);
}
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 NativeSample_N_MainTex(float2 uv, float bias, int explicitLod) {
    if (N_MainTex_LiveTexel.z > 0) uv = clamp(uv, N_MainTex_LiveTexel.xy * .5, 1 - N_MainTex_LiveTexel.xy * .5);
    if (N_MainTex_LiveST.x != 0 || N_MainTex_LiveST.y != 0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    return explicitLod != 0 ? N_MainTex.SampleLevel(samplerN_MainTex, uv, bias) : N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
}
Texture2D<float4> N_texMovie;
SamplerState samplerN_texMovie;
float4 N_texMovie_LiveST, N_texMovie_LiveTexel;
float4 NativeSample_N_texMovie(float2 uv, float bias, int explicitLod) {
    if (N_texMovie_LiveTexel.z > 0) uv = clamp(uv, N_texMovie_LiveTexel.xy * .5, 1 - N_texMovie_LiveTexel.xy * .5);
    if (N_texMovie_LiveST.x != 0 || N_texMovie_LiveST.y != 0) uv = uv * N_texMovie_LiveST.xy + N_texMovie_LiveST.zw;
    return explicitLod != 0 ? N_texMovie.SampleLevel(samplerN_texMovie, uv, bias) : N_texMovie.SampleBias(samplerN_texMovie, uv, bias);
}
Texture2D<float4> N_texMovieMask;
SamplerState samplerN_texMovieMask;
float4 N_texMovieMask_LiveST, N_texMovieMask_LiveTexel;
float4 NativeSample_N_texMovieMask(float2 uv, float bias, int explicitLod) {
    if (N_texMovieMask_LiveTexel.z > 0) uv = clamp(uv, N_texMovieMask_LiveTexel.xy * .5, 1 - N_texMovieMask_LiveTexel.xy * .5);
    if (N_texMovieMask_LiveST.x != 0 || N_texMovieMask_LiveST.y != 0) uv = uv * N_texMovieMask_LiveST.xy + N_texMovieMask_LiveST.zw;
    return explicitLod != 0 ? N_texMovieMask.SampleLevel(samplerN_texMovieMask, uv, bias) : N_texMovieMask.SampleBias(samplerN_texMovieMask, uv, bias);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 1, vertex, 
// SHA256 5879d133df8e7c46ff90d82ce1e6a01529b07fe60e9c4c44f6dce87a41d28504
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS0(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v0 = 0;
    uint4 v1 = 0;
    float4 clipPosition = GetFullScreenTriangleVertexPosition(vertexID);
    float2 logicalUV = GetFullScreenTriangleTexCoord(vertexID);
    v0 = asuint(clipPosition);
    v1 = asuint(float4(logicalUV, 0, 0));
    r0.xyzw = (asuint(asfloat(v0.yyyy)*asfloat(asuint(float4(0.0,1.0,0.0,0.0))))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(1.0,0.0,0.0,0.0)))*asfloat(v0.xxxx)+asfloat(r0.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(0.0,0.0,1.0,0.0)))*asfloat(v0.zzzz)+asfloat(r0.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(float4(0.0,0.0,0.0,1.0))))).xyzw;
    r1.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(0.0,1.0,0.0,0.0))))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(1.0,0.0,0.0,0.0)))*asfloat(r0.xxxx)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(0.0,0.0,1.0,0.0)))*asfloat(r0.zzzz)+asfloat(r1.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(asuint(float4(0.0,0.0,0.0,1.0)))*asfloat(r0.wwww)+asfloat(r1.xyzw))).xyzw;
    r0.x = (uint4(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))<asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(v1.yyyy)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    o1.w = (NativeSelect(r0.xxxx,r0.yyyy,v1.yyyy)).w;
    o1.xyz = (v1.xyxx).xyz;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    return output;
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 3, fragment, 
// SHA256 ebae79b4441cb7928d5a3bd9fe0670c433f669fe670b1d1da026340fd2371380
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(r3.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 57, fragment, MODE_LERP,COLOR_ONLY
// SHA256 89e0e6d9eeecf6d20932e59e5969e2cbf75edcfb676ef213b45d2a55a513142b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.z = (uint4(asfloat(r1.yyyy)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).z;
    r1.z = (NativeSelect(r1.zzzz,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r1.x = (asuint(asfloat(r1.zzzz)*asfloat(r1.yyyy)+asfloat(r1.xxxx))).x;
    r1.x = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(r1.xxxx))).x;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(r1.xxxx))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r2.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 58, fragment, MODE_LERP,BLEND_NONE
// SHA256 40c20b3d84d0bdf3e5feddc8f473634d8c887ec1180444fa197eb9327f0d9356
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS3(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.xzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).xzw;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.yyyy)+asfloat(r1.xzwx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 59, fragment, MODE_LERP,BLEND_LERP
// SHA256 71bc256adae06952d2716d3ba925c61827e995fdabd0953592e4c4bf54eabb73
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS4(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 60, fragment, MODE_LERP,BLEND_ADD
// SHA256 bdc4454294105d5d5793bd12790956c33abcb4389279e8e40ade778050045ecb
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 61, fragment, MODE_LERP,BLEND_MUL
// SHA256 5a019ba027f8e1f53175ea76ee66c95ba1ec3f2857c3b6c23aac18fa565c4aaa
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS6(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 r6 = 0;
    uint4 r7 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r4.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyzw = (asuint(asfloat(asuint(-asfloat(r6.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r6.xyzw))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r5.xyzw)))*asfloat(r7.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(r5.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r5.xyzw)+asfloat(r4.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xxxx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))+asfloat(r0.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r4.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 62, fragment, MODE_ADD,COLOR_ONLY
// SHA256 f67b2eb634d7af5445ec0f472f5a15242c58c053d776546051ee4d7c8c90a23d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS7(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.z = (uint4(asfloat(r1.yyyy)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).z;
    r1.z = (NativeSelect(r1.zzzz,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r1.x = (asuint(asfloat(r1.zzzz)*asfloat(r1.yyyy)+asfloat(r1.xxxx))).x;
    r1.x = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(r1.xxxx))).x;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(r1.xxxx))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 63, fragment, MODE_ADD,BLEND_NONE
// SHA256 76469d154c9c2e291e7acb117c947889f302928f639a83f7eb930876cb2d555d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS8(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 64, fragment, MODE_ADD,BLEND_LERP
// SHA256 e8f5df4c7361de78f2b94a5ccdf7e1f40264b7e5c910049a33357085027bc8d0
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS9(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 65, fragment, MODE_ADD,BLEND_ADD
// SHA256 3ffb5e86e2825752c0a62ff40ee0cad2080e503887ddfb4929a47420fa183e6e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS10(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 66, fragment, MODE_ADD,BLEND_MUL
// SHA256 cd905960392f18d73d2be9bf1ad1fe8ae2cb5bc997037dda5aeeb70701b65f6e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS11(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 67, fragment, MODE_MUL,COLOR_ONLY
// SHA256 e4bd14ebad7868029df4530d57e464947d4e097baef6d69912f3c79bbc0d0ee8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS12(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r0.xzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z))))).xzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xzwx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx)+asfloat(r0.xzwx))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r0.w = (asuint(max(asfloat(r0.wwww),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).w;
    r1.x = (asuint(asfloat(asuint(-asfloat(r0.wwww)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.y = (uint4(asfloat(r1.xxxx)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).y;
    r1.y = (NativeSelect(r1.yyyy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).y;
    r0.w = (asuint(asfloat(r1.yyyy)*asfloat(r1.xxxx)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.wwww)))+asfloat(r0.wwww))).w;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 68, fragment, MODE_MUL,BLEND_NONE
// SHA256 2b96dad084e7bd23a374e3be944d15046b1058f12c4dc2a8c2fb34902a4a6e70
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS13(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.wwww),asfloat(r1.xyzx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 69, fragment, MODE_MUL,BLEND_LERP
// SHA256 1ef4cd41a34745ae97701c65b7081d70837c815fc95c7b1274fe295dbb3fa898
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS14(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 70, fragment, MODE_MUL,BLEND_ADD
// SHA256 74a7073832f93843abc0daa68a56eda0e79080b275e1b3c44a1541f3887cec05
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS15(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 71, fragment, MODE_MUL,BLEND_MUL
// SHA256 a1c42f0e1d03d269c70558f58f2ebc4ea58380881a5e02c6db9ad28f78563674
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS16(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r0.wwww)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 72, fragment, MODE_VIGNETTE_LERP,COLOR_ONLY
// SHA256 6d0b48b3174d5c56a07a68bcaaa47bbf71dc54c31e97bd1cf763ae90e0987daf
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS17(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 73, fragment, MODE_VIGNETTE_LERP,BLEND_NONE
// SHA256 d4dde008d6581e55b0629d86295862e9c0f9c44d43be1f3db24c1d03321d5d63
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS18(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 r6 = 0;
    uint4 r7 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyzw = (asuint(asfloat(asuint(-asfloat(r6.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r6.xyzw))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r5.xyzw)))*asfloat(r7.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(r5.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r5.xyzw)+asfloat(r4.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 74, fragment, MODE_VIGNETTE_LERP,BLEND_LERP
// SHA256 567165cff1968ea55c2c31d127f8f3d6a215b40d95bb809fdfa2267dd44b9fa6
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS19(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 r6 = 0;
    uint4 r7 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyzw = (asuint(asfloat(asuint(-asfloat(r6.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r6.xyzw))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r5.xyzw)))*asfloat(r7.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(r5.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r5.xyzw)+asfloat(r4.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 75, fragment, MODE_VIGNETTE_LERP,BLEND_ADD
// SHA256 57a7ffcf85de0c7141475a88d3ae3c95ecdac1984e39cca1d1d072cd9bcd6535
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS20(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 r6 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy))).xyz;
    r1.yzw = (asuint(asfloat(r1.yyyy)*asfloat(r2.xxyz))).yzw;
    r3.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r5.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r6.xyzw = (asuint(asfloat(asuint(-asfloat(r5.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(r3.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r5.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(r6.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r4.xyzw)+asfloat(r3.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))*asfloat(r0.xxxx)+asfloat(r1.xxyz))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r3.xxyz)))+asfloat(r0.yyzw))).yzw;
    r3.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r3.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 76, fragment, MODE_VIGNETTE_LERP,BLEND_MUL
// SHA256 6df596fc3bb8a2a8b5f8f546eafe55419be339914e7a09086952216981938939
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS21(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 r6 = 0;
    uint4 r7 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyzw = (asuint(asfloat(asuint(-asfloat(r6.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r6.xyzw))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r5.xyzw)))*asfloat(r7.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(r5.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r5.xyzw)+asfloat(r4.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 77, fragment, MODE_VIGNETTE_ADD,COLOR_ONLY
// SHA256 5642f7a24879d0f7d8e7118576066cb3112c71d614e575dc803ac16feafc86d8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS22(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 78, fragment, MODE_VIGNETTE_ADD,BLEND_NONE
// SHA256 ab20dc869807f715013462cb897bf1aec6376db9067d147869434f1f02983a84
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS23(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz))).yzw;
    r1.x = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).x;
    r1.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.yzwy))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 79, fragment, MODE_VIGNETTE_ADD,BLEND_LERP
// SHA256 8abdc6f7f170e86bd0f0499bafbe7839be95cfdd39d9a9fda33047f5439dea14
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS24(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyyy)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 80, fragment, MODE_VIGNETTE_ADD,BLEND_ADD
// SHA256 650b47143dd2e36d97f8301773ec9a13640196eef3cae76612fc8e115f7a8002
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS25(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r0.yzw = (asuint(asfloat(r0.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).x;
    r1.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.yzwy))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 81, fragment, MODE_VIGNETTE_ADD,BLEND_MUL
// SHA256 4034ac421116e79af17cb9ce4296e9e9ce0d3a72c9a0e4468450d00cc7aaf000
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS26(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyyy)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 82, fragment, MODE_VIGNETTE_MUL,COLOR_ONLY
// SHA256 af6c86240863a9c0e21436206d10c3447cc8b71e00087a8f11f566b5ad03bd63
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS27(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 83, fragment, MODE_VIGNETTE_MUL,BLEND_NONE
// SHA256 7e879abf333d47d4be07a527d4de412e22e8e2a780fa27d76cfcb0508e05f147
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS28(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 84, fragment, MODE_VIGNETTE_MUL,BLEND_LERP
// SHA256 b646da80e0791b17c51db4769adf224b29e2900b2b9a93379cbd6ebf9cbf26d3
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS29(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 85, fragment, MODE_VIGNETTE_MUL,BLEND_ADD
// SHA256 e4166a1eb425388765cae838037d3eda524d5365883d3dabc199150b417fbef0
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS30(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy))).xyz;
    r1.yzw = (asuint(asfloat(r1.yyyy)*asfloat(r2.xxyz))).yzw;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))*asfloat(r0.xxxx)+asfloat(r1.xxyz))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 86, fragment, MODE_VIGNETTE_MUL,BLEND_MUL
// SHA256 4dd392cefed8a0c4abccaeb3c410c9ca85b306a9b410ddb22a3c695d3030b71d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS31(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 87, fragment, MODE_MONOCHROME,COLOR_ONLY
// SHA256 0b081300b2f780c8030f9a5b487fcb37cfb3b9d8ddf59d8197744372646befdd
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS32(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.w = (asuint(asfloat(r0.yyyy)+asfloat(r0.xxxx))).w;
    r0.w = (asuint(asfloat(r0.zzzz)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(uint4(0x3eaaaaabu,0x3eaaaaabu,0x3eaaaaabu,0x3eaaaaabu)))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.w,N_PostFilmColor0.w,N_PostFilmColor0.w,N_PostFilmColor0.w)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 92, fragment, MODE_SCREENBLEND,COLOR_ONLY
// SHA256 006c3690eb54acd24001a869c12c2f511f992e82259bb602c734eeb27b630b86
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS33(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 r5 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r0.xzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z))))).xzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xzwx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx)+asfloat(r0.xzwx))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r0.w = (asuint(max(asfloat(r0.wwww),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).w;
    r1.x = (asuint(asfloat(asuint(-asfloat(r0.wwww)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.y = (uint4(asfloat(r1.xxxx)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).y;
    r1.y = (NativeSelect(r1.yyyy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).y;
    r0.w = (asuint(asfloat(r1.yyyy)*asfloat(r1.xxxx)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.wwww)))+asfloat(r0.wwww))).w;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))*asfloat(r0.wwww)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (uint4(asfloat(r2.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r4.xyz = (NativeSelect(r3.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = ((r3.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r4.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r4.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(r1.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 93, fragment, MODE_SCREENBLEND,BLEND_NONE
// SHA256 47e532b5a22f1a1d8a4a199eb4b73cb58e7420f22b1cb22e72523ebafa6abf5f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS34(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.wwww),asfloat(r1.xyzx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 94, fragment, MODE_SCREENBLEND,BLEND_LERP
// SHA256 87b9b2c7c2b0d2e39fa2bc59181c5eb790e2e42c38b87ed5bf8c0d03cc493c08
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS35(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 95, fragment, MODE_SCREENBLEND,BLEND_ADD
// SHA256 7127fd58d3e5bbf437115b8b7be1f5f0f8e90dec0471d401e60506b6ed24d956
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS36(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 96, fragment, MODE_SCREENBLEND,BLEND_MUL
// SHA256 9fa7cc3342793e536519c8f8b2a8b879131492369137f8da5a8fb4133818ee4a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS37(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r0.wwww)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 97, fragment, MODE_VIGNETT_SCREENBLEND,COLOR_ONLY
// SHA256 6e1d27c84bdfdf0259e683ac2799bc4da1ed67774755f2671eeabf7824c103c7
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS38(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (uint4(asfloat(r1.xxyz)>=asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u))) * 0xffffffffu).yzw;
    r2.xyz = (NativeSelect(r0.yzwy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r0.yzw = ((r0.yyzw&uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u))).yzw;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r4.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r3.xxyz)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 98, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_NONE
// SHA256 f364686d79a256e3ef0bef1f69701ac7338d858b5db6f23ea434852fd14a8456
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS39(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(v1.zzwz))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(v1.zzwz))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.yyyy),asfloat(r1.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 99, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_LERP
// SHA256 4c5c790b036ec236442c82b5e8908de6f1c840b786f25297e8cb6baf5d8b64d8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS40(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 100, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_ADD
// SHA256 00cd5de7ce2c794c93fad079c3493d838dded9646ec947a0e1d7d2460c491b41
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS41(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 101, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_MUL
// SHA256 2d6baaaaaa0b0d0d9172552a01650e18f5d81703583139e0d567accbb8ea9797
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS42(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r1.xxxx)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 114, fragment, MODE_LERP,COLOR_ONLY
// SHA256 12ace97bba298dc1d4e46f3958ba73763947589848ca797de0b2e0f9b61f2ef2
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS43(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.z = (uint4(asfloat(r1.yyyy)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).z;
    r1.z = (NativeSelect(r1.zzzz,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r1.x = (asuint(asfloat(r1.zzzz)*asfloat(r1.yyyy)+asfloat(r1.xxxx))).x;
    r1.x = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(r1.xxxx))).x;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(r1.xxxx))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.w = (r2.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 115, fragment, MODE_LERP,BLEND_NONE
// SHA256 75662ad6a39d660ad9efaceaa6498d6febb4c909b15d4f328e37593ee87b2859
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS44(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.xzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).xzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.yyyy)+asfloat(r1.xzwx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.w = (r2.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 116, fragment, MODE_LERP,BLEND_LERP
// SHA256 8b03baa9f73a8356cc2d154d44a04b09772269f86d8af0f2d2c78a0e8a5e2b04
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS45(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.w = (r2.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 117, fragment, MODE_LERP,BLEND_ADD
// SHA256 f151b06c8d5c509d98cc822ca8c8973b1622ab416a20ee3c7b2e3ea2475381ce
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS46(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.w = (r2.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 118, fragment, MODE_LERP,BLEND_MUL
// SHA256 35f6205ea4727f8b4913d2cef4c40fe3048cfd3e99fca3954a8fee8f5ac1be12
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS47(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xxxx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)+asfloat(r4.xyzx))).xyz;
    o0.w = (r4.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 119, fragment, MODE_ADD,COLOR_ONLY
// SHA256 e66d2764fbbe8885744c7beb679eec4a4102382aada9e16cd364fa3a213edc8f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS48(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.z = (uint4(asfloat(r1.yyyy)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).z;
    r1.z = (NativeSelect(r1.zzzz,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r1.x = (asuint(asfloat(r1.zzzz)*asfloat(r1.yyyy)+asfloat(r1.xxxx))).x;
    r1.x = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(r1.xxxx))).x;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(r1.xxxx))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 120, fragment, MODE_ADD,BLEND_NONE
// SHA256 b31e9bf5a8d50ba386357c567453aee6f7f2354a5fe7266707de9a5d9c805742
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS49(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 121, fragment, MODE_ADD,BLEND_LERP
// SHA256 e1b14e9af1e2cf07fdbafaf9ff44dc95b55d86926dcd891c5bc3cefe254fde46
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS50(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 122, fragment, MODE_ADD,BLEND_ADD
// SHA256 deedef918683fe32624a2f8215414b2cf4bcf326ab9583b1e057762ff61fd556
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS51(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 123, fragment, MODE_ADD,BLEND_MUL
// SHA256 fbda80105729c36cf7756737c714de3484780ce5c65f2b5cf95f67ec78ee5ea1
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS52(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).xyz;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.wwww)*asfloat(r0.xyzx)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 124, fragment, MODE_MUL,COLOR_ONLY
// SHA256 011a39beb45db8259d90518d7f59e490effc8d2751391741dfb98f80e790e357
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS53(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r0.xzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z))))).xzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xzwx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx)+asfloat(r0.xzwx))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r0.w = (asuint(max(asfloat(r0.wwww),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).w;
    r1.x = (asuint(asfloat(asuint(-asfloat(r0.wwww)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.y = (uint4(asfloat(r1.xxxx)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).y;
    r1.y = (NativeSelect(r1.yyyy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).y;
    r0.w = (asuint(asfloat(r1.yyyy)*asfloat(r1.xxxx)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.wwww)))+asfloat(r0.wwww))).w;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 125, fragment, MODE_MUL,BLEND_NONE
// SHA256 8f9b7d7df320a94d1ace8e39ec1120cfabd89eda981733a8f04aaa51223bf03f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS54(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.wwww),asfloat(r1.xyzx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 126, fragment, MODE_MUL,BLEND_LERP
// SHA256 0ea8fcdc85ce0ee406098289c5327a4801996b0cfe261f033e41aa6b96a6a9ba
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS55(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 127, fragment, MODE_MUL,BLEND_ADD
// SHA256 10409af8619563c72b02ae394edcdf820a0491385ac9e722946a24c86739ab22
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS56(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 128, fragment, MODE_MUL,BLEND_MUL
// SHA256 f6adc17a40217fbf56c51a2740464d585e914f26605d7839fcd1162f560e4e27
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS57(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r0.wwww)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 129, fragment, MODE_VIGNETTE_LERP,COLOR_ONLY
// SHA256 cf15fb59d2324487d2829698ef23ee165d8ecb6264463525e2699cadcce00782
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS58(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 130, fragment, MODE_VIGNETTE_LERP,BLEND_NONE
// SHA256 524dbd18f2c44e3cc5e13fbf390bcb6a4a08bce8633825a45ca209fcc0f73d4d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS59(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.w = (r4.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 131, fragment, MODE_VIGNETTE_LERP,BLEND_LERP
// SHA256 067cd84452cf527b97098bedb1f2841f46da82c7d2eea145f6bffee5f3e86dfc
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS60(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.w = (r4.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 132, fragment, MODE_VIGNETTE_LERP,BLEND_ADD
// SHA256 33b8e245f326a711407429e9da59d5938d1f42d3875f0df0c9a46e19ade86a4a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS61(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy))).xyz;
    r1.yzw = (asuint(asfloat(r1.yyyy)*asfloat(r2.xxyz))).yzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))*asfloat(r0.xxxx)+asfloat(r1.xxyz))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r3.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r3.xyzx))).xyz;
    o0.w = (r3.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 133, fragment, MODE_VIGNETTE_LERP,BLEND_MUL
// SHA256 4ea2377d4c3b38d506986fa8c3b67461c0d96368950e85da56a95bbd823e4f7b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS62(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.w = (r4.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 134, fragment, MODE_VIGNETTE_ADD,COLOR_ONLY
// SHA256 d474715fec8e2013864c5093868a1cc291f6afc9baf483f27744b7cad4983676
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS63(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 135, fragment, MODE_VIGNETTE_ADD,BLEND_NONE
// SHA256 e0cf2f7d8a29d7a0ec487e5d4ed1941b9b50edea80c061ce3c88ff2d18dea50d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS64(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz))).yzw;
    r1.x = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).x;
    r1.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.yzwy))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 136, fragment, MODE_VIGNETTE_ADD,BLEND_LERP
// SHA256 3e180eba87c91c85d7693149c0ddbdce6135685936bf0ba787918827c0d8af5b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS65(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyyy)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 137, fragment, MODE_VIGNETTE_ADD,BLEND_ADD
// SHA256 a9b1703aed11c3849af996e97329efa2abd53ec31f900c08d7517b61ad78e2a2
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS66(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r0.yzw = (asuint(asfloat(r0.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).x;
    r1.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r1.xxxx)+asfloat(asuint(-asfloat(r0.yzwy))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 138, fragment, MODE_VIGNETTE_ADD,BLEND_MUL
// SHA256 dc6f192897a20c71aab981fcf306c1a8ac2505b865f4eb0e40b7bfed6500244b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS67(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyyy)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).yzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)))))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 139, fragment, MODE_VIGNETTE_MUL,COLOR_ONLY
// SHA256 407b996c33c1f7e37f80a62a0944a442a1daaa5077a94d3a5f3a72493e3105e9
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS68(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 140, fragment, MODE_VIGNETTE_MUL,BLEND_NONE
// SHA256 bedab58238e5aa8cbadd998d62b27292d68f215758912caf2e6b2d5f19de4320
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS69(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 141, fragment, MODE_VIGNETTE_MUL,BLEND_LERP
// SHA256 f2e57c708d96053d085518b0863ed3a2fe91f06b9c54a5c769ba2feabccab69d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS70(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 142, fragment, MODE_VIGNETTE_MUL,BLEND_ADD
// SHA256 28dc939fe71ce0ef734e7a5bba4e9a2e1d693cbf5b64ede5a35b5e89f2a3eac4
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS71(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy))).xyz;
    r1.yzw = (asuint(asfloat(r1.yyyy)*asfloat(r2.xxyz))).yzw;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))*asfloat(r0.xxxx)+asfloat(r1.xxyz))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 143, fragment, MODE_VIGNETTE_MUL,BLEND_MUL
// SHA256 75b6d53c010325510540b1a133e788ce66d0cbf9de6009a10f9adb4225abb59a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS72(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(r1.xxyx))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(r1.xxyx))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(r1.xxxx))).y;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.zzzz),asfloat(r3.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxyz))))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 144, fragment, MODE_MONOCHROME,COLOR_ONLY
// SHA256 d7ce4a25c364be67fe34b7415d2d0019181a72d03127fd4d2d013377227881d3
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS73(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(r0.yyyy)+asfloat(r0.xxxx))).w;
    r0.w = (asuint(asfloat(r0.zzzz)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(uint4(0x3eaaaaabu,0x3eaaaaabu,0x3eaaaaabu,0x3eaaaaabu)))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))+asfloat(asuint(-asfloat(r0.xyzx))))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmColor0.w,N_PostFilmColor0.w,N_PostFilmColor0.w,N_PostFilmColor0.w)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 149, fragment, MODE_SCREENBLEND,COLOR_ONLY
// SHA256 4cbb8f90b3413bf8ec148e6cc3cccbcc5eeeadd84bb72a29b8f4d8cbe6f40867
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS74(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r0.xzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xxyz)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z))))).xzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xzwx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r1.xyzx)+asfloat(r0.xzwx))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r0.w = (asuint(max(asfloat(r0.wwww),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).w;
    r1.x = (asuint(asfloat(asuint(-asfloat(r0.wwww)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.y = (uint4(asfloat(r1.xxxx)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).y;
    r1.y = (NativeSelect(r1.yyyy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).y;
    r0.w = (asuint(asfloat(r1.yyyy)*asfloat(r1.xxxx)+asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.wwww)))+asfloat(r0.wwww))).w;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))*asfloat(r0.wwww)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (uint4(asfloat(r2.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r4.xyz = (NativeSelect(r3.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = ((r3.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r4.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r4.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(r1.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.w = (r2.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 150, fragment, MODE_SCREENBLEND,BLEND_NONE
// SHA256 bb79fb8cbbe391035c6c6b898d7a0d516d29c0e7327ee8b56597ad768501eee8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS75(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r0.xy = (asuint(min(asfloat(r0.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r0.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.xyxx)+asfloat(v1.zwzz))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r0.xyzx))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.wwww),asfloat(r1.xyzx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 151, fragment, MODE_SCREENBLEND,BLEND_LERP
// SHA256 b83f5d2be3dd6c6d8b74c52cd1ff53b4c21e3a571fcb074d710de40256add243
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS76(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 152, fragment, MODE_SCREENBLEND,BLEND_ADD
// SHA256 e3111c3bd4f6b13e1894b8769398f26aebbd19d05afc1caabf58eeddf322e6c4
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS77(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(saturate(asfloat(asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xyzx)))))).xyz;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.xxyz))).yzw;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r0.wwww)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 153, fragment, MODE_SCREENBLEND,BLEND_MUL
// SHA256 f4c542c304e28e366f7595f17cddd54bb7dd3d4f33ca73db1649a8959b223395
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS78(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.x))))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r0.xyzx)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.xxyz)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r0.w = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r0.wwww)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.xyzx)+asfloat(r1.yzwy))).xyz;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 154, fragment, MODE_VIGNETT_SCREENBLEND,COLOR_ONLY
// SHA256 413afed724f301fd038c7ecd9b09c8ed7d4686b34c8b450eddc2c9f24a0b72a8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS79(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (uint4(asfloat(r1.xxyz)>=asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u))) * 0xffffffffu).yzw;
    r2.xyz = (NativeSelect(r0.yzwy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r0.yzw = ((r0.yyzw&uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u))).yzw;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r3.xxyz)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 155, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_NONE
// SHA256 66101cb5dbf1c6a72d7788e8c135dce73d4c8da3c2bccd75e22be83f2d03cb78
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS80(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z))))).yz;
    r0.yz = (asuint(min(asfloat(r0.yyzy),asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x00000000u))))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)+asfloat(asuint(-asfloat(v1.zzwz))))).yz;
    r0.yz = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r0.yyzy)+asfloat(v1.zzwz))).yz;
    r0.yz = (asuint(asfloat(r0.yyzy)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.x,N_movieScale.y,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.x,N_movieOffset.y,N_movieOffset.x))))).yz;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(max(asfloat(r0.yyyy),asfloat(r1.xxyz)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 156, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_LERP
// SHA256 75fe40bc65b7f2ae29dd7c63a60b6cabaa3430e3ae4995b86efe42962af01d44
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS81(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 157, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_ADD
// SHA256 5b9a2bea350a80db419d5806e8b1a773f9efce0fb8dd7dfde83dbf77c6088e68
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS82(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(saturate(asfloat(asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r2.xxyz)))))).yzw;
    r1.yzw = (asuint(asfloat(r1.xxxx)*asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r1.xyz = (asuint(max(asfloat(r1.yzwy),asfloat(r1.xxxx)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r1.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostBloom_Rich blob 158, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_MUL
// SHA256 f780845cf97506da697d216b1e5dc677576c39f1bc9ef3a5da0f29163f333f68
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS83(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (asuint(asfloat(v1.zzzz)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.wwww).y;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(-asfloat(r1.yzyy))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)*asfloat(asuint(float4(N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.y,N_PostFilmScaleParameter.x,N_PostFilmScaleParameter.x))))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)/asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(r0.xyxx))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x)))))))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(uint4(0x38d1b717u,0x38d1b717u,0x38d1b717u,0x38d1b717u)))).y;
    r0.z = (uint4(asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))>=asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))) * 0xffffffffu).z;
    r0.z = ((r0.zzzz&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y)))))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y))))).y;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(r0.yyyy))).x;
    r0.zw = (asuint(asfloat(v1.zzzw)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y))))).zw;
    r0.zw = (asuint(frac(asfloat(r0.zzzw)))).zw;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.z = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    r0.z = (asuint(max(asfloat(r0.zzzz),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).z;
    r0.yw = (asuint(asfloat(asuint(-asfloat(r0.xxxz)))+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x3f800000u)))).yw;
    r1.x = (uint4(asfloat(r0.wwww)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).x;
    r1.x = (NativeSelect(r1.xxxx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.z = (asuint(asfloat(r1.xxxx)*asfloat(r0.wwww)+asfloat(r0.zzzz))).z;
    r0.z = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.zzzz))).z;
    r0.x = (asuint(asfloat(r0.zzzz)*asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(r0.zzzz)+asfloat(asuint(-asfloat(r0.xxxx))))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z))))).yzw;
    r1.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r1.xy = (asuint(min(asfloat(r1.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r1.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r1.xyxx)+asfloat(v1.zwzz))).xy;
    r1.zw = (asuint(saturate(asfloat(asuint(asfloat(r1.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r0.yzw = (asuint(asfloat(r1.zzzz)*asfloat(r0.yyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z))))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.x))))).xyz;
    r2.xyz = (asuint(asfloat(r1.zzzz)*asfloat(r2.xyzx)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.x))))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r0.yzw = (asuint(asfloat(r1.wwww)*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).yzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r2.xxyz))).yzw;
    r3.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r1.yzwy))).xyz;
    r1.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r1.xxxx)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.yyzw))).yzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r3.xyz = (NativeSelect(r2.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r2.xyz = ((r2.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r3.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f800000u,0x3f800000u,0x3f800000u)))).yzw;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))+asfloat(r0.yyzw))).yzw;
    o0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    return asfloat(o0);
}
