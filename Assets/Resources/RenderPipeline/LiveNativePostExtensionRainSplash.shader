// Native Gallop/ImageEffects/RainSplash; pathID -5109820451218345283
// October shader_dec.bundle SHA256 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3
// Source arithmetic/native pass states; compiled native shaders are reference-only.

Shader "Hidden/UmaViewer/NativePostExtension/RainSplash"
{
    Properties
    {
        N_MainTex ("_MainTex", 2D) = "" {}
        N_MistNoiseTex ("_MistNoiseTex", 2D) = "white" {}
        N_MistColor ("_MistColor", Vector) = (1.0, 1.0, 1.0, 1.0)
        N_MistBlurSize ("_MistBlurSize", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_MistIntensity ("_MistIntensity", Vector) = (1.0, 0.0, 3.0, 0.0)
        N_MistDensity ("_MistDensity", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_MistScrollSpeed ("_MistScrollSpeed", Vector) = (0.100000001, 0.100000001, 0.0, 0.0)
        N_MistPower ("_MistPower", Vector) = (1.0, 0.100000001, 5.0, 0.0)
        N_MinDepthValue ("_MinDepthValue", Vector) = (0.00100000005, 0.0, 1.0, 0.0)
        N_MaxDepthValue ("_MaxDepthValue", Vector) = (0.699999988, 0.0, 1.0, 0.0)
        N_OffsetDirectionBase ("_OffsetDirectionBase", Vector) = (0.0, 0.0199999996, 0.0, 1.0)
        N_OffsetScaleBase ("_OffsetScaleBase", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_OffsetDirectionExpand ("_OffsetDirectionExpand", Vector) = (0.0, 0.0199999996, 0.0, 1.0)
        N_OffsetScaleExpand ("_OffsetScaleExpand", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_SplashNoiseTex ("_SplashNoiseTex", 2D) = "white" {}
        N_SplashScrollSpeed ("_SplashScrollSpeed", Vector) = (0.100000001, 0.100000001, 0.0, 0.0)
        N_SplashColor ("_SplashColor", Vector) = (1.0, 1.0, 1.0, 1.0)
        N_SplashDensity ("_SplashDensity", Vector) = (300.0, 0.0, 0.0, 0.0)
        N_SplashIntensity ("_SplashIntensity", Vector) = (1.0, 0.100000001, 5.0, 0.0)
        N_SplashPower ("_SplashPower", Vector) = (1.0, 0.100000001, 5.0, 0.0)
        N_SplashThreshold ("_SplashThreshold", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_SplashBaseRatio ("_SplashBaseRatio", Vector) = (0.25, 0.0, 1.0, 0.0)
        N_IsSplashOuter ("_IsSplashOuter", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_IsSplashInner ("_IsSplashInner", Vector) = (1.0, 0.0, 0.0, 0.0)
        N_AppTime ("_AppTime", Vector) = (0.0, 0.0, 0.0, 0.0)
        N_AspectComp ("_AspectComp", Vector) = (1.0, 1.0, 0.0, 0.0)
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
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "NativePass1"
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
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 2
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "NativePass2"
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
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 3
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "NativePass3"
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
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 4
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "NativePass4"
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
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 5
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "NativePass5"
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
            #define LIVE_NATIVE_POST_EXTENSION_VERTEX_PROGRAM 6
            #define LIVE_NATIVE_POST_EXTENSION_FRAGMENT_PROGRAM 7
            #include "LiveNativePostExtensionRainSplash.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
