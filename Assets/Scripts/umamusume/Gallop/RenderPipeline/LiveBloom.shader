// 1:1 port of the game's bloom (Gallop/ImageEffects/FastBloom + Rich/PostBloom_Rich "BLOOM").
// The game runs a custom DofDiffusionBloomOverlay pass; for a live with an empty HdrBloom track
// (e.g. song 1083) it uses the default DofDiffusionBloomOverlayParam: BloomThreshold 0.925,
// BloomIntensity 8.0, BloomBlurSize 2.0, BloomBlendMode = Screen. The FastBloom algorithm is:
//   DownSample (4-tap box + hard threshold) -> separable Gaussian blur (V/H, iterated) ->
//   composite over the scene with a SCREEN blend scaled by intensity.
// Authentic values + provenance: decoded/LIVE_POST_AMBIENT_BODIES.md, decoded/BULB_GLOW_FIX.md.
Shader "Hidden/Gallop/LiveBloom"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    // _BlitTexture, sampler_LinearClamp, Vert(), Varyings come from Blit.hlsl, but it does NOT
    // declare the texel-size uniforms for TEXTURE2D_X — declare them here.
    float4 _BlitTexture_TexelSize;
    TEXTURE2D_X(_BloomTex);
    float4 _BloomTex_TexelSize;

    float  _Threshold;     // BloomThreshold (0.925)
    float  _Intensity;     // BloomIntensity (8.0)
    float  _BlurSize;      // BloomBlurSize  (2.0) -> blur tap spread
    float  _BlendMode;     // 0 = Screen (game default), 1 = Add
    float4 _DimmerColor;   // PostBloom_Rich _DimmerColor (white)

    half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

    // Pass 0 — DownSample (4-tap box) + HARD bright-pass (the game's FastBloom "DownSample").
    // CRITICAL: use a hard luminance threshold and scale the COLOR by the over-threshold fraction.
    // The game's bright-pass keeps only (lum - 0.925); for a warm bulb at brightness 1.0 that is just
    // ~0.075 of the colour, so intensity 8 in the composite produces a CONTAINED warm glow. (An earlier
    // soft-knee that scaled the colour by a much larger factor made the bloom ~8x too big -> full-frame
    // wash.) Hue is preserved by scaling the whole colour, not per-channel subtracting.
    half4 FragPrefilter(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        float2 t  = _BlitTexture_TexelSize.xy; // source (camera) texel; writing to 1/4-res dst => box downsample
        half3 c  = SampleSrc(uv + t * float2(-1, -1));
        c += SampleSrc(uv + t * float2( 1, -1));
        c += SampleSrc(uv + t * float2(-1,  1));
        c += SampleSrc(uv + t * float2( 1,  1));
        c *= 0.25;
        half br      = max(c.r, max(c.g, c.b));
        half contrib = max(br - _Threshold, 0.0) / max(br, 1e-4); // hard threshold, hue-preserving
        c *= contrib;
        return half4(c, 1);
    }

    static const half kW[5] = { 0.227027h, 0.1945946h, 0.1216216h, 0.0540541h, 0.0162162h };

    half4 BlurDir(float2 uv, float2 dir)
    {
        float2 step = dir * _BlurSize;
        half3 c = SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv).rgb * kW[0];
        UNITY_UNROLL
        for (int k = 1; k < 5; k++)
        {
            c += SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv + step * k).rgb * kW[k];
            c += SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv - step * k).rgb * kW[k];
        }
        return half4(c, 1);
    }

    // Pass 1 — horizontal blur (reads _BloomTex = current bloom RT).
    half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(_BloomTex_TexelSize.x, 0)); }
    // Pass 2 — vertical blur.
    half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, _BloomTex_TexelSize.y)); }

    // Pass 3 — composite bloom over the scene. Screen blend = base + bloom*(1-base): HDR-safe
    // (never darkens HDR cores) and matches the soft, non-clipping look of the game's Screen mode.
    half4 FragComposite(Varyings i) : SV_Target
    {
        float2 uv  = i.texcoord;
        half3 base = SampleSrc(uv);
        half3 bloom = SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv).rgb * _Intensity * _DimmerColor.rgb;
        half3 outc = (_BlendMode < 0.5)
            ? base + bloom * saturate(1.0 - base)   // Screen (game default)
            : base + bloom;                          // Add
        return half4(outc, 1);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "Prefilter"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragPrefilter
            ENDHLSL
        }
        Pass
        {
            Name "BlurH"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragBlurH
            ENDHLSL
        }
        Pass
        {
            Name "BlurV"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragBlurV
            ENDHLSL
        }
        Pass
        {
            Name "Composite"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragComposite
            ENDHLSL
        }
    }
    Fallback Off
}
