Shader "Gallop/3D/Live/Stage/Laser"
{
    Properties
    {
        _MainTex ("Texture",2D)="white"{}
        _MulColor0 ("Color",Color)=(1,1,1,1)
        _MulColor1 ("Sub color",Color)=(0,0,0,1)
        _ColorPower ("Color power",Float)=1
        _RandomValue ("Random value",Float)=1
    }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    // Native pathID-9133790906045493281: forward VS1/PS3, mirror VS4/PS6,
    // projector receiver marker VS8/PS9 (zero-position output by design).
    TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
    CBUFFER_START(UnityPerMaterial)
    float4 _MulColor0,_MulColor1;
    float _ColorPower,_RandomValue;
    CBUFFER_END
    struct Input {float3 positionOS:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
    struct Varying {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;float4 color:TEXCOORD1;};
    Varying ForwardVert(Input v) {Varying o;o.positionCS=TransformObjectToHClip(v.positionOS);o.uv=v.uv;o.color=float4(_MulColor0.rgb*(_RandomValue*_ColorPower),1);return o;}
    Varying MirrorVert(Input v) {Varying o;o.positionCS=TransformObjectToHClip(v.positionOS);o.uv=v.uv;o.color=float4(_MulColor0.rgb*_ColorPower*v.color.rgb,v.color.a);return o;}
    float4 ForwardFrag(Varying i):SV_Target {float4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);float rate=c.r/(c.r+5*(1-c.r));return c*(rate*(1-_MulColor1.a)+_MulColor1.a)*i.color;}
    float4 MirrorFrag(Varying i):SV_Target {return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.color;}
    float4 NullVert(Input i):SV_POSITION{return 0;}
    float4 NullFrag():SV_Target{return 0;}
    ENDHLSL
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        ZWrite Off ZTest LEqual Cull Back Offset -1,-1
        Pass
        {
            Name "Forward" Tags {"LightMode"="UniversalForward"} Blend OneMinusDstColor One
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ForwardVert
            #pragma fragment ForwardFrag
            ENDHLSL
        }
        Pass
        {
            Name "SimpleMirrorCaster" Tags {"LightMode"="SimpleMirrorCaster"} Blend One One
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex MirrorVert
            #pragma fragment MirrorFrag
            ENDHLSL
        }
        Pass
        {
            Name "Projector" Tags {"LightMode"="Projector"}
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex NullVert
            #pragma fragment NullFrag
            ENDHLSL
        }
    }
}
