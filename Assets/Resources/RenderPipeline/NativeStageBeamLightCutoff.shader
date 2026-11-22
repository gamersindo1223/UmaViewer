Shader "Gallop/3D/Live/Stage/StageBeamLightCutoff"
{
    Properties
    {
        _MainTex ("Diffuse Texture",2D)="white"{}
        _MulColor0 ("Mul Color 0",Color)=(1,1,1,1)
        _MulColor1 ("Mul Color 1",Color)=(1,1,1,1)
        _NoiseTex ("Noise Texture",2D)="white"{}
        _NoiseSpeedU ("Noise Speed U",Float)=1
        _NoiseSpeedV ("Noise Speed V",Float)=1
        _ColorPowerMultiply ("Color Power Multiply",Float)=1
        _CornDecaySharp ("Sharp",Range(0.5,5))=2
        _CornDecayPow ("Decay Pow",Range(0,5))=1
        _CornDecayStartUV0Y ("Decay Start UV0_Y",Range(0,1))=0
        _CornDecayLengthUV0Y ("Decay Length UV0_Y",Range(0.0000999999975,1))=1
        _CornDecaySaturate ("Saturate1",Range(0.100000001,4))=4
        _CornDecayDelta ("Delta",Range(0,0.100000001))=0.0199999996
        _CenterBrightThreshold ("CenterBrightThreshold",Range(0.0000999999975,0.200000003))=0.0299999993
        _CenterBrightPow ("CenterBrightPow",Range(0,5))=3
        _CenterBrightLevel ("CenterBrightLevel",Range(0,10))=3
        _CenterBrightNoiseOffRate ("CenterBrightNoiseRate",Range(0,1))=0.800000012
        _CenterBrightNoiseOffPow ("CenterBrightNoiseOffPow",Range(0,10))=4
        _CenterBrightSaturate ("Saturate2",Range(0.100000001,4))=4
        _CenterRiseThreshold ("CenterRiseThreshold",Range(0.0000999999975,0.200000003))=0.0299999993
        _CenterRisePow ("CenterRisePow",Range(0,5))=1
        _CenterRiseVertex ("CenterRiseVertex",Range(0,0.300000012))=0.0299999993
        _ColorPower ("Color Power",Float)=1
        _AppTime ("AppTime",Float)=0
        _SrcBlend ("Src Blend",Float)=1
        _DstBlend ("Dst Blend",Float)=1
        _CutoffHeight ("Cutoff Height",Float)=0
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        ZWrite Off ZTest LEqual
        Pass
        {
            Name "Forward" Tags {"LightMode"="UniversalForward"}
            Cull Off
            Blend [_SrcBlend] [_DstBlend]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex BeamVert
            #pragma fragment BeamFrag
            #define BEAM_CUTOFF 1
            // Native pathID-202775689063273816, pass0.
            #include "NativeBeamLight.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "SimpleMirrorCaster" Tags {"LightMode"="SimpleMirrorCaster"}
            Cull Back
            Blend [_SrcBlend] [_DstBlend]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex BeamMirrorVert
            #pragma fragment BeamMirrorFrag
            #define BEAM_CUTOFF 1
            // Native pathID-202775689063273816, pass1.
            #include "NativeBeamLight.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector" Tags {"LightMode"="Projector"}
            Cull Back
            Blend One Zero
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex BeamNullVert
            #pragma fragment BeamNullFrag
            #define BEAM_CUTOFF 1
            // Native pathID-202775689063273816, pass2.
            #include "NativeBeamLight.hlsl"
            ENDHLSL
        }
    }
}
