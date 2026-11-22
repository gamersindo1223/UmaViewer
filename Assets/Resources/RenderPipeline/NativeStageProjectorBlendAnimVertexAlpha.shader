Shader "Gallop/3D/Live/Stage/StageProjectorBlendAnimVertexAlpha"
{
    Properties
    {
        _LightTex ("Projection", 2D) = "white" {}
        _AnimationTex ("Animation", 2D) = "white" {}
        _ProjectorMulColor0 ("Mul Color 0", Color) = (1,1,1,1)
        _ProjectorColorPower ("Color Power", Float) = 1
        _UVAdjust ("UV Adjust", Vector) = (1,1,0,0)
        _SrcBlend ("Src Blend", Float) = 1
        _DstBlend ("Dst Blend", Float) = 1
        [HideInInspector] _Cutoff ("Receiver cutoff", Float) = 0
        [HideInInspector] _CutoffType ("Receiver cutoff type", Int) = 0
        [HideInInspector] _CutoffTex ("Receiver texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Name "NativeProjector"
            Tags { "LightMode"="Projector" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off ZTest LEqual Cull Back
            ColorMask RGBA
            Offset -1.0, -1.0
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex ProjectedVert
            #pragma fragment ProjectedStage
            #define PROJECTED_VERTEX_ALPHA 1
            #define PROJECTED_ANIMATION 1
            // Native shader pathID 4377619619665287485; every native pass is ported here.
            #include "NativeProjectedLighting.hlsl"
            ENDHLSL
        }
    }
}
