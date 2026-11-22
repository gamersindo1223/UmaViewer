// Exact October FlipScreen shader programs from pathID4122602705241682260.
// shader_dec.bundle SHA2567decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
// Native mesh entry retains object/VP inputs for direct native-reference tests. The
// LIVE_FRAMEBUFFER_PROCEDURAL variant changes only fullscreen transport: URP RTHandle
// draws provide a triangle and logical source rectangle without touching camera matrices.
#ifndef LIVE_NATIVE_FLIP_SCREEN_INCLUDED
#define LIVE_NATIVE_FLIP_SCREEN_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST;
float4 _MainTex_TexelSize;
CBUFFER_END
float _fixScale, _lowResFixScaleX, _lowResFixScaleY, _lowResOffsetX, _lowResOffsetY, _ScreenScale;
float4 _LiveSourceScaleBias;
float4 _LiveSourceClamp;
struct NativeFlipInput { float4 position : POSITION; float2 uv : TEXCOORD0; uint vertexID : SV_VertexID; };
struct NativeFlipOutput { float2 uv : TEXCOORD0; float4 position : SV_POSITION; };
NativeFlipOutput LiveNativeFlipVertex(NativeFlipInput input)
{
    NativeFlipOutput output;
#if defined(LIVE_FRAMEBUFFER_PROCEDURAL)
#if LIVE_NATIVE_FLIP_PASS == 9
    // Native pass9 scales the full quad. A scaled oversized triangle would extend
    // above that quad; six vertices preserve the authored geometry clip boundary.
    uint corner = input.vertexID == 0 ? 0 : input.vertexID == 1 ? 1 : input.vertexID == 2 ? 2
        : input.vertexID == 3 ? 2 : input.vertexID == 4 ? 1 : 3;
    float2 quad = float2(corner & 1, (corner >> 1) & 1);
    output.position = float4(quad * 2.0 - 1.0, UNITY_NEAR_CLIP_VALUE, 1);
#if UNITY_UV_STARTS_AT_TOP
    float2 uv = float2(quad.x, 1.0 - quad.y);
#else
    float2 uv = quad;
#endif
#else
    output.position = GetFullScreenTriangleVertexPosition(input.vertexID);
    float2 uv = GetFullScreenTriangleTexCoord(input.vertexID);
#endif
#else
    // Programs1/4/5/6/8/10/11/13/15: objectToWorld followed by VP;
    // native blit uses these same engine matrices, not an invented projection.
    precise float4 world = mul(unity_ObjectToWorld, float4(input.position.xyz, 1));
    output.position = mul(UNITY_MATRIX_VP, world);
    float2 uv = input.uv;
#endif
    precise float2 mapped = mad(uv, _MainTex_ST.xy, _MainTex_ST.zw);
#if LIVE_NATIVE_FLIP_PASS == 1
    output.uv = float2(mapped.x, 1.0 - mapped.y); // VS4
#elif LIVE_NATIVE_FLIP_PASS == 2
    output.uv = float2(1.0 - mapped.y, mapped.x); // VS5
#elif LIVE_NATIVE_FLIP_PASS == 3
    output.uv = float2(mapped.y, 1.0 - mapped.x); // VS6
#elif LIVE_NATIVE_FLIP_PASS == 4
    // VS8: y*fixScale - fixScale*.5, NO added .5.
    output.uv = float2(mapped.x, mad(mapped.y, _fixScale, -(_fixScale * .5)));
#elif LIVE_NATIVE_FLIP_PASS == 5
    output.uv = float2(mapped.x, _MainTex_TexelSize.y < 0 ? 1.0 - mapped.y : mapped.y); // VS10
#elif LIVE_NATIVE_FLIP_PASS == 7
    // VS11. Native _lowResOffsetX is set by C# but not read by this program.
    precise float x = mapped.x * _lowResFixScaleX;
    output.uv.x = mad(-(_lowResFixScaleX - 1.0), .5, x);
    precise float y = mad(mapped.y, _lowResFixScaleY, -(_lowResFixScaleY - 1.0));
    output.uv.y = y + _lowResOffsetY;
#elif LIVE_NATIVE_FLIP_PASS == 9
    output.uv = mapped;
    output.position.y *= _ScreenScale; // VS15: geometry scale, NOT texture crop.
#else
    output.uv = mapped; // VS1 for0/6; VS13 does not read UV for black pass8.
#endif
    return output;
}
float4 LiveNativeFlipFragment(NativeFlipOutput input) : SV_Target
{
#if LIVE_NATIVE_FLIP_PASS == 8
    return float4(0, 0, 0, 1); // PS14
#else
#if LIVE_NATIVE_FLIP_PASS == 4 || LIVE_NATIVE_FLIP_PASS == 7
    if (input.uv.y < 0.0 || 1.0 < input.uv.y) return float4(0, 0, 0, 1); // PS9, before sampling/transport clamp.
#endif
    float2 uv = input.uv;
#if defined(LIVE_FRAMEBUFFER_PROCEDURAL)
    // Viewer transport only: map the already-native transformed logical UV to its
    // rectangle in a padded allocation, clamp to the logical texture's edge texels.
    uv = mad(uv, _LiveSourceScaleBias.xy, _LiveSourceScaleBias.zw);
    uv = clamp(uv, _LiveSourceClamp.xy, _LiveSourceClamp.zw);
#endif
    return _MainTex.Sample(sampler_MainTex, uv); // PS3, exact RGBA (no sRGB math added).
#endif
}
#endif
