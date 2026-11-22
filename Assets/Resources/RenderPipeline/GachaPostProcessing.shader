// Native shader bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
// D:/il2cppdumper/_dump_oct/perframe/film_native_nov03_l61iziw2/PostBlit_Rich/program-{N}.{txt,dxbc}
// COLOR_ONLY PS 114 MODE_LERP: 12ace97bba298dc1d4e46f3958ba73763947589848ca797de0b2e0f9b61f2ef2
// PS 119 MODE_ADD: e66d2764fbbe8885744c7beb679eec4a4102382aada9e16cd364fa3a213edc8f
// PS 154 MODE_VIGNETT_SCREENBLEND: 413afed724f301fd038c7ecd9b09c8ed7d4686b34c8b450eddc2c9f24a0b72a8
// PS 129/134/139 are the existing live color-vignette reference, copied here without modifying it.
Shader "Hidden/Gallop/GachaPostProcessing"
{
    HLSLINCLUDE
    #pragma target 3.5
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

    float4 _GachaSourceScaleBias;
    float4 _GachaSourceTexelSize;
    float4 _GachaDepthScaleBias;
    float4 _GlobalScreenUVScrollParam; // Native cb0[138], parameter blob 106/109 (read-only global).
    float4 _GachaFilmColor0, _GachaFilmColor1, _GachaFilmColor2, _GachaFilmColor3;
    float4 _GachaFilmPowerDepth; // power, depthPower, max(1.5-authoredClip,0), withoutDepth
    float4 _GachaFilmOffset, _GachaFilmOption;
    float4 _GachaFilmRoll; // sin, cos, aspect, unused
    float4 _GachaFilmScale; // reciprocal authored scale (used only by vignette modes)
    float _GachaFilmMode, _GachaFilmInverse;
    TEXTURE2D(_GachaRgbCurves);
    float _GachaSaturation;

    float4 GachaSource(float2 uv)
    {
        uv = clamp(uv, _GachaSourceTexelSize.xy * 0.5, 1.0 - _GachaSourceTexelSize.xy * 0.5);
        return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp,
            uv * _GachaSourceScaleBias.xy + _GachaSourceScaleBias.zw);
    }

    float GachaFilmDepth(float2 uv)
    {
        // All decoded PS use raw depth, not linear/eye depth; cb0[138] is the native global
        // screen UV scroll, not the film offset. Preserve it if the owning system supplies it.
        float raw = SampleSceneDepth(frac(uv + _GlobalScreenUVScrollParam.xy)
            * _GachaDepthScaleBias.xy + _GachaDepthScaleBias.zw);
        float depth = max(1.0 - raw * _GachaFilmPowerDepth.y, 0.0);
        float complement = 1.0 - depth;
        if (complement < _GachaFilmPowerDepth.z) depth += complement;
        return depth * (1.0 - _GachaFilmPowerDepth.w);
    }

    float4 GachaCornerColor(float2 uv)
    {
        // PS 114/119: rotate about 0.5 WITHOUT aspect or scale, then saturate(uv+offset).
        // color0/1 are the y=1 row, color2/3 the y=0 row; alpha interpolates too.
        float2 p = uv - 0.5;
        float2 q = saturate(float2(p.x * _GachaFilmRoll.y - p.y * _GachaFilmRoll.x,
            dot(p, _GachaFilmRoll.xy)) + 0.5 + _GachaFilmOffset.xy);
        return lerp(lerp(_GachaFilmColor2, _GachaFilmColor3, q.x),
                    lerp(_GachaFilmColor0, _GachaFilmColor1, q.x), q.y);
    }

    float GachaVignette(float2 uv, float depth)
    {
        // PS 129/134/139/154, cb0[161/162/153/154/163]. Do not clamp authored power.
        float aspect = _GachaFilmRoll.z;
        float2 p = (float2(uv.x * aspect, uv.y) - float2(aspect * 0.5, 0.5)) * _GachaFilmScale.xy;
        float2 rotated = float2((p.x * _GachaFilmRoll.y - p.y * _GachaFilmRoll.x) / aspect + 0.5,
            dot(p, _GachaFilmRoll.xy) + 0.5);
        float2 q = (rotated + _GachaFilmOffset.xy - 0.5) * 2.0;
        float radial = saturate(dot(q, q) * _GachaFilmOption.x);
        if (_GachaFilmOption.y <= 0.0) radial = 0.0001;
        radial /= radial + _GachaFilmOption.y * (1.0 - radial);
        return lerp(radial * depth, (1.0 - radial) * depth, _GachaFilmInverse);
    }

    float4 GachaFilmFragment(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float4 scene = GachaSource(i.texcoord);
        float depth = GachaFilmDepth(i.texcoord);
        if (_GachaFilmMode == 1.0 || _GachaFilmMode == 2.0)
        {
            float4 film = GachaCornerColor(i.texcoord) * depth;
            if (_GachaFilmMode == 1.0)
                scene.rgb = lerp(scene.rgb, film.rgb, film.a * _GachaFilmPowerDepth.x);
            else
                scene.rgb += saturate(film.rgb * _GachaFilmPowerDepth.x * film.a);
            // Depth multiplies BOTH RGB and alpha. This is not a uniform color lerp/add.
        }
        else
        {
            float weight = GachaVignette(i.texcoord, depth) * _GachaFilmPowerDepth.x;
            if (_GachaFilmMode == 4.0) scene.rgb = lerp(scene.rgb, _GachaFilmColor0.rgb, weight);
            else if (_GachaFilmMode == 5.0) scene.rgb += saturate(weight * _GachaFilmColor0.rgb);
            else if (_GachaFilmMode == 6.0) scene.rgb = lerp(scene.rgb, scene.rgb * _GachaFilmColor0.rgb, weight);
            else if (_GachaFilmMode == 9.0)
            {
                // Despite the native name, PS 154 uses the piecewise OVERLAY operation,
                // not 1-(1-scene)*(1-film) and not inversion. Ignore color0 alpha here.
                float3 low = 2.0 * scene.rgb * _GachaFilmColor0.rgb;
                float3 high = 1.0 - 2.0 * (1.0 - scene.rgb) * (1.0 - _GachaFilmColor0.rgb);
                float3 blended = lerp(low, high, step(0.5, scene.rgb));
                scene.rgb = lerp(scene.rgb, blended, weight);
            }
        }
        return scene; // Every supported native color-only variant preserves source alpha.
    }

    float4 GachaCorrectionFragment(Varyings i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float4 scene = GachaSource(i.texcoord);
        // ColorCorrectionCurvesSimple.2.dxbc SHA256
        // 93172bbb455108a66c970d246f191949f81e550071ef09c59e7e906a07628ea3, no-mask path.
        // Native samples RGB channel rows at y=.125/.375/.625 using UNCHANGED scene RGB as x.
        // No half-texel correction, no analytic identity-curve bypass, no extra sRGB conversion.
        float3 rgb = float3(
            SAMPLE_TEXTURE2D(_GachaRgbCurves, sampler_LinearClamp, float2(scene.r, 0.125)).r,
            SAMPLE_TEXTURE2D(_GachaRgbCurves, sampler_LinearClamp, float2(scene.g, 0.375)).g,
            SAMPLE_TEXTURE2D(_GachaRgbCurves, sampler_LinearClamp, float2(scene.b, 0.625)).b);
        // Exact IEEE float operands at DXBC offsets 0x48c/0x490/0x494, not rounded Rec.709.
        float luminance = dot(rgb, float3(0.2126729041337967, 0.7151522040367126, 0.07217500358819962));
        return float4(lerp(luminance.xxx, rgb, _GachaSaturation), scene.a);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off
        Pass
        {
            Name "GachaNativeFilm"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment GachaFilmFragment
            ENDHLSL
        }
        Pass
        {
            Name "GachaNativeColorCorrection"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment GachaCorrectionFragment
            ENDHLSL
        }
    }
    Fallback Off
}
