// Native source: Gallop/3D/Live/Stage/DefaultCutoff
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultcutoff.shader
// Native pathID: -7175196527345719775
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/DefaultCutoff"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _AmbientColor ("Ambient Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _AlphaCutoff ("Cutoff", Float) = 0.980000019
    }
    SubShader
    {
        Tags { "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
        LOD 0

        // Native pass 0, gpuProgramID 60278.
        Pass
        {
            Tags { "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
            #include "Gallop__3D__Live__Stage__DefaultCutoff.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 120898.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, 1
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Stage__DefaultCutoff.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 133957.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend One Zero, Zero One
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
            #define LIVE_STAGE_VERTEX_PROGRAM 4
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Live__Stage__DefaultCutoff.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 260138.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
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
            #define LIVE_STAGE_VERTEX_PROGRAM 6
            #define LIVE_STAGE_FRAGMENT_PROGRAM 7
            #include "Gallop__3D__Live__Stage__DefaultCutoff.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
