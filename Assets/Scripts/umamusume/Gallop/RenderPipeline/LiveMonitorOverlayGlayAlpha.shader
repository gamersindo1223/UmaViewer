// Source: October shader_dec.bundle, native Gallop/3D/Live/Stage/MonitorOverlayGlayAlpha
// pathID -1645924365496965357. State/properties copied from m_ParsedForm;
// kernels transcribed from the associated DXBC in LiveMonitorNative.hlsl.
Shader "UmaViewer/Live/MonitorOverlayGlayAlpha"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
        _OverlayTex ("_OverlayTex", 2D) = "white" {}
        _FilterTex ("_FilterTex", 2D) = "white" {}
        _FadeTex ("_FadeTex", 2D) = "white" {}
        _MonitorWidth ("Monitor width", Float) = 0.0
        _MonitorHeight ("Monitor height", Float) = 0.0
        [HideInInspector] _UVAdjust ("UVAdjust (scale, offset)", Vector) = (1.0,1.0,0.0,0.0)
        [HideInInspector] _Alpha ("_Alpha", Float) = 0.0
        [HideInInspector] _BaseColor ("Base Color", Color) = (1.0,1.0,1.0,1.0)
        [HideInInspector] _ColorFade ("Color Fade", Color) = (1.0,1.0,1.0,1.0)
    }
    SubShader
    {
        Tags { "Mirror"="StageMonitor" "QUEUE"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "MonitorForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back ZWrite On ZTest LEqual
            Blend One Zero, Zero One
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorVertex
            #pragma fragment MonitorFragment
            #define LIVE_MONITOR_OVERLAY 1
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
            #define LIVE_MONITOR_OVERLAY 1
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
