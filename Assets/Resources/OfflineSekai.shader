// ProSek 2.1 GLB sekaiMaps and skinColors. Keep Live's per-actor light, color and silhouette.
Shader "UmaViewer/Offline/Sekai"
{
    Properties
    {
        _MainTex ("Color", 2D) = "white" {}
        _ShadowTex ("Shadow color", 2D) = "white" {}
        _ValueTex ("Skin and light bias", 2D) = "gray" {}
        _FaceShadowTex ("Face SDF", 2D) = "white" {}
        _Skin ("Skin", Color) = (1,1,1,1)
        _Shadow1 ("Skin shade", Color) = (1,1,1,1)
        _Shadow2 ("Skin dark shade", Color) = (1,1,1,1)
        _UseFaceSDF ("Use face map", Float) = 0
        _Shadows ("Character shadows", Range(0,1)) = 1
        _EyeHighlight ("Eye highlight mask", Float) = 0
        _Threshold ("Eye highlight threshold", Range(0,1)) = 0.5
        _Cutoff ("Cutout", Range(0,1)) = 0
        [HideInInspector] _CharaColor ("Live color", Color) = (1,1,1,1)
        [HideInInspector] _ToonDarkColor ("Live shadow", Color) = (1,1,1,0)
        [HideInInspector] _OriginalDirectionalLightDir ("Light", Vector) = (0,0,1,0)
        [HideInInspector] _FaceLight ("Head light", Vector) = (1,0,0,0)
        [HideInInspector] _Silhouette ("Silhouette", Float) = 0
        [HideInInspector] _Saturation ("Saturation", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _ShadowTex, _ValueTex, _FaceShadowTex;
            float4 _CharaColor, _ToonDarkColor, _OriginalDirectionalLightDir, _FaceLight;
            float4 _Skin, _Shadow1, _Shadow2;
            float _EyeHighlight, _Threshold, _UseFaceSDF, _Shadows, _Cutoff, _Silhouette, _Saturation;
            struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 face:TEXCOORD1; float3 normal:TEXCOORD2; };
            Output vert(appdata_full v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.face = v.texcoord1.xy;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Output i) : SV_Target
            {
                half4 main = tex2D(_MainTex,i.uv);
                // Sekai/Live/Character/Eye-Highlight stores coverage in red, not alpha.
                clip(_EyeHighlight > 0 ? main.r - _Threshold : main.a - _Cutoff);
                half3 color = main.rgb;
                if (_Shadows > 0)
                {
                    // ProSek tools/fbx_viewer: half-Lambert with a blue-channel bias.
                    half3 value = tex2D(_ValueTex,i.uv).rgb;
                    float light = dot(normalize(i.normal),normalize(_OriginalDirectionalLightDir.xyz))*.5+.5;
                    float amount = 1-smoothstep(.45,.55,light+value.b*2-1);
                    if (_UseFaceSDF > 0)
                    {
                        float2 uv = float2(frac(i.face.x),i.face.y);
                        if (_FaceLight.x <= 0) uv.x=1-uv.x;
                        float edge=tex2D(_FaceShadowTex,uv).r;
                        // The head frame, not per-triangle cheek normals, controls the terminator.
                        amount=smoothstep(edge,max(edge+.001,lerp(edge,1,.08)),_FaceLight.y);
                    }
                    half3 shade=tex2D(_ShadowTex,i.uv).rgb;
                    color=lerp(color,shade*_ToonDarkColor.rgb,amount*_Shadows);
                    if (value.r>=.5)
                    {
                        half s=lerp(main.r,shade.r,amount*_Shadows);
                        half3 hi=lerp(_Shadow1.rgb,_Skin.rgb,saturate(s*2-1));
                        color=lerp(_Shadow2.rgb,hi,saturate(s*2));
                    }
                }
                color=lerp(color,half3(1,1,1),_Silhouette)*_CharaColor.rgb;
                color=lerp(dot(color,half3(.2125,.7154,.0721)).xxx,color,_Saturation);
                return half4(color,1);
            }
            ENDCG
        }
    }
}
