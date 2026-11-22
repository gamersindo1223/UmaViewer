// Native source: Gallop/3D/Chara/ToonEye/TRefCf
// Asset path: assets/_gallop/resources/shader/3d/character/charactertooneyetrefcf.shader
// Native pathID: 5961921640928477900
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/ToonEye/TRefCf"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse", 2D) = "white" {}
        [NoScaleOffset] _High0Tex ("High0", 2D) = "black" {}
        [NoScaleOffset] _High1Tex ("High1", 2D) = "black" {}
        [NoScaleOffset] _High2Tex ("High2", 2D) = "black" {}
        [NoScaleOffset] _WetTex ("Wet Texture", 2D) = "black" {}
        _WetRate ("Wet Rate", Range(0.0, 1.0)) = 1.0
        _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Silhouette ("_Silhouette", Range(0.0, 1.0)) = 0.0
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Limit ("_Limit", Range(0.0, 1.0)) = 0.5
        [HideInInspector] [Header(ModelGradient)] _TopColor ("_TopColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _BottomColor ("_BottomColor", Color) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientScale ("_GradientScale", Range(0.0, 4.0)) = 1.0
        [HideInInspector] _GradientOffset ("_GradientOffset", Range(-1.0, 1.0)) = 0.0
        [HideInInspector] [Enum(None,0,Alpha,1,Multiply,2,Screen,3,Additive,4,Overlay,5)] _GradientBlendMode ("_GradientBlendMode", Float) = 0.0
        [HideInInspector] _GradientBlendAlpha ("_GradientBlendAlpha", Range(0.0, 1.0)) = 0.5
        [HideInInspector] [Enum(Off,0,On,1)] _IsGradientScreenMode ("_IsGradientScreenMode", Float) = 0.0
        [HideInInspector] _GradientStartPos ("_GradientStartPos", Vector) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientEndPos ("_GradientEndPos", Vector) = (0.0, 1.0, 0.0, 1.0)
        [Header(Stencil)] _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 0.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
        [Header(Toon)] _ToonStep ("_ToonStep", Range(0.0, 1.0)) = 0.400000006
        _ToonFeather ("_ToonFeather", Range(0.0000999999975, 1.0)) = 0.100000001
        _ToonBrightColor ("_ToonBrightColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _ToonDarkColor ("_ToonDarkColor", Color) = (1.0, 1.0, 1.0, 0.0)
        [MaterialToggle] _UseOriginalDirectionalLight ("_UseOriginalDirectionalLight", Float) = 0.0
        _OriginalDirectionalLightDir ("_OriginalDirectionalLightDir", Vector) = (1.0, 1.0, 1.0, 1.0)
        _CylinderBlend ("_CylinderBlend", Range(0.0, 1.0)) = 0.0
        [HideInInspector] _NormalizeNormal ("_NormalizeNormal", Range(0.0, 1.0)) = 0.0
        [NoScaleOffset] [Header(MaskColor)] _MaskColorTex ("MaskColorTex", 2D) = "gray" {}
        _MaskColorR1 ("MaskColorR1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorR2 ("MaskColorR2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorG1 ("MaskColorG1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorG2 ("MaskColorG2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorB1 ("MaskColorB1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorB2 ("MaskColorB2", Color) = (1.0, 1.0, 1.0, 1.0)
        _ReflectionTex ("_ReflectionTex", 2D) = "black" {}
        _ReflectionMask ("_ReflectionMask", 2D) = "red" {}
        _ReflectionRate ("_ReflectionRate", Float) = 0.0
        _ReflectionOffsetScaleUV ("_ReflectionOffsetScaleUV", Vector) = (0.0, 0.0, 1.0, 1.0)
        _FadeColor ("_FadeColor", Vector) = (1.0, 1.0, 1.0, 1.0)
        _FadeRate ("_FadeRate", Float) = 1.0
        [HideInInspector] _ZWrite ("_ZWrite", Float) = 1.0
        [HideInInspector] _ZTest ("_ZTest", Float) = 4.0
        _EyePupliScale ("_EyePupliScale", Float) = 1.0
        _FaceUp ("_FaceUp", Vector) = (0.0, 0.0, 0.0, 0.0)
        _FaceForward ("_FaceForward", Vector) = (0.0, 0.0, 0.0, 0.0)
        _FaceCenterPos ("_FaceCenterPos", Vector) = (0.0, 0.0, 0.0, 0.0)
        _Offset ("_Offset", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] [Enum(Gallop.RenderPipeline.CutoffType)] _CutoffType ("_SupportCutoffType", Float) = 3.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 58654.
        Pass
        {
            Name "DepthWrite"
            Tags { "LIGHTMODE"="SRPDEFAULTUNLIT" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend Off
            BlendOp Add, Add
            ColorMask 0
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
            #include "Gallop__3D__Chara__ToonEye__TRefCf.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 88293.
        Pass
        {
            Name "ToonEye"
            Tags { "LIGHTMODE"="UniversalForward" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest [_ZTest]
            ZWrite [_ZWrite]
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #if defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonEye__TRefCf.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 134648.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "RenderType"="Opaque" }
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
            #pragma multi_compile_fragment _ USE_MASK_COLOR
            #define LIVE_MODEL_VERTEX_PROGRAM 5
            #if defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 6
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 6
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonEye__TRefCf.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 238901.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "RenderType"="Opaque" }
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
            #define LIVE_MODEL_VERTEX_PROGRAM 7
            #define LIVE_MODEL_FRAGMENT_PROGRAM 8
            #include "Gallop__3D__Chara__ToonEye__TRefCf.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
