// Native source: Gallop/3D/Live/Stage/TransparentAlpha (CutoffFog)
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagecutofffog.shader
// Native pathID: 4261519428398757450
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/TransparentAlpha (CutoffFog)"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
        _Cutoff ("_Cutoff", Range(0.0, 1.0)) = 0.980000019
        [KeywordEnum(None, Front, Back)] _Cull ("Culling", Float) = 2.0
    }
    SubShader
    {
        Tags { "FORCENOSHADOWCASTING"="true" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
        LOD 0

        // Native pass 0, gpuProgramID 44641.
        Pass
        {
            Tags { "FORCENOSHADOWCASTING"="true" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull [_Cull]
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset -1, -1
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
                Pass Replace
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
            #include "Gallop__3D__Live__Stage__TransparentAlpha (CutoffFog).hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 93258.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="SimpleMirrorCaster" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset -1, -1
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
            #include "Gallop__3D__Live__Stage__TransparentAlpha (CutoffFog).hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 174265.
        Pass
        {
            Name "Projector"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="Projector" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull [_Cull]
            ZClip On
            ZTest LEqual
            ZWrite On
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
            #include "Gallop__3D__Live__Stage__TransparentAlpha (CutoffFog).hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
