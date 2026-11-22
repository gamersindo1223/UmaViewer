// Native source: Gallop/3D/Live/Stage/UnlitVcolorNoFog
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stageunlitvcolornofog.shader
// Native pathID: 1300021337120610309
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/UnlitVcolorNoFog"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [KeywordEnum(None, Front, Back)] _Cull ("Culling", Float) = 0.0
    }
    SubShader
    {
        Tags { "FORCENOSHADOWCASTING"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry+445" "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 10595.
        Pass
        {
            Tags { "FORCENOSHADOWCASTING"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "QUEUE"="Geometry+445" "RenderType"="Opaque" }
            Cull [_Cull]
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
                Pass Replace
                Fail Keep
                ZFail Keep
            }
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Stage__UnlitVcolorNoFog.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
