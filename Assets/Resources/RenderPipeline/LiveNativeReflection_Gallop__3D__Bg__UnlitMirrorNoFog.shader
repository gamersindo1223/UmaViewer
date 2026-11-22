// Native source: Gallop/3D/Bg/UnlitMirrorNoFog
// Asset path: assets/_gallop/resources/shader/3d/bg/bgunlitmirrornofog.shader
// Native pathID: -6786875260299126344
// October shader_dec.bundle SHA256: 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.
// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.

Shader "Hidden/UmaViewer/LiveNativeReflection/Gallop/3D/Bg/UnlitMirrorNoFog"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [KeywordEnum(None, Front, Back)] _Cull ("Culling", Float) = 0.0
    }
    SubShader
    {
        Tags { "FORCENOSHADOWCASTING"="true" "IGNOREPROJECTOR"="true" "QUEUE"="Geometry+445" "RenderType"="Opaque" }
        LOD 100

        // Native pass 0, gpuProgramID 20393.
        Pass
        {
            Tags { "FORCENOSHADOWCASTING"="true" "IGNOREPROJECTOR"="true" "QUEUE"="Geometry+445" "RenderType"="Opaque" }
            Cull [_Cull]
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
                Pass Replace
                Fail Keep
                ZFail Keep
            }
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 0
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 1
            #include "LiveNativeReflection_Gallop__3D__Bg__UnlitMirrorNoFog.hlsl"
            ENDHLSL
        }

        // Native pass 1, gpuProgramID 95102.
        Pass
        {
            Name "SimpleMirrorCaster"
            Tags { "FORCENOSHADOWCASTING"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="SimpleMirrorCaster" "QUEUE"="Geometry+445" "RenderType"="Opaque" }
            Cull Back
            ZClip On
            ZTest LEqual
            ZWrite On
            Offset 0, 0
            AlphaToMask Off
            Blend One Zero, Zero One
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
            Fog { Mode Off }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma editor_sync_compilation
            #pragma vertex LiveNativeReflectionVertex
            #pragma fragment LiveNativeReflectionFragment
            #define LIVE_NATIVE_REFLECTION_VERTEX_PROGRAM 2
            #define LIVE_NATIVE_REFLECTION_FRAGMENT_PROGRAM 1
            #include "LiveNativeReflection_Gallop__3D__Bg__UnlitMirrorNoFog.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
