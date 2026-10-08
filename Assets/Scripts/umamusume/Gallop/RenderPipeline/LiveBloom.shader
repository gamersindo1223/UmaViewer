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
    // Scene<->bloom blend weight. DECODED from the real composite
    // (Gallop/ImageEffects/Rich/PostBloom_Rich ps_4_0, 5 texture inputs): the game SCREENs the bloom onto the
    // scene then LERPs by a per-pixel mask — there is no scene² gate. The old gate could only lift pixels that
    // were already bright, which is exactly why midtones read dark/washed. 1 = full screen blend, 0 = off.
    float  _BloomBlend;
    float  _DiffBlend;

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
    //
    // NaN TRAP (fixed 2026-10-08): the authored offsetParam can be NEGATIVE (1083 t=55: (-0.010,-0.520)),
    // which makes `saturate(1 - xy*z)` == 1.0 on BOTH axes. A raw `smoothstep(1.0, 1.0, x)` is degenerate
    // (edge0 == edge1) and returns NaN in HLSL; the NaN then survives every downstream multiply (NaN*0 == NaN,
    // so zeroing the vignette colours does NOT clear it) and blacks the ENTIRE frame. Observed: t=55.0 rendered
    // mean 3.0 with LiveBloom on and 116.0 with it off; every other feature was innocent. The explicit
    // division + clamp below is smoothstep with a guarded denominator: inner == 1 -> mask 0 (zero-width band =
    // no vignette), never NaN.
    half SafeSmoothstep(float edge0, float edge1, float x)
    {
        float t = saturate((x - edge0) / max(edge1 - edge0, 1e-4));
        return (half)(t * t * (3.0 - 2.0 * t));
    }
    half PostVigMask(float2 uv)
    {
        float2 ad = abs(uv - 0.5) * 2.0;                               // 0 centre .. 1 edge, per axis
        float2 inner = saturate(1.0 - _PostVigParam.xy * _PostVigParam.z);
        float  mx = SafeSmoothstep(inner.x, 1.0, ad.x);
        float  my = SafeSmoothstep(inner.y, 1.0, ad.y);
        return (half)max(mx, my);
    }

    half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

    // Pass 0 — DownSample (4-tap box) + SUBTRACTIVE bright-pass at _Threshold.
    // contrib = max(c - _Threshold, 0) — straight subtraction, no division.
    //
    // An earlier revision used a "hue-preserving" `max(br - T, 0)/br` normalisation. That is NOT
    // what the game does: a scan of every extracted program in this shader
    // (_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.*.txt) finds no
    // div/rcp in any of them, and the only `max` gate in the composite chain (program 3) is the
    // subtractive form. So the real bright-pass is plain subtraction, applied per chain (the tight
    // bloom at BloomThreshold, the wide diffusion at the much lower DiffusionThreshold).
    half4 FragPrefilter(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        float2 t  = _BlitTexture_TexelSize.xy; // source (camera) texel; writing to 1/4-res dst => box downsample
        half3 c  = SampleSrc(uv + t * float2(-1, -1));
        c += SampleSrc(uv + t * float2( 1, -1));
        c += SampleSrc(uv + t * float2(-1,  1));
        c += SampleSrc(uv + t * float2( 1,  1));
        c *= 0.25;
        c = max(c - _Threshold, 0.0h);          // subtractive bright-pass (decoded)
        return half4(c, 1);
    }

    // The game's separable Gaussian (9-tap): center + 4 symmetric pairs. kW[0]=center.
    static const half kW[5] = { 0.204164h, 0.180174h, 0.123832h, 0.066282h, 0.027631h };

    // Blur taps sample _BlurSrc — a name the C# side points at whichever layer's ping-pong texture is
    // being blurred (bloom chain -> _BloomTex, diffusion chain -> _DiffTex). Using one shared name made
    // the two chains read each other's data (measured: the composite then DARKENED the frame by 36 luma
    // instead of adding glow).
    TEXTURE2D_X(_BlurSrc);
    half4 BlurDir(float2 uv, float2 dir)
    {
        float2 step = dir * _BlurSize;
        half3 c = SAMPLE_TEXTURE2D_X(_BlurSrc, sampler_LinearClamp, uv).rgb * kW[0];
        UNITY_UNROLL
        for (int k = 1; k < 5; k++)
        {
            c += SAMPLE_TEXTURE2D_X(_BlurSrc, sampler_LinearClamp, uv + step * k).rgb * kW[k];
            c += SAMPLE_TEXTURE2D_X(_BlurSrc, sampler_LinearClamp, uv - step * k).rgb * kW[k];
        }
        return half4(c, 1);
    }

    // Pass 1 — horizontal blur (reads _BloomTex = current layer RT).
    half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(_BloomTex_TexelSize.x, 0)); }
    // Pass 2 — vertical blur.
    half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, _BloomTex_TexelSize.y)); }

    half3 ScreenB(half3 a, half3 b) { return a + b - a * b; }  // standard Screen: a + b*(1-a)

    // Pass 3 — composite. EXACT transcription of the real program
    //   Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich, DXBC ps_4_0 (program 3)
    //   (_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.3.txt)
    // 1083 uses draw type 4 (Diffusion + Bloom), so this is the authentic 1083 composite.
    //
    // The DXBC, register by register (r0 = working colour, t0 = scene, t1 = bloom, t2 = diffusion):
    //   r0 = t2                                  diffusion layer
    //   r1 = 1 - r0*W                            W = cb0[139].y (DiffBlend)
    //   r2 = t0                                  scene
    //   r3 = 1 - r2
    //   r0 = r0*W + r2                           ADD form:    scene + diff*W
    //   r1 = 1 - r1*r3                           SCREEN form: 1 - (1-diff*W)*(1-scene)
    //   r1 = r1 - r0
    //   r0 = cb0[163].w * r1 + r0                blend the two forms (cb0[163].w = BloomBlend)
    //   --- bloom over that, with the subtractive gate applied to the SCREEN term ---
    //   r1 = r0*r0
    //   r2 = t1                                  bloom layer
    //   r3 = r0*r0 + r2
    //   r1 = r3 - r2*r1                          c2 + bloom - bloom*c2
    //   r1 = r1 - cb0[151].w                     subtract the threshold
    //   r1 = max(r1, 0)
    //   r0 = max(r0, r1)
    //   --- colour op, exact order: brightness -> saturation -> contrast about 0.5 ---
    //   r1 = r0*B ; luma = dot(r1, 0.2125/0.7154/0.0721)
    //   r0 = r0*B - luma ; r0 = S*r0 + luma ; r0 = K*(r0-0.5) + 0.5
    //   finally × _DimmerColor (cb1[1]).
    //
    // The earlier revision blended (scene*D + diffL*D) against the screen form instead of the ADD
    // form, so the diffusion could only ever SCREEN — the game mixes toward a plain add, which is
    // part of why the port read brighter/flatter at the t=56 wash beat.
    //
    // Constant mapping (DXBC slot -> name), cross-checked against DofDiffusionBloomOverlayParam:
    //   cb0[139].y -> _DiffBlend   (diffusion layer weight W)
    //   cb0[163].w -> _BloomBlend  (add<->screen mix)
    //   cb0[151].x -> _DiffBright  (colour op brightness)
    //   cb0[151].y -> _DiffSat     (saturation)
    //   cb0[151].z -> _DiffContrast(contrast about 0.5)
    //   cb0[151].w -> _Threshold   (subtractive bright-pass floor)
    // cb1[1] (_DimmerColor) is applied at the end. _BloomScale/_DiffScale remain reconstruction
    // scales: the game's bright-pass runs on a wider HDR range than this LDR-ish target, so the
    // decoded arithmetic is kept intact and only the magnitudes are scaled (live-tunable statics).
    half4 FragComposite(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        half3 scene  = SampleSrc(uv);
        half3 bloomL = SAMPLE_TEXTURE2D_X(_BloomTex, sampler_LinearClamp, uv).rgb * (_Intensity * _BloomScale);
        half3 diffL  = SAMPLE_TEXTURE2D_X(_DiffTex,  sampler_LinearClamp, uv).rgb * _DiffScale;

        // --- diffusion: blend the ADD form against the SCREEN form by cb0[163].w ---
        half3 W = _DiffBlend;
        half3 addForm    = scene + diffL * W;                              // r0 = r0*W + r2
        half3 screenForm = 1.0h - (1.0h - diffL * W) * (1.0h - scene);     // r1 = 1 - r1*r3
        half3 c = addForm + _BloomBlend * (screenForm - addForm);          // r0 = W*r1 + r0

        // --- bloom screened over that, then the subtractive bright-pass gate ---
        half3 c2 = c * c;
        half3 d  = c2 + bloomL - bloomL * c2;
        d = max(d - _Threshold, 0.0h);
        c = max(c, d);

        // --- colour op, exact decoded order: brightness -> saturation -> contrast ---
        half3 cb = c * _DiffBright;
        half  luma = dot(cb, kLuma);
        c = luma + _DiffSat * (cb - luma);
        c = 0.5h + _DiffContrast * (c - 0.5h);

        // PostFilm directional vignette (Add warm tint + Mul darken, masked to the top/bottom band). Applied here
        // (the final live composite, before the URP tonemap) since URP's radial Vignette can't reproduce the
        // additive warm bands. No-op when both strengths are 0 (mask*0 = 0, lerp(1,·,0) = 1).
        half vmask = PostVigMask(uv);
        c = c * lerp(half3(1, 1, 1), _PostVigMul.rgb, vmask * _PostVigMul.a) + _PostVigAdd.rgb * (vmask * _PostVigAdd.a);

        return half4(c * _DimmerColor.rgb, 1);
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
