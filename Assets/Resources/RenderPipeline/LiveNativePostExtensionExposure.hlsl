// Native Gallop/ImageEffects/Exposure; pathID -1851633175425331569
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_DepthMask;
float4 N_GlobalMipBias;
float4 N_GlobalScreenUVScrollParam;
float4 N_MainTex_ST;
float4 N_Parameter;
float4 N_ZBufferParams;
Texture2D<float4> N_CameraDepthTexture;
SamplerState samplerN_CameraDepthTexture;
float4 N_CameraDepthTexture_LiveST, N_CameraDepthTexture_LiveTexel;
float4 LiveExtensionSampleN_CameraDepthTexture(float2 uv, float bias, int sampleMode)
{
    if (N_CameraDepthTexture_LiveTexel.z > 0.0) uv = clamp(uv, N_CameraDepthTexture_LiveTexel.xy * 0.5, 1.0 - N_CameraDepthTexture_LiveTexel.xy * 0.5);
    if (N_CameraDepthTexture_LiveST.x != 0.0 || N_CameraDepthTexture_LiveST.y != 0.0) uv = uv * N_CameraDepthTexture_LiveST.xy + N_CameraDepthTexture_LiveST.zw;
    if (sampleMode == 2) return N_CameraDepthTexture.SampleLevel(samplerN_CameraDepthTexture, uv, bias);
    if (sampleMode == 1) return N_CameraDepthTexture.SampleBias(samplerN_CameraDepthTexture, uv, bias);
    return N_CameraDepthTexture.Sample(samplerN_CameraDepthTexture, uv);
}
Texture2D<float4> N_MainTex;
SamplerState samplerN_MainTex;
float4 N_MainTex_LiveST, N_MainTex_LiveTexel;
float4 LiveExtensionSampleN_MainTex(float2 uv, float bias, int sampleMode)
{
    if (N_MainTex_LiveTexel.z > 0.0) uv = clamp(uv, N_MainTex_LiveTexel.xy * 0.5, 1.0 - N_MainTex_LiveTexel.xy * 0.5);
    if (N_MainTex_LiveST.x != 0.0 || N_MainTex_LiveST.y != 0.0) uv = uv * N_MainTex_LiveST.xy + N_MainTex_LiveST.zw;
    if (sampleMode == 2) return N_MainTex.SampleLevel(samplerN_MainTex, uv, bias);
    if (sampleMode == 1) return N_MainTex.SampleBias(samplerN_MainTex, uv, bias);
    return N_MainTex.Sample(samplerN_MainTex, uv);
}

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 0
// Native blob 1 SHA256 aee77745f98e7580384023e3e4f05f97dd911b05df4a49b16e86e01abad1f754
struct LiveNativePostExtensionAttributes
{
    float3 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(uint vertexID : SV_VertexID)
{
    LiveNativePostExtensionAttributes input = (LiveNativePostExtensionAttributes)0;
    input.position0 = (GetFullScreenTriangleVertexPosition(vertexID)).xyz;
    input.texcoord0 = (float4(GetFullScreenTriangleTexCoord(vertexID), 0.0, 0.0)).xy;
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyz = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mul r0.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.xyzw, cb1[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb1[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o1.xy, v1.xyxx, cb2[0].xyxx, cb2[0].zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(uint4(asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.y), asuint(N_MainTex_ST.x), asuint(N_MainTex_ST.x))), asfloat(uint4(asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.w), asuint(N_MainTex_ST.z), asuint(N_MainTex_ST.z))));
    o1.xy = asuint(arithmetic).xy;
    // DXBC 9: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 f8c54f41a1245de35b731d558e390e54fb94a9b56d65f66b198b174bebcb58b3
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    // DXBC 0: add r0.xy, v1.xyxx, cb0[138].xyxx
    arithmetic = asfloat(v1.xyxx) + asfloat(uint4(asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.y), asuint(N_GlobalScreenUVScrollParam.x), asuint(N_GlobalScreenUVScrollParam.x)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: frc r0.xy, r0.xyxx
    arithmetic = frac(asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 2: sample_b r0.xyzw, r0.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = LiveExtensionSampleN_CameraDepthTexture((asfloat(r0.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: mad r0.x, cb0[23].x, r0.x, cb0[23].y
    arithmetic = mad(asfloat(uint4(asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x), asuint(N_ZBufferParams.x))), asfloat(r0.xxxx), asfloat(uint4(asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y), asuint(N_ZBufferParams.y))));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: div r0.x, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r0.x
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r0.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 5: ge r0.x, cb1[3].x, r0.x
    r0.x = ((uint4(asfloat(uint4(asuint(N_DepthMask.x), asuint(N_DepthMask.x), asuint(N_DepthMask.x), asuint(N_DepthMask.x))) >= asfloat(r0.xxxx)) * 0xffffffffu)).x;
    // DXBC 6: and r0.x, r0.x, l(0x3f800000)
    r0.x = ((r0.xxxx & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).x;
    // DXBC 7: add r0.yz, -cb1[2].xxyx, cb1[2].zzwz
    arithmetic = asfloat((uint4(asuint(N_Parameter.x), asuint(N_Parameter.x), asuint(N_Parameter.y), asuint(N_Parameter.x)) ^ 0x80000000u)) + asfloat(uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.w), asuint(N_Parameter.z)));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 8: mad r0.xy, r0.xxxx, r0.yzyy, cb1[2].xyxx
    arithmetic = mad(asfloat(r0.xxxx), asfloat(r0.yzyy), asfloat(uint4(asuint(N_Parameter.x), asuint(N_Parameter.y), asuint(N_Parameter.x), asuint(N_Parameter.x))));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 9: sample_b r1.xyzw, v1.xyxx, t1.xyzw, s1, cb0[5].x
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(v1.xyxx)).xy, (asfloat(uint4(asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x), asuint(N_GlobalMipBias.x)))).x, 1).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mad r0.xyz, r1.xyzx, r0.xxxx, r0.yyyy
    arithmetic = mad(asfloat(r1.xyzx), asfloat(r0.xxxx), asfloat(r0.yyyy));
    r0.xyz = asuint(arithmetic).xyz;
    // DXBC 11: mov o0.w, r1.w
    o0.w = (r1.wwww).w;
    // DXBC 12: mad_sat r1.xyz, r0.xyzx, l(0x7f7fffff, 0x7f7fffff, 0x7f7fffff, 0x00000000), l(0x3f000000, 0x3f000000, 0x3f000000, 0x00000000)
    arithmetic = saturate(mad(asfloat(r0.xyzx), asfloat(uint4(0x7f7fffffu, 0x7f7fffffu, 0x7f7fffffu, 0x00000000u)), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x00000000u))));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 13: mad r1.xyz, r1.xyzx, l(0x40000000, 0x40000000, 0x40000000, 0x00000000), l(0xbf800000, 0xbf800000, 0xbf800000, 0x00000000)
    arithmetic = mad(asfloat(r1.xyzx), asfloat(uint4(0x40000000u, 0x40000000u, 0x40000000u, 0x00000000u)), asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0x00000000u)));
    r1.xyz = asuint(arithmetic).xyz;
    // DXBC 14: mul o0.xyz, |r0.xyzx|, r1.xyzx
    arithmetic = asfloat((r0.xyzx & 0x7fffffffu)) * asfloat(r1.xyzx);
    o0.xyz = asuint(arithmetic).xyz;
    // DXBC 15: ret
    return asfloat(o0);
}
#endif
