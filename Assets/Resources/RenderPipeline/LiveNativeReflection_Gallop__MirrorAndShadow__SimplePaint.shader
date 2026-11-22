// Native source: Gallop/MirrorAndShadow/SimplePaint
// Asset path: assets/_gallop/resources/shader/3d/mirrorandshadow/simplepaint.shader
// Native pathID: -7140594502145170266
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Gallop/MirrorAndShadow/SimplePaint"
{
    Properties
    {
        _MainTex ("MainTex", 2D) = "white" {}
        _Brush ("Brush", 2D) = "white" {}
        _BrushScale ("BrushScale", Float) = 0.100000001
        _ControlColor ("ControlColor", Vector) = (0.0, 0.0, 0.0, 0.0)
        _PaintUV ("Hit UV Position", Vector) = (0.0, 0.0, 0.0, 0.0)
    }
    SubShader
    {
        Tags {  }
        LOD 0

        // Native pass 0, gpuProgramID 35921.
        Pass
        {
            Tags {  }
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
            #include "LiveNativeReflection_Gallop__MirrorAndShadow__SimplePaint.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 120318.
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
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 3
            #include "LiveNativeReflection_Gallop__MirrorAndShadow__SimplePaint.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
