// Native source: Gallop/3D/Chara/ToonEye/HighlightOnly
// Asset path: assets/_gallop/resources/shader/3d/character/eyehighlightonly.shader
// Native pathID: -4518136842864596026
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/ToonEye/HighlightOnly"
{
    Properties
    {
        [NoScaleOffset] _High0Tex ("High0", 2D) = "black" {}
        [NoScaleOffset] _High1Tex ("High1", 2D) = "black" {}
        [NoScaleOffset] _High2Tex ("High2", 2D) = "black" {}
        _Limit ("_Limit", Range(0.0, 1.0)) = 0.5
        [Header(Stencil)] _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 0.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
        [HideInInspector] _ZWrite ("_ZWrite", Float) = 1.0
        [HideInInspector] _ZTest ("_ZTest", Float) = 4.0
        _EyePupliScale ("_EyePupliScale", Float) = 1.0
        _FaceUp ("_FaceUp", Vector) = (0.0, 0.0, 0.0, 0.0)
        _FaceForward ("_FaceForward", Vector) = (0.0, 0.0, 0.0, 0.0)
        _FaceCenterPos ("_FaceCenterPos", Vector) = (0.0, 0.0, 0.0, 0.0)
        _Offset ("_Offset", Vector) = (0.0, 0.0, 0.0, 0.0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 36695.
        Pass
        {
            Name "EyeHighlightOnly"
            Tags { "LIGHTMODE"="UniversalForward" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest [_ZTest]
            ZWrite [_ZWrite]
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
            #pragma multi_compile_fragment _ USE_MASK_COLOR
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #if defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonEye__HighlightOnly.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
