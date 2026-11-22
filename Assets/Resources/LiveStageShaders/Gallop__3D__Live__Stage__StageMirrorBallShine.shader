// Native source: Gallop/3D/Live/Stage/StageMirrorBallShine
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagemirrorballshine.shader
// Native pathID: 1126121279680008704
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/StageMirrorBallShine"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _DiscoTex ("_DiscoTex", 2D) = "white" {}
        _Bias ("_Bias", Range(0.0, 4.0)) = 1.0
        _ShineContrast ("ShineContrast", Range(0.100000001, 30.0)) = 1.0
        _ShineContrastCenter ("ShineContrastCenter", Range(0.0, 1.0)) = 0.5
    }
    SubShader
    {
        Tags { "Mirror"="DiscoBall" "QUEUE"="Geometry" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 24522.
        Pass
        {
            Name "MirrorBallShine"
            Tags { "LIGHTMODE"="UniversalForward" "Mirror"="DiscoBall" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Stage__StageMirrorBallShine.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 116022.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "Mirror"="DiscoBall" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #include "Gallop__3D__Live__Stage__StageMirrorBallShine.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 144823.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "Mirror"="DiscoBall" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #define LIVE_STAGE_VERTEX_PROGRAM 4
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Live__Stage__StageMirrorBallShine.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
