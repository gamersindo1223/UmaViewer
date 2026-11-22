// October shader bundle 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Mechanical port: native pass states, exact IEEE operands and all authored keyword combinations.

Shader "Hidden/Gallop/NativePost/DepthOfField34"
{
    Properties {
        N_MainTex ("_MainTex", 2D) = "" {}
        N_TapLowBackground ("_TapLowBackground", 2D) = "" {}
        N_TapLowForeground ("_TapLowForeground", 2D) = "" {}
        N_TapMedium ("_TapMedium", 2D) = "" {}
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
            #include "LiveNativeDepthOfField34.hlsl"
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
            #include "LiveNativeDepthOfField34.hlsl"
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
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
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
            ColorMask A
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS4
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
            Name "NativePass4"
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS5
            #else
            #define SELECTED_VERTEX NativeVS0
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
            Name "NativePass5"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS6
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS6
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
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS7
            #define SELECTED_FRAGMENT NativePS8
            #else
            #define SELECTED_VERTEX NativeVS7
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
            Name "NativePass7"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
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
            Name "NativePass8"
            ColorMask RGB
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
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
            Name "NativePass9"
            ColorMask RGB
            Blend One One, One One
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS11
            #define SELECTED_FRAGMENT NativePS12
            #else
            #define SELECTED_VERTEX NativeVS11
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
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS11
            #define SELECTED_FRAGMENT NativePS13
            #else
            #define SELECTED_VERTEX NativeVS11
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
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS11
            #define SELECTED_FRAGMENT NativePS12
            #else
            #define SELECTED_VERTEX NativeVS11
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
            Name "NativePass12"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS14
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
            Name "NativePass13"
            ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #include "LiveNativeDepthOfField34.hlsl"
            #if 1
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS15
            #else
            #define SELECTED_VERTEX NativeVS0
            #define SELECTED_FRAGMENT NativePS15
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
