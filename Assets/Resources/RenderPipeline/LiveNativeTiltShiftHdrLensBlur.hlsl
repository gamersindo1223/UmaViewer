// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_BlurArea;
float4 N_BlurSize;
float4 N_MainTex_TexelSize;
float4 N_Params;
Texture2D<float4> N_Blurred;
SamplerState samplerN_Blurred;
float4 N_Blurred_LiveST, N_Blurred_LiveTexel;
float4 NativeSample_N_Blurred(float2 uv, float bias, int explicitLod) {
    if (N_Blurred_LiveTexel.z > 0) uv = clamp(uv, N_Blurred_LiveTexel.xy * .5, 1 - N_Blurred_LiveTexel.xy * .5);
    if (N_Blurred_LiveST.x != 0 || N_Blurred_LiveST.y != 0) uv = uv * N_Blurred_LiveST.xy + N_Blurred_LiveST.zw;
    return explicitLod != 0 ? N_Blurred.SampleLevel(samplerN_Blurred, uv, bias) : N_Blurred.SampleBias(samplerN_Blurred, uv, bias);
}
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 NativeSample_N_MainTex(float2 uv, float bias, int explicitLod) {
    if (N_MainTex_LiveTexel.z > 0) uv = clamp(uv, N_MainTex_LiveTexel.xy * .5, 1 - N_MainTex_LiveTexel.xy * .5);
    if (N_MainTex_LiveST.x != 0 || N_MainTex_LiveST.y != 0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    return explicitLod != 0 ? N_MainTex.SampleLevel(samplerN_MainTex, uv, bias) : N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 1, vertex, 
// SHA256 c3db14dffa9d8d658d4a9286f22e8cf707522c015f4b1bd0214324a29507df40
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

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 3, fragment, 
// SHA256 4054bb2224c273f936be4e06218f3b34a15b5b22392dbd067407ccf67e56d893
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r0.x = (asuint(dot((asfloat(asuint(float4(N_Params.z,N_Params.w,N_Params.z,N_Params.z)))).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    o0.xyzw = (asuint(asfloat(asuint(abs(asfloat(r0.xxxx))))*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).xyzw;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 4, fragment, 
// SHA256 191bfc4fe0418adf6405860aa8deb18a3c1590af1be13b4c6f0583f77ad0231f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r0.xy = (asuint(asfloat(r0.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r0.x = (asuint(dot((asfloat(r0.xyxx)).xy,(asfloat(r0.xyxx)).xy).xxxx)).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    o0.xyzw = (asuint(asfloat(r0.xxxx)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u)))).xyzw;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 6, fragment, 
// SHA256 4a8500f6692ff5cf2f4f948d8848105d798f0ed5961b814231be4f4b62b21f2c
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
    const uint4 icb[28] = { uint4(0x3f1fe7c0u, 0x3f0b1a4cu, 0x3f53f141u, 0x00000000u), uint4(0xbe095bffu, 0xbf71e3a8u, 0x3f745048u, 0x00000000u), uint4(0x3ec6833cu, 0xbede978du, 0x3f1520b0u, 0x00000000u), uint4(0x3df8572au, 0xbe45729bu, 0x3e693f29u, 0x00000000u), uint4(0xbe50c5ebu, 0x3de400fcu, 0x3e6de00du, 0x00000000u), uint4(0x3f54c597u, 0xbe95989eu, 0x3f618937u, 0x00000000u), uint4(0x3ddc5825u, 0xbf14115eu, 0x3f169b7cu, 0x00000000u), uint4(0x3e90d1b7u, 0x3f4a5508u, 0x3f56e632u, 0x00000000u), uint4(0xbebb8130u, 0x3eca5269u, 0x3f09ec2du, 0x00000000u), uint4(0x3f418351u, 0x3e606b7bu, 0x3f497b74u, 0x00000000u), uint4(0xbf06ae7du, 0x3cc3760cu, 0x3f06d1e1u, 0x00000000u), uint4(0xbf61d53du, 0xbe7a9542u, 0x3f6a5c3eu, 0x00000000u), uint4(0xbefa4e7bu, 0xbe962b6bu, 0x3f11f2bbu, 0x00000000u), uint4(0x3ee15a08u, 0xbdaf4491u, 0x3ee59210u, 0x00000000u), uint4(0x3e58df7au, 0x3f0383cfu, 0x3f0e4064u, 0x00000000u), uint4(0x3d60956cu, 0x3f74fe9bu, 0x3f756580u, 0x00000000u), uint4(0xbf170ae5u, 0xbf3480c7u, 0x3f6b5c7du, 0x00000000u), uint4(0xbf4cf766u, 0x3e7c38b0u, 0x3f567232u, 0x00000000u), uint4(0xbe46e6dau, 0xbe3c6fbdu, 0x3e88feefu, 0x00000000u), uint4(0xbedf9336u, 0x3f447b89u, 0x3f620ee9u, 0x00000000u), uint4(0x3e5ddc1eu, 0x3ded9be5u, 0x3e7bab22u, 0x00000000u), uint4(0x3e20ba1fu, 0xbf5b22d1u, 0x3f5eca04u, 0x00000000u), uint4(0xbf421a0du, 0x3f1568c7u, 0x3f74f228u, 0x00000000u), uint4(0x3f7e2ac3u, 0xbcede54bu, 0x3f7e46f1u, 0x00000000u), uint4(0xbe63ad19u, 0xbf143deeu, 0x3f1ecb53u, 0x00000000u), uint4(0x3f0ceee1u, 0xbf2b7aa2u, 0x3f5df655u, 0x00000000u), uint4(0x3eedba0au, 0x3e8ff2e5u, 0x3f0af4f1u, 0x00000000u), uint4(0xbd93be23u, 0x3f1b04abu, 0x3f1c1d2au, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r1.x = (asuint(dot((asfloat(asuint(float4(N_Params.z,N_Params.w,N_Params.z,N_Params.z)))).xy,(asfloat(r1.xyxx)).xy).xxxx)).x;
    r1.x = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    r1.x = (asuint(min(asfloat(asuint(abs(asfloat(r1.xxxx)))),asfloat(asuint(float4(N_BlurSize.x,N_BlurSize.x,N_BlurSize.x,N_BlurSize.x)))))).x;
    r1.y = (uint4(asfloat(r1.xxxx)<asfloat(uint4(0x3c23d70au,0x3c23d70au,0x3c23d70au,0x3c23d70au))) * 0xffffffffu).y;
    if (any(r1.yyyy != 0u)) {
        o0.xyzw = (r0.xyzw).xyzw;
        return asfloat(o0);
    }
    r1.xy = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x))))).xy;
    r2.xyz = (r0.xyzx).xyz;
    r1.z = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).z;
    [loop] while (true) {
        r1.w = (uint4(asint(r1.zzzz)>=asint(uint4(0x0000001cu,0x0000001cu,0x0000001cu,0x0000001cu))) * 0xffffffffu).w;
        if (any(r1.wwww != 0u)) break;
        r3.xy = (asuint(asfloat(icb[asint(r1.z)+0].xyxx)*asfloat(r1.xyxx)+asfloat(v1.xyxx))).xy;
        r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.xyxx)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
        r1.z = ((r1.zzzz+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).z;
    }
    o0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3d0d3dcbu,0x3d0d3dcbu,0x3d0d3dcbu,0x00000000u)))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 7, fragment, 
// SHA256 77288f71d2396a78521a42e2aed514f948f1fe0a65fcd73e2368f18041880cd2
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS4(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    const uint4 icb[28] = { uint4(0x3f1fe7c0u, 0x3f0b1a4cu, 0x3f53f141u, 0x00000000u), uint4(0xbe095bffu, 0xbf71e3a8u, 0x3f745048u, 0x00000000u), uint4(0x3ec6833cu, 0xbede978du, 0x3f1520b0u, 0x00000000u), uint4(0x3df8572au, 0xbe45729bu, 0x3e693f29u, 0x00000000u), uint4(0xbe50c5ebu, 0x3de400fcu, 0x3e6de00du, 0x00000000u), uint4(0x3f54c597u, 0xbe95989eu, 0x3f618937u, 0x00000000u), uint4(0x3ddc5825u, 0xbf14115eu, 0x3f169b7cu, 0x00000000u), uint4(0x3e90d1b7u, 0x3f4a5508u, 0x3f56e632u, 0x00000000u), uint4(0xbebb8130u, 0x3eca5269u, 0x3f09ec2du, 0x00000000u), uint4(0x3f418351u, 0x3e606b7bu, 0x3f497b74u, 0x00000000u), uint4(0xbf06ae7du, 0x3cc3760cu, 0x3f06d1e1u, 0x00000000u), uint4(0xbf61d53du, 0xbe7a9542u, 0x3f6a5c3eu, 0x00000000u), uint4(0xbefa4e7bu, 0xbe962b6bu, 0x3f11f2bbu, 0x00000000u), uint4(0x3ee15a08u, 0xbdaf4491u, 0x3ee59210u, 0x00000000u), uint4(0x3e58df7au, 0x3f0383cfu, 0x3f0e4064u, 0x00000000u), uint4(0x3d60956cu, 0x3f74fe9bu, 0x3f756580u, 0x00000000u), uint4(0xbf170ae5u, 0xbf3480c7u, 0x3f6b5c7du, 0x00000000u), uint4(0xbf4cf766u, 0x3e7c38b0u, 0x3f567232u, 0x00000000u), uint4(0xbe46e6dau, 0xbe3c6fbdu, 0x3e88feefu, 0x00000000u), uint4(0xbedf9336u, 0x3f447b89u, 0x3f620ee9u, 0x00000000u), uint4(0x3e5ddc1eu, 0x3ded9be5u, 0x3e7bab22u, 0x00000000u), uint4(0x3e20ba1fu, 0xbf5b22d1u, 0x3f5eca04u, 0x00000000u), uint4(0xbf421a0du, 0x3f1568c7u, 0x3f74f228u, 0x00000000u), uint4(0x3f7e2ac3u, 0xbcede54bu, 0x3f7e46f1u, 0x00000000u), uint4(0xbe63ad19u, 0xbf143deeu, 0x3f1ecb53u, 0x00000000u), uint4(0x3f0ceee1u, 0xbf2b7aa2u, 0x3f5df655u, 0x00000000u), uint4(0x3eedba0au, 0x3e8ff2e5u, 0x3f0af4f1u, 0x00000000u), uint4(0xbd93be23u, 0x3f1b04abu, 0x3f1c1d2au, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r1.x = (asuint(dot((asfloat(r1.xyxx)).xy,(asfloat(r1.xyxx)).xy).xxxx)).x;
    r1.x = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.x = (asuint(min(asfloat(r1.xxxx),asfloat(asuint(float4(N_BlurSize.x,N_BlurSize.x,N_BlurSize.x,N_BlurSize.x)))))).x;
    r1.y = (uint4(asfloat(r1.xxxx)<asfloat(uint4(0x3c23d70au,0x3c23d70au,0x3c23d70au,0x3c23d70au))) * 0xffffffffu).y;
    if (any(r1.yyyy != 0u)) {
        o0.xyzw = (r0.xyzw).xyzw;
        return asfloat(o0);
    }
    r1.xy = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x))))).xy;
    r2.xyz = (r0.xyzx).xyz;
    r1.z = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).z;
    [loop] while (true) {
        r1.w = (uint4(asint(r1.zzzz)>=asint(uint4(0x0000001cu,0x0000001cu,0x0000001cu,0x0000001cu))) * 0xffffffffu).w;
        if (any(r1.wwww != 0u)) break;
        r3.xy = (asuint(asfloat(icb[asint(r1.z)+0].xyxx)*asfloat(r1.xyxx)+asfloat(v1.xyxx))).xy;
        r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.xyxx)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
        r1.z = ((r1.zzzz+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).z;
    }
    o0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3d0d3dcbu,0x3d0d3dcbu,0x3d0d3dcbu,0x00000000u)))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 8, fragment, 
// SHA256 ae48511a7a368380f1bb8ffd69389a3b5ec65acb68cf8d36561514dcff21927f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 r4 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    const uint4 icb[28] = { uint4(0x3f1fe7c0u, 0x3f0b1a4cu, 0x3f53f141u, 0x00000000u), uint4(0xbe095bffu, 0xbf71e3a8u, 0x3f745048u, 0x00000000u), uint4(0x3ec6833cu, 0xbede978du, 0x3f1520b0u, 0x00000000u), uint4(0x3df8572au, 0xbe45729bu, 0x3e693f29u, 0x00000000u), uint4(0xbe50c5ebu, 0x3de400fcu, 0x3e6de00du, 0x00000000u), uint4(0x3f54c597u, 0xbe95989eu, 0x3f618937u, 0x00000000u), uint4(0x3ddc5825u, 0xbf14115eu, 0x3f169b7cu, 0x00000000u), uint4(0x3e90d1b7u, 0x3f4a5508u, 0x3f56e632u, 0x00000000u), uint4(0xbebb8130u, 0x3eca5269u, 0x3f09ec2du, 0x00000000u), uint4(0x3f418351u, 0x3e606b7bu, 0x3f497b74u, 0x00000000u), uint4(0xbf06ae7du, 0x3cc3760cu, 0x3f06d1e1u, 0x00000000u), uint4(0xbf61d53du, 0xbe7a9542u, 0x3f6a5c3eu, 0x00000000u), uint4(0xbefa4e7bu, 0xbe962b6bu, 0x3f11f2bbu, 0x00000000u), uint4(0x3ee15a08u, 0xbdaf4491u, 0x3ee59210u, 0x00000000u), uint4(0x3e58df7au, 0x3f0383cfu, 0x3f0e4064u, 0x00000000u), uint4(0x3d60956cu, 0x3f74fe9bu, 0x3f756580u, 0x00000000u), uint4(0xbf170ae5u, 0xbf3480c7u, 0x3f6b5c7du, 0x00000000u), uint4(0xbf4cf766u, 0x3e7c38b0u, 0x3f567232u, 0x00000000u), uint4(0xbe46e6dau, 0xbe3c6fbdu, 0x3e88feefu, 0x00000000u), uint4(0xbedf9336u, 0x3f447b89u, 0x3f620ee9u, 0x00000000u), uint4(0x3e5ddc1eu, 0x3ded9be5u, 0x3e7bab22u, 0x00000000u), uint4(0x3e20ba1fu, 0xbf5b22d1u, 0x3f5eca04u, 0x00000000u), uint4(0xbf421a0du, 0x3f1568c7u, 0x3f74f228u, 0x00000000u), uint4(0x3f7e2ac3u, 0xbcede54bu, 0x3f7e46f1u, 0x00000000u), uint4(0xbe63ad19u, 0xbf143deeu, 0x3f1ecb53u, 0x00000000u), uint4(0x3f0ceee1u, 0xbf2b7aa2u, 0x3f5df655u, 0x00000000u), uint4(0x3eedba0au, 0x3e8ff2e5u, 0x3f0af4f1u, 0x00000000u), uint4(0xbd93be23u, 0x3f1b04abu, 0x3f1c1d2au, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r1.x = (asuint(dot((asfloat(asuint(float4(N_Params.z,N_Params.w,N_Params.z,N_Params.z)))).xy,(asfloat(r1.xyxx)).xy).xxxx)).x;
    r1.x = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    r1.x = (asuint(min(asfloat(asuint(abs(asfloat(r1.xxxx)))),asfloat(asuint(float4(N_BlurSize.x,N_BlurSize.x,N_BlurSize.x,N_BlurSize.x)))))).x;
    r1.w = (uint4(asfloat(r1.xxxx)<asfloat(uint4(0x3c23d70au,0x3c23d70au,0x3c23d70au,0x3c23d70au))) * 0xffffffffu).w;
    if (any(r1.wwww != 0u)) {
        o0.xyzw = (r0.xyzw).xyzw;
        return asfloat(o0);
    }
    r1.yz = (uint4(0x00000000u,0x3f800000u,0xbf800000u,0x00000000u)).yz;
    r2.xyzw = (asuint(asfloat(r1.yyxx)*asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y))))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xxzz)*asfloat(r2.xyzw))).xyzw;
    r2.xyz = (r0.xyzx).xyz;
    r2.w = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).w;
    [loop] while (true) {
        r3.x = (uint4(asint(r2.wwww)>=asint(uint4(0x0000001cu,0x0000001cu,0x0000001cu,0x0000001cu))) * 0xffffffffu).x;
        if (any(r3.xxxx != 0u)) break;
        r3.xyzw = (asuint(asfloat(icb[asint(r2.w)+0].xyxy)*asfloat(r1.xyzw)+asfloat(v1.xyxy))).xyzw;
        r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.xyxx)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.zwzz)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r4.xyzx))).xyz;
        r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
        r2.w = ((r2.wwww+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).w;
    }
    o0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3c8fb824u,0x3c8fb824u,0x3c8fb824u,0x00000000u)))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 9, fragment, 
// SHA256 af0fd46530d74be00abdbe0f00fd2b20f6ae5e3c368a6947cf0e25768319e871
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
    const uint4 icb[28] = { uint4(0x3f1fe7c0u, 0x3f0b1a4cu, 0x3f53f141u, 0x00000000u), uint4(0xbe095bffu, 0xbf71e3a8u, 0x3f745048u, 0x00000000u), uint4(0x3ec6833cu, 0xbede978du, 0x3f1520b0u, 0x00000000u), uint4(0x3df8572au, 0xbe45729bu, 0x3e693f29u, 0x00000000u), uint4(0xbe50c5ebu, 0x3de400fcu, 0x3e6de00du, 0x00000000u), uint4(0x3f54c597u, 0xbe95989eu, 0x3f618937u, 0x00000000u), uint4(0x3ddc5825u, 0xbf14115eu, 0x3f169b7cu, 0x00000000u), uint4(0x3e90d1b7u, 0x3f4a5508u, 0x3f56e632u, 0x00000000u), uint4(0xbebb8130u, 0x3eca5269u, 0x3f09ec2du, 0x00000000u), uint4(0x3f418351u, 0x3e606b7bu, 0x3f497b74u, 0x00000000u), uint4(0xbf06ae7du, 0x3cc3760cu, 0x3f06d1e1u, 0x00000000u), uint4(0xbf61d53du, 0xbe7a9542u, 0x3f6a5c3eu, 0x00000000u), uint4(0xbefa4e7bu, 0xbe962b6bu, 0x3f11f2bbu, 0x00000000u), uint4(0x3ee15a08u, 0xbdaf4491u, 0x3ee59210u, 0x00000000u), uint4(0x3e58df7au, 0x3f0383cfu, 0x3f0e4064u, 0x00000000u), uint4(0x3d60956cu, 0x3f74fe9bu, 0x3f756580u, 0x00000000u), uint4(0xbf170ae5u, 0xbf3480c7u, 0x3f6b5c7du, 0x00000000u), uint4(0xbf4cf766u, 0x3e7c38b0u, 0x3f567232u, 0x00000000u), uint4(0xbe46e6dau, 0xbe3c6fbdu, 0x3e88feefu, 0x00000000u), uint4(0xbedf9336u, 0x3f447b89u, 0x3f620ee9u, 0x00000000u), uint4(0x3e5ddc1eu, 0x3ded9be5u, 0x3e7bab22u, 0x00000000u), uint4(0x3e20ba1fu, 0xbf5b22d1u, 0x3f5eca04u, 0x00000000u), uint4(0xbf421a0du, 0x3f1568c7u, 0x3f74f228u, 0x00000000u), uint4(0x3f7e2ac3u, 0xbcede54bu, 0x3f7e46f1u, 0x00000000u), uint4(0xbe63ad19u, 0xbf143deeu, 0x3f1ecb53u, 0x00000000u), uint4(0x3f0ceee1u, 0xbf2b7aa2u, 0x3f5df655u, 0x00000000u), uint4(0x3eedba0au, 0x3e8ff2e5u, 0x3f0af4f1u, 0x00000000u), uint4(0xbd93be23u, 0x3f1b04abu, 0x3f1c1d2au, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xy = (asuint(asfloat(v1.xyxx)*asfloat(uint4(0x40000000u,0x40000000u,0x00000000u,0x00000000u))+asfloat(asuint(float4(N_Params.x,N_Params.y,N_Params.x,N_Params.x))))).xy;
    r1.xy = (asuint(asfloat(r1.xyxx)+asfloat(uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u)))).xy;
    r1.x = (asuint(dot((asfloat(r1.xyxx)).xy,(asfloat(r1.xyxx)).xy).xxxx)).x;
    r1.x = (asuint(asfloat(r1.xxxx)*asfloat(asuint(float4(N_BlurArea.x,N_BlurArea.x,N_BlurArea.x,N_BlurArea.x))))).x;
    r1.x = (asuint(max(asfloat(r1.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
    r1.x = (asuint(min(asfloat(r1.xxxx),asfloat(asuint(float4(N_BlurSize.x,N_BlurSize.x,N_BlurSize.x,N_BlurSize.x)))))).x;
    r1.x = (uint4(asfloat(r1.xxxx)<asfloat(uint4(0x3c23d70au,0x3c23d70au,0x3c23d70au,0x3c23d70au))) * 0xffffffffu).x;
    if (any(r1.xxxx != 0u)) {
        o0.xyzw = (r0.xyzw).xyzw;
        return asfloat(o0);
    }
    r1.xyzw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x40000000u,0x40000000u,0xc0000000u,0xc0000000u)))).xyzw;
    r2.xyz = (r0.xyzx).xyz;
    r2.w = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).w;
    [loop] while (true) {
        r3.x = (uint4(asint(r2.wwww)>=asint(uint4(0x0000001cu,0x0000001cu,0x0000001cu,0x0000001cu))) * 0xffffffffu).x;
        if (any(r3.xxxx != 0u)) break;
        r3.xyzw = (asuint(asfloat(icb[asint(r2.w)+0].xyxy)*asfloat(r1.xyzw)+asfloat(v1.xyxy))).xyzw;
        r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.xyxx)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r3.zwzz)).xy, asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).x, 1).xyzw)).xyzw;
        r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r4.xyzx))).xyz;
        r2.xyz = (asuint(asfloat(r2.xyzx)+asfloat(r3.xyzx))).xyz;
        r2.w = ((r2.wwww+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).w;
    }
    o0.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3c8fb824u,0x3c8fb824u,0x3c8fb824u,0x00000000u)))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Cygames/ImageEffects/TiltShiftHdrLensBlur blob 11, fragment, 
// SHA256 a84c873c9d38ab3ec5a50078a688ef252858dca1a05c656637c26f85f572c804
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS7(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    o0.xyzw = (asuint(NativeSample_N_Blurred((asfloat(v1.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    return asfloat(o0);
}
