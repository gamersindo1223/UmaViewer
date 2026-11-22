// Native source: Gallop/3D/Chara/ToonFace/TSERAEm
// Asset path: assets/_gallop/resources/shader/3d/character/charactertoonfacetseraem.shader
// Native pathID: -4700954113647597392
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/ToonFace/TSERAEm"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse Map", 2D) = "white" {}
        [NoScaleOffset] _TripleMaskMap ("_TripleMaskMap", 2D) = "white" {}
        [NoScaleOffset] _OptionMaskMap ("_OptionMaskMap", 2D) = "black" {}
        [MaterialToggle] _UseOptionMaskMap ("_UseOptionMaskMap", Float) = 0.0
        [Header(Specular)] _SpecularColor ("_SpecularColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecularPower ("_SpecularPower", Range(0.0, 1.0)) = 0.0
        [NoScaleOffset] [Header(Toon)] _ToonMap ("_ToonMap", 2D) = "white" {}
        _ToonStep ("_ToonStep", Range(0.0, 1.0)) = 0.5
        _ToonFeather ("_ToonFeather", Range(0.0000999999975, 1.0)) = 0.0000999999975
        [NoScaleOffset] [Header(Environment)] _EnvMap ("_EnvMap", 2D) = "black" {}
        _EnvRate ("_EnvRate", Range(0.0, 1.0)) = 0.5
        _EnvBias ("_EnvBias", Range(0.0, 8.0)) = 1.0
        [Header(Rim)] _RimStep ("_RimStep", Range(0.0, 1.0)) = 0.5
        _RimFeather ("_RimFeather", Range(0.0000999999975, 1.0)) = 0.300000012
        _RimColor ("_RimColor", Color) = (1.0, 1.0, 1.0, 0.392199993)
        _RimSpecRate ("_RimSpecRate", Range(0.0, 1.0)) = 0.0
        _RimShadow ("_RimShadow", Range(0.0, 2.0)) = 0.0
        [Header(Outline)] _OutlineWidth ("_OutlineWidth", Range(0.00999999978, 5.0)) = 1.0
        _OutlineColor ("_OutlineColor", Color) = (0.125, 0.0469999984, 0.0, 0.195999995)
        [NoScaleOffset] [Header(Dirt)] _DirtTex ("_DirtTex", 2D) = "black" {}
        _DirtScale ("_DirtScale", Range(0.0, 1.0)) = 1.0
        [NoScaleOffset] [Header(Emissive)] _EmissiveTex ("_EmissiveTex", 2D) = "black" {}
        _EmissiveColor ("_EmissiveColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [Header(Other)] _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Silhouette ("_Silhouette", Range(0.0, 1.0)) = 0.0
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        _ToonBrightColor ("_ToonBrightColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _ToonDarkColor ("_ToonDarkColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
        [HideInInspector] [Header(ModelGradient)] _TopColor ("_TopColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _BottomColor ("_BottomColor", Color) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientScale ("_GradientScale", Range(0.0, 4.0)) = 1.0
        [HideInInspector] _GradientOffset ("_GradientOffset", Range(-1.0, 1.0)) = 0.0
        [HideInInspector] [Enum(None,0,Alpha,1,Multiply,2,Screen,3,Additive,4,Overlay,5)] _GradientBlendMode ("_GradientBlendMode", Float) = 0.0
        [HideInInspector] _GradientBlendAlpha ("_GradientBlendAlpha", Range(0.0, 1.0)) = 0.5
        [HideInInspector] [Enum(Off,0,On,1)] _IsGradientOutline ("_IsGradientOutline", Float) = 0.0
        [HideInInspector] [Enum(Off,0,On,1)] _IsGradientScreenMode ("_IsGradientScreenMode", Float) = 0.0
        [HideInInspector] _GradientStartPos ("_GradientStartPos", Vector) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientEndPos ("_GradientEndPos", Vector) = (0.0, 1.0, 0.0, 1.0)
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Cutoff ("_Cutoff", Range(0.0, 1.0)) = 0.980000019
        _UseOriginalDirectionalLight ("_UseOriginalDirectionalLight", Float) = 0.0
        _OriginalDirectionalLightDir ("_OriginalDirectionalLightDir", Vector) = (1.0, 1.0, 1.0, 1.0)
        _CheekPretenseThreshold ("_CheekPretenseThreshold", Range(0.0, 0.999899983)) = 0.774999976
        _NosePretenseThreshold ("_NosePretenseThreshold", Range(0.0, 0.999899983)) = 0.774999976
        _NoseVisibility ("_NoseVisibility", Range(0.0, 1.0)) = 1.0
        _CylinderBlend ("_CylinderBlend", Range(0.0, 1.0)) = 0.0
        _HairNormalBlend ("_HairNormalBlend", Range(0.0, 1.0)) = 1.0
        _VertexColorToonPower ("_VertexColorToonPower", Range(0.0, 2.0)) = 1.0
        _faceShadowAlpha ("_faceShadowAlpha", Range(0.0, 1.0)) = 0.0
        _faceShadowEndY ("_faceShadowEndY", Range(-1.0, 1.0)) = 0.0
        _faceShadowLength ("_faceShadowLength", Range(0.0, 1.0)) = 0.100000001
        _faceShadowColor ("_faceShadowColor", Color) = (0.600000024, 0.600000024, 1.0, 1.0)
        [HideInInspector] _NormalizeNormal ("_NormalizeNormal", Range(0.0, 1.0)) = 0.0
        [NoScaleOffset] [Header(MaskColor)] _MaskColorTex ("MaskColorTex", 2D) = "gray" {}
        _MaskColorR1 ("MaskColorR1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorR2 ("MaskColorR2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorG1 ("MaskColorG1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorG2 ("MaskColorG2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorB1 ("MaskColorB1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskColorB2 ("MaskColorB2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorR1 ("MaskToonColorR1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorR2 ("MaskToonColorR2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorG1 ("MaskToonColorG1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorG2 ("MaskToonColorG2", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorB1 ("MaskToonColorB1", Color) = (1.0, 1.0, 1.0, 1.0)
        _MaskToonColorB2 ("MaskToonColorB2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _NoseVisibility ("_NoseVisibility", Range(0.0, 1.0)) = 0.0
        [HideInInspector] _DirtRate ("_DirtRate", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _FaceUp ("_FaceUp", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _FaceForward ("_FaceForward", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _FaceCenterPos ("_FaceCenterPos", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _RimShadowRate ("_RimShadowRate", Float) = 0.0
        [HideInInspector] _RimHorizonOffset ("_RimHorizonOffset", Float) = 0.0
        [HideInInspector] _RimVerticalOffset ("_RimHorizonOffset", Float) = 0.0
        [HideInInspector] _RimStep2 ("_RimStep2", Float) = 0.100000001
        [HideInInspector] _RimFeather2 ("_RimFeather2", Float) = 0.00999999978
        [HideInInspector] _RimColor2 ("_RimColor2", Vector) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _RimSpecRate2 ("_RimSpecRate2", Float) = 0.5
        [HideInInspector] _RimHorizonOffset2 ("_RimHorizonOffset2", Float) = 0.0
        [HideInInspector] _RimVerticalOffset2 ("_RimVerticalOffset2", Float) = 0.0
        [HideInInspector] _RimShadowRate2 ("_RimShadowRate2", Float) = 0.0
        [HideInInspector] [Enum(Gallop.RenderPipeline.CutoffType)] _CutoffType ("_SupportCutoffType", Float) = 1.0
        [Header(UVEmissive)] _UVEmissiveTex ("_UVEmissiveTex", 2D) = "black" {}
        _UVEmissiveMaskTex ("_UVEmissiveMaskTex", 2D) = "black" {}
        _UVEmissiveRange ("_UVEmissiveRange", Vector) = (0.0, 0.0, 1.0, 1.0)
        [HideInInspector] _UVEmissiveScroll ("_UVEmissiveScroll", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _UVEmissivePower ("_UVEmissivePower", Float) = 0.0
    }
    SubShader
    {
        Tags { "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 12270.
        Pass
        {
            Name "PreDepth"
            Tags { "LIGHTMODE"="PreUniversalForward" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 69304.
        Pass
        {
            Name "Toon"
            Tags { "LIGHTMODE"="UniversalForward" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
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
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #if defined(_ADDITIONAL_LIGHTS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #elif defined(_ADDITIONAL_LIGHTS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #elif !defined(_ADDITIONAL_LIGHTS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #elif !defined(_ADDITIONAL_LIGHTS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            // Native strips additional-shadow-without-additional-light combinations.
            // Its shadow flag is inactive outside the additional-light branch.
            #if defined(_ADDITIONAL_LIGHT_SHADOWS) && defined(_ADDITIONAL_LIGHTS)
            #define LIVE_MODEL_ADDITIONAL_SHADOWS 1
            #endif
            #if defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif !defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #elif defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif defined(USE_MASK_COLOR) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif !defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #elif !defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #elif defined(USE_MASK_COLOR) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 4
            #elif !defined(USE_MASK_COLOR) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #elif !defined(USE_MASK_COLOR) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #elif !defined(USE_MASK_COLOR) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_MODEL_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 152998.
        Pass
        {
            Name "Outline"
            Tags { "LIGHTMODE"="Outline" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest Less
            ZWrite On
            Offset 1, -1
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
            #define LIVE_MODEL_VERTEX_PROGRAM 5
            #if defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 7
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 6
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 201870.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #define LIVE_MODEL_VERTEX_PROGRAM 8
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 4, gpuProgramID 297360.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #define LIVE_MODEL_VERTEX_PROGRAM 9
            #if defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 11
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_MODEL_FRAGMENT_PROGRAM 10
            #else
            #error Native_character_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 5, gpuProgramID 372578.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #define LIVE_MODEL_VERTEX_PROGRAM 12
            #define LIVE_MODEL_FRAGMENT_PROGRAM 13
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 6, gpuProgramID 397827.
        Pass
        {
            Name "BlendProjector"
            Tags { "LIGHTMODE"="BlendProjector" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, -1
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 14
            #define LIVE_MODEL_FRAGMENT_PROGRAM 15
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 7, gpuProgramID 505359.
        Pass
        {
            Name "MulProjector"
            Tags { "LIGHTMODE"="MulProjector" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, -1
            AlphaToMask Off
            Blend Zero SrcColor, Zero SrcColor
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
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 14
            #define LIVE_MODEL_FRAGMENT_PROGRAM 16
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }

        // Native pass 8, gpuProgramID 525146.
        Pass
        {
            Name "AddProjector"
            Tags { "LIGHTMODE"="AddProjector" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Front
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, -1
            AlphaToMask Off
            Blend One One, One One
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
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 14
            #define LIVE_MODEL_FRAGMENT_PROGRAM 16
            #include "Gallop__3D__Chara__ToonFace__TSERAEm.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
