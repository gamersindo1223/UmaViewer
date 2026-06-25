// Double-sided variant of Gallop/3D/Live/Stage/LightBlink — the ONLY change vs the original is `Cull Off`.
// Reconstructed instruction-by-instruction from the decoded DXBC (programs 0/1) + shaderlab:
//   _assets/shaders_disasm/Gallop__3D__Live__Stage__LightBlink.dxasm.txt  (+ .shaderlab)
// Purpose: the wash beam billboards (light00N_washlight_*_billboard) are single-sided LightBlink cards whose
// BillboardController orients their forward AWAY from the live camera (dot(fwd,toCam)=-1), so with the default
// Cull Back the live cam sees the CULLED back face -> the beam is visible from one side only. This variant
// renders both faces so the beam shows from the live-cam side too. Assigned to ONLY the wash *_billboard beams
// (BlinkLightController.Setup); all other LightBlink groups keep the real compiled shader.
// out = _MainTex(uv) x [visFactor x _ColorPower x _BlinkLightColor x vertexColor];  visFactor=1 when
// _UseNormalCorrection==0 (the wash beams), else facing-gated. Blend = One One (additive; matches the sibling
// LightBlinkBlend's _SrcBlend=1/_DstBlend=1) — verify in-engine; adjust this line (shader-only, no reload) if wrong.
Shader "Hidden/Gallop/LightBlinkDoubleSided"
{
    Properties
    {
        _MainTex ("Diffuse", 2D) = "white" {}
        _BlinkLightColor ("Blink Light Color", Color) = (0,0,0,0)
        _ColorPower ("Color Power", Float) = 1.0
        [Enum(Off,0,On,1)] _UseNormalCorrection ("Use Normal Correction", Float) = 1.0
        _CutoffHeight ("Cutoff Height", Float) = 0.0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }

        Pass
        {
            Tags { "LightMode"="UniversalForward" "Queue"="Transparent" "RenderType"="Transparent" }

            Cull Off            // <-- the only geometry change vs the original (default Cull Back)
            ZWrite Off
            Blend One One       // additive (see header note; shader-only edit if the in-engine blend differs)
            Offset -1.0, -1.0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _BlinkLightColor;
                float  _ColorPower;
                float  _UseNormalCorrection;
                float  _CutoffHeight;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : TEXCOORD1;
            };

            Varyings vert (Attributes input)
            {
                Varyings o;

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                o.positionCS = TransformWorldToHClip(positionWS);

                // decoded program forwards RAW uv (o1.xy = v2.xy)
                o.uv = input.uv;

                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - positionWS);

                // DXBC: ge |dot(viewDir,normal)|, l(0.001)  -> "normal not edge-on"
                float facing = (abs(dot(viewDir, normalWS)) >= 0.001) ? 1.0 : 0.0;
                // DXBC: ge l(0.5), _UseNormalCorrection
                float correctionOff = (0.5 >= _UseNormalCorrection) ? 1.0 : 0.0;
                // collapses to: visFactor = correctionOff ? 1 : facing
                float visFactor = correctionOff > 0.0 ? 1.0 : facing;

                float3 rgb = visFactor * _ColorPower * _BlinkLightColor.rgb * input.color.rgb;
                o.color = float4(rgb, input.color.a);
                return o;
            }

            half4 frag (Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                return tex * input.color;
            }
            ENDHLSL
        }
    }
}
