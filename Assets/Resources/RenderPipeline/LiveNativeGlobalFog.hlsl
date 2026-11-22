// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_CameraWS;
float4 N_DistanceParams;
float4 N_FogColor;
float4 N_FogRayBase;
float4 N_FogRayX;
float4 N_FogRayY;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_HeightParams;
float4 N_ProjectionParams;
float4 N_SceneFogMode;
float4 N_SceneFogParams;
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

NativeVaryings NativeFogVS(uint vertexID : SV_VertexID) { NativeVaryings o=(NativeVaryings)0; o.positionCS=GetFullScreenTriangleVertexPosition(vertexID); float2 uv=GetFullScreenTriangleTexCoord(vertexID); o.reg1=float4(uv,uv); o.reg2=float4(N_FogRayBase.xyz+uv.x*N_FogRayX.xyz+uv.y*N_FogRayY.xyz,0); return o; }

// Gallop/ImageEffects/GlobalFog blob 3, fragment, 
// SHA256 cf7e63149a9a79e325fbdd8d5a1093ad7c346e8d6a7dc591e13d19f9fec6fa97
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.x = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_HeightParams.z,N_HeightParams.z,N_HeightParams.z,N_HeightParams.z)))))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x40000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x))))).yz;
    r0.yz = (asuint(frac(asfloat(r0.yyzy)))).yz;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r1.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).y;
    r0.z = (uint4(asfloat(r1.xxxx)>=asfloat(uint4(0x3f7fffefu,0x3f7fffefu,0x3f7fffefu,0x3f7fffefu))) * 0xffffffffu).z;
    r0.y = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.yyyy))).y;
    r0.w = (asuint(asfloat(r0.yyyy)*asfloat(v2.yyyy)+asfloat(asuint(float4(N_CameraWS.y,N_CameraWS.y,N_CameraWS.y,N_CameraWS.y))))).w;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(-asfloat(asuint(float4(N_HeightParams.x,N_HeightParams.x,N_HeightParams.x,N_HeightParams.x))))))).w;
    r0.x = (asuint(asfloat(r0.wwww)*asfloat(r0.xxxx))).x;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(float4(N_HeightParams.y,N_HeightParams.y,N_HeightParams.y,N_HeightParams.y))))).w;
    r0.x = (asuint(min(asfloat(r0.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(r0.xxxx))).x;
    r1.x = (asuint(asfloat(r0.yyyy)*asfloat(v2.yyyy)+asfloat(uint4(0x3727c5acu,0x3727c5acu,0x3727c5acu,0x3727c5acu)))).x;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(asuint(abs(asfloat(r1.xxxx)))))).x;
    r0.x = (asuint(asfloat(asuint(float4(N_HeightParams.z,N_HeightParams.z,N_HeightParams.z,N_HeightParams.z)))*asfloat(r0.wwww)+asfloat(asuint(-asfloat(r0.xxxx))))).x;
    r0.w = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_ProjectionParams.z,N_ProjectionParams.z,N_ProjectionParams.z,N_ProjectionParams.z))))).w;
    r1.xyz = (asuint(asfloat(r0.yyyy)*asfloat(v2.xyzx))).xyz;
    r0.y = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(r1.xyzx)).xyz).xxxx)).y;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(asuint(float4(N_HeightParams.w,N_HeightParams.w,N_HeightParams.w,N_HeightParams.w))))).xyz;
    r1.x = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(r1.xyzx)).xyz).xxxx)).x;
    r1.x = (asuint(sqrt(asfloat(r1.xxxx)))).x;
    r0.y = (asuint(sqrt(asfloat(r0.yyyy)))).y;
    r2.xyzw = (uint4(asint(asuint(float4(N_SceneFogMode.y,N_SceneFogMode.x,N_SceneFogMode.x,N_SceneFogMode.x)))==asint(uint4(0x00000001u,0x00000001u,0x00000002u,0x00000003u))) * 0xffffffffu).xyzw;
    r0.y = (NativeSelect(r2.xxxx,r0.yyyy,r0.wwww)).y;
    r0.y = (asuint(asfloat(r0.yyyy)+asfloat(asuint(-asfloat(asuint(float4(N_ProjectionParams.y,N_ProjectionParams.y,N_ProjectionParams.y,N_ProjectionParams.y))))))).y;
    r0.y = (asuint(asfloat(r0.yyyy)+asfloat(asuint(float4(N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x))))).y;
    r0.x = (asuint(asfloat(asuint(-asfloat(r1.xxxx)))*asfloat(r0.xxxx)+asfloat(r0.yyyy))).x;
    r0.x = (asuint(max(asfloat(r0.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r0.yw = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.x))))).yw;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z)))+asfloat(asuint(float4(N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w))))).x;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(-asfloat(r0.wwww))))).w;
    r0.y = (asuint(exp2(asfloat(asuint(-asfloat(r0.yyyy)))))).y;
    r0.w = (asuint(exp2(asfloat(r0.wwww)))).w;
    r0.w = ((r0.wwww&r2.wwww)).w;
    r0.y = (NativeSelect(r2.zzzz,r0.yyyy,r0.wwww)).y;
    r0.x = (asuint(saturate(asfloat(NativeSelect(r2.yyyy,r0.xxxx,r0.yyyy))))).x;
    r0.x = (NativeSelect(r0.zzzz,uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u),r0.xxxx)).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/GlobalFog blob 4, fragment, 
// SHA256 62a9a3d7f31a0aa71ef9aefc4b0d9c74514961451540f2ef92097dc705dda26b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.xy = (asuint(asfloat(v1.zwzz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x))))).xy;
    r0.xy = (asuint(frac(asfloat(r0.xyxx)))).xy;
    r0.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).y;
    r0.x = (uint4(asfloat(r0.xxxx)>=asfloat(uint4(0x3f7fffefu,0x3f7fffefu,0x3f7fffefu,0x3f7fffefu))) * 0xffffffffu).x;
    r0.y = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.yyyy))).y;
    r1.xyz = (asuint(asfloat(r0.yyyy)*asfloat(v2.xyzx))).xyz;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_ProjectionParams.z,N_ProjectionParams.z,N_ProjectionParams.z,N_ProjectionParams.z))))).y;
    r0.z = (asuint(dot((asfloat(r1.xyzx)).xyz,(asfloat(r1.xyzx)).xyz).xxxx)).z;
    r0.z = (asuint(sqrt(asfloat(r0.zzzz)))).z;
    r1.xyzw = (uint4(asint(asuint(float4(N_SceneFogMode.y,N_SceneFogMode.x,N_SceneFogMode.x,N_SceneFogMode.x)))==asint(uint4(0x00000001u,0x00000001u,0x00000002u,0x00000003u))) * 0xffffffffu).xyzw;
    r0.y = (NativeSelect(r1.xxxx,r0.zzzz,r0.yyyy)).y;
    r0.y = (asuint(asfloat(r0.yyyy)+asfloat(asuint(-asfloat(asuint(float4(N_ProjectionParams.y,N_ProjectionParams.y,N_ProjectionParams.y,N_ProjectionParams.y))))))).y;
    r0.y = (asuint(asfloat(r0.yyyy)+asfloat(asuint(float4(N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x))))).y;
    r0.y = (asuint(max(asfloat(r0.yyyy),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).y;
    r0.zw = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.x))))).zw;
    r0.y = (asuint(asfloat(r0.yyyy)*asfloat(asuint(float4(N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z)))+asfloat(asuint(float4(N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w))))).y;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(-asfloat(r0.wwww))))).w;
    r0.z = (asuint(exp2(asfloat(asuint(-asfloat(r0.zzzz)))))).z;
    r0.w = (asuint(exp2(asfloat(r0.wwww)))).w;
    r0.w = ((r0.wwww&r1.wwww)).w;
    r0.z = (NativeSelect(r1.zzzz,r0.zzzz,r0.wwww)).z;
    r0.y = (asuint(saturate(asfloat(NativeSelect(r1.yyyy,r0.yyyy,r0.zzzz))))).y;
    r0.x = (NativeSelect(r0.xxxx,uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u),r0.yyyy)).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/GlobalFog blob 5, fragment, 
// SHA256 09f60bde67e1b24f275c9af4e8930737f58b3b4627318bdce9644daaa00b1c8b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS3(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.x = (asuint(asfloat(asuint(-asfloat(asuint(float4(N_HeightParams.z,N_HeightParams.z,N_HeightParams.z,N_HeightParams.z)))))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x40000000u))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).x;
    r0.yz = (asuint(asfloat(v1.zzwz)+asfloat(asuint(float4(N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.x,N_GlobalScreenUVScrollParam.y,N_GlobalScreenUVScrollParam.x))))).yz;
    r0.yz = (asuint(frac(asfloat(r0.yyzy)))).yz;
    r1.xyzw = (asuint(NativeSample_N_CameraDepthTexture((asfloat(r0.yzyy)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(asuint(float4(N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x,N_ZBufferParams.x)))*asfloat(r1.xxxx)+asfloat(asuint(float4(N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y,N_ZBufferParams.y))))).y;
    r0.z = (uint4(asfloat(r1.xxxx)>=asfloat(uint4(0x3f7fffefu,0x3f7fffefu,0x3f7fffefu,0x3f7fffefu))) * 0xffffffffu).z;
    r0.y = (asuint(asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))/asfloat(r0.yyyy))).y;
    r0.w = (asuint(asfloat(r0.yyyy)*asfloat(v2.yyyy)+asfloat(asuint(float4(N_CameraWS.y,N_CameraWS.y,N_CameraWS.y,N_CameraWS.y))))).w;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(-asfloat(asuint(float4(N_HeightParams.x,N_HeightParams.x,N_HeightParams.x,N_HeightParams.x))))))).w;
    r0.x = (asuint(asfloat(r0.wwww)*asfloat(r0.xxxx))).x;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(asuint(float4(N_HeightParams.y,N_HeightParams.y,N_HeightParams.y,N_HeightParams.y))))).w;
    r0.x = (asuint(min(asfloat(r0.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(r0.xxxx))).x;
    r1.x = (asuint(asfloat(r0.yyyy)*asfloat(v2.yyyy)+asfloat(uint4(0x3727c5acu,0x3727c5acu,0x3727c5acu,0x3727c5acu)))).x;
    r1.yzw = (asuint(asfloat(r0.yyyy)*asfloat(v2.xxyz))).yzw;
    r1.yzw = (asuint(asfloat(r1.yyzw)*asfloat(asuint(float4(N_HeightParams.w,N_HeightParams.w,N_HeightParams.w,N_HeightParams.w))))).yzw;
    r0.y = (asuint(dot((asfloat(r1.yzwy)).xyz,(asfloat(r1.yzwy)).xyz).xxxx)).y;
    r0.y = (asuint(sqrt(asfloat(r0.yyyy)))).y;
    r0.x = (asuint(asfloat(r0.xxxx)/asfloat(asuint(abs(asfloat(r1.xxxx)))))).x;
    r0.x = (asuint(asfloat(asuint(float4(N_HeightParams.z,N_HeightParams.z,N_HeightParams.z,N_HeightParams.z)))*asfloat(r0.wwww)+asfloat(asuint(-asfloat(r0.xxxx))))).x;
    r0.x = (asuint(asfloat(asuint(-asfloat(r0.yyyy)))*asfloat(r0.xxxx)+asfloat(asuint(float4(N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x,N_DistanceParams.x))))).x;
    r0.x = (asuint(max(asfloat(r0.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r0.y = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z,N_SceneFogParams.z)))+asfloat(asuint(float4(N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w,N_SceneFogParams.w))))).y;
    r0.xw = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.y,N_SceneFogParams.x))))).xw;
    r0.x = (asuint(exp2(asfloat(asuint(-asfloat(r0.xxxx)))))).x;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(asuint(-asfloat(r0.wwww))))).w;
    r0.w = (asuint(exp2(asfloat(r0.wwww)))).w;
    r1.xyz = (uint4(asint(asuint(float4(N_SceneFogMode.x,N_SceneFogMode.x,N_SceneFogMode.x,N_SceneFogMode.x)))==asint(uint4(0x00000001u,0x00000002u,0x00000003u,0x00000000u))) * 0xffffffffu).xyz;
    r0.w = ((r0.wwww&r1.zzzz)).w;
    r0.x = (NativeSelect(r1.yyyy,r0.xxxx,r0.wwww)).x;
    r0.x = (asuint(saturate(asfloat(NativeSelect(r1.xxxx,r0.yyyy,r0.xxxx))))).x;
    r0.x = (NativeSelect(r0.zzzz,uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u),r0.xxxx)).x;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzw)+asfloat(asuint(float4(N_FogColor.x,N_FogColor.y,N_FogColor.z,N_FogColor.w))))).xyzw;
    return asfloat(o0);
}
