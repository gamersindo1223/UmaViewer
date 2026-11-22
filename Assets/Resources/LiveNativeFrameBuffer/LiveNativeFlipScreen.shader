// Exact native pass order/states, Gallop/ImageEffects/FlipScreen, October pathID4122602705241682260.
// Bundle SHA2567decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
Shader "Hidden/UmaViewer/LiveNative/Gallop/ImageEffects/FlipScreen"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZClip On ZTest Off ZWrite Off Offset 0, 0 AlphaToMask Off
        Blend Off BlendOp Add, Add ColorMask RGBA
        Stencil { Ref 0 ReadMask 255 WriteMask 255 Comp Always Pass Keep Fail Keep ZFail Keep }
        //0 Vertical: native gpuProgram40215, VS1/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 0
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //1 VerticalInverse: gpuProgram95773, VS4/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 1
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //2 Horizontal: gpuProgram147317, VS5/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 2
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //3 HorizontalInverse: gpuProgram257290, VS6/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 3
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //4 VerticalFixWidth: gpuProgram316769, VS8/PS9.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 4
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //5 VerticalWithBackGround: gpuProgram387000, VS10/PS3. Native separate alpha is identical.
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 5
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //6 Landscape: gpuProgram437398, VS1/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 6
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //7 Portrait: gpuProgram518230, VS11/PS9.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 7
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //8 PortraitWithBack: gpuProgram542259, VS13/PS14 (black background).
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 8
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
        //9 PortraitWithBack_2nd: gpuProgram624460, VS15/PS3.
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex LiveNativeFlipVertex
            #pragma fragment LiveNativeFlipFragment
            #pragma multi_compile_local _ LIVE_FRAMEBUFFER_PROCEDURAL
            #define LIVE_NATIVE_FLIP_PASS 9
            #include "LiveNativeFlipScreen.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
