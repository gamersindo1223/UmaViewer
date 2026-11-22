// Native source: Gallop/3D/Chara/DitherMultiplyCheek
// Asset path: assets/_gallop/resources/shader/3d/character/characterdithermultiplycheek.shader
// Native pathID: -4123453703345093729
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/DitherMultiplyCheek"
{
    Properties
    {
        _MainTex ("Particle Texture", 2D) = "white" {}
        _DirtTex ("_DirtTex", 2D) = "black" {}
        _DirtScale ("_DirtScale", Range(0.0, 1.0)) = 1.0
        _DitherTex ("_DitherTex", 2D) = "white" {}
        _DitherCutt ("_DitherCutt", Range(0.0, 1.0)) = 0.0799999982
        _CheekRate ("_CheekRate", Range(0.0, 1.0)) = 1.0
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        [HideInInspector] _DirtRate ("_DirtRate", Vector) = (0.0, 0.0, 0.0, 0.0)
    }
    SubShader
    {
        Tags { "FORCENOSHADOWCASTING"="true" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 49173.
        Pass
        {
            Name "MultiplyCheek"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend DstColor Zero, DstColor Zero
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__DitherMultiplyCheek.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 90029.
        Pass
        {
            Name "Projector"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="Projector" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend DstColor Zero, DstColor Zero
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__DitherMultiplyCheek.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
