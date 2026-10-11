// LiveDof — 1:1 reconstruction of the game's live DOF (PostDiffusionDofBloom_Rich).
//
// DECODED STRUCTURE (not a ring blur — the game's model is uniform-blur + per-pixel CoC lerp):
//   Pass COC*ALPHA   (_dump_oct/shaders/asm/...PostDiffusionDofBloom_Rich.3.txt, .12.txt, .13.txt):
//        depth -> linearize -> inv = 1/linearDepth
//        coc = saturate((inv - focalZ) * bgScale)      [behind the focal plane]
//        coc = saturate((focalZ - inv) * fgScale)      [in front]           (program 13: max of both)
//   Pass HORIZON/VERTICALGAUSS (.9.txt, .10.txt): the game's exact 9-tap separable kernel
//        center 0.204164, +-1 0.180174, +-2 0.123832, +-3 0.066282, +-4 0.027631
//   Pass DOFBLOOM composite (.8.txt):
//        out.rgb = lerp(scene, blurred, cocAlpha)   (`add/mad r1.wwww` = lerp by t0.w)
//
// ============================ THE TAP STEP (decoded, and the bug this file had) ==================
// The taps are offsets in cb0[150].xy — and cb0[150] IS the source's texel size, NOT a blur radius.
// Decoded from PrepareDofParam (RVA 0x4B98C40), which ends with:
//     v21 = 1.0 / (float)width ;  v22 = 1.0 / (float)height ;
//     v42 = { v21, v22, ... } ;   sub_1858772F0(cmd, 181, &v42);      // uniform slot 181 -> cb0[150]
// i.e. `mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` places taps at EXACTLY +-1, +-2, +-3, +-4 SOURCE TEXELS.
// The 9-tap kernel is therefore a NARROW (~4-texel) kernel, and the large blur comes from the pass
// being applied ONCE PER DOWNSAMPLE LEVEL (MIP CHAIN), not from a wide single-level stride.
//
// The previous revision of this shader instead derived a uniform step from the CoC:
//     step = maxCoC / (4 * iterations)        [BlurRadiusScale added later]
// and ran a fixed `iterations` ping-pong rounds at that ONE step. At the authored spread (1083 reaches
// 1.75 -> maxCoC = 630 working px at 640x360, decode: CalculateMaxCoc = spread * workingHeight) that is
// a 26-TEXEL stride. Nine taps at 26-texel spacing do not blur a 26-texel-neighbourhood; they subsample
// 9 isolated points of it, so the kernel passes (and amplifies) the signal at the stride frequency.
// Measured symptom: a bright-dot LATTICE across the whole frame with ~26 px spacing (reproduced
// in-engine 2026-10-09, identical to the reported artifact) — the comb, not a blur.
//
// THE BLUR = the game's Gallop/ImageEffects/WeightedBlur, decoded instruction-by-instruction 2026-10-11
// (_dump_oct/shaders/asm_dof34/): 7 taps at 0, +-1, +-2.5, +-4 step, UNIFORM spatial weights, each
// sample premultiplied by its own coc; avg = sum(coc*rgb)/sum(coc); out.rgb = lerp(center, avg, centerCoc).
// The steps come from BlurBltMixed (RVA 0x4B92910): H = spread/aspect/512 UV, V = spread*(1/288) UV.
// `BlurLevels > 1` subdivides the SAME UV reach across denser downsampled levels; 1 = the game's pass.
// See LiveDofRenderFeature for the derivation and the CoC-space notes.
//
// Uniform model (decoded; see LiveDofRenderFeature):
//   CoC space = Linear01Depth (d/far, 0..1): focal01 = focus/(far-near),
//               planeZ = focal01 + forcalSize*0.5/(far-near), scale = 1/(focal01*smoothness)
//
// Provenance: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs (BlurBlt{Disc,H} RVA
//             0x4B92D10 / 0x4B92380, PrepareDofParam RVA 0x4B98C40),
//             decoded_windows/ImageEffect/DofDiffusionBloomOverlayParam.cs,
//             _dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionDofBloom_Rich.{3,8,9,10,12,13}.txt
Shader "Hidden/Gallop/LiveDof"
{
    HLSLINCLUDE
        #pragma target 3.0
        #pragma editor_sync_compilation
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        float _FocusDistance;   // camera -> focal plane (world units)
        float _FocalZ;          // ramp START in RECIPROCAL-normalised depth (= far/focus + forcalSize*0.5/far)
        float _BgScale;         // CoC growth behind the ramp start
        float _FgScale;         // CoC growth in front (same family as BgScale)
        float _FgCap;           // foreground CoC CAP — the authored dofForegroundSize (program 13's cb0[164].y)
        float _FarClip;         // camera far plane — converts the shader's linear01 depth into far/d
        float4 _BlurStepHV;     // x = H tap step, y = V tap step, as FRAME-FRACTION UVs (BlurBltMixed decode)
        float _MaxCoC;          // spread * workingHeight (px) — kept for reference/debug
        float _DebugMode;       // 0 = normal, 1 = show CoC map, 2 = force full blur (see pass 4)

        // Blit.hlsl declares _BlitTexture but NOT its texel size — declare it explicitly.
        float4 _BlitTexture_TexelSize;
        // Explicit texel size of the CURRENT source, set per blit via cmd.SetGlobalVector (a CPU-side
        // Material.SetVector is immediate and NOT command-buffer recorded, so every blit in one Execute
        // would read the last value — the trap the sibling bloom feature documents).
        // Blit.hlsl does not populate _BlitTexture_TexelSize for camera-texture blits, so relying on it
        // made the prefilter a no-op.
        float4 _SrcTexel;       // xy = 1/sourceRes, zw = sourceRes (pixels)
        TEXTURE2D_X(_CocTex);   float4 _CocTex_TexelSize;   // (scene.rgb, coc.a) full res
        TEXTURE2D_X(_BlurTex);                              // blurred working buffer (final level)

        // The game's blur samples carry (rgb, coc) — helper keeps the pair together.
        #define SAMPLE_WITH_ALPHA(uv) SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv)

        half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

        // ---- Pass 0: CoC alpha (programs 3/12/13) -------------------------------------------
        // rgb = scene (so the composite can read the sharp frame from this target), a = CoC.
        //
        // ===================== THE DEPTH SPACE (decoded — this was wrong twice) =====================
        // DXBC program 3, instruction by instruction:
        //     mad r0.x, cb0[23].x, r0.x, cb0[23].y    ; linear01 = A*rawDepth + B   (0..1, near..far)
        //     div r0.x, l(1,1,1,1), r0.x              ; inv = 1/linear01             == far/d
        //     add r0.x, r0.x, -cb0[140].z             ; inv - planeZ
        //     mul_sat o0.w, r0.x, cb0[140].y          ; * scale   =>  coc = saturate((inv - planeZ)*scale)
        // The depth is `1/Linear01Depth` = far/d — a RECIPROCAL in NORMALISED space, not a distance.
        //
        // The earlier revision computed it in METRES (inv = LinearEyeDepth, planeZ in metres). That is
        // dimensionally meaningless — subtracting metres from a reciprocal — and since inv = far/d runs
        // 1..1125 while a metre-valued planeZ was ~28, `(inv - planeZ)` came out POSITIVE for every
        // pixel, saturating coc to 1.0 EVERYWHERE. The whole frame then took the maximum blur, and the
        // CoC debug view (pass 4, DebugMode=1) rendered solid white. Reproduced in-engine 2026-10-09.
        //
        // All three terms are therefore kept in the shader's own reciprocal space (far/d):
        //     invF   = far/focus                       (cb0[140].z base, computed in C#)
        //     planeZ = invF + (forcalSize*0.5)/far     (PrepareDofParam: v30 = forcal*0.5/v11 + v12)
        //     scale  = 1/(invF*smoothness)             (v25 = focalDist01*param[64]; 1/v25)
        // `_FocalZ`/`_BgScale` arrive already in this space. _FarClip is only here to convert the
        // sampled depth; the CoC itself never leaves normalised units.
        //
        // NOTE on forcalSize: it is authored SIGNED and 1083 really does carry negatives (-9.62 at
        // frames 0..304, -5 at 8253..8328). The formula uses it as authored — the 0.5*forcalSize term
        // only shifts the ramp start within the reciprocal space, so a negative value widens the sharp
        // zone toward the camera rather than breaking the model, and planeZ stays positive because
        // invF dominates (invF ~= 69 vs the -4.8 shift at t=112).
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

            // CORRECTION 2026-10-09 (later): the block comment above is WRONG about `far/d`.
            // Unity: Linear01Depth(z) = 1 / (_ZBufferParams.x*z + _ZBufferParams.y). Program 3's
            //     mad r0.x, cb0[23].x, r0.x, cb0[23].y ; div r0.x, 1, r0.x
            // is therefore EXACTLY Linear01Depth = d/far (0..1, GROWS with distance). The previous revision
            // inverted it a second time (`1/linear01` = far/d, which SHRINKS with distance), which flipped
            // the sign of every term: near pixels got the "behind the plane" branch and saturated to 1.
            // Measured: a CoC readback at t=10.353 had 95.7% of pixels == 1.0.
            // All of _FocalZ/_BgScale/_FgScale are now in this 0..1 d/far space (see the C# side).
            float lin01 = Linear01Depth(rawD, _ZBufferParams);        // d/far
            float bg = saturate((lin01 - _FocalZ) * _BgScale);        // behind the ramp start (grows with d)
            float fg = saturate((_FocalZ - lin01) * _FgScale) * _FgCap; // in front, capped by dofForegroundSize
            return half4(scene, (half)max(bg, fg));
        }

        // ---- Pass 1: 4-tap box downsample ------------------------------------------------
        // Used BOTH as the full-res -> level-0 prefilter and as the level k -> k+1 step. It must
        // average the COC channel too (out.a): the game's blur weights every sample by ITS OWN coc,
        // so the working buffers carry coc in alpha end to end (the C# side allocates them with an
        // alpha format for exactly this reason).
        half4 FragDownsample(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            float2 t  = _SrcTexel.xy;
            half4 c  = SAMPLE_WITH_ALPHA(uv + t * float2(-1, -1));
            c += SAMPLE_WITH_ALPHA(uv + t * float2( 1, -1));
            c += SAMPLE_WITH_ALPHA(uv + t * float2(-1,  1));
            c += SAMPLE_WITH_ALPHA(uv + t * float2( 1,  1));
            return c * 0.25h;
        }

        // ---- Passes 2/3: the game's WeightedBlur, DECODED instruction-by-instruction ----------------
        // (_dump_oct/shaders/asm_dof34/Gallop__ImageEffects__WeightedBlur.{1,2}.txt — the BlurBltMixed
        // material at pass+0x118; this is the shader the 1083 DOF path actually runs, NOT the
        // PostDiffusionDofBloom_Rich programs .9/.10 this file previously copied.)
        //
        //   VS: o1 = uv;  o2 = uv +- step          (step = cb0[139], from BlurBltMixed)
        //   PS: num = center.rgb*center.coc ; den = center.coc + 1e-5
        //       for k in 0..2: s = sample(uv +- (step + 1.5*k*step))   -> taps at +-1, +-2.5, +-4 step
        //          num += s.rgb*s.coc ; den += s.coc
        //       avg = num / den
        //       out.rgb = lerp(center.rgb, avg, center.coc)
        //       out.a   = pass0: center.coc (preserved) | pass1: 1.0
        // The kernel is therefore 7 UNIFORMLY-weighted taps (0, +-1, +-2.5, +-4 step), each weighted by
        // its OWN coc: sharp-zone samples contribute ~nothing to the blurred average (premultiplied-CoC
        // blur), and the composite lerp happens per pass. Steps are frame-fraction UVs decoded from
        // BlurBltMixed: H = spread/aspect/512, V = spread/288 (landscape).
        #define DOF_TAPS 3
        half4 DofBlur(float2 uv, float2 axis, bool preserveCoc)
        {
            // H and V steps differ (BlurBltMixed: spread/aspect/512 vs spread/288), both as UV fractions.
            float stepSize = axis.x > 0.5 ? _BlurStepHV.x : _BlurStepHV.y;
            float2 stepUV = axis * stepSize;
            half4 c = SAMPLE_WITH_ALPHA(uv);
            half3 num = c.rgb * c.a;
            half  den = c.a + 1e-5h;
            [unroll]
            for (int k = 0; k < DOF_TAPS; k++)
            {
                float m = (1.0 + 1.5 * k);
                half4 s1 = SAMPLE_WITH_ALPHA(uv + stepUV * m);
                half4 s2 = SAMPLE_WITH_ALPHA(uv - stepUV * m);
                num += s1.rgb * s1.a + s2.rgb * s2.a;
                den += s1.a + s2.a;
            }
            half3 avg = num / den;
            half4 o;
            o.rgb = lerp(c.rgb, avg, c.a);
            o.a   = preserveCoc ? c.a : 1.0h;
            return o;
        }
        half4 FragBlurH(Varyings i) : SV_Target { return DofBlur(i.texcoord, float2(1, 0), true);  } // pass 1: coc preserved
        half4 FragBlurV(Varyings i) : SV_Target { return DofBlur(i.texcoord, float2(0, 1), false); } // pass 0: coc -> 1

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
            Name "Downsample"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDownsample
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
