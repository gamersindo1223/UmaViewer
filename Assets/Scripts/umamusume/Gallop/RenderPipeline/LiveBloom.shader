// 1:1 reconstruction of the game's live glow = Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich
// (the Diffusion+Bloom path of DofDiffusionBloomOverlay). Song 1083 drives this via
// postEffectBloomDiffusionKeys (23 keys). Verified instruction-by-instruction from the decoded DXBC
// (decoded_windows/_assets/shaders_disasm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.dxasm.txt)
// + the authoritative 1083 .cutt track (extracted_1083/son1083_camera.full.json). See
// scratchpad/step0_bloom_groundtruth.md.
//
// THE REAL STRUCTURE = TWO blurred layers screen-composited over the scene (UmaViewer previously had ONE):
//   1. BLOOM     — tight bright-pass (threshold 0.79-0.85), blur 3-4, ×intensity(10), Screen.
//   2. DIFFUSION — wide soft "Orton" glow: low bright-pass (threshold 0.10-0.20) so it catches midtones/skin,
//                  blur 1-5.1, ×DiffusionBright(1.0), Screen. THIS is the soft warm atmosphere the official
//                  frames have and UmaViewer lacked (the "skin/toon + overall color" gap).
// Then the diffusion colour operator (DiffusionBright -> DiffusionSaturation -> DiffusionContrast about 0.5,
// luma 0.2125/0.7154/0.0721) — near-identity for 1083 but driven from the track so it's data-driven.
//
// Separable Gaussian = the game's exact 9-tap kernel (DXBC programs 1&2):
//   center 0.204164, ±1 0.180174, ±2 0.123832, ±3 0.066282, ±4 0.027631.
Shader "Hidden/Gallop/LiveBloom"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    // _BlitTexture, sampler_LinearClamp, Vert(), Varyings come from Blit.hlsl; the texel-size uniforms
    // for the extra TEXTURE2D_X targets are declared here.
    float4 _BlitTexture_TexelSize;
    TEXTURE2D_X(_BloomTex);     float4 _BloomTex_TexelSize; // blurred BLOOM layer (composite input)
    TEXTURE2D_X(_DiffTex);                                   // blurred DIFFUSION layer (composite input)

    float  _Threshold;     // bright-pass threshold — set to BloomThreshold or DiffusionThreshold per chain (C#)
    float  _Intensity;     // BloomIntensity (10) — scales the BLOOM layer at composite
    float  _BlurSize;      // blur tap spread — set to BloomBlurSize or DiffusionBlurSize per chain (C#)
    float  _BlendMode;     // 0 = Screen (BloomScreenBlendMode, 1083 value), 1 = Add
    float4 _DimmerColor;   // PostDiffusionBloom_Rich final ×cb1[1] (_DimmerColor, white)
    // Diffusion colour operator (DXBC program 3 lines 215-220). All 1.0 => identity.
    float  _DiffBright;    // DiffusionBright
    float  _DiffSat;       // DiffusionSaturation
    float  _DiffContrast;  // DiffusionContrast
    // Reconstruction scales mapping the authentic glow magnitude onto our ~LDR screen composite (the game's
    // bright-pass NORMALIZATION is compiled + its scene is more HDR, so a literal ×intensity mis-blooms here).
    // SPLIT 2026-06-23 (was one `_GlowScale 0.06`): the official frames have bright source POPS everywhere
    // (>0.85 luma = 6-23% of pixels) that a single weak scale couldn't produce without the wide diffusion
    // flooding midtones. The TIGHT bloom is gated by its 0.85 extraction threshold (only genuine bright
    // sources survive), so `_BloomScale` can be HIGH to pop LEDs/lanterns to white cores WITHOUT lifting
    // midtones; `_DiffScale` stays LOW so the wide diffusion is only a subtle shadow-fill veil. Both
    // calibrated to D:/ppap/frames. Read as GLOBALS so they tune without a material rebuild.
    float  _BloomScale;
    float  _DiffScale;

    // --- PostFilm directional vignette (decoded Overlay.Blit + Gallop/ImageEffects/Rich/PostBlit_Rich pass
    // FRAG_POSTFILM2_INVERSE_VIGNETTE). The game stacks coloured vignettes (PostFilmMode VignetteAdd/Lerp/Mul,
    // SetColor(193)=postFilmOffsetParam directional, SetColor(195..198)=tint colours). 1083 uses VignetteAdd warm
    // tints (yellow/magenta/orange) on a VERTICAL band (offsetParam≈(0,0.8) → top+bottom). URP's radial Vignette
    // can only DARKEN — it can't reproduce the warm ADD — so it's done here, pre-combined on the CPU into one
    // additive term + one multiply (darken) term, masked by the per-axis directional gradient. No-op when a==0.
    float4 _PostVigAdd;    // rgb = Σ color·power for Add layers ; a = strength
    float4 _PostVigMul;    // rgb = darken tint for Mul layers   ; a = strength
    float4 _PostVigParam;  // x=offsetX y=offsetY (per-axis weight) , z=inner radius , w=falloff width

    static const half3 kLuma = half3(0.2125h, 0.7154h, 0.0721h);

    // Directional vignette mask: 0 in the bright centre, ramps to 1 toward the edges. postFilmOffsetParam
    // (_PostVigParam.xy) is the per-axis BAND WIDTH — a larger value pushes the band's inner edge further toward
    // centre (so the dark/warm region is wider); 0 on an axis = no band there (1083 offsetParam.x=0 → vertical
    // top/bottom band only). _PostVigParam.z = width scale (🔧 magnitude of the band), .w = inner softness floor.
    half PostVigMask(float2 uv)
    {
        float2 ad = abs(uv - 0.5) * 2.0;                               // 0 centre .. 1 edge, per axis
        float2 inner = saturate(1.0 - _PostVigParam.xy * _PostVigParam.z);
        float  mx = smoothstep(inner.x, 1.0, ad.x);
        float  my = smoothstep(inner.y, 1.0, ad.y);
        return (half)max(mx, my);
    }

    half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

    // Pass 0 — DownSample (4-tap box) + HARD hue-preserving bright-pass at _Threshold.
    // contrib = max(br - _Threshold, 0)/br keeps colour hue and passes only the over-threshold fraction
    // (the game's per-layer bright extraction; a low threshold catches midtones for the diffusion glow).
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
        half contrib = max(br - _Threshold, 0.0) / max(br, 1e-4);
        c *= contrib;
        return half4(c, 1);
    }

    // The game's separable Gaussian (9-tap): center + 4 symmetric pairs. kW[0]=center.
    static const half kW[5] = { 0.204164h, 0.180174h, 0.123832h, 0.066282h, 0.027631h };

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

    // Pass 1 — horizontal blur (reads _BloomTex = current layer RT).
    half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(_BloomTex_TexelSize.x, 0)); }
    // Pass 2 — vertical blur.
    half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, _BloomTex_TexelSize.y)); }

    half3 ScreenB(half3 a, half3 b) { return a + b - a * b; }  // standard Screen: a + b*(1-a)

    // Pass 3 — composite. ARCHITECTURAL HDR PIPELINE (2026-06-24): the glow is added to the scene HDR-ADDITIVELY
    // and left UNCLAMPED so genuine HDR sources (LED/lantern/wash driven >1 by the blink system) and their bloom
    // halo stay >1 into the URP tonemap (Neutral), which compresses them to bright white POPS while LDR midtones/
    // dancers roll off cleanly (no wash):
    //   glow = bloom*intensity*BloomScale + diffusion*DiffBright*DiffScale   (combined glow source)
    //   res  = scene + glow                                                  (additive, no clamp/saturate)
    //   res  = bright -> saturation -> contrast (diffusion colour op; near-identity for 1083 -> skipped)
    // Replaces the old LDR `ScreenB(scene, saturate(glow))`, which for an HDR scene>1 computed scene+glow*(1-scene)
    // with (1-scene)<0 — REDUCING bright sources back toward ~1.0 and saturate()-clamping the bloom, so HDR
    // sources reached the tonemap pre-crushed and NOTHING popped (verified in-engine: ScreenB gave hi≈0 at a
    // festival frame with sources at 4.0; additive gave hi 0.10-0.16, matching the official's per-frame pop).
    // The 1.0 bloom bright-pass floor (BloomHdrFloor) gates the tight bloom to genuine >1 sources, so the
    // additive term can't lift the LDR characters. Calibrate magnitude via BloomScale/DiffScale, not the blend.
    half4 FragComposite(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        half3 scene  = SampleSrc(uv);
        half3 bloomL = SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv).rgb;
        half3 diffL  = SAMPLE_TEXTURE2D_X(_DiffTex,  sampler_LinearClamp, uv).rgb;

        // HDR-CORRECT composite (2026-06-23 architectural HDR pipeline): the old LDR
        // `ScreenB(scene, saturate(glow))` MANGLED HDR sources — for scene>1 it computes scene+glow*(1-scene)
        // with (1-scene)<0, REDUCING the source back toward 1.0, and saturate() clamped the bloom; HDR sources
        // never reached the tonemap so nothing popped. Now the bloom is ADDITIVE + UNCLAMPED so the HDR sources
        // (LED/lantern/wash driven >1) AND their bloom halo stay HDR (>1) for the URP tonemap, which then
        // compresses them to bright white POPS while midtones/dancers roll off cleanly (no wash). The 0.85
        // bright-pass floor gates the bloom to genuine HDR sources, so adding it can't lift the LDR dancers.
        half3 glow = bloomL * _Intensity * _BloomScale + diffL * _DiffBright * _DiffScale;
        // DECODED BOUNDED composite (DXBC program 3), reconciled for our HDR scene: the gate uses an
        // LDR-CLAMPED scene (the game's normalized buffer) so glow only fills BRIGHT areas (scene²-gate) and the
        // final max() preserves genuine HDR sources (scene>1 pop through unchanged). This CANNOT wash midtones/
        // skin/floor: for a midtone scene=0.5 with no nearby source, screen(0.25,~0)≈0.25 < 0.5 -> max = 0.5
        // (unchanged). Replaces the additive `scene+glow`, which DID wash (the wide diffusion lifted every
        // midtone). Verified vs the dizzy-gag close-up: additive blew the frame to white; bounded keeps it.
        half3 sceneG   = min(scene, 1.0h);                    // LDR-clamped gate (game's normalized buffer)
        half3 sg       = saturate(glow);                      // bounded glow (DXBC saturate)
        half3 sc2      = sceneG * sceneG;                     // scene² pre-darken gate (glow shows only near bright)
        half3 screened = sc2 + sg - sc2 * sg;                 // screen(scene², saturate(glow))
        half3 c        = max(scene, screened);                // max preserves HDR source pops; can't darken/wash

        // diffusion colour operator (saturation about luma, contrast about 0.5; near-identity for 1083 -> no-op).
        // Skip when near-identity so it never clamps/centres HDR values toward 0.5.
        if (abs(_DiffSat - 1.0) > 0.001 || abs(_DiffContrast - 1.0) > 0.001)
        {
            half  luma = dot(c, kLuma);
            half3 cc = luma + _DiffSat * (c - luma);
            c  = (cc - 0.5) * _DiffContrast + 0.5;
        }

        // PostFilm directional vignette (Add warm tint + Mul darken, masked to the top/bottom band). Applied here
        // (the final live composite, before the URP tonemap) since URP's radial Vignette can't reproduce the
        // additive warm bands. No-op when both strengths are 0 (mask*0 = 0, lerp(1,·,0) = 1).
        half vmask = PostVigMask(uv);
        c = c * lerp(half3(1, 1, 1), _PostVigMul.rgb, vmask * _PostVigMul.a) + _PostVigAdd.rgb * (vmask * _PostVigAdd.a);

        return half4(c * _DimmerColor.rgb, 1);               // unclamped -> HDR survives to the tonemap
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
