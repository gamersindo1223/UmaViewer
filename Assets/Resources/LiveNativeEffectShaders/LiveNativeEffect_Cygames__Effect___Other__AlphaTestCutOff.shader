// Native EFFECT source: Cygames/Effect/_Other/AlphaTestCutOff
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/alphatestcutoff.shader
// Native shader pathID -6540269703278660842
// All native pass states/program variants; no compiled-native production fallback.

Shader "Hidden/UmaViewer/LiveNativeEffect/Cygames/Effect/_Other/AlphaTestCutOff"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
        _Color ("Main Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _CutOff ("CutOff", Range(0.0, 1.0)) = 0.5
    }
    SubShader
    {
        Tags { "QUEUE"="AlphaTest" "RenderType"="Opaque" }
        LOD 100
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest" "RenderType"="Opaque" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend Off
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
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 1
            #include "LiveNativeEffect_Cygames__Effect___Other__AlphaTestCutOff.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Caster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "QUEUE"="AlphaTest" "RenderType"="Opaque" "SHADOWSUPPORT"="true" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend Off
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
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #pragma multi_compile_instancing
            #pragma multi_compile SHADOWS_DEPTH SHADOWS_CUBE
            #if defined(INSTANCING_ON) && defined(SHADOWS_CUBE) && !defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 5
            #elif defined(INSTANCING_ON) && !defined(SHADOWS_CUBE) && defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 4
            #elif !defined(INSTANCING_ON) && defined(SHADOWS_CUBE) && !defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 3
            #elif !defined(INSTANCING_ON) && !defined(SHADOWS_CUBE) && defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 2
            #else
            #error Native_EFFECT_keyword_selection_has_no_matching_DXBC
            #endif
            #if defined(INSTANCING_ON) && defined(SHADOWS_CUBE) && !defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 6
            #elif defined(INSTANCING_ON) && !defined(SHADOWS_CUBE) && defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 6
            #elif !defined(INSTANCING_ON) && defined(SHADOWS_CUBE) && !defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 6
            #elif !defined(INSTANCING_ON) && !defined(SHADOWS_CUBE) && defined(SHADOWS_DEPTH)
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 6
            #else
            #error Native_EFFECT_keyword_selection_has_no_matching_DXBC
            #endif
            #include "LiveNativeEffect_Cygames__Effect___Other__AlphaTestCutOff.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="AlphaTest" "RenderType"="Opaque" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend Off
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
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 7
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 8
            #include "LiveNativeEffect_Cygames__Effect___Other__AlphaTestCutOff.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
