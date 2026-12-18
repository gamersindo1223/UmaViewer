// Viewer approximation for ZZZ GMDL materials. Native Live delivers lighting via property blocks.
Shader "UmaViewer/Offline/ZZZ"
{
    Properties
    {
        [MainTexture] _BaseMap ("Diffuse", 2D) = "white" {}
        _LightTex ("Normal or face light map", 2D) = "gray" {}
        _Color ("Material tint", Color) = (1,1,1,1)
        _ShadowColor ("Material shade", Color) = (1,1,1,1)
        _SoftLightWidth ("Terminator width", Range(0,1)) = 0.1
        _LightMode ("Flat / body / face", Float) = 0
        _Shadows ("Character shadows", Range(0,1)) = 1
        _Cutoff ("Cutout", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        [HideInInspector] _Transparent ("Transparent", Float) = 0
        [HideInInspector] _DstBlend ("Destination blend", Float) = 0
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
        [HideInInspector] _CharaColor ("Live color", Color) = (1,1,1,1)
        [HideInInspector] _ToonDarkColor ("Live shade", Color) = (1,1,1,0)
        [HideInInspector] _OriginalDirectionalLightDir ("Live light", Vector) = (0,0,1,0)
        [HideInInspector] _FaceLight ("Face light", Vector) = (1,0,0,0)
        [HideInInspector] _Silhouette ("Silhouette", Float) = 0
        [HideInInspector] _Saturation ("Saturation", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            ZWrite [_ZWrite]
            Blend One [_DstBlend]
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _BaseMap, _LightTex;
            float4 _Color, _ShadowColor, _CharaColor, _ToonDarkColor, _OriginalDirectionalLightDir, _FaceLight;
            float _LightMode, _Shadows, _SoftLightWidth, _Cutoff, _Transparent, _Silhouette, _Saturation;
            struct Output
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float4 tangent : TEXCOORD2;
            };
            Output vert(appdata_full v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.tangent = float4(UnityObjectToWorldDir(v.tangent.xyz), v.tangent.w * unity_WorldTransformParams.w);
                return o;
            }
            half4 frag(Output i, float side : VFACE) : SV_Target
            {
                half4 base = tex2D(_BaseMap, i.uv) * _Color;
                clip(base.a - _Cutoff);
                float shade = 0;
                float width = max(_SoftLightWidth, 0.001);
                if (_LightMode > 1.5)
                {
                    // The face light map is directional, not a tangent-space normal map.
                    float2 uv = i.uv;
                    if (_FaceLight.x < 0) uv.x = 1 - uv.x;
                    float edge = tex2D(_LightTex, uv).r;
                    shade = smoothstep(edge, edge + width, _FaceLight.y);
                }
                else if (_LightMode > 0.5)
                {
                    float2 xy = tex2D(_LightTex, i.uv).rg * 2 - 1;
                    float3 n = normalize(i.normal);
                    float3 t = i.tangent.xyz;
                    float3 b = cross(n, t) * i.tangent.w;
                    n = normalize(t * xy.x + b * xy.y + n * sqrt(saturate(1 - dot(xy, xy))));
                    float nl = dot(n, normalize(_OriginalDirectionalLightDir.xyz)) * (side < 0 ? -1 : 1);
                    shade = 1 - smoothstep(-width, width, nl);
                }
                half3 rgb = base.rgb * lerp(1, _ShadowColor.rgb * _ToonDarkColor.rgb, shade * _Shadows);
                rgb = lerp(rgb, half3(1,1,1), _Silhouette) * _CharaColor.rgb;
                rgb = lerp(dot(rgb, half3(.2125,.7154,.0721)).xxx, rgb, _Saturation);
                half alpha = lerp(1, base.a, _Transparent);
                return half4(rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}
