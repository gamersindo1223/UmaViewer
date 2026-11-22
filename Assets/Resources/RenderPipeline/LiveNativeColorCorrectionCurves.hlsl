// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_TexelSize;
float4 N_Saturation;
float4 N_ZBufferParams;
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
Texture2D<float4> N_RgbDepthTex;
SamplerState samplerN_RgbDepthTex;
float4 N_RgbDepthTex_LiveST, N_RgbDepthTex_LiveTexel;
float4 NativeSample_N_RgbDepthTex(float2 uv, float bias, int explicitLod) {
    if (N_RgbDepthTex_LiveTexel.z > 0) uv = clamp(uv, N_RgbDepthTex_LiveTexel.xy * .5, 1 - N_RgbDepthTex_LiveTexel.xy * .5);
    if (N_RgbDepthTex_LiveST.x != 0 || N_RgbDepthTex_LiveST.y != 0) uv = uv * N_RgbDepthTex_LiveST.xy + N_RgbDepthTex_LiveST.zw;
    return explicitLod != 0 ? N_RgbDepthTex.SampleLevel(samplerN_RgbDepthTex, uv, bias) : N_RgbDepthTex.SampleBias(samplerN_RgbDepthTex, uv, bias);
}
Texture2D<float4> N_RgbTex;
SamplerState samplerN_RgbTex;
float4 N_RgbTex_LiveST, N_RgbTex_LiveTexel;
float4 NativeSample_N_RgbTex(float2 uv, float bias, int explicitLod) {
    if (N_RgbTex_LiveTexel.z > 0) uv = clamp(uv, N_RgbTex_LiveTexel.xy * .5, 1 - N_RgbTex_LiveTexel.xy * .5);
    if (N_RgbTex_LiveST.x != 0 || N_RgbTex_LiveST.y != 0) uv = uv * N_RgbTex_LiveST.xy + N_RgbTex_LiveST.zw;
    return explicitLod != 0 ? N_RgbTex.SampleLevel(samplerN_RgbTex, uv, bias) : N_RgbTex.SampleBias(samplerN_RgbTex, uv, bias);
}
Texture2D<float4> N_ZCurve;
SamplerState samplerN_ZCurve;
float4 N_ZCurve_LiveST, N_ZCurve_LiveTexel;
float4 NativeSample_N_ZCurve(float2 uv, float bias, int explicitLod) {
    if (N_ZCurve_LiveTexel.z > 0) uv = clamp(uv, N_ZCurve_LiveTexel.xy * .5, 1 - N_ZCurve_LiveTexel.xy * .5);
    if (N_ZCurve_LiveST.x != 0 || N_ZCurve_LiveST.y != 0) uv = uv * N_ZCurve_LiveST.xy + N_ZCurve_LiveST.zw;
    return explicitLod != 0 ? N_ZCurve.SampleLevel(samplerN_ZCurve, uv, bias) : N_ZCurve.SampleBias(samplerN_ZCurve, uv, bias);
}

// Gallop/ImageEffects/ColorCorrectionCurves blob 1, vertex, 
// SHA256 60623032cd895daf92b51f1a48f968a13c76dff6300bf906ca1e2c2b4390a7d2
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

// Gallop/ImageEffects/ColorCorrectionCurves blob 3, fragment, 
// SHA256 123ddceb81f699f4109e02ee9be54291f4fddfa49b8d1f7cbf87adf841d8277d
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
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xzyw)).xyzw;
    r1.x = (r0.yyyy).x;
    r1.yw = (uint4(0x00000000u,0x3f200000u,0x00000000u,0x3f000000u)).yw;
    r2.xyzw = (asuint(NativeSample_N_RgbDepthTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).xyz;
    o0.w = (r0.wwww).w;
    r0.yw = (uint4(0x00000000u,0x3e000000u,0x00000000u,0x3ec00000u)).yw;
    r4.xyzw = (asuint(NativeSample_N_RgbDepthTex((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r4.xyzx)*asfloat(uint4(0x3f800000u,0x00000000u,0x00000000u,0x00000000u))+asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbDepthTex((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r4.xyzx)*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x00000000u))+asfloat(r2.xyzx))).xyz;
    r4.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r0.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r4.xyz = (asuint(asfloat(r4.xyzx)*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x00000000u)))).xyz;
    r0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(uint4(0x3f800000u,0x00000000u,0x00000000u,0x00000000u))+asfloat(r4.xyzx))).xyz;
    r0.xyz = (asuint(asfloat(r3.xyzx)*asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u))+asfloat(r0.xyzx))).xyz;
    r2.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r2.xyzx))).xyz;
    r1.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r1.xy = (asuint(frac(asfloat(r1.xyxx)))).xy;
    r3.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r3.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).w;
    r1.z = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.wwww))).z;
    r1.xyzw = (asuint(NativeSample_N_ZCurve((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r1.xxxx)*asfloat(r2.xyzx)+asfloat(r0.xyzx))).xyz;
    r0.w = (asuint(dot((asfloat(r0.xyzx)).xyz,(asfloat(uint4(0x3e59c6edu,0x3f371437u,0x3d93d07du,0x00000000u))).xyz).xxxx)).w;
    r0.xyz = (asuint(asfloat(asuint(-asfloat(r0.wwww)))+asfloat(r0.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(asuint(float4(N_Saturation.x,N_Saturation.x,N_Saturation.x,N_Saturation.x)))*asfloat(r0.xyzx)+asfloat(r0.wwww))).xyz;
    return asfloat(o0);
}
