// Native source: Gallop/3D/Chara/UnlitTear
// Asset path: assets/_gallop/resources/shader/3d/character/characterunlittear.shader
// Native pathID: -6469606926718768835
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/UnlitTear"
{
    Properties
    {
        _MainTex ("Particle Texture", 2D) = "white" {}
        _ShadowColor ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _LightProbeColor ("_LightProbeColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _TexScrollParam ("_TexScrollParam", Color) = (0.0, 0.0, 0.0, 1.0)
        _CharaColor ("_CharaColor", Color) = (1.0, 1.0, 1.0, 1.0)
        _OffsetFactor ("_OffsetFactor", Float) = -1.0
        _OffsetUnits ("_OffsetUnits", Float) = -1.0
        _StencilMask ("Stencil Mask", Float) = 100.0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8.0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0.0
    }
    SubShader
    {
        Tags { "FORCENOSHADOWCASTING"="true" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 58787.
        Pass
        {
            Name "UnlitCheek"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset [_OffsetFactor], [_OffsetUnits]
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Chara__UnlitTear.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 123537.
        Pass
        {
            Name "Projector"
            Tags { "FORCENOSHADOWCASTING"="true" "LIGHTMODE"="Projector" "QUEUE"="AlphaTest-150" "RenderType"="Transparent" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset [_OffsetFactor], [_OffsetUnits]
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Chara__UnlitTear.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
