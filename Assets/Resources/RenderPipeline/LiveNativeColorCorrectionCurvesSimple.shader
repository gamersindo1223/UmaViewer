// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.

Shader "Hidden/Gallop/NativePost/ColorCorrectionCurvesSimple"
{
    Properties {
        N_MainTex ("_MainTex", 2D) = "" {}
        N_RgbTex ("_RgbTex", 2D) = "" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Name "NativePass0"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local _ MASK_RECTANGLE
            #pragma multi_compile_local _ MASK_VIGNETTE
            #include "LiveNativeColorCorrectionCurvesSimple.hlsl"
            #if defined(MASK_RECTANGLE) && !defined(MASK_VIGNETTE)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS1
            #elif !defined(MASK_RECTANGLE) && defined(MASK_VIGNETTE)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS2
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS1
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
    }
    Fallback Off
}
