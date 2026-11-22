// Native source: Cygames/Effect/ZIgnore/TransparentZIgnore
// Asset path: assets/_gallop/resources/shader/effect/transparentzignore.shader
// Native pathID: -6193480159568875928
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Cygames/Effect/ZIgnore/TransparentZIgnore"
{
    Properties
    {
        _Color ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _MainTex ("Base (RGBA)", 2D) = "white" {}
        [KeywordEnum(None, Front, Back)] _Cull ("Cull", Float) = 0.0
        _StencilMask ("Stencil Mask", Float) = 0.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Culling", Float) = 0.0
        [Enum(Off,2,On,0)] _ZTestMode ("ZIgnore", Float) = 2.0
        [HideInInspector] _Timer ("_Timer", Float) = 0.0
        [HideInInspector] _WaveRate ("_WaveRate", Float) = 0.0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent+1" "RenderType"="Transparent" }
        LOD 100

        // Native pass 0, gpuProgramID 4261.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent+1" "RenderType"="Transparent" }
            Cull [_Cull]
            ZClip On
            ZTest Off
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
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Cygames__Effect__ZIgnore__TransparentZIgnore.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
