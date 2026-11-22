// Native pathID5875824562846430377, assets/_gallop/resources/shader/3d/live/cyalume/mobshadow.shader.
// Crowd cutout surface, distinct from actor fake shadows and realtime shadow atlases.
Shader "Hidden/UmaViewer/LiveNativeCrowd/Gallop/3D/Live/Cyalume/MobShadow"
{
    Properties { _MainTex ("Mob Shadow Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="Opaque" }
        Pass
        {
            Name "NativeCrowd"
            Blend One Zero
            ZWrite On ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex CrowdVertex
            #pragma fragment CrowdFragment
            #define LIVE_CROWD_KIND 2
            #include "LiveNativeCrowd.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "Projector"
            Tags { "LightMode"="Projector" }
            Blend One Zero
            ZWrite On ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma target 4.0
            #pragma vertex CrowdProjectorVertex
            #pragma fragment CrowdProjectorFragment
            #define LIVE_CROWD_KIND 2
            #include "LiveNativeCrowd.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
