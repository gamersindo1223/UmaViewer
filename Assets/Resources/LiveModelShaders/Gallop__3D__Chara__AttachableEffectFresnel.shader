// Native source: Gallop/3D/Chara/AttachableEffectFresnel
// Asset path: assets/_gallop/resources/shader/3d/character/particleattachableeffectfresnel.shader
// Native pathID: 8897252237628087362
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/AttachableEffectFresnel"
{
    Properties
    {
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorPower ("Color power", Float) = 1.0
        _Strength ("Strength", Range(0.0, 10.0)) = 1.0
        _Threshold ("Threshold", Range(0.0, 1.0)) = 0.0
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
    }
    SubShader
    {
        Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 18671.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend One One, One One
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__AttachableEffectFresnel.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 94153.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Back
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__AttachableEffectFresnel.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
