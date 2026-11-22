// Native EFFECT source: Cygames/Effect/Transparent/TransparentGroundGallopFade
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentgroundfadegallopfog.shader
// Native shader pathID 2721211053134729446
// All native pass states/program variants; no compiled-native production fallback.

Shader "Hidden/UmaViewer/LiveNativeEffect/Cygames/Effect/Transparent/TransparentGroundGallopFade"
{
    Properties
    {
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        _GroundFade ("Ground Fade", Range(0.00999999978, 3.0)) = 1.0
        [HideInInspector] _FillColor ("Fill Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _Height ("Height", Float) = 0.0
        _StencilMask ("Stencil Mask", Float) = 0.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Culling", Float) = 0.0
        [Enum(Off,2,On,0)] _ZTestMode ("ZIgnore", Float) = 2.0
        [HideInInspector] _Timer ("_Timer", Float) = 0.0
        [HideInInspector] _WaveRate ("_WaveRate", Float) = 0.0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull [_CullMode]
            ZClip On
            ZTest [_ZTestMode]
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            BlendOp Add, Add
            ColorMask RGB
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
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #pragma multi_compile_instancing
            #pragma target 4.5 PROCEDURAL_INSTANCING_ON
            #pragma instancing_options procedural:LiveNativeEffectParticleSetup
            #if defined(INSTANCING_ON) && !defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 1
            #elif !defined(INSTANCING_ON) && defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 2
            #elif !defined(INSTANCING_ON) && !defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 0
            #else
            #error Native_EFFECT_keyword_selection_has_no_matching_DXBC
            #endif
            #if defined(INSTANCING_ON) && !defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 4
            #elif !defined(INSTANCING_ON) && defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 5
            #elif !defined(INSTANCING_ON) && !defined(PROCEDURAL_INSTANCING_ON)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 3
            #else
            #error Native_EFFECT_keyword_selection_has_no_matching_DXBC
            #endif
            #include "LiveNativeEffect_Cygames__Effect__Transparent__TransparentGroundGallopFade.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
