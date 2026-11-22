// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_CurveParams;
float4 N_ForegroundBlurExtrude;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_InvRenderTargetSize;
float4x4 N_InverseView;
float4 N_MainTex_TexelSize;
float4x4 N_NowView;
float4x4 N_OldView;
float4 N_Threshhold;
float4 N_ZBufferParams;
float4x4 N_glstate_matrix_projection;
float4x4 N_unity_CameraProjection;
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
Texture2D<float4> N_MaskTexture;
SamplerState samplerN_MaskTexture;
float4 N_MaskTexture_LiveST, N_MaskTexture_LiveTexel;
float4 NativeSample_N_MaskTexture(float2 uv, float bias, int explicitLod) {
    if (N_MaskTexture_LiveTexel.z > 0) uv = clamp(uv, N_MaskTexture_LiveTexel.xy * .5, 1 - N_MaskTexture_LiveTexel.xy * .5);
    if (N_MaskTexture_LiveST.x != 0 || N_MaskTexture_LiveST.y != 0) uv = uv * N_MaskTexture_LiveST.xy + N_MaskTexture_LiveST.zw;
    return explicitLod != 0 ? N_MaskTexture.SampleLevel(samplerN_MaskTexture, uv, bias) : N_MaskTexture.SampleBias(samplerN_MaskTexture, uv, bias);
}
Texture2D<float4> N_TapLowBackground;
SamplerState samplerN_TapLowBackground;
float4 N_TapLowBackground_LiveST, N_TapLowBackground_LiveTexel;
float4 NativeSample_N_TapLowBackground(float2 uv, float bias, int explicitLod) {
    if (N_TapLowBackground_LiveTexel.z > 0) uv = clamp(uv, N_TapLowBackground_LiveTexel.xy * .5, 1 - N_TapLowBackground_LiveTexel.xy * .5);
    if (N_TapLowBackground_LiveST.x != 0 || N_TapLowBackground_LiveST.y != 0) uv = uv * N_TapLowBackground_LiveST.xy + N_TapLowBackground_LiveST.zw;
    return explicitLod != 0 ? N_TapLowBackground.SampleLevel(samplerN_TapLowBackground, uv, bias) : N_TapLowBackground.SampleBias(samplerN_TapLowBackground, uv, bias);
}
Texture2D<float4> N_TapLowForeground;
SamplerState samplerN_TapLowForeground;
float4 N_TapLowForeground_LiveST, N_TapLowForeground_LiveTexel;
float4 NativeSample_N_TapLowForeground(float2 uv, float bias, int explicitLod) {
    if (N_TapLowForeground_LiveTexel.z > 0) uv = clamp(uv, N_TapLowForeground_LiveTexel.xy * .5, 1 - N_TapLowForeground_LiveTexel.xy * .5);
    if (N_TapLowForeground_LiveST.x != 0 || N_TapLowForeground_LiveST.y != 0) uv = uv * N_TapLowForeground_LiveST.xy + N_TapLowForeground_LiveST.zw;
    return explicitLod != 0 ? N_TapLowForeground.SampleLevel(samplerN_TapLowForeground, uv, bias) : N_TapLowForeground.SampleBias(samplerN_TapLowForeground, uv, bias);
}
Texture2D<float4> N_TapMedium;
SamplerState samplerN_TapMedium;
float4 N_TapMedium_LiveST, N_TapMedium_LiveTexel;
float4 NativeSample_N_TapMedium(float2 uv, float bias, int explicitLod) {
    if (N_TapMedium_LiveTexel.z > 0) uv = clamp(uv, N_TapMedium_LiveTexel.xy * .5, 1 - N_TapMedium_LiveTexel.xy * .5);
    if (N_TapMedium_LiveST.x != 0 || N_TapMedium_LiveST.y != 0) uv = uv * N_TapMedium_LiveST.xy + N_TapMedium_LiveST.zw;
    return explicitLod != 0 ? N_TapMedium.SampleLevel(samplerN_TapMedium, uv, bias) : N_TapMedium.SampleBias(samplerN_TapMedium, uv, bias);
}

// Gallop/ImageEffect/DepthOfField34 blob 1, vertex, 
// SHA256 83fb6f8064e9f8e2246c8ab371a90bcaf07ec125cf17db972717cdcaadf953e7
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
    o1.xy = (v1.xyxx).xy;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    return output;
}

// Gallop/ImageEffect/DepthOfField34 blob 3, fragment, 
// SHA256 8d5595a569e27379c0950f92894e89066a24fa7723e3012ae755d0b0581b5797
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (uint4(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))<asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.yz = (asuint(asfloat(v1.xxyx)*asfloat(uint4(0x00000000u,0x3f800000u,0xbf800000u,0x00000000u))+asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yz;
    r0.xy = (NativeSelect(r0.xxxx,r0.yzyy,v1.xyxx)).xy;
    r0.xyzw = (asuint(NativeSample_N_TapLowBackground((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r1.xyzw))))).xyzw;
    o0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 5, fragment, 
// SHA256 ada4d4f10c9860292a736c9783108b0d86074e48c211c3522069a29e9e6bcf19
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_TapLowForeground((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x00000000u)))).xyz;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(float4(N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x))))).w;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r1.xyzx)+asfloat(uint4(0x3f800000u,0x3f800000u,0x00000000u,0x00000000u)))).xyz;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))+asfloat(asuint(-asfloat(r2.xyzx))))).xyz;
    r3.x = (asuint(max(asfloat(r0.wwww),asfloat(r1.wwww)))).x;
    r0.w = (asuint(asfloat(r3.xxxx)*asfloat(r3.xxxx))).w;
    r0.w = (asuint(min(asfloat(r0.wwww),asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))))).w;
    r3.yzw = (asuint(asfloat(r0.wwww)*asfloat(r0.xxyz)+asfloat(r2.xxyz))).yzw;
    r0.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r3.yzwx))).xyzw;
    r3.x = (asuint(saturate(asfloat(r3.xxxx)))).x;
    o0.xyzw = (asuint(asfloat(r3.xxxx)*asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 6, fragment, 
// SHA256 6a3c1690fa86d4a3096c000206d702893fe99e56ae33b855be60e8a9d46931dc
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
    r0.xyzw = (asuint(NativeSample_N_TapMedium((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f800000u))+asfloat(uint4(0x3f000000u,0x3f000000u,0x00000000u,0x00000000u)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_TapLowBackground((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f800000u))+asfloat(uint4(0x00000000u,0x3f000000u,0x00000000u,0x00000000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r2.xyzw))).xyzw;
    r3.x = (asuint(asfloat(r1.wwww)*asfloat(r1.wwww))).x;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).xyzw;
    r3.x = (asuint(min(asfloat(r3.xxxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))))).x;
    r0.xyzw = (asuint(asfloat(r3.xxxx)*asfloat(r2.xyzw)+asfloat(r0.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r1.xyzw))))).xyzw;
    o0.xyzw = (asuint(asfloat(r1.wwww)*asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 7, fragment, 
// SHA256 04a303568113453120b956b3768065230d4d414b04733986c7705fc835e2c884
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS4(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.xyxx)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r0.xy = (asuint(frac(asfloat(r0.xyxx)))).xy;
    r0.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.x = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).x;
    r0.x = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(float4(N_CurveParams.z,N_CurveParams.z,N_CurveParams.z,N_CurveParams.z)))+asfloat(asuint(float4(N_CurveParams.w,N_CurveParams.w,N_CurveParams.w,N_CurveParams.w))))).y;
    r0.z = (uint4(asfloat(r0.yyyy)<asfloat(r0.xxxx)) * 0xffffffffu).z;
    r0.x = (asuint(asfloat(asuint(-asfloat(r0.yyyy)))+asfloat(r0.xxxx))).x;
    r0.x = ((r0.xxxx&r0.zzzz)).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_CurveParams.y,N_CurveParams.y,N_CurveParams.y,N_CurveParams.y))))).x;
    o0.xyzw = (asuint(saturate(asfloat(r0.xxxx)))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 8, fragment, 
// SHA256 22752dad3761f06b8c6dfeb213781ac95c843d6d297ce46de3eae8ac015370bc
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (uint4(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))<asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.yz = (asuint(asfloat(v1.xxyx)*asfloat(uint4(0x00000000u,0x3f800000u,0xbf800000u,0x00000000u))+asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yz;
    r0.xy = (NativeSelect(r0.xxxx,r0.yzyy,v1.xyxx)).xy;
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_TapLowForeground((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).wxyz)).xyzw;
    r2.x = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x,N_ForegroundBlurExtrude.x))))).x;
    r1.x = (asuint(max(asfloat(r0.wwww),asfloat(r2.xxxx)))).x;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r0.xyzw)))+asfloat(r1.yzwx))).xyzw;
    r1.x = (asuint(saturate(asfloat(r1.xxxx)))).x;
    o0.xyzw = (asuint(asfloat(r1.xxxx)*asfloat(r2.xyzw)+asfloat(r0.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 9, fragment, 
// SHA256 4fe66fec3326f7e969349933f3abab70d7b5bdf18a8e8d80329e2ce86c77b803
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS6(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (uint4(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))<asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.yz = (asuint(asfloat(v1.xxyx)*asfloat(uint4(0x00000000u,0x3f800000u,0xbf800000u,0x00000000u))+asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yz;
    r0.xy = (NativeSelect(r0.xxxx,r0.yzyy,v1.xyxx)).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r0.xy = (asuint(frac(asfloat(r0.xyxx)))).xy;
    r0.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.x = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).x;
    r0.x = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.xxxx))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_CurveParams.z,N_CurveParams.z,N_CurveParams.z,N_CurveParams.z)))))+asfloat(asuint(float4(N_CurveParams.w,N_CurveParams.w,N_CurveParams.w,N_CurveParams.w))))).y;
    r0.z = (uint4(asfloat(r0.xxxx)<asfloat(r0.yyyy)) * 0xffffffffu).z;
    r0.x = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))+asfloat(r0.yyyy))).x;
    r0.x = ((r0.xxxx&r0.zzzz)).x;
    o0.w = (asuint(saturate(asfloat(asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_CurveParams.x,N_CurveParams.x,N_CurveParams.x,N_CurveParams.x)))))))).w;
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (r0.xyzx).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 10, vertex, 
// SHA256 388fcbf280304ece8de916fbc32c9edd0e9a45181691e050f93cc221ccb3488e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS7(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 o2 = 0;
    uint4 o3 = 0;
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
    o1.xy = (v1.xyxx).xy;
    o2.xy = (asuint(asfloat(v1.xyxx)+asfloat(asuint(-asfloat(asuint(float4(N_InvRenderTargetSize.x,N_InvRenderTargetSize.y,N_InvRenderTargetSize.x,N_InvRenderTargetSize.x))))))).xy;
    o3.xy = (asuint(asfloat(asuint(float4(N_InvRenderTargetSize.x,N_InvRenderTargetSize.y,N_InvRenderTargetSize.x,N_InvRenderTargetSize.x)))*asfloat(uint4(0x3f800000u,0xbf800000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    output.reg3 = asfloat(o3);
    return output;
}

// Gallop/ImageEffect/DepthOfField34 blob 11, fragment, 
// SHA256 224384d3e52e7d3f715260b63f17ead18a52fd824c2fd763eb76c6bae1fb1a1c
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS8(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    r0.w = (asuint(max(asfloat(r0.wwww),asfloat(r1.wwww)))).w;
    r1.x = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).x;
    r1.y = (asuint(float4(N_InvRenderTargetSize.y,N_InvRenderTargetSize.y,N_InvRenderTargetSize.y,N_InvRenderTargetSize.y))).y;
    r1.zw = (asuint(asfloat(r1.xxxy)*asfloat(uint4(0x00000000u,0x00000000u,0x40000000u,0x40000000u))+asfloat(v2.xxxy))).zw;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(v3.xyxx))).xy;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    r1.x = (asuint(max(asfloat(r2.wwww),asfloat(r1.wwww)))).x;
    r0.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (asuint(max(asfloat(r0.wwww),asfloat(r1.xxxx)))).w;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.xyzx)+asfloat(r1.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(uint4(0x3e4ccccdu,0x3e4ccccdu,0x3e4ccccdu,0x00000000u)))).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 13, fragment, 
// SHA256 d498bc3c8e92cca6b5fdda791296504c5578698fcbf8f5e1a1443ce7a5d58ee6
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS9(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    o0.xyzw = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 14, fragment, 
// SHA256 fa7344cc657a1929030c2e23cf19c3e65a56a722a42c4934978b95d385fc62fd
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS10(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    o0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 16, vertex, 
// SHA256 b6b59181967a6023bfd5b3dcda1c1006e9c81a944e24c8c888975992b37282ce
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS11(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 o2 = 0;
    uint4 o3 = 0;
    uint4 o4 = 0;
    uint4 o5 = 0;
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
    o1.xy = (v1.xyxx).xy;
    o2.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0xc0200000u,0x40f00000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o2.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xbfc00000u,0x40900000u))+asfloat(v1.xxxy))).zw;
    o3.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0x40200000u,0xc0f00000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o3.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0x3fc00000u,0xc0900000u))+asfloat(v1.xxxy))).zw;
    o4.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0x40f00000u,0x40200000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o4.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0x40900000u,0x3fc00000u))+asfloat(v1.xxxy))).zw;
    o5.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0xc0f00000u,0xc0200000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o5.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xc0900000u,0xbfc00000u))+asfloat(v1.xxxy))).zw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    output.reg3 = asfloat(o3);
    output.reg4 = asfloat(o4);
    output.reg5 = asfloat(o5);
    return output;
}

// Gallop/ImageEffect/DepthOfField34 blob 17, fragment, 
// SHA256 c697a6de163ecaf2f9080f383ba46a2a97c8897f2c9dd132b0f37acc8fc870a3
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS12(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    uint4 v4 = 0;
    uint4 v5 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    v4 = asuint(input.reg4);
    v5 = asuint(input.reg5);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e000000u,0x3e000000u,0x3e000000u,0x3e000000u)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e000000u,0x3e000000u,0x3e000000u,0x3e000000u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(-asfloat(r1.wwww))))).w;
    r2.x = (asuint(asfloat(asuint(float4(N_Threshhold.z,N_Threshhold.z,N_Threshhold.z,N_Threshhold.z)))*asfloat(uint4(0x42c80000u,0x42c80000u,0x42c80000u,0x42c80000u)))).x;
    r0.w = (asuint(saturate(asfloat(asuint(asfloat(asuint(abs(asfloat(r0.wwww))))*asfloat(r2.xxxx)))))).w;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r2.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.x = (asuint(dot((asfloat(asuint(abs(asfloat(r0.xyzx))))).xyz,(asfloat(uint4(0x3e99999au,0x3f000000u,0x3e4ccccdu,0x00000000u))).xyz).xxxx)).x;
    r0.y = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(uint4(0x3e59c6edu,0x3f371437u,0x3d93d07du,0x00000000u))).xyz).xxxx)).y;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(asuint(-asfloat(r0.xyxx)))*asfloat(r1.wwww)+asfloat(asuint(float4(N_Threshhold.x,N_Threshhold.y,N_Threshhold.x,N_Threshhold.x)))))))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(uint4(0x447a0000u,0x447a0000u,0x00000000u,0x00000000u))).xy).xxxx)).x;
    r0.x = (asuint(min(asfloat(r0.xxxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))))).x;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 18, fragment, 
// SHA256 a311ea9deccac22f127722f4b59f122b67af1164573d56fb30464eceecd06769
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS13(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    uint4 v4 = 0;
    uint4 v5 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    v4 = asuint(input.reg4);
    v5 = asuint(input.reg5);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e000000u,0x3e000000u,0x3e000000u,0x3e000000u)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e000000u,0x3e000000u,0x3e000000u,0x3e000000u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(-asfloat(r1.wwww))))).w;
    r2.x = (asuint(asfloat(asuint(float4(N_Threshhold.z,N_Threshhold.z,N_Threshhold.z,N_Threshhold.z)))*asfloat(uint4(0x42c80000u,0x42c80000u,0x42c80000u,0x42c80000u)))).x;
    r0.w = (asuint(saturate(asfloat(asuint(asfloat(asuint(abs(asfloat(r0.wwww))))*asfloat(r2.xxxx)))))).w;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r2.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    r0.x = (asuint(dot((asfloat(asuint(abs(asfloat(r0.xyzx))))).xyz,(asfloat(uint4(0x3e99999au,0x3f000000u,0x3e4ccccdu,0x00000000u))).xyz).xxxx)).x;
    r0.y = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(uint4(0x3e59c6edu,0x3f371437u,0x3d93d07du,0x00000000u))).xyz).xxxx)).y;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(asuint(-asfloat(r0.xyxx)))*asfloat(r1.wwww)+asfloat(asuint(float4(N_Threshhold.x,N_Threshhold.y,N_Threshhold.x,N_Threshhold.x)))))))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(uint4(0x447a0000u,0x447a0000u,0x00000000u,0x00000000u))).xy).xxxx)).x;
    r0.x = (asuint(min(asfloat(r0.xxxx),asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))))).x;
    r2.xyz = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).xyz;
    r2.w = (r1.wwww).w;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(r2.zzzw))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 19, fragment, 
// SHA256 d80cee0446339a0f448d608ffe9a20910fd8c7092169b81912249b9cfca22a00
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS14(NativeVaryings input) : SV_Target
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
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xy = (asuint(asfloat(v1.xyxx)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.x = (asuint(asfloat(asuint(float4(N_ZBufferParams.z,N_ZBufferParams.z,N_ZBufferParams.z,N_ZBufferParams.z)))*asfloat(r1.xxxx)+asfloat(asuint(float4(N_ZBufferParams.w,N_ZBufferParams.w,N_ZBufferParams.w,N_ZBufferParams.w))))).x;
    r1.x = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r1.xxxx))).x;
    r1.yz = (asuint(asfloat(v1.xxyx)*asfloat(uint4(0x00000000u,0x40000000u,0x40000000u,0x00000000u))+asfloat(uint4(0x00000000u,0xbf800000u,0xbf800000u,0x00000000u)))).yz;
    r2.x = (asuint(asfloat(r1.yyyy)/asfloat(asuint(float4(N_unity_CameraProjection[0].x,N_unity_CameraProjection[0].x,N_unity_CameraProjection[0].x,N_unity_CameraProjection[0].x))))).x;
    r2.y = (asuint(asfloat(r1.zzzz)/asfloat(asuint(float4(N_unity_CameraProjection[1].y,N_unity_CameraProjection[1].y,N_unity_CameraProjection[1].y,N_unity_CameraProjection[1].y))))).y;
    r2.z = (uint4(0xbf800000u,0xbf800000u,0xbf800000u,0xbf800000u)).z;
    r1.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(asfloat(r1.yyyy)*asfloat(asuint(float4(N_InverseView[1].x,N_InverseView[1].y,N_InverseView[1].z,N_InverseView[1].w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_InverseView[0].x,N_InverseView[0].y,N_InverseView[0].z,N_InverseView[0].w)))*asfloat(r1.xxxx)+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_InverseView[2].x,N_InverseView[2].y,N_InverseView[2].z,N_InverseView[2].w)))*asfloat(r1.zzzz)+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(float4(N_InverseView[3].x,N_InverseView[3].y,N_InverseView[3].z,N_InverseView[3].w))))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.yyyy)*asfloat(asuint(float4(N_OldView[1].x,N_OldView[1].y,N_OldView[1].z,N_OldView[1].w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_OldView[0].x,N_OldView[0].y,N_OldView[0].z,N_OldView[0].w)))*asfloat(r1.xxxx)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_OldView[2].x,N_OldView[2].y,N_OldView[2].z,N_OldView[2].w)))*asfloat(r1.zzzz)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_OldView[3].x,N_OldView[3].y,N_OldView[3].z,N_OldView[3].w)))*asfloat(r1.wwww)+asfloat(r2.xyzw))).xyzw;
    r3.x = (asuint(float4(N_glstate_matrix_projection[0].x,N_glstate_matrix_projection[0].x,N_glstate_matrix_projection[0].x,N_glstate_matrix_projection[0].x))).x;
    r3.y = (asuint(float4(N_glstate_matrix_projection[2].x,N_glstate_matrix_projection[2].x,N_glstate_matrix_projection[2].x,N_glstate_matrix_projection[2].x))).y;
    r3.z = (asuint(float4(N_glstate_matrix_projection[3].x,N_glstate_matrix_projection[3].x,N_glstate_matrix_projection[3].x,N_glstate_matrix_projection[3].x))).z;
    r4.x = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(r2.xzwx)).xyz).xxxx)).x;
    r5.x = (asuint(float4(N_glstate_matrix_projection[1].y,N_glstate_matrix_projection[1].y,N_glstate_matrix_projection[1].y,N_glstate_matrix_projection[1].y))).x;
    r5.y = (asuint(float4(N_glstate_matrix_projection[2].y,N_glstate_matrix_projection[2].y,N_glstate_matrix_projection[2].y,N_glstate_matrix_projection[2].y))).y;
    r5.z = (asuint(float4(N_glstate_matrix_projection[3].y,N_glstate_matrix_projection[3].y,N_glstate_matrix_projection[3].y,N_glstate_matrix_projection[3].y))).z;
    r4.y = (asuint(dot((asfloat(r5.xyzx)).xyz,(asfloat(r2.yzwy)).xyz).xxxx)).y;
    r2.xyzw = (asuint(asfloat(r1.yyyy)*asfloat(asuint(float4(N_NowView[1].x,N_NowView[1].y,N_NowView[1].z,N_NowView[1].w))))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_NowView[0].x,N_NowView[0].y,N_NowView[0].z,N_NowView[0].w)))*asfloat(r1.xxxx)+asfloat(r2.xyzw))).xyzw;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_NowView[2].x,N_NowView[2].y,N_NowView[2].z,N_NowView[2].w)))*asfloat(r1.zzzz)+asfloat(r2.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(float4(N_NowView[3].x,N_NowView[3].y,N_NowView[3].z,N_NowView[3].w)))*asfloat(r1.wwww)+asfloat(r2.xyzw))).xyzw;
    r2.x = (asuint(dot((asfloat(r3.xyzx)).xyz,(asfloat(r1.xzwx)).xyz).xxxx)).x;
    r2.y = (asuint(dot((asfloat(r5.xyzx)).xyz,(asfloat(r1.yzwy)).xyz).xxxx)).y;
    r1.xy = (asuint(asfloat(asuint(-asfloat(r4.xyxx)))+asfloat(r2.xyxx))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)*asfloat(uint4(0x3f000000u,0x3f000000u,0x00000000u,0x00000000u)))).xy;
    r1.z = (asuint(dot((asfloat(r1.xyxx)).xy,(asfloat(r1.xyxx)).xy).xxxx)).z;
    r1.w = (asuint(sqrt(asfloat(r1.zzzz)))).w;
    r1.z = (asuint(rsqrt(asfloat(r1.zzzz)))).z;
    r1.xy = (asuint(asfloat(r1.zzzz)*asfloat(r1.xyxx))).xy;
    r1.z = (asuint(asfloat(r1.wwww)*asfloat(uint4(0x3a03126fu,0x3a03126fu,0x3a03126fu,0x3a03126fu)))).z;
    r1.z = (asuint(min(asfloat(r1.zzzz),asfloat(uint4(0x3b03126fu,0x3b03126fu,0x3b03126fu,0x3b03126fu))))).z;
    r1.xy = (asuint(asfloat(r1.zzzz)*asfloat(r1.xyxx))).xy;
    r2.xyz = (r0.xyzx).xyz;
    r2.w = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).w;
    r1.z = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).z;
    [loop] while (true) {
        r1.w = (uint4(asfloat(r1.zzzz)>=asfloat(uint4(0x41000000u,0x41000000u,0x41000000u,0x41000000u))) * 0xffffffffu).w;
        if (any(r1.wwww != 0u)) break;
        r3.xy = (asuint(asfloat(asuint(-asfloat(r1.xyxx)))*asfloat(r1.zzzz)+asfloat(v1.xyxx))).xy;
        r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r1.w = (uint4(asfloat(uint4(0x3e4ccccdu,0x3e4ccccdu,0x3e4ccccdu,0x3e4ccccdu))<asfloat(r3.wwww)) * 0xffffffffu).w;
        r3.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
        r3.w = (asuint(asfloat(r2.wwww)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).w;
        r2.xyzw = (NativeSelect(r1.wwww,r3.xyzw,r2.xyzw)).xyzw;
        r1.z = (asuint(asfloat(r1.zzzz)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).z;
    }
    r0.x = (asuint(asfloat(r2.wwww)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    o0.xyz = (asuint(asfloat(r2.xyzx)/asfloat(r0.xxxx))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffect/DepthOfField34 blob 20, fragment, 
// SHA256 7edc3e682fdc56be80cc13bcbb75b49ff92df06264c5e99abb509dd9aee03d37
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS15(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.x = (uint4(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))<asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.yz = (asuint(asfloat(v1.xxyx)*asfloat(uint4(0x00000000u,0x3f800000u,0xbf800000u,0x00000000u))+asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yz;
    r0.xy = (NativeSelect(r0.xxxx,r0.yzyy,v1.xyxx)).xy;
    r1.xyzw = (asuint(NativeSample_N_MaskTexture((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_TapLowBackground((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(r2.xyzw))))).xyzw;
    r0.xyzw = (asuint(asfloat(r2.wwww)*asfloat(r0.xyzw)+asfloat(r2.xyzw))).xyzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}
