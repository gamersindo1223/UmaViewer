Shader "CGSS/Cheek"
{
    Properties
    {
        _MainTex ("Cheek RGB", 2D) = "white" {}
        _MainTexAlpha ("Cheek Alpha", 2D) = "black" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _CharaColor ("_CharaColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Silhouette ("Silhouette", Float) = 0
        [HideInInspector] _Saturation ("Saturation", Float) = 1
    }
    SubShader
    {
        // URP port of Cygames/3DLive/Chara/Transparent2Tex(Rich)
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "RenderPipeline" = "UniversalPipeline" }
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _MainTexAlpha;
            half4 _Color;
            half4 _CharaColor;
            half _Silhouette;
            half _Saturation;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                half3 rgb = tex2D(_MainTex, i.uv).rgb * _Color.rgb;
                rgb = lerp(rgb, half3(1, 1, 1), _Silhouette) * _CharaColor.rgb;
                rgb = lerp(dot(rgb, half3(0.2125, 0.7154, 0.0721)).xxx, rgb, _Saturation);
                half a = tex2D(_MainTexAlpha, i.uv).r * _Color.a * _CharaColor.a;
                return fixed4(saturate(rgb), saturate(a));
            }
            ENDCG
        }
    }
}
