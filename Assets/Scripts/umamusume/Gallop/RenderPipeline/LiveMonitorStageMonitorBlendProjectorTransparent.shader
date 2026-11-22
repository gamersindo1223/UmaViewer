// Source: October shader_dec.bundle, native Gallop/3D/Live/Stage/StageMonitorBlendProjectorTransparent
// pathID -2601209960858901121. State/properties copied from m_ParsedForm;
// kernels transcribed from the associated DXBC in LiveMonitorNative.hlsl.
Shader "UmaViewer/Live/StageMonitorBlendProjectorTransparent"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _FilterTex ("Filter Texture", 2D) = "white" {}
        _ColorFade ("Color Fade", Color) = (1.0,1.0,1.0,1.0)
        _SrcBlend ("Src Blend", Float) = 1.0
        _DstBlend ("Dst Blend", Float) = 1.0
        _StencilMask ("Stencil Mask", Float) = 100.0
        _StencilComp ("Stencil Comparison", Float) = 8.0
        _StencilOp ("Stencil Operation", Float) = 0.0
        _MonitorWidth ("Monitor Width", Float) = 0.0
        _MonitorHeight ("Monitor Height", Float) = 0.0
        [HideInInspector] _UVAdjust ("UVAdjust (scale, offset)", Vector) = (1.0,1.0,0.0,0.0)
        [HideInInspector] _FadeTex ("_FadeTex", 2D) = "white" {}
        [HideInInspector] _Alpha ("_Alpha", Float) = 0.0
        [HideInInspector] _BaseColor ("Base Color", Color) = (1.0,1.0,1.0,1.0)
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "MonitorForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back ZWrite Off ZTest Always
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
            Stencil { Ref [_StencilMask] Comp [_StencilComp] Pass [_StencilOp] }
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
            Cull Back ZWrite Off ZTest Always
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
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
            Cull Back ZWrite Off ZTest Always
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
