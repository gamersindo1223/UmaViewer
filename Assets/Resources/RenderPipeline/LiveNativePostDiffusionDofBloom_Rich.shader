// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.

Shader "Hidden/Gallop/NativePost/PostDiffusionDofBloom_Rich"
{
    Properties {
        N_MainTex ("_MainTex", 2D) = "" {}
        N_DimmerColor ("_DimmerColor", Vector) = (1.0,1.0,1.0,1.0)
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
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS1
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
        Pass
        {
            Name "NativePass1"
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS2
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS2
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass2"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS3
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS3
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass3"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS4
            #define SELECTED_FRAGMENT NativePS5
            #else
            #define SELECTED_VERTEX NativeVS4
            #define SELECTED_FRAGMENT NativePS5
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass4"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS6
            #define SELECTED_FRAGMENT NativePS7
            #else
            #define SELECTED_VERTEX NativeVS6
            #define SELECTED_FRAGMENT NativePS7
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass5"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS8
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS8
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass6"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS9
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS9
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass7"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS10
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS10
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass8"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS11
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS11
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass9"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS12
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS12
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass10"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS13
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS13
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass11"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local MODE_ADD MODE_LERP MODE_MONOCHROME MODE_MUL MODE_SCREENBLEND MODE_VIGNETTE_ADD MODE_VIGNETTE_LERP MODE_VIGNETTE_MUL MODE_VIGNETT_SCREENBLEND
            #pragma multi_compile_local COLOR_ONLY BLEND_ADD BLEND_LERP BLEND_MUL BLEND_NONE
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS14
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS15
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS16
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS17
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS18
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS19
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS20
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS21
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS23
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS24
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS25
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS26
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS27
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS28
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS29
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS30
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS31
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS32
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS33
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS34
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS35
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS36
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS37
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS38
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS39
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS40
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS41
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS42
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS43
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS44
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS44
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS44
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS44
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS44
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS45
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS46
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS47
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS48
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS49
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS50
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS51
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS52
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS53
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS54
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS14
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass12"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local MODE_VIGNETTE_ADD MODE_VIGNETTE_LERP MODE_VIGNETTE_MUL MODE_VIGNETT_SCREENBLEND
            #pragma multi_compile_local COLOR_ONLY BLEND_ADD BLEND_LERP BLEND_MUL BLEND_NONE
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS29
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS30
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS31
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS32
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS33
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS34
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS35
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS36
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS37
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS38
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS39
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS40
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS41
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS42
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS43
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS50
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS51
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS52
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS53
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS54
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS29
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass13"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local MODE_ADD MODE_LERP MODE_MONOCHROME MODE_MUL MODE_SCREENBLEND MODE_VIGNETTE_ADD MODE_VIGNETTE_LERP MODE_VIGNETTE_MUL MODE_VIGNETT_SCREENBLEND
            #pragma multi_compile_local COLOR_ONLY BLEND_ADD BLEND_LERP BLEND_MUL BLEND_NONE
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS55
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS56
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS57
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS58
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS59
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS60
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS61
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS62
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS63
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS64
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS65
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS66
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS67
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS68
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS69
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS70
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS71
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS72
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS73
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS74
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS75
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS76
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS77
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS78
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS79
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS80
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS81
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS82
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS83
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS84
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS85
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS85
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS85
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS85
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS85
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS86
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS87
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS88
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS89
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS90
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS91
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS92
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS93
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS94
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_ADD) && !defined(MODE_LERP) && !defined(MODE_MONOCHROME) && !defined(MODE_MUL) && !defined(MODE_SCREENBLEND) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS95
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS55
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass14"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local MODE_VIGNETTE_ADD MODE_VIGNETTE_LERP MODE_VIGNETTE_MUL MODE_VIGNETT_SCREENBLEND
            #pragma multi_compile_local COLOR_ONLY BLEND_ADD BLEND_LERP BLEND_MUL BLEND_NONE
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS70
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS71
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS72
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS73
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS74
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS75
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS76
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS77
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS78
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS79
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS80
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS81
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS82
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS83
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && defined(MODE_VIGNETTE_MUL) && !defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS84
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS91
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS92
            #elif !defined(BLEND_ADD) && defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS93
            #elif defined(BLEND_ADD) && !defined(BLEND_LERP) && !defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS94
            #elif !defined(BLEND_ADD) && !defined(BLEND_LERP) && defined(BLEND_MUL) && !defined(BLEND_NONE) && !defined(COLOR_ONLY) && !defined(MODE_VIGNETTE_ADD) && !defined(MODE_VIGNETTE_LERP) && !defined(MODE_VIGNETTE_MUL) && defined(MODE_VIGNETT_SCREENBLEND)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS95
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS70
            #endif
            #pragma vertex NativeVertex
            #pragma fragment NativeFragment
            NativeVaryings NativeVertex(uint id : SV_VertexID) { return SELECTED_VERTEX(id); }
            float4 NativeFragment(NativeVaryings input) : SV_Target { return SELECTED_FRAGMENT(input); }
            ENDHLSL
        }
        Pass
        {
            Name "NativePass15"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativePostDiffusionDofBloom_Rich.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS96
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS96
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
