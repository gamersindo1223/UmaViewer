// Native EFFECT source: Cygames/Effect/TransparentCustom/TransparentDistortionPaletteCDDepth
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentdistortionpalettecddepth.shader
// Native shader pathID 1546678696731537783
// All native pass states/program variants; no compiled-native production fallback.

Shader "Hidden/UmaViewer/LiveNativeEffect/Cygames/Effect/TransparentCustom/TransparentDistortionPaletteCDDepth"
{
    Properties
    {
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        _MaskTex ("Mask (RGBA)", 2D) = "white" {}
        _DistortionTex ("Distortion (RGBA)", 2D) = "white" {}
        _DistortionScrollU ("DistortionScrollU", Range(-100.0, 100.0)) = 0.0
        _DistortionScrollV ("DistortionScrollV", Range(-100.0, 100.0)) = 0.0
        _ColorSelect ("ColorSelect", Range(0.0, 1.0)) = 0.0
        [HideInInspector] _FillColor ("Fill Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _StencilMask ("Stencil Mask", Float) = 0.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Culling", Float) = 0.0
        [Enum(Off,2,On,0)] _ZTestMode ("ZIgnore", Float) = 2.0
        _DepthCutOff ("Depth Cut Off", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _Timer ("_Timer", Float) = 0.0
        [HideInInspector] _WaveRate ("_WaveRate", Float) = 0.0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR"="true" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
        LOD 100
        Pass
        {
            Name "TransparentDistortionPaletteCD"
            Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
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
            #include "LiveNativeEffect_Cygames__Effect__TransparentCustom__TransparentDistortionPaletteCDDepth.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthCaster"
            Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="SHADOWCASTER" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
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
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 2
            #include "LiveNativeEffect_Cygames__Effect__TransparentCustom__TransparentDistortionPaletteCDDepth.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
