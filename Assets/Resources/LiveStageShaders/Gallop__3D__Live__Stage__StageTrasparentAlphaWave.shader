// Native source: Gallop/3D/Live/Stage/StageTrasparentAlphaWave
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagetraceparentalphawave.shader
// Native pathID: -124422469234138984
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/StageTrasparentAlphaWave"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _MainTexAlpha ("Diffuse Alpha", 2D) = "white" {}
        _WaveDir ("Wave Dir", Vector) = (0.0, 1.0, 0.0, 0.0)
        _WaveFreq ("Wave Freq", Float) = 10.0
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveSize ("Wave Size", Float) = 0.100000001
        _IsWorldWave ("Is World Wave", Range(0.0, 1.0)) = 1.0
        _IsWaveVertexPower ("Is Wave Vertex Power", Range(0.0, 1.0)) = 0.0
        _IsResetWaveVertexAlpha ("Is Reset Wave Vertex Alpha", Range(0.0, 1.0)) = 0.0
        _IsWaveDirNormal ("Is Wave Dir Normal", Range(0.0, 1.0)) = 0.0
        _IsWaveHorizontal ("Is Wave Horizontal", Range(0.0, 1.0)) = 0.0
        _BlinkLightColor ("_BlinkLightColor", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _AppTime ("_AppTime", Float) = 0.0
        [HideInInspector] _AmbientColor ("_AmbientColor", Vector) = (0.0, 0.0, 0.0, 0.0)
        [HideInInspector] _ColorIndex ("ColorIndex", Float) = 0.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 64781.
        Pass
        {
            Tags { "LIGHTMODE"="UniversalForward" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset 0, 0
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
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
            #include "Gallop__3D__Live__Stage__StageTrasparentAlphaWave.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 128619.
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
            #include "Gallop__3D__Live__Stage__StageTrasparentAlphaWave.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
