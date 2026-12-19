Shader "UmaViewer/Offline/GMDL"
{
    Properties
    {
        [MainTexture] _BaseMap ("Albedo", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BackColor ("Back tint", Color) = (1,1,1,1)
        _ShadowColor ("Shade tint", Color) = (1,1,1,1)
        _LightMap ("Occlusion and ramp ID", 2D) = "gray" {}
        _EyeMask ("Eye exclusion", 2D) = "black" {}
        _Ramp ("Shade ramp", 2D) = "white" {}
        _RampBands ("Light map bands", Float) = 0
        _RampRow ("Fixed row", Float) = 0
        _RampOffset ("Ramp offset", Float) = 0
        _RampStrength ("Ramp strength", Float) = 0
        _Threshold ("Half-Lambert threshold", Float) = 0.5
        _HalfWidth ("Transition half width", Float) = 0
        _Shadows ("Character shadows", Range(0,1)) = 1
        _Flat ("Unshaded eyes", Float) = 0
        _ViewUV ("View normal UV", Float) = 0
        _Intensity ("Texture intensity", Float) = 1
        _Cutoff ("Cutout", Range(0,1)) = 0
        _Opacity ("Opacity", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        [HideInInspector] _ColorMask ("Color mask", Float) = 15
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
        [HideInInspector] _SrcBlend ("Source blend", Float) = 1
        [HideInInspector] _DstBlend ("Destination blend", Float) = 0
        [HideInInspector] _Transparent ("Transparent", Float) = 0
        [HideInInspector] _Modulate ("Modulate", Float) = 0
        [HideInInspector] _ShadowOverlay ("Shadow overlay", Float) = 0
        [HideInInspector] _UseOriginalDirectionalLight ("Live direction active", Float) = 0
        [HideInInspector] _OriginalDirectionalLightDir ("Live light", Vector) = (0,0,0,0)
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

            sampler2D _BaseMap, _LightMap, _EyeMask, _Ramp;
            float4 _Color, _BackColor, _ShadowColor, _Ramp_TexelSize;
            float _RampBands, _RampRow, _RampOffset, _RampStrength, _Threshold, _HalfWidth;
            float _Shadows, _Flat, _ViewUV, _Intensity, _Cutoff, _Opacity, _Transparent, _Modulate, _ShadowOverlay;
            float4 _OriginalDirectionalLightDir, _MainLightPosition, _CharaColor, _ToonBrightColor, _ToonDarkColor;
            float _UseOriginalDirectionalLight, _Silhouette, _Saturation;
            // Optional per-renderer parameters from LiveCharacterMaterialState.ApplyRim.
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

            // TSER DXBC 63-99, 122-136, with no specular or option mask on the imported surface.
            float Rim(float3 normal, float3 view, float2 offset, float edge, float feather)
            {
                if (feather <= 0) return 0;
                view = lerp(view, float3(-sign(offset.x),0,0), abs(offset.x));
                view = lerp(view, float3(0,-sign(offset.y),0), abs(offset.y));
                float r = saturate((edge - dot(view, normal)) / feather);
                return r * r * r * r;
            }

            float3 Shade(Output i, float3 rgb, float3 n, float3 viewNormal, float3 light)
            {
                float nl = dot(n, normalize(light));
                float h = saturate(nl * 0.5 + 0.5);
                float row = _RampRow;
                if (_RampBands > 0)
                {
                    // StarRailCharacterBody/Hair: G is half-scale AO, A selects the material ID.
                    float4 lm = tex2D(_LightMap, i.uv);
                    h *= 2 * lm.g * i.occlusion;
                    row = (min(floor(lm.a * _RampBands), _RampBands - 1) + 0.5) / _RampBands;
                }
                // TSER's half-Lambert midpoint when a package supplies no transition.
                float width = max(_HalfWidth, fwidth(h) * 0.5);
                float lit = width > 0 ? smoothstep(_Threshold - width, _Threshold + width, h) : step(_Threshold, h);
                float3 dark = rgb * _ShadowColor.rgb;
                if (_RampStrength > 0)
                {
                    float u = _RampBands > 0 && _Threshold > 0 ? h / _Threshold : lit + _RampOffset;
                    float inset = _Ramp_TexelSize.x * 0.5;
                    float3 ramp = tex2Dlod(_Ramp, float4(clamp(u, inset, 1 - inset), row, 0, 0)).rgb;
                    dark *= lerp(1, ramp, _RampStrength);
                }
                float3 result = lerp(Tone(dark, _ToonDarkColor), Tone(rgb, _ToonBrightColor), lit);
                if (_RimColor.a > 0)
                {
                    float3 view = mul((float3x3)UNITY_MATRIX_V, normalize(i.view));
                    float r = Rim(viewNormal, view, float2(_RimHorizonOffset, _RimVerticalOffset), _RimStep, _RimFeather);
                    float r2 = Rim(viewNormal, view, float2(_RimHorizonOffset2, _RimVerticalOffset2), _RimStep2, _RimFeather2);
                    float3 rim = _RimColor.rgb * _RimSpecRate * r * (max(nl, 0) + _RimShadowRate);
                    rim += _RimColor2.rgb * _RimSpecRate2 * r2 * (max(nl, 0) + _RimShadowRate2);
                    // Both layers share rim 1 alpha and the no-option-mask factor (DXBC 8, 83-84, 98-99).
                    result += rim * _GlobalRimColor.rgb * _RimColor.a * 0.5;
                }
                return lerp(rgb, result, _Shadows * (1 - tex2D(_EyeMask, i.uv).r));
            }

            float4 frag(Output i, float side : VFACE) : SV_Target
            {
                float3 n = normalize(i.normal) * (side < 0 ? -1 : 1);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_V, n);
                float2 uv = _ViewUV > 0 ? viewNormal.xy * 0.5 + 0.5 : i.uv;
                float4 surface = tex2D(_BaseMap, uv) * _Color;
                float coverage = saturate(surface.a * _Opacity);
                clip(coverage - _Cutoff);
                float3 rgb = surface.rgb * _Intensity;
                if (side < 0) rgb *= _BackColor.rgb;
                // Destination already carries the stage tint; a lash shadow must not apply it twice.
                if (_Modulate > 0) return float4(lerp(1, rgb, coverage * _Shadows * (1 - _Silhouette)), 1);
                float3 light = _UseOriginalDirectionalLight > 0 ? _OriginalDirectionalLightDir.xyz : _MainLightPosition.xyz;
                if (_Flat == 0 && _Shadows > 0 && any(light)) rgb = Shade(i, rgb, n, viewNormal, light);
                // TSER DXBC 173-174, 229-232. Director already applied the user's StageTint.
                rgb = lerp(rgb, 1, _Silhouette) * _CharaColor.rgb;
                rgb = lerp(dot(rgb, float3(0.2125,0.7154,0.0721)).xxx, rgb, _Saturation);
                float alpha = _Transparent > 0 ? coverage : 1;
                if (_ShadowOverlay > 0) alpha *= _Shadows;
                return float4(rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}
