// Source: October shader_dec.bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
// CyalumeDefault VS b8253734c08a0ee81a6094346a8da1b12e0714df084cc4e2718afd7f2ed7a8c2;
// HQ VS 9a23c507ff07be2d7dd6a01bc9d7ae374478e6e4edc9bf14beb65dd0a7b45ea5;
// Mob VS b822745a5785c7de32af0abbb7def510805afa06e42f3687351b0830959e6d90.
#ifndef UMAVIEWER_NATIVE_CROWD_INCLUDED
#define UMAVIEWER_NATIVE_CROWD_INCLUDED
// Direct SampleBias keeps the native bias exactly once (Core's sampling macros add it again).
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST;
CBUFFER_END
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
float2 _GlobalMipBias;
float4x4 _CyalumeGroupMatrix[11];
float4x4 _MobGroupMatrix[11];
float4 _CyalumeMaskPosArray[10];
float4 _MobMaskPosArray[10];
float4 _MobColor;
struct CrowdAttributes
{
    float4 position : POSITION;
    float2 uv : TEXCOORD0;
    float2 pivotXY : TEXCOORD1;
    float2 pivotZGroup : TEXCOORD2;
    float4 color : COLOR0;
};
struct CrowdVaryings
{
    float4 position : SV_POSITION;
    float2 uv : TEXCOORD0;
    float4 color : TEXCOORD1;
};
float CrowdMask(float2 originalWorldXZ, float4 mask)
{
    // HQ/Mob VS: mask uses ORIGINAL pre-group position; threshold is raw binary32
    // 0x38d1b717 and hard inside/outside test, not a softened falloff or opacity.
    float enabled = mask.w >= asfloat(0x38d1b717u) ? 0.0 : 1.0;
    float2 delta = originalWorldXZ - mask.xz;
    float distance = sqrt(dot(delta, delta));
    return distance * mask.w >= 1.0 ? 1.0 : enabled;
}
CrowdVaryings CrowdVertex(CrowdAttributes input)
{
    CrowdVaryings output;
    float3 pivot = float3(input.pivotXY, input.pivotZGroup.x);
    int group = (int)input.pivotZGroup.y;
    float4 relative = input.position - float4(pivot, 0.0);
#if LIVE_CROWD_KIND == 2
    float3 position = mul(_MobGroupMatrix[group], relative).xyz + pivot;
#else
    float3 position = mul(_CyalumeGroupMatrix[group], relative).xyz + pivot;
#endif
    float4 world = mul(unity_ObjectToWorld, float4(position, 1.0));
    output.position = mul(unity_MatrixVP, world);
    output.uv = input.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    output.color = input.color;
#if LIVE_CROWD_KIND == 2
    // Native Mob multiplies RGB only; its alpha remains the authored vertex alpha.
    output.color.rgb *= _MobColor.rgb;
#endif
#if LIVE_CROWD_KIND != 0
    float2 originalWorldXZ = mul(unity_ObjectToWorld, input.position).xz;
    [unroll] for (int i = 0; i < 10; i++)
    {
#if LIVE_CROWD_KIND == 2
        output.color *= CrowdMask(originalWorldXZ, _MobMaskPosArray[i]);
#else
        output.color *= CrowdMask(originalWorldXZ, _CyalumeMaskPosArray[i]);
#endif
    }
#endif
    return output;
}
float4 CrowdFragment(CrowdVaryings input) : SV_Target
{
    float4 texel = _MainTex.SampleBias(sampler_MainTex, input.uv, _GlobalMipBias.x);
#if LIVE_CROWD_KIND == 1
    // HQ PS783a2528..: clip texture RGB magnitude<0x3a83126f, NOT alpha.
    clip(sqrt(dot(texel.rgb, texel.rgb)) - asfloat(0x3a83126fu));
    return float4(texel.rgb * input.color.rgb, asfloat(0x3dcccccdu));
#elif LIVE_CROWD_KIND == 2
    // Mob PSf72b3ea4..: alpha cut0.3, full RGBA output.
    float4 result = texel * input.color;
    clip(result.a - asfloat(0x3e99999au));
    return result;
#else
    // Default PS223615b2..: texture*vertex, all RGBA; no HQ clipping.
    return texel * input.color;
#endif
}
// Authored Projector pass blobs5/6 are deliberately zero-output, not a missing port.
float4 CrowdProjectorVertex(float4 position : POSITION) : SV_POSITION { return 0.0; }
float4 CrowdProjectorFragment() : SV_Target { return 0.0; }
#endif
