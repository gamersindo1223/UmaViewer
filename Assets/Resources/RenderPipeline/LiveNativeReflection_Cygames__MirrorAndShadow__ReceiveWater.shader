// Native source: Cygames/MirrorAndShadow/ReceiveWater
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/receivewater.shader
// Native pathID: -7952092574202975727
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Cygames/MirrorAndShadow/ReceiveWater"
{
    Properties
    {
        _NormalTex ("ノーマルテクスチャ", 2D) = "white" {}
        [HideInInspector] _UCross ("U枚数", Float) = 4.0
        [HideInInspector] _VCross ("V枚数", Float) = 4.0
        [HideInInspector] _U ("Uスクロールスピード", Float) = 0.0
        [HideInInspector] _V ("Vスクロールスピード", Float) = 0.0
        [HideInInspector] _NormalPower ("ノーマルマップの合成率", Float) = 0.0
        [HideInInspector] _Distortion ("ノーマルマップのゆがみのつよさ", Float) = 0.00999999978
        [HideInInspector] _Speed ("Speed", Float) = 1.0
        [HideInInspector] _VOffset ("VOffset", Float) = 0.00499999989
        [HideInInspector] _ReflectionTex ("反射テクスチャ", 2D) = "white" {}
        [HideInInspector] _Color ("乗算色", Color) = (1.0, 1.0, 1.0, 1.0)
        [HideInInspector] _ReflectionRate ("ミラー反射率", Float) = 1.0
        [HideInInspector] _FootTex ("波紋テクスチャ", 2D) = "white" {}
        [HideInInspector] _WaveDistortionPower ("波紋内のゆがみの強さ", Float) = 0.200000003
        [HideInInspector] _WaveClearly ("波紋のはっきり感", Float) = 10.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 100

        // Native pass 0, gpuProgramID 49870.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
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
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__ReceiveWater.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 114043.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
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
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__ReceiveWater.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
