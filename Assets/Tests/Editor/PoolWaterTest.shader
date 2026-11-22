// Synthetic ownership/render-action fixture only. This is NOT a replacement for a native water shader.
Shader "Hidden/UmaViewer/Tests/PoolWater"
{
    Properties
    {
        _MainTex ("Retained texture", 2D) = "white" {}
        _ReflectionTex ("Reflection", 2D) = "black" {}
        _RefractionTex ("Refraction", 2D) = "black" {}
        _ReflectionBias ("Bias", Float) = 0
        _BumpSpecular ("Specular", Float) = 1
        _WaterFarColor ("Far color", Color) = (0,0,0,0)
        _WaveOffset ("Wave offset", Vector) = (0,0,0,0)
        _WaveScale4 ("Wave scale", Vector) = (0,0,0,0)
        _DistanceAlphaFadeNear ("Fade near", Float) = 1
        _DistanceAlphaFadeFar ("Fade far", Float) = 40
        _DistanceAlphaFadeAlpha ("Fade alpha", Float) = 1
        _AppTime ("Authored clock", Float) = 0
        _TestCaster ("Synthetic caster", Float) = 0
        _TestColor ("Synthetic color", Color) = (1,0,0,1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "WATERMODE" = "Refractive" "RenderType" = "Opaque" }
        Pass
        {
            Name "SyntheticWaterOrCaster"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _IN_WATER
            #pragma multi_compile_local _ WATER_INSIDE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_ReflectionTex);
            SAMPLER(sampler_ReflectionTex);
            float _TestCaster;
            float4 _TestColor;
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }
            float4 frag(Varyings v) : SV_Target
            {
                if (_TestCaster > 0.5)
                {
                    #if defined(_IN_WATER)
                        return float4(0,1,0,1);
                    #else
                        return _TestColor;
                    #endif
                }
                return SAMPLE_TEXTURE2D(_ReflectionTex, sampler_ReflectionTex, v.uv);
            }
            ENDHLSL
        }
    }
}
