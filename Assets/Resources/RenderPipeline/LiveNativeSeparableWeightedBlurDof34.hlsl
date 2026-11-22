// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_offsets;
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 NativeSample_N_MainTex(float2 uv, float bias, int explicitLod) {
    if (N_MainTex_LiveTexel.z > 0) uv = clamp(uv, N_MainTex_LiveTexel.xy * .5, 1 - N_MainTex_LiveTexel.xy * .5);
    if (N_MainTex_LiveST.x != 0 || N_MainTex_LiveST.y != 0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    return explicitLod != 0 ? N_MainTex.SampleLevel(samplerN_MainTex, uv, bias) : N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
}
Texture2D<float4> N_TapHigh;
SamplerState samplerN_TapHigh;
float4 N_TapHigh_LiveST, N_TapHigh_LiveTexel;
float4 NativeSample_N_TapHigh(float2 uv, float bias, int explicitLod) {
    if (N_TapHigh_LiveTexel.z > 0) uv = clamp(uv, N_TapHigh_LiveTexel.xy * .5, 1 - N_TapHigh_LiveTexel.xy * .5);
    if (N_TapHigh_LiveST.x != 0 || N_TapHigh_LiveST.y != 0) uv = uv * N_TapHigh_LiveST.xy + N_TapHigh_LiveST.zw;
    return explicitLod != 0 ? N_TapHigh.SampleLevel(samplerN_TapHigh, uv, bias) : N_TapHigh.SampleBias(samplerN_TapHigh, uv, bias);
}
Texture2D<float4> N_TapLow;
SamplerState samplerN_TapLow;
float4 N_TapLow_LiveST, N_TapLow_LiveTexel;
float4 NativeSample_N_TapLow(float2 uv, float bias, int explicitLod) {
    if (N_TapLow_LiveTexel.z > 0) uv = clamp(uv, N_TapLow_LiveTexel.xy * .5, 1 - N_TapLow_LiveTexel.xy * .5);
    if (N_TapLow_LiveST.x != 0 || N_TapLow_LiveST.y != 0) uv = uv * N_TapLow_LiveST.xy + N_TapLow_LiveST.zw;
    return explicitLod != 0 ? N_TapLow.SampleLevel(samplerN_TapLow, uv, bias) : N_TapLow.SampleBias(samplerN_TapLow, uv, bias);
}
Texture2D<float4> N_TapMedium;
SamplerState samplerN_TapMedium;
float4 N_TapMedium_LiveST, N_TapMedium_LiveTexel;
float4 NativeSample_N_TapMedium(float2 uv, float bias, int explicitLod) {
    if (N_TapMedium_LiveTexel.z > 0) uv = clamp(uv, N_TapMedium_LiveTexel.xy * .5, 1 - N_TapMedium_LiveTexel.xy * .5);
    if (N_TapMedium_LiveST.x != 0 || N_TapMedium_LiveST.y != 0) uv = uv * N_TapMedium_LiveST.xy + N_TapMedium_LiveST.zw;
    return explicitLod != 0 ? N_TapMedium.SampleLevel(samplerN_TapMedium, uv, bias) : N_TapMedium.SampleBias(samplerN_TapMedium, uv, bias);
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 1, vertex, 
// SHA256 c18a5e2cb3d5535fe4bb5ab725b20ba1a5608d370a3ae38035674200c3604e3d
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS0(uint vertexID : SV_VertexID)
{
    uint4 o0 = 0;
    uint4 o1 = 0;
    uint4 o2 = 0;
    uint4 o3 = 0;
    uint4 o4 = 0;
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
    o3.xyzw = (asuint(asfloat(asuint(float4(N_offsets.x,N_offsets.y,N_offsets.x,N_offsets.y)))*asfloat(uint4(0x40000000u,0x40000000u,0xc0000000u,0xc0000000u))+asfloat(v1.xyxy))).xyzw;
    o4.xyzw = (asuint(asfloat(asuint(float4(N_offsets.x,N_offsets.y,N_offsets.x,N_offsets.y)))*asfloat(uint4(0x40400000u,0x40400000u,0xc0400000u,0xc0400000u))+asfloat(v1.xyxy))).xyzw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    output.reg3 = asfloat(o3);
    output.reg4 = asfloat(o4);
    return output;
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 3, fragment, 
// SHA256 79e18fb92141ad6f5137fc8fe6ebced3e5577d9c7d4e1ae9ecba8b232315333e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS1(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, 0.0, 0).xwyz)).xyzw;
    r1.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r0.xzwx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.x = (r2.wwww).x;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3fa00000u,0x3fa00000u,0x3fa00000u,0x00000000u)))).xyz;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r3.wwww)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(uint4(0x3fa00000u,0x3fa00000u,0x3fa00000u,0x00000000u))+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.z = (r2.wwww).z;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3fc00000u,0x3fc00000u,0x3fc00000u,0x00000000u))+asfloat(r1.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.w = (r2.wwww).w;
    r0.x = (asuint(dot((asfloat(uint4(0x3fa00000u,0x3fa00000u,0x3fc00000u,0x3fc00000u))).xyzw,(asfloat(r0.xyzw)).xyzw).xxxx)).x;
    r0.x = (asuint(asfloat(r0.xxxx)+asfloat(r3.wwww))).x;
    o0.w = (r3.wwww).w;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(uint4(0x00000000u,0x3fc00000u,0x3fc00000u,0x3fc00000u))+asfloat(r1.xxyz))).yzw;
    o0.xyz = (asuint(asfloat(r0.yzwy)/asfloat(r0.xxxx))).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 4, fragment, 
// SHA256 1b6e2ba6e349c6524f4d23eaf2c0e11e5d815a4f3ba9016dd797edb765d72c4f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS2(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e4ccccdu,0x3e4ccccdu,0x3e4ccccdu,0x3e4ccccdu)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_TapHigh((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    o0.w = (asuint(max(asfloat(r0.wwww),asfloat(r1.wwww)))).w;
    o0.xyz = (r0.xyzx).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 5, fragment, 
// SHA256 162b0aa480861475b2f7ecc542b7708765b844935457801a44c9158509c66bee
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS3(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f400000u,0x3f400000u,0x3f400000u,0x3f400000u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f400000u,0x3f400000u,0x3f400000u,0x3f400000u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r0.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e924925u,0x3e924925u,0x3e924925u,0x3e924925u)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_TapHigh((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    o0.w = (asuint(max(asfloat(r0.wwww),asfloat(r1.wwww)))).w;
    o0.xyz = (r0.xyzx).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 7, vertex, 
// SHA256 3d618cd3050096736e64b83519ca3891cf5eca2ef7b2a25e681d06709a798af5
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS4(uint vertexID : SV_VertexID)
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

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 8, fragment, 
// SHA256 070d9116816d58f442fa4a65c531dee319b479035a081a39533b61f6330f378c
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 v1 = 0;
    v1 = asuint(input.reg1);
    r0.xyzw = (asuint(NativeSample_N_TapMedium((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(r0.wwww))).w;
    r0.w = (asuint(asfloat(r0.wwww)*asfloat(r0.wwww))).w;
    r1.xyzw = (asuint(NativeSample_N_TapLow((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r1.xyz = (asuint(asfloat(asuint(-asfloat(r0.xyzx)))+asfloat(r1.xyzx))).xyz;
    o0.w = (r1.wwww).w;
    o0.xyz = (asuint(asfloat(r0.wwww)*asfloat(r1.xyzx)+asfloat(r0.xyzx))).xyz;
    return asfloat(o0);
}

// Gallop/ImageEffect/SeparableWeightedBlurDof34 blob 9, fragment, 
// SHA256 b8ef53b50bd19fecf01e21d2871d1b39e65aad11d41eb15d9cfe140ed3f49723
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS6(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 r3 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    uint4 v3 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    v3 = asuint(input.reg3);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, 0.0, 0).xwyz)).xyzw;
    r1.xyz = (asuint(asfloat(r0.yyyy)*asfloat(r0.xzwx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.x = (r2.wwww).x;
    r2.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3f400000u,0x3f400000u,0x3f400000u,0x00000000u)))).xyz;
    r3.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r3.xyzx)*asfloat(r3.wwww)+asfloat(r2.xyzx))).xyz;
    r1.xyz = (asuint(asfloat(r1.xyzx)*asfloat(uint4(0x3f400000u,0x3f400000u,0x3f400000u,0x00000000u))+asfloat(r2.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.z = (r2.wwww).z;
    r1.xyz = (asuint(asfloat(r2.xyzx)*asfloat(uint4(0x3f000000u,0x3f000000u,0x3f000000u,0x00000000u))+asfloat(r1.xyzx))).xyz;
    r2.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, 0.0, 0).xyzw)).xyzw;
    r2.xyz = (asuint(asfloat(r2.wwww)*asfloat(r2.xyzx))).xyz;
    r0.w = (r2.wwww).w;
    r0.x = (asuint(dot((asfloat(uint4(0x3f400000u,0x3f400000u,0x3f000000u,0x3f000000u))).xyzw,(asfloat(r0.xyzw)).xyzw).xxxx)).x;
    r0.x = (asuint(asfloat(r0.xxxx)+asfloat(r3.wwww))).x;
    o0.w = (r3.wwww).w;
    r0.yzw = (asuint(asfloat(r2.xxyz)*asfloat(uint4(0x00000000u,0x3f000000u,0x3f000000u,0x3f000000u))+asfloat(r1.xxyz))).yzw;
    o0.xyz = (asuint(asfloat(r0.yzwy)/asfloat(r0.xxxx))).xyz;
    return asfloat(o0);
}
