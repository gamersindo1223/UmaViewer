// Native source: Gallop/3D/Live/Stage/StageLightBlinkFadeout
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagelightblinkfadeout.shader
// Native pathID: 317643387544000594
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/StageLightBlinkFadeout"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse Texture", 2D) = "white" {}
        _BlinkLightColor ("Blink Light Color", Color) = (0.0, 0.0, 0.0, 0.0)
        _ColorPower ("Color Power", Float) = 1.0
        [Enum(Off, 0, On, 1)] _UseNormalCorrection ("Use Normal Correction", Float) = 1.0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1.0
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 1.0
        [HideInInspector] _FadeoutHeightStart ("Fadeout Height Start", Float) = 0.0
        [HideInInspector] _FadeoutHeightEnd ("Fadeout Height End", Float) = 0.0
        [HideInInspector] _FadeoutHeightLength ("Fadeout Height Length", Float) = 1.0
    }
    SubShader
    {
        Tags { "Mirror"="StageLightBlink" "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 47150.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "Mirror"="StageLightBlink" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
            BlendOp Add, Add
            ColorMask RGBA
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
            #include "Gallop__3D__Live__Stage__StageLightBlinkFadeout.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 101104.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "Mirror"="StageLightBlink" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend [_SrcBlend] [_DstBlend], [_SrcBlend] [_DstBlend]
            BlendOp Add, Add
            ColorMask RGBA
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
            #include "Gallop__3D__Live__Stage__StageLightBlinkFadeout.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 191739.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "Mirror"="StageLightBlink" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend Off
            BlendOp Add, Add
            ColorMask RGBA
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
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Stage__StageLightBlinkFadeout.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
