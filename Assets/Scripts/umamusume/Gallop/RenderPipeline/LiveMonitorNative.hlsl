// October shader_dec.bundle monitor family, DXBC vertex/pixel programs (native path IDs
// recorded in each ShaderLab wrapper). Ordinary, mirror, overlay, shadow and excluded-projector
// passes are separate native programs, not a universal unlit replacement.
#ifndef UMAVIEWER_LIVE_MONITOR_NATIVE_INCLUDED
#define UMAVIEWER_LIVE_MONITOR_NATIVE_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_FadeTex); SAMPLER(sampler_FadeTex);
TEXTURE2D(_FilterTex); SAMPLER(sampler_FilterTex);
TEXTURE2D(_OverlayTex); SAMPLER(sampler_OverlayTex);
TEXTURE2D(_FilmGrainTex); SAMPLER(sampler_FilmGrainTex);
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST, _FilterTex_ST, _FadeTex_ST;
float _Alpha;
float4 _ColorFade, _BaseColor, _UVAdjust, _OverlayTex_ST, _FilmGrainTex_ST;
float _MonitorColorIntensity;
CBUFFER_END
float4 _Global_FogColor, _Global_FogMinDistance, _Global_FogLength, _Global_FogWorld_Origin;
float _Global_MaxDensity, _Global_MaxHeight;

struct MonitorAttributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
struct MonitorVaryings
{
    float4 positionCS : SV_POSITION;
    float4 uv : TEXCOORD0;
    float4 secondaryUV : TEXCOORD1;
    float2 fog : TEXCOORD2;
};
MonitorVaryings MonitorVertex(MonitorAttributes v)
{
    MonitorVaryings o = (MonitorVaryings)0;
    o.positionCS = TransformObjectToHClip(v.positionOS);
    o.uv.xy = (v.uv * _MainTex_ST.xy + _MainTex_ST.zw) * _UVAdjust.xy + _UVAdjust.zw;
    o.uv.zw = v.uv * _FilterTex_ST.xy + _FilterTex_ST.zw;
    o.secondaryUV.xy = v.uv * _FadeTex_ST.xy + _FadeTex_ST.zw;
    o.secondaryUV.zw = v.uv * _OverlayTex_ST.xy + _OverlayTex_ST.zw;
    return o;
}
MonitorVaryings MonitorMirrorVertex(MonitorAttributes v)
{
    MonitorVaryings o = MonitorVertex(v);
    // Native SimpleMirrorCaster deliberately does not apply _UVAdjust.
    o.uv.xy = v.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    return o;
}
float4 MonitorBase(float2 uv)
{
    float4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
    c.rgb = c.rgb + _BaseColor.a * (c.rgb * c.a + _BaseColor.rgb * (1 - c.a) - c.rgb);
    return c;
}
float3 MonitorColorFade(float3 rgb) { return rgb * _ColorFade.a + _ColorFade.rgb * (1 - _ColorFade.a); }
float4 MonitorFragment(MonitorVaryings i) : SV_Target
{
    float4 c = MonitorBase(i.uv.xy);
    float3 next = SAMPLE_TEXTURE2D(_FadeTex, sampler_FadeTex, i.secondaryUV.xy).rgb;
    c.rgb = MonitorColorFade(c.rgb + _Alpha * (next - c.rgb));
#if defined(LIVE_MONITOR_OVERLAY)
    // OverlayGlayAlpha: RED is monochrome value, GREEN is opacity. Not luminance or A.
    float2 overlay = SAMPLE_TEXTURE2D(_OverlayTex, sampler_OverlayTex, i.secondaryUV.zw).rg;
    c.rgb = c.rgb * (1 - overlay.g) + overlay.r * overlay.g;
#endif
    c.rgb *= SAMPLE_TEXTURE2D(_FilterTex, sampler_FilterTex, i.uv.zw).rgb * 2;
    return c; // native alpha remains the primary sample's A, not colorFade/crossfade/filter A.
}
float4 MonitorAdditiveMirrorFragment(MonitorVaryings i) : SV_Target
{
    float4 c = MonitorBase(i.uv.xy);
    c.rgb = MonitorColorFade(c.rgb);
    return c; // native mirror omits filter, crossfade and RGB doubling.
}
float4 MonitorShadowVertex(MonitorAttributes v) : SV_POSITION { return TransformObjectToHClip(v.positionOS); }
float4 MonitorShadowFragment() : SV_Target { return 0; }
// Native Projector pass for these receivers is explicitly degenerate (DXBC vs/ps mov 0).
// The receiver is EXCLUDED from projector redraw, while its ordinary and mirror passes above render.
float4 MonitorExcludedProjectorVertex(MonitorAttributes v) : SV_POSITION { return 0; }
float4 MonitorExcludedProjectorFragment() : SV_Target { return 0; }

MonitorVaryings MonitorFogVertex(MonitorAttributes v)
{
    MonitorVaryings o = (MonitorVaryings)0;
    float3 world = TransformObjectToWorld(v.positionOS);
    o.positionCS = TransformWorldToHClip(world);
    o.uv.xy = v.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    o.secondaryUV.xy = v.uv * _FilmGrainTex_ST.xy + _FilmGrainTex_ST.zw;
    float3 ellipsoid = (world - _Global_FogWorld_Origin.xyz - _Global_FogMinDistance.xyz) / _Global_FogLength.xyz;
    float distance = (-TransformWorldToView(world).z - _Global_FogMinDistance.w) / _Global_FogLength.w;
    o.fog = float2(saturate(distance + dot(abs(ellipsoid), abs(ellipsoid))), world.y / _Global_MaxHeight);
    return o;
}
float4 MonitorFogFragment(MonitorVaryings i) : SV_Target
{
    // Native 10000-wide UV border ramp, not a hard clip or sampler wrap assumption.
    float4 border = saturate(float4(max(i.uv.xy - 1, 0), max(-i.uv.xy, 0)) * 10000);
    float inBounds = 1 - min(border.x + border.y + border.z + border.w, 1);
    float3 rgb = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv.xy).rgb
        * SAMPLE_TEXTURE2D(_FilmGrainTex, sampler_FilmGrainTex, i.secondaryUV.xy).rgb * inBounds;
    float amount = saturate((1 - i.fog.x) * (1 - i.fog.y) + _Global_MaxDensity);
    return float4((amount * (rgb - _Global_FogColor.rgb) + _Global_FogColor.rgb) * _MonitorColorIntensity, 1);
}
#endif
