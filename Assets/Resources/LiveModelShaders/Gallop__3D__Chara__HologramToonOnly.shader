// Native source: Gallop/3D/Chara/HologramToonOnly
// Asset path: assets/_gallop/resources/shader/3d/character/hologramtoononly.shader
// Native pathID: 3888509248500646239
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/HologramToonOnly"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse Map", 2D) = "white" {}
        [Header(Other)] _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
        [HideInInspector] _ZWrite ("_ZWrite", Float) = 1.0
        [HideInInspector] _ZTest ("_ZTest", Float) = 4.0
    }
    SubShader
    {
        Tags { "Mirror"="CharaAlphaCutOff" "MyShadow"="Chara" "QUEUE"="AlphaTest" "RenderType"="Transparent" }
        LOD 100

        // Native pass 0, gpuProgramID 40815.
        Pass
        {
            Name "PreDepth"
            Tags { "LIGHTMODE"="PreUniversalForward" "Mirror"="CharaAlphaCutOff" "MyShadow"="Chara" "QUEUE"="AlphaTest" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, 1
            AlphaToMask Off
            Blend Off
            BlendOp Add, Add
            ColorMask 0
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
            #include "Gallop__3D__Chara__HologramToonOnly.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 125967.
        Pass
        {
            Name "HologramToonOnly"
            Tags { "LIGHTMODE"="UniversalForward" "Mirror"="CharaAlphaCutOff" "MyShadow"="Chara" "QUEUE"="AlphaTest" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest [_ZTest]
            ZWrite [_ZWrite]
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            BlendOp Add, Max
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
            #include "Gallop__3D__Chara__HologramToonOnly.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 185822.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "Mirror"="CharaAlphaCutOff" "MyShadow"="Chara" "QUEUE"="AlphaTest" "RenderType"="Transparent" }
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
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__HologramToonOnly.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
