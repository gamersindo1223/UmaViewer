#ifndef GALLOP_LIVE_FILM_INCLUDED
#define GALLOP_LIVE_FILM_INCLUDED

// Color-only vignette PS from PostBlit_Rich programs 129/134/139 (subprogram indices, not carved blobs).
// Program 134 SHA256 d474715fec8e2013864c5093868a1cc291f6afc9baf483f27744b7cad4983676;
// identical to PostDiffusionBloom_Rich program 136. Source bundle hash is in LiveBloom.shader.
float _FilmMode;
float4 _FilmColor;
float4 _FilmPowerDepth; // power, raw-depth power, max(1.5-authoredClip,0), without-depth flag
float4 _FilmOffset;
float4 _FilmOption;
float4 _FilmRoll;       // sin(degrees), cos(degrees), viewport aspect, unused
float4 _FilmScale;      // reciprocal authored x/y scale
float _FilmInverse;

float FilmVignetteMask(float2 uv, float rawDepth)
{
    float aspect = _FilmRoll.z;
    float2 p = (float2(uv.x * aspect, uv.y) - float2(aspect * 0.5, 0.5)) * _FilmScale.xy;
    float2 rotated = float2((p.x * _FilmRoll.y - p.y * _FilmRoll.x) / aspect + 0.5,
                            dot(p, _FilmRoll.xy) + 0.5);
    float2 q = (rotated + _FilmOffset.xy - 0.5) * 2.0;
    float radial = saturate(dot(q, q) * _FilmOption.x);
    if (_FilmOption.y <= 0.0) radial = 0.0001;
    radial /= radial + _FilmOption.y * (1.0 - radial);

    // DXBC samples the camera's raw depth, not eye/linear depth; clip=2 maps to shader clip=0.
    float depth = max(1.0 - rawDepth * _FilmPowerDepth.y, 0.0);
    float complement = 1.0 - depth;
    if (complement < _FilmPowerDepth.z) depth += complement;
    depth *= 1.0 - _FilmPowerDepth.w;
    return lerp(radial * depth, (1.0 - radial) * depth, _FilmInverse);
}

float4 ApplyColorVignette(float4 scene, float2 uv, float rawDepth)
{
    float weight = FilmVignetteMask(uv, rawDepth) * _FilmPowerDepth.x;
    if (_FilmMode < 4.5) scene.rgb = lerp(scene.rgb, _FilmColor.rgb, weight);
    else if (_FilmMode < 5.5) scene.rgb += saturate(weight * _FilmColor.rgb);
    else scene.rgb = lerp(scene.rgb, scene.rgb * _FilmColor.rgb, weight);
    return scene;
}
#endif
