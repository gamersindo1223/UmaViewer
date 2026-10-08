// LiveDof — 1:1 reconstruction of the game's live DOF (PostDiffusionDofBloom_Rich).
//
// DECODED STRUCTURE (not a ring blur — the game's model is uniform-blur + per-pixel CoC lerp):
//   Pass COC*ALPHA   (_dump_oct/shaders/asm/...PostDiffusionDofBloom_Rich.3.txt, .12.txt, .13.txt):
//        depth -> linearize -> inv = 1/linearDepth
//        coc = saturate((inv - focalZ) * bgScale)      [behind the focal plane]
//        coc = saturate((focalZ - inv) * fgScale)      [in front]           (program 13: max of both)
//   Pass HORIZON/VERTICALGAUSS (.9.txt, .10.txt): the game's exact 9-tap separable kernel
//        center 0.204164, +-1 0.180174, +-2 0.123832, +-3 0.066282, +-4 0.027631
//        taps at integer texel steps scaled by cb0[150].xy  (a UNIFORM radius for the frame).
//   Pass DOFBLOOM composite (.8.txt):
//        out.rgb = lerp(scene, blurred, cocAlpha)   (`add/mad r1.wwww` = lerp by t0.w)
//
// So the CoC never changes the blur kernel per-pixel; it only blends sharp<->blurred. A large
// authored spread (1083: up to 1.75 => maxCoC = spread*1080 = 1890 px) therefore washes the WHOLE
// frame toward its local average and the lerp brings back only the in-focus band — this is what the
// reference frames show and what a per-pixel radius ring cannot reproduce.
//
// Uniform model (dimensionally decoded; see LiveDofRenderFeature for the derivation):
//   maxCoCpx = blurSpread * screenHeight           (CalculateMaxCoc, RVA 0x4B931A0)
//   BgScale  = focusDistance                        => coc = 1 - f/d  (reaches 1 at infinity)
//   FgScale  = f*(f-fg)/fg                          => coc = 1 at d = f - foregroundSize
//   blur step (texels of the quarter-res buffer) = maxCoCpx / (4 * iterations * 4)
//
// Provenance: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs,
//             decoded_windows/ImageEffect/DofDiffusionBloomOverlayParam.cs,
//             _dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.{3,5,8,9,10,12,13}.txt
Shader "Hidden/Gallop/LiveDof"
{
    HLSLINCLUDE
        #pragma target 3.0
        #pragma editor_sync_compilation
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        float _FocusDistance;   // camera -> focal plane (world units)
        float _FocalZ;          // ramp START in LINEAR 0..1 depth (= focal plane + forcalSize/2)
        float _BgScale;         // CoC growth behind the ramp start
        float _FgScale;         // CoC growth in front (same family as BgScale)
        float _FgCap;           // foreground CoC CAP — the authored dofForegroundSize (program 13's cb0[164].y)
        float _BlurStep;        // Gaussian tap spacing in TEXELS of the working buffer
        float _MaxCoC;          // spread * screenHeight (pixels) — kept for reference/debug
        float _DebugMode;       // 0 = normal, 1 = show CoC map, 2 = force full blur (see pass 4)

        // Blit.hlsl declares _BlitTexture but NOT its texel size — declare it explicitly.
        float4 _BlitTexture_TexelSize;
        // Explicit texel sizes set from C#. _SrcTexel = the CURRENT source's texel size (full-res for the
        // CoC/prefilter passes, quarter-res for the blur passes); _BlurTexel = the working buffer size.
        // Blit.hlsl does not populate _BlitTexture_TexelSize for camera-texture blits, so relying on it
        // made the prefilter a no-op (see FragPrefilter).
        float4 _SrcTexel;       // xy = 1/sourceRes, zw = sourceRes (pixels)
        float4 _BlurTexel;      // xy = 1/quarterRes, zw = quarterRes (pixels)
        TEXTURE2D_X(_CocTex);   float4 _CocTex_TexelSize;   // (scene.rgb, coc.a) full res
        TEXTURE2D_X(_BlurTex);                              // blurred working buffer

        // The game's exact separable kernel (programs 9/10), center first.
        static const half kW[5] = { 0.204164h, 0.180174h, 0.123832h, 0.066282h, 0.027631h };

        half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

        // ---- Pass 0: CoC alpha (programs 3/12/13) -------------------------------------------
        // rgb = scene (so the composite can read the sharp frame from this target), a = CoC.
        //
        // DECODED (programs 3/12/13) + the unit correction that makes it behave:
        //     coc = saturate((viewZ - planeZ) * bgScale)   behind the plane
        //     coc = saturate((planeZ - viewZ) * fgScale) * fgCap   in front (capped)
        // where the depth and the focal terms are ALL IN VIEW-SPACE METRES.
        //
        // WHY METRES (measured 2026-10-08): the earlier revision normalised the focal terms to 0..1
        // (`focalZ = (focus-near)/(far-near)`). With the live camera's near=1 / far=900 that gives
        // focalZ ~= 0.0039, so `scale = 1/(focalZ*smoothness)` ~= 500 — the CoC ramp saturated within
        // ~1.7 m and the mask went BIMODAL (measured: 800k px at 0.10, 1.26M px at 0.82, almost nothing
        // between). The stage therefore never received a graded blur, and the character received a flat
        // 0.1*maxCoC ~= 54 px blur (STAGE 193 / CHAR 1230 against the reference's STAGE 1 / CHAR 747).
        // PrepareDofParam's own inputs are view-space: `FocalDistance01` is built from
        // Camera.WorldToViewportPoint(focalPos).z, whose z is view-space depth in metres, and the
        // forcalSize term is an authored world size. Keeping everything in metres makes the ramp
        // ~2000x gentler — a smooth depth-graded wash instead of a step.
        half4 FragCoc(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            half3 scene = SampleSrc(uv);
            float rawD = SampleSceneDepth(uv);
            #if UNITY_REVERSED_Z
                if (rawD <= 1e-6) return half4(scene, 0.0);   // sky: in focus
            #else
                if (rawD >= 0.999999) return half4(scene, 0.0);
            #endif

            float viewZ = LinearEyeDepth(rawD, _ZBufferParams);   // metres
            float bg = saturate((viewZ - _FocalZ) * _BgScale);     // _FocalZ/_BgScale in metres
            float fg = saturate((_FocalZ - viewZ) * _FgScale) * _FgCap;
            return half4(scene, (half)max(bg, fg));
        }

        // ---- Pass 1: box prefilter + downsample (the game's DOWNSAMPLE pass) ----------------
        half4 FragPrefilter(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            // Use the EXPLICIT source texel size (set from C#), not _BlitTexture_TexelSize: Blit.hlsl
            // does not populate that for camera-texture blits, so the 4-tap box silently read at ZERO
            // offset (a pass-through) and the blur chain then operated on an aliased, un-prefiltered
            // source — which is why raising the blur radius made the frame SHARPER (ghost taps) instead
            // of softer.
            float2 t  = _SrcTexel.xy;
            half3 c  = SampleSrc(uv + t * float2(-1, -1));
            c += SampleSrc(uv + t * float2( 1, -1));
            c += SampleSrc(uv + t * float2(-1,  1));
            c += SampleSrc(uv + t * float2( 1,  1));
            return half4(c * 0.25h, 1.0);
        }

        // ---- Passes 2/3: separable weighted Gaussian (programs 9/10) ------------------------
        // The game runs this kernel repeatedly (ping-pong) to reach large radii; a SINGLE pass with a
        // huge step samples the disc so sparsely that it aliases into ghost copies instead of blurring
        // (measured: sharpness rose to 320 while the reference is 24). Multiple iterations with a
        // moderate step accumulate into a smooth large-radius blur. _BlurStep is the per-iteration step.
        half4 BlurDir(float2 uv, float2 dir)
        {
            float2 step = dir * _BlurStep;
            half3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb * kW[0];
            UNITY_UNROLL
            for (int k = 1; k < 5; k++)
            {
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + step * k).rgb * kW[k];
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - step * k).rgb * kW[k];
            }
            return half4(c, 1.0);
        }
        half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(_BlurTexel.x, 0)); }
        half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, _BlurTexel.y)); }

        // ---- Pass 4: composite = lerp(scene, blurred, coc) (program 8) ----------------------
        // _DebugMode (C# static, default 0): 0 = normal composite, 1 = show the CoC map as
        // grayscale, 2 = force coc = 1 (full blur — verifies the blur chain reaches the output).
        // These exist because a silent depth-binding failure looks EXACTLY like "the pass does
        // nothing": every pixel takes the sky early-out, coc = 0, and lerp returns the scene
        // unchanged, so the capture is byte-identical with the pass on and off.
        half4 FragComposite(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            half4  coc    = SAMPLE_TEXTURE2D_X(_CocTex, sampler_LinearClamp, uv);
            half3  blurred = SAMPLE_TEXTURE2D_X(_BlurTex, sampler_LinearClamp, uv).rgb;
            if (_DebugMode > 1.5) coc.a = 1.0;                       // force full blur
            if (_DebugMode > 0.5) return half4(coc.a, coc.a, coc.a, 1.0);  // show the CoC map
            half3  outc = lerp(coc.rgb, blurred, coc.a);
            return half4(outc, 1.0);
        }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "Coc"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragCoc
            ENDHLSL
        }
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
