// Native Gallop/ImageEffects/LensDistortion; pathID -571071891339494820
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

#include "LiveNativePostExtensionCommon.hlsl"
float4 N_LensDistortion_Amount;
float4 N_LensDistortion_CenterScale;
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
// Native blob 1 SHA256 3d618cd3050096736e64b83519ca3891cf5eca2ef7b2a25e681d06709a798af5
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
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xy = asuint(input.texcoord0);
    // DXBC 0: mul r0.xyzw, v0.yyyy, cb0[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: mad r0.xyzw, cb0[0].xyzw, v0.xxxx, r0.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(v0.xxxx), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 2: mad r0.xyzw, cb0[2].xyzw, v0.zzzz, r0.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(v0.zzzz), asfloat(r0.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 3: add r0.xyzw, r0.xyzw, cb0[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(0u, 0u, 0u, 0x3f800000u));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 4: mul r1.xyzw, r0.yyyy, cb1[18].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(0u, 0x3f800000u, 0u, 0u));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 5: mad r1.xyzw, cb1[17].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(0x3f800000u, 0u, 0u, 0u)), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 6: mad r1.xyzw, cb1[19].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0x3f800000u, 0u)), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 7: mad o0.xyzw, cb1[20].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(0u, 0u, 0u, 0x3f800000u)), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 8: mov o1.xy, v1.xyxx
    o1.xy = (v1.xyxx).xy;
    // DXBC 9: ret
    LiveNativePostExtensionVaryings result = (LiveNativePostExtensionVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.texcoord0.xy = asfloat(o1).xy;
    return result;
}
#endif

#if LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM == 1
// Native blob 3 SHA256 d3d3d683aff61029d8986591e31b1fbe35ab2e1c756c39fa2e9d8c965991c840
float4 LiveNativePostExtensionFragment(LiveNativePostExtensionVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 r3 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.positionCS.xyzw);
    v1.xy = asuint(input.texcoord0.xy);
    // DXBC 0: add r0.xy, v1.xyxx, l(0xbf000000, 0xbf000000, 0x00000000, 0x00000000)
    arithmetic = asfloat(v1.xyxx) + asfloat(uint4(0xbf000000u, 0xbf000000u, 0x00000000u, 0x00000000u));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 1: mad r0.zw, r0.xxxy, cb0[2].zzzz, -cb0[3].xxxy
    arithmetic = mad(asfloat(r0.xxxy), asfloat(uint4(asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z))), asfloat((uint4(asuint(N_LensDistortion_CenterScale.x), asuint(N_LensDistortion_CenterScale.x), asuint(N_LensDistortion_CenterScale.x), asuint(N_LensDistortion_CenterScale.y)) ^ 0x80000000u)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 2: mad r0.xy, r0.xyxx, cb0[2].zzzz, l(0x3f000000, 0x3f000000, 0x00000000, 0x00000000)
    arithmetic = mad(asfloat(r0.xyxx), asfloat(uint4(asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z), asuint(N_LensDistortion_Amount.z))), asfloat(uint4(0x3f000000u, 0x3f000000u, 0x00000000u, 0x00000000u)));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 3: mul r0.zw, r0.zzzw, cb0[3].zzzw
    arithmetic = asfloat(r0.zzzw) * asfloat(uint4(asuint(N_LensDistortion_CenterScale.z), asuint(N_LensDistortion_CenterScale.z), asuint(N_LensDistortion_CenterScale.z), asuint(N_LensDistortion_CenterScale.w)));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 4: dp2 r1.x, r0.zwzz, r0.zwzz
    arithmetic = (dot((asfloat(r0.zwzz)).xy, (asfloat(r0.zwzz)).xy)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 5: sqrt r1.x, r1.x
    arithmetic = sqrt(asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 6: mul r1.yz, r1.xxxx, cb0[2].yyxy
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(N_LensDistortion_Amount.y), asuint(N_LensDistortion_Amount.y), asuint(N_LensDistortion_Amount.x), asuint(N_LensDistortion_Amount.y)));
    r1.yz = asuint(arithmetic).yz;
    // DXBC 7: div r1.x, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r1.x
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 8: mul r1.x, r1.x, cb0[2].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(N_LensDistortion_Amount.x), asuint(N_LensDistortion_Amount.x), asuint(N_LensDistortion_Amount.x), asuint(N_LensDistortion_Amount.x)));
    r1.x = asuint(arithmetic).x;
    // DXBC 9: max r1.w, |r1.y|, l(0x3f800000)
    arithmetic = max(asfloat((r1.yyyy & 0x7fffffffu)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r1.w = asuint(arithmetic).w;
    // DXBC 10: div r1.w, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r1.w
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r1.wwww);
    r1.w = asuint(arithmetic).w;
    // DXBC 11: min r2.x, |r1.y|, l(0x3f800000)
    arithmetic = min(asfloat((r1.yyyy & 0x7fffffffu)), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 12: mul r1.w, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r1.w = asuint(arithmetic).w;
    // DXBC 13: mul r2.x, r1.w, r1.w
    arithmetic = asfloat(r1.wwww) * asfloat(r1.wwww);
    r2.x = asuint(arithmetic).x;
    // DXBC 14: mad r2.y, r2.x, l(0x3caaae5f), l(0xbdae5a36)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(uint4(0x3caaae5fu, 0x3caaae5fu, 0x3caaae5fu, 0x3caaae5fu)), asfloat(uint4(0xbdae5a36u, 0xbdae5a36u, 0xbdae5a36u, 0xbdae5a36u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 15: mad r2.y, r2.x, r2.y, l(0x3e3876e2)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(0x3e3876e2u, 0x3e3876e2u, 0x3e3876e2u, 0x3e3876e2u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 16: mad r2.y, r2.x, r2.y, l(0xbea91d04)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(0xbea91d04u, 0xbea91d04u, 0xbea91d04u, 0xbea91d04u)));
    r2.y = asuint(arithmetic).y;
    // DXBC 17: mad r2.x, r2.x, r2.y, l(0x3f7ff738)
    arithmetic = mad(asfloat(r2.xxxx), asfloat(r2.yyyy), asfloat(uint4(0x3f7ff738u, 0x3f7ff738u, 0x3f7ff738u, 0x3f7ff738u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 18: mul r2.y, r1.w, r2.x
    arithmetic = asfloat(r1.wwww) * asfloat(r2.xxxx);
    r2.y = asuint(arithmetic).y;
    // DXBC 19: mad r2.y, r2.y, l(0xc0000000), l(0x3fc90fdb)
    arithmetic = mad(asfloat(r2.yyyy), asfloat(uint4(0xc0000000u, 0xc0000000u, 0xc0000000u, 0xc0000000u)), asfloat(uint4(0x3fc90fdbu, 0x3fc90fdbu, 0x3fc90fdbu, 0x3fc90fdbu)));
    r2.y = asuint(arithmetic).y;
    // DXBC 20: lt r2.z, l(0x3f800000), |r1.y|
    r2.z = ((uint4(asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) < asfloat((r1.yyyy & 0x7fffffffu))) * 0xffffffffu)).z;
    // DXBC 21: and r2.y, r2.z, r2.y
    r2.y = ((r2.zzzz & r2.yyyy)).y;
    // DXBC 22: mad r1.w, r1.w, r2.x, r2.y
    arithmetic = mad(asfloat(r1.wwww), asfloat(r2.xxxx), asfloat(r2.yyyy));
    r1.w = asuint(arithmetic).w;
    // DXBC 23: min r2.x, r1.y, l(0x3f800000)
    arithmetic = min(asfloat(r1.yyyy), asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)));
    r2.x = asuint(arithmetic).x;
    // DXBC 24: lt r2.x, r2.x, -r2.x
    r2.x = ((uint4(asfloat(r2.xxxx) < asfloat((r2.xxxx ^ 0x80000000u))) * 0xffffffffu)).x;
    // DXBC 25: movc r1.w, r2.x, -r1.w, r1.w
    r1.w = (LiveNativePostExtensionSelect(r2.xxxx, (r1.wwww ^ 0x80000000u), r1.wwww)).w;
    // DXBC 26: mul r1.x, r1.w, r1.x
    arithmetic = asfloat(r1.wwww) * asfloat(r1.xxxx);
    r1.x = asuint(arithmetic).x;
    // DXBC 27: sincos r2.x, r3.x, r1.z
    sincos(asfloat(r1.zzzz), sineValue, cosineValue);
    r2.x = asuint(sineValue).x;
    r3.x = asuint(cosineValue).x;
    // DXBC 28: div r1.y, l(0x3f800000, 0x3f800000, 0x3f800000, 0x3f800000), r1.y
    arithmetic = asfloat(uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u)) / asfloat(r1.yyyy);
    r1.y = asuint(arithmetic).y;
    // DXBC 29: div r1.z, r2.x, r3.x
    arithmetic = asfloat(r2.xxxx) / asfloat(r3.xxxx);
    r1.z = asuint(arithmetic).z;
    // DXBC 30: mad r1.y, r1.z, r1.y, -r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.yyyy), asfloat((r1.xxxx ^ 0x80000000u)));
    r1.y = asuint(arithmetic).y;
    // DXBC 31: ge r1.z, cb0[2].w, l(0x00000000)
    r1.z = ((uint4(asfloat(uint4(asuint(N_LensDistortion_Amount.w), asuint(N_LensDistortion_Amount.w), asuint(N_LensDistortion_Amount.w), asuint(N_LensDistortion_Amount.w))) >= asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).z;
    // DXBC 32: and r1.z, r1.z, l(0x3f800000)
    r1.z = ((r1.zzzz & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).z;
    // DXBC 33: mad r1.x, r1.z, r1.y, r1.x
    arithmetic = mad(asfloat(r1.zzzz), asfloat(r1.yyyy), asfloat(r1.xxxx));
    r1.x = asuint(arithmetic).x;
    // DXBC 34: add r1.x, r1.x, l(0xbf800000)
    arithmetic = asfloat(r1.xxxx) + asfloat(uint4(0xbf800000u, 0xbf800000u, 0xbf800000u, 0xbf800000u));
    r1.x = asuint(arithmetic).x;
    // DXBC 35: mad r0.xy, r0.zwzz, r1.xxxx, r0.xyxx
    arithmetic = mad(asfloat(r0.zwzz), asfloat(r1.xxxx), asfloat(r0.xyxx));
    r0.xy = asuint(arithmetic).xy;
    // DXBC 36: sample o0.xyzw, r0.xyxx, t0.xyzw, s0
    arithmetic = LiveExtensionSampleN_MainTex((asfloat(r0.xyxx)).xy, 0.0, 0).xyzw;
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: ret
    return asfloat(o0);
}
#endif
