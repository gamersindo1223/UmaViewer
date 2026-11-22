// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.

Shader "Hidden/Gallop/NativePost/RadialBlur"
{
    Properties {
        N_MainTex ("_MainTex", 2D) = "" {}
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS1
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS1
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS2
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS3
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
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS4
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS4
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS5
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS6
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS4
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS7
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS7
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS8
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS9
            #else
            #define SELECTED_VERTEX NativeVS0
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
            Name "NativePass3"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS10
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS10
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS11
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS12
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
            Name "NativePass4"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS13
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS13
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS14
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS15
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
            Name "NativePass5"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS16
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS16
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS17
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS18
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS16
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS19
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS19
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS20
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS21
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS19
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS23
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS24
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS25
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS25
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS26
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS27
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS25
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
            #pragma multi_compile_local _ ENABLE_DEPTH
            #pragma multi_compile_local _ ENABLE_DEPTH_CANCEL_RECT
            #include "LiveNativeRadialBlur.hlsl"
            #if !defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
            #elif !defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
            #elif defined(ENABLE_DEPTH) && !defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS23
            #elif defined(ENABLE_DEPTH) && defined(ENABLE_DEPTH_CANCEL_RECT)
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS24
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS22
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
