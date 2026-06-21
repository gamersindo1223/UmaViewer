// VERBATIM port of Gallop/ImageEffects/FastBloom — translated instruction-by-instruction from the decoded
// DXBC (decoded_windows/_assets/shaders_disasm/Gallop__ImageEffects__FastBloom.dxasm.txt). Replaces the earlier
// hand-reconstruction (which over-bloomed at the authentic intensity, forcing a 0.35 down-scale that under-glew
// the wides). The game's pipeline is: DownSample (4-tap box + bright-pass) -> BlurVertical (9-tap) -> Blur-
// Horizontal (9-tap, * intensity) -> Bloom composite (Screen). ONE V+H iteration (not ping-pong) = contained.
// Authentic params: BloomThreshold 0.925 / BloomIntensity 8 / BloomBlurSize 2 / Screen (DofDiffusionBloomOverlayParam).
Shader "Hidden/Gallop/LiveBloom"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    float4 _BlitTexture_TexelSize;
    TEXTURE2D_X(_BloomTex);
    float4 _BloomTex_TexelSize;

    float  _Threshold;     // BloomThreshold (0.925) = dxasm cb0[140].z
    float  _Intensity;     // BloomIntensity (8.0)   = dxasm cb0[140].w
    float  _BlurSize;      // BloomBlurSize  (2.0)    -> per-tap UV step scale (dxasm cb0[140].xy)
    float  _BlendMode;     // 0 = Screen (game default), 1 = Add
    float4 _DimmerColor;   // PostBloom_Rich _DimmerColor (white)

    half3 SampleSrc(float2 uv)   { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }
    half3 SampleBloom(float2 uv) { return SAMPLE_TEXTURE2D_X(_BloomTex,   sampler_LinearClamp, uv).rgb; }

    // FastBloom kernel (dxasm prog 5/7): center + taps at texel offsets 1,2,3,5; weights sum to 1.0.
    // (0.225 + 2*(0.15+0.11+0.075+0.0525) = 1.0)
    static const half  kW[5] = { 0.225h, 0.15h, 0.11h, 0.075h, 0.0525h };
    static const half  kT[5] = { 0.0h,   1.0h,  2.0h,  3.0h,   5.0h    };

    // Pass 0 — DownSample + bright-pass (dxasm prog 2/3): 4-tap box average, then HARD per-channel threshold
    // subtract `max(c - threshold, 0)` (NOT a hue-preserving divide). Source texel = _BlitTexture; writing to a
    // half/quarter-res dst -> the 4 taps at ±0.5 src texel are a box downsample. Intensity is applied later.
    half4 FragPrefilter(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        float2 t  = _BlitTexture_TexelSize.xy * 0.5;
        half3 c  = SampleSrc(uv + float2( t.x,  t.y));
        c += SampleSrc(uv + float2(-t.x,  t.y));
        c += SampleSrc(uv + float2( t.x, -t.y));
        c += SampleSrc(uv + float2(-t.x, -t.y));
        c *= 0.25;
        c = max(c - _Threshold, 0.0h);   // dxasm: mad ...*0.25 - threshold; max(.,0)
        return half4(c, 1);
    }

    // Separable 9-tap blur (dxasm prog 4/5 vertical, prog 6/7 horizontal). Reads _BloomTex.
    half3 Blur9(float2 uv, float2 dir)
    {
        float2 step = dir * _BlurSize;
        half3 c = SampleBloom(uv) * kW[0];
        UNITY_UNROLL
        for (int k = 1; k < 5; k++)
        {
            c += SampleBloom(uv + step * kT[k]) * kW[k];
            c += SampleBloom(uv - step * kT[k]) * kW[k];
        }
        return c;
    }

    // Pass 1 — BlurVertical.
    half4 FragBlurV(Varyings i) : SV_Target { return half4(Blur9(i.texcoord, float2(0, _BloomTex_TexelSize.y)), 1); }
    // Pass 2 — BlurHorizontal.
    half4 FragBlurH(Varyings i) : SV_Target { return half4(Blur9(i.texcoord, float2(_BloomTex_TexelSize.x, 0)), 1); }

    // Pass 3 — Bloom composite (dxasm prog 0/1). Screen blend = 1 - (1-scene)(1-bloom) = scene + bloom - scene*bloom.
    // Intensity (cb0[140].w) is applied to the bloom here (the game bakes it into the blur; equivalent pre-Screen).
    half4 FragComposite(Varyings i) : SV_Target
    {
        float2 uv  = i.texcoord;
        half3 scene = SampleSrc(uv);
        half3 bloom = SampleBloom(uv) * _Intensity * _DimmerColor.rgb;
        half3 outc = (_BlendMode < 0.5)
            ? scene + bloom - scene * bloom   // Screen (game default)
            : scene + bloom;                  // Add
        return half4(outc, 1);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass { Name "Prefilter"  HLSLPROGRAM #pragma vertex Vert #pragma fragment FragPrefilter ENDHLSL }
        Pass { Name "BlurV"      HLSLPROGRAM #pragma vertex Vert #pragma fragment FragBlurV     ENDHLSL }
        Pass { Name "BlurH"      HLSLPROGRAM #pragma vertex Vert #pragma fragment FragBlurH     ENDHLSL }
        Pass { Name "Composite"  HLSLPROGRAM #pragma vertex Vert #pragma fragment FragComposite ENDHLSL }
    }
    Fallback Off
}
