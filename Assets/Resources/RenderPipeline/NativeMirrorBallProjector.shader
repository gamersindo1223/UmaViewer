Shader "Gallop/3D/MirrorAndShadow/MirrorBallProjector"
{
    Properties
    {
        _LightTex ("Projection", 2D) = "white" {}
        _ProjectorMulColor0 ("_Color", Color) = (0,0,0,1)
        _ProjectorColorPower ("Color Power", Float) = 1
        _MirrorBallPosWS ("Mirror Ball World Position", Vector) = (0,0,0,1)
        _MirrorBallRotateAxis ("Rotate Axis", Vector) = (0,1,0,0)
        _MirrorBallRotateValue ("Mirror Ball World Rotate", Float) = 0
        _MirrorBallScale ("Mirror Ball Scale", Vector) = (0,0,0,1)
        _MirrorBallSurfacePatternMap ("Mirror Ball Surface Map", 2D) = "white" {}
        _MirrorBallProjectionRadius ("Radius", Float) = 20
        _MirrorBallFalloffPower ("Falloff Power", Float) = 2
        _MirrorBallBacksideFeather ("Backside Feather", Float) = 0.150000006
        _MirrorBallIsLoopRotation ("Enable Loop Rotation", Float) = 0
        _MirrorBallLoopRotationSpeed ("Loop Rotation Speed (Rad/sec)", Float) = 0
        _MirrorBallUVOffset ("UV Offset", Vector) = (0,0,0,0)
        _MirrorBallUVScale ("UV Scale", Vector) = (1,1,0,0)
        _MirrorBallUseCubeMap ("Use Cube Mapping", Float) = 0
        _ProjectorBacksideOff ("BacksideOff", Float) = 0
        _SrcBlend ("Src Blend Mode", Float) = 1
        _DstBlend ("Dst Blend Mode", Float) = 1
        _StencilMask ("Stencil Mask", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _Cutoff ("Receiver cutoff", Float) = 0
        [HideInInspector] _CutoffType ("Receiver cutoff type", Int) = 0
        [HideInInspector] _CutoffTex ("Receiver texture", 2D) = "white" {}
        [HideInInspector] _MirrorBallFallOffPower ("Native spelling", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Name "MirrorBallProjectorMainPass"
            Tags { "LightMode"="Projector" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off ZTest LEqual Cull Back
            ColorMask RGB
            Offset 0.0, 0.0
            Stencil { Ref [_StencilMask] Comp [_StencilComp] Pass [_StencilOp] }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex ProjectedVert
            #pragma fragment ProjectedMirrorBall
            // Native shader pathID -3483281002205696920; every native pass is ported here.
            #include "NativeProjectedLighting.hlsl"
            ENDHLSL
        }
    }
}
