// Native source: Gallop/3D/Live/Stage/DefaultWaveNoAmbient
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagedefaultwavenoambient.shader
// Native pathID: 4532717168159518579
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/DefaultWaveNoAmbient"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _MulColor0 ("Mul Color 0", Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorPower ("Color Power", Float) = 1.0
        _WaveDir ("Wave Dir", Vector) = (1.0, 0.0, 0.0, 0.0)
        _WaveFreq ("Wave Freq", Range(0.0, 30.0)) = 0.0
        _WaveSpeed ("Wave Speed", Range(0.0, 30.0)) = 0.0
        _WaveSize ("Wave Size", Range(0.0, 30.0)) = 0.0
        _IsWorldWave ("Is World Wave", Range(0.0, 1.0)) = 0.0
        _IsWaveVertexPower ("Is Wave Vertex Power", Range(0.0, 1.0)) = 1.0
        _IsResetWaveVertexAlpha ("Is Reset Wave Vertex Alpha", Range(0.0, 1.0)) = 0.0
        _IsWaveDirNormal ("Is Wave Dir Normal", Range(0.0, 1.0)) = 0.0
        _IsWaveHorizontal ("Is Wave Horizontal", Range(0.0, 1.0)) = 0.0
        [Header(Culling)] [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull Mode", Float) = 2.0
        [HideInInspector] _AppTime ("AppTime", Float) = 0.0
    }
    SubShader
    {
        Tags { "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
        LOD 0

        // Native pass 0, gpuProgramID 5020.
        Pass
        {
            Tags { "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
            Cull [_CullMode]
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend One Zero, Zero One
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
            #include "Gallop__3D__Live__Stage__DefaultWaveNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 123889.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LIGHTMODE"="SHADOWCASTER" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 1, 1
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveStageVertex
            #pragma fragment LiveStageFragment
            #define LIVE_STAGE_VERTEX_PROGRAM 2
            #define LIVE_STAGE_FRAGMENT_PROGRAM 3
            #include "Gallop__3D__Live__Stage__DefaultWaveNoAmbient.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 151676.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "LIGHTMODE"="SimpleMirrorCaster" "Mirror"="Stage" "QUEUE"="Geometry" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend One Zero, Zero One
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
            #define LIVE_STAGE_VERTEX_PROGRAM 4
            #define LIVE_STAGE_FRAGMENT_PROGRAM 5
            #include "Gallop__3D__Live__Stage__DefaultWaveNoAmbient.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
