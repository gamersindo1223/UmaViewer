// Native source: Gallop/3D/Chara/ToonMayu/ACf
// Asset path: assets/_gallop/resources/shader/3d/character/charactertoonmayuacf.shader
// Native pathID: 2289851531706030821
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/ToonMayu/ACf"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Diffuse Map", 2D) = "white" {}
        [NoScaleOffset] _TripleMaskMap ("_TripleMaskMap", 2D) = "white" {}
        [NoScaleOffset] _OptionMaskMap ("_OptionMaskMap", 2D) = "black" {}
        [PerRendererData] _UseOptionMaskMap ("_UseOptionMaskMap", Float) = 0.0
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
        _RimShadow ("_RimShadow", Range(0.0, 2.0)) = 0.0
        [Header(Outline)] _OutlineParam ("Outline Param : x=Width y=Brightness", Vector) = (1.0, 0.5, 0.0, 0.0)
        [Header(Other)] _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Silhouette ("_Silhouette", Range(0.0, 1.0)) = 0.0
        _Saturation ("_Saturation", Range(0.0, 1.0)) = 1.0
        _ToonBrightColor ("_ToonBrightColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _ToonDarkColor ("_ToonDarkColor", Color) = (1.0, 1.0, 1.0, 0.0)
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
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
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 0.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
        [HideInInspector] _NormalizeNormal ("_NormalizeNormal", Range(0.0, 1.0)) = 0.0
        [NoScaleOffset] [Header(MaskColor)] _MaskColorTex ("MaskColorTex", 2D) = "gray" {}
        [HideInInspector] _MaskColorR1 ("MaskColorR1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskColorR2 ("MaskColorR2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskColorG1 ("MaskColorG1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskColorG2 ("MaskColorG2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskColorB1 ("MaskColorB1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskColorB2 ("MaskColorB2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorR1 ("MaskToonColorR1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorR2 ("MaskToonColorR2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorG1 ("MaskToonColorG1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorG2 ("MaskToonColorG2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorB1 ("MaskToonColorB1", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _MaskToonColorB2 ("MaskToonColorB2", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _OutlineWidth ("_OutlineWidth", Range(0.00999999978, 5.0)) = 1.0
        [HideInInspector] _OutlineColor ("_OutlineColor", Color) = (0.125, 0.0469999984, 0.0, 0.0979999974)
        [HideInInspector] [Enum(Gallop.RenderPipeline.CutoffType)] _CutoffType ("_SupportCutoffType", Float) = 3.0
        _FadeColor ("_FadeColor", Vector) = (1.0, 1.0, 1.0, 1.0)
        _FadeRate ("_FadeRate", Float) = 1.0
    }
    SubShader
    {
        Tags { "QUEUE"="Geometry-1" "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 37332.
        Pass
        {
            Name "DepthWrite"
            Tags { "LIGHTMODE"="PreUniversalForward" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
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
            #include "Gallop__3D__Chara__ToonMayu__ACf.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 109556.
        Pass
        {
            Name "ToonMayu/R"
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry-1" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest Off
            ZWrite Off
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
            #include "Gallop__3D__Chara__ToonMayu__ACf.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 161042.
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
            #define LIVE_MODEL_VERTEX_PROGRAM 5
            #define LIVE_MODEL_FRAGMENT_PROGRAM 6
            #include "Gallop__3D__Chara__ToonMayu__ACf.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
