// Native source: Gallop/3D/Live/Stage/Grass
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagegrass.shader
// Native pathID: -258812732506191441
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

#include "LiveStageSourceCommon.hlsl"
// UnityPerMaterial is stable across every pass and variant of this source shader.
CBUFFER_START(UnityPerMaterial)
// Native byte offsets: 44
float _HeightCutoff;
// Native byte offsets: 40
float _HeightFactor;
// Native byte offsets: 48
float _USpeed;
// Native byte offsets: 52
float _VSpeed;
// Native byte offsets: 36
float _WaveAmp;
// Native byte offsets: 32
float _WaveSpeed;
// Native byte offsets: 64
float _WindPowerSub;
// Native byte offsets: 16
float4 _WorldSize;
// Native byte offsets: 56
float _XPower;
// Native byte offsets: 60
float _ZPower;
CBUFFER_END
// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.
// Native $Globals byte offsets: 80
float2 _GlobalMipBias;
// Native $Globals byte offsets: 2176
float _GlobalTimeScale;
Texture2D<float4> _MainTex;
Texture2D<float4> _WindTex;
Texture2D<float4> _WindTex2;
SamplerState sampler_MainTex;
SamplerState sampler_WindTex;
SamplerState sampler_WindTex2;

#if LIVE_STAGE_VERTEX_PROGRAM == 0
// Native vertex blob 1, parameter blob 0, DXBC SHA256 7603379337d591f60df099712372ac1f7fef618b3f8c9d7222a43a6a9f0dc668
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
    float4 color0 : COLOR0;
    float2 texcoord0 : TEXCOORD0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 o1 = 0u;
    uint4 o2 = 0u;
    uint4 r0 = 0u;
    uint4 r1 = 0u;
    uint4 r2 = 0u;
    uint4 v0 = 0u;
    uint4 v1 = 0u;
    uint4 v2 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    v1.xyzw = asuint(input.color0);
    v2.xy = asuint(input.texcoord0);
    // DXBC 0: max r0.x, v0.y, l(0x00000000)
    arithmetic = max(asfloat(v0.yyyy), asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)));
    r0.x = asuint(arithmetic).x;
    // DXBC 1: log r0.x, r0.x
    arithmetic = log2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 2: mul r0.x, r0.x, cb2[2].z
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_HeightFactor), asuint(_HeightFactor), asuint(_HeightFactor), asuint(_HeightFactor)));
    r0.x = asuint(arithmetic).x;
    // DXBC 3: exp r0.x, r0.x
    arithmetic = exp2(asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 4: lt r0.y, cb2[2].w, v0.y
    r0.y = ((uint4(asfloat(uint4(asuint(_HeightCutoff), asuint(_HeightCutoff), asuint(_HeightCutoff), asuint(_HeightCutoff))) < asfloat(v0.yyyy)) * 0xffffffffu)).y;
    // DXBC 5: and r0.y, r0.y, l(0x3f800000)
    r0.y = ((r0.yyyy & uint4(0x3f800000u, 0x3f800000u, 0x3f800000u, 0x3f800000u))).y;
    // DXBC 6: mul r0.x, r0.x, r0.y
    arithmetic = asfloat(r0.xxxx) * asfloat(r0.yyyy);
    r0.x = asuint(arithmetic).x;
    // DXBC 7: mul r0.x, r0.x, cb2[2].y
    arithmetic = asfloat(r0.xxxx) * asfloat(uint4(asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp)));
    r0.x = asuint(arithmetic).x;
    // DXBC 8: mul r0.y, cb0[15].x, cb0[136].x
    arithmetic = asfloat(uint4(asuint(_Time.x), asuint(_Time.x), asuint(_Time.x), asuint(_Time.x))) * asfloat(uint4(asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale), asuint(_GlobalTimeScale)));
    r0.y = asuint(arithmetic).y;
    // DXBC 9: mad r0.zw, r0.yyyy, cb2[3].xxxy, v1.xxxx
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_USpeed), asuint(_USpeed), asuint(_USpeed), asuint(_VSpeed))), asfloat(v1.xxxx));
    r0.zw = asuint(arithmetic).zw;
    // DXBC 10: sample_l r1.xyzw, r0.zwzz, t0.xyzw, s0, l(0x00000000)
    arithmetic = _WindTex.SampleLevel(sampler_WindTex, (asfloat(r0.zwzz)).xy, (asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 11: mul r0.z, r1.x, cb2[2].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed)));
    r0.z = asuint(arithmetic).z;
    // DXBC 12: sincos r1.x, r2.x, r0.z
    sincos(asfloat(r0.zzzz), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 13: mul r0.z, r0.x, r2.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r2.xxxx);
    r0.z = asuint(arithmetic).z;
    // DXBC 14: mul r0.x, r0.x, r1.x
    arithmetic = asfloat(r0.xxxx) * asfloat(r1.xxxx);
    r0.x = asuint(arithmetic).x;
    // DXBC 15: mad r0.x, r0.x, cb2[3].w, v0.z
    arithmetic = mad(asfloat(r0.xxxx), asfloat(uint4(asuint(_ZPower), asuint(_ZPower), asuint(_ZPower), asuint(_ZPower))), asfloat(v0.zzzz));
    r0.x = asuint(arithmetic).x;
    // DXBC 16: mad r0.z, r0.z, cb2[3].z, v0.x
    arithmetic = mad(asfloat(r0.zzzz), asfloat(uint4(asuint(_XPower), asuint(_XPower), asuint(_XPower), asuint(_XPower))), asfloat(v0.xxxx));
    r0.z = asuint(arithmetic).z;
    // DXBC 17: dp4 r1.x, v0.xyzw, cb1[0].xyzw
    arithmetic = (dot((asfloat(v0.xyzw)).xyzw, (asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0])))).xyzw)).xxxx;
    r1.x = asuint(arithmetic).x;
    // DXBC 18: dp4 r1.y, v0.xyzw, cb1[2].xyzw
    arithmetic = (dot((asfloat(v0.xyzw)).xyzw, (asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2])))).xyzw)).xxxx;
    r1.y = asuint(arithmetic).y;
    // DXBC 19: div r1.xy, r1.xyxx, cb2[1].xzxx
    arithmetic = asfloat(r1.xyxx) / asfloat(uint4(asuint(_WorldSize.x), asuint(_WorldSize.z), asuint(_WorldSize.x), asuint(_WorldSize.x)));
    r1.xy = asuint(arithmetic).xy;
    // DXBC 20: mad r0.yw, r0.yyyy, cb2[3].xxxy, r1.xxxy
    arithmetic = mad(asfloat(r0.yyyy), asfloat(uint4(asuint(_USpeed), asuint(_USpeed), asuint(_USpeed), asuint(_VSpeed))), asfloat(r1.xxxy));
    r0.yw = asuint(arithmetic).yw;
    // DXBC 21: sample_l r1.xyzw, r0.ywyy, t1.xyzw, s1, l(0x00000000)
    arithmetic = _WindTex2.SampleLevel(sampler_WindTex2, (asfloat(r0.ywyy)).xy, (asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))).x).xyzw;
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 22: mul r0.y, r1.x, cb2[2].x
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed), asuint(_WaveSpeed)));
    r0.y = asuint(arithmetic).y;
    // DXBC 23: sincos r1.x, r2.x, r0.y
    sincos(asfloat(r0.yyyy), sineValue, cosineValue);
    r1.x = asuint(sineValue).x;
    r2.x = asuint(cosineValue).x;
    // DXBC 24: mul r0.y, r2.x, cb2[2].y
    arithmetic = asfloat(r2.xxxx) * asfloat(uint4(asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp)));
    r0.y = asuint(arithmetic).y;
    // DXBC 25: mul r0.w, r1.x, cb2[2].y
    arithmetic = asfloat(r1.xxxx) * asfloat(uint4(asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp), asuint(_WaveAmp)));
    r0.w = asuint(arithmetic).w;
    // DXBC 26: mul r1.x, v1.y, cb2[4].x
    arithmetic = asfloat(v1.yyyy) * asfloat(uint4(asuint(_WindPowerSub), asuint(_WindPowerSub), asuint(_WindPowerSub), asuint(_WindPowerSub)));
    r1.x = asuint(arithmetic).x;
    // DXBC 27: mad r0.y, r0.y, r1.x, r0.z
    arithmetic = mad(asfloat(r0.yyyy), asfloat(r1.xxxx), asfloat(r0.zzzz));
    r0.y = asuint(arithmetic).y;
    // DXBC 28: mad r0.x, r0.w, r1.x, r0.x
    arithmetic = mad(asfloat(r0.wwww), asfloat(r1.xxxx), asfloat(r0.xxxx));
    r0.x = asuint(arithmetic).x;
    // DXBC 29: mul r1.xyzw, v0.yyyy, cb1[1].xyzw
    arithmetic = asfloat(v0.yyyy) * asfloat(uint4(asuint(unity_ObjectToWorld[0][1]), asuint(unity_ObjectToWorld[1][1]), asuint(unity_ObjectToWorld[2][1]), asuint(unity_ObjectToWorld[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 30: mad r1.xyzw, cb1[0].xyzw, r0.yyyy, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][0]), asuint(unity_ObjectToWorld[1][0]), asuint(unity_ObjectToWorld[2][0]), asuint(unity_ObjectToWorld[3][0]))), asfloat(r0.yyyy), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 31: mad r0.xyzw, cb1[2].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_ObjectToWorld[0][2]), asuint(unity_ObjectToWorld[1][2]), asuint(unity_ObjectToWorld[2][2]), asuint(unity_ObjectToWorld[3][2]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 32: add r0.xyzw, r0.xyzw, cb1[3].xyzw
    arithmetic = asfloat(r0.xyzw) + asfloat(uint4(asuint(unity_ObjectToWorld[0][3]), asuint(unity_ObjectToWorld[1][3]), asuint(unity_ObjectToWorld[2][3]), asuint(unity_ObjectToWorld[3][3])));
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 33: mul r1.xyzw, r0.yyyy, cb0[77].xyzw
    arithmetic = asfloat(r0.yyyy) * asfloat(uint4(asuint(unity_MatrixVP[0][1]), asuint(unity_MatrixVP[1][1]), asuint(unity_MatrixVP[2][1]), asuint(unity_MatrixVP[3][1])));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 34: mad r1.xyzw, cb0[76].xyzw, r0.xxxx, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][0]), asuint(unity_MatrixVP[1][0]), asuint(unity_MatrixVP[2][0]), asuint(unity_MatrixVP[3][0]))), asfloat(r0.xxxx), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 35: mad r1.xyzw, cb0[78].xyzw, r0.zzzz, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][2]), asuint(unity_MatrixVP[1][2]), asuint(unity_MatrixVP[2][2]), asuint(unity_MatrixVP[3][2]))), asfloat(r0.zzzz), asfloat(r1.xyzw));
    r1.xyzw = asuint(arithmetic).xyzw;
    // DXBC 36: mad o0.xyzw, cb0[79].xyzw, r0.wwww, r1.xyzw
    arithmetic = mad(asfloat(uint4(asuint(unity_MatrixVP[0][3]), asuint(unity_MatrixVP[1][3]), asuint(unity_MatrixVP[2][3]), asuint(unity_MatrixVP[3][3]))), asfloat(r0.wwww), asfloat(r1.xyzw));
    o0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 37: mov o1.xyzw, v1.xyzw
    o1.xyzw = (v1.xyzw).xyzw;
    // DXBC 38: mov o2.xy, v2.xyxx
    o2.xy = (v2.xyxx).xy;
    // DXBC 39: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    result.color0.xyzw = asfloat(o1).xyzw;
    result.texcoord0.xy = asfloat(o2).xy;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 1
// Native fragment blob 3, parameter blob 2, DXBC SHA256 dc9e871890ea23eac77c3bd8e8d30dd831b04b2f55fc27363ecdfcbd65ac1c6a
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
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
    v1.xyzw = asuint(input.color0.xyzw);
    v2.xy = asuint(input.texcoord0.xy);
    // DXBC 0: sample_b r0.xyzw, v2.xyxx, t0.xyzw, s0, cb0[5].x
    arithmetic = _MainTex.SampleBias(sampler_MainTex, (asfloat(v2.xyxx)).xy, (asfloat(uint4(asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x), asuint(_GlobalMipBias.x)))).x).xyzw;
    r0.xyzw = asuint(arithmetic).xyzw;
    // DXBC 1: add r1.x, r0.w, l(0xbf4ccccd)
    arithmetic = asfloat(r0.wwww) + asfloat(uint4(0xbf4ccccdu, 0xbf4ccccdu, 0xbf4ccccdu, 0xbf4ccccdu));
    r1.x = asuint(arithmetic).x;
    // DXBC 2: mov o0.xyzw, r0.xyzw
    o0.xyzw = (r0.xyzw).xyzw;
    // DXBC 3: lt r0.x, r1.x, l(0x00000000)
    r0.x = ((uint4(asfloat(r1.xxxx) < asfloat(uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u))) * 0xffffffffu)).x;
    // DXBC 4: discard_nz r0.x
    if ((r0.xxxx).x != 0u) discard;
    // DXBC 5: ret
    return asfloat(o0);
}
#endif

#if LIVE_STAGE_VERTEX_PROGRAM == 2
// Native vertex blob 5, parameter blob 4, DXBC SHA256 00ea607cc6069d224989fdec4e6e091170b473d08fc40ba271d9cc710eb77f29
struct LiveStageAttributes
{
    float4 position0 : POSITION0;
};
LiveStageVaryings LiveStageVertex(LiveStageAttributes input)
{
    uint4 o0 = 0u;
    uint4 v0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    v0.xyzw = asuint(input.position0);
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    LiveStageVaryings result = (LiveStageVaryings)0;
    result.positionCS.xyzw = asfloat(o0).xyzw;
    return result;
}
#endif

#if LIVE_STAGE_FRAGMENT_PROGRAM == 3
// Native fragment blob 6, parameter blob 4, DXBC SHA256 7300b50c2b1f1eed5d588fd516975db8ae37fbc2d58fa385e4bcbdb9816e2a1b
float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0
{
    uint4 o0 = 0u;
    precise float4 arithmetic = 0.0;
    float4 sineValue = 0.0, cosineValue = 0.0;
    // DXBC 0: mov o0.xyzw, l(0x00000000,0x00000000,0x00000000,0x00000000)
    o0.xyzw = (uint4(0x00000000u, 0x00000000u, 0x00000000u, 0x00000000u)).xyzw;
    // DXBC 1: ret
    return asfloat(o0);
}
#endif
