// Reference-calibrated floor light-pool (the visible Tier-3 element) — NOT decoded. 1083 has no authored
// floor-pool source (monitorControl is intro-only/inert; the official floor is warm stage-lighting). This is a
// simple additive radial-glow blit-card laid flat on ground_001, tinted by the bgColor1 stage ambient. See
// FloorMonitorController.cs for the driver + the 🔧 calibration knobs.
Shader "Hidden/Gallop/FloorPool"
{
    Properties
    {
        _MainTex ("Radial", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend One One   // additive over the floor

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings   { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS);
                o.uv = TRANSFORM_TEX(i.uv, _MainTex);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                // radial alpha gates the falloff; tint by _Color; additive (alpha unused by Blend One One)
                return half4(t.a * _Color.rgb, 0.0);
            }
            ENDHLSL
        }
    }
}
