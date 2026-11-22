// Native source: Gallop/3D/Live/Stage/StageTransmittedLightMask
// Asset path: assets/_gallop/resources/shader/3d/live/stage/stagetransmittedlightmask.shader
// Native pathID: -7081780461570705019
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeStage/Gallop/3D/Live/Stage/StageTransmittedLightMask"
{
    Properties
    {
        _MainTex ("Diffuse Texture", 2D) = "white" {}
        _TransmittedLightMaskScale ("TransmittedLightMaskScale", Float) = 1.0
    }
    SubShader
    {
        Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
        LOD 0

        // Native pass 0, gpuProgramID 19156.
        Pass
        {
            Name "TransmittedLightMask"
            Tags { "LIGHTMODE"="TransmittedLightMask" "QUEUE"="Transparent" "RenderType"="Transparent" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite Off
            Offset -1, -1
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
            #include "Gallop__3D__Live__Stage__StageTransmittedLightMask.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
