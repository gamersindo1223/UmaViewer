// Native source: Gallop/3D/Chara/MiniCharaBody
// Asset path: assets/_gallop/resources/shader/3d/character/minicharabody.shader
// Native pathID: -5206182483057502623
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/MiniCharaBody"
{
    Properties
    {
        _MainTex ("Diffuse Map", 2D) = "white" {}
        _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
        [NoScaleOffset] [Header(Emissive)] _EmissiveTex ("_EmissiveTex", 2D) = "black" {}
        _EmissiveColor ("_EmissiveColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [Header(Outline)] _OutlineWidth ("_OutlineWidth", Range(0.00999999978, 5.0)) = 1.0
        _OutlineColor ("_OutlineColor", Color) = (0.125, 0.0469999984, 0.0, 0.0979999974)
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        [Header(Bold Outline)] _BoldOutlineWidth ("_BoldOutlineWidth", Range(0.00999999978, 100.0)) = 3.0
        _BoldOutlineColor ("_BoldOutlineColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
    }
    SubShader
    {
        Tags { "QUEUE"="Geometry-1" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 33951.
        Pass
        {
            Name "MiniCharaBodyBoldOutline"
            Tags { "LIGHTMODE"="BoldOutline" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest LEqual
            ZWrite Off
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
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 75750.
        Pass
        {
            Name "MiniCharaBody"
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
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 189406.
        Pass
        {
            Name "MiniCharaBodyOutline"
            Tags { "LIGHTMODE"="Outline" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest Less
            ZWrite On
            Offset 1, -1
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
            #define LIVE_MODEL_VERTEX_PROGRAM 4
            #define LIVE_MODEL_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 232353.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Off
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
            #define LIVE_MODEL_VERTEX_PROGRAM 4
            #define LIVE_MODEL_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }

        // Native pass 4, gpuProgramID 299178.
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
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }

        // Native pass 5, gpuProgramID 381647.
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
            #define LIVE_MODEL_VERTEX_PROGRAM 6
            #define LIVE_MODEL_FRAGMENT_PROGRAM 7
            #include "Gallop__3D__Chara__MiniCharaBody.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
