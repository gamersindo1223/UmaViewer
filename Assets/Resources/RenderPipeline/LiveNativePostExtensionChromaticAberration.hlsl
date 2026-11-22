// Native Gallop/ImageEffect/ChromaticAberration; pathID -5610800229940373867
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_OffsetColorX;
float4 N_OffsetColorY;
float4 N_Parameter;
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
// Native blob 1 SHA256 48162c96d0465f22a875c6246af933100fda5e52deb2e6a3515eb047273d3a00
struct LiveNativePostExtensionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(uint vertexID : SV_VertexID)
{
    LiveNativePostExtensionAttributes input = (LiveNativePostExtensionAttributes)0;
    input.position0 = (GetFullScreenTriangleVertexPosition(vertexID)).xyzw;
    input.texcoord0 = (float4(GetFullScreenTriangleTexCoord(vertexID), 0.0, 0.0)).xy;
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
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
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb2[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb2[17].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb2[19].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb2[20].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mul o1.z, cb0[2].x, cb0[4].z
    arithmetic = asfloat(uint4(asuint(N_OffsetColorX.x), asuint(N_OffsetColorX.x), asuint(N_OffsetColorX.x), asuint(N_OffsetColorX.x))) * asfloat(uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)));
    o1.z = asuint(arithmetic).z;
    // DXBC 9: mul o1.w, cb0[3].x, cb0[4].z
    arithmetic = asfloat(uint4(asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.x))) * asfloat(uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)));
    o1.w = asuint(arithmetic).w;
    // DXBC 10: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 11: mul o2.xz, cb0[2].yyzy, cb0[4].zzzz
    arithmetic = asfloat(uint4(asuint(N_OffsetColorX.y), asuint(N_OffsetColorX.y), asuint(N_OffsetColorX.z), asuint(N_OffsetColorX.y))) * asfloat(uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)));
    o2.xz = asuint(arithmetic).xz;
    // DXBC 12: mul o2.yw, cb0[3].yyyz, cb0[4].zzzz
    arithmetic = asfloat(uint4(asuint(N_OffsetColorY.y), asuint(N_OffsetColorY.y), asuint(N_OffsetColorY.y), asuint(N_OffsetColorY.z))) * asfloat(uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)));
    o2.yw = asuint(arithmetic).yw;
    // DXBC 13: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 d8ab38c7b39250b796626571ce64751e23c4cfbe5c781fe999c00ad6044d878b
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    // DXBC 0: add r0.xy, v1.zwzz, v1.xyxx
    arithmetic = asfloat(v1.zwzz) + asfloat(v1.xyxx);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: sample r0.xyzw, r0.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mov o0.x, r0.x
    o0.x = (r0.xxxx).x;
    // DXBC 3: add r0.xyzw, v1.xyxy, v2.xyzw
    arithmetic = asfloat(v1.xyxy) + asfloat(v2.xyzw);
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: sample r1.xyzw, r0.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: sample r0.xyzw, r0.zwzz, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.zwzz)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mov o0.z, r0.z
    o0.z = (r0.zzzz).z;
    // DXBC 7: mov o0.y, r1.y
    o0.y = (r1.yyyy).y;
    // DXBC 8: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 9: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM == 2
// Native blob 4 SHA256 702a772750982a9667d5c0678ca067f8408596317c88036e2d833930e08ee64f
struct LiveNativePostExtensionAttributes
{
    float4 position0 : POSITION0;
    float2 texcoord0 : TEXCOORD0;
};
LiveNativePostExtensionVaryings LiveNativePostExtensionVertex(uint vertexID : SV_VertexID)
{
    LiveNativePostExtensionAttributes input = (LiveNativePostExtensionAttributes)0;
    input.position0 = (GetFullScreenTriangleVertexPosition(vertexID)).xyzw;
    input.texcoord0 = (float4(GetFullScreenTriangleTexCoord(vertexID), 0.0, 0.0)).xy;
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 o3 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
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
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb2[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb2[17].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb2[19].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb2[20].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mad o1.xyzw, v1.xyxy, l(0x3f800000, 0x3f800000, 0x40000000, 0x40000000), l(0x00000000, 0x00000000, 0xbf800000, 0xbf800000)
    arithmetic = mad(asfloat(v1.xyxy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x40000000u, 0x40000000u)), asfloat(uint4(0x00000000u, 0x00000000u, 0xbf800000u, 0xbf800000u)));
    o1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: add r0.xy, v1.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v1.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 10: lt r0.zw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000), r0.xxxy
    r0.zw = ((uint4(asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)) < asfloat(r0.xxxy)) * 0xffffffffu)).zw;
    // DXBC 11: lt r0.xy, r0.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    r0.xy = ((uint4(asfloat(r0.xyxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 12: iadd r0.xy, -r0.zwzz, r0.xyxx
    r0.xy = (((r0.zwzz ^ 0x80000000u) + r0.xyxx)).xy;
    // DXBC 13: itof r0.xy, r0.xyxx
    arithmetic = float4(asint(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 14: mul o2.xz, r0.xxxx, cb0[2].xxyx
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_OffsetColorX.x), asuint(N_OffsetColorX.x), asuint(N_OffsetColorX.y), asuint(N_OffsetColorX.x)));
    o2.xz = asuint(arithmetic).xz;
    // DXBC 15: mul o2.yw, r0.yyyy, cb0[3].xxxy
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.x), asuint(N_OffsetColorY.y)));
    o2.yw = asuint(arithmetic).yw;
    // DXBC 16: mul o3.x, r0.x, cb0[2].z
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(N_OffsetColorX.z), asuint(N_OffsetColorX.z), asuint(N_OffsetColorX.z), asuint(N_OffsetColorX.z)));
    o3.x = asuint(arithmetic).x;
    // DXBC 17: mul o3.y, r0.y, cb0[3].z
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(N_OffsetColorY.z), asuint(N_OffsetColorY.z), asuint(N_OffsetColorY.z), asuint(N_OffsetColorY.z)));
    o3.y = asuint(arithmetic).y;
    // DXBC 18: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    result.texcoord1.xy = asfloat(o1).zw;
    result.texcoord2.xy = asfloat(o2).xy;
    result.texcoord3.xy = asfloat(o2).zw;
    result.texcoord4.xy = asfloat(o3).xy;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 3
// Native blob 6 SHA256 f2864917ecd8bf541beed5bc3e66ed4102b241b51e8d1dda83d807f78fba9901
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    // DXBC 0: dp2 r0.x, v1.zwzz, v1.zwzz
    arithmetic = (dot((asfloat(v1.zwzz)).xy, (asfloat(v1.zwzz)).xy)).xxxx;
    r0.x = asuint(arithmetic).x;
    // DXBC 1: mad r0.x, r0.x, l(0x3f000000), -cb0[4].w
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x3f000000u, 0x3f000000u)), asfloat((uint4(asuint(N_Parameter.w), asuint(N_Parameter.w), asuint(N_Parameter.w), asuint(N_Parameter.w)) ^ 0x80000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: max r0.x, r0.x, l(0x00000000)
    arithmetic = max(asfloat(r0.xxxx), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: mul r0.x, r0.x, -cb0[4].z
    arithmetic = asfloat(r0.xxxx) * asfloat((uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)) ^ 0x80000000u));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: mad r0.yz, v3.xxyx, r0.xxxx, v1.xxyx
    arithmetic = mad(asfloat(v3.xxyx), asfloat(r0.xxxx), asfloat(v1.xxyx));
    r0.yz = asuint(arithmetic).yz;
    // DXBC 5: mad r1.xyzw, v2.xyzw, r0.xxxx, v1.xyxy
    arithmetic = mad(asfloat(v2.xyzw), asfloat(r0.xxxx), asfloat(v1.xyxy));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: sample r0.xyzw, r0.yzyy, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.yzyy)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mov o0.z, r0.z
    o0.z = (r0.zzzz).z;
    // DXBC 8: sample r0.xyzw, r1.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.xyxx)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: sample r1.xyzw, r1.zwzz, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mov o0.y, r1.y
    o0.y = (r1.yyyy).y;
    // DXBC 11: mov o0.x, r0.x
    o0.x = (r0.xxxx).x;
    // DXBC 12: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 13: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 4
// Native blob 7 SHA256 144ba5391f67295f87ac9ef5c314a6cc2adc5ef7016549f32e44f2a162c8e31d
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    uint4 v3 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    v3.xy = asuint(input.texcoord4.xy);
    // DXBC 0: add r0.xy, |v1.zwzz|, -cb0[4].wwww
    arithmetic = asfloat((v1.zwzz & 0x7fffffffu)) + asfloat((uint4(asuint(N_Parameter.w), asuint(N_Parameter.w), asuint(N_Parameter.w), asuint(N_Parameter.w)) ^ 0x80000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: ge r0.xy, r0.xyxx, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    r0.xy = ((uint4(asfloat(r0.xyxx) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).xy;
    // DXBC 2: and r0.xy, r0.xyxx, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    r0.xy = ((r0.xyxx & uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u))).xy;
    // DXBC 3: mul r0.xy, r0.xyxx, v1.zwzz
    arithmetic = asfloat(r0.xyxx) * asfloat(v1.zwzz);
    r0.xy = asuint(arithmetic).xy;
    // DXBC 4: mul r0.xy, r0.xyxx, -cb0[4].zzzz
    arithmetic = asfloat(r0.xyxx) * asfloat((uint4(asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z), asuint(N_Parameter.z)) ^ 0x80000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 5: mad r0.zw, v3.xxxy, r0.xxxy, v1.xxxy
    arithmetic = mad(asfloat(v3.xxxy), asfloat(r0.xxxy), asfloat(v1.xxxy));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 6: mad r1.xyzw, v2.xyzw, r0.xyxy, v1.xyxy
    arithmetic = mad(asfloat(v2.xyzw), asfloat(r0.xyxy), asfloat(v1.xyxy));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: sample r0.xyzw, r0.zwzz, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.zwzz)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o0.z, r0.z
    o0.z = (r0.zzzz).z;
    // DXBC 9: sample r0.xyzw, r1.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.xyxx)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: sample r1.xyzw, r1.zwzz, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r1.zwzz)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mov o0.y, r1.y
    o0.y = (r1.yyyy).y;
    // DXBC 12: mov o0.x, r0.x
    o0.x = (r0.xxxx).x;
    // DXBC 13: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 14: ret
    return asfloat(o0);
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 5
// Native blob 8 SHA256 01ac90bd45493e517c15c4db10bfe4de46f0ff218ab0fd3e6f2517bbcd66e1c8
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    v1.zw = asuint(input.texcoord1.xy);
    v2.xy = asuint(input.texcoord2.xy);
    v2.zw = asuint(input.texcoord3.xy);
    // DXBC 0: add r0.xy, -|v1.zwzz|, l(0x3f800000, 0x3f800000, 0x00000000, 0x00000000)
    arithmetic = asfloat(((v1.zwzz & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: max r0.zw, v1.zzzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(v1.zzzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 2: mad r0.xy, v1.xyxx, r0.xyxx, r0.zwzz
    arithmetic = mad(asfloat(v1.xyxx), asfloat(r0.xyxx), asfloat(r0.zwzz));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: sample r0.xyzw, r0.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mov o0.x, r0.x
    o0.x = (r0.xxxx).x;
    // DXBC 5: add r0.xyzw, -|v2.xyzw|, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000)
    arithmetic = asfloat(((v2.xyzw & 0x7fffffffu) ^ 0x80000000u)) + asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: max r1.xyzw, v2.xyzw, l(0x00000000, 0x00000000, 0x00000000, 0x00000000)
    arithmetic = max(asfloat(v2.xyzw), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad r0.xyzw, v1.xyxy, r0.xyzw, r1.xyzw
    arithmetic = mad(asfloat(v1.xyxy), asfloat(r0.xyzw), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: sample r1.xyzw, r0.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, 0.0, 0).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 9: sample r0.xyzw, r0.zwzz, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.zwzz)).xy, 0.0, 0).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 10: mov o0.z, r0.z
    o0.z = (r0.zzzz).z;
    // DXBC 11: mov o0.y, r1.y
    o0.y = (r1.yyyy).y;
    // DXBC 12: mov o0.w, l(0x3f800000)
    o0.w = (uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)).w;
    // DXBC 13: ret
    return asfloat(o0);
}
#endif
