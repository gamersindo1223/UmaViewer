// Native source: Gallop/3D/Live/Chara/ProjectorShadow
// Asset path: assets/_gallop/resources/shader/3d/live/chara/charaprojectorshadow.shader
// Native pathID: 4368721112458498548
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNative/Gallop/3D/Live/Chara/ProjectorShadow"
{
    Properties
    {
        _MainTex ("Projection", 2D) = "white" {}
        _ShadowColor ("ShadowColor", Color) = (0.0, 0.0, 0.0, 1.0)
        _ShadowIntensity ("Shadow Color Intensity", Float) = 1.0
    }
    SubShader
    {
        Tags {  }
        LOD 0

        // Native pass 0, gpuProgramID 18102.
        Pass
        {
            Tags {  }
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 0
            #define LIVE_MODEL_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Chara__ProjectorShadow.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 106171.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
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
            #pragma vertex LiveModelVertex
            #pragma fragment LiveModelFragment
            #define LIVE_MODEL_VERTEX_PROGRAM 2
            #define LIVE_MODEL_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Chara__ProjectorShadow.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
