// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_BloomIsScreenBlend;
float4 N_ColorParam;
float4 N_DepthClip;
float4 N_DepthPower;
float4 N_DimmerColor;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_TexelSize;
float4 N_PixelSize;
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
Texture2D<float4> N_RgbTex;
SamplerState samplerN_RgbTex;
float4 N_RgbTex_LiveST, N_RgbTex_LiveTexel;
float4 NativeSample_N_RgbTex(float2 uv, float bias, int explicitLod) {
    if (N_RgbTex_LiveTexel.z > 0) uv = clamp(uv, N_RgbTex_LiveTexel.xy * .5, 1 - N_RgbTex_LiveTexel.xy * .5);
    if (N_RgbTex_LiveST.x != 0 || N_RgbTex_LiveST.y != 0) uv = uv * N_RgbTex_LiveST.xy + N_RgbTex_LiveST.zw;
    return explicitLod != 0 ? N_RgbTex.SampleLevel(samplerN_RgbTex, uv, bias) : N_RgbTex.SampleBias(samplerN_RgbTex, uv, bias);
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 1, vertex, 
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 3, fragment, 
// SHA256 0898085d95f6b9866ee004737969966eeb6bc56193432d78694e7920f39445af
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xz = (asuint(asfloat(asuint(float4(N_PixelSize.x,N_PixelSize.x,N_PixelSize.x,N_PixelSize.x)))*asfloat(uint4(0x3f800000u,0x00000000u,0x40000000u,0x00000000u)))).xz;
    r0.yw = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).yw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(v1.zwzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xwzw)+asfloat(v1.zwzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r2.xyzw)+asfloat(r3.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e387f88u,0x3e387f88u,0x3e387f88u,0x3e387f88u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(uint4(0x3e51105eu,0x3e51105eu,0x3e51105eu,0x3e51105eu))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3dfd9ba2u,0x3dfd9ba2u,0x3dfd9ba2u,0x3dfd9ba2u))+asfloat(r1.xyzw))).xyzw;
    r1.xz = (asuint(asfloat(asuint(float4(N_PixelSize.x,N_PixelSize.x,N_PixelSize.x,N_PixelSize.x)))*asfloat(uint4(0x40400000u,0x00000000u,0x40800000u,0x00000000u)))).xz;
    r1.yw = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).yw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(v1.zwzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xwzw)+asfloat(v1.zwzw))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(r3.xyzw)+asfloat(r4.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(uint4(0x3d87bedbu,0x3d87bedbu,0x3d87bedbu,0x3d87bedbu))+asfloat(r0.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3ce25a68u,0x3ce25a68u,0x3ce25a68u,0x3ce25a68u))+asfloat(r0.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 4, fragment, 
// SHA256 a4a444048683428c93d05acc2d0993e4dd56d5ede6c065586b203577b61fde45
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).x;
    r0.yw = (asuint(asfloat(asuint(float4(N_PixelSize.y,N_PixelSize.y,N_PixelSize.y,N_PixelSize.y)))*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x40000000u)))).yw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyxw)))+asfloat(v1.zwzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyxw)+asfloat(v1.zwzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r2.xyzw)+asfloat(r3.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e387f88u,0x3e387f88u,0x3e387f88u,0x3e387f88u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(uint4(0x3e51105eu,0x3e51105eu,0x3e51105eu,0x3e51105eu))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3dfd9ba2u,0x3dfd9ba2u,0x3dfd9ba2u,0x3dfd9ba2u))+asfloat(r1.xyzw))).xyzw;
    r1.x = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).x;
    r1.yw = (asuint(asfloat(asuint(float4(N_PixelSize.y,N_PixelSize.y,N_PixelSize.y,N_PixelSize.y)))*asfloat(uint4(0x00000000u,0x40400000u,0x00000000u,0x40800000u)))).yw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyxw)))+asfloat(v1.zwzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyxw)+asfloat(v1.zwzw))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(r3.xyzw)+asfloat(r4.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(uint4(0x3d87bedbu,0x3d87bedbu,0x3d87bedbu,0x3d87bedbu))+asfloat(r0.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3ce25a68u,0x3ce25a68u,0x3ce25a68u,0x3ce25a68u))+asfloat(r0.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 5, fragment, 
// SHA256 d78a0230e85c3d17d86561502a626ef04c796e68820ecf9527482c08e5240873
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS3(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r0.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    o0.w = (r0.wwww).w;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.xyzx)+asfloat(r0.wwww))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 59, fragment, MODE_LERP,COLOR_ONLY
// SHA256 d617aae00b4f9dcc97fb20427b303db928566ea4550a0ce5524056a30e06abdf
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS4(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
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
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xy = (asuint(asfloat(v1.zwzz)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r1.w = (asuint(asfloat(r2.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).w;
    r1.w = (asuint(asfloat(r2.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r1.wwww))))).w;
    r2.x = (asuint(dot((asfloat(r2.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r2.y = (asuint(asfloat(r2.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r2.x = (asuint(asfloat(r1.wwww)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r2.xy = (asuint(saturate(asfloat(asuint(asfloat(r2.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r3.xyzw = (asuint(asfloat(r2.xxxx)*asfloat(r3.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(r2.xxxx)*asfloat(r4.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r3.xyzw = (asuint(asfloat(r3.xyzw)+asfloat(asuint(-asfloat(r4.xyzw))))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.yyyy)*asfloat(r3.xyzw)+asfloat(r4.xyzw))).xyzw;
    r3.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r3.xy = (asuint(frac(asfloat(r3.xyxx)))).xy;
    r3.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.w = (asuint(asfloat(asuint(-asfloat(r3.xxxx)))*asfloat(asuint(float4(N_DepthPower.x,N_DepthPower.x,N_DepthPower.x,N_DepthPower.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r1.w = (asuint(max(asfloat(r1.wwww),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).w;
    r3.x = (asuint(asfloat(asuint(-asfloat(r1.wwww)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r3.y = (uint4(asfloat(r3.xxxx)>=asfloat(asuint(float4(N_DepthClip.x,N_DepthClip.x,N_DepthClip.x,N_DepthClip.x)))) * 0xffffffffu).y;
    r3.y = (NativeSelect(r3.yyyy,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).y;
    r1.w = (asuint(asfloat(r3.yyyy)*asfloat(r3.xxxx)+asfloat(r1.wwww))).w;
    r1.w = (asuint(asfloat(asuint(float4(N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x,N_PostFilmIsWithoutDepth.x)))*asfloat(asuint(-asfloat(r1.wwww)))+asfloat(r1.wwww))).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r1.wwww)+asfloat(asuint(-asfloat(r1.xyzx))))).xyz;
    r1.w = (asuint(asfloat(r1.wwww)*asfloat(r2.wwww))).w;
    r1.w = (asuint(asfloat(r1.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 60, fragment, MODE_LERP,BLEND_NONE
// SHA256 7f41785aebc65a30d96b87c112f437cda35f2c749dd9fe7cae3fb4f0677aea9e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r2.xy = (asuint(min(asfloat(r2.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r2.xy = (asuint(asfloat(r2.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r2.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r2.xyxx)+asfloat(v1.zwzz))).xy;
    r2.xy = (asuint(asfloat(r2.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r3.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.w = (asuint(asfloat(asuint(-asfloat(r3.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(asfloat(r3.xxxx)*asfloat(r2.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.wwww)+asfloat(r3.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r3.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.w = (asuint(asfloat(r2.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 61, fragment, MODE_LERP,BLEND_LERP
// SHA256 24d8eba0d5404b460f50a91f8ceae46d72d1ffaca5e80a1f2e8d150aaea3e739
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS6(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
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
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r3.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r3.xy = (asuint(min(asfloat(r3.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r3.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r3.xyxx)+asfloat(v1.zwzz))).xy;
    r3.zw = (asuint(saturate(asfloat(asuint(asfloat(r3.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r3.xy = (asuint(asfloat(r3.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r2.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r4.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)+asfloat(asuint(-asfloat(r4.xyzw))))).xyzw;
    r2.xyzw = (asuint(asfloat(r3.wwww)*asfloat(r2.xyzw)+asfloat(r4.xyzw))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(r4.xyzx))))).xyz;
    r1.w = (asuint(asfloat(r2.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r2.xyz = (asuint(asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.yzw = (asuint(asfloat(r3.xxxx)*asfloat(r2.xxyz))).yzw;
    r2.w = (asuint(asfloat(asuint(-asfloat(r3.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.wwww)+asfloat(r3.yzwy))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r3.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 62, fragment, MODE_LERP,BLEND_ADD
// SHA256 30b9480974ee52f92d8989784651df0f90d1242144c21255354daccd3fbfdc81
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
    r0.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(r3.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r3.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r3.xy = (asuint(min(asfloat(r3.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r3.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r3.xyxx)+asfloat(v1.zwzz))).xy;
    r3.zw = (asuint(saturate(asfloat(asuint(asfloat(r3.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r3.xy = (asuint(asfloat(r3.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r2.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r4.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)+asfloat(asuint(-asfloat(r4.xyzw))))).xyzw;
    r2.xyzw = (asuint(asfloat(r3.wwww)*asfloat(r2.xyzw)+asfloat(r4.xyzw))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(saturate(asfloat(asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x)))+asfloat(r4.xyzx)))))).xyz;
    r1.w = (asuint(asfloat(r2.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r3.yzw = (asuint(asfloat(r3.xxxx)*asfloat(r2.xxyz))).yzw;
    r2.w = (asuint(asfloat(asuint(-asfloat(r3.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.wwww)+asfloat(r3.yzwy))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r3.xyzx)+asfloat(r2.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 63, fragment, MODE_LERP,BLEND_MUL
// SHA256 6a80b26443b5aa62a4955f726443fdd7ec13009dbfbfe4d358e56aeb78fcac77
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS8(NativeVaryings input) : SV_Target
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
    r0.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(r3.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w)))))+asfloat(asuint(float4(N_PostFilmColor1.x,N_PostFilmColor1.y,N_PostFilmColor1.z,N_PostFilmColor1.w))))).xyzw;
    r3.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r3.xy = (asuint(min(asfloat(r3.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r3.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r3.xyxx)+asfloat(v1.zwzz))).xy;
    r3.zw = (asuint(saturate(asfloat(asuint(asfloat(r3.xxxy)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y)))))))).zw;
    r3.xy = (asuint(asfloat(r3.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r2.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r2.xyzw)+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w)))))+asfloat(asuint(float4(N_PostFilmColor3.x,N_PostFilmColor3.y,N_PostFilmColor3.z,N_PostFilmColor3.w))))).xyzw;
    r4.xyzw = (asuint(asfloat(r3.zzzz)*asfloat(r4.xyzw)+asfloat(asuint(float4(N_PostFilmColor2.x,N_PostFilmColor2.y,N_PostFilmColor2.z,N_PostFilmColor2.w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)+asfloat(asuint(-asfloat(r4.xyzw))))).xyzw;
    r2.xyzw = (asuint(asfloat(r3.wwww)*asfloat(r2.xyzw)+asfloat(r4.xyzw))).xyzw;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x,N_colorBlendFactor.x))))).xyz;
    r1.w = (asuint(asfloat(r2.wwww)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).w;
    r4.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r4.xxyz))).yzw;
    r5.xyz = (asuint(asfloat(r3.xxxx)*asfloat(r3.yzwy))).xyz;
    r2.w = (asuint(asfloat(asuint(-asfloat(r3.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r5.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.wwww)+asfloat(r5.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r2.xyzx)+asfloat(r5.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r2.xyzx)+asfloat(r3.yzwy))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r1.wwww)*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 64, fragment, MODE_ADD,COLOR_ONLY
// SHA256 e3eca05fab83f24f733899ae4768aca9cc0788aa209aa198c8ff8243b16396f1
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 65, fragment, MODE_ADD,BLEND_NONE
// SHA256 12c248cfa1aaa9a49b4ae49467d3816f718e80012625b44416c5c452a228b28c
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 66, fragment, MODE_ADD,BLEND_LERP
// SHA256 6dc96208821cb4138a1d81e644e089d066f3b3e19b768723e38a8e768ed942f5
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 67, fragment, MODE_ADD,BLEND_ADD
// SHA256 d9db74ca077747156c7db0a6dc13962922a2f1c87783ad407a63e8e47da5c131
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 68, fragment, MODE_ADD,BLEND_MUL
// SHA256 59121cd3d8233bb138134a3cbc22ada7ddc8fadd6d4068133c0f19a3abb667a9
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 69, fragment, MODE_MUL,COLOR_ONLY
// SHA256 1d49f89dd564e620c35ef235142c6ac2b97a55787648144fd5d8a39e5974042b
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 70, fragment, MODE_MUL,BLEND_NONE
// SHA256 bcfd51695cc3d0b10db9f637d1f35d125e737f60867d815d0da5123611fd97ba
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 71, fragment, MODE_MUL,BLEND_LERP
// SHA256 1ad5123491be45c41e909d36f141e370a509928e7a0f8f5a31b47fc9f41faa7a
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 72, fragment, MODE_MUL,BLEND_ADD
// SHA256 3678b47cade2b692b7cb6e33ee80f9398e159a754f26f568d73af028b7e1591a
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 73, fragment, MODE_MUL,BLEND_MUL
// SHA256 43bd213791a7d5e552fa79f90706ea9d28ac26575fdeabada82cfa4430cb78b9
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS18(NativeVaryings input) : SV_Target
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r0.xyzx)+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 74, fragment, MODE_VIGNETTE_LERP,COLOR_ONLY
// SHA256 abe73563ea314c4ac9349ab4d6774f7ae49937c6ab02f193daa8fdd0241d4f08
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS19(NativeVaryings input) : SV_Target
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
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r1.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).yzw;
    r0.yzw = (asuint(max(asfloat(r0.yyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).yzw;
    r0.yzw = (asuint(max(asfloat(r1.xxyz),asfloat(r0.yyzw)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.x = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.xxxx))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.yyzw)+asfloat(r2.xxxx))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0xbf000000u,0xbf000000u,0xbf000000u)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx)+asfloat(r0.yzwy))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 75, fragment, MODE_VIGNETTE_LERP,BLEND_NONE
// SHA256 fa7fceb4548644b28585ac45bd5357944521acaa816a3043f350b28777ec174a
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
    r5.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx))).xyz;
    r6.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx)+asfloat(r6.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(asuint(-asfloat(r6.xyzx)))*asfloat(r5.xyzx)+asfloat(r7.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r5.xyz = (asuint(max(asfloat(r5.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r5.xyz = (asuint(max(asfloat(r4.xyzx),asfloat(r5.xyzx)))).xyz;
    r6.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.y = (asuint(dot((asfloat(r6.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).y;
    r5.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.yyyy))))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r5.xyzx)+asfloat(r0.yyyy))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r5.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r5.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r1.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r5.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r5.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 76, fragment, MODE_VIGNETTE_LERP,BLEND_LERP
// SHA256 680f05cef89ff9a76414debda0f6c1cd9cadac86d63f25089cfee70849bc706b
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
    r5.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx))).xyz;
    r6.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx)+asfloat(r6.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(asuint(-asfloat(r6.xyzx)))*asfloat(r5.xyzx)+asfloat(r7.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r5.xyz = (asuint(max(asfloat(r5.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r5.xyz = (asuint(max(asfloat(r4.xyzx),asfloat(r5.xyzx)))).xyz;
    r6.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.y = (asuint(dot((asfloat(r6.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).y;
    r5.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.yyyy))))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r5.xyzx)+asfloat(r0.yyyy))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r5.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r5.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r5.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r5.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 77, fragment, MODE_VIGNETTE_LERP,BLEND_ADD
// SHA256 97ed67ec90864f5787a8651cc92d2bd6359775238f0ac704fdc0783f89483817
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS22(NativeVaryings input) : SV_Target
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
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r3.xyzx))).xyz;
    r5.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r6.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r5.xyzx)))*asfloat(r4.xyzx)+asfloat(r6.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r4.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r4.xyz = (asuint(max(asfloat(r4.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r4.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(r4.xyzx)))).xyz;
    r5.xyz = (asuint(asfloat(r4.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.w = (asuint(dot((asfloat(r5.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r4.xyz = (asuint(asfloat(r4.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.wwww))))).xyz;
    r4.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r4.xyzx)+asfloat(r2.wwww))).xyz;
    r4.xyz = (asuint(asfloat(r4.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r4.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xxxx)+asfloat(r1.yzwy))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r0.yyzw)))*asfloat(r0.xxxx)+asfloat(r1.xxyz))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r4.xxyz)))+asfloat(r0.yyzw))).yzw;
    r3.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r4.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r3.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 78, fragment, MODE_VIGNETTE_LERP,BLEND_MUL
// SHA256 8f3deb4ac9ac62e2164d1ed038a1724368770e3044d5ff19228bb8441d6678b1
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS23(NativeVaryings input) : SV_Target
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
    r5.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx))).xyz;
    r6.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r7.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r4.xyzx)+asfloat(r6.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(asuint(-asfloat(r6.xyzx)))*asfloat(r5.xyzx)+asfloat(r7.xyzx))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r5.xyz = (asuint(max(asfloat(r5.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r5.xyz = (asuint(max(asfloat(r4.xyzx),asfloat(r5.xyzx)))).xyz;
    r6.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.y = (asuint(dot((asfloat(r6.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).y;
    r5.xyz = (asuint(asfloat(r5.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.yyyy))))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r5.xyzx)+asfloat(r0.yyyy))).xyz;
    r5.xyz = (asuint(asfloat(r5.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r5.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r5.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r5.xxyz)*asfloat(r0.zzzz)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r1.xxyz)))*asfloat(r0.xxxx)+asfloat(r0.yyzw))).yzw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r0.yzw = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r0.yyzw)+asfloat(r2.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r5.xxyz)))+asfloat(r0.yyzw))).yzw;
    r4.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r5.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r4.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 79, fragment, MODE_VIGNETTE_ADD,COLOR_ONLY
// SHA256 564d8b95c9070952cdf3c28c937bede466463af33072492ca0ae10402ae352e2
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 80, fragment, MODE_VIGNETTE_ADD,BLEND_NONE
// SHA256 3bb50e13ec7e052c961271b0e87cdfdc901840874198bbbdadbfab70298d49c5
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 81, fragment, MODE_VIGNETTE_ADD,BLEND_LERP
// SHA256 396737c8a5da9c7a2e88e0ecd6bf311cb5aa2ad3ac9d14a29362f37133a0cb0a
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 82, fragment, MODE_VIGNETTE_ADD,BLEND_ADD
// SHA256 fd0c808e0b50176c40fcd7f6e45073a80cec14b599b901a5a9677f7d52cb401b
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 83, fragment, MODE_VIGNETTE_ADD,BLEND_MUL
// SHA256 9cec675ea575b8f9997c7bfe66f2ff1adae2cd168391d745528050df0d127fd6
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r0.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 84, fragment, MODE_VIGNETTE_MUL,COLOR_ONLY
// SHA256 b407bc9559f092fceb4a46e5614d7fc04c6680e2880466d03a86835322dd73c1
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
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r1.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).yzw;
    r0.yzw = (asuint(max(asfloat(r0.yyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).yzw;
    r0.yzw = (asuint(max(asfloat(r1.xxyz),asfloat(r0.yyzw)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.x = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.xxxx))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.yyzw)+asfloat(r2.xxxx))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0xbf000000u,0xbf000000u,0xbf000000u)))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))+asfloat(asuint(-asfloat(r0.yzwy))))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx)+asfloat(r0.yzwy))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 85, fragment, MODE_VIGNETTE_MUL,BLEND_NONE
// SHA256 f34497851694636469e8ffbe03a5ac20c1b0ee73eab38555492bd4ce54961680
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r2.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 86, fragment, MODE_VIGNETTE_MUL,BLEND_LERP
// SHA256 487f567817c8d4d0efa35d26620696345d2d86bfb3badd12511245abc28f8dde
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r2.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 87, fragment, MODE_VIGNETTE_MUL,BLEND_ADD
// SHA256 ae999f4c0d46e6726b5b447ad38c371071caf5ef9ea2dbba62611fca7e12302c
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS32(NativeVaryings input) : SV_Target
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r2.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 88, fragment, MODE_VIGNETTE_MUL,BLEND_MUL
// SHA256 f663bd0e088052be47148fefe037eb7eecebd85516f14b443fe481766f95dc70
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS33(NativeVaryings input) : SV_Target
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
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx))).xyz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r2.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r2.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(r2.xyzx)))).xyz;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.w = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.wwww))))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r2.xyzx)+asfloat(r2.wwww))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r2.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r2.xxyz))))).yzw;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r2.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 89, fragment, MODE_MONOCHROME,COLOR_ONLY
// SHA256 2daa6b7bc2c3d1c1eceb772d364a7224c6544de5813ff8d41e8609d09ec7d25e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS34(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r0.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.xyzx)+asfloat(r0.wwww))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 94, fragment, MODE_SCREENBLEND,COLOR_ONLY
// SHA256 9b292f1b1b98d7d4b9de3a690fe06b01145567ea42b02f3d5a6ebaf208f4725d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS35(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))*asfloat(r0.wwww)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r0.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 95, fragment, MODE_SCREENBLEND,BLEND_NONE
// SHA256 62411e6326dac55ea2c79fc091d2bfa61a4b5dfdfe31c91c8240f248e9a482b4
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS36(NativeVaryings input) : SV_Target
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
    r0.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(r3.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r0.xyzx)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r1.xyzx)+asfloat(r3.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r1.xyz = (asuint(max(asfloat(r1.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r1.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(r1.xyzx)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r1.xyzx)+asfloat(r1.wwww))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r1.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r3.xy = (asuint(min(asfloat(r3.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r3.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r3.xyxx)+asfloat(v1.zwzz))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r4.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.w = (asuint(asfloat(asuint(-asfloat(r4.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r4.xyz = (asuint(asfloat(r4.xxxx)*asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(max(asfloat(r1.wwww),asfloat(r4.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r4.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r4.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r1.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r1.xyzx)))+asfloat(r2.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r2.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 96, fragment, MODE_SCREENBLEND,BLEND_LERP
// SHA256 fa4873e5d092676532001a6af317d73b144fdf03b5131438f2948e219c4dbbe4
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS37(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r0.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 97, fragment, MODE_SCREENBLEND,BLEND_ADD
// SHA256 0e4dbabb2bc408b03b98fbabafb61fe24bb223486c268c8258a2756a9f8cddba
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS38(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r0.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 98, fragment, MODE_SCREENBLEND,BLEND_MUL
// SHA256 a414d107739d5a7783bd4e031dac6a6eedbb10880e8e904d8be03b69124c05f6
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS39(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r0.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r0.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r0.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x)))*asfloat(r0.xyzx)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 99, fragment, MODE_VIGNETT_SCREENBLEND,COLOR_ONLY
// SHA256 7261dace1f3aedb0fe1134f3142e308f9f9a71d38fb610a42e04c9eba6a8d9b8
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
    r1.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(r4.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r1.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).yzw;
    r0.yzw = (asuint(max(asfloat(r0.yyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).yzw;
    r0.yzw = (asuint(max(asfloat(r1.xxyz),asfloat(r0.yyzw)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.x = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.xxxx))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.yyzw)+asfloat(r2.xxxx))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0xbf000000u,0xbf000000u,0xbf000000u)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x)))))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xyz = (uint4(asfloat(r0.yzwy)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r4.xyz = (NativeSelect(r3.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r3.xyz = ((r3.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r4.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(r4.xyzx)*asfloat(asuint(float4(N_PostFilmColor0.x,N_PostFilmColor0.y,N_PostFilmColor0.z,N_PostFilmColor0.x))))).xyz;
    r4.xyz = (asuint(asfloat(r4.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx)+asfloat(r0.yzwy))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 100, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_NONE
// SHA256 2b64a7405819cc5f543b82644741c70d3fe5a9e5914cbd15bf6f3d1b57ace772
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS41(NativeVaryings input) : SV_Target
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
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(r1.xxyz))).yzw;
    r2.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r1.xyzx)+asfloat(r2.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r2.xxyz)))*asfloat(r0.yyzw)+asfloat(r3.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).yzw;
    r0.yzw = (asuint(max(asfloat(r0.yyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).yzw;
    r0.yzw = (asuint(max(asfloat(r1.xxyz),asfloat(r0.yyzw)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r2.x = (asuint(dot((asfloat(r2.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r2.xxxx))))).yzw;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r0.yyzw)+asfloat(r2.xxxx))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0xbf000000u,0xbf000000u,0xbf000000u)))).yzw;
    r2.xyz = (asuint(asfloat(r0.yzwy)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r0.yzw = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r0.yyzw)+asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).yzw;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r3.xy = (asuint(asfloat(v1.zwzz)*asfloat(asuint(float4(N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.w,N_PostFilmScaleParameter.z,N_PostFilmScaleParameter.z))))).xy;
    r3.xy = (asuint(min(asfloat(r3.xyxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u))))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)+asfloat(asuint(-asfloat(v1.zwzz))))).xy;
    r3.xy = (asuint(asfloat(asuint(float4(N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x,N_PostFilmIsUVMovieNoScale.x)))*asfloat(r3.xyxx)+asfloat(v1.zwzz))).xy;
    r3.xy = (asuint(asfloat(r3.xyxx)*asfloat(asuint(float4(N_movieScale.x,N_movieScale.y,N_movieScale.x,N_movieScale.x)))+asfloat(asuint(float4(N_movieOffset.x,N_movieOffset.y,N_movieOffset.x,N_movieOffset.x))))).xy;
    r4.xyzw = (asuint(NativeSample_N_texMovieMask((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_texMovie((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.w = (asuint(asfloat(asuint(-asfloat(r4.xxxx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
    r4.xyz = (asuint(asfloat(r4.xxxx)*asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(max(asfloat(r2.wwww),asfloat(r4.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x,N_PostFilmIsAlphaMasking.x)))*asfloat(r4.xyzx)+asfloat(r3.xyzx))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r3.xyzx)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r2.xyzx)))*asfloat(r4.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r0.yzwy)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r0.yzwy)*asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(r4.xyzx)*asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzx)+asfloat(r0.yzwy))).xyz;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 101, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_LERP
// SHA256 c818d093846b78f3636bb0fcc434130152c2903372a813a9e6443ad3b0a4aa86
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS42(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r1.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r5.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r3.xxyz)))+asfloat(r0.yyzw))).yzw;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 102, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_ADD
// SHA256 29c658b90b0387388b14bd26d883c9a9c2ba3d72c3372a226bf9fe91d6e74d77
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS43(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r1.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r5.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r3.xxyz)))+asfloat(r0.yyzw))).yzw;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 103, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_MUL
// SHA256 0c42593c707c47871e8e787cdc7ce6a2e4a7ea101299234bd2eaee6657a7ace8
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS44(NativeVaryings input) : SV_Target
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
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.yzwy)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x,N_bloomDofWeight.x)))+asfloat(r4.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r3.xyzw)))*asfloat(r5.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r3.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(r3.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))*asfloat(r3.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r5.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.xyzx)+asfloat(r4.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r3.xyzx)+asfloat(r5.xyzx))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_ColorParam.w,N_ColorParam.w,N_ColorParam.w,N_ColorParam.w))))))).xyz;
    r3.xyz = (asuint(max(asfloat(r3.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    r3.xyz = (asuint(max(asfloat(r2.xyzx),asfloat(r3.xyzx)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x))))).xyz;
    r1.w = (asuint(dot((asfloat(r4.xyzx)).xyz,(asfloat(uint4(0x3e59999au,0x3f372474u,0x3d93a92au,0x00000000u))).xyz).xxxx)).w;
    r3.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.x,N_ColorParam.x,N_ColorParam.x,N_ColorParam.x)))+asfloat(asuint(-asfloat(r1.wwww))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.y,N_ColorParam.y,N_ColorParam.y,N_ColorParam.y)))*asfloat(r3.xyzx)+asfloat(r1.wwww))).xyz;
    r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(uint4(0xbf000000u,0xbf000000u,0xbf000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(r3.xyzx)*asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z))))).xyz;
    r3.xyz = (asuint(asfloat(asuint(float4(N_ColorParam.z,N_ColorParam.z,N_ColorParam.z,N_ColorParam.z)))*asfloat(r3.xyzx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r4.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r4.xyzx)))*asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u)))).xyz;
    r4.xyz = (uint4(asfloat(r3.xyzx)>=asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))) * 0xffffffffu).xyz;
    r5.xyz = (NativeSelect(r4.xyzx,uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u),uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r4.xyz = ((r4.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r5.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r5.xyzx))).xyz;
    r0.yzw = (asuint(asfloat(r0.yyzw)*asfloat(r5.xxyz))).yzw;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(r4.xxyz)*asfloat(r1.xxyz)+asfloat(r0.yyzw))).yzw;
    r0.yzw = (asuint(asfloat(asuint(-asfloat(r3.xxyz)))+asfloat(r0.yyzw))).yzw;
    r2.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r0.yzwy)+asfloat(r3.xyzx))).xyz;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(asuint(float4(N_DimmerColor.x,N_DimmerColor.y,N_DimmerColor.z,N_DimmerColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 116, fragment, MODE_LERP,COLOR_ONLY
// SHA256 12ace97bba298dc1d4e46f3958ba73763947589848ca797de0b2e0f9b61f2ef2
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS45(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 117, fragment, MODE_LERP,BLEND_NONE
// SHA256 75662ad6a39d660ad9efaceaa6498d6febb4c909b15d4f328e37593ee87b2859
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS46(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 118, fragment, MODE_LERP,BLEND_LERP
// SHA256 8b03baa9f73a8356cc2d154d44a04b09772269f86d8af0f2d2c78a0e8a5e2b04
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS47(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 119, fragment, MODE_LERP,BLEND_ADD
// SHA256 f151b06c8d5c509d98cc822ca8c8973b1622ab416a20ee3c7b2e3ea2475381ce
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS48(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 120, fragment, MODE_LERP,BLEND_MUL
// SHA256 35f6205ea4727f8b4913d2cef4c40fe3048cfd3e99fca3954a8fee8f5ac1be12
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS49(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 121, fragment, MODE_ADD,COLOR_ONLY
// SHA256 e66d2764fbbe8885744c7beb679eec4a4102382aada9e16cd364fa3a213edc8f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS50(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 122, fragment, MODE_ADD,BLEND_NONE
// SHA256 b31e9bf5a8d50ba386357c567453aee6f7f2354a5fe7266707de9a5d9c805742
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS51(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 123, fragment, MODE_ADD,BLEND_LERP
// SHA256 e1b14e9af1e2cf07fdbafaf9ff44dc95b55d86926dcd891c5bc3cefe254fde46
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 124, fragment, MODE_ADD,BLEND_ADD
// SHA256 deedef918683fe32624a2f8215414b2cf4bcf326ab9583b1e057762ff61fd556
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS53(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 125, fragment, MODE_ADD,BLEND_MUL
// SHA256 fbda80105729c36cf7756737c714de3484780ce5c65f2b5cf95f67ec78ee5ea1
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS54(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 126, fragment, MODE_MUL,COLOR_ONLY
// SHA256 011a39beb45db8259d90518d7f59e490effc8d2751391741dfb98f80e790e357
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS55(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 127, fragment, MODE_MUL,BLEND_NONE
// SHA256 8f9b7d7df320a94d1ace8e39ec1120cfabd89eda981733a8f04aaa51223bf03f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS56(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 128, fragment, MODE_MUL,BLEND_LERP
// SHA256 0ea8fcdc85ce0ee406098289c5327a4801996b0cfe261f033e41aa6b96a6a9ba
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS57(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 129, fragment, MODE_MUL,BLEND_ADD
// SHA256 10409af8619563c72b02ae394edcdf820a0491385ac9e722946a24c86739ab22
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS58(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 130, fragment, MODE_MUL,BLEND_MUL
// SHA256 f6adc17a40217fbf56c51a2740464d585e914f26605d7839fcd1162f560e4e27
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS59(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 131, fragment, MODE_VIGNETTE_LERP,COLOR_ONLY
// SHA256 cf15fb59d2324487d2829698ef23ee165d8ecb6264463525e2699cadcce00782
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS60(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 132, fragment, MODE_VIGNETTE_LERP,BLEND_NONE
// SHA256 524dbd18f2c44e3cc5e13fbf390bcb6a4a08bce8633825a45ca209fcc0f73d4d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS61(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 133, fragment, MODE_VIGNETTE_LERP,BLEND_LERP
// SHA256 067cd84452cf527b97098bedb1f2841f46da82c7d2eea145f6bffee5f3e86dfc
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 134, fragment, MODE_VIGNETTE_LERP,BLEND_ADD
// SHA256 33b8e245f326a711407429e9da59d5938d1f42d3875f0df0c9a46e19ade86a4a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS63(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 135, fragment, MODE_VIGNETTE_LERP,BLEND_MUL
// SHA256 4ea2377d4c3b38d506986fa8c3b67461c0d96368950e85da56a95bbd823e4f7b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS64(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 136, fragment, MODE_VIGNETTE_ADD,COLOR_ONLY
// SHA256 d474715fec8e2013864c5093868a1cc291f6afc9baf483f27744b7cad4983676
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS65(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 137, fragment, MODE_VIGNETTE_ADD,BLEND_NONE
// SHA256 e0cf2f7d8a29d7a0ec487e5d4ed1941b9b50edea80c061ce3c88ff2d18dea50d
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 138, fragment, MODE_VIGNETTE_ADD,BLEND_LERP
// SHA256 3e180eba87c91c85d7693149c0ddbdce6135685936bf0ba787918827c0d8af5b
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 139, fragment, MODE_VIGNETTE_ADD,BLEND_ADD
// SHA256 a9b1703aed11c3849af996e97329efa2abd53ec31f900c08d7517b61ad78e2a2
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS68(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 140, fragment, MODE_VIGNETTE_ADD,BLEND_MUL
// SHA256 dc6f192897a20c71aab981fcf306c1a8ac2505b865f4eb0e40b7bfed6500244b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS69(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 141, fragment, MODE_VIGNETTE_MUL,COLOR_ONLY
// SHA256 407b996c33c1f7e37f80a62a0944a442a1daaa5077a94d3a5f3a72493e3105e9
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS70(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 142, fragment, MODE_VIGNETTE_MUL,BLEND_NONE
// SHA256 bedab58238e5aa8cbadd998d62b27292d68f215758912caf2e6b2d5f19de4320
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS71(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 143, fragment, MODE_VIGNETTE_MUL,BLEND_LERP
// SHA256 f2e57c708d96053d085518b0863ed3a2fe91f06b9c54a5c769ba2feabccab69d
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 144, fragment, MODE_VIGNETTE_MUL,BLEND_ADD
// SHA256 28dc939fe71ce0ef734e7a5bba4e9a2e1d693cbf5b64ede5a35b5e89f2a3eac4
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS73(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 145, fragment, MODE_VIGNETTE_MUL,BLEND_MUL
// SHA256 75b6d53c010325510540b1a133e788ce66d0cbf9de6009a10f9adb4225abb59a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS74(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 146, fragment, MODE_MONOCHROME,COLOR_ONLY
// SHA256 d7ce4a25c364be67fe34b7415d2d0019181a72d03127fd4d2d013377227881d3
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS75(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 151, fragment, MODE_SCREENBLEND,COLOR_ONLY
// SHA256 4cbb8f90b3413bf8ec148e6cc3cccbcc5eeeadd84bb72a29b8f4d8cbe6f40867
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 152, fragment, MODE_SCREENBLEND,BLEND_NONE
// SHA256 bb79fb8cbbe391035c6c6b898d7a0d516d29c0e7327ee8b56597ad768501eee8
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 153, fragment, MODE_SCREENBLEND,BLEND_LERP
// SHA256 b83f5d2be3dd6c6d8b74c52cd1ff53b4c21e3a571fcb074d710de40256add243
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 154, fragment, MODE_SCREENBLEND,BLEND_ADD
// SHA256 e3111c3bd4f6b13e1894b8769398f26aebbd19d05afc1caabf58eeddf322e6c4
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 155, fragment, MODE_SCREENBLEND,BLEND_MUL
// SHA256 f4c542c304e28e366f7595f17cddd54bb7dd3d4f33ca73db1649a8959b223395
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 156, fragment, MODE_VIGNETT_SCREENBLEND,COLOR_ONLY
// SHA256 413afed724f301fd038c7ecd9b09c8ed7d4686b34c8b450eddc2c9f24a0b72a8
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 157, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_NONE
// SHA256 66101cb5dbf1c6a72d7788e8c135dce73d4c8da3c2bccd75e22be83f2d03cb78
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 158, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_LERP
// SHA256 75fe40bc65b7f2ae29dd7c63a60b6cabaa3430e3ae4995b86efe42962af01d44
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 159, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_ADD
// SHA256 5b9a2bea350a80db419d5806e8b1a773f9efce0fb8dd7dfde83dbf77c6088e68
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS84(NativeVaryings input) : SV_Target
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

// Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich blob 160, fragment, MODE_VIGNETT_SCREENBLEND,BLEND_MUL
// SHA256 f780845cf97506da697d216b1e5dc677576c39f1bc9ef3a5da0f29163f333f68
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS85(NativeVaryings input) : SV_Target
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
