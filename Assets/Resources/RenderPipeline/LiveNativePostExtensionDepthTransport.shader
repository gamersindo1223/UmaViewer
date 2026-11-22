// Depth transport only; no post-effect arithmetic. Native per-camera mask/composition uses the
// camera's existing depth attachment. URP14 CopyDepthPass.hlsl resolves the FARTHEST sample
// (min for reversed Z, max otherwise). Pass1 writes that exact scalar back to a depth attachment.
Shader "Hidden/UmaViewer/NativePostExtension/DepthTransport"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        float4 N_SourceST,N_SourceSize;
        #if defined(LIVE_DEPTH_2)
        #define LIVE_DEPTH_SAMPLES 2
        #elif defined(LIVE_DEPTH_4)
        #define LIVE_DEPTH_SAMPLES 4
        #elif defined(LIVE_DEPTH_8)
        #define LIVE_DEPTH_SAMPLES 8
        #else
        #define LIVE_DEPTH_SAMPLES 1
        #endif
        #if LIVE_DEPTH_SAMPLES > 1
        Texture2DMS<float,LIVE_DEPTH_SAMPLES> N_DepthSource;
        #else
        Texture2D<float> N_DepthSource;
        #endif
        struct Varyings {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
        Varyings Vertex(uint id:SV_VertexID){Varyings o;o.positionCS=GetFullScreenTriangleVertexPosition(id);o.uv=GetFullScreenTriangleTexCoord(id)*N_SourceST.xy+N_SourceST.zw;return o;}
        float RawDepth(float2 uv)
        {
            int2 coord=clamp(int2(uv*N_SourceSize.xy),int2(0,0),int2(N_SourceSize.xy)-1);
            #if LIVE_DEPTH_SAMPLES > 1
            #if UNITY_REVERSED_Z
            float d=1;
            [unroll]for(int i=0;i<LIVE_DEPTH_SAMPLES;i++)d=min(d,N_DepthSource.Load(coord,i));
            #else
            float d=0;
            [unroll]for(int i=0;i<LIVE_DEPTH_SAMPLES;i++)d=max(d,N_DepthSource.Load(coord,i));
            #endif
            return d;
            #else
            return N_DepthSource.Load(int3(coord,0));
            #endif
        }
        float CopyColor(Varyings i):SV_Target0{return RawDepth(i.uv);}
        float CopyDepth(Varyings i):SV_Depth{return RawDepth(i.uv);}
        ENDHLSL
        Pass
        {
            Name "ReadableSceneDepth"
            Cull Off ZTest Always ZWrite Off Blend Off ColorMask R
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vertex
            #pragma fragment CopyColor
            #pragma multi_compile_local _ LIVE_DEPTH_2 LIVE_DEPTH_4 LIVE_DEPTH_8
            ENDHLSL
        }
        Pass
        {
            Name "SceneDepthAttachment"
            Cull Off ZTest Always ZWrite On Blend Off ColorMask 0
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vertex
            #pragma fragment CopyDepth
            #pragma multi_compile_local _ LIVE_DEPTH_2 LIVE_DEPTH_4 LIVE_DEPTH_8
            ENDHLSL
        }
    }
    Fallback Off
}
