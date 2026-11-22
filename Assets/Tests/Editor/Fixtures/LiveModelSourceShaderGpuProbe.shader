Shader "Hidden/UmaViewer/Tests/LiveModelSourceShaderGpuProbe"
{
    Properties
    {
        _MainTex ("Asymmetric image", 2D) = "white" {}
        _SourceScaleBias ("Logical source in padded RTHandle", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Pass
        {
            Name "DepthAndStencilWitness"
            Cull Off ZWrite On ZTest LEqual
            ColorMask RGBA
            Stencil { Ref 3 Comp Always Pass Replace }
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 position : POSITION; float4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float4 color : COLOR; float depth : TEXCOORD0; };
            Varyings Vertex(Attributes v)
            {
                Varyings o;
                o.position = mul(UNITY_MATRIX_VP, mul(UNITY_MATRIX_M, v.position));
                o.color = v.color;
                o.depth = o.position.z / o.position.w;
                return o;
            }
            float4 Fragment(Varyings v) : SV_Target
            {
                return float4(v.color.rg, v.depth, v.color.a);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ReadRealDepthAndCompose"
            Cull Off ZWrite Off ZTest Always
            Blend Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            Texture2D<float4> _MainTex;
            Texture2D<float> _DepthTex;
            SamplerState sampler_MainTex;
            float4 _SourceScaleBias;
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vertex(uint vertexID : SV_VertexID)
            {
                Varyings o;
                o.position = GetFullScreenTriangleVertexPosition(vertexID);
                o.uv = GetFullScreenTriangleTexCoord(vertexID) * _SourceScaleBias.xy + _SourceScaleBias.zw;
                return o;
            }
            float4 Fragment(Varyings v) : SV_Target
            {
                // Test-only transport probe, not character arithmetic. Reads the real
                // rasterized depth attachment so a color-only clear cannot pass.
                float4 color = _MainTex.SampleLevel(sampler_MainTex, v.uv, 0);
                float depth = _DepthTex.SampleLevel(sampler_MainTex, v.uv, 0);
                return float4(color.rg, depth, color.a);
            }
            ENDHLSL
        }
        Pass
        {
            Name "CopyLogicalViewport"
            Cull Off ZWrite Off ZTest Always
            Blend Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            Texture2D<float4> _MainTex;
            SamplerState sampler_MainTex;
            float4 _SourceScaleBias;
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vertex(uint vertexID : SV_VertexID)
            {
                Varyings o;
                o.position = GetFullScreenTriangleVertexPosition(vertexID);
                o.uv = GetFullScreenTriangleTexCoord(vertexID) * _SourceScaleBias.xy + _SourceScaleBias.zw;
                return o;
            }
            float4 Fragment(Varyings v) : SV_Target
            {
                return _MainTex.SampleLevel(sampler_MainTex, v.uv, 0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
