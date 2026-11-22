// Test-only native prop property surface; never an ordinary playback shader.
Shader "Hidden/UmaViewerTests/LivePropsProperties"
{
    Properties
    {
        _AmbientColor("Ambient", Color) = (1,1,1,1)
        _CharaColor("Character", Color) = (1,1,1,1)
        _ToonDarkColor("Dark", Color) = (1,1,1,0)
        _ToonBrightColor("Bright", Color) = (1,1,1,0)
        _OutlineColor("Outline", Color) = (0,0,0,1)
        _OutlineWidth("Width", Float) = 0
        _EmissiveColor("Emissive", Color) = (1,1,1,1)
        _UseOriginalDirectionalLight("Light enabled", Float) = 0
        _OriginalDirectionalLightDir("Light direction", Vector) = (0,0,-1,0)
        _UVEmissiveScroll("Scroll", Vector) = (0,0,0,0)
        _UVEmissivePower("Power", Float) = 1
        _ShadowColor("Shadow", Color) = (0,0,0,1)
        _ShadowIntensity("Shadow intensity", Float) = 1
        _Color("Projection color", Color) = (0,0,0,1)
    }
    SubShader { Pass { Color (1,1,1,1) } }
}
