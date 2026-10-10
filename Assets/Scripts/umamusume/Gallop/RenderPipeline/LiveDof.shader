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
// THE FIX = keep every tap ~1 texel. The blur extent itself comes from BlurBltMixed (RVA 0x4B92910):
//     H step = spread/aspect*0.001953125 UV,  V step = spread*(1/288) UV   (landscape)
// i.e. a MODERATE kernel (+-15 px H / +-26 px V at spread 1.75, 1080p), not a frame-wide wash.
// `BlurLevels > 1` splits the SAME UV reach across denser downsampled levels; 1 = the game's single pass.
// See LiveDofRenderFeature for the derivation and the UNVERIFIED notes (Mixed passes' own DXBC programs).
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
        float4 _BlurStepHV;     // x = H tap spacing, y = V tap spacing, in TEXELS of the current level's source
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

        // The game's exact separable kernel (programs 9/10), center first.
        static const half kW[5] = { 0.204164h, 0.180174h, 0.123832h, 0.066282h, 0.027631h };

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
        // Used BOTH as the full-res -> level-0 prefilter (the game's DOWNSAMPLE pass) and as the
        // level k -> level k+1 step of the mip chain. No threshold: DOF's chain is a plain box average
        // (the bright-pass lives in the separate bloom/diffusion shader).
        //
        // The tap offset comes from the EXPLICIT source texel size (set from C# per blit), not
        // _BlitTexture_TexelSize: Blit.hlsl does not populate that for camera-texture blits, so the
        // 4-tap box silently read at ZERO offset (a pass-through) and the blur chain then operated on an
        // aliased, un-prefiltered source — which is why raising the blur radius made the frame SHARPER
        // (ghost taps) instead of softer.
        half4 FragDownsample(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            float2 t  = _SrcTexel.xy;
            half3 c  = SampleSrc(uv + t * float2(-1, -1));
            c += SampleSrc(uv + t * float2( 1, -1));
            c += SampleSrc(uv + t * float2(-1,  1));
            c += SampleSrc(uv + t * float2( 1,  1));
            return half4(c * 0.25h, 1.0);
        }

        // ---- Passes 2/3: separable weighted Gaussian (programs 9/10) ------------------------
        // The game's kernel, at the game's step: `_BlurStep` is in texels OF THE CURRENT SOURCE
        // (_SrcTexel), so the tap offsets are uv +- _SrcTexel.xy * _BlurStep * k — every tap ~1 texel
        // apart, exactly as the decoded `mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` places them. The large
        // radius is accumulated across the downsample chain, never by widening this step (see header).
        half4 BlurDir(float2 uv, float2 axis)
        {
            // H and V have different decoded UV steps (BlurBltMixed: spread/aspect/512 vs spread/288).
            float stepTex = axis.x > 0.5 ? _BlurStepHV.x : _BlurStepHV.y;
            float2 step = axis * (_SrcTexel.xy * stepTex);
            half3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb * kW[0];
            UNITY_UNROLL
            for (int k = 1; k < 5; k++)
            {
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + step * k).rgb * kW[k];
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - step * k).rgb * kW[k];
            }
            return half4(c, 1.0);
        }
        half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(1, 0)); }
        half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, 1)); }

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
