// Native source: Gallop/3D/Live/Stage/VertexAlphaAdditiveUVNoAmbient
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagevertexalphaadditiveuvnoambient.shader
// Native pathID: -6527803439140599202
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/VertexAlphaAdditiveUVNoAmbient"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _VertexAlphaFactor ("Vertex alpha factor", Float) = 1.0
        _ColorFade ("Color Fade", Color) = (1.0, 1.0, 1.0, 1.0)
        [Space(45)] _MonitorWidth ("Monitor width", Float) = 0.0
        _MonitorHeight ("Monitor height", Float) = 0.0
        [HideInInspector] _UVAdjust ("UVAdjust (scale, offset)", Vector) = (1.0, 1.0, 0.0, 0.0)
        [HideInInspector] _BlendFactor ("_BlendFactor", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 1117.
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
            #include "Gallop__3D__Live__Stage__VertexAlphaAdditiveUVNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 76857.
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
            #include "Gallop__3D__Live__Stage__VertexAlphaAdditiveUVNoAmbient.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
