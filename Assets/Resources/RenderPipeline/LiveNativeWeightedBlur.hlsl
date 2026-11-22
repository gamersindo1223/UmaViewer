// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_Aspect;
float4 N_GlobalMipBias;
float4 N_MainTex_TexelSize;
float4 N_MaxCoC;
float4 N_Parameter;
float4 N_offsets;
Texture2D<float4> N_EmissiveTex;
SamplerState samplerN_EmissiveTex;
float4 N_EmissiveTex_LiveST, N_EmissiveTex_LiveTexel;
float4 NativeSample_N_EmissiveTex(float2 uv, float bias, int explicitLod) {
    if (N_EmissiveTex_LiveTexel.z > 0) uv = clamp(uv, N_EmissiveTex_LiveTexel.xy * .5, 1 - N_EmissiveTex_LiveTexel.xy * .5);
    if (N_EmissiveTex_LiveST.x != 0 || N_EmissiveTex_LiveST.y != 0) uv = uv * N_EmissiveTex_LiveST.xy + N_EmissiveTex_LiveST.zw;
    return explicitLod != 0 ? N_EmissiveTex.SampleLevel(samplerN_EmissiveTex, uv, bias) : N_EmissiveTex.SampleBias(samplerN_EmissiveTex, uv, bias);
}
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 NativeSample_N_MainTex(float2 uv, float bias, int explicitLod) {
    if (N_MainTex_LiveTexel.z > 0) uv = clamp(uv, N_MainTex_LiveTexel.xy * .5, 1 - N_MainTex_LiveTexel.xy * .5);
    if (N_MainTex_LiveST.x != 0 || N_MainTex_LiveST.y != 0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    return explicitLod != 0 ? N_MainTex.SampleLevel(samplerN_MainTex, uv, bias) : N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
}
Texture2D<float4> N_MaskTex;
SamplerState samplerN_MaskTex;
float4 N_MaskTex_LiveST, N_MaskTex_LiveTexel;
float4 NativeSample_N_MaskTex(float2 uv, float bias, int explicitLod) {
    if (N_MaskTex_LiveTexel.z > 0) uv = clamp(uv, N_MaskTex_LiveTexel.xy * .5, 1 - N_MaskTex_LiveTexel.xy * .5);
    if (N_MaskTex_LiveST.x != 0 || N_MaskTex_LiveST.y != 0) uv = uv * N_MaskTex_LiveST.xy + N_MaskTex_LiveST.zw;
    return explicitLod != 0 ? N_MaskTex.SampleLevel(samplerN_MaskTex, uv, bias) : N_MaskTex.SampleBias(samplerN_MaskTex, uv, bias);
}

// Gallop/ImageEffects/WeightedBlur blob 1, vertex, 
// SHA256 48d08c0ed1cc20d515806e00f621866076011a05d4c9402e5a1d5dde6ecd229c
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS0(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 o2 = 0;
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
    o2.xyzw = (asuint(asfloat(asuint(float4(N_offsets.x,N_offsets.y,N_offsets.x,N_offsets.y)))*asfloat(uint4(0x3f800000u,0x3f800000u,0xbf800000u,0xbf800000u))+asfloat(v1.xyxy))).xyzw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    return output;
}

// Gallop/ImageEffects/WeightedBlur blob 3, fragment, 
// SHA256 45a54121239fb47fec982d087afed491e7503406a1c6c53771097edf7dd89f3e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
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
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r1.w = (asuint(asfloat(r0.wwww)+asfloat(uint4(0x3727c5acu,0x3727c5acu,0x3727c5acu,0x3727c5acu)))).w;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_offsets.x,N_offsets.y,N_offsets.x,N_offsets.y)))*asfloat(uint4(0x3fc00000u,0x00000000u,0xbfc00000u,0x00000000u)))).xyzw;
    r3.xyzw = (r1.xyzw).xyzw;
    r4.x = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).x;
    [loop] while (true) {
        r4.y = (uint4(asint(r4.xxxx)>=asint(uint4(0x00000003u,0x00000003u,0x00000003u,0x00000003u))) * 0xffffffffu).y;
        if (any(r4.yyyy != 0u)) break;
        r4.y = (asuint(float4(asint(r4.xxxx)))).y;
        r5.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(r4.yyyy)+asfloat(v2.xyzw))).xyzw;
        r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r5.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r4.yzw = (asuint(asfloat(r5.wwww)*asfloat(r5.xxyz))).yzw;
        r4.yzw = (asuint(asfloat(r6.xxyz)*asfloat(r6.wwww)+asfloat(r4.yyzw))).yzw;
        r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r4.yzwy))).xyz;
        r4.y = (asuint(asfloat(r5.wwww)+asfloat(r6.wwww))).y;
        r3.w = (asuint(asfloat(r3.wwww)+asfloat(r4.yyyy))).w;
        r4.x = ((r4.xxxx+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).x;
    }
    r1.xyz = (asuint(asfloat(r3.xyzx)/asfloat(r3.wwww))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/WeightedBlur blob 4, fragment, 
// SHA256 55175e17aafc5d9aaa1d5f863e48c1f3563c25dd7227f016ce0c431c9505619d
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
    uint4 r6 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r1.w = (asuint(asfloat(r0.wwww)+asfloat(uint4(0x3727c5acu,0x3727c5acu,0x3727c5acu,0x3727c5acu)))).w;
    r2.xyzw = (asuint(asfloat(asuint(float4(N_offsets.x,N_offsets.y,N_offsets.x,N_offsets.y)))*asfloat(uint4(0x3fc00000u,0x00000000u,0xbfc00000u,0x00000000u)))).xyzw;
    r3.xyzw = (r1.xyzw).xyzw;
    r4.x = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).x;
    [loop] while (true) {
        r4.y = (uint4(asint(r4.xxxx)>=asint(uint4(0x00000003u,0x00000003u,0x00000003u,0x00000003u))) * 0xffffffffu).y;
        if (any(r4.yyyy != 0u)) break;
        r4.y = (asuint(float4(asint(r4.xxxx)))).y;
        r5.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(r4.yyyy)+asfloat(v2.xyzw))).xyzw;
        r6.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r5.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r4.yzw = (asuint(asfloat(r5.wwww)*asfloat(r5.xxyz))).yzw;
        r4.yzw = (asuint(asfloat(r6.xxyz)*asfloat(r6.wwww)+asfloat(r4.yyzw))).yzw;
        r3.xyz = (asuint(asfloat(r3.xyzx)+asfloat(r4.yzwy))).xyz;
        r4.y = (asuint(asfloat(r5.wwww)+asfloat(r6.wwww))).y;
        r3.w = (asuint(asfloat(r3.wwww)+asfloat(r4.yyyy))).w;
        r4.x = ((r4.xxxx+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).x;
    }
    r1.xyz = (asuint(asfloat(r3.xyzx)/asfloat(r3.wwww))).xyz;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (r0.wwww).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/WeightedBlur blob 6, fragment, 
// SHA256 412e98a83790b68819b3602963d8d4cf27ab69d0b28aaa809b81767e7121131e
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
    const uint4 icb[22] = { uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f088889u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3eaa4119u, 0x3ed57dfcu, 0x00000000u, 0x00000000u), uint4(0xbdf30d5fu, 0x3f051c34u, 0x00000000u, 0x00000000u), uint4(0xbef6064au, 0x3e6cf55bu, 0x00000000u, 0x00000000u), uint4(0xbef6064au, 0xbe6cf559u, 0x00000000u, 0x00000000u), uint4(0xbdf30d42u, 0xbf051c35u, 0x00000000u, 0x00000000u), uint4(0x3eaa4117u, 0xbed57dffu, 0x00000000u, 0x00000000u), uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f66a5e5u, 0x3ede2603u, 0x00000000u, 0x00000000u), uint4(0x3f1f9d07u, 0x3f48261cu, 0x00000000u, 0x00000000u), uint4(0x3e63dc8au, 0x3f7994e0u, 0x00000000u, 0x00000000u), uint4(0xbe63dc88u, 0x3f7994e0u, 0x00000000u, 0x00000000u), uint4(0xbf1f9d0au, 0x3f48261au, 0x00000000u, 0x00000000u), uint4(0xbf66a5e5u, 0x3ede2605u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0xbf66a5e5u, 0xbede2603u, 0x00000000u, 0x00000000u), uint4(0xbf1f9d04u, 0xbf48261eu, 0x00000000u, 0x00000000u), uint4(0xbe63dc6du, 0xbf7994e2u, 0x00000000u, 0x00000000u), uint4(0x3e63dcadu, 0xbf7994deu, 0x00000000u, 0x00000000u), uint4(0x3f1f9d05u, 0xbf48261eu, 0x00000000u, 0x00000000u), uint4(0x3f66a5e5u, 0xbede2603u, 0x00000000u, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.x = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))+asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y))))).x;
    r1.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    r2.xyzw = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).xyzw;
    r3.xyzw = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).xyzw;
    r0.y = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).y;
    [loop] while (true) {
        r0.z = (uint4(asint(r0.yyyy)>=asint(uint4(0x00000016u,0x00000016u,0x00000016u,0x00000016u))) * 0xffffffffu).z;
        if (any(r0.zzzz != 0u)) break;
        r4.yz = (asuint(asfloat(asuint(float4(N_MaxCoC.x,N_MaxCoC.x,N_MaxCoC.x,N_MaxCoC.x)))*asfloat(icb[asint(r0.y)+0].xxyx))).yz;
        r0.z = (asuint(dot((asfloat(r4.yzyy)).xy,(asfloat(r4.yzyy)).xy).xxxx)).z;
        r0.z = (asuint(sqrt(asfloat(r0.zzzz)))).z;
        r4.x = (asuint(asfloat(r4.yyyy)*asfloat(asuint(float4(N_Aspect.x,N_Aspect.x,N_Aspect.x,N_Aspect.x))))).x;
        r4.xy = (asuint(asfloat(r4.xzxx)+asfloat(v1.xyxx))).xy;
        r4.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r4.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r5.x = (asuint(min(asfloat(r0.wwww),asfloat(r4.wwww)))).x;
        r5.x = (asuint(max(asfloat(r5.xxxx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).x;
        r5.x = (asuint(asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(r5.xxxx))).x;
        r5.x = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x40000000u))+asfloat(r5.xxxx))).x;
        r5.x = (asuint(saturate(asfloat(asuint(asfloat(r5.xxxx)/asfloat(r0.xxxx)))))).x;
        r0.z = (asuint(asfloat(asuint(-asfloat(r0.zzzz)))+asfloat(asuint(-asfloat(r4.wwww))))).z;
        r0.z = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))*asfloat(uint4(0x40000000u,0x40000000u,0x40000000u,0x40000000u))+asfloat(r0.zzzz))).z;
        r0.z = (asuint(saturate(asfloat(asuint(asfloat(r0.zzzz)/asfloat(r0.xxxx)))))).z;
        r4.w = (uint4(asfloat(asuint(-asfloat(r4.wwww)))>=asfloat(asuint(float4(N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y,N_MainTex_TexelSize.y)))) * 0xffffffffu).w;
        r4.w = ((r4.wwww&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).w;
        r0.z = (asuint(asfloat(r0.zzzz)*asfloat(r4.wwww))).z;
        r1.xyz = (r4.xyzx).xyz;
        r2.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(r5.xxxx)+asfloat(r2.xyzw))).xyzw;
        r3.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(r0.zzzz)+asfloat(r3.xyzw))).xyzw;
        r0.y = ((r0.yyyy+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).y;
    }
    r0.x = (uint4(asfloat(r2.wwww)==asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).x;
    r0.x = ((r0.xxxx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).x;
    r0.x = (asuint(asfloat(r0.xxxx)+asfloat(r2.wwww))).x;
    r0.xyz = (asuint(asfloat(r2.xyzx)/asfloat(r0.xxxx))).xyz;
    r0.w = (uint4(asfloat(r3.wwww)==asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))) * 0xffffffffu).w;
    r0.w = ((r0.wwww&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))).w;
    r0.w = (asuint(asfloat(r0.wwww)+asfloat(r3.wwww))).w;
    r1.xyz = (asuint(asfloat(r3.xyzx)/asfloat(r0.wwww))).xyz;
    r0.w = (asuint(asfloat(r3.wwww)*asfloat(uint4(0x3e123a13u,0x3e123a13u,0x3e123a13u,0x3e123a13u)))).w;
    r0.w = (asuint(min(asfloat(r0.wwww),asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u))))).w;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    o0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/WeightedBlur blob 8, vertex, 
// SHA256 4204bd5dbc910187dd9e531a52157cdd33ddedc7a5c58fc86d8c44bae124386b
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS4(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 o2 = 0;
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
    o1.xy = (asuint(asfloat(v1.xyxx)+asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x))))).xy;
    o1.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xbf000000u,0x3f000000u))+asfloat(v1.xxxy))).zw;
    o2.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0x3f000000u,0xbf000000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o2.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xbf000000u,0xbf000000u))+asfloat(v1.xxxy))).zw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    return output;
}

// Gallop/ImageEffects/WeightedBlur blob 9, fragment, 
// SHA256 369dc232e3de963a77e0447fac3a3174e2ee90e923073117bb7307e5852c7a9a
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r1.wwww)*asfloat(r1.xxxx))).y;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.y = (asuint(asfloat(r1.xxxx)*asfloat(r1.wwww)+asfloat(r0.yyyy))).y;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(r0.wwww)+asfloat(r0.yyyy))).x;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.x = (asuint(asfloat(r2.xxxx)*asfloat(r2.wwww)+asfloat(r0.xxxx))).x;
    r0.x = (asuint(asfloat(r0.xxxx)*asfloat(uint4(0x3e800000u,0x3e800000u,0x3e800000u,0x3e800000u)))).x;
    r0.y = (asuint(asfloat(asuint(-asfloat(r0.xxxx)))*asfloat(r0.xxxx)+asfloat(r0.xxxx))).y;
    r0.x = (asuint(asfloat(asuint(-asfloat(r0.yyyy)))*asfloat(asuint(-asfloat(asuint(float4(N_Parameter.x,N_Parameter.x,N_Parameter.x,N_Parameter.x)))))+asfloat(r0.xxxx))).x;
    r0.xyz = (asuint(asfloat(r0.xxxx)*asfloat(r1.xyzx)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.y,N_Parameter.y,N_Parameter.y,N_Parameter.y))))))).xyz;
    o0.w = (r1.wwww).w;
    r0.xyz = (asuint(max(asfloat(r0.xyzx),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyz;
    o0.xyz = (asuint(asfloat(r0.xyzx)*asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffects/WeightedBlur blob 10, fragment, 
// SHA256 fae6159212a2048b5f3d47732ac7bb5dd87abf963cfdfe03f4ba3b6c8a22f4e0
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS6(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    const uint4 icb[22] = { uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f088889u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3eaa4119u, 0x3ed57dfcu, 0x00000000u, 0x00000000u), uint4(0xbdf30d5fu, 0x3f051c34u, 0x00000000u, 0x00000000u), uint4(0xbef6064au, 0x3e6cf55bu, 0x00000000u, 0x00000000u), uint4(0xbef6064au, 0xbe6cf559u, 0x00000000u, 0x00000000u), uint4(0xbdf30d42u, 0xbf051c35u, 0x00000000u, 0x00000000u), uint4(0x3eaa4117u, 0xbed57dffu, 0x00000000u, 0x00000000u), uint4(0x3f800000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0x3f66a5e5u, 0x3ede2603u, 0x00000000u, 0x00000000u), uint4(0x3f1f9d07u, 0x3f48261cu, 0x00000000u, 0x00000000u), uint4(0x3e63dc8au, 0x3f7994e0u, 0x00000000u, 0x00000000u), uint4(0xbe63dc88u, 0x3f7994e0u, 0x00000000u, 0x00000000u), uint4(0xbf1f9d0au, 0x3f48261au, 0x00000000u, 0x00000000u), uint4(0xbf66a5e5u, 0x3ede2605u, 0x00000000u, 0x00000000u), uint4(0xbf800000u, 0x00000000u, 0x00000000u, 0x00000000u), uint4(0xbf66a5e5u, 0xbede2603u, 0x00000000u, 0x00000000u), uint4(0xbf1f9d04u, 0xbf48261eu, 0x00000000u, 0x00000000u), uint4(0xbe63dc6du, 0xbf7994e2u, 0x00000000u, 0x00000000u), uint4(0x3e63dcadu, 0xbf7994deu, 0x00000000u, 0x00000000u), uint4(0x3f1f9d05u, 0xbf48261eu, 0x00000000u, 0x00000000u), uint4(0x3f66a5e5u, 0xbede2603u, 0x00000000u, 0x00000000u) };
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r0.xyzx))).xyz;
    r1.xyz = (r0.xyzx).xyz;
    r0.w = (uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u)).w;
    [loop] while (true) {
        r1.w = (uint4(asint(r0.wwww)>=asint(uint4(0x00000016u,0x00000016u,0x00000016u,0x00000016u))) * 0xffffffffu).w;
        if (any(r1.wwww != 0u)) break;
        r2.yz = (asuint(asfloat(asuint(float4(N_MaxCoC.x,N_MaxCoC.x,N_MaxCoC.x,N_MaxCoC.x)))*asfloat(icb[asint(r0.w)+0].xxyx))).yz;
        r2.x = (asuint(asfloat(r2.yyyy)*asfloat(asuint(float4(N_Aspect.x,N_Aspect.x,N_Aspect.x,N_Aspect.x))))).x;
        r2.xy = (asuint(asfloat(r2.xzxx)+asfloat(v1.xyxx))).xy;
        r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(r2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
        r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(r2.wwww)+asfloat(r1.xyzx))).xyz;
        r0.w = ((r0.wwww+uint4(0x00000001u,0x00000001u,0x00000001u,0x00000001u))).w;
    }
    o0.xyz = (r1.xyzx).xyz;
    o0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    return asfloat(o0);
}

// Gallop/ImageEffects/WeightedBlur blob 11, fragment, 
// SHA256 f5ea16338946a40194cf680680da0663a561db7aec71b38d1f30720896b1baff
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS7(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_EmissiveTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_MaskTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    o0.xyz = (asuint(asfloat(r1.xyzx)*asfloat(r2.wwww)+asfloat(r0.xyzx))).xyz;
    o0.w = (uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)).w;
    return asfloat(o0);
}
