// LiveDof — pixel-space circle-of-confusion depth-of-field, single pass.
//
// The game's DOF (PostDiffusionDofBloom_Rich) uses maxCoC = spread * screenHeight pixels
// (CalculateMaxCoc, RVA 0x4B931A0) — a pixel-space radius URP's f-number Bokeh cannot express.
// This pass computes the CoC from depth and disc-blurs by that radius in one go.
//
// CoC model (from PrepareDofParam RVA 0x4B98C40 + the DofDiffusionBloomOverlayParam ctor):
//   band      = forcalSize / 2   (the sharp region around the focal plane, world units)
//   coc       = saturate((|depth - focus| - band) / max(band, 1))   -> 0 sharp .. 1 full blur
//   radiusPx  = coc * maxCoC * RadiusScale
// The blur is a ring average of BlurTaps samples at radiusPx; the centre keeps its own weight so
// the result stays a blend, never a wipe.
//
// Provenance: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs
//             _dump_oct/shaders/asm/...PostDiffusionDofBloom_Rich.{3,5}.txt
Shader "Hidden/Gallop/LiveDof"
{
    HLSLINCLUDE
        #pragma target 3.0
        #pragma editor_sync_compilation
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        float _FocusDistance;   // camera -> focal plane (world units)
        float _MaxCoC;          // spread * screenHeight (pixels)
        float _FocalSize;       // authored forcalSize (world units)
        float _Smoothness;      // authored dofSmoothness
        float _RadiusScale;     // 🔧 maps maxCoC (up to ~1890 px) onto a usable blur radius

        // Blit.hlsl declares _BlitTexture but NOT its texel size — declare it explicitly
        // (LiveBloom.shader does the same).
        float4 _BlitTexture_TexelSize;

        // 12-tap ring (the game's disc kernel is a small fixed-tap disc).
        static const float2 kRing[12] = {
            float2( 1.0,  0.0), float2( 0.866,  0.5), float2( 0.5,  0.866),
            float2( 0.0,  1.0), float2(-0.5,  0.866), float2(-0.866,  0.5),
            float2(-1.0,  0.0), float2(-0.866, -0.5), float2(-0.5, -0.866),
            float2( 0.0, -1.0), float2( 0.5, -0.866), float2( 0.866, -0.5),
        };

        float ComputeCoC(float eyeDepth)
        {
            float band = max(_FocalSize * 0.5, 1.0);
            float over = abs(eyeDepth - _FocusDistance) - band;
            return saturate(over / band);
        }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "LiveDof"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDof
            half4 FragDof(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord;
                half3 scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;

                float rawD = SampleSceneDepth(uv);
                // Sky / cleared background: no defocus.
                #if UNITY_REVERSED_Z
                    if (rawD <= 1e-6) return half4(scene, 1.0);
                #else
                    if (rawD >= 0.999999) return half4(scene, 1.0);
                #endif

                float eyeD = LinearEyeDepth(rawD, _ZBufferParams);
                float coc = ComputeCoC(eyeD);
                if (coc <= 0.001) return half4(scene, 1.0);

                float radiusPx = coc * _MaxCoC * _RadiusScale;
                float2 step = _BlitTexture_TexelSize.xy * radiusPx;

                // Ring average, plus the centre at equal weight (13 taps total) so bright/dark
                // neighbourhoods blend rather than the centre being replaced.
                half3 acc = scene;
                [unroll] for (int t = 0; t < 12; t++)
                {
                    acc += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + kRing[t] * step).rgb;
                }
                return half4(acc / 13.0, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
