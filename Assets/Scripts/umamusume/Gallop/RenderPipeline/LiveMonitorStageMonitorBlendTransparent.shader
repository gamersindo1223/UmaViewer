// Source: October shader_dec.bundle, native Gallop/3D/Live/Stage/StageMonitorBlendTransparent
// pathID -3660714614504440365. State/properties copied from m_ParsedForm;
// kernels transcribed from the associated DXBC in LiveMonitorNative.hlsl.
Shader "UmaViewer/Live/StageMonitorBlendTransparent"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
        _FilterTex ("_FilterTex", 2D) = "white" {}
        _FadeTex ("_FadeTex", 2D) = "white" {}
        _Alpha ("Alpha", Float) = 0.0
        _ColorFade ("Color Fade", Color) = (1.0,1.0,1.0,1.0)
        _BaseColor ("Base Color", Color) = (0.0,0.0,0.0,0.0)
        _SrcBlend ("Src Blend", Float) = 5.0
        _DstBlend ("Dst Blend", Float) = 10.0
        _MonitorWidth ("Monitor width", Float) = 0.0
        _MonitorHeight ("Monitor height", Float) = 0.0
        [HideInInspector] _UVAdjust ("UVAdjust (scale, offset)", Vector) = (1.0,1.0,0.0,0.0)
    }
    SubShader
    {
        Tags { "Mirror"="StageMonitor" "QUEUE"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "StageMonitorBlendTransparent"
            Tags { "LightMode"="UniversalForward" }
            Cull Back ZWrite Off ZTest LEqual
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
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
            Name "SimpleMirrorCaster"
            Tags { "LightMode"="SimpleMirrorCaster" }
            Cull Back ZWrite Off ZTest LEqual
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex MonitorMirrorVertex
            #pragma fragment MonitorFragment
            #include "LiveMonitorNative.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LightMode"="Projector" }
            Cull Back ZWrite Off ZTest LEqual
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
