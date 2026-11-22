Shader "Gallop/3D/Bg/LensFlare"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Overlay" "IgnoreProjector"="True" }
        Pass
        {
            Name "NativeLensFlare"
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ColorMask RGB
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma instancing_options forcemaxcount:300
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // October shader bundle pathID4569477891674940629, VS2/3 and PS5/6.
            // Four zero-position mesh vertices; SV_VertexID supplies the native crossed offsets.
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
            CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Flare)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _UV)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Size)
            UNITY_INSTANCING_BUFFER_END(Flare)
            struct Attributes { float3 positionOS:POSITION; uint vertexID:SV_VertexID; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float4 color:TEXCOORD1; };
            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4 uv=UNITY_ACCESS_INSTANCED_PROP(Flare,_UV);
                float2 size=UNITY_ACCESS_INSTANCED_PROP(Flare,_Size).xy;
                float2 offset,tex;
                if(input.vertexID==0) { offset=-size; tex=uv.zy; }
                else if(input.vertexID==1) { offset=float2(size.y,-size.x); tex=uv.xy; }
                else if(input.vertexID==2) { offset=size; tex=uv.xw; }
                else { offset=float2(-size.y,size.x); tex=uv.zw; }
                float3 position=TransformObjectToWorld(input.positionOS);
                position.xy+=offset;
                Varyings output;
                output.positionCS=mul(UNITY_MATRIX_VP,float4(position,1));
                output.uv=tex*_MainTex_ST.xy+_MainTex_ST.zw;
                output.color=UNITY_ACCESS_INSTANCED_PROP(Flare,_Color);
                return output;
            }
            float4 Frag(Varyings input):SV_Target
            {
                return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv)*input.color; // URP macro adds native _GlobalMipBias.x once.
            }
            ENDHLSL
        }
    }
}
