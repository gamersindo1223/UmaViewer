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

    // Pass 0 — DownSample (4-tap box) + bright-pass. The 1083 blink palettes peak at brightness 1.0
    // with warm hue (e.g. (1.0, 0.744, 0.552)); a per-channel subtract at 0.925 would bias the bloom
    // pure-red. Use a soft-knee on max-channel brightness and scale the COLOR by the contribution so
    // the warm hue is preserved (faithful reconstruction of the FastBloom bright-pass; the authentic
    // BloomThreshold 0.925 / Intensity 8 / Screen composite are exact). Knee = half the threshold.
    half4 FragPrefilter(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        float2 t  = _BlitTexture_TexelSize.xy; // source (camera) texel; writing to 1/4-res dst => box downsample
        half3 c  = SampleSrc(uv + t * float2(-1, -1));
        c += SampleSrc(uv + t * float2( 1, -1));
        c += SampleSrc(uv + t * float2(-1,  1));
        c += SampleSrc(uv + t * float2( 1,  1));
        c *= 0.25;
        half br   = max(c.r, max(c.g, c.b));
        half knee = max(_Threshold * 0.5, 1e-4);
        half soft = clamp(br - _Threshold + knee, 0.0, 2.0 * knee);
        soft = soft * soft / (4.0 * knee);
        half contrib = max(soft, br - _Threshold) / max(br, 1e-4);
        c *= max(contrib, 0.0);        // preserve hue, smooth knee, keep HDR over-range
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
