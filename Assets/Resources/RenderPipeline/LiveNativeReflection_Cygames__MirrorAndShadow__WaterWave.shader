// Native source: Cygames/MirrorAndShadow/WaterWave
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/waterwave.shader
// Native pathID: 4485274506869871360
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Cygames/MirrorAndShadow/WaterWave"
{
    Properties
    {
        [HideInInspector] _InputTex ("Texture", 2D) = "black" {}
        [HideInInspector] _PrevTex ("Texture", 2D) = "black" {}
        [HideInInspector] _Prev2Tex ("Texture", 2D) = "black" {}
        [HideInInspector] _WaveDiffusion ("波の広がり方係数", Float) = 0.100000001
        [HideInInspector] _WaveDecline ("波の減退率", Float) = 0.959999979
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 5249.
        Pass
        {
            Tags { "RenderType"="Opaque" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 1
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__WaterWave.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 86269.
        Pass
        {
            Name "Projector"
            Tags { "LIGHTMODE"="Projector" "RenderType"="Opaque" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 3
            #include "LiveNativeReflection_Cygames__MirrorAndShadow__WaterWave.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
