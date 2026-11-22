// Native source: Gallop/3D/Live/Stage/StageSunCatcher
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagesuncatcher.shader
// Native pathID: 5651388980965359883
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/StageSunCatcher"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Texture", 2D) = "white" {}
        _DiscoTex ("DiscoTex", 2D) = "white" {}
        _Bias ("Bias", Range(0.0, 4.0)) = 1.0
        _MulColor0 ("MulColor0", Color) = (1.0, 1.0, 1.0, 1.0)
        [PowerSlider(2.0)] _Fresnel ("Fresnel", Range(0.0, 1.0)) = 0.0199999996
        _PrismThresholdMin ("PrismThresholdMin", Range(0.0, 1.0)) = 0.100000001
        _PrismThresholdMax ("PrismThresholdMax", Range(0.0, 1.0)) = 0.300000012
        _FresnelThreshold ("FresnelThreshold", Range(0.0, 1.0)) = 0.5
        _LightColor ("LightColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _PrismRate ("PrismRate", Range(0.0, 1.0)) = 0.5
        _LightRate ("LightRate", Range(0.0, 1.0)) = 0.5
        _AppTime ("AppTime", Float) = 0.0
    }
    SubShader
    {
        Tags { "Mirror"="DiscoBall" "QUEUE"="AlphaTest+50" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 61425.
        Pass
        {
            Name "StageSunCatcher"
            Tags { "LIGHTMODE"="UniversalForward" "Mirror"="DiscoBall" "QUEUE"="AlphaTest+50" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            BlendOp Add, Add
            ColorMask RGB
            Stencil
            {
                Ref 0
                ReadMask 255
                WriteMask 255
                Comp Always
                Pass Keep
                Fail Keep
                ZFail Keep
            }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Stage__StageSunCatcher.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 94335.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "Mirror"="DiscoBall" "QUEUE"="AlphaTest+50" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, 1
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            BlendOp Add, Add
            ColorMask RGB
            Stencil
            {
                Ref 0
                ReadMask 255
                WriteMask 255
                Comp Always
                Pass Keep
                Fail Keep
                ZFail Keep
            }
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Stage__StageSunCatcher.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 193424.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "Mirror"="DiscoBall" "QUEUE"="AlphaTest+50" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            BlendOp Add, Add
            ColorMask RGB
            Stencil
            {
                Ref 0
                ReadMask 255
                WriteMask 255
                Comp Always
                Pass Keep
                Fail Keep
                ZFail Keep
            }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 4
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Live__Stage__StageSunCatcher.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
