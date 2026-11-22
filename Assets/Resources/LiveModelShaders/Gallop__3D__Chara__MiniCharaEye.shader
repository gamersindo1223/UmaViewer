// Native source: Gallop/3D/Chara/MiniCharaEye
// Asset path: assets/_gallop/resources/shader/3d/character/minicharaeye.shader
// Native pathID: 6562527376202759067
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/MiniCharaEye"
{
    Properties
    {
        _MainTex ("Diffuse Map", 2D) = "white" {}
        _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _StencilMask ("Stencil Mask", Float) = 100.0
        _UVOffset ("_UVOffset", Vector) = (0.0, 0.0, 0.0, 0.0)
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
    }
    SubShader
    {
        Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 33820.
        Pass
        {
            Name "Unlit"
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__MiniCharaEye.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 71773.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__MiniCharaEye.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 171707.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__MiniCharaEye.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
