// Native pathID1774746510300041619, assets/_gallop/resources/shader/3d/live/cyalume/cyalumedefault_hq.shader.
// HQ uses OneMinusDstColor/One (serialized shader blend enum4/1), not SrcAlpha or a gain.
Shader "Hidden/UmaViewer/LiveNativeCrowd/Gallop/3D/Live/Cyalume/CyalumeDefault_hq"
{
    Properties { _MainTex ("Diffuse Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "NativeCrowd"
            Tags { "LightMode"="UniversalForward" }
            Blend OneMinusDstColor One
            ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex CrowdVertex
            #pragma fragment CrowdFragment
            #define LIVE_CROWD_KIND 1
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
            #define LIVE_CROWD_KIND 1
            #include "LiveNativeCrowd.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
