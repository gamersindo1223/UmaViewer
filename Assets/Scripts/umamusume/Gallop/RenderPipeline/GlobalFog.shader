// GlobalFog — faithful port of the game's `Gallop/ImageEffects/GlobalFog` (Unity Standard-Assets half-space
// HEIGHT + distance fog). DECODED 2026-06-24 from GameAssembly_rebased_fresh.dll DXBC program 3
// (_assets/shaders_disasm/Gallop__ImageEffects__GlobalFog.dxasm.txt) — NOT the old uniform depth fog.
//
// The game reconstructs WORLD POSITION from depth and fogs by world-Y: it blankets the LOW / horizon band and
// leaves the upper sky (worldY >> fogHeight) UNFOGGED = the dome's own gradient. The previous version fogged the
// entire far field uniformly -> the whole sky turned the (blue) fog colour = the user's "too blue". 1083 keys
// this height-only (isHeight=1, isDistance=0, Exp mode, density ~0.011, height ~10-29).
//
// DXBC program 3 (visibility factor `vis`, 1=clear scene, 0=full fog colour):
//   wsDir = worldPos - cameraPos                 // = depth01 * farRay
//   pf    = worldPos.y - FH                       // P.y - fogHeight
//   s     = 1 - 2k   (k = (camY-FH<=0)?1:0)
//   sq    = min(s*pf,0)^2 / |wsDir.y + 1e-5|
//   gH    = k*(pf + (camY-FH)) - sq               // half-space height density
//   D     = length(wsDir * heightDensity*0.5)
//   g     = max( -D*gH - max(startDistance,0), 0 )
//   vis   = Linear: saturate(g*-invDiff + end*invDiff) | Exp: exp(-g*dens/ln2) | Exp2: exp(-(g*dens/sqrt(ln2))^2)
//   vis   = (sky depth) ? 1 : vis                 // far plane bypass
//   out   = lerp(fogColor, scene, vis)
Shader "Hidden/Gallop/GlobalFog"
{
    HLSLINCLUDE
    #pragma target 3.0
    #pragma editor_sync_compilation
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

    float4 _FogColor;          // animated fog colour (the haze tint)
    float  _FogMode;           // 1 Linear, 2 Exponential, 3 Exp2 (FogMode enum)
    float  _FogDensity;        // expDensity (raw, key)
    float  _FogStart;          // linear-fog start (key.start)
    float  _FogEnd;            // linear-fog end   (key.end)
    float  _FogHeight;         // fog plane world Y  (key.height = FH)
    float  _FogHeightDensity;  // height density (key.heightDensity; may be negative — authored)
    float  _FogIsHeight;       // 0/1 (key.isHeight)
    float  _FogStartDistance;  // distance band start (key.startDistance; 1083 = 0)
    float  _FogMaxFactor;      // clamp on max fog (1 = faithful/no clamp; <1 keeps some scene through)

    half4 FragFog(Varyings i) : SV_Target
    {
        float2 uv = i.texcoord;
        half3  scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
        float  rawD  = SampleSceneDepth(uv);

        // Far-plane / sky bypass (the game forces vis=1 there). URP reversed-Z: far == 0.
    #if UNITY_REVERSED_Z
        if (rawD <= 1e-6) return half4(scene, 1.0);
    #else
        if (rawD >= 0.999999) return half4(scene, 1.0);
    #endif

        // World position from depth (= cameraPos + depth01*farRay). wsDir is the world offset from the camera.
        float3 worldPos = ComputeWorldSpacePosition(uv, rawD, UNITY_MATRIX_I_VP);
        float3 wsDir    = worldPos - _WorldSpaceCameraPos;
        float  eyeD     = LinearEyeDepth(rawD, _ZBufferParams);

        // Scene fog params (Standard-Assets SetupFog constants).
        float densExp  = _FogDensity * 1.4426950409; // density / ln(2)      -> exp
        float densExp2 = _FogDensity * 1.2011224087; // density / sqrt(ln2)  -> exp2
        float invDiff  = 1.0 / max(_FogEnd - _FogStart, 1e-4);

        float g;
        if (_FogIsHeight > 0.5)
        {
            // half-space height fog (DXBC program 3)
            float FdotC = _WorldSpaceCameraPos.y - _FogHeight;
            float k     = (FdotC <= 0.0) ? 1.0 : 0.0;
            float s     = 1.0 - 2.0 * k;
            float pf    = worldPos.y - _FogHeight;
            float sq    = min(s * pf, 0.0);
            sq = (sq * sq) / abs(wsDir.y + 1e-5);
            float gH    = k * (pf + FdotC) - sq;
            float D     = length(wsDir * (_FogHeightDensity * 0.5));
            g = -D * gH - max(_FogStartDistance, 0.0);
        }
        else
        {
            // distance-only fallback (the rare isHeight=0 keys): plain camera distance
            g = eyeD - max(_FogStartDistance, 0.0);
        }
        g = max(g, 0.0);

        float vis;
        if (_FogMode < 1.5)        vis = g * (-invDiff) + _FogEnd * invDiff;   // Linear
        else if (_FogMode < 2.5)   vis = exp(-(g * densExp));                  // Exponential
        else { float e = g * densExp2; vis = exp(-(e * e)); }                  // Exp2
        vis = saturate(vis);

        // _FogMaxFactor limits the MAXIMUM fog (min visibility): 1 = faithful, lower keeps more scene.
        vis = lerp(1.0, vis, _FogMaxFactor);

        half3 outc = lerp(_FogColor.rgb, scene, vis);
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
