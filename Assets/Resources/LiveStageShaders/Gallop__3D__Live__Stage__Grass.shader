// Native source: Gallop/3D/Live/Stage/Grass
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagegrass.shader
// Native pathID: -258812732506191441
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/Grass"
{
    Properties
    {
        _MainTex ("Main", 2D) = "white" {}
        _WindTex ("Wind Texture", 2D) = "white" {}
        _WindTex2 ("Wind Texture2", 2D) = "white" {}
        _WaveSpeed ("Wave Speed", Float) = 1.0
        [HideInInspector] _WaveAmp ("Wave Amp", Float) = 0.150000006
        _HeightFactor ("Height Factor", Float) = 2.0
        _HeightCutoff ("Height Cutoff", Float) = 0.0500000007
        _WindPowerSub ("Wind Power Sub", Float) = 0.100000001
        _USpeed ("U Speed", Float) = 5.0
        _VSpeed ("V Speed", Float) = 5.0
        _XPower ("X Power", Float) = 1.0
        _ZPower ("Z Power", Float) = 1.0
        [HideInInspector] _WorldSize ("World Size", Vector) = (1.0, 1.0, 1.0, 1.0)
    }
    SubShader
    {
        Tags {  }
        LOD 0

        // Native pass 0, gpuProgramID 975.
        Pass
        {
            Tags { "DisableBatching"="true" "QUEUE"="AlphaTest" "RenderType"="TransparentCutout" }
            Cull Off
            ZClip On
            ZTest LEqual
            ZWrite On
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
            #define LIVE_STAGE_VERTEX_PROGRAM 0
            #define LIVE_STAGE_FRAGMENT_PROGRAM 1
            #include "Gallop__3D__Live__Stage__Grass.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 99887.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" }
            Cull Back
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
            #include "Gallop__3D__Live__Stage__Grass.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
