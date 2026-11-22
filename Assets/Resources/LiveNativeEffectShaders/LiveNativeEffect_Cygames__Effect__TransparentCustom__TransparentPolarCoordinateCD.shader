// Native EFFECT source: Cygames/Effect/TransparentCustom/TransparentPolarCoordinateCD
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/effect/transparentpolarcoordinatecd.shader
// Native shader pathID 8365319059666053051
// All native pass states/program variants; no compiled-native production fallback.

Shader "Hidden/UmaViewer/LiveNativeEffect/Cygames/Effect/TransparentCustom/TransparentPolarCoordinateCD"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MaskTex ("Mask Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _SclSpd ("スクロール速度", Float) = 0.0
        _RotSpd ("回転速度", Float) = 0.0
        _SclMsk ("マスクスクロール速度", Float) = 0.0
        _RotMsk ("マスク回転速度", Float) = 0.0
        _XOffs ("X中心オフセット", Float) = 0.0
        _YOffs ("Y中心オフセット", Float) = 0.0
        _MainTileX ("Main Tile X", Float) = 1.0
        _MainTileY ("Main Tile Y", Float) = 1.0
        _MainOffsX ("Main Offset X", Float) = 0.0
        _MainOffsY ("Main Offset Y", Float) = 0.0
        _MaskTileX ("Mask Tile X", Float) = 1.0
        _MaskTileY ("Mask Tile Y", Float) = 1.0
        _MaskOffsX ("Mask Offset X", Float) = 0.0
        _MaskOffsY ("Mask Offset Y", Float) = 0.0
        [KeywordEnum(None, Front, Back)] _Cull ("Culling", Float) = 2.0
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendSrc ("Blend Src", Float) = 5.0
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendDst ("Blend Dst", Float) = 10.0
        _StencilMask ("Stencil Mask", Float) = 0.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Culling", Float) = 0.0
        [Enum(Off,2,On,0)] _ZTestMode ("ZIgnore", Float) = 2.0
        [HideInInspector] _Timer ("_Timer", Float) = 0.0
        [HideInInspector] _WaveRate ("_WaveRate", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull [_Cull]
            ZClip On
            ZTest [_ZTestMode]
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend [_BlendSrc] [_BlendDst], [_BlendSrc] [_BlendDst]
            BlendOp Add, Add
            ColorMask RGBA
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
            #include "LiveNativeEffect_Cygames__Effect__TransparentCustom__TransparentPolarCoordinateCD.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull [_Cull]
            ZClip On
            ZTest [_ZTestMode]
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend [_BlendSrc] [_BlendDst], [_BlendSrc] [_BlendDst]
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
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 3
            #include "LiveNativeEffect_Cygames__Effect__TransparentCustom__TransparentPolarCoordinateCD.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
