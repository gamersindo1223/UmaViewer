// Native Utils/DrawBorder pathID-5638367636388538574, October shader_dec.bundle
// SHA2567decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
// Fragment programs5/6: MOV o0,cb0[0] (_Color); source transport retains vertexID border geometry.
Shader "Hidden/UmaViewer/NativePostExtension/DrawBorder"
{
    Properties
    {
        N_Color ("_Color",Color)=(0,0,0,0)
        N_InvWidth ("_InvWidth",Vector)=(1,0,0,0)
        N_InvHeight ("_InvHeight",Vector)=(1,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "IGNOREPROJECTOR"="true" "RenderType"="Opaque" }
        Pass
        {
            Name "NativePass0"
            Cull Off ZClip On ZTest Always ZWrite Off Blend Off ColorMask RGBA
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            float4 N_Color,N_InvWidth,N_InvHeight;
            float4 Vertex(uint id:SV_VertexID):SV_POSITION
            {
                // Native DrawBorder mesh has four independent quads. Vertexprogram2 selects
                // inside edge with vertexID&3 and edge with vertexID>>2; no screen-space guess.
                const uint corners[6]={0,1,2,0,2,3};
                uint side=id/6;uint c=corners[id%6];
                float2 uv=float2(c==1||c==2?1.0:0.0,c>=2?1.0:0.0);
                if(side==0)uv.x*=N_InvWidth.x;
                else if(side==1)uv.x=1.0-N_InvWidth.x+uv.x*N_InvWidth.x;
                else if(side==2)uv.y*=N_InvHeight.x;
                else uv.y=1.0-N_InvHeight.x+uv.y*N_InvHeight.x;
                return float4(uv*2.0-1.0,0,1);
            }
            float4 Fragment():SV_Target0{return N_Color;}
            ENDHLSL
        }
    }
    Fallback Off
}
