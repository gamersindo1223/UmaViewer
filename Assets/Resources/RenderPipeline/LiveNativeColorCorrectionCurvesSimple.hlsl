// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_GlobalMipBias;
float4 N_PostFilmIsInverseVignette;
float4 N_PostFilmOffsetParam;
float4 N_PostFilmOptionParam;
float4 N_PostFilmPower;
float4 N_PostFilmRollParameter;
float4 N_PostFilmScaleParameter;
float4 N_Saturation;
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

// Gallop/ImageEffects/ColorCorrectionCurvesSimple blob 1, vertex, MASK_RECTANGLE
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

// Gallop/ImageEffects/ColorCorrectionCurvesSimple blob 5, fragment, MASK_RECTANGLE
// SHA256 93172bbb455108a66c970d246f191949f81e550071ef09c59e7e906a07628ea3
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
    r0.xy = (asuint(asfloat(v1.xyxx)+asfloat(uint4(0xbf000000u,0xbf000000u,0x00000000u,0x00000000u)))).xy;
    r0.z = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x))))).z;
    r0.z = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y,N_PostFilmRollParameter.y)))+asfloat(asuint(-asfloat(r0.zzzz))))).z;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(asuint(float4(N_PostFilmRollParameter.x,N_PostFilmRollParameter.y,N_PostFilmRollParameter.x,N_PostFilmRollParameter.x)))).xy).xxxx)).x;
    r0.y = (asuint(asfloat(r0.xxxx)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r0.x = (asuint(asfloat(r0.zzzz)+asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).x;
    r0.xy = (asuint(saturate(asfloat(asuint(asfloat(r0.xyxx)+asfloat(asuint(float4(N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.y,N_PostFilmOffsetParam.x,N_PostFilmOffsetParam.x)))))))).xy;
    r0.zw = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.z)))))+asfloat(asuint(float4(N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.y,N_PostFilmOptionParam.w))))).zw;
    r0.xz = (asuint(asfloat(r0.xxxx)*asfloat(r0.zzwz)+asfloat(asuint(float4(N_PostFilmOptionParam.x,N_PostFilmOptionParam.x,N_PostFilmOptionParam.z,N_PostFilmOptionParam.x))))).xz;
    r0.x = (asuint(asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.yyyy)*asfloat(r0.xxxx)+asfloat(r0.zzzz))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.yw = (uint4(0x00000000u,0x3e000000u,0x00000000u,0x3ec00000u)).yw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xz = (r2.xxyx).xz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r3.xxyz)*asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x00000000u))+asfloat(r0.yyzw))).yzw;
    r1.y = (uint4(0x3f200000u,0x3f200000u,0x3f200000u,0x3f200000u)).y;
    r1.x = (r2.zzzz).x;
    r1.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x3f800000u))+asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(dot((asfloat(r0.yzwy)).xyz,(asfloat(uint4(0x3e59c6edu,0x3f371437u,0x3d93d07du,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxxx))))).yzw;
    r1.xyz = (asuint(asfloat(asuint(float4(N_Saturation.x,N_Saturation.x,N_Saturation.x,N_Saturation.x)))*asfloat(r0.yzwy)+asfloat(r1.xxxx))).xyz;
    r1.w = (r2.wwww).w;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/ColorCorrectionCurvesSimple blob 6, fragment, MASK_VIGNETTE
// SHA256 60b0e20978b9e30d824742728b392bfb201c8336ff6de6036bad519f3cfa8dbc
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
    r0.x = (asuint(asfloat(v1.xxxx)*asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z))))).x;
    r1.y = (asuint(asfloat(asuint(float4(N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z,N_PostFilmRollParameter.z)))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).y;
    r1.z = (uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)).z;
    r0.y = (v1.yyyy).y;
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
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(uint4(0xc0000000u,0xc0000000u,0xc0000000u,0xc0000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).y;
    r0.x = (asuint(asfloat(asuint(float4(N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x,N_PostFilmIsInverseVignette.x)))*asfloat(r0.yyyy)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x,N_PostFilmPower.x))))).x;
    r1.yw = (uint4(0x00000000u,0x3e000000u,0x00000000u,0x3ec00000u)).yw;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xz = (r2.xxyx).xz;
    r3.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r3.xxyz)*asfloat(uint4(0x00000000u,0x00000000u,0x3f800000u,0x00000000u)))).yzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0x00000000u))+asfloat(r0.yyzw))).yzw;
    r1.y = (uint4(0x3f200000u,0x3f200000u,0x3f200000u,0x3f200000u)).y;
    r1.x = (r2.zzzz).x;
    r1.xyzw = (asuint(NativeSample_N_RgbTex((asfloat(r1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.yzw = (asuint(asfloat(r1.xxyz)*asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x3f800000u))+asfloat(r0.yyzw))).yzw;
    r1.x = (asuint(dot((asfloat(r0.yzwy)).xyz,(asfloat(uint4(0x3e59c6edu,0x3f371437u,0x3d93d07du,0x00000000u))).xyz).xxxx)).x;
    r0.yzw = (asuint(asfloat(r0.yyzw)+asfloat(asuint(-asfloat(r1.xxxx))))).yzw;
    r1.xyz = (asuint(asfloat(asuint(float4(N_Saturation.x,N_Saturation.x,N_Saturation.x,N_Saturation.x)))*asfloat(r0.yzwy)+asfloat(r1.xxxx))).xyz;
    r1.w = (r2.wwww).w;
    r2.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(r2.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}
