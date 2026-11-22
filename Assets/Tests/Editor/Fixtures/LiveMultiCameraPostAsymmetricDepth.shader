Shader "Hidden/Gallop/Tests/LivePostAsymmetricDepth"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "AsymmetricColorAndRealDepth"
            Cull Off ZWrite On ZTest Always
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            V Vert(uint id:SV_VertexID) { V o; o.positionCS=GetFullScreenTriangleVertexPosition(id); o.uv=GetFullScreenTriangleTexCoord(id); return o; }
            struct Output { float4 color:SV_Target; float depth:SV_Depth; };
            Output Frag(V i)
            {
                Output o;
                float2 uv=i.uv;
                float stripe=step(.5,frac(uv.x*7+uv.y*3));
                o.color=float4(.07+.63*uv.x,.09+.52*uv.y,.11+.27*stripe+.17*uv.x*uv.y,.23+.62*uv.x);
                // A physical depth attachment, not an RGBA texture masquerading as depth.
                float eye=2.0+37.0*uv.y+13.0*step(.41,uv.x)+23.0*uv.x*uv.y;
                o.depth=(1.0/eye-_ZBufferParams.w)/_ZBufferParams.z;
                return o;
            }
            ENDHLSL
        }
    }
}
