Shader "Gallop/3D/MirrorAndShadow/BlendProjector"
{
    Properties
    {
        _MainTex ("Projection", 2D) = "white" {}
        _Color ("_Color", Color) = (0,0,0,1)
        _OutlineLightModeTag ("_OutlineLightModeTag", Float) = 1
        _StencilMask ("Stencil Mask", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _Cutoff ("Receiver cutoff", Float) = 0
        [HideInInspector] _CutoffType ("Receiver cutoff type", Int) = 0
        [HideInInspector] _CutoffTex ("Receiver texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Name "BlendProjectorMainPass"
            Tags { "LightMode"="Projector" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest LEqual Cull Back
            ColorMask RGB
            Offset 0.0, 0.0
            Stencil { Ref [_StencilMask] Comp [_StencilComp] Pass [_StencilOp] }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex ProjectedVert
            #pragma fragment ProjectedSimple
            #define PROJECTED_BLEND 1
            // Native shader pathID 6968152581485903649; every native pass is ported here.
            #include "NativeProjectedLighting.hlsl"
            ENDHLSL
        }
    }
}
