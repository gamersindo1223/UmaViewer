// Native source: Cygames/MirrorAndShadow/ReceiveDistortionMirror
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/receivedistortionmirror.shader
// Native pathID: 8225955281679274070
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Cygames/MirrorAndShadow/ReceiveDistortionMirror"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        [HideInInspector] _ReflectionTex ("", 2D) = "white" {}
        _Color ("_Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _ReflectionRate ("_ReflectionRate", Float) = 1.0
        _MaskTex ("_MaskTex", 2D) = "white" {}
        _DistMap ("_DistMap", 2D) = "black" {}
        [MaterialToggle] _IsDistPowerXYOrigin ("_IsDistPowerXYOrigin", Float) = 0.0
        _DistPower ("_DistPower", Vector) = (1.0, 1.0, 0.0, 0.0)
        _DistSpeedX ("_DistScrollSpeedX", Float) = 0.0
        _DistSpeedY ("_DistScrollSpeedY", Float) = 0.0
        [HideInInspector] _AppTime ("AppTime", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 100

        // Native pass 0, gpuProgramID 13627.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 1
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__ReceiveDistortionMirror.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 91467.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 3
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__ReceiveDistortionMirror.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
