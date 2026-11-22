// Native source: Hidden/FastBlurCustom
// Asset path: assets/_gallop/resources/shader/2d/mobileblurcustom.shader
// Native pathID: -8485953749844585191
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Hidden/FastBlurCustom"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Bloom ("Bloom (RGB)", 2D) = "black" {}
        [HideInInspector] _Parameter ("_Parameter", Vector) = (0.0, 0.0, 0.0, 0.0)
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR"="true" }
        LOD 0

        // Native pass 0, gpuProgramID 40228.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" }
            Cull Off
            ZClip On
            ZTest Off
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 1
            #include "LiveNativeReflection_Hidden__FastBlurCustom.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 70866.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 3
            #include "LiveNativeReflection_Hidden__FastBlurCustom.hlsl"
            ENDHLSL
        }

        // Native pass 2, gpuProgramID 184935.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 4
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 3
            #include "LiveNativeReflection_Hidden__FastBlurCustom.hlsl"
            ENDHLSL
        }

        // Native pass 3, gpuProgramID 247090.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 5
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 6
            #include "LiveNativeReflection_Hidden__FastBlurCustom.hlsl"
            ENDHLSL
        }

        // Native pass 4, gpuProgramID 286673.
        Pass
        {
            Tags { "IGNOREPROJECTOR"="true" }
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 7
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 6
            #include "LiveNativeReflection_Hidden__FastBlurCustom.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
