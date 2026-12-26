// Viewer approximation for Genshin Impact GMDL materials. Native Live delivers lighting via property blocks.
Shader "UmaViewer/Offline/Genshin"
{
    Properties
    {
        [MainTexture] _BaseMap ("Diffuse", 2D) = "white" {}
        _LightMap ("Light map", 2D) = "gray" {}
        _FaceSdf ("Face SDF", 2D) = "white" {}
        _Ramp ("Shadow ramp", 2D) = "white" {}
        _Color ("Material tint", Color) = (1,1,1,1)
        _ShadowColor ("Material shade", Color) = (0.85,0.75,0.78,1)
        _LightArea ("Light area", Range(0,1)) = 0.5
        _RampWidth ("Ramp width", Range(0.01,1)) = 0.1
        _UseRamp ("Use shadow ramp", Float) = 0
        _LightMode ("Flat / body / face", Float) = 1
        _UseLightMapAO ("Use light map AO", Float) = 0
        _UseVertexAO ("Use vertex color AO", Float) = 0
        _Shadows ("Character shadows", Range(0,1)) = 1
        _Cutoff ("Cutout", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        [HideInInspector] _ColorMask ("Color mask", Float) = 15
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
        [HideInInspector] _SrcBlend ("Source blend", Float) = 1
        [HideInInspector] _DstBlend ("Destination blend", Float) = 0
        [HideInInspector] _Transparent ("Transparent", Float) = 0
        [HideInInspector] _UseOriginalDirectionalLight ("Live direction active", Float) = 0
        [HideInInspector] _OriginalDirectionalLightDir ("Live light", Vector) = (0,0,0,0)
        [HideInInspector] _FaceLight ("Face light", Vector) = (1,0,0,0)
        [HideInInspector] _CharaColor ("Live color", Color) = (1,1,1,1)
        [HideInInspector] _ToonBrightColor ("Live bright", Color) = (1,1,1,0)
        [HideInInspector] _ToonDarkColor ("Live shade", Color) = (1,1,1,0)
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
            ColorMask [_ColorMask]
            ZWrite [_ZWrite]
            Blend [_SrcBlend] [_DstBlend]
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _BaseMap, _LightMap, _FaceSdf, _Ramp;
            float4 _Color, _ShadowColor, _Ramp_TexelSize;
            float _LightArea, _RampWidth, _UseRamp, _LightMode, _UseLightMapAO, _UseVertexAO;
            float _Shadows, _Cutoff, _Transparent;
            float4 _OriginalDirectionalLightDir, _MainLightPosition, _FaceLight, _CharaColor, _ToonBrightColor, _ToonDarkColor;
            float _UseOriginalDirectionalLight, _Silhouette, _Saturation;
            float4 _RimColor, _RimColor2, _GlobalRimColor;
            float _RimStep, _RimFeather, _RimSpecRate, _RimShadowRate, _RimHorizonOffset, _RimVerticalOffset;
            float _RimStep2, _RimFeather2, _RimSpecRate2, _RimShadowRate2, _RimHorizonOffset2, _RimVerticalOffset2;

            struct Output
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 view : TEXCOORD2;
                float occlusion : TEXCOORD3;
            };

            Output vert(appdata_full v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = WorldSpaceViewDir(v.vertex);
                o.occlusion = v.color.r;
                return o;
            }

            // Gallop__3D__Chara__Toon__TSER.hlsl DXBC 42-59: alpha selects add vs multiply.
            float3 Tone(float3 rgb, float4 tone)
            {
                return tone.a > 0.5 ? rgb + tone.rgb : rgb * tone.rgb;
            }

            float Rim(float3 normal, float3 view, float2 offset, float edge, float feather)
            {
                if (feather <= 0) return 0;
                view = lerp(view, float3(-sign(offset.x),0,0), abs(offset.x));
                view = lerp(view, float3(0,-sign(offset.y),0), abs(offset.y));
                float r = saturate((edge - dot(view, normal)) / feather);
                return r * r * r * r;
            }

            // Genshin _PackedShadowRampTex (256x20): top 10 rows (V = 0.55..0.95) are day ramps in 5 material pairs.
            // Band order verified against Nahida/Furina/Shougun: 0->0.95, 1->0.55, 2->0.65, 3->0.75, 4(skin)->0.85.
            float RampRow(float id)
            {
                if (id < 0.15) return 0.95;
                if (id >= 0.85) return 0.85;
                if (id >= 0.60) return 0.75;
                if (id >= 0.40) return 0.65;
                return 0.55;
            }

            float3 Shade(Output i, float3 rgb, float3 n, float3 viewNormal, float3 light)
            {
                float nl = dot(n, normalize(light));
                float lit = 1;
                float3 dark = rgb * _ShadowColor.rgb;
                float mask = 1;

                if (_LightMode > 1.5)
                {
                    // Face: _LightMap.r is 1 on skin and 0 on eyes/brows/mouth interior.
                    // Both Gen-1 _FaceMapTex (R==A) and Gen-2 _FaceSdfMap (L in R, R in A) map via 0.5*(r+a).
                    mask = tex2D(_LightMap, i.uv).r;
                    if (_FaceLight.z > 0.5)
                    {
                        float2 uv = i.uv;
                        if (_FaceLight.x < 0) uv.x = 1 - uv.x;
                        float4 sdf = tex2D(_FaceSdf, uv);
                        float edge = 0.5 * (sdf.r + sdf.a);
                        lit = 1 - smoothstep(edge - 0.03, edge + 0.03, _FaceLight.y);
                    }
                    else
                    {
                        float h = saturate(nl * 0.5 + 0.5);
                        lit = smoothstep(0.45, 0.55, h);
                    }
                }
                else
                {
                    float h = saturate(nl * 0.5 + 0.5);
                    float4 lm = tex2D(_LightMap, i.uv);
                    if (_UseLightMapAO > 0.5)
                    {
                        float ao = lm.g * (_UseVertexAO > 0.5 ? i.occlusion : 1);
                        h = ao < 0.05 ? 0 : (ao > 0.95 ? 1 : saturate(h * ao * 2));
                    }
                    float width = max(0.05 * _RampWidth, fwidth(h) * 0.5);
                    lit = smoothstep(_LightArea - width, _LightArea + width, h);
                    if (_UseRamp > 0.5)
                    {
                        float u = _LightArea > 0.01 ? h / _LightArea : lit;
                        float inset = _Ramp_TexelSize.x * 0.5;
                        float3 ramp = tex2Dlod(_Ramp, float4(clamp(u, inset, 1 - inset), RampRow(lm.a), 0, 0)).rgb;
                        dark = rgb * ramp;
                    }
                }

                float3 result = lerp(Tone(dark, _ToonDarkColor), Tone(rgb, _ToonBrightColor), lit);
                if (_RimColor.a > 0)
                {
                    float3 view = mul((float3x3)UNITY_MATRIX_V, normalize(i.view));
                    float r = Rim(viewNormal, view, float2(_RimHorizonOffset, _RimVerticalOffset), _RimStep, _RimFeather);
                    float r2 = Rim(viewNormal, view, float2(_RimHorizonOffset2, _RimVerticalOffset2), _RimStep2, _RimFeather2);
                    float3 rim = _RimColor.rgb * _RimSpecRate * r * (max(nl, 0) + _RimShadowRate);
                    rim += _RimColor2.rgb * _RimSpecRate2 * r2 * (max(nl, 0) + _RimShadowRate2);
                    result += rim * _GlobalRimColor.rgb * _RimColor.a * 0.5;
                }
                return lerp(rgb, result, _Shadows * mask);
            }

            float4 frag(Output i, float side : VFACE) : SV_Target
            {
                float4 surface = tex2D(_BaseMap, i.uv) * _Color;
                // Genshin packs emission (2) or blush (3) in _MainTex.a on opaque materials; only clip when _Cutoff > 0.
                if (_Cutoff > 0) clip(surface.a - _Cutoff);
                float3 rgb = surface.rgb;
                float3 n = normalize(i.normal) * (side < 0 ? -1 : 1);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_V, n);
                float3 light = _UseOriginalDirectionalLight > 0 ? _OriginalDirectionalLightDir.xyz : _MainLightPosition.xyz;
                if (_LightMode > 0.5 && _Shadows > 0 && any(light)) rgb = Shade(i, rgb, n, viewNormal, light);
                rgb = lerp(rgb, 1, _Silhouette) * _CharaColor.rgb;
                rgb = lerp(dot(rgb, float3(0.2125,0.7154,0.0721)).xxx, rgb, _Saturation);
                float alpha = _Transparent > 0 ? surface.a : 1;
                return float4(rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}
