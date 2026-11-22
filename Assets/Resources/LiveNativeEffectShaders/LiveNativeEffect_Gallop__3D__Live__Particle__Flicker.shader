// Native EFFECT source: Gallop/3D/Live/Particle/Flicker
// Source bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact container assets/_gallop/resources/shader/3d/live/particle/particleflicker.shader
// Native shader pathID -5696071313614318610
// All native pass states/program variants; no compiled-native production fallback.

Shader "Hidden/UmaViewer/LiveNativeEffect/Gallop/3D/Live/Particle/Flicker"
{
    Properties
    {
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        _WaveRate ("WaveRate", Float) = 1.0
        _FlickerLightRate ("LightRate", Range(0.0, 1.0)) = 1.0
        _FlickerDarkRate ("DarkRate", Range(0.0, 1.0)) = 0.5
        [HideInInspector] _Timer ("_Timer", Float) = 0.0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Geometry" "RenderType"="Opaque" "WriteDepth"="False" }
        LOD 0
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Geometry" "RenderType"="Opaque" "WriteDepth"="False" }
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 1
            #include "LiveNativeEffect_Gallop__3D__Live__Particle__Flicker.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="SHADOWCASTER" "QUEUE"="Geometry" "RenderType"="Opaque" "WriteDepth"="False" }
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeEffectVertex
            #pragma fragment LiveNativeEffectFragment
            #define LIVE_NATIVE_EFFECT_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_EFFECT_FRAGMENT_PROGRAM 3
            #include "LiveNativeEffect_Gallop__3D__Live__Particle__Flicker.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
