// Native source: Gallop/3D/Live/Stage/DefaultShadowNoAmbient
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultshadownoambient.shader
// Native pathID: 6508249305484500585
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/DefaultShadowNoAmbient"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _MulColor0 ("Mul Color 0", Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorPower ("Color Power", Float) = 1.0
        _ShadowFadeCenter ("_ShadowFadeCenter", Vector) = (0.0, 0.0, 0.0, 1.0)
        _ShadowFadeFront ("_ShadowFadeFront", Vector) = (0.0, 0.0, 1.0, 1.0)
        _ShadowFadeParam ("_ShadowFadeParam", Vector) = (100.0, 100.0, 0.0, 1.0)
        _ShadowStartColor ("_ShadowStartColor", Color) = (0.0, 0.0, 0.0, 1.0)
        _ShadowEndColor ("_ShadowEndColor", Color) = (0.0, 0.0, 0.0, 1.0)
        _AdditionalLightShadowRenderType ("_AdditionalLightShadowRenderType", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Geometry" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 5042.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #pragma multi_compile_fragment _ USE_SHADOW_PARAM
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
            #if defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 4
            #elif defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 6
            #elif defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #elif !defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 7
            #elif defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif defined(USE_SHADOW_PARAM) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #elif !defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #elif !defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 2
            #elif defined(USE_SHADOW_PARAM) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif !defined(USE_SHADOW_PARAM) && defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #elif !defined(USE_SHADOW_PARAM) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 2
            #elif !defined(USE_SHADOW_PARAM) && !defined(_ADDITIONAL_LIGHTS) && !defined(LIVE_STAGE_ADDITIONAL_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS)
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #else
            #error Native_stage_keyword_combination_has_no_source_program
            #endif
            #include "Gallop__3D__Live__Stage__DefaultShadowNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 114387.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "QUEUE"="Geometry" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, 1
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 8
            #define LIVE_STAGE_FRAGMENT_PROGRAM 9
            #include "Gallop__3D__Live__Stage__DefaultShadowNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 141164.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 10
            #define LIVE_STAGE_FRAGMENT_PROGRAM 11
            #include "Gallop__3D__Live__Stage__DefaultShadowNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 226822.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Geometry" "RenderType"="Opaque" }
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
            #define LIVE_STAGE_VERTEX_PROGRAM 12
            #define LIVE_STAGE_FRAGMENT_PROGRAM 13
            #include "Gallop__3D__Live__Stage__DefaultShadowNoAmbient.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
