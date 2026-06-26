// Reconstruction of Cygames/ImageEffects/RadialBlur (the game's RadialBlurPass is compiled — GpuProgramIDs
// only, so the gather math here is a faithful reconstruction; the authored params are 1:1 from the decoded
// radialBlurKeys channel). A single full-screen gather: for each pixel, march N taps along a per-mode
// direction, scaled by the authored `power` and an area mask, then average.
//   Circle (1):     direction = (uv - _Offset)  -> a true zoom blur (centre stays sharp, edges streak)
//   Horizontal (2): direction = (1,0)
//   Vertical (3):   direction = (0,1)
// Area mask ramps the blur between _StartArea/_EndArea (radial distance for Circle, axis-distance for H/V);
// an inverted (End<Start) range flips the mask so the blur can sit in a centre band. Provenance: decoded
// LiveTimelineKeyRadialBlurData / RadialBlurParam.
Shader "Hidden/Gallop/RadialBlur"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    float4 _BlitTexture_TexelSize;

    float  _Type;        // 1 Circle, 2 Horizontal, 3 Vertical
    float2 _Offset;      // Circle centre (normalised screen)
    float  _StartArea;
    float  _EndArea;
    float  _Power;       // already * PowerScale on the CPU (signed)
    float2 _EllipseDir;  // (unused by 1083 modes; reserved)
    float  _RollAngle;   // (unused by 1083 modes; reserved)

    #define RB_TAPS 10
    // Decoded game kernel (Cygames/ImageEffects/RadialBlur DXBC program 1, lines 89-112): 10 one-sided taps with
    // descending-linear weights summing to 1.0 (front-loaded -> sharp core + faint streak tail). Replaces the
    // earlier flat 16-tap (1-0.5f) ramp, which had a heavier/longer tail (mushier streak). The far-tap spread is
    // kept = _Power*mask so the documented PowerScale calibration is preserved; only the weight PROFILE now
    // matches the game (the verified actionable drift). Output is saturated to mirror the game's mad_sat write.
    static const float _kRB[RB_TAPS] = { 0.19, 0.17, 0.15, 0.13, 0.11, 0.09, 0.07, 0.05, 0.03, 0.01 };

    half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

    half4 FragRadial(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;

        float2 dir;
        float  areaCoord;
        if (_Type < 1.5)            // Circle (zoom) — dir grows with distance from centre
        {
            float2 d = uv - _Offset;
            dir = d;
            areaCoord = saturate(length(d) * 1.41421356); // ~0 at centre, ~1 at a screen corner
        }
        else if (_Type < 2.5)       // Horizontal
        {
            dir = float2(1.0, 0.0);
            areaCoord = saturate(abs(uv.y - 0.5) * 2.0);
        }
        else                        // Vertical
        {
            dir = float2(0.0, 1.0);
            areaCoord = saturate(abs(uv.x - 0.5) * 2.0);
        }

        // Area mask: blur ramps across [lo,hi]; an inverted authored range (End<Start) flips it so the
        // blur concentrates toward the centre band instead of the edges.
        float lo = min(_StartArea, _EndArea);
        float hi = max(_StartArea, _EndArea);
        float mask = (hi - lo > 1e-4) ? saturate((areaCoord - lo) / (hi - lo)) : 1.0;
        if (_EndArea < _StartArea) mask = 1.0 - mask;

        float2 step = dir * _Power * mask;   // spread -> 0 where masked, so those pixels stay sharp

        half3 acc = 0.0;
        UNITY_UNROLL
        for (int k = 0; k < RB_TAPS; k++)
        {
            float f = k / (float)(RB_TAPS - 1);     // 0..1 across the (PowerScale-calibrated) total spread
            acc += SampleSrc(uv - step * f) * _kRB[k];   // decoded descending weights (sum=1.0)
        }
        return half4(saturate(acc), 1.0);            // mirrors the game's saturated (mad_sat) output
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "RadialBlur"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragRadial
            ENDHLSL
        }
    }
    Fallback Off
}
