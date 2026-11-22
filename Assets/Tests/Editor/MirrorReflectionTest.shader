// Test-only receiver fixture: validates property ownership and LightMode queries, not native shader pixels.
Shader "Hidden/UmaViewer/Tests/MirrorReceiver"
{
    Properties
    {
        _ReflectionTex ("Reflection", 2D) = "black" {}
        _ReflectionRate ("Rate", Float) = 1
        _Color ("Color", Color) = (1,1,1,1)
        _DistMap_ST ("Distortion tile offset", Vector) = (1,1,0,0)
        _DistPower ("Distortion power", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Pass
        {
            // Deliberately misleading name; LightMode, not the pass name, determines caster support.
            Name "SimpleMirrorCaster"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(float4 position : POSITION) : SV_POSITION { return UnityObjectToClipPos(position); }
            float4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
