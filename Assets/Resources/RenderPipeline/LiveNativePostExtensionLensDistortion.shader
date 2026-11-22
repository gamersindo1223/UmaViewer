// Native Gallop/ImageEffects/LensDistortion; pathID -571071891339494820
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

Shader "Hidden/UmaViewer/NativePostExtension/LensDistortion"
{
    Properties
    {
        N_MainTex ("_MainTex", 2D) = "" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "NativePass0"
            Tags {  }
            Cull Off
            ZClip On
            ZTest Always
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
            #pragma vertex LiveNativePostExtensionVertex
            #pragma fragment LiveNativePostExtensionFragment
            #define LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 1
            #include "LiveNativePostExtensionLensDistortion.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
