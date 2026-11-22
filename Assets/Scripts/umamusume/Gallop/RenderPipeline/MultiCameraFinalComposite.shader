// Native MultiCameraFinalComposite pathID -2899497845843068473 and OneShotFade
// pathID -9212734979874724206 (October shader_dec.bundle). Both preserve destination alpha.
Shader "Hidden/Gallop/MultiCameraFinalComposite"
{
    Properties { _FadeValue ("Fade", Range(0,1)) = 1 }
    HLSLINCLUDE
    #pragma target 4.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    float _FadeValue;
    float4 FinalFragment(Varyings i) : SV_Target
    {
        float4 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, i.texcoord);
        c.a *= _FadeValue;
        return c;
    }
    float4 SingleFragment(Varyings i) : SV_Target
    {
        float4 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, i.texcoord);
        c.a = _FadeValue; // Single deliberately ignores captured source alpha.
        return c;
    }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay" }
        Cull Off ZWrite Off ZTest Always
        ColorMask RGB
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Name "Normal"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FinalFragment
            ENDHLSL
        }
        Pass
        {
            Name "Single"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment SingleFragment
            ENDHLSL
        }
    }
    Fallback Off
}
