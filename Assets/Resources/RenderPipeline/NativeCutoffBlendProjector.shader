Shader "Gallop/3D/MirrorAndShadow/CutoffBlendProjector"
{
    Properties
    {
        _MainTex ("Projection", 2D) = "white" {}
        _Color ("_Color", Color) = (0,0,0,1)
        _OutlineLightModeTag ("_OutlineLightModeTag", Float) = 1
        _Cutoff ("Cutoff", Float) = 0
        _CutoffType ("CutoffType", Float) = 0
        _CutoffTex ("CutoffTex", 2D) = "white" {}
        _StencilMask ("Stencil Mask", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _StencilOp ("Stencil Operation", Float) = 0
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
            // Native shader pathID -1475059217626144365; every native pass is ported here.
            #include "NativeProjectedLighting.hlsl"
            ENDHLSL
        }
    }
}
