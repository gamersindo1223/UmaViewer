// Native source: Gallop/3D/Live/Stage/LightAdd1_UV
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagelightadd1_uv.shader
// Native pathID: -8433072356009181369
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/LightAdd1_UV"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _MulColor0 ("Mul Color 0", Color) = (1.0, 1.0, 1.0, 1.0)
        _MulColor1 ("Mul Color 1", Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorPower ("Color Power", Float) = 1.0
        [HideInInspector] _ColorPowerMultiply ("Color Power Multiply", Float) = 1.0
        [HideInInspector] _AppTime ("_AppTime", Float) = 0.0
        [HideInInspector] _UVScrollX ("_UVScrollX", Float) = 0.0
        [HideInInspector] _UVScrollY ("_UVScrollY", Float) = 0.0
        [HideInInspector] _UVScrollOffsetX ("_UVScrollOffsetX", Float) = 0.0
        [HideInInspector] _UVScrollOffsetY ("_UVScrollOffsetY", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 18672.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend One One, Zero One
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Stage__LightAdd1_UV.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 86774.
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
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Stage__LightAdd1_UV.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
