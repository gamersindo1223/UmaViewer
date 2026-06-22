// Faithful port of the game's MultiCamera/MultiCameraComposite shader (split-screen inset compositing).
// The game's pass is the compiled DXBC in
//   decoded_windows/_assets/shaders_disasm/MultiCamera__MultiCameraComposite.dxasm.txt
// (1 vertex shader + 2 pixel variants: program 1 = Fade, program 2 = Color). This reconstruction
// reproduces that math 1:1. The param feeding it (_Transform) is binary-EXACT, built in
// LiveTimelineControl.BuildMultiCameraTransform from the decoded AlterUpdate_MultiCameraPosition
// (RVA 0x49E7EE0) + the maskType->base-angle switch (RVA 0x49FB5B0):
//   _Transform = (maskOffset.x, maskOffset.y,
//                 (BaseAngle(maskType)+maskRoll)/360,                 // divide-line centre, TURNS
//                 maskType==Fan ? (90-MaskCentralAngle*0.5)/360 : 0)  // wedge half-angle, TURNS
// Per-pixel: suv = uv + _Transform.xy; two half-plane "line" distances rotated by (z+w)*2pi and
// (z-w)*2pi; inside the wedge when min(line1,line2) >= _LineThickness*0.5+0.5; RT-bounds clip; alpha
// *= _FadeValue. Fade pass feathers the edge by _LineThickness; Color pass also paints the divider
// line in _LineColor with _LineAntialiasing smoothstep. Composited over the final frame with
// SrcAlpha/OneMinusSrcAlpha (the inset RT is sampled via the URP blit source _BlitTexture).
Shader "Hidden/Gallop/MultiCameraComposite"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    float4 _Transform;        // x,y = maskOffset (UV) ; z = centre angle (turns) ; w = half-angle (turns)
    float4 _LineColor;        // divider-line colour (Color pass)
    float  _LineThickness;    // wedge edge half-width / Fade-pass feather width
    float  _LineAntialiasing; // Color-pass line AA band
    float  _FadeValue;        // composite opacity (1 while active)

    // NOTE: TWO_PI (6.28318530718) is already provided by URP's Macros.hlsl (via Core.hlsl) — do NOT
    // redefine it (a `static const float TWO_PI = ...` collides with the macro -> "unexpected float constant").

    // Two signed half-plane distances (the ".y" of rotating the centred coord by each angle), matching
    // the decoded VS (programs share this): line = c.x*sin(a) + c.y*cos(a) + 0.5.
    void ComputeLines(float2 suv, out float line1, out float line2)
    {
        float2 c = suv - 0.5;
        float a1 = (_Transform.z + _Transform.w) * TWO_PI;
        float a2 = (_Transform.z - _Transform.w) * TWO_PI;
        float s1, co1; sincos(a1, s1, co1);
        float s2, co2; sincos(a2, s2, co2);
        line1 = c.x * s1 + c.y * co1 + 0.5;
        line2 = c.x * s2 + c.y * co2 + 0.5;
    }

    half3 SampleInset(float2 uv) { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb; }
    float InRT(float2 uv) { return (uv.x >= 0.0 && uv.x <= 1.0 && uv.y >= 0.0 && uv.y <= 1.0) ? 1.0 : 0.0; }

    // ---- Fade pass (dxasm program 1): feathered wedge mask, no coloured line. ----
    half4 FragFade(Varyings i) : SV_Target
    {
        float2 suv = i.texcoord + _Transform.xy;
        float line1, line2; ComputeLines(suv, line1, line2);
        half3 inset = SampleInset(suv);

        float lt = max(_LineThickness, 1e-5);
        float half_ = _LineThickness * 0.5 + 0.5;
        float d = min(line1, line2);
        float inside  = (d >= half_) ? 1.0 : 0.0;
        float feather = (lt - clamp(half_ - d, 0.0, lt)) / lt;   // 1 at inner edge -> 0 at LT outside
        float a = (inside > 0.5) ? 1.0 : feather;
        return half4(inset, a * InRT(suv) * _FadeValue);
    }

    // ---- Color pass (dxasm program 2): same mask + AA divider line painted in _LineColor. ----
    half4 FragColor(Varyings i) : SV_Target
    {
        float2 suv = i.texcoord + _Transform.xy;
        float line1, line2; ComputeLines(suv, line1, line2);
        half3 inset = SampleInset(suv);

        float lt = max(_LineThickness, 1e-5);
        float half_ = _LineThickness * 0.5 + 0.5;
        float d = min(line1, line2);
        float rt = InRT(suv);

        if (d >= half_)                                          // inside the wedge -> solid inset
            return half4(inset, 1.0 * rt * _FadeValue);

        float t  = (lt - clamp(half_ - d, 0.0, lt)) / lt;        // line-band coord: 1 at boundary -> 0 outside
        float aa = _LineAntialiasing;
        if (t > 0.0)
        {
            if (t < aa)                                          // inner AA edge: line fades in
            {
                float x = saturate(t / aa);
                return half4(_LineColor.rgb, x * x * (3.0 - 2.0 * x));
            }
            else if (t > 1.0 - aa)                               // outer AA edge: blend line <-> inset
            {
                float x = saturate((1.0 - t) / aa);
                float sm = x * x * (3.0 - 2.0 * x);
                return half4(lerp(inset, _LineColor.rgb, sm), 1.0);
            }
            return half4(_LineColor.rgb, 1.0);                   // solid line band
        }
        return half4(inset, 0.0);                                // outside wedge + band -> transparent
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            Name "MultiCameraCompositeFade"
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragFade
            ENDHLSL
        }

        Pass
        {
            Name "MultiCameraCompositeColor"
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragColor
            ENDHLSL
        }
    }
    Fallback Off
}
