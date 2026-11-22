// Pipeline copy only: replaces native Graphics/CommandBuffer.Blit image transfer, with explicit
// source viewport addressing. No monitor shading, tone mapping, alpha repair or color adjustment.
Shader "Hidden/Gallop/LiveMonitorCopy"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Copy"
            Cull Off ZWrite Off ZTest Always Blend Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex Vert
            #pragma fragment FragBilinear
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
