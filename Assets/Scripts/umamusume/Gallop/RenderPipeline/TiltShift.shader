// Reconstruction of Cygames/ImageEffects/TiltShiftHdrLensBlur (the game's TiltShiftPass is compiled). A masked
// variable disc-blur: a per-pixel blur radius ramps from 0 inside the sharp region to _BlurRadius outside it.
//   TiltShift (1): sharp region is a horizontal band at _FocusCenter.y (optionally rolled); mask = distance
//                  along the band normal.
//   Iris (2):      sharp region is a disc at _FocusCenter; mask = radial distance.
// Provenance: decoded LiveTimelineKeyTiltShiftData / TiltShiftParam (authored params); the disc gather +
// unit mapping are a reconstruction (the game's HLSL is unreadable).
Shader "Hidden/Gallop/TiltShift"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    float4 _BlitTexture_TexelSize;

    float  _Mode;        // 1 TiltShift, 2 Iris
    float2 _FocusCenter; // normalised screen
    float  _SharpHalf;   // normalised half-extent of the in-focus region
    float  _BlurRadius;  // max UV blur radius
    float  _Roll;        // band tilt (deg, TiltShift mode)
    float  _Transition;  // blur ramp width past the sharp region

    // 12-tap unit disc (two rings) for the bokeh-ish gather.
    static const float2 kDisc[12] =
    {
        float2( 1.0, 0.0), float2( 0.5, 0.866), float2(-0.5, 0.866), float2(-1.0, 0.0),
        float2(-0.5,-0.866), float2( 0.5,-0.866),
        float2( 0.45, 0.26), float2(-0.45, 0.26), float2( 0.0, 0.52),
        float2( 0.45,-0.26), float2(-0.45,-0.26), float2( 0.0,-0.52)
    };

    half3 SampleSrc(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }

    half4 FragTiltShift(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        float2 d = uv - _FocusCenter;

        float maskDist;
        if (_Mode < 1.5)   // TiltShift — distance along the (rolled) band normal
        {
            float r = radians(_Roll);
            float s = sin(r), c = cos(r);
            float dn = -d.x * s + d.y * c;   // component along the band normal
            maskDist = abs(dn);
        }
        else               // Iris — radial distance (aspect-corrected so the disc stays circular)
        {
            float aspect = _BlitTexture_TexelSize.z / max(_BlitTexture_TexelSize.w, 1.0); // width / height
            d.x *= aspect;
            maskDist = length(d);
        }

        float blurAmt = saturate((maskDist - _SharpHalf) / max(_Transition, 1e-3));
        float radius = blurAmt * _BlurRadius;

        half3 acc = SampleSrc(uv);
        float wsum = 1.0;
        UNITY_UNROLL
        for (int k = 0; k < 12; k++)
        {
            acc  += SampleSrc(uv + kDisc[k] * radius);
            wsum += 1.0;
        }
        return half4(acc / wsum, 1.0);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend Off

        Pass
        {
            Name "TiltShift"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragTiltShift
            ENDHLSL
        }
    }
    Fallback Off
}
