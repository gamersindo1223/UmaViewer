// Source: October shader_dec.bundle, native Gallop/3D/Live/Stage/MonitorAdditive
// pathID 4732995872410628849. State/properties copied from m_ParsedForm;
// kernels transcribed from the associated DXBC in LiveMonitorNative.hlsl.
Shader "UmaViewer/Live/MonitorAdditive"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
        _FilterTex ("_FilterTex", 2D) = "white" {}
        _ColorFade ("Color Fade", Color) = (1.0,1.0,1.0,1.0)
        _MonitorWidth ("Monitor width", Float) = 0.0
        _MonitorHeight ("Monitor height", Float) = 0.0
        [HideInInspector] _UVAdjust ("UVAdjust (scale, offset)", Vector) = (1.0,1.0,0.0,0.0)
        [HideInInspector] _FadeTex ("_FadeTex", 2D) = "white" {}
        [HideInInspector] _Alpha ("_Alpha", Float) = 0.0
        [HideInInspector] _BaseColor ("Base Color", Color) = (1.0,1.0,1.0,1.0)
    }
    SubShader
    {
        Tags { "QUEUE"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "MonitorForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back ZWrite On ZTest LEqual
            Blend One One, Zero One
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorVertex
            #pragma fragment MonitorFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull Back ZWrite On ZTest LEqual
            Blend One Zero, One Zero
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorShadowVertex
            #pragma fragment MonitorShadowFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LightMode"="SimpleMirrorCaster" }
            Cull Back ZWrite On ZTest LEqual
            Blend One Zero, Zero One
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorMirrorVertex
            #pragma fragment MonitorAdditiveMirrorFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LightMode"="Projector" }
            Cull Back ZWrite On ZTest LEqual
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
