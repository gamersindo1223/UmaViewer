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
        float _BgScale;         // CoC growth behind the focal plane (1/world-unit)
        float _FgScale;         // CoC growth in front (1/world-unit)
        float _BlurStep;        // Gaussian tap spacing in TEXELS of the working buffer
        float _MaxCoC;          // spread * screenHeight (pixels) — kept for reference/debug

        // Blit.hlsl declares _BlitTexture but NOT its texel size — declare it explicitly.
        float4 _BlitTexture_TexelSize;
        TEXTURE2D_X(_CocTex);   float4 _CocTex_TexelSize;   // (scene.rgb, coc.a) full res
        TEXTURE2D_X(_BlurTex);                              // blurred working buffer

        // The game's exact separable kernel (programs 9/10), center first.
        static const half kW[5] = { 0.204164h, 0.180174h, 0.123832h, 0.066282h, 0.027631h };

        half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

        // ---- Pass 0: CoC alpha (programs 3/12/13) -------------------------------------------
        // rgb = scene (so the composite can read the sharp frame from this target), a = CoC.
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

            float eyeD = LinearEyeDepth(rawD, _ZBufferParams);
            float inv  = 1.0 / max(eyeD, 1e-4);
            float fInv = 1.0 / max(_FocusDistance, 1e-4);

            // behind (inv < fInv) grows with BgScale; in front grows with FgScale; program 13 = max.
            float bg = saturate((fInv - inv) * _BgScale);
            float fg = saturate((inv - fInv) * _FgScale);
            return half4(scene, (half)max(bg, fg));
        }

        // ---- Pass 1: box prefilter + downsample (the game's DOWNSAMPLE pass) ----------------
        half4 FragPrefilter(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            float2 t  = _BlitTexture_TexelSize.xy;
            half3 c  = SampleSrc(uv + t * float2(-1, -1));
            c += SampleSrc(uv + t * float2( 1, -1));
            c += SampleSrc(uv + t * float2(-1,  1));
            c += SampleSrc(uv + t * float2( 1,  1));
            return half4(c * 0.25h, 1.0);
        }

        // ---- Passes 2/3: separable weighted Gaussian (programs 9/10) ------------------------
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
        half4 FragBlurH(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(_BlitTexture_TexelSize.x, 0)); }
        half4 FragBlurV(Varyings i) : SV_Target { return BlurDir(i.texcoord, float2(0, _BlitTexture_TexelSize.y)); }

        // ---- Pass 4: composite = lerp(scene, blurred, coc) (program 8) ----------------------
        half4 FragComposite(Varyings i) : SV_Target
        {
            float2 uv = i.texcoord;
            half4  coc    = SAMPLE_TEXTURE2D_X(_CocTex, sampler_LinearClamp, uv);
            half3  blurred = SAMPLE_TEXTURE2D_X(_BlurTex, sampler_LinearClamp, uv).rgb;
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
