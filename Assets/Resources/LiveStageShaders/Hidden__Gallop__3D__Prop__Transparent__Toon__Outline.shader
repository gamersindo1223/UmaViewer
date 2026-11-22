// Native source: Hidden/Gallop/3D/Prop/Transparent/Toon/Outline
// Asset path: assets/_gallop/resources/shader/3d/character/proptransparenttoonoutline.shader
// Native pathID: -2102288011953807053
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Hidden/Gallop/3D/Prop/Transparent/Toon/Outline"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse Map", 2D) = "white" {}
        [Header(Rim)] _RimStep ("_RimStep", Range(0.0, 1.0)) = 0.5
        _RimFeather ("_RimFeather", Range(0.0000999999975, 1.0)) = 0.300000012
        _RimColor ("_RimColor", Color) = (1.0, 1.0, 1.0, 0.392199993)
        _RimSpecRate ("_RimSpecRate", Range(0.0, 1.0)) = 0.0
        _RimShadow ("_RimShadow", Range(0.0, 2.0)) = 0.0
        [Header(Outline)] _OutlineWidth ("_OutlineWidth", Range(0.00999999978, 5.0)) = 1.0
        _OutlineColor ("_OutlineColor", Color) = (0.125, 0.0469999984, 0.0, 0.0979999974)
        [NoScaleOffset] [Header(Emissive)] _EmissiveTex ("_EmissiveTex", 2D) = "black" {}
        _EmissiveColor ("_EmissiveColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [Header(Other)] _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Silhouette ("_Silhouette", Range(0.0, 1.0)) = 0.0
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2.0
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecularColor ("_SpecularColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecularPower ("_SpecularPower", Range(0.0, 1.0)) = 0.0
        [HideInInspector] [Header(ModelGradient)] _TopColor ("_TopColor", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _BottomColor ("_BottomColor", Color) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientScale ("_GradientScale", Range(0.0, 4.0)) = 1.0
        [HideInInspector] _GradientOffset ("_GradientOffset", Range(-1.0, 1.0)) = 0.0
        [HideInInspector] [Enum(None,0,Alpha,1,Multiply,2,Screen,3,Additive,4,Overlay,5)] _GradientBlendMode ("_GradientBlendMode", Float) = 0.0
        [HideInInspector] _GradientBlendAlpha ("_GradientBlendAlpha", Range(0.0, 1.0)) = 0.5
        [HideInInspector] [Enum(Off,0,On,1)] _IsGradientOutline ("_IsGradientOutline", Float) = 0.0
        [HideInInspector] _GradientStartPos ("_GradientStartPos", Vector) = (0.0, 0.0, 0.0, 1.0)
        [HideInInspector] _GradientEndPos ("_GradientEndPos", Vector) = (0.0, 1.0, 0.0, 1.0)
        [HideInInspector] [Enum(Off,0,On,1)] _IsGradientScreenMode ("_IsGradientScreenMode", Float) = 0.0
        [HideInInspector] _UseOptionMaskMap ("_UseOptionMaskMap", Float) = 0.0
        [HideInInspector] _RimStep ("_RimStep", Float) = 0.0
        [HideInInspector] _RimFeather ("_RimFeather", Float) = 0.0
        [HideInInspector] _RimColor ("_RimColor", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _RimShadow ("_RimShadow", Float) = 0.0
        [HideInInspector] _RimSpecRate ("_RimSpecRate", Float) = 0.0
        [HideInInspector] _RimShadowRate ("_RimShadowRate", Float) = 0.0
        [HideInInspector] _UseOriginalDirectionalLight ("_UseOriginalDirectionalLight", Float) = 0.0
        [HideInInspector] _OriginalDirectionalLightDir ("_OriginalDirectionalLightDir", Vector) = (0.0, 0.0, 0.0, 0.0)
    }
    SubShader
    {
        Tags { "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 26509.
        Pass
        {
            Name "DepthWrite"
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
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #if defined(_ADDITIONAL_LIGHTS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #elif defined(_ADDITIONAL_LIGHTS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #elif !defined(_ADDITIONAL_LIGHTS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #elif !defined(_ADDITIONAL_LIGHTS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #else
            #error Native_stage_keyword_combination_has_no_source_program
            #endif
            // Native strips additional-shadow-without-additional-light combinations.
            // Its shadow flag is inactive outside the additional-light branch.
            #if defined(_ADDITIONAL_LIGHT_SHADOWS) && defined(_ADDITIONAL_LIGHTS)
            #define LIVE_STAGE_ADDITIONAL_SHADOWS 1
            #endif
            #if defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #else
            #error Native_stage_keyword_combination_has_no_source_program
            #endif
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 82203.
        Pass
        {
            Name "TransparentToon"
            Tags { "LIGHTMODE"="AfterUniversalForward" "MyShadow"="Chara" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 136324.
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #pragma multi_compile_fragment _ USE_MASK_COLOR
            #define LIVE_STAGE_VERTEX_PROGRAM 4
            #if defined(USE_MASK_COLOR)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 6
            #elif !defined(USE_MASK_COLOR)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #else
            #error Native_stage_keyword_combination_has_no_source_program
            #endif
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 197554.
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 7
            #define LIVE_STAGE_FRAGMENT_PROGRAM 8
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }

        // Native pass 4, gpuProgramID 320019.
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
            #define LIVE_STAGE_VERTEX_PROGRAM 9
            #define LIVE_STAGE_FRAGMENT_PROGRAM 10
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }

        // Native pass 5, gpuProgramID 335742.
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 11
            #define LIVE_STAGE_FRAGMENT_PROGRAM 12
            #include "Hidden__Gallop__3D__Prop__Transparent__Toon__Outline.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
