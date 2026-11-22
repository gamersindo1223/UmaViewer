Shader "Gallop/3D/MirrorAndShadow/AddProjector"
{
    Properties
    {
        _MainTex ("Projection", 2D) = "white" {}
        _Color ("_Color", Color) = (0,0,0,1)
        _SecondColor ("_SecondColor", Color) = (0,0,0,1)
        _OutlineLightModeTag ("_OutlineLightModeTag", Float) = 2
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
            Name "AddProjectorMainPass"
            Tags { "LightMode"="Projector" }
            Blend One One
            ZWrite Off ZTest LEqual Cull Back
            ColorMask RGB
            Offset 0.0, 0.0
            Stencil { Ref [_StencilMask] Comp [_StencilComp] Pass [_StencilOp] }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex ProjectedVert
            #pragma fragment ProjectedSimple
            // Native shader pathID -3674303536469821719; every native pass is ported here.
            #include "NativeProjectedLighting.hlsl"
            ENDHLSL
        }
    }
}
