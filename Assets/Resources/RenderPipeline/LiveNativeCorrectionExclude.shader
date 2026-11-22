// Adapter for main's explicit character/shadow exclusion capture. Native ExcludeColorCorrection
// rerenders the excluded renderers after the grade; coverage=1 keeps the ungraded camera color.
Shader "Hidden/Gallop/NativePost/CorrectionExclude"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Name "NativeExclusionCoverage"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            Texture2D<float4> N_MainTex, N_Corrected, N_ExclusionMask;
            float4 N_MainTex_LiveST, N_Corrected_LiveST, N_ExclusionMask_LiveST;
            float4 Frag(Varyings i) : SV_Target
            {
                float4 original=N_MainTex.Sample(sampler_LinearClamp,i.texcoord*N_MainTex_LiveST.xy+N_MainTex_LiveST.zw);
                float4 corrected=N_Corrected.Sample(sampler_LinearClamp,i.texcoord*N_Corrected_LiveST.xy+N_Corrected_LiveST.zw);
                float mask=N_ExclusionMask.Sample(sampler_LinearClamp,i.texcoord*N_ExclusionMask_LiveST.xy+N_ExclusionMask_LiveST.zw).r;
                return lerp(corrected,original,saturate(mask));
            }
            ENDHLSL
        }
    }
}
