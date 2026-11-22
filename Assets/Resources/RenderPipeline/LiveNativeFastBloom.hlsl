// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.
#include "LiveNativePostCommon.hlsl"
float4 N_BloomIsScreenBlend;
float4 N_GlobalMipBias;
float4 N_MainTex_TexelSize;
float4 N_Parameter;
Texture2D<float4> N_Bloom;
SamplerState samplerN_Bloom;
float4 N_Bloom_LiveST, N_Bloom_LiveTexel;
float4 NativeSample_N_Bloom(float2 uv, float bias, int explicitLod) {
    if (N_Bloom_LiveTexel.z > 0) uv = clamp(uv, N_Bloom_LiveTexel.xy * .5, 1 - N_Bloom_LiveTexel.xy * .5);
    if (N_Bloom_LiveST.x != 0 || N_Bloom_LiveST.y != 0) uv = uv * N_Bloom_LiveST.xy + N_Bloom_LiveST.zw;
    return explicitLod != 0 ? N_Bloom.SampleLevel(samplerN_Bloom, uv, bias) : N_Bloom.SampleBias(samplerN_Bloom, uv, bias);
}
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 NativeSample_N_MainTex(float2 uv, float bias, int explicitLod) {
    if (N_MainTex_LiveTexel.z > 0) uv = clamp(uv, N_MainTex_LiveTexel.xy * .5, 1 - N_MainTex_LiveTexel.xy * .5);
    if (N_MainTex_LiveST.x != 0 || N_MainTex_LiveST.y != 0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    return explicitLod != 0 ? N_MainTex.SampleLevel(samplerN_MainTex, uv, bias) : N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
}
Texture2D<float4> N_TransmittedMaskTex;
SamplerState samplerN_TransmittedMaskTex;
float4 N_TransmittedMaskTex_LiveST, N_TransmittedMaskTex_LiveTexel;
float4 NativeSample_N_TransmittedMaskTex(float2 uv, float bias, int explicitLod) {
    if (N_TransmittedMaskTex_LiveTexel.z > 0) uv = clamp(uv, N_TransmittedMaskTex_LiveTexel.xy * .5, 1 - N_TransmittedMaskTex_LiveTexel.xy * .5);
    if (N_TransmittedMaskTex_LiveST.x != 0 || N_TransmittedMaskTex_LiveST.y != 0) uv = uv * N_TransmittedMaskTex_LiveST.xy + N_TransmittedMaskTex_LiveST.zw;
    return explicitLod != 0 ? N_TransmittedMaskTex.SampleLevel(samplerN_TransmittedMaskTex, uv, bias) : N_TransmittedMaskTex.SampleBias(samplerN_TransmittedMaskTex, uv, bias);
}

// Gallop/ImageEffects/FastBloom blob 1, vertex, 
// SHA256 abd688ad6707f2dd48e6d89772b3d7a4b25ee6660f1d67d1933a07cd9bc9922c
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
    o1.y = (NativeSelect(r0.xxxx,r0.yyyy,v1.yyyy)).y;
    o1.xzw = (v1.xxxy).xzw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    return output;
}

// Gallop/ImageEffects/FastBloom blob 3, fragment, 
// SHA256 d486608453a4ad56991fba2c0c04010c63f262c3a3ad56eeaaead83e5e3b5942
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
    r0.xyz = (uint4(asfloat(asuint(float4(N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x,N_BloomIsScreenBlend.x)))>=asfloat(uint4(0x00000000u,0x3f800000u,0x40000000u,0x00000000u))) * 0xffffffffu).xyz;
    r1.xy = (NativeSelect(r0.yzyy,uint4(0xbf800000u,0xbf800000u,0x00000000u,0x00000000u),uint4(0x80000000u,0x80000000u,0x00000000u,0x00000000u))).xy;
    r0.xyz = ((r0.xyzx&uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x00000000u))).xyz;
    r0.xy = (asuint(asfloat(r1.xyxx)+asfloat(r0.xyxx))).xy;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_Bloom((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r3.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(r2.xyzw))).xyzw;
    r3.xyzw = (asuint(asfloat(r0.yyyy)*asfloat(r3.xyzw))).xyzw;
    r4.xyzw = (asuint(asfloat(asuint(-asfloat(r2.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r2.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(r2.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r1.xyzw)))+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(asuint(-asfloat(r4.xyzw)))*asfloat(r1.xyzw)+asfloat(uint4(0x3f800000u,0x3f800000u,0x3f800000u,0x3f800000u)))).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(r0.xxxx)+asfloat(r3.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r2.xyzw)*asfloat(r0.zzzz)+asfloat(r1.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/FastBloom blob 4, vertex, 
// SHA256 2056027cf8051673888257ccfb594c8ffbe980bc56d4f0a3067e1a9f8f4da18f
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS2(uint vertexID : SV_VertexID)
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
    o1.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xbf000000u,0xbf000000u))+asfloat(v1.xxxy))).zw;
    o2.xy = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.y,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x)))*asfloat(uint4(0x3f000000u,0xbf000000u,0x00000000u,0x00000000u))+asfloat(v1.xyxx))).xy;
    o2.zw = (asuint(asfloat(asuint(float4(N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.x,N_MainTex_TexelSize.y)))*asfloat(uint4(0x00000000u,0x00000000u,0xbf000000u,0x3f000000u))+asfloat(v1.xxxy))).zw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    return output;
}

// Gallop/ImageEffects/FastBloom blob 5, fragment, 
// SHA256 e0d9c04db094a19ca5feb59bdc88a56ebdbbae72153c342df6de4820f3fe0e85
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
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e800000u,0x3e800000u,0x3e800000u,0x3e800000u))+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r0.xyzw = (asuint(max(asfloat(r0.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_Parameter.w,N_Parameter.w,N_Parameter.w,N_Parameter.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/FastBloom blob 7, vertex, 
// SHA256 9ce309496d548ed5b580e2abe20d4899de02f26a107bb917f36a80e929fc2092
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS4(uint vertexID : SV_VertexID)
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
    o2.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.y,N_Parameter.y,N_Parameter.y,N_Parameter.y)))*asfloat(uint4(0x00000000u,0x3f800000u,0x00000000u,0xbf800000u))+asfloat(v1.xyxy))).xyzw;
    o3.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.y,N_Parameter.y,N_Parameter.y,N_Parameter.y)))*asfloat(uint4(0x00000000u,0x40000000u,0x00000000u,0xc0000000u))+asfloat(v1.xyxy))).xyzw;
    o4.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.y,N_Parameter.y,N_Parameter.y,N_Parameter.y)))*asfloat(uint4(0x00000000u,0x40400000u,0x00000000u,0xc0400000u))+asfloat(v1.xyxy))).xyzw;
    o5.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.y,N_Parameter.y,N_Parameter.y,N_Parameter.y)))*asfloat(uint4(0x00000000u,0x40a00000u,0x00000000u,0xc0a00000u))+asfloat(v1.xyxy))).xyzw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    output.reg3 = asfloat(o3);
    output.reg4 = asfloat(o4);
    output.reg5 = asfloat(o5);
    return output;
}

// Gallop/ImageEffects/FastBloom blob 8, fragment, 
// SHA256 d8dd6f798ef1a5b9ae725d66bddba4fa319ed8018ba3e3f8177dfa4ec4bcc633
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS5(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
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
    r0.xyzw = (asuint(asfloat(r0.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r0.xyzw = (asuint(max(asfloat(r0.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e19999au,0x3e19999au,0x3e19999au,0x3e19999au)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e666666u,0x3e666666u,0x3e666666u,0x3e666666u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e19999au,0x3e19999au,0x3e19999au,0x3e19999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3de147aeu,0x3de147aeu,0x3de147aeu,0x3de147aeu))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3de147aeu,0x3de147aeu,0x3de147aeu,0x3de147aeu))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d99999au,0x3d99999au,0x3d99999au,0x3d99999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d99999au,0x3d99999au,0x3d99999au,0x3d99999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d570a3du,0x3d570a3du,0x3d570a3du,0x3d570a3du))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r1.xyzw = (asuint(max(asfloat(r1.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    o0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d570a3du,0x3d570a3du,0x3d570a3du,0x3d570a3du))+asfloat(r0.xyzw))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/FastBloom blob 9, vertex, 
// SHA256 81e47d0adbbfa53babd3df10b2a0dffbcfb85a79b354d9fd7984d5c8f16ef2bc
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
NativeVaryings NativeVS6(uint vertexID : SV_VertexID)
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
    o2.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.x,N_Parameter.x,N_Parameter.x,N_Parameter.x)))*asfloat(uint4(0x3f800000u,0x00000000u,0xbf800000u,0x00000000u))+asfloat(v1.xyxy))).xyzw;
    o3.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.x,N_Parameter.x,N_Parameter.x,N_Parameter.x)))*asfloat(uint4(0x40000000u,0x00000000u,0xc0000000u,0x00000000u))+asfloat(v1.xyxy))).xyzw;
    o4.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.x,N_Parameter.x,N_Parameter.x,N_Parameter.x)))*asfloat(uint4(0x40400000u,0x00000000u,0xc0400000u,0x00000000u))+asfloat(v1.xyxy))).xyzw;
    o5.xyzw = (asuint(asfloat(asuint(float4(N_Parameter.x,N_Parameter.x,N_Parameter.x,N_Parameter.x)))*asfloat(uint4(0x40a00000u,0x00000000u,0xc0a00000u,0x00000000u))+asfloat(v1.xyxy))).xyzw;
    NativeVaryings output = (NativeVaryings)0;
    output.positionCS = clipPosition;
    output.reg1 = asfloat(o1);
    output.reg2 = asfloat(o2);
    output.reg3 = asfloat(o3);
    output.reg4 = asfloat(o4);
    output.reg5 = asfloat(o5);
    return output;
}

// Gallop/ImageEffects/FastBloom blob 10, fragment, 
// SHA256 87630fde6bfa67aceb69cb152bbf8a3b1101dab8e5d798070b1f03c46e12b48e
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS7(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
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
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e19999au,0x3e19999au,0x3e19999au,0x3e19999au)))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e666666u,0x3e666666u,0x3e666666u,0x3e666666u))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3e19999au,0x3e19999au,0x3e19999au,0x3e19999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3de147aeu,0x3de147aeu,0x3de147aeu,0x3de147aeu))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v3.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3de147aeu,0x3de147aeu,0x3de147aeu,0x3de147aeu))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d99999au,0x3d99999au,0x3d99999au,0x3d99999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v4.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d99999au,0x3d99999au,0x3d99999au,0x3d99999au))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d570a3du,0x3d570a3du,0x3d570a3du,0x3d570a3du))+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v5.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(uint4(0x3d570a3du,0x3d570a3du,0x3d570a3du,0x3d570a3du))+asfloat(r0.xyzw))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_Parameter.w,N_Parameter.w,N_Parameter.w,N_Parameter.w))))).xyzw;
    return asfloat(o0);
}

// Gallop/ImageEffects/FastBloom blob 11, fragment, 
// SHA256 c2ea1925e06c321b7577149bd8095a109ad2ad626a9e219e9f2ac5174523d5a3
// DXBC SHA256 supplied at callsite. Native arithmetic/operands preserved.
float4 NativePS8(NativeVaryings input) : SV_Target
{
    uint4 o0 = 0;
    uint4 r0 = 0;
    uint4 r1 = 0;
    uint4 r2 = 0;
    uint4 v1 = 0;
    uint4 v2 = 0;
    v1 = asuint(input.reg1);
    v2 = asuint(input.reg2);
    r0.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v1.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r2.xyzw = (asuint(NativeSample_N_TransmittedMaskTex((asfloat(v1.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r1.xyzw = (asuint(asfloat(r1.xyzw)*asfloat(r2.xxxx))).xyzw;
    r0.xyzw = (asuint(asfloat(r2.xxxx)*asfloat(r0.xyzw)+asfloat(r1.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.xyxx)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r2.xxxx)*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    r1.xyzw = (asuint(NativeSample_N_MainTex((asfloat(v2.zwzz)).xy, asfloat(asuint(float4(N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x,N_GlobalMipBias.x))).x, 0).xyzw)).xyzw;
    r0.xyzw = (asuint(asfloat(r2.xxxx)*asfloat(r1.xyzw)+asfloat(r0.xyzw))).xyzw;
    r0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(uint4(0x3e800000u,0x3e800000u,0x3e800000u,0x3e800000u))+asfloat(asuint(-asfloat(asuint(float4(N_Parameter.z,N_Parameter.z,N_Parameter.z,N_Parameter.z))))))).xyzw;
    r0.xyzw = (asuint(max(asfloat(r0.xyzw),asfloat(uint4(0x00000000u,0x00000000u,0x00000000u,0x00000000u))))).xyzw;
    o0.xyzw = (asuint(asfloat(r0.xyzw)*asfloat(asuint(float4(N_Parameter.w,N_Parameter.w,N_Parameter.w,N_Parameter.w))))).xyzw;
    return asfloat(o0);
}
