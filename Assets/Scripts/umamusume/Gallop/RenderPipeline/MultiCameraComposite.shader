// October shader_dec.bundle pathID -5606034382208965464, programs 0/1/2.
// Native accumulation has SrcAlpha/OneMinusSrcAlpha RGB but ADDITIVE ALPHA (One/One).
// Source addressing is separate from mask UV so RTHandle padding cannot move the wedge.
Shader "Hidden/Gallop/MultiCameraComposite"
{
    Properties
    {
        _FadeValue ("Fade", Range(0,1)) = 1
        _LineThickness ("Line thickness", Range(-1,1)) = 0.015
        _LineAntialiasing ("Line antialiasing", Range(0,0.5)) = 0.1
        _LineColor ("Line color", Color) = (1,1,1,1)
        _Transform ("Mask transform", Vector) = (0,0,0,0)
    }
    HLSLINCLUDE
    #pragma target 4.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    float4 _Transform, _LineColor;
    float _LineThickness, _LineAntialiasing, _FadeValue;
    struct CompositeVaryings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
    CompositeVaryings CompositeVertex(Attributes v)
    {
        CompositeVaryings o;
        o.positionCS = GetFullScreenTriangleVertexPosition(v.vertexID);
        o.uv = GetFullScreenTriangleTexCoord(v.vertexID);
        return o;
    }
    void ComputeLines(float2 uv, out float a, out float b)
    {
        float2 c = uv - 0.5;
        float s1, c1, s2, c2;
        sincos((_Transform.z + _Transform.w) * TWO_PI, s1, c1);
        sincos((_Transform.z - _Transform.w) * TWO_PI, s2, c2);
        a = c.x * s1 + c.y * c1 + 0.5;
        b = c.x * s2 + c.y * c2 + 0.5;
    }
    float3 SampleInset(float2 uv)
    { return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv * _BlitScaleBias.xy + _BlitScaleBias.zw).rgb; }
    float Bounds(float2 uv) { return all(uv >= 0) && all(uv <= 1) ? 1 : 0; }
    float Coverage(float a, float b)
    {
        float edge = _LineThickness * 0.5 + 0.5;
        if (min(a,b) >= edge) return 1;
        // Exactly min THEN max, not clamp(x,0,thickness). Thickness=-1 means no mask;
        // changing it to a positive epsilon destroys the native All mode.
        return (_LineThickness - max(min(edge - min(a,b), _LineThickness), 0)) / _LineThickness;
    }
    float4 FragFade(CompositeVaryings i) : SV_Target
    {
        float2 uv = i.uv + _Transform.xy; float a,b; ComputeLines(uv,a,b);
        return float4(SampleInset(uv), Coverage(a,b) * Bounds(uv) * _FadeValue);
    }
    float4 FragColor(CompositeVaryings i) : SV_Target
    {
        float2 uv = i.uv + _Transform.xy; float a,b; ComputeLines(uv,a,b);
        float3 rgb = SampleInset(uv);
        float edge = _LineThickness * 0.5 + 0.5;
        float coverage = 1;
        if (min(a,b) < edge)
        {
            coverage = Coverage(a,b);
            if (coverage > 0)
            {
                // Native early-return divider bands intentionally ignore fade and bounds.
                if (coverage < _LineAntialiasing)
                { float t = saturate(coverage / _LineAntialiasing); return float4(_LineColor.rgb, t*t*(3-2*t)); }
                if (coverage > 1-_LineAntialiasing)
                { float t = saturate((1-coverage)/_LineAntialiasing); return float4(lerp(rgb,_LineColor.rgb,t*t*(3-2*t)),1); }
                return float4(_LineColor.rgb,1);
            }
        }
        return float4(rgb, coverage * Bounds(uv) * _FadeValue);
    }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Name "MultiCameraCompositeFade"
            Blend SrcAlpha OneMinusSrcAlpha, One One
            HLSLPROGRAM
            #pragma vertex CompositeVertex
            #pragma fragment FragFade
            ENDHLSL
        }
        Pass
        {
            Name "MultiCameraCompositeColor"
            Blend SrcAlpha OneMinusSrcAlpha, One One
            HLSLPROGRAM
            #pragma vertex CompositeVertex
            #pragma fragment FragColor
            ENDHLSL
        }
    }
    Fallback Off
}
