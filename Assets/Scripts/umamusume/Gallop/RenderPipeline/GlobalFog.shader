// Depth-based atmospheric fog as a URP post pass. The game's GlobalFog channel wants Unity fog, but every
// live10129 stage shader is `...NoFog`, so Unity's fog hazes nothing (verified in-engine). This pass reads the
// camera depth and blends the scene toward the (dimmed) animated fog colour by distance — so the far lanterns/
// crowd/dome fade into the dark like the game intends, while the close characters stay clear. Driven by the
// decoded globalFogDataLists (fogMode/density/colour) via Director.ApplyGlobalFog.
Shader "Hidden/Gallop/GlobalFog"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

    float4 _FogColor;     // already dimmed on the CPU (distant haze tint)
    float  _FogMode;      // 0 Linear, 1 Exponential, 2 Exp2
    float  _FogDensity;
    float  _FogStart;
    float  _FogEnd;
    float  _FogMaxFactor; // clamp so the far plane never goes fully to the tint (keeps some scene through)

    half4 FragFog(Varyings i) : SV_Target
    {
        half3 scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, i.texcoord).rgb;
        float rawD = SampleSceneDepth(i.texcoord);
        float eyeD = LinearEyeDepth(rawD, _ZBufferParams);

        float f;
        if (_FogMode < 0.5)
            f = (eyeD - _FogStart) / max(_FogEnd - _FogStart, 1e-3);
        else if (_FogMode < 1.5)
            f = 1.0 - exp(-_FogDensity * eyeD);
        else
        {
            float fd = _FogDensity * eyeD;
            f = 1.0 - exp(-fd * fd);
        }
        f = saturate(f) * _FogMaxFactor;

        half3 outc = lerp(scene, _FogColor.rgb, f);
        return half4(outc, 1.0);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "GlobalFog"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragFog
            ENDHLSL
        }
    }
    Fallback Off
}
