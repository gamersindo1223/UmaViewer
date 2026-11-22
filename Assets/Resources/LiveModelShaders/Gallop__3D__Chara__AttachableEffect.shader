// Native source: Gallop/3D/Chara/AttachableEffect
// Asset path: assets/_gallop/resources/shader/3d/character/particleattachableeffect.shader
// Native pathID: 2857952379302570023
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/AttachableEffect"
{
    Properties
    {
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        _CalcedColor ("Calced color", Color) = (1.0, 1.0, 1.0, 1.0)
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorPower ("Color power", Float) = 1.0
        _BlendOp ("BlendOp", Float) = 0.0
        _BlendSrc ("BlendSrc", Float) = 1.0
        _BlendDst ("BlendDst", Float) = 1.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent+400" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 40284.
        Pass
        {
            Tags { "QUEUE"="Transparent+400" "RenderType"="Transparent" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend [_BlendSrc] [_BlendDst], [_BlendSrc] [_BlendDst]
            BlendOp [_BlendOp], [_BlendOp]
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
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__AttachableEffect.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 66941.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Transparent+400" "RenderType"="Transparent" }
            Cull Off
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
            #include "Gallop__3D__Chara__AttachableEffect.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
