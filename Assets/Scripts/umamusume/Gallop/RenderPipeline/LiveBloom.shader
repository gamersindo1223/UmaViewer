// Native non-DOF DiffusionFastBloom, not a reconstruction of the entire post-fx stack.
// Source: D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle
// SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Bundle pass blobs byte-matched to shaders/dxbc: FastBloom.{2,3,4,5,6,7},
// PostDiffusionBloom_Rich.{1,2,3}; native driver RVAs/SHA in LiveBloomRenderFeature.cs.
// FastBloom passes 1/2/3 are downsample / vertical extraction / horizontal gain.
// Diffusion passes 0/1 are unthresholded X/Y Gaussian, despite their VERTICAL/HORIZON names.
Shader "Hidden/Gallop/LiveBloom"
{
    HLSLINCLUDE
    #pragma target 3.5
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
    #include "LiveFilm.hlsl"

    // All draw-specific state is supplied by MaterialPropertyBlock, never implicit texture-size globals.
    float4 _SourceTexelSize; // reciprocal LOGICAL source size, then logical width/height
    float4 _SourceScaleBias; // logical UV -> allocated source texture UV (RTHandle viewport)
    float4 _Parameter;      // FastBloom cb0[140]: normalized blur x/y, BloomThreshold, BloomIntensity
    float4 _PixelSize;      // Diffusion cb0[150]: normalized Gaussian x/y steps
    float4 _ColorParam;     // Diffusion cb0[151]: bright, saturation, contrast, DiffusionThreshold
    float _bloomDofWeight;  // cb0[139].y: weights BLOOM, including in the non-DOF path
    float _BloomIsScreenBlend; // cb0[163].w: (BloomBlendMode == 0) ? 1 : 0
    TEXTURE2D_X(_RgbTex);   // Native composite t1: unthresholded diffusion
    TEXTURE2D_X(_Bloom);    // Native composite t2: FastBloom output (gain already applied)

    // Legacy UI PostFilm and final dimmer: UNVERIFIED compatibility behavior, intentionally unchanged.
    float4 _DimmerColor;
    float4 _PostVigAdd;
    float4 _PostVigAdd2;
    float4 _PostVigMul;
    float4 _PostVigParam;

    float4 SampleSource(float2 uv)
    {
        // Clamp at the logical viewport edge, not the unused region of an oversized camera RTHandle.
        uv = clamp(uv, _SourceTexelSize.xy * 0.5, 1.0 - _SourceTexelSize.xy * 0.5);
        return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv * _SourceScaleBias.xy + _SourceScaleBias.zw);
    }

    float4 FragBloomDownsample(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float2 uv = i.texcoord;
        float2 t = _SourceTexelSize.xy;
        // FastBloom VS blob 4 / extracted .2: first offset is (+1,+1), NOT (+0.5,+0.5).
        float4 c = SampleSource(uv + t);
        c += SampleSource(uv + t * float2(-0.5, -0.5));
        c += SampleSource(uv + t * float2( 0.5, -0.5));
        c += SampleSource(uv + t * float2(-0.5,  0.5));
        return max(c * 0.25 - _Parameter.z, 0.0) * _Parameter.w;
    }

    float4 ExtractBloom(float2 uv) { return max(SampleSource(uv) - _Parameter.z, 0.0); }

    float4 FragBloomVertical(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float2 uv = i.texcoord;
        float2 d = float2(0, _Parameter.y);
        // FastBloom .5: extraction is PER TAP, before summation; no gain in this pass.
        float4 c = ExtractBloom(uv + d) * 0.15;
        c += ExtractBloom(uv) * 0.225;
        c += ExtractBloom(uv - d) * 0.15;
        c += ExtractBloom(uv + d * 2) * 0.11;
        c += ExtractBloom(uv - d * 2) * 0.11;
        c += ExtractBloom(uv + d * 3) * 0.075;
        c += ExtractBloom(uv - d * 3) * 0.075;
        c += ExtractBloom(uv + d * 5) * 0.0525;
        c += ExtractBloom(uv - d * 5) * 0.0525;
        return c;
    }

    float4 FragBloomHorizontal(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float2 uv = i.texcoord;
        float2 d = float2(_Parameter.x, 0);
        // FastBloom .7: NO second threshold; gain occurs once, after the horizontal sum.
        float4 c = SampleSource(uv + d) * 0.15;
        c += SampleSource(uv) * 0.225;
        c += SampleSource(uv - d) * 0.15;
        c += SampleSource(uv + d * 2) * 0.11;
        c += SampleSource(uv - d * 2) * 0.11;
        c += SampleSource(uv + d * 3) * 0.075;
        c += SampleSource(uv - d * 3) * 0.075;
        c += SampleSource(uv + d * 5) * 0.0525;
        c += SampleSource(uv - d * 5) * 0.0525;
        return c * _Parameter.w;
    }

    float4 DiffusionGaussian(float2 uv, float2 d)
    {
        // PostDiffusionBloom_Rich .1/.2: no prefilter, gain, normalization or threshold.
        float4 p1 = SampleSource(uv - d) + SampleSource(uv + d);
        float4 p2 = SampleSource(uv + d * 2) + SampleSource(uv - d * 2);
        float4 c = p1 * 0.180174;
        c = SampleSource(uv) * 0.204164 + c;
        c = p2 * 0.123832 + c;
        c = (SampleSource(uv - d * 3) + SampleSource(uv + d * 3)) * 0.066282 + c;
        return (SampleSource(uv + d * 4) + SampleSource(uv - d * 4)) * 0.027631 + c;
    }

    float4 FragDiffusionX(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        return DiffusionGaussian(i.texcoord, float2(_PixelSize.x, 0));
    }

    float4 FragDiffusionY(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        return DiffusionGaussian(i.texcoord, float2(0, _PixelSize.y));
    }

    float4 BloomComposite(float2 uv)
    {
        float4 bloom = SAMPLE_TEXTURE2D_X(_Bloom, sampler_LinearClamp, uv);
        float4 scene = SampleSource(uv);
        float4 addForm = bloom * _bloomDofWeight + scene;
        float4 screenForm = 1.0 - (1.0 - bloom * _bloomDofWeight) * (1.0 - scene);
        return addForm + _BloomIsScreenBlend * (screenForm - addForm);
    }

    // Preserve the existing UI PostFilm math and order; do not mistake it for native verification.
    half VigAlpha(float uvY, float offsetY) { return (half)saturate(uvY + offsetY); }
    half3 VigLerp(half3 c, float4 layer, float alpha)
    {
        float w = saturate(layer.a * alpha);
        return (half3)lerp(c, layer.rgb, w);
    }

    float4 LegacyPostFilm(float4 c, float2 uv)
    {
        c.rgb = VigLerp(c.rgb, _PostVigAdd, VigAlpha(uv.y, _PostVigParam.x));
        c.rgb = VigLerp(c.rgb, _PostVigAdd2, VigAlpha(uv.y, _PostVigParam.y));
        c.rgb = VigLerp(c.rgb, _PostVigMul, VigAlpha(uv.y, _PostVigParam.z));
        c.rgb *= _DimmerColor.rgb;
        return c; // Native color passes retain their computed alpha; PostFilm only alters RGB here.
    }

    float4 FragCompositeBloom(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        // OnRenderImageFastBloom 0x4B976F0 / PostBloom_Rich pass 0: no diffusion gate/color op.
        return LegacyPostFilm(BloomComposite(i.texcoord), i.texcoord);
    }

    float4 FragCompositeDiffusionBloom(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float4 c = BloomComposite(i.texcoord);
        float3 diffusion = SAMPLE_TEXTURE2D_X(_RgbTex, sampler_LinearClamp, i.texcoord).rgb;
        float3 squared = c.rgb * c.rgb;
        float3 gate = max(squared + diffusion - diffusion * squared - _ColorParam.w, 0.0);
        c.rgb = max(c.rgb, gate);
        float3 bright = c.rgb * _ColorParam.x;
        float luma = dot(bright, float3(0.2125, 0.7154, 0.0721));
        c.rgb = _ColorParam.y * (bright - luma) + luma;
        c.rgb = _ColorParam.z * (c.rgb - 0.5) + 0.5;
        return LegacyPostFilm(c, i.texcoord);
    }

    float4 FragPostFilmOnly(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        // !BloomEnabled bypasses native non-DOF bloom AND diffusion, regardless of DiffusionEnabled.
        return LegacyPostFilm(SampleSource(i.texcoord), i.texcoord);
    }

    float4 FragColorVignette(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        return ApplyColorVignette(SampleSource(i.texcoord), i.texcoord, SampleSceneDepth(i.texcoord));
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off
        Pass
        {
            Name "BloomDownsample"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragBloomDownsample
            ENDHLSL
        }
        Pass
        {
            Name "BloomVertical"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragBloomVertical
            ENDHLSL
        }
        Pass
        {
            Name "BloomHorizontal"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragBloomHorizontal
            ENDHLSL
        }
        Pass
        {
            Name "DiffusionX"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDiffusionX
            ENDHLSL
        }
        Pass
        {
            Name "DiffusionY"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDiffusionY
            ENDHLSL
        }
        Pass
        {
            Name "CompositeBloom"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragCompositeBloom
            ENDHLSL
        }
        Pass
        {
            Name "CompositeDiffusionBloom"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragCompositeDiffusionBloom
            ENDHLSL
        }
        Pass
        {
            Name "PostFilmOnly"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragPostFilmOnly
            ENDHLSL
        }
        Pass
        {
            Name "ColorVignette"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragColorVignette
            ENDHLSL
        }
    }
    Fallback Off
}
