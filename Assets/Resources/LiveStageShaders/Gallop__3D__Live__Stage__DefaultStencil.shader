// Native source: Gallop/3D/Live/Stage/DefaultStencil
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultstencil.shader
// Native pathID: 7271750082953846308
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/DefaultStencil"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _AmbientColor ("Ambient Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _AddColor ("Add Color", Color) = (0.0, 0.0, 0.0, 0.0)
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
    }
    SubShader
    {
        Tags { "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 12824.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
                Ref [_StencilMask]
                ReadMask 255
                WriteMask 255
                Comp [_StencilComp]
                Pass [_StencilOp]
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
            #include "Gallop__3D__Live__Stage__DefaultStencil.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 125924.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #include "Gallop__3D__Live__Stage__DefaultStencil.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 169714.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
                Ref [_StencilMask]
                ReadMask 255
                WriteMask 255
                Comp [_StencilComp]
                Pass [_StencilOp]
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
            #include "Gallop__3D__Live__Stage__DefaultStencil.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 242620.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #include "Gallop__3D__Live__Stage__DefaultStencil.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
