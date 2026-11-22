// Source: October shader_dec.bundle, native Gallop/3D/Bg/MonitorFog
// pathID 5243031320438373743. State/properties copied from m_ParsedForm;
// kernels transcribed from the associated DXBC in LiveMonitorNative.hlsl.
Shader "UmaViewer/Live/MonitorFog"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "black" {}
        _FilmGrainTex ("Film Grain", 2D) = "white" {}
        _Cull ("Culling", Float) = 2.0
        _StencilMask ("Stencil Mask", Float) = 0.0
        _StencilComp ("Stencil Comparison", Float) = 8.0
        _StencilOp ("Stencil Operation", Float) = 2.0
        _MonitorColorIntensity ("Monitor Color Intensity", Range(0.800000011920929,2.0)) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "MonitorFog"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull] ZWrite On ZTest LEqual
            Blend One Zero, One Zero
            Stencil { Ref [_StencilMask] Comp [_StencilComp] Pass [_StencilOp] }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorFogVertex
            #pragma fragment MonitorFogFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LightMode"="Projector" }
            Cull [_Cull] ZWrite On ZTest LEqual
            Blend One Zero, One Zero
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorExcludedProjectorVertex
            #pragma fragment MonitorExcludedProjectorFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
