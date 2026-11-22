// Native pathID -8760565977373435736, assets/_gallop/resources/shader/3d/live/cyalume/cyalumedefault.shader.
// Pass states from shader_dec.bundle; this is a distinct production source, not a compiled fallback.
Shader "Hidden/UmaViewer/LiveNativeCrowd/Gallop/3D/Live/Cyalume/CyalumeDefault"
{
    Properties { _MainTex ("Diffuse Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "NativeCrowd"
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex CrowdVertex
            #pragma fragment CrowdFragment
            #define LIVE_CROWD_KIND 0
            #include "LiveNativeCrowd.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LightMode"="Projector" }
            Blend One Zero
            ZWrite Off ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex CrowdProjectorVertex
            #pragma fragment CrowdProjectorFragment
            #define LIVE_CROWD_KIND 0
            #include "LiveNativeCrowd.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
